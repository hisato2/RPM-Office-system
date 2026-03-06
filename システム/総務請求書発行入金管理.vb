Public Class 総務請求書発行入金管理
    Private col, row, col確認 As Integer
    Private 当月, 入金月 As String
    Private 請求月 As String
    Private 入金日, 請求日 As Date
    Private skip As Boolean = True
    Private row営業管理 As Integer
    Private 請求書番号, 納品書番号 As String

    '===============================================================================
    '
    '   初期設定
    '
    '===============================================================================
    Private Sub 営業部請求書発行_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load



        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor

        skip = True
        '========================================
        '   コンボボックスの設定
        '========================================
        Dim DDD As Date
        CBdate.Items.Clear()
        For i = 0 To 15
            DDD = Today.AddMonths(3 - i)
            CBdate.Items.Add(Format(DDD, "yyyy/M"))
        Next
        CBdate.Text = Format(Today, "yyyy/M")
        '========================================
        '   データベース見積詳細
        '========================================
        dAdp見積明細 = New SqlClient.SqlDataAdapter("SELECT * From 見積明細", cn)
        dTbl見積明細 = New DataTable
        cn.Open()
        dAdp見積明細.Fill(dTbl見積明細)
        cn.Close()
        '========================================
        '   データベース設定
        '========================================
        dAdp営業管理 = New SqlClient.SqlDataAdapter("SELECT * From 営業管理 where 受注状況='受注'", cn)
        dTbl営業管理 = New DataTable
        cn.Open()
        dAdp営業管理.Fill(dTbl営業管理)
        cn.Close()
        cBuild営業管理 = New SqlClient.SqlCommandBuilder(dAdp営業管理)
        dTbl営業管理.Columns.Add("入金日")
        dTbl営業管理.Columns.Add("入金額")
        dTbl営業管理.Columns.Add("請求日")
        dTbl営業管理.Columns.Add("請求額")
        skip = False
        Call 表示()

        Me.Cursor = System.Windows.Forms.Cursors.Default

    End Sub



    '===============================================================================
    '
    '   表示
    '
    '===============================================================================
    Private Sub 表示()
        '========================================
        '   当月入金日、当月入金額
        '========================================
        当月 = CBdate.Text
        '        On Error GoTo err
        For Me.row = 0 To dTbl営業管理.Rows.Count - 1
            ''    dTbl営業管理.Rows(Me.row)("入金日") = DBNull.Value
            ''    dTbl営業管理.Rows(Me.row)("入金日") = ""
            入金日 = Nothing
            入金月 = ""
            If Not IsDBNull(dTbl営業管理.Rows(Me.row)("入金予定日1")) Then
                入金日 = dTbl営業管理.Rows(Me.row)("入金予定日1")
                入金月 = Format(入金日, "yyyy/M")
            End If
            If 当月 = 入金月 Then
                dTbl営業管理.Rows(Me.row)("入金日") = 入金日
                If Not IsDBNull(dTbl営業管理.Rows(Me.row)("入金予定額1")) Then dTbl営業管理.Rows(Me.row)("入金額") = dTbl営業管理.Rows(Me.row)("入金予定額1")
            End If
            入金日 = Nothing
            入金月 = ""
            If Not IsDBNull(dTbl営業管理.Rows(Me.row)("入金予定日2")) Then
                入金日 = dTbl営業管理.Rows(Me.row)("入金予定日2")
                入金月 = Format(入金日, "yyyy/M")
            End If
            If 当月 = 入金月 Then
                dTbl営業管理.Rows(Me.row)("入金日") = 入金日
                If Not IsDBNull(dTbl営業管理.Rows(Me.row)("入金予定額2")) Then dTbl営業管理.Rows(Me.row)("入金額") = dTbl営業管理.Rows(Me.row)("入金予定額2")
            End If
            入金日 = Nothing
            入金月 = ""
            If Not IsDBNull(dTbl営業管理.Rows(Me.row)("入金予定日3")) Then
                入金日 = dTbl営業管理.Rows(Me.row)("入金予定日3")
                入金月 = Format(入金日, "yyyy/M")
            End If
            If 当月 = 入金月 Then
                dTbl営業管理.Rows(Me.row)("入金日") = 入金日
                If Not IsDBNull(dTbl営業管理.Rows(Me.row)("入金予定額3")) Then dTbl営業管理.Rows(Me.row)("入金額") = dTbl営業管理.Rows(Me.row)("入金予定額3")
            End If
        Next
        '========================================
        '   当月請求日、当月請求額
        '========================================
        For Me.row = 0 To dTbl営業管理.Rows.Count - 1
            ''   dTbl営業管理.Rows(Me.row)("請求日") = System.DBNull.Value
            ''    dTbl営業管理.Rows(Me.row)("請求日") = ""
            請求日 = Nothing
            請求月 = Nothing
            If Not IsDBNull(dTbl営業管理.Rows(Me.row)("請求予定日1")) Then
                請求日 = dTbl営業管理.Rows(Me.row)("請求予定日1")
                請求月 = Format(請求日, "yyyy/M")
            End If
            If 当月 = 請求月 Then
                dTbl営業管理.Rows(Me.row)("請求日") = 請求日
                If Not IsDBNull(dTbl営業管理.Rows(Me.row)("入金予定額1")) Then dTbl営業管理.Rows(Me.row)("請求額") = dTbl営業管理.Rows(Me.row)("入金予定額1")
            End If
            請求日 = Nothing
            請求月 = Nothing
            If Not IsDBNull(dTbl営業管理.Rows(Me.row)("請求予定日2")) Then
                請求日 = dTbl営業管理.Rows(Me.row)("請求予定日2")
                請求月 = Format(請求日, "yyyy/M")
            End If
            If 当月 = 請求月 Then
                dTbl営業管理.Rows(Me.row)("請求日") = 請求日
                If Not IsDBNull(dTbl営業管理.Rows(Me.row)("入金予定額2")) Then dTbl営業管理.Rows(Me.row)("請求額") = dTbl営業管理.Rows(Me.row)("入金予定額2")
            End If
            請求日 = Nothing
            請求月 = Nothing
            If Not IsDBNull(dTbl営業管理.Rows(Me.row)("請求予定日3")) Then
                請求日 = dTbl営業管理.Rows(Me.row)("請求予定日3")
                請求月 = Format(請求日, "yyyy/M")
            End If
            If 当月 = 請求月 Then
                dTbl営業管理.Rows(Me.row)("請求日") = 請求日
                If Not IsDBNull(dTbl営業管理.Rows(Me.row)("入金予定額3")) Then dTbl営業管理.Rows(Me.row)("請求額") = dTbl営業管理.Rows(Me.row)("入金予定額3")
            End If
        Next
        '===============================================================================
        '    条件設定（請求）
        '===============================================================================
        If R請求書.Checked = True Then 条件 = "請求日 is not NULL"
        '===============================================================================
        '    条件設定（入金）
        '===============================================================================
        If R当月.Checked = True Then 条件 = "入金日 is not NULL"

        If 条件 = "" Then
            条件 = "受注状況 <> 'キャンセル'"
            '   条件 = "受注状況 = 'キャンセル'"
        Else
            条件 = 条件 & " and 受注状況 <> 'キャンセル'"
            '   条件 = 条件 & " and 受注状況 = 'キャンセル'"
        End If
    
        '==============================================================================
        '===============================================================================
        '    表示
        '===============================================================================
        dView営業管理 = New DataView(dTbl営業管理, 条件, "", DataViewRowState.CurrentRows)
        dView営業管理X = New DataView(dTbl営業管理, 条件, "", DataViewRowState.CurrentRows)
        Dgv営業管理.DataSource = dView営業管理
        For Me.col = 0 To dTbl営業管理.Columns.Count - 1
            Dgv営業管理.Columns(Me.col).ReadOnly = True
        Next
        Dgv営業管理.Columns(0).Visible = False
        '    Dgv営業管理.Columns("顧客名").Width = 100
        '    Dgv営業管理.Columns("見積書番号").Width = 75
        '    Dgv営業管理.Columns("プロジェクト名").Width = 150
        Dgv営業管理.Columns("見積金額").Visible = False
        Dgv営業管理.Columns("契約額").Visible = False
        Dgv営業管理.Columns("契約形態").Visible = False
        Dgv営業管理.Columns("契約日").Visible = True
        Dgv営業管理.Columns("契約日").DefaultCellStyle.Format = "yyyy/M/d"

        dView営業管理 = New DataView(dTbl営業管理, 条件, "", DataViewRowState.CurrentRows)
        dView営業管理X = New DataView(dTbl営業管理, 条件, "", DataViewRowState.CurrentRows)
        Dgv営業管理.DataSource = dView営業管理
        For Me.col = 1 To dTbl営業管理.Columns.Count - 1
            Dgv営業管理.Columns(Me.col).Width = 80
        Next
        Dgv営業管理.Columns(0).Visible = False
        '    Dgv営業管理.Columns("プロジェクト名").Width = 150
        '    Dgv営業管理.Columns("顧客名").Width = 100
        '    Dgv営業管理.Columns("見積書番号").Width = 90
        For Me.col = 0 To dTbl営業管理.Columns.Count - 1
            Dgv営業管理.Columns(Me.col).DefaultCellStyle.BackColor = Color.LightGray
        Next
        Dgv営業管理.Columns("プロジェクト名").DefaultCellStyle.BackColor = Color.Honeydew
        Dgv営業管理.Columns("顧客名").DefaultCellStyle.BackColor = Color.Honeydew
        Dgv営業管理.Columns("見積書番号").Visible = False
        Dgv営業管理.Columns("見積金額").Visible = False
        Dgv営業管理.Columns("契約形態").Visible = False
        Dgv営業管理.Columns("契約日").Visible = False
        Dgv営業管理.Columns("終了予定日").Visible = False
        Dgv営業管理.Columns("契約日").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv営業管理.Columns("終了予定日").DefaultCellStyle.Format = "yyyy/M/d"


        Dgv営業管理.Columns("請求日1").DefaultCellStyle.BackColor = Color.White
        Dgv営業管理.Columns("請求日2").DefaultCellStyle.BackColor = Color.White
        Dgv営業管理.Columns("請求日3").DefaultCellStyle.BackColor = Color.White
        Dgv営業管理.Columns("請求日1").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv営業管理.Columns("請求日2").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv営業管理.Columns("請求日3").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv営業管理.Columns("入金日1").DefaultCellStyle.BackColor = Color.White
        Dgv営業管理.Columns("入金日2").DefaultCellStyle.BackColor = Color.White
        Dgv営業管理.Columns("入金日3").DefaultCellStyle.BackColor = Color.White
        Dgv営業管理.Columns("入金日1").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv営業管理.Columns("入金日2").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv営業管理.Columns("入金日3").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv営業管理.Columns("入金額1").DefaultCellStyle.BackColor = Color.White
        Dgv営業管理.Columns("入金額2").DefaultCellStyle.BackColor = Color.White
        Dgv営業管理.Columns("入金額3").DefaultCellStyle.BackColor = Color.White
        Dgv営業管理.Columns("入金額1").DefaultCellStyle.Format = "#,##0"
        Dgv営業管理.Columns("入金額2").DefaultCellStyle.Format = "#,##0"
        Dgv営業管理.Columns("入金額3").DefaultCellStyle.Format = "#,##0"
        Dgv営業管理.Columns("入金予定額1").DefaultCellStyle.Format = "#,##0"
        Dgv営業管理.Columns("入金予定額2").DefaultCellStyle.Format = "#,##0"
        Dgv営業管理.Columns("入金予定額3").DefaultCellStyle.Format = "#,##0"
        Dgv営業管理.Columns("入金日").Visible = False
        Dgv営業管理.Columns("入金額").Visible = False
        Dgv営業管理.Columns("請求日").Visible = True
        Dgv営業管理.Columns("請求額").Visible = False
        Dgv営業管理.Columns("入金日").DefaultCellStyle.Format = "yyyy/M/d"
        Dgv営業管理.Columns("請求日").DefaultCellStyle.Format = "yyyy/M/d"

        Dgv営業管理.Columns("見積発行日").Visible = False
        Dgv営業管理.Columns("見積発行日").DefaultCellStyle.Format = "yyyy/M/d"
        '        Dgv営業管理.Columns("当月請求日").Visible = False
        '        Dgv営業管理.Columns("当月請求額").Visible = False
        '        Dgv営業管理.Columns("当月入金日").Visible = False
        '        Dgv営業管理.Columns("当月入金額").Visible = False
        Dgv営業管理.Columns("備考").Visible = False
        Dgv営業管理.Columns("請求日1").ReadOnly = False
        Dgv営業管理.Columns("請求日2").ReadOnly = False
        Dgv営業管理.Columns("請求日3").ReadOnly = False
        Dgv営業管理.Columns("入金日1").ReadOnly = False
        Dgv営業管理.Columns("入金日2").ReadOnly = False
        Dgv営業管理.Columns("入金日3").ReadOnly = False
        Dgv営業管理.Columns("入金額1").ReadOnly = False
        Dgv営業管理.Columns("入金額2").ReadOnly = False
        Dgv営業管理.Columns("入金額3").ReadOnly = False


        Dgv営業管理.Columns("見積発行日").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        Dgv営業管理.Columns("契約日").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("終了予定日").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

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

        Dgv営業管理.Columns("入金予定日1").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("入金予定日2").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("入金予定日3").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight


        Dgv営業管理.Columns("入金額").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("請求日").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("入金日").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("請求額").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        Dgv営業管理.Columns("請求予定日1").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("請求予定日2").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Dgv営業管理.Columns("請求予定日3").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        Dgv営業管理.Columns("請求日").Visible = False

        Dgv営業管理.Columns("受注状況").Visible = False


        '===============================================================================
        '    条件設定（請求）
        '===============================================================================
        If R請求書.Checked = True Then
            Dgv営業管理.Columns("請求予定日1").Visible = True
            Dgv営業管理.Columns("請求予定日2").Visible = True
            Dgv営業管理.Columns("請求予定日3").Visible = True

            Dgv営業管理.Columns("入金予定日1").Visible = False
            Dgv営業管理.Columns("入金予定日2").Visible = False
            Dgv営業管理.Columns("入金予定日3").Visible = False
            Dgv営業管理.Columns("請求予定日1").DefaultCellStyle.Format = "yyyy/M/d"
            Dgv営業管理.Columns("請求予定日2").DefaultCellStyle.Format = "yyyy/M/d"
            Dgv営業管理.Columns("請求予定日3").DefaultCellStyle.Format = "yyyy/M/d"
            Dgv営業管理.Columns("入金予定日1").DefaultCellStyle.Format = "yyyy/M/d"
            Dgv営業管理.Columns("入金予定日2").DefaultCellStyle.Format = "yyyy/M/d"
            Dgv営業管理.Columns("入金予定日3").DefaultCellStyle.Format = "yyyy/M/d"
            Dgv営業管理.Columns("請求日1").Visible = True
            Dgv営業管理.Columns("請求日2").Visible = True
            Dgv営業管理.Columns("請求日3").Visible = True

            Dgv営業管理.Columns("入金日1").Visible = False
            Dgv営業管理.Columns("入金日2").Visible = False
            Dgv営業管理.Columns("入金日3").Visible = False
            Dgv営業管理.Columns("入金額1").Visible = False
            Dgv営業管理.Columns("入金額2").Visible = False
            Dgv営業管理.Columns("入金額3").Visible = False

            Dgv営業管理.Columns("入金額1").DefaultCellStyle.Format = "#,##0"
            Dgv営業管理.Columns("入金額2").DefaultCellStyle.Format = "#,##0"
            Dgv営業管理.Columns("入金額3").DefaultCellStyle.Format = "#,##0"
        End If
        '===============================================================================
        '    条件設定（入金）
        '===============================================================================
        If R当月.Checked = True Then
            Dgv営業管理.Columns("請求予定日1").Visible = False
            Dgv営業管理.Columns("請求予定日2").Visible = False
            Dgv営業管理.Columns("請求予定日3").Visible = False
            Dgv営業管理.Columns("入金予定日1").Visible = True
            Dgv営業管理.Columns("入金予定日2").Visible = True
            Dgv営業管理.Columns("入金予定日3").Visible = True
            Dgv営業管理.Columns("請求日1").Visible = False
            Dgv営業管理.Columns("請求日2").Visible = False
            Dgv営業管理.Columns("請求日3").Visible = False
            Dgv営業管理.Columns("入金日1").Visible = True
            Dgv営業管理.Columns("入金日2").Visible = True
            Dgv営業管理.Columns("入金日3").Visible = True
            Dgv営業管理.Columns("入金額1").Visible = True
            Dgv営業管理.Columns("入金額2").Visible = True
            Dgv営業管理.Columns("入金額3").Visible = True
            Dgv営業管理.Columns("入金額1").DefaultCellStyle.Format = "#,##0"
            Dgv営業管理.Columns("入金額2").DefaultCellStyle.Format = "#,##0"
            Dgv営業管理.Columns("入金額3").DefaultCellStyle.Format = "#,##0"
        End If




        Dim Path As String = ccS + "\総務請求書発行入金管理.txt"
        Dim TextFile As IO.StreamReader
        Dim text As String = ""
        Dim Width(100) As String
        text = ""
        ''    On Error Resume Next
        If System.IO.File.Exists(Path) = True Then
            TextFile = New IO.StreamReader(Path, System.Text.Encoding.Default)
            text = TextFile.ReadToEnd
            TextFile.Close()
            Width = Split(text, ",")



            text = ""
            If System.IO.File.Exists(Path) = True Then
                TextFile = New IO.StreamReader(Path, System.Text.Encoding.Default)
                text = TextFile.ReadToEnd
                TextFile.Close()
                Width = Split(text, ",")
                On Error Resume Next

                Dgv営業管理.Columns("プロジェクト番号").Width = Val(Width(0))

                Dgv営業管理.Columns("受注状況").Width = Val(Width(1))
                Dgv営業管理.Columns("見積書番号").Width = Val(Width(2))
                Dgv営業管理.Columns("顧客名").Width = Val(Width(3))
                Dgv営業管理.Columns("見積発行日").Width = Val(Width(4))
                Dgv営業管理.Columns("見積金額").Width = Val(Width(5))
                Dgv営業管理.Columns("担当者").Width = Val(Width(6))
                Dgv営業管理.Columns("開始予定日").Width = Val(Width(7))
                Dgv営業管理.Columns("終了予定日").Width = Val(Width(8))
                Dgv営業管理.Columns("契約日").Width = Val(Width(9))
                Dgv営業管理.Columns("契約額").Width = Val(Width(10))
                Dgv営業管理.Columns("契約形態").Width = Val(Width(11))
                Dgv営業管理.Columns("請求予定日1").Width = Val(Width(12))
                Dgv営業管理.Columns("入金予定日1").Width = Val(Width(13))
                Dgv営業管理.Columns("入金予定額1").Width = Val(Width(14))
                Dgv営業管理.Columns("請求日1").Width = Val(Width(15))
                Dgv営業管理.Columns("入金日1").Width = Val(Width(16))
                Dgv営業管理.Columns("入金額1").Width = Val(Width(17))
                Dgv営業管理.Columns("請求予定日2").Width = Val(Width(18))
                Dgv営業管理.Columns("入金予定日2").Width = Val(Width(19))
                Dgv営業管理.Columns("入金予定額2").Width = Val(Width(20))
                Dgv営業管理.Columns("請求日2").Width = Val(Width(21))
                Dgv営業管理.Columns("入金日2").Width = Val(Width(22))
                Dgv営業管理.Columns("入金額2").Width = Val(Width(23))
                Dgv営業管理.Columns("請求予定日3").Width = Val(Width(24))
                Dgv営業管理.Columns("入金予定日3").Width = Val(Width(25))
                Dgv営業管理.Columns("入金予定額3").Width = Val(Width(26))
                Dgv営業管理.Columns("請求日3").Width = Val(Width(27))
                Dgv営業管理.Columns("入金日3").Width = Val(Width(28))
                Dgv営業管理.Columns("入金額3").Width = Val(Width(29))
                Dgv営業管理.Columns("プロジェクト名").Width = Val(Width(30))
                On Error Resume Next
            End If



        End If


