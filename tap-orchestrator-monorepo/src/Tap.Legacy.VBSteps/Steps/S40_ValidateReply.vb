Imports Tap.Shared.Abstractions
Imports Tap.Shared.Dtos

Namespace Steps
    Public Module S40_ValidateReply
        Public Function RunAsync(txId As String, contextJson As String, cancellationToken As Threading.CancellationToken) As Task(Of StepResultDto)
            cancellationToken.ThrowIfCancellationRequested()

            ' Placeholder validation: accept any reply for now.
            Dim result = New StepResultDto With {
                .Status = StepStatus.Success,
                .CurrentStepId = "S40_ValidateReply",
                .NextStepId = "S90_End",
                .ContextJson = contextJson
            }

            Return Task.FromResult(result)
        End Function
    End Module
End Namespace
