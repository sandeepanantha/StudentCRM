using StudentCrm.Application.DTOs;
using StudentCrm.Domain;

namespace StudentCrm.Application.Interfaces;

/// <summary>Atomic enrollment and booking writes. Throws
/// BookingConflictException (409) on capacity/overlap races; Result.Failure
/// for validation / not-found.</summary>
public interface IEnrollmentService
{
    Task<Result<EnrollmentResponse>> EnrollAsync(int classSectionId, Guid studentId,
        DateOnly enrollmentDate, CancellationToken cancellationToken = default);
    Task<Result<BookingResponse>> CreateBookingAsync(CreateBookingRequest request,
        CancellationToken cancellationToken = default);
}
