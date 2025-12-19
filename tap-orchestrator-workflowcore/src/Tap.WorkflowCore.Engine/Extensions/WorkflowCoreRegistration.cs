using Microsoft.Extensions.DependencyInjection;

namespace Tap.WorkflowCore.Engine.Extensions;

/// <summary>
/// Placeholder DI registration for Workflow Core engine and steps.
/// </summary>
public static class WorkflowCoreRegistration
{
    public static IServiceCollection AddTapWorkflowCore(this IServiceCollection services)
    {
        // TODO: register Workflow Core services and workflows when package is referenced.
        return services;
    }
}
