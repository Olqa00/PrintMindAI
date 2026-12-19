using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PrintMindAI.Infrastructure.Persistence;

namespace PrintMindAI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string? connection)
    {
        services.AddDbContext<PrintMindDbContext>(options => options.UseNpgsql(connection));
        return services;
    }
}
