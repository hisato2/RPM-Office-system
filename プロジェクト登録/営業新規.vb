Public Class 営業新規
    Private row, col, row営業管理 As Integer   'rowT:dTbl用のrow変数。
    Private 見積書番号 As String
    '===============================================================================
    '
    '   新規プロジェクト
    '
    '===============================================================================
    Private Sub 営業新規プロジェクト_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        '===============================================================================
        '   番号管理DBからプロジェクト番号を作り出す
        '===============================================================================
        dAdp番号管理 = New SqlClient.SqlDataAdapter("SELECT * From 番号管理", cn)
        dTbl番号管理 = New DataTable
        dAdp番号管理.Fill(dTbl番号管理)
        cBuild番号管理 = New SqlClient.SqlCommandBuilder(dAdp番号管理)
        dView番号管理 = New DataView(dTbl番号管理, "年度='" + 年度 + "'", "", DataViewRowState.CurrentRows)
        Lプロジェクト番号.Text = 年度 + "-" + Format(Val(dView番号管理(0)("プロジェクト番号")) + 1, "000")
        見積書番号 = 年度 + "-" + Format(Val(dView番号管理(0)("見積書番号")) + 1, "000")
        dView番号管理(0)("プロジェクト番号") = Val(dView番号管理(0)("プロジェクト番号")) + 1
        dView番号管理(0)("見積書番号") = Val(dView番号管理(0)("見積書番号")) + 1
        '===============================================================================
        '    コンボボックス作成1
        '===============================================================================
        dAdpMST = New SqlClient.SqlDataAdapter("SELECT * From MST顧客", cn)
        dTblMST = New DataTable
        dAdpMST.Fill(dTblMST)
        dViewMST = New DataView(dTblMST, "", "", DataViewRowState.CurrentRows)
        C顧客名.Items.Clear()
        Dim 顧客名 As String
        For Me.row = 0 To dTblMST.Rows.Count - 1
            顧客名 = dViewMST(Me.row)("顧客名")
            C顧客名.Items.Add(顧客名)
        Next
        '===============================================================================
        '    コンボボックス作成2
        '===============================================================================
        dAdpMST = New SqlClient.SqlDataAdapter("SELECT * From MST社員", cn)
        dTblMST = New DataTable
        dAdpMST.Fill(dTblMST)
        dViewMST = New DataView(dTblMST, "", "", DataViewRowState.CurrentRows)
        C担当者.Items.Clear()
        Dim 担当者名 As String
        For Me.row = 0 To dTblMST.Rows.Count - 1
            担当者名 = dViewMST(Me.row)("氏名")
            C担当者.Items.Add(担当者名)
        Next
        '===============================================================================
        '   データベース接続
        '===============================================================================
        dAdp営業管理 = New SqlClient.SqlDataAdapter("SELECT * From 営業管理", cn)
        dTbl営業管理 = New DataTable
        dAdp営業管理.Fill(dTbl営業管理)
        cBuild営業管理 = New SqlClient.SqlCommandBuilder(dAdp営業管理)

    End Sub

    '===============================================================================
    '
    '   登録
    '
    '===============================================================================
    Private Sub 登録_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 登録.Click
        If Tプロジェクト名.Text = "" Then ans = MsgBox("プロジェクト名が入っておりません。", MsgBoxStyle.OkOnly) : Exit Sub
        If C顧客名.Text = "" Then ans = MsgBox("顧客名が入っておりません。", MsgBoxStyle.OkOnly) : Exit Sub
        If C担当者.Text = "" Then ans = MsgBox("担当者が入っておりません。", MsgBoxStyle.OkOnly) : Exit Sub
        dTbl営業管理.Rows.Add()
        Me.row = dTbl営業管理.Rows.Count - 1
        dTbl営業管理.Rows(Me.row)("プロジェクト番号") = Lプロジェクト番号.Text
        dTbl営業管理.Rows(Me.row)("プロジェクト名") = Tプロジェクト名.Text
        dTbl営業管理.Rows(Me.row)("顧客名") = C顧客名.Text
        dTbl営業管理.Rows(Me.row)("見積書番号") = 見積書番号
        dTbl営業管理.Rows(Me.row)("削除") = "*"
        dTbl営業管理.Rows(Me.row)("担当者") = C担当者.Text
        dTbl営業管理.Rows(Me.row)("登録日") = Format(Today, "yyyy-MM-dd")
        dAdp営業管理.Update(dTbl営業管理)
        dAdp番号管理.Update(dTbl番号管理)
        System.IO.Directory.CreateDirectory(BaseDir + "Data\" + Lプロジェクト番号.Text)
        Me.Close()
    End Sub

    '===============================================================================
    '
    '   キャンセル
    '
    '===================================================.text============================
    Private Sub キャンセル_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles キャンセル.Click
        Me.Close()
    End Sub
End Class