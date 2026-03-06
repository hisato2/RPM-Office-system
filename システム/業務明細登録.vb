Public Class 業務明細登録
    Private cBuild
    Private dAdp As SqlClient.SqlDataAdapter

    Private dTbl As DataTable
    Private dView As DataView
    Private dViewMST As DataView
    Private dSet As DataSet

    Private row, col, rowT As Integer   'rowT:dTbl用のrow変数。

    Private selected_NO As String


    Private 明細_row As Integer


    Private dAdp明細 As SqlClient.SqlDataAdapter
    Private dTbl明細 As DataTable
    Private dView明細 As DataView
    Private dSet明細 As DataSet


    Private target As String
   
    '===============================================================================
    '
    '   業務明細登録初期設定
    '
    '===============================================================================
    Private Sub 業務明細登録_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Call DB_OPEN()

        dAdp = New SqlClient.SqlDataAdapter("SELECT * From プロジェクト管理", cn)
        dSet = New DataSet("t_プロジェクト管理")
        dAdp.Fill(dSet, "t_プロジェクト管理")
        dTbl = dSet.Tables("t_プロジェクト管理")
        dView = New DataView(dTbl, "", "", DataViewRowState.CurrentRows)
        DataGridView1.DataSource = dView
        


        dAdp明細 = New SqlClient.SqlDataAdapter("SELECT * FROM 業務明細 WHERE プロジェクトNO='" & selected_NO & "'", cn)
        dSet明細 = New DataSet("t_業務明細")
        dAdp明細.Fill(dSet明細, "t_業務明細")
        dTbl明細 = dSet明細.Tables("t_業務明細")
        dView明細 = New DataView(dTbl明細, "", "", DataViewRowState.CurrentRows)
        Dgv明細.DataSource = dView明細

        cn.Close()

        DataGridView1.Columns(1).Width = 100
        DataGridView1.Columns(2).Width = 110
        DataGridView1.Columns(3).Width = 80
        DataGridView1.Columns(4).Width = 300
        DataGridView1.Columns(5).Width = 300
        DataGridView1.Columns(6).Width = 300

        DataGridView1.Columns(0).Visible = False
        Dgv明細.Columns(0).Visible = False

        For Me.col = 1 To DataGridView1.ColumnCount - 1
            DataGridView1.Columns(col).ReadOnly = True
        Next


    End Sub

    Private Sub 終了_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 終了.Click
        Me.Close()
    End Sub
    Private Sub Dgv明細_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv明細.CellClick


        row = e.RowIndex
        col = e.ColumnIndex
        If col < 0 Then col = 0
        If row < 0 Then row = 0


        If Not IsDBNull(dTbl明細.Rows(row)("スタッフコード")) Then
            TextBox10.Text = dTbl明細.Rows(row)("スタッフコード")
        Else
            TextBox10.Text = ""
        End If

        If Not IsDBNull(dTbl明細.Rows(row)("スタッフ氏名")) Then
            TextBox4.Text = dTbl明細.Rows(row)("スタッフ氏名")
        Else
            TextBox4.Text = ""
        End If

        If Not IsDBNull(dTbl明細.Rows(row)("業務内容")) Then
            TextBox11.Text = dTbl明細.Rows(row)("業務内容")
        Else
            TextBox11.Text = ""
        End If

        If Not IsDBNull(dTbl明細.Rows(row)("金額")) Then
            TextBox1.Text = dTbl明細.Rows(row)("金額")
        Else
            TextBox1.Text = ""
        End If

        If Not IsDBNull(dTbl明細.Rows(row)("連絡")) Then
            CheckBox1.Checked = dTbl明細.Rows(row)("連絡")
        Else
            CheckBox1.Checked = False
        End If

        If Not IsDBNull(dTbl明細.Rows(row)("発注書")) Then
            CheckBox2.Checked = dTbl明細.Rows(row)("発注書")
        Else
            CheckBox2.Checked = False
        End If

        If Not IsDBNull(dTbl明細.Rows(row)("支払い")) Then
            CheckBox4.Checked = dTbl明細.Rows(row)("支払い")
        Else
            CheckBox4.Checked = False
        End If

        If Not IsDBNull(dTbl明細.Rows(row)("支払日")) Then
            TextBox18.Text = dTbl明細.Rows(row)("支払日")
        Else
            TextBox18.Text = ""
        End If

        If Not IsDBNull(dTbl明細.Rows(row)("費用連絡日")) Then
            TextBox16.Text = dTbl明細.Rows(row)("費用連絡日")
        Else
            TextBox16.Text = ""
        End If

        If Not IsDBNull(dTbl明細.Rows(row)("開始予定")) Then
            TextBox8.Text = dTbl明細.Rows(row)("開始予定")
        Else
            TextBox8.Text = ""
        End If

        If Not IsDBNull(dTbl明細.Rows(row)("開始実績")) Then
            TextBox12.Text = dTbl明細.Rows(row)("開始実績")
        Else
            TextBox12.Text = ""
        End If

        If Not IsDBNull(dTbl明細.Rows(row)("終了予定")) Then
            TextBox13.Text = dTbl明細.Rows(row)("終了予定")
        Else
            TextBox13.Text = ""
        End If

        If Not IsDBNull(dTbl明細.Rows(row)("終了実績")) Then
            TextBox14.Text = dTbl明細.Rows(row)("終了実績")
        Else
            TextBox14.Text = ""
        End If

    End Sub
    Private Sub DataGridView1_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        row = e.RowIndex
        col = e.ColumnIndex
        If col < 0 Then col = 0
        If row < 0 Then row = 0
        
        TextBox10.Text = ""
        TextBox4.Text = ""
        TextBox11.Text = ""
        TextBox1.Text = ""
        CheckBox1.Checked = False
        CheckBox2.Checked = False
        CheckBox4.Checked = False
        TextBox8.Text = ""
        TextBox13.Text = ""
        TextBox12.Text = ""
        TextBox14.Text = ""
        TextBox16.Text = ""
        TextBox18.Text = ""
        If Not IsDBNull(dTbl.Rows(row)("プロジェクトNO")) Then
            Label25.Text = dTbl.Rows(row)("プロジェクトNO")
            selected_NO = Label25.Text

        Else
            Label25.Text = ""
        End If

        If Not IsDBNull(dTbl.Rows(row)("担当者")) Then
            Label26.Text = dTbl.Rows(row)("担当者")
        Else
            Label26.Text = ""
        End If
        If Not IsDBNull(dTbl.Rows(row)("クライアント名")) Then
            Label27.Text = dTbl.Rows(row)("クライアント名")
        Else
            Label27.Text = ""
        End If

        If Not IsDBNull(dTbl.Rows(row)("プロジェクト名")) Then
            Label28.Text = dTbl.Rows(row)("プロジェクト名")
        Else
            Label28.Text = ""
        End If


        If Not IsDBNull(dTbl.Rows(row)("契約金額")) Then
            Label29.Text = dTbl.Rows(row)("契約金額")
        Else
            Label29.Text = ""
        End If

        If Not IsDBNull(dTbl.Rows(row)("納品日")) Then
            Label30.Text = dTbl.Rows(row)("納品日")
        Else
            Label30.Text = ""
        End If


        If Not IsDBNull(dTbl.Rows(row)("入金予定日")) Then
            Label31.Text = dTbl.Rows(row)("入金予定日")
        Else
            Label31.Text = ""
        End If


        If Not IsDBNull(dTbl.Rows(row)("備考")) Then
            RichTextBox1.Text = dTbl.Rows(row)("備考")
        Else
            RichTextBox1.Text = ""
        End If



        Dim SelectedNO As String

        SelectedNO = Label25.Text 'プロジェクト番号です。



        dAdp明細 = New SqlClient.SqlDataAdapter("SELECT * FROM 業務明細 WHERE プロジェクトNO='" & selected_NO & "'", cn)
        dSet明細 = New DataSet("t_業務明細")
        dAdp明細.Fill(dSet明細, "t_業務明細")
        dTbl明細 = dSet明細.Tables("t_業務明細")

        dView明細 = New DataView(dTbl明細, "", "", DataViewRowState.CurrentRows)
        Dgv明細.DataSource = dView明細

       

        Dgv明細.Columns(1).Width = 100
        Dgv明細.Columns(2).Width = 100
        Dgv明細.Columns(3).Width = 90
        Dgv明細.Columns(4).Width = 60
        Dgv明細.Columns(5).Width = 60
        Dgv明細.Columns(6).Width = 60


        For Me.col = 0 To Dgv明細.ColumnCount - 1
            Dgv明細.Columns(col).ReadOnly = True
        Next


    End Sub
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click

        Call DB_OPEN()

        cBuild = New SqlClient.SqlCommandBuilder(dAdp明細)


        Dim Rcd As String
        Rcd = Label25.Text
        dTbl明細.Rows(row)("プロジェクトNO") = Rcd
        dTbl明細.Rows(row)("スタッフコード") = TextBox10.Text
        dTbl明細.Rows(row)("スタッフ氏名") = TextBox4.Text
        dTbl明細.Rows(row)("業務内容") = TextBox11.Text
        dTbl明細.Rows(row)("金額") = TextBox1.Text
        dTbl明細.Rows(row)("連絡") = CheckBox1.Checked
        dTbl明細.Rows(row)("発注書") = CheckBox2.Checked
        dTbl明細.Rows(row)("支払い") = CheckBox4.Checked
        If TextBox8.Text <> "" Then dTbl明細.Rows(row)("開始予定") = TextBox8.Text
        If TextBox13.Text <> "" Then dTbl明細.Rows(row)("終了予定") = TextBox13.Text
        If TextBox12.Text <> "" Then dTbl明細.Rows(row)("開始実績") = TextBox12.Text
        If TextBox14.Text <> "" Then dTbl明細.Rows(row)("終了実績") = TextBox14.Text
        If TextBox16.Text <> "" Then dTbl明細.Rows(row)("費用連絡日") = TextBox16.Text
        If TextBox18.Text <> "" Then dTbl明細.Rows(row)("支払日") = TextBox18.Text

        dAdp明細.Update(dSet明細, "t_業務明細")
        dView明細 = New DataView(dTbl明細, "", "", DataViewRowState.CurrentRows)
        Dgv明細.DataSource = dView明細
        cn.Close()
        TextBox10.Text = ""
        TextBox4.Text = ""
        TextBox11.Text = ""
        TextBox1.Text = ""
        CheckBox1.Checked = False
        CheckBox2.Checked = False
        CheckBox4.Checked = False
        TextBox8.Text = ""
        TextBox13.Text = ""
        TextBox12.Text = ""
        TextBox14.Text = ""
        TextBox16.Text = ""
        TextBox18.Text = ""
    End Sub

    
    Private Sub MonthCalendar1_DateChanged(ByVal sender As Object, ByVal e As System.Windows.Forms.DateRangeEventArgs) Handles MonthCalendar1.DateChanged
        Dim SelectedDate As String
        SelectedDate = MonthCalendar1.SelectionRange.Start

        Select Case target
            Case "開始予定"
                TextBox8.Text = SelectedDate
            Case "終了予定"
                TextBox13.Text = SelectedDate
            Case "開始実績"
                TextBox12.Text = SelectedDate
            Case "終了実績"
                TextBox14.Text = SelectedDate
            Case "支払日"
                TextBox18.Text = SelectedDate
            Case "費用連絡日"
                TextBox16.Text = SelectedDate

        End Select
    End Sub

    Private Sub TextBox8_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox8.GotFocus
        target = "開始予定"
    End Sub

    Private Sub TextBox12_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox12.GotFocus
        target = "開始実績"
    End Sub

    Private Sub TextBox13_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox13.GotFocus
        target = "終了予定"
    End Sub

    Private Sub TextBox14_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox14.GotFocus
        target = "終了実績"
    End Sub
    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click

        Call DB_OPEN()

        cBuild = New SqlClient.SqlCommandBuilder(dAdp明細)

        Dim ans As DialogResult

        ans = MessageBox.Show("削除してもよろしいですか？", "削除", _
        MessageBoxButtons.OKCancel, MessageBoxIcon.Question)
        If ans = Windows.Forms.DialogResult.OK Then
            dView明細.Delete(row)
            dAdp明細.Update(dSet明細, "t_業務明細")
            cn.Close()
        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click

        
        Dim dtrom As DataRow
        Dim row As Integer

        cBuild = New SqlClient.SqlCommandBuilder(dAdp明細)
        dtrom = dTbl明細.NewRow()
        dTbl明細.Rows.Add(dtrom)
        row = dTbl明細.Rows.Count - 1
        

        Call DB_OPEN()

        Dim SQL
        Dim Prcd As String
        Dim Pname As String

        Prcd = Label25.Text
        Pname = TextBox4.Text

        SQL = "SELECT *  FROM 業務明細 WHERE プロジェクトNO='" & Prcd & "' AND スタッフコード='" & selected_NO & "' AND スタッフ氏名='" & Pname & "'"
        SQL_cmd.CommandText = SQL
        SQL_Reader = SQL_cmd.ExecuteReader
        If SQL_Reader.Read Then
            SQL_Reader.Close()
            cn.Close()
        Else
            SQL_Reader.Close()
            SQL_Reader.Close()
            cn.Close()
        End If




        Prcd = Label25.Text
        dTbl明細.Rows(row)("プロジェクトNO") = Prcd
        dTbl明細.Rows(row)("業務内容") = TextBox11.Text
        selected_NO = TextBox10.Text
        dTbl明細.Rows(row)("スタッフコード") = selected_NO
        dTbl明細.Rows(row)("スタッフ氏名") = TextBox4.Text
        dTbl明細.Rows(row)("連絡") = CheckBox1.Checked
        dTbl明細.Rows(row)("発注書") = CheckBox2.Checked
        dTbl明細.Rows(row)("支払い") = CheckBox4.Checked
        If TextBox1.Text <> "" Then dTbl明細.Rows(row)("金額") = TextBox1.Text
        If TextBox8.Text <> "" Then dTbl明細.Rows(row)("開始予定") = TextBox8.Text
        If TextBox13.Text <> "" Then dTbl明細.Rows(row)("終了予定") = TextBox13.Text
        If TextBox12.Text <> "" Then dTbl明細.Rows(row)("開始実績") = TextBox12.Text
        If TextBox14.Text <> "" Then dTbl明細.Rows(row)("終了実績") = TextBox14.Text
        If TextBox16.Text <> "" Then dTbl明細.Rows(row)("費用連絡日") = TextBox16.Text
        If TextBox18.Text <> "" Then dTbl明細.Rows(row)("支払日") = TextBox18.Text

        dAdp明細.Update(dSet明細, "t_業務明細")
        dView明細 = New DataView(dTbl明細, "", "", DataViewRowState.CurrentRows)
        Dgv明細.DataSource = dView明細
        cn.Close()

    End Sub
    Private Sub TextBox16_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox16.GotFocus
        target = "費用連絡日"
    End Sub

    Private Sub TextBox18_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox18.GotFocus
        target = "支払日"
    End Sub
End Class