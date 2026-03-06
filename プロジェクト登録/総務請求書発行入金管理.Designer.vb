<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class 総務請求書発行入金管理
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(総務請求書発行入金管理))
        Me.Dgv営業管理 = New System.Windows.Forms.DataGridView
        Me.終了 = New System.Windows.Forms.Button
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument
        Me.PrintPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog
        Me.PageSetupDialog1 = New System.Windows.Forms.PageSetupDialog
        Me.請求書印刷 = New System.Windows.Forms.Button
        Me.R当月 = New System.Windows.Forms.RadioButton
        Me.R請求書 = New System.Windows.Forms.RadioButton
        Me.納品書印刷 = New System.Windows.Forms.Button
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.消費税込金額 = New System.Windows.Forms.Label
        Me.当月入金印刷 = New System.Windows.Forms.Button
        Me.row1 = New System.Windows.Forms.Label
        Me.CBdate = New System.Windows.Forms.ComboBox
        CType(Me.Dgv営業管理, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Dgv営業管理
        '
        Me.Dgv営業管理.AllowUserToAddRows = False
        Me.Dgv営業管理.AllowUserToDeleteRows = False
        Me.Dgv営業管理.AllowUserToResizeRows = False
        Me.Dgv営業管理.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle1.Font = New System.Drawing.Font("MS UI Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.Dgv営業管理.DefaultCellStyle = DataGridViewCellStyle1
        Me.Dgv営業管理.Location = New System.Drawing.Point(14, 53)
        Me.Dgv営業管理.Name = "Dgv営業管理"
        Me.Dgv営業管理.RowHeadersVisible = False
        Me.Dgv営業管理.RowTemplate.Height = 21
        Me.Dgv営業管理.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.Dgv営業管理.Size = New System.Drawing.Size(982, 608)
        Me.Dgv営業管理.TabIndex = 97
        '
        '終了
        '
        Me.終了.Location = New System.Drawing.Point(922, 12)
        Me.終了.Name = "終了"
        Me.終了.Size = New System.Drawing.Size(74, 35)
        Me.終了.TabIndex = 96
        Me.終了.Text = "終了"
        Me.終了.UseVisualStyleBackColor = True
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
        '請求書印刷
        '
        Me.請求書印刷.Location = New System.Drawing.Point(774, 12)
        Me.請求書印刷.Name = "請求書印刷"
        Me.請求書印刷.Size = New System.Drawing.Size(140, 34)
        Me.請求書印刷.TabIndex = 102
        Me.請求書印刷.Text = "請求書印刷"
        Me.請求書印刷.UseVisualStyleBackColor = True
        '
        'R当月
        '
        Me.R当月.AutoSize = True
        Me.R当月.Location = New System.Drawing.Point(28, 30)
        Me.R当月.Name = "R当月"
        Me.R当月.Size = New System.Drawing.Size(146, 16)
        Me.R当月.TabIndex = 103
        Me.R当月.Text = "当月入金プロジェクト一覧"
        Me.R当月.UseVisualStyleBackColor = True
        '
        'R請求書
        '
        Me.R請求書.AutoSize = True
        Me.R請求書.Checked = True
        Me.R請求書.Location = New System.Drawing.Point(180, 31)
        Me.R請求書.Name = "R請求書"
        Me.R請求書.Size = New System.Drawing.Size(182, 16)
        Me.R請求書.TabIndex = 105
        Me.R請求書.TabStop = True
        Me.R請求書.Text = "当月請求書発行プロジェクト一覧"
        Me.R請求書.UseVisualStyleBackColor = True
        '
        '納品書印刷
        '
        Me.納品書印刷.Location = New System.Drawing.Point(628, 12)
        Me.納品書印刷.Name = "納品書印刷"
        Me.納品書印刷.Size = New System.Drawing.Size(140, 34)
        Me.納品書印刷.TabIndex = 108
        Me.納品書印刷.Text = "納品書印刷"
        Me.納品書印刷.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 13)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(41, 12)
        Me.Label1.TabIndex = 109
        Me.Label1.Text = "対象月"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(520, 9)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(89, 12)
        Me.Label3.TabIndex = 113
        Me.Label3.Text = "消費税込入金額"
        '
        '消費税込金額
        '
        Me.消費税込金額.BackColor = System.Drawing.Color.White
        Me.消費税込金額.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.消費税込金額.Font = New System.Drawing.Font("Times New Roman", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.消費税込金額.Location = New System.Drawing.Point(522, 30)
        Me.消費税込金額.Name = "消費税込金額"
        Me.消費税込金額.Size = New System.Drawing.Size(100, 16)
        Me.消費税込金額.TabIndex = 114
        Me.消費税込金額.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        '当月入金印刷
        '
        Me.当月入金印刷.Location = New System.Drawing.Point(368, 11)
        Me.当月入金印刷.Name = "当月入金印刷"
        Me.当月入金印刷.Size = New System.Drawing.Size(140, 35)
        Me.当月入金印刷.TabIndex = 98
        Me.当月入金印刷.Text = "当月入金予定表印刷"
        Me.当月入金印刷.UseVisualStyleBackColor = True
        Me.当月入金印刷.Visible = False
        '
        'row1
        '
        Me.row1.AutoSize = True
        Me.row1.Location = New System.Drawing.Point(362, 9)
        Me.row1.Name = "row1"
        Me.row1.Size = New System.Drawing.Size(0, 12)
        Me.row1.TabIndex = 117
        Me.row1.TextAlign = System.Drawing.ContentAlignment.TopCenter
        Me.row1.Visible = False
        '
        'CBdate
        '
        Me.CBdate.FormattingEnabled = True
        Me.CBdate.Location = New System.Drawing.Point(58, 8)
        Me.CBdate.Name = "CBdate"
        Me.CBdate.Size = New System.Drawing.Size(121, 20)
        Me.CBdate.TabIndex = 119
        '
        '総務請求書発行入金管理
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.ClientSize = New System.Drawing.Size(1008, 673)
        Me.ControlBox = False
        Me.Controls.Add(Me.CBdate)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.row1)
        Me.Controls.Add(Me.消費税込金額)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.納品書印刷)
        Me.Controls.Add(Me.R請求書)
        Me.Controls.Add(Me.R当月)
        Me.Controls.Add(Me.請求書印刷)
        Me.Controls.Add(Me.当月入金印刷)
        Me.Controls.Add(Me.Dgv営業管理)
        Me.Controls.Add(Me.終了)
        Me.Name = "総務請求書発行入金管理"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "請求書発行・入金管理"
        CType(Me.Dgv営業管理, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Dgv営業管理 As System.Windows.Forms.DataGridView
    Friend WithEvents 終了 As System.Windows.Forms.Button
    Friend WithEvents PrintDocument1 As System.Drawing.Printing.PrintDocument
    Friend WithEvents PrintPreviewDialog1 As System.Windows.Forms.PrintPreviewDialog
    Friend WithEvents PageSetupDialog1 As System.Windows.Forms.PageSetupDialog
    Friend WithEvents 請求書印刷 As System.Windows.Forms.Button
    Friend WithEvents R当月 As System.Windows.Forms.RadioButton
    Friend WithEvents R請求書 As System.Windows.Forms.RadioButton
    Friend WithEvents 納品書印刷 As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents 消費税込金額 As System.Windows.Forms.Label
    Friend WithEvents 当月入金印刷 As System.Windows.Forms.Button
    Friend WithEvents row1 As System.Windows.Forms.Label
    Friend WithEvents CBdate As System.Windows.Forms.ComboBox
End Class
