using System.Collections.Concurrent;

namespace Tap.Nats.Integration.Inbound;

public sealed class InboxStore
{
    private readonly ConcurrentDictionary<string, byte> _seen = new(StringComparer.OrdinalIgnoreCase);

    public bool TryAdd(string messageId) => _seen.TryAdd(messageId, 0);
}
