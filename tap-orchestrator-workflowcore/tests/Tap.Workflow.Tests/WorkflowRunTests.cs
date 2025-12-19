using Tap.WorkflowCore.Engine.Workflows;
using Xunit;

namespace Tap.Workflow.Tests;

public class WorkflowRunTests
{
    [Fact]
    public void Workflow_HasSteps()
    {
        Assert.Contains(TapProcessWorkflow.Steps, t => t.Name.Contains("S30_WaitReply"));
    }
}
