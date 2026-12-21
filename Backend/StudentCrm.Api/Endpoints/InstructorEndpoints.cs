using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentCrm.Application.DTOs;
using StudentCrm.Application.Interfaces;
using StudentCrm.Domain.Entities;

namespace StudentCrm.Api.Endpoints;

public static class InstructorEndpoints
{
    public static void MapInstructorEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/instructors")
            .WithTags("Instructors");

        group.MapGet("/", GetAllInstructors);
        group.MapGet("/{id:int}", GetInstructorById);
        group.MapPost("/", CreateInstructor);
        group.MapPut("/{id:int}", UpdateInstructor);
        group.MapDelete("/{id:int}", DeleteInstructor);
    }

    private static async Task<IResult> GetAllInstructors(IInstructorRepository repository)
    {
        var instructors = await repository.GetAllAsync();
        var responses = instructors.Select(ToResponse);
        return Results.Ok(responses);
    }

    private static async Task<IResult> GetInstructorById(int id, IInstructorRepository repository)
    {
        var instructor = await repository.GetByIdAsync(id);
        return instructor is null ? Results.NotFound() : Results.Ok(ToResponse(instructor));
    }

    private static async Task<IResult> CreateInstructor(CreateInstructorRequest request, IInstructorRepository repository)
    {
        var instructor = new Instructor(
            request.FirstName,
            request.LastName,
            request.Email,
            request.MiddleName,
            request.PhoneNumber,
            request.Department
        );

        var createdInstructor = await repository.AddAsync(instructor);
        return Results.Created($"/api/instructors/{createdInstructor.Id}", ToResponse(createdInstructor));
    }

    private static async Task<IResult> UpdateInstructor(int id, UpdateInstructorRequest request, IInstructorRepository repository)
    {
        var instructor = await repository.GetByIdAsync(id);
        if (instructor is null)
        {
            return Results.NotFound();
        }

        instructor.Update(
            request.FirstName ?? instructor.FirstName,
            request.LastName ?? instructor.LastName,
            request.Email ?? instructor.Email,
            request.MiddleName ?? instructor.MiddleName,
            request.PhoneNumber ?? instructor.PhoneNumber,
            request.Department ?? instructor.Department
        );

        var updatedInstructor = await repository.UpdateAsync(instructor);
        return Results.Ok(ToResponse(updatedInstructor));
    }

    private static async Task<IResult> DeleteInstructor(int id, IInstructorRepository repository)
    {
        var deleted = await repository.DeleteAsync(id);
        return deleted ? Results.Ok() : Results.NotFound();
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