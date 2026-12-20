using System.Text.Json.Serialization;
using PrintMindAI.Domain.Jobs;

namespace PrintMindAI.Api.Contracts.Jobs;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record JobRequest(Guid ProjectId, Guid PrinterId, int Copies, int EstimatedMinutes,
    EstimateRequest[] Materials, string? Notes)
{
    public JobPlan ToPlan()
    {
        if (Materials.Any(m => m == null))
        {
            throw new ArgumentException("Missing estimate.");
        }

        return new JobPlan(ProjectId, PrinterId, Copies, EstimatedMinutes,
            Materials.Select(m => new MaterialEstimate(m.SpoolId, m.EstimatedGrams)).ToArray(), Notes);
    }
}
