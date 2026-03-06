Public Class db見積明細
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


        dAdp = New SqlClient.SqlDataAdapter("SELECT * From 見積明細", cn)
        dTbl = New DataTable
        cn.Open()
        dAdp.Fill(dTbl)
        cn.Close()

        条件 = ""



        dView = New DataView(dTbl, 条件, "ID DESC", DataViewRowState.CurrentRows)
        Dgv1.DataSource = dView
        cBuild = New SqlClient.SqlCommandBuilder(dAdp)
        Dgv1.Columns(0).Visible = False


        Dgv1.Columns("明細金額").DefaultCellStyle.Format = "#,##0"
        Dgv1.Columns("金額").DefaultCellStyle.Format = "#,##0"


        Dgv1.Columns("見積書番号").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        Dgv1.Columns("見積明細").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft

        Dgv1.Columns("明細金額").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("金額").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight


        Dim Path As String = ccS + "\MST見積明細.txt"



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
            Next
        End If

        Me.Cursor = System.Windows.Forms.Cursors.Default

    End Sub
    '===============================================================================
    '
    '   終了
    '
    '===============================================================================
    Private Sub 終了_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 終了.Click

        Dim Path As String = ccS + "\MST見積明細.txt"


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
        ans = MsgBox(dView(row)("見積書番号") + " ( " + dView(row)("見積明細") + " ) を削除してもよいですね", MsgBoxStyle.OkCancel, "")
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
        dAdp = New SqlClient.SqlDataAdapter("SELECT * From 見積明細 WHERE (見積書番号 LIKE '%" & TextBox1.Text & "%')", cn)
        dTbl = New DataTable
        cn.Open()
        dAdp.Fill(dTbl)
        cn.Close()

        条件 = "" ''"(見積書番号 LIKE '%" & TextBox1.Text & "'%)"


        dView = New DataView(dTbl, 条件, "ID ASC", DataViewRowState.CurrentRows)
        Dgv1.DataSource = dView
        cBuild = New SqlClient.SqlCommandBuilder(dAdp)
        Dgv1.Columns(0).Visible = False

        Dgv1.DataSource = dView


        Dgv1.Columns("明細金額").DefaultCellStyle.Format = "#,##0"
        Dgv1.Columns("金額").DefaultCellStyle.Format = "#,##0"


        Dgv1.Columns("見積書番号").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        Dgv1.Columns("見積明細").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft

        Dgv1.Columns("明細金額").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("金額").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight


        Dim Path As String = ccS + "\MST見積明細.txt"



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
            Next
        End If
    End Sub

    Public Sub New()

        ' この呼び出しは、Windows フォーム デザイナで必要です。
        InitializeComponent()

        ' InitializeComponent() 呼び出しの後で初期化を追加します。

    End Sub

    Private Sub SplitContainer1_Panel1_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles SplitContainer1.Panel1.Paint

    End Sub
End Class