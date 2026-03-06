Public Class db顧客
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

        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor

        dAdp = New SqlClient.SqlDataAdapter("SELECT * From MST顧客", cn)
        dTbl = New DataTable
        cn.Open()
        dAdp.Fill(dTbl)
        cn.Close()
        dView = New DataView(dTbl, "", "ふりがな ASC", DataViewRowState.CurrentRows)
        Dgv1.DataSource = dView
        cBuild = New SqlClient.SqlCommandBuilder(dAdp)
        Dgv1.Columns(0).Visible = False
        Dim Path As String = ccS + "\MST顧客.txt"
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
        Dim Path As String = ccS + "\MST顧客.txt"


        Dim TextFile As IO.StreamWriter
        Dim text As String = ""
        For Me.col = 0 To dTbl.Columns.Count - 1
            text = text + Str(Dgv1.Columns(Me.col).Width) + ","
        Next
        TextFile = New IO.StreamWriter(New IO.FileStream(Path, IO.FileMode.Create))
        TextFile.Write(text)
        TextFile.Close()

        Dim frm As New 初期画面
        Dim frm1 As New 営業登録


        cn.Open()
        Try
            dAdp.Update(dTbl)
        Catch ex As Exception
            cn.Close()
            MsgBox(ErrorToString)
            If 新規 = False Then
                frm.Show()
            Else
                frm1.Show()
            End If
            Me.Close()
            Me.Hide()

        End Try
        cn.Close()

        If 新規 = False Then
            frm.Show()
        Else
            frm1.Show()
        End If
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
        ans = MsgBox(dView(row)("顧客名") + "を削除してもよいですね", MsgBoxStyle.OkCancel, "")
        If ans = 1 Then dView.Delete(row)
        Dgv1.ForeColor = Color.Black
       End Sub

    '===============================================================================
    '
    '   顧客データ印字
    '
    '===============================================================================
    Private Sub 印刷_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 印刷.Click
        Dim row As Integer
        dView = New DataView(dTbl, "", "ふりがな ASC", DataViewRowState.CurrentRows)
        '===============================================================================
        '    業務日程表ファイルコピーして作成
        '===============================================================================
        Dim TempFile As String = "Tmp顧客登録.xls"
        ''Dim WorkFile As String =ccs+ "\" + TempFile

        Dim WorkFile As String = ccS + "\" + TempFile


        Call ExcelDel()
        If System.IO.File.Exists(WorkFile) Then System.IO.File.Delete(WorkFile)
        System.IO.File.Copy(BaseDir + "Template\" + TempFile, WorkFile)
        xlapp = CreateObject("Excel.Application")
        xlapp.DisplayAlerts = False
        xlapp.visible = True
        xlbook = xlapp.Workbooks.Open(WorkFile)
        xlsheet = xlbook.Sheets(1)
        '===============================================================================
        '    作成
        '===============================================================================
        Dim xrow As Integer = 0
        Dim xrow1 As Integer = 0
        For row = 0 To dView.Count - 1
            xrow1 = xrow1 + 1
            If Not IsDBNull(dView(row)("顧客コード")) Then xlsheet.cells(xrow1 + xrow + 3, 1).value = row + 1
            If Not IsDBNull(dView(row)("顧客名")) Then xlsheet.cells(xrow1 + xrow + 3, 2).value = dView(row)("顧客名")
            If Not IsDBNull(dView(row)("ふりがな")) Then xlsheet.cells(xrow1 + xrow + 3, 3).value = dView(row)("ふりがな")
            If Not IsDBNull(dView(row)("支払要項")) Then xlsheet.cells(xrow1 + xrow + 3, 4).value = dView(row)("支払要項")
            If Not IsDBNull(dView(row)("備考")) Then xlsheet.cells(xrow1 + xrow + 3, 5).value = dView(row)("備考")
        Next
        xlapp.visible = True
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

    Private Sub Dgv1_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv1.CellContentClick

    End Sub
End Class