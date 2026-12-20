using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrintMindAI.Domain.Printers;

namespace PrintMindAI.Infrastructure.Persistence.Configurations;

internal sealed class PrinterConfiguration : IEntityTypeConfiguration<Printer>
{
    public void Configure(EntityTypeBuilder<Printer> builder)
    {
        builder.ToTable("Printers", table =>
        {
            table.HasCheckConstraint("CK_Printer_Volume", """
                                                          "WidthMm" > 0 AND "DepthMm" > 0 AND "HeightMm" > 0
                                                          """);
            table.HasCheckConstraint("CK_Printer_Power", "\"DefaultPowerWatts\" > 0");
        });
        builder.Property(p => p.Id).ValueGeneratedNever();
        builder.Ignore(p => p.IsArchived);
        builder.Property(p => p.ArchivedAtUtc).IsConcurrencyToken();
        builder.HasIndex(p => new { p.OwnerId, p.ArchivedAtUtc });
        builder.OwnsOne(p => p.BuildVolume, volume =>
        {
            volume.Property(v => v.WidthMm).HasColumnName("WidthMm");
            volume.Property(v => v.DepthMm).HasColumnName("DepthMm");
            volume.Property(v => v.HeightMm).HasColumnName("HeightMm");
        });
        builder.Navigation(p => p.BuildVolume).IsRequired();
    }
}
