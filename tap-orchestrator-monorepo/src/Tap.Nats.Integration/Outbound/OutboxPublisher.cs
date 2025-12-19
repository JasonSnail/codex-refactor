namespace Tap.Nats.Integration.Outbound;

/// <summary>
/// Publishes pending outbox messages; swap publish delegate with real NATS client later.
/// </summary>
public sealed class OutboxPublisher
{
    private readonly OutboxStore _store;
    private readonly Func<OutboxMessage, Task> _publish;

    public OutboxPublisher(OutboxStore store, Func<OutboxMessage, Task> publish)
    {
        _store = store;
        _publish = publish;
    }

    public async Task PublishPendingAsync(CancellationToken cancellationToken = default)
    {
        var pending = _store.Drain();
        foreach (var message in pending)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await _publish(message);
        }
    }
}
