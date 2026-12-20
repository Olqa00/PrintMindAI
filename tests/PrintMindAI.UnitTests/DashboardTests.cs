using PrintMindAI.Application.Dashboard;
using PrintMindAI.Application.Dashboard.Queries.GetDashboard;

namespace PrintMindAI.UnitTests;

[TestClass]
public sealed class DashboardTests
{
    [TestMethod]
    [DataRow("7d", 6)]
    [DataRow("30d", 29)]
    [DataRow("90d", 89)]
    [DataRow("month", 0)]
    public void IncludesTodayAcrossMonthBoundary(string period, int days)
    {
        // Arrange
        var now = new DateTimeOffset(2026, 3, 1, 21, 0, 0, TimeSpan.Zero);

        // Act
        var start = new GetDashboardQuery(period, "PLN").Start(now);

        // Assert
        Assert.AreEqual(now.AddHours(-21).AddDays(-days), start);
    }

    [TestMethod]
    public void SuccessExcludesCancelledAndUnknown()
    {
        // Arrange
        var empty = new DashboardSummary(0, 0, 3, 0, 0, null, 0);

        // Act
        var mixed = empty with { Completed = 2, Failed = 1 };

        // Assert
        Assert.IsNull(empty.SuccessRate);
        Assert.AreEqual(66.7m, mixed.SuccessRate);
    }
}
