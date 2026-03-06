Public Class 営業登録
    Private row, col, row営業管理 As Integer   'rowT:dTbl用のrow変数。
    Private 年度条件 As String
    Private SkipFlg As Boolean = True
    Private 選択プロジェクト As String
    Dim プロジェクト番号, pno As String

    Private 見積書番号 As String

    '===============================================================================
    '
    '    営業部プロジェクト初期設定
    '
    '===============================================================================
    Private Sub 営業部プロジェクト_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load



        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor

        dAdp営業管理 = New SqlClient.SqlDataAdapter("SELECT * From 営業管理", cn)
        dTbl営業管理 = New DataTable
        cn.Open()
        dAdp営業管理.Fill(dTbl営業管理)
        cBuild営業管理 = New SqlClient.SqlCommandBuilder(dAdp営業管理)
        cn.Close()


        年度条件 = "((プロジェクト番号 > '00-000' and プロジェクト番号 < '00-999') OR (プロジェクト番号 > '" + 年度 + "-000' and プロジェクト番号 < '" + 年度 + "-999')) and 見積書番号='------'"

        dView営業管理 = New DataView(dTbl営業管理, 年度条件, "プロジェクト番号 DESC", DataViewRowState.CurrentRows)
        Dgv営業管理.DataSource = dView営業管理


        Me.row = 0
        For Me.col = 1 To dTbl営業管理.Columns.Count - 1 : Dgv営業管理.Columns(Me.col).Width = 80 : Next
        Dgv営業管理.Columns(0).Visible = False
        Dgv営業管理.Columns("プロジェクト番号").Width = 100
        Dgv営業管理.Columns("プロジェクト名").Width = 220
        Dgv営業管理.Columns("顧客名").Width = 200
        Dgv営業管理.Columns("担当者").Width = 90
        Dgv営業管理.Columns("開始予定日").Width = 90
        Dgv営業管理.Columns("終了予定日").Width = 90

        Dgv営業管理.Columns("開始予定日").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv営業管理.Columns("終了予定日").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv営業管理.Columns("見積書番号").Visible = True


        Dgv営業管理.Columns("開始予定日").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("終了予定日").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight



        If RadioButton1.Checked = True Then
            For Me.col = 1 To dTbl営業管理.Columns.Count - 1 : Dgv営業管理.Columns(Me.col).Visible = False : Next
            Dgv営業管理.Columns("プロジェクト番号").Visible = True


            Dgv営業管理.Columns("プロジェクト名").Visible = True

            Dgv営業管理.Columns("顧客名").Visible = True
            Dgv営業管理.Columns("担当者").Visible = True
            Dgv営業管理.Columns("開始予定日").Visible = True
            Dgv営業管理.Columns("終了予定日").Visible = True
        End If

        Dgv営業管理.Columns("プロジェクト番号").DefaultCellStyle.BackColor = Color.LightGray
        Dgv営業管理.Columns("プロジェクト番号").ReadOnly = True

        Dgv営業管理.Columns("見積書番号").DefaultCellStyle.BackColor = Color.LightGray
        Dgv営業管理.Columns("見積書番号").ReadOnly = True
        Dgv営業管理.Columns("見積書番号").Visible = True


        Dgv営業管理.Columns("顧客名").DefaultCellStyle.BackColor = Color.LightGray
        Dgv営業管理.Columns("顧客名").ReadOnly = True

        Dgv営業管理.Columns("ID").Visible = False

        SkipFlg = False




        dView営業管理 = New DataView(dTbl営業管理, 年度条件, "プロジェクト番号 DESC", DataViewRowState.CurrentRows)
        Dgv営業管理.DataSource = dView営業管理

        For Me.row = 0 To dView営業管理.Count - 1
            If Not IsDBNull(Dgv営業管理.Rows(row).Cells("プロジェクト番号").Value) Then
                If Mid(Dgv営業管理.Rows(row).Cells("プロジェクト番号").Value, 1, 2) = "00" Then
                    Dgv営業管理.Rows(Me.row).DefaultCellStyle.BackColor = Color.LightPink
                End If
            End If
        Next


        Me.Cursor = System.Windows.Forms.Cursors.Default

    End Sub

    '===============================================================================
    '
    '    営業部プロジェクト初期設定
    '
    '===============================================================================
    Private Sub 営業部プロジェクト再表示(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Activated



    End Sub
    '===============================================================================
    '
    '   終了
    '
    '===============================================================================
    Private Sub 終了_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 終了.Click

        cn.Open()
        Try
            dAdp営業管理.Update(dTbl営業管理)
        Catch ex As Exception
            cn.Close()
            MsgBox(ErrorToString)
        End Try
        cn.Close()


        Dim frm As New 初期画面
        frm.Show()
        Me.Close()
        Me.Hide()

    End Sub
    '===============================================================================
    '
    '   新規顧客の登録
    '
    '===============================================================================
    Private Sub 新規顧客登録_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 新規顧客登録.Click
        新規 = True
        Dim frm As New db顧客
        frm.Show()
        Me.Hide()
    End Sub

    '===============================================================================
    '
    '   新規プロトコールの登録
    '
    '===============================================================================
    Private Sub 登録_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 登録.Click

        Dim frm As New 営業登録新規

        仮登録フラグ = False

        frm.ShowDialog()
        Dgv営業管理.Refresh()
    End Sub

    '===============================================================================
    '
    '   表示（基本）
    '
    '===============================================================================
    Private Sub RadioButton1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton1.CheckedChanged
        If SkipFlg = True Then Exit Sub

        Button2.Enabled = True
        終了.Enabled = True


        dAdp営業管理 = New SqlClient.SqlDataAdapter("SELECT * From 営業管理", cn)
        dTbl営業管理 = New DataTable
        cn.Open()
        dAdp営業管理.Fill(dTbl営業管理)
        cBuild営業管理 = New SqlClient.SqlCommandBuilder(dAdp営業管理)
        cn.Close()





        年度条件 = "((プロジェクト番号 > '00-000' and プロジェクト番号 < '00-999') OR (プロジェクト番号 > '" + 年度 + "-000' and プロジェクト番号 < '" + 年度 + "-999')) and 見積書番号='------'"




        dView営業管理 = New DataView(dTbl営業管理, 年度条件, "プロジェクト番号 DESC", DataViewRowState.CurrentRows)
        Dgv営業管理.DataSource = dView営業管理
        For Me.col = 1 To dTbl営業管理.Columns.Count - 1 : Dgv営業管理.Columns(Me.col).Visible = False : Next


        

        Dgv営業管理.Columns("ID").Visible = False

        Dgv営業管理.Columns("プロジェクト番号").Visible = True
        Dgv営業管理.Columns("見積書番号").Visible = True


        Dgv営業管理.Columns("プロジェクト名").Visible = True

        Dgv営業管理.Columns("顧客名").Visible = True
        Dgv営業管理.Columns("担当者").Visible = True
        Dgv営業管理.Columns("開始予定日").Visible = True
        Dgv営業管理.Columns("終了予定日").Visible = True




        For Me.row = 0 To dView営業管理.Count - 1
            If Not IsDBNull(Dgv営業管理.Rows(row).Cells("プロジェクト番号").Value) Then
                If Mid(Dgv営業管理.Rows(row).Cells("プロジェクト番号").Value, 1, 2) = "00" Then
                    Dgv営業管理.Rows(Me.row).DefaultCellStyle.BackColor = Color.LightPink
                End If
            End If
        Next


        Dgv営業管理.Refresh()



    End Sub

    '===============================================================================
    '
    '   表示（全体）
    '
    '===============================================================================
    Private Sub RadioButton2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton2.CheckedChanged
    






        If sender.checked = False Then Exit Sub
        Button2.Enabled = True
        終了.Enabled = True



        dAdp営業管理 = New SqlClient.SqlDataAdapter("SELECT * From 営業管理", cn)
        dTbl営業管理 = New DataTable
        cn.Open()
        dAdp営業管理.Fill(dTbl営業管理)
        cBuild営業管理 = New SqlClient.SqlCommandBuilder(dAdp営業管理)
        cn.Close()



        年度条件 = "((プロジェクト番号 > '00-000' and プロジェクト番号 < '00-999') OR (プロジェクト番号 > '" + 年度 + "-000' and プロジェクト番号 < '" + 年度 + "-999'))"
        dView営業管理 = New DataView(dTbl営業管理, 年度条件, "プロジェクト番号 DESC", DataViewRowState.CurrentRows)
        Dgv営業管理.DataSource = dView営業管理
        For Me.col = 1 To dTbl営業管理.Columns.Count - 1 : Dgv営業管理.Columns(Me.col).Visible = True : Next
        Dgv営業管理.Columns("ID").Visible = False



        Dgv営業管理.Columns("見積金額").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("見積発行日").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("契約額").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("請求日1").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("請求日2").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("請求日3").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("入金日1").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("入金日2").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("入金日3").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("入金額1").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("入金額2").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("入金額3").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("入金予定額1").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("入金予定額2").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("入金予定額3").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("開始予定日").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("終了予定日").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("契約日").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("請求予定日1").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("請求予定日2").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("請求予定日3").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("入金予定日1").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("入金予定日2").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("入金予定日3").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        For Me.row = 0 To dView営業管理.Count - 1
            If Not IsDBNull(Dgv営業管理.Rows(row).Cells("プロジェクト番号").Value) Then
                If Mid(Dgv営業管理.Rows(row).Cells("プロジェクト番号").Value, 1, 2) = "00" Then
                    Dgv営業管理.Rows(Me.row).DefaultCellStyle.BackColor = Color.LightPink
                End If
            End If
        Next

        Dgv営業管理.Refresh()
    End Sub

    Private Sub Dgv営業管理_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv営業管理.CellClick
        If e.RowIndex < 0 Then Exit Sub
        Dim row As Integer = e.RowIndex
        ' 仮登録選択 = dView営業管理(row)("プロジェクト番号")
        仮登録選択 = Dgv営業管理.Rows(row).Cells("プロジェクト番号").Value





    End Sub


    Private Sub Dgv営業管理_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv営業管理.CellLeave




        Try
            dAdp営業管理.Update(dTbl営業管理)
        Catch ex As Exception
            cn.Close()
        End Try
        cn.Close()

    End Sub


    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If Mid(仮登録選択 + "  ", 1, 2) <> "00" Then
            MsgBox("仮登録したプロジェクト番号を選択してください。")
            Exit Sub

        End If
        MsgBox(仮登録選択 + "を本登録にします。")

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
        プロジェクト番号 = 年度 + "-001"
        dView営業管理 = New DataView(dTbl営業管理, "プロジェクト番号>='" + プロジェクト番号 + "'", "プロジェクト番号 DESC", DataViewRowState.CurrentRows)
        If dView営業管理.Count > 0 Then
            pno = Mid(dView営業管理(0)("プロジェクト番号"), 4, 3)
            pno = Mid(Str(Val(pno) + 1001), 3, 3)
            プロジェクト番号 = 年度 + "-" + pno
        End If

        '===============================================================================
        '   プロジェクト番号再チェック
        '===============================================================================
        dAdp営業管理 = New SqlClient.SqlDataAdapter("UPDATE 営業管理 SET プロジェクト番号='" & プロジェクト番号 & "' WHERE プロジェクト番号='" + 仮登録選択 + "'", cn)
        dTbl営業管理 = New DataTable
        cn.Open()
        dAdp営業管理.Fill(dTbl営業管理)
        cn.Close()
        cBuild営業管理 = New SqlClient.SqlCommandBuilder(dAdp営業管理)
        dView営業管理 = New DataView(dTbl営業管理, "", "", DataViewRowState.CurrentRows)


        '===============================================================================
        '   プロジェクト番号再チェック
        '===============================================================================
        dAdp業務管理 = New SqlClient.SqlDataAdapter("UPDATE 業務管理 SET プロジェクト番号='" & プロジェクト番号 & "' WHERE プロジェクト番号='" + 仮登録選択 + "'", cn)
        dTbl業務管理 = New DataTable
        cn.Open()
        dAdp業務管理.Fill(dTbl業務管理)
        cn.Close()
        cBuild業務管理 = New SqlClient.SqlCommandBuilder(dAdp業務管理)
        dView業務管理 = New DataView(dTbl業務管理, "", "", DataViewRowState.CurrentRows)



        '===============================================================================
        '   登録
        '===============================================================================
        cn.Open()
        dAdp営業管理.Update(dTbl営業管理)
        cn.Close()
        dAdp営業管理 = New SqlClient.SqlDataAdapter("SELECT * From 営業管理", cn)
        dTbl営業管理 = New DataTable
        cn.Open()
        dAdp営業管理.Fill(dTbl営業管理)
        cn.Close()
        年度条件 = "((プロジェクト番号 > '00-000' and プロジェクト番号 < '00-999') OR (プロジェクト番号 > '" + 年度 + "-000' and プロジェクト番号 < '" + 年度 + "-999')) and 見積書番号='------'"
        dView営業管理 = New DataView(dTbl営業管理, 年度条件, "プロジェクト番号 DESC", DataViewRowState.CurrentRows)
        Dgv営業管理.DataSource = dView営業管理
        Call 見積番号登録()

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
        条件 = "プロジェクト番号='" + プロジェクト番号 + "' and 見積書番号 = '------'"
        dView営業管理 = New DataView(dTbl営業管理, 条件, "", DataViewRowState.CurrentRows)
        If dView営業管理.Count = 0 Then
            ans = MsgBox(プロジェクト番号 + " は形式が不備ですから、見積書を作成できません。", MsgBoxStyle.OkOnly)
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

        条件 = "プロジェクト番号='" + プロジェクト番号 + "' and 業務内容 = '全体'"
        dView業務管理X = New DataView(dTbl業務管理, 条件, "", DataViewRowState.CurrentRows)
        If dView業務管理X.Count = 0 Then
            dTbl業務管理.Rows.Add()
            dView業務管理X = New DataView(dTbl業務管理, "", "", DataViewRowState.CurrentRows)
            row = dView業務管理X.Count - 1
            dView業務管理X(row)("プロジェクト番号") = プロジェクト番号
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
    Private Sub 仮登録_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 仮登録.Click
        Dim frm As New 営業登録新規
        仮登録フラグ = True
        frm.ShowDialog()
        Dgv営業管理.Refresh()
    End Sub

    Private Sub Dgv営業管理_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv営業管理.CellContentClick

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click

        Dim プロジェクト番号(3000) As String
        Dim プロジェクト名称(3000) As String
        Dim 担当者(3000) As String
        Dim 開始予定日(3000) As String
        Dim 終了予定日(3000) As String
        Dim 見積書番号(3000) As String
        Dim rno
        For rno = 0 To Dgv営業管理.Rows.Count - 1
            プロジェクト番号(rno) = Dgv営業管理.Rows(rno).Cells("プロジェクト番号").Value
            プロジェクト名称(rno) = Dgv営業管理.Rows(rno).Cells("プロジェクト名").Value
            担当者(rno) = Dgv営業管理.Rows(rno).Cells("担当者").Value
            開始予定日(rno) = Dgv営業管理.Rows(rno).Cells("開始予定日").Value
            終了予定日(rno) = Dgv営業管理.Rows(rno).Cells("終了予定日").Value
            見積書番号(rno) = Dgv営業管理.Rows(rno).Cells("見積書番号").Value
        Next

        For rno = 0 To Dgv営業管理.Rows.Count - 1
            dAdp業務管理 = New SqlClient.SqlDataAdapter("UPDATE 業務管理 SET 終了予定='" & 終了予定日(rno) & "',開始予定='" & 開始予定日(rno) & "',スタッフ名='" & 担当者(rno) & "',プロジェクト名='" & プロジェクト名称(rno) & "' WHERE 業務内容='全体' AND プロジェクト番号='" + プロジェクト番号(rno) + "'", cn)
            dTbl業務管理 = New DataTable
            cn.Open()
            dAdp業務管理.Fill(dTbl業務管理)
            cn.Close()
        Next

        For rno = 0 To Dgv営業管理.Rows.Count - 1
            dAdp営業管理 = New SqlClient.SqlDataAdapter("UPDATE 営業管理 SET 終了予定日='" & 終了予定日(rno) & "',開始予定日='" & 開始予定日(rno) & "',担当者='" & 担当者(rno) & "' WHERE 見積書番号<>'------' AND プロジェクト番号='" + プロジェクト番号(rno) + "'", cn)
            dTbl営業管理 = New DataTable
            cn.Open()
            dAdp営業管理.Fill(dTbl営業管理)
            cn.Close()
        Next
        MsgBox("同期しました。")
    End Sub



    '===============================================================================
    '
    '   表示（見積書番号表示モード）
    '
    '===============================================================================

    Private Sub RadioButton3_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton3.CheckedChanged

        If SkipFlg = True Then Exit Sub

        Button2.Enabled = False

        終了.Enabled = False


        Dim sql As String

        sql = "SELECT 営業管理.プロジェクト番号, 営業管理.受注状況, 業務管理.見積書番号 AS 見積書番号,業務管理.業務内容 AS 業務内容," & _
                 "営業管理.プロジェクト名, 営業管理.顧客名, 営業管理.見積発行日, 営業管理.見積金額, " & _
                 "営業管理.担当者, 営業管理.開始予定日, 営業管理.終了予定日, 営業管理.契約日, 営業管理.契約額, 営業管理.契約形態," & _
                 "営業管理.請求予定日1, 営業管理.入金予定日1, 営業管理.入金予定額1, 営業管理.請求日1, 営業管理.入金日1, " & _
                 "営業管理.入金額1, 営業管理.請求予定日2, 営業管理.入金予定日2, 営業管理.入金予定額2, 営業管理.請求日2, " & _
                 "営業管理.入金日2, 営業管理.入金額2, 営業管理.請求予定日3, 営業管理.入金予定日3, 営業管理.入金予定額3, " & _
                 "営業管理.請求日3, 営業管理.入金日3, 営業管理.入金額3, 営業管理.備考" & _
                 " FROM 営業管理 FULL OUTER JOIN" & _
                 " 業務管理 ON 営業管理.プロジェクト番号 = 業務管理.プロジェクト番号" & _
                 " WHERE (業務管理.業務内容 = '全体') AND (営業管理.見積書番号 = '------')"



        dAdp業務管理 = New SqlClient.SqlDataAdapter(sql, cn)
        dTbl業務管理 = New DataTable
        cn.Open()
        dAdp業務管理.Fill(dTbl業務管理)
        cBuild業務管理 = New SqlClient.SqlCommandBuilder(dAdp業務管理)

        cn.Close()



        年度条件 = "プロジェクト番号 > '" + 年度 + "-000' and プロジェクト番号 < '" + 年度 + "-999' "


        dView業務管理 = New DataView(dTbl業務管理, 年度条件, "プロジェクト番号 DESC", DataViewRowState.CurrentRows)
        Dgv営業管理.DataSource = dView業務管理




        For Me.col = 1 To dTbl業務管理.Columns.Count - 1 : Dgv営業管理.Columns(Me.col).Visible = False : Next


        Dgv営業管理.Columns("プロジェクト番号").Visible = True
        Dgv営業管理.Columns("見積書番号").Visible = True
        Dgv営業管理.Columns("プロジェクト名").Visible = True

        Dgv営業管理.Columns("顧客名").Visible = True
        Dgv営業管理.Columns("担当者").Visible = True
        Dgv営業管理.Columns("開始予定日").Visible = True
        Dgv営業管理.Columns("終了予定日").Visible = True



         For Me.row = 0 To dView業務管理.Count - 1
            If Not IsDBNull(Dgv営業管理.Rows(row).Cells("プロジェクト番号").Value) Then
                Dgv営業管理.Rows(Me.row).ReadOnly = True
                Dgv営業管理.Rows(Me.row).DefaultCellStyle.BackColor = Color.LightGray

            End If
        Next
      


        Dgv営業管理.Refresh()

    End Sub
End Class