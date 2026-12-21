namespace PrintMindAI.Application.AI;

public interface ISimulationFactory
{
    IListingGenerator Listing(AiScenario scenario);
    IPrintDiagnostician Diagnosis(AiScenario scenario);
}
