using System.Text;
using Microsoft.AspNetCore.Http;
using StudentCrm.Api.Middleware;
using Microsoft.EntityFrameworkCore;
using StudentCrm.Infrastructure.Security;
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
builder.Services.AddDbContext<StudentCrm.Infrastructure.Persistence.AppDbContext>((sp, _) =>
    new StudentCrm.Infrastructure.Persistence.AppDbContext(
        new Microsoft.EntityFrameworkCore.DbContextOptionsBuilder<StudentCrm.Infrastructure.Persistence.AppDbContext>()
            .UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
            .AddInterceptors(new StudentCrm.Infrastructure.Persistence.TenantRlsInterceptor(sp.GetRequiredService<ITenantContext>()))
            .Options,
        sp.GetRequiredService<ITenantContext>()));

builder.Services.AddScoped<IStudentRepository, StudentCrm.Infrastructure.Repositories.StudentRepository>();
builder.Services.AddScoped<IInstructorRepository, StudentCrm.Infrastructure.Repositories.InstructorRepository>();
builder.Services.AddScoped<IClassSectionRepository, StudentCrm.Infrastructure.Repositories.ClassSectionRepository>();
builder.Services.AddScoped<IAttendanceRepository, StudentCrm.Infrastructure.Repositories.AttendanceRepository>();
builder.Services.AddScoped<IGradeEntryRepository, StudentCrm.Infrastructure.Repositories.GradeEntryRepository>();
builder.Services.AddScoped<IEnrollmentRepository, StudentCrm.Infrastructure.Repositories.EnrollmentRepository>();
builder.Services.AddScoped<IUserRepository, StudentCrm.Infrastructure.Repositories.UserRepository>();
builder.Services.AddScoped<IEnrollmentService, StudentCrm.Infrastructure.Services.EnrollmentService>();
builder.Services.AddSingleton<IPasswordHasher, StudentCrm.Infrastructure.Security.PasswordHasher>();
builder.Services.AddScoped<ITenantContext, TenantContext>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ITenantProvider, StudentCrm.Api.Security.HttpTenantProvider>();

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

// Auth0 JWT bearer (primary, zero-trust tenant source). When Auth0:Domain /
// Auth0:Audience are configured, Auth0 tokens are validated against the
// tenant's OpenID Connect discovery document (issuer + audience + signature).
// The local HMAC "Bearer" scheme is retained for AuthController login/register
// until Auth0 replaces local accounts.
var auth0Domain = builder.Configuration["Auth0:Domain"]?.TrimEnd('/');
var auth0Audience = builder.Configuration["Auth0:Audience"];
var auth0Configured = !string.IsNullOrWhiteSpace(auth0Domain) && !string.IsNullOrWhiteSpace(auth0Audience);

var authentication = builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = auth0Configured ? "Auth0" : "Bearer";
    options.DefaultChallengeScheme = auth0Configured ? "Auth0" : "Bearer";
});
if (auth0Configured)
{
    authentication.AddJwtBearer("Auth0", options =>
    {
        options.Authority = $"https://{auth0Domain}/";
        options.Audience = auth0Audience;
        options.RequireHttpsMetadata = builder.Environment.IsProduction();
    });
}
authentication.AddJwtBearer("Bearer", options =>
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

// Authorization policies: roles and permissions injected by the Auth0
// Post-Login Action (Auth0Claims.Roles / Auth0Claims.Permissions).
// FallbackPolicy makes authentication required by default; anonymous
// endpoints must opt out explicitly with [AllowAnonymous].
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
    options.AddPolicy("RequireAuth", p => p.RequireAuthenticatedUser());
    options.AddPolicy("TenantAdmin", p => p.RequireAuthenticatedUser()
        .RequireClaim(StudentCrm.Infrastructure.Security.Auth0Claims.Roles, "TenantAdmin"));
    options.AddPolicy("TenantMember", p => p.RequireAuthenticatedUser()
        .RequireClaim(StudentCrm.Infrastructure.Security.Auth0Claims.Roles, "TenantMember", "TenantAdmin"));
    options.AddPolicy("Permission:read:records", p => p.RequireAuthenticatedUser()
        .RequireClaim(StudentCrm.Infrastructure.Security.Auth0Claims.Permissions, "read:records"));
    options.AddPolicy("Permission:write:records", p => p.RequireAuthenticatedUser()
        .RequireClaim(StudentCrm.Infrastructure.Security.Auth0Claims.Permissions, "write:records"));
});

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
// Idempotent: skips accounts whose username already exists. Run under a
// resolved "system" tenant so AppDbContext's fail-closed guard stamps
// seed users instead of rejecting the writes.
var seedTenantContext = scope.ServiceProvider.GetRequiredService<ITenantContext>();
seedTenantContext.SetTenant("system");
try
{
    SeedSampleUsers(dbContext, scope.ServiceProvider.GetRequiredService<IPasswordHasher>());
}
finally
{
    seedTenantContext.Reset();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Register audit logging middleware before authentication
app.UseMiddleware<AuditLoggingMiddleware>();

app.UseAuthentication();
app.UseMiddleware<TenantContextMiddleware>();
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
