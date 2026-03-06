Public Class 費用支払表
    Private xlapp As Object
    Private xlbook As Object         '読み込み用
    Private xlsheet As Object
  

    '===============================================================================
    '
    '   ＥＸＣＥＬ費用支払表作成
    '
    '===============================================================================
    Private Sub 費用支払表作成初期化_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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
        dAdp業務管理 = New SqlClient.SqlDataAdapter("SELECT * From 業務管理", cn)
        dTbl業務管理 = New DataTable
        cn.Open()
        dAdp業務管理.Fill(dTbl業務管理)
        cn.Close()



        '===============================================================================
        '    業務明細表作成
        '===============================================================================
        dTbl費用算出 = New DataTable
        dAdp費用算出 = New SqlClient.SqlDataAdapter("SELECT * From 費用算出一覧表 WHERE 社長確認='True'", cn)
        dTbl費用算出 = New DataTable
        cn.Open()
        dAdp費用算出.Fill(dTbl費用算出)
        cn.Close()

        Me.Cursor = System.Windows.Forms.Cursors.Default
    End Sub
    '===============================================================================
    '
    '   ＥＸＣＥＬ費用支払表作成
    '
    '===============================================================================
    Private Sub 費用支払表作成(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Activated

 
        '===============================================================================
        '    コンボボックス作成
        '===============================================================================
        Dim 年度条件 As String
        Dim row As Integer
        Dim eno As Integer
        Dim gno As Integer
        Dim pmax As Integer
        Dim 顧客名 As String
        Dim sno As Integer


        Dim L契約額 As String
        Dim L納期 As String
        Dim プロジェクト番号 As String = ""
        Dim プロジェクト名 As String = ""
        Dim クライアント名(5000) As String
        Dim 見積名称(100) As String
        Dim 見積書番号候補(100) As String
        Dim スタッフ名 As String
     
        Dim 対象プロジェクト番号(5000) As String
        Dim 対象チェック(50000) As String

        Dim 業務内容 As String
        Dim 支払予定月 As String

        Dim 支払金額 As Single

        Dim 支払金額無 As Single
        Dim 作業範囲(10) As String
        Dim 単価(10) As Single
        Dim 種別(10) As String
        Dim 数量(10) As String
        Dim 費用(10) As Single
        Dim 選択クライアント名 As String
        Dim 業務ID As Integer
        Dim ii As Integer
        Dim i2 As Integer
        Dim si As Integer
        Dim excnt As Integer
        excnt = 4

        Dim チェック件数 As Integer
        Dim index1 As Integer





        '===============================================================================
        '    支払未連絡表
        '===============================================================================

        Dim TempFile As String = "Tmp費用連絡一覧.xls"
        ''Dim WorkFile As String = BaseDir + "Work\" + TempFile

        Dim WorkFile As String = ccS + "\" + TempFile


        If System.IO.File.Exists(WorkFile) Then

            System.IO.File.Delete(WorkFile)
        End If


        System.IO.File.Copy(BaseDir + "Template\" + TempFile, WorkFile)



        xlapp = CreateObject("Excel.Application")
        xlapp.DisplayAlerts = False
        xlbook = xlapp.Workbooks.Open(WorkFile)
        xlsheet = xlbook.Sheets("費用未連絡")




        dView費用算出 = New DataView(dTbl費用算出, "", "プロジェクト番号 DESC", DataViewRowState.CurrentRows)
        For row = 0 To dView費用算出.Count - 1
            プロジェクト番号 = dView費用算出(row)("プロジェクト番号")
            対象チェック(row) = プロジェクト番号
        Next


        チェック件数 = row
        ii = -1

        年度条件 = "(プロジェクト番号 > '" + 年度 + "-000' and プロジェクト番号 < '" + 年度 + "-999') and 見積書番号='------'"
        ''  年度条件 = "(プロジェクト番号 > '10-000' and プロジェクト番号 < '21-999') and 見積書番号='------'"
        dView営業管理 = New DataView(dTbl営業管理, 年度条件, "プロジェクト番号 ASC", DataViewRowState.CurrentRows)




        For row = 0 To dView営業管理.Count - 1
            If プロジェクト番号 <> dView営業管理(row)("プロジェクト番号") Then
                プロジェクト番号 = dView営業管理(row)("プロジェクト番号")

                index1 = Array.IndexOf(対象チェック, プロジェクト番号)

                If index1 > -1 Then
                    ii = ii + 1
                    対象プロジェクト番号(ii) = プロジェクト番号
                    クライアント名(ii) = dView営業管理(row)("顧客名")

                End If




            End If
        Next

        pmax = ii




        For row = 0 To pmax


            プロジェクト番号 = 対象プロジェクト番号(row)
            選択クライアント名 = クライアント名(row)
            dView営業管理 = New DataView(dTbl営業管理, "プロジェクト番号='" + プロジェクト番号 + "' and 見積書番号<>'------'", "", DataViewRowState.CurrentRows)


            If dView営業管理.Count <= 0 Then
                Exit For
            End If

            For eno = 0 To dView営業管理.Count - 1
                見積名称(eno) = dView営業管理(eno)("プロジェクト名")
                見積書番号候補(eno) = dView営業管理(eno)("見積書番号")
                ''     dView業務管理 = New DataView(dTbl業務管理, "(支払日 is NULL) and (連絡 is NULL) and 業務内容<>'全体' and 見積書番号='" + 見積書番号候補(eno) + "'", "", DataViewRowState.CurrentRows)
                dView業務管理 = New DataView(dTbl業務管理, "(支払日 is NULL) and (連絡 is NULL) and 業務内容<>'全体' and 見積書番号='" + 見積書番号候補(eno) + "'", "", DataViewRowState.CurrentRows)

                For gno = 0 To dView業務管理.Count - 1

                    支払金額無 = 0



                    スタッフ名 = dView業務管理(gno)("スタッフ名")
                    業務ID = dView業務管理(gno)("ID")

                    業務内容 = dView業務管理(gno)("業務内容")
                    If Not IsDBNull(dView業務管理(gno)("支払予定日")) Then
                        支払予定月 = dView業務管理(gno)("支払予定日")

                    End If

                    For ii = 0 To 10
                        作業範囲(ii) = ""
                        単価(ii) = 0
                        種別(ii) = ""
                        数量(ii) = ""
                        費用(ii) = 0
                    Next


                    Dim cn3 As New SqlClient.SqlConnection("Data Source=" & sql_server_nm & sql_property)
                    Dim SQL As String
                    Dim cmd As SqlClient.SqlCommand
                    '    Dim sqlTrans As SqlClient.SqlTransaction

                    Dim reader As SqlClient.SqlDataReader
                    Dim i, j As Integer

                    System.Data.SqlClient.SqlConnection.ClearPool(cn3)
                    cn3.Open()
                    SQL = "SELECT プロジェクト番号,スタッフ名,番号,作業範囲,作業単価,作業種別,数量,費用 FROM 業務明細 " &
                          "WHERE 業務ID=" & 業務ID & " AND プロジェクト番号='" & プロジェクト番号 & "' AND スタッフ名='" & スタッフ名 & "' " &
                          "ORDER BY 番号"



                    cmd = New SqlClient.SqlCommand(SQL, cn3)
                    cmd.CommandText = SQL
                    reader = cmd.ExecuteReader()


                    j = 0
                    si = 0

                    Do While reader.Read
                        sno = reader.GetValue(2)
                        si = si + 1





                        If Not IsDBNull(reader.GetValue(3)) Then 作業範囲(sno) = reader.GetValue(3)
                        If Not IsDBNull(reader.GetValue(4)) Then
                            If reader.GetValue(4) <> "" Then 単価(sno) = reader.GetValue(4)
                        End If

                        If Not IsDBNull(reader.GetValue(5)) Then
                            If reader.GetValue(5) <> "" Then 種別(sno) = reader.GetValue(5)
                        End If

                        If Not IsDBNull(reader.GetValue(6)) Then
                            If reader.GetValue(6) <> "" Then 数量(sno) = reader.GetValue(6)
                        End If

                        If Not IsDBNull(reader.GetValue(7)) Then
                            If reader.GetValue(7) <> "" Then

                                費用(sno) = reader.GetValue(7)
                                費用(0) = 費用(0) + reader.GetValue(7)
                            End If
                        End If

                    Loop
                    reader.Close()
                    cn3.Close()

                    For i2 = 1 To si


                        excnt = excnt + 1




                        xlsheet.Cells(excnt, 1) = プロジェクト番号
                        xlsheet.Cells(excnt, 2) = 選択クライアント名
                        xlsheet.Cells(excnt, 3) = 見積名称(eno)
                        xlsheet.Cells(excnt, 4) = スタッフ名
                        xlsheet.Cells(excnt, 5) = 作業範囲(i2)
                        xlsheet.Cells(excnt, 6) = 業務内容
                        xlsheet.Cells(excnt, 7) = 単価(i2)
                        xlsheet.Cells(excnt, 8) = 種別(i2)
                        xlsheet.Cells(excnt, 9) = 数量(i2)
                        xlsheet.Cells(excnt, 10) = 費用(i2)
                        If i2 = 1 Then xlsheet.Cells(excnt, 11) = 費用(0)
                        If i2 = 1 Then xlsheet.Cells(excnt, 12) = 支払予定月



                    Next
                Next
            Next
        Next



        On Error GoTo 0

        '===============================================================================
        '    支払予定表表示
        '===============================================================================



        xlsheet = xlbook.Sheets("2012費用一覧")


        ''    dView費用算出 = New DataView(dTbl費用算出, "", "プロジェクト番号 DESC", DataViewRowState.CurrentRows)

        年度条件 = "(プロジェクト番号 > '" + 年度 + "-000' and プロジェクト番号 < '" + 年度 + "-999')"

        '' 年度条件 = "(プロジェクト番号 > '10-000' and プロジェクト番号 < '21-999')"

        dView費用算出 = New DataView(dTbl費用算出, 年度条件, "プロジェクト番号 ASC", DataViewRowState.CurrentRows)
        For row = 0 To dView費用算出.Count - 1
            プロジェクト番号 = dView費用算出(row)("プロジェクト番号")
            対象プロジェクト番号(row) = プロジェクト番号
        Next


        pmax = row

        Dim 支払一覧 As String

        Dim 費用連絡日 As String
        Dim 支払予定日 As String

        Dim 支払日 As String

        excnt = 4


        For row = 0 To pmax
            プロジェクト番号 = 対象プロジェクト番号(row)
            選択クライアント名 = クライアント名(row)
            dView営業管理 = New DataView(dTbl営業管理, "プロジェクト番号='" + プロジェクト番号 + "' and 見積書番号<>'------'", "", DataViewRowState.CurrentRows)

            If dView営業管理.Count <= 0 Then
                Exit For
            End If

            For eno = 0 To dView営業管理.Count - 1
                '
                見積名称(eno) = dView営業管理(eno)("プロジェクト名")
                見積書番号候補(eno) = dView営業管理(eno)("見積書番号")
                dView業務管理 = New DataView(dTbl業務管理, "(支払日 is NULL) and (連絡 is Not NULL) and 業務内容<>'全体' and 見積書番号='" + 見積書番号候補(eno) + "'", "", DataViewRowState.CurrentRows)
                For gno = 0 To dView業務管理.Count - 1
                    スタッフ名 = dView業務管理(gno)("スタッフ名")
                    業務内容 = dView業務管理(gno)("業務内容")
                    支払予定日 = dView業務管理(gno)("支払予定日")

                    If Not IsDBNull(dView業務管理(gno)("支払日")) Then
                        支払日 = dView業務管理(gno)("支払日")
                    End If


                    If Not IsDBNull(dView業務管理(gno)("支払金額")) Then
                        支払金額 = dView業務管理(gno)("支払金額")
                    End If




                    If Not IsDBNull(dView業務管理(gno)("連絡")) Then
                        費用連絡日 = dView業務管理(gno)("連絡")
                    End If


                    If Not IsDBNull(dView業務管理(gno)("お支払予定月")) Then
                        支払予定月 = dView業務管理(gno)("お支払予定月")
                    End If

                    If 費用連絡日 > "1901" And 支払金額 > 0 Then
                        excnt = excnt + 1

                        If プロジェクト番号 = "14-160" Then

                        End If
                        xlsheet.Cells(excnt, 1) = プロジェクト番号
                        xlsheet.Cells(excnt, 2) = 選択クライアント名
                        xlsheet.Cells(excnt, 3) = 見積名称(eno)

                        xlsheet.Cells(excnt, 4) = スタッフ名
                        xlsheet.Cells(excnt, 5) = 業務内容

                        xlsheet.Cells(excnt, 6) = 支払金額
                        xlsheet.Cells(excnt, 7) = 支払予定月
                        xlsheet.Cells(excnt, 8) = 支払予定日
                        xlsheet.Cells(excnt, 9) = 支払日

                        xlsheet.Cells(excnt, 10) = 費用連絡日
                        xlsheet.Cells(excnt, 11) = dView業務管理(gno)("備考")
                    End If


                Next
            Next
        Next


        '===============================================================================
        '    支払予定表表示
        '===============================================================================


        xlsheet = xlbook.Sheets("費用未連絡")
        xlapp.visible = True


        ' ===============================================================================
        '    終了メッセージ
        '===============================================================================
        Me.Close()
    End Sub


    Private Sub ProgressBar1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ProgressBar1.Click

    End Sub
End Class