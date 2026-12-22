using Microsoft.EntityFrameworkCore;
using StudentCrm.Application.Interfaces;
using StudentCrm.Domain.Entities;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.Configure<Microsoft.AspNetCore.Routing.RouteOptions>(options =>
    options.ConstraintMap.Add("DateOnly", typeof(StudentCrm.Api.Routing.DateOnlyRouteConstraint)));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Persistence: register the AppDbContext (Postgres via ConnectionStrings:DefaultConnection)
// and wire the repositories.
builder.Services.AddDbContext<StudentCrm.Infrastructure.Persistence.AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IStudentRepository, StudentCrm.Infrastructure.Repositories.StudentRepository>();
builder.Services.AddScoped<IInstructorRepository, StudentCrm.Infrastructure.Repositories.InstructorRepository>();
builder.Services.AddScoped<IClassSectionRepository, StudentCrm.Infrastructure.Repositories.ClassSectionRepository>();
builder.Services.AddScoped<IAttendanceRepository, StudentCrm.Infrastructure.Repositories.AttendanceRepository>();
builder.Services.AddScoped<IGradeEntryRepository, StudentCrm.Infrastructure.Repositories.GradeEntryRepository>();
builder.Services.AddScoped<IEnrollmentRepository, StudentCrm.Infrastructure.Repositories.EnrollmentRepository>();

var app = builder.Build();

// Auto-create the schema on startup (no manual migrations).
using var scope = app.Services.CreateScope();
var dbContext = scope.ServiceProvider.GetRequiredService<StudentCrm.Infrastructure.Persistence.AppDbContext>();
dbContext.Database.EnsureCreated();

// Seed lookup data (AcademicYears / GradeLevels) required as foreign keys by ClassSections.
// Idempotent: only inserts when the tables are empty.
if (!dbContext.AcademicYears.Any())
{
    var year2025 = new AcademicYear("2025-2026", new DateOnly(2025, 8, 15), new DateOnly(2026, 6, 15));
    year2025.Update("2025-2026", new DateOnly(2025, 8, 15), new DateOnly(2026, 6, 15), true);
    dbContext.AcademicYears.Add(year2025);

    var year2026 = new AcademicYear("2026-2027", new DateOnly(2026, 8, 15), new DateOnly(2027, 6, 15));
    year2026.Update("2026-2027", new DateOnly(2026, 8, 15), new DateOnly(2027, 6, 15), true);
    dbContext.AcademicYears.Add(year2026);
}

if (!dbContext.GradeLevels.Any())
{
    for (var i = 1; i <= 12; i++)
    {
        dbContext.GradeLevels.Add(new GradeLevel($"Grade {i}", i, $"Grade {i} level"));
    }
}

dbContext.SaveChanges();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
