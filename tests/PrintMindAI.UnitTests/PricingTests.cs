using PrintMindAI.Domain.Pricing;

namespace PrintMindAI.UnitTests;

[TestClass]
public sealed class PricingTests
{
    private static readonly CostInput Input = new("PLN", 2, 60,
        [new(100, 1000, 60, "PLN"), new(50, 500, 20, "PLN")], 500, 2, 3, 30, 10, 2, 1, "Markup", 30);

    [TestMethod]
    [DataRow("Markup", 2600)]
    [DataRow("Margin", 2857)]
    public void CalculatesRunAndCopies(string method, int cents)
    {
        // Arrange
        var input = Input with { Method = method };

        // Act
        var result = CostCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(20m, result.KnownCost);
        Assert.AreEqual(10m, result.UnitCost);
        Assert.AreEqual(cents / 100m, result.Sale);
        Assert.AreEqual(method == "Margin" ? 14.29m : 13m, result.UnitSale);
    }

    [TestMethod]
    public void FractionsAccumulateBeforeRounding()
    {
        // Arrange
        var input = new CostInput("USD", 2, 0, [new(4, 1000, 1, "USD"), new(4, 1000, 1, "USD")],
            null, null, null, 0, null, 0, 0, "Markup", 50);

        // Act
        var result = CostCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(0.01m, result.KnownCost);
        Assert.AreEqual(0.01m, result.Sale);
        Assert.AreEqual(0m, result.UnitCost);
    }

    [TestMethod]
    public void MissingValuesBlockSale()
    {
        // Arrange
        var input = Input with { Materials = [new(5, 100, null, "PLN")], Watts = null, LaborRate = null };

        // Act
        var result = CostCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(3, result.Missing.Length);
        Assert.AreEqual(6m, result.KnownCost);
        Assert.IsNull(result.Sale);
    }

    [TestMethod]
    public void RejectsInvalidValues()
    {
        // Arrange
        CostInput[] invalid = [Input with { Method = "Margin", Percent = 100 }, Input with { Copies = 0 },
            Input with { LaborMinutes = -1 }, Input with { Watts = -1 }, Input with { Percent = -1 },
            Input with { Materials = [new(1, 0, 0, "PLN")] }, Input with { Currency = "USD" }];

        foreach (var input in invalid)
        {
            // Act
            void Calculate() => CostCalculator.Calculate(input);

            // Assert
            Assert.ThrowsExactly<ArgumentException>(Calculate);
        }
    }

    [TestMethod]
    public void ZeroUsageNeedsNoRates()
    {
        // Arrange
        var input = new CostInput("EUR", 1, 0, [new(0, 1, null, "EUR")], null, null, null, 0, null, 0, 0, "Margin", 0);

        // Act
        var result = CostCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(0m, result.Sale);
    }
}
