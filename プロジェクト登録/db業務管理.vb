Public Class db業務管理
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
    Private Sub 業務管理_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor


        dAdp = New SqlClient.SqlDataAdapter("SELECT * From 業務管理", cn)
        dTbl = New DataTable
        cn.Open()
        dAdp.Fill(dTbl)
        cn.Close()
        Dim 開始番号 As String = 年度 + "-001"
        Dim 最終番号 As String = 年度 + "-999"
        条件 = "プロジェクト番号 >= '" + 開始番号 + "' and プロジェクト番号 < '" + 最終番号 + "' OR "
        条件 = 条件 + "(プロジェクト番号 >= '00-000' and プロジェクト番号 < '00-999')"

        dView = New DataView(dTbl, 条件, "ID DESC", DataViewRowState.CurrentRows)
        Dgv1.DataSource = dView
        cBuild = New SqlClient.SqlCommandBuilder(dAdp)
        'Dgv1.Columns(0).Visible = False

        ''Dgv1.Columns("ID").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        Dgv1.Columns("発行日").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("開始予定").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("終了予定").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("開始実績").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("終了実績").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("納品期限").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("支払予定日").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("支払日").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("連絡").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("請求").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("支払金額").DefaultCellStyle.Format = "#,##0"


        Dgv1.Columns("発行日").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("開始予定").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("終了予定").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("開始実績").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("終了実績").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("納品期限").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("支払予定日").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("支払日").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("連絡").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("請求").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("支払金額").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        On Error Resume Next

        Dim Path As String = ccS + "\MST業務.txt"


        Dim TextFile As IO.StreamReader
        Dim Text, Width(200) As String
        Text = ""
        If System.IO.File.Exists(Path) = True Then
            TextFile = New IO.StreamReader(Path, System.Text.Encoding.Default)
            Text = TextFile.ReadToEnd
            TextFile.Close()
            Width = Split(Text, ",")
            For Me.col = 0 To dTbl.Columns.Count - 1
                Dgv1.Columns(Me.col).Width = Val(Width(Me.col))
            Next
        End If
        On Error GoTo 0

        Me.Cursor = System.Windows.Forms.Cursors.Default
    End Sub
    '===============================================================================
    '
    '   終了
    '
    '===============================================================================
    Private Sub 終了_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 終了.Click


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
    '===============================================================================
    '
    '   削除
    '
    '===============================================================================
    Private Sub Dgv1_CellDoubleClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv1.CellDoubleClick

        If CheckBox1.Checked = False Then
            Exit Sub
        End If

        If e.RowIndex < 0 Then Exit Sub
         Dim row As Integer = e.RowIndex
        ans = MsgBox(dView(row)("プロジェクト番号") + " ( " + dView(row)("スタッフ名") + " ) を削除してもよいですね", MsgBoxStyle.OkCancel, "")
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

        dAdp = New SqlClient.SqlDataAdapter("SELECT * From 業務管理 WHERE (プロジェクト番号 LIKE '%" & TextBox1.Text & "%')", cn)
        dTbl = New DataTable
        cn.Open()
        dAdp.Fill(dTbl)
        cn.Close()

        dView = New DataView(dTbl, "", "ID DESC", DataViewRowState.CurrentRows)
        Dgv1.DataSource = dView
        cBuild = New SqlClient.SqlCommandBuilder(dAdp)
        Dgv1.Columns(0).Visible = True


        Dgv1.Columns("発行日").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("開始予定").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("終了予定").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("開始実績").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("終了実績").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("納品期限").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("支払予定日").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("支払日").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("連絡").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("請求").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("支払金額").DefaultCellStyle.Format = "#,##0"


        Dgv1.Columns("発行日").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("開始予定").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("終了予定").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("開始実績").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("終了実績").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("納品期限").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("支払予定日").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("支払日").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("連絡").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("請求").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("支払金額").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        On Error Resume Next

        Dim Path As String = ccS + "\MST業務.txt"



        Dim TextFile As IO.StreamReader
        Dim Text, Width(200) As String
        Text = ""
        If System.IO.File.Exists(Path) = True Then
            TextFile = New IO.StreamReader(Path, System.Text.Encoding.Default)
            Text = TextFile.ReadToEnd
            TextFile.Close()
            Width = Split(Text, ",")
            For Me.col = 0 To dTbl.Columns.Count - 1
                Dgv1.Columns(Me.col).Width = Val(Width(Me.col))
            Next
        End If
        On Error GoTo 0

    End Sub

    Private Sub SplitContainer1_Panel1_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles SplitContainer1.Panel1.Paint

    End Sub

    Private Sub Dgv1_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv1.CellContentClick

    End Sub
End Class