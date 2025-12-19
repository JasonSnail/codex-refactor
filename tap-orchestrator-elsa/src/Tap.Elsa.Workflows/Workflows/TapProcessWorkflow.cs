using Tap.Elsa.Workflows.Activities;

namespace Tap.Elsa.Workflows.Workflows;

/// <summary>
/// Placeholder workflow definition for TAP flow (S10 → S20 → S30 Wait → S40 → S90).
/// Replace with real Elsa workflow when Elsa packages are wired.
/// </summary>
public sealed class TapProcessWorkflow
{
    public static string Id => "TapProcessWorkflow";

    // TODO: implement Elsa IWorkflow when Elsa is referenced.
    public static IReadOnlyList<Type> Activities => new[]
    {
        typeof(S10_PrecheckActivity),
        typeof(S20_SendCmdActivity),
        typeof(S30_WaitReplyActivity),
        typeof(S40_ValidateReplyActivity),
        typeof(S90_EndActivity)
    };
}
