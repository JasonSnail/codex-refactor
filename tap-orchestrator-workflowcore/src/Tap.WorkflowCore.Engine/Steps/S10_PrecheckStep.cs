using Tap.Shared.Abstractions;
using Tap.Shared.Dtos;

namespace Tap.WorkflowCore.Engine.Steps;

public sealed class S10_PrecheckStep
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
