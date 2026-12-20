using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Jobs;

namespace PrintMindAI.Application.Jobs.Commands.StartJob;

public sealed record StartJobCommand(Guid Id) : ICommand<PrintJob>;
