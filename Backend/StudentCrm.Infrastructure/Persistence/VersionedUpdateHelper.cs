using Microsoft.EntityFrameworkCore;
using StudentCrm.Domain.Entities;
using StudentCrm.Domain.Exceptions;

namespace StudentCrm.Infrastructure.Persistence;

/// <summary>Shared optimistic-concurrency save for <see cref="IVersionedEntity"/> rows.
/// Rejects stale writes before saving (fresh snapshot check, tenant-filtered via
/// the DbSet query), then saves with the concurrency token guarded by
/// OriginalValues so a race between check and save surfaces as
/// DbUpdateConcurrencyException, translated to ConcurrencyConflictException.
/// No pessimistic row locks are used.</summary>
public static class VersionedUpdateHelper
{
    public static async Task SaveAsync<T>(AppDbContext context, T entity, long expectedVersion,
        Func<Task<T?>> loadCurrent, string entityType, object entityId,
        CancellationToken cancellationToken = default)
        where T : class, IVersionedEntity
    {
        var current = await loadCurrent();
        if (current is null)
            throw new InvalidOperationException($"{entityType} {entityId} was not found.");
        if (current.Version != expectedVersion)
            throw new ConcurrencyConflictException(entityType, entityId, expectedVersion, current.Version);

        var entry = context.Entry(entity);
        if (entry.State == EntityState.Detached)
            entry.State = EntityState.Modified;
        entry.Property("Version").OriginalValue = expectedVersion;
        entity.Version = expectedVersion + 1;
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            var fresh = await loadCurrent();
            throw new ConcurrencyConflictException(entityType, entityId, expectedVersion,
                fresh?.Version ?? expectedVersion);
        }
    }
}
