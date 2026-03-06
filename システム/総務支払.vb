Public Class 総務支払
    Private col, row As Integer
    Private 当月, 次月 As String
    Private skip As Boolean = True
    Private row業務管理 As Integer
    Private 請求書番号, プロジェクト番号 As String
    Private BeffDate As Date
    Private 見積書番号 As String
  

    '===============================================================================
    '
    '   初期設定
    '
    '===============================================================================
    Private Sub 営業部請求書発行_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor

        '===============================================================================
        '    営業管理設定
        '===============================================================================


        dAdp営業管理 = New SqlClient.SqlDataAdapter("SELECT * From 営業管理 ", cn)
        dTbl営業管理 = New DataTable






        cn.Open()
        dAdp営業管理.Fill(dTbl営業管理)
        cn.Close()




        Dim sql1 As String
        Dim sql2 As String




        Call 表示()

        Me.Cursor = System.Windows.Forms.Cursors.Default
    End Sub

    '===================================.============================================
    '
    '   表示(業務管理の表示)
    '
    '===============================================================================
    Private Sub 表示()


        Dim 当月1 As Date
        '===============================================================================
        '    営業管理設定
        '===============================================================================
        dAdp営業管理 = New SqlClient.SqlDataAdapter("SELECT * From 営業管理 ", cn)
        dTbl営業管理 = New DataTable
        cn.Open()
        dAdp営業管理.Fill(dTbl営業管理)
        cn.Close()
        Dim sql1 As String
        Dim sql2 As String

        sql1 = "SELECT 業務管理.ID,業務管理.プロジェクト番号, 営業管理.顧客名,業務管理.見積書番号,業務管理.プロジェクト名,業務管理.スタッフ名,業務管理.業務内容,業務管理.文書の種類,業務管理.作業に関する指示,業務管理.指示2,業務管理.指示3,業務管理.発行日,業務管理.開始予定,業務管理.終了予定,業務管理.開始実績,業務管理.終了実績,業務管理.納品方法1,業務管理.納品方法2,業務管理.納品期限,業務管理.補足,業務管理.支払金額,業務管理.支払予定日,業務管理.支払日,業務管理.その他1,業務管理.その他2,業務管理.その他3,業務管理.納品方法その他,業務管理.備考,業務管理.連絡,業務管理.請求,業務管理.支払管理,業務管理.発注書確認,業務管理.費用コース補足1,業務管理.費用コース補足2,業務管理.費用コース1,業務管理.費用コース2,業務管理.お支払予定月,業務管理.受注状況,業務管理.発注書送付
 From 業務管理  INNER Join 営業管理 ON 業務管理.見積書番号 =営業管理.見積書番号 WHERE (支払管理 Is NULL Or 支払管理 = 'True')"



        sql2 = "SELECT * FROM 業務管理 INNER JOIN MSTスタッフ ON 業務管理.スタッフ名 = MSTスタッフ.氏名 WHERE  (支払管理 is NULL OR 支払管理 = 'True')"


        dAdp業務管理2 = New SqlClient.SqlDataAdapter(sql2, cn)
        dTbl業務管理2 = New DataTable
        cn.Open()
        dAdp業務管理2.Fill(dTbl業務管理2)
        cn.Close()



        dAdp業務管理 = New SqlClient.SqlDataAdapter(sql1, cn)
        dTbl業務管理 = New DataTable
        cBuild業務管理 = New SqlClient.SqlCommandBuilder(dAdp業務管理)
        cn.Open()

        dAdp業務管理.Fill(dTbl業務管理)
        cn.Close()
        dAdpMST = New SqlClient.SqlDataAdapter("SELECT * From MSTスタッフ", cn)
        dTblMST = New DataTable
        cn.Open()
        dAdpMST.Fill(dTblMST)
        cn.Close()


        '========================================
        '   条件設定
        '========================================
        当月 = Format(DTP1.Value, "yyyy/M")
        L対象月.Text = 当月
        当月1 = Format(DTP1.Value, "yyyy/MM") + "/01"
        次月 = Format(DateAdd(DateInterval.Month, 1, DTP1.Value), "yyyy/MM") + "/01"
        条件 = "支払予定日>='" + 当月 + "' and 支払予定日<'" + 次月 + "' and 支払金額 Not is NULL and 業務内容 <>'全体' AND 備考='ﾚ' "

        条件2 = "支払予定日>='" + 当月1 + "' and 支払予定日<'" + 次月 + "' and 支払金額 Not is NULL and 業務内容 <>'全体' AND 備考='ﾚ'"
        ''条件2 = "支払予定日>='" + 当月1 + "' and 支払予定日<'" + 次月 + "' and 支払金額 Not is NULL and 業務内容 <>'全体' AND 備考='ﾚ' and プロジェクト番号>'15-032'" '' and プロジェクト番号<'15-040'"

        '========================================
        '   コンボボックス登録
        '========================================
        dView業務管理 = New DataView(dTbl業務管理, 条件, "スタッフ名 ASC", DataViewRowState.CurrentRows)
        dView業務管理X = New DataView(dTbl業務管理, 条件, "スタッフ名 ASC", DataViewRowState.CurrentRows)


        CB担当者.Items.Clear()
        Dim 担当者名 As String = ""
        For Me.row = 0 To dView業務管理.Count - 1
            If Not IsDBNull(dView業務管理(Me.row)("スタッフ名")) Then
                If dView業務管理(Me.row)("スタッフ名") <> 担当者名 Then
                    担当者名 = dView業務管理(Me.row)("スタッフ名")
                    CB担当者.Items.Add(担当者名)
                    If Me.row = 0 Then CB担当者.Text = 担当者名
                End If
            End If
        Next
        '========================================
        '   表示
        '========================================
        Dgv業務管理.DataSource = dView業務管理

        For Me.col = 0 To dTbl業務管理.Columns.Count - 1
            Dgv業務管理.Columns(Me.col).Visible = False
            Dgv業務管理.Columns(col).SortMode = DataGridViewColumnSortMode.NotSortable
        Next
        Dgv業務管理.Columns("プロジェクト番号").Visible = True
        Dgv業務管理.Columns("プロジェクト番号").SortMode = DataGridViewColumnSortMode.Automatic

        Dgv業務管理.Columns("顧客名").Visible = True
        Dgv業務管理.Columns("顧客名").SortMode = DataGridViewColumnSortMode.Automatic


        Dgv業務管理.Columns("プロジェクト名").Visible = True
        Dgv業務管理.Columns("スタッフ名").Visible = True
        Dgv業務管理.Columns("スタッフ名").SortMode = DataGridViewColumnSortMode.Automatic

        Dgv業務管理.Columns("業務内容").Visible = True
        Dgv業務管理.Columns("発行日").Visible = True
        Dgv業務管理.Columns("発行日").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv業務管理.Columns("支払金額").Visible = True
        Dgv業務管理.Columns("支払金額").DefaultCellStyle.Format = "#,##0"
        Dgv業務管理.Columns("スタッフ名").Visible = True
        Dgv業務管理.Columns("支払予定日").Visible = True
        Dgv業務管理.Columns("支払予定日").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv業務管理.Columns("支払日").Visible = True
        Dgv業務管理.Columns("支払日").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv業務管理.Columns("連絡").Visible = True
        Dgv業務管理.Columns("請求").Visible = True
        Dgv業務管理.Columns("連絡").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv業務管理.Columns("請求").DefaultCellStyle.Format = "yyyy/M/d"

        Dgv業務管理.Columns("プロジェクト番号").Width = 100
        Dgv業務管理.Columns("プロジェクト名").Width = 140
        Dgv業務管理.Columns("スタッフ名").Width = 100
        Dgv業務管理.Columns("業務内容").Width = 120
        Dgv業務管理.Columns("発行日").Width = 80
        Dgv業務管理.Columns("支払金額").Width = 80
        Dgv業務管理.Columns("支払予定日").Width = 80
        Dgv業務管理.Columns("支払日").Width = 80
        Dgv業務管理.Columns("連絡").Width = 80
        Dgv業務管理.Columns("連絡").HeaderText = "費用連絡日"
        Dgv業務管理.Columns("請求").Width = 80



        For Me.col = 0 To dTbl業務管理.Columns.Count - 1
            Dgv業務管理.Columns(Me.col).ReadOnly = True
            Dgv業務管理.Columns(Me.col).DefaultCellStyle.BackColor = Color.LightGray
            Dgv業務管理.Columns(Me.col).ReadOnly = True
        Next
        Dgv業務管理.Columns("スタッフ名").DefaultCellStyle.BackColor = Color.Honeydew

        Dgv業務管理.Columns("支払予定日").DefaultCellStyle.BackColor = Color.LightYellow
        Dgv業務管理.Columns("支払予定日").ReadOnly = False
        Dgv業務管理.Columns("支払日").DefaultCellStyle.BackColor = Color.White
        Dgv業務管理.Columns("支払日").ReadOnly = False
        Dgv業務管理.Columns("連絡").DefaultCellStyle.BackColor = Color.White
        Dgv業務管理.Columns("連絡").ReadOnly = False
        Dgv業務管理.Columns("請求").DefaultCellStyle.BackColor = Color.White
        Dgv業務管理.Columns("請求").ReadOnly = False



        Dgv業務管理.Columns("発行日").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv業務管理.Columns("支払金額").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv業務管理.Columns("支払予定日").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv業務管理.Columns("支払日").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv業務管理.Columns("連絡").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv業務管理.Columns("請求").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight


        Dgv業務管理.AutoGenerateColumns = False

        Dim Path As String = ccS + "\総務支払.txt"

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
                If Val(Width(Me.col)) > 0 Then Dgv業務管理.Columns(Me.col).Width = Val(Width(Me.col))
            Next
        End If
        skip = False


    End Sub
    '===============================================================================
    '
    '   終了
    '
    '===============================================================================
    Private Sub 終了_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 終了.Click
        Dim frm As New 初期画面


        Dim Path As String = ccS + "\総務支払.txt"

        Dim TextFile As IO.StreamWriter
        Dim text As String = ""

        For Me.col = 0 To dTbl業務管理.Columns.Count - 1
            text = text + Str(Dgv業務管理.Columns(Me.col).Width) + ","
        Next
        TextFile = New IO.StreamWriter(New IO.FileStream(Path, IO.FileMode.Create))
        TextFile.Write(text)
        TextFile.Close()

        frm.Show()
        Me.Close()
        Me.Hide()


        Exit Sub



        cn.Open()
        Try
            dAdp業務管理.Update(dTbl業務管理)
        Catch ex As Exception
            cn.Close()
            MsgBox(ErrorToString)
            frm.Show()
            Me.Close()
            Me.Hide()
        End Try
        cn.Close()


    End Sub
    '===============================================================================
    '
    '   支払予定表印刷
    '
    '===============================================================================
    Private Sub 当月支払印刷_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 当月支払印刷.Click

        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor


        Dim 総額 As Integer
        Dim プロジェクト番号 As String
        Dim プロジェクト名 As String
        Dim 顧客名 As String



        Dim cn3 As New SqlClient.SqlConnection("Data Source=" & sql_server_nm & sql_property)
        Dim SQL
        Dim cmd As SqlClient.SqlCommand
        '    Dim sqlTrans As SqlClient.SqlTransaction

        Dim reader As SqlClient.SqlDataReader
        Dim i, j As Integer
        Dim checkno(30000) As String
        Dim cno As Integer

        System.Data.SqlClient.SqlConnection.ClearPool(cn3)



        System.Data.SqlClient.SqlConnection.ClearPool(cn3)
        cn3.Open()
        SQL = "SELECT プロジェクト番号 FROM 費用算出一覧表 WHERE 社長確認<>'True' or 社長確認 IS NULL"

        cmd = New SqlClient.SqlCommand(SQL, cn3)
        cmd.CommandText = SQL
        reader = cmd.ExecuteReader()

        cno = 0



        While reader.Read
            If Not IsDBNull(reader.GetValue(0)) Then
                cno = cno + 1

                checkno(cno) = reader.GetValue(0)
            End If
        End While

        reader.Close()
        cmd.Dispose()
        cn3.Close()

        '===============================================================================
        '    支払予定表コピーして作成
        '===============================================================================
        ''Dim TempFile As String = "Tmp支払予定表.xls"

        Dim TempFile As String = "Tmp外注加工費一覧.xlsx"
        Dim WorkFile As String = ccS + "\" + TempFile




        Call ExcelDel()
        If System.IO.File.Exists(WorkFile) Then
            System.IO.File.Delete(WorkFile)
        End If
        System.IO.File.Copy(BaseDir + "Template\" + TempFile, WorkFile)
        xlapp = CreateObject("Excel.Application")
        xlapp.DisplayAlerts = False
        xlbook = xlapp.Workbooks.Open(WorkFile)

        xlsheet = xlbook.Sheets(1)
        '===============================================================================
        '    支払予定表
        '===============================================================================

        Dim c0 As Integer

        Dim 支払日 As Date = dView業務管理(0)("支払予定日")
        xlsheet.Cells(4, 6) = "支払日：" + Format(支払日, "yyyy年M月d日")



        dView業務管理 = New DataView(dTbl業務管理2, 条件2, "ふりがな ASC", DataViewRowState.CurrentRows)
        dView業務管理X = New DataView(dTbl業務管理2, 条件2, "ふりがな ASC", DataViewRowState.CurrentRows)


        ''        dView業務管理 = New DataView(dTbl業務管理, 条件, "ふりがな ASC", DataViewRowState.CurrentRows)
        ''       dView業務管理X = New DataView(dTbl業務管理, 条件, "ふりがな ASC", DataViewRowState.CurrentRows)


        Dgv業務管理.DataSource = dView業務管理



        xlsheet.cells(3, 1) = Format(DTP1.Value, "yyyy年M月") + "支払予定表"
        スタッフ名 = ""
        ''  On Error Resume Next
        For Me.row = 0 To dView業務管理.Count - 1
            If InStr(dView業務管理(Me.row)("スタッフ名"), "河合") > 0 Then


            End If


            xlsheet.Cells(Me.row + 6, 1) = dView業務管理(Me.row)("スタッフ名")
            xlsheet.Cells(Me.row + 6, 2) = dView業務管理(Me.row)("プロジェクト番号")

            プロジェクト番号 = dView業務管理(Me.row)("プロジェクト番号")
            見積書番号 = dView業務管理(Me.row)("見積書番号")

            dView営業管理 = New DataView(dTbl営業管理, "プロジェクト番号='" & プロジェクト番号 & "' AND 見積書番号 ='------'", "", DataViewRowState.CurrentRows)
            If dView営業管理.Count > 0 Then xlsheet.Cells(Me.row + 6, 3) = dView営業管理(0)("顧客名")

            xlsheet.Cells(Me.row + 6, 4) = dView業務管理(Me.row)("業務内容")
            If dView営業管理.Count > 0 Then xlsheet.Cells(Me.row + 6, 5) = dView営業管理(0)("プロジェクト名")



            ''   xlsheet.Cells(Me.row + 6, 6) = Format(Val(dView業務管理(Me.row)("支払金額")) / 1.1, "#,##0")


            xlsheet.Cells(Me.row + 6, 7) = Format(Val(dView業務管理(Me.row)("支払金額")), "#,##0")



            If スタッフ名 <> dView業務管理(Me.row)("スタッフ名") Then
                総額 = 0
                スタッフ名 = dView業務管理(Me.row)("スタッフ名")
            End If
            総額 = 総額 + Val(dView業務管理(Me.row)("支払金額"))



            c0 = -1
            Do
                c0 = c0 + 1
            Loop Until checkno(c0) = プロジェクト番号 Or c0 > cno

            If プロジェクト番号 <> "" And checkno(c0) = プロジェクト番号 Then




                With xlsheet.Range("A" & Trim(Str(Me.row + 6)) & ":F" & Trim(Str(Me.row + 6))).Interior
                    'セルのカラーを設定する下記のどの方法でも可
                    .Color = 13421823


                End With






            End If

            If Me.row = dView業務管理.Count - 1 Then
                '' xlsheet.Cells(Me.row + 6, 7) = Format(総額, "#,##0")
                xlsheet.Cells(Me.row + 6, 8) = Format(総額, "#,##0")
            Else
                If dView業務管理(Me.row)("スタッフ名") <> dView業務管理(Me.row + 1)("スタッフ名") Then
                    ''   xlsheet.Cells(Me.row + 6, 7) = Format(総額, "#,##0")
                    xlsheet.Cells(Me.row + 6, 8) = Format(総額, "#,##0")
                End If
            End If



            xlsheet.Cells(Me.row + 6, 9) = dView業務管理(Me.row)("免税課税")

        Next
        On Error GoTo 0
        '===============================================================================
        '    支払予定表表示
        '===============================================================================
        xlapp.Visible = True
        'xlbook.close()


        Call 表示()

        ''        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
        ''        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.Cursor = System.Windows.Forms.Cursors.Default
    End Sub

    '===============================================================================
    '
    '   支払一覧印刷(スタッフ単位)
    '
    '===============================================================================
    Private Sub 支払一覧_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 支払連絡書印刷.Click
        If dView業務管理.Count = 0 Then Exit Sub


        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
        ''        Me.Cursor = System.Windows.Forms.Cursors.Default


        Dim 支払一覧, スタッフ名 As String
        スタッフ名 = CB担当者.Text
        '===============================================================================
        '    支払一覧ファイルコピーして作成
        '===============================================================================
        Dim TempFile As String = "Tmp支払一覧.xls"
        Dim WorkFile As String = ccS + "\" + TempFile
        Call ExcelDel()
        If System.IO.File.Exists(WorkFile) Then System.IO.File.Delete(WorkFile)
        System.IO.File.Copy(BaseDir + "Template\" + TempFile, WorkFile)
        xlapp = CreateObject("Excel.Application")
        xlapp.DisplayAlerts = False
        xlbook = xlapp.Workbooks.Open(WorkFile)

        xlsheet = xlbook.Sheets(1)
        On Error Resume Next
        '===============================================================================
        '    支払一覧作成
        '===============================================================================
        xlsheet.Cells(3, 5) = Today
        xlsheet.Cells(4, 5) = ""

        xlsheet.Cells(4, 1) = スタッフ名 + "　殿"
        xlsheet.Cells(15, 1) = "下記の諸費用につき、" + Format(DTP1.Value, "yyyy年M月") + "末にお支払いさせて頂きますので宜しく御願い致します。"
        dViewMST = New DataView(dTblMST, "氏名='" + スタッフ名 + "'", "", DataViewRowState.CurrentRows)
        '===============================================================================
        '    明細作成
        '===============================================================================
        dView業務管理 = New DataView(dTbl業務管理, 条件 + " and スタッフ名='" + スタッフ名 + "'", "", DataViewRowState.CurrentRows)
        dView業務管理X = New DataView(dTbl業務管理, 条件 + " and スタッフ名='" + スタッフ名 + "'", "", DataViewRowState.CurrentRows)
        For Me.row = 0 To dView業務管理.Count - 1
            ''   dView業務管理X(Me.row)("連絡") = Today
            プロジェクト番号 = dView業務管理(Me.row)("プロジェクト番号")
            xlsheet.Cells(17 + Me.row, 1) = プロジェクト番号
            dView営業管理 = New DataView(dTbl営業管理, "プロジェクト番号='" + プロジェクト番号 + "'", "", DataViewRowState.CurrentRows)
            xlsheet.Cells(17 + Me.row, 2) = dView営業管理(0)("顧客名")
            xlsheet.Cells(17 + Me.row, 3) = dView業務管理(Me.row)("業務内容")
            xlsheet.Cells(17 + Me.row, 4) = dView営業管理(0)("プロジェクト名")
            xlsheet.Cells(17 + Me.row, 5) = dView業務管理(Me.row)("支払金額")
        Next
        dView業務管理 = New DataView(dTbl業務管理, 条件, "", DataViewRowState.CurrentRows)
        dView業務管理X = New DataView(dTbl業務管理, 条件, "", DataViewRowState.CurrentRows)
        On Error GoTo 0
        '===============================================================================
        '    支払予定表表示
        '===============================================================================
        xlapp.Visible = True
        'xlbook.close()



        ''        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
        Me.Cursor = System.Windows.Forms.Cursors.Default

    End Sub

    '===============================================================================
    '
    '   請求書印刷（スタッフ用）
    '
    '===============================================================================
    Private Sub 請求書印刷_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 請求書印刷.Click



        If dView業務管理.Count = 0 Then Exit Sub

        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor

        Dim line_max As Integer

        Dim スタッフ請求書, スタッフ名 As String
        Dim 作業月 As Date
        スタッフ名 = CB担当者.Text
        '===============================================================================
        '    請求書ファイルコピーして作成
        '===============================================================================


        Dim TempFile As String = "Tmpスタッフ請求書.xls"






        Dim WorkFile As String = ccS + "\" + TempFile
        Call ExcelDel()
        Application.DoEvents()
        If System.IO.File.Exists(WorkFile) Then System.IO.File.Delete(WorkFile)
        System.IO.File.Copy(BaseDir + "Template\" + TempFile, WorkFile)
        xlapp = CreateObject("Excel.Application")
        xlapp.DisplayAlerts = False
        xlbook = xlapp.Workbooks.Open(WorkFile)
        xlsheet = xlbook.Sheets(1)
        On Error Resume Next
        '===============================================================================
        '    請求書作成
        '===============================================================================

        xlsheet.Cells(1, 5) = Format(DTP1.Value, "yyyy年M月d日")
        ''xlsheet.Cells(4, 1) = スタッフ名 + "　殿"
        xlsheet.Cells(4, 1) = "株式会社　アールピーエム　殿"

        dViewMST = New DataView(dTblMST, "氏名='" + スタッフ名 + "'", "", DataViewRowState.CurrentRows)
        xlsheet.Cells(6, 4) = Space(40) + "〒 " + dViewMST(0)("〒")
        xlsheet.Cells(7, 4) = Space(40) + dViewMST(0)("住所")
        ''     xlsheet.Cells(9, 4) = Space(80) + dViewMST(0)("氏名")
        作業月 = DateAdd(DateInterval.Month, -1, DTP1.Value)

        xlsheet.Cells(29, 1) = Format(作業月, "M月") + "分お支払金額。"

        xlsheet.Cells(31, 1) = "上記金額を" + Format(DTP1.Value, "yyyy年M月") + "末までに下記の口座へお振込をお願い致します。"
        xlsheet.Cells(33, 2) = dViewMST(0)("振込先銀行名") + "　" + dViewMST(0)("店名")
        xlsheet.Cells(34, 2) = dViewMST(0)("口座") + "　" + dViewMST(0)("口座番号") + "　" + dViewMST(0)("口座名義")
        '===============================================================================
        '    明細作成
        '===============================================================================
        dView業務管理 = New DataView(dTbl業務管理, 条件 + " and スタッフ名='" + スタッフ名 + "'", "", DataViewRowState.CurrentRows)
        dView業務管理X = New DataView(dTbl業務管理, 条件 + " and スタッフ名='" + スタッフ名 + "'", "", DataViewRowState.CurrentRows)
        For Me.row = 0 To dView業務管理.Count - 1
            ''  dView業務管理(Me.row)("請求") = Today
            プロジェクト番号 = dView業務管理(Me.row)("プロジェクト番号")
            xlsheet.Cells(18 + Me.row, 1) = プロジェクト番号
            dView営業管理 = New DataView(dTbl営業管理, "プロジェクト番号='" + プロジェクト番号 + "'", "", DataViewRowState.CurrentRows)
            xlsheet.Cells(18 + Me.row, 2) = dView営業管理(0)("顧客名")
            xlsheet.Cells(18 + Me.row, 3) = dView業務管理(Me.row)("業務内容")
            xlsheet.Cells(18 + Me.row, 4) = dView営業管理(0)("プロジェクト名")
            xlsheet.Cells(18 + Me.row, 5) = dView業務管理(Me.row)("支払金額")
        Next
        dView業務管理 = New DataView(dTbl業務管理, 条件, "", DataViewRowState.CurrentRows)
        dView業務管理X = New DataView(dTbl業務管理, 条件, "", DataViewRowState.CurrentRows)
        On Error GoTo 0
        '===============================================================================
        '    支払予定表表示
        '===============================================================================
        xlapp.Visible = True
        'xlbook.close()

        Me.Cursor = System.Windows.Forms.Cursors.Default

    End Sub

    '===============================================================================
    '
    '   支払い確認
    '
    '===============================================================================
    Private Sub Dgv業務管理_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv業務管理.CellClick
        row = e.RowIndex
        If row < 0 Then Exit Sub
        If e.ColumnIndex < 0 Then Exit Sub
            Me.col = e.ColumnIndex
        If Me.col = 9 Then
            ''    dView業務管理X(row)("支払日") = Format(DTP1.Value, "yyyy/M/d")
        End If
        If Me.col = 10 Then
            ''   dView業務管理X(row)("支払日") = Format(DTP1.Value, "yyyy/M/d")
        End If
        If Me.col = 11 Then
            '7   dView業務管理X(row)("支払日") = Format(DTP1.Value, "yyyy/M/d")
        End If


        ''        Dgv業務管理.Refresh()
    End Sub
    '===============================================================================
    '
    '   対象月の移動
    '
    '===============================================================================

    Private Sub DTP1_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DTP1.ValueChanged
        Call 表示()
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub L対象月_Click(sender As Object, e As EventArgs) Handles L対象月.Click

    End Sub
    '===============================================================================
    '
    '   確認日入力
    '
    '===============================================================================
    Private Sub 確認日入力(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv業務管理.CellDoubleClick
        row = e.RowIndex
        If row < 0 Then Exit Sub
        If e.ColumnIndex < 0 Then Exit Sub
        ''        Me.col = e.ColumnIndex
        ''       Dim colnm As String = dTbl業務管理.Columns(Me.col).ColumnName
        ''      If Me.col < 2 Then Exit Sub
        ''     If colnm = "支払日" Or colnm = "連絡" Or colnm = "請求" Then
        '' dView業務管理X(row)(Me.col) = Format(Today, "yyyy/M/d")
        ''  End If
    End Sub

    Private Sub Dgv業務管理_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv業務管理.CellContentClick

    End Sub

    Private Sub Dgv業務管理_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv業務管理.CellEndEdit
        Dim cn2 As New SqlClient.SqlConnection("Data Source=" & sql_server_nm & sql_property)
        Dim sqlTrans As SqlClient.SqlTransaction

        Dim Sql As String
        Dim DTP1 As String
        Dim r0 As Integer
        Dim c0 As Integer
        Dim ID As Integer


        Dim null_Value As Object

        null_Value = DBNull.Value

        r0 = e.RowIndex
        c0 = e.ColumnIndex

        ID = Dgv業務管理.Rows(r0).Cells(0).Value


        If Dgv業務管理.Rows(r0).Cells(c0).Value Is DBNull.Value Then
            DTP1 = ""
            If c0 = 21 Then
                Sql = "UPDATE 業務管理 SET 支払予定日=NULL WHERE ID=" & Trim(Str(ID))
            End If
            If c0 = 22 Then
                Sql = "UPDATE 業務管理 SET 支払日=NULL  WHERE ID=" & Trim(Str(ID))
            End If
            If c0 = 28 Then
                Sql = "UPDATE 業務管理 SET 連絡=NULL  WHERE ID=" & Trim(Str(ID))
            End If
            If c0 = 29 Then
                Sql = "UPDATE 業務管理 SET 請求=NULL  WHERE ID=" & Trim(Str(ID))
            End If
        Else
            DTP1 = Dgv業務管理.Rows(r0).Cells(c0).Value
            If c0 = 21 Then
                Sql = "UPDATE 業務管理 SET 支払予定日='" & DTP1 & "' WHERE ID=" & Trim(Str(ID))
            End If
            If c0 = 22 Then
                Sql = "UPDATE 業務管理 SET 支払日='" & DTP1 & "' WHERE ID=" & Trim(Str(ID))
            End If
            If c0 = 28 Then
                Sql = "UPDATE 業務管理 SET 連絡='" & DTP1 & "' WHERE ID=" & Trim(Str(ID))
            End If
            If c0 = 29 Then
                Sql = "UPDATE 業務管理 SET 請求='" & DTP1 & "' WHERE ID=" & Trim(Str(ID))
            End If

        End If


        System.Data.SqlClient.SqlConnection.ClearPool(cn2)
        cn2.Open()
        sqlTrans = cn2.BeginTransaction
        SQL_cmd.Transaction = sqlTrans


        SQL_cmd.Connection = cn2
        SQL_cmd.CommandText = Sql
        Try
            SQL_cmd.ExecuteNonQuery()
        Catch ex As Exception
            Cursor = System.Windows.Forms.Cursors.Default
            MessageBox.Show(ex.Message, "エラー")
            cn2.Close()
            Exit Sub
        End Try
        sqlTrans.Commit()
        cn2.Close()


        '        cn.Open()
        '       Try
        '      dAdp業務管理.Update(dTbl業務管理)
        '     Catch ex As Exception
        '    cn.Close()
        '   MsgBox(ErrorToString)
        '  End Try
        ' cn.Close()
    End Sub
End Class