using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Tap.WorkflowCore.Engine.Extensions;

namespace Tap.WorkflowCore.Host;

public static class Program
{
    public static async Task Main(string[] args)
    {
        var builder = Host.CreateDefaultBuilder(args)
            .ConfigureServices(services =>
            {
                services.AddTapWorkflowCore();
            });

        var host = builder.Build();
        Console.WriteLine("Tap Workflow Core Host initialized (placeholder).");
        await host.RunAsync();
    }
}
