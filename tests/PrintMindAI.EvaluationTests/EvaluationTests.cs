using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using PrintMindAI.Application;
using PrintMindAI.Application.AI;
using PrintMindAI.Application.Doctor;
using PrintMindAI.Application.Evaluations;
using PrintMindAI.Application.Media;
using PrintMindAI.EvaluationTests.Cases;
using PrintMindAI.Infrastructure;

namespace PrintMindAI.EvaluationTests;

[TestClass]
public sealed class EvaluationTests
{
    [TestMethod]
    public async Task EvaluateOffline()
    {
        // Arrange
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root != null && !File.Exists(Path.Combine(root.FullName, "PrintMindAI.slnx")))
        {
            root = root.Parent;
        }

        Assert.IsNotNull(root);
        using var services = new ServiceCollection().AddApplication().AddInfrastructure(null)
            .AddImageStorage(Path.GetTempPath(), new ImageLimits()).BuildServiceProvider();
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;
        var factory = provider.GetRequiredService<ISimulationFactory>();
        var listings = new ListingCases(factory);
        var doctor = new DoctorCases(provider.GetRequiredService<IDiagnosisAnalysis>(), factory);
        var images = new ImageCases(provider.GetRequiredService<IImageEditor>());
        var fixtures = listings.All().Concat(doctor.All()).Concat(images.All()).ToArray();

        // Act
        var synthetic = await Run(fixtures, "Synthetic");
        synthetic.ValidateSynthetic();
        Reports.Write(root.FullName, synthetic);

        // Assert
        Gate(synthetic);
        var folder = Environment.GetEnvironmentVariable("PRINTMIND_PRIVATE_CASES");
        if (string.IsNullOrWhiteSpace(folder) || !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("CI"))
            || !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("GITHUB_ACTIONS")))
        {
            return;
        }

        var cases = PrivateCases.Load(folder, root.FullName);
        var local = cases.Select((c, i) => new Fixture($"P{i + 1:000}", () => c.Kind switch
        {
            "Listing" => listings.Preserves(c.Title!, c.Description ?? "", "", ""),
            "Doctor" => doctor.Verify(c.Category!, c.Assessment!, c.Symptoms!, c.ExpectAbstention!.Value),
            "Image" => images.Integrity(Convert.FromBase64String(c.PngBase64!)),
            _ => throw new InvalidOperationException()
        }));
        var result = await Run(local, "Private");
        Reports.Write(folder, result);
        Gate(result);
    }

    private static void Gate(EvaluationResult result)
    {
        var failed = result.Checks.Where(check => !check.Passed).Select(check => check.Id).ToArray();
        Assert.AreEqual(0, failed.Length, "Critical checks failed: " + string.Join(", ", failed));
    }

    private static async Task<EvaluationResult> Run(IEnumerable<Fixture> cases, string dataset)
    {
        var start = DateTime.UtcNow;
        var checks = new List<EvaluationCheck>();
        foreach (var fixture in cases)
        {
            var metric = dataset == "Synthetic" ? EvaluationResult.Metrics[fixture.Id] : "PrivateCheck";
            var timer = Stopwatch.StartNew();
            string? failure = null;
            try
            {
                if (!await fixture.Verify())
                {
                    failure = "Mismatch";
                }
            }
            catch (Exception)
            {
                // Raw messages could include private fixture data.
                failure = "Exception";
            }

            checks.Add(new(fixture.Id, metric, failure == null, timer.ElapsedMilliseconds, failure));
        }

        return new(Guid.NewGuid(), start, EvaluationResult.CurrentSuite, dataset, EvaluationResult.CurrentEngines,
            checks.ToArray());
    }
}
