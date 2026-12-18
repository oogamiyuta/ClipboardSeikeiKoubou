Imports System
Imports System.Collections.Generic
Imports System.IO
Imports System.Text

Public Module SelfTestRunner
    Private _pass As Integer
    Private _fail As Integer
    Private ReadOnly _lines As New List(Of String)()
    Private Sub Check(name As String, condition As Boolean)
        If condition Then
            _pass += 1 : _lines.Add("PASS: " & name)
        Else
            _fail += 1 : _lines.Add("FAIL: " & name)
        End If
    End Sub
    Public Function Run(outDir As String) As Integer
        _pass = 0 : _fail = 0 : _lines.Clear()
        Try
            RunChecks(outDir)
        Catch ex As Exception
            Check("例外なし(" & ex.Message & ")", False)
        End Try
        Directory.CreateDirectory(outDir)
        Dim report = "selftest: " & _pass.ToString() & "/" & (_pass + _fail).ToString() & " passed" & vbLf & String.Join(vbLf, _lines) & vbLf
        File.WriteAllText(Path.Combine(outDir, "selftest-report.txt"), report, New UTF8Encoding(False))
        Console.Write(report)
        Return If(_fail = 0, 0, 1)
    End Function
    Private Sub RunChecks(outDir As String)
        Dim opts As New FormatOptions()
        Dim r1 = TextFormatter.Format("ＡＢＣ　１２３  " & vbCrLf & vbCrLf & vbCrLf & "次の行" & vbCrLf, opts)
        Check("全角英数字と全角空白を半角化", r1.Text.StartsWith("ABC 123" & vbCrLf))
        Check("行末空白を除去", Not r1.Text.Contains("123  "))
        Check("連続空行を1行に圧縮", r1.OutputLines = 3)
        Check("末尾改行を付ける", r1.Text.EndsWith(vbCrLf))
        Check("入力行数を数える", r1.InputLines = 4)
        Check("変更行数を数える", r1.ChangedLines >= 1)
        Dim o2 As New FormatOptions With {.RemoveEmptyLines = True, .FullWidthToHalf = False}
        Dim r2 = TextFormatter.Format("あ" & vbLf & vbLf & "い" & vbLf, o2)
        Check("空行を全削除", r2.OutputLines = 2)
        Dim o3 As New FormatOptions With {.RemoveDuplicateLines = True}
        Check("重複行を除去", TextFormatter.Format("同じ" & vbLf & "違う" & vbLf & "同じ", o3).OutputLines = 2)
        Dim o4 As New FormatOptions With {.TrimLeadingSpaces = True}
        Check("行頭空白を除去", TextFormatter.Format("    字下げ", o4).Text.StartsWith("字下げ"))
        Dim o5 As New FormatOptions With {.EnsureFinalNewline = False}
        Check("末尾改行なし設定", Not TextFormatter.Format("末尾なし", o5).Text.EndsWith(vbLf))
        Check("空入力で落ちない", TextFormatter.Format("", opts).Text = "")
        Check("Nothing入力で落ちない", TextFormatter.Format(Nothing, Nothing).Text = "")
        Check("半角化は日本語を壊さない", TextFormatter.FullToHalf("あいう漢字") = "あいう漢字")
        Check("全角記号を半角化", TextFormatter.FullToHalf("！？") = "!?")
        Check("改行コードを統一", TextFormatter.Format("a" & vbCr & "b" & vbCrLf & "c", opts).OutputLines = 3)
        Dim items = HouseAds.CommonItems()
        items.Insert(0, New HouseAdItem("有料版の案内(ダミー)", "https://yuta-vtuber.booth.pm/"))
        Check("自社広告バナーの検証OK", HouseAds.Validate(items).Count = 0)
    End Sub
End Module
