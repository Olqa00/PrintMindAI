using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.AI;
using PrintMindAI.Application.Dashboard;
using PrintMindAI.Application.Doctor;
using PrintMindAI.Application.Evaluations;
using PrintMindAI.Application.Filaments;
using PrintMindAI.Application.Filaments.Queries;
using PrintMindAI.Application.Jobs;
using PrintMindAI.Application.Listings;
using PrintMindAI.Application.Media;
using PrintMindAI.Application.Pricing;
using PrintMindAI.Application.Printers;
using PrintMindAI.Application.Printers.Queries;
using PrintMindAI.Application.Projects;
using PrintMindAI.Application.Projects.Queries;
using PrintMindAI.Application.Publications;
using PrintMindAI.Infrastructure.AI;
using PrintMindAI.Infrastructure.Identity;
using PrintMindAI.Infrastructure.Media;
using PrintMindAI.Infrastructure.Persistence;
using PrintMindAI.Infrastructure.Persistence.Queries;
using PrintMindAI.Infrastructure.Persistence.Repositories;
using PrintMindAI.Infrastructure.Publications;

namespace PrintMindAI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddImageStorage(this IServiceCollection services, string root, ImageLimits limits)
    {
        services.AddSingleton(limits);
        services.AddSingleton<IBackgroundCompositor, SkiaBackgroundCompositor>();
        services.AddSingleton<IImageStorage>(_ => new LocalImageStorage(root));
        services.AddSingleton<IImageEditor, SkiaImageEditor>();
        services.AddSingleton<IImageProcessor, SkiaImageProcessor>();
        services.AddScoped<IImageRepository, ImageRepository>();
        return services;
    }

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string? connection)
    {
        services.AddSingleton<ISimulationFactory, SimulationFactory>();
        services.AddSingleton<IListingGenerator>(new Simulation());
        services.AddSingleton<IPrintDiagnostician>(new Simulation());
        services.AddScoped<IAiHistory, AiHistory>();
        services.AddScoped<ICurrentUser, LocalCurrentUser>();
        services.AddDbContext<PrintMindDbContext>(options => options.UseNpgsql(connection));
        services.AddScoped<IDashboardReader, DashboardReader>();
        services.AddScoped<IDiagnosisRepository, DiagnosisRepository>();
        services.AddScoped<IEvaluationHistory, EvaluationHistory>();
        services.AddScoped<IFilamentRepository, FilamentRepository>();
        services.AddScoped<IJobReader, JobReader>();
        services.AddScoped<IJobRepository, JobRepository>();
        services.AddScoped<IListingRepository, ListingRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IPricingRepository, PricingRepository>();
        services.AddScoped<IPrinterReader, PrinterReader>();
        services.AddScoped<IPrinterRepository, PrinterRepository>();
        services.AddScoped<IProjectReader, ProjectReader>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IPublicationHistory, PublicationHistory>();
        services.AddScoped<IPublicationWriter, PublicationWriter>();
        services.AddScoped<ISpoolReader, SpoolReader>();
        return services;
    }
}
