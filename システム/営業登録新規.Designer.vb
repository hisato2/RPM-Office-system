<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class 営業登録新規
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
        Me.登録 = New System.Windows.Forms.Button
        Me.キャンセル = New System.Windows.Forms.Button
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.C顧客名 = New System.Windows.Forms.ComboBox
        Me.Tプロジェクト名 = New System.Windows.Forms.TextBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.C担当者 = New System.Windows.Forms.ComboBox
        Me.Tプロジェクト番号 = New System.Windows.Forms.TextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.D開始予定日 = New System.Windows.Forms.DateTimePicker
        Me.D終了予定日 = New System.Windows.Forms.DateTimePicker
        Me.新規見積書作成 = New System.Windows.Forms.Button
        Me.SuspendLayout()
        '
        '登録
        '
        Me.登録.Location = New System.Drawing.Point(143, 197)
        Me.登録.Name = "登録"
        Me.登録.Size = New System.Drawing.Size(93, 38)
        Me.登録.TabIndex = 14
        Me.登録.Text = "登録"
        Me.登録.UseVisualStyleBackColor = True
        '
        'キャンセル
        '
        Me.キャンセル.Location = New System.Drawing.Point(276, 197)
        Me.キャンセル.Name = "キャンセル"
        Me.キャンセル.Size = New System.Drawing.Size(93, 38)
        Me.キャンセル.TabIndex = 15
        Me.キャンセル.Text = "キャンセル"
        Me.キャンセル.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label6.Location = New System.Drawing.Point(15, 20)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(89, 13)
        Me.Label6.TabIndex = 83
        Me.Label6.Text = "プロジェクト番号"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label4.Location = New System.Drawing.Point(15, 45)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(76, 13)
        Me.Label4.TabIndex = 82
        Me.Label4.Text = "プロジェクト名"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label3.Location = New System.Drawing.Point(15, 70)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(46, 13)
        Me.Label3.TabIndex = 81
        Me.Label3.Text = "顧客名"
        '
        'C顧客名
        '
        Me.C顧客名.AutoCompleteCustomSource.AddRange(New String() {"飼料", "床敷"})
        Me.C顧客名.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.C顧客名.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.C顧客名.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.C顧客名.FormattingEnabled = True
        Me.C顧客名.Items.AddRange(New Object() {"武田薬品工業(株)", "第一三共(株)", "アステラス製薬(株)"})
        Me.C顧客名.Location = New System.Drawing.Point(120, 67)
        Me.C顧客名.Name = "C顧客名"
        Me.C顧客名.Size = New System.Drawing.Size(188, 21)
        Me.C顧客名.TabIndex = 79
        '
        'Tプロジェクト名
        '
        Me.Tプロジェクト名.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Tプロジェクト名.Location = New System.Drawing.Point(120, 40)
        Me.Tプロジェクト名.Name = "Tプロジェクト名"
        Me.Tプロジェクト名.Size = New System.Drawing.Size(352, 20)
        Me.Tプロジェクト名.TabIndex = 78
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1.Location = New System.Drawing.Point(15, 145)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(59, 13)
        Me.Label1.TabIndex = 86
        Me.Label1.Text = "担当者名"
        '
        'C担当者
        '
        Me.C担当者.AutoCompleteCustomSource.AddRange(New String() {"飼料", "床敷"})
        Me.C担当者.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.C担当者.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.C担当者.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.C担当者.FormattingEnabled = True
        Me.C担当者.Items.AddRange(New Object() {"武田薬品工業(株)", "第一三共(株)", "アステラス製薬(株)"})
        Me.C担当者.Location = New System.Drawing.Point(120, 145)
        Me.C担当者.Name = "C担当者"
        Me.C担当者.Size = New System.Drawing.Size(188, 21)
        Me.C担当者.TabIndex = 87
        '
        'Tプロジェクト番号
        '
        Me.Tプロジェクト番号.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Tプロジェクト番号.Location = New System.Drawing.Point(120, 15)
        Me.Tプロジェクト番号.Name = "Tプロジェクト番号"
        Me.Tプロジェクト番号.Size = New System.Drawing.Size(188, 20)
        Me.Tプロジェクト番号.TabIndex = 88
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label2.Location = New System.Drawing.Point(15, 120)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(72, 13)
        Me.Label2.TabIndex = 89
        Me.Label2.Text = "終了予定日"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label5.Location = New System.Drawing.Point(15, 95)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(72, 13)
        Me.Label5.TabIndex = 91
        Me.Label5.Text = "開始予定日"
        '
        'D開始予定日
        '
        Me.D開始予定日.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.D開始予定日.Location = New System.Drawing.Point(120, 95)
        Me.D開始予定日.Name = "D開始予定日"
        Me.D開始予定日.Size = New System.Drawing.Size(188, 19)
        Me.D開始予定日.TabIndex = 92
        '
        'D終了予定日
        '
        Me.D終了予定日.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.D終了予定日.Location = New System.Drawing.Point(120, 120)
        Me.D終了予定日.Name = "D終了予定日"
        Me.D終了予定日.Size = New System.Drawing.Size(188, 19)
        Me.D終了予定日.TabIndex = 93
        '
        '新規見積書作成
        '
        Me.新規見積書作成.Location = New System.Drawing.Point(375, 197)
        Me.新規見積書作成.Name = "新規見積書作成"
        Me.新規見積書作成.Size = New System.Drawing.Size(108, 38)
        Me.新規見積書作成.TabIndex = 94
        Me.新規見積書作成.Text = "新規見積書作成"
        Me.新規見積書作成.UseVisualStyleBackColor = True
        '
        '営業登録新規
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(495, 247)
        Me.ControlBox = False
        Me.Controls.Add(Me.新規見積書作成)
        Me.Controls.Add(Me.D終了予定日)
        Me.Controls.Add(Me.D開始予定日)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Tプロジェクト番号)
        Me.Controls.Add(Me.C担当者)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.C顧客名)
        Me.Controls.Add(Me.Tプロジェクト名)
        Me.Controls.Add(Me.キャンセル)
        Me.Controls.Add(Me.登録)
        Me.Name = "営業登録新規"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "新規プロジェクト"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents 登録 As System.Windows.Forms.Button
    Friend WithEvents キャンセル As System.Windows.Forms.Button
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents C顧客名 As System.Windows.Forms.ComboBox
    Friend WithEvents Tプロジェクト名 As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents C担当者 As System.Windows.Forms.ComboBox
    Friend WithEvents Tプロジェクト番号 As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents D開始予定日 As System.Windows.Forms.DateTimePicker
    Friend WithEvents D終了予定日 As System.Windows.Forms.DateTimePicker
    Friend WithEvents 新規見積書作成 As System.Windows.Forms.Button
End Class
