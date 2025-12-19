using System.Text.Json;
using Tap.Shared.Dtos;

namespace Tap.Nats.Integration.Mapping;

/// <summary>
/// Maps raw JetStream payloads into EnvelopeDto; uses subject for machineId fallback.
/// </summary>
public sealed class EnvelopeParser
{
    private readonly SubjectRouter _subjectRouter;

    public EnvelopeParser(SubjectRouter subjectRouter)
    {
        _subjectRouter = subjectRouter;
    }

    public EnvelopeDto? Parse(string subject, string rawMessage)
    {
        try
        {
            var envelope = JsonSerializer.Deserialize<EnvelopeDto>(rawMessage, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (envelope is null)
            {
                return null;
            }

            return NormalizeMachine(envelope, subject);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private EnvelopeDto NormalizeMachine(EnvelopeDto envelope, string subject)
    {
        if (!string.IsNullOrWhiteSpace(envelope.MachineId))
        {
            return envelope;
        }

        return new EnvelopeDto
        {
            MessageId = envelope.MessageId,
            MachineId = _subjectRouter.GetMachineId(subject),
            Source = envelope.Source,
            Type = envelope.Type,
            TxId = envelope.TxId,
            CausationId = envelope.CausationId,
            Timestamp = envelope.Timestamp,
            PayloadJson = envelope.PayloadJson
        };
    }
}
