using System.Text;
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
builder.Services.AddScoped<IUserRepository, StudentCrm.Infrastructure.Repositories.UserRepository>();
builder.Services.AddSingleton<IPasswordHasher, StudentCrm.Infrastructure.Security.PasswordHasher>();

// JWT authentication. Configure Jwt:Secret (>= 32 bytes) in appsettings / environment;
// a dev-only fallback is used in Development so `dotnet run` works out of the box.
var jwtSecret = builder.Configuration["Jwt:Secret"];
if (string.IsNullOrWhiteSpace(jwtSecret) && builder.Environment.IsDevelopment())
{
    jwtSecret = "dev-only-jwt-secret-change-me-please-32+";
}
if (string.IsNullOrWhiteSpace(jwtSecret))
    throw new InvalidOperationException("Jwt:Secret must be configured (at least 32 bytes).");
builder.Services.AddSingleton<ITokenService>(new StudentCrm.Infrastructure.Security.JwtTokenService(
    jwtSecret,
    expiresMinutes: builder.Configuration.GetValue<int>("Jwt:ExpiresMinutes", 60),
    issuer: builder.Configuration["Jwt:Issuer"] ?? "StudentCrm",
    audience: builder.Configuration["Jwt:Audience"] ?? "StudentCrm"));

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "StudentCrm",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "StudentCrm",
            // Without this, JwtBearer cannot validate tokens signed by
            // JwtTokenService: it returns 401 "The signature key was not found".
            IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSecret)),
            ValidateIssuerSigningKey = true,
            RequireExpirationTime = true,
            ClockSkew = TimeSpan.FromMinutes(5)
        };
        options.RequireHttpsMetadata = builder.Environment.IsProduction();
    });
builder.Services.AddAuthorization();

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

// Seed sample login accounts (development only — change these passwords).
// Idempotent: skips accounts whose username already exists.
SeedSampleUsers(dbContext, scope.ServiceProvider.GetRequiredService<IPasswordHasher>());

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// Sample users — credentials are documented in README.md. Passwords are
// hashed at seed time (PBKDF2-SHA256); never stored in plain text.
static void SeedSampleUsers(StudentCrm.Infrastructure.Persistence.AppDbContext dbContext, IPasswordHasher passwordHasher)
{
    var sampleUsers = new[]
    {
        ("admin", "admin@studentcrm.local", "Admin", "User", "Admin123!", UserRole.Admin),
        ("sarah.mitchell", "sarah.mitchell@school.test", "Sarah", "Mitchell", "Password123!", UserRole.Instructor),
        ("alice.johnson", "alice.johnson@student.test", "Alice", "Johnson", "Password123!", UserRole.Student)
    };
    foreach (var (username, email, firstName, lastName, password, role) in sampleUsers)
    {
        if (dbContext.Users.Any(u => u.Username == username))
            continue;
        dbContext.Users.Add(new User(username, email, firstName, lastName,
            passwordHasher.Hash(password), role));
    }
    dbContext.SaveChanges();
}
