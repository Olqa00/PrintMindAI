using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Filaments;
using PrintMindAI.Application.Printers;
using PrintMindAI.Application.Projects;
using PrintMindAI.Infrastructure.Identity;
using PrintMindAI.Infrastructure.Persistence;
using PrintMindAI.Infrastructure.Persistence.Repositories;

namespace PrintMindAI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string? connection)
    {
        services.AddScoped<ICurrentUser, LocalCurrentUser>();
        services.AddDbContext<PrintMindDbContext>(options => options.UseNpgsql(connection));
        services.AddScoped<IFilamentRepository, FilamentRepository>();
        services.AddScoped<IFilamentService, FilamentService>();
        services.AddScoped<IPrinterRepository, PrinterRepository>();
        services.AddScoped<IPrinterService, PrinterService>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IProjectService, ProjectService>();
        return services;
    }
}
