Public Class MST顧客
    Private dAdp As SqlClient.SqlDataAdapter
    Private dTbl As DataTable
    Private dView As DataView
    Private dRow As DataRow
    Private dColumn As DataColumn
    Private cBuild As SqlClient.SqlCommandBuilder  '自動的に作られるＳＱＬ文
    Private row, col As Integer
    '===============================================================================
    '
    '   初期化
    '
    '===============================================================================
    Private Sub MST仕入先_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        cn.Open()
        dAdp = New SqlClient.SqlDataAdapter("SELECT * From MST顧客", cn)
        dTbl = New DataTable
        dAdp.Fill(dTbl)
        cn.Close()
        dView = New DataView(dTbl, "", "", DataViewRowState.CurrentRows)
        Dgv1.DataSource = dView
        cBuild = New SqlClient.SqlCommandBuilder(dAdp)
        Dgv1.Columns(0).Visible = False
    End Sub
    '===============================================================================
    '
    '   終了
    '
    '===============================================================================
    Private Sub 終了_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 終了.Click
        cn.Open()
        dAdp.Update(dTbl)
        cn.Close()
        If 新規 = False Then
            Dim frm As New 初期画面
            frm.Show()
        Else
            Dim frm1 As New 営業プロジェクト登録
            frm1.Show()
        End If
        Me.Close()
    End Sub
    '===============================================================================
    '
    '   削除一の指定
    '
    '===============================================================================
    Private Sub 削除_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 削除.Click
        If Dgv1.ForeColor <> Color.Red Then
            Dgv1.ForeColor = Color.Red
            L_削除.Visible = True
        Else
            Dgv1.ForeColor = Color.Black
            L_削除.Visible = False
        End If
    End Sub
    '===============================================================================
    '
    '   削除
    '
    '===============================================================================
    Private Sub Dgv1_CellDoubleClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv1.CellDoubleClick

        If L_削除.Visible = False Then Exit Sub
        Dim row As Integer = e.RowIndex
        ans = MsgBox(dView(row)("顧客名") + "を削除してもよいですね", MsgBoxStyle.OkCancel, "")
        If ans = 1 Then dView.Delete(row)
        Dgv1.ForeColor = Color.Black
        L_削除.Visible = False
    End Sub

    Private Sub Dgv1_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv1.CellContentClick

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click

    End Sub
End Class