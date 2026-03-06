Public Class 業務日程表
    Private xlapp As Object
    Private xlbook As Object         '読み込み用
    Private xlsheet As Object

    '===============================================================================
    '
    '   ＥＸＣＥＬ業務日程表作成
    '
    '===============================================================================
    Private Sub 業務日程表作成初期化_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor

        '    Dim sql As String

        Call ExcelDel()
        Application.DoEvents()
        '===============================================================================
        '    営業管理設定
        '===============================================================================
        dAdp営業管理 = New SqlClient.SqlDataAdapter("SELECT * From 営業管理", cn)
        dTbl営業管理 = New DataTable
        cn.Open()
        dAdp営業管理.Fill(dTbl営業管理)
        cn.Close()
        '===============================================================================
        '    業務管理表作成
        '===============================================================================
        dTbl業務管理 = New DataTable
        
        dAdp業務管理 = New SqlClient.SqlDataAdapter("SELECT * From 業務管理", cn)
   
        dTbl業務管理 = New DataTable
        cn.Open()
        dAdp業務管理.Fill(dTbl業務管理)
        cn.Close()

        Me.Cursor = System.Windows.Forms.Cursors.Default
    End Sub
    '===============================================================================
    '
    '   ＥＸＣＥＬ業務日程表作成
    '
    '===============================================================================
    Private Sub 業務日程表作成(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim プロジェクト番号, プロジェクト名, 顧客名, 見積書番号, 条件 As String
        Dim プロジェクト番号B As String
        Dim 全体担当者 As String

        Dim Erow, row営業管理, row業務管理, page, pExrow As Integer
        '===============================================================================
        '    業務日程表ファイルコピーして作成
        '===============================================================================

        Dim TempFile As String = "Tmp業務日程表.xls"
        ''Dim WorkFile As String =ccs+ "\" + TempFile


        Dim WorkFile As String = ccS + "\" + TempFile


        If System.IO.File.Exists(WorkFile) Then System.IO.File.Delete(WorkFile)
        System.IO.File.Copy(BaseDir + "Template\" + TempFile, WorkFile)

        Call ExcelDel()


        '===============================================================================
        '       データベース設定
        '===============================================================================
        Dim 開始番号 As String = 年度 + "-000"
        Dim 最終番号 As String = 年度 + "-999"


        
        条件 = "(プロジェクト番号 > '" + 開始番号 + "' and プロジェクト番号 < '" + 最終番号 + "') and 受注状況='受注'"
        dView営業管理 = New DataView(dTbl営業管理, 条件, "プロジェクト番号 ASC", DataViewRowState.CurrentRows)


        If dView営業管理.Count - 1 < 0 Then
            Call ExcelDel()
            MsgBox("該当データがありません。")
            Me.Close()
            Exit Sub
        End If


        xlapp = CreateObject("Excel.Application")
        xlapp.DisplayAlerts = False
        xlbook = xlapp.Workbooks.Open(WorkFile)


        xlsheet = xlbook.Sheets("業務日程表")


        ''   xlapp.visible = True

        ProgressBar1.Maximum = dView営業管理.Count - 1
        '===============================================================================
        '    頁コピー()
        '===============================================================================
        page = 1
        pExrow = 0
        '===============================================================================
        '    ヘッダー部分作成
        '===============================================================================
        xlsheet.cells(1, 1) = "20" + 年度 + "年度業務日程表"
        xlsheet.cells(1, 10) = "20" + 年度 + "/04/01"
        '===============================================================================
        '    データ格納
        '===============================================================================
        プロジェクト名 = ""
        プロジェクト番号B = dView営業管理(0)("プロジェクト番号")


        For row営業管理 = 0 To dView営業管理.Count - 1
            ProgressBar1.Value = row営業管理
            プロジェクト番号 = dView営業管理(row営業管理)("プロジェクト番号")






            If row営業管理 > 0 Then プロジェクト番号B = dView営業管理(row営業管理 - 1)("プロジェクト番号")




            顧客名 = dView営業管理(row営業管理)("顧客名")

            条件 = "プロジェクト番号='" + プロジェクト番号 + "' and 見積書番号='------'"

            dView営業管理X = New DataView(dTbl営業管理, 条件, "", DataViewRowState.CurrentRows)
            プロジェクト名 = dView営業管理X(0)("プロジェクト名")



            全体担当者 = dView営業管理X(0)("担当者")

            If Not IsDBNull(dView営業管理(row営業管理)("見積書番号")) Then
                見積書番号 = dView営業管理(row営業管理)("見積書番号")
                dView業務管理 = New DataView(dTbl業務管理, "見積書番号 ='" + 見積書番号 + "'", "", DataViewRowState.CurrentRows)

                For row業務管理 = 0 To dView業務管理.Count - 1


                    If プロジェクト番号 <> プロジェクト番号B And pExrow > 0 Then
                        プロジェクト番号B = プロジェクト番号
                        pExrow = pExrow + 1
                    End If
                    pExrow = pExrow + 1
                    '===============================================================================
                    '    データセット
                    '===============================================================================
                    Erow = pExrow + 13
                    xlsheet.cells(Erow, 1) = プロジェクト番号
                    xlsheet.cells(Erow, 2) = 顧客名

                    If Not IsDBNull(dView業務管理(row業務管理)("業務内容")) Then
                        If dView業務管理(row業務管理)("業務内容") = "全体" Then
                            xlsheet.cells(Erow, 3) = プロジェクト名
                        Else
                            xlsheet.cells(Erow, 3) = dView業務管理(row業務管理)("プロジェクト名") ''プロジェクト名
                        End If
                    End If

                    xlsheet.cells(Erow, 4) = Nothing
                    xlsheet.cells(Erow, 5) = Nothing
                    xlsheet.cells(Erow, 6) = Nothing
                    xlsheet.cells(Erow, 7) = Nothing
                    xlsheet.cells(Erow, 8) = Nothing
                    xlsheet.cells(Erow, 9) = Nothing
                    xlsheet.cells(Erow, 10) = Nothing
                    xlsheet.cells(Erow, 11) = Nothing
                    xlsheet.cells(Erow, 12) = Nothing
                    If Not IsDBNull(dView業務管理(row業務管理)("業務内容")) Then xlsheet.cells(Erow, 4) = dView業務管理(row業務管理)("業務内容")
                    If Not IsDBNull(dView業務管理(row業務管理)("スタッフ名")) Then
                        xlsheet.cells(Erow, 5) = dView業務管理(row業務管理)("スタッフ名")
                    Else
                        xlsheet.cells(Erow, 5) = 全体担当者
                    End If
                    If Not IsDBNull(dView業務管理(row業務管理)("支払金額")) Then xlsheet.cells(Erow, 6) = dView業務管理(row業務管理)("支払金額")
                    If Not IsDBNull(dView業務管理(row業務管理)("支払予定日")) Then xlsheet.cells(Erow, 7) = dView業務管理(row業務管理)("支払予定日")
                    If Not IsDBNull(dView業務管理(row業務管理)("開始予定")) Then xlsheet.cells(Erow, 8) = dView業務管理(row業務管理)("開始予定")
                    If Not IsDBNull(dView業務管理(row業務管理)("開始実績")) Then xlsheet.cells(Erow, 9) = dView業務管理(row業務管理)("開始実績")
                    If Not IsDBNull(dView業務管理(row業務管理)("終了予定")) Then xlsheet.cells(Erow, 10) = dView業務管理(row業務管理)("終了予定")
                    If Not IsDBNull(dView業務管理(row業務管理)("終了実績")) Then xlsheet.cells(Erow, 11) = dView業務管理(row業務管理)("終了実績")
                Next
            End If
        Next
        Erow = Erow + 10
        xlsheet.Range(Trim(Str(Erow)) & ":2000").delete()



        xlsheet = xlbook.Sheets("キャンセルプロジェクト")

        '===============================================================================
        '       データベース設定
        '===============================================================================


        条件 = "(プロジェクト番号 > '" + 開始番号 + "' and プロジェクト番号 < '" + 最終番号 + "') and 受注状況='キャンセル'"


        dView営業管理 = New DataView(dTbl営業管理, 条件, "プロジェクト番号 ASC", DataViewRowState.CurrentRows)


        '===============================================================================
        '    頁コピー()
        '===============================================================================
        page = 1
        pExrow = 0

        '===============================================================================
        '    データ格納
        '===============================================================================

        If dView営業管理.Count > 0 Then
            プロジェクト番号B = dView営業管理(0)("プロジェクト番号")
        End If


        For row営業管理 = 0 To dView営業管理.Count - 1
            プロジェクト番号 = dView営業管理(row営業管理)("プロジェクト番号")
            If row営業管理 > 0 Then プロジェクト番号B = dView営業管理(row営業管理 - 1)("プロジェクト番号")
            顧客名 = dView営業管理(row営業管理)("顧客名")

            プロジェクト名 = dView営業管理(row営業管理)("プロジェクト名")
            If Not IsDBNull(dView営業管理(row営業管理)("見積書番号")) Then
                見積書番号 = dView営業管理(row営業管理)("見積書番号")
                dView業務管理 = New DataView(dTbl業務管理, "見積書番号 ='" + 見積書番号 + "'", "", DataViewRowState.CurrentRows)

                For row業務管理 = 0 To dView業務管理.Count - 1
                    If プロジェクト番号 <> プロジェクト番号B And pExrow > 0 Then
                        プロジェクト番号B = プロジェクト番号
                        ''   pExrow = pExrow + 1
                    End If
                    pExrow = pExrow + 1
                    '===============================================================================
                    '    データセット
                    '===============================================================================
                    Erow = pExrow + 3
                    xlsheet.cells(Erow, 1) = プロジェクト番号
                    xlsheet.cells(Erow, 2) = 顧客名
                    xlsheet.cells(Erow, 3) = プロジェクト名
                    If Not IsDBNull(dView業務管理(row業務管理)("スタッフ名")) Then xlsheet.cells(Erow, 4) = dView業務管理(row業務管理)("スタッフ名")
                    If Not IsDBNull(dView業務管理(row業務管理)("開始予定")) Then xlsheet.cells(Erow, 5) = dView業務管理(row業務管理)("開始予定")
                    If Not IsDBNull(dView業務管理(row業務管理)("終了予定")) Then xlsheet.cells(Erow, 6) = dView業務管理(row業務管理)("終了予定")
                    If Not IsDBNull(dView業務管理(row業務管理)("備考")) Then xlsheet.cells(Erow, 7) = dView業務管理(row業務管理)("備考")
                Next
            End If
        Next




        xlsheet = xlbook.Sheets("未定プロジェクト（No取得）")

        '===============================================================================
        '       データベース設定
        '===============================================================================


        条件 = "(プロジェクト番号 > '" + 開始番号 + "' and プロジェクト番号 < '" + 最終番号 + "') and 受注状況='未定'"


        dView営業管理 = New DataView(dTbl営業管理, 条件, "プロジェクト番号 ASC", DataViewRowState.CurrentRows)


        page = 1
        pExrow = 0

        '===============================================================================
        '    データ格納
        '===============================================================================
        
        If dView営業管理.Count > 0 Then
            プロジェクト番号B = dView営業管理(0)("プロジェクト番号")
        End If



        For row営業管理 = 0 To dView営業管理.Count - 1
            プロジェクト番号 = dView営業管理(row営業管理)("プロジェクト番号")
            If row営業管理 > 0 Then プロジェクト番号B = dView営業管理(row営業管理 - 1)("プロジェクト番号")
            顧客名 = dView営業管理(row営業管理)("顧客名")

            プロジェクト名 = dView営業管理(row営業管理)("プロジェクト名")
            If Not IsDBNull(dView営業管理(row営業管理)("見積書番号")) Then
                見積書番号 = dView営業管理(row営業管理)("見積書番号")
                dView業務管理 = New DataView(dTbl業務管理, "見積書番号 ='" + 見積書番号 + "'", "", DataViewRowState.CurrentRows)

                For row業務管理 = 0 To dView業務管理.Count - 1
                    If プロジェクト番号 <> プロジェクト番号B And pExrow > 0 Then
                        プロジェクト番号B = プロジェクト番号
                        ''    pExrow = pExrow + 1
                    End If
                    pExrow = pExrow + 1
                    '===============================================================================
                    '    データセット
                    '===============================================================================
                    Erow = pExrow + 3
                    xlsheet.cells(Erow, 1) = プロジェクト番号
                    xlsheet.cells(Erow, 2) = 顧客名
                    xlsheet.cells(Erow, 3) = プロジェクト名
                    If Not IsDBNull(dView業務管理(row業務管理)("スタッフ名")) Then xlsheet.cells(Erow, 4) = dView業務管理(row業務管理)("スタッフ名")
                    If Not IsDBNull(dView業務管理(row業務管理)("開始予定")) Then xlsheet.cells(Erow, 5) = dView業務管理(row業務管理)("開始予定")
                    If Not IsDBNull(dView業務管理(row業務管理)("終了予定")) Then xlsheet.cells(Erow, 6) = dView業務管理(row業務管理)("終了予定")
                    If Not IsDBNull(dView業務管理(row業務管理)("備考")) Then xlsheet.cells(Erow, 7) = dView業務管理(row業務管理)("備考")
                Next
            End If
        Next



        xlsheet = xlbook.Sheets("仮登録")

        '===============================================================================
        '       データベース設定
        '===============================================================================

        条件 = "(プロジェクト番号 > '00-000' and プロジェクト番号 < '00-999')"


        dView営業管理 = New DataView(dTbl営業管理, 条件, "プロジェクト番号 ASC", DataViewRowState.CurrentRows)

        '===============================================================================
        '    頁コピー()
        '===============================================================================

        page = 1
        pExrow = 0

        '===============================================================================
        '    データ格納
        '===============================================================================

        If dView営業管理.Count > 0 Then
            プロジェクト番号B = dView営業管理(0)("プロジェクト番号")
        End If


        For row営業管理 = 0 To dView営業管理.Count - 1
            プロジェクト番号 = dView営業管理(row営業管理)("プロジェクト番号")
            If row営業管理 > 0 Then プロジェクト番号B = dView営業管理(row営業管理 - 1)("プロジェクト番号")
            顧客名 = dView営業管理(row営業管理)("顧客名")

            プロジェクト名 = dView営業管理(row営業管理)("プロジェクト名")
            If Not IsDBNull(dView営業管理(row営業管理)("見積書番号")) Then
                見積書番号 = dView営業管理(row営業管理)("見積書番号")
                dView業務管理 = New DataView(dTbl営業管理, "見積書番号 ='" + 見積書番号 + "'", "", DataViewRowState.CurrentRows)

                If プロジェクト番号 <> プロジェクト番号B And pExrow > 0 Then
                    プロジェクト番号B = プロジェクト番号
                    ''     pExrow = pExrow + 1
                End If
                pExrow = pExrow + 1
                '===============================================================================
                '    データセット
                '===============================================================================
                Erow = pExrow + 3
                xlsheet.cells(Erow, 1) = プロジェクト番号
                xlsheet.cells(Erow, 2) = 顧客名
                xlsheet.cells(Erow, 3) = プロジェクト名
                If Not IsDBNull(dView営業管理(row営業管理)("担当者")) Then xlsheet.cells(Erow, 4) = dView営業管理(row営業管理)("担当者")
                If Not IsDBNull(dView営業管理(row営業管理)("開始予定日")) Then xlsheet.cells(Erow, 5) = dView営業管理(row営業管理)("開始予定日")
                If Not IsDBNull(dView営業管理(row営業管理)("終了予定日")) Then xlsheet.cells(Erow, 6) = dView営業管理(row営業管理)("終了予定日")
                If Not IsDBNull(dView営業管理(row営業管理)("備考")) Then xlsheet.cells(Erow, 7) = dView営業管理(row営業管理)("備考")
            End If
        Next
        'Erow = Erow + 10
        'xlsheet.Range(Trim(Str(Erow)) & ":700").delete()



        ''xlapp.visible = True

        xlsheet = xlbook.Sheets("内部資料")


        '===============================================================================
        '       データベース設定
        '===============================================================================
 


        条件 = "(プロジェクト番号 > '" + 開始番号 + "' and プロジェクト番号 < '" + 最終番号 + "') and 受注状況='受注'"
        dView営業管理 = New DataView(dTbl営業管理, 条件, "プロジェクト番号 ASC", DataViewRowState.CurrentRows)


        If dView営業管理.Count - 1 < 0 Then
            Call ExcelDel()
            MsgBox("該当データがありません。")
            Me.Close()
            Exit Sub
        End If
        ''   xlapp.visible = True

        ProgressBar1.Maximum = dView営業管理.Count - 1
        '===============================================================================
        '    頁コピー()
        '===============================================================================
        page = 1
        pExrow = 0
        '===============================================================================
        '    ヘッダー部分作成
        '===============================================================================
        xlsheet.cells(1, 1) = "20" + 年度 + "年度業務日程表"
        xlsheet.cells(1, 7) = "20" + 年度 + "/04/01"
        '===============================================================================
        '    データ格納
        '===============================================================================
        プロジェクト名 = ""
        プロジェクト番号B = dView営業管理(0)("プロジェクト番号")

        For row営業管理 = 0 To dView営業管理.Count - 1



            ProgressBar1.Value = row営業管理
            プロジェクト番号 = dView営業管理(row営業管理)("プロジェクト番号")

            If row営業管理 > 0 Then プロジェクト番号B = dView営業管理(row営業管理 - 1)("プロジェクト番号")




            顧客名 = dView営業管理(row営業管理)("顧客名")

            条件 = "プロジェクト番号='" + プロジェクト番号 + "' and 見積書番号='------'"

            dView営業管理X = New DataView(dTbl営業管理, 条件, "", DataViewRowState.CurrentRows)
            プロジェクト名 = dView営業管理X(0)("プロジェクト名")
            全体担当者 = dView営業管理X(0)("担当者")

            If Not IsDBNull(dView営業管理(row営業管理)("見積書番号")) Then
                見積書番号 = dView営業管理(row営業管理)("見積書番号")
                dView業務管理 = New DataView(dTbl業務管理, "業務内容='全体' AND 見積書番号 ='" + 見積書番号 + "'", "", DataViewRowState.CurrentRows)

                For row業務管理 = 0 To dView業務管理.Count - 1

                    '===============================================================================
                    If IsDBNull(dView業務管理(row業務管理)("終了実績")) Then
                        '===============================================================================










                        pExrow = pExrow + 1
                        '===============================================================================
                        '    データセット
                        '===============================================================================
                        Erow = pExrow + 4
                        xlsheet.cells(Erow, 1) = プロジェクト番号
                        xlsheet.cells(Erow, 2) = 顧客名

                        If Not IsDBNull(dView業務管理(row業務管理)("業務内容")) Then
                            If dView業務管理(row業務管理)("業務内容") = "全体" Then
                                xlsheet.cells(Erow, 3) = プロジェクト名
                            Else
                                xlsheet.cells(Erow, 3) = dView業務管理(row業務管理)("プロジェクト名") ''プロジェクト名
                            End If
                        End If

                        xlsheet.cells(Erow, 4) = Nothing
                        xlsheet.cells(Erow, 5) = Nothing
                        xlsheet.cells(Erow, 6) = Nothing
                        xlsheet.cells(Erow, 7) = Nothing
                        xlsheet.cells(Erow, 8) = Nothing
                        xlsheet.cells(Erow, 9) = Nothing
                        xlsheet.cells(Erow, 10) = Nothing
                        xlsheet.cells(Erow, 11) = Nothing
                        xlsheet.cells(Erow, 12) = Nothing
                        '4

                        If Not IsDBNull(dView業務管理(row業務管理)("スタッフ名")) Then
                            xlsheet.cells(Erow, 4) = dView業務管理(row業務管理)("スタッフ名")
                        Else
                            xlsheet.cells(Erow, 4) = 全体担当者
                        End If
                        '   If Not IsDBNull(dView業務管理(row業務管理)("支払金額")) Then xlsheet.cells(Erow, 6) = dView業務管理(row業務管理)("支払金額")
                        '   If Not IsDBNull(dView業務管理(row業務管理)("支払予定日")) Then xlsheet.cells(Erow, 7) = dView業務管理(row業務管理)("支払予定日")
                        If Not IsDBNull(dView業務管理(row業務管理)("開始予定")) Then xlsheet.cells(Erow, 5) = dView業務管理(row業務管理)("開始予定")
                        If Not IsDBNull(dView業務管理(row業務管理)("開始実績")) Then xlsheet.cells(Erow, 6) = dView業務管理(row業務管理)("開始実績")
                        If Not IsDBNull(dView業務管理(row業務管理)("終了予定")) Then xlsheet.cells(Erow, 7) = dView業務管理(row業務管理)("終了予定")
                        If Not IsDBNull(dView業務管理(row業務管理)("終了実績")) Then xlsheet.cells(Erow, 8) = dView業務管理(row業務管理)("終了実績")
                    End If













                    '===============================================================================

                    ''
                Next
            End If
        Next
        Erow = Erow + 10
        xlsheet.Range(Trim(Str(Erow)) & ":2000").delete()











        xlsheet = xlbook.Sheets("稼働中プロジェクト")


        '===============================================================================
        '       データベース設定
        '===============================================================================



        条件 = "(プロジェクト番号 > '" + 開始番号 + "' and プロジェクト番号 < '" + 最終番号 + "') and 受注状況='受注'"
        dView営業管理 = New DataView(dTbl営業管理, 条件, "プロジェクト番号 ASC", DataViewRowState.CurrentRows)




        If dView営業管理.Count - 1 < 0 Then
            Call ExcelDel()
            MsgBox("該当データがありません。")
            Me.Close()
            Exit Sub
        End If
        ''   xlapp.visible = True

        ProgressBar1.Maximum = dView営業管理.Count - 1
        '===============================================================================
        '    頁コピー()
        '===============================================================================
        page = 1
        pExrow = 0
        '===============================================================================
        '    ヘッダー部分作成
        '===============================================================================
        xlsheet.cells(1, 1) = "20" + 年度 + "年度業務日程表"
        xlsheet.cells(1, 10) = "20" + 年度 + "/04/01"
        '===============================================================================
        '    データ格納
        '===============================================================================
        プロジェクト名 = ""
        プロジェクト番号B = dView営業管理(0)("プロジェクト番号")

        For row営業管理 = 0 To dView営業管理.Count - 1
            ProgressBar1.Value = row営業管理
            プロジェクト番号 = dView営業管理(row営業管理)("プロジェクト番号")

            If row営業管理 > 0 Then プロジェクト番号B = dView営業管理(row営業管理 - 1)("プロジェクト番号")




            顧客名 = dView営業管理(row営業管理)("顧客名")

            条件 = "プロジェクト番号='" + プロジェクト番号 + "' and 見積書番号='------'"

            dView営業管理X = New DataView(dTbl営業管理, 条件, "", DataViewRowState.CurrentRows)
            プロジェクト名 = dView営業管理X(0)("プロジェクト名")
            全体担当者 = dView営業管理X(0)("担当者")

            If Not IsDBNull(dView営業管理(row営業管理)("見積書番号")) Then
                見積書番号 = dView営業管理(row営業管理)("見積書番号")
                dView業務管理 = New DataView(dTbl業務管理, "終了実績 IS NULL and 見積書番号 ='" + 見積書番号 + "'", "", DataViewRowState.CurrentRows)

                For row業務管理 = 0 To dView業務管理.Count - 1
                    If プロジェクト番号 <> プロジェクト番号B And pExrow > 0 Then
                        プロジェクト番号B = プロジェクト番号
                        pExrow = pExrow + 1
                    End If
                    pExrow = pExrow + 1
                    '===============================================================================
                    '    データセット
                    '===============================================================================
                    Erow = pExrow + 13
                    xlsheet.cells(Erow, 1) = プロジェクト番号
                    xlsheet.cells(Erow, 2) = 顧客名

                    If Not IsDBNull(dView業務管理(row業務管理)("業務内容")) Then
                        If dView業務管理(row業務管理)("業務内容") = "全体" Then
                            xlsheet.cells(Erow, 3) = プロジェクト名
                        Else
                            xlsheet.cells(Erow, 3) = dView業務管理(row業務管理)("プロジェクト名") ''プロジェクト名
                        End If
                    End If

                    xlsheet.cells(Erow, 4) = Nothing
                    xlsheet.cells(Erow, 5) = Nothing
                    xlsheet.cells(Erow, 6) = Nothing
                    xlsheet.cells(Erow, 7) = Nothing
                    xlsheet.cells(Erow, 8) = Nothing
                    xlsheet.cells(Erow, 9) = Nothing
                    xlsheet.cells(Erow, 10) = Nothing
                    xlsheet.cells(Erow, 11) = Nothing
                    xlsheet.cells(Erow, 12) = Nothing
                    If Not IsDBNull(dView業務管理(row業務管理)("業務内容")) Then xlsheet.cells(Erow, 4) = dView業務管理(row業務管理)("業務内容")
                    If Not IsDBNull(dView業務管理(row業務管理)("スタッフ名")) Then
                        xlsheet.cells(Erow, 5) = dView業務管理(row業務管理)("スタッフ名")
                    Else
                        xlsheet.cells(Erow, 5) = 全体担当者
                    End If
                    If Not IsDBNull(dView業務管理(row業務管理)("支払金額")) Then xlsheet.cells(Erow, 6) = dView業務管理(row業務管理)("支払金額")
                    If Not IsDBNull(dView業務管理(row業務管理)("支払予定日")) Then xlsheet.cells(Erow, 7) = dView業務管理(row業務管理)("支払予定日")
                    If Not IsDBNull(dView業務管理(row業務管理)("開始予定")) Then xlsheet.cells(Erow, 8) = dView業務管理(row業務管理)("開始予定")
                    If Not IsDBNull(dView業務管理(row業務管理)("開始実績")) Then xlsheet.cells(Erow, 9) = dView業務管理(row業務管理)("開始実績")
                    If Not IsDBNull(dView業務管理(row業務管理)("終了予定")) Then xlsheet.cells(Erow, 10) = dView業務管理(row業務管理)("終了予定")
                    If Not IsDBNull(dView業務管理(row業務管理)("終了実績")) Then xlsheet.cells(Erow, 11) = dView業務管理(row業務管理)("終了実績")
                Next
            End If
        Next
        Erow = Erow + 10
        xlsheet.Range(Trim(Str(Erow)) & ":2000").delete()




        xlsheet = xlbook.Sheets("業務日程表")
        xlapp.visible = True
        ' ===============================================================================
        '    終了メッセージ
        '===============================================================================
        Me.Close()
    End Sub


End Class