using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrintMindAI.Domain.Filaments;

namespace PrintMindAI.Infrastructure.Persistence.Configurations;

internal sealed class FilamentSpoolConfiguration : IEntityTypeConfiguration<FilamentSpool>
{
    public void Configure(EntityTypeBuilder<FilamentSpool> builder)
    {
        builder.ToTable("FilamentSpools", table =>
        {
            table.HasCheckConstraint("CK_Spool_Weight", """
                                                        "InitialWeightGrams" > 0 AND "RemainingWeightGrams" BETWEEN 0 AND "InitialWeightGrams"
                                                        """);
            table.HasCheckConstraint("CK_Spool_Threshold", """
                                                           "LowStockThresholdGrams" BETWEEN 0 AND "InitialWeightGrams"
                                                           """);
            table.HasCheckConstraint("CK_Spool_Price", """
                                                       "PurchasePrice" >= 0 AND "PurchasePrice" = round("PurchasePrice", 2)
                                                       """);
            table.HasCheckConstraint("CK_Spool_Currency", """
                                                          "Currency" IN ('PLN', 'EUR', 'USD')
                                                          """);
        });
        builder.Property(s => s.Id).ValueGeneratedNever();
        builder.Property(s => s.ArchivedAtUtc).IsConcurrencyToken();
        builder.Property(s => s.InitialWeightGrams);
        builder.Property(s => s.RemainingWeightGrams);
        builder.HasIndex(s => new { s.OwnerId, s.ArchivedAtUtc });
    }
}
