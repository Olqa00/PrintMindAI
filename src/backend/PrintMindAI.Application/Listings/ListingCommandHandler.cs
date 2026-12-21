using System.Diagnostics;
using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.AI;
using PrintMindAI.Application.Jobs;
using PrintMindAI.Domain.Listings;

namespace PrintMindAI.Application.Listings;

internal sealed class ListingCommandHandler(ICurrentUser user, IListingRepository repository, IUnitOfWork work,
    IListingGenerator generator, IAiHistory history, ILogger<ListingCommandHandler> logger)
    : ICommandHandler<ListingCommand, ListingRevision?>
{
    public Task<ListingRevision?> HandleAsync(ListingCommand command, CancellationToken token) =>
        work.ExecuteAsync<ListingRevision?>(async () =>
        {
            var owner = user.UserId;
            ListingRevision? latest = null;
            IReadOnlyList<ListingRevision> revisions = [];
            ListingDraft draft;
            var source = command.Input;
            if (command.DraftId is { } id)
            {
                var existing = await repository.FindAsync(owner, id, token);
                if (existing == null)
                {
                    return null;
                }

                draft = existing;
                revisions = await repository.ReadAsync(owner, id, token);
                latest = revisions.Single(r => r.Version == draft.Version);
                source ??= latest.Source;
            }
            else
            {
                ArgumentNullException.ThrowIfNull(source);
                draft = new ListingDraft(owner, source.ProjectId);
                repository.Add(draft);
            }

            var content = command.Content ?? latest?.Content;
            if (command.Action == "Restore")
            {
                var restored = revisions.SingleOrDefault(r => r.Version == command.RestoreVersion)
                    ?? throw new ArgumentException("Unknown revision.");
                source = restored.Source;
                content = restored.Content;
            }

            if (draft.Version != command.ExpectedVersion || source.ProjectId != draft.ProjectId)
            {
                throw new InvalidOperationException("Stale draft.");
            }

            var project = await repository.ProjectAsync(owner, source.ProjectId, source.JobId, source.PhotoIds, token);
            if (project == null)
            {
                return null;
            }

            if (command.Action is "Generate" or "Regenerate")
            {
                var facts = source.Facts with { Title = project.Title, Description = project.Description ?? "" };
                source = source with
                {
                    Author = project.Author,
                    Facts = facts,
                    License = project.License,
                    ModelUrl = project.ModelUrl,
                    OriginalUrl = project.OriginalUrl
                };
                source.Validate();
                var start = Stopwatch.GetTimestamp();
                var result = await generator.GenerateAsync(new(project.Title, project.Description, source.PhotoIds[0], source), token);
                content = result.Output?.Sections ?? throw new InvalidOperationException("Generation failed.");
                await history.AddAsync(new AiOperation(Guid.NewGuid(), owner, "Listing", DateTime.UtcNow,
                    (long)Stopwatch.GetElapsedTime(start).TotalMilliseconds, "Simulated", result.Status.ToString()), token);
            }

            ArgumentNullException.ThrowIfNull(content);
            var revision = draft.Append(command.ExpectedVersion, command.Action, source, content, latest);
            repository.Add(revision);
            logger.LogInformation("Staged listing {DraftId} version {Version} for {Action}",
                draft.Id, revision.Version, command.Action);
            return revision;
        }, token);
}
