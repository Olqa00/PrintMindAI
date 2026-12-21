using Microsoft.Extensions.DependencyInjection;
using PrintMindAI.Application;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.Dashboard;
using PrintMindAI.Application.Dashboard.Queries.GetDashboard;
using PrintMindAI.Application.Filaments;
using PrintMindAI.Application.Filaments.Commands.ArchiveSpool;
using PrintMindAI.Application.Filaments.Commands.CreateSpool;
using PrintMindAI.Application.Filaments.Commands.UpdateSpool;
using PrintMindAI.Application.Filaments.Queries.GetSpoolById;
using PrintMindAI.Application.Filaments.Queries.GetSpools;
using PrintMindAI.Application.Jobs.Commands.AdjustStock;
using PrintMindAI.Application.Jobs.Commands.CreateJob;
using PrintMindAI.Application.Jobs.Commands.EditJob;
using PrintMindAI.Application.Jobs.Commands.FinalizeJob;
using PrintMindAI.Application.Jobs.Commands.PlanJob;
using PrintMindAI.Application.Jobs.Commands.StartJob;
using PrintMindAI.Application.Jobs.Queries.GetJobs;
using PrintMindAI.Application.Jobs.Queries.GetMovements;
using PrintMindAI.Application.Media;
using PrintMindAI.Application.Media.Commands.AssignImage;
using PrintMindAI.Application.Media.Commands.CreateEditedVersion;
using PrintMindAI.Application.Media.Commands.DeleteImage;
using PrintMindAI.Application.Media.Commands.RestoreImage;
using PrintMindAI.Application.Media.Commands.ReviewImageVersion;
using PrintMindAI.Application.Media.Commands.SetCoverImage;
using PrintMindAI.Application.Media.Commands.TrashImage;
using PrintMindAI.Application.Media.Commands.UploadImage;
using PrintMindAI.Application.Media.Queries.ExportImageVersions;
using PrintMindAI.Application.Media.Queries.GetImages;
using PrintMindAI.Application.Media.Queries.GetImageVersion;
using PrintMindAI.Application.Pricing.Commands.SaveCostCalculation;
using PrintMindAI.Application.Pricing.Commands.SavePricingSettings;
using PrintMindAI.Application.Pricing.Queries.CalculateCost;
using PrintMindAI.Application.Pricing.Queries.GetCostHistory;
using PrintMindAI.Application.Pricing.Queries.GetPricingSettings;
using PrintMindAI.Application.Printers;
using PrintMindAI.Application.Printers.Commands.ArchivePrinter;
using PrintMindAI.Application.Printers.Commands.CreatePrinter;
using PrintMindAI.Application.Printers.Commands.UpdatePrinter;
using PrintMindAI.Application.Printers.Queries.GetPrinterById;
using PrintMindAI.Application.Printers.Queries.GetPrinters;
using PrintMindAI.Application.Projects;
using PrintMindAI.Application.Projects.Commands.ArchiveProject;
using PrintMindAI.Application.Projects.Commands.CreateProject;
using PrintMindAI.Application.Projects.Commands.UpdateProject;
using PrintMindAI.Application.Projects.Queries.GetProjectById;
using PrintMindAI.Application.Projects.Queries.GetProjects;
using PrintMindAI.Domain.Filaments;
using PrintMindAI.Domain.Jobs;
using PrintMindAI.Domain.Pricing;

namespace PrintMindAI.UnitTests;

