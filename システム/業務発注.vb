Public Class 業務発注
    Private row, col, row業務管理 As Integer   'rowT:dTbl用の row変数。
    Private dPoint As Integer
    Private 発注書 As String
    Private 担当者 As String
    Private skip As Boolean = True
    Private dTbl社員 As DataTable
    Private dAdp社員 As SqlClient.SqlDataAdapter
    Private dView社員 As DataView
    Private プロジェクト番号 As String
    Private プロジェクト名 As String
    Private 見積書番号 As String
    Private 見積書番号候補(100) As String
    Private 初回 As Boolean = True
    Private 修正 As Boolean = False
    Private 選択行 As Integer
    Private 選択項目 As Integer
    Private 業務ID As String

    Private DCP(50) As String

    Private HG, WG, HP, WP, PT As Integer
    Private HGorg, WGorg, HPorg, WPorg, PTorg As Integer

    '===============================================================================
    '
    '   業務管理発注
    '
    '===============================================================================
    Private Sub 業務業務管理登録_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor


        連絡済支払予定月選択.Items.Clear()

        For I = 0 To 23


            連絡済支払予定月選択.Items.Add(Format(Today.AddMonths(I - 2), "yyyy/MM"))
        Next
       
        '===============================================================================
        '    画面初期値
        '===============================================================================
        HGorg = 768
        WGorg = 1024
        HPorg = Panel1.Height
        WPorg = Panel1.Width
        HG = System.Windows.Forms.Screen.GetBounds(Me).Height
        WG = System.Windows.Forms.Screen.GetBounds(Me).Width
        HP = HPorg + (HG - HGorg)
        WP = WPorg + (WG - WGorg)
        PTorg = Panel1.Top
        PT = 96

        '===============================================================================
        '    営業管理設定
        '===============================================================================
        dAdp営業管理 = New SqlClient.SqlDataAdapter("SELECT * From 営業管理", cn)
        dTbl営業管理 = New DataTable
        cn.Open()
        dAdp営業管理.Fill(dTbl営業管理)
        cn.Close()
        '===============================================================================
        '    コンボボックス作成
        '===============================================================================
        Dim 年度条件 As String
        年度条件 = "(プロジェクト番号 > '" + 年度 + "-000' and プロジェクト番号 < '" + 年度 + "-999') and 見積書番号='------'"
        ''  年度条件 = "(プロジェクト番号 > '" + 年度 + "-000' and プロジェクト番号 < '" + 年度 + "-999') and 受注状況='受注'"
        dView営業管理 = New DataView(dTbl営業管理, 年度条件, "プロジェクト番号 DESC", DataViewRowState.CurrentRows)
        CBプロジェクト番号.Items.Clear()
        Dim プロジェクト番号 As String = ""
        For Me.row = 0 To dView営業管理.Count - 1
            If プロジェクト番号 <> dView営業管理(Me.row)("プロジェクト番号") Then
                プロジェクト番号 = dView営業管理(Me.row)("プロジェクト番号")
                CBプロジェクト番号.Items.Add(プロジェクト番号)
            End If
        Next
        '===============================================================================
        '    コンボボックス作成(納品先)
        '===============================================================================
        dAdp社員 = New SqlClient.SqlDataAdapter("SELECT * From MST社員", cn)
        dTbl社員 = New DataTable
        cn.Open()
        dAdp社員.Fill(dTbl社員)
        cn.Close()
        dView社員 = New DataView(dTbl社員, "", "ふりがな ASC", DataViewRowState.CurrentRows)
        CB納品先.Items.Clear()
        Dim 納品先 As String = ""
        For Me.row = 0 To dTbl社員.Rows.Count - 1
            納品先 = dView社員(Me.row)("氏名") + " ： " + dView社員(Me.row)("メールアドレス")
            CB納品先.Items.Add(納品先)
        Next

        '=====================================c==========================================
        '    業務管理表作成
        '===============================================================================
        Call 業務管理表作成()

        '===============================================================================
        '    空き情報表示
        '===============================================================================
        Panel2.Visible = False
        Panel1.Visible = True
        Call 空情報表示()
        Dgv空情報.Enabled = True
        skip = False

        Me.Cursor = System.Windows.Forms.Cursors.Default
    End Sub

    '===============================================================================
    '
    '   業務管理表作成
    '
    '===============================================================================
    Private Sub 業務管理表作成()

        cn.Close()

        '===============================================================================
        '    業務管理表作成
        '===============================================================================
        dTbl業務管理 = New DataTable
        dAdp業務管理 = New SqlClient.SqlDataAdapter("SELECT 見積書番号,スタッフ名,業務内容,文書の種類,開始予定,終了予定,支払金額,連絡,支払予定日,納品期限,補足,備考,作業に関する指示,プロジェクト名,指示2,指示3,開始実績,納品方法1,納品方法2,納品方法その他,その他1,その他2,その他3,id,発行日,プロジェクト番号,支払管理,お支払予定月,発注書確認,費用コース補足1,費用コース補足2,費用コース1,費用コース2 From 業務管理 WHERE 業務内容<>'全体'", cn)
     
        cBuild業務管理 = New SqlClient.SqlCommandBuilder(dAdp業務管理)
        cn.Open()
        dAdp業務管理.Fill(dTbl業務管理)
        cn.Close()
        dView業務管理 = New DataView(dTbl業務管理, "見積書番号='" + 見積書番号 + "'", "", DataViewRowState.CurrentRows)
        dView業務管理X = New DataView(dTbl業務管理, "見積書番号='" + 見積書番号 + "'", "", DataViewRowState.CurrentRows)


        Dgv業務管理.DataSource = dView業務管理
        For Me.col = 0 To dTbl業務管理.Columns.Count - 1
            Dgv業務管理.Columns(col).Visible = False
        Next


        Dgv業務管理.Columns("見積書番号").Visible = False
        Dgv業務管理.Columns("スタッフ名").Visible = True
        Dgv業務管理.Columns("業務内容").Visible = True
        Dgv業務管理.Columns("文書の種類").Visible = False



        Dgv業務管理.Columns("補足").Visible = False
        Dgv業務管理.Columns("開始予定").Visible = True
        Dgv業務管理.Columns("終了予定").Visible = True
        Dgv業務管理.Columns("支払金額").Visible = True
        Dgv業務管理.Columns("支払予定日").Visible = True


        Dgv業務管理.Columns("連絡").Visible = True
        Dgv業務管理.Columns("連絡").Width = 80
        Dgv業務管理.Columns("連絡").HeaderText = "費用連絡日"

        Dgv業務管理.Columns("連絡").DefaultCellStyle.Format = "yyyy/M/d"

        Dgv業務管理.Columns("スタッフ名").Width = 80
        Dgv業務管理.Columns("業務内容").Width = 200
        Dgv業務管理.Columns("文書の種類").Width = 175
        Dgv業務管理.Columns("開始予定").Width = 80
        Dgv業務管理.Columns("開始予定").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv業務管理.Columns("終了予定").Width = 80
        Dgv業務管理.Columns("終了予定").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv業務管理.Columns("支払金額").Width = 80
        Dgv業務管理.Columns("支払金額").DefaultCellStyle.Format = "#,##0"
        Dgv業務管理.Columns("支払予定日").Width = 80
        Dgv業務管理.Columns("支払予定日").DefaultCellStyle.Format = "yyyy/M/d"
        For Me.col = 0 To dTbl業務管理.Columns.Count - 1
            Dgv業務管理.Columns(Me.col).DefaultCellStyle.BackColor = Color.LightGray
            Dgv業務管理.Columns(Me.col).ReadOnly = True
        Next
        Dgv業務管理.Columns("スタッフ名").DefaultCellStyle.BackColor = Color.Yellow
        Dgv業務管理.Columns("納品期限").Visible = True
        Dgv業務管理.Columns("納品期限").Width = 80
        Dgv業務管理.Columns("納品期限").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv業務管理.Columns("補足").Visible = False
        Dgv業務管理.Columns("補足").Width = 80




        Dgv業務管理.Columns("費用コース補足1").Visible = False
        Dgv業務管理.Columns("費用コース補足1").Width = 80


        Dgv業務管理.Columns("費用コース補足2").Visible = False
        Dgv業務管理.Columns("費用コース補足2").Width = 80


        Dgv業務管理.Columns("費用コース1").Visible = False
        Dgv業務管理.Columns("費用コース1").Width = 80


        Dgv業務管理.Columns("費用コース2").Visible = False
        Dgv業務管理.Columns("費用コース2").Width = 80

        Dgv業務管理.Columns("備考").Visible = True
        Dgv業務管理.Columns("備考").Width = 80
        Dgv業務管理.Columns("備考").HeaderText = "年間業務"



        Dgv業務管理.Columns("開始予定").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv業務管理.Columns("終了予定").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv業務管理.Columns("支払金額").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv業務管理.Columns("支払予定日").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv業務管理.Columns("納品期限").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight



        Dim Path As String = ccS + "\業務管理.txt"




        Dim TextFile As IO.StreamReader
        Dim text As String = ""
        Dim Width(100) As String
        text = ""
        ''    On Error Resume Next
        If System.IO.File.Exists(Path) = True Then
            TextFile = New IO.StreamReader(Path, System.Text.Encoding.Default)
            text = TextFile.ReadToEnd
            TextFile.Close()
            Width = Split(text, ",")



            text = ""
            If System.IO.File.Exists(Path) = True Then
                TextFile = New IO.StreamReader(Path, System.Text.Encoding.Default)
                text = TextFile.ReadToEnd
                TextFile.Close()
                Width = Split(text, ",")
                On Error Resume Next

                Dgv業務管理.Columns("プロジェクト番号").Width = Val(Width(0))
                Dgv業務管理.Columns("見積書番号").Width = Val(Width(1))
                Dgv業務管理.Columns("プロジェクト名").Width = Val(Width(2))
                Dgv業務管理.Columns("スタッフ名").Width = Val(Width(3))
                Dgv業務管理.Columns("業務内容").Width = Val(Width(4))
                Dgv業務管理.Columns("文書の種類").Width = Val(Width(5))
                Dgv業務管理.Columns("作業に関する指示").Width = Val(Width(6))
                Dgv業務管理.Columns("指示2").Width = Val(Width(7))
                Dgv業務管理.Columns("指示3").Width = Val(Width(8))
                Dgv業務管理.Columns("発行日").Width = Val(Width(9))
                Dgv業務管理.Columns("開始予定").Width = Val(Width(10))
                Dgv業務管理.Columns("終了予定").Width = Val(Width(11))
                Dgv業務管理.Columns("開始実績").Width = Val(Width(12))
                Dgv業務管理.Columns("納品方法1").Width = Val(Width(13))
                Dgv業務管理.Columns("納品方法2").Width = Val(Width(14))
                Dgv業務管理.Columns("納品期限").Width = Val(Width(15))
                Dgv業務管理.Columns("補足").Width = Val(Width(16))
                Dgv業務管理.Columns("支払金額").Width = Val(Width(17))
                Dgv業務管理.Columns("支払予定日").Width = Val(Width(18))
                Dgv業務管理.Columns("その他1").Width = Val(Width(19))
                Dgv業務管理.Columns("その他2").Width = Val(Width(20))
                Dgv業務管理.Columns("その他3").Width = Val(Width(21))
                Dgv業務管理.Columns("納品方法その他").Width = Val(Width(22))
                Dgv業務管理.Columns("備考").Width = Val(Width(23))
                Dgv業務管理.Columns("連絡").Width = Val(Width(24))

                Dgv業務管理.Columns("費用コース1").Width = Val(Width(25))
                Dgv業務管理.Columns("費用コース2").Width = Val(Width(26))

                Dgv業務管理.Columns("費用コース補足1").Width = Val(Width(27))
                Dgv業務管理.Columns("費用コース補足2").Width = Val(Width(28))


                On Error Resume Next
            End If



        End If


    End Sub
    '===============================================================================
    '
    '   終了
    '
    '===============================================================================
    Private Sub 終了_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 終了.Click

        Dim frm As New 初期画面

        Dim Path As String = ccS + "\業務管理.txt"


        Dim TextFile As IO.StreamWriter
        Dim text As String = ""

        text = text + Str(Dgv業務管理.Columns("プロジェクト番号").Width) + ","
        text = text + Str(Dgv業務管理.Columns("見積書番号").Width) + ","
        text = text + Str(Dgv業務管理.Columns("プロジェクト名").Width) + ","
        text = text + Str(Dgv業務管理.Columns("スタッフ名").Width) + ","
        text = text + Str(Dgv業務管理.Columns("業務内容").Width) + ","
        text = text + Str(Dgv業務管理.Columns("文書の種類").Width) + ","
        text = text + Str(Dgv業務管理.Columns("作業に関する指示").Width) + ","
        text = text + Str(Dgv業務管理.Columns("指示2").Width) + ","
        text = text + Str(Dgv業務管理.Columns("指示3").Width) + ","
        text = text + Str(Dgv業務管理.Columns("発行日").Width) + ","
        text = text + Str(Dgv業務管理.Columns("開始予定").Width) + ","
        text = text + Str(Dgv業務管理.Columns("終了予定").Width) + ","
        text = text + Str(Dgv業務管理.Columns("開始実績").Width) + ","
        ''text = text + Str(Dgv業務管理.Columns("終了実績").Width) + ","
        text = text + Str(Dgv業務管理.Columns("納品方法1").Width) + ","
        text = text + Str(Dgv業務管理.Columns("納品方法2").Width) + ","
        text = text + Str(Dgv業務管理.Columns("納品期限").Width) + ","
        text = text + Str(Dgv業務管理.Columns("補足").Width) + ","
        text = text + Str(Dgv業務管理.Columns("支払金額").Width) + ","
        text = text + Str(Dgv業務管理.Columns("支払予定日").Width) + ","
        text = text + Str(Dgv業務管理.Columns("その他1").Width) + ","
        text = text + Str(Dgv業務管理.Columns("その他2").Width) + ","
        text = text + Str(Dgv業務管理.Columns("その他3").Width) + ","
        text = text + Str(Dgv業務管理.Columns("納品方法その他").Width) + ","
        text = text + Str(Dgv業務管理.Columns("備考").Width) + ","
        text = text + Str(Dgv業務管理.Columns("連絡").Width) + ","

        text = text + Str(Dgv業務管理.Columns("費用コース1").Width) + ","
        text = text + Str(Dgv業務管理.Columns("費用コース2").Width) + ","
        text = text + Str(Dgv業務管理.Columns("費用コース補足1").Width) + ","
        text = text + Str(Dgv業務管理.Columns("費用コース補足2").Width) + ","



        TextFile = New IO.StreamWriter(New IO.FileStream(Path, IO.FileMode.Create))
        TextFile.Write(text)
        TextFile.Close()

        If 1 = 2 Then

        cn.Open()
            Try
                dAdp業務管理.Update(dTbl業務管理)
            Catch ex As Exception
                cn.Close()



                ''   MsgBox(ErrorToString)
                frm.Show()
                Me.Close()
                Me.Hide()

            End Try
            cn.Close()
        End If


        frm.Show()
        Me.Close()
        Me.Hide()

    End Sub


    '===============================================================================
    '
    '   プロジェクトの選択－－＞見積書番号選択へ進む
    '
    '===============================================================================
    Private Sub CBプロジェクト番号_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CBプロジェクト番号.SelectedIndexChanged
        Dgv業務管理.Focus()

        Call 表示処理()
        Call 空情報表示()

        Panel2.Visible = False
        Panel1.Visible = True

        ' Panel2.Visible = False
        ' Panel1.Visible = True

    End Sub

    Private Sub 表示処理()
        dView営業管理 = New DataView(dTbl営業管理, "プロジェクト番号='" + CBプロジェクト番号.Text + "' and 受注状況='受注'", "", DataViewRowState.CurrentRows)

        プロジェクト番号 = CBプロジェクト番号.Text
        Lプロジェクト.Text = ""
        L契約額.Text = ""
        L納期.Text = ""
        CBプロジェクト名.Text = ""
        If dView営業管理.Count <= 0 Then
            ans = MsgBox("契約済みの契約書が存在しません", MsgBoxStyle.OkOnly)
            Exit Sub
        End If
        L顧客名.Text = dView営業管理(0)("顧客名")



        条件 = "プロジェクト番号='" + プロジェクト番号 + "' and 見積書番号='------'"
        dView営業管理X = New DataView(dTbl営業管理, 条件, "", DataViewRowState.CurrentRows)
        プロジェクト名表示.Text = dView営業管理X(0)("プロジェクト名")


        '===============================================================================
        '    コンボボックス作成
        '===============================================================================
        CBプロジェクト名.Items.Clear()
        For Me.row = 0 To dView営業管理.Count - 1
            CBプロジェクト名.Items.Add(dView営業管理(Me.row)("プロジェクト名"))
            見積書番号候補(Me.row) = dView営業管理(Me.row)("見積書番号")
        Next
        CBプロジェクト名.Text = dView営業管理(0)("プロジェクト名")
    End Sub


    '===============================================================================
    '
    '   見積書単位のプロジェクトの選択
    '
    '===============================================================================
    Private Sub CB見積書番号_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CBプロジェクト名.SelectedIndexChanged
        If CBプロジェクト名.Text = "" Then Exit Sub
        見積書番号 = 見積書番号候補(CBプロジェクト名.SelectedIndex)

        dView営業管理 = New DataView(dTbl営業管理, "プロジェクト名='" + CBプロジェクト名.Text + "' and プロジェクト番号='" + CBプロジェクト番号.Text + "' and 見積書番号='" & 見積書番号 & "'", "", DataViewRowState.CurrentRows)
        On Error Resume Next
        担当者 = dView営業管理(0)("担当者")
        Lプロジェクト.Text = dView営業管理(0)("プロジェクト名")
        L契約額.Text = Format(Val(dView営業管理(0)("契約額")), "#,##0")
        L納期.Text = dView営業管理(0)("終了予定日")
        On Error GoTo 0




        '===============================================================================
        '   表示
        '===============================================================================

        条件 = "見積書番号='" + 見積書番号 + "' and (業務内容 <> '全体' or 業務内容 is NULL)"
        条件 = "見積書番号='" + 見積書番号 + "' and (業務内容 <> '全体')"
        条件 = "見積書番号='" + 見積書番号 + "'"


        dView業務管理 = New DataView(dTbl業務管理, 条件, "", DataViewRowState.CurrentRows)
        dView業務管理X = New DataView(dTbl業務管理, 条件, "", DataViewRowState.CurrentRows)
        Dgv業務管理.DataSource = dView業務管理
        Dgv業務管理.Refresh()
        Dgv空情報.Enabled = True
    End Sub
    '===============================================================================
    '
    '   変更（スタッフ指定）
    '   業務発注スタッフ指定
    '===============================================================================
    Private Sub スタッフ選択(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv業務管理.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If e.ColumnIndex < 0 Then Exit Sub


        row = e.RowIndex

        Me.row = e.RowIndex
        Me.col = e.ColumnIndex
        If Me.row < 0 Or Me.col < 0 Then Exit Sub
        '===============================================================================
        '    発注書画面初期化
        '===============================================================================
        Panel2.Enabled = True
        Panel2.Visible = True
        Panel1.Visible = False
     
        Panel2.Visible = True
        Panel1.Visible = False

        Dim reader As SqlClient.SqlDataReader
        Dim SQL As String
        Dim cmd As SqlClient.SqlCommand

        System.Data.SqlClient.SqlConnection.ClearPool(cn)
        cn.Open()

        SQL = "SELECT ID FROM 業務管理 " & _
              "WHERE 業務内容='" & dView業務管理(row)("業務内容") & "' AND 見積書番号='" & 見積書番号 & "' and プロジェクト番号='" & CBプロジェクト番号.Text & "' AND スタッフ名='" & dView業務管理(row)("スタッフ名") & "'"


        cmd = New SqlClient.SqlCommand(SQL, cn)
        cmd.CommandText = SQL
        reader = cmd.ExecuteReader()
        If reader.Read Then
            業務ID = reader.GetValue(0)
            業務IDD.Text = 業務ID
        End If
        reader.Close()
        cmd.Dispose()
        cn.Close()



        row業務管理 = Me.row
        初期化中 = True
        Call 発注書画面初期化()
        初期化中 = False

    End Sub

    '===============================================================================
    '
    '   新規（スタッフ指定）
    '
    '===============================================================================
    Private Sub Dgv空情報_CellDoubleClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv空情報.CellDoubleClick
        If e.RowIndex < 0 Then Exit Sub
        If e.ColumnIndex < 0 Then Exit Sub

        Me.row = e.RowIndex
        Me.col = e.ColumnIndex
        If Me.col <> 0 Then Exit Sub
        Dim colnm As String = dTbl空情報.Columns(Me.col).ColumnName
        If colnm <> "スタッフ名" Then Exit Sub
        スタッフ名 = dView空情報(Me.row)(Me.col)
        ans = MsgBox(スタッフ名 + "さんに発注してよろしいですか", MsgBoxStyle.OkCancel, "")
        If ans = 2 Then Exit Sub
        '==============================================================================
        '    登録
        '===============================================================================
        業務ID = ""


        Lスタッフ名.Text = スタッフ名
        Panel2.Visible = True
        Panel1.Visible = False
      
     

        Dim cn1 As New SqlClient.SqlConnection("Data Source=" & sql_server_nm & sql_property)
        Dim SQL1, SQL2 As String
        Dim cmd As SqlClient.SqlCommand
        Dim sqlTrans As SqlClient.SqlTransaction


        '=================================================================
        '見積詳細登録
        '=================================================================
        Dim SQL As String
        Dim 備考 As String
        Dim 支払金額 As Single
        If Val(T支払金額.Text) > 0 Then
            支払金額 = CDbl(T支払金額.Text)
        Else
            支払金額 = Nothing

        End If

        System.Data.SqlClient.SqlConnection.ClearPool(cn)
        cn.Open()

        If gyoumu.Checked = True Then
            備考 = "ﾚ"
        Else
            備考 = Nothing
        End If


        SQL_cmd.Connection = cn

        Dim reader As SqlClient.SqlDataReader


        If Val(業務ID) = 0 Then

            SQL1 = "INSERT INTO 業務管理(プロジェクト番号,スタッフ名,プロジェクト名," & _
                "見積書番号,業務内容"
            SQL2 = " VALUES('" & プロジェクト番号 & "','" & スタッフ名 & "','" & Lプロジェクト.Text & "'," & _
            "'" & 見積書番号 & "','" & CB業務内容.Text & "'"
            SQL1 = SQL1 & ")"
            SQL2 = SQL2 & ")"
            SQL_cmd.CommandText = SQL1 & SQL2



            Try
                SQL_cmd.ExecuteNonQuery()
            Catch ex As Exception
                Cursor = System.Windows.Forms.Cursors.Default
                MessageBox.Show(ex.Message, "エラー")
                cn.Close()
                Exit Sub
            End Try
            cn.Close()

            System.Data.SqlClient.SqlConnection.ClearPool(cn)
            cn.Open()

            SQL = "SELECT ID FROM 業務管理 " & _
                  "WHERE 業務内容='" & CB業務内容.Text & "' AND 見積書番号='" & 見積書番号 & "' and プロジェクト番号='" & CBプロジェクト番号.Text & "' AND スタッフ名='" & スタッフ名 & "'"


            cmd = New SqlClient.SqlCommand(SQL, cn)
            cmd.CommandText = SQL
            reader = cmd.ExecuteReader()
            If reader.Read Then
                ''      ans = MsgBox("業務管理テーブルに登録されています。", 0, "確認")
                業務ID = reader.GetValue(0)

            End If
            reader.Close()
            cmd.Dispose()
            cn.Close()
        End If




        Panel2.Visible = False
        Panel1.Visible = True

        Call 発注書画面初期化()

        Call 業務管理表作成()
        ''    Call 表示処理()
        Call 空情報表示()


        業務ID = ""


        Exit Sub












        If 1 = 2 Then

            dTbl業務管理.Rows.Add()


            sel_row = Dgv業務管理.RowCount




            row = dTbl業務管理.Rows.Count - 1

            dTbl業務管理.Rows(row)("プロジェクト番号") = CBプロジェクト番号.Text
            dTbl業務管理.Rows(row)("プロジェクト名") = Lプロジェクト.Text
            dTbl業務管理.Rows(row)("見積書番号") = 見積書番号
            dTbl業務管理.Rows(row)("スタッフ名") = スタッフ名
            dTbl業務管理.Rows(row)("発行日") = Today
            dTbl業務管理.Rows(row)("業務内容") = CB業務内容.Text

        End If






        '===============================================================================
        '    再表示
        '===============================================================================
        条件 = "見積書番号='" + 見積書番号 + "' and (業務内容 <> '全体' or 業務内容 is NULL)"
        dView業務管理 = New DataView(dTbl業務管理, 条件, "", DataViewRowState.CurrentRows)
        dView業務管理X = New DataView(dTbl業務管理, 条件, "", DataViewRowState.CurrentRows)
        Dgv業務管理.DataSource = dView業務管理
        Dgv業務管理.Refresh()


        '===============================================================================
        '    発注書画面初期化
        '===============================================================================
        Panel2.Enabled = True
        Panel2.Visible = True
        Panel1.Visible = False

        ''       





    End Sub


    '===============================================================================
    '
    '   登録
    '
    '===============================================================================
    Private Sub B登録_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B登録.Click


        Dim value As System.DBNull

        value = DBNull.Value

        Dim cnt



        If Lスタッフ名.Text = "" Then Exit Sub

        Dim cn1 As New SqlClient.SqlConnection("Data Source=" & sql_server_nm & sql_property)
        Dim SQL1, SQL2 As String
        Dim cmd As SqlClient.SqlCommand
        Dim sqlTrans As SqlClient.SqlTransaction


        '=================================================================
        '見積詳細登録
        '=================================================================
        Dim SQL As String
        Dim 備考 As String
        Dim 支払金額 As Single
        If Val(T支払金額.Text) > 0 Then
            支払金額 = CDbl(T支払金額.Text)
        Else
            支払金額 = Nothing

        End If


        System.Data.SqlClient.SqlConnection.ClearPool(cn)
        cn.Open()

        If gyoumu.Checked = True Then
            備考 = "ﾚ"
        Else
            備考 = Nothing
        End If

        条件 = " WHERE ID=" & 業務ID & " AND スタッフ名='" & スタッフ名 & "' AND  プロジェクト名='" & Lプロジェクト.Text & "' AND 見積書番号='" & 見積書番号 & "'"


        SQL = "select count(*) from 業務管理 " & 条件
        cmd = New SqlClient.SqlCommand(SQL, cn)
        cmd.CommandText = SQL

        cnt = CStr(cmd.ExecuteScalar())
        If cnt = 0 Then
            MsgBox("対象のデータがありません。見積題目の同期を確認してください。")
            cn.Close()
            Exit Sub
        End If
        cn.Close()


        System.Data.SqlClient.SqlConnection.ClearPool(cn)
        cn.Open()

        SQL_cmd.Connection = cn
        If Val(業務ID) > 0 Then
            SQL = "UPDATE 業務管理 SET " & _
            "プロジェクト名='" & Lプロジェクト.Text & "'," & _
            "業務内容='" & CB業務内容.Text & "'," & _
            "作業に関する指示='" & CB指示.Text & "'," & _
            "指示2='" & CB指示2.Text & "'," & _
            "指示3='" & CB指示3.Text & "'," & _
            "開始予定='" & T作業開始日.Text & "'," & _
            "開始実績='" & T作業開始日.Text & "'," & _
            "終了予定='" & T終了予定.Text & "'," & _
            "納品方法1='" & CB納品方法.Text & "'," & _
            "納品方法2='" & CB納品方法1.Text & "'," & _
            "納品方法その他='" & CB納品先.Text & "'," & _
            "支払予定日='" & T支払日.Value & "'," & _
            "支払管理='" & 支払管理反映.Checked & "'," & _
            "補足='" & T補足.Text & "'," & _
            "備考='" & 備考 & "'," & _
            "費用コース1='" & T費用コース1.Text & "'," & _
            "費用コース2='" & T費用コース2.Text & "'," & _
            "費用コース補足1='" & T補足1.Text & "'," & _
            "費用コース補足2='" & T補足2.Text & "'," & _
            "お支払予定月='" & 連絡済支払予定月選択.Text & "'," & _
            "プロジェクト番号='" & CBプロジェクト番号.Text & "'," & _
            "発行日='" & Today & "' "

            If Trim(T納品期限.Text) <> "" Then
                SQL = SQL & ",納品期限='" & T納品期限.Text & "'"
            Else
                SQL = SQL & ",納品期限=" & "Null "

            End If

            If Trim(T費用連絡日.Text) <> "" Then
                SQL = SQL & ",連絡='" & T費用連絡日.Text & "'"
            Else
                SQL = SQL & ",連絡=" & "Null "
            End If

            If 支払金額 > 0 Or T支払金額.Text = "0" Then
                SQL = SQL & ",支払金額=" & 支払金額
            Else

                SQL = SQL & ",支払金額=" & "Null " '' value ''支払金額

            End If


            SQL = SQL & 条件
            SQL_cmd.CommandText = SQL

            Try
                SQL_cmd.ExecuteNonQuery()
            Catch ex As Exception
                Cursor = System.Windows.Forms.Cursors.Default
                MessageBox.Show(ex.Message, "エラー")
                cn.Close()
                Exit Sub
            End Try
            cn.Close()


        End If



        System.Data.SqlClient.SqlConnection.ClearPool(cn1)
        cn1.Open()
        sqlTrans = cn1.BeginTransaction
        SQL_cmd.Transaction = sqlTrans

        If Val(業務ID) > 0 Then
            SQL = "DELETE From 業務明細 WHERE プロジェクト番号='" + プロジェクト番号 + "' and スタッフ名='" + スタッフ名 + "' and 業務ID=" + 業務ID

        Else
            SQL = "DELETE From 業務明細 WHERE プロジェクト番号='" + プロジェクト番号 + "' and スタッフ名='" + スタッフ名 + "'"

        End If
        SQL_cmd.Connection = cn1
        SQL_cmd.CommandText = SQL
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

        If 作業範囲1.Text <> "" Or 費用1.Text <> "" Then
            System.Data.SqlClient.SqlConnection.ClearPool(cn1)
            cn1.Open()
            sqlTrans = cn1.BeginTransaction
            SQL_cmd.Transaction = sqlTrans




            If Val(業務ID) > 0 Then
                SQL1 = "INSERT INTO 業務明細(プロジェクト番号,スタッフ名,番号,作業範囲,作業単価,作業種別,数量,費用,業務ID)" '  to_char(受注数, '999,999,999,999')
                SQL2 = " VALUES('" & プロジェクト番号 & "','" & スタッフ名 & "','1','" & 作業範囲1.Text & "','" & 単価1.Text & "','" & 種別1.Text & "','" & 数量1.Text & "','" & 費用1.Text & "'," & 業務ID & ")"

            Else
                SQL1 = "INSERT INTO 業務明細(プロジェクト番号,スタッフ名,番号,作業範囲,作業単価,作業種別,数量,費用)" '  to_char(受注数, '999,999,999,999')
                SQL2 = " VALUES('" & プロジェクト番号 & "','" & スタッフ名 & "','1','" & 作業範囲1.Text & "','" & 単価1.Text & "','" & 種別1.Text & "','" & 数量1.Text & "','" & 費用1.Text & "')"
            End If


            SQL_cmd.Connection = cn1
            SQL_cmd.CommandText = SQL1 & SQL2
            Try
                SQL_cmd.ExecuteNonQuery()
            Catch ex As Exception
                Cursor = System.Windows.Forms.Cursors.Default
                MessageBox.Show(ex.Message, "エラー")
                sqlTrans.Rollback()
                cn1.Close()
                Exit Sub
            End Try
            sqlTrans.Commit()
            cn1.Close()
        End If

        If 作業範囲2.Text <> "" Or 費用2.Text <> "" Then

            System.Data.SqlClient.SqlConnection.ClearPool(cn1)
            cn1.Open()
            sqlTrans = cn1.BeginTransaction
            SQL_cmd.Transaction = sqlTrans


            If Val(業務ID) > 0 Then
                SQL1 = "INSERT INTO 業務明細(プロジェクト番号,スタッフ名,番号,作業範囲,作業単価,作業種別,数量,費用,業務ID)"
                SQL2 = " VALUES('" & プロジェクト番号 & "','" & スタッフ名 & "','2','" & 作業範囲2.Text & "','" & 単価2.Text & "','" & 種別2.Text & "','" & 数量2.Text & "','" & 費用2.Text & "'," & 業務ID & ")"

            Else
                SQL1 = "INSERT INTO 業務明細(プロジェクト番号,スタッフ名,番号,作業範囲,作業単価,作業種別,数量,費用)"
                SQL2 = " VALUES('" & プロジェクト番号 & "','" & スタッフ名 & "','2','" & 作業範囲2.Text & "','" & 単価2.Text & "','" & 種別2.Text & "','" & 数量2.Text & "','" & 費用2.Text & "')"
            End If



            SQL_cmd.Connection = cn1
            SQL_cmd.CommandText = SQL1 & SQL2
            Try
                SQL_cmd.ExecuteNonQuery()
            Catch ex As Exception
                Cursor = System.Windows.Forms.Cursors.Default
                MessageBox.Show(ex.Message, "エラー")
                sqlTrans.Rollback()
                cn1.Close()
                Exit Sub
            End Try
            sqlTrans.Commit()
            cn1.Close()
        End If


        If 作業範囲3.Text <> "" Or 費用3.Text <> "" Then
            System.Data.SqlClient.SqlConnection.ClearPool(cn1)
            cn1.Open()
            sqlTrans = cn1.BeginTransaction
            SQL_cmd.Transaction = sqlTrans

            If Val(業務ID) > 0 Then
                SQL1 = "INSERT INTO 業務明細(プロジェクト番号,スタッフ名,番号,作業範囲,作業単価,作業種別,数量,費用,業務ID)"
                SQL2 = " VALUES('" & プロジェクト番号 & "','" & スタッフ名 & "','3','" & 作業範囲3.Text & "','" & 単価3.Text & "','" & 種別3.Text & "','" & 数量3.Text & "','" & 費用3.Text & "'," & 業務ID & ")"
            Else
                SQL1 = "INSERT INTO 業務明細(プロジェクト番号,スタッフ名,番号,作業範囲,作業単価,作業種別,数量,費用)"
                SQL2 = " VALUES('" & プロジェクト番号 & "','" & スタッフ名 & "','3','" & 作業範囲3.Text & "','" & 単価3.Text & "','" & 種別3.Text & "','" & 数量3.Text & "','" & 費用3.Text & "')"
            End If

            SQL_cmd.Connection = cn1
            SQL_cmd.CommandText = SQL1 & SQL2
            Try
                SQL_cmd.ExecuteNonQuery()
            Catch ex As Exception
                Cursor = System.Windows.Forms.Cursors.Default
                MessageBox.Show(ex.Message, "エラー")
                sqlTrans.Rollback()
                cn1.Close()
                Exit Sub
            End Try
            sqlTrans.Commit()
            cn1.Close()
        End If


        If 作業範囲4.Text <> "" Or 費用4.Text <> "" Then
            System.Data.SqlClient.SqlConnection.ClearPool(cn1)
            cn1.Open()
            sqlTrans = cn1.BeginTransaction
            SQL_cmd.Transaction = sqlTrans


            If Val(業務ID) > 0 Then
                SQL1 = "INSERT INTO 業務明細(プロジェクト番号,スタッフ名,番号,作業範囲,作業単価,作業種別,数量,費用,業務ID)"
                SQL2 = " VALUES('" & プロジェクト番号 & "','" & スタッフ名 & "','4','" & 作業範囲4.Text & "','" & 単価4.Text & "','" & 種別4.Text & "','" & 数量4.Text & "','" & 費用4.Text & "'," & 業務ID & ")"
            Else
                SQL1 = "INSERT INTO 業務明細(プロジェクト番号,スタッフ名,番号,作業範囲,作業単価,作業種別,数量,費用)"
                SQL2 = " VALUES('" & プロジェクト番号 & "','" & スタッフ名 & "','4','" & 作業範囲4.Text & "','" & 単価4.Text & "','" & 種別4.Text & "','" & 数量4.Text & "','" & 費用4.Text & "')"
            End If


            SQL_cmd.Connection = cn1
            SQL_cmd.CommandText = SQL1 & SQL2
            Try
                SQL_cmd.ExecuteNonQuery()
            Catch ex As Exception
                Cursor = System.Windows.Forms.Cursors.Default
                MessageBox.Show(ex.Message, "エラー")
                sqlTrans.Rollback()
                cn1.Close()
                Exit Sub
            End Try
            sqlTrans.Commit()
            cn1.Close()
        End If


        If 作業範囲5.Text <> "" Or 費用5.Text <> "" Then
            System.Data.SqlClient.SqlConnection.ClearPool(cn1)
            cn1.Open()
            sqlTrans = cn1.BeginTransaction
            SQL_cmd.Transaction = sqlTrans

            If Val(業務ID) > 0 Then
                SQL1 = "INSERT INTO 業務明細(プロジェクト番号,スタッフ名,番号,作業範囲,作業単価,作業種別,数量,費用,業務ID)"
                SQL2 = " VALUES('" & プロジェクト番号 & "','" & スタッフ名 & "','5','" & 作業範囲5.Text & "','" & 単価5.Text & "','" & 種別5.Text & "','" & 数量5.Text & "','" & 費用5.Text & "'," & 業務ID & ")"
            Else
                SQL1 = "INSERT INTO 業務明細(プロジェクト番号,スタッフ名,番号,作業範囲,作業単価,作業種別,数量,費用)"
                SQL2 = " VALUES('" & プロジェクト番号 & "','" & スタッフ名 & "','5','" & 作業範囲5.Text & "','" & 単価5.Text & "','" & 種別5.Text & "','" & 数量5.Text & "','" & 費用5.Text & "')"
            End If

            SQL_cmd.Connection = cn1
            SQL_cmd.CommandText = SQL1 & SQL2
            Try
                SQL_cmd.ExecuteNonQuery()
            Catch ex As Exception
                Cursor = System.Windows.Forms.Cursors.Default
                MessageBox.Show(ex.Message, "エラー")
                sqlTrans.Rollback()
                cn1.Close()
                Exit Sub
            End Try
            sqlTrans.Commit()
            cn1.Close()
        End If




        If 作業範囲6.Text <> "" Or 費用6.Text <> "" Then
            System.Data.SqlClient.SqlConnection.ClearPool(cn1)
            cn1.Open()
            sqlTrans = cn1.BeginTransaction
            SQL_cmd.Transaction = sqlTrans


            If Val(業務ID) > 0 Then
                SQL1 = "INSERT INTO 業務明細(プロジェクト番号,スタッフ名,番号,作業範囲,作業単価,作業種別,数量,費用,業務ID)"
                SQL2 = " VALUES('" & プロジェクト番号 & "','" & スタッフ名 & "','6','" & 作業範囲6.Text & "','" & 単価6.Text & "','" & 種別6.Text & "','" & 数量6.Text & "','" & 費用6.Text & "'," & 業務ID & ")"
            Else
                SQL1 = "INSERT INTO 業務明細(プロジェクト番号,スタッフ名,番号,作業範囲,作業単価,作業種別,数量,費用)"
                SQL2 = " VALUES('" & プロジェクト番号 & "','" & スタッフ名 & "','6','" & 作業範囲6.Text & "','" & 単価6.Text & "','" & 種別6.Text & "','" & 数量6.Text & "','" & 費用6.Text & "')"
            End If

            SQL_cmd.Connection = cn1
            SQL_cmd.CommandText = SQL1 & SQL2
            Try
                SQL_cmd.ExecuteNonQuery()
            Catch ex As Exception
                Cursor = System.Windows.Forms.Cursors.Default
                MessageBox.Show(ex.Message, "エラー")
                sqlTrans.Rollback()
                cn1.Close()
                Exit Sub
            End Try
            sqlTrans.Commit()
            cn1.Close()
        End If



        Call 発注書画面初期化()
        Call 業務管理表作成()
        ''   Call 表示処理()
        Call 空情報表示()



        Panel2.Visible = False
        Panel1.Visible = True


    End Sub
    '===============================================================================
    '
    '   発注書画面初期化
    '
    '===============================================================================
    Private Sub 発注書画面初期化()
        Dim 文字列 As String
        '===============================================================================
        '    業務管理設定
        '===============================================================================
        Lスタッフ名.Text = ""
        CB業務内容.Text = ""
        CB指示.Text = ""
        CB納品方法.Text = ""
        CB納品先.Text = ""
        T支払金額.Text = ""

        T作業開始日.Text = Today
        T終了予定.Text = Today
        T支払日.Text = Today
        T費用連絡日選択.Text = ""
        T費用連絡日.Text = ""

        T費用コース1.Text = ""
        T費用コース2.Text = ""
        T補足1.Text = ""
        T補足2.Text = ""


        作業範囲1.Text = ""
        作業範囲2.Text = ""
        作業範囲3.Text = ""
        作業範囲4.Text = ""
        作業範囲5.Text = ""
        作業範囲6.Text = ""
        単価1.Text = ""
        単価2.Text = ""
        単価3.Text = ""
        単価4.Text = ""
        単価5.Text = ""
        単価6.Text = ""
        種別1.Text = ""
        種別2.Text = ""
        種別3.Text = ""
        種別4.Text = ""
        種別5.Text = ""
        種別6.Text = ""
        数量1.Text = ""
        数量2.Text = ""
        数量3.Text = ""
        数量4.Text = ""
        数量5.Text = ""
        数量6.Text = ""
        費用1.Text = ""
        費用2.Text = ""
        費用3.Text = ""
        費用4.Text = ""
        費用5.Text = ""
        費用6.Text = ""


        gyoumu.Checked = False
        支払管理反映.Checked = True
        連絡済支払予定月選択.Text = ""


        If Dgv業務管理.RowCount > 0 Then


    


            業務ID = Trim(Str(dView業務管理(row業務管理)("ID")))

            Lスタッフ名.Text = dView業務管理(row業務管理)("スタッフ名")
            スタッフ名 = Lスタッフ名.Text
            CB業務内容.Text = dView業務管理(row業務管理)("業務内容")
            If Not IsDBNull(dView業務管理(row業務管理)("作業に関する指示")) Then CB指示.Text = dView業務管理(row業務管理)("作業に関する指示")
            If Not IsDBNull(dView業務管理(row業務管理)("指示2")) Then CB指示2.Text = dView業務管理(row業務管理)("指示2")
            If Not IsDBNull(dView業務管理(row業務管理)("指示3")) Then CB指示3.Text = dView業務管理(row業務管理)("指示3")
            If Not IsDBNull(dView業務管理(row業務管理)("納品方法1")) Then CB納品方法.Text = dView業務管理(row業務管理)("納品方法1")
            If Not IsDBNull(dView業務管理(row業務管理)("納品方法2")) Then CB納品方法1.Text = dView業務管理(row業務管理)("納品方法2")
            If Not IsDBNull(dView業務管理(row業務管理)("開始予定")) Then T作業開始日.Value = dView業務管理(row業務管理)("開始予定")
            If Not IsDBNull(dView業務管理(row業務管理)("終了予定")) Then T終了予定.Value = dView業務管理(row業務管理)("終了予定")
            If Not IsDBNull(dView業務管理(row業務管理)("納品方法その他")) Then CB納品先.Text = dView業務管理(row業務管理)("納品方法その他")
            If Not IsDBNull(dView業務管理(row業務管理)("支払予定日")) Then T支払日.Value = dView業務管理(row業務管理)("支払予定日")


            If Not IsDBNull(dView業務管理(row業務管理)("支払金額")) Then T支払金額.Text = Format(dView業務管理(row業務管理)("支払金額"), "###,###,##0")
            If Not IsDBNull(dView業務管理(row業務管理)("連絡")) Then T費用連絡日.Text = dView業務管理(row業務管理)("連絡")
            If Not IsDBNull(dView業務管理(row業務管理)("連絡")) Then T費用連絡日選択.Text = dView業務管理(row業務管理)("連絡")

            If Not IsDBNull(dView業務管理(row業務管理)("納品期限")) Then 文字列 = dView業務管理(row業務管理)("納品期限")
            T納品期限.Text = Microsoft.VisualBasic.Left(文字列 + "          ", 10)

            If Not IsDBNull(dView業務管理(row業務管理)("補足")) Then T補足.Text = dView業務管理(row業務管理)("補足")

            If Not IsDBNull(dView業務管理(row業務管理)("費用コース1")) Then T費用コース1.Text = dView業務管理(row業務管理)("費用コース1")
            If Not IsDBNull(dView業務管理(row業務管理)("費用コース2")) Then T費用コース2.Text = dView業務管理(row業務管理)("費用コース2")
            If Not IsDBNull(dView業務管理(row業務管理)("費用コース補足1")) Then T補足1.Text = dView業務管理(row業務管理)("費用コース補足1")
            If Not IsDBNull(dView業務管理(row業務管理)("費用コース補足2")) Then T補足2.Text = dView業務管理(row業務管理)("費用コース補足2")


            If Not IsDBNull(dView業務管理X(row業務管理)("備考")) Then
                If dView業務管理X(row業務管理)("備考") = "ﾚ" Then
                    gyoumu.Checked = True
                End If
            End If

            If Not IsDBNull(dView業務管理(row業務管理)("支払管理")) Then 支払管理反映.Checked = dView業務管理(row業務管理)("支払管理")

            If Not IsDBNull(dView業務管理X(row業務管理)("お支払予定月")) Then 連絡済支払予定月選択.Text = dView業務管理X(row業務管理)("お支払予定月")



            ''  文字列 = dView業務管理(row業務管理)("納品期限")

            Dim cn3 As New SqlClient.SqlConnection("Data Source=" & sql_server_nm & sql_property)
            Dim SQL
            Dim cmd As SqlClient.SqlCommand


            Dim reader As SqlClient.SqlDataReader
            ''    Dim reader2 As SqlClient.SqlDataReader
            Dim i, j As Integer
            Dim IDD As Integer

            If Val(業務ID) > 0 Then

                cn3.Open()

                SQL = "SELECT ID, 業務ID  FROM 業務明細 WHERE プロジェクト番号='" & CBプロジェクト番号.Text & "' AND スタッフ名='" & スタッフ名 & "'"
                cmd = New SqlClient.SqlCommand(SQL, cn3)
                cmd.CommandText = SQL
                reader = cmd.ExecuteReader()
                If reader.Read = True Then
                    IDD = reader.GetValue(0)
                    If IsDBNull(reader.GetValue(1)) Then
                        cn3.Close()

                        cn3.Open()
                        SQL = "UPDATE 業務明細 SET 業務ID=" & 業務ID & " WHERE プロジェクト番号='" & CBプロジェクト番号.Text & "' AND スタッフ名='" & スタッフ名 & "'"

                        SQL_cmd.Connection = cn3
                        SQL_cmd.CommandText = SQL
                        Try
                            SQL_cmd.ExecuteNonQuery()
                        Catch ex As Exception
                            Cursor = System.Windows.Forms.Cursors.Default
                            MessageBox.Show(ex.Message, "エラー")
                        End Try
                    End If
                End If

                cn3.Close()



                cn3.Open()



                SQL = "SELECT プロジェクト番号,スタッフ名,番号,作業範囲,作業単価,作業種別,数量,費用 FROM 業務明細 " & _
                      " WHERE プロジェクト番号='" & CBプロジェクト番号.Text & "' AND スタッフ名='" & スタッフ名 & "' and 業務ID=" & 業務ID & _
                      " ORDER BY 番号"


                cmd = New SqlClient.SqlCommand(SQL, cn3)
                cmd.CommandText = SQL
                reader = cmd.ExecuteReader()



                j = 0
                Do While reader.Read
                    If reader.GetValue(2) = 1 Then
                        If Not IsDBNull(reader.GetValue(3)) Then 作業範囲1.Text = reader.GetValue(3)
                        If Not IsDBNull(reader.GetValue(4)) Then 単価1.Text = reader.GetValue(4)
                        If Not IsDBNull(reader.GetValue(5)) Then 種別1.Text = reader.GetValue(5)
                        If Not IsDBNull(reader.GetValue(6)) Then 数量1.Text = reader.GetValue(6)
                        If Not IsDBNull(reader.GetValue(7)) Then 費用1.Text = reader.GetValue(7)
                    End If


                    If reader.GetValue(2) = 2 Then
                        If Not IsDBNull(reader.GetValue(3)) Then 作業範囲2.Text = reader.GetValue(3)
                        If Not IsDBNull(reader.GetValue(4)) Then 単価2.Text = reader.GetValue(4)
                        If Not IsDBNull(reader.GetValue(5)) Then 種別2.Text = reader.GetValue(5)
                        If Not IsDBNull(reader.GetValue(6)) Then 数量2.Text = reader.GetValue(6)
                        If Not IsDBNull(reader.GetValue(7)) Then 費用2.Text = reader.GetValue(7)
                    End If



                    If reader.GetValue(2) = 3 Then

                        If Not IsDBNull(reader.GetValue(3)) Then 作業範囲3.Text = reader.GetValue(3)
                        If Not IsDBNull(reader.GetValue(4)) Then 単価3.Text = reader.GetValue(4)
                        If Not IsDBNull(reader.GetValue(5)) Then 種別3.Text = reader.GetValue(5)
                        If Not IsDBNull(reader.GetValue(6)) Then 数量3.Text = reader.GetValue(6)
                        If Not IsDBNull(reader.GetValue(7)) Then 費用3.Text = reader.GetValue(7)
                    End If


                    If reader.GetValue(2) = 4 Then

                        If Not IsDBNull(reader.GetValue(3)) Then 作業範囲4.Text = reader.GetValue(3)
                        If Not IsDBNull(reader.GetValue(4)) Then 単価4.Text = reader.GetValue(4)
                        If Not IsDBNull(reader.GetValue(5)) Then 種別4.Text = reader.GetValue(5)
                        If Not IsDBNull(reader.GetValue(6)) Then 数量4.Text = reader.GetValue(6)
                        If Not IsDBNull(reader.GetValue(7)) Then 費用4.Text = reader.GetValue(7)
                    End If



                    If reader.GetValue(2) = 5 Then

                        If Not IsDBNull(reader.GetValue(3)) Then 作業範囲5.Text = reader.GetValue(3)
                        If Not IsDBNull(reader.GetValue(4)) Then 単価5.Text = reader.GetValue(4)
                        If Not IsDBNull(reader.GetValue(5)) Then 種別5.Text = reader.GetValue(5)
                        If Not IsDBNull(reader.GetValue(6)) Then 数量5.Text = reader.GetValue(6)
                        If Not IsDBNull(reader.GetValue(7)) Then 費用5.Text = reader.GetValue(7)
                    End If



                    If reader.GetValue(2) = 6 Then

                        If Not IsDBNull(reader.GetValue(3)) Then 作業範囲6.Text = reader.GetValue(3)
                        If Not IsDBNull(reader.GetValue(4)) Then 単価6.Text = reader.GetValue(4)
                        If Not IsDBNull(reader.GetValue(5)) Then 種別6.Text = reader.GetValue(5)
                        If Not IsDBNull(reader.GetValue(6)) Then 数量6.Text = reader.GetValue(6)
                        If Not IsDBNull(reader.GetValue(7)) Then 費用6.Text = reader.GetValue(7)
                    End If



                Loop
                reader.Close()
                cn3.Close()

            End If


        End If
      
    End Sub

    '===============================================================================
    '
    '   発注書印刷
    '
    '===============================================================================
    Private Sub 発注書印刷_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B発注書印刷.Click
        dView業務管理X(row業務管理)("発行日") = Format(Today, "yyyy/M/d")
        '===============================================================================
        '    Workファイルコピーして作成
        '===============================================================================
        Dim TempFile As String = "Tmp発注書.xls"
        Dim 文字列 As String
        Dim 納品日 As Date
        Dim LIN As Integer


        ''Dim WorkFile As String =ccs+ "\" + TempFile


        Dim WorkFile As String = ccS + "\" + TempFile

        Call ExcelDel()

        ''Kill(WorkFile)

        If System.IO.File.Exists(WorkFile) Then System.IO.File.Delete(WorkFile)
        System.IO.File.Copy(BaseDir + "Template\" + TempFile, WorkFile)
        xlapp = CreateObject("Excel.Application")
        xlapp.DisplayAlerts = False
        xlbook = xlapp.Workbooks.Open(WorkFile)
        xlsheet = xlbook.Sheets(1)
        '===============================================================================
        '    発注書作成
        '===============================================================================
        LIN = 1


        xlsheet.Cells(1 + LIN, 7) = ""
        文字列 = T作業開始日.Text

        xlsheet.Cells(2 + LIN, 7) = 文字列 ''Today
        xlsheet.Cells(4 + LIN, 2) = Lスタッフ名.Text + "  様"
        xlsheet.Cells(13 + LIN, 3) = CBプロジェクト番号.Text
        xlsheet.Cells(14 + LIN, 3) = L顧客名.Text
        xlsheet.Cells(15 + LIN, 3) = プロジェクト名表示.Text

        xlsheet.Cells(16 + LIN, 3) = CB業務内容.Text


        xlsheet.Cells(17 + LIN, 3) = 作業範囲1.Text
        xlsheet.Cells(18 + LIN, 3) = 作業範囲2.Text
        xlsheet.Cells(19 + LIN, 3) = 作業範囲3.Text
        xlsheet.Cells(20 + LIN, 3) = 作業範囲4.Text
        xlsheet.Cells(21 + LIN, 3) = 作業範囲5.Text
        ''      xlsheet.Cells(22, 3) = 作業範囲6.Text


        xlsheet.Cells(22 + LIN, 3) = CB指示.Text

        xlsheet.Cells(23 + LIN, 3) = CB指示2.Text

        '====================================================
        '  作業に関する指示
        '====================================================

        xlsheet.Cells(24 + LIN, 3) = T費用コース1.Text & " " & T補足1.Text
        xlsheet.Cells(25 + LIN, 3) = T費用コース2.Text & " " & T補足2.Text



        If Trim(T納品期限.Text) <> "" Then
            納品日 = T納品期限.Text
            xlsheet.Cells(27 + LIN, 3) = Format(納品日, "yyyy年M月d日") + " " + T補足.Text

        End If

        '===============================================================================

        xlsheet.Cells(28 + LIN, 3) = CB納品方法.Text
        xlsheet.Cells(29 + LIN, 3) = CB納品方法1.Text


        xlsheet.Cells(30 + LIN, 3) = CB納品先.Text

        If CB納品方法.Text.IndexOf("東京本社") > -1 Or CB納品方法1.Text.IndexOf("東京本社") > -1 Then
            xlsheet.Cells(30 + LIN, 3) = "〒160-0023　東京都新宿区西新宿3-2-4 JRE西新宿テラス5階"
            xlsheet.Cells(31 + LIN, 3) = "（株）アールピーエム　TEL 03-5325-5800"
        End If
        If CB納品方法.Text.IndexOf("大阪事務所") > -1 Or CB納品方法1.Text.IndexOf("大阪事務所") > -1 Then
            xlsheet.Cells(30 + LIN, 3) = "〒541-0046　大阪市中央区平野町3-1-9アメニティ淀屋橋5F"

            xlsheet.Cells(30 + LIN, 3) = "〒541-0046  大阪市中央区平野町3-1-8 プロスパー平野町ビル903"
            xlsheet.Cells(31 + LIN, 3) = "（株）トライアングル　TEL 06-6232-1071"
        End If



        On Error Resume Next
        dView社員 = New DataView(dTbl社員, "氏名 ='" + 担当者 + "'", "", DataViewRowState.CurrentRows)
        xlsheet.Cells(32 + LIN, 3) = 担当者 + " ： " + dView社員(0)("メールアドレス")
        On Error GoTo 0
        '===============================================================================
        '    発注書表示
        '===============================================================================
        xlapp.Visible = True
    End Sub

    '===============================================================================
    '
    '   空情報表示
    '
    '===============================================================================
    Private Sub 空情報表示()


        dAdpMST = New SqlClient.SqlDataAdapter("SELECT 氏名,ふりがな,作成,翻訳,QC,翻訳QC,レビュー,コンサルタント From MSTスタッフ", cn)
        dTblMST = New DataTable
        cn.Open()
        dAdpMST.Fill(dTblMST)
        cn.Close()
        If R作成.Checked = True Then dViewMST = New DataView(dTblMST, "作成='1'", "ふりがな ASC", DataViewRowState.CurrentRows)
        If R翻訳.Checked = True Then dViewMST = New DataView(dTblMST, "翻訳='1'", "ふりがな ASC", DataViewRowState.CurrentRows)
        If R翻訳QC.Checked = True Then dViewMST = New DataView(dTblMST, "翻訳QC='1'", "ふりがな ASC", DataViewRowState.CurrentRows)
        If RQC.Checked = True Then dViewMST = New DataView(dTblMST, "QC='1'", "ふりがな ASC", DataViewRowState.CurrentRows)
        If Rレビュー.Checked = True Then dViewMST = New DataView(dTblMST, "レビュー='1'", "ふりがな ASC", DataViewRowState.CurrentRows)
        If Rコンサルタント.Checked = True Then dViewMST = New DataView(dTblMST, "コンサルタント='1'", "ふりがな ASC", DataViewRowState.CurrentRows)
        If R作成.Checked = True Then dViewMST = New DataView(dTblMST, "作成='1'", "", DataViewRowState.CurrentRows)
        '========================================
        '   空情報表ヘッダー作成
        '========================================
        dTbl空情報 = New DataTable
        dTbl空情報.Dispose()
        dTbl空情報.Columns.Clear()


        dTbl空情報.Columns.Add("スタッフ名")
        dTbl空情報.Columns.Add("プロジェクト")
        dTbl空情報.Columns.Add("業務内容")
        Dim dd, mm As String
        Dim dateP(91) As Date
        Dim datex As Date = DateTimePicker1.Value
        dd = Format(datex, "yyyy/M/d")
        datex = dd
        For Me.col = 1 To 90
            dateP(Me.col) = datex
            mm = Format(datex, "MM")
            dd = Format(datex, "dd")
            If 初回 = True Then
                dTbl空情報.Columns.Add()
            End If
            dTbl空情報.Columns(Me.col + 2).ColumnName = (mm + " " + dd)
            datex = datex.AddDays(1)
        Next


        If 初回 = True Then
            '' 初回 = False
        End If

        '========================================
        '   発注表（業務管理）
        '========================================
        dAdp発注表 = New SqlClient.SqlDataAdapter("SELECT スタッフ名,プロジェクト番号,業務内容,発行日,開始予定,終了予定 From 業務管理", cn)
        dTbl発注表 = New DataTable
        cn.Open()
        dAdp発注表.Fill(dTbl発注表)
        cn.Close()
        dView発注表 = New DataView(dTbl発注表, "", "", DataViewRowState.CurrentRows)
        '===============================================================================
        '    発注済業務表示
        '===============================================================================
        Dim rowスタッフ, row1 As Integer
        Dim 開始日, 最期日 As Date
        Dim date1, date2 As String
        Dim スタッフ名 As String
        Dim 個別条件 As String
        開始日 = DateTimePicker1.Value
        最期日 = 開始日.AddDays(90)
        date1 = Format(開始日, "yyyy/M/d")
        date2 = Format(最期日, "yyyy/M/d")

        条件 = "開始予定<='" + Format(最期日, "yyyy/M/d") + "' and 終了予定>='" + Format(開始日, "yyyy/M/d") + "'"
        For rowスタッフ = 0 To dViewMST.Count - 1
            '===============================================================================
            '    スタッフ毎表示
            '===============================================================================
            スタッフ名 = dViewMST(rowスタッフ)("氏名")
            個別条件 = "スタッフ名='" + スタッフ名 + "' and " + 条件 + " and 業務内容<>'全体'"
            dView発注表 = New DataView(dTbl発注表, 個別条件, "", DataViewRowState.CurrentRows)
            '========================================
            '   仕事の無いスタッフの表示
            '========================================
            If dView発注表.Count = 0 Then
                dTbl空情報.Rows.Add()
                row1 = dTbl空情報.Rows.Count - 1
                dTbl空情報.Rows(row1)("スタッフ名") = スタッフ名
                dTbl空情報.Rows(row1)("業務内容") = "無し"
            End If
            '========================================
            '   仕事の或るスタッフの表示
            '========================================
            For Me.row = 0 To dView発注表.Count - 1
                dTbl空情報.Rows.Add()
                row1 = dTbl空情報.Rows.Count - 1
                dTbl空情報.Rows(row1)("スタッフ名") = スタッフ名
                dTbl空情報.Rows(row1)("プロジェクト") = dView発注表(Me.row)("プロジェクト番号")
                dTbl空情報.Rows(row1)("業務内容") = dView発注表(Me.row)("業務内容")
                For Me.col = 2 To dTbl空情報.Columns.Count - 1
                    If dView発注表(Me.row)("開始予定") <= dateP(Me.col - 1) And dView発注表(Me.row)("終了予定") >= dateP(Me.col - 1) Then
                        dTbl空情報.Rows(row1)(Me.col + 1) = "○"
                    End If
                Next
            Next
        Next
        '========================================
        '   空情報表示
        '========================================
        CB業務内容.Text = ""

        dView空情報 = New DataView(dTbl空情報, "業務内容 <> '全体'", "", DataViewRowState.CurrentRows)


        Dgv空情報.DataSource = dView発注表
        Dgv空情報.DataSource = dView空情報



        For i = 0 To dView空情報.Count - 1
            Dgv空情報.Rows(i).Height = 16
        Next

        Dgv空情報.Columns("スタッフ名").Width = 80
        Dgv空情報.Columns("プロジェクト").Width = 70
        Dgv空情報.Columns("業務内容").Width = 80
        For Me.col = 1 To 90
            Dgv空情報.Columns(Me.col + 2).Width = 20
            dd = dTbl空情報.Columns(Me.col).ColumnName
            dd = Microsoft.VisualBasic.Right(dd, 2)
            If dd = "01" Then Dgv空情報.Columns(Me.col).DefaultCellStyle.BackColor = Color.LightCoral
        Next
        Dgv空情報.Columns("スタッフ名").DefaultCellStyle.BackColor = Color.Yellow
        Dgv空情報.Columns("プロジェクト").DefaultCellStyle.BackColor = Color.Honeydew
        Dgv空情報.Columns("業務内容").DefaultCellStyle.BackColor = Color.LightGray
        Dgv空情報.Refresh()
    End Sub

    '===============================================================================
    '
    '   表示資格の変更
    '
    '===============================================================================
    Private Sub R資格変更_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles R作成.CheckedChanged, R翻訳.CheckedChanged, RQC.CheckedChanged, R翻訳QC.CheckedChanged, Rレビュー.CheckedChanged, Rコンサルタント.CheckedChanged
        If skip = True Then Exit Sub
        If sender.checked = True Then Call 空情報表示()
    End Sub

    '===============================================================================
    '
    '   対象期間の変更
    '
    '===============================================================================
    Private Sub DateTimePicker1_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DateTimePicker1.ValueChanged
        If skip = True Then Exit Sub
        Call 空情報表示()
    End Sub
    '===============================================================================
    '
    '   ＥＸＣＥＬへの出力
    '
    '===============================================================================
    Private Sub EXCEL出力_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EXCEL出力.Click
        '===============================================================================
        '    発注状況をコピー
        '========================================================================
        Dim TempFile As String = "Tmp発注状況.xls"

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
        '    ヘッダー作成
        '===============================================================================
        Dim DD As String = ""
        Dim D1 As String = ""
        Dim D2 As String = ""
        Dim RangeEX As String
        Dim AA, A1, A2, A3, A4, CC(100) As String
        A1 = "A/B/C/D/E/F/G/H/I/J/k/L/M/N/O/P/Q/R/S/T/U/U/V/W/X/Y/Z"
        A2 = "AA/AB/AC/AD/AE/AF/AG/AH/AI/AJ/Ak/AL/AM/AN/AO/AP/AQ/AR/AS/AT/AU/AU/AV/AW/AX/AY/AZ"
        A3 = "BA/BB/BC/BD/BE/BF/BG/BH/BI/BJ/Bk/BL/BM/BN/BO/BP/BQ/BR/BS/BT/BU/BU/BV/BW/BX/BY/BZ"
        A4 = "CA/CB/CC/CD/CE/CF/CG/CH/CI/CJ/Ck/CL/CM/CN/CO/CP/CQ/CR/CS/CT/CU/CU/CV/CW/CX/CY/CZ"
        AA = A1 + A2 + A3 + A4
        CC = AA.Split("/")
        xlsheet.columns(4).copy()
        xlsheet.Cells(1, 1) = "スタッフ発注状況"
        xlsheet.Cells(3, 2) = "【 " + DateTimePicker1.Text + " 】"
        For Me.col = 3 To dTbl空情報.Columns.Count - 2
            DD = dTbl空情報.Columns(Me.col).ColumnName
            D1 = Microsoft.VisualBasic.Right(DD, 1)
            D2 = Microsoft.VisualBasic.Right(DD, 2)
            If D2 = "01" Then xlsheet.Cells(2, Me.col + 1) = Str(Val(Mid(DD, 1, 2))) + "月"
            DD = dTbl空情報.Columns(Me.col).ColumnName
            D1 = Microsoft.VisualBasic.Right(DD, 1)
            xlsheet.Cells(3, Me.col + 1) = Microsoft.VisualBasic.Left(D2, 1)
            xlsheet.Cells(4, Me.col + 1) = D1
        Next
        '===============================================================================
        '    データ表示
        '===============================================================================
        xlsheet.rows(5).copy()
        ProgressBar1.Visible = True
        ProgressBar1.Maximum = dView空情報.Count - 1
        For Me.row = 0 To dView空情報.Count - 1
            ProgressBar1.Value = Me.row
            '===============================================================================
            '    ペイスト
            '===============================================================================
            RangeEX = "A" + Trim(Str(Me.row + 6)) + ":B" + Trim(Str(Me.row + 6))
            With xlsheet
                .Activate()
                .Range(RangeEX).Select()
                .Paste()
            End With
            '===============================================================================
            '    データ格納
            '===============================================================================
            For Me.col = 0 To dTbl空情報.Columns.Count - 1
                DD = ""
                If Not IsDBNull(dView空情報(Me.row)(Me.col)) Then DD = dView空情報(Me.row)(Me.col)
                If DD = "○" Then DD = "@"
                xlsheet.Cells(Me.row + 5, Me.col + 1) = DD
            Next
        Next
        ProgressBar1.Visible = False
        '===============================================================================
        '    最終行クリア
        '===============================================================================
        For Me.col = 0 To dTbl空情報.Columns.Count - 1
            xlsheet.Cells(Me.row + 5, Me.col + 1) = ""
        Next
        '===============================================================================
        '    見積書表示
        '===============================================================================
        xlapp.Visible = True
    End Sub

    Private Sub 戻り_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 戻り.Click
        Call 空情報表示()
        
        Panel2.Visible = False
        Panel1.Visible = True
    End Sub
    '===============================================================================
    '
    '   削除一の指定
    '
    '===============================================================================
    Private Sub 削除_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 削除.Click
        If Dgv業務管理.ForeColor <> Color.Red Then
            Dgv業務管理.ForeColor = Color.Red
            L_削除.Visible = True
        Else
            Dgv業務管理.ForeColor = Color.Black
            L_削除.Visible = False
        End If
    End Sub
    '===============================================================================
    '
    '   業務発注ダブルクリック
    '
    '===============================================================================
    Private Sub Dgv業務管理_CellDoubleClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv業務管理.CellDoubleClick
        row = e.RowIndex


        If Dgv業務管理.ForeColor <> Color.Red Then
            Exit Sub
        End If

        If L_削除.Visible = False Then Exit Sub
        If e.RowIndex < 0 Then Exit Sub
        Dim D

      
        ans = MsgBox(dView業務管理(row)("スタッフ名") & "(" & dView業務管理(row)("ID") & ")" & "を削除してもよいですね", MsgBoxStyle.OkCancel, "")






        If ans = 1 Then



            If Val(業務ID) = 0 Then
                Dim reader As SqlClient.SqlDataReader
                Dim SQL As String
                Dim cmd As SqlClient.SqlCommand

                System.Data.SqlClient.SqlConnection.ClearPool(cn)
                cn.Open()
                SQL = "SELECT ID FROM 業務管理 " & _
                      "WHERE 業務内容='" & CB業務内容.Text & "' AND 見積書番号='" & 見積書番号 & "' and プロジェクト番号='" & CBプロジェクト番号.Text & "' AND スタッフ名='" & スタッフ名 & "'"


                cmd = New SqlClient.SqlCommand(Sql, cn)
                cmd.CommandText = Sql
                reader = cmd.ExecuteReader()
                If reader.Read Then
                    ''      ans = MsgBox("業務管理テーブルに登録されています。", 0, "確認")
                    業務ID = reader.GetValue(0)

                End If
                reader.Close()
                cmd.Dispose()
                cn.Close()



            End If


            If 業務ID <> Nothing Then


                ans = MsgBox(スタッフ名 + "(" & 業務ID & ")" + "を削除してもよいですね", MsgBoxStyle.OkCancel, "")


                Dim delT業務管理 As Object
                Dim del_dAdp業務管理 As Object

                delT業務管理 = New DataTable
                del_dAdp業務管理 = New SqlClient.SqlDataAdapter("DELETE From 業務管理 WHERE プロジェクト番号='" + プロジェクト番号 + "' and スタッフ名='" + スタッフ名 + "' and ID=" + 業務ID, cn)

                del_dAdp業務管理.Fill(delT業務管理)

                cn.Open()
                Try
                    del_dAdp業務管理.Update(delT業務管理)
                Catch ex As Exception
                    cn.Close()
                    MsgBox(ErrorToString)

                End Try
                cn.Close()



                delT業務管理 = New DataTable
                del_dAdp業務管理 = New SqlClient.SqlDataAdapter("DELETE From 業務明細 WHERE プロジェクト番号='" + プロジェクト番号 + "' and スタッフ名='" + スタッフ名 + "' and 業務ID=" + 業務ID, cn)

                del_dAdp業務管理.Fill(delT業務管理)

                cn.Open()
                Try
                    del_dAdp業務管理.Update(delT業務管理)
                Catch ex As Exception
                    cn.Close()
                    MsgBox(ErrorToString)

                End Try
                cn.Close()



            End If

        End If



        Call 業務管理表作成()
        Call 空情報表示()




        Panel2.Visible = False
        Panel1.Visible = True


        row業務管理 = Dgv業務管理.RowCount - 1 ''2013/03/01


        Dim 文字列 As String

        '===============================================================================
        '    業務管理設定
        '===============================================================================
        Lスタッフ名.Text = ""
        CB業務内容.Text = ""
        CB指示.Text = ""
        CB納品方法.Text = ""
        CB納品先.Text = ""
        T支払金額.Text = ""
        T作業開始日.Text = Today
        T終了予定.Text = Today
        T支払日.Text = Today
        T費用連絡日選択.Text = ""
        T費用連絡日.Text = ""



        作業範囲1.Text = ""
        作業範囲2.Text = ""
        作業範囲3.Text = ""
        作業範囲4.Text = ""
        作業範囲5.Text = ""
        作業範囲6.Text = ""
        単価1.Text = ""
        単価2.Text = ""
        単価3.Text = ""
        単価4.Text = ""
        単価5.Text = ""
        単価6.Text = ""
        種別1.Text = ""
        種別2.Text = ""
        種別3.Text = ""
        種別4.Text = ""
        種別5.Text = ""
        種別6.Text = ""
        数量1.Text = ""
        数量2.Text = ""
        数量3.Text = ""
        数量4.Text = ""
        数量5.Text = ""
        数量6.Text = ""
        費用1.Text = ""
        費用2.Text = ""
        費用3.Text = ""
        費用4.Text = ""
        費用5.Text = ""
        費用6.Text = ""

        gyoumu.Checked = False
        支払管理反映.Checked = True
        連絡済支払予定月選択.Text = ""


        Dgv業務管理.ForeColor = Color.Black
        L_削除.Visible = False



    End Sub



    Private Sub 拡大_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 拡大.Click
        Me.Height = HG
        Me.Width = WG
        Panel1.Height = HP
        Panel1.Width = WP

        Panel1.Top = PT
        Panel1.Height = HP + (PTorg - PT)
        Dgv空情報.Height = Panel1.Height - 39

        Label21.Visible = False
    End Sub

    Private Sub 縮小_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 縮小.Click
        Me.Height = HGorg
        Me.Width = WGorg
        Panel1.Height = HPorg
        Panel1.Width = WPorg

        Panel1.Top = PTorg
        Dgv空情報.Height = Panel1.Height - 39
        Label21.Visible = True
    End Sub


    Private Sub Dgv空情報_Sorted(ByVal sender As Object, ByVal e As System.EventArgs) Handles Dgv空情報.Sorted
        For i = 0 To dView空情報.Count - 1
            Dgv空情報.Rows(i).Height = 16
        Next
    End Sub

    Private Sub T終了予定_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles T終了予定.ValueChanged
        T納品期限.Text = T終了予定.Text
    End Sub



    Private Sub T費用連絡日選択_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles T費用連絡日選択.ValueChanged
        If 初期化中 = False Then
            T費用連絡日.Text = T費用連絡日選択.Text
            修正 = True
        End If

    End Sub

    Private Sub T費用連絡日_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles T費用連絡日.KeyPress
        修正 = True
    End Sub


    Private Sub 種別1_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles 種別1.MouseDoubleClick
        選択項目 = 2

        選択行 = 1


        selectdat.Items.Clear()
        selectdat.Items.Add("/Word")
        selectdat.Items.Add("/字")
        selectdat.Items.Add("/時間")
        selectdat.Items.Add("/page")
        selectdat.Items.Add("/件")
        selectdat.Items.Add("")

        Me.selectdat.Left = 種別1.Location.X
        Me.selectdat.Top = 種別1.Location.Y
        Me.selectdat.Width = 種別1.Width
        selectdat.Visible = True

    End Sub
    Private Sub 種別2_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles 種別2.MouseDoubleClick
        選択項目 = 2
 
        選択行 = 2
        selectdat.Items.Clear()
        selectdat.Items.Add("/Word")
        selectdat.Items.Add("/字")
        selectdat.Items.Add("/時間")
        selectdat.Items.Add("/page")
        selectdat.Items.Add("/件")
        selectdat.Items.Add("")

        Me.selectdat.Left = 種別2.Location.X
        Me.selectdat.Top = 種別2.Location.Y
        Me.selectdat.Width = 種別2.Width
        selectdat.Visible = True

    End Sub

    Private Sub 種別3_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles 種別3.MouseDoubleClick
        選択項目 = 2


        選択行 = 3
        selectdat.Items.Clear()
        selectdat.Items.Add("/Word")
        selectdat.Items.Add("/字")
        selectdat.Items.Add("/時間")
        selectdat.Items.Add("/page")
        selectdat.Items.Add("/件")
        selectdat.Items.Add("")

        Me.selectdat.Left = 種別3.Location.X
        Me.selectdat.Top = 種別3.Location.Y
        Me.selectdat.Width = 種別3.Width
        selectdat.Visible = True

    End Sub

    Private Sub 種別4_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles 種別4.MouseDoubleClick
        選択項目 = 2


        選択行 = 4
        selectdat.Items.Clear()
        selectdat.Items.Add("/Word")
        selectdat.Items.Add("/字")
        selectdat.Items.Add("/時間")
        selectdat.Items.Add("/page")
        selectdat.Items.Add("/件")
        selectdat.Items.Add("")

        Me.selectdat.Left = 種別4.Location.X
        Me.selectdat.Top = 種別4.Location.Y
        Me.selectdat.Width = 種別4.Width
        selectdat.Visible = True

    End Sub

    Private Sub 種別5_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles 種別5.MouseDoubleClick
        選択項目 = 2


        選択行 = 5
        selectdat.Items.Clear()
        selectdat.Items.Add("/Word")
        selectdat.Items.Add("/字")
        selectdat.Items.Add("/時間")
        selectdat.Items.Add("/page")
        selectdat.Items.Add("/件")
        selectdat.Items.Add("")

        Me.selectdat.Left = 種別5.Location.X
        Me.selectdat.Top = 種別5.Location.Y
        Me.selectdat.Width = 種別5.Width
        selectdat.Visible = True

    End Sub

    Private Sub 種別6_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles 種別6.MouseDoubleClick
        選択項目 = 2
 
        選択行 = 6
        selectdat.Items.Clear()
        selectdat.Items.Add("/Word")
        selectdat.Items.Add("/字")
        selectdat.Items.Add("/時間")
        selectdat.Items.Add("/page")
        selectdat.Items.Add("/件")
        selectdat.Items.Add("")
        Me.selectdat.Left = 種別6.Location.X
        Me.selectdat.Top = 種別6.Location.Y
        Me.selectdat.Width = 種別6.Width
        selectdat.Visible = True

    End Sub

    Private Sub COPY_Click(sender As Object, e As EventArgs) Handles COPY.Click
        For I = 1 To 50
            DCP(I) = ""
        Next

        DCP(1) = Lスタッフ名.Text
        DCP(2) = selectdat.Text
        DCP(3) = CB業務内容.Text


        DCP(4) = 作業範囲1.Text
        DCP(5) = 単価1.Text
        DCP(6) = 種別1.Text
        DCP(7) = 数量1.Text
        DCP(8) = 費用1.Text

        DCP(9) = 作業範囲2.Text
        DCP(10) = 単価2.Text
        DCP(11) = 種別2.Text
        DCP(12) = 数量2.Text
        DCP(13) = 費用2.Text
        DCP(14) = 作業範囲3.Text
        DCP(15) = 単価3.Text
        DCP(16) = 種別3.Text
        DCP(17) = 数量3.Text
        DCP(18) = 費用3.Text
        DCP(19) = 作業範囲4.Text
        DCP(20) = 単価4.Text
        DCP(21) = 種別4.Text
        DCP(22) = 数量4.Text
        DCP(23) = 費用4.Text
        DCP(24) = 作業範囲5.Text
        DCP(25) = 単価5.Text
        DCP(26) = 種別5.Text
        DCP(27) = 数量5.Text
        DCP(28) = 費用5.Text


        DCP(29) = CB指示.Text
        DCP(30) = CB指示2.Text
        DCP(31) = T費用コース1.Text
        DCP(32) = T補足1.Text
        DCP(33) = T費用コース2.Text
        DCP(34) = T補足2.Text
        DCP(35) = T作業開始日.Text
        DCP(36) = T終了予定.Text
        DCP(37) = CB納品方法.Text
        DCP(38) = CB納品方法1.Text
        DCP(39) = CB納品先.Text
        DCP(40) = T納品期限.Text
        DCP(41) = T補足.Text








    End Sub

    Private Sub CB納品方法1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CB納品方法1.SelectedIndexChanged

    End Sub

    Private Sub paste_Click(sender As Object, e As EventArgs) Handles paste.Click

        ''        Lスタッフ名.Text = DCP(1)

        selectdat.Text = DCP(2)
        CB業務内容.Text = DCP(3)

        作業範囲1.Text = DCP(4)
        単価1.Text = DCP(5)
        種別1.Text = DCP(6)
        ''        数量1.Text = DCP(7)
        ''        費用1.Text = DCP(8)


        作業範囲2.Text = DCP(9)
        単価2.Text = DCP(10)
        種別2.Text = DCP(11)
        ''        数量2.Text = DCP(12)
        ''       費用2.Text = DCP(13)



        作業範囲3.Text = DCP(14)
        単価3.Text = DCP(15)
        種別3.Text = DCP(16)
        ''        数量3.Text = DCP(17)
        ''        費用3.Text = DCP(18)


        作業範囲4.Text = DCP(19)
        単価4.Text = DCP(20)
        種別4.Text = DCP(21)
        ''     数量4.Text = DCP(22)
        ''   費用4.Text = DCP(23)


        作業範囲5.Text = DCP(24)
        単価5.Text = DCP(25)
        種別5.Text = DCP(26)
        ''        数量5.Text = DCP(27)
        ''       費用5.Text = DCP(28)


        CB指示.Text = DCP(29)
        CB指示2.Text = DCP(30)
        T費用コース1.Text = DCP(31)
        T補足1.Text = DCP(32)
        T費用コース2.Text = DCP(33)
        T補足2.Text = DCP(34)
        T作業開始日.Text = DCP(35)
        T終了予定.Text = DCP(36)
        CB納品方法.Text = DCP(37)
        CB納品方法1.Text = DCP(38)
        CB納品先.Text = DCP(39)
        T納品期限.Text = DCP(40)
        T補足.Text = DCP(41)



    End Sub

    Private Sub CB指示_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CB指示.SelectedIndexChanged

    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Panel2.Paint

    End Sub

    Private Sub 単価1_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles 単価1.MouseDoubleClick
        選択行 = 1
        選択項目 = 1

        selectdat.Items.Clear()


        selectdat.Items.Add("16")
        selectdat.Items.Add("4")
        selectdat.Items.Add("6")
        selectdat.Items.Add("1.5")
        selectdat.Items.Add("4000")
        selectdat.Items.Add("1000")
        selectdat.Items.Add("2500")
        selectdat.Items.Add("7500")

        selectdat.Items.Add("")
        Me.selectdat.Left = 単価1.Location.X
        Me.selectdat.Top = 単価1.Location.Y
        Me.selectdat.Width = 単価1.Width
        selectdat.Visible = True


    End Sub
    Private Sub 単価2_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles 単価2.MouseDoubleClick

        選択行 = 2
        選択項目 = 1


        selectdat.Items.Clear()

        selectdat.Items.Add("16")
        selectdat.Items.Add("4")
        selectdat.Items.Add("6")
        selectdat.Items.Add("1.5")
        selectdat.Items.Add("4000")
        selectdat.Items.Add("1000")
        selectdat.Items.Add("2500")
        selectdat.Items.Add("7500")

        selectdat.Items.Add("")

        Me.selectdat.Left = 単価2.Location.X
        Me.selectdat.Top = 単価2.Location.Y
        Me.selectdat.Width = 単価2.Width
        selectdat.Visible = True

    End Sub
    Private Sub 単価3_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles 単価3.MouseDoubleClick

        選択行 = 3
        選択項目 = 1


        selectdat.Items.Clear()


        selectdat.Items.Add("16")
        selectdat.Items.Add("4")
        selectdat.Items.Add("6")
        selectdat.Items.Add("1.5")
        selectdat.Items.Add("4000")
        selectdat.Items.Add("1000")
        selectdat.Items.Add("2500")
        selectdat.Items.Add("7500")

        selectdat.Items.Add("")
        Me.selectdat.Left = 単価3.Location.X
        Me.selectdat.Top = 単価3.Location.Y
        Me.selectdat.Width = 単価3.Width
        selectdat.Visible = True

    End Sub
    Private Sub 単価4_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles 単価4.MouseDoubleClick
        選択行 = 4
        選択項目 = 1


        selectdat.Items.Clear()


        selectdat.Items.Add("16")
        selectdat.Items.Add("4")
        selectdat.Items.Add("6")
        selectdat.Items.Add("1.5")
        selectdat.Items.Add("4000")
        selectdat.Items.Add("1000")
        selectdat.Items.Add("2500")
        selectdat.Items.Add("7500")

        selectdat.Items.Add("")

        Me.selectdat.Left = 単価4.Location.X
        Me.selectdat.Top = 単価4.Location.Y
        Me.selectdat.Width = 単価4.Width
        selectdat.Visible = True

    End Sub
    Private Sub 単価5_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles 単価5.MouseDoubleClick

        選択行 = 5
        選択項目 = 1


        selectdat.Items.Clear()


        selectdat.Items.Add("16")
        selectdat.Items.Add("4")
        selectdat.Items.Add("6")
        selectdat.Items.Add("1.5")
        selectdat.Items.Add("4000")
        selectdat.Items.Add("1000")
        selectdat.Items.Add("2500")
        selectdat.Items.Add("7500")

        selectdat.Items.Add("")

        Me.selectdat.Left = 単価5.Location.X
        Me.selectdat.Top = 単価5.Location.Y
        Me.selectdat.Width = 単価5.Width
        selectdat.Visible = True

    End Sub
    Private Sub 単価6_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles 単価6.MouseDoubleClick
        選択行 = 6
        選択項目 = 1


        selectdat.Items.Clear()
        selectdat.Items.Add("16")
        selectdat.Items.Add("4")
        selectdat.Items.Add("6")
        selectdat.Items.Add("1.5")
        selectdat.Items.Add("4000")
        selectdat.Items.Add("1000")
        selectdat.Items.Add("2500")
        selectdat.Items.Add("7500")
        selectdat.Items.Add("")

        Me.selectdat.Left = 単価6.Location.X
        Me.selectdat.Top = 単価6.Location.Y


        Me.selectdat.Width = 単価6.Width
        selectdat.Visible = True


    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click

        Dim 計算単価 As Double = 0

        Dim 支払金 As Double = 0
        System.Windows.Forms.Application.DoEvents()
        If 単価1.Text <> "" And 数量1.Text <> "" Then
            計算単価 = CDbl(単価1.Text)
            費用1.Text = Format(計算単価 * Val(数量1.Text), "###,###,##0")
        End If
        System.Windows.Forms.Application.DoEvents()
        If 単価2.Text <> "" And 数量2.Text <> "" Then
            計算単価 = CDbl(単価2.Text)
            費用2.Text = Format(計算単価 * Val(数量2.Text), "###,###,##0")
        End If
        System.Windows.Forms.Application.DoEvents()
        If 単価3.Text <> "" And 数量3.Text <> "" Then
            計算単価 = CDbl(単価3.Text)
            費用3.Text = Format(計算単価 * Val(数量3.Text), "###,###,##0")
        End If
        System.Windows.Forms.Application.DoEvents()
        If 単価4.Text <> "" And 数量4.Text <> "" Then
            計算単価 = CDbl(単価4.Text)
            費用4.Text = Format(計算単価 * Val(数量4.Text), "###,###,##0")
        End If
        System.Windows.Forms.Application.DoEvents()
        If 単価5.Text <> "" And 数量5.Text <> "" Then
            計算単価 = CDbl(単価5.Text)
            費用5.Text = Format(計算単価 * Val(数量5.Text), "###,###,##0")
        End If
        System.Windows.Forms.Application.DoEvents()
        If 単価6.Text <> "" And 数量6.Text <> "" Then
            計算単価 = CDbl(単価6.Text)
            費用6.Text = Format(計算単価 * Val(数量6.Text), "###,###,##0")
        End If
        System.Windows.Forms.Application.DoEvents()

        If 費用1.Text <> "" Then 支払金 = 支払金 + CDbl(費用1.Text)
        If 費用2.Text <> "" Then 支払金 = 支払金 + CDbl(費用2.Text)
        If 費用3.Text <> "" Then 支払金 = 支払金 + CDbl(費用3.Text)
        If 費用4.Text <> "" Then 支払金 = 支払金 + CDbl(費用4.Text)
        If 費用5.Text <> "" Then 支払金 = 支払金 + CDbl(費用5.Text)
        If 費用6.Text <> "" Then 支払金 = 支払金 + CDbl(費用6.Text)
  
        If 支払金 > 0 Then
            T支払金額.Text = Format(支払金, "###,###,##0")
            System.Media.SystemSounds.Asterisk.Play()

        End If
    End Sub

    Private Sub selectdat_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles selectdat.SelectedIndexChanged

        Dim 項目 As String

        項目 = selectdat.Text
        If selectdat.Visible = False Then Exit Sub

        Select Case 選択行
            Case 1
                If 選択項目 = 1 Then
                    単価1.Text = 項目
                    selectdat.Visible = False

                End If
                If 選択項目 = 2 Then
                    種別1.Text = 項目
                    selectdat.Visible = False
                End If

            Case 2
                If 選択項目 = 1 Then
                    単価2.Text = 項目
                    selectdat.Visible = False
                End If
                If 選択項目 = 2 Then
                    種別2.Text = 項目
                    selectdat.Visible = False
                End If

            Case 3
                If 選択項目 = 1 Then
                    単価3.Text = 項目
                    selectdat.Visible = False
                End If
                If 選択項目 = 2 Then
                    種別3.Text = 項目
                    selectdat.Visible = False
                End If

            Case 4
                If 選択項目 = 1 Then
                    単価4.Text = 項目
                    selectdat.Visible = False
                End If
                If 選択項目 = 2 Then
                    種別4.Text = 項目
                    selectdat.Visible = False
                End If

            Case 5
                If 選択項目 = 1 Then
                    単価5.Text = 項目
                    selectdat.Visible = False
                End If
                If 選択項目 = 2 Then
                    種別5.Text = 項目
                    selectdat.Visible = False
                End If

            Case 6
                If 選択項目 = 1 Then
                    単価6.Text = 項目
                    selectdat.Visible = False
                End If
                If 選択項目 = 2 Then
                    種別6.Text = 項目
                    selectdat.Visible = False
                End If
        End Select

        selectdat.Text = ""


    End Sub


    Private Sub Dgv業務管理_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv業務管理.CellContentClick

    End Sub

    Private Sub Label37_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label37.Click

    End Sub
End Class