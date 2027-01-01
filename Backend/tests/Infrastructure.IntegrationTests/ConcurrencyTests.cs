using Microsoft.EntityFrameworkCore;
using StudentCrm.Domain.Entities;
using StudentCrm.Domain.Exceptions;
using StudentCrm.Infrastructure.Persistence;
using StudentCrm.Infrastructure.Services;

namespace StudentCrm.Infrastructure.IntegrationTests;

/// <summary>Deterministic concurrency tests against real PostgreSQL (no DbContext mocks).
/// Each test uses fresh contexts per task and a start gate so tasks race for real.</summary>
[TestClass]
public class ConcurrencyTests
{
    [TestMethod]
    public async Task LastSeat_OnlyOneOfTenEnrollmentsSucceeds()
    {
        var tenant = $"tenant-{Guid.NewGuid()}";
        var classId = await SeedClassAsync(tenant, maxCapacity: 1);
        var gate = new TaskCompletionSource();
        var tasks = Enumerable.Range(0, 10).Select(i => Task.Run(async () =>
        {
            await gate.Task;
            var (db, tenantCtx) = PostgresFixture.CreateContextForTenant(tenant);
            try
            {
                var result = await new EnrollmentService(db, tenantCtx)
                    .EnrollAsync(classId, Guid.NewGuid(), DateOnly.FromDateTime(DateTime.UtcNow));
                return result.IsSuccess ? "ok" : "validation";
            }
            catch (BookingConflictException) { return "conflict"; }
            finally { db.Dispose(); }
        })).ToArray();
        gate.SetResult();
        var outcomes = await Task.WhenAll(tasks);
        Assert.AreEqual(1, outcomes.Count(o => o == "ok"), string.Join(",", outcomes));
        Assert.AreEqual(9, outcomes.Count(o => o == "conflict" || o == "validation"));
        var (check, _) = PostgresFixture.CreateContextForTenant(tenant);
        var section = await check.ClassSections.SingleAsync(c => c.Id == classId);
        Assert.AreEqual(1, section.EnrolledCount);
        Assert.AreEqual(1, await check.Enrollments.CountAsync(e => e.ClassSectionId == classId));
    }

    [TestMethod]
    public async Task OverlappingSlots_OnlyOneOfFiveBookingsSucceeds()
    {
        var tenant = $"tenant-{Guid.NewGuid()}";
        var start = DateTimeOffset.UtcNow.AddHours(1);
        var gate = new TaskCompletionSource();
        var tasks = Enumerable.Range(0, 5).Select(_ => Task.Run(async () =>
        {
            await gate.Task;
            var (db, tenantCtx) = PostgresFixture.CreateContextForTenant(tenant);
            try
            {
                var result = await new EnrollmentService(db, tenantCtx).CreateBookingAsync(
                    new StudentCrm.Application.DTOs.CreateBookingRequest(42, null, start, start.AddHours(1)));
                return result.IsSuccess ? "ok" : "validation";
            }
            catch (BookingConflictException) { return "conflict"; }
            finally { db.Dispose(); }
        })).ToArray();
        gate.SetResult();
        var outcomes = await Task.WhenAll(tasks);
        Assert.AreEqual(1, outcomes.Count(o => o == "ok"), string.Join(",", outcomes));
        Assert.AreEqual(4, outcomes.Count(o => o == "conflict" || o == "validation"));
    }

    [TestMethod]
    public async Task TenantIsolation_SameSlotInDifferentTenantsDoesNotConflict()
    {
        var start = DateTimeOffset.UtcNow.AddHours(2);
        var a = await BookAsync($"tenant-{Guid.NewGuid()}", 42, start);
        var b = await BookAsync($"tenant-{Guid.NewGuid()}", 42, start);
        Assert.IsTrue(a.IsSuccess && b.IsSuccess);
    }

    private static async Task<StudentCrm.Domain.Result<StudentCrm.Application.DTOs.BookingResponse>> BookAsync(
        string tenant, int instructorId, DateTimeOffset start)
    {
        var (db, tenantCtx) = PostgresFixture.CreateContextForTenant(tenant);
        try
        {
            return await new EnrollmentService(db, tenantCtx).CreateBookingAsync(
                new StudentCrm.Application.DTOs.CreateBookingRequest(instructorId, null, start, start.AddHours(1)));
        }
        finally { db.Dispose(); }
    }

    private static async Task<int> SeedClassAsync(string tenant, int maxCapacity)
    {
        var (db, _) = PostgresFixture.CreateContextForTenant(tenant);
        try
        {
            var year = new AcademicYear("2026-2027", DateOnly.FromDateTime(DateTime.UtcNow), DateOnly.FromDateTime(DateTime.UtcNow.AddYears(1)));
            db.AcademicYears.Add(year);
            var grade = new GradeLevel("Grade 1", 1);
            db.GradeLevels.Add(grade);
            await db.SaveChangesAsync();
            var section = new ClassSection("Concurrency", null, year.Id, grade.Id, null,
                DateOnly.FromDateTime(DateTime.UtcNow), DateOnly.FromDateTime(DateTime.UtcNow.AddDays(30)));
            section.MaxCapacity = maxCapacity;
            db.ClassSections.Add(section);
            await db.SaveChangesAsync();
            return section.Id;
        }
        finally { db.Dispose(); }
    }
}
