using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentCrm.Application.DTOs;
using StudentCrm.Application.Interfaces;
using StudentCrm.Domain.Entities;

namespace StudentCrm.Api.Endpoints;

public static class AttendanceEndpoints
{
    public static void MapAttendanceEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/attendance")
            .WithTags("Attendance");

        group.MapGet("/", GetAllAttendance);
        group.MapGet("/{id:int}", GetAttendanceById);
        group.MapPost("/", CreateAttendance);
        group.MapPost("/bulk", BulkCreateAttendance);
        group.MapGet("/class/{classSectionId:int}/date/{date:DateOnly}", GetAttendanceByClassAndDate);
        group.MapPut("/{id:int}", UpdateAttendance);
        group.MapDelete("/{id:int}", DeleteAttendance);
    }

    private static async Task<IResult> GetAllAttendance(IAttendanceRepository repository)
    {
        var attendance = await repository.GetAllAsync();
        var responses = attendance.Select(ToResponse);
        return Results.Ok(responses);
    }

    private static async Task<IResult> GetAttendanceById(int id, IAttendanceRepository repository)
    {
        var attendance = await repository.GetByIdAsync(id);
        return attendance is null ? Results.NotFound() : Results.Ok(ToResponse(attendance));
    }

    private static async Task<IResult> CreateAttendance(CreateAttendanceRequest request, IAttendanceRepository repository)
    {
        var attendance = new AttendanceRecord(
            request.StudentId,
            request.ClassSectionId,
            request.Date,
            request.IsPresent,
            request.IsExcused,
            request.Notes
        );

        var createdAttendance = await repository.AddAsync(attendance);
        return Results.Created($"/api/attendance/{createdAttendance.Id}", ToResponse(createdAttendance));
    }

    private static async Task<IResult> BulkCreateAttendance(BulkAttendanceRequest request, IAttendanceRepository repository)
    {
        var attendanceEntries = request.Entries.Select(entry => new AttendanceRecord(
            entry.StudentId,
            request.ClassSectionId,
            request.Date,
            entry.IsPresent,
            entry.IsExcused,
            entry.Notes
        ));

        var createdEntries = await repository.BulkAddAsync(attendanceEntries);
        return Results.Ok(new { Message = $"Created {createdEntries.Count} attendance records" });
    }

    private static async Task<IResult> GetAttendanceByClassAndDate(int classSectionId, DateOnly date, IAttendanceRepository repository)
    {
        var attendance = await repository.GetAttendanceForDateAndClassSectionAsync(date, classSectionId, CancellationToken.None);
        var responses = attendance.Select(ToResponse);
        return Results.Ok(responses);
    }

    private static async Task<IResult> UpdateAttendance(int id, UpdateAttendanceRequest request, IAttendanceRepository repository)
    {
        var attendance = await repository.GetByIdAsync(id);
        if (attendance is null)
        {
            return Results.NotFound();
        }

        attendance.Update(
            request.StudentId ?? attendance.StudentId,
            request.ClassSectionId ?? attendance.ClassSectionId,
            request.Date ?? attendance.Date,
            request.IsPresent ?? attendance.IsPresent,
            request.IsExcused ?? attendance.IsExcused,
            request.Notes ?? attendance.Notes
        );

        var updatedAttendance = await repository.UpdateAsync(attendance);
        return Results.Ok(ToResponse(updatedAttendance));
    }

    private static async Task<IResult> DeleteAttendance(int id, IAttendanceRepository repository)
    {
        var deleted = await repository.DeleteAsync(id);
        return deleted ? Results.Ok() : Results.NotFound();
    }

    private static AttendanceResponse ToResponse(AttendanceRecord attendance) => new()
    {
        Id = attendance.Id,
        StudentId = attendance.StudentId,
        ClassSectionId = attendance.ClassSectionId,
        Date = attendance.Date,
        IsPresent = attendance.IsPresent,
        IsExcused = attendance.IsExcused,
        Notes = attendance.Notes
    };
}