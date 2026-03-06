Public Class ログイン
    Private dAdp As SqlClient.SqlDataAdapter
    Private dTbl As DataTable
    Private dView As DataView
    Private dRow As DataRow
    Private dColumn As DataColumn
    Private row, col As Integer

    Private 担当者ID(1000), 担当者リスト(1000), パスワード(1000), 権限D(1000) As String
    '===================================================================
    '
    '   初期化 
    '
    '===================================================================
    Private Sub ログイン_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Call DB_OPEN()
        dAdp = New SqlClient.SqlDataAdapter("SELECT * From MST社員", cn)
        dTbl = New DataTable
        dAdp.Fill(dTbl)

        dView = New DataView(dTbl, "", "", DataViewRowState.CurrentRows)
        '================================
        '   データベース読み込み
        '================================
        cn.Close()


        For i = 0 To dView.Count - 1
            If Not IsDBNull(dView(i)("担当者ID")) Then 担当者ID(i) = dView(i)("担当者ID")
            If Not IsDBNull(dView(i)("担当者氏名")) Then 担当者リスト(i) = dView(i)("担当者氏名")
            If Not IsDBNull(dView(i)("パスワード")) Then パスワード(i) = dView(i)("パスワード")
            If Not IsDBNull(dView(i)("権限")) Then 権限D(i) = dView(i)("権限")
        Next
    End Sub
    '===================================================================
    '
    '   ＯＫクリック
    '
    '===================================================================
    Private Sub OK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK.Click
        Dim 権限 As String = ""
        For i = 0 To dView.Count - 1
            If TB_Username.Text = 担当者ID(i) And TB_Password.Text = パスワード(i) Then
                担当者氏名 = 担当者リスト(i)
                権限 = 権限D(i)
                Exit For
            End If
        Next
        If 権限 <> "" Then
            Dim frm As New 初期画面
            frm.Show()
            Me.Hide()
        Else
            ans = MsgBox("ユーザー名かパスワードが間違っております", MsgBoxStyle.OkOnly, "ユーザー管理")
            TB_Username.Text = ""
            TB_Password.Text = ""
            TB_Username.Select()
        End If
    End Sub
    '===================================================================
    '
    '   キャンセル・クリック
    '
    '===================================================================
    Private Sub Cancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel.Click
        End
    End Sub

    '===================================================================
    '
    '   開発中事務処理仮ＯＫ
    '
    '===================================================================
    Private Sub 事務処理_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 事務処理.Click
        担当者氏名 = "谷　尚人"
        cn.Close()
        Dim frm As New 初期画面
        frm.Show()
        Me.Hide()
    End Sub


End Class
