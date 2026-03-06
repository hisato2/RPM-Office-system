Public Class 営業プロジェクト管理表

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
        ''      dAdp業務管理 = New SqlClient.SqlDataAdapter("SELECT * From 業務管理", cn)
        dAdp業務管理 = New SqlClient.SqlDataAdapter("SELECT プロジェクト名,業務内容,プロジェクト番号 From 業務管理", cn)
        cn.Open()
        dAdp業務管理.Fill(dTbl業務管理)
        cn.Close()
        Me.Cursor = System.Windows.Forms.Cursors.Default
    End Sub
    '===============================================================================
    '
    '   ＥＸＣＥＬプロジェクト管理表作成
    '
    '===============================================================================
    Private Sub 作成開始(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim プロジェクト番号, プロジェクト番号old As String
        Dim row As Integer
        '===============================================================================
        '   プロジェクト管理表表ファイルコピーして作成
        '===============================================================================
        Dim TempFile As String = "Tmpプロジェクト管理表.xls"

        Dim WorkFile As String = ccS + "\" + TempFile
        ''Dim WorkFile As String =ccs+ "\" + TempFile
        ''Call ExcelDel()
        If System.IO.File.Exists(WorkFile) Then System.IO.File.Delete(WorkFile)
        System.IO.File.Copy(BaseDir + "Template\" + TempFile, WorkFile)
        xlapp = CreateObject("Excel.Application")
        xlapp.DisplayAlerts = False
        xlbook = xlapp.Workbooks.Open(WorkFile)
        xlsheet = xlbook.Sheets(1)


        '===============================================================================
        '    頁コピー()
        '===============================================================================
        ''        xlsheet.Range("1:53").copy()
        ''        xlsheet.Range(Trim(Str(54)) + ":" + Trim(Str(54))).insert()
        '===============================================================================
        '    業務企画表作成
        '===============================================================================
        Dim 年度条件 As String
        年度条件 = "プロジェクト番号 > '" + 年度 + "-000' and プロジェクト番号 < '" + 年度 + "-999' and 見積書番号<>'------'"
        dView営業管理 = New DataView(dTbl営業管理, 年度条件, "プロジェクト番号 ASC", DataViewRowState.CurrentRows)
        '===============================================================================
        '    プロジェクト検索
        '===============================================================================
        ProgressBar1.Maximum = dView営業管理.Count - 1
        プロジェクト番号 = ""
        プロジェクト番号old = ""
        '===============================================================================
        '    作成
        '===============================================================================
        Dim xrow, page As Integer
        page = 1
        xrow = 0

        プロジェクト番号 = dView営業管理(0)("プロジェクト番号")
        プロジェクト番号old = プロジェクト番号

        For row = 0 To dView営業管理.Count - 1


        
           
            ProgressBar1.Value = row
            xrow = xrow + 1
            If Not IsDBNull(dView営業管理(row)("プロジェクト番号")) Then プロジェクト番号 = dView営業管理(row)("プロジェクト番号")
            If xrow > 1 And プロジェクト番号 <> プロジェクト番号old Then
                xrow = xrow + 1
                プロジェクト番号old = プロジェクト番号
            End If

            If Not IsDBNull(dView営業管理(row)("受注項目")) Then
                xlsheet.cells(xrow + 5, 1).value = dView営業管理(row)("受注項目")
            Else
                xlsheet.cells(xrow + 5, 1).value = ""
            End If

            If Not IsDBNull(dView営業管理(row)("プロジェクト名")) Then xlsheet.cells(xrow + 5, 4).value = dView営業管理(row)("プロジェクト名")


            If Not IsDBNull(dView営業管理(row)("プロジェクト番号")) Then xlsheet.cells(xrow + 5, 2).value = プロジェクト番号
            If Not IsDBNull(dView営業管理(row)("顧客名")) Then xlsheet.cells(xrow + 5, 3).value = dView営業管理(row)("顧客名")



           
            If Not IsDBNull(dView営業管理(row)("見積書番号")) Then xlsheet.cells(xrow + 5, 5).value = dView営業管理(row)("見積書番号")
            If Not IsDBNull(dView営業管理(row)("見積発行日")) Then xlsheet.cells(xrow + 5, 6).value = dView営業管理(row)("見積発行日")
            If Not IsDBNull(dView営業管理(row)("見積金額")) Then xlsheet.cells(xrow + 5, 7).value = dView営業管理(row)("見積金額")
            If Not IsDBNull(dView営業管理(row)("契約形態")) Then xlsheet.cells(xrow + 5, 8).value = dView営業管理(row)("契約形態")
            If Not IsDBNull(dView営業管理(row)("契約日")) Then xlsheet.cells(xrow + 5, 9).value = dView営業管理(row)("契約日")
            If Not IsDBNull(dView営業管理(row)("受注状況")) Then
                If dView営業管理(row)("受注状況") = "未定" Or dView営業管理(row)("受注状況") = "キャンセル" Then
                    xlsheet.cells(xrow + 5, 10).value = dView営業管理(row)("受注状況")
                End If
            End If

        Next
        xlsheet.Range(Trim(Str(xrow + 7)) & ":2000").delete()
        xlapp.visible = True
        ' ===============================================================================
        '    終了メッセージ
        '===============================================================================
        ProgressBar1.Value = 0
        Me.Close()
    End Sub
End Class