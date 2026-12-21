using Microsoft.EntityFrameworkCore;
using StudentCrm.Application.Interfaces;
using StudentCrm.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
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

var app = builder.Build();

// Auto-create the schema on startup (no manual migrations).
using var scope = app.Services.CreateScope();
var dbContext = scope.ServiceProvider.GetRequiredService<StudentCrm.Infrastructure.Persistence.AppDbContext>();
dbContext.Database.EnsureCreated();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.MapInstructorEndpoints();
app.MapClassEndpoints();
app.MapAttendanceEndpoints();
app.MapGradeEndpoints();
app.MapStudentPromotionEndpoints();

app.Run();
