<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class 営業見積書作成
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
        Me.新規見積書作成 = New System.Windows.Forms.Button
        Me.終了 = New System.Windows.Forms.Button
        Me.Dgv見積明細 = New System.Windows.Forms.DataGridView
        Me.Dgv営業管理 = New System.Windows.Forms.DataGridView
        Me.見積書印刷 = New System.Windows.Forms.Button
        Me.CBプロジェクト番号 = New System.Windows.Forms.ComboBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label8 = New System.Windows.Forms.Label
        Me.Lプロジェクト名 = New System.Windows.Forms.Label
        Me.L顧客名 = New System.Windows.Forms.Label
        Me.RT備考 = New System.Windows.Forms.RichTextBox
        Me.見積書印刷消費税込 = New System.Windows.Forms.Button
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        CType(Me.Dgv見積明細, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Dgv営業管理, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        '新規見積書作成
        '
        Me.新規見積書作成.Location = New System.Drawing.Point(684, 18)
        Me.新規見積書作成.Name = "新規見積書作成"
        Me.新規見積書作成.Size = New System.Drawing.Size(124, 54)
        Me.新規見積書作成.TabIndex = 72
        Me.新規見積書作成.Text = "新規見積書作成"
        Me.新規見積書作成.UseVisualStyleBackColor = True
        '
        '終了
        '
        Me.終了.Location = New System.Drawing.Point(914, 18)
        Me.終了.Name = "終了"
        Me.終了.Size = New System.Drawing.Size(74, 60)
        Me.終了.TabIndex = 67
        Me.終了.Text = "終了"
        Me.終了.UseVisualStyleBackColor = True
        '
        'Dgv見積明細
        '
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Red
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Yellow
        Me.Dgv見積明細.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.Dgv見積明細.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Dgv見積明細.Location = New System.Drawing.Point(20, 16)
        Me.Dgv見積明細.Name = "Dgv見積明細"
        Me.Dgv見積明細.RowTemplate.Height = 21
        Me.Dgv見積明細.Size = New System.Drawing.Size(774, 248)
        Me.Dgv見積明細.TabIndex = 63
        '
        'Dgv営業管理
        '
        Me.Dgv営業管理.AllowUserToAddRows = False
        Me.Dgv営業管理.AllowUserToDeleteRows = False
        Me.Dgv営業管理.AllowUserToResizeColumns = False
        Me.Dgv営業管理.AllowUserToResizeRows = False
        Me.Dgv営業管理.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Dgv営業管理.Location = New System.Drawing.Point(34, 90)
        Me.Dgv営業管理.Name = "Dgv営業管理"
        Me.Dgv営業管理.RowTemplate.Height = 21
        Me.Dgv営業管理.Size = New System.Drawing.Size(774, 205)
        Me.Dgv営業管理.TabIndex = 80
        '
        '見積書印刷
        '
        Me.見積書印刷.Location = New System.Drawing.Point(823, 41)
        Me.見積書印刷.Name = "見積書印刷"
        Me.見積書印刷.Size = New System.Drawing.Size(125, 54)
        Me.見積書印刷.TabIndex = 73
        Me.見積書印刷.Text = "消費税なし"
        Me.見積書印刷.UseVisualStyleBackColor = True
        '
        'CBプロジェクト番号
        '
        Me.CBプロジェクト番号.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.CBプロジェクト番号.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.CBプロジェクト番号.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.CBプロジェクト番号.FormattingEnabled = True
        Me.CBプロジェクト番号.Location = New System.Drawing.Point(103, 12)
        Me.CBプロジェクト番号.Name = "CBプロジェクト番号"
        Me.CBプロジェクト番号.Size = New System.Drawing.Size(210, 21)
        Me.CBプロジェクト番号.TabIndex = 118
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(15, 57)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(41, 12)
        Me.Label6.TabIndex = 115
        Me.Label6.Text = "顧客名"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(15, 36)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(68, 12)
        Me.Label1.TabIndex = 114
        Me.Label1.Text = "プロジェクト名"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(15, 16)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(80, 12)
        Me.Label8.TabIndex = 113
        Me.Label8.Text = "プロジェクト番号"
        '
        'Lプロジェクト名
        '
        Me.Lプロジェクト名.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Lプロジェクト名.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Lプロジェクト名.Location = New System.Drawing.Point(102, 34)
        Me.Lプロジェクト名.Name = "Lプロジェクト名"
        Me.Lプロジェクト名.Size = New System.Drawing.Size(340, 18)
        Me.Lプロジェクト名.TabIndex = 119
        Me.Lプロジェクト名.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'L顧客名
        '
        Me.L顧客名.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.L顧客名.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.L顧客名.Location = New System.Drawing.Point(103, 54)
        Me.L顧客名.Name = "L顧客名"
        Me.L顧客名.Size = New System.Drawing.Size(340, 18)
        Me.L顧客名.TabIndex = 120
        Me.L顧客名.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'RT備考
        '
        Me.RT備考.BackColor = System.Drawing.Color.White
        Me.RT備考.Location = New System.Drawing.Point(20, 264)
        Me.RT備考.Name = "RT備考"
        Me.RT備考.Size = New System.Drawing.Size(774, 66)
        Me.RT備考.TabIndex = 121
        Me.RT備考.Text = ""
        '
        '見積書印刷消費税込
        '
        Me.見積書印刷消費税込.Location = New System.Drawing.Point(823, 105)
        Me.見積書印刷消費税込.Name = "見積書印刷消費税込"
        Me.見積書印刷消費税込.Size = New System.Drawing.Size(125, 54)
        Me.見積書印刷消費税込.TabIndex = 122
        Me.見積書印刷消費税込.Text = "消費税込"
        Me.見積書印刷消費税込.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Gray
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.RT備考)
        Me.Panel1.Controls.Add(Me.見積書印刷)
        Me.Panel1.Controls.Add(Me.見積書印刷消費税込)
        Me.Panel1.Controls.Add(Me.Dgv見積明細)
        Me.Panel1.Location = New System.Drawing.Point(12, 302)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(976, 356)
        Me.Panel1.TabIndex = 123
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.ForeColor = System.Drawing.Color.Yellow
        Me.Label2.Location = New System.Drawing.Point(851, 16)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(65, 12)
        Me.Label2.TabIndex = 123
        Me.Label2.Text = "見積書印刷"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(449, 74)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(359, 12)
        Me.Label3.TabIndex = 124
        Me.Label3.Text = "見積書題名が入っていない時には「新規見積書作成」をクリックしてください。"
        '
        '営業見積書作成
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1008, 731)
        Me.ControlBox = False
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.L顧客名)
        Me.Controls.Add(Me.Lプロジェクト名)
        Me.Controls.Add(Me.CBプロジェクト番号)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Dgv営業管理)
        Me.Controls.Add(Me.新規見積書作成)
        Me.Controls.Add(Me.終了)
        Me.Name = "営業見積書作成"
        Me.Text = "見積書作成"
        CType(Me.Dgv見積明細, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Dgv営業管理, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents 新規見積書作成 As System.Windows.Forms.Button
    Friend WithEvents 終了 As System.Windows.Forms.Button
    Friend WithEvents Dgv見積明細 As System.Windows.Forms.DataGridView
    Friend WithEvents Dgv営業管理 As System.Windows.Forms.DataGridView
    Friend WithEvents 見積書印刷 As System.Windows.Forms.Button
    Friend WithEvents CBプロジェクト番号 As System.Windows.Forms.ComboBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Lプロジェクト名 As System.Windows.Forms.Label
    Friend WithEvents L顧客名 As System.Windows.Forms.Label
    Friend WithEvents RT備考 As System.Windows.Forms.RichTextBox
    Friend WithEvents 見積書印刷消費税込 As System.Windows.Forms.Button
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
End Class
