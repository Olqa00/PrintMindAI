using Microsoft.EntityFrameworkCore;
using PrintMindAI.Domain.Filaments;
using PrintMindAI.Domain.Jobs;
using PrintMindAI.Domain.Media;
using PrintMindAI.Domain.Pricing;
using PrintMindAI.Domain.Printers;
using PrintMindAI.Domain.Projects;
using PrintMindAI.Infrastructure.Persistence.Configurations;

namespace PrintMindAI.Infrastructure.Persistence;

public sealed class PrintMindDbContext(DbContextOptions<PrintMindDbContext> options)
    : DbContext(options)
{
    public DbSet<CostSnapshot> CostSnapshots => Set<CostSnapshot>();
    public DbSet<ImageAsset> ImageAssets => Set<ImageAsset>();
    public DbSet<ImageVersion> ImageVersions => Set<ImageVersion>();
    public DbSet<PricingRate> PricingRates => Set<PricingRate>();
    public DbSet<FilamentSpool> FilamentSpools => Set<FilamentSpool>();
    public DbSet<Printer> Printers => Set<Printer>();
    public DbSet<PrintJob> PrintJobs => Set<PrintJob>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<Project> Projects => Set<Project>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new CostSnapshotConfiguration());
        modelBuilder.Entity<PricingRate>().HasKey(r => new { r.OwnerId, r.Currency, r.PrinterId });
        modelBuilder.ApplyConfiguration(new FilamentSpoolConfiguration());
        modelBuilder.ApplyConfiguration(new ImageAssetConfiguration());
        modelBuilder.Entity<ImageVersion>().Property(v => v.Id).ValueGeneratedNever();
        modelBuilder.ApplyConfiguration(new PrinterConfiguration());
        modelBuilder.ApplyConfiguration(new PrintJobConfiguration());
        modelBuilder.ApplyConfiguration(new ProjectConfiguration());
        modelBuilder.ApplyConfiguration(new StockMovementConfiguration());
    }
}
