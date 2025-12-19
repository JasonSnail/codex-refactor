using Tap.Shared.Abstractions;
using Tap.Shared.Dtos;

namespace Tap.Elsa.Workflows.Activities;

/// <summary>
/// Placeholder validation activity; replace with payload checks.
/// </summary>
public sealed class S40_ValidateReplyActivity
{
    public Task<StepResultDto> RunAsync(string txId, string? contextJson, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(new StepResultDto
        {
            Status = StepStatus.Success,
            CurrentStepId = "S40_ValidateReply",
            NextStepId = "S90_End",
            ContextJson = contextJson
        });
    }
}
