using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Jobs;

namespace PrintMindAI.Application.Jobs.Commands.FinalizeJob;

public sealed record FinalizeJobCommand(Guid Id, JobResult Result) : ICommand<PrintJob>;
