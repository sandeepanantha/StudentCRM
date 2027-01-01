using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentCrm.Application.DTOs;
using StudentCrm.Application.Interfaces;
using StudentCrm.Domain.Entities;
using StudentCrm.Domain.Exceptions;
using StudentCrm.Api.Concurrency;

namespace StudentCrm.Api.Controllers;

[ApiController]
[Route("api/students")]
[Authorize]
public class StudentsController : ControllerBase
{
    private readonly IStudentRepository _studentRepository;

    public StudentsController(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    // GET /api/students
    [HttpGet]
    public async Task<ActionResult<IEnumerable<StudentResponse>>> GetAll()
    {
        var students = await _studentRepository.GetAllAsync();
        return Ok(students.Select(ToResponse));
    }

    // GET /api/students/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<StudentResponse>> GetById(Guid id)
    {
        var student = await _studentRepository.GetByIdAsync(id);
        if (student is null) return NotFound();
        Response.Headers.ETag = ETagHelper.Format(student.Version);
        return Ok(ToResponse(student));
    }

    // POST /api/students
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<StudentResponse>> Create([FromBody] CreateStudentRequest request)
    {
        var student = new Student
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            EnrollmentDate = request.EnrollmentDate,
            IsActive = request.IsActive
        };

        var createdStudent = await _studentRepository.AddAsync(student);
        return CreatedAtAction(nameof(GetById), new { id = createdStudent.Id }, ToResponse(createdStudent));
    }

    // PUT /api/students/{id}
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<StudentResponse>> Update(Guid id, [FromBody] UpdateStudentRequest request)
    {
        var student = await _studentRepository.GetByIdAsync(id);
        if (student is null)
        {
            return NotFound();
        }

        // Apply updates
        if (!string.IsNullOrWhiteSpace(request.FirstName))
        {
            student.FirstName = request.FirstName;
        }

        if (!string.IsNullOrWhiteSpace(request.LastName))
        {
            student.LastName = request.LastName;
        }

        if (!string.IsNullOrWhiteSpace(request.Email))
        {
            student.Email = request.Email;
        }

        if (request.EnrollmentDate.HasValue)
        {
            student.EnrollmentDate = request.EnrollmentDate.Value;
        }

        if (request.IsActive.HasValue)
        {
            student.IsActive = request.IsActive.Value;
        }

        var ifMatch = ETagHelper.Parse(Request.Headers.IfMatch.ToString());
        var expectedVersion = ifMatch ?? request.Version ?? student.Version;
        try
        {
            var updatedStudent = await _studentRepository.UpdateAsync(student, expectedVersion);
            Response.Headers.ETag = ETagHelper.Format(updatedStudent.Version);
            return Ok(ToResponse(updatedStudent));
        }
        catch (ConcurrencyConflictException)
        {
            var current = await _studentRepository.GetByIdAsync(id);
            if (current is null) return NotFound();
            Response.Headers.ETag = ETagHelper.Format(current.Version);
            return ifMatch is not null
                ? StatusCode(StatusCodes.Status412PreconditionFailed, ToResponse(current))
                : Conflict(ToResponse(current));
        }
    }

    // DELETE /api/students/{id}
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var deleted = await _studentRepository.DeleteAsync(id);
        return deleted ? Ok() : NotFound();
    }

    // POST /api/students/promote
    [HttpPost("promote")]
    public async Task<IActionResult> Promote([FromBody] PromoteStudentRequest request)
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

    private static StudentResponse ToResponse(Student student) => new()
    {
        Id = student.Id,
        FirstName = student.FirstName,
        LastName = student.LastName,
        Email = student.Email,
        EnrollmentDate = student.EnrollmentDate,
        IsActive = student.IsActive,
        Version = student.Version
    };
}

public record PromoteStudentRequest
{
    public required Guid StudentId { get; init; }
    public required int GradeLevelId { get; init; }
}