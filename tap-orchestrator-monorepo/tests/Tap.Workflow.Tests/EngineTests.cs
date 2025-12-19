using Tap.Shared.Abstractions;
using Tap.Shared.Dtos;
using Tap.Workflow.Core.Engine;
using Tap.Workflow.Core.Steps;
using Tap.Workflow.Core.Store;
using Xunit;

namespace Tap.Workflow.Tests;

public class EngineTests
{
    [Fact]
    public async Task StartWorkflow_RunsUntilWait()
    {
        var store = new InMemoryWorkflowStore();
        var runner = new FakeStepRunner();
        var engine = new WorkflowEngine(store, runner);

        var result = await engine.StartWorkflowAsync("Test", "tx-1", "S10");

        Assert.Equal(StepStatus.Wait, result.Status);
        Assert.Equal("PING", result.WaitCondition?.SignalName);
    }

    [Fact]
    public async Task ResumeWorkflow_ContinuesAfterWait()
    {
        var store = new InMemoryWorkflowStore();
        var runner = new FakeStepRunner();
        var engine = new WorkflowEngine(store, runner);

        await engine.StartWorkflowAsync("Test", "tx-1", "S10");
        var signal = new SignalDto
        {
            TxId = "tx-1",
            Name = "PING",
            MachineId = "EQP-A",
            MessageId = Guid.NewGuid().ToString(),
            Timestamp = DateTime.UtcNow,
            PayloadJson = "{}"
        };

        var resumeResult = await engine.ResumeWorkflowAsync("tx-1", signal);

        Assert.NotNull(resumeResult);
        Assert.Equal(StepStatus.Success, resumeResult!.Status);
        Assert.Null(resumeResult.NextStepId);
    }

    private sealed class FakeStepRunner : IStepRunner
    {
        public Task<StepResultDto> ExecuteAsync(string stepId, string txId, string? contextJson, CancellationToken cancellationToken = default)
        {
            return stepId switch
            {
                "S10" => Task.FromResult(new StepResultDto
                {
                    Status = StepStatus.Success,
                    CurrentStepId = "S10",
                    NextStepId = "S30"
                }),
                "S30" => Task.FromResult(new StepResultDto
                {
                    Status = StepStatus.Wait,
                    CurrentStepId = "S30",
                    WaitCondition = new WaitConditionDto { SignalName = "PING" }
                }),
                "S40" => Task.FromResult(new StepResultDto
                {
                    Status = StepStatus.Success,
                    CurrentStepId = "S40"
                }),
                _ => Task.FromResult(new StepResultDto
                {
                    Status = StepStatus.Success,
                    CurrentStepId = stepId
                })
            };
        }
    }
}
