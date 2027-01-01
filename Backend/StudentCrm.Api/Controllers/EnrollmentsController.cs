using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentCrm.Application.DTOs;
using StudentCrm.Application.Interfaces;
using StudentCrm.Domain.Exceptions;

namespace StudentCrm.Api.Controllers;

[ApiController]
[Route("api/classes/{classId:int}/enroll")]
[Authorize]
public class EnrollmentsController(IEnrollmentService service) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<EnrollmentResponse>> Post(
        int classId, CreateEnrollmentRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken ct)
    {
        // Natural key (tenant, class, student) makes retries idempotent;
        // the header is accepted for client retries and ignored for lookup.
        _ = idempotencyKey;
        try
        {
            var result = await service.EnrollAsync(classId, request.StudentId, request.EnrollmentDate, ct);
            if (!result.IsSuccess)
                return result.Error!.Contains("not found", StringComparison.OrdinalIgnoreCase)
                    ? NotFound()
                    : BadRequest(result.Error);
            return Ok(result.Value!);
        }
        catch (BookingConflictException ex)
        {
            return Conflict(new { title = "Enrollment conflict", detail = ex.Message });
        }
    }
}
