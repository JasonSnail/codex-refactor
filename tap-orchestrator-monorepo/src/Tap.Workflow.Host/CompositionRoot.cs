using Tap.Legacy.VBSteps.StepRunner;
using Tap.Workflow.Core.Engine;
using Tap.Workflow.Core.Steps;
using Tap.Workflow.Core.Store;

namespace Tap.Workflow.Host;

public static class CompositionRoot
{
    public static WorkflowEngine BuildWorkflowEngine(IWorkflowStore? store = null, IStepRunner? stepRunner = null)
    {
        store ??= new InMemoryWorkflowStore();
        stepRunner ??= new LegacyStepRunner();
        return new WorkflowEngine(store, stepRunner);
    }
}
