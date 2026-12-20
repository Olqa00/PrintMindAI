using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Jobs;

namespace PrintMindAI.Application.Jobs.Queries.GetJobs;

public sealed record GetJobsQuery(Guid? ProjectId, Guid? JobId) : IQuery<PrintJob[]>;
