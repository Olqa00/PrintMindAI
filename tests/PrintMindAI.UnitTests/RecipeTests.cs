using PrintMindAI.Domain.Media;

namespace PrintMindAI.UnitTests;

[TestClass]
public sealed class RecipeTests
{
    [TestMethod]
    public void RejectsInvalidGeometryAndAdjustments()
    {
        // Arrange
        var valid = new ImageEditRecipe(new(0, 0, 10, 10), 10, 10, 0, false, false, new(0, 0, 0, 0));
        ImageEditRecipe[] invalid = [valid with { Rotation = 42 }, valid with { Width = 11 },
            valid with { Crop = new(int.MaxValue, 0, 1, 1) }, valid with { Adjustment = new(0, 0, 101, 0) }];

        foreach (var recipe in invalid)
        {
            // Act
            void Validate() => recipe.Validate(10, 10, 100);

            // Assert
            Assert.ThrowsExactly<ArgumentException>(Validate);
        }
    }
}
