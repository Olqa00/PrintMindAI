using Microsoft.Extensions.DependencyInjection;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.Filaments;
using PrintMindAI.Application.Filaments.Commands.ArchiveSpool;
using PrintMindAI.Application.Filaments.Commands.CreateSpool;
using PrintMindAI.Application.Filaments.Commands.UpdateSpool;
using PrintMindAI.Application.Filaments.Queries.GetSpoolById;
using PrintMindAI.Application.Filaments.Queries.GetSpools;
using PrintMindAI.Application.Printers;
using PrintMindAI.Application.Projects;

namespace PrintMindAI.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICommandHandler<ArchiveSpoolCommand, bool>, ArchiveSpoolCommandHandler>();
        services.AddScoped<ICommandHandler<CreateSpoolCommand, SpoolView>, CreateSpoolCommandHandler>();
        services.AddScoped<ICommandHandler<UpdateSpoolCommand, SpoolView?>, UpdateSpoolCommandHandler>();
        services.AddScoped<IPrinterService, PrinterService>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<IQueryHandler<GetSpoolByIdQuery, SpoolView?>, GetSpoolByIdQueryHandler>();
        services.AddScoped<IQueryHandler<GetSpoolsQuery, SpoolInventory>, GetSpoolsQueryHandler>();
        return services;
    }
}
