using Microsoft.EntityFrameworkCore;
using PrintMindAI.Domain.Filaments;
using PrintMindAI.Domain.Printers;
using PrintMindAI.Domain.Projects;
using PrintMindAI.Infrastructure.Persistence.Configurations;

namespace PrintMindAI.Infrastructure.Persistence;

public sealed class PrintMindDbContext(DbContextOptions<PrintMindDbContext> options)
    : DbContext(options)
{
    public DbSet<Printer> Printers => Set<Printer>();

    public DbSet<Project> Projects => Set<Project>();
    public DbSet<FilamentSpool> FilamentSpools => Set<FilamentSpool>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new PrinterConfiguration());
        modelBuilder.ApplyConfiguration(new ProjectConfiguration());
        modelBuilder.ApplyConfiguration(new FilamentSpoolConfiguration());
    }
}
