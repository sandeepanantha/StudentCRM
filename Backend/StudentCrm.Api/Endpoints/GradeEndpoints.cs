using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentCrm.Application.DTOs;
using StudentCrm.Application.Interfaces;
using StudentCrm.Domain.Entities;

namespace StudentCrm.Api.Endpoints;

public static class GradeEndpoints
{
    public static void MapGradeEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/grades")
            .WithTags("Grades");

        group.MapGet("/", GetAllGrades);
        group.MapGet("/{id:int}", GetGradeById);
        group.MapPost("/", CreateGrade);
        group.MapPost("/bulk", BulkCreateGrades);
        group.MapGet("/student/{studentId:int}", GetGradesByStudent);
        group.MapPut("/{id:int}", UpdateGrade);
        group.MapDelete("/{id:int}", DeleteGrade);
    }

    private static async Task<IResult> GetAllGrades(IGradeEntryRepository repository)
    {
        var grades = await repository.GetAllAsync();
        var responses = grades.Select(ToResponse);
        return Results.Ok(responses);
    }

    private static async Task<IResult> GetGradeById(int id, IGradeEntryRepository repository)
    {
        var grade = await repository.GetByIdAsync(id);
        return grade is null ? Results.NotFound() : Results.Ok(ToResponse(grade));
    }

    private static async Task<IResult> CreateGrade(CreateGradeRequest request, IGradeEntryRepository repository)
    {
        var grade = new GradeEntry(
            request.StudentId,
            request.ClassSectionId,
            request.AssignmentName,
            request.Score,
            request.LetterGrade,
            request.Date,
            request.Notes
        );

        var createdGrade = await repository.AddAsync(grade);
        return Results.Created($"/api/grades/{createdGrade.Id}", ToResponse(createdGrade));
    }

    private static async Task<IResult> BulkCreateGrades(BulkGradeRequest request, IGradeEntryRepository repository)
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

        var createdEntries = await repository.BulkAddAsync(gradeEntries);
        return Results.Ok(new { Message = $"Created {createdEntries.Count} grade records" });
    }

    private static async Task<IResult> GetGradesByStudent(int studentId, IGradeEntryRepository repository)
    {
        var grades = await repository.GetGradesForStudentAsync(studentId, CancellationToken.None);
        var responses = grades.Select(ToResponse);
        return Results.Ok(responses);
    }

    private static async Task<IResult> UpdateGrade(int id, UpdateGradeRequest request, IGradeEntryRepository repository)
    {
        var grade = await repository.GetByIdAsync(id);
        if (grade is null)
        {
            return Results.NotFound();
        }

        grade.Update(
            request.StudentId ?? grade.StudentId,
            request.ClassSectionId ?? grade.ClassSectionId,
            request.AssignmentName ?? grade.AssignmentName,
            request.Score ?? grade.Score,
            request.LetterGrade ?? grade.LetterGrade,
            request.Date ?? grade.Date,
            request.Notes ?? grade.Notes
        );

        var updatedGrade = await repository.UpdateAsync(grade);
        return Results.Ok(ToResponse(updatedGrade));
    }

    private static async Task<IResult> DeleteGrade(int id, IGradeEntryRepository repository)
    {
        var deleted = await repository.DeleteAsync(id);
        return deleted ? Results.Ok() : Results.NotFound();
    }

    private static GradeResponse ToResponse(GradeEntry grade) => new()
    {
        Id = grade.Id,
        StudentId = grade.StudentId,
        ClassSectionId = grade.ClassSectionId,
        AssignmentName = grade.AssignmentName,
        Score = grade.Score,
        LetterGrade = grade.LetterGrade,
        Date = grade.Date,
        Notes = grade.Notes
    };
}

public record BulkGradeRequest
{
    public required int ClassSectionId { get; init; }
    public required string AssignmentName { get; init; }
    public required DateOnly Date { get; init; }
    public required List<BulkGradeEntry> Entries { get; init; } = new();
}

public record BulkGradeEntry
{
    public required int StudentId { get; init; }
    public decimal? Score { get; init; }
    public string? LetterGrade { get; init; }
    public string? Notes { get; init; }
}