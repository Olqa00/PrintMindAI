using PrintMindAI.Application.Abstractions.Identity;

namespace PrintMindAI.Infrastructure.Identity;

internal sealed class LocalCurrentUser : ICurrentUser
{
    // Stable across restarts. This identifier is not an authentication credential.
    public Guid UserId { get; } = new("7fd1023b-c78c-4c93-93ea-3a94bc23d68e");
}
