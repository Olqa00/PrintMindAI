using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Filaments.Queries.GetSpoolById;

public sealed class GetSpoolByIdQueryHandler(
    ICurrentUser user,
    ILogger<GetSpoolByIdQueryHandler> logger,
    ISpoolReader reader) : IQueryHandler<GetSpoolByIdQuery, SpoolView?>
{
    public Task<SpoolView?> HandleAsync(GetSpoolByIdQuery query, CancellationToken token)
    {
        logger.LogDebug("Looking up spool {SpoolId}", query.Id);
        return reader.FindAsync(user.UserId, query.Id, token);
    }
}
