using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Jobs;

namespace PrintMindAI.Application.Jobs.Queries.GetJobs;

public sealed class GetJobsQueryHandler(
    ICurrentUser user,
    IJobReader reader,
    ILogger<GetJobsQueryHandler> logger) : IQueryHandler<GetJobsQuery, PrintJob[]>
{
    public async Task<PrintJob[]> HandleAsync(GetJobsQuery query, CancellationToken token)
    {
        var result = await reader.JobsAsync(user.UserId, query.ProjectId, query.JobId, token);
        logger.LogDebug("Read {Count} records for GetJobs", result.Length);
        return result;
    }
}
