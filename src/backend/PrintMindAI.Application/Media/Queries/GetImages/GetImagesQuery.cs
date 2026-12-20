using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Media.Queries.GetImages;

public sealed record GetImagesQuery(bool Trash) : IQuery<ImageView[]>;
