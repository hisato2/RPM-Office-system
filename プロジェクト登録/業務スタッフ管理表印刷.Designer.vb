<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class 業務スタッフ管理表印刷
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
        Me.Dgv発注表 = New System.Windows.Forms.DataGridView
        Me.DTP開始日 = New System.Windows.Forms.DateTimePicker
        Me.Label1 = New System.Windows.Forms.Label
        Me.印刷 = New System.Windows.Forms.Button
        Me.B再表示 = New System.Windows.Forms.Button
        CType(Me.Dgv発注表, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        '終了
        '
        Me.終了.Location = New System.Drawing.Point(922, 9)
        Me.終了.Name = "終了"
        Me.終了.Size = New System.Drawing.Size(74, 60)
        Me.終了.TabIndex = 188
        Me.終了.Text = "終了"
        Me.終了.UseVisualStyleBackColor = True
        '
        'Dgv発注表
        '
        Me.Dgv発注表.AllowUserToAddRows = False
        Me.Dgv発注表.AllowUserToDeleteRows = False
        Me.Dgv発注表.AllowUserToResizeColumns = False
        Me.Dgv発注表.AllowUserToResizeRows = False
        Me.Dgv発注表.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Dgv発注表.Location = New System.Drawing.Point(12, 75)
        Me.Dgv発注表.Name = "Dgv発注表"
        Me.Dgv発注表.ReadOnly = True
        Me.Dgv発注表.RowTemplate.Height = 21
        Me.Dgv発注表.Size = New System.Drawing.Size(988, 565)
        Me.Dgv発注表.TabIndex = 213
        '
        'DTP開始日
        '
        Me.DTP開始日.Location = New System.Drawing.Point(457, 43)
        Me.DTP開始日.Name = "DTP開始日"
        Me.DTP開始日.Size = New System.Drawing.Size(144, 19)
        Me.DTP開始日.TabIndex = 215
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(387, 21)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(221, 12)
        Me.Label1.TabIndex = 216
        Me.Label1.Text = "印刷表示月指定（この月から６ヵ月間を表示）"
        '
        '印刷
        '
        Me.印刷.Location = New System.Drawing.Point(780, 9)
        Me.印刷.Name = "印刷"
        Me.印刷.Size = New System.Drawing.Size(74, 60)
        Me.印刷.TabIndex = 219
        Me.印刷.Text = "印刷"
        Me.印刷.UseVisualStyleBackColor = True
        '
        'B再表示
        '
        Me.B再表示.Location = New System.Drawing.Point(614, 9)
        Me.B再表示.Name = "B再表示"
        Me.B再表示.Size = New System.Drawing.Size(74, 60)
        Me.B再表示.TabIndex = 220
        Me.B再表示.Text = "再表示"
        Me.B再表示.UseVisualStyleBackColor = True
        '
        '業務スタッフ管理表印刷
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1008, 731)
        Me.Controls.Add(Me.B再表示)
        Me.Controls.Add(Me.印刷)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.DTP開始日)
        Me.Controls.Add(Me.Dgv発注表)
        Me.Controls.Add(Me.終了)
        Me.Name = "業務スタッフ管理表印刷"
        Me.Text = "プロトコール番号順"
        CType(Me.Dgv発注表, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents 終了 As System.Windows.Forms.Button
    Friend WithEvents Dgv発注表 As System.Windows.Forms.DataGridView
    Friend WithEvents DTP開始日 As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents 印刷 As System.Windows.Forms.Button
    Friend WithEvents B再表示 As System.Windows.Forms.Button
End Class
