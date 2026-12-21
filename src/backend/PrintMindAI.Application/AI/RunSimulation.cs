using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.AI;

public sealed record RunSimulation(AiCapability Capability, AiScenario Scenario) : ICommand<AiOperation>;
