Public Class 原価一覧表
    Public row, col As Integer
    Dim a

    '===============================================================================
    '
    '   ＥＸＣＥＬ原価一覧表作成
    '
    '===============================================================================
    Private Sub 原価一覧表作成_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor

        Call ExcelDel()
        Application.DoEvents()
        Dim sql_nv As String

        '===============================================================================
        '    営業管理設定
        '===============================================================================
        sql_nv = "SELECT 営業管理.見積書番号,営業管理.プロジェクト番号, 営業管理.顧客名, 営業管理.プロジェクト名,"
        sql_nv = sql_nv + "営業管理.請求日1,営業管理.請求予定日1,入金予定額1,"
        sql_nv = sql_nv + "営業管理.請求日2, 営業管理.請求予定日2, 入金予定額2,"
        sql_nv = sql_nv + "営業管理.請求日3, 営業管理.請求予定日3, 入金予定額3, "
        sql_nv = sql_nv + "業務管理.支払金額, 業務管理.スタッフ名,業務管理.備考,業務管理.業務内容, "
        sql_nv = sql_nv + "業務管理.支払予定日 From 営業管理 Left OUTER JOIN 業務管理 ON 営業管理.見積書番号 = 業務管理.見積書番号"

        ''sql_nv = sql_nv + "業務管理.支払予定日 From 営業管理 INNER JOIN 業務管理 ON 営業管理.見積書番号 = 業務管理.見積書番号"



        dAdp営業管理 = New SqlClient.SqlDataAdapter(sql_nv, cn)
        dTbl営業管理 = New DataTable
        cn.Open()
        dAdp営業管理.Fill(dTbl営業管理)
        cn.Close()

        Me.Cursor = System.Windows.Forms.Cursors.Default
    End Sub


    '===============================================================================
    '
    '   ＥＸＣＥＬ原価一覧表作成
    '
    '===============================================================================


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim Erow, NoMax, Kno, EXno, page, row営業, i As Integer
        Dim 請求予定日, 入金予定日 As Date
        Dim 請求日, 入金日 As Date
        Dim 入金額, 未入金額 As Integer
        '===============================================================================
        '    表示プロジェクト抽出
        '===============================================================================
        Dim 開始番号 As String = 年度 + "-001"
        Dim 最終番号 As String = 年度 + "-999"
        Dim Date0 As Date = "2001/01/01"



        Dim 当月 As Date
        Dim 次月 As Date
        Dim 当月1 As Date
        '========================================
        '   条件設定
        '========================================
        当月 = Format(DTP1.Value, "yyyy/M")
        L対象月.Text = 当月
        当月1 = Format(DTP1.Value, "yyyy/MM") + "/01"
        次月 = Format(DateAdd(DateInterval.Month, 1, DTP1.Value), "yyyy/MM") + "/01"




        '請求日1

        条件 = " (請求日1>='" + 当月 + "' and 請求日1<'" + 次月 + "') or (請求予定日1>='" + 当月 + " ' and 請求予定日1<'" + 次月 + "')"
        条件 = 条件 + " or (請求日2>='" + 当月 + "' and 請求日2<'" + 次月 + "') or (請求予定日2>='" + 当月 + " ' and 請求予定日2<'" + 次月 + "')"
        条件 = 条件 + " or (請求日3>='" + 当月 + "' and 請求日3<'" + 次月 + "') or (請求予定日3>='" + 当月 + " ' and 請求予定日3<'" + 次月 + "')"

        dView営業管理 = New DataView(dTbl営業管理, 条件, "プロジェクト番号 ASC", DataViewRowState.CurrentRows)



        '===============================================================================
        '    売上原価表ファイルコピーして作成
        '===============================================================================
        Dim TempFile As String = "Tmp売上原価表.xls"


        Dim WorkFile As String = ccS + "\" + TempFile



        Dim 入金予定額在り As Boolean = False
        Dim 入金額在り As Boolean = False

        Dim 消費税率 As Double

        Dim 前回プロジェクト名 As String = ""
        Dim 前回プロジェクト番号 As String = ""
        Dim 前回見積書番号 As String = ""
        Dim 前回顧客名 As String = ""
        Dim 請求金額計 As Double
        Dim 請求金額累計 As Double

        Dim 支払金額計 As Double
        Dim LINE As Integer
        Dim 売上月 As String
        Dim 対象月 As String

        Dim 支払予定日 As Date



        Call ExcelDel()

        If System.IO.File.Exists(WorkFile) Then System.IO.File.Delete(WorkFile)
        System.IO.File.Copy(BaseDir + "Template\" + TempFile, WorkFile)
        xlapp = CreateObject("Excel.Application")
        xlapp.DisplayAlerts = False
        xlbook = xlapp.Workbooks.Open(WorkFile)



        請求金額計 = 0
        支払金額計 = 0

        xlsheet = xlbook.Sheets(1)


        xlsheet.cells(1, 1) = "原価一覧（" + Format(DTP1.Value, "yyyy年度MM月") + "分）基盤プロジェクト"


        Erow = 3 : page = 0
        ''   xlapp.visible = True
        '===============================================================================
        '    原価一覧表表作成
        '===============================================================================
        NoMax = dView営業管理.Count
        ProgressBar1.Maximum = NoMax

        EXno = 2
        '===============================================================================
        '    0
        '===============================================================================
        For row営業 = 0 To dView営業管理.Count - 1
            Kno = 0
            ProgressBar1.Value = row営業

            '===============================================================================
            '    
            '===============================================================================
            EXno = EXno + 1

            If 前回プロジェクト番号 <> dView営業管理(row営業)("プロジェクト番号") Then

                '===============================================================================
                '    支払い金額合計
                '===============================================================================
                If 支払金額計 > 0 Then
                    xlsheet.cells(LINE, 7).value = 支払金額計
                End If





                '===============================================================================
                '    粗利
                '===============================================================================
                If 支払金額計 > 0 Then
                    xlsheet.cells(LINE, 8).value = 請求金額累計 - 支払金額計

                    請求金額累計 = 0
                    支払金額計 = 0


                End If


                xlsheet.cells(EXno, 1).value = dView営業管理(row営業)("プロジェクト番号")
                xlsheet.cells(EXno, 2).value = dView営業管理(row営業)("顧客名")
                xlsheet.cells(EXno, 3).value = dView営業管理(row営業)("プロジェクト名")




                前回プロジェクト名 = dView営業管理(row営業)("プロジェクト名")
                前回プロジェクト番号 = dView営業管理(row営業)("プロジェクト番号")
                前回顧客名 = dView営業管理(row営業)("顧客名")
                LINE = EXno


                With xlsheet.Range("A" + Trim(Str(EXno)) + ":J" + Trim(Str(EXno))).Borders(3)
                    .LineStyle = 1
                    .Weight = 2
                End With



            Else

                xlsheet.cells(EXno, 1).value = ""
                xlsheet.cells(EXno, 2).value = ""
                xlsheet.cells(EXno, 3).value = dView営業管理(row営業)("プロジェクト名")


            End If




            '====================
            '請求日1をチェック
            '====================
            If (前回見積書番号 <> dView営業管理(row営業)("見積書番号")) And 請求金額計 = 0 Then
                If Not IsDBNull(dView営業管理(row営業)("請求日1")) Then
                    If Format(当月, "yyyy/M") = Format(dView営業管理(row営業)("請求日1"), "yyyy/M") Then




                        If Not IsDBNull(dView営業管理(row営業)("入金予定額1")) Then
                            請求金額計 = dView営業管理(row営業)("入金予定額1")
                            請求金額累計 = 請求金額累計 + 請求金額計

                        End If




                    End If
                End If
            End If

            If (前回見積書番号 <> dView営業管理(row営業)("見積書番号")) And 請求金額計 = 0 Then

                If Not IsDBNull(dView営業管理(row営業)("請求予定日1")) Then
                    If Format(当月, "yyyy/M") = Format(dView営業管理(row営業)("請求予定日1"), "yyyy/M") Then
                        If Not IsDBNull(dView営業管理(row営業)("入金予定額1")) Then
                            請求金額計 = dView営業管理(row営業)("入金予定額1")
                            請求金額累計 = 請求金額累計 + 請求金額計

                        End If
                    End If
                End If
            End If

            If (前回見積書番号 <> dView営業管理(row営業)("見積書番号")) And 請求金額計 = 0 Then
                If Not IsDBNull(dView営業管理(row営業)("請求日2")) Then
                    If Format(当月, "yyyy/M") = Format(dView営業管理(row営業)("請求日2"), "yyyy/M") Then


                        If Not IsDBNull(dView営業管理(row営業)("入金予定額2")) Then
                            請求金額計 = dView営業管理(row営業)("入金予定額2")
                            請求金額累計 = 請求金額累計 + 請求金額計

                        End If


                    End If
                End If
            End If

            If (前回見積書番号 <> dView営業管理(row営業)("見積書番号")) And 請求金額計 = 0 Then
                If Not IsDBNull(dView営業管理(row営業)("請求予定日2")) Then
                    If Format(当月, "yyyy/M") = Format(dView営業管理(row営業)("請求予定日2"), "yyyy/M") Then


                        If Not IsDBNull(dView営業管理(row営業)("入金予定額2")) Then
                            請求金額計 = dView営業管理(row営業)("入金予定額2")
                            請求金額累計 = 請求金額累計 + 請求金額計

                        End If

                    End If
                End If
            End If

            If (前回見積書番号 <> dView営業管理(row営業)("見積書番号")) And 請求金額計 = 0 Then
                If Not IsDBNull(dView営業管理(row営業)("請求日3")) Then
                    If Format(当月, "yyyy/M") = Format(dView営業管理(row営業)("請求日3"), "yyyy/M") Then

                        If Not IsDBNull(dView営業管理(row営業)("入金予定額3")) Then
                            請求金額計 = dView営業管理(row営業)("入金予定額3")
                            請求金額累計 = 請求金額累計 + 請求金額計

                        End If
                    End If
                End If
            End If

            If (前回見積書番号 <> dView営業管理(row営業)("見積書番号")) And 請求金額計 = 0 Then
                If Not IsDBNull(dView営業管理(row営業)("請求予定日3")) Then
                    If Format(当月, "yyyy/M") = Format(dView営業管理(row営業)("請求予定日3"), "yyyy/M") Then
                        If Not IsDBNull(dView営業管理(row営業)("入金予定額3")) Then
                            請求金額計 = dView営業管理(row営業)("入金予定額3")
                            請求金額累計 = 請求金額累計 + 請求金額計

                        End If
                    End If
                End If
            End If



            '===============================================================================
            '    費用小計
            '===============================================================================

            If Not IsDBNull(dView営業管理(row営業)("支払金額")) Then
                If dView営業管理(row営業)("支払金額") > 0 Then
                    支払金額計 = 支払金額計 + Format(dView営業管理(row営業)("支払金額"), "0")
                End If
            End If




            '===============================================================================
            '    契約額=請求額
            '===============================================================================
            If (前回見積書番号 <> dView営業管理(row営業)("見積書番号")) And 請求金額計 > 0 Then
                xlsheet.cells(EXno, 4).value = 請求金額計

                請求金額計 = 0
                前回見積書番号 = dView営業管理(row営業)("見積書番号")

            End If


            '===============================================================================
            '    外注先
            '===============================================================================
            If dView営業管理(row営業)("業務内容").ToString <> "全体" Then

                xlsheet.cells(EXno, 5).value = dView営業管理(row営業)("スタッフ名")
            End If







            '===============================================================================
            '    費用
            '===============================================================================


            If Not IsDBNull(dView営業管理(row営業)("支払金額")) Then
                If dView営業管理(row営業)("支払金額") > 0 Then
                    xlsheet.cells(EXno, 6).value = dView営業管理(row営業)("支払金額")
                End If
            End If







            '===============================================================================
            '    支払い予定
            '===============================================================================



            If Not IsDBNull(dView営業管理(row営業)("支払予定日")) Then

                支払予定日 = dView営業管理(row営業)("支払予定日")

                If dView営業管理(row営業)("備考") = "ﾚ" Then

                    xlsheet.cells(EXno, 9).value = Format(支払予定日, "yyyy/M")
                Else
                    xlsheet.cells(EXno, 9).value = "-"
                End If


            End If







        Next



        '===============================================================================
        '    支払い金額合計
        '===============================================================================
        If 支払金額計 > 0 Then
            xlsheet.cells(LINE, 7).value = 支払金額計
        End If



        '===============================================================================
        '    契約額=請求額
        '===============================================================================
        If 請求金額計 > 0 Then
            xlsheet.cells(LINE, 4).value = 請求金額計
        End If


        '===============================================================================
        '    粗利
        '===============================================================================
        If 支払金額計 > 0 Then
            xlsheet.cells(LINE, 8).value = 請求金額累計 - 支払金額計




        End If



        xlsheet.Range(Trim(Str(EXno + 1)) & ":3000").delete()

        With xlsheet.Range("A" + Trim(Str(EXno + 1)) + ":J" + Trim(Str(EXno + 1))).Borders(3)
            .LineStyle = 1
            .Weight = 2
        End With



        xlapp.visible = True

        ProgressBar1.Value = 0
        Me.Close()
    End Sub
    ' ===============================================================================
    '    終了メッセージ
    '===============================================================================

    Private Sub キャンセル_Click(sender As Object, e As EventArgs) Handles キャンセル.Click
        ProgressBar1.Value = 0
        Me.Close()
    End Sub

    Private Sub DTP1_ValueChanged(sender As Object, e As EventArgs) Handles DTP1.ValueChanged

    End Sub

    Private Sub 作成開始(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Activated

    End Sub


End Class