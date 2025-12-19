using System.Collections.Concurrent;
using Tap.Workflow.Core.Model;

namespace Tap.Workflow.Core.Store;

public sealed class InMemoryWorkflowStore : IWorkflowStore
{
    private readonly ConcurrentDictionary<string, WorkflowInstance> _store = new(StringComparer.OrdinalIgnoreCase);

    public Task SaveAsync(WorkflowInstance instance, CancellationToken cancellationToken = default)
    {
        _store[instance.TxId] = instance;
        return Task.CompletedTask;
    }

    public Task<WorkflowInstance?> LoadAsync(string txId, CancellationToken cancellationToken = default)
    {
        _store.TryGetValue(txId, out var instance);
        return Task.FromResult(instance);
    }
}
