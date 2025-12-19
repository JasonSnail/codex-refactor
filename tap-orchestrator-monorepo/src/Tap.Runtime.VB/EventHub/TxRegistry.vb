Imports System.Collections.Concurrent
Imports Tap.Shared.Dtos

Namespace EventHub
    Public Class TxRegistry
        Private ReadOnly _map As ConcurrentDictionary(Of String, String)

        Public Sub New()
            _map = New ConcurrentDictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
        End Sub

        Public Function EnsureTxId(envelope As EnvelopeDto) As String
            If Not String.IsNullOrWhiteSpace(envelope.TxId) Then
                _map(envelope.TxId) = envelope.TxId
                Return envelope.TxId
            End If

            Dim txId = Guid.NewGuid().ToString()
            _map(txId) = txId
            Return txId
        End Function
    End Class
End Namespace
