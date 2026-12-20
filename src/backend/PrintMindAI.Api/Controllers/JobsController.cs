using Microsoft.AspNetCore.Mvc;
using PrintMindAI.Api.Contracts.Jobs;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.Jobs.Commands.AdjustStock;
using PrintMindAI.Application.Jobs.Commands.CreateJob;
using PrintMindAI.Application.Jobs.Commands.EditJob;
using PrintMindAI.Application.Jobs.Commands.FinalizeJob;
using PrintMindAI.Application.Jobs.Commands.PlanJob;
using PrintMindAI.Application.Jobs.Commands.StartJob;
using PrintMindAI.Application.Jobs.Queries.GetJobs;
using PrintMindAI.Application.Jobs.Queries.GetMovements;
using PrintMindAI.Domain.Filaments;
using PrintMindAI.Domain.Jobs;

namespace PrintMindAI.Api.Controllers;

[ApiController]
[JobErrors]
[Route("api/v1/jobs")]
public sealed class JobsController : ControllerBase
{
    [HttpPost("~/api/v1/filaments/{id:guid}/movements")]
    public async Task<IActionResult> Adjust(Guid id, AdjustmentRequest request,
        [FromServices] ICommandHandler<AdjustStockCommand, StockMovement> handler, CancellationToken token)
    {
        if (!request.Confirmed)
        {
            return BadRequest();
        }

        var command = new AdjustStockCommand(id, request.OperationId, request.DeltaGrams, request.Reason);
        return Ok(MovementResponse.From(await handler.HandleAsync(command, token)));
    }

    [HttpPost]
    [HttpPost("~/api/v1/projects/{projectId:guid}/jobs")]
    public async Task<IActionResult> Create(JobRequest request,
        [FromServices] ICommandHandler<CreateJobCommand, PrintJob> handler, CancellationToken token,
        [FromRoute] Guid? projectId = null)
    {
        if (projectId.HasValue && projectId != request.ProjectId)
        {
            return BadRequest();
        }

        var job = await handler.HandleAsync(new CreateJobCommand(request.ToPlan()), token);
        return Created($"/api/v1/jobs/{job.Id}", JobResponse.From(job));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Edit(Guid id, JobRequest request,
        [FromServices] ICommandHandler<EditJobCommand, PrintJob> handler, CancellationToken token) =>
        Ok(JobResponse.From(await handler.HandleAsync(new EditJobCommand(id, request.ToPlan()), token)));

    [HttpPost("{id:guid}/finalize")]
    public async Task<IActionResult> Finish(Guid id, FinalizeRequest request,
        [FromServices] ICommandHandler<FinalizeJobCommand, PrintJob> handler, CancellationToken token)
    {
        if (!request.Confirmed || request.Usage.Any(u => u == null) ||
            request.Outcome is not ("Completed" or "Failed" or "Cancelled"))
        {
            return BadRequest();
        }

        var result = new JobResult(Enum.Parse<JobStatus>(request.Outcome), request.ActualMinutes,
            request.Usage.Select(u => new ActualUsage(u.SpoolId, u.TotalGrams, u.ModelGrams, u.SupportGrams, u.PurgeGrams)).ToArray(),
            request.PrintedAtUtc, request.DeductStock);
        return Ok(JobResponse.From(await handler.HandleAsync(new FinalizeJobCommand(id, result), token)));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id,
        [FromServices] IQueryHandler<GetJobsQuery, PrintJob[]> handler, CancellationToken token)
    {
        var job = (await handler.HandleAsync(new GetJobsQuery(null, id), token)).SingleOrDefault();
        return job == null ? NotFound() : Ok(JobResponse.From(job));
    }

    [HttpGet]
    [HttpGet("~/api/v1/projects/{projectId:guid}/jobs")]
    public async Task<IActionResult> List([FromServices] IQueryHandler<GetJobsQuery, PrintJob[]> handler,
        CancellationToken token, [FromRoute] Guid? projectId = null) =>
        Ok((await handler.HandleAsync(new GetJobsQuery(projectId, null), token)).Select(JobResponse.From));

    [HttpGet("~/api/v1/filaments/{id:guid}/movements")]
    public async Task<IActionResult> Movements(Guid id,
        [FromServices] IQueryHandler<GetMovementsQuery, StockMovement[]> handler, CancellationToken token) =>
        Ok((await handler.HandleAsync(new GetMovementsQuery(id), token)).Select(MovementResponse.From));

    [HttpPost("{id:guid}/plan")]
    public async Task<IActionResult> Plan(Guid id,
        [FromServices] ICommandHandler<PlanJobCommand, PrintJob> handler, CancellationToken token) =>
        Ok(JobResponse.From(await handler.HandleAsync(new PlanJobCommand(id), token)));

    [HttpPost("{id:guid}/start")]
    public async Task<IActionResult> Start(Guid id,
        [FromServices] ICommandHandler<StartJobCommand, PrintJob> handler, CancellationToken token) =>
        Ok(JobResponse.From(await handler.HandleAsync(new StartJobCommand(id), token)));
}
