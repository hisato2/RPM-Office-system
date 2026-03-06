Public Class db業務明細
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
    Private Sub 業務明細_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor


        dAdp = New SqlClient.SqlDataAdapter("SELECT * From 業務明細", cn)


        dTbl = New DataTable
        cn.Open()
        dAdp.Fill(dTbl)
        cn.Close()



        dView = New DataView(dTbl, "", "ID ASC", DataViewRowState.CurrentRows)
        Dgv1.DataSource = dView
        cBuild = New SqlClient.SqlCommandBuilder(dAdp)
        Dgv1.Columns(0).Visible = True

        Dgv1.DataSource = dView






        Dgv1.Columns("ID").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        Dgv1.Columns("プロジェクト番号").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        Dgv1.Columns("スタッフ名").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        Dgv1.Columns("業務ID").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        Dgv1.Columns("番号").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("作業範囲").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        Dgv1.Columns("作業単価").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        Dgv1.Columns("作業種別").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        Dgv1.Columns("数量").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("費用").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        Dgv1.Columns("費用").DefaultCellStyle.Format = "#,##0"



        ''Dim Path As String = BaseDir + "Work\MST業務明細.txt"
        Dim Path As String = ccS + "\MST業務明細.txt"
        Dim TextFile As IO.StreamReader
        Dim Text, Width(100) As String
        Text = ""
        If System.IO.File.Exists(Path) = True Then
            TextFile = New IO.StreamReader(Path, System.Text.Encoding.Default)
            Text = TextFile.ReadToEnd
            TextFile.Close()
            Width = Split(Text, ",")
            For Me.col = 0 To dTbl.Columns.Count - 1
                Dgv1.Columns(Me.col).Width = Val(Width(Me.col))
                If Dgv1.Columns(Me.col).Width = 0 Then Dgv1.Columns(Me.col).Width = 200
            Next
        End If


        Me.Cursor = System.Windows.Forms.Cursors.Default

    End Sub
  





    Private Sub 終了_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 終了.Click
        ''       Dim Path As String = BaseDir + "Work\MST業務.txt"
        Dim Path As String = ccS + "\MST業務.txt"
        Dim TextFile As IO.StreamWriter
        Dim text As String = ""





        For Me.col = 0 To dTbl.Columns.Count - 1
            text = text + Str(Dgv1.Columns(Me.col).Width) + ","
        Next





        TextFile = New IO.StreamWriter(New IO.FileStream(Path, IO.FileMode.Create))
        TextFile.Write(text)
        TextFile.Close()





        Dim frm As New 初期画面

        cn.Open()
        Try
            dAdp.Update(dTbl)
        Catch ex As Exception
            cn.Close()
            MsgBox(ErrorToString)
            frm.Show()
            Me.Close()
            Me.Hide()

        End Try
        cn.Close()

        frm.Show()
        Me.Close()
        Me.Hide()
    End Sub

    Private Sub Dgv1_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv1.CellDoubleClick
        If CheckBox1.Checked = False Then
            Exit Sub
        End If

        If e.RowIndex < 0 Then Exit Sub
        Dim row As Integer = e.RowIndex
        ans = MsgBox(dView(row)("ID") & dView(row)("スタッフ名") + "を削除してもよいですね", MsgBoxStyle.OkCancel, "")
        If ans = 1 Then dView.Delete(row)
        Dgv1.ForeColor = Color.Black

    End Sub




    Private Sub Dgv1_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv1.CellLeave
        cn.Open()
        Try
            dAdp.Update(dTbl)
        Catch ex As Exception
            cn.Close()
            MsgBox(ErrorToString)
        End Try
        cn.Close()

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click


        dAdp = New SqlClient.SqlDataAdapter("SELECT * From 業務明細 WHERE (プロジェクト番号 Like '%" & TextBox1.Text & "%')", cn)


        dTbl = New DataTable
        cn.Open()
        dAdp.Fill(dTbl)
        cn.Close()

 

        dView = New DataView(dTbl, "", "ID ASC", DataViewRowState.CurrentRows)
        Dgv1.DataSource = dView
        cBuild = New SqlClient.SqlCommandBuilder(dAdp)
        Dgv1.Columns(0).Visible = True

        Dgv1.DataSource = dView






        Dgv1.Columns("ID").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        Dgv1.Columns("プロジェクト番号").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        Dgv1.Columns("スタッフ名").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        Dgv1.Columns("業務ID").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        Dgv1.Columns("番号").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("作業範囲").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        Dgv1.Columns("作業単価").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        Dgv1.Columns("作業種別").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        Dgv1.Columns("数量").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("費用").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        Dgv1.Columns("費用").DefaultCellStyle.Format = "#,##0"



        ''        Dim Path As String = BaseDir + "Work\MST業務明細.txt"
        Dim Path As String = ccS + "\MST業務明細.txt"
        Dim TextFile As IO.StreamReader
        Dim Text, Width(100) As String
        Text = ""
        If System.IO.File.Exists(Path) = True Then
            TextFile = New IO.StreamReader(Path, System.Text.Encoding.Default)
            Text = TextFile.ReadToEnd
            TextFile.Close()
            Width = Split(Text, ",")
            For Me.col = 0 To dTbl.Columns.Count - 1
                Dgv1.Columns(Me.col).Width = Val(Width(Me.col))
                If Dgv1.Columns(Me.col).Width = 0 Then Dgv1.Columns(Me.col).Width = 200
            Next
        End If
    End Sub

    Private Sub SplitContainer1_Panel2_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles SplitContainer1.Panel2.Paint

    End Sub

    Private Sub Dgv2_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv1.CellContentClick

    End Sub

    Private Sub SplitContainer1_Panel1_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles SplitContainer1.Panel1.Paint

    End Sub
End Class