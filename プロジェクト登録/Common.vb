Module Common

    '=================================
    '   汎用
    '=================================
    Public dTbl見積項目, dTbl営業管理, dTbl業務管理, dTbl業務管理2, dTbl見積明細, dTblMST, dTbl番号管理 As DataTable
    Public dTbl発注表, dTbl空情報, dTbl修正, dTbl費用算出 As DataTable

    Public dAdp見積項目, dAdp営業管理, dAdp業務管理, dAdp業務管理2, dAdp見積明細, dAdpMST, dAdp番号管理 As SqlClient.SqlDataAdapter
    Public dAdp発注表, dAdp空情報, dAdp修正, dAdp費用算出 As SqlClient.SqlDataAdapter





    Public dView営業管理, dView業務管理, dView見積明細, dViewMST, dView番号管理 As DataView
    Public dView営業管理X, dView業務管理X, dView見積明細X, dViewMSTX, dView費用算出 As DataView
    Public dView営業管理2, dView業務管理2, dView見積明細2, dViewMST2, dView番号管理2 As DataView

    Public cBuild営業管理, cBuild業務管理, cBuild見積明細, cBuildMST, cBuild番号管理 As SqlClient.SqlCommandBuilder  '自動的に作られるＳＱＬ文
    Public dView発注表, dView空情報 As DataView

    Public ccS As String

    Public スタッフ名 As String
    Public ログインF As Boolean = False
    Public 年度, 条件, 条件2 As String
    Public 担当者, 権限 As String
    Public BaseDir As String
    Public 新規 As Boolean = False
    Public logon As Boolean = False
    Public ans As Integer
    Public 承認番号 As String
    Public 申請番号, 計画書番号 As String
    Public 申請書枝番号, 計画書枝番号 As Integer
    Public PageSetupDialogP As Object
    Public PrintPreviewDialogP As Object
    Public PrinterSet As Boolean = False
    Public id As String

    Public 保存 As Boolean = True
    Public 仮登録フラグ As Boolean = True
    Public 仮登録選択 As String
    Public 初期化中 As Boolean = False

    Public cn As SqlClient.SqlConnection = New SqlClient.SqlConnection
    Public SQL_cmd As New SqlClient.SqlCommand


    Public xlapp As Object
    Public xlbook As Object         '読み込み用
    Public xlsheet As Object
    Public sel_row As Integer
    Public sql_server_nm As String
    ''Public Const sql_property As String = "Initial Catalog=ThreeSJapan;Persist Security Info=True;User ID=sa;Password=manager; persist security info=True;"
    ''Public Const sql_property As String = "Initial Catalog=ThreeSJapan;Persist Security Info=True;User ID=sa;Password=kVmFACkF#Y6T8E; persist security info=True;"


    Public Const sql_property As String = "Initial Catalog=ThreeSJapan;Persist Security Info=True;User ID=sa;Password=hakuhoushait; persist security info=True;"
    '===================================================================
    '
    '   Ｅｘｃｅｌファイルを開く
    '
    '===================================================================
    Sub ExcelOpenVisible(ByVal filenm)
        Dim p As System.Diagnostics.Process = System.Diagnostics.Process.Start(filenm)
    End Sub
    '===================================================================
    'http://192.168.1.6/haku_tani/choose_user.php
    '   Ｅｘｃｅｌを削除
    '
    '===================================================================
    Sub ExcelDel()
        Exit Sub
        Dim ps As System.Diagnostics.Process()
        ps = System.Diagnostics.Process.GetProcessesByName("EXCEL")
        Dim p As System.Diagnostics.Process
        ''On Error Resume Next
        For Each p In ps
            p = System.Diagnostics.Process.GetProcessById(p.Id)
            p.Kill()
        Next p
        ''On Error GoTo 0
    End Sub
    Public Function GetAppPath() As String
        Return System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location)
    End Function


End Module
