using Tap.Shared.Dtos;

namespace Tap.Workflow.Core.Steps;

public interface IStepRunner
{
    Task<StepResultDto> ExecuteAsync(string stepId, string txId, string? contextJson, CancellationToken cancellationToken = default);
}
