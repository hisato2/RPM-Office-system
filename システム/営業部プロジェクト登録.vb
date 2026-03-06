Public Class 営業部プロジェクト登録
    Private dAdp As SqlClient.SqlDataAdapter
    Private dTbl As DataTable
    Private dView As DataView
    Private dViewMST As DataView
    Private row, col, rowT As Integer   'rowT:dTbl用のrow変数。
    Private dSet As DataSet
    Private dr As DataRow
    Private cBuild
    Private target As String


    '===============================================================================
    '
    '    営業部プロジェクト初期設定
    '
    '===============================================================================
    Private Sub 営業部プロジェクト_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call DB_OPEN()

        dAdp = New SqlClient.SqlDataAdapter("SELECT * From プロジェクト管理 order by プロジェクトNO", cn)


        dSet = New DataSet("t_プロジェクト管理")
        dAdp.Fill(dSet, "t_プロジェクト管理")
        dTbl = dSet.Tables("t_プロジェクト管理")

        dView = New DataView(dTbl, "", "", DataViewRowState.CurrentRows)
        DataGridView1.DataSource = dView

        cn.Close()

        row = 0

        DataGridView1.Columns(1).Width = 100
        DataGridView1.Columns(2).Width = 110
        DataGridView1.Columns(3).Width = 80
        DataGridView1.Columns(4).Width = 300
        DataGridView1.Columns(5).Width = 300
        DataGridView1.Columns(6).Width = 300

        DataGridView1.Columns(0).Visible = False

        For Me.col = 1 To DataGridView1.ColumnCount - 1
            DataGridView1.Columns(col).ReadOnly = True
        Next
    End Sub
    '===============================================================================
    '
    '   終了
    '
    '===============================================================================
    Private Sub 終了_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 終了.Click
        cn.Close()

        Me.Close()
    End Sub

    '===============================================================================
    '
    '   希望納期
    '
    '===============================================================================
    Private Sub MonthCalendar1_DateChanged(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DateRangeEventArgs) Handles MonthCalendar1.DateChanged
        '        TB_希望納期.Text = e.Start
        Dim SelectedDate As String
        SelectedDate = MonthCalendar1.SelectionRange.Start

        Select Case target
            Case "開始予定日"
                開始予定日.Text = SelectedDate
            Case "終了予定日"
                終了予定日.Text = SelectedDate
            Case "納品予定日"
                納品予定日.Text = SelectedDate
            Case "開始実績"
                開始実績.Text = SelectedDate
            Case "終了実績"
                終了実績.Text = SelectedDate
            Case "納品日"
                納品日.Text = SelectedDate
            Case "見積日"
                見積日.Text = SelectedDate
            Case "契約日"
                契約日.Text = SelectedDate
            Case "請求予定日"
                請求予定日.Text = SelectedDate
            Case "請求日"
                請求日.Text = SelectedDate
            Case "入金予定日"
                入金予定日.Text = SelectedDate
            Case "入金日"
                入金日.Text = SelectedDate
            Case "支払日"
                支払日.Text = SelectedDate
            Case "入金見込月"
                入金見込月.Text = Mid(SelectedDate, 1, 7)
            Case "支払予定月"
                支払予定月.Text = Mid(SelectedDate, 1, 7)
           
        End Select
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click

        cBuild = New SqlClient.SqlCommandBuilder(dAdp)

        dTbl.Rows(row)("プロジェクトNO") = プロジェクトNO.Text
        dTbl.Rows(row)("見積書NO") = TextBox1.Text
        dTbl.Rows(row)("請求書NO") = TextBox3.Text
        dTbl.Rows(row)("納品書NO") = TextBox2.Text
        dTbl.Rows(row)("クライアントコード") = クライアントコード.Text
        dTbl.Rows(row)("クライアント名") = クライアント名.Text
        dTbl.Rows(row)("プロジェクト名") = プロジェクト名.Text
        dTbl.Rows(row)("業務内容") = 業務内容.Text
        dTbl.Rows(row)("受注結果") = 受注結果.Checked
        dTbl.Rows(row)("請求済") = 請求済.Checked
        If 開始予定日.Text <> "" Then dTbl.Rows(row)("開始予定") = 開始予定日.Text
        If 終了予定日.Text <> "" Then dTbl.Rows(row)("終了予定") = 終了予定日.Text
        If 納品予定日.Text <> "" Then dTbl.Rows(row)("納品予定日") = 納品予定日.Text
        If 開始実績.Text <> "" Then dTbl.Rows(row)("開始実績") = 開始実績.Text
        If 終了実績.Text <> "" Then dTbl.Rows(row)("終了実績") = 終了実績.Text
        If 納品日.Text <> "" Then dTbl.Rows(row)("納品日") = 納品日.Text
        dTbl.Rows(row)("備考") = 備考.Text
        If 見積日.Text <> "" Then dTbl.Rows(row)("見積日") = 見積日.Text
        If 見積金額.Text <> "" Then dTbl.Rows(row)("見積金額") = 見積金額.Text
        If 契約日.Text <> "" Then dTbl.Rows(row)("契約日") = 契約日.Text
        If 契約金額.Text <> "" Then dTbl.Rows(row)("契約金額") = 契約金額.Text
        If 請求予定日.Text <> "" Then dTbl.Rows(row)("請求予定日") = 請求予定日.Text
        If 請求予定金額.Text <> "" Then dTbl.Rows(row)("請求予定額") = 請求予定金額.Text
        If 請求日.Text <> "" Then dTbl.Rows(row)("請求日") = 請求日.Text
        If 請求金額.Text <> "" Then dTbl.Rows(row)("請求金額") = 請求金額.Text
        If 入金見込月.Text <> "" Then dTbl.Rows(row)("入金見込月") = 入金見込月.Text
        If 予定金額.Text <> "" Then dTbl.Rows(row)("予定金額") = 予定金額.Text
        If 入金予定日.Text <> "" Then dTbl.Rows(row)("入金予定日") = 入金予定日.Text
        If 入金額.Text <> "" Then dTbl.Rows(row)("入金額+手数料") = 入金額.Text
        If 入金日.Text <> "" Then dTbl.Rows(row)("入金日") = 入金日.Text
        If TextBox4.Text <> "" Then dTbl.Rows(row)("未入金") = TextBox4.Text
        If 支払予定月.Text <> "" Then dTbl.Rows(row)("支払予定月") = 支払予定月.Text
        If 支払予定額.Text <> "" Then dTbl.Rows(row)("支払予定額") = 支払予定額.Text
        If 支払日.Text <> "" Then dTbl.Rows(row)("支払日") = 支払日.Text
        If スタッフへの支払額.Text <> "" Then dTbl.Rows(row)("スタッフへの支払額") = スタッフへの支払額.Text
        dTbl.Rows(row)("担当者") = 担当者.Text
        更新日時.Text = Now
        dTbl.Rows(row)("更新日時") = 更新日時.Text


        dAdp.Update(dSet, "t_プロジェクト管理")
        dView = New DataView(dTbl, "", "", DataViewRowState.CurrentRows)
        DataGridView1.DataSource = dView
        cn.Close()

    End Sub

    Private Sub DataGridView1_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        row = e.RowIndex
        col = e.ColumnIndex
        If col < 0 Then col = 0
        If row < 0 Then row = 0


        If Not IsDBNull(dTbl.Rows(row)("プロジェクトNO")) Then
            プロジェクトNO.Text = dTbl.Rows(row)("プロジェクトNO")
        Else
            プロジェクトNO.Text = ""
        End If

        If Not IsDBNull(dTbl.Rows(row)("見積書NO")) Then
            TextBox1.Text = dTbl.Rows(row)("見積書NO")
        Else
            TextBox1.Text = ""
        End If

        If Not IsDBNull(dTbl.Rows(row)("請求書NO")) Then
            TextBox3.Text = dTbl.Rows(row)("請求書NO")
        Else
            TextBox3.Text = ""
        End If

        If Not IsDBNull(dTbl.Rows(row)("納品書NO")) Then
            TextBox2.Text = dTbl.Rows(row)("納品書NO")
        Else
            TextBox2.Text = ""
        End If


        If Not IsDBNull(dTbl.Rows(row)("クライアントコード")) Then
            クライアントコード.Text = dTbl.Rows(row)("クライアントコード")
        Else
            クライアントコード.Text = ""
        End If
        If Not IsDBNull(dTbl.Rows(row)("クライアント名")) Then
            クライアント名.Text = dTbl.Rows(row)("クライアント名")
        Else
            クライアント名.Text = ""
        End If
        If Not IsDBNull(dTbl.Rows(row)("プロジェクト名")) Then
            プロジェクト名.Text = dTbl.Rows(row)("プロジェクト名")
        Else
            プロジェクト名.Text = ""
        End If

        If Not IsDBNull(dTbl.Rows(row)("業務内容")) Then
            業務内容.Text = dTbl.Rows(row)("業務内容")
        Else
            業務内容.Text = ""
        End If


        If Not IsDBNull(dTbl.Rows(row)("受注結果")) Then
            受注結果.Checked = dTbl.Rows(row)("受注結果")
        Else
            受注結果.Checked = False
        End If

        If Not IsDBNull(dTbl.Rows(row)("請求済")) Then
            請求済.Checked = dTbl.Rows(row)("請求済")
        Else
            請求済.Checked = False
        End If

        If Not IsDBNull(dTbl.Rows(row)("開始予定")) Then
            開始予定日.Text = dTbl.Rows(row)("開始予定")
        Else
            開始予定日.Text = ""
        End If

        If Not IsDBNull(dTbl.Rows(row)("終了予定")) Then
            終了予定日.Text = dTbl.Rows(row)("終了予定")
        Else
            終了予定日.Text = ""
        End If

        If Not IsDBNull(dTbl.Rows(row)("納品予定日")) Then
            納品予定日.Text = dTbl.Rows(row)("納品予定日")
        Else
            納品予定日.Text = ""
        End If
        If Not IsDBNull(dTbl.Rows(row)("開始実績")) Then
            開始実績.Text = dTbl.Rows(row)("開始実績")
        Else
            開始実績.Text = ""
        End If
        If Not IsDBNull(dTbl.Rows(row)("終了実績")) Then
            終了実績.Text = dTbl.Rows(row)("終了実績")
        Else
            終了実績.Text = ""
        End If

        If Not IsDBNull(dTbl.Rows(row)("納品日")) Then
            納品日.Text = dTbl.Rows(row)("納品日")
        Else
            納品日.Text = ""
        End If

        If Not IsDBNull(dTbl.Rows(row)("備考")) Then
            備考.Text = dTbl.Rows(row)("備考")
        Else
            備考.Text = ""
        End If
        If Not IsDBNull(dTbl.Rows(row)("見積日")) Then
            見積日.Text = dTbl.Rows(row)("見積日")
        Else
            見積日.Text = ""
        End If
        If Not IsDBNull(dTbl.Rows(row)("見積金額")) Then
            見積金額.Text = dTbl.Rows(row)("見積金額")
        Else
            見積金額.Text = ""
        End If
        If Not IsDBNull(dTbl.Rows(row)("契約日")) Then
            契約日.Text = dTbl.Rows(row)("契約日")
        Else
            契約日.Text = ""
        End If
        If Not IsDBNull(dTbl.Rows(row)("契約金額")) Then
            契約金額.Text = dTbl.Rows(row)("契約金額")
        Else
            契約金額.Text = ""
        End If
        If Not IsDBNull(dTbl.Rows(row)("請求予定日")) Then
            請求予定日.Text = dTbl.Rows(row)("請求予定日")
        Else
            請求予定日.Text = ""
        End If
        If Not IsDBNull(dTbl.Rows(row)("請求予定額")) Then
            請求予定金額.Text = dTbl.Rows(row)("請求予定額")
        Else
            請求予定金額.Text = ""
        End If
        If Not IsDBNull(dTbl.Rows(row)("請求日")) Then
            請求日.Text = dTbl.Rows(row)("請求日")
        Else
            請求日.Text = ""
        End If
        If Not IsDBNull(dTbl.Rows(row)("請求金額")) Then
            請求金額.Text = dTbl.Rows(row)("請求金額")
        Else
            請求金額.Text = ""
        End If
        If Not IsDBNull(dTbl.Rows(row)("入金見込月")) Then
            入金見込月.Text = dTbl.Rows(row)("入金見込月")
        Else
            入金見込月.Text = ""
        End If
        If Not IsDBNull(dTbl.Rows(row)("予定金額")) Then
            予定金額.Text = dTbl.Rows(row)("予定金額")
        Else
            予定金額.Text = ""
        End If
        If Not IsDBNull(dTbl.Rows(row)("入金予定日")) Then
            入金予定日.Text = dTbl.Rows(row)("入金予定日")
        Else
            入金予定日.Text = ""
        End If
        If Not IsDBNull(dTbl.Rows(row)("入金額")) Then
            入金額.Text = dTbl.Rows(row)("入金額")
        Else
            入金額.Text = ""
        End If
        If Not IsDBNull(dTbl.Rows(row)("入金日")) Then
            入金日.Text = dTbl.Rows(row)("入金日")
        Else
            入金日.Text = ""
        End If
        If Not IsDBNull(dTbl.Rows(row)("未入金")) Then
            TextBox4.Text = dTbl.Rows(row)("未入金")
        Else
            TextBox4.Text = ""
        End If


        If Not IsDBNull(dTbl.Rows(row)("支払予定月")) Then
            支払予定月.Text = dTbl.Rows(row)("支払予定月")
        Else
            支払予定月.Text = ""
        End If

        If Not IsDBNull(dTbl.Rows(row)("支払予定額")) Then
            支払予定額.Text = dTbl.Rows(row)("支払予定額")
        Else
            支払予定額.Text = ""
        End If

        If Not IsDBNull(dTbl.Rows(row)("支払日")) Then
            支払日.Text = dTbl.Rows(row)("支払日")
        Else
            支払日.Text = ""
        End If

        If Not IsDBNull(dTbl.Rows(row)("スタッフへの支払額")) Then
            スタッフへの支払額.Text = dTbl.Rows(row)("スタッフへの支払額")
        Else
            スタッフへの支払額.Text = ""
        End If

        If Not IsDBNull(dTbl.Rows(row)("担当者")) Then
            担当者.Text = dTbl.Rows(row)("担当者")
        Else
            担当者.Text = ""
        End If

        If Not IsDBNull(dTbl.Rows(row)("更新日時")) Then
            更新日時.Text = dTbl.Rows(row)("更新日時")
        Else
            更新日時.Text = ""

        End If
    End Sub
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim dtrom As DataRow
        Dim Max As String
        Dim row As Integer
        cBuild = New SqlClient.SqlCommandBuilder(dAdp)
        dtrom = dTbl.NewRow()
        dTbl.Rows.Add(dtrom)
        row = dTbl.Rows.Count - 1

        Max = ""
        Call DB2_OPEN()
        Dim SQL
        SQL = "SELECT TOP 1 プロジェクトNO FROM プロジェクト管理 ORDER BY プロジェクトNO DESC"
        SQL_cmd.CommandText = SQL
        SQL_Reader = SQL_cmd.ExecuteReader
        If SQL_Reader.Read Then
            If Not SQL_Reader.IsDBNull(0) Then Max = SQL_Reader.GetString(0)
            SQL_Reader.Close()
            cn2.Close()
        Else
            SQL_Reader.Close()
            Max = "10-000"
            SQL_Reader.Close()
            cn2.Close()
        End If

        Dim Rcd = Mid(Max, 1, 3) + Mid((Str(Val(Mid(Max, 4)) + 1001)), 3)
        dTbl.Rows(row)("プロジェクトNO") = Rcd
        dTbl.Rows(row)("見積書NO") = TextBox1.Text
        dTbl.Rows(row)("請求書NO") = TextBox3.Text
        dTbl.Rows(row)("納品書NO") = TextBox2.Text
        dTbl.Rows(row)("クライアントコード") = クライアントコード.Text
        dTbl.Rows(row)("クライアント名") = クライアント名.Text
        dTbl.Rows(row)("プロジェクト名") = プロジェクト名.Text
        dTbl.Rows(row)("業務内容") = 業務内容.Text
        dTbl.Rows(row)("受注結果") = 受注結果.Checked
        dTbl.Rows(row)("請求済") = 請求済.Checked
        If 開始予定日.Text <> "" Then dTbl.Rows(row)("開始予定") = 開始予定日.Text
        If 終了予定日.Text <> "" Then dTbl.Rows(row)("終了予定") = 終了予定日.Text
        If 納品予定日.Text <> "" Then dTbl.Rows(row)("納品予定日") = 納品予定日.Text
        If 開始実績.Text <> "" Then dTbl.Rows(row)("開始実績") = 開始実績.Text
        If 終了実績.Text <> "" Then dTbl.Rows(row)("終了実績") = 終了実績.Text
        If 納品日.Text <> "" Then dTbl.Rows(row)("納品日") = 納品日.Text
        dTbl.Rows(row)("備考") = 備考.Text
        If 見積日.Text <> "" Then dTbl.Rows(row)("見積日") = 見積日.Text
        If 見積金額.Text <> "" Then dTbl.Rows(row)("見積金額") = 見積金額.Text
        If 契約日.Text <> "" Then dTbl.Rows(row)("契約日") = 契約日.Text
        If 契約金額.Text <> "" Then dTbl.Rows(row)("契約金額") = 契約金額.Text
        If 請求予定日.Text <> "" Then dTbl.Rows(row)("請求予定日") = 請求予定日.Text
        If 請求予定金額.Text <> "" Then dTbl.Rows(row)("請求予定額") = 請求予定金額.Text
        If 請求日.Text <> "" Then dTbl.Rows(row)("請求日") = 請求日.Text
        If 請求金額.Text <> "" Then dTbl.Rows(row)("請求金額") = 請求金額.Text
        If 入金見込月.Text <> "" Then dTbl.Rows(row)("入金見込月") = 入金見込月.Text
        If 予定金額.Text <> "" Then dTbl.Rows(row)("予定金額") = 予定金額.Text
        If 入金予定日.Text <> "" Then dTbl.Rows(row)("入金予定日") = 入金予定日.Text
        If 入金額.Text <> "" Then dTbl.Rows(row)("入金額+手数料") = 入金額.Text
        If 入金日.Text <> "" Then dTbl.Rows(row)("入金日") = 入金日.Text
        If TextBox4.Text <> "" Then dTbl.Rows(row)("未入金") = TextBox4.Text
        If 支払予定月.Text <> "" Then dTbl.Rows(row)("支払予定月") = 支払予定月.Text
        If 支払予定額.Text <> "" Then dTbl.Rows(row)("支払予定額") = 支払予定額.Text
        If 支払日.Text <> "" Then dTbl.Rows(row)("支払日") = 支払日.Text
        If スタッフへの支払額.Text <> "" Then dTbl.Rows(row)("スタッフへの支払額") = スタッフへの支払額.Text
        dTbl.Rows(row)("担当者") = 担当者.Text
        更新日時.Text = Now
        dTbl.Rows(row)("更新日時") = 更新日時.Text
        dAdp.Update(dSet, "t_プロジェクト管理")
        dView = New DataView(dTbl, "", "", DataViewRowState.CurrentRows)
        DataGridView1.DataSource = dView
        cn.Close()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim ans As DialogResult
        cBuild = New SqlClient.SqlCommandBuilder(dAdp)
        ans = MessageBox.Show("削除してもよろしいですか？", "削除", _
        MessageBoxButtons.OKCancel, MessageBoxIcon.Question)
        If ans = Windows.Forms.DialogResult.OK Then
            dView.Delete(row)
            dAdp.Update(dSet, "t_プロジェクト管理")
            cn.Close()
        End If



    End Sub

    Private Sub MonthCalendar1_DateSelected(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim SelectedDate As String
        SelectedDate = MonthCalendar1.SelectionStart.DayOfYear.ToString("yyyy/MM/DD")
        Select Case target
            Case "開始予定日"
                開始予定日.Text = target

        End Select

    End Sub

    Private Sub 開始予定日_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles 開始予定日.GotFocus
        target = "開始予定日"
    End Sub
    Private Sub 終了予定日_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles 終了予定日.GotFocus
        target = "終了予定日"
    End Sub

    Private Sub 納品予定日_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles 納品予定日.GotFocus
        target = "納品予定日"
    End Sub

    Private Sub 開始実績_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles 開始実績.GotFocus
        target = "開始実績"
    End Sub

    Private Sub 終了実績_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles 終了実績.GotFocus
        target = "終了実績"
    End Sub

    Private Sub 納品日_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles 納品日.GotFocus
        target = "納品日"
    End Sub

    Private Sub 見積日_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles 見積日.GotFocus
        target = "見積日"
    End Sub

    Private Sub 契約日_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles 契約日.GotFocus
        target = "契約日"
    End Sub

    Private Sub 請求予定日_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles 請求予定日.GotFocus
        target = "請求予定日"
    End Sub

    Private Sub 請求日_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles 請求日.GotFocus
        target = "請求日"
    End Sub

    Private Sub 入金予定日_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles 入金予定日.GotFocus
        target = "入金予定日"
    End Sub

    Private Sub 入金日_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles 入金日.GotFocus
        target = "入金日"
    End Sub

    Private Sub 支払日_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles 支払日.GotFocus
        target = "支払日"
    End Sub

    Private Sub 支払予定月_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles 支払予定月.GotFocus
        target = "支払予定月"
    End Sub

    Private Sub 入金見込月_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles 入金見込月.GotFocus
        target = "入金見込月"
    End Sub
    Private Sub 更新日時_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 更新日時.Click
        target = "更新日時"
    End Sub
   
End Class