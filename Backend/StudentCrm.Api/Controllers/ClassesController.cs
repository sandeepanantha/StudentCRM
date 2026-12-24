using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentCrm.Application.DTOs;
using StudentCrm.Application.Interfaces;
using StudentCrm.Domain.Entities;

namespace StudentCrm.Api.Controllers;

[ApiController]
[Route("api/classes")]
[Authorize]
public class ClassesController : ControllerBase
{
    private readonly IClassSectionRepository _classSectionRepository;
    private readonly IInstructorRepository _instructorRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly IEnrollmentRepository _enrollmentRepository;

    public ClassesController(
        IClassSectionRepository classSectionRepository,
        IInstructorRepository instructorRepository,
        IStudentRepository studentRepository,
        IEnrollmentRepository enrollmentRepository)
    {
        _classSectionRepository = classSectionRepository;
        _instructorRepository = instructorRepository;
        _studentRepository = studentRepository;
        _enrollmentRepository = enrollmentRepository;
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

    // POST /api/classes/{id}/assign-instructor?instructorId={instructorId}
    [HttpPost("{id:int}/assign-instructor")]
    public async Task<ActionResult<ClassSectionResponse>> AssignInstructor(int id, [FromQuery] int instructorId)
    {
        var classSection = await _classSectionRepository.GetByIdAsync(id);
        if (classSection is null)
        {
            return new JsonResult("Class section not found") { StatusCode = StatusCodes.Status404NotFound };
        }

        var instructor = await _instructorRepository.GetByIdAsync(instructorId);
        if (instructor is null)
        {
            return new JsonResult("Instructor not found") { StatusCode = StatusCodes.Status404NotFound };
        }

        classSection.AssignInstructor(instructorId);
        var updatedClassSection = await _classSectionRepository.UpdateAsync(classSection);
        return Ok(ToResponse(updatedClassSection));
    }

    // POST /api/classes/{id}/enroll-student?studentId={studentId}
    [HttpPost("{id:int}/enroll-student")]
    public async Task<IActionResult> EnrollStudent(int id, [FromQuery] Guid studentId)
    {
        var classSection = await _classSectionRepository.GetByIdAsync(id);
        if (classSection is null)
        {
            return new JsonResult("Class section not found") { StatusCode = StatusCodes.Status404NotFound };
        }

        var student = await _studentRepository.GetByIdAsync(studentId);
        if (student is null)
        {
            return new JsonResult("Student not found") { StatusCode = StatusCodes.Status404NotFound };
        }

        // Check if student is already enrolled in this class
        var existingEnrollment = await _enrollmentRepository.GetEnrollmentByStudentAndClassAsync(studentId, id);
        if (existingEnrollment != null)
        {
            return new JsonResult("Student is already enrolled in this class") { StatusCode = StatusCodes.Status400BadRequest };
        }

        var enrollment = new Enrollment(
            studentId,
            id,
            DateOnly.FromDateTime(DateTime.Now)
        );

        await _enrollmentRepository.AddAsync(enrollment);
        return new JsonResult($"Student {studentId} enrolled in class {id}");
    }

    // GET /api/classes/{id}/students
    [HttpGet("{id:int}/students")]
    public async Task<ActionResult<IEnumerable<StudentResponse>>> GetStudentsInClass(int id)
    {
        var classSection = await _classSectionRepository.GetByIdAsync(id);
        if (classSection is null)
        {
            return new JsonResult("Class section not found") { StatusCode = StatusCodes.Status404NotFound };
        }

        // Get all enrollments for this class
        var enrollments = await _enrollmentRepository.GetEnrollmentsByClassAsync(id);

        var studentIds = enrollments.Select(e => e.StudentId).ToList();

        // Get student details
        var students = new List<StudentResponse>();
        foreach (var studentId in studentIds)
        {
            var student = await _studentRepository.GetByIdAsync(studentId);
            if (student != null)
            {
                students.Add(new StudentResponse
                {
                    Id = student.Id,
                    FirstName = student.FirstName,
                    LastName = student.LastName,
                    Email = student.Email,
                    EnrollmentDate = student.EnrollmentDate,
                    IsActive = student.IsActive
                });
            }
        }

        return Ok(students);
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