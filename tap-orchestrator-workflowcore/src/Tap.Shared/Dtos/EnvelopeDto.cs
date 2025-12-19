using System.Text.Json.Serialization;

namespace Tap.Shared.Dtos;

public sealed class EnvelopeDto
{
    [JsonPropertyName("messageId")]
    public string MessageId { get; init; } = string.Empty;

    [JsonPropertyName("machineId")]
    public string MachineId { get; init; } = string.Empty;

    [JsonPropertyName("source")]
    public string Source { get; init; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; init; } = string.Empty;

    [JsonPropertyName("txId")]
    public string TxId { get; init; } = string.Empty;

    [JsonPropertyName("causationId")]
    public string? CausationId { get; init; }

    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; init; }

    [JsonPropertyName("payload")]
    public string PayloadJson { get; init; } = "{}";
}
