using Microsoft.Extensions.DependencyInjection;
using PrintMindAI.Application;
using PrintMindAI.Application.Filaments;
using PrintMindAI.Application.Printers;
using PrintMindAI.Application.Projects;

namespace PrintMindAI.UnitTests;

[TestClass]
public sealed class ApplicationRegistrationTests
{
    [TestMethod]
    [DataRow(typeof(IFilamentService), typeof(FilamentService))]
    [DataRow(typeof(IPrinterService), typeof(PrinterService))]
    [DataRow(typeof(IProjectService), typeof(ProjectService))]
    public void RegistersScopedUseCases(Type contract, Type implementation)
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddApplication();

        // Assert
        var registration = services.Single(item => item.ServiceType == contract);
        Assert.AreEqual(implementation, registration.ImplementationType);
        Assert.AreEqual(ServiceLifetime.Scoped, registration.Lifetime);
    }
}
