Public Class 営業受注登録
    Private dAdp受注 As SqlClient.SqlDataAdapter
    Private dTbl受注 As DataTable
    Private dView受注 As DataView
    Private row, col, row営業管理 As Integer   'rowT:dTbl用のrow変数。
    '===============================================================================
    '
    '   受注登録初期設定
    '
    '===============================================================================
    Private Sub 営業部受注登録_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        PrinterSet = False
        '========================================
        '   データベース設定
        '========================================
        dAdp営業管理 = New SqlClient.SqlDataAdapter("SELECT * From 営業管理", cn)
        cBuild営業管理 = New SqlClient.SqlCommandBuilder(dAdp営業管理)
        dTbl営業管理 = New DataTable
        dAdp営業管理.Fill(dTbl営業管理)
        dView営業管理 = New DataView(dTbl営業管理, "", "", DataViewRowState.CurrentRows)
        dView営業管理X = New DataView(dTbl営業管理, "", "", DataViewRowState.CurrentRows)
        '===============================================================================
        '    コンボボックス作成
        '===============================================================================
        Dim プロジェクト番号 As String
        dView営業管理 = New DataView(dTbl営業管理, "", "プロジェクト番号 DESC", DataViewRowState.CurrentRows)
        CBプロジェクト番号.Items.Clear()
        プロジェクト番号 = ""
        For Me.row = 0 To dTbl営業管理.Rows.Count - 1
            If プロジェクト番号 <> dView営業管理(Me.row)("プロジェクト番号") Then
                プロジェクト番号 = dView営業管理(Me.row)("プロジェクト番号")
                CBプロジェクト番号.Items.Add(プロジェクト番号)
            End If
        Next
        dView営業管理 = New DataView(dTbl営業管理, "プロジェクト番号='999999'", "", DataViewRowState.CurrentRows)
        dView営業管理X = New DataView(dTbl営業管理, "プロジェクト番号='999999'", "", DataViewRowState.CurrentRows)
        '========================================
        '   データベース設定(上段)
        '========================================
        Dgv営業管理1.DataSource = dView営業管理
        For Me.col = 0 To dTbl営業管理.Columns.Count - 1
            Dgv営業管理1.Columns(Me.col).Visible = False
            Dgv営業管理1.Columns(Me.col).DefaultCellStyle.BackColor = Color.LightGray
            Dgv営業管理1.Columns(Me.col).ReadOnly = True
        Next
        Dgv営業管理1.Columns("見積書番号").Visible = True
        Dgv営業管理1.Columns("見積書題名").Visible = True
        Dgv営業管理1.Columns("見積書題名").Width = 400
        Dgv営業管理1.Columns("見積金額").Visible = True
        Dgv営業管理1.Columns("担当者").Visible = True
        Dgv営業管理1.Columns("受注金額").Visible = True
        Dgv営業管理1.Columns("受注日").Visible = True
        Dgv営業管理1.Columns("削除").Visible = True
        Dgv営業管理1.Columns("削除").Width = 40
        '========================================
        '   データベース設定（下段）
        '========================================
        Dgv営業管理.DataSource = dView営業管理
        For Me.col = 0 To 12
            Dgv営業管理.Columns(Me.col).Visible = False
        Next
        For Me.col = 13 To dTbl営業管理.Columns.Count - 1
            Dgv営業管理.Columns(Me.col).Width = 100
        Next
        Dgv営業管理.Columns("見積書番号").DefaultCellStyle.BackColor = Color.LightGray
        Dgv営業管理.Columns("見積書番号").ReadOnly = True
        Dgv営業管理.Columns("見積書番号").Visible = True
        Dgv営業管理.Columns("削除").Visible = True
        Dgv営業管理.Columns("削除").ReadOnly = True
        Dgv営業管理.Columns("削除").Width = 40
        Dgv営業管理.Columns("削除").DefaultCellStyle.BackColor = Color.Yellow
        Dgv営業管理.Columns("入金確認日1").Visible = False
        Dgv営業管理.Columns("入金確認日2").Visible = False
        Dgv営業管理.Columns("入金確認日3").Visible = False
        Dgv営業管理.Columns("入金確認日4").Visible = False
        Dgv営業管理.Columns("入金確認日5").Visible = False
        Dgv営業管理.Columns("請求予定日1").DefaultCellStyle.BackColor = Color.MistyRose
        Dgv営業管理.Columns("請求予定日2").DefaultCellStyle.BackColor = Color.MistyRose
        Dgv営業管理.Columns("請求予定日3").DefaultCellStyle.BackColor = Color.MistyRose
        Dgv営業管理.Columns("請求予定日4").DefaultCellStyle.BackColor = Color.MistyRose
        Dgv営業管理.Columns("請求予定日5").DefaultCellStyle.BackColor = Color.MistyRose

        '========================================
        '   初期設定
        '========================================
        Dgv営業管理.Enabled = False
        Dgv営業管理1.Enabled = False
    End Sub
    '===============================================================================
    '
    '   終了
    '
    '===============================================================================
    Private Sub 終了_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 終了.Click
        dAdp営業管理.Update(dTbl営業管理)
        Dim frm As New 初期画面
        frm.Show()
        Me.Hide()
    End Sub

    '===============================================================================
    '
    '   プロジェクトの選択
    '
    '===============================================================================
    Private Sub CBプロジェクト番号_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CBプロジェクト番号.SelectedIndexChanged
        dView営業管理 = New DataView(dTbl営業管理, "プロジェクト番号='" + CBプロジェクト番号.Text + "'", "", DataViewRowState.CurrentRows)
        Lプロジェクト名.Text = dView営業管理(0)("プロジェクト名")
        L顧客名.Text = dView営業管理(0)("顧客名")
        条件 = "プロジェクト番号='" + CBプロジェクト番号.Text + "' and 見積書番号 <>''"
        dView営業管理 = New DataView(dTbl営業管理, 条件, "", DataViewRowState.CurrentRows)
        dView営業管理X = New DataView(dTbl営業管理, 条件, "", DataViewRowState.CurrentRows)
        Dgv営業管理.DataSource = dView営業管理
        Dgv営業管理.Refresh()
        Dgv営業管理.Enabled = True
        Dgv営業管理1.DataSource = dView営業管理
        Dgv営業管理1.Refresh()
        Dgv営業管理1.Enabled = True
    End Sub
    '===============================================================================
    '
    '   日付のセット
    '
    '===============================================================================
    Private Sub MonthCalendar1_DateChanged(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DateRangeEventArgs) Handles MonthCalendar1.DateChanged
        If Me.col = 13 Then dView営業管理X(Me.row)(Me.col) = Format(e.Start, "yyyy-MM-dd")
        If Me.col = 14 Then dView営業管理X(Me.row)(Me.col) = Format(e.Start, "yyyy-MM-dd")
        If Me.col = 15 Then dView営業管理X(Me.row)(Me.col) = Format(e.Start, "yyyy-MM-dd")
        If Me.col = 17 Then dView営業管理X(Me.row)(Me.col) = Format(e.Start, "yyyy-MM-dd")
        If Me.col = 18 Then dView営業管理X(Me.row)(Me.col) = Format(e.Start, "yyyy-MM-dd")
        If Me.col = 19 Then dView営業管理X(Me.row)(Me.col) = Format(e.Start, "yyyy-MM-dd")
        If Me.col = 21 Then dView営業管理X(Me.row)(Me.col) = Format(e.Start, "yyyy-MM-dd")
        If Me.col = 22 Then dView営業管理X(Me.row)(Me.col) = Format(e.Start, "yyyy-MM-dd")
        If Me.col = 23 Then dView営業管理X(Me.row)(Me.col) = Format(e.Start, "yyyy-MM-dd")
        If Me.col = 25 Then dView営業管理X(Me.row)(Me.col) = Format(e.Start, "yyyy-MM-dd")
        If Me.col = 26 Then dView営業管理X(Me.row)(Me.col) = Format(e.Start, "yyyy-MM-dd")
        If Me.col = 27 Then dView営業管理X(Me.row)(Me.col) = Format(e.Start, "yyyy-MM-dd")
        If Me.col = 29 Then dView営業管理X(Me.row)(Me.col) = Format(e.Start, "yyyy-MM-dd")
        If Me.col = 30 Then dView営業管理X(Me.row)(Me.col) = Format(e.Start, "yyyy-MM-dd")
        If Me.col = 31 Then dView営業管理X(Me.row)(Me.col) = Format(e.Start, "yyyy-MM-dd")
        If Me.col = 33 Then dView営業管理X(Me.row)(Me.col) = Format(e.Start, "yyyy-MM-dd")
        Dgv営業管理.Refresh()
    End Sub

    '===============================================================================
    '
    '   入力位置セット
    '
    '===============================================================================
    Private Sub Dgv営業管理_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv営業管理.CellClick
        Me.col = e.ColumnIndex
        Me.row = e.RowIndex
        If Me.row < 0 Then Exit Sub
        If Me.col < 0 Then Exit Sub
        '===============================================================================
        '    削除
        '===============================================================================
        If Me.col = 7 Then
            If dView営業管理X(Me.row)("削除") = "削除" Then
                dView営業管理X(Me.row)("削除") = "*"
            Else
                dView営業管理X(Me.row)("削除") = "削除"
            End If
        End If
        Dgv営業管理1.Refresh()
    End Sub

    '===============================================================================
    '
    '   受注額入力
    '
    '===============================================================================
    Private Sub Dgv営業管理_CellEndEdit(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv営業管理.CellEndEdit
        Dim 金額 As Integer = 0
        Me.row = e.RowIndex
        If Me.col = 12 Or Me.col = 13 Or Me.col = 15 Or Me.col = 17 Or Me.col = 19 Or Me.col = 21 Or Me.col = 23 Then Exit Sub
        For Me.col = 16 To 28 Step 3
            If Not IsDBNull(dView営業管理(Me.row)(Me.col)) Then
                金額 = 金額 + Val(dView営業管理(Me.row)(Me.col))
            End If
        Next
        dView営業管理X(Me.row)("受注金額") = 金額
        Dgv営業管理.Refresh()

    End Sub

    Private Sub Dgv営業管理_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv営業管理.CellContentClick

    End Sub
End Class