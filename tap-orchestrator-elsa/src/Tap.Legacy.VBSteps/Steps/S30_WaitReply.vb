Imports Tap.Shared.Abstractions
Imports Tap.Shared.Dtos

Namespace Steps
    Public Module S30_WaitReply
        Public Function RunAsync(txId As String, contextJson As String, cancellationToken As Threading.CancellationToken) As Task(Of StepResultDto)
            cancellationToken.ThrowIfCancellationRequested()

            Dim waitCondition = New WaitConditionDto With {
                .SignalName = "EQP.REPLY.S2F41",
                .Timeout = TimeSpan.FromSeconds(30)
            }

            Dim result = New StepResultDto With {
                .Status = StepStatus.Wait,
                .CurrentStepId = "S30_WaitReply",
                .WaitCondition = waitCondition,
                .ContextJson = contextJson
            }

            Return Task.FromResult(result)
        End Function
    End Module
End Namespace
