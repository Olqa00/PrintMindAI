using Microsoft.AspNetCore.Mvc;
using PrintMindAI.Api.Contracts.Doctor;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.Doctor;
using PrintMindAI.Domain.Doctor;

namespace PrintMindAI.Api.Controllers;

[ApiController]
[Route("api/v1/diagnoses")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class DiagnosesController(
    ICommandHandler<DiagnosisCommand, DiagnosisRevision> write,
    IQueryHandler<DiagnosisQuery, DiagnosisRevision[]> read) : ControllerBase
{
    [HttpPost]
    [HttpPost("{id:guid}/analyze")]
    public Task<IActionResult> Analyze([FromRoute] Guid? id, AnalysisRequest body, CancellationToken token)
    {
        var s = body.Settings;
        var settings = new PrintSettings(s.Printer, s.Material, s.NozzleDiameter, s.LayerHeight, s.NozzleTemperature,
            s.BedTemperature, s.Speed, s.Retraction, s.Cooling, s.Infill, s.Supports, s.BedType, s.Slicer, s.Drying, s.Context);
        var input = new DiagnosisInputData(body.JobId, body.PhotoIds, body.Language, body.Mode,
            body.Category, body.PhotoAssessment, body.Symptoms, settings);
        return Save(new(id, body.ExpectedVersion, input), token);
    }

    [HttpPost("{id:guid}/attempts")]
    public Task<IActionResult> Attempt(Guid id, AttemptRequest body, CancellationToken token) =>
        Save(new(id, body.ExpectedVersion, null, body.Status, body.Changes, body.Outcome, body.Feedback), token);

    [HttpGet]
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Read([FromRoute] Guid? id, CancellationToken token)
    {
        var rows = await read.HandleAsync(new DiagnosisQuery(id), token);
        if (id.HasValue && rows.Length == 0)
        {
            return NotFound();
        }

        return Ok(rows.OrderByDescending(r => id.HasValue ? r.Version : 0)
            .ThenByDescending(r => r.CreatedAtUtc).Select(DiagnosisResponse.From));
    }

    private async Task<IActionResult> Save(DiagnosisCommand command, CancellationToken token)
    {
        if (Request.Headers["X-PrintMind"] != "doctor")
        {
            return BadRequest();
        }

        try
        {
            return Ok(DiagnosisResponse.From(await write.HandleAsync(command, token)));
        }
        catch (ArgumentException)
        {
            return BadRequest();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException)
        {
            return Conflict();
        }
        catch (DiagnosisUnavailableException error)
        {
            return Problem(statusCode: StatusCodes.Status503ServiceUnavailable, title: error.Status.ToString());
        }
    }
}
