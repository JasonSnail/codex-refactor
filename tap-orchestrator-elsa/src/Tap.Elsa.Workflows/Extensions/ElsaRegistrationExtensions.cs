using Microsoft.Extensions.DependencyInjection;

namespace Tap.Elsa.Workflows.Extensions;

/// <summary>
/// Placeholder DI registration for Elsa workflows/activities.
/// </summary>
public static class ElsaRegistrationExtensions
{
    public static IServiceCollection AddTapElsaWorkflows(this IServiceCollection services)
    {
        // TODO: register Elsa services and workflows when Elsa packages are referenced.
        return services;
    }
}
