Public Class 総務入金印刷
    Private col, row As Integer
    Private 当月, 入金月 As String
    Private 請求月 As String
    Private 入金日, 請求日 As Date
    Private skip As Boolean = True
    Private row営業管理 As Integer
    '===============================================================================
    '
    '   初期設定
    '
    '===============================================================================
    Private Sub 営業部請求書発行_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        条件 = ""
        '===============================================================================
        '    番号管理設定
        '===============================================================================
        dAdp番号管理 = New SqlClient.SqlDataAdapter("SELECT * From 番号管理", cn)
        dTbl番号管理 = New DataTable
        dAdp番号管理.Fill(dTbl番号管理)
        cBuild番号管理 = New SqlClient.SqlCommandBuilder(dAdp番号管理)
        '========================================
        '   データベース見積詳細
        '========================================
        dAdp見積明細 = New SqlClient.SqlDataAdapter("SELECT * From 見積明細", cn)
        dTbl見積明細 = New DataTable
        dAdp見積明細.Fill(dTbl見積明細)
        '========================================
        '   データベース設定
        '========================================
        dAdp営業管理 = New SqlClient.SqlDataAdapter("SELECT * From 営業管理", cn)
        dTbl営業管理 = New DataTable
        dAdp営業管理.Fill(dTbl営業管理)
        cBuild営業管理 = New SqlClient.SqlCommandBuilder(dAdp営業管理)
        dTbl営業管理.Columns.Add("最終入金日")
        dTbl営業管理.Columns.Add("当月入金日")
        dTbl営業管理.Columns.Add("当月入金額")
        '========================================
        '   最終入金日、当月入金日、当月入金額
        '========================================
        当月 = Format(Today, "yyyy/MM")
        For Me.row = 0 To dTbl営業管理.Rows.Count - 1
            For Me.col = 15 To dTbl営業管理.Columns.Count - 2 Step 4
                If IsDBNull(dTbl営業管理.Rows(Me.row)(Me.col)) Then Exit For
                入金日 = dTbl営業管理.Rows(Me.row)(Me.col)
                dTbl営業管理.Rows(Me.row)("最終入金日") = Format(入金日, "yyyy-MM-dd")
                入金月 = Microsoft.VisualBasic.Left(dTbl営業管理.Rows(Me.row)(Me.col), 7)
                If 当月 = 入金月 Then
                    dTbl営業管理.Rows(Me.row)("当月入金日") = Format(入金日, "yyyy-MM-dd")
                    dTbl営業管理.Rows(Me.row)("当月入金額") = dTbl営業管理.Rows(Me.row)(Me.col + 1)
                End If
            Next
        Next
        dTbl営業管理.Columns.Add("当月請求日")
        dTbl営業管理.Columns.Add("当月請求額")
        '========================================
        '   当月請求日、当月請求額
        '========================================
        当月 = Format(Today, "yyyy/MM")
        For Me.row = 0 To dTbl営業管理.Rows.Count - 1
            For Me.col = 14 To dTbl営業管理.Columns.Count - 2 Step 4
                If IsDBNull(dTbl営業管理.Rows(Me.row)(Me.col)) Then Exit For
                請求日 = dTbl営業管理.Rows(Me.row)(Me.col)
                請求月 = Microsoft.VisualBasic.Left(dTbl営業管理.Rows(Me.row)(Me.col), 7)
                If 当月 = 請求月 Then
                    dTbl営業管理.Rows(Me.row)("当月請求日") = Format(請求日, "yyyy-MM-dd")
                    dTbl営業管理.Rows(Me.row)("当月請求額") = dTbl営業管理.Rows(Me.row)(Me.col + 2)
                End If
            Next
        Next
        '========================================
        '   表示
        '========================================
        If R未入金.Checked = True Then 条件 = "削除='*' and 最終入金日>'" + Today + "'"
        If R当月.Checked = True Then 条件 = "削除='*' and 当月入金日<>''"
        dView営業管理 = New DataView(dTbl営業管理, 条件, "", DataViewRowState.CurrentRows)
        dView営業管理X = New DataView(dTbl営業管理, 条件, "", DataViewRowState.CurrentRows)
        Dgv営業管理.DataSource = dView営業管理
        Dgv営業管理.Columns(0).Visible = False
        Dgv営業管理.Columns("顧客名").Width = 100
        Dgv営業管理.Columns("見積書番号").Width = 90
        Dgv営業管理.Columns("見積書題名").Width = 150
        Dgv営業管理.Columns(2).Visible = False
        For Me.col = 6 To 13 : Dgv営業管理.Columns(Me.col).Visible = False : Next
        For Me.col = 14 To 34 Step 2 : Dgv営業管理.Columns(Me.col).Width = 100 : Next
        For Me.col = 0 To dTbl営業管理.Columns.Count - 1
            Dgv営業管理.Columns(Me.col).DefaultCellStyle.BackColor = Color.LightGray
            Dgv営業管理.Columns(Me.col).ReadOnly = True
        Next
        Dgv営業管理.Columns("顧客名").DefaultCellStyle.BackColor = Color.LightGreen
        Dgv営業管理.Columns("見積書番号").DefaultCellStyle.BackColor = Color.LightGreen
        Dgv営業管理.Columns("見積書題名").DefaultCellStyle.BackColor = Color.LightGreen
        Dgv営業管理.Columns("入金確認日1").DefaultCellStyle.BackColor = Color.Yellow
        Dgv営業管理.Columns("入金確認日2").DefaultCellStyle.BackColor = Color.Yellow
        Dgv営業管理.Columns("入金確認日3").DefaultCellStyle.BackColor = Color.Yellow
        Dgv営業管理.Columns("入金確認日4").DefaultCellStyle.BackColor = Color.Yellow
        Dgv営業管理.Columns("入金確認日5").DefaultCellStyle.BackColor = Color.Yellow
        Dgv営業管理.Columns("入金確認日1").ReadOnly = False
        Dgv営業管理.Columns("入金確認日2").ReadOnly = False
        Dgv営業管理.Columns("入金確認日3").ReadOnly = False
        Dgv営業管理.Columns("入金確認日4").ReadOnly = False
        Dgv営業管理.Columns("入金確認日5").ReadOnly = False

        skip = False
        R全.Checked = True
        row営業管理 = 0
        MonthCalendar1.Enabled = False
    End Sub
    '===============================================================================
    '
    '   終了
    '
    '===============================================================================
    Private Sub 終了_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 終了.Click
        dAdp番号管理.Update(dTbl番号管理)
        dAdp営業管理.Update(dTbl営業管理)
        Dim frm As New 初期画面
        frm.Show()
        Me.Close()
    End Sub
    '===============================================================================
    '
    '   当月入金印刷
    '
    '===============================================================================
    Private Sub 当月入金印刷_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 当月入金印刷.Click
        Dim 入金日1 As Date
        Dim 入金予定表 As String = BaseDir + "Data\総務\入金管理" + Format(Today, "yyyy-MM") + ".xls"
        '===============================================================================
        '    入金予定表コピーして作成
        '===============================================================================
        If System.IO.File.Exists(入金予定表) Then System.IO.File.Delete(入金予定表)
        System.IO.File.Copy(BaseDir + "Template\Tmp入金予定表.xls", 入金予定表)
        xlapp = CreateObject("Excel.Application")
        xlapp.DisplayAlerts = False
        xlbook = xlapp.Workbooks.Open(入金予定表)
        xlsheet = xlbook.Sheets(1)
        '===============================================================================
        '    入金予定表
        '===============================================================================
        xlsheet.Cells(2, 5) = Format(Today, "yyyy年MM月dd日")
        xlsheet.Cells(3, 2) = Str(Val(Format(Today, "MM"))) + "月分入金予定表"
        条件 = "当月入金額<>''"
        dView営業管理 = New DataView(dTbl営業管理, 条件, "", DataViewRowState.CurrentRows)
        Dgv営業管理.DataSource = dView営業管理
        For Me.row = 0 To dView営業管理.Count - 1
            xlsheet.Cells(Me.row + 6, 1) = dView営業管理(Me.row)("顧客名")
            xlsheet.Cells(Me.row + 6, 2) = dView営業管理(Me.row)("プロジェクト番号")
            xlsheet.Cells(Me.row + 6, 3) = dView営業管理(Me.row)("見積書番号")
            入金日1 = dView営業管理(Me.row)("当月入金日")
            xlsheet.Cells(Me.row + 6, 4) = Format(入金日1, "yyyy-MM-dd")
            xlsheet.Cells(Me.row + 6, 5) = Format(Val(dView営業管理(Me.row)("当月入金額")), "#,##0")
        Next
        '===============================================================================
        '    入金予定表表示
        '===============================================================================
        xlapp.Visible = True
        'xlbook.close()
    End Sub

    '===============================================================================
    '
    '   請求書印刷指示
    '
    '===============================================================================
    Private Sub 請求書印刷指示_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 請求書印刷.Click
        If R請求書.Checked = False Then
            ans = MsgBox("請求書発行プロジェクトを表示してから印刷を支持してください。", MsgBoxStyle.OkOnly)
            Exit Sub
        End If

        On Error GoTo er1


        Dim 顧客名 As String = dView営業管理(row営業管理)("顧客名")
        Dim 見積書番号 As String = dView営業管理(row営業管理)("見積書番号")
        Dim 見積書題名 As String = dView営業管理(row営業管理)("見積書題名")
        dView見積明細 = New DataView(dTbl見積明細, "見積書番号='" + 見積書番号 + "'", "", DataViewRowState.CurrentRows)
        '===============================================================================
        '    請求書番号取得
        '===============================================================================
        Dim 請求書番号 As Integer = dTbl番号管理.Rows(0)("請求書番号")
        Dim 請求書 As String
        dTbl番号管理.Rows(0)("請求書番号") = dTbl番号管理.Rows(0)("請求書番号") + 1
        '===============================================================================
        '    請求書ファイルコピーして作成
        '===============================================================================
        請求書 = BaseDir + "Data\総務\" + "請求書" + 年度 + "ｰ" + Format(請求書番号, "000") + ".xls"
        If System.IO.File.Exists(請求書) Then System.IO.File.Delete(請求書)
        System.IO.File.Copy(BaseDir + "Template\Tmp請求書.xls", 請求書)
        xlapp = CreateObject("Excel.Application")
        xlapp.DisplayAlerts = False
        xlbook = xlapp.Workbooks.Open(請求書)
        xlsheet = xlbook.Sheets(1)
        '===============================================================================
        '    請求書作成
        '===============================================================================
        xlsheet.Cells(1, 6) = "請求書番号：" + 年度 + "ｰ" + Format(請求書番号, "000")
        xlsheet.Cells(2, 6) = Format(Today, "yyyy年MM月dd日")
        xlsheet.Cells(7, 2) = 顧客名
        xlsheet.Cells(17, 3) = 見積書題名
        '===============================================================================
        '    明細作成
        '===============================================================================
        If IsDBNull(dView営業管理(row営業管理)("入金予定額2")) Then
            '===============================================================================
            '    入金が一回の時
            '===============================================================================
            For Me.row = 0 To dView見積明細.Count - 1
                xlsheet.Cells(23 + Me.row, 2) = dView見積明細(Me.row)("見積明細")
                xlsheet.Cells(23 + Me.row, 5) = dView見積明細(Me.row)("明細金額")
                xlsheet.Cells(23 + Me.row, 6) = dView見積明細(Me.row)("金額")
            Next
        Else
            '===============================================================================
            '    入金が複数回の時
            '===============================================================================
            xlsheet.Cells(23, 6) = dView営業管理(row営業管理)("当月請求額")

            For Me.row = 0 To dView見積明細.Count - 1
                ''xlsheet.Cells(23, 2) = "今回ご請求額"
                xlsheet.Cells(23 + Me.row, 2) = dView見積明細(Me.row)("見積明細")
                ''               xlsheet.Cells(23 + Me.row, 5) = dView見積明細(Me.row)("明細金額")
                ''               xlsheet.Cells(23 + Me.row, 6) = dView見積明細(Me.row)("金額")
            Next


        End If


        xlapp.Visible = True
        Exit Sub
