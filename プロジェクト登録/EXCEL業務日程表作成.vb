Public Class EXCEL業務日程表作成

    '===============================================================================
    '
    '   ＥＸＣＥＬ業務日程表作成
    '
    '===============================================================================
    Private Sub ＥＸＣＥＬ業務日程表作成_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call ExcelDel()
        Application.DoEvents()
        '===============================================================================
        '    営業管理設定
        '===============================================================================
        dAdp営業管理 = New SqlClient.SqlDataAdapter("SELECT * From 営業管理", cn)
        dTbl営業管理 = New DataTable
        dAdp営業管理.Fill(dTbl営業管理)
        '===============================================================================
        '    業務管理表作成
        '===============================================================================
        dTbl業務管理 = New DataTable
        dAdp業務管理 = New SqlClient.SqlDataAdapter("SELECT * From 業務管理", cn)
        dAdp業務管理.Fill(dTbl業務管理)

    End Sub
    '===============================================================================
    '
    '   ＥＸＣＥＬ業務日程表作成
    '
    '===============================================================================
    Private Sub 作成開始_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim 業務日程表, プロジェクト番号, RangeEX As String
        Dim Erow, Ecol As Integer
        ProgressBar1.Maximum = 100
        ProgressBar1.Value = 0
        '===============================================================================
        '    業務日程表ファイルコピーして作成
        '===============================================================================
        業務日程表 = BaseDir + "Data\業務日程表.xls"
        If System.IO.File.Exists(業務日程表) Then System.IO.File.Delete(業務日程表)
        System.IO.File.Copy(BaseDir + "Template\Tmp業務日程表.xls", 業務日程表)
        xlapp = CreateObject("Excel.Application")
        xlapp.DisplayAlerts = False
        xlbook = xlapp.Workbooks.Open(業務日程表)
        xlsheet = xlbook.Sheets(1)
        xlsheet.rows(14).copy()
        xlsheet.cells(1, 1) = "20" + 年度 + "年度業務日程表"
        xlsheet.cells(1, 11) = "20" + 年度 + "/04/01"

        Erow = 13
        '===============================================================================
        '    業務日程表作成
        '===============================================================================
        dView業務管理 = New DataView(dTbl業務管理, "", "プロジェクト番号 DESC", DataViewRowState.CurrentRows)
        For row = 0 To dView業務管理.Count - 1
            ProgressBar1.Value = row / dView業務管理.Count * 100
            '===============================================================================
            '    行をコピー
            '===============================================================================
            Erow = Erow + 1
            RangeEX = "A" + Trim(Str(Erow)) + ":B" + Trim(Str(Erow))
            With xlsheet
                .Activate()
                .Range(RangeEX).Select()
                .Paste()
            End With
            '===============================================================================
            '    データセット
            '===============================================================================
            プロジェクト番号 = dView業務管理(row)("プロジェクト番号")
            dView営業管理 = New DataView(dTbl営業管理, "プロジェクト番号='" + プロジェクト番号 + "'", "", DataViewRowState.CurrentRows)
            xlsheet.cells(Erow, 1) = プロジェクト番号
            xlsheet.cells(Erow, 2) = dView営業管理(0)("顧客名")
            xlsheet.cells(Erow, 3) = dView営業管理(0)("プロジェクト名")
            xlsheet.cells(Erow, 4) = dView業務管理(row)("業務内容")
            xlsheet.cells(Erow, 5) = dView業務管理(row)("スタッフ名")
            xlsheet.cells(Erow, 6) = dView業務管理(row)("発注金額")
            xlsheet.cells(Erow, 7) = ""
            xlsheet.cells(Erow, 8) = dView業務管理(row)("支払日")
            xlsheet.cells(Erow, 9) = dView業務管理(row)("業務開始日")
            xlsheet.cells(Erow, 10) = dView業務管理(row)("業務開始日")
            xlsheet.cells(Erow, 11) = dView業務管理(row)("納期")
            xlsheet.cells(Erow, 12) = dView業務管理(row)("確認日")
        Next
        xlapp.visible = True
        xlbook.save()
        ' ===============================================================================
        '    終了メッセージ
        '===============================================================================
        ProgressBar1.Value = 100
        Me.Close()
    End Sub
End Class