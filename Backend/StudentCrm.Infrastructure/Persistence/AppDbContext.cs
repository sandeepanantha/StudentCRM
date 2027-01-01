using Microsoft.EntityFrameworkCore;
using StudentCrm.Domain.Entities;
using StudentCrm.Application.Interfaces;

namespace StudentCrm.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<Student> Students { get; set; } = null!;
    public DbSet<AcademicYear> AcademicYears { get; set; } = null!;
    public DbSet<GradeLevel> GradeLevels { get; set; } = null!;
    public DbSet<Instructor> Instructors { get; set; } = null!;
    public DbSet<ClassSection> ClassSections { get; set; } = null!;
    public DbSet<Enrollment> Enrollments { get; set; } = null!;
    public DbSet<AttendanceRecord> AttendanceRecords { get; set; } = null!;
    public DbSet<GradeEntry> GradeEntries { get; set; } = null!;
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Booking> Bookings { get; set; } = null!;

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
        _tenantContext = new StudentCrm.Infrastructure.Security.UnresolvedTenantContext();
    }

    public AppDbContext(DbContextOptions<AppDbContext> options, ITenantContext tenantContext)
        : this(options)
    {
        _tenantContext = tenantContext;
    }

    // Exposed for global query filters: EF translates this property access.
    public string? CurrentTenantId => _tenantContext.TenantId;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Tenant-scoped unique constraints (per-tenant, not global).
        modelBuilder.Entity<Student>().HasIndex(s => new { s.TenantId, s.Email }).IsUnique();
        modelBuilder.Entity<Instructor>().HasIndex(i => new { i.TenantId, i.Email }).IsUnique();
        modelBuilder.Entity<User>().HasIndex(u => new { u.TenantId, u.Username }).IsUnique();
        modelBuilder.Entity<User>().HasIndex(u => new { u.TenantId, u.Email }).IsUnique();

        // Global query filters: queries only ever return rows for the current tenant.
        // AcademicYear and GradeLevel are global lookup tables and are intentionally unfiltered.
        modelBuilder.Entity<Student>().HasQueryFilter(s => CurrentTenantId != null && s.TenantId == CurrentTenantId);
        modelBuilder.Entity<Instructor>().HasQueryFilter(i => CurrentTenantId != null && i.TenantId == CurrentTenantId);
        modelBuilder.Entity<ClassSection>().HasQueryFilter(c => CurrentTenantId != null && c.TenantId == CurrentTenantId);
        modelBuilder.Entity<Enrollment>().HasQueryFilter(e => CurrentTenantId != null && e.TenantId == CurrentTenantId);
        modelBuilder.Entity<AttendanceRecord>().HasQueryFilter(a => CurrentTenantId != null && a.TenantId == CurrentTenantId);
        modelBuilder.Entity<GradeEntry>().HasQueryFilter(g => CurrentTenantId != null && g.TenantId == CurrentTenantId);
        modelBuilder.Entity<User>().HasQueryFilter(u => CurrentTenantId != null && u.TenantId == CurrentTenantId);
        modelBuilder.Entity<Booking>().HasQueryFilter(b => CurrentTenantId != null && b.TenantId == CurrentTenantId);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    public override int SaveChanges()
    {
        StampTenantIds();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        StampTenantIds();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void StampTenantIds()
    {
        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.Entity is not IMustHaveTenant tenantEntity) continue;

            if (entry.State == EntityState.Added)
            {
                // System scope (e.g. startup seeding) bypasses stamping; the
                // caller must have set TenantId explicitly via SetTenant.
                if (_tenantContext.IsSystemScope) continue;
                if (!_tenantContext.IsResolved)
                {
                    throw new InvalidOperationException(
                        $"Cannot insert {entry.Entity.GetType().Name} without a resolved TenantId (fail-closed).");
                }
                // Strip/overwrite any pre-populated TenantId: the value from
                // the verified JWT is authoritative, never the payload.
                tenantEntity.TenantId = _tenantContext.TenantId!;
            }
            else if (entry.State is EntityState.Modified or EntityState.Deleted)
            {
                if (_tenantContext.IsSystemScope || !_tenantContext.IsResolved) continue;
                var originalTenantId = entry.GetDatabaseValues()?.GetValue<string>("TenantId");
                if (originalTenantId != _tenantContext.TenantId || tenantEntity.TenantId != _tenantContext.TenantId)
                {
                    throw new InvalidOperationException(
                        $"Security violation: cannot modify/delete {entry.Entity.GetType().Name} " +
                        $"with TenantId '{originalTenantId}' under tenant '{_tenantContext.TenantId}'.");
                }
            }
        }
    }

    private ITenantContext _tenantContext;
}
