using Tap.Shared.Abstractions;
using Tap.Shared.Dtos;
using Tap.Workflow.Core.Model;
using Tap.Workflow.Core.Steps;
using Tap.Workflow.Core.Store;

namespace Tap.Workflow.Core.Engine;

/// <summary>
/// Minimal workflow orchestrator: Start, Resume, and run steps until Wait/Retry/Fail.
/// </summary>
public sealed class WorkflowEngine
{
    private readonly IWorkflowStore _store;
    private readonly IStepRunner _stepRunner;

    public WorkflowEngine(IWorkflowStore store, IStepRunner stepRunner)
    {
        _store = store;
        _stepRunner = stepRunner;
    }

    public async Task<StepResultDto> StartWorkflowAsync(string flowName, string txId, string firstStepId, string? contextJson = null, CancellationToken cancellationToken = default)
    {
        var instance = new WorkflowInstance
        {
            TxId = txId,
            CurrentStepId = firstStepId,
            ContextJson = contextJson
        };

        await _store.SaveAsync(instance, cancellationToken);
        return await RunUntilWaitAsync(instance, cancellationToken);
    }

    public async Task<StepResultDto?> ResumeWorkflowAsync(string txId, SignalDto signal, CancellationToken cancellationToken = default)
    {
        var instance = await _store.LoadAsync(txId, cancellationToken);
        if (instance is null)
        {
            return null;
        }

        if (instance.WaitCondition is not null && !string.Equals(instance.WaitCondition.SignalName, signal.Name, StringComparison.OrdinalIgnoreCase))
        {
            return new StepResultDto
            {
                Status = StepStatus.Fail,
                CurrentStepId = instance.CurrentStepId,
                ErrorMessage = $"Signal '{signal.Name}' did not match wait condition '{instance.WaitCondition.SignalName}'."
            };
        }

        // Attach last signal to context for downstream validation.
        instance.ContextJson = signal.PayloadJson;
        instance.WaitCondition = null;
        await _store.SaveAsync(instance, cancellationToken);

        return await RunUntilWaitAsync(instance, cancellationToken);
    }

    private async Task<StepResultDto> RunUntilWaitAsync(WorkflowInstance instance, CancellationToken cancellationToken)
    {
        var currentStepId = instance.CurrentStepId;
        var contextJson = instance.ContextJson;

        while (true)
        {
            var result = await _stepRunner.ExecuteAsync(currentStepId, instance.TxId, contextJson, cancellationToken);

            instance.CurrentStepId = result.NextStepId ?? result.CurrentStepId;
            instance.ContextJson = result.ContextJson ?? contextJson;
            instance.WaitCondition = result.WaitCondition;

            await _store.SaveAsync(instance, cancellationToken);

            if (result.Status is StepStatus.Wait or StepStatus.Fail || result.Status == StepStatus.Retry)
            {
                return result;
            }

            if (result.Status == StepStatus.Success && string.IsNullOrEmpty(result.NextStepId))
            {
                return result;
            }

            // Continue with next step.
            currentStepId = result.NextStepId ?? result.CurrentStepId;
            contextJson = instance.ContextJson;
        }
    }
}
