Public Class 業務詳細
    Private col, row As Integer
    Private 当月, 支払月 As String
    Private skip As Boolean = True
    Private row業務管理 As Integer
    Private sel_row As Integer

    Private 請求書番号, プロジェクト番号 As String
    Private BeffDate As Date
    '===============================================================================
    '
    '   初期設定
    '
    '===============================================================================
    Private Sub 営業部請求書発行_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor


        Dim SQL1 As String


        '===============================================================================
        '    営業管理設定
        '===============================================================================
        dAdp営業管理 = New SqlClient.SqlDataAdapter("SELECT * From 営業管理", cn)
        dTbl営業管理 = New DataTable
        cn.Open()
        dAdp営業管理.Fill(dTbl営業管理)
        cn.Close()


        Stop

        Dim 項目 As String = "業務管理.ID,業務管理.プロジェクト番号,業務管理.見積書番号,顧客名,業務内容,業務管理.プロジェクト名,スタッフ名,開始予定,開始実績,終了予定,終了実績,業務管理.受注状況,発注書送付"
        dAdp業務管理 = New SqlClient.SqlDataAdapter("SELECT " + 項目 + " From 業務管理 INNER JOIN 営業管理 ON 業務管理.見積書番号 = 営業管理.見積書番号 WHERE (業務管理.スタッフ名 <> '未定') ORDER BY プロジェクト番号 DESC,ID", cn)

        SQL1 = "SELECT " + 項目 + " From 業務管理 INNER JOIN 営業管理 ON 業務管理.見積書番号 = 営業管理.見積書番号 WHERE (業務管理.スタッフ名 <> '未定') ORDER BY プロジェクト番号 DESC,ID"

        Stop

        dTbl業務管理 = New DataTable
        cn.Open()
        dAdp業務管理.Fill(dTbl業務管理)
        cn.Close()
        cBuild業務管理 = New SqlClient.SqlCommandBuilder(dAdp業務管理)
        dTbl業務管理.Columns.Add("当月支払額")




        dAdpMST = New SqlClient.SqlDataAdapter("SELECT * From MSTスタッフ", cn)
        dTblMST = New DataTable
        cn.Open()
        dAdpMST.Fill(dTblMST)
        cn.Close()
        Call 表示()

        Me.Cursor = System.Windows.Forms.Cursors.Default
    End Sub

    '===============================================================================
    '
    '   表示
    '
    '===============================================================================
    Private Sub 表示()
        '========================================
        '   最終支払予定日、当月支払予定日、当月支払額
        '========================================
        条件 = "プロジェクト番号 > '" + 年度 + "-000' and プロジェクト番号 < '" + 年度 + "-999'"
        If R終了実績未入力.Checked = True Then 条件 = 条件 + " and 終了実績 is NULL"
        If R全体.Checked = True Then 条件 = 条件
        条件 = 条件 + " AND (受注状況 IS NULL OR 受注状況 = '受注' OR 受注状況 = '未定' OR 受注状況 = '')"

        dView業務管理 = New DataView(dTbl業務管理, 条件, "プロジェクト番号 DESC,ID", DataViewRowState.CurrentRows)
        dView業務管理X = New DataView(dTbl業務管理, 条件, "プロジェクト番号 DESC,ID", DataViewRowState.CurrentRows)

        Dgv業務管理.DataSource = dView業務管理
        For Me.col = 1 To dTbl業務管理.Columns.Count - 1
            Dgv業務管理.Columns(Me.col).Width = 80
            If Dgv業務管理.Columns(Me.col).Name = "開始実績" Or Dgv業務管理.Columns(Me.col).Name = "終了実績" Then
                Dgv業務管理.Columns(Me.col).ReadOnly = False
            Else
                Dgv業務管理.Columns(Me.col).ReadOnly = True
            End If
        Next


        Dgv業務管理.Columns("ID").Visible = False
        Dgv業務管理.Columns("プロジェクト番号").Width = 120
        Dgv業務管理.Columns("スタッフ名").Width = 100


        Dgv業務管理.Columns("当月支払額").Visible = False
        Dgv業務管理.Columns("受注状況").Visible = False

        For Me.col = 0 To dTbl業務管理.Columns.Count - 1
            Dgv業務管理.Columns(Me.col).ReadOnly = True
            Dgv業務管理.Columns(Me.col).DefaultCellStyle.BackColor = Color.LightGray
        Next

        Dgv業務管理.Columns("スタッフ名").DefaultCellStyle.BackColor = Color.Honeydew
        ''    Dgv業務管理.Columns("開始実績").DefaultCellStyle.BackColor = Color.White
        Dgv業務管理.Columns("終了実績").DefaultCellStyle.BackColor = Color.White

        Dgv業務管理.Columns("開始実績").ReadOnly = False
        Dgv業務管理.Columns("終了実績").ReadOnly = False


        Dgv業務管理.Columns("開始予定").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv業務管理.Columns("終了予定").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv業務管理.Columns("開始実績").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv業務管理.Columns("終了実績").DefaultCellStyle.Format = "yyyy/M/d"


        Dgv業務管理.Columns("当月支払額").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv業務管理.Columns("開始予定").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv業務管理.Columns("終了予定").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight



        Dgv業務管理.Columns("開始実績").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv業務管理.Columns("終了実績").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight


        Dgv業務管理.Columns("発注書送付").Width = 80
        Dgv業務管理.Columns("発注書送付").DefaultCellStyle.BackColor = Color.White
        Dgv業務管理.Columns("発注書送付").ReadOnly = False

        skip = False
        For Me.row = 0 To dView業務管理X.Count - 1
            If Not IsDBNull(dView業務管理(row)("業務内容")) Then
                If dView業務管理(row)("業務内容") = "全体" Then
                    Dgv業務管理.Rows(row).DefaultCellStyle.BackColor = Color.LightYellow
                Else
                    ''         dView業務管理(row)("開始実績") = dView業務管理(row)("開始予定")
                End If

            End If
        Next

        Dgv業務管理.Columns("見積書番号").Visible = False
        Dgv業務管理.Columns("業務内容").Visible = False


        Dim Path As String = ccS + "\プロジェクト実績登録.txt"

        Dim TextFile As IO.StreamReader
        Dim text As String = ""
        Dim Width(100) As String
        text = ""
        On Error Resume Next
        If System.IO.File.Exists(Path) = True Then
            TextFile = New IO.StreamReader(Path, System.Text.Encoding.Default)
            text = TextFile.ReadToEnd
            TextFile.Close()
            Width = Split(text, ",")
            For Me.col = 0 To dTbl業務管理.Columns.Count - 1
                If Val(Width(Me.col)) > 0 Then
                    Dgv業務管理.Columns(Me.col).Width = Val(Width(Me.col))
                End If
            Next
        End If

    End Sub




    '===============================================================================
    '
    '   表示
    '
    '===============================================================================
    Private Sub 表示2()
        '========================================
        '   最終支払予定日、当月支払予定日、当月支払額
        '========================================

        For Me.col = 0 To dTbl業務管理.Columns.Count - 1
            Dgv業務管理.Columns(Me.col).ReadOnly = True
            Dgv業務管理.Columns(Me.col).DefaultCellStyle.BackColor = Color.LightGray
        Next
        Dgv業務管理.Columns("スタッフ名").DefaultCellStyle.BackColor = Color.Honeydew
        ''    Dgv業務管理.Columns("開始実績").DefaultCellStyle.BackColor = Color.White
        Dgv業務管理.Columns("終了実績").DefaultCellStyle.BackColor = Color.White
        Dgv業務管理.Columns("開始実績").ReadOnly = False
        Dgv業務管理.Columns("終了実績").ReadOnly = False
        Dgv業務管理.Columns("開始予定").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv業務管理.Columns("終了予定").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv業務管理.Columns("開始実績").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv業務管理.Columns("終了実績").DefaultCellStyle.Format = "yyyy/M/d"

        Dgv業務管理.Columns("発注書送付").DefaultCellStyle.BackColor = Color.White
        Dgv業務管理.Columns("発注書送付").ReadOnly = False


        Dgv業務管理.Columns("当月支払額").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        Dgv業務管理.Columns("開始予定").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv業務管理.Columns("終了予定").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv業務管理.Columns("開始実績").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv業務管理.Columns("終了実績").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight




        skip = False
        For Me.row = 0 To dView業務管理X.Count - 1
            If Not IsDBNull(dView業務管理(row)("業務内容")) Then
                If dView業務管理(row)("業務内容") = "全体" Then Dgv業務管理.Rows(row).DefaultCellStyle.BackColor = Color.LightYellow
            End If
        Next


        If sel_row < 0 Then Exit Sub

        Dim 日付 As String



        itm0.Text = ""
        itm1.Text = ""
        itm2.Text = ""
        itm3.Text = ""
        itm4.Text = ""
        itm5.Text = ""
        itm6.Text = ""
        itm7.Text = ""
        itm8.Text = ""
        itm9.Text = ""
        itm10.Text = ""

        itm0.Text = dView業務管理(sel_row)("ID").ToString
        itm1.Text = dView業務管理(sel_row)("プロジェクト番号")

        itm2.Text = dView業務管理(sel_row)("見積書番号").ToString
        itm3.Text = dView業務管理(sel_row)("顧客名").ToString
        itm4.Text = dView業務管理(sel_row)("スタッフ名").ToString
        itm5.Text = dView業務管理(sel_row)("業務内容").ToString

        日付 = dView業務管理(sel_row)("開始予定").ToString
        If 日付 <> "" Then itm6.Text = Mid(日付, 1, 10)


        日付 = dView業務管理(sel_row)("終了予定").ToString
        If 日付 <> "" Then itm7.Text = Mid(日付, 1, 10)

        日付 = dView業務管理(sel_row)("開始実績").ToString
        If 日付 <> "" Then itm8.Text = Mid(日付, 1, 10)

        日付 = dView業務管理(sel_row)("終了実績").ToString
        If 日付 <> "" Then itm9.Text = Mid(日付, 1, 10)


        itm10.Text = dView業務管理(sel_row)("発注書送付").ToString


    End Sub







    '===============================================================================
    '
    '   終了
    '
    '===============================================================================
    Private Sub 終了_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 終了.Click



        Dim Path As String = ccS + "\業務管理.txt"

        Dim TextFile As IO.StreamWriter
        Dim text As String = ""

        For Me.col = 0 To dTbl業務管理.Columns.Count - 1
            text = text + Str(Dgv業務管理.Columns(Me.col).Width) + ","
        Next
        TextFile = New IO.StreamWriter(New IO.FileStream(Path, IO.FileMode.Create))
        TextFile.Write(text)
        TextFile.Close()

        Dim frm As New 初期画面


        frm.Show()
        Me.Close()
        Me.Hide()

    End Sub
    '===============================================================================
    '
    '   当月支払印刷
    '
    '===============================================================================
    Private Sub 当月支払印刷_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
    End Sub

    '===============================================================================
    '
    '   支払一覧印刷(スタッフ単位)
    '
    '===============================================================================
    Private Sub 支払一覧_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
    End Sub

    '===============================================================================
    '
    '   再表示
    '
    '================================================================= ==============
    Private Sub 再表示(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles R全体.CheckedChanged, R終了実績未入力.CheckedChanged
        If sender.checked = False Then Exit Sub
        If skip = True Then Exit Sub


        Dim Path As String = ccS + "\プロジェクト実績登録.txt"

        Dim TextFile As IO.StreamWriter
        Dim text As String = ""

        For Me.col = 0 To dTbl業務管理.Columns.Count - 1
            text = text + Str(Dgv業務管理.Columns(Me.col).Width) + ","
        Next
        TextFile = New IO.StreamWriter(New IO.FileStream(Path, IO.FileMode.Create))
        TextFile.Write(text)
        TextFile.Close()


        Call 表示()
    End Sub

    Private Sub Dgv業務管理_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv業務管理.CellClick
        If skip = True Then Exit Sub
        sel_row = e.RowIndex
        Call 表示2()
    End Sub


    Private Sub Dgv業務管理_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv業務管理.CellLeave


    End Sub

    Private Sub Dgv業務管理_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv業務管理.CellContentClick
        sel_row = e.RowIndex

        Call 表示2()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If itm0.Text = "" Or sel_row < 0 Then Exit Sub

        Dim SQL As String

        Dim 日付 As Date




        If itm8.Text <> "" Then
            Try
                日付 = itm8.Text
            Catch ex As Exception

                MsgBox(ErrorToString)
                Exit Sub

            End Try
        End If




        If itm9.Text <> "" Then
            Try
                日付 = itm9.Text
            Catch ex As Exception

                MsgBox(ErrorToString)
                Exit Sub

            End Try
        End If






        SQL = "UPDATE 業務管理 SET "
        If itm8.Text <> "" Then
            SQL = SQL + "開始実績='" & itm8.Text & " 0:00:00" & "' "

            dView業務管理(sel_row)("開始実績") = itm8.Text


        Else
            SQL = SQL + "開始実績=Null"
            dView業務管理(sel_row)("開始実績") = DBNull.Value

        End If

        If itm9.Text <> "" Then
            SQL = SQL + ",終了実績='" & itm9.Text & " 0:00:00" & "' "
            dView業務管理(sel_row)("終了実績") = itm9.Text

        Else
            SQL = SQL + ",終了実績=Null "
            dView業務管理(sel_row)("終了実績") = DBNull.Value


        End If


        If itm10.Text <> "" Then
            SQL = SQL + ",発注書送付='" & itm10.Text & "' "

            dView業務管理(sel_row)("発注書送付") = itm10.Text

        Else
            SQL = SQL + ",発注書送付=Null "
            dView業務管理(sel_row)("発注書送付") = ""


        End If


        SQL = SQL + " WHERE ID=" & itm0.Text
        dAdp営業管理 = New SqlClient.SqlDataAdapter(SQL, cn)
        dTbl営業管理 = New DataTable
        cn.Open()
        dAdp営業管理.Fill(dTbl営業管理)
        cn.Close()




        Call 表示2()

        '   Dim 項目 As String = "業務管理.ID,業務管理.プロジェクト番号,業務管理.見積書番号,顧客名,業務内容,スタッフ名,開始予定,開始実績,終了予定,終了実績,業務管理.受注状況,発注書送付"
        '   dAdp業務管理 = New SqlClient.SqlDataAdapter("SELECT " + 項目 + " From 業務管理 INNER JOIN 営業管理 ON 業務管理.見積書番号 = 営業管理.見積書番号", cn)
        '   dTbl業務管理 = New DataTable


        '   cn.Open()
        '   dAdp業務管理.Fill(dTbl業務管理)
        '   cn.Close()
        '   cBuild業務管理 = New SqlClient.SqlCommandBuilder(dAdp業務管理)
        '   dTbl業務管理.Columns.Add("当月支払額")



    End Sub
End Class