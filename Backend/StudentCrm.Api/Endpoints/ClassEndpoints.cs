using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentCrm.Application.DTOs;
using StudentCrm.Application.Interfaces;
using StudentCrm.Domain.Entities;

namespace StudentCrm.Api.Endpoints;

public static class ClassEndpoints
{
    public static void MapClassEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/classes")
            .WithTags("Classes");

        group.MapGet("/", GetAllClasses);
        group.MapGet("/{id:int}", GetClassById);
        group.MapGet("/academic-year/{academicYearId:int}", GetClassesByAcademicYear);
        group.MapPost("/", CreateClass);
        group.MapPut("/{id:int}", UpdateClass);
        group.MapDelete("/{id:int}", DeleteClass);
        
        // Additional endpoints for class management
        group.MapPost("/{id:int}/assign-instructor", AssignInstructorToClass);
        group.MapPost("/{id:int}/enroll-student", EnrollStudentInClass);
        group.MapGet("/{id:int}/students", GetStudentsInClass);
    }

    private static async Task<IResult> GetAllClasses(IClassSectionRepository repository)
    {
        var classSections = await repository.GetAllAsync();
        var responses = classSections.Select(ToResponse);
        return Results.Ok(responses);
    }

    private static async Task<IResult> GetClassById(int id, IClassSectionRepository repository)
    {
        var classSection = await repository.GetByIdAsync(id);
        return classSection is null ? Results.NotFound() : Results.Ok(ToResponse(classSection));
    }

    private static async Task<IResult> GetClassesByAcademicYear(int academicYearId, IClassSectionRepository repository)
    {
        var classSections = await repository.GetClassSectionsByAcademicYearAsync(academicYearId, CancellationToken.None);
        var responses = classSections.Select(ToResponse);
        return Results.Ok(responses);
    }

    private static async Task<IResult> CreateClass(CreateClassSectionRequest request, IClassSectionRepository repository)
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

        var createdClassSection = await repository.AddAsync(classSection);
        return Results.Created($"/api/classes/{createdClassSection.Id}", ToResponse(createdClassSection));
    }

    private static async Task<IResult> UpdateClass(int id, UpdateClassSectionRequest request, IClassSectionRepository repository)
    {
        var classSection = await repository.GetByIdAsync(id);
        if (classSection is null)
        {
            return Results.NotFound();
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

        var updatedClassSection = await repository.UpdateAsync(classSection);
        return Results.Ok(ToResponse(updatedClassSection));
    }

    private static async Task<IResult> DeleteClass(int id, IClassSectionRepository repository)
    {
        var deleted = await repository.DeleteAsync(id);
        return deleted ? Results.Ok() : Results.NotFound();
    }

    // Additional endpoints for managing class assignments and enrollments
    private static async Task<IResult> AssignInstructorToClass(int id, int instructorId, IClassSectionRepository classRepository, IInstructorRepository instructorRepository)
    {
        var classSection = await classRepository.GetByIdAsync(id);
        if (classSection is null)
        {
            return Results.NotFound("Class section not found");
        }

        var instructor = await instructorRepository.GetByIdAsync(instructorId);
        if (instructor is null)
        {
            return Results.NotFound("Instructor not found");
        }

        classSection.AssignInstructor(instructorId);
        var updatedClassSection = await classRepository.UpdateAsync(classSection);
        return Results.Ok(ToResponse(updatedClassSection));
    }

    private static async Task<IResult> EnrollStudentInClass(int id, int studentId, IClassSectionRepository classRepository, IStudentRepository studentRepository, IEnrollmentRepository enrollmentRepository)
    {
        var classSection = await classRepository.GetByIdAsync(id);
        if (classSection is null)
        {
            return Results.NotFound("Class section not found");
        }

        var student = await studentRepository.GetByIdAsync(studentId);
        if (student is null)
        {
            return Results.NotFound("Student not found");
        }

        // Check if student is already enrolled in this class
        var existingEnrollment = await enrollmentRepository.GetEnrollmentByStudentAndClassAsync(studentId, id);
        if (existingEnrollment != null)
        {
            return Results.BadRequest("Student is already enrolled in this class");
        }

        // Create enrollment record - assuming there's an Enrollment entity
        var enrollment = new Enrollment
        {
            StudentId = studentId,
            ClassSectionId = id,
            EnrollmentDate = DateOnly.FromDateTime(DateTime.Now)
        };

        await enrollmentRepository.AddAsync(enrollment);
        return Results.Ok($"Student {studentId} enrolled in class {id}");
    }

    private static async Task<IResult> GetStudentsInClass(int id, IClassSectionRepository classRepository, IEnrollmentRepository enrollmentRepository, IStudentRepository studentRepository)
    {
        var classSection = await classRepository.GetByIdAsync(id);
        if (classSection is null)
        {
            return Results.NotFound("Class section not found");
        }

        // Get all enrollments for this class
        var enrollments = await enrollmentRepository.GetEnrollmentsByClassAsync(id);
        
        var studentIds = enrollments.Select(e => e.StudentId).ToList();
        
        // Get student details
        var students = new List<StudentResponse>();
        foreach (var studentId in studentIds)
        {
            var student = await studentRepository.GetByIdAsync(studentId);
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

        return Results.Ok(students);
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