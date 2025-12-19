using Tap.Shared.Abstractions;
using Tap.Shared.Dtos;

namespace Tap.WorkflowCore.Engine.Steps;

public sealed class S30_WaitReplyStep
{
    public Task<StepResultDto> RunAsync(string txId, string? contextJson, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult(new StepResultDto
        {
            Status = StepStatus.Wait,
            CurrentStepId = "S30_WaitReply",
            ContextJson = contextJson,
            WaitCondition = new WaitConditionDto
            {
                SignalName = "EQP.REPLY.S2F41",
                Timeout = TimeSpan.FromSeconds(30)
            }
        });
    }
}
