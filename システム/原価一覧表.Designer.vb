<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class 原価一覧表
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
        Me.ProgressBar1 = New System.Windows.Forms.ProgressBar()
        Me.L対象月 = New System.Windows.Forms.Label()
        Me.DTP1 = New System.Windows.Forms.DateTimePicker()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.キャンセル = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'ProgressBar1
        '
        Me.ProgressBar1.Location = New System.Drawing.Point(43, 66)
        Me.ProgressBar1.Name = "ProgressBar1"
        Me.ProgressBar1.Size = New System.Drawing.Size(337, 27)
        Me.ProgressBar1.TabIndex = 1
        '
        'L対象月
        '
        Me.L対象月.AutoSize = True
        Me.L対象月.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.L対象月.Location = New System.Drawing.Point(88, 17)
        Me.L対象月.Name = "L対象月"
        Me.L対象月.Size = New System.Drawing.Size(63, 13)
        Me.L対象月.TabIndex = 120
        Me.L対象月.Text = "2010/11"
        '
        'DTP1
        '
        Me.DTP1.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DTP1.Location = New System.Drawing.Point(40, 34)
        Me.DTP1.Name = "DTP1"
        Me.DTP1.Size = New System.Drawing.Size(129, 19)
        Me.DTP1.TabIndex = 119
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1.Location = New System.Drawing.Point(40, 18)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(49, 13)
        Me.Label1.TabIndex = 118
        Me.Label1.Text = "対象月"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(186, 27)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(93, 26)
        Me.Button1.TabIndex = 121
        Me.Button1.Text = "印刷"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'キャンセル
        '
        Me.キャンセル.Location = New System.Drawing.Point(287, 27)
        Me.キャンセル.Name = "キャンセル"
        Me.キャンセル.Size = New System.Drawing.Size(93, 26)
        Me.キャンセル.TabIndex = 122
        Me.キャンセル.Text = "キャンセル"
        Me.キャンセル.UseVisualStyleBackColor = True
        '
        '原価一覧表
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(411, 105)
        Me.ControlBox = False
        Me.Controls.Add(Me.キャンセル)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.L対象月)
        Me.Controls.Add(Me.DTP1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ProgressBar1)
        Me.Name = "原価一覧表"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "原価一覧表"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ProgressBar1 As System.Windows.Forms.ProgressBar
    Friend WithEvents L対象月 As Label
    Friend WithEvents DTP1 As DateTimePicker
    Friend WithEvents Label1 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents キャンセル As Button
End Class
