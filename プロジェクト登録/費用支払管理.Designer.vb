<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class 費用支払管理
    Inherits System.Windows.Forms.Form

    'フォームがコンポーネントの一覧をクリーンアップするために dispose をオーバーライドします。
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Windows フォーム デザイナで必要です。
    Private components As System.ComponentModel.IContainer

    'メモ: 以下のプロシージャは Windows フォーム デザイナで必要です。
    'Windows フォーム デザイナを使用して変更できます。  
    'コード エディタを使って変更しないでください。
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.終了 = New System.Windows.Forms.Button
        Me.Dgv業務管理 = New System.Windows.Forms.DataGridView
        Me.L顧客名 = New System.Windows.Forms.Label
        Me.CBプロジェクト番号 = New System.Windows.Forms.ComboBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.ProgressBar1 = New System.Windows.Forms.ProgressBar
        Me.CBプロジェクト名 = New System.Windows.Forms.ComboBox
        Me.Lプロジェクト = New System.Windows.Forms.Label
        Me.L契約額 = New System.Windows.Forms.Label
        Me.Label27 = New System.Windows.Forms.Label
        Me.L納期 = New System.Windows.Forms.Label
        Me.Label31 = New System.Windows.Forms.Label
        Me.Panel3 = New System.Windows.Forms.Panel
        Me.担当者お支払費用一覧 = New System.Windows.Forms.Button
        Me.プロジェクト名表示 = New System.Windows.Forms.Label
        Me.L_削除 = New System.Windows.Forms.Label
        Me.CB業務内容 = New System.Windows.Forms.ComboBox
        Me.Lスタッフ名 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label8 = New System.Windows.Forms.Label
        Me.Label10 = New System.Windows.Forms.Label
        Me.B登録 = New System.Windows.Forms.Button
        Me.作業範囲1 = New System.Windows.Forms.TextBox
        Me.作業範囲2 = New System.Windows.Forms.TextBox
        Me.作業範囲3 = New System.Windows.Forms.TextBox
        Me.作業範囲4 = New System.Windows.Forms.TextBox
        Me.作業範囲5 = New System.Windows.Forms.TextBox
        Me.作業範囲6 = New System.Windows.Forms.TextBox
        Me.Label25 = New System.Windows.Forms.Label
        Me.Label26 = New System.Windows.Forms.Label
        Me.Label28 = New System.Windows.Forms.Label
        Me.Label29 = New System.Windows.Forms.Label
        Me.Label30 = New System.Windows.Forms.Label
        Me.単価1 = New System.Windows.Forms.TextBox
        Me.単価2 = New System.Windows.Forms.TextBox
        Me.Label22 = New System.Windows.Forms.Label
        Me.単価3 = New System.Windows.Forms.TextBox
        Me.単価4 = New System.Windows.Forms.TextBox
        Me.単価5 = New System.Windows.Forms.TextBox
        Me.単価6 = New System.Windows.Forms.TextBox
        Me.種別1 = New System.Windows.Forms.TextBox
        Me.種別2 = New System.Windows.Forms.TextBox
        Me.種別3 = New System.Windows.Forms.TextBox
        Me.種別4 = New System.Windows.Forms.TextBox
        Me.種別5 = New System.Windows.Forms.TextBox
        Me.種別6 = New System.Windows.Forms.TextBox
        Me.Label24 = New System.Windows.Forms.Label
        Me.数量1 = New System.Windows.Forms.TextBox
        Me.数量2 = New System.Windows.Forms.TextBox
        Me.数量3 = New System.Windows.Forms.TextBox
        Me.数量4 = New System.Windows.Forms.TextBox
        Me.数量5 = New System.Windows.Forms.TextBox
        Me.数量6 = New System.Windows.Forms.TextBox
        Me.Label32 = New System.Windows.Forms.Label
        Me.費用1 = New System.Windows.Forms.TextBox
        Me.費用2 = New System.Windows.Forms.TextBox
        Me.費用3 = New System.Windows.Forms.TextBox
        Me.費用4 = New System.Windows.Forms.TextBox
        Me.費用5 = New System.Windows.Forms.TextBox
        Me.費用6 = New System.Windows.Forms.TextBox
        Me.Label33 = New System.Windows.Forms.Label
        Me.Label34 = New System.Windows.Forms.Label
        Me.Label35 = New System.Windows.Forms.Label
        Me.selectdat = New System.Windows.Forms.ComboBox
        Me.Button1 = New System.Windows.Forms.Button
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label13 = New System.Windows.Forms.Label
        Me.T支払金額 = New System.Windows.Forms.TextBox
        Me.費用産出一覧表印刷 = New System.Windows.Forms.Button
        Me.算出中 = New System.Windows.Forms.CheckBox
        Me.算出終了 = New System.Windows.Forms.CheckBox
        Me.プロジェクト責任者確認 = New System.Windows.Forms.CheckBox
        Me.社長確認 = New System.Windows.Forms.CheckBox
        Me.支払予定月 = New System.Windows.Forms.Label
        Me.業務IDD = New System.Windows.Forms.Label
        CType(Me.Dgv業務管理, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        '終了
        '
        Me.終了.Location = New System.Drawing.Point(922, 5)
        Me.終了.Name = "終了"
        Me.終了.Size = New System.Drawing.Size(74, 28)
        Me.終了.TabIndex = 142
        Me.終了.Text = "終了"
        Me.終了.UseVisualStyleBackColor = True
        '
        'Dgv業務管理
        '
        Me.Dgv業務管理.AllowUserToAddRows = False
        Me.Dgv業務管理.AllowUserToDeleteRows = False
        Me.Dgv業務管理.AllowUserToResizeRows = False
        Me.Dgv業務管理.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.Dgv業務管理.Location = New System.Drawing.Point(11, 70)
        Me.Dgv業務管理.Name = "Dgv業務管理"
        Me.Dgv業務管理.RowTemplate.Height = 21
        Me.Dgv業務管理.Size = New System.Drawing.Size(982, 214)
        Me.Dgv業務管理.TabIndex = 197
        '
        'L顧客名
        '
        Me.L顧客名.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.L顧客名.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.L顧客名.Location = New System.Drawing.Point(545, 9)
        Me.L顧客名.Name = "L顧客名"
        Me.L顧客名.Size = New System.Drawing.Size(268, 18)
        Me.L顧客名.TabIndex = 247
        Me.L顧客名.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'CBプロジェクト番号
        '
        Me.CBプロジェクト番号.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.CBプロジェクト番号.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.CBプロジェクト番号.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.CBプロジェクト番号.FormattingEnabled = True
        Me.CBプロジェクト番号.Location = New System.Drawing.Point(111, 8)
        Me.CBプロジェクト番号.Name = "CBプロジェクト番号"
        Me.CBプロジェクト番号.Size = New System.Drawing.Size(92, 21)
        Me.CBプロジェクト番号.TabIndex = 245
        Me.CBプロジェクト番号.TabStop = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(498, 12)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(41, 12)
        Me.Label6.TabIndex = 244
        Me.Label6.Text = "顧客名"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(3, 11)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(53, 12)
        Me.Label1.TabIndex = 243
        Me.Label1.Text = "見積題目"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(23, 12)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(80, 12)
        Me.Label2.TabIndex = 242
        Me.Label2.Text = "プロジェクト番号"
        '
        'ProgressBar1
        '
        Me.ProgressBar1.Location = New System.Drawing.Point(864, 5)
        Me.ProgressBar1.Name = "ProgressBar1"
        Me.ProgressBar1.Size = New System.Drawing.Size(52, 23)
        Me.ProgressBar1.TabIndex = 256
        Me.ProgressBar1.Visible = False
        '
        'CBプロジェクト名
        '
        Me.CBプロジェクト名.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.CBプロジェクト名.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.CBプロジェクト名.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.CBプロジェクト名.FormattingEnabled = True
        Me.CBプロジェクト名.Location = New System.Drawing.Point(57, 7)
        Me.CBプロジェクト名.Name = "CBプロジェクト名"
        Me.CBプロジェクト名.Size = New System.Drawing.Size(464, 21)
        Me.CBプロジェクト名.TabIndex = 259
        Me.CBプロジェクト名.TabStop = False
        '
        'Lプロジェクト
        '
        Me.Lプロジェクト.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Lプロジェクト.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Lプロジェクト.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Lプロジェクト.Location = New System.Drawing.Point(819, 5)
        Me.Lプロジェクト.Name = "Lプロジェクト"
        Me.Lプロジェクト.Size = New System.Drawing.Size(54, 18)
        Me.Lプロジェクト.TabIndex = 261
        Me.Lプロジェクト.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Lプロジェクト.Visible = False
        '
        'L契約額
        '
        Me.L契約額.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.L契約額.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.L契約額.Location = New System.Drawing.Point(593, 6)
        Me.L契約額.Name = "L契約額"
        Me.L契約額.Size = New System.Drawing.Size(72, 18)
        Me.L契約額.TabIndex = 263
        Me.L契約額.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label27
        '
        Me.Label27.AutoSize = True
        Me.Label27.Location = New System.Drawing.Point(536, 11)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(41, 12)
        Me.Label27.TabIndex = 262
        Me.Label27.Text = "見積額"
        '
        'L納期
        '
        Me.L納期.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.L納期.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.L納期.Location = New System.Drawing.Point(727, 7)
        Me.L納期.Name = "L納期"
        Me.L納期.Size = New System.Drawing.Size(72, 18)
        Me.L納期.TabIndex = 265
        Me.L納期.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label31
        '
        Me.Label31.AutoSize = True
        Me.Label31.Location = New System.Drawing.Point(672, 9)
        Me.Label31.Name = "Label31"
        Me.Label31.Size = New System.Drawing.Size(41, 12)
        Me.Label31.TabIndex = 264
        Me.Label31.Text = "納品日"
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.White
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel3.Controls.Add(Me.Label31)
        Me.Panel3.Controls.Add(Me.L納期)
        Me.Panel3.Controls.Add(Me.Label27)
        Me.Panel3.Controls.Add(Me.L契約額)
        Me.Panel3.Controls.Add(Me.Label1)
        Me.Panel3.Controls.Add(Me.CBプロジェクト名)
        Me.Panel3.Location = New System.Drawing.Point(16, 34)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(826, 32)
        Me.Panel3.TabIndex = 269
        '
        '担当者お支払費用一覧
        '
        Me.担当者お支払費用一覧.Location = New System.Drawing.Point(848, 37)
        Me.担当者お支払費用一覧.Name = "担当者お支払費用一覧"
        Me.担当者お支払費用一覧.Size = New System.Drawing.Size(148, 28)
        Me.担当者お支払費用一覧.TabIndex = 271
        Me.担当者お支払費用一覧.Text = "担当者お支払費用一覧"
        Me.担当者お支払費用一覧.UseVisualStyleBackColor = True
        '
        'プロジェクト名表示
        '
        Me.プロジェクト名表示.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.プロジェクト名表示.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.プロジェクト名表示.Location = New System.Drawing.Point(209, 10)
        Me.プロジェクト名表示.Name = "プロジェクト名表示"
        Me.プロジェクト名表示.Size = New System.Drawing.Size(285, 18)
        Me.プロジェクト名表示.TabIndex = 274
        Me.プロジェクト名表示.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'L_削除
        '
        Me.L_削除.AutoSize = True
        Me.L_削除.Location = New System.Drawing.Point(825, 13)
        Me.L_削除.Name = "L_削除"
        Me.L_削除.Size = New System.Drawing.Size(17, 12)
        Me.L_削除.TabIndex = 275
        Me.L_削除.Text = "   "
        '
        'CB業務内容
        '
        Me.CB業務内容.FormattingEnabled = True
        Me.CB業務内容.Items.AddRange(New Object() {"和訳", "英訳", "和訳ＱＣ", "英訳ＱＣ", "ＱＣ", "訪問ＱＣ", "レビュー", "コンサルティング", "作成", "その他"})
        Me.CB業務内容.Location = New System.Drawing.Point(154, 37)
        Me.CB業務内容.Name = "CB業務内容"
        Me.CB業務内容.Size = New System.Drawing.Size(265, 20)
        Me.CB業務内容.TabIndex = 228
        '
        'Lスタッフ名
        '
        Me.Lスタッフ名.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Lスタッフ名.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Lスタッフ名.Location = New System.Drawing.Point(154, 9)
        Me.Lスタッフ名.Name = "Lスタッフ名"
        Me.Lスタッフ名.Size = New System.Drawing.Size(217, 20)
        Me.Lスタッフ名.TabIndex = 248
        Me.Lスタッフ名.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(92, 40)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(53, 12)
        Me.Label5.TabIndex = 205
        Me.Label5.Text = "業務内容"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(10, 64)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(135, 12)
        Me.Label8.TabIndex = 204
        Me.Label8.Text = "作業対象資料 作業範囲1"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(96, 13)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(49, 12)
        Me.Label10.TabIndex = 202
        Me.Label10.Text = "スタッフ名"
        '
        'B登録
        '
        Me.B登録.Location = New System.Drawing.Point(886, 34)
        Me.B登録.Name = "B登録"
        Me.B登録.Size = New System.Drawing.Size(74, 60)
        Me.B登録.TabIndex = 259
        Me.B登録.Text = "登録"
        Me.B登録.UseVisualStyleBackColor = True
        '
        '作業範囲1
        '
        Me.作業範囲1.BackColor = System.Drawing.Color.LightCyan
        Me.作業範囲1.Location = New System.Drawing.Point(154, 61)
        Me.作業範囲1.Name = "作業範囲1"
        Me.作業範囲1.Size = New System.Drawing.Size(265, 19)
        Me.作業範囲1.TabIndex = 281
        '
        '作業範囲2
        '
        Me.作業範囲2.BackColor = System.Drawing.Color.LightCyan
        Me.作業範囲2.Location = New System.Drawing.Point(154, 81)
        Me.作業範囲2.Name = "作業範囲2"
        Me.作業範囲2.Size = New System.Drawing.Size(265, 19)
        Me.作業範囲2.TabIndex = 282
        '
        '作業範囲3
        '
        Me.作業範囲3.BackColor = System.Drawing.Color.LightCyan
        Me.作業範囲3.Location = New System.Drawing.Point(154, 101)
        Me.作業範囲3.Name = "作業範囲3"
        Me.作業範囲3.Size = New System.Drawing.Size(265, 19)
        Me.作業範囲3.TabIndex = 283
        '
        '作業範囲4
        '
        Me.作業範囲4.BackColor = System.Drawing.Color.LightCyan
        Me.作業範囲4.Location = New System.Drawing.Point(154, 121)
        Me.作業範囲4.Name = "作業範囲4"
        Me.作業範囲4.Size = New System.Drawing.Size(265, 19)
        Me.作業範囲4.TabIndex = 284
        '
        '作業範囲5
        '
        Me.作業範囲5.BackColor = System.Drawing.Color.LightCyan
        Me.作業範囲5.Location = New System.Drawing.Point(154, 141)
        Me.作業範囲5.Name = "作業範囲5"
        Me.作業範囲5.Size = New System.Drawing.Size(265, 19)
        Me.作業範囲5.TabIndex = 285
        '
        '作業範囲6
        '
        Me.作業範囲6.BackColor = System.Drawing.Color.LightCyan
        Me.作業範囲6.Location = New System.Drawing.Point(154, 161)
        Me.作業範囲6.Name = "作業範囲6"
        Me.作業範囲6.Size = New System.Drawing.Size(265, 19)
        Me.作業範囲6.TabIndex = 286
        Me.作業範囲6.Visible = False
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Location = New System.Drawing.Point(86, 84)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(59, 12)
        Me.Label25.TabIndex = 289
        Me.Label25.Text = "作業範囲2"
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.Location = New System.Drawing.Point(86, 104)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(59, 12)
        Me.Label26.TabIndex = 290
        Me.Label26.Text = "作業範囲3"
        '
        'Label28
        '
        Me.Label28.AutoSize = True
        Me.Label28.Location = New System.Drawing.Point(86, 124)
        Me.Label28.Name = "Label28"
        Me.Label28.Size = New System.Drawing.Size(59, 12)
        Me.Label28.TabIndex = 291
        Me.Label28.Text = "作業範囲4"
        '
        'Label29
        '
        Me.Label29.AutoSize = True
        Me.Label29.Location = New System.Drawing.Point(86, 144)
        Me.Label29.Name = "Label29"
        Me.Label29.Size = New System.Drawing.Size(59, 12)
        Me.Label29.TabIndex = 292
        Me.Label29.Text = "作業範囲5"
        '
        'Label30
        '
        Me.Label30.AutoSize = True
        Me.Label30.Location = New System.Drawing.Point(86, 164)
        Me.Label30.Name = "Label30"
        Me.Label30.Size = New System.Drawing.Size(59, 12)
        Me.Label30.TabIndex = 293
        Me.Label30.Text = "作業範囲6"
        Me.Label30.Visible = False
        '
        '単価1
        '
        Me.単価1.BackColor = System.Drawing.Color.LightCyan
        Me.単価1.Location = New System.Drawing.Point(423, 61)
        Me.単価1.Name = "単価1"
        Me.単価1.Size = New System.Drawing.Size(77, 19)
        Me.単価1.TabIndex = 294
        Me.単価1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        '単価2
        '
        Me.単価2.BackColor = System.Drawing.Color.LightCyan
        Me.単価2.Location = New System.Drawing.Point(423, 81)
        Me.単価2.Name = "単価2"
        Me.単価2.Size = New System.Drawing.Size(77, 19)
        Me.単価2.TabIndex = 295
        Me.単価2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Location = New System.Drawing.Point(433, 44)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(53, 12)
        Me.Label22.TabIndex = 296
        Me.Label22.Text = "作業単価"
        '
        '単価3
        '
        Me.単価3.BackColor = System.Drawing.Color.LightCyan
        Me.単価3.Location = New System.Drawing.Point(423, 101)
        Me.単価3.Name = "単価3"
        Me.単価3.Size = New System.Drawing.Size(77, 19)
        Me.単価3.TabIndex = 297
        Me.単価3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        '単価4
        '
        Me.単価4.BackColor = System.Drawing.Color.LightCyan
        Me.単価4.Location = New System.Drawing.Point(423, 121)
        Me.単価4.Name = "単価4"
        Me.単価4.Size = New System.Drawing.Size(77, 19)
        Me.単価4.TabIndex = 298
        Me.単価4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        '単価5
        '
        Me.単価5.BackColor = System.Drawing.Color.LightCyan
        Me.単価5.Location = New System.Drawing.Point(423, 141)
        Me.単価5.Name = "単価5"
        Me.単価5.Size = New System.Drawing.Size(77, 19)
        Me.単価5.TabIndex = 299
        Me.単価5.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        '単価6
        '
        Me.単価6.BackColor = System.Drawing.Color.LightCyan
        Me.単価6.Location = New System.Drawing.Point(423, 161)
        Me.単価6.Name = "単価6"
        Me.単価6.Size = New System.Drawing.Size(77, 19)
        Me.単価6.TabIndex = 300
        Me.単価6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.単価6.Visible = False
        '
        '種別1
        '
        Me.種別1.BackColor = System.Drawing.Color.LightCyan
        Me.種別1.Location = New System.Drawing.Point(506, 61)
        Me.種別1.Name = "種別1"
        Me.種別1.Size = New System.Drawing.Size(99, 19)
        Me.種別1.TabIndex = 301
        '
        '種別2
        '
        Me.種別2.BackColor = System.Drawing.Color.LightCyan
        Me.種別2.Location = New System.Drawing.Point(506, 81)
        Me.種別2.Name = "種別2"
        Me.種別2.Size = New System.Drawing.Size(99, 19)
        Me.種別2.TabIndex = 302
        '
        '種別3
        '
        Me.種別3.BackColor = System.Drawing.Color.LightCyan
        Me.種別3.Location = New System.Drawing.Point(506, 101)
        Me.種別3.Name = "種別3"
        Me.種別3.Size = New System.Drawing.Size(99, 19)
        Me.種別3.TabIndex = 303
        '
        '種別4
        '
        Me.種別4.BackColor = System.Drawing.Color.LightCyan
        Me.種別4.Location = New System.Drawing.Point(506, 121)
        Me.種別4.Name = "種別4"
        Me.種別4.Size = New System.Drawing.Size(99, 19)
        Me.種別4.TabIndex = 304
        '
        '種別5
        '
        Me.種別5.BackColor = System.Drawing.Color.LightCyan
        Me.種別5.Location = New System.Drawing.Point(506, 141)
        Me.種別5.Name = "種別5"
        Me.種別5.Size = New System.Drawing.Size(99, 19)
        Me.種別5.TabIndex = 305
        '
        '種別6
        '
        Me.種別6.BackColor = System.Drawing.Color.LightCyan
        Me.種別6.Location = New System.Drawing.Point(506, 161)
        Me.種別6.Name = "種別6"
        Me.種別6.Size = New System.Drawing.Size(99, 19)
        Me.種別6.TabIndex = 306
        Me.種別6.Visible = False
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Location = New System.Drawing.Point(522, 44)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(53, 12)
        Me.Label24.TabIndex = 307
        Me.Label24.Text = "作業種別"
        '
        '数量1
        '
        Me.数量1.BackColor = System.Drawing.Color.LightCyan
        Me.数量1.Location = New System.Drawing.Point(608, 61)
        Me.数量1.Name = "数量1"
        Me.数量1.Size = New System.Drawing.Size(62, 19)
        Me.数量1.TabIndex = 308
        Me.数量1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        '数量2
        '
        Me.数量2.BackColor = System.Drawing.Color.LightCyan
        Me.数量2.Location = New System.Drawing.Point(608, 81)
        Me.数量2.Name = "数量2"
        Me.数量2.Size = New System.Drawing.Size(62, 19)
        Me.数量2.TabIndex = 309
        Me.数量2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        '数量3
        '
        Me.数量3.BackColor = System.Drawing.Color.LightCyan
        Me.数量3.Location = New System.Drawing.Point(608, 101)
        Me.数量3.Name = "数量3"
        Me.数量3.Size = New System.Drawing.Size(62, 19)
        Me.数量3.TabIndex = 310
        Me.数量3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        '数量4
        '
        Me.数量4.BackColor = System.Drawing.Color.LightCyan
        Me.数量4.Location = New System.Drawing.Point(608, 121)
        Me.数量4.Name = "数量4"
        Me.数量4.Size = New System.Drawing.Size(62, 19)
        Me.数量4.TabIndex = 311
        Me.数量4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        '数量5
        '
        Me.数量5.BackColor = System.Drawing.Color.LightCyan
        Me.数量5.Location = New System.Drawing.Point(608, 141)
        Me.数量5.Name = "数量5"
        Me.数量5.Size = New System.Drawing.Size(62, 19)
        Me.数量5.TabIndex = 312
        Me.数量5.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        '数量6
        '
        Me.数量6.BackColor = System.Drawing.Color.LightCyan
        Me.数量6.Location = New System.Drawing.Point(608, 161)
        Me.数量6.Name = "数量6"
        Me.数量6.Size = New System.Drawing.Size(62, 19)
        Me.数量6.TabIndex = 313
        Me.数量6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.数量6.Visible = False
        '
        'Label32
        '
        Me.Label32.AutoSize = True
        Me.Label32.Location = New System.Drawing.Point(614, 48)
        Me.Label32.Name = "Label32"
        Me.Label32.Size = New System.Drawing.Size(41, 12)
        Me.Label32.TabIndex = 314
        Me.Label32.Text = "時間数"
        '
        '費用1
        '
        Me.費用1.BackColor = System.Drawing.Color.LightCyan
        Me.費用1.Location = New System.Drawing.Point(674, 61)
        Me.費用1.Name = "費用1"
        Me.費用1.Size = New System.Drawing.Size(130, 19)
        Me.費用1.TabIndex = 315
        Me.費用1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        '費用2
        '
        Me.費用2.BackColor = System.Drawing.Color.LightCyan
        Me.費用2.Location = New System.Drawing.Point(674, 81)
        Me.費用2.Name = "費用2"
        Me.費用2.Size = New System.Drawing.Size(130, 19)
        Me.費用2.TabIndex = 316
        Me.費用2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        '費用3
        '
        Me.費用3.BackColor = System.Drawing.Color.LightCyan
        Me.費用3.Location = New System.Drawing.Point(674, 101)
        Me.費用3.Name = "費用3"
        Me.費用3.Size = New System.Drawing.Size(130, 19)
        Me.費用3.TabIndex = 317
        Me.費用3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        '費用4
        '
        Me.費用4.BackColor = System.Drawing.Color.LightCyan
        Me.費用4.Location = New System.Drawing.Point(674, 121)
        Me.費用4.Name = "費用4"
        Me.費用4.Size = New System.Drawing.Size(130, 19)
        Me.費用4.TabIndex = 318
        Me.費用4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        '費用5
        '
        Me.費用5.BackColor = System.Drawing.Color.LightCyan
        Me.費用5.Location = New System.Drawing.Point(674, 141)
        Me.費用5.Name = "費用5"
        Me.費用5.Size = New System.Drawing.Size(130, 19)
        Me.費用5.TabIndex = 319
        Me.費用5.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        '費用6
        '
        Me.費用6.BackColor = System.Drawing.Color.LightCyan
        Me.費用6.Location = New System.Drawing.Point(674, 161)
        Me.費用6.Name = "費用6"
        Me.費用6.Size = New System.Drawing.Size(130, 19)
        Me.費用6.TabIndex = 320
        Me.費用6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.費用6.Visible = False
        '
        'Label33
        '
        Me.Label33.AutoSize = True
        Me.Label33.Location = New System.Drawing.Point(614, 20)
        Me.Label33.Name = "Label33"
        Me.Label33.Size = New System.Drawing.Size(41, 12)
        Me.Label33.TabIndex = 321
        Me.Label33.Text = "文字数"
        '
        'Label34
        '
        Me.Label34.AutoSize = True
        Me.Label34.Location = New System.Drawing.Point(620, 34)
        Me.Label34.Name = "Label34"
        Me.Label34.Size = New System.Drawing.Size(29, 12)
        Me.Label34.TabIndex = 322
        Me.Label34.Text = "頁数"
        '
        'Label35
        '
        Me.Label35.AutoSize = True
        Me.Label35.Location = New System.Drawing.Point(712, 44)
        Me.Label35.Name = "Label35"
        Me.Label35.Size = New System.Drawing.Size(29, 12)
        Me.Label35.TabIndex = 323
        Me.Label35.Text = "費用"
        '
        'selectdat
        '
        Me.selectdat.FormattingEnabled = True
        Me.selectdat.Location = New System.Drawing.Point(435, 185)
        Me.selectdat.Name = "selectdat"
        Me.selectdat.Size = New System.Drawing.Size(72, 20)
        Me.selectdat.TabIndex = 324
        Me.selectdat.Visible = False
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(886, 124)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(74, 62)
        Me.Button1.TabIndex = 325
        Me.Button1.Text = "計算"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.Silver
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel2.Controls.Add(Me.Label3)
        Me.Panel2.Controls.Add(Me.Button1)
        Me.Panel2.Controls.Add(Me.selectdat)
        Me.Panel2.Controls.Add(Me.Label35)
        Me.Panel2.Controls.Add(Me.Label34)
        Me.Panel2.Controls.Add(Me.Label33)
        Me.Panel2.Controls.Add(Me.費用6)
        Me.Panel2.Controls.Add(Me.費用5)
        Me.Panel2.Controls.Add(Me.費用4)
        Me.Panel2.Controls.Add(Me.費用3)
        Me.Panel2.Controls.Add(Me.費用2)
        Me.Panel2.Controls.Add(Me.費用1)
        Me.Panel2.Controls.Add(Me.Label32)
        Me.Panel2.Controls.Add(Me.数量6)
        Me.Panel2.Controls.Add(Me.数量5)
        Me.Panel2.Controls.Add(Me.数量4)
        Me.Panel2.Controls.Add(Me.数量3)
        Me.Panel2.Controls.Add(Me.数量2)
        Me.Panel2.Controls.Add(Me.数量1)
        Me.Panel2.Controls.Add(Me.Label24)
        Me.Panel2.Controls.Add(Me.種別6)
        Me.Panel2.Controls.Add(Me.種別5)
        Me.Panel2.Controls.Add(Me.種別4)
        Me.Panel2.Controls.Add(Me.種別3)
        Me.Panel2.Controls.Add(Me.種別2)
        Me.Panel2.Controls.Add(Me.種別1)
        Me.Panel2.Controls.Add(Me.単価6)
        Me.Panel2.Controls.Add(Me.単価5)
        Me.Panel2.Controls.Add(Me.単価4)
        Me.Panel2.Controls.Add(Me.単価3)
        Me.Panel2.Controls.Add(Me.Label22)
        Me.Panel2.Controls.Add(Me.単価2)
        Me.Panel2.Controls.Add(Me.単価1)
        Me.Panel2.Controls.Add(Me.Label30)
        Me.Panel2.Controls.Add(Me.Label29)
        Me.Panel2.Controls.Add(Me.Label28)
        Me.Panel2.Controls.Add(Me.Label26)
        Me.Panel2.Controls.Add(Me.Label25)
        Me.Panel2.Controls.Add(Me.作業範囲6)
        Me.Panel2.Controls.Add(Me.作業範囲5)
        Me.Panel2.Controls.Add(Me.作業範囲4)
        Me.Panel2.Controls.Add(Me.作業範囲3)
        Me.Panel2.Controls.Add(Me.作業範囲2)
        Me.Panel2.Controls.Add(Me.作業範囲1)
        Me.Panel2.Controls.Add(Me.B登録)
        Me.Panel2.Controls.Add(Me.Label10)
        Me.Panel2.Controls.Add(Me.Label8)
        Me.Panel2.Controls.Add(Me.Label5)
        Me.Panel2.Controls.Add(Me.Lスタッフ名)
        Me.Panel2.Controls.Add(Me.Label13)
        Me.Panel2.Controls.Add(Me.T支払金額)
        Me.Panel2.Controls.Add(Me.CB業務内容)
        Me.Panel2.Location = New System.Drawing.Point(16, 308)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(980, 234)
        Me.Panel2.TabIndex = 255
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Blue
        Me.Label3.Location = New System.Drawing.Point(902, 101)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(44, 12)
        Me.Label3.TabIndex = 326
        Me.Label3.Text = "登録済"
        Me.Label3.Visible = False
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(614, 193)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(53, 12)
        Me.Label13.TabIndex = 211
        Me.Label13.Text = "支払金額"
        '
        'T支払金額
        '
        Me.T支払金額.BackColor = System.Drawing.Color.White
        Me.T支払金額.Location = New System.Drawing.Point(674, 186)
        Me.T支払金額.Name = "T支払金額"
        Me.T支払金額.Size = New System.Drawing.Size(125, 19)
        Me.T支払金額.TabIndex = 219
        Me.T支払金額.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        '費用産出一覧表印刷
        '
        Me.費用産出一覧表印刷.Location = New System.Drawing.Point(845, 560)
        Me.費用産出一覧表印刷.Name = "費用産出一覧表印刷"
        Me.費用産出一覧表印刷.Size = New System.Drawing.Size(148, 28)
        Me.費用産出一覧表印刷.TabIndex = 276
        Me.費用産出一覧表印刷.Text = "費用算出一覧"
        Me.費用産出一覧表印刷.UseVisualStyleBackColor = True
        '
        '算出中
        '
        Me.算出中.AutoSize = True
        Me.算出中.Location = New System.Drawing.Point(47, 560)
        Me.算出中.Name = "算出中"
        Me.算出中.Size = New System.Drawing.Size(60, 16)
        Me.算出中.TabIndex = 277
        Me.算出中.Text = "算出中"
        Me.算出中.UseVisualStyleBackColor = True
        '
        '算出終了
        '
        Me.算出終了.AutoSize = True
        Me.算出終了.Location = New System.Drawing.Point(121, 560)
        Me.算出終了.Name = "算出終了"
        Me.算出終了.Size = New System.Drawing.Size(72, 16)
        Me.算出終了.TabIndex = 279
        Me.算出終了.Text = "算出終了"
        Me.算出終了.UseVisualStyleBackColor = True
        '
        'プロジェクト責任者確認
        '
        Me.プロジェクト責任者確認.AutoSize = True
        Me.プロジェクト責任者確認.Location = New System.Drawing.Point(209, 560)
        Me.プロジェクト責任者確認.Name = "プロジェクト責任者確認"
        Me.プロジェクト責任者確認.Size = New System.Drawing.Size(135, 16)
        Me.プロジェクト責任者確認.TabIndex = 280
        Me.プロジェクト責任者確認.Text = "プロジェクト責任者確認"
        Me.プロジェクト責任者確認.UseVisualStyleBackColor = True
        '
        '社長確認
        '
        Me.社長確認.AutoSize = True
        Me.社長確認.Checked = True
        Me.社長確認.CheckState = System.Windows.Forms.CheckState.Checked
        Me.社長確認.Location = New System.Drawing.Point(359, 560)
        Me.社長確認.Name = "社長確認"
        Me.社長確認.Size = New System.Drawing.Size(72, 16)
        Me.社長確認.TabIndex = 281
        Me.社長確認.Text = "社長確認"
        Me.社長確認.UseVisualStyleBackColor = True
        '
        '支払予定月
        '
        Me.支払予定月.AutoSize = True
        Me.支払予定月.Location = New System.Drawing.Point(786, 0)
        Me.支払予定月.Name = "支払予定月"
        Me.支払予定月.Size = New System.Drawing.Size(0, 12)
        Me.支払予定月.TabIndex = 282
        '
        '業務IDD
        '
        Me.業務IDD.Location = New System.Drawing.Point(19, 293)
        Me.業務IDD.Name = "業務IDD"
        Me.業務IDD.Size = New System.Drawing.Size(88, 10)
        Me.業務IDD.TabIndex = 283
        Me.業務IDD.Visible = False
        '
        '費用支払管理
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1008, 673)
        Me.ControlBox = False
        Me.Controls.Add(Me.業務IDD)
        Me.Controls.Add(Me.支払予定月)
        Me.Controls.Add(Me.社長確認)
        Me.Controls.Add(Me.プロジェクト責任者確認)
        Me.Controls.Add(Me.算出終了)
        Me.Controls.Add(Me.算出中)
        Me.Controls.Add(Me.費用産出一覧表印刷)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Lプロジェクト)
        Me.Controls.Add(Me.L_削除)
        Me.Controls.Add(Me.プロジェクト名表示)
        Me.Controls.Add(Me.担当者お支払費用一覧)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.ProgressBar1)
        Me.Controls.Add(Me.L顧客名)
        Me.Controls.Add(Me.CBプロジェクト番号)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Dgv業務管理)
        Me.Controls.Add(Me.終了)
        Me.Name = "費用支払管理"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "費用支払管理"
        CType(Me.Dgv業務管理, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents 終了 As System.Windows.Forms.Button
    Friend WithEvents Dgv業務管理 As System.Windows.Forms.DataGridView
    Friend WithEvents L顧客名 As System.Windows.Forms.Label
    Friend WithEvents CBプロジェクト番号 As System.Windows.Forms.ComboBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents ProgressBar1 As System.Windows.Forms.ProgressBar
    Friend WithEvents CBプロジェクト名 As System.Windows.Forms.ComboBox
    Friend WithEvents Lプロジェクト As System.Windows.Forms.Label
    Friend WithEvents L契約額 As System.Windows.Forms.Label
    Friend WithEvents Label27 As System.Windows.Forms.Label
    Friend WithEvents L納期 As System.Windows.Forms.Label
    Friend WithEvents Label31 As System.Windows.Forms.Label
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents 担当者お支払費用一覧 As System.Windows.Forms.Button
    Friend WithEvents プロジェクト名表示 As System.Windows.Forms.Label
    Friend WithEvents L_削除 As System.Windows.Forms.Label
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents selectdat As System.Windows.Forms.ComboBox
    Friend WithEvents Label35 As System.Windows.Forms.Label
    Friend WithEvents Label34 As System.Windows.Forms.Label
    Friend WithEvents Label33 As System.Windows.Forms.Label
    Friend WithEvents 費用6 As System.Windows.Forms.TextBox
    Friend WithEvents 費用5 As System.Windows.Forms.TextBox
    Friend WithEvents 費用4 As System.Windows.Forms.TextBox
    Friend WithEvents 費用3 As System.Windows.Forms.TextBox
    Friend WithEvents 費用2 As System.Windows.Forms.TextBox
    Friend WithEvents 費用1 As System.Windows.Forms.TextBox
    Friend WithEvents Label32 As System.Windows.Forms.Label
    Friend WithEvents 数量6 As System.Windows.Forms.TextBox
    Friend WithEvents 数量5 As System.Windows.Forms.TextBox
    Friend WithEvents 数量4 As System.Windows.Forms.TextBox
    Friend WithEvents 数量3 As System.Windows.Forms.TextBox
    Friend WithEvents 数量2 As System.Windows.Forms.TextBox
    Friend WithEvents 数量1 As System.Windows.Forms.TextBox
    Friend WithEvents Label24 As System.Windows.Forms.Label
    Friend WithEvents 種別6 As System.Windows.Forms.TextBox
    Friend WithEvents 種別5 As System.Windows.Forms.TextBox
    Friend WithEvents 種別4 As System.Windows.Forms.TextBox
    Friend WithEvents 種別3 As System.Windows.Forms.TextBox
    Friend WithEvents 種別2 As System.Windows.Forms.TextBox
    Friend WithEvents 種別1 As System.Windows.Forms.TextBox
    Friend WithEvents 単価6 As System.Windows.Forms.TextBox
    Friend WithEvents 単価5 As System.Windows.Forms.TextBox
    Friend WithEvents 単価4 As System.Windows.Forms.TextBox
    Friend WithEvents 単価3 As System.Windows.Forms.TextBox
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents 単価2 As System.Windows.Forms.TextBox
    Friend WithEvents 単価1 As System.Windows.Forms.TextBox
    Friend WithEvents Label30 As System.Windows.Forms.Label
    Friend WithEvents Label29 As System.Windows.Forms.Label
    Friend WithEvents Label28 As System.Windows.Forms.Label
    Friend WithEvents Label26 As System.Windows.Forms.Label
    Friend WithEvents Label25 As System.Windows.Forms.Label
    Friend WithEvents 作業範囲6 As System.Windows.Forms.TextBox
    Friend WithEvents 作業範囲5 As System.Windows.Forms.TextBox
    Friend WithEvents 作業範囲4 As System.Windows.Forms.TextBox
    Friend WithEvents 作業範囲3 As System.Windows.Forms.TextBox
    Friend WithEvents 作業範囲2 As System.Windows.Forms.TextBox
    Friend WithEvents 作業範囲1 As System.Windows.Forms.TextBox
    Friend WithEvents B登録 As System.Windows.Forms.Button
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Lスタッフ名 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents T支払金額 As System.Windows.Forms.TextBox
    Friend WithEvents CB業務内容 As System.Windows.Forms.ComboBox
    Friend WithEvents 費用産出一覧表印刷 As System.Windows.Forms.Button
    Friend WithEvents 算出中 As System.Windows.Forms.CheckBox
    Friend WithEvents 算出終了 As System.Windows.Forms.CheckBox
    Friend WithEvents プロジェクト責任者確認 As System.Windows.Forms.CheckBox
    Friend WithEvents 社長確認 As System.Windows.Forms.CheckBox
    Friend WithEvents 支払予定月 As System.Windows.Forms.Label
    Friend WithEvents 業務IDD As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
End Class
