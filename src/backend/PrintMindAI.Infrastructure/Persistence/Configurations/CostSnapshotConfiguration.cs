using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrintMindAI.Domain.Pricing;

namespace PrintMindAI.Infrastructure.Persistence.Configurations;

internal sealed class CostSnapshotConfiguration : IEntityTypeConfiguration<CostSnapshot>
{
    public void Configure(EntityTypeBuilder<CostSnapshot> builder)
    {
        builder.HasIndex(x => new { x.OwnerId, x.CreatedAtUtc });
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Input).HasColumnType("jsonb").HasConversion(
            value => JsonSerializer.Serialize(value, JsonSerializerOptions.Default),
            json => JsonSerializer.Deserialize<CostInput>(json, JsonSerializerOptions.Default)!);
        builder.Property(x => x.Result).HasColumnType("jsonb").HasConversion(
            value => JsonSerializer.Serialize(value, JsonSerializerOptions.Default),
            json => JsonSerializer.Deserialize<CostResult>(json, JsonSerializerOptions.Default)!);
    }
}
