using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Npgsql;
using StudentCrm.Application.Interfaces;

namespace StudentCrm.Infrastructure.Persistence;

// Sets the Postgres session variable used by the RLS policies
// (app.current_tenant) after every connection open. Always set, even when
// unresolved (empty string), so pooled connections never leak a prior
// tenant — fail-closed.
public static class TenantRlsSettings
{
    // Fail-closed: unresolved or blank tenant becomes the empty string,
    // which matches no rows under the RLS policies.
    public static string ResolveTenantId(ITenantContext tenantContext)
        => tenantContext.IsResolved && !string.IsNullOrWhiteSpace(tenantContext.TenantId)
            ? tenantContext.TenantId
            : string.Empty;
}

public class TenantRlsInterceptor : DbConnectionInterceptor
{
    private readonly ITenantContext _tenantContext;

    public TenantRlsInterceptor(ITenantContext tenantContext)
    {
        _tenantContext = tenantContext;
    }

    public override async Task ConnectionOpenedAsync(DbConnection connection, ConnectionEndEventData eventData, CancellationToken cancellationToken)
    {
        var tenantId = ResolveTenantId();
        var command = connection.CreateCommand();
        command.CommandText = "SELECT set_config('app.current_tenant', @tenant, false)";
        command.Parameters.Add(new NpgsqlParameter("@tenant", tenantId));
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public override void ConnectionOpened(DbConnection connection, ConnectionEndEventData eventData)
    {
        var tenantId = ResolveTenantId();
        var command = connection.CreateCommand();
        command.CommandText = "SELECT set_config('app.current_tenant', @tenant, false)";
        command.Parameters.Add(new NpgsqlParameter("@tenant", tenantId));
        command.ExecuteNonQuery();
    }

    private string ResolveTenantId() => TenantRlsSettings.ResolveTenantId(_tenantContext);
}
