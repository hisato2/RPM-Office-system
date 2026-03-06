<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class 営業受注登録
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
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.終了 = New System.Windows.Forms.Button
        Me.Dgv営業管理 = New System.Windows.Forms.DataGridView
        Me.MonthCalendar1 = New System.Windows.Forms.MonthCalendar
        Me.L顧客名 = New System.Windows.Forms.Label
        Me.Lプロジェクト名 = New System.Windows.Forms.Label
        Me.CBプロジェクト番号 = New System.Windows.Forms.ComboBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label8 = New System.Windows.Forms.Label
        Me.Dgv営業管理1 = New System.Windows.Forms.DataGridView
        CType(Me.Dgv営業管理, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Dgv営業管理1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        '終了
        '
        Me.終了.Location = New System.Drawing.Point(922, 14)
        Me.終了.Name = "終了"
        Me.終了.Size = New System.Drawing.Size(74, 60)
        Me.終了.TabIndex = 53
        Me.終了.Text = "終了"
        Me.終了.UseVisualStyleBackColor = True
        '
        'Dgv営業管理
        '
        Me.Dgv営業管理.AllowUserToAddRows = False
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Red
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Yellow
        Me.Dgv営業管理.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.Dgv営業管理.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("MS UI Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Red
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Yellow
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.Dgv営業管理.DefaultCellStyle = DataGridViewCellStyle2
        Me.Dgv営業管理.Location = New System.Drawing.Point(12, 260)
        Me.Dgv営業管理.Name = "Dgv営業管理"
        Me.Dgv営業管理.RowTemplate.Height = 21
        Me.Dgv営業管理.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.Dgv営業管理.Size = New System.Drawing.Size(984, 176)
        Me.Dgv営業管理.TabIndex = 103
        '
        'MonthCalendar1
        '
        Me.MonthCalendar1.Location = New System.Drawing.Point(14, 447)
        Me.MonthCalendar1.Name = "MonthCalendar1"
        Me.MonthCalendar1.TabIndex = 104
        '
        'L顧客名
        '
        Me.L顧客名.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.L顧客名.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.L顧客名.Location = New System.Drawing.Point(100, 47)
        Me.L顧客名.Name = "L顧客名"
        Me.L顧客名.Size = New System.Drawing.Size(340, 18)
        Me.L顧客名.TabIndex = 126
        Me.L顧客名.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Lプロジェクト名
        '
        Me.Lプロジェクト名.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Lプロジェクト名.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Lプロジェクト名.Location = New System.Drawing.Point(99, 27)
        Me.Lプロジェクト名.Name = "Lプロジェクト名"
        Me.Lプロジェクト名.Size = New System.Drawing.Size(340, 18)
        Me.Lプロジェクト名.TabIndex = 125
        Me.Lプロジェクト名.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'CBプロジェクト番号
        '
        Me.CBプロジェクト番号.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.CBプロジェクト番号.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.CBプロジェクト番号.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.CBプロジェクト番号.FormattingEnabled = True
        Me.CBプロジェクト番号.Location = New System.Drawing.Point(100, 5)
        Me.CBプロジェクト番号.Name = "CBプロジェクト番号"
        Me.CBプロジェクト番号.Size = New System.Drawing.Size(210, 21)
        Me.CBプロジェクト番号.TabIndex = 124
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(12, 50)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(41, 12)
        Me.Label6.TabIndex = 123
        Me.Label6.Text = "顧客名"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 29)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(68, 12)
        Me.Label1.TabIndex = 122
        Me.Label1.Text = "プロジェクト名"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(12, 9)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(80, 12)
        Me.Label8.TabIndex = 121
        Me.Label8.Text = "プロジェクト番号"
        '
        'Dgv営業管理1
        '
        Me.Dgv営業管理1.AllowUserToAddRows = False
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.Red
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Yellow
        Me.Dgv営業管理1.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle3
        Me.Dgv営業管理1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle4.Font = New System.Drawing.Font("MS UI Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.Red
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Yellow
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.Dgv営業管理1.DefaultCellStyle = DataGridViewCellStyle4
        Me.Dgv営業管理1.Location = New System.Drawing.Point(12, 80)
        Me.Dgv営業管理1.Name = "Dgv営業管理1"
        Me.Dgv営業管理1.RowTemplate.Height = 21
        Me.Dgv営業管理1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.Dgv営業管理1.Size = New System.Drawing.Size(984, 176)
        Me.Dgv営業管理1.TabIndex = 127
        '
        '営業受注登録
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1008, 731)
        Me.ControlBox = False
        Me.Controls.Add(Me.Dgv営業管理1)
        Me.Controls.Add(Me.L顧客名)
        Me.Controls.Add(Me.Lプロジェクト名)
        Me.Controls.Add(Me.CBプロジェクト番号)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.MonthCalendar1)
        Me.Controls.Add(Me.Dgv営業管理)
        Me.Controls.Add(Me.終了)
        Me.Name = "営業受注登録"
        Me.Text = "営業受注登録"
        CType(Me.Dgv営業管理, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Dgv営業管理1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents 終了 As System.Windows.Forms.Button
    Friend WithEvents Dgv営業管理 As System.Windows.Forms.DataGridView
    Friend WithEvents MonthCalendar1 As System.Windows.Forms.MonthCalendar
    Friend WithEvents L顧客名 As System.Windows.Forms.Label
    Friend WithEvents Lプロジェクト名 As System.Windows.Forms.Label
    Friend WithEvents CBプロジェクト番号 As System.Windows.Forms.ComboBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Dgv営業管理1 As System.Windows.Forms.DataGridView
End Class
