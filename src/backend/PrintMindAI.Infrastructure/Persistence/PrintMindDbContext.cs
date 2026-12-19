using Microsoft.EntityFrameworkCore;
using PrintMindAI.Domain.Printers;
using PrintMindAI.Infrastructure.Persistence.Configurations;

namespace PrintMindAI.Infrastructure.Persistence;

public sealed class PrintMindDbContext(DbContextOptions<PrintMindDbContext> options)
    : DbContext(options)
{
    public DbSet<Printer> Printers => Set<Printer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfiguration(new PrinterConfiguration());
}
