using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentCrm.Application.DTOs;
using StudentCrm.Application.Interfaces;
using StudentCrm.Domain.Exceptions;

namespace StudentCrm.Api.Controllers;

[ApiController]
[Route("api/bookings")]
[Authorize]
public class BookingsController(IEnrollmentService service) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<BookingResponse>> Post(CreateBookingRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey, CancellationToken ct)
    {
        var effective = idempotencyKey ?? request.IdempotencyKey;
        var effectiveRequest = request with { IdempotencyKey = effective };
        try
        {
            var result = await service.CreateBookingAsync(effectiveRequest, ct);
            if (!result.IsSuccess)
                return BadRequest(result.Error);
            return Ok(result.Value!);
        }
        catch (BookingConflictException ex)
        {
            return Conflict(new { title = "Booking conflict", detail = ex.Message });
        }
    }
}
