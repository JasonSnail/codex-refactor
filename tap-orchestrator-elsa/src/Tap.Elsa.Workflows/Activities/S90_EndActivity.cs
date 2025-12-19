using Tap.Shared.Abstractions;
using Tap.Shared.Dtos;

namespace Tap.Elsa.Workflows.Activities;

public sealed class S90_EndActivity
{
    public Task<StepResultDto> RunAsync(string txId, string? contextJson, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(new StepResultDto
        {
            Status = StepStatus.Success,
            CurrentStepId = "S90_End",
            ContextJson = contextJson
        });
    }
}
