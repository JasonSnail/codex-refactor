using Tap.Legacy.VBSteps.StepRunner;
using Tap.Workflow.Core.Engine;
using Tap.Workflow.Core.Store;

namespace Tap.Workflow.Host;

public static class Program
{
    public static async Task Main(string[] args)
    {
        var engine = CompositionRoot.BuildWorkflowEngine();

        // Placeholder boot message; wiring to hosting/DI can be added later.
        Console.WriteLine("TAP Workflow Host initialized.");

        // Keep process alive if hosting is added; for now, exit after boot.
        await Task.CompletedTask;
    }
}
