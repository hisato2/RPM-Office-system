Public Class 費用支払管理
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
    Private HG, WG, HP, WP, PT As Integer
    Private HGorg, WGorg, HPorg, WPorg, PTorg As Integer

    '===============================================================================
    '
    '   業務管理発注
    '
    '===============================================================================
    Private Sub 業務業務管理登録_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor


        '===============================================================================
        '    画面初期値
        '===============================================================================
        HGorg = 768
        WGorg = 1024
        HG = System.Windows.Forms.Screen.GetBounds(Me).Height
        WG = System.Windows.Forms.Screen.GetBounds(Me).Width
        HP = HPorg + (HG - HGorg)
        WP = WPorg + (WG - WGorg)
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

        '=====================================c==========================================
        '    業務管理表作成
        '===============================================================================
        Call 業務管理表作成()

        '===============================================================================
        '    空き情報表示
        '===============================================================================

        skip = False

        Me.Cursor = System.Windows.Forms.Cursors.Default
    End Sub

    '===============================================================================
    '
    '   業務管理表作成
    '
    '===============================================================================
    Private Sub 業務管理表作成()
        '===============================================================================
        '    業務管理表作成
        '===============================================================================
        dTbl業務管理 = New DataTable

        '''  dAdp業務管理 = New SqlClient.SqlDataAdapter("SELECT 見積書番号,スタッフ名,業務内容,文書の種類,開始予定,終了予定,支払金額,連絡,支払予定日,納品期限,補足,備考,作業に関する指示,プロジェクト名,指示2,指示3,開始実績,納品方法1,納品方法2,納品方法その他,その他1,その他2,その他3,id,発行日,プロジェクト番号,支払管理,お支払予定月,発注書確認 From 業務管理", cn)
        ''   dAdp業務管理 = New SqlClient.SqlDataAdapter("SELECT 見積書番号,スタッフ名,業務内容,支払金額,支払予定日,連絡,発注書確認 From 業務管理", cn)
        dAdp業務管理 = New SqlClient.SqlDataAdapter("SELECT 見積書番号,スタッフ名,業務内容,文書の種類,開始予定,終了予定,支払金額,連絡,支払予定日,納品期限,補足,備考,作業に関する指示,プロジェクト名,指示2,指示3,開始実績,納品方法1,納品方法2,納品方法その他,その他1,その他2,その他3,id,発行日,プロジェクト番号,支払管理,お支払予定月,発注書確認,費用コース1,費用コース2,費用コース補足1,費用コース補足2 From 業務管理 WHERE 業務内容<>'全体'", cn)

        ''dAdp業務管理 = New SqlClient.SqlDataAdapter("SELECT * From 業務管理 WHERE  業務内容<>'全体'", cn)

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
        Dgv業務管理.Columns("支払金額").Visible = True
        Dgv業務管理.Columns("支払予定日").Visible = True
        Dgv業務管理.Columns("連絡").Visible = True
        Dgv業務管理.Columns("発注書確認").Visible = True


        Dgv業務管理.Columns("スタッフ名").Width = 80
        Dgv業務管理.Columns("業務内容").Width = 200
        Dgv業務管理.Columns("支払金額").Width = 80
        Dgv業務管理.Columns("支払金額").DefaultCellStyle.Format = "#,##0"

        Dgv業務管理.Columns("支払予定日").Width = 80
        Dgv業務管理.Columns("支払予定日").DefaultCellStyle.Format = "yyyy/M"


        Dgv業務管理.Columns("連絡").Width = 80
        Dgv業務管理.Columns("連絡").HeaderText = "費用連絡日"
        Dgv業務管理.Columns("連絡").DefaultCellStyle.Format = "yyyy/M/d"



        For Me.col = 0 To dTbl業務管理.Columns.Count - 1
            Dgv業務管理.Columns(Me.col).DefaultCellStyle.BackColor = Color.LightGray
            Dgv業務管理.Columns(Me.col).ReadOnly = True
        Next

        Dgv業務管理.Columns("スタッフ名").DefaultCellStyle.BackColor = Color.Yellow
        Dgv業務管理.Columns("支払金額").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv業務管理.Columns("支払予定日").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight



        Dim Path As String = BaseDir + "Work\業務管理2.txt"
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
                ''      On Error Resume Next

                Dgv業務管理.Columns("見積書番号").Width = Val(Width(0))
                Dgv業務管理.Columns("スタッフ名").Width = Val(Width(1))
                Dgv業務管理.Columns("業務内容").Width = Val(Width(2))
                Dgv業務管理.Columns("支払金額").Width = Val(Width(3))
                Dgv業務管理.Columns("支払予定日").Width = Val(Width(4))
                Dgv業務管理.Columns("連絡").Width = Val(Width(5))
                Dgv業務管理.Columns("発注書確認").Width = Val(Width(6))
             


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

        Dim Path As String = BaseDir + "Work\業務管理2.txt"
        Dim TextFile As IO.StreamWriter
        Dim text As String = ""

        Dgv業務管理.Columns("見積書番号").Visible = False
        Dgv業務管理.Columns("スタッフ名").Visible = True
        Dgv業務管理.Columns("業務内容").Visible = True
        Dgv業務管理.Columns("支払金額").Visible = True
        Dgv業務管理.Columns("支払予定日").Visible = False
        Dgv業務管理.Columns("連絡").Visible = False
        Dgv業務管理.Columns("発注書確認").Visible = False





        text = text + Str(Dgv業務管理.Columns("見積書番号").Width) + ","
        text = text + Str(Dgv業務管理.Columns("スタッフ名").Width) + ","
        text = text + Str(Dgv業務管理.Columns("業務内容").Width) + ","
        text = text + Str(Dgv業務管理.Columns("支払金額").Width) + ","
        text = text + Str(Dgv業務管理.Columns("支払予定日").Width) + ","
        text = text + Str(Dgv業務管理.Columns("連絡").Width) + ","
        text = text + Str(Dgv業務管理.Columns("発注書確認").Width)


        TextFile = New IO.StreamWriter(New IO.FileStream(Path, IO.FileMode.Create))
        TextFile.Write(text)
        TextFile.Close()


   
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
        Call 表示処理()
        ''    Call 発注書画面初期化()
        Dim cn3 As New SqlClient.SqlConnection("Data Source=" & sql_server_nm & sql_property)
        Dim SQL
        Dim cmd As SqlClient.SqlCommand
        '    Dim sqlTrans As SqlClient.SqlTransaction

        Dim reader As SqlClient.SqlDataReader
        Dim i, j As Integer

        System.Data.SqlClient.SqlConnection.ClearPool(cn3)


        算出中.Checked = False
        算出終了.Checked = False
        プロジェクト責任者確認.Checked = False
        社長確認.Checked = False

        System.Data.SqlClient.SqlConnection.ClearPool(cn3)
        cn3.Open()
        Sql = "SELECT プロジェクト番号,顧客名,プロジェクト名,算出中,算出終了,プロジェクト責任者確認,社長確認 FROM 費用算出一覧表 " & _
              "WHERE プロジェクト番号='" & CBプロジェクト番号.Text & "'"

        cmd = New SqlClient.SqlCommand(Sql, cn3)
        cmd.CommandText = Sql
        reader = cmd.ExecuteReader()

        If reader.Read Then
            If Not IsDBNull(reader.GetValue(3)) Then 算出中.Checked = reader.GetValue(3)
            If Not IsDBNull(reader.GetValue(4)) Then 算出終了.Checked = reader.GetValue(4)

            If Not IsDBNull(reader.GetValue(5)) Then プロジェクト責任者確認.Checked = reader.GetValue(5)
            If Not IsDBNull(reader.GetValue(6)) Then 社長確認.Checked = reader.GetValue(6)
            Label3.Text = "登録済"
            Label3.ForeColor = Color.Blue

        Else
            Label3.Text = "未登録"
            Label3.ForeColor = Color.Red

        End If

        reader.Close()
        cn3.Close()











        '===============================================================================
        '
        '   発注書画面初期化
        '
        '===============================================================================

        Dim 文字列 As String
        '===============================================================================
        '    業務管理設定
        '===============================================================================
        Lスタッフ名.Text = ""
        CB業務内容.Text = ""
        T支払金額.Text = ""

       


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
            Label3.Visible = False

            Exit Sub
        End If
        L顧客名.Text = dView営業管理(0)("顧客名")
        Label3.Visible = True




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

        dView業務管理 = New DataView(dTbl業務管理, 条件, "", DataViewRowState.CurrentRows)
        dView業務管理X = New DataView(dTbl業務管理, 条件, "", DataViewRowState.CurrentRows)
        Dgv業務管理.DataSource = dView業務管理
        Dgv業務管理.Refresh()
    End Sub
    '===============================================================================
    '
    '   変更（スタッフ指定）
    '　 費用支払い管理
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
    '   登録
    '
    '===============================================================================
    Private Sub B登録_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B登録.Click


        Dim cnt

        Dim cn1 As New SqlClient.SqlConnection("Data Source=" & sql_server_nm & sql_property)
        Dim SQL1, SQL2 As String
        Dim cmd As SqlClient.SqlCommand
        Dim sqlTrans As SqlClient.SqlTransaction
        Dim reader As SqlClient.SqlDataReader


        '=================================================================
        '見積詳細登録
        '=================================================================
        Dim SQL As String
        Dim 備考 As String
        Dim 支払金額 As Single



        If Lスタッフ名.Text <> "" Then




            If Val(T支払金額.Text) > 0 Then
                支払金額 = CDbl(T支払金額.Text)
            Else
                支払金額 = Nothing

            End If




            If Val(業務ID) = 0 Then
               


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

            業務IDD.Text = 業務ID

            '=================================================================
            '見積詳細登録
            '=================================================================





            If Val(T支払金額.Text) > 0 Then
                支払金額 = CDbl(T支払金額.Text)
            Else
                支払金額 = Nothing

            End If

            条件 = " WHERE ID=" & 業務ID & " AND スタッフ名='" & スタッフ名 & "' AND  プロジェクト名='" & Lプロジェクト.Text & "' AND 見積書番号='" & 見積書番号 & "'"


            cn.Open()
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





            SQL = "UPDATE 業務管理 SET "

            If 支払金額 > 0 Or T支払金額.Text = "0" Then
                SQL = SQL & "支払金額=" & 支払金額
            Else

                SQL = SQL & "支払金額=" & "Null " '' value ''支払金額

            End If

            SQL = SQL & 条件

            System.Data.SqlClient.SqlConnection.ClearPool(cn)
            cn.Open()

            cmd = New SqlClient.SqlCommand(SQL, cn)


            SQL_cmd.Connection = cn
            SQL_cmd.CommandText = SQL
            Try
                SQL_cmd.ExecuteNonQuery()
            Catch ex As Exception
                Cursor = System.Windows.Forms.Cursors.Default
                MessageBox.Show(ex.Message, "エラー")
                cn1.Close()
                Exit Sub
            End Try
            cn.Close()






            System.Data.SqlClient.SqlConnection.ClearPool(cn1)
            cn1.Open()
            sqlTrans = cn1.BeginTransaction
            SQL_cmd.Transaction = sqlTrans

            SQL = "DELETE From 業務明細 WHERE プロジェクト番号='" + プロジェクト番号 + "' and スタッフ名='" + スタッフ名 + "' and 業務ID=" + 業務ID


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
            ''      Call 表示処理()



        End If



        System.Data.SqlClient.SqlConnection.ClearPool(cn1)
        cn1.Open()
        sqlTrans = cn1.BeginTransaction
        SQL_cmd.Transaction = sqlTrans

        SQL = "DELETE From 費用算出一覧表 WHERE プロジェクト番号='" + CBプロジェクト番号.Text + "'"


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




        System.Data.SqlClient.SqlConnection.ClearPool(cn)
        cn1.Open()

        SQL1 = "INSERT INTO 費用算出一覧表(プロジェクト番号,プロジェクト名,顧客名,算出中,算出終了,プロジェクト責任者確認,社長確認)" '  to_char(受注数, '999,999,999,999')
        SQL2 = " VALUES('" & CBプロジェクト番号.Text & "','" & プロジェクト名表示.Text & "','" & L顧客名.Text & "','" & 算出中.Checked & "','" & 算出終了.Checked & "','" & プロジェクト責任者確認.Checked & "','" & 社長確認.Checked & "')"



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
        cn1.Close()


        Label3.Text = "登録済"
        Label3.ForeColor = Color.Blue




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

        T支払金額.Text = ""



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





        ''   On Error Resume Next
        Lスタッフ名.Text = dView業務管理(row業務管理)("スタッフ名")
        スタッフ名 = Lスタッフ名.Text
        CB業務内容.Text = dView業務管理(row業務管理)("業務内容")

        If IsDBNull(dView業務管理X(row業務管理)("支払金額")) Then
            T支払金額.Text = ""
        Else
            T支払金額.Text = Format(dView業務管理(row業務管理)("支払金額"), "###,###,##0")
        End If



        業務ID = Trim(Str(dView業務管理(row業務管理)("ID")))



        ''  文字列 = dView業務管理(row業務管理)("納品期限")

        Dim cn3 As New SqlClient.SqlConnection("Data Source=" & sql_server_nm & sql_property)
        Dim SQL
        Dim cmd As SqlClient.SqlCommand
        '    Dim sqlTrans As SqlClient.SqlTransaction

        Dim reader As SqlClient.SqlDataReader

        Dim i, j As Integer
        Dim IDD As Integer

        System.Data.SqlClient.SqlConnection.ClearPool(cn3)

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
                ''   SQL = "UPDATE 業務明細 SET 業務ID=" & 業務ID & " WHERE ID=" & IDD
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


    End Sub


    '===============================================================================
    '
    '   担当者お支払費用一覧
    '
    '===============================================================================
    Private Sub 担当者お支払費用一覧_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 担当者お支払費用一覧.Click


        Dim 支払一覧, スタッフ名 As String


        Dim cn3 As New SqlClient.SqlConnection("Data Source=" & sql_server_nm & sql_property)
        Dim SQL
        Dim cmd As SqlClient.SqlCommand
        Dim reader As SqlClient.SqlDataReader
        Dim i, j As Integer
        Dim r0 As Integer

        Dim 作業範囲 As String
        Dim 単価 As String
        Dim 種別 As String
        Dim 数量 As String
        Dim 費用 As String
        Dim 業務ID As String

        '===============================================================================
        '    支払一覧ファイルコピーして作成
        '===============================================================================
        Dim TempFile As String = "Tmp担当者お支払費用一覧表.xls"
        Dim WorkFile As String = ccS + "\" + TempFile
        Call ExcelDel()
        If System.IO.File.Exists(WorkFile) Then System.IO.File.Delete(WorkFile)
        System.IO.File.Copy(BaseDir + "Template\" + TempFile, WorkFile)
        xlapp = CreateObject("Excel.Application")
        xlapp.DisplayAlerts = False
        xlbook = xlapp.Workbooks.Open(WorkFile)

        xlsheet = xlbook.Sheets(1)


        xlsheet.Cells(4, 3) = CBプロジェクト番号.Text
        xlsheet.Cells(5, 3) = L顧客名.Text
        xlsheet.Cells(6, 3) = プロジェクト名表示.Text
        xlsheet.Cells(5, 10) = L納期.Text
        xlsheet.Cells(4, 10) = L契約額.Text

        Dim A
        r0 = 8


        For Me.row = 0 To Dgv業務管理.RowCount - 1
            スタッフ名 = Dgv業務管理.Rows(Me.row).Cells(1).Value()
            業務ID = Dgv業務管理.Rows(Me.row).Cells("id").Value()
            On Error Resume Next

            作業範囲 = ""
            種別 = ""
            単価 = ""
            数量 = ""
            費用 = ""

            System.Data.SqlClient.SqlConnection.ClearPool(cn3)
            cn3.Open()
            SQL = "SELECT プロジェクト番号,スタッフ名,番号,作業範囲,作業単価,作業種別,数量,費用 FROM 業務明細 " & _
                  "WHERE プロジェクト番号='" & CBプロジェクト番号.Text & "' AND スタッフ名='" & スタッフ名 & "' AND 業務ID=" & 業務ID & _
                  " ORDER BY 番号"
            cmd = New SqlClient.SqlCommand(SQL, cn3)
            cmd.CommandText = SQL
            reader = cmd.ExecuteReader()


            j = 0
            Do While reader.Read
                r0 = r0 + 1
                If Not IsDBNull(reader.GetValue(3)) Then 作業範囲 = reader.GetValue(3)
                If Not IsDBNull(reader.GetValue(4)) Then 単価 = reader.GetValue(4)
                If Not IsDBNull(reader.GetValue(5)) Then 種別 = reader.GetValue(5)
                If Not IsDBNull(reader.GetValue(6)) Then 数量 = reader.GetValue(6)
                If Not IsDBNull(reader.GetValue(7)) Then 費用 = reader.GetValue(7)
                xlsheet.Cells(r0, 1) = スタッフ名
                xlsheet.Cells(r0, 2) = 作業範囲
                xlsheet.Cells(r0, 3) = Dgv業務管理.Rows(Me.row).Cells(2).Value()
                xlsheet.Cells(r0, 5) = 単価
                xlsheet.Cells(r0, 6) = 種別


                xlsheet.Cells(r0, 5 + 2) = 数量
                xlsheet.Cells(r0, 6 + 2) = 費用
                xlsheet.Cells(r0, 7 + 2) = Dgv業務管理.Rows(Me.row).Cells("支払予定日").Value()
                xlsheet.Cells(r0, 8 + 2) = Dgv業務管理.Rows(Me.row).Cells("連絡").Value()
                xlsheet.Cells(r0, 9 + 2) = ""




            Loop
            reader.Close()
            cn3.Close()

        Next


        On Error GoTo 0
        '===============================================================================
        '    支払予定表表示
        '===============================================================================
        xlapp.Visible = True
        'xlbook.close
    End Sub


    Private Sub 種別1_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles 種別1.MouseDoubleClick
        選択項目 = 2

        選択行 = 1


        selectdat.Items.Clear()
        selectdat.Items.Add("/Word")
        selectdat.Items.Add("/字")
        selectdat.Items.Add("/時間")
        selectdat.Items.Add("/page")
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
        selectdat.Items.Add("")
        Me.selectdat.Left = 種別6.Location.X
        Me.selectdat.Top = 種別6.Location.Y
        Me.selectdat.Width = 種別6.Width
        selectdat.Visible = True

    End Sub



    Private Sub 単価1_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles 単価1.MouseDoubleClick
        選択行 = 1
        選択項目 = 1

        selectdat.Items.Clear()
        selectdat.Items.Add("20")
        selectdat.Items.Add("4")
        selectdat.Items.Add("6.25")
        selectdat.Items.Add("1.25")
        selectdat.Items.Add("3750")
        selectdat.Items.Add("950")
        selectdat.Items.Add("3500")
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
        selectdat.Items.Add("20")
        selectdat.Items.Add("4")
        selectdat.Items.Add("6.25")
        selectdat.Items.Add("1.25")
        selectdat.Items.Add("3750")
        selectdat.Items.Add("950")
        selectdat.Items.Add("3500")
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
        selectdat.Items.Add("20")
        selectdat.Items.Add("4")
        selectdat.Items.Add("6.25")
        selectdat.Items.Add("1.25")
        selectdat.Items.Add("3750")
        selectdat.Items.Add("950")
        selectdat.Items.Add("3500")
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
        selectdat.Items.Add("20")
        selectdat.Items.Add("4")
        selectdat.Items.Add("6.25")
        selectdat.Items.Add("1.25")
        selectdat.Items.Add("3750")
        selectdat.Items.Add("950")
        selectdat.Items.Add("3500")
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
        selectdat.Items.Add("20")
        selectdat.Items.Add("4")
        selectdat.Items.Add("6.25")
        selectdat.Items.Add("1.25")
        selectdat.Items.Add("3750")
        selectdat.Items.Add("950")
        selectdat.Items.Add("3500")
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
        selectdat.Text = ""
        selectdat.Items.Clear()
        selectdat.Items.Add("20")
        selectdat.Items.Add("4")
        selectdat.Items.Add("6.25")
        selectdat.Items.Add("1.25")
        selectdat.Items.Add("3750")
        selectdat.Items.Add("950")
        selectdat.Items.Add("3500")
        selectdat.Items.Add("")

        Me.selectdat.Left = 単価6.Location.X
        Me.selectdat.Top = 単価6.Location.Y


        Me.selectdat.Width = 単価6.Width
        selectdat.Visible = True


    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim 計算単価 As Double = 0
        Dim 支払金 As Double = 0


        If 単価1.Text <> "" And 数量1.Text <> "" Then
            計算単価 = CDbl(単価1.Text)
            費用1.Text = Format(計算単価 * Val(数量1.Text), "###,###,##0")
        End If
        If 単価2.Text <> "" And 数量2.Text <> "" Then
            計算単価 = CDbl(単価2.Text)
            費用2.Text = Format(計算単価 * Val(数量2.Text), "###,###,##0")
        End If
        If 単価3.Text <> "" And 数量3.Text <> "" Then
            計算単価 = CDbl(単価3.Text)
            費用3.Text = Format(計算単価 * Val(数量3.Text), "###,###,##0")
        End If
        If 単価4.Text <> "" And 数量4.Text <> "" Then
            計算単価 = CDbl(単価4.Text)
            費用4.Text = Format(計算単価 * Val(数量4.Text), "###,###,##0")
        End If
        If 単価5.Text <> "" And 数量5.Text <> "" Then
            計算単価 = CDbl(単価5.Text)
            費用5.Text = Format(計算単価 * Val(数量5.Text), "###,###,##0")
        End If
        If 単価6.Text <> "" And 数量6.Text <> "" Then
            計算単価 = CDbl(単価6.Text)
            費用6.Text = Format(計算単価 * Val(数量6.Text), "###,###,##0")
        End If
        If 費用1.Text <> "" Then 支払金 = 支払金 + CDbl(費用1.Text)
        If 費用2.Text <> "" Then 支払金 = 支払金 + CDbl(費用2.Text)
        If 費用3.Text <> "" Then 支払金 = 支払金 + CDbl(費用3.Text)
        If 費用4.Text <> "" Then 支払金 = 支払金 + CDbl(費用4.Text)
        If 費用5.Text <> "" Then 支払金 = 支払金 + CDbl(費用5.Text)
        If 費用6.Text <> "" Then 支払金 = 支払金 + CDbl(費用6.Text)

        If 支払金 > 0 Then
            T支払金額.Text = Format(支払金, "###,###,##0")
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



    Private Sub 費用産出一覧表印刷_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 費用産出一覧表印刷.Click

        Dim 支払一覧, スタッフ名 As String

        '===============================================================================
        '    支払一覧ファイルコピーして作成
        '===============================================================================
        Dim TempFile As String = "Tmp費用算出一覧表.xls"
        Dim WorkFile As String = ccS + "\" + TempFile
        Call ExcelDel()
        If System.IO.File.Exists(WorkFile) Then System.IO.File.Delete(WorkFile)
        System.IO.File.Copy(BaseDir + "Template\" + TempFile, WorkFile)
        xlapp = CreateObject("Excel.Application")
        xlapp.DisplayAlerts = False
        xlbook = xlapp.Workbooks.Open(WorkFile)

        xlsheet = xlbook.Sheets(1)

        Dim cn3 As New SqlClient.SqlConnection("Data Source=" & sql_server_nm & sql_property)
        Dim SQL
        Dim cmd As SqlClient.SqlCommand
        '    Dim sqlTrans As SqlClient.SqlTransaction

        Dim reader As SqlClient.SqlDataReader
        Dim i, j As Integer

        '===============================================================================
        '    コンボボックス作成
        '===============================================================================
        Dim 年度条件 As String


        Dim ROW As Integer

        年度条件 = "(プロジェクト番号 > '" + 年度 + "-000' and プロジェクト番号 < '" + 年度 + "-999') "

        System.Data.SqlClient.SqlConnection.ClearPool(cn3)
        cn3.Open()
        SQL = "SELECT プロジェクト番号,顧客名,プロジェクト名,算出中,算出終了,プロジェクト責任者確認,社長確認 FROM 費用算出一覧表 " & _
              "WHERE " & 年度条件 & " ORDER BY プロジェクト番号 DESC"


        cmd = New SqlClient.SqlCommand(SQL, cn3)
        cmd.CommandText = SQL
        reader = cmd.ExecuteReader()






        ROW = 0
        Do While reader.Read
            ROW = ROW + 1

            If Not IsDBNull(reader.GetValue(0)) Then xlsheet.Cells(3 + ROW, 1) = reader.GetValue(0)
            If Not IsDBNull(reader.GetValue(1)) Then xlsheet.Cells(3 + ROW, 2) = reader.GetValue(1)
            If Not IsDBNull(reader.GetValue(2)) Then xlsheet.Cells(3 + ROW, 3) = reader.GetValue(2)

            If Not IsDBNull(reader.GetValue(3)) Then
                If reader.GetValue(3) = "True" Then xlsheet.Cells(3 + ROW, 4) = "レ"

            End If
            If Not IsDBNull(reader.GetValue(4)) Then
                If reader.GetValue(4) = "True" Then xlsheet.Cells(3 + ROW, 5) = "レ"

            End If
            If Not IsDBNull(reader.GetValue(5)) Then
                If reader.GetValue(5) = "True" Then xlsheet.Cells(3 + ROW, 6) = "レ"

            End If
            If Not IsDBNull(reader.GetValue(6)) Then
                If reader.GetValue(6) = "True" Then xlsheet.Cells(3 + ROW, 7) = "レ"

            End If

        Loop




        reader.Close()
        cn3.Close()



        On Error GoTo 0
        '===============================================================================
        '    支払予定表表示
        '===============================================================================
        xlapp.Visible = True
        'xlbook.close
    End Sub

    Private Sub Dgv業務管理_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv業務管理.CellContentClick

    End Sub
End Class