Public Class dbスタッフ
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


        dAdp = New SqlClient.SqlDataAdapter("SELECT * From MSTスタッフ", cn)
        dTbl = New DataTable
        cn.Open()
        dAdp.Fill(dTbl)
        cn.Close()
        dView = New DataView(dTbl, "", "ふりがな ASC", DataViewRowState.CurrentRows)
        Dgv1.DataSource = dView
        cBuild = New SqlClient.SqlCommandBuilder(dAdp)
        Dgv1.Columns(0).Visible = False
        Dim Path As String = ccS + "\MSTスタッフ.txt"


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


        Me.Cursor = System.Windows.Forms.Cursors.Default
    End Sub
    '===============================================================================
    '
    '   終了
    '
    '===============================================================================
    Private Sub 終了_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 終了.Click
        Dim Path As String = ccS + "\MSTスタッフ.txt"


        Dim TextFile As IO.StreamWriter
        Dim text As String = ""
        For Me.col = 0 To dTbl.Columns.Count - 1
            text = text + Str(Dgv1.Columns(Me.col).Width) + ","
        Next
        TextFile = New IO.StreamWriter(New IO.FileStream(path, IO.FileMode.Create))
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
        ans = MsgBox(dView(row)("氏名") + "を削除してもよいですね", MsgBoxStyle.OkCancel, "")
        If ans = 1 Then dView.Delete(row)
        Dgv1.ForeColor = Color.Black

    End Sub

    '===============================================================================
    '
    '   スタッフ管理表の印刷
    '
    '===============================================================================
    Private Sub 印刷_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 印刷.Click
        Dim row As Integer
        dView = New DataView(dTbl, "", "ふりがな DESC", DataViewRowState.CurrentRows)
        '===============================================================================
        '    業務日程表ファイルコピーして作成
        '===============================================================================
        Dim TempFile As String = "Tmpスタッフ登録.xls"
        ''Dim WorkFile As String =ccs+ "\" + TempFile


        Dim WorkFile As String = ccS + "\" + TempFile
        Call ExcelDel()
        If System.IO.File.Exists(WorkFile) Then System.IO.File.Delete(WorkFile)
        System.IO.File.Copy(BaseDir + "Template\" + TempFile, WorkFile)
        xlapp = CreateObject("Excel.Application")
        xlapp.DisplayAlerts = False
        xlbook = xlapp.Workbooks.Open(WorkFile)
        xlsheet = xlbook.Sheets(1)
        '===============================================================================
        '    作成
        '===============================================================================
        Dim xrow As Integer = 0
        Dim xrow1 As Integer = 0
        For row = 0 To dView.Count - 1
            xrow1 = xrow1 + 1
            
            If Not IsDBNull(dView(row)("氏名")) Then xlsheet.cells(xrow + xrow1 + 3, 1).value = dView(row)("氏名")
            If Not IsDBNull(dView(row)("ふりがな")) Then xlsheet.cells(xrow + xrow1 + 3, 2).value = dView(row)("ふりがな")
            If Not IsDBNull(dView(row)("作成")) Then xlsheet.cells(xrow + xrow1 + 3, 3).value = dView(row)("作成")
            If Not IsDBNull(dView(row)("翻訳")) Then xlsheet.cells(xrow + xrow1 + 3, 4).value = dView(row)("翻訳")
            If Not IsDBNull(dView(row)("QC")) Then xlsheet.cells(xrow + xrow1 + 3, 5).value = dView(row)("QC")
            If Not IsDBNull(dView(row)("翻訳QC")) Then xlsheet.cells(xrow + xrow1 + 3, 6).value = dView(row)("翻訳QC")
            If Not IsDBNull(dView(row)("レビュー")) Then xlsheet.cells(xrow + xrow1 + 3, 7).value = dView(row)("レビュー")
            If Not IsDBNull(dView(row)("コンサルタント")) Then xlsheet.cells(xrow + xrow1 + 3, 8).value = dView(row)("コンサルタント")
            If Not IsDBNull(dView(row)("特記事項")) Then xlsheet.cells(xrow + xrow1 + 3, 91).value = dView(row)("特記事項")
            If Not IsDBNull(dView(row)("〒")) Then xlsheet.cells(xrow + xrow1 + 3, 10).value = dView(row)("〒")
            If Not IsDBNull(dView(row)("住所")) Then xlsheet.cells(xrow + xrow1 + 3, 11).value = dView(row)("住所")
            If Not IsDBNull(dView(row)("振込先銀行名")) Then xlsheet.cells(xrow + xrow1 + 3, 12).value = dView(row)("振込先銀行名")
            If Not IsDBNull(dView(row)("店名")) Then xlsheet.cells(xrow + xrow1 + 3, 13).value = dView(row)("店名")
            If Not IsDBNull(dView(row)("口座")) Then xlsheet.cells(xrow + xrow1 + 3, 14).value = dView(row)("口座")
            If Not IsDBNull(dView(row)("口座番号")) Then xlsheet.cells(xrow + xrow1 + 3, 15).value = dView(row)("口座番号")
            If Not IsDBNull(dView(row)("口座名義")) Then xlsheet.cells(xrow + xrow1 + 3, 16).value = dView(row)("口座名義")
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