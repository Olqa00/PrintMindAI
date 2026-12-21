namespace PrintMindAI.Application.AI;

public sealed class SimulationRunner(ISimulationFactory factory)
{
    public async Task<AiStatus> RunAsync(AiCapability capability, AiScenario scenario, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(token);
        deadline.CancelAfter(TimeSpan.FromMilliseconds(500));
        try
        {
            return capability switch
            {
                AiCapability.Diagnosis => (await factory.Diagnosis(scenario)
                    .DiagnoseAsync(new(null, null, null, "Synthetic sample"), deadline.Token)).Status,
                AiCapability.Listing => (await factory.Listing(scenario)
                    .GenerateAsync(new("Synthetic sample", null, null), deadline.Token)).Status,
                _ => throw new ArgumentOutOfRangeException(nameof(capability))
            };
        }
        catch (OperationCanceledException) when (!token.IsCancellationRequested && deadline.IsCancellationRequested)
        {
            return AiStatus.TimedOut;
        }
    }
}
