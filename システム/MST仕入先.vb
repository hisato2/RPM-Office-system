Public Class MST仕入先
    Private dAdp As OleDb.OleDbDataAdapter
    Private dTbl As DataTable
    Private dView As DataView
    Private dRow As DataRow
    Private dColumn As DataColumn
    '===============================================================================
    '
    '   初期化
    '
    '===============================================================================
    Private Sub MST仕入先_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        cn.Open()
        '        dAdp = New OleDb.OleDbDataAdapter("SELECT * From MST仕入先", cn)
        dTbl = New DataTable
        dAdp.Fill(dTbl)
        cn.Close()
        dView = New DataView(dTbl, "", "", DataViewRowState.CurrentRows)
        Dgv1.DataSource = dView
        ''   cBuild = New OleDb.OleDbCommandBuilder(dAdp)
        Dgv1.Columns("仕入先名").Width = 150
        Dgv1.Columns("メーカー").Width = 150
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
        If Dgv1.ForeColor = Color.Black Then Exit Sub
        Dim row As Integer = e.RowIndex
        ans = MsgBox(dView(row)("仕入先名") + "を削除してもよいですね", MsgBoxStyle.OkCancel, "")
        If ans = 1 Then dView.Delete(row)
        Dgv1.ForeColor = Color.Black
        L_削除.Visible = False
    End Sub

    Private Sub Dgv1_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv1.CellContentClick

    End Sub
End Class