<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MST担当者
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
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.削除 = New System.Windows.Forms.Button
        Me.L_削除 = New System.Windows.Forms.Label
        Me.Dgv1 = New System.Windows.Forms.DataGridView
        Me.終了 = New System.Windows.Forms.Button
        Me.Button1 = New System.Windows.Forms.Button
        CType(Me.Dgv1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        '削除
        '
        Me.削除.Location = New System.Drawing.Point(14, 13)
        Me.削除.Name = "削除"
        Me.削除.Size = New System.Drawing.Size(74, 60)
        Me.削除.TabIndex = 62
        Me.削除.Text = "削除"
        Me.削除.UseVisualStyleBackColor = True
        '
        'L_削除
        '
        Me.L_削除.AutoSize = True
        Me.L_削除.Font = New System.Drawing.Font("MS UI Gothic", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.L_削除.ForeColor = System.Drawing.Color.Red
        Me.L_削除.Location = New System.Drawing.Point(94, 61)
        Me.L_削除.Name = "L_削除"
        Me.L_削除.Size = New System.Drawing.Size(229, 12)
        Me.L_削除.TabIndex = 61
        Me.L_削除.Text = "削除したい社員をダブルクリックしてください。"
        Me.L_削除.Visible = False
        '
        'Dgv1
        '
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Dgv1.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle3
        Me.Dgv1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Dgv1.Location = New System.Drawing.Point(14, 83)
        Me.Dgv1.Name = "Dgv1"
        Me.Dgv1.RowTemplate.Height = 21
        Me.Dgv1.Size = New System.Drawing.Size(982, 568)
        Me.Dgv1.TabIndex = 60
        '
        '終了
        '
        Me.終了.Location = New System.Drawing.Point(922, 12)
        Me.終了.Name = "終了"
        Me.終了.Size = New System.Drawing.Size(74, 60)
        Me.終了.TabIndex = 59
        Me.終了.Text = "終了"
        Me.終了.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(764, 12)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(152, 60)
        Me.Button1.TabIndex = 63
        Me.Button1.Text = "社員管理表印刷"
        Me.Button1.UseVisualStyleBackColor = True
        Me.Button1.Visible = False
        '
        'MST担当者
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1008, 731)
        Me.ControlBox = False
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.削除)
        Me.Controls.Add(Me.L_削除)
        Me.Controls.Add(Me.Dgv1)
        Me.Controls.Add(Me.終了)
        Me.Name = "MST担当者"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "社員管理"
        CType(Me.Dgv1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents 削除 As System.Windows.Forms.Button
    Friend WithEvents L_削除 As System.Windows.Forms.Label
    Friend WithEvents Dgv1 As System.Windows.Forms.DataGridView
    Friend WithEvents 終了 As System.Windows.Forms.Button
    Friend WithEvents Button1 As System.Windows.Forms.Button
End Class
