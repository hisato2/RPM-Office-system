Public Class 業務スタッフ管理表印刷
    Private row, col As Integer   'rowT:dTbl用のrow変数。
    Public dTbl発注表 As DataTable
    Public dAdp発注表 As SqlClient.SqlDataAdapter
    Public dView発注表 As DataView
    '===============================================================================
    '
    '   業務スタッフ管理表印刷
    '
    '===============================================================================
    Private Sub 業務業務管理登録_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        PrinterSet = False
        '========================================
        '   発注表
        '========================================
        dAdp発注表 = New SqlClient.SqlDataAdapter("SELECT スタッフ名,業務内容,発注日,納期 From 業務管理", cn)
        dTbl発注表 = New DataTable
        dAdp発注表.Fill(dTbl発注表)
        For Me.col = 1 To 24
            dTbl発注表.Columns.Add("X" + Trim(Str(Me.col)))
        Next
        dView発注表 = New DataView(dTbl発注表, "", "", DataViewRowState.CurrentRows)
        Dgv発注表.DataSource = dView発注表
        For Me.col = 0 To 23
            Dgv発注表.Columns(Me.col + 4).Width = 21
            If (Me.col Mod 4) = 0 Then Dgv発注表.Columns(Me.col + 4).DefaultCellStyle.BackColor = Color.Yellow
        Next
        Dgv発注表.Columns("スタッフ名").Width = 80 : Dgv発注表.Columns("スタッフ名").Visible = True
        Dgv発注表.Columns("業務内容").Width = 210 : Dgv発注表.Columns("業務内容").Visible = True
        Dgv発注表.Columns("発注日").Width = 70 : Dgv発注表.Columns("発注日").Visible = True
        Dgv発注表.Columns("納期").Width = 70 : Dgv発注表.Columns("納期").Visible = True
        Call スケジュール表示()
    End Sub
    '===============================================================================
    '
    '   スケジュール表示
    '
    '===============================================================================
    Private Sub スケジュール表示()
        Dim 開始月, 月, Date1, Date2 As String
        Dim 開始日 As Date
        Dim 開始日1, 開始日7 As String
        開始日 = DTP開始日.Text
        開始月 = Format(開始日, "yyyy/MM")
        開始日1 = 開始月 + "/01"
        開始日 = 開始日.AddMonths(7)
        開始月 = Format(開始日, "yyyy/MM")
        開始日7 = 開始月 + "/01"
        条件 = "発注日<'" + 開始日7 + "' and 納期>='" + 開始日1 + "'"
        dView発注表 = New DataView(dTbl発注表, 条件, "スタッフ名 ASC", DataViewRowState.CurrentRows)
        Dgv発注表.DataSource = dView発注表
        開始日 = DTP開始日.Text
        For Me.col = 1 To 24
            dTbl発注表.Columns(Me.col + 3).ColumnName = "X" + Str(Me.col)
        Next

        For Me.col = 0 To 23
            If Me.col <> 0 And (Me.col Mod 4) = 0 Then
                開始日 = 開始日.AddMonths(1)
            End If
            開始月 = Format(開始日, "yyyy-MM")
            月 = Format(開始日, "MM")
            月 = Trim(Str(Val(月)))
            If Val(月) = 10 Then 月 = "o"
            If Val(月) = 11 Then 月 = "n"
            If Val(月) = 12 Then 月 = "d"
            Date1 = ""
            Date2 = ""
            If (Me.col Mod 4) = 0 Then
                Date1 = 開始月 + "-07"
                Date2 = 開始月 + "-01"
                月 = 月 + "1"
            End If
            If (Me.col Mod 4) = 1 Then
                Date1 = 開始月 + "-14"
                Date2 = 開始月 + "-08"
                月 = 月 + "2"
            End If
            If (Me.col Mod 4) = 2 Then
                Date1 = 開始月 + "-21"
                Date2 = 開始月 + "-15"
                月 = 月 + "3"
            End If
            If (Me.col Mod 4) = 3 Then
                Date1 = 開始月 + "-28"
                Date2 = 開始月 + "-22"
                月 = 月 + "4"
            End If
            dTbl発注表.Columns(Me.col + 4).ColumnName = 月
            For Me.row = 0 To dView発注表.Count - 1
                dView発注表(Me.row)(Me.col + 4) = ""
                If dView発注表(Me.row)("発注日") <= Date1 And dView発注表(Me.row)("納期") >= Date2 Then
                    dView発注表(Me.row)(Me.col + 4) = "●"
                End If
            Next
        Next
        For Me.col = 0 To 23
            Dgv発注表.Columns(Me.col + 4).Width = 20
            If (Me.col Mod 4) = 0 Then Dgv発注表.Columns(Me.col + 4).DefaultCellStyle.BackColor = Color.Yellow
        Next
    End Sub
    '===============================================================================
    '
    '   終了
    '
    '===============================================================================
    Private Sub 終了_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 終了.Click
        Dim frm As New 初期画面
        frm.Show()
        Me.Close()
    End Sub

 

    '===============================================================================
    '
    '   開始日変更に伴う再表示
    '
    '===============================================================================
    Private Sub B再表示_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B再表示.Click
        Call スケジュール表示()
    End Sub
End Class