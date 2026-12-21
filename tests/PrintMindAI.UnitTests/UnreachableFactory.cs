using PrintMindAI.Application.AI;

namespace PrintMindAI.UnitTests;

internal sealed class UnreachableFactory : ISimulationFactory
{
    public IPrintDiagnostician Diagnosis(AiScenario scenario) => throw new AssertFailedException();

    public IListingGenerator Listing(AiScenario scenario) => throw new AssertFailedException();
}
