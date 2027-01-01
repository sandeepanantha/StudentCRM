namespace StudentCrm.Application.DTOs;

public record CreateEnrollmentRequest(Guid StudentId, DateOnly EnrollmentDate);

public record EnrollmentResponse(int Id, int ClassSectionId, Guid StudentId, DateOnly EnrollmentDate);
