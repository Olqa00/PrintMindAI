using Microsoft.Extensions.DependencyInjection;
using PrintMindAI.Application.Filaments;
using PrintMindAI.Application.Printers;
using PrintMindAI.Application.Projects;

namespace PrintMindAI.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IFilamentService, FilamentService>();
        services.AddScoped<IPrinterService, PrinterService>();
        services.AddScoped<IProjectService, ProjectService>();
        return services;
    }
}
