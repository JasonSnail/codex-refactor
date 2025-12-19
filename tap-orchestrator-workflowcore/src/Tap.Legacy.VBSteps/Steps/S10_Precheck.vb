Imports Tap.Shared.Abstractions
Imports Tap.Shared.Dtos

Namespace Steps
    Public Module S10_Precheck
        Public Function RunAsync(txId As String, contextJson As String, cancellationToken As Threading.CancellationToken) As Task(Of StepResultDto)
            cancellationToken.ThrowIfCancellationRequested()

            Dim result = New StepResultDto With {
                .Status = StepStatus.Success,
                .CurrentStepId = "S10_Precheck",
                .NextStepId = "S20_SendCmd",
                .ContextJson = contextJson
            }

            Return Task.FromResult(result)
        End Function
    End Module
End Namespace
