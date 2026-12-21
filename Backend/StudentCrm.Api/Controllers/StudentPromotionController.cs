using Microsoft.AspNetCore.Mvc;
using StudentCrm.Application.Interfaces;

namespace StudentCrm.Api.Controllers;

[ApiController]
[Route("api/students")]
public class StudentPromotionController : ControllerBase
{
    private readonly IStudentRepository _studentRepository;

    public StudentPromotionController(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    // POST /api/students/promote
    [HttpPost("promote")]
    public async Task<ActionResult> Promote([FromBody] PromoteStudentRequest request)
    {
        try
        {
            var student = await _studentRepository.PromoteStudentAsync(request.StudentId, request.GradeLevelId);
            return Ok(new { Message = $"Student {student.Id} promoted to grade level {request.GradeLevelId}" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }
}

public record PromoteStudentRequest
{
    public required int StudentId { get; init; }
    public required int GradeLevelId { get; init; }
}