Public Class db営業管理
    Private dAdp As SqlClient.SqlDataAdapter
    Private dTbl As DataTable
    Private dView, dView1 As DataView
    Private dRow As DataRow
    Private dColumn As DataColumn
    Private cBuild As SqlClient.SqlCommandBuilder  '自動的に作られるＳＱＬ文
    Private row, col, row1, rowmax As Integer
    Private プロジェクト番号(3000), プロジェクト名(3000), 顧客名(3000) As String
    '===============================================================================
    '
    '   初期化
    '
    '=========================(======================================================
    Private Sub db営業管理_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor

        dAdp = New SqlClient.SqlDataAdapter("SELECT * From 営業管理", cn)
        dTbl = New DataTable
        cn.Open()
        dAdp.Fill(dTbl)
        cn.Close()
        Dim 開始番号 As String = 年度 + "-001"
        Dim 最終番号 As String = 年度 + "-999"
        条件 = "(プロジェクト番号 >= '" + 開始番号 + "' and プロジェクト番号 < '" + 最終番号 + "')"
        条件 = 条件 + " OR (プロジェクト番号 >= '00-000' and プロジェクト番号 < '00-999')"

        dView = New DataView(dTbl, 条件, "ID DESC", DataViewRowState.CurrentRows)
        For Me.row = 0 To dView.Count - 1
            プロジェクト番号(row) = dView(row)("プロジェクト番号")
            If Not IsDBNull(dView(row)("プロジェクト名")) Then プロジェクト名(row) = dView(row)("プロジェクト名")
            If Not IsDBNull(dView(row)("顧客名")) Then 顧客名(row) = dView(row)("顧客名")
        Next
        rowmax = row - 1
        For Me.row = 0 To rowmax
            dView1 = New DataView(dTbl, "プロジェクト番号 ='" + プロジェクト番号(row) + "' and 見積書番号 = '------'", "", DataViewRowState.CurrentRows)
            If dView1.Count = 0 Then
                dTbl.Rows.Add()
                row1 = dTbl.Rows.Count - 1
                dTbl.Rows(row1)("プロジェクト番号") = プロジェクト番号(row)
                dTbl.Rows(row1)("プロジェクト名") = プロジェクト名(row)
                dTbl.Rows(row1)("顧客名") = 顧客名(row)
                dTbl.Rows(row1)("見積書番号") = "------"
            End If
        Next
        Dgv1.DataSource = dView

        Dgv1.Columns("見積発行日").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("開始予定日").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("終了予定日").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("契約日").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("請求予定日1").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("入金予定日1").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("請求日1").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("入金日1").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("請求予定日2").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("入金予定日2").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("請求日2").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("入金日2").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("請求予定日3").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("入金予定日3").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("請求日3").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("入金日3").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv1.Columns("見積金額").DefaultCellStyle.Format = "#,##0"
        Dgv1.Columns("契約額").DefaultCellStyle.Format = "#,##0"
        Dgv1.Columns("入金予定額1").DefaultCellStyle.Format = "#,##0"
        Dgv1.Columns("入金額1").DefaultCellStyle.Format = "#,##0"
        Dgv1.Columns("入金予定額2").DefaultCellStyle.Format = "#,##0"
        Dgv1.Columns("入金額2").DefaultCellStyle.Format = "#,##0"
        Dgv1.Columns("入金予定額3").DefaultCellStyle.Format = "#,##0"
        Dgv1.Columns("入金額3").DefaultCellStyle.Format = "#,##0"

        Dgv1.Columns("見積金額").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("見積発行日").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("契約額").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("請求日1").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("請求日2").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("請求日3").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("入金日1").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("入金日2").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("入金日3").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("入金額1").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("入金額2").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("入金額3").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("入金予定額1").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("入金予定額2").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("入金予定額3").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("開始予定日").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("終了予定日").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("契約日").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("請求予定日1").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("請求予定日2").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("請求予定日3").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("入金予定日1").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("入金予定日2").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv1.Columns("入金予定日3").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        Dgv1.Columns("契約額").DefaultCellStyle.Format = "#,##0"
        Dgv1.Columns("入金予定額1").DefaultCellStyle.Format = "#,##0"
        Dgv1.Columns("入金額1").DefaultCellStyle.Format = "#,##0"
        Dgv1.Columns("入金予定額2").DefaultCellStyle.Format = "#,##0"
        Dgv1.Columns("入金額2").DefaultCellStyle.Format = "#,##0"
        Dgv1.Columns("入金予定額3").DefaultCellStyle.Format = "#,##0"
        Dgv1.Columns("入金額3").DefaultCellStyle.Format = "#,##0"


        Dim Path As String = ccS + "\MST営業.txt"

        Dim TextFile As IO.StreamReader
        Dim Text, Width(100) As String
        Text = ""
        On Error Resume Next


        If System.IO.File.Exists(Path) = True Then
            TextFile = New IO.StreamReader(Path, System.Text.Encoding.Default)
            Text = TextFile.ReadToEnd
            TextFile.Close()
            Width = Split(Text, ",")
            For Me.col = 0 To dTbl.Columns.Count - 1

                Dgv1.Columns(Me.col).Width = Val(Width(col))
            Next
        End If

        On Error GoTo 0

        cBuild = New SqlClient.SqlCommandBuilder(dAdp)
        Dgv1.Columns(0).Visible = False

        Me.Cursor = System.Windows.Forms.Cursors.Default
    End Sub
    '===============================================================================
    '
    '   終了
    '
    '===============================================================================
    Private Sub 終了_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 終了.Click


        Dim Path As String = ccS + "\MST営業.txt"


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
        ans = MsgBox(dView(row)("見積書番号") + "を削除してもよいですね", MsgBoxStyle.OkCancel, "")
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




    Private Sub SplitContainer1_Panel1_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles SplitContainer1.Panel1.Paint

    End Sub

    Private Sub Dgv1_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv1.CellContentClick

    End Sub
End Class