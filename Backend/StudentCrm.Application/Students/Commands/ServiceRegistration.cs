using Microsoft.Extensions.DependencyInjection;

namespace StudentCrm.Application.Students.Commands;

public static class ServiceRegistration
{
    public static void AddStudentsCommands(this IServiceCollection services)
    {
        // Add command handlers here if needed
        // MediatR will automatically register the handlers
    }
}