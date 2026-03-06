Public Class 総務年間業務計画表
    Public row, col As Integer
    Dim a

    '===============================================================================
    '
    '   ＥＸＣＥＬ業務日程表作成
    '
    '===============================================================================
    Private Sub ＥＸＣＥＬ業務日程表作成_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor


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
        dAdp業務管理 = New SqlClient.SqlDataAdapter("SELECT * From 業務管理 WHERE 備考='ﾚ'", cn)

        cn.Open()
        dAdp業務管理.Fill(dTbl業務管理)
        cn.Close()

        Me.Cursor = System.Windows.Forms.Cursors.Default
    End Sub
    '===============================================================================
    '
    '   ＥＸＣＥＬ年間業務計画書作成
    '
    '===============================================================================
    Private Sub 作成開始(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim 見積書番号 As String
        Dim Erow, NoMax, Kno, EXno, page, 入金予定額, row営業, i As Integer
        Dim 請求予定日, 入金予定日 As Date
        Dim 請求日, 入金日 As Date
        Dim 入金額, 未入金額 As Integer
        '===============================================================================
        '    表示プロジェクト抽出
        '===============================================================================
        Dim 開始番号 As String = 年度 + "-001"
        Dim 最終番号 As String = 年度 + "-999"
        Dim Date0 As Date = "2001/01/01"
        Dim 支払金額 As Integer
        Dim 支払予定日, 支払予定日N(50), 支払日, 支払日N(50) As Date
        Dim 未払額N(50), 支払額N(EXno + 50) As Integer

        Dim 条件 As String = "プロジェクト番号 >= '" + 開始番号 + "' and プロジェクト番号 < '" + 最終番号 + "'"

        条件 = 条件 + " and 受注状況 = '受注'"
        dView営業管理 = New DataView(dTbl営業管理, 条件, "プロジェクト番号 ASC", DataViewRowState.CurrentRows)
        '===============================================================================
        '    業務日程表ファイルコピーして作成
        '===============================================================================
        Dim TempFile As String = "Tmp年間業務計画表.xls"
        Dim WorkFile As String = ccS + "\" + TempFile
        Dim 入金予定額在り As Boolean = False
        Dim 入金額在り As Boolean = False

        Dim 消費税率 As Double

        Dim デバック As String
        Dim file_pass As String



        Call ExcelDel()
        If System.IO.File.Exists(WorkFile) Then System.IO.File.Delete(WorkFile)
        System.IO.File.Copy(BaseDir + "Template\" + TempFile, WorkFile)
        xlapp = CreateObject("Excel.Application")
        xlapp.DisplayAlerts = False
        xlbook = xlapp.Workbooks.Open(WorkFile)

        ''   xlapp.visible = True

        xlsheet = xlbook.Sheets(1)
        xlsheet.rows(14).copy()
        xlsheet.cells(2, 10) = "20" + 年度 + "年度"
        Erow = 6 : page = 0
        '' xlapp.visible = True
        '===============================================================================
        '    業務企画表作成
        '===============================================================================
        NoMax = dView営業管理.Count
        ProgressBar1.Maximum = NoMax
        '===============================================================================
        '    0
        '===============================================================================
        For row営業 = 0 To dView営業管理.Count - 1
            Kno = 0
            ProgressBar1.Value = row営業

            '===============================================================================
            '    
            '===============================================================================
            Label2.Text = Str(row営業) + "/" + Str(dView営業管理.Count - 1)
            Application.DoEvents()



            EXno = EXno + 3
            消費税率 = 9999

            If IsDBNull(dView営業管理(row営業)("税率")) Then
                消費税率 = 0.05
            Else
                消費税率 = Val(dView営業管理(row営業)("税率")) * 0.01

            End If

            If 消費税率 <> 0.08 Then
                消費税率 = 0.05
            End If

            xlsheet.cells(EXno + 3, 1).value = dView営業管理(row営業)("プロジェクト番号")
            xlsheet.cells(EXno + 3, 2).value = dView営業管理(row営業)("顧客名")
            xlsheet.cells(EXno + 3, 3).value = dView営業管理(row営業)("プロジェクト名")


            If 1 = 2 Then
                If dView営業管理(row営業)("プロジェクト番号") = "17-094" Then
                    デバック = "検索"

                    FileClose(1)
                    file_pass = System.Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)
                    FileOpen(1, file_pass & "\エラー情報.txt", OpenMode.Output)

                Else
                    デバック = ""

                    FileClose(1)
                End If

            End If

            If 1 = 2 Then



                file_pass = System.Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)
                FileOpen(1, file_pass & "\エラー情報.txt", OpenMode.Output)
                Print(1, dView営業管理(row営業)("プロジェクト番号") + vbCrLf)
                FileClose(1)


            End If





            '===============================================================================
            '    見積書単位登録
            '===============================================================================
            xlsheet.cells(EXno + 3, 4).value = dView営業管理(row営業)("見積発行日")
            xlsheet.cells(EXno + 3, 5).value = dView営業管理(row営業)("契約日")
            If Not IsDBNull(dView営業管理(row営業)("契約額")) Then
                If dView営業管理(row営業)("契約額") >= 0 Then
                    xlsheet.cells(EXno + 3, 6).value = Format(dView営業管理(row営業)("契約額"), "0")
                End If
            End If
            If デバック = "検索" Then Print(1, "見積書単位登録" + vbCrLf)

            '===============================================================================
            '    入金登録（1回目)）
            '===============================================================================
            請求予定日 = Nothing : 入金予定日 = Nothing : 入金予定額 = 0
            入金予定額在り = False : 入金額在り = False

            請求日 = Nothing : 入金日 = Nothing : 入金額 = 0
            If Not IsDBNull(dView営業管理(row営業)("請求予定日1")) Then 請求予定日 = dView営業管理(row営業)("請求予定日1")
            If Not IsDBNull(dView営業管理(row営業)("入金予定日1")) Then 入金予定日 = dView営業管理(row営業)("入金予定日1")
            If Not IsDBNull(dView営業管理(row営業)("入金予定額1")) Then
                If dView営業管理(row営業)("入金予定額1") >= 0 Then
                    入金予定額 = Format(dView営業管理(row営業)("入金予定額1"), "0")
                    入金予定額在り = True
                End If
            End If

            If Not IsDBNull(dView営業管理(row営業)("請求日1")) Then 請求日 = dView営業管理(row営業)("請求日1")
            If Not IsDBNull(dView営業管理(row営業)("入金日1")) Then 入金日 = dView営業管理(row営業)("入金日1") : 入金額在り = True
            If Not IsDBNull(dView営業管理(row営業)("入金額1")) Then 入金額 = dView営業管理(row営業)("入金額1")

            If デバック = "検索" Then Print(1, "入金登録（1回目)）" + vbCrLf)

            '===============================================================================
            '    未請求
            '===============================================================================
            If 請求日 = Nothing Then
                If 請求予定日 > Date0 Then xlsheet.cells(EXno + 3 + Kno, 7).value = Format(請求予定日, "yyyy/M/d")
                If 入金予定額 > 0 Then xlsheet.cells(EXno + 3 + Kno, 8).value = Format(Val(入金予定額) + (Val(入金予定額) * 消費税率), "0")
                If 入金予定日 > Date0 Then xlsheet.cells(EXno + 3 + Kno, 9).value = Format(入金予定日, "yyyy/M/d")
            End If
            If デバック = "検索" Then Print(1, "未請求" + vbCrLf)

            '===============================================================================
            '    入金前
            '===============================================================================
            If 請求日 <> Nothing Then
                If 請求日 > Date0 Then xlsheet.cells(EXno + 3 + Kno, 10).value = Format(請求日, "yyyy/M/d")
                If 入金予定額在り = True Then
                    xlsheet.cells(EXno + 3 + Kno, 11).value = Format(Val(入金予定額) + (Val(入金予定額) * 消費税率), "0")
                End If
                If 入金日 = Nothing Then xlsheet.cells(EXno + 3 + Kno, 12).value = Format(入金予定日, "yyyy/M/d")
            End If

            If デバック = "検索" Then Print(1, "入金前" + vbCrLf)

            '===============================================================================
            '    入金済み
            '===============================================================================
            If 入金日 <> Nothing Then
                未入金額 = 入金予定額 + (入金予定額 * 消費税率) - 入金額
                If 入金日 > Date0 Then xlsheet.cells(EXno + 3 + Kno, 13).value = Format(入金日, "yyyy/M/d")
                If 入金額在り = True Then xlsheet.cells(EXno + 3 + Kno, 14).value = Format(Val(入金額), "0") '◆◆◆◆◆◆◆
                If 未入金額 > 0 Then
                    xlsheet.cells(EXno + 3 + Kno, 15).value = Format(Val(未入金額), "0")
                End If
            End If
            Kno = Kno + 1
            If デバック = "検索" Then Print(1, "入金済み" + vbCrLf)


            '===============================================================================
            '    入金登録（2回目)）
            '===============================================================================
            請求予定日 = Nothing : 入金予定日 = Nothing : 入金予定額 = 0
            請求日 = Nothing : 入金日 = Nothing : 入金額 = 0
            入金予定額在り = False : 入金額在り = False

            If Not IsDBNull(dView営業管理(row営業)("請求予定日2")) Then 請求予定日 = dView営業管理(row営業)("請求予定日2")
            If Not IsDBNull(dView営業管理(row営業)("入金予定日2")) Then 入金予定日 = dView営業管理(row営業)("入金予定日2")

            If Not IsDBNull(dView営業管理(row営業)("入金予定額2")) Then
                If dView営業管理(row営業)("入金予定額2") >= 0 Then
                    入金予定額 = Format(dView営業管理(row営業)("入金予定額2"), "0")
                    入金予定額在り = True
                End If
            End If
            If Not IsDBNull(dView営業管理(row営業)("請求日2")) Then 請求日 = dView営業管理(row営業)("請求日2")
            If Not IsDBNull(dView営業管理(row営業)("入金日2")) Then 入金日 = dView営業管理(row営業)("入金日2")
            If Not IsDBNull(dView営業管理(row営業)("入金額2")) Then 入金額 = dView営業管理(row営業)("入金額2") : 入金額在り = True

            If デバック = "検索" Then Print(1, "入金登録（2回目)）" + vbCrLf)

            '===============================================================================
            '    未請求
            '===============================================================================
            If 請求日 = Nothing Then
                If 請求予定日 > Date0 Then xlsheet.cells(EXno + 3 + Kno, 7).value = Format(請求予定日, "yyyy/M/d")
                If 入金予定額 > 0 Then xlsheet.cells(EXno + 3 + Kno, 8).value = Format(Val(入金予定額) * (1 + 消費税率), "0")
                If 入金予定日 > Date0 Then xlsheet.cells(EXno + 3 + Kno, 9).value = Format(入金予定日, "yyyy/M/d")
            End If

            If デバック = "検索" Then Print(1, "未請求" + vbCrLf)

            '===============================================================================
            '    入金前
            '===============================================================================
            If 請求日 <> Nothing Then
                If 請求日 > Date0 Then xlsheet.cells(EXno + 3 + Kno, 10).value = Format(請求日, "yyyy/M/d")
                If 入金予定額在り = True Then xlsheet.cells(EXno + 3 + Kno, 11).value = Format(Val(入金予定額) + (Val(入金予定額) * 消費税率), "0") '◆◆◆◆◆◆◆
                If 入金日 = Nothing Then xlsheet.cells(EXno + 3 + Kno, 12).value = Format(入金予定日, "yyyy/M/d")
            End If

            If デバック = "検索" Then Print(1, " 入金前" + vbCrLf)

            '===============================================================================
            '    入金済み
            '===============================================================================
            If 入金日 <> Nothing Then
                未入金額 = 入金予定額 + (入金予定額 * 消費税率) - 入金額
                If 入金日 > Date0 Then xlsheet.cells(EXno + 3 + Kno, 13).value = Format(入金日, "yyyy/M/d")
                If 入金額在り = True Then xlsheet.cells(EXno + 3 + Kno, 14).value = Format(Val(入金額), "0") '◆◆◆◆◆◆◆
                If 未入金額 > 0 Then xlsheet.cells(EXno + 3 + Kno, 15).value = Format(Val(未入金額), "0")
            End If
            Kno = Kno + 1

            If デバック = "検索" Then Print(1, "  入金済み" + vbCrLf)

            '===============================================================================
            '    入金登録（3回目)）
            '===============================================================================
            請求予定日 = Nothing : 入金予定日 = Nothing : 入金予定額 = 0
            請求日 = Nothing : 入金日 = Nothing : 入金額 = 0
            入金予定額在り = False : 入金額在り = False

            If Not IsDBNull(dView営業管理(row営業)("請求予定日3")) Then 請求予定日 = dView営業管理(row営業)("請求予定日3")
            If Not IsDBNull(dView営業管理(row営業)("入金予定日3")) Then 入金予定日 = dView営業管理(row営業)("入金予定日3")

            If Not IsDBNull(dView営業管理(row営業)("入金予定額3")) Then
                If dView営業管理(row営業)("入金予定額3") >= 0 Then
                    入金予定額 = Format(dView営業管理(row営業)("入金予定額3"), "0")
                    入金予定額在り = True
                End If
            End If


            If Not IsDBNull(dView営業管理(row営業)("請求日3")) Then 請求日 = dView営業管理(row営業)("請求日3")
            If Not IsDBNull(dView営業管理(row営業)("入金日3")) Then 入金日 = dView営業管理(row営業)("入金日3")
            If Not IsDBNull(dView営業管理(row営業)("入金額3")) Then 入金額 = dView営業管理(row営業)("入金額3") : 入金額在り = True

            If デバック = "検索" Then Print(1, "入金登録（3回目)）" + vbCrLf)


            '===============================================================================
            '    未請求
            '===============================================================================
            If 請求日 = Nothing Then
                If 請求予定日 > Date0 Then xlsheet.cells(EXno + 3 + Kno, 7).value = Format(請求予定日, "yyyy/M/d")
                If 入金予定額 > 0 Then xlsheet.cells(EXno + 3 + Kno, 8).value = Format(Val(入金予定額) * (1 + 消費税率), "0")
                If 入金予定日 > Date0 Then xlsheet.cells(EXno + 3 + Kno, 9).value = Format(入金予定日, "yyyy/M/d")
            End If

            If デバック = "検索" Then Print(1, "未請求" + vbCrLf)

            '===============================================================================
            '    入金前
            '===============================================================================
            If 請求日 <> Nothing Then
                If 請求日 > Date0 Then xlsheet.cells(EXno + 3 + Kno, 10).value = Format(請求日, "yyyy/M/d")
                If 入金予定額在り = True Then xlsheet.cells(EXno + 3 + Kno, 11).value = Format(Val(入金予定額) + (Val(入金予定額) * 消費税率), "0")
            End If


            If デバック = "検索" Then Print(1, "入金前" + vbCrLf)

            '===============================================================================
            '    入金済み
            '===============================================================================
            If 入金日 <> Nothing Then
                未入金額 = 入金予定額 + (入金予定額 * 消費税率) - 入金額
                If 入金日 > Date0 Then xlsheet.cells(EXno + 3 + Kno, 13).value = Format(入金日, "yyyy/M/d")
                If 入金額在り = True Then xlsheet.cells(EXno + 3 + Kno, 14).value = Format(Val(入金額), "0") '◆◆◆◆◆◆◆
                If 未入金額 > 0 Then xlsheet.cells(EXno + 3 + Kno, 15).value = Format(Val(未入金額), "0")
            End If
            Kno = Kno + 1

            If デバック = "検索" Then Print(1, "入金済み" + vbCrLf)




            '===============================================================================
            '
            '    支払登録
            '
            '===============================================================================
            見積書番号 = dView営業管理(row営業)("見積書番号")
            dView業務管理 = New DataView(dTbl業務管理, "見積書番号='" + 見積書番号 + "' and 業務内容 <> '全体'", "支払予定日 ASC", DataViewRowState.CurrentRows)

                '===============================================================================
                '    未払い情報
                '===============================================================================
                i = 0
            未払額N(1) = 0 : 未払額N(2) = 0 : 未払額N(3) = 0 : 未払額N(4) = 0 : 未払額N(5) = 0 : 未払額N(6) = 0
            支払予定日N(1) = Nothing
            支払予定日N(2) = Nothing
            支払予定日N(3) = Nothing
            支払予定日N(4) = Nothing
            支払予定日N(5) = Nothing
            支払予定日N(6) = Nothing

            For Me.row = 0 To dView業務管理.Count - 1
                支払金額 = 0
                支払予定日 = Nothing
                支払日 = Nothing
                If Not IsDBNull(dView業務管理(Me.row)("支払金額")) Then 支払金額 = dView業務管理(Me.row)("支払金額")
                If Not IsDBNull(dView業務管理(Me.row)("支払予定日")) Then 支払予定日 = Format(dView業務管理(Me.row)("支払予定日"), "yyyy/M/d")
                If Not IsDBNull(dView業務管理(Me.row)("支払日")) Then 支払日 = Format(dView業務管理(Me.row)("支払日"), "yyyy/M/d")
                If 支払日 = Nothing Then
                    If i = 0 Then
                        i = i + 1
                        支払予定日N(i) = 支払予定日
                        未払額N(i) = 未払額N(i) + 支払金額
                    Else
                        If 支払予定日N(i) = 支払予定日 Then
                            未払額N(i) = 未払額N(i) + 支払金額
                        Else
                            i = i + 1
                            支払予定日N(i) = 支払予定日
                            未払額N(i) = 支払金額
                        End If
                    End If
                End If
            Next
            For i = 1 To 3
                If 支払予定日N(i) <> Nothing Then
                    xlsheet.cells(EXno + 3 + i - 1, 16).value = Format(支払予定日N(i), "yyyy/M")
                    If Val(未払額N(i)) > 0 Then xlsheet.cells(EXno + 3 + i - 1, 17).value = Format(Val(未払額N(i)), "0")
                End If
            Next

            If デバック = "検索" Then Print(1, "未払い情報" + vbCrLf)

            '===============================================================================
            '    支払済み情報
            '===============================================================================
            i = 0
            支払額N(1) = 0 : 支払額N(2) = 0 : 支払額N(3) = 0
            支払日N(1) = Nothing
            支払日N(2) = Nothing
            支払日N(3) = Nothing

            For Me.row = 0 To dView業務管理.Count - 1
                支払金額 = 0
                支払予定日 = Nothing
                支払日 = Nothing
                If Not IsDBNull(dView業務管理(Me.row)("支払金額")) Then 支払金額 = dView業務管理(Me.row)("支払金額")
                If Not IsDBNull(dView業務管理(Me.row)("支払日")) Then 支払日 = dView業務管理(Me.row)("支払日")
                If 支払日 <> Nothing Then
                    If i = 0 Then
                        i = i + 1
                        If i < 4 Then
                            支払日N(i) = 支払日
                            支払額N(i) = 支払額N(i) + 支払金額
                        End If

                    Else
                        If 支払日N(i) = 支払日 Then
                            支払額N(i) = 支払額N(i) + 支払金額
                        Else
                            i = i + 1
                            If i < 4 Then
                                支払日N(i) = 支払日
                                支払額N(i) = 支払金額

                            End If

                        End If
                    End If
                End If
            Next
            For i = 1 To 3
                If 支払日N(i) <> Nothing Then
                    xlsheet.cells(EXno + 3 + i - 1, 18).value = Format(支払日N(i), "yyyy/M/d")
                    If Val(支払額N(i)) > 0 Then xlsheet.cells(EXno + 3 + i - 1, 19).value = Format(Val(支払額N(i)), "0")
                End If
            Next




            Dim staff_print As Integer
            Dim cell_add As Integer

            staff_print = -1
            cell_add = -1

            If デバック = "検索" Then Print(1, "支払済み情報" + vbCrLf)


            '===============================================================================
            '    スタッフ情報
            '===============================================================================
            For row業務 = 0 To dView業務管理.Count - 1

                staff_print = staff_print + 1


                If Not IsDBNull(dView業務管理(staff_print)("備考")) Then
                    If dView業務管理(staff_print)("備考") = "ﾚ" Then

                        cell_add = cell_add + 1

                        xlsheet.cells(EXno + 3 + (cell_add Mod 3), 20 + (cell_add \ 3) * 6).value = dView業務管理(staff_print)("スタッフ名")



                        If Not IsDBNull(dView業務管理(staff_print)("支払金額")) Then

                            xlsheet.cells(EXno + 3 + (cell_add Mod 3), 25 + (cell_add \ 3) * 6).value = Format(dView業務管理(staff_print)("支払金額"), "0")
                        End If
                        If Not IsDBNull(dView業務管理(staff_print)("発行日")) Then
                            xlsheet.cells(EXno + 3 + (cell_add Mod 3), 25 + (cell_add \ 3) * 6 - 4).value = "ﾚ"
                        End If
                        If Not IsDBNull(dView業務管理(staff_print)("連絡")) Then
                            xlsheet.cells(EXno + 3 + (cell_add Mod 3), 25 + (cell_add \ 3) * 6 - 3).value = "ﾚ"
                        End If
                        If Not IsDBNull(dView業務管理(staff_print)("請求")) Then
                            xlsheet.cells(EXno + 3 + (cell_add Mod 3), 25 + (cell_add \ 3) * 6 - 2).value = "ﾚ"
                        End If
                        If Not IsDBNull(dView業務管理(staff_print)("支払日")) Then
                            xlsheet.cells(EXno + 3 + (cell_add Mod 3), 25 + (cell_add \ 3) * 6 - 1).value = "ﾚ"
                        End If
                    End If
                End If
            Next

            If デバック = "検索" Then Print(1, "スタッフ情報" + vbCrLf)



        Next
        xlsheet.Range(Trim(Str(EXno + 9)) & ":3000").delete()
        xlapp.visible = True
        ' ===============================================================================
        '    終了メッセージ
        '===============================================================================
        ProgressBar1.Value = 0
        Me.Close()
    End Sub

    Private Sub ProgressBar1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ProgressBar1.Click

    End Sub
End Class