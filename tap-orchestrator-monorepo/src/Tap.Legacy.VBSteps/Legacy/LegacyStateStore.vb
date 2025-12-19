Imports System.Collections.Concurrent

Namespace Legacy
    Public Class LegacyStateStore
        Private ReadOnly _store As ConcurrentDictionary(Of String, String)

        Public Sub New()
            _store = New ConcurrentDictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
        End Sub

        Public Function GetContext(txId As String) As String
            Dim value As String = "{}"
            _store.TryGetValue(txId, value)
            Return value
        End Function

        Public Sub SetContext(txId As String, contextJson As String)
            _store(txId) = contextJson
        End Sub
    End Class
End Namespace
