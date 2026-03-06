Public Class 総務支払印刷
    Private col, row As Integer
    Private 当月, 支払月 As String
    Private skip As Boolean = True
    Private row業務管理 As Integer
    '===============================================================================
    '
    '   初期設定
    '
    '===============================================================================
    Private Sub 営業部支払書発行_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim 支払日 As String
        '===============================================================================
        '    番号管理設定
        '===============================================================================
        dAdp番号管理 = New SqlClient.SqlDataAdapter("SELECT * From 番号管理", cn)
        dTbl番号管理 = New DataTable
        dAdp番号管理.Fill(dTbl番号管理)
        cBuild番号管理 = New SqlClient.SqlCommandBuilder(dAdp番号管理)
        '========================================
        '   データベース設定
        '========================================
        PrinterSet = False
        dAdp業務管理 = New SqlClient.SqlDataAdapter("SELECT * From 業務管理", cn)
        cBuild業務管理 = New SqlClient.SqlCommandBuilder(dAdp業務管理)
        dTbl業務管理 = New DataTable
        dAdp業務管理.Fill(dTbl業務管理)
        dTbl業務管理.Columns.Add("当月支払額")
        '========================================
        '   最終支払日、当月支払日、当月支払額
        '========================================
        当月 = Format(Today, "yyyy-MM")
        dView業務管理 = New DataView(dTbl業務管理, "", "", DataViewRowState.CurrentRows)

        For Me.row = 0 To dView業務管理.Count - 1
            If Not IsDBNull(dView業務管理(Me.row)("支払日")) Then
                支払日 = Format(dView業務管理(Me.row)("支払日"), "yyyy/MM/dd")
                支払月 = Format(dTbl業務管理.Rows(Me.row)("支払日"), "yyyy-MM")
                If 当月 = 支払月 Then
                    dView業務管理(Me.row)("当月支払額") = dView業務管理(Me.row)("発注金額")
                End If
            End If
        Next
        '========================================
        '   表示
        '========================================
        If R未支払.Checked = True Then 条件 = "削除='*' and 支払日>'" + Today + "'"
        If R当月.Checked = True Then 条件 = "削除='*' and 当月支払額<>''"
        dView業務管理 = New DataView(dTbl業務管理, 条件, "", DataViewRowState.CurrentRows)
        dView業務管理X = New DataView(dTbl業務管理, 条件, "", DataViewRowState.CurrentRows)
        Dgv業務管理.DataSource = dView業務管理
        Dgv業務管理.Columns(0).Visible = False
        Dgv業務管理.Columns("プロジェクト番号").Width = 100
        Dgv業務管理.Columns("スタッフ名").Width = 100
        Dgv業務管理.Columns("業務内容").Width = 250
        For Me.col = 5 To 13 : Dgv業務管理.Columns(Me.col).Visible = False : Next
        For Me.col = 17 To 21 : Dgv業務管理.Columns(Me.col).Visible = False : Next
        Dgv業務管理.Columns("当月支払額").Visible = False
        For Me.col = 0 To dTbl業務管理.Columns.Count - 1
            Dgv業務管理.Columns(Me.col).ReadOnly = True
            Dgv業務管理.Columns(Me.col).DefaultCellStyle.BackColor = Color.LightGray
        Next
        Dgv業務管理.Columns("スタッフ名").DefaultCellStyle.BackColor = Color.LightGreen
        Dgv業務管理.Columns("確認日").DefaultCellStyle.BackColor = Color.Yellow
        Dgv業務管理.Columns("確認日").Visible = True
        Dgv業務管理.Columns("支払日").Visible = True
        skip = False
        row業務管理 = 0
    End Sub
    '===============================================================================
    '
    '   終了
    '
    '===============================================================================
    Private Sub 終了_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 終了.Click
        dAdp番号管理.Update(dTbl番号管理)
        dAdp業務管理.Update(dTbl業務管理)
        Dim frm As New 初期画面
        frm.Show()
        Me.Close()
    End Sub
    '===============================================================================
    '
    '   当月支払印刷
    '
    '===============================================================================
    Private Sub 当月支払印刷_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 当月支払印刷.Click
        Dim 支払日1 As Date
        Dim 支払予定表 As String = BaseDir + "Data\総務\支払管理" + Format(Today, "yyyy-MM") + ".xls"
        '===============================================================================
        '    支払予定表コピーして作成
        '===============================================================================
        If System.IO.File.Exists(支払予定表) Then System.IO.File.Delete(支払予定表)
        System.IO.File.Copy(BaseDir + "Template\Tmp支払予定表.xls", 支払予定表)
        xlapp = CreateObject("Excel.Application")
        xlapp.DisplayAlerts = False
        xlbook = xlapp.Workbooks.Open(支払予定表)
        xlsheet = xlbook.Sheets(1)
        '===============================================================================
        '    支払予定表
        '===============================================================================
        xlsheet.Cells(2, 5) = Format(Today, "yyyy年MM月dd日")
        条件 = "当月支払額<>''"
        dView業務管理 = New DataView(dTbl業務管理, 条件, "", DataViewRowState.CurrentRows)
        Dgv業務管理.DataSource = dView業務管理
        xlsheet.cells(3, 2) = Str(Val(Format(Today, "MM"))) + "支払予定表"
        For Me.row = 0 To dView業務管理.Count - 1
            xlsheet.Cells(Me.row + 6, 1) = dView業務管理(Me.row)("スタッフ名")
            xlsheet.Cells(Me.row + 6, 2) = dView業務管理(Me.row)("プロジェクト番号")
            xlsheet.Cells(Me.row + 6, 3) = dView業務管理(Me.row)("業務内容")
            支払日1 = dView業務管理(Me.row)("支払日")
            xlsheet.Cells(Me.row + 6, 4) = Format(支払日1, "yyyy-MM-dd")
            xlsheet.Cells(Me.row + 6, 5) = Format(Val(dView業務管理(Me.row)("当月支払額")), "#,##0")
        Next
        '===============================================================================
        '    支払予定表表示
        '===============================================================================
        xlapp.Visible = True
        'xlbook.close()
    End Sub

    '===============================================================================
    '
    '   支払書印刷
    '
    '===============================================================================
    Private Sub 支払書印刷_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 支払連絡書印刷.Click
        If dView業務管理.Count = 0 Then Exit Sub
        Dim 支払書番号 As Integer = dTbl番号管理.Rows(0)("支払書番号")
        Dim 支払書, スタッフ名 As String
        dTbl番号管理.Rows(0)("支払書番号") = dTbl番号管理.Rows(0)("支払書番号") + 1
        支払書 = BaseDir + "Data\総務\" + "支払書" + 年度 + "ｰ" + Format(支払書番号, "000") + ".xls"
        '===============================================================================
        '    支払書ファイルコピーして作成
        '===============================================================================
        If System.IO.File.Exists(支払書) Then System.IO.File.Delete(支払書)
        System.IO.File.Copy(BaseDir + "Template\Tmp支払連絡書.xls", 支払書)
        xlapp = CreateObject("Excel.Application")
        xlapp.DisplayAlerts = False
        xlbook = xlapp.Workbooks.Open(支払書)
        xlsheet = xlbook.Sheets(1)
        '===============================================================================
        '    支払書作成
        '===============================================================================
        xlsheet.Cells(1, 6) = "支払書番号：" + 年度 + "ｰ" + Format(支払書番号, "000")
        xlsheet.Cells(3, 4) = Format(Today, "yyyy年MM月dd日")
        xlsheet.Cells(4, 1) = dView業務管理(row業務管理)("スタッフ名")
        '===============================================================================
        '    明細作成
        '===============================================================================
        スタッフ名 = dView業務管理(row業務管理)("スタッフ名")
        条件 = "当月支払額<>'' and スタッフ名='" + スタッフ名 + "' and 削除='*'"
        dView業務管理 = New DataView(dTbl業務管理, 条件, "", DataViewRowState.CurrentRows)
        For Me.row = 0 To dView業務管理.Count - 1
            xlsheet.Cells(7 + Me.row, 1) = dView業務管理(Me.row)("発注書番号")
            xlsheet.Cells(7 + Me.row, 2) = dView業務管理(Me.row)("業務内容")
            xlsheet.Cells(7 + Me.row, 3) = dView業務管理(Me.row)("支払日")
            xlsheet.Cells(7 + Me.row, 4) = dView業務管理(Me.row)("発注金額")
        Next
        条件 = "削除='*'"
        dView業務管理 = New DataView(dTbl業務管理, 条件, "", DataViewRowState.CurrentRows)
        dView業務管理X = New DataView(dTbl業務管理, 条件, "", DataViewRowState.CurrentRows)
        '===============================================================================
        '    支払予定表表示
        '===============================================================================
        xlapp.Visible = True
        'xlbook.close()
    End Sub

    '===============================================================================
    '
    '   再表示
    '
    '===============================================================================
    Private Sub R当月_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles R当月.CheckedChanged
        If skip = True Then Exit Sub
        If R未支払.Checked = True Then 条件 = "削除='*' and 支払日>'" + Today + "'"
        If R当月.Checked = True Then 条件 = "削除='*' and 当月支払額<>''"
        dView業務管理 = New DataView(dTbl業務管理, 条件, "", DataViewRowState.CurrentRows)
        dView業務管理X = New DataView(dTbl業務管理, 条件, "", DataViewRowState.CurrentRows)
        Dgv業務管理.DataSource = dView業務管理

    End Sub

    '===============================================================================
    '
    '   支払い確認
    '
    '===============================================================================
    Private Sub Dgv業務管理_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv業務管理.CellClick
        row業務管理 = e.RowIndex
        col = e.ColumnIndex
        If col = 5 Then
            dView業務管理X(row業務管理)("確認日") = Today
        End If
        Dgv業務管理.Refresh()
    End Sub

End Class