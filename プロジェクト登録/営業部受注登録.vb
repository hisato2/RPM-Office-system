Public Class 営業部受注登録
    Private dAdp As OleDb.OleDbDataAdapter
    Private dTbl As DataTable
    Private dView As DataView
    Private dAdp明細 As OleDb.OleDbDataAdapter
    Private dTbl明細 As DataTable
    Private dView明細 As DataView
    '===============================================================================
    '
    '   受注登録初期設定
    '
    '===============================================================================
    Private Sub 営業部受注登録_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        PrinterSet = False
        '========================================
        '   コマンドボックスセット
        '========================================
        '========================================
        '   データベース設定
        '========================================
        PrinterSet = False
        '   dAdp = New OleDb.OleDbDataAdapter("SELECT * From プロジェクト管理", cn)
        dTbl = New DataTable
        dAdp.Fill(dTbl)
        dView = New DataView(dTbl, "", "", DataViewRowState.CurrentRows)
        Dgv1.DataSource = dView

        '    dAdp明細 = New OleDb.OleDbDataAdapter("SELECT * From 営業明細", cn)
        dTbl明細 = New DataTable
        dAdp明細.Fill(dTbl明細)
        dView明細 = New DataView(dTbl明細, "", "", DataViewRowState.CurrentRows)
        Dgv明細.DataSource = dView明細
        Dgv明細.Columns(0).Width = 50
        Dgv明細.Columns("明細").Width = 350
        Dgv明細.Columns("単価").Width = 100
        Dgv明細.Columns("金額").Width = 220

    End Sub
    '===============================================================================
    '
    '   終了
    '
    '===============================================================================
    Private Sub 終了_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 終了.Click
        Me.Close()
    End Sub

    Private Sub Dgv1_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv1.CellContentClick

    End Sub
End Class