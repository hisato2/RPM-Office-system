<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class 営業登録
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(営業登録))
        Me.Dgv営業管理 = New System.Windows.Forms.DataGridView
        Me.終了 = New System.Windows.Forms.Button
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument
        Me.PrintPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog
        Me.新規顧客登録 = New System.Windows.Forms.Button
        Me.登録 = New System.Windows.Forms.Button
        Me.Label1 = New System.Windows.Forms.Label
        Me.RadioButton1 = New System.Windows.Forms.RadioButton
        Me.RadioButton2 = New System.Windows.Forms.RadioButton
        Me.Button1 = New System.Windows.Forms.Button
        Me.仮登録 = New System.Windows.Forms.Button
        Me.Button2 = New System.Windows.Forms.Button
        Me.RadioButton3 = New System.Windows.Forms.RadioButton
        CType(Me.Dgv営業管理, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Dgv営業管理
        '
        Me.Dgv営業管理.AllowUserToAddRows = False
        Me.Dgv営業管理.AllowUserToDeleteRows = False
        Me.Dgv営業管理.AllowUserToResizeRows = False
        Me.Dgv営業管理.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.Dgv営業管理.Location = New System.Drawing.Point(19, 86)
        Me.Dgv営業管理.Name = "Dgv営業管理"
        Me.Dgv営業管理.RowTemplate.Height = 21
        Me.Dgv営業管理.Size = New System.Drawing.Size(968, 575)
        Me.Dgv営業管理.TabIndex = 0
        '
        '終了
        '
        Me.終了.Location = New System.Drawing.Point(913, 17)
        Me.終了.Name = "終了"
        Me.終了.Size = New System.Drawing.Size(74, 47)
        Me.終了.TabIndex = 13
        Me.終了.Text = "終了"
        Me.終了.UseVisualStyleBackColor = True
        '
        'PrintPreviewDialog1
        '
        Me.PrintPreviewDialog1.AutoScrollMargin = New System.Drawing.Size(0, 0)
        Me.PrintPreviewDialog1.AutoScrollMinSize = New System.Drawing.Size(0, 0)
        Me.PrintPreviewDialog1.ClientSize = New System.Drawing.Size(400, 300)
        Me.PrintPreviewDialog1.Enabled = True
        Me.PrintPreviewDialog1.Icon = CType(resources.GetObject("PrintPreviewDialog1.Icon"), System.Drawing.Icon)
        Me.PrintPreviewDialog1.Name = "PrintPreviewDialog1"
        Me.PrintPreviewDialog1.Visible = False
        '
        '新規顧客登録
        '
        Me.新規顧客登録.Location = New System.Drawing.Point(289, 20)
        Me.新規顧客登録.Name = "新規顧客登録"
        Me.新規顧客登録.Size = New System.Drawing.Size(124, 47)
        Me.新規顧客登録.TabIndex = 58
        Me.新規顧客登録.Text = "新規顧客登録"
        Me.新規顧客登録.UseVisualStyleBackColor = True
        '
        '登録
        '
        Me.登録.Location = New System.Drawing.Point(19, 20)
        Me.登録.Name = "登録"
        Me.登録.Size = New System.Drawing.Size(81, 47)
        Me.登録.TabIndex = 61
        Me.登録.Text = "登録"
        Me.登録.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1.Location = New System.Drawing.Point(430, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(236, 13)
        Me.Label1.TabIndex = 63
        Me.Label1.Text = "新規顧客の場合には先に登録しておきます。"
        '
        'RadioButton1
        '
        Me.RadioButton1.AutoSize = True
        Me.RadioButton1.Checked = True
        Me.RadioButton1.Location = New System.Drawing.Point(433, 51)
        Me.RadioButton1.Name = "RadioButton1"
        Me.RadioButton1.Size = New System.Drawing.Size(122, 16)
        Me.RadioButton1.TabIndex = 64
        Me.RadioButton1.TabStop = True
        Me.RadioButton1.Text = "プロジェクト番号表示"
        Me.RadioButton1.UseVisualStyleBackColor = True
        '
        'RadioButton2
        '
        Me.RadioButton2.AutoSize = True
        Me.RadioButton2.Location = New System.Drawing.Point(707, 51)
        Me.RadioButton2.Name = "RadioButton2"
        Me.RadioButton2.Size = New System.Drawing.Size(83, 16)
        Me.RadioButton2.TabIndex = 65
        Me.RadioButton2.Text = "全情報表示"
        Me.RadioButton2.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(186, 20)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(87, 47)
        Me.Button1.TabIndex = 66
        Me.Button1.Text = "仮→本登録"
        Me.Button1.UseVisualStyleBackColor = True
        '
        '仮登録
        '
        Me.仮登録.Location = New System.Drawing.Point(106, 20)
        Me.仮登録.Name = "仮登録"
        Me.仮登録.Size = New System.Drawing.Size(74, 47)
        Me.仮登録.TabIndex = 67
        Me.仮登録.Text = "仮登録"
        Me.仮登録.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(827, 19)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(75, 44)
        Me.Button2.TabIndex = 68
        Me.Button2.Text = "修正同期"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'RadioButton3
        '
        Me.RadioButton3.AutoSize = True
        Me.RadioButton3.Location = New System.Drawing.Point(572, 51)
        Me.RadioButton3.Name = "RadioButton3"
        Me.RadioButton3.Size = New System.Drawing.Size(107, 16)
        Me.RadioButton3.TabIndex = 69
        Me.RadioButton3.Text = "見積書番号表示"
        Me.RadioButton3.UseVisualStyleBackColor = True
        '
        '営業登録
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1008, 673)
        Me.ControlBox = False
        Me.Controls.Add(Me.RadioButton3)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.仮登録)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.RadioButton2)
        Me.Controls.Add(Me.RadioButton1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.登録)
        Me.Controls.Add(Me.新規顧客登録)
        Me.Controls.Add(Me.終了)
        Me.Controls.Add(Me.Dgv営業管理)
        Me.Name = "営業登録"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "プロジェクト登録"
        CType(Me.Dgv営業管理, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Dgv営業管理 As System.Windows.Forms.DataGridView
    Friend WithEvents 終了 As System.Windows.Forms.Button
    Friend WithEvents PrintDocument1 As System.Drawing.Printing.PrintDocument
    Friend WithEvents PrintPreviewDialog1 As System.Windows.Forms.PrintPreviewDialog
    Friend WithEvents 新規顧客登録 As System.Windows.Forms.Button
    Friend WithEvents 登録 As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents RadioButton1 As System.Windows.Forms.RadioButton
    Friend WithEvents RadioButton2 As System.Windows.Forms.RadioButton
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents 仮登録 As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents RadioButton3 As System.Windows.Forms.RadioButton
End Class
