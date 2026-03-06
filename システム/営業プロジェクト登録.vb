Public Class 営業プロジェクト登録
    Private row, col, row営業管理 As Integer   'rowT:dTbl用のrow変数。
    '===============================================================================
    '
    '    営業部プロジェクト初期設定
    '
    '===============================================================================
    Private Sub 営業部プロジェクト_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        dAdp営業管理 = New SqlClient.SqlDataAdapter("SELECT * From 営業管理", cn)
        dTbl営業管理 = New DataTable
        dAdp営業管理.Fill(dTbl営業管理)
        dView営業管理 = New DataView(dTbl営業管理, "", "ID DESC", DataViewRowState.CurrentRows)
        Dgv営業管理.DataSource = dView営業管理
        Me.row = 0
        Dgv営業管理.Columns(0).Visible = False
        Dgv営業管理.Columns("プロジェクト番号").Width = 110
        Dgv営業管理.Columns("プロジェクト名").Width = 150
        Dgv営業管理.Columns("顧客名").Width = 200
        Dgv営業管理.Columns("担当者").Width = 150
        Dgv営業管理.Columns("登録日").Width = 100
        Dgv営業管理.Columns("削除").Visible = False

        For Me.col = 0 To dTbl営業管理.Columns.Count - 1
            Dgv営業管理.Columns(Me.col).DefaultCellStyle.BackColor = Color.LightGray
            Dgv営業管理.Columns(Me.col).ReadOnly = True
        Next
    End Sub

    '===============================================================================
    '
    '    営業部プロジェクト初期設定
    '
    '===============================================================================
    Private Sub 営業部プロジェクト再表示(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        dView営業管理 = New DataView(dTbl営業管理, "", "ID DESC", DataViewRowState.CurrentRows)
        Dgv営業管理.DataSource = dView営業管理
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
    '   新規顧客の登録
    '
    '===============================================================================
    Private Sub 新規顧客登録_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 新規顧客登録.Click
        新規 = True
        Dim frm As New MST顧客
        frm.Show()
        Me.Hide()
    End Sub

    '===============================================================================
    '
    '   新規プロトコールの登録
    '
    '===============================================================================
    Private Sub 登録_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 登録.Click
        Dim frm As New 営業新規
        frm.ShowDialog()
        Dgv営業管理.DataSource = dView営業管理
        Dgv営業管理.Refresh()
    End Sub
End Class