[TestClass]
public sealed class ApplicationRegistrationTests
{
    [TestMethod]
    [DataRow(typeof(ICommandHandler<ArchivePrinterCommand, bool>), typeof(ArchivePrinterCommandHandler))]
    [DataRow(typeof(ICommandHandler<ArchiveProjectCommand, bool>), typeof(ArchiveProjectCommandHandler))]
    [DataRow(typeof(ICommandHandler<ArchiveSpoolCommand, bool>), typeof(ArchiveSpoolCommandHandler))]
    [DataRow(typeof(ICommandHandler<CreatePrinterCommand, PrinterView>), typeof(CreatePrinterCommandHandler))]
    [DataRow(typeof(ICommandHandler<CreateProjectCommand, ProjectView>), typeof(CreateProjectCommandHandler))]
    [DataRow(typeof(ICommandHandler<CreateSpoolCommand, SpoolView>), typeof(CreateSpoolCommandHandler))]
    [DataRow(typeof(ICommandHandler<UpdatePrinterCommand, PrinterView?>), typeof(UpdatePrinterCommandHandler))]
    [DataRow(typeof(ICommandHandler<UpdateProjectCommand, ProjectView?>), typeof(UpdateProjectCommandHandler))]
    [DataRow(typeof(ICommandHandler<UpdateSpoolCommand, SpoolView?>), typeof(UpdateSpoolCommandHandler))]
    [DataRow(typeof(IQueryHandler<GetPrinterByIdQuery, PrinterView?>), typeof(GetPrinterByIdQueryHandler))]
    [DataRow(typeof(IQueryHandler<GetPrintersQuery, IReadOnlyList<PrinterView>>), typeof(GetPrintersQueryHandler))]
    [DataRow(typeof(IQueryHandler<GetProjectByIdQuery, ProjectView?>), typeof(GetProjectByIdQueryHandler))]
    [DataRow(typeof(IQueryHandler<GetProjectsQuery, IReadOnlyList<ProjectView>>), typeof(GetProjectsQueryHandler))]
    [DataRow(typeof(IQueryHandler<GetSpoolByIdQuery, SpoolView?>), typeof(GetSpoolByIdQueryHandler))]
    [DataRow(typeof(IQueryHandler<GetSpoolsQuery, SpoolInventory>), typeof(GetSpoolsQueryHandler))]
    [DataRow(typeof(ICommandHandler<AdjustStockCommand, StockMovement>), typeof(AdjustStockCommandHandler))]
    [DataRow(typeof(ICommandHandler<CreateJobCommand, PrintJob>), typeof(CreateJobCommandHandler))]
    [DataRow(typeof(ICommandHandler<EditJobCommand, PrintJob>), typeof(EditJobCommandHandler))]
    [DataRow(typeof(ICommandHandler<FinalizeJobCommand, PrintJob>), typeof(FinalizeJobCommandHandler))]
    [DataRow(typeof(ICommandHandler<PlanJobCommand, PrintJob>), typeof(PlanJobCommandHandler))]
    [DataRow(typeof(ICommandHandler<StartJobCommand, PrintJob>), typeof(StartJobCommandHandler))]
    [DataRow(typeof(IQueryHandler<GetJobsQuery, PrintJob[]>), typeof(GetJobsQueryHandler))]
    [DataRow(typeof(IQueryHandler<GetMovementsQuery, StockMovement[]>), typeof(GetMovementsQueryHandler))]
    [DataRow(typeof(IQueryHandler<CalculateCostQuery, CostResult>), typeof(CalculateCostQueryHandler))]
    [DataRow(typeof(IQueryHandler<GetCostHistoryQuery, CostSnapshot[]>), typeof(GetCostHistoryQueryHandler))]
    [DataRow(typeof(IQueryHandler<GetPricingSettingsQuery, PricingRate[]>), typeof(GetPricingSettingsQueryHandler))]
    [DataRow(typeof(ICommandHandler<SaveCostCalculationCommand, CostSnapshot>), typeof(SaveCostCalculationCommandHandler))]
    [DataRow(typeof(ICommandHandler<SavePricingSettingsCommand, bool>), typeof(SavePricingSettingsCommandHandler))]
    [DataRow(typeof(IQueryHandler<GetDashboardQuery, DashboardView>), typeof(GetDashboardQueryHandler))]
    [DataRow(typeof(ICommandHandler<AssignImageCommand, bool>), typeof(AssignImageCommandHandler))]
    [DataRow(typeof(ICommandHandler<DeleteImageCommand, bool>), typeof(DeleteImageCommandHandler))]
    [DataRow(typeof(ICommandHandler<RestoreImageCommand, bool>), typeof(RestoreImageCommandHandler))]
    [DataRow(typeof(ICommandHandler<SetCoverImageCommand, bool>), typeof(SetCoverImageCommandHandler))]
    [DataRow(typeof(ICommandHandler<TrashImageCommand, bool>), typeof(TrashImageCommandHandler))]
    [DataRow(typeof(ICommandHandler<UploadImageCommand, Guid>), typeof(UploadImageCommandHandler))]
    [DataRow(typeof(IQueryHandler<GetImagesQuery, ImageView[]>), typeof(GetImagesQueryHandler))]
    [DataRow(typeof(IQueryHandler<GetImageVersionQuery, ImageContent>), typeof(GetImageVersionQueryHandler))]
    [DataRow(typeof(ICommandHandler<CreateEditedVersionCommand, Guid>), typeof(CreateEditedVersionCommandHandler))]
    [DataRow(typeof(ICommandHandler<ReviewImageVersionCommand, bool>), typeof(ReviewImageVersionCommandHandler))]
    [DataRow(typeof(IQueryHandler<ExportImageVersionsQuery, ImageContent>), typeof(ExportImageVersionsQueryHandler))]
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
