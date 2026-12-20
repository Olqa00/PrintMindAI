using Microsoft.Extensions.DependencyInjection;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.Filaments;
using PrintMindAI.Application.Filaments.Queries.GetSpoolById;
using PrintMindAI.Application.Filaments.Queries.GetSpools;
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
        services.AddScoped<IQueryHandler<GetSpoolByIdQuery, SpoolView?>, GetSpoolByIdQueryHandler>();
        services.AddScoped<IQueryHandler<GetSpoolsQuery, SpoolInventory>, GetSpoolsQueryHandler>();
        return services;
    }
}
