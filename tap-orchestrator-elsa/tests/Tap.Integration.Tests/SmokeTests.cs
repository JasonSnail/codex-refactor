using Tap.Workflow.Host.Elsa;
using Xunit;

namespace Tap.Integration.Tests;

public class SmokeTests
{
    [Fact]
    public void Host_BootstrapPlaceholder()
    {
        // Placeholder: ensure assembly loads.
        Assert.True(typeof(Program).Assembly.FullName?.Length > 0);
    }
}
