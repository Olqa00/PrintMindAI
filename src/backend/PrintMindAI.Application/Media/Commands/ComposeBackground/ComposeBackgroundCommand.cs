using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Media.Commands.ComposeBackground;

public sealed record ComposeBackgroundCommand(Guid Id, byte[] Mask, int Width, int Height,
    string Style, int Variant, Guid? SourceId, bool Approved) : ICommand<Guid>;
