using Microsoft.EntityFrameworkCore;
using PrintMindAI.Domain.Filaments;
using PrintMindAI.Domain.Jobs;
using PrintMindAI.Domain.Printers;
using PrintMindAI.Domain.Projects;
using PrintMindAI.Infrastructure.Persistence.Configurations;

namespace PrintMindAI.Infrastructure.Persistence;

public sealed class PrintMindDbContext(DbContextOptions<PrintMindDbContext> options)
    : DbContext(options)
{
    public DbSet<FilamentSpool> FilamentSpools => Set<FilamentSpool>();
    public DbSet<Printer> Printers => Set<Printer>();
    public DbSet<PrintJob> PrintJobs => Set<PrintJob>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<Project> Projects => Set<Project>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new FilamentSpoolConfiguration());
        modelBuilder.ApplyConfiguration(new PrinterConfiguration());
        modelBuilder.ApplyConfiguration(new PrintJobConfiguration());
        modelBuilder.ApplyConfiguration(new ProjectConfiguration());
        modelBuilder.ApplyConfiguration(new StockMovementConfiguration());
    }
}
