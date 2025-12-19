using Tap.Shared.Abstractions;
using Tap.Shared.Dtos;

namespace Tap.Elsa.Workflows.Activities;

/// <summary>
/// Placeholder Activity wrapping VB Step S10.
/// </summary>
public sealed class S10_PrecheckActivity
{
    public Task<StepResultDto> RunAsync(string txId, string? contextJson, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(new StepResultDto
        {
            Status = StepStatus.Success,
            CurrentStepId = "S10_Precheck",
            NextStepId = "S20_SendCmd",
            ContextJson = contextJson
        });
    }
}
