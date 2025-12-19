Imports Tap.Shared.Dtos
Imports Tap.Runtime.VB.Interop

Namespace EventHub
    Public Class TapEventHub
        Private ReadOnly _txRegistry As TxRegistry
        Private ReadOnly _client As WorkflowClient

        Public Sub New(txRegistry As TxRegistry, client As WorkflowClient)
            _txRegistry = txRegistry
            _client = client
        End Sub

        Public Async Function OnInboundEvent(envelope As EnvelopeDto) As Task
            Dim txId = _txRegistry.EnsureTxId(envelope)

            If String.IsNullOrWhiteSpace(envelope.TxId) Then
                Await _client.StartWorkflowAsync("TapProcessWorkflow", txId, envelope.PayloadJson)
            Else
                Dim signal = New SignalDto With {
                    .TxId = txId,
                    .Name = envelope.Type,
                    .MachineId = envelope.MachineId,
                    .MessageId = envelope.MessageId,
                    .Timestamp = envelope.Timestamp,
                    .PayloadJson = envelope.PayloadJson
                }
                Await _client.PublishEventAsync(txId, signal)
            End If
        End Function
    End Class
End Namespace
