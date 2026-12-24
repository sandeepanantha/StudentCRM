using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentCrm.Application.DTOs;
using StudentCrm.Application.Interfaces;
using StudentCrm.Domain.Entities;

namespace StudentCrm.Api.Controllers;

[ApiController]
[Route("api/instructors")]
[Authorize]
public class InstructorsController : ControllerBase
{
    private readonly IInstructorRepository _instructorRepository;

    public InstructorsController(IInstructorRepository instructorRepository)
    {
        _instructorRepository = instructorRepository;
    }

    // GET /api/instructors
    [HttpGet]
    public async Task<ActionResult<IEnumerable<InstructorResponse>>> GetAll()
    {
        var instructors = await _instructorRepository.GetAllAsync();
        return Ok(instructors.Select(ToResponse));
    }

    // GET /api/instructors/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<InstructorResponse>> GetById(int id)
    {
        var instructor = await _instructorRepository.GetByIdAsync(id);
        return instructor is null ? NotFound() : Ok(ToResponse(instructor));
    }

    // POST /api/instructors
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<InstructorResponse>> Create([FromBody] CreateInstructorRequest request)
    {
        var instructor = new Instructor(
            request.FirstName,
            request.LastName,
            request.Email,
            request.MiddleName,
            request.PhoneNumber,
            request.Department
        );

        var createdInstructor = await _instructorRepository.AddAsync(instructor);
        return CreatedAtAction(nameof(GetById), new { id = createdInstructor.Id }, ToResponse(createdInstructor));
    }

    // PUT /api/instructors/{id}
    [HttpPut("{id:int}")]
    public async Task<ActionResult<InstructorResponse>> Update(int id, [FromBody] UpdateInstructorRequest request)
    {
        var instructor = await _instructorRepository.GetByIdAsync(id);
        if (instructor is null)
        {
            return NotFound();
        }

        instructor.Update(
            request.FirstName ?? instructor.FirstName,
            request.LastName ?? instructor.LastName,
            request.Email ?? instructor.Email,
            request.MiddleName ?? instructor.MiddleName,
            request.PhoneNumber ?? instructor.PhoneNumber,
            request.Department ?? instructor.Department
        );

        var updatedInstructor = await _instructorRepository.UpdateAsync(instructor);
        return Ok(ToResponse(updatedInstructor));
    }

    // DELETE /api/instructors/{id}
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        var deleted = await _instructorRepository.DeleteAsync(id);
        return deleted ? Ok() : NotFound();
    }

    private static InstructorResponse ToResponse(Instructor instructor) => new()
    {
        Id = instructor.Id,
        FirstName = instructor.FirstName,
        LastName = instructor.LastName,
        MiddleName = instructor.MiddleName,
        Email = instructor.Email,
        PhoneNumber = instructor.PhoneNumber,
        Department = instructor.Department
    };
}