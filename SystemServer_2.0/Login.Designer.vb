<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Login
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Login))
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.loginpanel = New System.Windows.Forms.Panel()
        Me.reconnectlink = New System.Windows.Forms.LinkLabel()
        Me.loginbtn = New System.Windows.Forms.Button()
        Me.closebtn = New Bunifu.Framework.UI.BunifuImageButton()
        Me.msg = New System.Windows.Forms.Label()
        Me.usernametxt = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.passwordtxt = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.dvlogin = New System.Windows.Forms.DataGridView()
        Me.connectiontester = New System.Windows.Forms.Timer(Me.components)
        Me.logintimer = New System.Windows.Forms.Timer(Me.components)
        Me.BunifuDragControl1 = New Bunifu.Framework.UI.BunifuDragControl(Me.components)
        Me.BunifuDragControl2 = New Bunifu.Framework.UI.BunifuDragControl(Me.components)
        Me.header = New System.Windows.Forms.Label()
        Me.BunifuDragControl3 = New Bunifu.Framework.UI.BunifuDragControl(Me.components)
        Me.BunifuSeparator1 = New Bunifu.Framework.UI.BunifuSeparator()
        Me.Label4 = New System.Windows.Forms.Label()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.loginpanel.SuspendLayout()
        CType(Me.closebtn, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dvlogin, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(27, 24)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(97, 135)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 14
        Me.PictureBox1.TabStop = False
        '
        'loginpanel
        '
        Me.loginpanel.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.loginpanel.Controls.Add(Me.reconnectlink)
        Me.loginpanel.Controls.Add(Me.loginbtn)
        Me.loginpanel.Controls.Add(Me.closebtn)
        Me.loginpanel.Controls.Add(Me.msg)
        Me.loginpanel.Controls.Add(Me.usernametxt)
        Me.loginpanel.Controls.Add(Me.Label1)
        Me.loginpanel.Controls.Add(Me.Label3)
        Me.loginpanel.Controls.Add(Me.passwordtxt)
        Me.loginpanel.Controls.Add(Me.Label2)
        Me.loginpanel.Controls.Add(Me.dvlogin)
        Me.loginpanel.Dock = System.Windows.Forms.DockStyle.Right
        Me.loginpanel.Location = New System.Drawing.Point(482, 0)
        Me.loginpanel.Name = "loginpanel"
        Me.loginpanel.Size = New System.Drawing.Size(265, 505)
        Me.loginpanel.TabIndex = 15
        '
        'reconnectlink
        '
        Me.reconnectlink.AutoSize = True
        Me.reconnectlink.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.reconnectlink.Location = New System.Drawing.Point(85, 418)
        Me.reconnectlink.Name = "reconnectlink"
        Me.reconnectlink.Size = New System.Drawing.Size(100, 16)
        Me.reconnectlink.TabIndex = 166
        Me.reconnectlink.TabStop = True
        Me.reconnectlink.Text = "Retry connection"
        Me.reconnectlink.Visible = False
        '
        'loginbtn
        '
        Me.loginbtn.BackColor = System.Drawing.Color.White
        Me.loginbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.loginbtn.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.loginbtn.Location = New System.Drawing.Point(148, 306)
        Me.loginbtn.Name = "loginbtn"
        Me.loginbtn.Size = New System.Drawing.Size(79, 32)
        Me.loginbtn.TabIndex = 165
        Me.loginbtn.Text = "Login"
        Me.loginbtn.UseVisualStyleBackColor = False
        '
        'closebtn
        '
        Me.closebtn.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.closebtn.Image = CType(resources.GetObject("closebtn.Image"), System.Drawing.Image)
        Me.closebtn.ImageActive = Nothing
        Me.closebtn.InitialImage = CType(resources.GetObject("closebtn.InitialImage"), System.Drawing.Image)
        Me.closebtn.Location = New System.Drawing.Point(222, 12)
        Me.closebtn.Name = "closebtn"
        Me.closebtn.Size = New System.Drawing.Size(31, 30)
        Me.closebtn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.closebtn.TabIndex = 164
        Me.closebtn.TabStop = False
        Me.closebtn.Zoom = 10
        '
        'msg
        '
        Me.msg.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.msg.ForeColor = System.Drawing.Color.White
        Me.msg.Location = New System.Drawing.Point(32, 349)
        Me.msg.Name = "msg"
        Me.msg.Size = New System.Drawing.Size(195, 65)
        Me.msg.TabIndex = 7
        '
        'usernametxt
        '
        Me.usernametxt.BackColor = System.Drawing.Color.White
        Me.usernametxt.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.usernametxt.ForeColor = System.Drawing.Color.Black
        Me.usernametxt.Location = New System.Drawing.Point(32, 217)
        Me.usernametxt.Name = "usernametxt"
        Me.usernametxt.Size = New System.Drawing.Size(195, 23)
        Me.usernametxt.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Century Gothic", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Gainsboro
        Me.Label1.Location = New System.Drawing.Point(14, 100)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(239, 68)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Welcome"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.White
        Me.Label3.Location = New System.Drawing.Point(31, 253)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(69, 17)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Password"
        '
        'passwordtxt
        '
        Me.passwordtxt.BackColor = System.Drawing.Color.White
        Me.passwordtxt.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.passwordtxt.ForeColor = System.Drawing.Color.Black
        Me.passwordtxt.Location = New System.Drawing.Point(32, 275)
        Me.passwordtxt.Name = "passwordtxt"
        Me.passwordtxt.PasswordChar = Global.Microsoft.VisualBasic.ChrW(9679)
        Me.passwordtxt.Size = New System.Drawing.Size(195, 23)
        Me.passwordtxt.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(31, 195)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(71, 17)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Username"
        '
        'dvlogin
        '
        Me.dvlogin.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dvlogin.Location = New System.Drawing.Point(52, 132)
        Me.dvlogin.Name = "dvlogin"
        Me.dvlogin.Size = New System.Drawing.Size(153, 36)
        Me.dvlogin.TabIndex = 16
        '
        'connectiontester
        '
        Me.connectiontester.Enabled = True
        Me.connectiontester.Interval = 300
        '
        'logintimer
        '
        Me.logintimer.Interval = 300
        '
        'BunifuDragControl1
        '
        Me.BunifuDragControl1.Fixed = True
        Me.BunifuDragControl1.Horizontal = True
        Me.BunifuDragControl1.TargetControl = Me.loginpanel
        Me.BunifuDragControl1.Vertical = True
        '
        'BunifuDragControl2
        '
        Me.BunifuDragControl2.Fixed = True
        Me.BunifuDragControl2.Horizontal = True
        Me.BunifuDragControl2.TargetControl = Me
        Me.BunifuDragControl2.Vertical = True
        '
        'header
        '
        Me.header.Font = New System.Drawing.Font("Corbel", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.header.ForeColor = System.Drawing.Color.White
        Me.header.Location = New System.Drawing.Point(130, 61)
        Me.header.Name = "header"
        Me.header.Size = New System.Drawing.Size(346, 57)
        Me.header.TabIndex = 167
        Me.header.Text = "PerX Internet Shop"
        Me.header.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'BunifuDragControl3
        '
        Me.BunifuDragControl3.Fixed = True
        Me.BunifuDragControl3.Horizontal = True
        Me.BunifuDragControl3.TargetControl = Me.header
        Me.BunifuDragControl3.Vertical = True
        '
        'BunifuSeparator1
        '
        Me.BunifuSeparator1.BackColor = System.Drawing.Color.Transparent
        Me.BunifuSeparator1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BunifuSeparator1.LineColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(105, Byte), Integer))
        Me.BunifuSeparator1.LineThickness = 1
        Me.BunifuSeparator1.Location = New System.Drawing.Point(118, 48)
        Me.BunifuSeparator1.Margin = New System.Windows.Forms.Padding(5)
        Me.BunifuSeparator1.Name = "BunifuSeparator1"
        Me.BunifuSeparator1.Size = New System.Drawing.Size(18, 87)
        Me.BunifuSeparator1.TabIndex = 168
        Me.BunifuSeparator1.Transparency = 255
        Me.BunifuSeparator1.Vertical = True
        '
        'Label4
        '
        Me.Label4.Font = New System.Drawing.Font("Corbel", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Gainsboro
        Me.Label4.Location = New System.Drawing.Point(135, 108)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(230, 29)
        Me.Label4.TabIndex = 169
        Me.Label4.Text = "System Cafe 2.0"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Login
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(747, 505)
        Me.ControlBox = False
        Me.Controls.Add(Me.header)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.BunifuSeparator1)
        Me.Controls.Add(Me.loginpanel)
        Me.Controls.Add(Me.PictureBox1)
        Me.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(5)
        Me.Name = "Login"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Login"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.loginpanel.ResumeLayout(False)
        Me.loginpanel.PerformLayout()
        CType(Me.closebtn, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dvlogin, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents loginpanel As Panel
    Friend WithEvents msg As Label
    Friend WithEvents usernametxt As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents passwordtxt As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents closebtn As Bunifu.Framework.UI.BunifuImageButton
    Friend WithEvents loginbtn As Button
    Friend WithEvents connectiontester As Timer
    Friend WithEvents reconnectlink As LinkLabel
    Friend WithEvents logintimer As Timer
    Friend WithEvents dvlogin As DataGridView
    Friend WithEvents BunifuDragControl1 As Bunifu.Framework.UI.BunifuDragControl
    Friend WithEvents BunifuDragControl2 As Bunifu.Framework.UI.BunifuDragControl
    Friend WithEvents header As Label
    Friend WithEvents BunifuDragControl3 As Bunifu.Framework.UI.BunifuDragControl
    Friend WithEvents BunifuSeparator1 As Bunifu.Framework.UI.BunifuSeparator
    Friend WithEvents Label4 As Label
End Class
