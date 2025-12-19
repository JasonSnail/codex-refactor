using System.Collections.Concurrent;

namespace Tap.Nats.Integration.Outbound;

public sealed class OutboxStore
{
    private readonly ConcurrentQueue<OutboxMessage> _pending = new();

    public void Add(OutboxMessage message)
    {
        _pending.Enqueue(message);
    }

    public IReadOnlyList<OutboxMessage> Drain()
    {
        var drained = new List<OutboxMessage>();
        while (_pending.TryDequeue(out var message))
        {
            drained.Add(message);
        }

        return drained;
    }
}

public sealed record OutboxMessage(string MessageId, string Subject, string Body);
