using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrintMindAI.Domain.Jobs;
using PrintMindAI.Domain.Printers;
using PrintMindAI.Domain.Projects;

namespace PrintMindAI.Infrastructure.Persistence.Configurations;

internal sealed class PrintJobConfiguration : IEntityTypeConfiguration<PrintJob>
{
    public void Configure(EntityTypeBuilder<PrintJob> builder)
    {
        builder.ToTable("PrintJobs");
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.HasIndex(x => new { x.OwnerId, x.ProjectId });
        builder.HasOne<Printer>().WithMany().HasForeignKey(x => x.PrinterId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Project>().WithMany().HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(x => x.Plan).HasColumnType("jsonb").HasConversion(
            value => JsonSerializer.Serialize(value, JsonSerializerOptions.Default),
            json => JsonSerializer.Deserialize<JobPlan>(json, JsonSerializerOptions.Default)!);
        builder.Property(x => x.Result).HasColumnType("jsonb").HasConversion(
            value => JsonSerializer.Serialize(value, JsonSerializerOptions.Default),
            json => JsonSerializer.Deserialize<JobResult>(json, JsonSerializerOptions.Default));
        builder.Property(x => x.Status).HasConversion<string>();
    }
}
