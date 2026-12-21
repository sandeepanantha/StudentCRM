using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentCrm.Application.Interfaces;

namespace StudentCrm.Api.Endpoints;

public static class StudentPromotionEndpoints
{
    public static void MapStudentPromotionEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/students")
            .WithTags("Students");

        group.MapPost("/promote", PromoteStudent);
    }

    private static async Task<IResult> PromoteStudent(PromoteStudentRequest request, IStudentRepository repository)
    {
        try
        {
            var student = await repository.PromoteStudentAsync(request.StudentId, request.GradeLevelId);
            return Results.Ok(new { Message = $"Student {student.Id} promoted to grade level {request.GradeLevelId}" });
        }
        catch (Exception ex)
        {
            return Results.BadRequest(new { Error = ex.Message });
        }
    }
}

public record PromoteStudentRequest
{
    public required int StudentId { get; init; }
    public required int GradeLevelId { get; init; }
}