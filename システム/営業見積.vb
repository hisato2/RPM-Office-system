Public Class 営業見積
    Private プロジェクト番号, 顧客名, 見積書番号 As String
    Private 見積金額 As Integer
    Private row, col, row営業管理, row営業管理2 As Integer   'rowT:dTbl用のrow変数。
    Private skip As Integer

    Private 見積番号(41) As String
    Private 見積明細(41) As String
    Private 明細金額(41) As Integer
    Private 金額(41) As Integer
    Private 見積選択 As String




    '===============================================================================
    '
    '    営業部見積書作成
    '
    '===============================================================================
    Private Sub 営業部プロジェクト_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor

        '===============================================================================
        '    営業管理設定
        '===============================================================================
        Dim 項目 As String = "ID,プロジェクト番号,見積書番号,プロジェクト名,顧客名,見積発行日,見積金額,契約額,担当者,開始予定日,終了予定日"
        dTbl営業管理 = New DataTable
        dAdp営業管理 = New SqlClient.SqlDataAdapter("SELECT " + 項目 + " From 営業管理", cn)
        cBuild営業管理 = New SqlClient.SqlCommandBuilder(dAdp営業管理)
        dTbl営業管理 = New DataTable
        cn.Open()
        dAdp営業管理.Fill(dTbl営業管理)
        cn.Close()
        '===============================================================================
        '    コンボボックス作成
        '===============================================================================
        Dim 年度条件 As String
        年度条件 = "(プロジェクト番号 > '" + 年度 + "-000' and プロジェクト番号 < '" + 年度 + "-999') and 見積書番号='------' and 契約額 is NULL"
        dView営業管理 = New DataView(dTbl営業管理, 年度条件, "プロジェクト番号 DESC", DataViewRowState.CurrentRows)
        CBプロジェクト番号.Items.Clear()
        プロジェクト番号 = ""
        For Me.row = 0 To dView営業管理.Count - 1
            If プロジェクト番号 <> dView営業管理(row)("プロジェクト番号") Then
                プロジェクト番号 = dView営業管理(row)("プロジェクト番号")
                CBプロジェクト番号.Items.Add(プロジェクト番号)
            End If
        Next


        '===============================================================================
        '    営業管理表示
        '===============================================================================
        dView営業管理 = New DataView(dTbl営業管理, "プロジェクト番号='999999'", "", DataViewRowState.CurrentRows)
        dView営業管理X = New DataView(dTbl営業管理, "プロジェクト番号='999999'", "", DataViewRowState.CurrentRows)
        Dgv営業管理.DataSource = dView営業管理

        row = 0
        Dgv営業管理.Columns("ID").Visible = False
        Dgv営業管理.Columns("見積書番号").Width = 100
        Dgv営業管理.Columns("見積発行日").Width = 100
        Dgv営業管理.Columns("見積発行日").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv営業管理.Columns("プロジェクト名").Width = 250
        Dgv営業管理.Columns("プロジェクト名").DefaultCellStyle.BackColor = Color.White
        Dgv営業管理.Columns("プロジェクト名").HeaderText = "見積題目"

        Dgv営業管理.Columns("見積書番号").ReadOnly = True
        Dgv営業管理.Columns("見積書番号").DefaultCellStyle.BackColor = Color.LightGray
        Dgv営業管理.Columns("プロジェクト番号").Visible = False
        Dgv営業管理.Columns("顧客名").Visible = False
        Dgv営業管理.Columns("契約額").Visible = False
        Dgv営業管理.Columns("見積金額").DefaultCellStyle.Format = "#,##0"
        Dgv営業管理.Columns("見積金額").ReadOnly = True
        Dgv営業管理.Columns("見積金額").DefaultCellStyle.BackColor = Color.LightGray

        Dgv営業管理.Columns("担当者").Visible = False
        Dgv営業管理.Columns("開始予定日").Visible = False
        Dgv営業管理.Columns("終了予定日").Visible = False
        Dgv営業管理.Columns("見積発行日").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("契約額").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("見積金額").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("開始予定日").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("終了予定日").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Refresh()
        '===============================================================================
        '    見積明細設定
        '===============================================================================
        dTbl見積明細 = New DataTable
        dAdp見積明細 = New SqlClient.SqlDataAdapter("SELECT * From 見積明細", cn)
        cBuild見積明細 = New SqlClient.SqlCommandBuilder(dAdp見積明細)
        cn.Open()
        dAdp見積明細.Fill(dTbl見積明細)
        cn.Close()
        dView見積明細 = New DataView(dTbl見積明細, "見積書番号='999999'", "", DataViewRowState.CurrentRows)
       
        新規見積書作成.Enabled = False

        Me.Cursor = System.Windows.Forms.Cursors.Default

    End Sub

    Public Shared Function CreateControlCollection(ByVal Container As Control) As Hashtable
        Dim Hash As New Hashtable

        Call AppendControlCollection(Container, Hash)

        Return Hash

    End Function

    Private Shared Sub AppendControlCollection(ByVal Container As Control, ByVal Hash As Hashtable)
        For Each oControl As Control In Container.Controls

            If oControl.Controls.Count > 0 Then
                Call AppendControlCollection(oControl, Hash)
            End If

            Hash(oControl.Name) = oControl

        Next

    End Sub
    '===============================================================================
    '
    '   終了
    '
    '===============================================================================
    Private Sub 終了_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 終了.Click
        

        cn.Open()
        Try
            dAdp営業管理.Update(dTbl営業管理)
        Catch ex As Exception
            cn.Close()
        End Try
        cn.Close()


        cn.Open()
        Try
            dAdp見積明細.Update(dTbl見積明細)
        Catch ex As Exception
            cn.Close()
        End Try


        cn.Close()

        Dim frm As New 初期画面
        frm.Show()
        Me.Close()
    End Sub
    '===============================================================================
    '
    '   新規見積書作成
    '
    '===============================================================================
    Private Sub 新規見積書作成_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 新規見積書作成.Click
        Dim 全体担当者 As String

        '===============================================================================
        '    見積書番号取得
        '===============================================================================
        If dView営業管理.Count > 0 Then
            '==============================
            '    2回目以降見積書番号
            '==============================
            見積書番号 = dView営業管理(0)("見積書番号")
            見積書番号 = 見積書番号 + "-" + Trim(Str(dView営業管理.Count))
        Else
            '==============================
            '    新規見積書番号
            '==============================
            見積書番号 = Format(Today, "yyyyMM")
            dView営業管理 = New DataView(dTbl営業管理, "", "見積書番号 DESC", DataViewRowState.CurrentRows)
            If dView営業管理.Count = 0 Then
                見積書番号 = 見積書番号 + "01"
            Else
                If dView営業管理(0)("見積書番号") < 見積書番号 + "01" Then
                    見積書番号 = 見積書番号 + "01"
                Else
                    見積書番号 = Trim(Str(Val(Mid(dView営業管理(0)("見積書番号"), 1, 9)) + 1))
                End If
            End If
        End If

        '===============================================================================
        '    見積書作成承諾
        '===============================================================================
        見積書番号 = InputBox("この番号で、見積書を登録してよろしいですか", , 見積書番号)
        If 見積書番号 = "" Then Exit Sub
        cn.Open()
        dAdp営業管理.Update(dTbl営業管理)
        cn.Close()
        '===============================================================================
        '    見積書番号のチェック
        '===============================================================================
        Dim 項目 As String = "ID,プロジェクト番号,見積書番号,プロジェクト名,顧客名,見積発行日,見積金額,契約額,担当者,開始予定日,終了予定日"
        dAdp営業管理 = New SqlClient.SqlDataAdapter("SELECT " + 項目 + " From 営業管理", cn)
        cBuild営業管理 = New SqlClient.SqlCommandBuilder(dAdp営業管理)
        dTbl営業管理 = New DataTable
        cn.Open()
        dAdp営業管理.Fill(dTbl営業管理)
        cn.Close()
        dView営業管理 = New DataView(dTbl営業管理, "見積書番号 ='" + 見積書番号 + "'", "", DataViewRowState.CurrentRows)
        If dView営業管理.Count > 0 Then
            ans = MsgBox("この番号は既に使われていて使用できません。", MsgBoxStyle.OkOnly)
            Exit Sub
        End If

        '===============================================================================
        '    設定
        '===============================================================================
        条件 = "プロジェクト番号='" + プロジェクト番号 + "' and 見積書番号 = '------'"
        dView営業管理 = New DataView(dTbl営業管理, 条件, "", DataViewRowState.CurrentRows)
        If dView営業管理.Count = 0 Then
            ans = MsgBox(プロジェクト番号 + " は形式が不備ですから、見積書を作成できません。", MsgBoxStyle.OkOnly)
            Exit Sub
        End If
        dTbl営業管理.Rows.Add()
        row = dTbl営業管理.Rows.Count - 1
        dTbl営業管理.Rows(row)("プロジェクト番号") = dView営業管理(0)("プロジェクト番号")
        dTbl営業管理.Rows(row)("プロジェクト名") = dView営業管理(0)("プロジェクト名")
        dTbl営業管理.Rows(row)("顧客名") = dView営業管理(0)("顧客名")
        dTbl営業管理.Rows(row)("担当者") = dView営業管理(0)("担当者")
        全体担当者 = dView営業管理(0)("担当者")
        dTbl営業管理.Rows(row)("開始予定日") = dView営業管理(0)("開始予定日")
        dTbl営業管理.Rows(row)("終了予定日") = dView営業管理(0)("終了予定日")
        dTbl営業管理.Rows(row)("見積書番号") = 見積書番号
        dTbl営業管理.Rows(row)("見積発行日") = Format(Today, "yyyy/M/d")

        row営業管理 = Dgv営業管理.RowCount

        '===============================================================================
        '    再表示
        '===============================================================================
        条件 = "プロジェクト番号='" + プロジェクト番号 + "' and 見積書番号 <> '------'"
        dView営業管理 = New DataView(dTbl営業管理, 条件, "", DataViewRowState.CurrentRows)
        dView営業管理X = New DataView(dTbl営業管理, 条件, "", DataViewRowState.CurrentRows)
        Dgv営業管理.DataSource = dView営業管理
        Dgv営業管理.Refresh()


        '===============================================================================
        '    業務管理表作成
        '===============================================================================
        dTbl業務管理 = New DataTable
        dAdp業務管理 = New SqlClient.SqlDataAdapter("SELECT * From 業務管理", cn)
        cBuild業務管理 = New SqlClient.SqlCommandBuilder(dAdp業務管理)
        cn.Open()
        dAdp業務管理.Fill(dTbl業務管理)

        条件 = "プロジェクト番号='" + プロジェクト番号 + "' and 業務内容 = '全体'"
        dView業務管理X = New DataView(dTbl業務管理, 条件, "", DataViewRowState.CurrentRows)
        If dView業務管理X.Count = 0 Then
            dTbl業務管理.Rows.Add()
            dView業務管理X = New DataView(dTbl業務管理, "", "", DataViewRowState.CurrentRows)
            row = dView業務管理X.Count - 1
            dView業務管理X(row)("プロジェクト番号") = プロジェクト番号
            dView業務管理X(row)("プロジェクト名") = dView営業管理(0)("プロジェクト名")
            dView業務管理X(row)("見積書番号") = 見積書番号
            dView業務管理X(row)("スタッフ名") = 全体担当者
            dView業務管理X(row)("業務内容") = "全体"
            dView業務管理X(row)("開始予定") = dView営業管理(0)("開始予定日")
            dView業務管理X(row)("終了予定") = dView営業管理(0)("終了予定日")
        End If


        Try
            dAdp業務管理.Update(dTbl業務管理)
        Catch ex As Exception
            cn.Close()
        End Try
        cn.Close()



        cn.Open()
        Try
            dAdp営業管理.Update(dTbl営業管理)
        Catch ex As Exception
            cn.Close()
        End Try
        cn.Close()



        '===============================================================================
        '    明細書作成
        '===============================================================================

        選択見積番号.Text = 見積書番号

        Call 明細作成()

        見積書印刷.Enabled = True

    End Sub

    '===============================================================================
    '
    '   見積明細作成
    '
    '===============================================================================
    Private Sub Dgv営業管理_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv営業管理.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If e.ColumnIndex < 0 Then Exit Sub

        dTbl見積明細 = New DataTable
        dAdp見積明細 = New SqlClient.SqlDataAdapter("SELECT * From 見積明細", cn)
        cBuild見積明細 = New SqlClient.SqlCommandBuilder(dAdp見積明細)
        cn.Open()
        dAdp見積明細.Fill(dTbl見積明細)
        cn.Close()

        

        row営業管理 = e.RowIndex
        row営業管理2 = e.RowIndex


        Me.col = e.ColumnIndex
        If row営業管理 < 0 Then Exit Sub
        '===============================================================================
        '    明細書作成
        '===============================================================================
        On Error Resume Next
        プロジェクト番号 = dView営業管理(row営業管理)("プロジェクト番号")
        見積書番号 = dView営業管理(row営業管理)("見積書番号")
        見積金額 = dView営業管理(row営業管理)("見積金額")
        見積選択 = 見積書番号


        On Error GoTo 0

        選択見積番号.Text = 見積書番号

        Call 明細作成()

        見積書印刷.Enabled = True


    End Sub
    '===============================================================================
    '
    '   明細作成
    '
    '===============================================================================
    Private Sub 明細作成()


        '===============================================================================
        '    見積明細設定
        '===============================================================================
        dView見積明細 = New DataView(dTbl見積明細, "見積書番号='" + 見積書番号 + "'", "", DataViewRowState.CurrentRows)



        If dView見積明細.Count = 0 Then
            dTbl見積明細.Rows.Add()
            dTbl見積明細.Rows(dTbl見積明細.Rows.Count - 1)("見積書番号") = 見積書番号
        End If

        dView見積明細 = New DataView(dTbl見積明細, "見積書番号='" + 見積書番号 + "'", "", DataViewRowState.CurrentRows)



        Dim MyControls As Hashtable = CreateControlCollection(Me)
        Dim row As Integer
        Dim f As String
        Dim r1 As String
        Dim 見積明細 As String
        Dim 金額 As Integer

        f = "0"
        For row = 0 To 39
            f = Microsoft.VisualBasic.Right(Str(101 + row), 2)
            MyControls("c1r" & f).text = ""
            MyControls("c2r" & f).text = ""
            MyControls("c3r" & f).text = ""
            MyControls("c4r" & f).text = ""
        Next
        MyControls("c4r41").text = ""

        f = "0"
        For row = 0 To dView見積明細.Count - 1
            f = Microsoft.VisualBasic.Right(Str(101 + row), 2)
            MyControls("c1r" & f).text = dView見積明細(row)("見積書番号")
            If Not IsDBNull(dView見積明細(row)("見積明細")) Then MyControls("c2r" & f).text = dView見積明細(row)("見積明細")
            If Not IsDBNull(dView見積明細(row)("明細金額")) Then MyControls("c3r" & f).text = dView見積明細(row)("明細金額")
            If Not IsDBNull(dView見積明細(row)("金額")) Then MyControls("c4r" & f).text = dView見積明細(row)("金額")
        Next

        r1 = "00"
        '===============================================================================
        '    見積金額の計算
        '===============================================================================

        For row = 0 To 39

            f = Microsoft.VisualBasic.Right(Str(101 + row), 2)
            見積明細 = MyControls("c2r" & f).text
            If Mid(見積明細, 1, 1) <> " " And Mid(見積明細, 1, 1) <> "　" And 見積明細 <> "" Then
                r1 = Microsoft.VisualBasic.Right(Str(101 + row), 2)
                見積金額 = 0
            Else

                If r1 <> "00" Then
                    見積金額 = 見積金額 + Val(MyControls("c3r" & f).text)
                    If 見積金額 > 0 Then MyControls("c4r" & r1).text = 見積金額

                End If
            End If
        Next


        金額 = 0
        For row = 0 To 39
            f = Microsoft.VisualBasic.Right(Str(101 + row), 2)
            金額 = 金額 + Val(MyControls("c4r" & f).text)
        Next
        c4r41.Text = 金額


    End Sub

    '===============================================================================
    '
    '   明細入力
    '
    '===============================================================================
    Private Sub 明細入力(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs)

        Dim 金額, 見積金額, 明細金額, row1 As Single
        Dim 見積明細 As String
        If skip = 1 Then Exit Sub
        If e.RowIndex < 0 Then Exit Sub


        保存 = False

        row = e.RowIndex
        col = e.ColumnIndex

        '' If 1 = 2 Then
        On Error Resume Next
        dView見積明細(row)("見積書番号") = 見積書番号
        '===============================================================================
        '    チェック
        '===============================================================================
        If IsDBNull(dView見積明細(row)("見積明細")) Then Exit Sub
        見積明細 = dView見積明細(0)("見積明細")
        If 見積明細 = "" Then
            ans = MsgBox("最初の見積明細が間違っております。", MsgBoxStyle.OkOnly)
            Exit Sub
        End If
        If Mid(見積明細, 1, 1) = " " Or Mid(見積明細, 1, 1) = "　" Then
            ans = MsgBox("最初の見積明細が間違っております。", MsgBoxStyle.OkOnly)
            Exit Sub
        End If
        If IsDBNull(dView見積明細(row)("見積明細")) Then
            dView見積明細(row)("明細金額") = DBNull.Value
            Exit Sub
        End If
        見積明細 = dView見積明細(row)("見積明細")

        If 見積明細 = "" Then
            dView見積明細(row)("明細金額") = DBNull.Value


            Exit Sub
        End If
        If Mid(見積明細, 1, 1) <> " " And Mid(見積明細, 1, 1) <> "　" Then
            dView見積明細(row)("明細金額") = DBNull.Value
            Exit Sub
        End If



    End Sub
    '===============================================================================
    '
    '   プロジェクトの選択
    '
    '===============================================================================
    Private Sub CBプロジェクト番号_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CBプロジェクト番号.SelectedIndexChanged

        プロジェクト番号 = CBプロジェクト番号.Text
        条件 = "プロジェクト番号='" + プロジェクト番号 + "' and 見積書番号 = '------'"
        dView営業管理 = New DataView(dTbl営業管理, 条件, "", DataViewRowState.CurrentRows)
        If dView営業管理.Count = 0 Then
            ans = MsgBox(プロジェクト番号 + " は形式が不備ですから、見積書を作成できません。", MsgBoxStyle.OkOnly)
            Exit Sub
        End If
        Lプロジェクト名.Text = dView営業管理(0)("プロジェクト名")

        顧客名 = dView営業管理(0)("顧客名")
        L顧客名.Text = 顧客名


        条件 = "プロジェクト番号='" + プロジェクト番号 + "' and 見積書番号 <> '------'"
        dView営業管理 = New DataView(dTbl営業管理, 条件, "", DataViewRowState.CurrentRows)
        dView営業管理X = New DataView(dTbl営業管理, 条件, "", DataViewRowState.CurrentRows)
        Dgv営業管理.DataSource = dView営業管理
        Dgv営業管理.Refresh()
        dView見積明細 = New DataView(dTbl見積明細, "見積書番号='9999999'", "", DataViewRowState.CurrentRows)

        新規見積書作成.Enabled = True
        If dView営業管理.Count > 0 Then Dgv営業管理(1, 0).Selected = True

        見積書番号 = ""



        Dim MyControls As Hashtable = CreateControlCollection(Me)
        Dim row As Integer
        Dim f As String




        f = "0"
        For row = 0 To 39
            f = Microsoft.VisualBasic.Right(Str(101 + row), 2)
            MyControls("c1r" & f).text = ""
            MyControls("c2r" & f).text = ""
            MyControls("c3r" & f).text = ""
            MyControls("c4r" & f).text = ""
        Next
        MyControls("c4r27").text = ""

    End Sub

    '===============================================================================
    '
    '   見積書の印刷
    '
    '===============================================================================
    Private Sub 見積書印刷_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 見積書印刷.Click








        Dim 日付, プロジェクト名
        Dim line_max As Integer


        If IsDBNull(dView営業管理X(row営業管理)("見積発行日")) Then
            dView営業管理X(row営業管理)("見積発行日") = Today
        End If
        日付 = dView営業管理X(row営業管理)("見積発行日")
        プロジェクト名 = dView営業管理X(row営業管理)("プロジェクト名")


        cn.Open()
        Try
            dAdp営業管理.Update(dTbl営業管理)
        Catch ex As Exception
            cn.Close()
        End Try
        cn.Close()

        cn.Open()
        Try
            dAdp見積明細.Update(dTbl見積明細)
        Catch ex As Exception
            cn.Close()
        End Try



        cn.Close()

        保存 = True



        Call ExcelDel()



        '===============================================================================
        '    見積もりファイルコピーして作成
        '===============================================================================





        For Me.row = 0 To dView見積明細.Count - 1
            If Not IsDBNull(dView見積明細(row)("金額")) Then
                line_max = row
            End If
        Next

        Dim TempFile As String = "Tmp見積書.xls"

        If line_max > 26 Then
            TempFile = "Tmp見積書_40行.xls"
        End If


        Dim WorkFile As String = ccS + "\" + TempFile

        Call ExcelDel()


        If System.IO.File.Exists(WorkFile) Then
            Kill(WorkFile)

        End If

        ''        If System.IO.File.Exists(WorkFile) Then System.IO.File.Delete(WorkFile)
        System.IO.File.Copy(BaseDir + "Template\" + TempFile, WorkFile)









        xlapp = CreateObject("Excel.Application")
        xlapp.DisplayAlerts = False
        xlbook = xlapp.Workbooks.Open(WorkFile)
        xlsheet = xlbook.Sheets(1)




        '===============================================================================
        '    見積書作成
        '===============================================================================
        xlsheet.Cells(2, 6) = プロジェクト番号

        xlsheet.Cells(5, 6) = Format(日付, "M月d日")



        xlsheet.Cells(6, 6) = "見積書No." + 見積書番号
        xlsheet.Cells(7, 2) = 顧客名 + "  殿"
        xlsheet.Cells(17, 3) = プロジェクト名 ''Lプロジェクト名.Text
        If Not IsDBNull(dView営業管理(row営業管理)("見積金額")) Then 見積金額 = dView営業管理(row営業管理)("見積金額")
        xlsheet.Cells(20, 3) = Format(見積金額, "#,##0")
        Dim 金額 As Integer
        dView見積明細 = New DataView(dTbl見積明細, "見積書番号='" + 見積書番号 + "'", "", DataViewRowState.CurrentRows)
        For Me.row = 0 To dView見積明細.Count - 1


            If Not IsDBNull(dView見積明細(row)("見積明細")) Then
                xlsheet.Cells(23 + row, 2) = dView見積明細(row)("見積明細")
            End If


            If Not IsDBNull(dView見積明細(row)("明細金額")) Then
                金額 = dView見積明細(row)("明細金額")
                xlsheet.Cells(23 + row, 5) = Format(金額, "#,##0")
            End If

            If Not IsDBNull(dView見積明細(row)("金額")) Then
                金額 = dView見積明細(row)("金額")
                xlsheet.Cells(23 + row, 6) = Format(金額, "#,##0")
            End If


        Next




        If TempFile = "Tmp見積書.xls" Then
            If Val(xlsheet.Cells(49, 6).VALUE) = 0 Then
                xlsheet.Cells(49, 6) = Format(見積金額, "#,##0")
            End If
        End If



        xlapp.visible = True




    End Sub
    '===============================================================================
    '
    '   削除一の指定
    '
    '===============================================================================
    Private Sub 削除_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 削除.Click
        If Dgv営業管理.ForeColor <> Color.Red Then
            Dgv営業管理.ForeColor = Color.Red
            L_削除.Visible = True
        Else
            Dgv営業管理.ForeColor = Color.Black
            L_削除.Visible = False
        End If
    End Sub
    '===============================================================================
    '
    '   削除
    '
    '===============================================================================
    Private Sub Dgv1_CellDoubleClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv営業管理.CellDoubleClick


        If CheckBox1.Checked = False Then
            Exit Sub
        End If

        ''
        If e.RowIndex < 0 Then Exit Sub
        Dim row As Integer = e.RowIndex
        Dim 見積書番号 As String = dView営業管理(row)("見積書番号")

        Dim SQL
        Dim cmd As SqlClient.SqlCommand
        Dim reader As SqlClient.SqlDataReader

        cn.Open()

        SQL = "SELECT 見積書番号 From 業務管理 WHERE 見積書番号='" + 見積書番号 + "'"

        cmd = New SqlClient.SqlCommand(SQL, cn)
        reader = cmd.ExecuteReader()
        If reader.Read Then
            ans = MsgBox("業務管理テーブルに登録されています。", 0, "確認")

        End If

        reader.Close()
        cmd.Dispose()
        cn.Close()



        ans = MsgBox(見積書番号 + "を削除してもよいですね", MsgBoxStyle.OkCancel, "")
        If ans = 1 Then
            '===============================================================================
            '    営業管理から削除
            '===============================================================================
            dView営業管理.Delete(row)
            '===============================================================================
            '    見積明細から削除
            '===============================================================================
            dView見積明細 = New DataView(dTbl見積明細, "見積書番号='" + 見積書番号 + "'", "", DataViewRowState.CurrentRows)
            While dView見積明細.Count > 0
                dView見積明細.Delete(0)
            End While
            '=============================================================================
            '    業務管理から削除
            '===============================================================================
            dTbl業務管理 = New DataTable
            dAdp業務管理 = New SqlClient.SqlDataAdapter("SELECT * From 業務管理", cn)
            cn.Open()
            dAdp業務管理.Fill(dTbl業務管理)
            cn.Close()
            cBuild業務管理 = New SqlClient.SqlCommandBuilder(dAdp業務管理)
            dView業務管理 = New DataView(dTbl業務管理, "見積書番号='" + 見積書番号 + "'", "", DataViewRowState.CurrentRows)
            While dView業務管理.Count > 0
                dView業務管理.Delete(0)

            End While

            cn.Open()
            dAdp営業管理.Update(dTbl営業管理)
            dAdp見積明細.Update(dTbl見積明細)
            dAdp業務管理.Update(dTbl業務管理)
            cn.Close()

        End If

        Dgv営業管理.ForeColor = Color.Black
        L_削除.Visible = False
    End Sub





    Private Sub 計算_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click


        Dim 金額, 見積金額, row1 As Single
        Dim 見積明細 As String
        Dim row As Integer

        Dim MyControls As Hashtable = CreateControlCollection(Me)

        Dim f As String
        Dim r1 As String


        f = "0"
        r1 = "0"


        For row = 0 To 39 '35
            f = Microsoft.VisualBasic.Right(Str(101 + row), 2)

            見積明細 = MyControls("c2r" & f).text


            If Mid(見積明細, 1, 1) <> " " And Mid(見積明細, 1, 1) <> "　" And 見積明細 <> "" Then

                r1 = Microsoft.VisualBasic.Right(Str(101 + row), 2)
                見積金額 = 0
            Else
                見積金額 = 見積金額 + Val(MyControls("c3r" & f).text)
                If 見積金額 > 0 Then MyControls("c4r" & r1).text = 見積金額
            End If

        Next

        '===============================================================================
        '    見積金額の計算
        '===============================================================================
        金額 = 0


        For row = 0 To 39 '35
            f = Microsoft.VisualBasic.Right(Str(101 + row), 2)

            If InStr(MyControls("c2r" & f).text, "業務管理費") > 0 Then
                MyControls("c4r" & f).text = ""
            End If
        Next


        For row = 0 To 39 '35

            f = Microsoft.VisualBasic.Right(Str(101 + row), 2)

            If InStr(MyControls("c2r" & f).text, "業務管理費") > 0 Then
                If InStr(MyControls("c2r" & f).text, "5%") > 0 Then
                    MyControls("c4r" & f).text = Int(金額 * 0.05)
                End If
                If InStr(MyControls("c2r" & f).text, "10%") > 0 Then
                    MyControls("c4r" & f).text = Int(金額 * 0.1)
                End If
            End If


            金額 = 金額 + Val(MyControls("c4r" & f).text)



        Next

        c4r41.Text = 金額


        For row = 39 To 0 Step -1
            f = Microsoft.VisualBasic.Right(Str(101 + row), 2)
            If MyControls("c2r" & f).text <> "" Or MyControls("c3r" & f).text <> "" Or MyControls("c4r" & f).text <> "" Then
                row1 = row
                Exit For
            Else
                MyControls("c1r" & f).text = ""
            End If
        Next

        For row = 0 To row1
            f = Microsoft.VisualBasic.Right(Str(101 + row), 2)
            MyControls("c1r" & f).text = 見積書番号
        Next

    End Sub


    Private Sub Dgv営業管理_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv営業管理.CellEndEdit
        保存 = False



    End Sub


    Private Sub Dgv営業管理_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv営業管理.CellLeave






        If 保存 = 999 Then 'False Then
            Dim 金額

            '===============================================================================
            '    見積金額の計算
            '===============================================================================
            金額 = 0
            For Me.row = 0 To dView見積明細.Count - 1
                If Not IsDBNull(dView見積明細(row)("金額")) Then 金額 = 金額 + Val(dView見積明細(row)("金額"))
            Next

            dView営業管理X(row営業管理)("見積金額") = 金額

            cn.Open()
            Try
                dAdp見積明細.Update(dTbl見積明細)
            Catch ex As Exception
                cn.Close()
            End Try
            cn.Close()

            cn.Open()
            Try
                dAdp営業管理.Update(dTbl営業管理)
            Catch ex As Exception
                cn.Close()
            End Try
            cn.Close()
            保存 = True
        End If
    End Sub



    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click


        Dim MyControls As Hashtable = CreateControlCollection(Me)

        If c4r41.Text = "" Then
            MsgBox("見積金額が0です。")
            Exit Sub
        End If

        Call 見積項目の個別登録()




        ''        dAdp営業管理 = New SqlClient.SqlDataAdapter("UPDATE 営業管理 SET 見積金額=" & MyControls("c4r27").text & " WHERE 見積書番号='" & 見積書番号 & "'", cn)
        dAdp営業管理 = New SqlClient.SqlDataAdapter("UPDATE 営業管理 SET 見積金額=" & MyControls("c4r41").text & " WHERE 見積書番号='" & 見積書番号 & "'", cn)
        dTbl営業管理 = New DataTable
        cn.Open()
        dAdp営業管理.Fill(dTbl営業管理)
        cn.Close()




        Dim 項目 As String = "ID,プロジェクト番号,見積書番号,プロジェクト名,顧客名,見積発行日,見積金額,契約額,担当者,開始予定日,終了予定日"

        dTbl営業管理 = New DataTable
        dAdp営業管理 = New SqlClient.SqlDataAdapter("SELECT " + 項目 + " From 営業管理", cn)
        cBuild営業管理 = New SqlClient.SqlCommandBuilder(dAdp営業管理)
        dTbl営業管理 = New DataTable
        cn.Open()
        dAdp営業管理.Fill(dTbl営業管理)
        cn.Close()


        条件 = "プロジェクト番号='" + プロジェクト番号 + "' and 見積書番号 <> '------'"
        dView営業管理 = New DataView(dTbl営業管理, 条件, "", DataViewRowState.CurrentRows)
        dView営業管理X = New DataView(dTbl営業管理, 条件, "", DataViewRowState.CurrentRows)
        Dgv営業管理.DataSource = dView営業管理
        Dgv営業管理.Refresh()




        dTbl見積明細 = New DataTable
        dAdp見積明細 = New SqlClient.SqlDataAdapter("SELECT * From 見積明細", cn)
        cBuild見積明細 = New SqlClient.SqlCommandBuilder(dAdp見積明細)
        cn.Open()
        dAdp見積明細.Fill(dTbl見積明細)
        cn.Close()



        見積書番号 = 選択見積番号.Text

        Call 明細作成()

        見積書印刷.Enabled = True


    End Sub



    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click


        Dim MyControls As Hashtable = CreateControlCollection(Me)
        Dim row As Integer
        Dim f As String

        For row = 1 To 40
            見積番号(row) = ""
            見積明細(row) = ""
            明細金額(row) = 0
            金額(row) = 0
        Next


        For row = 1 To 40
            f = Microsoft.VisualBasic.Right(Str(100 + row), 2)
            '  見積番号(row) = MyControls("c1r" & f).text
            見積明細(row) = MyControls("c2r" & f).text
            If MyControls("c3r" & f).text <> "" Then 明細金額(row) = Val(MyControls("c3r" & f).text)
            If MyControls("c4r" & f).text <> "" Then 金額(row) = Val(MyControls("c4r" & f).text)
        Next



    End Sub


    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click

        Dim MyControls As Hashtable = CreateControlCollection(Me)
        Dim row As Integer
        Dim f As String

        For row = 1 To 40
            f = Microsoft.VisualBasic.Right(Str(100 + row), 2)

            MyControls("c2r" & f).text = 見積明細(row)
            If 明細金額(row) > 0 Then MyControls("c3r" & f).text = 明細金額(row)
            If 金額(row) > 0 Then MyControls("c4r" & f).text = 金額(row)

        Next


    End Sub




    '===============================================================================
    '    見積項目の個別登録　オーソドックスなupdate
    '===============================================================================

    Private Sub 見積項目の個別登録()


        Dim プロジェクト名称
        Dim 見積発行日
        Dim sqlTrans As SqlClient.SqlTransaction
        Dim sql As String


        Dim dSet As New DataSet
        Dim sql1 As String
        Dim sql2 As String

        Dim MyControls As Hashtable = CreateControlCollection(Me)

        Dim f As String
        Dim r1 As String


        Dim cn1 As New SqlClient.SqlConnection("Data Source=" & sql_server_nm & sql_property)
        Dim cn2 As New SqlClient.SqlConnection("Data Source=" & sql_server_nm & sql_property)


        プロジェクト名称 = ""
        見積発行日 = ""

        For Me.row = 0 To dView営業管理.Count - 1
            If 見積書番号 = dView営業管理(row)("見積書番号") And プロジェクト番号 = dView営業管理(row)("プロジェクト番号") Then
                プロジェクト名称 = dView営業管理(row)("プロジェクト名")
                見積発行日 = dView営業管理(row)("見積発行日")
                Exit For
            End If
        Next

        '=================================================================
        '見積詳細登録
        '=================================================================
  
        System.Data.SqlClient.SqlConnection.ClearPool(cn2)
        cn2.Open()
        sqlTrans = cn2.BeginTransaction
        SQL_cmd.Transaction = sqlTrans

        sql = "UPDATE 営業管理 SET " & _
           "プロジェクト名='" & プロジェクト名称 & "',見積発行日='" & 見積発行日 & "'" & _
           "WHERE プロジェクト番号='" & CBプロジェクト番号.Text & "' and 見積書番号='" & 見積書番号 & "'"


        SQL_cmd.Connection = cn2
        SQL_cmd.CommandText = sql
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





        '=================================================================
        '見積詳細登録
        '=================================================================


        System.Data.SqlClient.SqlConnection.ClearPool(cn2)
        cn2.Open()
        sqlTrans = cn2.BeginTransaction
        SQL_cmd.Transaction = sqlTrans


        sql = "DELETE FROM 見積明細 WHERE 見積書番号='" & 見積書番号 & "'"

        SQL_cmd.Connection = cn2
        SQL_cmd.CommandText = sql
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

      

      

        f = "0"
        r1 = "0"

        System.Data.SqlClient.SqlConnection.ClearPool(cn1)

        For Me.row = 1 To 40
            cn1.Open()
            sqlTrans = cn1.BeginTransaction
            SQL_cmd.Transaction = sqlTrans


            f = Microsoft.VisualBasic.Right(Str(100 + row), 2)
            If MyControls("c1r" & f).text <> "" Then

                sql1 = "INSERT INTO 見積明細(見積書番号,見積明細"
                sql2 = " VALUES('" & MyControls("c1r" & f).text & "','" & MyControls("c2r" & f).text & "'"
                If MyControls("c3r" & f).text <> "" Then
                    sql1 = sql1 & "," & "明細金額"
                    sql2 = sql2 & "," & MyControls("c3r" & f).text
                End If
                If MyControls("c4r" & f).text <> "" Then
                    sql1 = sql1 & "," & "金額"
                    sql2 = sql2 & "," & MyControls("c4r" & f).text
                End If

                sql1 = sql1 & ")"
                sql2 = sql2 & ")"

                SQL_cmd.Connection = cn1
                SQL_cmd.CommandText = sql1 & sql2
                Try
                    SQL_cmd.ExecuteNonQuery()
                Catch ex As Exception
                    Cursor = System.Windows.Forms.Cursors.Default
                    MessageBox.Show(ex.Message, "エラー")
                    sqlTrans.Rollback()
                    cn1.Close()
                    Exit Sub
                End Try
            End If
            sqlTrans.Commit()
            cn1.Close()
        Next
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click



        Dim sqlTrans As SqlClient.SqlTransaction
        Dim sql As String


    
        Dim 見積書番号 As String = dView営業管理(row営業管理2)("見積書番号")
        Dim プロジェクト名称 As String = dView営業管理(row営業管理2)("プロジェクト名")


        Dim cn1 As New SqlClient.SqlConnection("Data Source=" & sql_server_nm & sql_property)





        '=================================================================
        '見積詳細登録
        '=================================================================

        System.Data.SqlClient.SqlConnection.ClearPool(cn1)
        cn1.Open()
        sqlTrans = cn1.BeginTransaction
        SQL_cmd.Transaction = sqlTrans

        sql = "UPDATE 業務管理 SET " & _
           "プロジェクト名='" & プロジェクト名称 & "' WHERE 見積書番号='" & 見積書番号 & "'"


        SQL_cmd.Connection = cn1
        SQL_cmd.CommandText = Sql
        Try
            SQL_cmd.ExecuteNonQuery()
        Catch ex As Exception
            Cursor = System.Windows.Forms.Cursors.Default
            MessageBox.Show(ex.Message, "エラー")
            cn1.Close()
            Exit Sub
        End Try
        sqlTrans.Commit()
        cn1.Close()

        MsgBox("業務管理テーブルの見積番号=" & 見積書番号 & " の見積題名を「" & プロジェクト名称 & "」としました。")


    End Sub

    Private Sub Dgv営業管理_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv営業管理.CellContentClick
        row営業管理2 = e.RowIndex
        row営業管理 = e.RowIndex
    End Sub

    Private Sub c2r14_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles c2r14.TextChanged

    End Sub
End Class