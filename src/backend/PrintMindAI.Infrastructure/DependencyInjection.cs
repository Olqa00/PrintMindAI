using Microsoft.EntityFrameworkCore;
using PrintMindAI.Application.Printers;
using PrintMindAI.Application.Filaments;
using PrintMindAI.Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.DependencyInjection;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Infrastructure.Identity;
using PrintMindAI.Infrastructure.Persistence;

namespace PrintMindAI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string? connection)
    {
        services.AddScoped<ICurrentUser, LocalCurrentUser>();
        services.AddDbContext<PrintMindDbContext>(options => options.UseNpgsql(connection));
        services.AddScoped<IPrinterRepository, PrinterRepository>();
        services.AddScoped<PrinterService>();
        services.AddScoped<IFilamentRepository, FilamentRepository>();
        services.AddScoped<FilamentService>();
        return services;
    }
}
