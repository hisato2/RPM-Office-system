<System.Serializable()> Public Class 初期画面
    Private PageSetupDialog2 As Object
    Dim x As Boolean = False
    ''    Private sql_server_nm As String
    '===============================================================================
    '
    '   初期化
    '
    '===============================================================================
    '===============================================================================
    Private Sub Menu_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor

        Dim 見積書番号 As String
        Dim プロジェクト名 As String
        Dim 接続文字列 As String


        If Dir(System.Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\sWORK", vbDirectory) = "" Then
            MkDir(System.Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\sWORK")
        End If
        ccS = System.Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\sWORK"






        見積書番号 = ""

        プロジェクト名 = ""

        If logon = True Then
            Gシステム管理.Visible = True
            Bシステム管理.Text = "ログオフ"
        Else
            Gシステム管理.Visible = False
            Bシステム管理.Text = "システム管理"
        End If


        '================================
        '二重起動をチェックする
        '================================
        If Diagnostics.Process.GetProcessesByName(
            Diagnostics.Process.GetCurrentProcess.ProcessName).Length > 1 Then
            'すでに起動していると判断して終了
            MessageBox.Show("多重起動はできません。")
            Return
        End If
        '================================
        '動作環境設定ファイル読み込み
        '================================
        Dim cdatabase As String = ""
        FileOpen(1, GetAppPath() & "\RPM環境.ini", OpenMode.Random) : FileClose(1)
        FileOpen(1, GetAppPath() & "\RPM環境.ini", OpenMode.Input)

        ''        FileOpen(1, GetAppPath() & "\RPM環境.ini", OpenMode.Random) : FileClose(1)
        ''FileOpen(1, GetAppPath() & "\RPM環境.ini", OpenMode.Input)


        If Not EOF(1) Then
            sql_server_nm = LineInput(1)
            '' Input(1, sql_server_nm)
        End If
        FileClose(1)
        Call ExcelDel()
        '================================
        '   データベース接続
        '================================
        If BaseDir = "" Then
            BaseDir = GetAppPath() + "\"

            ''    sql_server_nm = "LETNOTE;" '************************************

            接続文字列 = "Data Source=" & sql_server_nm & sql_property

            cn.ConnectionString = 接続文字列

        End If
        cn.Close()






        '================================
        '   データフォルダーの指定
        '================================


        '        Dim sqlTrans As SqlClient.SqlTransaction'
        'Dim cn2 As New SqlClient.SqlConnection("Data Source=" & sql_server_nm & sql_property)
        'System.Data.SqlClient.SqlConnection.ClearPool(cn)

        'cn2.Open()
        'sqlTrans = cn2.BeginTransaction
        'SQL_cmd.Transaction = sqlTrans


        'SQL_cmd.Connection = cn2

        'SQL_cmd.CommandText = "ALTER TABLE dbo.MSTスタッフ ADD 免税課税 VARCHAR(20) NULL"
        'Try
        '        SQL_cmd.ExecuteNonQuery()
        '
        '       sqlTrans.Commit()
        '      Catch ex As Exception
        '     cn2.Close()
        '    End Try

        '    cn2.Close()

        Dim today1 As String
        ' 現在の日付から今年の年度を計算
        Dim currentDate As Date = Today
        Dim 現在年度 As String = (currentDate.Year Mod 100).ToString("00")



        '================================
        '   年度の指定
        '================================
        If 年度 <> "" Then
            C年度.Text = 年度



            ' コンボボックスを初期化
            C年度.Items.Clear()

            ' 年度を10年から現在の年度まで追加
            For i As Integer = CInt(現在年度) To 9 Step -1
                C年度.Items.Add(i.ToString("00"))
            Next


        Else


            ' コンボボックスを初期化
            C年度.Items.Clear()

            ' 年度を10年から現在の年度まで追加
            For i As Integer = CInt(現在年度) To 9 Step -1
                C年度.Items.Add(i.ToString("00"))
            Next

            ' デフォルトで今年の年度を選択
            C年度.Text = 現在年度



            年度 = 現在年度


        End If

        Me.Cursor = System.Windows.Forms.Cursors.Default

        Exit Sub





        '================================
        '   データベース補填
        '================================
        dAdp営業管理 = New SqlClient.SqlDataAdapter("Select * From 営業管理", cn)
        dTbl営業管理 = New DataTable
        cn.Open()


        Stop
        dAdp営業管理.Fill(dTbl営業管理)
        cn.Close()

        dTbl業務管理 = New DataTable
        dAdp業務管理 = New SqlClient.SqlDataAdapter("Select * From 業務管理", cn)
        cBuild業務管理 = New SqlClient.SqlCommandBuilder(dAdp業務管理)
        cn.Open()
        dAdp業務管理.Fill(dTbl業務管理)
        cn.Close()
        dView業務管理 = New DataView(dTbl業務管理, "", "", DataViewRowState.CurrentRows)
        For row = 0 To dView業務管理.Count - 1
            見積書番号 = dView業務管理(row)("見積書番号")
            If 見積書番号 <> "------" Then
                If IsDBNull(dView業務管理(row)("プロジェクト名")) Then
                    dView営業管理 = New DataView(dTbl営業管理, "見積書番号 ='" + 見積書番号 + "'", "", DataViewRowState.CurrentRows)
                    If dView営業管理.Count > 0 Then
                        プロジェクト名 = dView営業管理(0)("プロジェクト名")
                        dView業務管理(row)("プロジェクト名") = プロジェクト名
                    End If
                End If
            End If
        Next
        cn.Open()
        dAdp業務管理.Update(dTbl業務管理)
        cn.Close()

        Me.Cursor = System.Windows.Forms.Cursors.Default







    End Sub

    '===============================================================================
    '
    '   初期化(Activate)
    '
    '===============================================================================
    Private Sub Menu_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Activated
        '   If ログインF = True Then Exit Sub
        '   ログインF = True
        '   Dim frm As New ログイン
        '   frm.ShowDialog()
    End Sub
    '===============================================================================
    '
    '   終了処理
    '
    '===============================================================================
    Private Sub 終了_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 終了.Click
        cn.Close()
        Me.Hide()

        End
    End Sub
    '===============================================================================
    '
    '   営業部システム
    '
    '===============================================================================
    '   営業部プロジェクト登録
    '===============================================================================
    Private Sub プロジェクト登録_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles プロジェクト登録.Click


        Dim frm As New 営業登録
        frm.Show()
        Me.Hide()
    End Sub
    '===============================================================================
    '   営業部見積書発行
    '===============================================================================
    Private Sub 見積書登録_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 見積書作成.Click
        Dim frm As New 営業見積
        frm.Show()
        Me.Hide()
    End Sub
    '===============================================================================   '
    '   営業部受注登録
    '===============================================================================
    Private Sub 営業部受注登録_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 受注登録.Click
        Dim frm As New 営業受注
        frm.Show()
        Me.Hide()
    End Sub
    '===============================================================================
    '
    '   業務部システム
    '
    '===============================================================================
    '   業務発注
    '===============================================================================
    Private Sub 業務発注_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 業務発注.Click
        Dim frm As New 業務発注
        frm.Show()
        Me.Hide()
    End Sub

    '===============================================================================
    '   業務検収登録
    '===============================================================================
    Private Sub 実績登録_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 実績登録.Click
        Dim frm As New 業務詳細
        frm.Show()
        Me.Hide()
    End Sub
    '===============================================================================
    '
    '   総務部業務
    '
    '===============================================================================
    '   当月支払印刷
    '===============================================================================
    Private Sub 支払印刷_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 支払印刷.Click
        Dim frm As New 総務支払
        frm.Show()
        Me.Hide()
    End Sub
    '===============================================================================
    '   当月入金印刷
    '===============================================================================
    Private Sub 入金印刷_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 入金印刷.Click

        Dim frm As New 総務請求書発行入金管理
        frm.Show()
        Me.Hide()
    End Sub
    '===============================================================================
    '
    '   マスター
    '
    '===============================================================================
    '   顧客マスター
    '===============================================================================
    Private Sub 顧客マスター_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 顧客マスター.Click
        新規 = False
        Dim frm As New db顧客
        frm.Show()
        Me.Hide()
    End Sub
    '===============================================================================
    '   スタッフマスター
    '===============================================================================
    Private Sub スタッフマスター_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles スタッフマスター.Click



        Dim Password As String
        Password = InputBox("パスワードを入れてください")
        If Password <> "rpm-ds" Then
            ans = MsgBox("パスワードが間違っております。", MsgBoxStyle.OkOnly)
            Exit Sub
        End If


        Dim frm As New dbスタッフ
        frm.Show()
        Me.Hide()
    End Sub

    '===============================================================================
    '   担当者マスター
    '===============================================================================
    Private Sub 担当者マスター_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 担当者マスター.Click
        Dim frm As New db担当者
        frm.Show()
        Me.Hide()
    End Sub
    '==============================================================================='
    '
    '   プリンターの設定
    '
    '===============================================================================
    Private Sub プリンター設定_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        PrintDialog1.PrinterSettings = New Printing.PrinterSettings
        PrintDialog1.AllowSelection = True
        PrintDialog1.ShowDialog()
    End Sub
    '==============================================================================='
    '
    '   ＥＸＣＥＬ表示
    '
    '===============================================================================
    Private Sub EXCEL業務管理作成_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EXCEL業務管理.Click
        Dim frm As New 業務日程表
        frm.ShowDialog()
    End Sub

    '==============================================================================='
    '
    '   ＥＸＣＥ年間業務表示
    '
    '===============================================================================
    Private Sub EXCEL年間業務_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EXCEL年間業務.Click
        Dim frm As New 総務年間業務計画表
        frm.ShowDialog()
    End Sub


    '==============================================================================='
    '
    '   EXCELプロジェクト管理表の作成
    '
    '===============================================================================
    Private Sub EXCELプロジェクト管理_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EXCELプロジェクト管理.Click
        Dim frm As New 営業プロジェクト管理表
        frm.ShowDialog()
    End Sub
    '==============================================================================='
    '
    '   年度の変更
    '
    '===============================================================================
    Private Sub C年度_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles C年度.SelectedIndexChanged
        年度 = C年度.Text
    End Sub

    '==============================================================================='
    '
    '   営業管理データベースの管理
    '
    '===============================================================================
    Private Sub db営業管理_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles db営業管理.Click
        Dim frm As New db営業管理
        frm.Show()
        Me.Hide()
    End Sub
    '==============================================================================='
    '
    '   業務管理データベースの管理
    '
    '===============================================================================
    Private Sub db業務管理_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles db業務管理.Click
        Dim frm As New db業務管理
        frm.Show()
        Me.Hide()
    End Sub
    '==============================================================================='
    '
    '   システム管理
    '
    '===============================================================================
    Private Sub Bシステム管理_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Bシステム管理.Click

        If logon = True Then
            logon = False
            Gシステム管理.Visible = False

            Bシステム管理.Text = "システム管理"
            Exit Sub

        End If


        Dim Password As String
        Password = InputBox("パスワードを入れてください")
        If Password <> "12345" Then
            ans = MsgBox("パスワードが間違っております。", MsgBoxStyle.OkOnly)
            Exit Sub
        End If
        Gシステム管理.Visible = True
        Bシステム管理.Text = "ログオフ"

        logon = True


    End Sub



    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click


        Dim ANS

        Dim dAdp4 As SqlClient.SqlDataAdapter
        Dim dAdp2 As SqlClient.SqlDataAdapter
        Dim dAdp3 As SqlClient.SqlDataAdapter
        Dim dAdp5 As SqlClient.SqlDataAdapter
        Dim dAdp6 As SqlClient.SqlDataAdapter
        Dim dAdp7 As SqlClient.SqlDataAdapter

        Dim dSet7 As DataSet = New DataSet("MSTスタッフ")
        Dim dSet6 As DataSet = New DataSet("費用算出一覧表")
        Dim dSet5 As DataSet = New DataSet("業務管理")
        Dim dSet4 As DataSet = New DataSet("営業管理")
        Dim dSet2 As DataSet = New DataSet("業務管理")
        Dim dSet3 As DataSet = New DataSet("見積明細")


        ANS = MsgBox("XMLファイルにバックアップします。", 4, "確認")
        If ANS <> 6 Then
            Exit Sub
        End If

        Me.Cursor = Cursors.WaitCursor

        System.Windows.Forms.Application.DoEvents()

        Dim MyFolder

        Dim cn1 As New SqlClient.SqlConnection("Data Source=" & sql_server_nm & sql_property)

        System.Data.SqlClient.SqlConnection.ClearPool(cn)



        Dim sWrite As IO.StreamWriter

        Dim FName As String

        MyFolder = System.Environment.GetFolderPath(Environment.SpecialFolder.Desktop) & "\業務システムバックアップ"
        FName = MyFolder
        System.IO.Directory.CreateDirectory(FName)


        If 1 = 2 Then
            cn1.Open()
            FName = MyFolder & "\MSTスタッフ_" & Format(Today, "yyyyMMdd") & ".xml"
            dAdp7 = New SqlClient.SqlDataAdapter("SELECT * FROM MSTスタッフ ", cn1)
            dAdp7.Fill(dSet7, "MSTスタッフ")

            Try
                sWrite = New IO.StreamWriter(FName, False, System.Text.Encoding.Default)
                dSet7.WriteXml(sWrite, XmlWriteMode.WriteSchema)
                sWrite.Close()

                Me.Cursor = Cursors.Default

            Catch ex As Exception
                Cursor = System.Windows.Forms.Cursors.Default
                MessageBox.Show(ex.Message, "エラー")
                Exit Sub
            End Try

            cn1.Close()


        End If


     


        cn1.Open()
        FName = MyFolder & "\費用算出一覧表_" & Format(Today, "yyyyMMdd") & ".xml"
        dAdp6 = New SqlClient.SqlDataAdapter("SELECT * FROM 費用算出一覧表 ", cn1)
        dAdp6.Fill(dSet6, "費用算出一覧表")

        Try
            sWrite = New IO.StreamWriter(FName, False, System.Text.Encoding.Default)
            dSet6.WriteXml(sWrite, XmlWriteMode.WriteSchema)
            sWrite.Close()

            Me.Cursor = Cursors.Default

        Catch ex As Exception
            Cursor = System.Windows.Forms.Cursors.Default
            MessageBox.Show(ex.Message, "エラー")
            Exit Sub
        End Try

        cn1.Close()




        cn1.Open()
        FName = MyFolder & "\営業管理_" & Format(Today, "yyyyMMdd") & ".xml"
        dAdp4 = New SqlClient.SqlDataAdapter("SELECT * FROM 営業管理 ", cn1)
        dAdp4.Fill(dSet4, "営業管理")

        Try
            sWrite = New IO.StreamWriter(FName, False, System.Text.Encoding.Default)
            dSet4.WriteXml(sWrite, XmlWriteMode.WriteSchema)
            sWrite.Close()

            Me.Cursor = Cursors.Default

        Catch ex As Exception
            Cursor = System.Windows.Forms.Cursors.Default
            MessageBox.Show(ex.Message, "エラー")
            Exit Sub
        End Try

        cn1.Close()





        cn1.Open()

        FName = MyFolder & "\業務管理_" & Format(Today, "yyyyMMdd") & ".xml"
        dAdp2 = New SqlClient.SqlDataAdapter("SELECT * FROM 業務管理 ", cn1)
        dAdp2.Fill(dSet2, "業務管理")


        Try
            sWrite = New IO.StreamWriter(FName, False, System.Text.Encoding.Default)
            dSet2.WriteXml(sWrite, XmlWriteMode.WriteSchema)
            sWrite.Close()
            Me.Cursor = Cursors.Default

        Catch ex As Exception
            Cursor = System.Windows.Forms.Cursors.Default
            MessageBox.Show(ex.Message, "エラー")
            Exit Sub
        End Try


        cn1.Close()


        cn1.Open()

        FName = MyFolder & "\見積明細_" & Format(Today, "yyyyMMdd") & ".xml"

        dAdp3 = New SqlClient.SqlDataAdapter("SELECT * FROM 見積明細 ", cn1)
        dAdp3.Fill(dSet3, "見積明細")

        

        Try
            sWrite = New IO.StreamWriter(FName, False, System.Text.Encoding.Default)
            dSet3.WriteXml(sWrite, XmlWriteMode.WriteSchema)
            sWrite.Close()
            Me.Cursor = Cursors.Default

        Catch ex As Exception
            Cursor = System.Windows.Forms.Cursors.Default
            MessageBox.Show(ex.Message, "エラー")
            Exit Sub
        End Try

        cn1.Close()






        cn1.Open()

        FName = MyFolder & "\業務明細_" & Format(Today, "yyyyMMdd") & ".xml"

        dAdp5 = New SqlClient.SqlDataAdapter("SELECT * FROM 業務明細 ", cn1)
        dAdp5.Fill(dSet5, "業務明細")



        Try
            sWrite = New IO.StreamWriter(FName, False, System.Text.Encoding.Default)
            dSet5.WriteXml(sWrite, XmlWriteMode.WriteSchema)
            sWrite.Close()
            Me.Cursor = Cursors.Default

        Catch ex As Exception
            Cursor = System.Windows.Forms.Cursors.Default
            MessageBox.Show(ex.Message, "エラー")
            Exit Sub
        End Try

        cn1.Close()

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click

        
        Dim sqlTrans As SqlClient.SqlTransaction
        Dim dSet As New DataSet

        Dim filename

        Dim テーブル名
        Dim sql As String



        filename = ""

        テーブル名 = ""




        Me.Cursor = Cursors.WaitCursor



        System.Windows.Forms.Application.DoEvents()


        Dim cn2 As New SqlClient.SqlConnection("Data Source=" & sql_server_nm & sql_property)
        System.Data.SqlClient.SqlConnection.ClearPool(cn)

        cn2.Open()
        テーブル名 = "営業管理"
        sqlTrans = cn2.BeginTransaction
        SQL_cmd.Transaction = sqlTrans

        sql = "DELETE FROM  " & テーブル名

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




        cn2.Open()
        テーブル名 = "業務管理"
        sqlTrans = cn2.BeginTransaction
        SQL_cmd.Transaction = sqlTrans

        sql = "DELETE FROM  " & テーブル名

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






        cn2.Open()
        テーブル名 = "見積明細"
        sqlTrans = cn2.BeginTransaction
        SQL_cmd.Transaction = sqlTrans

        sql = "DELETE FROM  " & テーブル名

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


        Me.Cursor = Cursors.Default

        MsgBox("削除しました。")

    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click

        Dim filename As String
        Dim ret As Integer
        Dim テーブル名 As String


        filename = ""

        'ダイアログボックスの初期設定
        With OpenFileDialog1
            .Title = "ファイルの選択"
            .CheckFileExists = True
            .RestoreDirectory = True
            .Filter = "バックアップファイル|*営業管理*.xml"
            .FileName = ""
        End With

        'ダイアログボックスを表示し、
        '［開く］ボタンが選択されたらファイル名を表示
        Ret = OpenFileDialog1.ShowDialog()
        filename = OpenFileDialog1.FileName


        If filename = "" Then
            Exit Sub
        End If
        Dim ad
        Dim ファイル1 As String
        Dim ファイル2 As String


        ファイル1 = ""
        ファイル2 = ""
        テーブル名 = ""

        ad = InStr(filename, "営業管理")

        ファイル1 = Mid(filename, 1, ad - 1)
        ファイル2 = Mid(filename, ad + 4)



        Call 復旧2("費用算出一覧表", ファイル1 & "費用算出一覧表" & ファイル2)
        Call 復旧("営業管理", ファイル1 & "営業管理" & ファイル2)
        Call 復旧("業務管理", ファイル1 & "業務管理" & ファイル2)
        Call 復旧2("業務明細", ファイル1 & "業務明細" & ファイル2)
        Call 復旧2("見積明細", ファイル1 & "見積明細" & ファイル2)







        MsgBox("復旧しました。")

    End Sub

    Private Sub 復旧(ByVal テーブル名 As String, ByVal filename As String)

        Dim sqlTrans As SqlClient.SqlTransaction
        Dim dSet As New DataSet
        Dim sRead As IO.StreamReader
        Dim Ret As DialogResult
        Dim SQL1, SQL2

        Dim A As String
        Dim rowmax, colmax

        Dim dtype, r0
        Dim dt

        Dim row, col

        Dim sql As String



        Me.Cursor = Cursors.WaitCursor



        '' System.Windows.Forms.Application.DoEvents()


        Dim cn2 As New SqlClient.SqlConnection("Data Source=" & sql_server_nm & sql_property)
        System.Data.SqlClient.SqlConnection.ClearPool(cn)

        cn2.Open()

        sqlTrans = cn2.BeginTransaction
        SQL_cmd.Transaction = sqlTrans

        ''sql = "TRUNCATE TABLE " & テーブル名
        sql = "DELETE FROM  " & テーブル名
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

        ''   Exit Sub


        Dim MyFolder As String
        MyFolder = System.Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
        MyFolder = System.Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)

        FileCopy(filename, MyFolder & "\TEMP復旧.xml")




        sRead = New IO.StreamReader(
            MyFolder & "\TEMP復旧.xml", System.Text.Encoding.Default)
        dSet.ReadXml(sRead)


        rowmax = dSet.Tables(0).Rows.Count
        colmax = dSet.Tables(0).Columns.Count

        Dim cmd As New SqlClient.SqlCommand

        Dim pdt As String

        cmd.CommandText = "Select * DUMMY"

        For row = 0 To rowmax - 1

            Dim cn1 As New SqlClient.SqlConnection("Data Source=" & sql_server_nm & sql_property)


            System.Data.SqlClient.SqlConnection.ClearPool(cn)

            cn1.Open()




            sqlTrans = cn1.BeginTransaction
                SQL_cmd.Transaction = sqlTrans



                SQL1 = "INSERT INTO " & テーブル名 & "(" : SQL2 = " VALUES("

                r0 = 0



                For col = 1 To colmax - 1

                    dtype = dSet.Tables(0).Columns(col).DataType.Name
                    dt = dSet.Tables(0).Rows(row)(col)
                    If Not IsDBNull(dt) Then
                        r0 += 1
                        If r0 = 1 Then
                            SQL1 += dSet.Tables(0).Columns(col).ColumnName
                        Else
                            SQL1 += ", " & dSet.Tables(0).Columns(col).ColumnName
                        End If

                        Select Case dtype
                            Case "Int", "Decimal"
                                A = ""

                                dt = Val(dt)
                            Case Else
                                A = "'"
                        End Select
                        If r0 = 1 Then
                            SQL2 += A & dt & A
                        Else
                            SQL2 += "," & A & dt & A
                        End If
                    End If
                Next
                SQL1 = SQL1 & ")"
                SQL2 = SQL2 & ")"





                SQL_cmd.Connection = cn1
                SQL_cmd.CommandText = SQL1 & SQL2


            '        If Mid(SQL2, 10, 6) > "00-001" Or テーブル名 = "見積明細書" Then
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

            '      End If




            ''            Label3.Text = テーブル名 + SQL2

            ''            Application.DoEvents()
        Next


        sRead.Close()
        sRead.Dispose()
        dSet.Dispose()

        Me.Cursor = Cursors.Default
        Label3.Text = ""

    End Sub


    Private Sub 復旧2(ByVal テーブル名 As String, ByVal filename As String)

        Dim sqlTrans As SqlClient.SqlTransaction
        Dim dSet As New DataSet

        Dim Ret As DialogResult
        Dim SQL1, SQL2
        Dim A As String
        Dim colmax

        Dim r0
        '   Dim dt, ad


        Dim sql As String





        Me.Cursor = Cursors.WaitCursor



        System.Windows.Forms.Application.DoEvents()


        Dim cn2 As New SqlClient.SqlConnection("Data Source=" & sql_server_nm & sql_property)
        System.Data.SqlClient.SqlConnection.ClearPool(cn)

        cn2.Open()

        sqlTrans = cn2.BeginTransaction
        SQL_cmd.Transaction = sqlTrans

        ''sql = "TRUNCATE TABLE " & テーブル名
        sql = "DELETE FROM  " & テーブル名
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


        ''  Exit Sub



        Dim MyFolder As String
        Dim dat1 As String

        MyFolder = System.Environment.GetFolderPath(Environment.SpecialFolder.Desktop)

        MyFolder = System.Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        FileCopy(filename, MyFolder & "\TEMP復旧.xml")
        filename = "c:\TEMP復旧.xml"
        filename = MyFolder & "\TEMP復旧.xml"






        '読み込むテキストファイル
        Dim textFile As String = MyFolder & "\TEMP復旧.xml"
        '文字コード(ここでは、Shift JIS)
        Dim enc As System.Text.Encoding = System.Text.Encoding.GetEncoding("shift_jis")

        'テキストファイルの中身をすべて読み込む
        Dim str As String = System.IO.File.ReadAllText(textFile, enc)

        '行ごとの配列として、テキストファイルの中身をすべて読み込む
        Dim lines As String() = System.IO.File.ReadAllLines(textFile, enc)

        Dim dat2 As Integer
        Dim dat3 As String
        Dim item(100) As String
        Dim type(100) As String
        Dim ad1 As Integer
        Dim ad2 As Integer
        Dim rcnt As Integer

        Dim データ(500000, 100) As String

        Dim row, col

        dat2 = 0
        row = -1
        colmax = 0
        rcnt = 0
        For row = 0 To lines.Count - 1




            ''  row = row + 1
            dat1 = lines(row)




            If InStr(dat1, "</xs:schema>") > 0 Then
                dat2 = -1
            End If
            If dat2 = 0 Then
                If InStr(dat1, "<xs:element") > 0 And InStr(dat1, "type=") Then
                    colmax = colmax + 1
                    ad1 = InStr(dat1, "<xs:element")
                    ad2 = InStr(dat1, "type=")
                    dat3 = Mid(dat1, ad1 + 18, ad2 - ad1 - 20)
                    item(colmax) = dat3
                    If InStr(dat1, "xs:string") > 0 Then
                        type(colmax) = "string"
                    Else
                        type(colmax) = "int"
                    End If
                End If
            End If

            If dat2 = -1 Then

                col = 0

                If InStr(dat1, "<" & item(1) & ">") > 0 And InStr(dat1, "</" & item(1) & ">") > 0 Then
                    col = 1
                    rcnt = rcnt + 1
                End If
                If InStr(dat1, "<" & item(2) & ">") > 0 And InStr(dat1, "</" & item(2) & ">") > 0 Then
                    col = 2
                End If
                If InStr(dat1, "<" & item(3) & ">") > 0 And InStr(dat1, "</" & item(3) & ">") > 0 Then
                    col = 3
                End If
                If InStr(dat1, "<" & item(4) & ">") > 0 And InStr(dat1, "</" & item(4) & ">") > 0 Then
                    col = 4
                End If
                If InStr(dat1, "<" & item(5) & ">") > 0 And InStr(dat1, "</" & item(5) & ">") > 0 Then
                    col = 5
                End If


                If InStr(dat1, "<" & item(6) & ">") > 0 And InStr(dat1, "</" & item(6) & ">") > 0 Then
                    col = 6
                End If



                If InStr(dat1, "<" & item(7) & ">") > 0 And InStr(dat1, "</" & item(7) & ">") > 0 Then
                    col = 7
                End If


                If InStr(dat1, "<" & item(8) & ">") > 0 And InStr(dat1, "</" & item(8) & ">") > 0 Then
                    col = 8
                End If


                If InStr(dat1, "<" & item(9) & ">") > 0 And InStr(dat1, "</" & item(9) & ">") > 0 Then
                    col = 9
                End If


                If InStr(dat1, "<" & item(10) & ">") > 0 And InStr(dat1, "</" & item(10) & ">") > 0 Then
                    col = 10
                End If


                If InStr(dat1, "<" & item(11) & ">") > 0 And InStr(dat1, "</" & item(11) & ">") > 0 Then
                    col = 11
                End If

                If col > 0 Then
                    ad1 = InStr(dat1, ">")
                    dat3 = Mid(dat1, ad1 + 1)
                    ad2 = InStr(dat3, "<")
                    dat3 = Mid(dat3, 1, ad2 - 1)
                    データ(rcnt, col) = dat3
                End If

                データ(rcnt, 1) = rcnt
            End If

        Next



        Dim cmd As New SqlClient.SqlCommand

        cmd.CommandText = "SELECT * DUMMY"

        For row = 0 To lines.Count - 1



            SQL1 = "INSERT INTO " & テーブル名 & "(" : SQL2 = " VALUES("

            r0 = 0
            For col = 1 To colmax
                r0 += 1


                If r0 = 2 Then
                    SQL1 += item(r0)
                End If

                If r0 > 2 Then
                    If データ(row, r0) <> "" Then
                        SQL1 += "," & item(r0)
                    End If
                End If
                Select Case type(r0)
                    Case "string"
                        A = "'"
                    Case Else
                        A = ""
                End Select

                If r0 = 2 Then
                    SQL2 += A & データ(row, r0) & A
                End If

                If r0 > 2 Then
                    If データ(row, r0) <> "" Then
                        SQL2 += "," & A & データ(row, r0) & A
                    End If
                End If



            Next
            SQL1 = SQL1 & ")"
            SQL2 = SQL2 & ")"



            If Mid(SQL2, 10, 6) > "00-001" Or テーブル名 = "見積明細書" Then

                If データ(row, 2) <> "" Then





                    Dim cn1 As New SqlClient.SqlConnection("Data Source=" & sql_server_nm & sql_property)

                    System.Data.SqlClient.SqlConnection.ClearPool(cn1)

                    cn1.Open()

                    sqlTrans = cn1.BeginTransaction

                    SQL_cmd.Transaction = sqlTrans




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

            End If





        Next
        dSet.Dispose()

        Me.Cursor = Cursors.Default




    End Sub






    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Dim frm As New db見積明細
        frm.Show()
        Me.Hide()
    End Sub

    Private Sub 費用支払管理_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 費用支払管理.Click
        Dim frm As New 費用支払管理
        frm.Show()
        Me.Hide()
    End Sub

    Private Sub 費用連絡一覧表_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 費用連絡一覧表.Click

        Dim frm As New 費用支払表
        frm.Show()

    End Sub

    Private Sub Label1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label1.Click

    End Sub

    '==============================================================================='
    '
    '   業務明細データベースの管理
    '
    '==============================================================================='
    Private Sub db業務明細_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles db業務明細.Click
        Dim frm As New db業務明細

        frm.Show()
        Me.Hide()
    End Sub




    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        '==============================================================================='
        '
        '   業務明細データベースの管理
        '
        '==============================================================================='
        Dim frm As New db費用算出一覧表


        frm.Show()
        Me.Hide()

    End Sub

    Private Sub Panel1_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Panel1.Paint

    End Sub
    '==============================================================================='
    '
    '   原価一覧表出力
    '
    '==============================================================================='
    Private Sub 原価一覧表_Click(sender As Object, e As EventArgs) Handles 原価一覧表.Click
        Dim frm As New 原価一覧表
        frm.ShowDialog()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Panel2.Paint

    End Sub

    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles データ区分.CheckedChanged

    End Sub

    Private Sub Button6_Click_1(sender As Object, e As EventArgs) Handles Button6.Click
        Dim 全体担当者 As String
        Dim row As Integer
        Dim 見積書番号 As String


        '===============================================================================
        '    業務管理表作成
        '===============================================================================
        dTbl業務管理 = New DataTable
        dAdp業務管理 = New SqlClient.SqlDataAdapter("SELECT * From 業務管理", cn)
        cBuild業務管理 = New SqlClient.SqlCommandBuilder(dAdp業務管理)
        cn.Open()
        dAdp業務管理.Fill(dTbl業務管理)

        条件 = "プロジェクト番号='22-299' and 業務内容 = '全体'"
        dView業務管理X = New DataView(dTbl業務管理, 条件, "", DataViewRowState.CurrentRows)
        If dView業務管理X.Count = 0 Then
            dTbl業務管理.Rows.Add()
            dView業務管理X = New DataView(dTbl業務管理, "", "", DataViewRowState.CurrentRows)
            row = dView業務管理X.Count - 1
            dView業務管理X(row)("プロジェクト番号") = "22-299"
            dView業務管理X(row)("プロジェクト名") = "J-CTD（非臨床パート）のQC"
            dView業務管理X(row)("見積書番号") = "20220902"
            dView業務管理X(row)("スタッフ名") = "未定"
            dView業務管理X(row)("業務内容") = "全体"
            dView業務管理X(row)("開始予定") = "2022-10-17"
            dView業務管理X(row)("終了予定") = "2022-11-21"
        End If


        Try
            dAdp業務管理.Update(dTbl業務管理)
        Catch ex As Exception
            cn.Close()
        End Try
        cn.Close()
        Stop



    End Sub
End Class
