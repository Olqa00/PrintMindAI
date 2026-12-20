using Microsoft.Extensions.DependencyInjection;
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

namespace PrintMindAI.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICommandHandler<ArchivePrinterCommand, bool>, ArchivePrinterCommandHandler>();
        services.AddScoped<ICommandHandler<ArchiveProjectCommand, bool>, ArchiveProjectCommandHandler>();
        services.AddScoped<ICommandHandler<ArchiveSpoolCommand, bool>, ArchiveSpoolCommandHandler>();
        services.AddScoped<ICommandHandler<CreatePrinterCommand, PrinterView>, CreatePrinterCommandHandler>();
        services.AddScoped<ICommandHandler<CreateProjectCommand, ProjectView>, CreateProjectCommandHandler>();
        services.AddScoped<ICommandHandler<CreateSpoolCommand, SpoolView>, CreateSpoolCommandHandler>();
        services.AddScoped<ICommandHandler<UpdatePrinterCommand, PrinterView?>, UpdatePrinterCommandHandler>();
        services.AddScoped<ICommandHandler<UpdateProjectCommand, ProjectView?>, UpdateProjectCommandHandler>();
        services.AddScoped<ICommandHandler<UpdateSpoolCommand, SpoolView?>, UpdateSpoolCommandHandler>();
        services.AddScoped<IQueryHandler<GetPrinterByIdQuery, PrinterView?>, GetPrinterByIdQueryHandler>();
        services.AddScoped<IQueryHandler<GetPrintersQuery, IReadOnlyList<PrinterView>>, GetPrintersQueryHandler>();
        services.AddScoped<IQueryHandler<GetProjectByIdQuery, ProjectView?>, GetProjectByIdQueryHandler>();
        services.AddScoped<IQueryHandler<GetProjectsQuery, IReadOnlyList<ProjectView>>, GetProjectsQueryHandler>();
        services.AddScoped<IQueryHandler<GetSpoolByIdQuery, SpoolView?>, GetSpoolByIdQueryHandler>();
        services.AddScoped<IQueryHandler<GetSpoolsQuery, SpoolInventory>, GetSpoolsQueryHandler>();
        services.AddScoped<ICommandHandler<AdjustStockCommand, StockMovement>, AdjustStockCommandHandler>();
        services.AddScoped<ICommandHandler<CreateJobCommand, PrintJob>, CreateJobCommandHandler>();
        services.AddScoped<ICommandHandler<EditJobCommand, PrintJob>, EditJobCommandHandler>();
        services.AddScoped<ICommandHandler<FinalizeJobCommand, PrintJob>, FinalizeJobCommandHandler>();
        services.AddScoped<ICommandHandler<PlanJobCommand, PrintJob>, PlanJobCommandHandler>();
        services.AddScoped<ICommandHandler<StartJobCommand, PrintJob>, StartJobCommandHandler>();
        services.AddScoped<IQueryHandler<GetJobsQuery, PrintJob[]>, GetJobsQueryHandler>();
        services.AddScoped<IQueryHandler<GetMovementsQuery, StockMovement[]>, GetMovementsQueryHandler>();
        services.AddScoped<IQueryHandler<CalculateCostQuery, CostResult>, CalculateCostQueryHandler>();
        services.AddScoped<IQueryHandler<GetCostHistoryQuery, CostSnapshot[]>, GetCostHistoryQueryHandler>();
        services.AddScoped<IQueryHandler<GetPricingSettingsQuery, PricingRate[]>, GetPricingSettingsQueryHandler>();
        services.AddScoped<ICommandHandler<SaveCostCalculationCommand, CostSnapshot>, SaveCostCalculationCommandHandler>();
        services.AddScoped<ICommandHandler<SavePricingSettingsCommand, bool>, SavePricingSettingsCommandHandler>();
        services.AddScoped<IQueryHandler<GetDashboardQuery, DashboardView>, GetDashboardQueryHandler>();
        return services;
    }
}
