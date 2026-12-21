using PrintMindAI.Application.AI;

namespace PrintMindAI.Infrastructure.AI;

internal sealed class SimulationFactory : ISimulationFactory
{
    public IPrintDiagnostician Diagnosis(AiScenario scenario) => new Simulation(scenario);

    public IListingGenerator Listing(AiScenario scenario) => new Simulation(scenario);
}
