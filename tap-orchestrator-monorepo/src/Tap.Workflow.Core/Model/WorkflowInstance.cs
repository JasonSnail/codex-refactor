using Tap.Shared.Dtos;

namespace Tap.Workflow.Core.Model;

public sealed class WorkflowInstance
{
    public string TxId { get; init; } = string.Empty;
    public string CurrentStepId { get; set; } = string.Empty;
    public string? ContextJson { get; set; }
    public WaitConditionDto? WaitCondition { get; set; }
}
