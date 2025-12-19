Namespace Legacy
    Public Module LegacyCommon
        Public Function NormalizeContext(contextJson As String) As String
            If String.IsNullOrWhiteSpace(contextJson) Then
                Return "{}"
            End If

            Return contextJson
        End Function
    End Module
End Namespace
