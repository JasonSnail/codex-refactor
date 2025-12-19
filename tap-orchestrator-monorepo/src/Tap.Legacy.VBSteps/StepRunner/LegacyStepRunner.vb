Imports Tap.Shared.Abstractions
Imports Tap.Shared.Dtos
Imports Tap.Workflow.Core.Steps
Imports Tap.Legacy.VBSteps.Steps

Namespace StepRunner
    Public Class LegacyStepRunner
        Implements IStepRunner

        Public Async Function ExecuteAsync(stepId As String, txId As String, contextJson As String, cancellationToken As Threading.CancellationToken) As Task(Of StepResultDto) Implements IStepRunner.ExecuteAsync
            cancellationToken.ThrowIfCancellationRequested()

            Select Case stepId
                Case "S10_Precheck"
                    Return Await S10_Precheck.RunAsync(txId, contextJson, cancellationToken)
                Case "S20_SendCmd"
                    Return Await S20_SendCmd.RunAsync(txId, contextJson, cancellationToken)
                Case "S30_WaitReply"
                    Return Await S30_WaitReply.RunAsync(txId, contextJson, cancellationToken)
                Case "S40_ValidateReply"
                    Return Await S40_ValidateReply.RunAsync(txId, contextJson, cancellationToken)
                Case "S90_End"
                    Return Await S90_End.RunAsync(txId, contextJson, cancellationToken)
                Case Else
                    Return New StepResultDto With {
                        .Status = StepStatus.Fail,
                        .CurrentStepId = stepId,
                        .ErrorMessage = $"Unknown step '{stepId}'."
                    }
            End Select
        End Function
    End Class
End Namespace
