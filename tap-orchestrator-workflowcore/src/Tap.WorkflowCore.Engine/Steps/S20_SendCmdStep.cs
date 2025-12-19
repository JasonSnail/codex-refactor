using Tap.Shared.Abstractions;
using Tap.Shared.Dtos;

namespace Tap.WorkflowCore.Engine.Steps;

public sealed class S20_SendCmdStep
{
    public Task<StepResultDto> RunAsync(string txId, string? contextJson, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(new StepResultDto
        {
            Status = StepStatus.Success,
            CurrentStepId = "S20_SendCmd",
            NextStepId = "S30_WaitReply",
            ContextJson = contextJson
        });
    }
}
