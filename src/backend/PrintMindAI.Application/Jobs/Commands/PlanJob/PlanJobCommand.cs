using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Jobs;

namespace PrintMindAI.Application.Jobs.Commands.PlanJob;

public sealed record PlanJobCommand(Guid Id) : ICommand<PrintJob>;
