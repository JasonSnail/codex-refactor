using System.Collections.Concurrent;

namespace Tap.Nats.Integration.Inbound;

/// <summary>
/// In-memory inbox store for messageId de-duplication.
/// </summary>
public sealed class InboxStore
{
    private readonly ConcurrentDictionary<string, byte> _seen = new(StringComparer.OrdinalIgnoreCase);

    public bool TryAdd(string messageId) => _seen.TryAdd(messageId, 0);
}
