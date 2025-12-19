using Tap.Nats.Integration.Mapping;
using Tap.Shared.Dtos;

namespace Tap.Nats.Integration.Inbound;

/// <summary>
/// Minimal JetStream consumer stub: parse envelope, de-dup by messageId, and hand off.
/// </summary>
public sealed class JetStreamConsumer
{
    private readonly InboxStore _inboxStore;
    private readonly EnvelopeParser _parser;
    private readonly Func<EnvelopeDto, Task> _onEnvelope;

    public JetStreamConsumer(InboxStore inboxStore, EnvelopeParser parser, Func<EnvelopeDto, Task> onEnvelope)
    {
        _inboxStore = inboxStore;
        _parser = parser;
        _onEnvelope = onEnvelope;
    }

    public async Task HandleAsync(string subject, string rawMessage, CancellationToken cancellationToken = default)
    {
        var envelope = _parser.Parse(subject, rawMessage);
        if (envelope is null)
        {
            return;
        }

        if (!_inboxStore.TryAdd(envelope.MessageId))
        {
            return; // duplicate
        }

        await _onEnvelope(envelope);
    }
}
