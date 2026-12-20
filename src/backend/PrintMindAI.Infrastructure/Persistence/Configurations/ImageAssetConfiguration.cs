using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrintMindAI.Domain.Jobs;
using PrintMindAI.Domain.Media;
using PrintMindAI.Domain.Projects;

namespace PrintMindAI.Infrastructure.Persistence.Configurations;

internal sealed class ImageAssetConfiguration : IEntityTypeConfiguration<ImageAsset>
{
    public void Configure(EntityTypeBuilder<ImageAsset> builder)
    {
        builder.HasIndex(x => new { x.OwnerId, x.TrashedAtUtc, x.ProjectId });
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Name).HasMaxLength(200);
        builder.Property<uint>("Version").IsRowVersion();
        builder.HasOne<Project>().WithMany().HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<PrintJob>().WithMany().HasForeignKey(x => x.JobId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(x => x.Versions).WithOne().HasForeignKey(v => v.AssetId).OnDelete(DeleteBehavior.Cascade);
    }
}
