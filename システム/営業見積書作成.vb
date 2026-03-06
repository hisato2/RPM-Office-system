Public Class 営業見積書作成
    Private プロジェクト番号, 顧客名, 見積書番号, 見積書題名 As String
    Private 見積金額 As Integer
    Private row, col, row営業管理 As Integer   'rowT:dTbl用のrow変数。
    Private skip As Integer
    '===============================================================================
    '
    '    営業部見積書作成
    '
    '===============================================================================
    Private Sub 営業部プロジェクト_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        '===============================================================================
        '    番号管理設定
        '===============================================================================
        dAdp番号管理 = New SqlClient.SqlDataAdapter("SELECT * From 番号管理", cn)
        dTbl番号管理 = New DataTable
        dAdp番号管理.Fill(dTbl番号管理)
        cBuild番号管理 = New SqlClient.SqlCommandBuilder(dAdp番号管理)
        '===============================================================================
        '    営業管理設定
        '===============================================================================
        dAdp営業管理 = New SqlClient.SqlDataAdapter("SELECT * From 営業管理", cn)
        cBuild営業管理 = New SqlClient.SqlCommandBuilder(dAdp営業管理)
        dTbl営業管理 = New DataTable
        dAdp営業管理.Fill(dTbl営業管理)
        '===============================================================================
        '    コンボボックス作成
        '===============================================================================
        dView営業管理 = New DataView(dTbl営業管理, "", "プロジェクト番号 DESC", DataViewRowState.CurrentRows)
        CBプロジェクト番号.Items.Clear()
        プロジェクト番号 = ""
        For Me.row = 0 To dTbl営業管理.Rows.Count - 1
            If プロジェクト番号 <> dView営業管理(Me.row)("プロジェクト番号") Then
                プロジェクト番号 = dView営業管理(Me.row)("プロジェクト番号")
                CBプロジェクト番号.Items.Add(プロジェクト番号)
            End If
        Next
        '===============================================================================
        '    営業管理表示
        '===============================================================================
        dView営業管理 = New DataView(dTbl営業管理, "プロジェクト番号='999999'", "", DataViewRowState.CurrentRows)
        dView営業管理X = New DataView(dTbl営業管理, "プロジェクト番号='999999'", "", DataViewRowState.CurrentRows)
        Dgv営業管理.DataSource = dView営業管理
        Me.row = 0
        Dgv営業管理.Columns(0).Visible = False
        Dgv営業管理.Columns("プロジェクト番号").Visible = False
        Dgv営業管理.Columns("プロジェクト名").Visible = False
        Dgv営業管理.Columns("顧客名").Visible = False
        Dgv営業管理.Columns("見積書題名").Width = 400
        Dgv営業管理.Columns("削除").Width = 40
        For Me.col = 0 To dTbl営業管理.Columns.Count - 1
            Dgv営業管理.Columns(Me.col).DefaultCellStyle.BackColor = Color.LightGray
            Dgv営業管理.Columns(Me.col).ReadOnly = True
        Next
        Dgv営業管理.Columns("見積書番号").DefaultCellStyle.BackColor = Color.Yellow
        Dgv営業管理.Columns("削除").DefaultCellStyle.BackColor = Color.Yellow
        Dgv営業管理.DataSource = dView営業管理
        Dgv営業管理.Refresh()

        '===============================================================================
        '    見積明細設定
        '===============================================================================
        dAdp見積明細 = New SqlClient.SqlDataAdapter("SELECT * From 見積明細", cn)
        cBuild見積明細 = New SqlClient.SqlCommandBuilder(dAdp見積明細)
        dTbl見積明細 = New DataTable
        dAdp見積明細.Fill(dTbl見積明細)
        dView見積明細 = New DataView(dTbl見積明細, "見積書番号='999999'", "", DataViewRowState.CurrentRows)
        Dgv見積明細.DataSource = dView見積明細
        Dgv見積明細.Columns(0).Visible = False
        Dgv見積明細.Columns("見積書番号").Width = 100
        Dgv見積明細.Columns("見積明細").Width = 400
        Dgv見積明細.Columns("見積書番号").DefaultCellStyle.BackColor = Color.LightGray
        Dgv見積明細.Enabled = False
        RT備考.Enabled = False
        新規見積書作成.Enabled = False
        Panel1.Enabled = False
    End Sub
    '===============================================================================
    '
    '   終了
    '
    '===============================================================================
    Private Sub 終了_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 終了.Click
        dAdp番号管理.Update(dTbl番号管理)
        dAdp営業管理.Update(dTbl営業管理)
        dAdp見積明細.Update(dTbl見積明細)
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
        '===============================================================================
        '    見積書題名入力
        '===============================================================================
        見積書題名 = InputBox("見積書題名を入力してください", "新規見積書作成")
        If 見積書題名 = "" Then Exit Sub
        dView営業管理 = New DataView(dTbl営業管理, "プロジェクト番号='" + CBプロジェクト番号.Text + "'", "", DataViewRowState.CurrentRows)
        dView営業管理X = New DataView(dTbl営業管理, "プロジェクト番号='" + CBプロジェクト番号.Text + "'", "", DataViewRowState.CurrentRows)
        '===============================================================================
        '    見積書が１つ目の時
        '===============================================================================
        If IsDBNull(dView営業管理(0)("見積書題名")) Then
            dView営業管理(0)("見積書題名") = 見積書題名
            '===============================================================================
            '    見積書番号の作成と新規登録（見積書が1以上の時）
            '===============================================================================
        Else
            見積書番号 = dView営業管理(0)("見積書番号")
            見積書番号 = 見積書番号 + "-" + Trim(Str(dView営業管理.Count))
            dTbl営業管理.Rows.Add()
            Me.row = dTbl営業管理.Rows.Count - 1
            dTbl営業管理.Rows(Me.row)("プロジェクト番号") = dView営業管理(0)("プロジェクト番号")
            dTbl営業管理.Rows(Me.row)("プロジェクト名") = dView営業管理(0)("プロジェクト名")
            dTbl営業管理.Rows(Me.row)("顧客名") = dView営業管理(0)("顧客名")
            dTbl営業管理.Rows(Me.row)("担当者") = dView営業管理(0)("担当者")
            dTbl営業管理.Rows(Me.row)("登録日") = dView営業管理(0)("登録日")
            dTbl営業管理.Rows(Me.row)("見積書番号") = 見積書番号
            dTbl営業管理.Rows(Me.row)("見積書題名") = 見積書題名
            dTbl営業管理.Rows(Me.row)("削除") = "*"
        End If
        '===============================================================================
        '    再表示
        '===============================================================================
        Dgv営業管理.DataSource = dView営業管理
        Dgv営業管理.Refresh()
    End Sub

    '===============================================================================
    '
    '   見積明細作成＆削除
    '
    '===============================================================================
    Private Sub Dgv営業管理_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv営業管理.CellClick
        Me.row営業管理 = e.RowIndex
        Me.col = e.ColumnIndex
        If row営業管理 < 0 Or Me.col < 0 Then Exit Sub
        '===============================================================================
        '    明細書作成
        '===============================================================================
        If Me.col = 4 And Not IsDBNull(dView営業管理X(Me.row営業管理)("見積書題名")) Then
            '===============================================================================
            '    明細入力を可にする
            '===============================================================================
            Panel1.Enabled = True
            On Error Resume Next
            見積書番号 = dView営業管理(Me.row営業管理)("見積書番号")
            見積書題名 = dView営業管理(Me.row営業管理)("見積書題名")
            見積金額 = dView営業管理(Me.row営業管理)("見積金額")
            On Error GoTo 0
            Call 明細作成()
            Dgv見積明細.Enabled = True
            RT備考.Enabled = True
            見積書印刷.Enabled = True
        End If
        '===============================================================================
        '    削除
        '===============================================================================
        If Me.col = 7 Then
            If dView営業管理X(Me.row営業管理)("削除") = "削除" Then
                dView営業管理X(Me.row営業管理)("削除") = "*"
            Else
                dView営業管理X(Me.row営業管理)("削除") = "削除"
            End If
        End If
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
        dView見積明細X = New DataView(dTbl見積明細, "見積書番号='" + 見積書番号 + "'", "", DataViewRowState.CurrentRows)
        skip = 1
        Dgv見積明細.DataSource = dView見積明細
        skip = 0
        Dgv見積明細.Refresh()
    End Sub
    '===============================================================================
    '
    '   明細入力
    '
    '===============================================================================
    Private Sub Dgv見積明細_CellEnter(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv見積明細.CellEnter

        If skip = 1 Then Exit Sub
        Me.row = e.RowIndex
        If Me.row = 0 Then Exit Sub
        On Error Resume Next
        dView見積明細(Me.row)("見積書番号") = 見積書番号
        On Error GoTo 0


    End Sub
    '===============================================================================
    '
    '   備考入力
    '
    '===============================================================================
    Private Sub RT備考_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RT備考.TextChanged
        dView営業管理X(Me.row営業管理)("備考") = RT備考.Text
    End Sub
    '===============================================================================
    '
    '   明細金額計算
    '
    '===============================================================================
    Private Sub Dgv見積明細_CellEndEdit(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv見積明細.CellEndEdit
        Dim 金額 As Integer
        For Me.row = 0 To dView見積明細.Count - 1
            If Not IsDBNull(dView見積明細(Me.row)("金額")) Then
                金額 = 金額 + dView見積明細(Me.row)("金額")
            End If
        Next
        dView営業管理X(row営業管理)("見積金額") = 金額
        Dgv営業管理.Refresh()

    End Sub
    '===============================================================================
    '
    '   プロジェクトの選択
    '
    '===============================================================================
    Private Sub CBプロジェクト番号_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CBプロジェクト番号.SelectedIndexChanged
        プロジェクト番号 = CBプロジェクト番号.Text
        dView営業管理 = New DataView(dTbl営業管理, "プロジェクト番号='" + プロジェクト番号 + "'", "", DataViewRowState.CurrentRows)
        dView営業管理X = New DataView(dTbl営業管理, "プロジェクト番号='" + プロジェクト番号 + "'", "", DataViewRowState.CurrentRows)
        Lプロジェクト名.Text = dView営業管理(0)("プロジェクト名")
        顧客名 = dView営業管理(0)("顧客名")
        L顧客名.Text = 顧客名
        条件 = "プロジェクト番号='" + プロジェクト番号 + "' and 見積書番号 <>''"
        dView営業管理 = New DataView(dTbl営業管理, 条件, "", DataViewRowState.CurrentRows)
        dView営業管理X = New DataView(dTbl営業管理, 条件, "", DataViewRowState.CurrentRows)
        Dgv営業管理.DataSource = dView営業管理
        Dgv営業管理.Refresh()
        dView見積明細 = New DataView(dTbl見積明細, "見積書番号='999999'", "", DataViewRowState.CurrentRows)
        Dgv見積明細.DataSource = dView見積明細
        Dgv見積明細.Refresh()
        新規見積書作成.Enabled = True
        Dgv営業管理(1, 0).Selected = True
        '===============================================================================
        '    明細入力を不可にする
        '===============================================================================
        Panel1.Enabled = False
    End Sub

    '===============================================================================
    '
    '   見積書の印刷
    '
    '===============================================================================
    Private Sub 見積書印刷_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 見積書印刷.Click, 見積書印刷消費税込.Click
        Dim 見積書ファイル As String
        Call ExcelDel()
        '===============================================================================
        '    見積もりファイルコピーして作成
        '===============================================================================
        見積書ファイル = BaseDir + "Data\" + プロジェクト番号 + "\" + "見積書" + 見積書番号 + ".xls"
        If System.IO.File.Exists(見積書ファイル) Then System.IO.File.Delete(見積書ファイル)
        If sender.text = "消費税なし" Then System.IO.File.Copy(BaseDir + "Template\Tmp見積書.xls", 見積書ファイル)
        If sender.text = "消費税込" Then System.IO.File.Copy(BaseDir + "Template\Tmp見積書(消費税込）.xls", 見積書ファイル)
        xlapp = CreateObject("Excel.Application")
        xlapp.DisplayAlerts = False
        xlbook = xlapp.Workbooks.Open(見積書ファイル)
        xlsheet = xlbook.Sheets(1)
        '===============================================================================
        '    見積しょさくせい
        '===============================================================================
        xlsheet.Cells(2, 6) = 見積書番号
        xlsheet.Cells(5, 6) = Format(Today, "yyyy年MM月dd日")
        xlsheet.Cells(6, 6) = "見積書番号：" + 見積書番号
        xlsheet.Cells(7, 2) = 顧客名 + "  殿"
        xlsheet.Cells(17, 3) = 見積書題名
        Dim 金額 As Integer
        dView見積明細 = New DataView(dTbl見積明細, "見積書番号='" + 見積書番号 + "'", "", DataViewRowState.CurrentRows)
        For Me.row = 0 To dView見積明細.Count - 1
            If Not IsDBNull(dView見積明細(Me.row)(2)) Then
                xlsheet.Cells(23 + Me.row, 2) = dView見積明細(Me.row)(2)
            End If
            If Not IsDBNull(dView見積明細(Me.row)(3)) Then
                金額 = dView見積明細(Me.row)(3)
                xlsheet.Cells(23 + Me.row, 5) = Format(金額, "#,##0")
            End If
            If Not IsDBNull(dView見積明細(Me.row)(4)) Then
                金額 = dView見積明細(Me.row)(4)
                xlsheet.Cells(23 + Me.row, 6) = Format(金額, "#,##0")
            End If
        Next
        xlsheet.Cells(45, 2) = RT備考.Text
        '===============================================================================
        '    見積書表示
        '===============================================================================
        xlapp.Visible = True

    End Sub


    Private Sub Dgv営業管理_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv営業管理.CellContentClick

    End Sub
End Class