using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Media.Commands.UploadImage;

public sealed record UploadImageCommand(string Name, string MediaType, byte[] Data,
    Guid? ProjectId, Guid? JobId) : ICommand<Guid>;
