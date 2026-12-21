using PrintMindAI.Application.AI;

namespace PrintMindAI.UnitTests;

[TestClass]
public sealed class SimulationRunnerTests
{
    [TestMethod]
    public async Task CallerCancellationIsNotATimeout()
    {
        // Arrange
        var runner = new SimulationRunner(new UnreachableFactory());
        using var source = new CancellationTokenSource();
        await source.CancelAsync();

        // Act
        var run = runner.RunAsync(AiCapability.Listing, AiScenario.Success, source.Token);

        // Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() => run);
    }
}
