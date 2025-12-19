Imports Tap.Shared.Dtos
Imports Tap.Workflow.Core.Engine

Namespace Interop
    Public Class WorkflowClient
        Private ReadOnly _engine As WorkflowEngine

        Public Sub New(engine As WorkflowEngine)
            _engine = engine
        End Sub

        Public Async Function StartWorkflowAsync(flowName As String, txId As String, firstStepId As String, contextJson As String) As Task(Of StepResultDto)
            Return Await _engine.StartWorkflowAsync(flowName, txId, firstStepId, contextJson)
        End Function

        Public Async Function ResumeWorkflowAsync(txId As String, signal As SignalDto) As Task(Of StepResultDto)
            Dim result = Await _engine.ResumeWorkflowAsync(txId, signal)
            If result Is Nothing Then
                Throw New InvalidOperationException($"Workflow not found: {txId}")
            End If

            Return result
        End Function
    End Class
End Namespace
