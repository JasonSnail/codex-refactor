Imports Tap.Shared.Dtos

Namespace Interop
    Public Class ElsaClient
        Public Async Function StartWorkflowAsync(flowName As String, txId As String, contextJson As String) As Task
            ' TODO: Call Elsa HTTP API StartWorkflow when wired.
            Await Task.CompletedTask
        End Function

        Public Async Function TriggerSignalAsync(txId As String, signal As SignalDto) As Task
            ' TODO: Call Elsa TriggerSignal API.
            Await Task.CompletedTask
        End Function
    End Class
End Namespace