er1:
        '' xlapp.Visible = True



    End Sub

    '===============================================================================
    '
    '   再表示
    '
    '===============================================================================
    Private Sub R当月_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles R全.CheckedChanged, R請求書.CheckedChanged, R当月.CheckedChanged, R未入金.CheckedChanged
        If skip = True Then Exit Sub
        '===============================================================================
        '    条件設定（全部）
        '===============================================================================
        If R全.Checked = True Then
            条件 = "削除='*'"
        End If
        '===============================================================================
        '    条件設定（請求書発行）
        '===============================================================================
        If R請求書.Checked = True Then
            Dim 請求予定日1, 請求予定日2 As Date
            請求予定日1 = Format(Today, "yyyy/MM") + "-01"
            請求予定日2 = 請求予定日1.AddMonths(1)
            条件 = "削除='*'"
            条件 = 条件 + " and (請求予定日1>='" + 請求予定日1 + "' and 請求予定日1<'" + 請求予定日2 + "'"
            条件 = 条件 + " or 請求予定日2>='" + 請求予定日1 + "' and 請求予定日2<'" + 請求予定日2 + "'"
            条件 = 条件 + " or 請求予定日3>='" + 請求予定日1 + "' and 請求予定日3<'" + 請求予定日2 + "'"
            条件 = 条件 + " or 請求予定日4>='" + 請求予定日1 + "' and 請求予定日4<'" + 請求予定日2 + "'"
            条件 = 条件 + " or 請求予定日5>='" + 請求予定日1 + "' and 請求予定日5<'" + 請求予定日2 + "')"
        End If
        '===============================================================================
        '    条件設定（当月入金）
        '===============================================================================
        If R当月.Checked = True Then
            条件 = "削除='*' and 当月入金日<>''"
        End If
        '===============================================================================
        '    条件設定（未入金）
        '===============================================================================
        If R未入金.Checked = True Then
            条件 = "削除='*' and 最終入金日>'" + Today + "'"
        End If
        '===============================================================================
        '    表示
        '===============================================================================
        dView営業管理 = New DataView(dTbl営業管理, 条件, "", DataViewRowState.CurrentRows)
        dView営業管理X = New DataView(dTbl営業管理, 条件, "", DataViewRowState.CurrentRows)
        Dgv営業管理.DataSource = dView営業管理
        Dgv営業管理.Columns(0).Visible = False
        Dgv営業管理.Columns("顧客名").Width = 100
        Dgv営業管理.Columns("見積書番号").Width = 75
        Dgv営業管理.Columns("見積書題名").Width = 150
        For Me.col = 1 To 2 : Dgv営業管理.Columns(Me.col).Visible = False : Next
        For Me.col = 6 To 13 : Dgv営業管理.Columns(Me.col).Visible = False : Next
        For Me.col = 14 To 23 Step 2 : Dgv営業管理.Columns(Me.col).Width = 100 : Next
        For Me.col = 15 To 24 Step 2 : Dgv営業管理.Columns(Me.col).Width = 100 : Next

    End Sub

    '===============================================================================
    '
    '   入金確認
    '
    '===============================================================================
    Private Sub Dgv営業管理_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv営業管理.CellClick
        MonthCalendar1.Enabled = False
        row営業管理 = e.RowIndex
        col = e.ColumnIndex
        If col = 17 And Not IsDBNull(dView営業管理X(row営業管理)(col - 2)) Then MonthCalendar1.Enabled = True
        If col = 21 And Not IsDBNull(dView営業管理X(row営業管理)(col - 2)) Then MonthCalendar1.Enabled = True
        If col = 25 And Not IsDBNull(dView営業管理X(row営業管理)(col - 2)) Then MonthCalendar1.Enabled = True
        If col = 29 And Not IsDBNull(dView営業管理X(row営業管理)(col - 2)) Then MonthCalendar1.Enabled = True
        If col = 33 And Not IsDBNull(dView営業管理X(row営業管理)(col - 2)) Then MonthCalendar1.Enabled = True
    End Sub


    
    '===============================================================================
    '
    '   請求書印刷対象指定
    '
    '===============================================================================
    Private Sub Dgv営業管理_CellEnter(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv営業管理.CellEnter
        row営業管理 = e.RowIndex
    End Sub

    '===============================================================================
    '
    '   入金確認日入力
    '
    '===============================================================================

    Private Sub MonthCalendar1_DateSelected(ByVal sender As Object, ByVal e As System.Windows.Forms.DateRangeEventArgs) Handles MonthCalendar1.DateSelected
        Select Case col
            Case 14, 15, 17, 18, 19, 21, 22, 23, 25, 26, 27, 29, 30, 31, 33
                dView営業管理X(row営業管理)(col) = e.Start
        End Select

        MonthCalendar1.Enabled = False


    End Sub

    Private Sub MonthCalendar1_DateChanged(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DateRangeEventArgs) Handles MonthCalendar1.DateChanged

    End Sub
End Class