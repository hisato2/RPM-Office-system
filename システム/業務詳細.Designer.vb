<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class 業務詳細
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.R終了実績未入力 = New System.Windows.Forms.RadioButton()
        Me.R全体 = New System.Windows.Forms.RadioButton()
        Me.Dgv業務管理 = New System.Windows.Forms.DataGridView()
        Me.終了 = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.itm1 = New System.Windows.Forms.TextBox()
        Me.itm2 = New System.Windows.Forms.TextBox()
        Me.itm3 = New System.Windows.Forms.TextBox()
        Me.itm4 = New System.Windows.Forms.TextBox()
        Me.itm5 = New System.Windows.Forms.TextBox()
        Me.itm6 = New System.Windows.Forms.TextBox()
        Me.itm7 = New System.Windows.Forms.TextBox()
        Me.itm8 = New System.Windows.Forms.TextBox()
        Me.itm9 = New System.Windows.Forms.TextBox()
        Me.itm10 = New System.Windows.Forms.TextBox()
        Me.itm0 = New System.Windows.Forms.TextBox()
        CType(Me.Dgv業務管理, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'R終了実績未入力
        '
        Me.R終了実績未入力.AutoSize = True
        Me.R終了実績未入力.Location = New System.Drawing.Point(71, 12)
        Me.R終了実績未入力.Name = "R終了実績未入力"
        Me.R終了実績未入力.Size = New System.Drawing.Size(107, 16)
        Me.R終了実績未入力.TabIndex = 121
        Me.R終了実績未入力.Text = "終了実績未入力"
        Me.R終了実績未入力.UseVisualStyleBackColor = True
        '
        'R全体
        '
        Me.R全体.AutoSize = True
        Me.R全体.Checked = True
        Me.R全体.Location = New System.Drawing.Point(18, 12)
        Me.R全体.Name = "R全体"
        Me.R全体.Size = New System.Drawing.Size(47, 16)
        Me.R全体.TabIndex = 120
        Me.R全体.TabStop = True
        Me.R全体.Text = "全体"
        Me.R全体.UseVisualStyleBackColor = True
        '
        'Dgv業務管理
        '
        Me.Dgv業務管理.AllowUserToAddRows = False
        Me.Dgv業務管理.AllowUserToDeleteRows = False
        Me.Dgv業務管理.AllowUserToResizeRows = False
        Me.Dgv業務管理.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle1.Font = New System.Drawing.Font("MS UI Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.Dgv業務管理.DefaultCellStyle = DataGridViewCellStyle1
        Me.Dgv業務管理.Location = New System.Drawing.Point(13, 48)
        Me.Dgv業務管理.Name = "Dgv業務管理"
        Me.Dgv業務管理.ReadOnly = True
        Me.Dgv業務管理.RowTemplate.Height = 21
        Me.Dgv業務管理.Size = New System.Drawing.Size(984, 533)
        Me.Dgv業務管理.TabIndex = 117
        '
        '終了
        '
        Me.終了.Location = New System.Drawing.Point(922, 12)
        Me.終了.Name = "終了"
        Me.終了.Size = New System.Drawing.Size(74, 30)
        Me.終了.TabIndex = 116
        Me.終了.Text = "終了"
        Me.終了.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("MS UI Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(15, 596)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(109, 16)
        Me.Label1.TabIndex = 122
        Me.Label1.Text = "プロジェクト番号"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("MS UI Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(15, 621)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(88, 16)
        Me.Label2.TabIndex = 123
        Me.Label2.Text = "見積書番号"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("MS UI Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(15, 644)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(78, 16)
        Me.Label3.TabIndex = 124
        Me.Label3.Text = "顧　客　名"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("MS UI Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(245, 621)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(72, 16)
        Me.Label4.TabIndex = 125
        Me.Label4.Text = "業務内容"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("MS UI Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Indigo
        Me.Label5.Location = New System.Drawing.Point(459, 621)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(72, 16)
        Me.Label5.TabIndex = 129
        Me.Label5.Text = "終了予定"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("MS UI Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.Crimson
        Me.Label6.Location = New System.Drawing.Point(652, 596)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(72, 16)
        Me.Label6.TabIndex = 128
        Me.Label6.Text = "開始実績"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("MS UI Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.Indigo
        Me.Label7.Location = New System.Drawing.Point(459, 596)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(72, 16)
        Me.Label7.TabIndex = 127
        Me.Label7.Text = "開始予定"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("MS UI Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Label8.Location = New System.Drawing.Point(245, 596)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(67, 16)
        Me.Label8.TabIndex = 126
        Me.Label8.Text = "スタッフ名"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("MS UI Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.Crimson
        Me.Label9.Location = New System.Drawing.Point(652, 621)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(72, 16)
        Me.Label9.TabIndex = 130
        Me.Label9.Text = "終了実績"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("MS UI Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.Crimson
        Me.Label10.Location = New System.Drawing.Point(652, 644)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(88, 16)
        Me.Label10.TabIndex = 131
        Me.Label10.Text = "発注書送付"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(884, 621)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(92, 39)
        Me.Button1.TabIndex = 132
        Me.Button1.Text = "登録"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'itm1
        '
        Me.itm1.Enabled = False
        Me.itm1.Location = New System.Drawing.Point(138, 595)
        Me.itm1.Name = "itm1"
        Me.itm1.Size = New System.Drawing.Size(100, 19)
        Me.itm1.TabIndex = 133
        '
        'itm2
        '
        Me.itm2.Enabled = False
        Me.itm2.Location = New System.Drawing.Point(138, 620)
        Me.itm2.Name = "itm2"
        Me.itm2.Size = New System.Drawing.Size(100, 19)
        Me.itm2.TabIndex = 134
        '
        'itm3
        '
        Me.itm3.Enabled = False
        Me.itm3.Location = New System.Drawing.Point(138, 643)
        Me.itm3.Name = "itm3"
        Me.itm3.Size = New System.Drawing.Size(285, 19)
        Me.itm3.TabIndex = 135
        '
        'itm4
        '
        Me.itm4.Enabled = False
        Me.itm4.Location = New System.Drawing.Point(323, 595)
        Me.itm4.Name = "itm4"
        Me.itm4.Size = New System.Drawing.Size(100, 19)
        Me.itm4.TabIndex = 136
        '
        'itm5
        '
        Me.itm5.Enabled = False
        Me.itm5.Location = New System.Drawing.Point(323, 620)
        Me.itm5.Name = "itm5"
        Me.itm5.Size = New System.Drawing.Size(100, 19)
        Me.itm5.TabIndex = 137
        '
        'itm6
        '
        Me.itm6.Enabled = False
        Me.itm6.Location = New System.Drawing.Point(541, 595)
        Me.itm6.Name = "itm6"
        Me.itm6.Size = New System.Drawing.Size(100, 19)
        Me.itm6.TabIndex = 138
        '
        'itm7
        '
        Me.itm7.Enabled = False
        Me.itm7.Location = New System.Drawing.Point(541, 620)
        Me.itm7.Name = "itm7"
        Me.itm7.Size = New System.Drawing.Size(100, 19)
        Me.itm7.TabIndex = 139
        '
        'itm8
        '
        Me.itm8.Location = New System.Drawing.Point(751, 595)
        Me.itm8.Name = "itm8"
        Me.itm8.Size = New System.Drawing.Size(100, 19)
        Me.itm8.TabIndex = 140
        '
        'itm9
        '
        Me.itm9.Location = New System.Drawing.Point(751, 620)
        Me.itm9.Name = "itm9"
        Me.itm9.Size = New System.Drawing.Size(100, 19)
        Me.itm9.TabIndex = 141
        '
        'itm10
        '
        Me.itm10.Location = New System.Drawing.Point(751, 643)
        Me.itm10.Name = "itm10"
        Me.itm10.Size = New System.Drawing.Size(100, 19)
        Me.itm10.TabIndex = 142
        '
        'itm0
        '
        Me.itm0.Location = New System.Drawing.Point(24, 574)
        Me.itm0.Name = "itm0"
        Me.itm0.Size = New System.Drawing.Size(100, 19)
        Me.itm0.TabIndex = 143
        Me.itm0.Visible = False
        '
        '業務詳細
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1008, 673)
        Me.ControlBox = False
        Me.Controls.Add(Me.itm0)
        Me.Controls.Add(Me.itm10)
        Me.Controls.Add(Me.itm9)
        Me.Controls.Add(Me.itm8)
        Me.Controls.Add(Me.itm7)
        Me.Controls.Add(Me.itm6)
        Me.Controls.Add(Me.itm5)
        Me.Controls.Add(Me.itm4)
        Me.Controls.Add(Me.itm3)
        Me.Controls.Add(Me.itm2)
        Me.Controls.Add(Me.itm1)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.R終了実績未入力)
        Me.Controls.Add(Me.R全体)
        Me.Controls.Add(Me.Dgv業務管理)
        Me.Controls.Add(Me.終了)
        Me.Name = "業務詳細"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "プロジェクト実績登録"
        CType(Me.Dgv業務管理, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents R終了実績未入力 As System.Windows.Forms.RadioButton
    Friend WithEvents R全体 As System.Windows.Forms.RadioButton
    Friend WithEvents Dgv業務管理 As System.Windows.Forms.DataGridView
    Friend WithEvents 終了 As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents itm1 As System.Windows.Forms.TextBox
    Friend WithEvents itm2 As System.Windows.Forms.TextBox
    Friend WithEvents itm3 As System.Windows.Forms.TextBox
    Friend WithEvents itm4 As System.Windows.Forms.TextBox
    Friend WithEvents itm5 As System.Windows.Forms.TextBox
    Friend WithEvents itm6 As System.Windows.Forms.TextBox
    Friend WithEvents itm7 As System.Windows.Forms.TextBox
    Friend WithEvents itm8 As System.Windows.Forms.TextBox
    Friend WithEvents itm9 As System.Windows.Forms.TextBox
    Friend WithEvents itm10 As System.Windows.Forms.TextBox
    Friend WithEvents itm0 As System.Windows.Forms.TextBox
End Class
