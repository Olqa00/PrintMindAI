using Microsoft.EntityFrameworkCore;

namespace PrintMindAI.Infrastructure.Persistence;

public sealed class PrintMindDbContext(DbContextOptions<PrintMindDbContext> options)
    : DbContext(options)
{
}
