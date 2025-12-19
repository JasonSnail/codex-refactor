using System.Text.Json.Serialization;

namespace Tap.Shared.Dtos;

public sealed class WaitConditionDto
{
    [JsonPropertyName("signalName")]
    public string SignalName { get; init; } = string.Empty;

    [JsonPropertyName("predicateJson")]
    public string? PredicateJson { get; init; }

    [JsonPropertyName("timeout")]
    public TimeSpan? Timeout { get; init; }

    [JsonPropertyName("timeoutStepId")]
    public string? TimeoutStepId { get; init; }
}
