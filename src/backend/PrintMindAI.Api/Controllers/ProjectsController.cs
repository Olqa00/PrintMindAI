using Microsoft.AspNetCore.Mvc;
using PrintMindAI.Api.Contracts.Projects;
using PrintMindAI.Application.Projects;

namespace PrintMindAI.Api.Controllers;

[ApiController]
[Route("api/v1/projects")]
public sealed class ProjectsController(IProjectService service) : ControllerBase
{
    [HttpPost("{id:guid}/archive")]
    public async Task<IActionResult> Archive(Guid id, CancellationToken token)
    {
        try
        {
            return await service.ArchiveAsync(id, token) ? NoContent() : NotFound();
        }
        catch (ProjectArchivedException)
        {
            return NoContent();
        }
    }

    [HttpPost]
    public async Task<ActionResult<ProjectResponse>> Create(ProjectRequest request, CancellationToken token)
    {
        try
        {
            var project = await service.CreateAsync(request.ToDomain(), token);
            return CreatedAtAction(nameof(Get), new { project.Id }, ProjectResponse.From(project));
        }
        catch (ArgumentException error)
        {
            return InvalidProject(error);
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProjectResponse>> Get(Guid id, CancellationToken token)
    {
        var project = await service.GetAsync(id, token);
        return project is null ? NotFound() : ProjectResponse.From(project);
    }

    [HttpGet]
    public async Task<ProjectResponse[]> List([FromQuery] bool archived, CancellationToken token)
    {
        return (await service.ListAsync(archived, token)).Select(ProjectResponse.From).ToArray();
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ProjectResponse>> Update(Guid id, ProjectRequest request, CancellationToken token)
    {
        try
        {
            var project = await service.UpdateAsync(id, request.ToDomain(), token);
            return project is null ? NotFound() : ProjectResponse.From(project);
        }
        catch (ArgumentException error)
        {
            return InvalidProject(error);
        }
        catch (ProjectArchivedException)
        {
            return Problem(statusCode: 409, title: "Project is archived.");
        }
    }

    private ActionResult InvalidProject(ArgumentException error)
    {
        ModelState.AddModelError(error.ParamName ?? "project", error.Message);
        return ValidationProblem(ModelState);
    }
}
