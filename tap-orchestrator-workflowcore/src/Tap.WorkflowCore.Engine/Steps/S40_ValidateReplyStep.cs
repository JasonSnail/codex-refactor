using Tap.Shared.Abstractions;
using Tap.Shared.Dtos;

namespace Tap.WorkflowCore.Engine.Steps;

public sealed class S40_ValidateReplyStep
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
