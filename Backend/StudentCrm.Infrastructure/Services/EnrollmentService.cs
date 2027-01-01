using Microsoft.EntityFrameworkCore;
using Npgsql;
using StudentCrm.Application.DTOs;
using StudentCrm.Application.Interfaces;
using StudentCrm.Domain;
using StudentCrm.Domain.Entities;
using StudentCrm.Domain.Exceptions;
using StudentCrm.Infrastructure.Persistence;

namespace StudentCrm.Infrastructure.Services;

public class EnrollmentService : IEnrollmentService
{
    private readonly AppDbContext _db;
    private readonly ITenantContext _tenant;

    public EnrollmentService(AppDbContext db, ITenantContext tenant)
    {
        _db = db;
        _tenant = tenant;
    }

    public async Task<Result<EnrollmentResponse>> EnrollAsync(int classSectionId, Guid studentId,
        DateOnly enrollmentDate, CancellationToken ct = default)
    {
        if (!_tenant.IsResolved || string.IsNullOrWhiteSpace(_tenant.TenantId))
            return Result<EnrollmentResponse>.Failure("Tenant not resolved.");
        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        try
        {
            var section = await _db.ClassSections.FirstOrDefaultAsync(c => c.Id == classSectionId, ct);
            if (section is null)
                return Result<EnrollmentResponse>.Failure("Class section not found.");
            // Idempotent retry: an active enrollment for this natural key wins.
            var existing = await _db.Enrollments.FirstOrDefaultAsync(
                e => e.ClassSectionId == classSectionId && e.StudentId == studentId && e.IsActive, ct);
            if (existing is not null)
                return Result<EnrollmentResponse>.Success(ToResponse(existing));
            var validation = ClassEnrollmentRules.ValidateEnrollment(
                section, studentId, enrollmentDate, section.EnrolledCount);
            if (!validation.IsSuccess)
            {
                if (validation.Error!.Contains("maximum capacity", StringComparison.OrdinalIgnoreCase))
                    throw new CapacityExceededException(validation.Error);
                return Result<EnrollmentResponse>.Failure(validation.Error);
            }
            section.IncrementEnrolledCount(); // throws CapacityExceededException when full
            var enrollment = new Enrollment(studentId, classSectionId, enrollmentDate);
            _db.Enrollments.Add(enrollment);
            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            return Result<EnrollmentResponse>.Success(ToResponse(enrollment));
        }
        catch (DbUpdateConcurrencyException ex)
        {
            // Another writer claimed the last seat and bumped xmin first.
            throw new BookingConflictException("Concurrent enrollment raced for the last seat.", ex);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            await tx.RollbackAsync(ct);
            var existing = await _db.Enrollments.AsNoTracking().FirstOrDefaultAsync(
                e => e.ClassSectionId == classSectionId && e.StudentId == studentId, ct);
            if (existing is not null)
                return Result<EnrollmentResponse>.Success(ToResponse(existing));
            throw new BookingConflictException("Duplicate enrollment.", ex);
        }
    }

    public async Task<Result<BookingResponse>> CreateBookingAsync(CreateBookingRequest request,
        CancellationToken ct = default)
    {
        if (!_tenant.IsResolved || string.IsNullOrWhiteSpace(_tenant.TenantId))
            return Result<BookingResponse>.Failure("Tenant not resolved.");
        if (request.StartTime >= request.EndTime)
            return Result<BookingResponse>.Failure("Start time must be before end time.");
        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        await LockAsync($"tenant:{_tenant.TenantId}:instructor:{request.InstructorId}", ct);
        if (request.StudentId is not null)
            await LockAsync($"tenant:{_tenant.TenantId}:student:{request.StudentId}", ct);
        if (!string.IsNullOrWhiteSpace(request.IdempotencyKey))
        {
            var prior = await _db.Bookings.FirstOrDefaultAsync(
                b => b.IdempotencyKey == request.IdempotencyKey, ct);
            if (prior is not null)
                return Result<BookingResponse>.Success(ToResponse(prior));
        }
        var studentId = request.StudentId;
        var clash = await _db.Bookings.AnyAsync(b =>
            b.StartTime < request.EndTime && b.EndTime > request.StartTime &&
            (b.InstructorId == request.InstructorId ||
             (studentId.HasValue && b.StudentId == studentId.Value)), ct);
        if (clash)
            throw new BookingConflictException("Overlapping booking for instructor or student.");
        var booking = new Booking(request.InstructorId, request.StudentId,
            request.StartTime, request.EndTime, request.IdempotencyKey);
        _db.Bookings.Add(booking);
        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (IsPg(ex, "23P01") || IsPg(ex, "23505"))
        {
            // Exclusion constraint (23P01) or duplicate idempotency key (23505).
            await tx.RollbackAsync(ct);
            if (!string.IsNullOrWhiteSpace(request.IdempotencyKey))
            {
                var prior = await _db.Bookings.AsNoTracking().FirstOrDefaultAsync(
                    b => b.IdempotencyKey == request.IdempotencyKey, ct);
                if (prior is not null)
                    return Result<BookingResponse>.Success(ToResponse(prior));
            }
            throw new BookingConflictException("Overlapping or duplicate booking.", ex);
        }
        await tx.CommitAsync(ct);
        return Result<BookingResponse>.Success(ToResponse(booking));
    }

    private async Task LockAsync(string key, CancellationToken ct)
    {
        var escaped = key.Replace("'", "''");
        await _db.Database.ExecuteSqlAsync(
            $"SELECT pg_advisory_xact_lock(hashtext('{escaped}'))", ct);
    }

    private static bool IsUniqueViolation(DbUpdateException ex) => IsPg(ex, "23505");
    private static bool IsPg(DbUpdateException ex, string sqlState) =>
        (ex.InnerException as PostgresException)?.SqlState == sqlState;

    private static EnrollmentResponse ToResponse(Enrollment e) =>
        new(e.Id, e.ClassSectionId, e.StudentId, e.EnrollmentDate);
    private static BookingResponse ToResponse(Booking b) =>
        new(b.Id, b.InstructorId, b.StudentId, b.StartTime, b.EndTime, b.IdempotencyKey);
}
