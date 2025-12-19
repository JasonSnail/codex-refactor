using System.Text.Json.Serialization;
using Tap.Shared.Abstractions;

namespace Tap.Shared.Dtos;

public sealed class StepResultDto
{
    [JsonPropertyName("status")]
    public StepStatus Status { get; init; }

    [JsonPropertyName("currentStepId")]
    public string CurrentStepId { get; init; } = string.Empty;

    [JsonPropertyName("nextStepId")]
    public string? NextStepId { get; init; }

    [JsonPropertyName("contextJson")]
    public string? ContextJson { get; init; }

    [JsonPropertyName("waitCondition")]
    public WaitConditionDto? WaitCondition { get; init; }

    [JsonPropertyName("retryDelay")]
    public TimeSpan? RetryDelay { get; init; }

    [JsonPropertyName("errorCode")]
    public string? ErrorCode { get; init; }

    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; init; }
}
