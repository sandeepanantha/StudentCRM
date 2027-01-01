using Microsoft.EntityFrameworkCore;
using StudentCrm.Infrastructure.Persistence;
using Testcontainers.PostgreSql;

namespace StudentCrm.Infrastructure.IntegrationTests;

/// <summary>
/// Boots a single throwaway PostgreSQL container for the whole integration-test
/// assembly and creates the EF Core schema once against it.
///
/// This is what lets the suite assert real relational behavior (UNIQUE index
/// violations, foreign-key violations) that the EF Core InMemory provider used by
/// Infrastructure.Tests cannot enforce.
///
/// Lifecycle: MSTest has no built-in fixture abstraction, so the container is started
/// from <see cref="ConstraintEnforcementTests"/>'s [AssemblyInitialize] hook and torn
/// down from its [AssemblyCleanup] hook. The start is guarded by a semaphore + flag so
/// it is idempotent even if several test classes call into it; the stop happens exactly
/// once, at the end of the assembly, so no test class can accidentally tear down a
/// container another class is still using.
/// </summary>
public static class PostgresFixture
{
    private static readonly SemaphoreSlim Gate = new(1, 1);
    private static PostgreSqlContainer? _container;
    private static string _connectionString = null!;

    /// <summary>
    /// Starts the PostgreSQL container (once) and ensures the EF Core schema exists.
    /// Safe to call from multiple test classes; only the first call does any work.
    /// </summary>
    public static async Task EnsureStartedAsync()
    {
        await Gate.WaitAsync();
        try
        {
            if (_container is not null)
                return;

            // Reuse the locally-cached postgres:17-alpine image so the suite does not
            // need to pull anything from a registry on every run. The image is passed
            // via the constructor (the parameterless PostgreSqlBuilder() ctor is
            // obsolete in Testcontainers 4.x).
            _container = new PostgreSqlBuilder("postgres:17-alpine")
                .WithUsername("app")
                .WithPassword("test")
                .WithDatabase("appdb")
                .Build();

            await _container.StartAsync();
            _connectionString = _container.GetConnectionString();

            // Create the schema once against the real database. EnsureCreated is the
            // same strategy StudentCrm.Api uses at startup (see Program.cs).
            await using var db = CreateContext();
            await db.Database.EnsureCreatedAsync();
        }
        finally
        {
            Gate.Release();
        }
    }

    /// <summary>
    /// Stops and removes the container. Idempotent; invoked once from the assembly
    /// cleanup hook.
    /// </summary>
    public static async Task StopAsync()
    {
        await Gate.WaitAsync();
        try
        {
            if (_container is null)
                return;

            await _container.DisposeAsync();
            _container = null;
        }
        finally
        {
            Gate.Release();
        }
    }

    /// <summary>
    /// Creates a fresh <see cref="AppDbContext"/> wired to the running container.
    /// Must be called after <see cref="EnsureStartedAsync"/>.
    /// </summary>
    public static AppDbContext CreateContext()
    {
        if (_container is null)
            throw new InvalidOperationException(
                $"{nameof(PostgresFixture)} has not been started. Call {nameof(EnsureStartedAsync)} first.");

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_connectionString)
            .Options;

        return new AppDbContext(options);
    }

    /// <summary>Creates a context with a resolved tenant (query filters + stamping active).</summary>
    public static (AppDbContext Db, StudentCrm.Infrastructure.Security.TenantContext Tenant) CreateContextForTenant(string tenantId)
    {
        var tenant = new StudentCrm.Infrastructure.Security.TenantContext();
        tenant.SetTenant(tenantId);
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_connectionString)
            .Options;
        return (new AppDbContext(options, tenant), tenant);
    }
}