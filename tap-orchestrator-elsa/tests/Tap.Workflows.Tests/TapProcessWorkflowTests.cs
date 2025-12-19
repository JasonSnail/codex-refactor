using Tap.Elsa.Workflows.Workflows;
using Xunit;

namespace Tap.Workflows.Tests;

public class TapProcessWorkflowTests
{
    [Fact]
    public void Workflow_HasExpectedActivities()
    {
        Assert.Contains(TapProcessWorkflow.Activities, t => t.Name.Contains("S30_WaitReply"));
    }
}
