using Microsoft.AspNetCore.Mvc;
using PrintMindAI.Api.Contracts.Projects;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.Projects;
using PrintMindAI.Application.Projects.Commands.ArchiveProject;
using PrintMindAI.Application.Projects.Commands.CreateProject;
using PrintMindAI.Application.Projects.Commands.UpdateProject;
using PrintMindAI.Application.Projects.Exceptions;
using PrintMindAI.Application.Projects.Queries.GetProjectById;
using PrintMindAI.Application.Projects.Queries.GetProjects;

namespace PrintMindAI.Api.Controllers;

[ApiController]
[Route("api/v1/projects")]
public sealed class ProjectsController(
    ICommandHandler<ArchiveProjectCommand, bool> archiveProject,
    ICommandHandler<CreateProjectCommand, ProjectView> createProject,
    ICommandHandler<UpdateProjectCommand, ProjectView?> updateProject,
    IQueryHandler<GetProjectByIdQuery, ProjectView?> getProject,
    IQueryHandler<GetProjectsQuery, IReadOnlyList<ProjectView>> listProjects) : ControllerBase
{
    [HttpPost("{id:guid}/archive")]
    public async Task<IActionResult> Archive(Guid id, CancellationToken token)
    {
        return await archiveProject.HandleAsync(new ArchiveProjectCommand(id), token) ? NoContent() : NotFound();
    }

    [HttpPost]
    public async Task<ActionResult<ProjectResponse>> Create(ProjectRequest request, CancellationToken token)
    {
        try
        {
            var command = new CreateProjectCommand(request.ToDomain());
            var project = await createProject.HandleAsync(command, token);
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
        var project = await getProject.HandleAsync(new GetProjectByIdQuery(id), token);
        return project is null ? NotFound() : ProjectResponse.From(project);
    }

    [HttpGet]
    public async Task<ProjectResponse[]> List([FromQuery] bool archived, CancellationToken token)
    {
        var items = await listProjects.HandleAsync(new GetProjectsQuery(archived), token);
        return items.Select(ProjectResponse.From).ToArray();
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ProjectResponse>> Update(Guid id, ProjectRequest request, CancellationToken token)
    {
        try
        {
            var command = new UpdateProjectCommand(id, request.ToDomain());
            var project = await updateProject.HandleAsync(command, token);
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
