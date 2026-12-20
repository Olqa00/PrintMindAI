using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrintMindAI.Domain.Filaments;
using PrintMindAI.Domain.Jobs;

namespace PrintMindAI.Infrastructure.Persistence.Configurations;

internal sealed class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.ToTable("StockMovements");
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.HasIndex(x => new { x.OwnerId, x.SpoolId, x.CreatedAtUtc });
        builder.HasIndex(x => new { x.JobId, x.SpoolId }).IsUnique();
        builder.HasOne<FilamentSpool>().WithMany().HasForeignKey(x => x.SpoolId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<PrintJob>().WithMany().HasForeignKey(x => x.JobId).OnDelete(DeleteBehavior.Restrict);
    }
}
