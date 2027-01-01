using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentCrm.Application.DTOs;
using StudentCrm.Application.Interfaces;
using StudentCrm.Domain.Entities;
using StudentCrm.Domain.Exceptions;
using StudentCrm.Api.Concurrency;

namespace StudentCrm.Api.Controllers;

[ApiController]
[Route("api/grades")]
[Authorize]
public class GradesController : ControllerBase
{
    private readonly IGradeEntryRepository _gradeEntryRepository;

    public GradesController(IGradeEntryRepository gradeEntryRepository)
    {
        _gradeEntryRepository = gradeEntryRepository;
    }

    // GET /api/grades
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GradeResponse>>> GetAll()
    {
        var gradeEntries = await _gradeEntryRepository.GetAllAsync();
        return Ok(gradeEntries.Select(ToResponse));
    }

    // GET /api/grades/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<GradeResponse>> GetById(int id)
    {
        var gradeEntry = await _gradeEntryRepository.GetByIdAsync(id);
        if (gradeEntry is null) return NotFound();
        Response.Headers.ETag = ETagHelper.Format(gradeEntry.Version);
        return Ok(ToResponse(gradeEntry));
    }

    // GET /api/grades/student/{studentId}
    [HttpGet("student/{studentId:guid}")]
    public async Task<ActionResult<IEnumerable<GradeResponse>>> GetByStudent(Guid studentId)
    {
        var gradeEntries = await _gradeEntryRepository.GetGradesForStudentAsync(studentId, CancellationToken.None);
        return Ok(gradeEntries.Select(ToResponse));
    }

    // GET /api/grades/class/{classSectionId}
    [HttpGet("class/{classSectionId:int}")]
    public async Task<ActionResult<IEnumerable<GradeResponse>>> GetByClass(int classSectionId)
    {
        var gradeEntries = await _gradeEntryRepository.GetGradesForClassSectionAsync(classSectionId, CancellationToken.None);
        return Ok(gradeEntries.Select(ToResponse));
    }

    // GET /api/grades/student/{studentId}/final/{academicYearId}
    [HttpGet("student/{studentId:guid}/final/{academicYearId:int}")]
    public async Task<ActionResult<IEnumerable<GradeResponse>>> GetFinalGrades(Guid studentId, int academicYearId)
    {
        var gradeEntries = await _gradeEntryRepository.GetFinalGradesForStudentAsync(studentId, academicYearId, CancellationToken.None);
        return Ok(gradeEntries.Select(ToResponse));
    }

    // POST /api/grades
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<GradeResponse>> Create([FromBody] CreateGradeRequest request)
    {
        var gradeEntry = new GradeEntry(
            request.StudentId,
            request.ClassSectionId,
            request.AssignmentName,
            request.Score,
            request.LetterGrade,
            request.Date,
            request.Notes
        );

        var createdGradeEntry = await _gradeEntryRepository.AddAsync(gradeEntry);
        return CreatedAtAction(nameof(GetById), new { id = createdGradeEntry.Id }, ToResponse(createdGradeEntry));
    }

    // POST /api/grades/bulk
    [HttpPost("bulk")]
    public async Task<IActionResult> BulkCreate([FromBody] BulkGradeRequest request)
    {
        var gradeEntries = request.Entries.Select(entry => new GradeEntry(
            entry.StudentId,
            request.ClassSectionId,
            request.AssignmentName,
            entry.Score,
            entry.LetterGrade,
            request.Date,
            entry.Notes
        ));

        var createdEntries = await _gradeEntryRepository.BulkAddAsync(gradeEntries);
        return Ok(new { Message = $"Created {createdEntries.Count} grade records" });
    }

    // PUT /api/grades/{id}
    [HttpPut("{id:int}")]
    public async Task<ActionResult<GradeResponse>> Update(int id, [FromBody] UpdateGradeRequest request)
    {
        var gradeEntry = await _gradeEntryRepository.GetByIdAsync(id);
        if (gradeEntry is null)
        {
            return NotFound();
        }

        gradeEntry.Update(
            request.StudentId ?? gradeEntry.StudentId,
            request.ClassSectionId ?? gradeEntry.ClassSectionId,
            request.AssignmentName ?? gradeEntry.AssignmentName,
            request.Score ?? gradeEntry.Score,
            request.LetterGrade ?? gradeEntry.LetterGrade,
            request.Date ?? gradeEntry.Date,
            request.Notes ?? gradeEntry.Notes
        );

        var ifMatch = ETagHelper.Parse(Request.Headers.IfMatch.ToString());
        var expectedVersion = ifMatch ?? request.Version ?? gradeEntry.Version;
        try
        {
            var updatedGradeEntry = await _gradeEntryRepository.UpdateAsync(gradeEntry, expectedVersion);
            Response.Headers.ETag = ETagHelper.Format(updatedGradeEntry.Version);
            return Ok(ToResponse(updatedGradeEntry));
        }
        catch (ConcurrencyConflictException)
        {
            var current = await _gradeEntryRepository.GetByIdAsync(id);
            if (current is null) return NotFound();
            Response.Headers.ETag = ETagHelper.Format(current.Version);
            return ifMatch is not null
                ? StatusCode(StatusCodes.Status412PreconditionFailed, ToResponse(current))
                : Conflict(ToResponse(current));
        }
    }

    // DELETE /api/grades/{id}
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        var deleted = await _gradeEntryRepository.DeleteAsync(id);
        return deleted ? Ok() : NotFound();
    }

    private static GradeResponse ToResponse(GradeEntry gradeEntry) => new()
    {
        Id = gradeEntry.Id,
        StudentId = gradeEntry.StudentId,
        ClassSectionId = gradeEntry.ClassSectionId,
        AssignmentName = gradeEntry.AssignmentName,
        Score = gradeEntry.Score,
        LetterGrade = gradeEntry.LetterGrade,
        Date = gradeEntry.Date,
        Notes = gradeEntry.Notes,
        Version = gradeEntry.Version
    };
}