<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class 総務入金印刷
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(総務入金印刷))
        Me.当月入金印刷 = New System.Windows.Forms.Button
        Me.Dgv営業管理 = New System.Windows.Forms.DataGridView
        Me.終了 = New System.Windows.Forms.Button
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument
        Me.PrintPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog
        Me.PageSetupDialog1 = New System.Windows.Forms.PageSetupDialog
        Me.請求書印刷 = New System.Windows.Forms.Button
        Me.R当月 = New System.Windows.Forms.RadioButton
        Me.R未入金 = New System.Windows.Forms.RadioButton
        Me.R請求書 = New System.Windows.Forms.RadioButton
        Me.R全 = New System.Windows.Forms.RadioButton
        Me.MonthCalendar1 = New System.Windows.Forms.MonthCalendar
        CType(Me.Dgv営業管理, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        '当月入金印刷
        '
        Me.当月入金印刷.Location = New System.Drawing.Point(776, 12)
        Me.当月入金印刷.Name = "当月入金印刷"
        Me.当月入金印刷.Size = New System.Drawing.Size(140, 60)
        Me.当月入金印刷.TabIndex = 98
        Me.当月入金印刷.Text = "当月入金予定表印刷"
        Me.当月入金印刷.UseVisualStyleBackColor = True
        '
        'Dgv営業管理
        '
        Me.Dgv営業管理.AllowUserToAddRows = False
        Me.Dgv営業管理.AllowUserToDeleteRows = False
        Me.Dgv営業管理.AllowUserToResizeColumns = False
        Me.Dgv営業管理.AllowUserToResizeRows = False
        Me.Dgv営業管理.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle1.Font = New System.Drawing.Font("MS UI Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Red
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Yellow
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.Dgv営業管理.DefaultCellStyle = DataGridViewCellStyle1
        Me.Dgv営業管理.Location = New System.Drawing.Point(12, 89)
        Me.Dgv営業管理.Name = "Dgv営業管理"
        Me.Dgv営業管理.RowHeadersVisible = False
        Me.Dgv営業管理.RowTemplate.Height = 21
        Me.Dgv営業管理.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.Dgv営業管理.Size = New System.Drawing.Size(752, 580)
        Me.Dgv営業管理.TabIndex = 97
        '
        '終了
        '
        Me.終了.Location = New System.Drawing.Point(922, 12)
        Me.終了.Name = "終了"
        Me.終了.Size = New System.Drawing.Size(74, 60)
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
        Me.請求書印刷.Location = New System.Drawing.Point(624, 12)
        Me.請求書印刷.Name = "請求書印刷"
        Me.請求書印刷.Size = New System.Drawing.Size(140, 60)
        Me.請求書印刷.TabIndex = 102
        Me.請求書印刷.Text = "請求書（納品書）印刷"
        Me.請求書印刷.UseVisualStyleBackColor = True
        '
        'R当月
        '
        Me.R当月.AutoSize = True
        Me.R当月.Location = New System.Drawing.Point(12, 67)
        Me.R当月.Name = "R当月"
        Me.R当月.Size = New System.Drawing.Size(146, 16)
        Me.R当月.TabIndex = 103
        Me.R当月.Text = "当月入金プロジェクト一覧"
        Me.R当月.UseVisualStyleBackColor = True
        '
        'R未入金
        '
        Me.R未入金.AutoSize = True
        Me.R未入金.Location = New System.Drawing.Point(173, 67)
        Me.R未入金.Name = "R未入金"
        Me.R未入金.Size = New System.Drawing.Size(134, 16)
        Me.R未入金.TabIndex = 104
        Me.R未入金.Text = "未入金プロジェクト一覧"
        Me.R未入金.UseVisualStyleBackColor = True
        '
        'R請求書
        '
        Me.R請求書.AutoSize = True
        Me.R請求書.Location = New System.Drawing.Point(173, 45)
        Me.R請求書.Name = "R請求書"
        Me.R請求書.Size = New System.Drawing.Size(182, 16)
        Me.R請求書.TabIndex = 105
        Me.R請求書.Text = "当月請求書発行プロジェクト一覧"
        Me.R請求書.UseVisualStyleBackColor = True
        '
        'R全
        '
        Me.R全.AutoSize = True
        Me.R全.Location = New System.Drawing.Point(12, 45)
        Me.R全.Name = "R全"
        Me.R全.Size = New System.Drawing.Size(110, 16)
        Me.R全.TabIndex = 106
        Me.R全.Text = "全プロジェクト一覧"
        Me.R全.UseVisualStyleBackColor = True
        '
        'MonthCalendar1
        '
        Me.MonthCalendar1.Font = New System.Drawing.Font("MS UI Gothic", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.MonthCalendar1.Location = New System.Drawing.Point(776, 89)
        Me.MonthCalendar1.Name = "MonthCalendar1"
        Me.MonthCalendar1.TabIndex = 107
        '
        '総務入金印刷
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.ClientSize = New System.Drawing.Size(1008, 731)
        Me.ControlBox = False
        Me.Controls.Add(Me.MonthCalendar1)
        Me.Controls.Add(Me.R全)
        Me.Controls.Add(Me.R請求書)
        Me.Controls.Add(Me.R未入金)
        Me.Controls.Add(Me.R当月)
        Me.Controls.Add(Me.請求書印刷)
        Me.Controls.Add(Me.当月入金印刷)
        Me.Controls.Add(Me.Dgv営業管理)
        Me.Controls.Add(Me.終了)
        Me.Name = "総務入金印刷"
        Me.Text = "総務入金"
        CType(Me.Dgv営業管理, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents 当月入金印刷 As System.Windows.Forms.Button
    Friend WithEvents Dgv営業管理 As System.Windows.Forms.DataGridView
    Friend WithEvents 終了 As System.Windows.Forms.Button
    Friend WithEvents PrintDocument1 As System.Drawing.Printing.PrintDocument
    Friend WithEvents PrintPreviewDialog1 As System.Windows.Forms.PrintPreviewDialog
    Friend WithEvents PageSetupDialog1 As System.Windows.Forms.PageSetupDialog
    Friend WithEvents 請求書印刷 As System.Windows.Forms.Button
    Friend WithEvents R当月 As System.Windows.Forms.RadioButton
    Friend WithEvents R未入金 As System.Windows.Forms.RadioButton
    Friend WithEvents R請求書 As System.Windows.Forms.RadioButton
    Friend WithEvents R全 As System.Windows.Forms.RadioButton
    Friend WithEvents MonthCalendar1 As System.Windows.Forms.MonthCalendar
End Class
