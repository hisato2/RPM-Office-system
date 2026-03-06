Public Class 営業部請求書発行
    Private dAdp As OleDb.OleDbDataAdapter
    Private dTbl As DataTable
    Private dView As DataView
    Private dAdp明細 As OleDb.OleDbDataAdapter
    Private dTbl明細 As DataTable
    Private dView明細 As DataView

    '===============================================================================
    '
    '   初期設定
    '
    '===============================================================================
    Private Sub 営業部請求書発行_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        PrinterSet = False
        '========================================
        '   コマンドボックスセット
        '========================================
        '========================================
        '   データベース設定
        '========================================
        PrinterSet = False
        ''      dAdp = New OleDb.OleDbDataAdapter("SELECT * From プロジェクト管理", cn)
        dTbl = New DataTable
        dAdp.Fill(dTbl)
        dView = New DataView(dTbl, "", "", DataViewRowState.CurrentRows)
        Dgv1.DataSource = dView

        ''      dAdp明細 = New OleDb.OleDbDataAdapter("SELECT * From 営業明細", cn)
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
    '===============================================================================
    '
    '   飼料購入実績表印刷
    '
    '===============================================================================
    Private Sub 総ケージ数印刷_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 飼料購入実績表印刷.Click
        Call 印刷準備()
        PrintPreviewDialog1.Document = PrintDocument1
        PrintPreviewDialog1.ShowDialog()
    End Sub

    '===============================================================================
    '
    '   床敷購入実績表印刷
    '
    '===============================================================================
    Private Sub 床敷購入実績表印刷_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Call 印刷準備()
        PrintPreviewDialog1.Document = PrintDocument1
        PrintPreviewDialog1.ShowDialog()

    End Sub
    '===============================================================================
    '
    '   印刷準備
    '
    '===============================================================================
    Private Sub 印刷準備()
        '========================================
        '   プリンター設定
        '========================================
        If PrinterSet = False Then
            PageSetupDialog1.PageSettings = New Printing.PageSettings
            PageSetupDialog1.ShowDialog()
            PrinterSet = True
        End If
        '========================================
        '   データベース読込と実績データ読込
        '========================================

    End Sub
    '===============================================================================
    '
    '   印刷
    '
    '===============================================================================
    Private Sub PrintDocument1_PrintPage(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim blackpen As New Pen(Color.Black, 1)

    End Sub

    Private Sub Dgv1_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv1.CellContentClick

    End Sub
End Class