using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace StudentCrm.Infrastructure.Persistence;

/// <summary>
/// Design-time factory so EF tools (<c>dotnet ef migrations add</c>,
/// <c>dotnet ef database update</c>) can activate <see cref="AppDbContext"/>
/// without the API's DI container. Uses the same connection string as the API
/// (env <c>DefaultConnection</c>, falling back to the local dev default).
/// </summary>
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("DefaultConnection")
            ?? "Host=localhost;Port=5432;Database=studentcrm;Username=postgres;Password=postgres;";
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseNpgsql(connectionString);
        return new AppDbContext(optionsBuilder.Options);
    }
}
