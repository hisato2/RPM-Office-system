<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class 総務支払印刷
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(総務支払印刷))
        Me.終了 = New System.Windows.Forms.Button
        Me.Dgv業務管理 = New System.Windows.Forms.DataGridView
        Me.当月支払印刷 = New System.Windows.Forms.Button
        Me.支払連絡書印刷 = New System.Windows.Forms.Button
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument
        Me.PrintPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog
        Me.PageSetupDialog1 = New System.Windows.Forms.PageSetupDialog
        Me.R未支払 = New System.Windows.Forms.RadioButton
        Me.R当月 = New System.Windows.Forms.RadioButton
        CType(Me.Dgv業務管理, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        '終了
        '
        Me.終了.Location = New System.Drawing.Point(922, 12)
        Me.終了.Name = "終了"
        Me.終了.Size = New System.Drawing.Size(74, 60)
        Me.終了.TabIndex = 54
        Me.終了.Text = "終了"
        Me.終了.UseVisualStyleBackColor = True
        '
        'Dgv業務管理
        '
        Me.Dgv業務管理.AllowUserToAddRows = False
        Me.Dgv業務管理.AllowUserToDeleteRows = False
        Me.Dgv業務管理.AllowUserToResizeColumns = False
        Me.Dgv業務管理.AllowUserToResizeRows = False
        Me.Dgv業務管理.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle1.Font = New System.Drawing.Font("MS UI Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Red
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Yellow
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.Dgv業務管理.DefaultCellStyle = DataGridViewCellStyle1
        Me.Dgv業務管理.Location = New System.Drawing.Point(14, 96)
        Me.Dgv業務管理.Name = "Dgv業務管理"
        Me.Dgv業務管理.RowTemplate.Height = 21
        Me.Dgv業務管理.Size = New System.Drawing.Size(984, 580)
        Me.Dgv業務管理.TabIndex = 92
        '
        '当月支払印刷
        '
        Me.当月支払印刷.Location = New System.Drawing.Point(787, 12)
        Me.当月支払印刷.Name = "当月支払印刷"
        Me.当月支払印刷.Size = New System.Drawing.Size(129, 60)
        Me.当月支払印刷.TabIndex = 93
        Me.当月支払印刷.Text = "当月支払書印刷"
        Me.当月支払印刷.UseVisualStyleBackColor = True
        '
        '支払連絡書印刷
        '
        Me.支払連絡書印刷.ForeColor = System.Drawing.Color.Black
        Me.支払連絡書印刷.Location = New System.Drawing.Point(618, 12)
        Me.支払連絡書印刷.Name = "支払連絡書印刷"
        Me.支払連絡書印刷.Size = New System.Drawing.Size(163, 60)
        Me.支払連絡書印刷.TabIndex = 94
        Me.支払連絡書印刷.Text = "スタッフ別支払連絡書発行"
        Me.支払連絡書印刷.UseVisualStyleBackColor = True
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
        'R未支払
        '
        Me.R未支払.AutoSize = True
        Me.R未支払.Location = New System.Drawing.Point(182, 74)
        Me.R未支払.Name = "R未支払"
        Me.R未支払.Size = New System.Drawing.Size(115, 16)
        Me.R未支払.TabIndex = 106
        Me.R未支払.Text = "未支払スタッフ一覧"
        Me.R未支払.UseVisualStyleBackColor = True
        '
        'R当月
        '
        Me.R当月.AutoSize = True
        Me.R当月.Checked = True
        Me.R当月.Location = New System.Drawing.Point(12, 74)
        Me.R当月.Name = "R当月"
        Me.R当月.Size = New System.Drawing.Size(127, 16)
        Me.R当月.TabIndex = 105
        Me.R当月.TabStop = True
        Me.R当月.Text = "当月支払スタッフ一覧"
        Me.R当月.UseVisualStyleBackColor = True
        '
        '総務支払印刷
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1008, 731)
        Me.ControlBox = False
        Me.Controls.Add(Me.R未支払)
        Me.Controls.Add(Me.R当月)
        Me.Controls.Add(Me.支払連絡書印刷)
        Me.Controls.Add(Me.当月支払印刷)
        Me.Controls.Add(Me.Dgv業務管理)
        Me.Controls.Add(Me.終了)
        Me.Name = "総務支払印刷"
        Me.Text = "支払印刷"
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
    Friend WithEvents R未支払 As System.Windows.Forms.RadioButton
    Friend WithEvents R当月 As System.Windows.Forms.RadioButton
End Class
