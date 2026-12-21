using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.Listings;
using PrintMindAI.Application.Media;
using PrintMindAI.Application.Projects;
using PrintMindAI.Domain.Publications;

namespace PrintMindAI.Application.Publications;

internal sealed class ExportPublicationHandler(ICurrentUser user, IListingRepository listings,
    IProjectRepository projects, IImageRepository images, IPublicationHistory history, IPublicationWriter writer,
    ILogger<ExportPublicationHandler> logger) : ICommandHandler<ExportPublicationCommand, ImageContent>
{
    public async Task<ImageContent> HandleAsync(ExportPublicationCommand command, CancellationToken token)
    {
        var owner = user.UserId;
        var draft = await listings.FindAsync(owner, command.DraftId, token) ?? throw new KeyNotFoundException();
        if (draft.Version != command.Version)
        {
            throw new InvalidOperationException("Stale selection.");
        }

        var revision = (await listings.ReadAsync(owner, draft.Id, token)).Single(r => r.Version == draft.Version);
        var project = await projects.FindAsync(owner, draft.ProjectId, token) ?? throw new KeyNotFoundException();
        var source = revision.Source;
        if (project.ArchivedAtUtc != null || (!command.Settings.Draft &&
            (source.Author != project.Author || source.License != project.License
                || source.ModelUrl != project.ModelUrl || source.OriginalUrl != project.OriginalUrl)))
        {
            throw new InvalidOperationException("Project or attribution changed.");
        }

        command.Settings.Validate(revision, project.Design);
        foreach (var photo in command.Settings.Photos)
        {
            var asset = await images.GetAsync(owner, photo.Id, token);
            PublicationSettings.CheckPhoto(asset, project.Id, photo.VersionId);
        }

        var export = new PublicationExport(Guid.NewGuid(), owner, draft.Id, revision.Version, DateTime.UtcNow,
            source.Language, source.Platform, command.Settings);
        var file = await writer.BuildAsync(export, revision, token);
        try
        {
            await history.AddAsync(export, token);
            logger.LogInformation("Prepared publication {Id} revision {Version} as {Label} with {Count} photos",
                export.Id, export.Version, export.Settings.Label, export.Settings.Photos.Length);
            return file;
        }
        catch
        {
            await file.Stream.DisposeAsync();
            throw;
        }
    }
}
