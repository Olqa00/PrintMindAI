using PrintMindAI.Application.AI;
using PrintMindAI.Application.Doctor;
using PrintMindAI.Domain.Doctor;

namespace PrintMindAI.UnitTests;

[TestClass]
public sealed class DoctorTests
{
    private static DiagnosisInputData Sample() =>
        new(null, [Guid.NewGuid()], "en", "Rules", "Stringing", "Relevant", "Reported example",
            new(null, null, null, null, null, null, null, null, null, null, null, null, null, null, null));

    [TestMethod]
    [DataRow("Unclear", "Stringing")]
    [DataRow("Unknown", "Warping")]
    [DataRow("Unrelated", "LayerShifting")]
    [DataRow("Relevant", "Unknown")]
    public async Task InsufficientEvidenceAbstains(string assessment, string category)
    {
        // Arrange
        var analysis = new DiagnosisAnalysis(new(new DoctorProvider(AiStatus.Refused)));
        var input = Sample() with { PhotoAssessment = assessment, Category = category };

        // Act
        var result = await analysis.AnalyzeAsync(input, CancellationToken.None);

        // Assert
        Assert.IsEmpty(result.Hypotheses);
        Assert.IsNull(result.Source);
        Assert.IsNotEmpty(result.Missing);
    }

    [TestMethod]
    [DataRow("PoorBedAdhesion")]
    [DataRow("UnderExtrusion")]
    [DataRow("OverExtrusion")]
    [DataRow("Stringing")]
    [DataRow("LayerShifting")]
    [DataRow("LayerSeparation")]
    [DataRow("SurfaceDefects")]
    [DataRow("ZBanding")]
    [DataRow("Warping")]
    [DataRow("Supports")]
    [DataRow("Bridging")]
    [DataRow("ElephantFoot")]
    public async Task LocalRulesCiteSourcesAndPreserveUserObservations(string category)
    {
        // Arrange
        var analysis = new DiagnosisAnalysis(new(new DoctorProvider(AiStatus.Refused)));
        var input = Sample() with { Category = category };

        // Act
        var en = await analysis.AnalyzeAsync(input, CancellationToken.None);
        var pl = await analysis.AnalyzeAsync(input with { Language = "pl" }, CancellationToken.None);

        // Assert
        Assert.AreEqual(input.Symptoms, en.Observation);
        Assert.AreNotEqual(en.Hypotheses.Single(), pl.Hypotheses.Single());
        StringAssert.StartsWith(en.Source!, "https://");
        Assert.AreEqual(en.Source, pl.Source);
        Assert.IsNotEmpty(pl.Uncertainty);
    }

    [TestMethod]
    [DataRow(AiStatus.Refused)]
    [DataRow(AiStatus.TimedOut)]
    [DataRow(AiStatus.InvalidResponse)]
    [DataRow(AiStatus.Succeeded)]
    public async Task InvalidOrUnavailableProviderCannotProduceReport(AiStatus status)
    {
        // Arrange
        var simulation = new SimulatedDiagnosis(new DoctorProvider(status));

        // Act
        var run = simulation.RunAsync(Sample(), CancellationToken.None);

        // Assert
        var error = await Assert.ThrowsAsync<DiagnosisUnavailableException>(() => run);
        Assert.AreEqual(status == AiStatus.Succeeded ? AiStatus.InvalidResponse : status, error.Status);
    }

    [TestMethod]
    public void RejectsDuplicateAndExcessPhotosAndInvalidPercentages()
    {
        // Arrange
        var sample = Sample();

        // Act
        var duplicate = sample with { PhotoIds = [sample.PhotoIds[0], sample.PhotoIds[0]] };
        var excess = sample with { PhotoIds = Enumerable.Range(0, 6).Select(_ => Guid.NewGuid()).ToArray() };
        var invalid = sample with { Settings = sample.Settings with { Cooling = 101 } };

        // Assert
        Assert.Throws<ArgumentException>(duplicate.Validate);
        Assert.Throws<ArgumentException>(excess.Validate);
        Assert.Throws<ArgumentException>(invalid.Validate);
    }
}
