using Tap.WorkflowCore.Engine.Steps;

namespace Tap.WorkflowCore.Engine.Workflows;

/// <summary>
/// Placeholder Workflow Core definition for TAP flow (S10→S20→S30 Wait→S40→S90).
/// Replace with real IWorkflow when Workflow Core is added.
/// </summary>
public sealed class TapProcessWorkflow
{
    public static string Id => "TapProcessWorkflow";

    public static IReadOnlyList<Type> Steps => new[]
    {
        typeof(S10_PrecheckStep),
        typeof(S20_SendCmdStep),
        typeof(S30_WaitReplyStep),
        typeof(S40_ValidateReplyStep),
        typeof(S90_EndStep)
    };
}
