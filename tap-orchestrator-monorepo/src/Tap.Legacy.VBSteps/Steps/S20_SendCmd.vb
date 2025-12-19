Imports Tap.Shared.Abstractions
Imports Tap.Shared.Dtos

Namespace Steps
    Public Module S20_SendCmd
        Public Function RunAsync(txId As String, contextJson As String, cancellationToken As Threading.CancellationToken) As Task(Of StepResultDto)
            cancellationToken.ThrowIfCancellationRequested()

            ' Placeholder: Outbox write happens here in real implementation.
            Dim result = New StepResultDto With {
                .Status = StepStatus.Success,
                .CurrentStepId = "S20_SendCmd",
                .NextStepId = "S30_WaitReply",
                .ContextJson = contextJson
            }

            Return Task.FromResult(result)
        End Function
    End Module
End Namespace
