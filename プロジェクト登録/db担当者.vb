Public Class db担当者
    Private dAdp As SqlClient.SqlDataAdapter
    Private dTbl As DataTable
    Private dView, dView2 As DataView
    Private dRow As DataRow
    Private dColumn As DataColumn
    Private cBuild As SqlClient.SqlCommandBuilder  '自動的に作られるＳＱＬ文
    Private row, col As Integer
    '===============================================================================
    '
    '   初期化
    '
    '===============================================================================
    Private Sub MST社員_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor

        PrinterSet = False
        dAdp = New SqlClient.SqlDataAdapter("SELECT * From MST社員", cn)
        dTbl = New DataTable
        cn.Open()
        dAdp.Fill(dTbl)
        cn.Close()
        dView = New DataView(dTbl, "", "ふりがな ASC", DataViewRowState.CurrentRows)
        Dgv1.DataSource = dView
        cBuild = New SqlClient.SqlCommandBuilder(dAdp)
        Dgv1.Columns(0).Visible = False
        Dgv1.Columns("メールアドレス").Width = 250
        Dim Path As String = ccS + "\MST担当者.txt"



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

        Dim Path As String = ccS + "\MST担当者.txt"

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
        Me.row = e.RowIndex
        ans = MsgBox(dView(Me.row)("氏名") + "　さんを削除してもよろしいですね", MsgBoxStyle.OkCancel, "")
        If ans = 1 Then dView.Delete(Me.row)
        Dgv1.ForeColor = Color.Black

    End Sub

    '===============================================================================
    '
    '   担当者登録印字
    '
    '===============================================================================
    Private Sub 印刷_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 印刷.Click
        Dim row As Integer
        dView = New DataView(dTbl, "", "ふりがな DESC", DataViewRowState.CurrentRows)
        '===============================================================================
        '    業務日程表ファイルコピーして作成
        '===============================================================================
        Dim TempFile As String = "Tmpプロジェクト担当者登録.xls"


        Dim WorkFile As String = ccS + "\" + TempFile
        ''Dim WorkFile As String =ccs+ "\" + TempFile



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
        For row = 0 To dView.Count - 1
            '===============================================================================
            '    行をコピー
            '===============================================================================
            xlsheet.Range("4:4").copy()
            xlsheet.Range("4:4").insert()
            For i = 1 To 5 : xlsheet.cells(4, i).value = Nothing : Next
            '===============================================================================
            '    見積書登録
            '===============================================================================
            If Not IsDBNull(dView(row)("氏名")) Then xlsheet.cells(4, 1).value = dView(row)("氏名")
            If Not IsDBNull(dView(row)("ふりがな")) Then xlsheet.cells(4, 2).value = dView(row)("ふりがな")
            If Not IsDBNull(dView(row)("権限")) Then xlsheet.cells(4, 3).value = dView(row)("権限")
            If Not IsDBNull(dView(row)("メールアドレス")) Then xlsheet.cells(4, 4).value = dView(row)("メールアドレス")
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