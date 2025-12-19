Imports Tap.Shared.Dtos
Imports Tap.Runtime.VB.Interop

Namespace EventHub
    Public Class TapEventHub
        Private ReadOnly _txRegistry As TxRegistry
        Private ReadOnly _workflow As WorkflowClient

        Public Sub New(txRegistry As TxRegistry, workflow As WorkflowClient)
            _txRegistry = txRegistry
            _workflow = workflow
        End Sub

        Public Async Function OnInboundEvent(envelope As EnvelopeDto) As Task
            Dim txId = _txRegistry.EnsureTxId(envelope)

            If String.IsNullOrWhiteSpace(envelope.TxId) Then
                Await _workflow.StartWorkflowAsync("TAP-Flow", txId, "S10_Precheck", envelope.PayloadJson)
            Else
                Dim signal = New SignalDto With {
                    .TxId = txId,
                    .Name = envelope.Type,
                    .MachineId = envelope.MachineId,
                    .MessageId = envelope.MessageId,
                    .Timestamp = envelope.Timestamp,
                    .PayloadJson = envelope.PayloadJson
                }

                Await _workflow.ResumeWorkflowAsync(txId, signal)
            End If
        End Function
    End Class
End Namespace
