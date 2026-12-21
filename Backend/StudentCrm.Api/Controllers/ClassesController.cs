using Microsoft.AspNetCore.Mvc;
using StudentCrm.Application.DTOs;
using StudentCrm.Application.Interfaces;
using StudentCrm.Domain.Entities;

namespace StudentCrm.Api.Controllers;

[ApiController]
[Route("api/classes")]
public class ClassesController : ControllerBase
{
    private readonly IClassSectionRepository _classSectionRepository;

    public ClassesController(IClassSectionRepository classSectionRepository)
    {
        _classSectionRepository = classSectionRepository;
    }

    // GET /api/classes
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClassSectionResponse>>> GetAll()
    {
        var classSections = await _classSectionRepository.GetAllAsync();
        return Ok(classSections.Select(ToResponse));
    }

    // GET /api/classes/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClassSectionResponse>> GetById(int id)
    {
        var classSection = await _classSectionRepository.GetByIdAsync(id);
        return classSection is null ? NotFound() : Ok(ToResponse(classSection));
    }

    // GET /api/classes/academic-year/{academicYearId}
    [HttpGet("academic-year/{academicYearId:int}")]
    public async Task<ActionResult<IEnumerable<ClassSectionResponse>>> GetByAcademicYear(int academicYearId)
    {
        var classSections = await _classSectionRepository.GetClassSectionsByAcademicYearAsync(academicYearId, CancellationToken.None);
        return Ok(classSections.Select(ToResponse));
    }

    // POST /api/classes
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<ClassSectionResponse>> Create([FromBody] CreateClassSectionRequest request)
    {
        var classSection = new ClassSection(
            request.Name,
            request.Description,
            request.AcademicYearId,
            request.GradeLevelId,
            request.InstructorId,
            request.StartDate,
            request.EndDate
        );

        var createdClassSection = await _classSectionRepository.AddAsync(classSection);
        return CreatedAtAction(nameof(GetById), new { id = createdClassSection.Id }, ToResponse(createdClassSection));
    }

    // PUT /api/classes/{id}
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ClassSectionResponse>> Update(int id, [FromBody] UpdateClassSectionRequest request)
    {
        var classSection = await _classSectionRepository.GetByIdAsync(id);
        if (classSection is null)
        {
            return NotFound();
        }

        classSection.Update(
            request.Name ?? classSection.Name,
            request.Description ?? classSection.Description,
            request.AcademicYearId ?? classSection.AcademicYearId,
            request.GradeLevelId ?? classSection.GradeLevelId,
            request.InstructorId ?? classSection.InstructorId,
            request.StartDate ?? classSection.StartDate,
            request.EndDate ?? classSection.EndDate,
            request.IsActive ?? classSection.IsActive
        );

        var updatedClassSection = await _classSectionRepository.UpdateAsync(classSection);
        return Ok(ToResponse(updatedClassSection));
    }

    // DELETE /api/classes/{id}
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        var deleted = await _classSectionRepository.DeleteAsync(id);
        return deleted ? Ok() : NotFound();
    }

    private static ClassSectionResponse ToResponse(ClassSection classSection) => new()
    {
        Id = classSection.Id,
        Name = classSection.Name,
        Description = classSection.Description,
        AcademicYearId = classSection.AcademicYearId,
        GradeLevelId = classSection.GradeLevelId,
        InstructorId = classSection.InstructorId,
        StartDate = classSection.StartDate,
        EndDate = classSection.EndDate,
        IsActive = classSection.IsActive
    };
}