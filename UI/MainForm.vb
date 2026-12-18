Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

Public Class MainFormBase
    Inherits Form

    Protected ReadOnly InputBox As New TextBox()
    Protected ReadOnly OutputBox As New TextBox()
    Protected ReadOnly StatusLabel As New Label()
    Protected ReadOnly ChkFullToHalf As New CheckBox()
    Protected ReadOnly ChkTrimTrailing As New CheckBox()
    Protected ReadOnly ChkCollapseBlank As New CheckBox()
    Protected ReadOnly ChkRemoveEmpty As New CheckBox()
    Protected ReadOnly ChkRemoveDup As New CheckBox()
    Protected ReadOnly ChkTrimLeading As New CheckBox()
    Protected ReadOnly ChkFinalNewline As New CheckBox()

    Public Sub New()
        Text = "クリップボード整形工房(無料版)"
        Size = New Size(980, 720)
        MinimumSize = New Size(760, 560)
        StartPosition = FormStartPosition.CenterScreen
        Font = New Font("Yu Gothic UI", 10.0F)
        BuildLayout()
        AddHouseAd()
    End Sub

    Protected Overridable Sub AddHouseAd()
        Dim items = HouseAds.CommonItems()
        items.Insert(0, New HouseAdItem("クリップボード整形工房 有料版: プリセット・カスタム置換・ファイル一括整形・レポート出力(BOOTHで見る)",
                                        "https://yuta-vtuber.booth.pm/"))
        Controls.Add(New HouseAdBanner(items))
    End Sub

    Private Sub BuildLayout()
        Dim title As New Label With {.Text = "貼り付け前のテキストを一括整形(プレビューしてからコピー)",
            .Dock = DockStyle.Top, .Height = 34, .Font = New Font("Yu Gothic UI", 13.0F, FontStyle.Bold)}
        Dim optsPanel As New FlowLayoutPanel With {.Dock = DockStyle.Top, .Height = 66, .WrapContents = True}
        SetupCheck(ChkFullToHalf, "全角英数字→半角", True)
        SetupCheck(ChkTrimTrailing, "行末空白を除去", True)
        SetupCheck(ChkCollapseBlank, "連続空行を1行に", True)
        SetupCheck(ChkRemoveEmpty, "空行を全削除", False)
        SetupCheck(ChkRemoveDup, "重複行を除去", False)
        SetupCheck(ChkTrimLeading, "行頭空白を除去", False)
        SetupCheck(ChkFinalNewline, "末尾に改行", True)
        For Each c In {ChkFullToHalf, ChkTrimTrailing, ChkCollapseBlank, ChkRemoveEmpty, ChkRemoveDup, ChkTrimLeading, ChkFinalNewline}
            optsPanel.Controls.Add(c)
        Next
        Dim btnPanel As New FlowLayoutPanel With {.Dock = DockStyle.Top, .Height = 44}
        Dim btnPaste As New Button With {.Text = "クリップボードから貼り付け", .Width = 220, .Height = 36}
        AddHandler btnPaste.Click, Sub(s, e)
                                       If Clipboard.ContainsText() Then InputBox.Text = Clipboard.GetText()
                                       RunFormat()
                                   End Sub
        Dim btnFormat As New Button With {.Text = "整形プレビュー", .Width = 160, .Height = 36}
        AddHandler btnFormat.Click, Sub(s, e) RunFormat()
        Dim btnCopy As New Button With {.Text = "結果をコピー", .Width = 150, .Height = 36}
        AddHandler btnCopy.Click, Sub(s, e)
                                      If OutputBox.Text.Length > 0 Then Clipboard.SetText(OutputBox.Text)
                                      StatusLabel.Text = "整形結果をクリップボードへコピーしました。"
                                  End Sub
        btnPanel.Controls.AddRange({btnPaste, btnFormat, btnCopy})
        AddExtraButtons(btnPanel)

        Dim split As New SplitContainer With {.Dock = DockStyle.Fill, .Orientation = Orientation.Vertical}
        SetupTextBox(InputBox)
        SetupTextBox(OutputBox)
        OutputBox.ReadOnly = True
        Dim leftPanel As New Panel With {.Dock = DockStyle.Fill}
        leftPanel.Controls.Add(InputBox)
        leftPanel.Controls.Add(New Label With {.Text = "入力(貼り付け前テキスト)", .Dock = DockStyle.Top, .Height = 24})
        Dim rightPanel As New Panel With {.Dock = DockStyle.Fill}
        rightPanel.Controls.Add(OutputBox)
        rightPanel.Controls.Add(New Label With {.Text = "整形プレビュー(元テキストは変更しません)", .Dock = DockStyle.Top, .Height = 24})
        split.Panel1.Controls.Add(leftPanel)
        split.Panel2.Controls.Add(rightPanel)
        StatusLabel.Dock = DockStyle.Bottom
        StatusLabel.Height = 30
        Controls.Add(split)
        Controls.Add(StatusLabel)
        Controls.Add(btnPanel)
        Controls.Add(optsPanel)
        Controls.Add(title)
        AddHandler Shown, Sub(s, e) split.SplitterDistance = Width \ 2
    End Sub

    Protected Overridable Sub AddExtraButtons(panel As FlowLayoutPanel)
    End Sub

    Private Sub SetupCheck(chk As CheckBox, label As String, checked As Boolean)
        chk.Text = label
        chk.Checked = checked
        chk.AutoSize = True
        chk.Margin = New Padding(6, 8, 6, 4)
    End Sub

    Private Sub SetupTextBox(box As TextBox)
        box.Multiline = True
        box.Dock = DockStyle.Fill
        box.ScrollBars = ScrollBars.Both
        box.WordWrap = False
        box.Font = New Font("Consolas", 10.0F)
        box.AcceptsTab = True
    End Sub

    Protected Function CurrentOptions() As FormatOptions
        Return New FormatOptions With {
            .FullWidthToHalf = ChkFullToHalf.Checked, .TrimTrailingSpaces = ChkTrimTrailing.Checked,
            .CollapseBlankLines = ChkCollapseBlank.Checked, .RemoveEmptyLines = ChkRemoveEmpty.Checked,
            .RemoveDuplicateLines = ChkRemoveDup.Checked, .TrimLeadingSpaces = ChkTrimLeading.Checked,
            .EnsureFinalNewline = ChkFinalNewline.Checked}
    End Function

    Protected Overridable Function TransformInput(text As String) As String
        Return text
    End Function

    Protected Sub RunFormat()
        Dim result = TextFormatter.Format(TransformInput(InputBox.Text), CurrentOptions())
        OutputBox.Text = result.Text
        StatusLabel.Text = result.InputLines.ToString() & "行 → " & result.OutputLines.ToString() &
            "行 / 変更" & result.ChangedLines.ToString() & "行 / " &
            result.InputChars.ToString() & "文字 → " & result.OutputChars.ToString() & "文字"
    End Sub

    Public Overridable Sub LoadDemo()
        InputBox.Text = "ＡＢＣ　１２３  " & vbCrLf & vbCrLf & vbCrLf &
            "これはダミーの貼り付け前テキストです。  " & vbCrLf &
            "全角の英数字と行末の空白、" & vbCrLf & "連続した空行を整えます。" & vbCrLf
        RunFormat()
    End Sub
End Class
