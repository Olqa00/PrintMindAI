using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Jobs;

namespace PrintMindAI.Application.Jobs.Commands.EditJob;

public sealed record EditJobCommand(Guid Id, JobPlan Plan) : ICommand<PrintJob>;
