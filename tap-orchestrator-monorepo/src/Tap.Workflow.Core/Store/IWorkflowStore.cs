using Tap.Workflow.Core.Model;

namespace Tap.Workflow.Core.Store;

public interface IWorkflowStore
{
    Task SaveAsync(WorkflowInstance instance, CancellationToken cancellationToken = default);

    Task<WorkflowInstance?> LoadAsync(string txId, CancellationToken cancellationToken = default);
}
