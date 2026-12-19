using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrintMindAI.Domain.Projects;

namespace PrintMindAI.Infrastructure.Persistence.Configurations;

internal sealed class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("Projects");
        builder.Property(p => p.Id).ValueGeneratedNever();
        builder.Property(p => p.Title).HasMaxLength(160);
        builder.Property(p => p.Description).HasMaxLength(4000);
        builder.Property(p => p.Author).HasMaxLength(160);
        builder.Property(p => p.License).HasMaxLength(200);
        builder.Property(p => p.Status).HasConversion<string>();
        builder.Property(p => p.Design).HasConversion<string>();
        builder.Property(p => p.Source).HasConversion<string>();
        builder.Property(p => p.ArchivedAtUtc).IsConcurrencyToken();
        builder.HasIndex(p => new { p.OwnerId, p.ArchivedAtUtc });
    }
}
