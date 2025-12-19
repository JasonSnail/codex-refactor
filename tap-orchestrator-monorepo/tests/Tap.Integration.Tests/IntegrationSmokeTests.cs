using Tap.Workflow.Host;
using Xunit;

namespace Tap.Integration.Tests;

public class IntegrationSmokeTests
{
    [Fact]
    public void CompositionRoot_BuildsEngine()
    {
        var engine = CompositionRoot.BuildWorkflowEngine();
        Assert.NotNull(engine);
    }
}
