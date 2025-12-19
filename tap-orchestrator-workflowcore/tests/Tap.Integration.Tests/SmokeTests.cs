using Tap.WorkflowCore.Host;
using Xunit;

namespace Tap.Integration.Tests;

public class SmokeTests
{
    [Fact]
    public void Host_BootstrapPlaceholder()
    {
        Assert.True(typeof(Program).Assembly.FullName?.Length > 0);
    }
}
