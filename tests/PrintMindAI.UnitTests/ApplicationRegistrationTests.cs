using Microsoft.Extensions.DependencyInjection;
using PrintMindAI.Application;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.Filaments;
using PrintMindAI.Application.Filaments.Commands.ArchiveSpool;
using PrintMindAI.Application.Filaments.Commands.CreateSpool;
using PrintMindAI.Application.Filaments.Commands.UpdateSpool;
using PrintMindAI.Application.Filaments.Queries.GetSpoolById;
using PrintMindAI.Application.Filaments.Queries.GetSpools;
using PrintMindAI.Application.Printers;
using PrintMindAI.Application.Projects;

namespace PrintMindAI.UnitTests;

[TestClass]
public sealed class ApplicationRegistrationTests
{
    [TestMethod]
    [DataRow(typeof(ICommandHandler<ArchiveSpoolCommand, bool>), typeof(ArchiveSpoolCommandHandler))]
    [DataRow(typeof(ICommandHandler<CreateSpoolCommand, SpoolView>), typeof(CreateSpoolCommandHandler))]
    [DataRow(typeof(ICommandHandler<UpdateSpoolCommand, SpoolView?>), typeof(UpdateSpoolCommandHandler))]
    [DataRow(typeof(IQueryHandler<GetSpoolByIdQuery, SpoolView?>), typeof(GetSpoolByIdQueryHandler))]
    [DataRow(typeof(IQueryHandler<GetSpoolsQuery, SpoolInventory>), typeof(GetSpoolsQueryHandler))]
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
