<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class 総務支払
    Inherits System.Windows.Forms.Form

    'フォームがコンポーネントの一覧をクリーンアップするために dispose をオーバーライドします。
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(総務支払))
        Me.終了 = New System.Windows.Forms.Button()
        Me.Dgv業務管理 = New System.Windows.Forms.DataGridView()
        Me.当月支払印刷 = New System.Windows.Forms.Button()
        Me.支払連絡書印刷 = New System.Windows.Forms.Button()
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument()
        Me.PrintPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog()
        Me.PageSetupDialog1 = New System.Windows.Forms.PageSetupDialog()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.請求書印刷 = New System.Windows.Forms.Button()
        Me.DTP1 = New System.Windows.Forms.DateTimePicker()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.CB担当者 = New System.Windows.Forms.ComboBox()
        Me.L対象月 = New System.Windows.Forms.Label()
        CType(Me.Dgv業務管理, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        '終了
        '
        Me.終了.Location = New System.Drawing.Point(922, 12)
        Me.終了.Name = "終了"
        Me.終了.Size = New System.Drawing.Size(74, 47)
        Me.終了.TabIndex = 54
        Me.終了.Text = "終了"
        Me.終了.UseVisualStyleBackColor = True
        '
        'Dgv業務管理
        '
        Me.Dgv業務管理.AllowUserToAddRows = False
        Me.Dgv業務管理.AllowUserToDeleteRows = False
        Me.Dgv業務管理.AllowUserToResizeRows = False
        Me.Dgv業務管理.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("MS UI Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.Dgv業務管理.DefaultCellStyle = DataGridViewCellStyle2
        Me.Dgv業務管理.Location = New System.Drawing.Point(15, 65)
        Me.Dgv業務管理.Name = "Dgv業務管理"
        Me.Dgv業務管理.RowTemplate.Height = 21
        Me.Dgv業務管理.Size = New System.Drawing.Size(984, 596)
        Me.Dgv業務管理.TabIndex = 92
        '
        '当月支払印刷
        '
        Me.当月支払印刷.Location = New System.Drawing.Point(787, 12)
        Me.当月支払印刷.Name = "当月支払印刷"
        Me.当月支払印刷.Size = New System.Drawing.Size(129, 47)
        Me.当月支払印刷.TabIndex = 93
        Me.当月支払印刷.Text = "外注加工費一覧印刷"
        Me.当月支払印刷.UseVisualStyleBackColor = True
        '
        '支払連絡書印刷
        '
        Me.支払連絡書印刷.ForeColor = System.Drawing.Color.Black
        Me.支払連絡書印刷.Location = New System.Drawing.Point(517, 12)
        Me.支払連絡書印刷.Name = "支払連絡書印刷"
        Me.支払連絡書印刷.Size = New System.Drawing.Size(129, 47)
        Me.支払連絡書印刷.TabIndex = 94
        Me.支払連絡書印刷.Text = "お支払い一覧印刷"
        Me.支払連絡書印刷.UseVisualStyleBackColor = True
        Me.支払連絡書印刷.Visible = False
        '
        'PrintPreviewDialog1
        '
        Me.PrintPreviewDialog1.AutoScrollMargin = New System.Drawing.Size(0, 0)
        Me.PrintPreviewDialog1.AutoScrollMinSize = New System.Drawing.Size(0, 0)
        Me.PrintPreviewDialog1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.PrintPreviewDialog1.ClientSize = New System.Drawing.Size(400, 300)
        Me.PrintPreviewDialog1.Enabled = True
        Me.PrintPreviewDialog1.Icon = CType(resources.GetObject("PrintPreviewDialog1.Icon"), System.Drawing.Icon)
        Me.PrintPreviewDialog1.Name = "PrintPreviewDialog1"
        Me.PrintPreviewDialog1.Visible = False
        '
        'PageSetupDialog1
        '
        Me.PageSetupDialog1.AllowMargins = False
        Me.PageSetupDialog1.Document = Me.PrintDocument1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1.Location = New System.Drawing.Point(12, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(49, 13)
        Me.Label1.TabIndex = 107
        Me.Label1.Text = "対象月"
        '
        '請求書印刷
        '
        Me.請求書印刷.ForeColor = System.Drawing.Color.Black
        Me.請求書印刷.Location = New System.Drawing.Point(652, 12)
        Me.請求書印刷.Name = "請求書印刷"
        Me.請求書印刷.Size = New System.Drawing.Size(129, 47)
        Me.請求書印刷.TabIndex = 109
        Me.請求書印刷.Text = "請求書印刷"
        Me.請求書印刷.UseVisualStyleBackColor = True
        '
        'DTP1
        '
        Me.DTP1.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DTP1.Location = New System.Drawing.Point(12, 25)
        Me.DTP1.Name = "DTP1"
        Me.DTP1.Size = New System.Drawing.Size(129, 19)
        Me.DTP1.TabIndex = 113
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(295, 15)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(49, 12)
        Me.Label2.TabIndex = 114
        Me.Label2.Text = "スタッフ名"
        '
        'CB担当者
        '
        Me.CB担当者.FormattingEnabled = True
        Me.CB担当者.Location = New System.Drawing.Point(350, 12)
        Me.CB担当者.Name = "CB担当者"
        Me.CB担当者.Size = New System.Drawing.Size(154, 20)
        Me.CB担当者.TabIndex = 115
        '
        'L対象月
        '
        Me.L対象月.AutoSize = True
        Me.L対象月.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.L対象月.Location = New System.Drawing.Point(60, 8)
        Me.L対象月.Name = "L対象月"
        Me.L対象月.Size = New System.Drawing.Size(63, 13)
        Me.L対象月.TabIndex = 117
        Me.L対象月.Text = "2010/11"
        '
        '総務支払
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1008, 673)
        Me.ControlBox = False
        Me.Controls.Add(Me.L対象月)
        Me.Controls.Add(Me.CB担当者)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.DTP1)
        Me.Controls.Add(Me.請求書印刷)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.支払連絡書印刷)
        Me.Controls.Add(Me.当月支払印刷)
        Me.Controls.Add(Me.Dgv業務管理)
        Me.Controls.Add(Me.終了)
        Me.Name = "総務支払"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "支払管理"
        CType(Me.Dgv業務管理, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents 終了 As System.Windows.Forms.Button
    Friend WithEvents Dgv業務管理 As System.Windows.Forms.DataGridView
    Friend WithEvents 当月支払印刷 As System.Windows.Forms.Button
    Friend WithEvents 支払連絡書印刷 As System.Windows.Forms.Button
    Friend WithEvents PrintDocument1 As System.Drawing.Printing.PrintDocument
    Friend WithEvents PrintPreviewDialog1 As System.Windows.Forms.PrintPreviewDialog
    Friend WithEvents PageSetupDialog1 As System.Windows.Forms.PageSetupDialog
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents 請求書印刷 As System.Windows.Forms.Button
    Friend WithEvents DTP1 As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents CB担当者 As System.Windows.Forms.ComboBox
    Friend WithEvents L対象月 As System.Windows.Forms.Label
End Class
