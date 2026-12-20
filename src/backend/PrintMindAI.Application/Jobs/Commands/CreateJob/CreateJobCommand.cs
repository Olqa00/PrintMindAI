using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Jobs;

namespace PrintMindAI.Application.Jobs.Commands.CreateJob;

public sealed record CreateJobCommand(JobPlan Plan) : ICommand<PrintJob>;
