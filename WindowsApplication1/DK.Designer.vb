<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class F_DangNhap
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(F_DangNhap))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TxtMatkhau = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.TxtSDT = New System.Windows.Forms.TextBox()
        Me.Bt_DangNhap = New System.Windows.Forms.Button()
        Me.Bt_Thoat = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.White
        Me.Label1.Font = New System.Drawing.Font("Cambria", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Salmon
        Me.Label1.Location = New System.Drawing.Point(45, 104)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(155, 28)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Số điện thoại"
        '
        'TxtMatkhau
        '
        Me.TxtMatkhau.Font = New System.Drawing.Font("Cambria", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtMatkhau.Location = New System.Drawing.Point(233, 173)
        Me.TxtMatkhau.Name = "TxtMatkhau"
        Me.TxtMatkhau.Size = New System.Drawing.Size(297, 34)
        Me.TxtMatkhau.TabIndex = 5
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.White
        Me.Label3.Font = New System.Drawing.Font("Cambria", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Salmon
        Me.Label3.Location = New System.Drawing.Point(45, 173)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(114, 28)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Mật khẩu"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Cambria", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Salmon
        Me.Label4.Location = New System.Drawing.Point(45, 227)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(0, 28)
        Me.Label4.TabIndex = 8
        '
        'TxtSDT
        '
        Me.TxtSDT.Font = New System.Drawing.Font("Cambria", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtSDT.Location = New System.Drawing.Point(233, 101)
        Me.TxtSDT.Name = "TxtSDT"
        Me.TxtSDT.Size = New System.Drawing.Size(297, 34)
        Me.TxtSDT.TabIndex = 7
        '
        'Bt_DangNhap
        '
        Me.Bt_DangNhap.BackColor = System.Drawing.Color.LightCoral
        Me.Bt_DangNhap.Font = New System.Drawing.Font("Cambria", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Bt_DangNhap.ForeColor = System.Drawing.Color.MistyRose
        Me.Bt_DangNhap.Location = New System.Drawing.Point(143, 273)
        Me.Bt_DangNhap.Name = "Bt_DangNhap"
        Me.Bt_DangNhap.Size = New System.Drawing.Size(162, 65)
        Me.Bt_DangNhap.TabIndex = 10
        Me.Bt_DangNhap.Text = "Đăng nhập"
        Me.Bt_DangNhap.UseVisualStyleBackColor = False
        '
        'Bt_Thoat
        '
        Me.Bt_Thoat.BackColor = System.Drawing.Color.LightCoral
        Me.Bt_Thoat.Font = New System.Drawing.Font("Cambria", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Bt_Thoat.ForeColor = System.Drawing.Color.MistyRose
        Me.Bt_Thoat.Location = New System.Drawing.Point(400, 273)
        Me.Bt_Thoat.Name = "Bt_Thoat"
        Me.Bt_Thoat.Size = New System.Drawing.Size(156, 65)
        Me.Bt_Thoat.TabIndex = 11
        Me.Bt_Thoat.Text = "Thoát"
        Me.Bt_Thoat.UseVisualStyleBackColor = False
        '
        'F_DangNhap
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.ClientSize = New System.Drawing.Size(728, 414)
        Me.Controls.Add(Me.Bt_Thoat)
        Me.Controls.Add(Me.Bt_DangNhap)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.TxtSDT)
        Me.Controls.Add(Me.TxtMatkhau)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "F_DangNhap"
        Me.Text = "Đăng nhập"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents TxtMatkhau As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents TxtSDT As TextBox
    Friend WithEvents Bt_DangNhap As Button
    Friend WithEvents Bt_Thoat As Button
End Class
