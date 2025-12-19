Imports Tap.Shared.Dtos

Namespace Interop
    Public Class WorkflowClient
        Public Async Function StartWorkflowAsync(flowName As String, txId As String, contextJson As String) As Task
            ' TODO: call Workflow Core host API.
            Await Task.CompletedTask
        End Function

        Public Async Function PublishEventAsync(txId As String, signal As SignalDto) As Task
            ' TODO: call Workflow Core PublishEvent API.
            Await Task.CompletedTask
        End Function
    End Class
End Namespace
