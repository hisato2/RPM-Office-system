Public Class 営業受注
    Private dAdp受注 As SqlClient.SqlDataAdapter
    Private dTbl受注 As DataTable
    Private dView受注 As DataView
    Private row, col, row営業管理 As Integer   'rowT:dTbl用のrow変数。
    Private 契約日 As Boolean = False
    '===============================================================================
    '
    '   受注登録初期設定
    '
    '===============================================================================
    Private Sub 営業部受注登録_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor

        PrinterSet = False
        '========================================
        '   データベース設定
        '========================================
        dAdp営業管理 = New SqlClient.SqlDataAdapter("SELECT ID, プロジェクト番号, 受注状況, 見積書番号, プロジェクト名, 顧客名, 見積発行日, 見積金額, 税率, 担当者, 開始予定日, 終了予定日, 契約日, 契約額, 契約形態, 請求予定日1, 入金予定日1, 入金予定額1, 請求日1, 入金日1, 入金額1, 請求予定日2, 入金予定日2, 入金予定額2,  請求日2, 入金日2, 入金額2, 請求予定日3, 入金予定日3, 入金予定額3, 請求日3, 入金日3, 入金額3, 備考, 受注項目, 予備  From 営業管理", cn)
        cBuild営業管理 = New SqlClient.SqlCommandBuilder(dAdp営業管理)
        dTbl営業管理 = New DataTable
        cn.Open()
        dAdp営業管理.Fill(dTbl営業管理)
        cn.Close()
        dView営業管理 = New DataView(dTbl営業管理, "", "", DataViewRowState.CurrentRows)
        dView営業管理X = New DataView(dTbl営業管理, "", "", DataViewRowState.CurrentRows)


        dAdp業務管理 = New SqlClient.SqlDataAdapter("SELECT * From 業務管理", cn)
        cBuild業務管理 = New SqlClient.SqlCommandBuilder(dAdp業務管理)
        dTbl業務管理 = New DataTable
        cn.Open()
        dAdp業務管理.Fill(dTbl業務管理)
        cn.Close()
        dView業務管理 = New DataView(dTbl業務管理, "", "", DataViewRowState.CurrentRows)



        '===============================================================================
        '    コンボボックス作成
        '===============================================================================
        Dim プロジェクト番号 As String
        Dim 年度条件 As String
        年度条件 = "(プロジェクト番号 > '" + 年度 + "-000' and プロジェクト番号 < '" + 年度 + "-999') and 見積書番号='------' and 契約額 is NULL"
        dView営業管理 = New DataView(dTbl営業管理, 年度条件, "プロジェクト番号 DESC", DataViewRowState.CurrentRows)
        CBプロジェクト番号.Items.Clear()
        プロジェクト番号 = ""
        For Me.row = 0 To dView営業管理.Count - 1
            If プロジェクト番号 <> dView営業管理(row)("プロジェクト番号") Then
                プロジェクト番号 = dView営業管理(row)("プロジェクト番号")
                CBプロジェクト番号.Items.Add(プロジェクト番号)
            End If
        Next
        dView営業管理 = New DataView(dTbl営業管理, "プロジェクト番号='999999'", "", DataViewRowState.CurrentRows)
        dView営業管理X = New DataView(dTbl営業管理, "プロジェクト番号='999999'", "", DataViewRowState.CurrentRows)
        '========================================
        '   データベース設定
        '========================================
        Dgv営業管理.DataSource = dView営業管理
        For Me.col = 1 To dTbl営業管理.Columns.Count - 1
            Dgv営業管理.Columns(Me.col).Width = 80
            Dgv営業管理.Columns(Me.col).ReadOnly = True
        Next
        Dgv営業管理.Columns("見積書番号").DefaultCellStyle.BackColor = Color.LightGray
        Dgv営業管理.Columns("プロジェクト名").DefaultCellStyle.BackColor = Color.LightGray
        Dgv営業管理.Columns("見積金額").DefaultCellStyle.BackColor = Color.LightGray
        Dgv営業管理.Columns("見積金額").DefaultCellStyle.Format = "#,##0"

        Dgv営業管理.Columns("税率").DefaultCellStyle.BackColor = Color.LightGray
        Dgv営業管理.Columns("税率").DefaultCellStyle.Format = "#0.0"
        Dgv営業管理.Columns("税率").Visible = True
        Dgv営業管理.Columns("税率").Width = 35

        Dgv営業管理.Columns("見積書番号").DefaultCellStyle.BackColor = Color.LightGray
        Dgv営業管理.Columns(0).Visible = False
        Dgv営業管理.Columns("プロジェクト番号").Visible = False
        Dgv営業管理.Columns("見積書番号").Visible = True
        Dgv営業管理.Columns("見積発行日").Visible = False
        Dgv営業管理.Columns("プロジェクト名").Width = 200
        Dgv営業管理.Columns("顧客名").Visible = False
        Dgv営業管理.Columns("担当者").Visible = False
        Dgv営業管理.Columns("契約額").ReadOnly = False


        Dgv営業管理.Columns("契約額").DefaultCellStyle.Format = "#,##0"


        Dgv営業管理.Columns("契約形態").Visible = True
        Dgv営業管理.Columns("契約形態").DefaultCellStyle.BackColor = Color.Yellow

        Dgv営業管理.Columns("受注項目").Visible = True
        Dgv営業管理.Columns("受注項目").DefaultCellStyle.BackColor = Color.Yellow
        Dgv営業管理.Columns("受注項目").Width = 60
        Dgv営業管理.Columns("受注項目").DisplayIndex = 0


        Dgv営業管理.Columns("受注状況").Visible = True
        Dgv営業管理.Columns("受注状況").DefaultCellStyle.BackColor = Color.Yellow
        Dgv営業管理.Columns("受注状況").Width = 60


        Dgv営業管理.Columns("請求日1").Visible = False
        Dgv営業管理.Columns("請求日2").Visible = False
        Dgv営業管理.Columns("請求日3").Visible = False
        Dgv営業管理.Columns("入金日1").Visible = False
        Dgv営業管理.Columns("入金日2").Visible = False
        Dgv営業管理.Columns("入金日3").Visible = False
        Dgv営業管理.Columns("入金額1").Visible = False
        Dgv営業管理.Columns("入金額2").Visible = False
        Dgv営業管理.Columns("入金額3").Visible = False
        Dgv営業管理.Columns("入金予定額1").ReadOnly = False
        Dgv営業管理.Columns("入金予定額2").ReadOnly = False
        Dgv営業管理.Columns("入金予定額3").ReadOnly = False
        Dgv営業管理.Columns("入金予定額1").DefaultCellStyle.Format = "#,##0"
        Dgv営業管理.Columns("入金予定額2").DefaultCellStyle.Format = "#,##0"
        Dgv営業管理.Columns("入金予定額3").DefaultCellStyle.Format = "#,##0"
        Dgv営業管理.Columns("開始予定日").ReadOnly = False
        Dgv営業管理.Columns("終了予定日").ReadOnly = False
        Dgv営業管理.Columns("開始予定日").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv営業管理.Columns("終了予定日").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv営業管理.Columns("契約日").Visible = True
        Dgv営業管理.Columns("契約日").ReadOnly = False
        Dgv営業管理.Columns("契約日").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv営業管理.Columns("請求予定日1").ReadOnly = False
        Dgv営業管理.Columns("請求予定日2").ReadOnly = False
        Dgv営業管理.Columns("請求予定日3").ReadOnly = False
        Dgv営業管理.Columns("入金予定日1").ReadOnly = False
        Dgv営業管理.Columns("入金予定日2").ReadOnly = False
        Dgv営業管理.Columns("入金予定日3").ReadOnly = False
        Dgv営業管理.Columns("請求予定日1").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv営業管理.Columns("請求予定日2").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv営業管理.Columns("請求予定日3").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv営業管理.Columns("入金予定日1").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv営業管理.Columns("入金予定日2").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv営業管理.Columns("入金予定日3").DefaultCellStyle.Format = "yyyy/M/d"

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


        Dgv営業管理.Columns("備考").Visible = False



        '========================================
        '   初期設定
        '========================================
        Dgv営業管理.Enabled = False

        Me.Cursor = System.Windows.Forms.Cursors.Default
    End Sub
    '===============================================================================
    '
    '   終了
    '
    '===============================================================================
    Private Sub 終了_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 終了.Click

        Dim frm As New 初期画面

        cn.Open()
        Try
            dAdp営業管理.Update(dTbl営業管理)
        Catch ex As Exception
            cn.Close()
            MsgBox(ErrorToString)
            frm.Show()
            Me.Close()
        End Try
        cn.Close()

        frm.Show()
        Me.Close()
        Me.Hide()
    End Sub

    '===============================================================================
    '
    '   プロジェクトの選択
    '
    '===============================================================================
    Private Sub CBプロジェクト番号_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CBプロジェクト番号.SelectedIndexChanged

        dView営業管理 = New DataView(dTbl営業管理, "プロジェクト番号='" + CBプロジェクト番号.Text + "' and 見積書番号='------'", "", DataViewRowState.CurrentRows)
        Lプロジェクト名.Text = dView営業管理(0)("プロジェクト名")


        dView営業管理 = New DataView(dTbl営業管理, "プロジェクト番号='" + CBプロジェクト番号.Text + "' and 見積書番号<>'------'", "", DataViewRowState.CurrentRows)
        If dView営業管理.Count = 0 Then
            ans = MsgBox("見積書が存在しません。", MsgBoxStyle.OkOnly)
            Exit Sub
        End If

        L顧客名.Text = dView営業管理(0)("顧客名")
        条件 = "プロジェクト番号='" + CBプロジェクト番号.Text + "' and 見積書番号 <>'------'"
        dView営業管理 = New DataView(dTbl営業管理, 条件, "", DataViewRowState.CurrentRows)
        dView営業管理X = New DataView(dTbl営業管理, 条件, "", DataViewRowState.CurrentRows)
        Dgv営業管理.DataSource = dView営業管理
        Dgv営業管理.Refresh()
        Dgv営業管理.Enabled = True
        For Me.row = 0 To dView営業管理X.Count - 1
            If IsDBNull(dView営業管理X(Me.row)("契約額")) Then
                If Not IsDBNull(dView営業管理X(Me.row)("見積金額")) Then dView営業管理X(Me.row)("契約額") = dView営業管理X(Me.row)("見積金額")
            End If
        Next
    End Sub

    '===============================================================================
    '
    '   入力位置セット&契約形態セット
    '
    '===============================================================================
    Private Sub Dgv営業管理_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv営業管理.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If e.ColumnIndex < 0 Then Exit Sub
        Dim row As Integer = e.RowIndex
        Me.col = e.ColumnIndex
        Me.row = e.RowIndex
        If Me.row < 0 Then Exit Sub
        If Me.col < 0 Then Exit Sub
        Dim Cname As String
        Cname = dTbl営業管理.Columns(Me.col).ColumnName
        '===============================================================================
        '    契約形態セット
        '===============================================================================
        If Cname = "契約形態" Then
            If IsDBNull(dView営業管理X(Me.row)("契約形態")) Then
                dView営業管理X(Me.row)("契約形態") = "契約書"
            Else
                Dim 形態 As String = ""
                If Not IsDBNull(dView営業管理X(Me.row)("契約形態")) Then 形態 = dView営業管理X(Me.row)("契約形態")
                Select Case 形態
                    Case ""
                        dView営業管理X(Me.row)("契約形態") = "契約書"
                    Case "契約書"
                        dView営業管理X(Me.row)("契約形態") = "発注書"
                    Case "発注書"
                        dView営業管理X(Me.row)("契約形態") = "なし"
                    Case "なし"
                        dView営業管理X(Me.row)("契約形態") = Nothing
                End Select
            End If
        End If
        '===============================================================================
        '    消費税率
        '===============================================================================

        If Cname = "税率" Then
            If IsDBNull(dView営業管理X(Me.row)("税率")) Then
                dView営業管理X(Me.row)("税率") = System.DBNull.Value

            End If
            ' Else
            Dim 税率 As String


            If Not IsDBNull(dView営業管理X(Me.row)("税率")) Then 税率 = dView営業管理X(Me.row)("税率")

            Select Case Val(税率)
                Case 0

                    dView営業管理X(Me.row)("税率") = "8%"
                Case 8
                    dView営業管理X(Me.row)("税率") = "10%"
                Case 10
                    '      dView営業管理X(Me.row)("税率") = "12%"
                    '  Case 12
                    dView営業管理X(Me.row)("税率") = System.DBNull.Value

            End Select


        End If

        '===============================================================================
        '    受注状況
        '===============================================================================

        If Cname = "受注状況" Then
            If IsDBNull(dView営業管理X(Me.row)("受注状況")) Then
                dView営業管理X(Me.row)("受注状況") = ""
            End If
            ' Else
            Dim 備考 As String = ""
            If Not IsDBNull(dView営業管理X(Me.row)("受注状況")) Then 備考 = dView営業管理X(Me.row)("受注状況")

            Select Case Trim(備考)
                Case ""
                    dView営業管理X(Me.row)("受注状況") = "受注"
                Case "受注"
                    dView営業管理X(Me.row)("受注状況") = "未定"
                Case "未定"
                    dView営業管理X(Me.row)("受注状況") = "キャンセル"
                Case "キャンセル"
                    dView営業管理X(Me.row)("受注状況") = ""
            End Select


            dTbl業務管理 = New DataTable
            dAdp業務管理 = New SqlClient.SqlDataAdapter("SELECT * From 業務管理", cn)
            cBuild業務管理 = New SqlClient.SqlCommandBuilder(dAdp業務管理)
            cn.Open()
            dAdp業務管理.Fill(dTbl業務管理)
            cn.Close()
            dView業務管理 = New DataView(dTbl業務管理, "プロジェクト番号='" & CBプロジェクト番号.Text & "'", "", DataViewRowState.CurrentRows)
            If dView業務管理.Count Then
                dView業務管理(0)("受注状況") = dView営業管理X(Me.row)("受注状況")
            End If
            cn.Open()
            dAdp業務管理.Update(dTbl業務管理)
            cn.Close()
        End If

        '===============================================================================
        '    受注項目セット
        '===============================================================================

        If Cname = "受注項目" Then
            If IsDBNull(dView営業管理X(Me.row)("受注項目")) Then
                dView営業管理X(Me.row)("受注項目") = ""
            End If
            ' Else
            Dim 受注項目 As String = ""
            If Not IsDBNull(dView営業管理X(Me.row)("受注項目")) Then 受注項目 = dView営業管理X(Me.row)("受注項目")

            Select Case Trim(受注項目)
                Case ""
                    dView営業管理X(Me.row)("受注項目") = "作成"
                Case "作成"
                    dView営業管理X(Me.row)("受注項目") = "ＱＣ"
                Case "ＱＣ"
                    dView営業管理X(Me.row)("受注項目") = "翻訳"
                Case "翻訳"
                    dView営業管理X(Me.row)("受注項目") = "コンサル"
                Case "コンサル"
                    dView営業管理X(Me.row)("受注項目") = ""
            End Select
        End If

    End Sub


    Private Sub Dgv営業管理_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv営業管理.CellLeave
        cn.Open()
        Try
            dAdp営業管理.Update(dTbl営業管理)
        Catch ex As Exception
            cn.Close()
            MsgBox(ErrorToString)
        End Try
        cn.Close()

    End Sub

    Private Sub Dgv営業管理_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv営業管理.CellContentClick

    End Sub
End Class