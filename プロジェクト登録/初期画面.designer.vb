<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class 初期画面
    Inherits System.Windows.Forms.Form

    'フォームがコンポーネントの一覧をクリーンアップするために dispose をオーバーライドします。
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Windows フォーム デザイナで必要です。
    Private components As System.ComponentModel.IContainer

    'メモ: 以下のプロシージャは Windows フォーム デザイナで必要です。
    'Windows フォーム デザイナを使用して変更できます。  
    'コード エディタを使って変更しないでください。
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(初期画面))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.データ区 = New System.Windows.Forms.RadioButton()
        Me.データ区分 = New System.Windows.Forms.RadioButton()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.C年度 = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.終了 = New System.Windows.Forms.Button()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.担当者マスター = New System.Windows.Forms.Button()
        Me.スタッフマスター = New System.Windows.Forms.Button()
        Me.原価一覧表 = New System.Windows.Forms.Button()
        Me.顧客マスター = New System.Windows.Forms.Button()
        Me.費用連絡一覧表 = New System.Windows.Forms.Button()
        Me.EXCELプロジェクト管理 = New System.Windows.Forms.Button()
        Me.支払印刷 = New System.Windows.Forms.Button()
        Me.費用支払管理 = New System.Windows.Forms.Button()
        Me.入金印刷 = New System.Windows.Forms.Button()
        Me.EXCEL年間業務 = New System.Windows.Forms.Button()
        Me.Gシステム管理 = New System.Windows.Forms.GroupBox()
        Me.Button6 = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.db業務明細 = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.db営業管理 = New System.Windows.Forms.Button()
        Me.db業務管理 = New System.Windows.Forms.Button()
        Me.EXCEL業務管理 = New System.Windows.Forms.Button()
        Me.受注登録 = New System.Windows.Forms.Button()
        Me.実績登録 = New System.Windows.Forms.Button()
        Me.見積書作成 = New System.Windows.Forms.Button()
        Me.業務発注 = New System.Windows.Forms.Button()
        Me.Bシステム管理 = New System.Windows.Forms.Button()
        Me.プロジェクト登録 = New System.Windows.Forms.Button()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.PrintDialog1 = New System.Windows.Forms.PrintDialog()
        Me.PageSetupDialog1 = New System.Windows.Forms.PageSetupDialog()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.Gシステム管理.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.White
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Controls.Add(Me.データ区)
        Me.Panel1.Controls.Add(Me.データ区分)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.C年度)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.PictureBox2)
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Font = New System.Drawing.Font("ＭＳ 明朝", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1024, 226)
        Me.Panel1.TabIndex = 0
        Me.Panel1.Visible = False
        '
        'データ区
        '
        Me.データ区.AutoSize = True
        Me.データ区.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.データ区.ForeColor = System.Drawing.Color.Maroon
        Me.データ区.Location = New System.Drawing.Point(287, 183)
        Me.データ区.Name = "データ区"
        Me.データ区.Size = New System.Drawing.Size(111, 20)
        Me.データ区.TabIndex = 58
        Me.データ区.Text = "過去データ"
        Me.データ区.UseVisualStyleBackColor = True
        '
        'データ区分
        '
        Me.データ区分.AutoSize = True
        Me.データ区分.Checked = True
        Me.データ区分.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.データ区分.ForeColor = System.Drawing.Color.DarkGreen
        Me.データ区分.Location = New System.Drawing.Point(287, 157)
        Me.データ区分.Name = "データ区分"
        Me.データ区分.Size = New System.Drawing.Size(105, 20)
        Me.データ区分.TabIndex = 57
        Me.データ区分.TabStop = True
        Me.データ区分.Text = "通常データ"
        Me.データ区分.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(871, 7)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(118, 21)
        Me.Label1.TabIndex = 56
        Me.Label1.Text = "2022.6.15"
        '
        'C年度
        '
        Me.C年度.AutoCompleteCustomSource.AddRange(New String() {"2022", "2021", "2020", "2019", "2018", "2017", "2016", "2015", "2014", "2013", "2012", "2011", "2010", "2009"})
        Me.C年度.Font = New System.Drawing.Font("MS UI Gothic", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.C年度.FormattingEnabled = True
        Me.C年度.Items.AddRange(New Object() {"22", "21", "20", "19", "18", "17", "16", "15", "14", "13", "12", "11", "10", "09"})
        Me.C年度.Location = New System.Drawing.Point(425, 167)
        Me.C年度.Name = "C年度"
        Me.C年度.Size = New System.Drawing.Size(67, 29)
        Me.C年度.TabIndex = 7
        Me.C年度.TabStop = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Times New Roman", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(504, 169)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(50, 24)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "年度"
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = Global.事務処理システム.My.Resources.Resources.RPM
        Me.PictureBox2.Location = New System.Drawing.Point(806, 143)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(154, 76)
        Me.PictureBox2.TabIndex = 4
        Me.PictureBox2.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.ErrorImage = Nothing
        Me.PictureBox1.Image = Global.事務処理システム.My.Resources.Resources.事務処理システム
        Me.PictureBox1.InitialImage = Nothing
        Me.PictureBox1.Location = New System.Drawing.Point(164, 47)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(701, 90)
        Me.PictureBox1.TabIndex = 3
        Me.PictureBox1.TabStop = False
        '
        '終了
        '
        Me.終了.Location = New System.Drawing.Point(89, 290)
        Me.終了.Name = "終了"
        Me.終了.Size = New System.Drawing.Size(95, 70)
        Me.終了.TabIndex = 2
        Me.終了.Text = "終了"
        Me.終了.UseVisualStyleBackColor = True
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.担当者マスター)
        Me.Panel2.Controls.Add(Me.スタッフマスター)
        Me.Panel2.Controls.Add(Me.原価一覧表)
        Me.Panel2.Controls.Add(Me.顧客マスター)
        Me.Panel2.Controls.Add(Me.費用連絡一覧表)
        Me.Panel2.Controls.Add(Me.EXCELプロジェクト管理)
        Me.Panel2.Controls.Add(Me.支払印刷)
        Me.Panel2.Controls.Add(Me.費用支払管理)
        Me.Panel2.Controls.Add(Me.入金印刷)
        Me.Panel2.Controls.Add(Me.EXCEL年間業務)
        Me.Panel2.Controls.Add(Me.Gシステム管理)
        Me.Panel2.Controls.Add(Me.EXCEL業務管理)
        Me.Panel2.Controls.Add(Me.受注登録)
        Me.Panel2.Controls.Add(Me.実績登録)
        Me.Panel2.Controls.Add(Me.見積書作成)
        Me.Panel2.Controls.Add(Me.業務発注)
        Me.Panel2.Controls.Add(Me.Bシステム管理)
        Me.Panel2.Controls.Add(Me.プロジェクト登録)
        Me.Panel2.Controls.Add(Me.終了)
        Me.Panel2.Location = New System.Drawing.Point(10, 225)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1012, 526)
        Me.Panel2.TabIndex = 1
        Me.Panel2.Visible = False
        '
        '担当者マスター
        '
        Me.担当者マスター.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.担当者マスター.ForeColor = System.Drawing.Color.Black
        Me.担当者マスター.Location = New System.Drawing.Point(773, 41)
        Me.担当者マスター.Name = "担当者マスター"
        Me.担当者マスター.Size = New System.Drawing.Size(160, 40)
        Me.担当者マスター.TabIndex = 32
        Me.担当者マスター.Text = "プロジェクト担当者登録"
        Me.担当者マスター.UseVisualStyleBackColor = True
        Me.担当者マスター.Visible = False
        '
        'スタッフマスター
        '
        Me.スタッフマスター.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.スタッフマスター.ForeColor = System.Drawing.Color.Black
        Me.スタッフマスター.Location = New System.Drawing.Point(773, 95)
        Me.スタッフマスター.Name = "スタッフマスター"
        Me.スタッフマスター.Size = New System.Drawing.Size(160, 40)
        Me.スタッフマスター.TabIndex = 31
        Me.スタッフマスター.Text = "スタッフ登録"
        Me.スタッフマスター.UseVisualStyleBackColor = True
        Me.スタッフマスター.Visible = False
        '
        '原価一覧表
        '
        Me.原価一覧表.BackColor = System.Drawing.Color.LightSteelBlue
        Me.原価一覧表.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.原価一覧表.ForeColor = System.Drawing.Color.Black
        Me.原価一覧表.Location = New System.Drawing.Point(545, 190)
        Me.原価一覧表.Name = "原価一覧表"
        Me.原価一覧表.Size = New System.Drawing.Size(160, 40)
        Me.原価一覧表.TabIndex = 57
        Me.原価一覧表.Text = "原価一覧表"
        Me.原価一覧表.UseVisualStyleBackColor = False
        Me.原価一覧表.Visible = False
        '
        '顧客マスター
        '
        Me.顧客マスター.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.顧客マスター.ForeColor = System.Drawing.Color.Black
        Me.顧客マスター.Location = New System.Drawing.Point(773, 144)
        Me.顧客マスター.Name = "顧客マスター"
        Me.顧客マスター.Size = New System.Drawing.Size(160, 40)
        Me.顧客マスター.TabIndex = 29
        Me.顧客マスター.Text = "顧客登録"
        Me.顧客マスター.UseVisualStyleBackColor = True
        Me.顧客マスター.Visible = False
        '
        '費用連絡一覧表
        '
        Me.費用連絡一覧表.BackColor = System.Drawing.Color.LightSteelBlue
        Me.費用連絡一覧表.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.費用連絡一覧表.ForeColor = System.Drawing.Color.Black
        Me.費用連絡一覧表.Location = New System.Drawing.Point(317, 190)
        Me.費用連絡一覧表.Name = "費用連絡一覧表"
        Me.費用連絡一覧表.Size = New System.Drawing.Size(160, 40)
        Me.費用連絡一覧表.TabIndex = 56
        Me.費用連絡一覧表.Text = "費用連絡一覧表"
        Me.費用連絡一覧表.UseVisualStyleBackColor = False
        Me.費用連絡一覧表.Visible = False
        '
        'EXCELプロジェクト管理
        '
        Me.EXCELプロジェクト管理.BackColor = System.Drawing.Color.LightSteelBlue
        Me.EXCELプロジェクト管理.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.EXCELプロジェクト管理.ForeColor = System.Drawing.Color.Black
        Me.EXCELプロジェクト管理.Location = New System.Drawing.Point(89, 190)
        Me.EXCELプロジェクト管理.Name = "EXCELプロジェクト管理"
        Me.EXCELプロジェクト管理.Size = New System.Drawing.Size(160, 40)
        Me.EXCELプロジェクト管理.TabIndex = 56
        Me.EXCELプロジェクト管理.Text = "プロジェクト管理表"
        Me.EXCELプロジェクト管理.UseVisualStyleBackColor = False
        Me.EXCELプロジェクト管理.Visible = False
        '
        '支払印刷
        '
        Me.支払印刷.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.支払印刷.Location = New System.Drawing.Point(545, 95)
        Me.支払印刷.Name = "支払印刷"
        Me.支払印刷.Size = New System.Drawing.Size(160, 40)
        Me.支払印刷.TabIndex = 29
        Me.支払印刷.Text = "スタッフ支払管理"
        Me.支払印刷.UseVisualStyleBackColor = True
        Me.支払印刷.Visible = False
        '
        '費用支払管理
        '
        Me.費用支払管理.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.費用支払管理.ForeColor = System.Drawing.Color.Black
        Me.費用支払管理.Location = New System.Drawing.Point(317, 144)
        Me.費用支払管理.Name = "費用支払管理"
        Me.費用支払管理.Size = New System.Drawing.Size(160, 40)
        Me.費用支払管理.TabIndex = 55
        Me.費用支払管理.Text = "費用支払管理"
        Me.費用支払管理.UseVisualStyleBackColor = True
        Me.費用支払管理.Visible = False
        '
        '入金印刷
        '
        Me.入金印刷.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.入金印刷.Location = New System.Drawing.Point(545, 41)
        Me.入金印刷.Name = "入金印刷"
        Me.入金印刷.Size = New System.Drawing.Size(160, 40)
        Me.入金印刷.TabIndex = 10
        Me.入金印刷.Text = "請求書発行・入金管理"
        Me.入金印刷.UseVisualStyleBackColor = True
        Me.入金印刷.Visible = False
        '
        'EXCEL年間業務
        '
        Me.EXCEL年間業務.BackColor = System.Drawing.Color.LightSteelBlue
        Me.EXCEL年間業務.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.EXCEL年間業務.ForeColor = System.Drawing.Color.Black
        Me.EXCEL年間業務.Location = New System.Drawing.Point(545, 144)
        Me.EXCEL年間業務.Name = "EXCEL年間業務"
        Me.EXCEL年間業務.Size = New System.Drawing.Size(160, 40)
        Me.EXCEL年間業務.TabIndex = 55
        Me.EXCEL年間業務.Text = "年間業務計画表"
        Me.EXCEL年間業務.UseVisualStyleBackColor = False
        Me.EXCEL年間業務.Visible = False
        '
        'Gシステム管理
        '
        Me.Gシステム管理.Controls.Add(Me.Label3)
        Me.Gシステム管理.Controls.Add(Me.Button4)
        Me.Gシステム管理.Controls.Add(Me.db業務明細)
        Me.Gシステム管理.Controls.Add(Me.Button5)
        Me.Gシステム管理.Controls.Add(Me.Button3)
        Me.Gシステム管理.Controls.Add(Me.Button2)
        Me.Gシステム管理.Controls.Add(Me.Button1)
        Me.Gシステム管理.Controls.Add(Me.db営業管理)
        Me.Gシステム管理.Controls.Add(Me.db業務管理)
        Me.Gシステム管理.Location = New System.Drawing.Point(190, 318)
        Me.Gシステム管理.Name = "Gシステム管理"
        Me.Gシステム管理.Size = New System.Drawing.Size(649, 96)
        Me.Gシステム管理.TabIndex = 55
        Me.Gシステム管理.TabStop = False
        Me.Gシステム管理.Text = "システム管理"
        Me.Gシステム管理.Visible = False
        '
        'Button6
        '
        Me.Button6.Location = New System.Drawing.Point(165, 232)
        Me.Button6.Name = "Button6"
        Me.Button6.Size = New System.Drawing.Size(158, 52)
        Me.Button6.TabIndex = 44
        Me.Button6.Text = "22-299追加"
        Me.Button6.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.Location = New System.Drawing.Point(17, 67)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(449, 26)
        Me.Label3.TabIndex = 43
        '
        'Button4
        '
        Me.Button4.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.Black
        Me.Button4.Location = New System.Drawing.Point(338, 24)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(99, 40)
        Me.Button4.TabIndex = 42
        Me.Button4.Text = "費用算出一覧"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'db業務明細
        '
        Me.db業務明細.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.db業務明細.ForeColor = System.Drawing.Color.Black
        Me.db業務明細.Location = New System.Drawing.Point(263, 24)
        Me.db業務明細.Name = "db業務明細"
        Me.db業務明細.Size = New System.Drawing.Size(69, 40)
        Me.db業務明細.TabIndex = 41
        Me.db業務明細.Text = "業務明細"
        Me.db業務明細.UseVisualStyleBackColor = True
        '
        'Button5
        '
        Me.Button5.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Button5.ForeColor = System.Drawing.Color.Black
        Me.Button5.Location = New System.Drawing.Point(98, 24)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(74, 40)
        Me.Button5.TabIndex = 40
        Me.Button5.Text = "見積明細"
        Me.Button5.UseVisualStyleBackColor = True
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(443, 24)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(67, 39)
        Me.Button3.TabIndex = 38
        Me.Button3.Text = "データ復旧"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(516, 24)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(39, 39)
        Me.Button2.TabIndex = 37
        Me.Button2.Text = "削除"
        Me.Button2.UseVisualStyleBackColor = True
        Me.Button2.Visible = False
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(561, 24)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(69, 39)
        Me.Button1.TabIndex = 36
        Me.Button1.Text = "バックアップ"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'db営業管理
        '
        Me.db営業管理.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.db営業管理.ForeColor = System.Drawing.Color.Black
        Me.db営業管理.Location = New System.Drawing.Point(15, 24)
        Me.db営業管理.Name = "db営業管理"
        Me.db営業管理.Size = New System.Drawing.Size(77, 40)
        Me.db営業管理.TabIndex = 34
        Me.db営業管理.Text = "営業管理"
        Me.db営業管理.UseVisualStyleBackColor = True
        '
        'db業務管理
        '
        Me.db業務管理.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.db業務管理.ForeColor = System.Drawing.Color.Black
        Me.db業務管理.Location = New System.Drawing.Point(178, 24)
        Me.db業務管理.Name = "db業務管理"
        Me.db業務管理.Size = New System.Drawing.Size(79, 40)
        Me.db業務管理.TabIndex = 35
        Me.db業務管理.Text = "業務管理"
        Me.db業務管理.UseVisualStyleBackColor = True
        '
        'EXCEL業務管理
        '
        Me.EXCEL業務管理.BackColor = System.Drawing.Color.LightSteelBlue
        Me.EXCEL業務管理.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.EXCEL業務管理.ForeColor = System.Drawing.Color.Black
        Me.EXCEL業務管理.Location = New System.Drawing.Point(317, 236)
        Me.EXCEL業務管理.Name = "EXCEL業務管理"
        Me.EXCEL業務管理.Size = New System.Drawing.Size(160, 40)
        Me.EXCEL業務管理.TabIndex = 54
        Me.EXCEL業務管理.Text = "業務日程表"
        Me.EXCEL業務管理.UseVisualStyleBackColor = False
        Me.EXCEL業務管理.Visible = False
        '
        '受注登録
        '
        Me.受注登録.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.受注登録.ForeColor = System.Drawing.Color.Black
        Me.受注登録.Location = New System.Drawing.Point(89, 144)
        Me.受注登録.Name = "受注登録"
        Me.受注登録.Size = New System.Drawing.Size(160, 40)
        Me.受注登録.TabIndex = 25
        Me.受注登録.Text = "受注登録"
        Me.受注登録.UseVisualStyleBackColor = True
        Me.受注登録.Visible = False
        '
        '実績登録
        '
        Me.実績登録.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.実績登録.ForeColor = System.Drawing.Color.Black
        Me.実績登録.Location = New System.Drawing.Point(317, 95)
        Me.実績登録.Name = "実績登録"
        Me.実績登録.Size = New System.Drawing.Size(160, 40)
        Me.実績登録.TabIndex = 27
        Me.実績登録.Text = "プロジェクト実績登録"
        Me.実績登録.UseVisualStyleBackColor = True
        Me.実績登録.Visible = False
        '
        '見積書作成
        '
        Me.見積書作成.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.見積書作成.ForeColor = System.Drawing.Color.Black
        Me.見積書作成.Location = New System.Drawing.Point(89, 95)
        Me.見積書作成.Name = "見積書作成"
        Me.見積書作成.Size = New System.Drawing.Size(160, 40)
        Me.見積書作成.TabIndex = 26
        Me.見積書作成.Text = "見積書作成"
        Me.見積書作成.UseVisualStyleBackColor = True
        Me.見積書作成.Visible = False
        '
        '業務発注
        '
        Me.業務発注.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.業務発注.ForeColor = System.Drawing.Color.Black
        Me.業務発注.Location = New System.Drawing.Point(317, 41)
        Me.業務発注.Name = "業務発注"
        Me.業務発注.Size = New System.Drawing.Size(160, 40)
        Me.業務発注.TabIndex = 26
        Me.業務発注.Text = "業務発注"
        Me.業務発注.UseVisualStyleBackColor = True
        Me.業務発注.Visible = False
        '
        'Bシステム管理
        '
        Me.Bシステム管理.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Bシステム管理.ForeColor = System.Drawing.Color.Black
        Me.Bシステム管理.Location = New System.Drawing.Point(843, 290)
        Me.Bシステム管理.Name = "Bシステム管理"
        Me.Bシステム管理.Size = New System.Drawing.Size(92, 56)
        Me.Bシステム管理.TabIndex = 54
        Me.Bシステム管理.Text = "システム管理"
        Me.Bシステム管理.UseVisualStyleBackColor = True
        Me.Bシステム管理.Visible = False
        '
        'プロジェクト登録
        '
        Me.プロジェクト登録.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.プロジェクト登録.ForeColor = System.Drawing.Color.Black
        Me.プロジェクト登録.Location = New System.Drawing.Point(89, 41)
        Me.プロジェクト登録.Name = "プロジェクト登録"
        Me.プロジェクト登録.Size = New System.Drawing.Size(160, 40)
        Me.プロジェクト登録.TabIndex = 22
        Me.プロジェクト登録.Text = "プロジェクト登録"
        Me.プロジェクト登録.UseVisualStyleBackColor = True
        Me.プロジェクト登録.Visible = False
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'PrintDialog1
        '
        Me.PrintDialog1.UseEXDialog = True
        '
        'PageSetupDialog1
        '
        Me.PageSetupDialog1.AllowMargins = False
        '
        '初期画面
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(512, 409)
        Me.ControlBox = False
        Me.Controls.Add(Me.Button6)
        Me.Controls.Add(Me.Panel1)
        Me.HelpButton = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "初期画面"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = " "
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Gシステム管理.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents 終了 As System.Windows.Forms.Button
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents プロジェクト登録 As System.Windows.Forms.Button
    Friend WithEvents 入金印刷 As System.Windows.Forms.Button
    Friend WithEvents OpenFileDialog1 As System.Windows.Forms.OpenFileDialog
    Friend WithEvents 受注登録 As System.Windows.Forms.Button
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents 見積書作成 As System.Windows.Forms.Button
    Friend WithEvents 顧客マスター As System.Windows.Forms.Button
    Friend WithEvents スタッフマスター As System.Windows.Forms.Button
    Friend WithEvents PrintDialog1 As System.Windows.Forms.PrintDialog
    Friend WithEvents PageSetupDialog1 As System.Windows.Forms.PageSetupDialog
    Friend WithEvents 業務発注 As System.Windows.Forms.Button
    Friend WithEvents EXCEL業務管理 As System.Windows.Forms.Button
    Friend WithEvents PictureBox2 As System.Windows.Forms.PictureBox
    Friend WithEvents 支払印刷 As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents 担当者マスター As System.Windows.Forms.Button
    Friend WithEvents C年度 As System.Windows.Forms.ComboBox
    Friend WithEvents db営業管理 As System.Windows.Forms.Button
    Friend WithEvents db業務管理 As System.Windows.Forms.Button
    Friend WithEvents EXCEL年間業務 As System.Windows.Forms.Button
    Friend WithEvents EXCELプロジェクト管理 As System.Windows.Forms.Button
    Friend WithEvents 実績登録 As System.Windows.Forms.Button
    Friend WithEvents Bシステム管理 As System.Windows.Forms.Button
    Friend WithEvents Gシステム管理 As System.Windows.Forms.GroupBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents Button5 As System.Windows.Forms.Button
    Friend WithEvents 費用支払管理 As System.Windows.Forms.Button
    Friend WithEvents 費用連絡一覧表 As System.Windows.Forms.Button
    Friend WithEvents db業務明細 As System.Windows.Forms.Button
    Friend WithEvents Button4 As System.Windows.Forms.Button
    Friend WithEvents 原価一覧表 As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents データ区 As RadioButton
    Friend WithEvents データ区分 As RadioButton
    Friend WithEvents Button6 As Button
End Class
