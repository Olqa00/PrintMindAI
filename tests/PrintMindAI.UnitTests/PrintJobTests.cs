using PrintMindAI.Domain.Jobs;

namespace PrintMindAI.UnitTests;

[TestClass]
public sealed class PrintJobTests
{
    [TestMethod]
    public void HistoricalJobCanSkipStockAndRejectChangedRetry()
    {
        // Arrange
        var spool = Guid.NewGuid();
        var job = new PrintJob(Guid.NewGuid(), new JobPlan(Guid.NewGuid(), Guid.NewGuid(), 3, 10, [new(spool, 4)], null));
        var result = new JobResult(JobStatus.Completed, 12, [new(spool, 5)], DateTimeOffset.UtcNow.AddDays(-1), false);

        // Act
        var changed = job.Finish(result);

        // Assert
        Assert.IsTrue(changed);
        Assert.IsFalse(job.Finish(result));
        Assert.ThrowsExactly<InvalidOperationException>(() => job.Finish(result with { DeductStock = true }));
    }

    [TestMethod]
    public void PartialOrInconsistentBreakdownIsRejected()
    {
        // Arrange
        var usage = new ActualUsage(Guid.NewGuid(), 10, 4, 3);

        // Act
        var inconsistent = usage with { PurgeGrams = 4 };

        // Assert
        Assert.ThrowsExactly<ArgumentException>(usage.Validate);
        Assert.ThrowsExactly<ArgumentException>(inconsistent.Validate);
    }
}
