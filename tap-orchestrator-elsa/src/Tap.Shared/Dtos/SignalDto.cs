using System.Text.Json.Serialization;

namespace Tap.Shared.Dtos;

public sealed class SignalDto
{
    [JsonPropertyName("txId")]
    public string TxId { get; init; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("machineId")]
    public string MachineId { get; init; } = string.Empty;

    [JsonPropertyName("messageId")]
    public string MessageId { get; init; } = string.Empty;

    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; init; }

    [JsonPropertyName("payloadJson")]
    public string PayloadJson { get; init; } = "{}";
}
