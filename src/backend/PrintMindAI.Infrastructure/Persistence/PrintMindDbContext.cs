using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PrintMindAI.Application.AI;
using PrintMindAI.Domain.Doctor;
using PrintMindAI.Domain.Filaments;
using PrintMindAI.Domain.Jobs;
using PrintMindAI.Domain.Listings;
using PrintMindAI.Domain.Media;
using PrintMindAI.Domain.Pricing;
using PrintMindAI.Domain.Printers;
using PrintMindAI.Domain.Projects;
using PrintMindAI.Domain.Publications;
using PrintMindAI.Infrastructure.Persistence.Configurations;

namespace PrintMindAI.Infrastructure.Persistence;

public sealed class PrintMindDbContext(DbContextOptions<PrintMindDbContext> options)
    : DbContext(options)
{
    public DbSet<AiOperation> AiOperations => Set<AiOperation>();
    public DbSet<CostSnapshot> CostSnapshots => Set<CostSnapshot>();
    public DbSet<DiagnosisRevision> DiagnosisRevisions => Set<DiagnosisRevision>();
    public DbSet<ImageAsset> ImageAssets => Set<ImageAsset>();
    public DbSet<ImageVersion> ImageVersions => Set<ImageVersion>();
    public DbSet<ListingDraft> ListingDrafts => Set<ListingDraft>();
    public DbSet<ListingRevision> ListingRevisions => Set<ListingRevision>();
    public DbSet<PricingRate> PricingRates => Set<PricingRate>();
    public DbSet<FilamentSpool> FilamentSpools => Set<FilamentSpool>();
    public DbSet<Printer> Printers => Set<Printer>();
    public DbSet<PrintJob> PrintJobs => Set<PrintJob>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<Project> Projects => Set<Project>();

    public DbSet<PublicationExport> PublicationExports => Set<PublicationExport>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AiOperation>().HasIndex(row => new { row.OwnerId, row.CreatedAtUtc });
        modelBuilder.ApplyConfiguration(new CostSnapshotConfiguration());
        var diagnoses = modelBuilder.Entity<DiagnosisRevision>();
        diagnoses.HasKey(r => new { r.OwnerId, r.CaseId, r.Version });
        diagnoses.Property(r => r.Input).HasColumnType("jsonb").HasConversion(
            value => JsonSerializer.Serialize(value, JsonSerializerOptions.Default),
            json => JsonSerializer.Deserialize<DiagnosisInputData>(json, JsonSerializerOptions.Default)!);
        diagnoses.Property(r => r.Report).HasColumnType("jsonb").HasConversion(
            value => JsonSerializer.Serialize(value, JsonSerializerOptions.Default),
            json => JsonSerializer.Deserialize<DiagnosisReport>(json, JsonSerializerOptions.Default)!);
        var runs = modelBuilder.Entity<EvaluationRecord>();
        runs.HasKey(r => new { r.OwnerId, r.Id });
        runs.HasIndex(r => new { r.OwnerId, r.CreatedAtUtc });
        runs.Property(r => r.Json).HasColumnType("jsonb");
        var exports = modelBuilder.Entity<PublicationExport>();
        exports.HasIndex(e => new { e.OwnerId, e.DraftId, e.CreatedAtUtc });
        exports.Property(e => e.Settings).HasColumnType("jsonb").HasConversion(
            value => JsonSerializer.Serialize(value, JsonSerializerOptions.Default),
            json => JsonSerializer.Deserialize<PublicationSettings>(json, JsonSerializerOptions.Default)!);
        exports.HasOne<ListingRevision>().WithMany().HasForeignKey(e => new { e.DraftId, e.Version })
            .OnDelete(DeleteBehavior.Restrict);
        var drafts = modelBuilder.Entity<ListingDraft>();
        drafts.HasIndex(d => new { d.OwnerId, d.UpdatedAtUtc });
        drafts.Property(d => d.Version).IsConcurrencyToken();
        var revisions = modelBuilder.Entity<ListingRevision>();
        revisions.HasKey(r => new { r.DraftId, r.Version });
        revisions.HasOne<ListingDraft>().WithMany().HasForeignKey(r => r.DraftId).OnDelete(DeleteBehavior.Restrict);
        revisions.Property(r => r.Content).HasColumnType("jsonb").HasConversion(
            value => JsonSerializer.Serialize(value, JsonSerializerOptions.Default),
            json => JsonSerializer.Deserialize<ListingContent>(json, JsonSerializerOptions.Default)!);
        revisions.Property(r => r.Source).HasColumnType("jsonb").HasConversion(
            value => JsonSerializer.Serialize(value, JsonSerializerOptions.Default),
            json => JsonSerializer.Deserialize<ListingSource>(json, JsonSerializerOptions.Default)!);
        modelBuilder.Entity<PricingRate>().HasKey(r => new { r.OwnerId, r.Currency, r.PrinterId });
        modelBuilder.ApplyConfiguration(new FilamentSpoolConfiguration());
        modelBuilder.ApplyConfiguration(new ImageAssetConfiguration());
        var versions = modelBuilder.Entity<ImageVersion>();
        versions.Property(v => v.Id).ValueGeneratedNever();
        versions.Property(v => v.Status).IsConcurrencyToken();
        versions.Property(v => v.Background).HasColumnType("jsonb").HasConversion(
            value => JsonSerializer.Serialize(value, JsonSerializerOptions.Default),
            json => JsonSerializer.Deserialize<BackgroundSettings>(json, JsonSerializerOptions.Default));
        versions.Property(v => v.Recipe).HasColumnType("jsonb").HasConversion(
            value => JsonSerializer.Serialize(value, JsonSerializerOptions.Default),
            json => JsonSerializer.Deserialize<ImageEditRecipe>(json, JsonSerializerOptions.Default));
        modelBuilder.ApplyConfiguration(new PrinterConfiguration());
        modelBuilder.ApplyConfiguration(new PrintJobConfiguration());
        modelBuilder.ApplyConfiguration(new ProjectConfiguration());
        modelBuilder.ApplyConfiguration(new StockMovementConfiguration());
    }
}
