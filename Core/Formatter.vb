Imports System
Imports System.Collections.Generic
Imports System.Text

Public Class FormatOptions
    Public Property TrimTrailingSpaces As Boolean = True
    Public Property CollapseBlankLines As Boolean = True
    Public Property RemoveEmptyLines As Boolean = False
    Public Property RemoveDuplicateLines As Boolean = False
    Public Property FullWidthToHalf As Boolean = True
    Public Property TrimLeadingSpaces As Boolean = False
    Public Property EnsureFinalNewline As Boolean = True
End Class

Public Class FormatResult
    Public Property Text As String = ""
    Public Property InputLines As Integer
    Public Property OutputLines As Integer
    Public Property ChangedLines As Integer
    Public Property InputChars As Integer
    Public Property OutputChars As Integer
End Class

Public Module TextFormatter
    Public Function SplitLines(text As String) As List(Of String)
        Dim normalized = If(text, "").Replace(vbCrLf, vbLf).Replace(vbCr, vbLf)
        Return New List(Of String)(normalized.Split({vbLf}, StringSplitOptions.None))
    End Function

    Public Function FullToHalf(text As String) As String
        Dim sb As New StringBuilder()
        For Each ch In If(text, "")
            Dim code = AscW(ch)
            If code = &H3000 Then
                sb.Append(" "c)
            ElseIf code >= &HFF01 AndAlso code <= &HFF5E Then
                sb.Append(ChrW(code - &HFEE0))
            Else
                sb.Append(ch)
            End If
        Next
        Return sb.ToString()
    End Function

    Public Function Format(text As String, opts As FormatOptions) As FormatResult
        If opts Is Nothing Then opts = New FormatOptions()
        Dim input = If(text, "")
        Dim lines = SplitLines(input)
        Dim inputCount = lines.Count
        If input.EndsWith(vbLf) OrElse input.EndsWith(vbCr) Then inputCount -= 1
        Dim out As New List(Of String)()
        Dim seen As New HashSet(Of String)()
        Dim prevBlank = False
        For Each raw In lines
            Dim line = raw
            If opts.FullWidthToHalf Then line = FullToHalf(line)
            If opts.TrimLeadingSpaces Then line = line.TrimStart(" "c, ChrW(9))
            If opts.TrimTrailingSpaces Then line = line.TrimEnd(" "c, ChrW(9))
            Dim blank = (line.Trim().Length = 0)
            If blank Then
                If opts.RemoveEmptyLines Then Continue For
                If opts.CollapseBlankLines AndAlso prevBlank Then Continue For
                line = ""
            End If
            If opts.RemoveDuplicateLines AndAlso Not blank Then
                If seen.Contains(line) Then Continue For
                seen.Add(line)
            End If
            out.Add(line)
            prevBlank = blank
        Next
        While out.Count > 0 AndAlso out(out.Count - 1) = ""
            out.RemoveAt(out.Count - 1)
        End While
        Dim resultText = String.Join(vbCrLf, out)
        If opts.EnsureFinalNewline AndAlso resultText.Length > 0 Then resultText &= vbCrLf
        Dim changed = 0
        Dim maxN = Math.Max(lines.Count, out.Count)
        For i = 0 To maxN - 1
            Dim a = If(i < lines.Count, lines(i), Nothing)
            Dim b = If(i < out.Count, out(i), Nothing)
            If a <> b Then changed += 1
        Next
        Return New FormatResult With {
            .Text = resultText, .InputLines = Math.Max(0, inputCount),
            .OutputLines = out.Count, .ChangedLines = changed,
            .InputChars = input.Length, .OutputChars = resultText.Length}
    End Function
End Module
