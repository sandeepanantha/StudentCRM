namespace StudentCrm.Application.DTOs;

public record CreateBookingRequest(int InstructorId, Guid? StudentId,
    DateTimeOffset StartTime, DateTimeOffset EndTime, string? IdempotencyKey = null);

public record BookingResponse(int Id, int InstructorId, Guid? StudentId,
    DateTimeOffset StartTime, DateTimeOffset EndTime, string? IdempotencyKey);