err:
        On Error GoTo 0
        Dgv営業管理.Columns("開始予定日").Visible = False
        skip = False
        row営業管理 = 0
    End Sub
    '===============================================================================
    '
    '   終了
    '
    '===============================================================================
    Private Sub 終了_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 終了.Click



        Dim Path As String = ccS + "\総務請求書発行入金管理.txt"

        Dim TextFile As IO.StreamWriter
        Dim text As String = ""


        text = text + Str(Dgv営業管理.Columns("プロジェクト番号").Width) + ","

        text = text + Str(Dgv営業管理.Columns("受注状況").Width) + ","
        text = text + Str(Dgv営業管理.Columns("見積書番号").Width) + ","
        text = text + Str(Dgv営業管理.Columns("顧客名").Width) + ","
        text = text + Str(Dgv営業管理.Columns("見積発行日").Width) + ","
        text = text + Str(Dgv営業管理.Columns("見積金額").Width) + ","
        text = text + Str(Dgv営業管理.Columns("担当者").Width) + ","
        text = text + Str(Dgv営業管理.Columns("開始予定日").Width) + ","
        text = text + Str(Dgv営業管理.Columns("終了予定日").Width) + ","
        text = text + Str(Dgv営業管理.Columns("契約日").Width) + ","
        text = text + Str(Dgv営業管理.Columns("契約額").Width) + ","
        text = text + Str(Dgv営業管理.Columns("契約形態").Width) + ","
        text = text + Str(Dgv営業管理.Columns("請求予定日1").Width) + ","
        text = text + Str(Dgv営業管理.Columns("入金予定日1").Width) + ","
        text = text + Str(Dgv営業管理.Columns("入金予定額1").Width) + ","
        text = text + Str(Dgv営業管理.Columns("請求日1").Width) + ","
        text = text + Str(Dgv営業管理.Columns("入金日1").Width) + ","
        text = text + Str(Dgv営業管理.Columns("入金額1").Width) + ","
        text = text + Str(Dgv営業管理.Columns("請求予定日2").Width) + ","
        text = text + Str(Dgv営業管理.Columns("入金予定日2").Width) + ","
        text = text + Str(Dgv営業管理.Columns("入金予定額2").Width) + ","
        text = text + Str(Dgv営業管理.Columns("請求日2").Width) + ","
        text = text + Str(Dgv営業管理.Columns("入金日2").Width) + ","
        text = text + Str(Dgv営業管理.Columns("入金額2").Width) + ","
        text = text + Str(Dgv営業管理.Columns("請求予定日3").Width) + ","
        text = text + Str(Dgv営業管理.Columns("入金予定日3").Width) + ","
        text = text + Str(Dgv営業管理.Columns("入金予定額3").Width) + ","
        text = text + Str(Dgv営業管理.Columns("請求日3").Width) + ","
        text = text + Str(Dgv営業管理.Columns("入金日3").Width) + ","
        text = text + Str(Dgv営業管理.Columns("入金額3").Width) + ","
        text = text + Str(Dgv営業管理.Columns("プロジェクト名").Width) + ","
        TextFile = New IO.StreamWriter(New IO.FileStream(Path, IO.FileMode.Create))
        TextFile.Write(text)
        TextFile.Close()


        Dim frm As New 初期画面

        cn.Open()
        Try
            dAdp営業管理.Update(dTbl営業管理)
        Catch ex As Exception
            cn.Close()
            MsgBox(ErrorToString)
            frm.Show()
            Me.Close()
            Me.Hide()

        End Try
        cn.Close()

        frm.Show()
        Me.Close()
        Me.Hide()

    End Sub
    '===============================================================================
    '
    '   当月入金印刷
    '
    '===============================================================================
    Private Sub 当月入金印刷_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 当月入金印刷.Click
        Dim 入金日1 As Date
        '' Dim 入金予定表 As String = BaseDir + "Work\入金予定表.xls"
        '===============================================================================
        '    入金予定表コピーして作成
        '===============================================================================
        Dim TempFile As String = "Tmp入金予定表.xls"
        Dim WorkFile As String = ccS + "\" + TempFile
        Call ExcelDel()
        If System.IO.File.Exists(WorkFile) Then System.IO.File.Delete(WorkFile)
        System.IO.File.Copy(BaseDir + "Template\" + TempFile, WorkFile)
        xlapp = CreateObject("Excel.Application")
        xlapp.DisplayAlerts = False
        xlbook = xlapp.Workbooks.Open(WorkFile)

        xlsheet = xlbook.Sheets(1)
        On Error Resume Next
        '===============================================================================
        '    入金予定表
        '===============================================================================
        xlsheet.Cells(2, 5) = Format(Today, "yyyy年M月d日")
        xlsheet.Cells(3, 2) = Mid(CBdate.Text, 6) + "月分入金予定表"
        条件 = "当月入金額<>''"
        dView営業管理 = New DataView(dTbl営業管理, 条件, "", DataViewRowState.CurrentRows)
        Dgv営業管理.DataSource = dView営業管理
        For Me.row = 0 To dView営業管理.Count - 1
            xlsheet.Cells(Me.row + 6, 1) = dView営業管理(Me.row)("顧客名")
            xlsheet.Cells(Me.row + 6, 2) = dView営業管理(Me.row)("プロジェクト番号")
            xlsheet.Cells(Me.row + 6, 3) = dView営業管理(Me.row)("見積書番号")
            入金日1 = dView営業管理(Me.row)("当月入金日")
            xlsheet.Cells(Me.row + 6, 4) = Format(入金日1, "yyyy/M/d")
            xlsheet.Cells(Me.row + 6, 5) = Format(Val(dView営業管理(Me.row)("当月入金額")), "#,##0")
        Next
        On Error GoTo 0
        '===============================================================================
        '    入金予定表表示
        '===============================================================================
        xlapp.Visible = True
        'xlbook.close()
    End Sub

    '===============================================================================
    '
    '   請求書印刷指示
    '
    '===============================================================================
    Private Sub 請求書印刷指示_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 請求書印刷.Click
        Dim 顧客名 As String = dView営業管理(row営業管理)("顧客名")
        Dim 見積書番号 As String = dView営業管理(row営業管理)("見積書番号")
        Dim プロジェクト名 As String = dView営業管理(row営業管理)("プロジェクト名")
        Dim プロジェクト番号 As String = dView営業管理(row営業管理)("プロジェクト番号")
        Dim 回数表記 As String
        Dim 当月請求額 As String

        Dim 当月請求額合計 As Double

        Dim 税率 As String

        Dim line_max As Integer

        If IsDBNull(dView営業管理(row営業管理)("税率")) Then
            税率 = "5%"
        Else
            税率 = dView営業管理(row営業管理)("税率")
        End If



        dView見積明細 = New DataView(dTbl見積明細, "見積書番号='" + 見積書番号 + "'", "", DataViewRowState.CurrentRows)
        '===============================================================================
        '    請求日登録
        '===============================================================================
        回数表記 = ""
        当月請求額 = ""

        If Not IsDBNull(dView営業管理(row営業管理)("請求予定日1")) Then
            If Format(dView営業管理(row営業管理)("請求予定日1"), "yyyy/M") = 当月 Then
                ''dView営業管理X(row営業管理)("請求日1") = Format(Today, "yyyy/M/d")
                回数表記 = "（一回目お支払い）"
                当月請求額 = "入金予定額1"
            End If
        End If
        If Not IsDBNull(dView営業管理(row営業管理)("請求予定日2")) Then
            If Format(dView営業管理(row営業管理)("請求予定日2"), "yyyy/M") = 当月 Then
                ''dView営業管理X(row営業管理)("請求日2") = Format(Today, "yyyy/M/d")
                回数表記 = "（二回目お支払い）"
                当月請求額 = ""
                当月請求額 = "入金予定額2"
            End If
        Else
            回数表記 = ""
        End If
        If Not IsDBNull(dView営業管理(row営業管理)("請求予定日3")) Then
            If Format(dView営業管理(row営業管理)("請求予定日3"), "yyyy/M") = 当月 Then
                ''dView営業管理X(row営業管理)("請求日3") = Format(Today, "yyyy/M/d")
                回数表記 = "（三回目お支払い）"
                当月請求額 = "入金予定額3"

            End If
        End If

        '===============================================================================
        '    請求書番号取得
        '===============================================================================
        Dim 請求書 As String
        ''        請求書番号 = Format(DTP1.Value, "yyyyMM") + Trim(Mid(Str(Me.row + 101), 3, 2))
        sel_row = Val(row1.Text)

        請求書番号 = Mid(CBdate.Text, 1, 4) + Microsoft.VisualBasic.Right("0" & Mid(CBdate.Text, 6), 2) + Trim(Mid(Str(sel_row + 101), 3, 2))
        '===============================================================================
        '    請求書ファイルコピーして作成
        '===============================================================================
        ''        Dim TempFile As String = "Tmp請求書2.xls"





        For Me.row = 0 To dView見積明細.Count - 1
            If Not IsDBNull(dView見積明細(row)("金額")) Then
                line_max = row
            End If
        Next
        Dim TempFile As String = "Tmp請求書.xls"

        If line_max > 26 Then
            TempFile = "Tmp請求書_40行.xls"
        End If








        Dim WorkFile As String = ccS + "\" + TempFile
        Call ExcelDel()
        If System.IO.File.Exists(WorkFile) Then System.IO.File.Delete(WorkFile)
        System.IO.File.Copy(BaseDir + "Template\" + TempFile, WorkFile)
        xlapp = CreateObject("Excel.Application")
        xlapp.DisplayAlerts = False
        xlbook = xlapp.Workbooks.Open(WorkFile)


        xlsheet = xlbook.Sheets(1)

        '===============================================================================
        '    請求書作成
        '===============================================================================
      
        xlsheet.Cells(2, 6) = プロジェクト番号
        xlsheet.Cells(5, 6) = Format(Today, "yyyy年M月d日")
        xlsheet.Cells(6, 6) = "請求書No." + 請求書番号
        xlsheet.Cells(7, 2) = 顧客名 + "　殿"
        xlsheet.Cells(17, 3) = プロジェクト名 + 回数表記
     
        ''     xlsheet.Cells(48, 5) = 税率

        On Error Resume Next
        当月請求額合計 = 0
        


        For Me.row = 0 To dView見積明細.Count - 1
            xlsheet.Cells(23 + Me.row, 2) = dView見積明細(Me.row)("見積明細")
            xlsheet.Cells(23 + Me.row, 5) = dView見積明細(Me.row)("明細金額")
            xlsheet.Cells(23 + Me.row, 6) = dView見積明細(Me.row)("金額")
            当月請求額合計 += dView見積明細(Me.row)("金額")

        Next



        If line_max > 26 Then
            xlsheet.Cells(64, 6) = Format(当月請求額合計 * Val(税率) * 0.01, "0,000")
        Else


            xlsheet.Cells(48, 6) = Format(当月請求額合計 * Val(税率) * 0.01, "0,000")

        End If






        On Error GoTo 0
        xlapp.Visible = True

    End Sub


    '===============================================================================
    '
    '   納品書印刷指示
    '
    '===============================================================================
    Private Sub 納品書印刷指示_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 納品書印刷.Click
        Dim 顧客名 As String = dView営業管理(row営業管理)("顧客名")
        Dim 見積書番号 As String = dView営業管理(row営業管理)("見積書番号")
        Dim プロジェクト番号 As String = dView営業管理(row営業管理)("プロジェクト番号")
        Dim プロジェクト名 As String = dView営業管理(row営業管理)("プロジェクト名")
        Dim 当月請求額 As Double
        Dim line_max As Integer


        Dim 税率 As String

        If IsDBNull(dView営業管理(row営業管理)("税率")) Then
            税率 = "5%"
        Else
            税率 = dView営業管理(row営業管理)("税率")
        End If

        dView見積明細 = New DataView(dTbl見積明細, "見積書番号='" + 見積書番号 + "'", "", DataViewRowState.CurrentRows)
        '===============================================================================
        '    納品書番号取得
        '===============================================================================
        Dim 納品書 As String

        sel_row = Val(row1.Text)
        納品書番号 = Mid(CBdate.Text, 1, 4) + Microsoft.VisualBasic.Right("0" & Mid(CBdate.Text, 6), 2) + Trim(Mid(Str(sel_row + 101), 3, 2))

        ''納品書番号 = Format(DTP1.Value, "yyyyMM") + Trim(Mid(Str(Me.row + 101), 3, 2))
        '===============================================================================
        '    納品書ファイルコピーして作成
        '===============================================================================
        ''    Dim TempFile As String = "Tmp納品書2.xls"





        For Me.row = 0 To dView見積明細.Count - 1
            If Not IsDBNull(dView見積明細(row)("金額")) Then
                line_max = row
            End If
        Next
        Dim TempFile As String = "Tmp納品書.xls"

        If line_max > 26 Then
            TempFile = "Tmp納品書_40行.xls"
        End If









        Dim WorkFile As String = ccS + "\" + TempFile
        Call ExcelDel()
        If System.IO.File.Exists(WorkFile) Then System.IO.File.Delete(WorkFile)
        System.IO.File.Copy(BaseDir + "Template\" + TempFile, WorkFile)
        xlapp = CreateObject("Excel.Application")
        xlapp.DisplayAlerts = False
        xlbook = xlapp.Workbooks.Open(WorkFile)
        xlsheet = xlbook.Sheets(1)

        '===============================================================================
        '    納品書作成
        '===============================================================================
        xlsheet.Cells(2, 6) = プロジェクト番号
        xlsheet.Cells(5, 6) = Format(Today, "yyyy年M月d日")
        xlsheet.Cells(6, 6) = "納品書No." + 納品書番号
        xlsheet.Cells(7, 2) = 顧客名 + "　殿"
        xlsheet.Cells(17, 3) = プロジェクト名
       

        On Error Resume Next
        当月請求額 = 0

        For Me.row = 0 To dView見積明細.Count - 1
            xlsheet.Cells(23 + Me.row, 2) = dView見積明細(Me.row)("見積明細")
            xlsheet.Cells(23 + Me.row, 5) = dView見積明細(Me.row)("明細金額")
            xlsheet.Cells(23 + Me.row, 6) = dView見積明細(Me.row)("金額")
            当月請求額 += dView見積明細(Me.row)("金額")

        Next
        On Error GoTo 0



        If line_max > 26 Then
            'xlsheet.Cells(63, 5) = 税率
            xlsheet.Cells(64, 6) = Format(当月請求額 * Val(税率) * 0.01, "0,000")
        Else
            'xlsheet.Cells(48, 5) = 税率
            xlsheet.Cells(48, 6) = Format(当月請求額 * Val(税率) * 0.01, "0,000")

        End If





        xlapp.Visible = True
    End Sub

    '===============================================================================
    '
    '   再表示
    '
    '===============================================================================
    Private Sub R当月_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles R請求書.CheckedChanged, R当月.CheckedChanged

        If skip = True Then Exit Sub
        If sender.CHECKED = False Then Exit Sub

        cn.Open()
        Try
            dAdp営業管理.Update(dTbl営業管理)
        Catch ex As Exception
            cn.Close()
            MsgBox(ErrorToString)
            Me.Close()
            Me.Hide()

        End Try
        cn.Close()

        Dim Path As String = BaseDir + "Work\総務請求書発行入金管理.txt"
        Dim TextFile As IO.StreamWriter
        Dim text As String = ""


        text = text + Str(Dgv営業管理.Columns("プロジェクト番号").Width) + ","
        text = text + Str(Dgv営業管理.Columns("受注状況").Width) + ","
        text = text + Str(Dgv営業管理.Columns("見積書番号").Width) + ","
        text = text + Str(Dgv営業管理.Columns("顧客名").Width) + ","
        text = text + Str(Dgv営業管理.Columns("見積発行日").Width) + ","
        text = text + Str(Dgv営業管理.Columns("見積金額").Width) + ","
        text = text + Str(Dgv営業管理.Columns("担当者").Width) + ","
        text = text + Str(Dgv営業管理.Columns("開始予定日").Width) + ","
        text = text + Str(Dgv営業管理.Columns("終了予定日").Width) + ","
        text = text + Str(Dgv営業管理.Columns("契約日").Width) + ","
        text = text + Str(Dgv営業管理.Columns("契約額").Width) + ","
        text = text + Str(Dgv営業管理.Columns("契約形態").Width) + ","
        text = text + Str(Dgv営業管理.Columns("請求予定日1").Width) + ","
        text = text + Str(Dgv営業管理.Columns("入金予定日1").Width) + ","
        text = text + Str(Dgv営業管理.Columns("入金予定額1").Width) + ","
        text = text + Str(Dgv営業管理.Columns("請求日1").Width) + ","
        text = text + Str(Dgv営業管理.Columns("入金日1").Width) + ","
        text = text + Str(Dgv営業管理.Columns("入金額1").Width) + ","
        text = text + Str(Dgv営業管理.Columns("請求予定日2").Width) + ","
        text = text + Str(Dgv営業管理.Columns("入金予定日2").Width) + ","
        text = text + Str(Dgv営業管理.Columns("入金予定額2").Width) + ","
        text = text + Str(Dgv営業管理.Columns("請求日2").Width) + ","
        text = text + Str(Dgv営業管理.Columns("入金日2").Width) + ","
        text = text + Str(Dgv営業管理.Columns("入金額2").Width) + ","
        text = text + Str(Dgv営業管理.Columns("請求予定日3").Width) + ","
        text = text + Str(Dgv営業管理.Columns("入金予定日3").Width) + ","
        text = text + Str(Dgv営業管理.Columns("入金予定額3").Width) + ","
        text = text + Str(Dgv営業管理.Columns("請求日3").Width) + ","
        text = text + Str(Dgv営業管理.Columns("入金日3").Width) + ","
        text = text + Str(Dgv営業管理.Columns("入金額3").Width) + ","
        text = text + Str(Dgv営業管理.Columns("プロジェクト名").Width) + ","

        TextFile = New IO.StreamWriter(New IO.FileStream(Path, IO.FileMode.Create))
        TextFile.Write(text)
        TextFile.Close()



        '========================================
        '   データベース見積詳細
        '========================================
        dAdp見積明細 = New SqlClient.SqlDataAdapter("SELECT * From 見積明細", cn)
        dTbl見積明細 = New DataTable
        cn.Open()
        dAdp見積明細.Fill(dTbl見積明細)
        cn.Close()
        '========================================
        '   データベース設定
        '========================================
        dAdp営業管理 = New SqlClient.SqlDataAdapter("SELECT * From 営業管理", cn)
        dTbl営業管理 = New DataTable
        cn.Open()
        dAdp営業管理.Fill(dTbl営業管理)
        cn.Close()
        cBuild営業管理 = New SqlClient.SqlCommandBuilder(dAdp営業管理)
        dTbl営業管理.Columns.Add("入金日")
        dTbl営業管理.Columns.Add("入金額")
        dTbl営業管理.Columns.Add("請求日")
        dTbl営業管理.Columns.Add("請求額")

        Call 表示()
    End Sub

    Private Sub Dgv営業管理_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv営業管理.CellEndEdit


    End Sub
    '===============================================================================
    '
    '   請求書印刷対象指定
    '
    '===============================================================================
    Private Sub Dgv営業管理_CellEnter(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv営業管理.CellEnter
        If e.RowIndex < 0 Then Exit Sub
        row営業管理 = e.RowIndex
        row1.Text = e.RowIndex

    End Sub
    '===============================================================================
    '
    '   対象月の移動
    '
    '===============================================================================
    Private Sub CBdate_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CBdate.SelectedIndexChanged
        If skip = True Then Exit Sub




        '========================================
        '   データベース見積詳細
        '========================================
        dAdp見積明細 = New SqlClient.SqlDataAdapter("SELECT * From 見積明細", cn)
        dTbl見積明細 = New DataTable
        cn.Open()
        dAdp見積明細.Fill(dTbl見積明細)
        cn.Close()
        '========================================
        '   データベース設定
        '========================================
        dAdp営業管理 = New SqlClient.SqlDataAdapter("SELECT * From 営業管理 where 受注状況='受注'", cn)
        ''dAdp営業管理 = New SqlClient.SqlDataAdapter("SELECT * From 営業管理", cn)
        dTbl営業管理 = New DataTable
        cn.Open()
        dAdp営業管理.Fill(dTbl営業管理)
        cn.Close()
        cBuild営業管理 = New SqlClient.SqlCommandBuilder(dAdp営業管理)
        dTbl営業管理.Columns.Add("入金日")
        dTbl営業管理.Columns.Add("入金額")
        dTbl営業管理.Columns.Add("請求日")
        dTbl営業管理.Columns.Add("請求額")

        Call 表示()


    End Sub
    '===============================================================================
    '
    '   消費税表示
    '
    '===============================================================================
    Private Sub Dgv営業管理_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv営業管理.CellMouseEnter

        Dim 税率 As String

        If e.RowIndex < 0 Then Exit Sub
        If e.ColumnIndex < 0 Then Exit Sub
        row = e.RowIndex
        Me.col = e.ColumnIndex
        If row < 0 Then Exit Sub
        If Me.col < 0 Then Exit Sub
        Dim colnm As String
        colnm = dTbl営業管理.Columns(Me.col).ColumnName

        消費税込金額.Text = ""
        If IsDBNull(dView営業管理(row)(Me.col)) Then Exit Sub



       
        If IsDBNull(dView営業管理(row)("税率")) Then
            税率 = "5%"
        Else
            税率 = dView営業管理(row)("税率")
        End If



        If colnm = "入金予定額1" Then 消費税込金額.Text = Format(Val(dView営業管理(row)(Me.col)) * (1 + Val(税率) * 0.01), "0,000")
        If colnm = "入金予定額2" Then 消費税込金額.Text = Format(Val(dView営業管理(row)(Me.col)) * (1 + Val(税率) * 0.01), "0,000")
        If colnm = "入金予定額3" Then 消費税込金額.Text = Format(Val(dView営業管理(row)(Me.col)) * (1 + Val(税率) * 0.01), "0,000")
    End Sub

    '===============================================================================
    '
    '   消費税表示
    '
    '===============================================================================
    Private Sub 消費税金額削除(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv営業管理.CellMouseLeave
        消費税込金額.Text = ""

        ''row1.Text = e.RowIndex + 1

    End Sub

    '===============================================================================
    '
    '   確認日入力
    '
    '===============================================================================
    Private Sub 確認日入力(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv営業管理.CellDoubleClick
        If e.RowIndex < 0 Then Exit Sub
        If e.ColumnIndex < 0 Then Exit Sub
        row = e.RowIndex
        Me.col = e.ColumnIndex
        Dim colnm As String = dTbl営業管理.Columns(Me.col).ColumnName
        If Me.col < 1 Then Exit Sub
        row1.Text = e.RowIndex
        If colnm <> "入金日1" And colnm <> "入金日2" And colnm <> "入金日3" Then Exit Sub
        ''      dView営業管理X(row)(Me.col) = Format(Today, "yyyy/M/d")
    End Sub



    Private Sub Dgv営業管理_CellContentClick_1(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Dgv営業管理.CellContentClick
        row1.Text = e.RowIndex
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

    Private Sub 消費税込金額_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 消費税込金額.Click

    End Sub
End Class