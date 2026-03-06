Public Class 営業登録新規
    Private row, col, row営業管理 As Integer   'rowT:dTbl用のrow変数。
    Private 見積書番号 As String
    '===============================================================================

    '   新規プロジェクト
    '
    '===============================================================================
    Private Sub 営業新規プロジェクト_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor

        '===============================================================================
        '    コンボボックス作成1
        '===============================================================================
        dAdpMST = New SqlClient.SqlDataAdapter("SELECT * From MST顧客", cn)
        dTblMST = New DataTable
        cn.Open()
        dAdpMST.Fill(dTblMST)
        cn.Close()
        dViewMST = New DataView(dTblMST, "", "ふりがな ASC", DataViewRowState.CurrentRows)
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
        cn.Open()
        dAdpMST.Fill(dTblMST)
        cn.Close()
        dViewMST = New DataView(dTblMST, "", "ふりがな ASC", DataViewRowState.CurrentRows)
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
        cn.Open()
        dAdp営業管理.Fill(dTbl営業管理)
        cn.Close()
        '===============================================================================
        '   営業管理DBからプロジェクト番号を作り出す
        '===============================================================================
        Dim プロジェクト番号, pno As String

        If 仮登録フラグ = True Then
            プロジェクト番号 = "00-001"
            dView営業管理 = New DataView(dTbl営業管理, "プロジェクト番号>='00-001' AND プロジェクト番号<='00-999'", "プロジェクト番号 DESC", DataViewRowState.CurrentRows)
        Else
            プロジェクト番号 = 年度 + "-001"
            dView営業管理 = New DataView(dTbl営業管理, "プロジェクト番号>='" + プロジェクト番号 + "'", "プロジェクト番号 DESC", DataViewRowState.CurrentRows)
        End If
        If dView営業管理.Count > 0 Then
            pno = Mid(dView営業管理(0)("プロジェクト番号"), 4, 3)
            pno = Mid(Str(Val(pno) + 1001), 3, 3)
            If 仮登録フラグ = True Then
                プロジェクト番号 = "00-" + pno
            Else
                プロジェクト番号 = 年度 + "-" + pno
            End If
        End If

        Tプロジェクト番号.Text = プロジェクト番号
        '===============================================================================
        '   営業管理DBから見積書番号を作り出す
        '===============================================================================
        For i = 1 To 99
            見積書番号 = Format(Today, "yyyyMM") + Mid(Str(i + 100), 3, 2)
            dView営業管理 = New DataView(dTbl営業管理, "見積書番号>='" + 見積書番号 + "'", "", DataViewRowState.CurrentRows)
            If dView営業管理.Count = 0 Then Exit For
        Next
        Tプロジェクト番号.Text = プロジェクト番号

        Me.Cursor = System.Windows.Forms.Cursors.Default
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
        ans = MsgBox("プロジェクト番号： " + Tプロジェクト番号.Text + " を登録してよろしいですか", MsgBoxStyle.OkCancel, "")
        If ans = 2 Then Me.Close() : Exit Sub
        '===============================================================================
        '   プロジェクト番号再チェック
        '===============================================================================
        dAdp営業管理 = New SqlClient.SqlDataAdapter("SELECT * From 営業管理", cn)
        dTbl営業管理 = New DataTable
        cn.Open()
        dAdp営業管理.Fill(dTbl営業管理)
        cn.Close()
        cBuild営業管理 = New SqlClient.SqlCommandBuilder(dAdp営業管理)
        dView営業管理 = New DataView(dTbl営業管理, "プロジェクト番号='" + Tプロジェクト番号.Text + "'", "", DataViewRowState.CurrentRows)
        If dView営業管理.Count > 0 Then
            ans = MsgBox("この番号は既に使われております", MsgBoxStyle.OkOnly)
            Exit Sub
        End If
        '===============================================================================
        '   登録
        '===============================================================================
        dTbl営業管理.Rows.Add()
        Me.row = dTbl営業管理.Rows.Count - 1
        dTbl営業管理.Rows(Me.row)("プロジェクト番号") = Tプロジェクト番号.Text
        dTbl営業管理.Rows(Me.row)("プロジェクト名") = Tプロジェクト名.Text
        dTbl営業管理.Rows(Me.row)("顧客名") = C顧客名.Text
        dTbl営業管理.Rows(Me.row)("見積書番号") = "------"
        dTbl営業管理.Rows(Me.row)("担当者") = C担当者.Text
        dTbl営業管理.Rows(Me.row)("開始予定日") = D開始予定日.Text
        dTbl営業管理.Rows(Me.row)("終了予定日") = D終了予定日.Text
        cn.Open()
        dAdp営業管理.Update(dTbl営業管理)
        cn.Close()
        Me.Close()
        '===============================================================================
        '   見積番号を作成する
        '===============================================================================
        If 仮登録フラグ = False Then
            Call 見積番号登録()
        End If
    End Sub

    '===============================================================================
    '
    '   キャンセル
    '
    '===================================================.text============================
    Private Sub キャンセル_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles キャンセル.Click
        Me.Close()
    End Sub

    Private Sub 見積番号登録()

        Dim 全体担当者 As String


        '==============================
        '    新規見積書番号
        '==============================
        見積書番号 = Format(Today, "yyyyMM")
        dView営業管理 = New DataView(dTbl営業管理, "", "見積書番号 DESC", DataViewRowState.CurrentRows)
        If dView営業管理.Count = 0 Then
            見積書番号 = 見積書番号 + "01"
        Else
            If dView営業管理(0)("見積書番号") < 見積書番号 + "01" Then
                見積書番号 = 見積書番号 + "01"
            Else
                見積書番号 = Trim(Str(Val(Mid(dView営業管理(0)("見積書番号"), 1, 9)) + 1))
            End If
        End If


        '===============================================================================
        '    見積書作成承諾
        '===============================================================================
        見積書番号 = InputBox("この番号で、見積書を登録してよろしいですか", , 見積書番号)
        If 見積書番号 = "" Then Exit Sub
        cn.Open()
        dAdp営業管理.Update(dTbl営業管理)
        cn.Close()
        '===============================================================================
        '    見積書番号のチェック
        '===============================================================================
        Dim 項目 As String = "ID,プロジェクト番号,見積書番号,プロジェクト名,顧客名,見積発行日,見積金額,契約額,担当者,開始予定日,終了予定日"
        dAdp営業管理 = New SqlClient.SqlDataAdapter("SELECT " + 項目 + " From 営業管理", cn)
        cBuild営業管理 = New SqlClient.SqlCommandBuilder(dAdp営業管理)
        dTbl営業管理 = New DataTable
        cn.Open()
        dAdp営業管理.Fill(dTbl営業管理)
        cn.Close()
        dView営業管理 = New DataView(dTbl営業管理, "見積書番号 ='" + 見積書番号 + "'", "", DataViewRowState.CurrentRows)
        If dView営業管理.Count > 0 Then
            ans = MsgBox("この番号は既に使われていて使用できません。", MsgBoxStyle.OkOnly)
            Exit Sub
        End If

        '===============================================================================
        '    設定
        '===============================================================================
        条件 = "プロジェクト番号='" + Tプロジェクト番号.Text + "' and 見積書番号 = '------'"
        dView営業管理 = New DataView(dTbl営業管理, 条件, "", DataViewRowState.CurrentRows)
        If dView営業管理.Count = 0 Then
            ans = MsgBox(Tプロジェクト番号.Text + " は形式が不備ですから、見積書を作成できません。", MsgBoxStyle.OkOnly)
            Exit Sub
        End If
        dTbl営業管理.Rows.Add()
        row = dTbl営業管理.Rows.Count - 1
        dTbl営業管理.Rows(row)("プロジェクト番号") = dView営業管理(0)("プロジェクト番号")
        dTbl営業管理.Rows(row)("プロジェクト名") = dView営業管理(0)("プロジェクト名")
        dTbl営業管理.Rows(row)("顧客名") = dView営業管理(0)("顧客名")
        dTbl営業管理.Rows(row)("担当者") = dView営業管理(0)("担当者")
        全体担当者 = dView営業管理(0)("担当者")
        dTbl営業管理.Rows(row)("開始予定日") = dView営業管理(0)("開始予定日")
        dTbl営業管理.Rows(row)("終了予定日") = dView営業管理(0)("終了予定日")
        dTbl営業管理.Rows(row)("見積書番号") = 見積書番号
        dTbl営業管理.Rows(row)("見積発行日") = Format(Today, "yyyy/M/d")





        '===============================================================================
        '    業務管理表作成
        '===============================================================================
        dTbl業務管理 = New DataTable
        dAdp業務管理 = New SqlClient.SqlDataAdapter("SELECT * From 業務管理", cn)
        cBuild業務管理 = New SqlClient.SqlCommandBuilder(dAdp業務管理)
        cn.Open()
        dAdp業務管理.Fill(dTbl業務管理)

        条件 = "プロジェクト番号='" + Tプロジェクト番号.Text + "' and 業務内容 = '全体'"
        dView業務管理X = New DataView(dTbl業務管理, 条件, "", DataViewRowState.CurrentRows)
        If dView業務管理X.Count = 0 Then
            dTbl業務管理.Rows.Add()
            dView業務管理X = New DataView(dTbl業務管理, "", "", DataViewRowState.CurrentRows)
            row = dView業務管理X.Count - 1
            dView業務管理X(row)("プロジェクト番号") = Tプロジェクト番号.Text
            dView業務管理X(row)("プロジェクト名") = dView営業管理(0)("プロジェクト名")
            dView業務管理X(row)("見積書番号") = 見積書番号
            dView業務管理X(row)("スタッフ名") = 全体担当者
            dView業務管理X(row)("業務内容") = "全体"
            dView業務管理X(row)("開始予定") = dView営業管理(0)("開始予定日")
            dView業務管理X(row)("終了予定") = dView営業管理(0)("終了予定日")
        End If


        Try
            dAdp業務管理.Update(dTbl業務管理)
        Catch ex As Exception
            cn.Close()
        End Try
        cn.Close()



        Try
            dAdp営業管理.Update(dTbl営業管理)
        Catch ex As Exception
            cn.Close()
        End Try
        cn.Close()




        '===============================================================================
        '    見積明細設定
        '===============================================================================




        dTbl見積明細 = New DataTable
        dAdp見積明細 = New SqlClient.SqlDataAdapter("SELECT 見積書番号 From 見積明細", cn)
        cBuild見積明細 = New SqlClient.SqlCommandBuilder(dAdp見積明細)
        cn.Open()
        dAdp見積明細.Fill(dTbl見積明細)




        dView見積明細 = New DataView(dTbl見積明細, "見積書番号='" + 見積書番号 + "'", "", DataViewRowState.CurrentRows)



        If dView見積明細.Count = 0 Then
            dTbl見積明細.Rows.Add()
            dTbl見積明細.Rows(dTbl見積明細.Rows.Count - 1)("見積書番号") = 見積書番号
        End If



        Try
            dAdp見積明細.Update(dTbl見積明細)
        Catch ex As Exception
            cn.Close()
        End Try
        cn.Close()





    End Sub
End Class