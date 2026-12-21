using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Media;

namespace PrintMindAI.Application.Media.Commands.CreateEditedVersion;

public sealed record CreateEditedVersionCommand(Guid Id, ImageEditRecipe Recipe) : ICommand<Guid>;
