<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class InitialSettings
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(InitialSettings))
        Me.ip4 = New System.Windows.Forms.TextBox()
        Me.dbip = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.continuebtn = New System.Windows.Forms.Button()
        Me.prevbtn = New System.Windows.Forms.Button()
        Me.nextbtn = New System.Windows.Forms.Button()
        Me.set2 = New System.Windows.Forms.GroupBox()
        Me.openpath = New System.Windows.Forms.Button()
        Me.backuppath = New System.Windows.Forms.TextBox()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.defaultpass2 = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.defaultpass = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.defaultusername = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.initialbox = New System.Windows.Forms.GroupBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.set1 = New System.Windows.Forms.GroupBox()
        Me.LinkLabel1 = New System.Windows.Forms.LinkLabel()
        Me.consuccess1 = New System.Windows.Forms.Label()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.testconnectcheck = New System.Windows.Forms.PictureBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.ip3 = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ip2 = New System.Windows.Forms.TextBox()
        Me.ip1 = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.dbpass = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.dbusername = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.set3 = New System.Windows.Forms.GroupBox()
        Me.congrats = New System.Windows.Forms.Label()
        Me.dbpercent = New System.Windows.Forms.Label()
        Me.ProgressBar1 = New System.Windows.Forms.ProgressBar()
        Me.success = New System.Windows.Forms.Button()
        Me.dbcheck2 = New System.Windows.Forms.PictureBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.dbcheck1 = New System.Windows.Forms.PictureBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.dbmsg = New System.Windows.Forms.Label()
        Me.closebtn = New Bunifu.Framework.UI.BunifuImageButton()
        Me.msg = New System.Windows.Forms.Label()
        Me.Label32 = New System.Windows.Forms.Label()
        Me.Label33 = New System.Windows.Forms.Label()
        Me.Label34 = New System.Windows.Forms.Label()
        Me.ch1 = New System.Windows.Forms.PictureBox()
        Me.Label35 = New System.Windows.Forms.Label()
        Me.Label36 = New System.Windows.Forms.Label()
        Me.ch2 = New System.Windows.Forms.PictureBox()
        Me.Label37 = New System.Windows.Forms.Label()
        Me.ch3 = New System.Windows.Forms.PictureBox()
        Me.Label38 = New System.Windows.Forms.Label()
        Me.ch4 = New System.Windows.Forms.PictureBox()
        Me.tablescreator = New System.Windows.Forms.Timer(Me.components)
        Me.testconnection = New System.Windows.Forms.Timer(Me.components)
        Me.header = New System.Windows.Forms.Label()
        Me.FolderBrowserDialog1 = New System.Windows.Forms.FolderBrowserDialog()
        Me.dragger = New Bunifu.Framework.UI.BunifuDragControl(Me.components)
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.set2.SuspendLayout()
        Me.initialbox.SuspendLayout()
        Me.set1.SuspendLayout()
        CType(Me.testconnectcheck, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.set3.SuspendLayout()
        CType(Me.dbcheck2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dbcheck1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.closebtn, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ch1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ch2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ch3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ch4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ip4
        '
        Me.ip4.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ip4.Location = New System.Drawing.Point(228, 98)
        Me.ip4.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.ip4.MaxLength = 3
        Me.ip4.Name = "ip4"
        Me.ip4.Size = New System.Drawing.Size(52, 23)
        Me.ip4.TabIndex = 4
        Me.ip4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'dbip
        '
        Me.dbip.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dbip.Location = New System.Drawing.Point(233, 98)
        Me.dbip.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.dbip.Name = "dbip"
        Me.dbip.Size = New System.Drawing.Size(39, 23)
        Me.dbip.TabIndex = 10
        '
        'Label15
        '
        Me.Label15.BackColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(49, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label15.Font = New System.Drawing.Font("Century Gothic", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.Lime
        Me.Label15.Location = New System.Drawing.Point(18, 49)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(243, 82)
        Me.Label15.TabIndex = 15
        Me.Label15.Text = "System Cafe Server 2.0"
        Me.Label15.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(283, 50)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(90, 90)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 14
        Me.PictureBox1.TabStop = False
        '
        'Label21
        '
        Me.Label21.Font = New System.Drawing.Font("Century Gothic", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.ForeColor = System.Drawing.Color.White
        Me.Label21.Location = New System.Drawing.Point(30, 138)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(200, 40)
        Me.Label21.TabIndex = 12
        Me.Label21.Text = "Welcome!"
        Me.Label21.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'continuebtn
        '
        Me.continuebtn.BackColor = System.Drawing.SystemColors.Highlight
        Me.continuebtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.continuebtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.continuebtn.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.continuebtn.ForeColor = System.Drawing.Color.White
        Me.continuebtn.Location = New System.Drawing.Point(229, 375)
        Me.continuebtn.Name = "continuebtn"
        Me.continuebtn.Size = New System.Drawing.Size(349, 39)
        Me.continuebtn.TabIndex = 42
        Me.continuebtn.Text = "Let's Start"
        Me.continuebtn.UseVisualStyleBackColor = False
        '
        'prevbtn
        '
        Me.prevbtn.BackColor = System.Drawing.Color.Maroon
        Me.prevbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.prevbtn.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.prevbtn.Location = New System.Drawing.Point(205, 318)
        Me.prevbtn.Name = "prevbtn"
        Me.prevbtn.Size = New System.Drawing.Size(88, 39)
        Me.prevbtn.TabIndex = 36
        Me.prevbtn.Text = "< Back"
        Me.prevbtn.UseVisualStyleBackColor = False
        '
        'nextbtn
        '
        Me.nextbtn.BackColor = System.Drawing.Color.Maroon
        Me.nextbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.nextbtn.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nextbtn.Location = New System.Drawing.Point(297, 316)
        Me.nextbtn.Name = "nextbtn"
        Me.nextbtn.Size = New System.Drawing.Size(88, 39)
        Me.nextbtn.TabIndex = 31
        Me.nextbtn.Text = "Connect"
        Me.nextbtn.UseVisualStyleBackColor = False
        '
        'set2
        '
        Me.set2.Controls.Add(Me.openpath)
        Me.set2.Controls.Add(Me.backuppath)
        Me.set2.Controls.Add(Me.Label20)
        Me.set2.Controls.Add(Me.Button1)
        Me.set2.Controls.Add(Me.Label13)
        Me.set2.Controls.Add(Me.defaultpass2)
        Me.set2.Controls.Add(Me.Label10)
        Me.set2.Controls.Add(Me.prevbtn)
        Me.set2.Controls.Add(Me.defaultpass)
        Me.set2.Controls.Add(Me.Label7)
        Me.set2.Controls.Add(Me.defaultusername)
        Me.set2.Controls.Add(Me.Label8)
        Me.set2.Controls.Add(Me.Label11)
        Me.set2.Font = New System.Drawing.Font("Century Gothic", 12.0!)
        Me.set2.ForeColor = System.Drawing.Color.White
        Me.set2.Location = New System.Drawing.Point(212, 446)
        Me.set2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.set2.Name = "set2"
        Me.set2.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.set2.Size = New System.Drawing.Size(396, 372)
        Me.set2.TabIndex = 35
        Me.set2.TabStop = False
        Me.set2.Text = "System settings"
        '
        'openpath
        '
        Me.openpath.Location = New System.Drawing.Point(304, 261)
        Me.openpath.Name = "openpath"
        Me.openpath.Size = New System.Drawing.Size(42, 25)
        Me.openpath.TabIndex = 44
        Me.openpath.Text = "..."
        Me.openpath.UseVisualStyleBackColor = True
        '
        'backuppath
        '
        Me.backuppath.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.backuppath.Location = New System.Drawing.Point(38, 261)
        Me.backuppath.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.backuppath.Name = "backuppath"
        Me.backuppath.Size = New System.Drawing.Size(260, 23)
        Me.backuppath.TabIndex = 43
        '
        'Label20
        '
        Me.Label20.Font = New System.Drawing.Font("Century Gothic", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.ForeColor = System.Drawing.Color.White
        Me.Label20.Location = New System.Drawing.Point(34, 231)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(259, 26)
        Me.Label20.TabIndex = 42
        Me.Label20.Text = "Database back up location"
        Me.Label20.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.Maroon
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(298, 318)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(88, 39)
        Me.Button1.TabIndex = 41
        Me.Button1.Text = "Register"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'Label13
        '
        Me.Label13.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.White
        Me.Label13.Location = New System.Drawing.Point(31, 26)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(306, 28)
        Me.Label13.TabIndex = 28
        Me.Label13.Text = "Super User administrator account"
        Me.Label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'defaultpass2
        '
        Me.defaultpass2.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.defaultpass2.Location = New System.Drawing.Point(34, 204)
        Me.defaultpass2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.defaultpass2.Name = "defaultpass2"
        Me.defaultpass2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(9679)
        Me.defaultpass2.Size = New System.Drawing.Size(260, 23)
        Me.defaultpass2.TabIndex = 27
        '
        'Label10
        '
        Me.Label10.Font = New System.Drawing.Font("Century Gothic", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.White
        Me.Label10.Location = New System.Drawing.Point(30, 174)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(199, 26)
        Me.Label10.TabIndex = 26
        Me.Label10.Text = "Retype password"
        Me.Label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'defaultpass
        '
        Me.defaultpass.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.defaultpass.Location = New System.Drawing.Point(34, 147)
        Me.defaultpass.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.defaultpass.Name = "defaultpass"
        Me.defaultpass.PasswordChar = Global.Microsoft.VisualBasic.ChrW(9679)
        Me.defaultpass.Size = New System.Drawing.Size(260, 23)
        Me.defaultpass.TabIndex = 25
        '
        'Label7
        '
        Me.Label7.Font = New System.Drawing.Font("Century Gothic", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.White
        Me.Label7.Location = New System.Drawing.Point(30, 117)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(199, 26)
        Me.Label7.TabIndex = 24
        Me.Label7.Text = "Default password"
        Me.Label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'defaultusername
        '
        Me.defaultusername.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.defaultusername.Location = New System.Drawing.Point(34, 87)
        Me.defaultusername.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.defaultusername.Name = "defaultusername"
        Me.defaultusername.Size = New System.Drawing.Size(260, 23)
        Me.defaultusername.TabIndex = 23
        '
        'Label8
        '
        Me.Label8.Font = New System.Drawing.Font("Century Gothic", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.White
        Me.Label8.Location = New System.Drawing.Point(30, 61)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(199, 26)
        Me.Label8.TabIndex = 12
        Me.Label8.Text = "Default username"
        Me.Label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label11
        '
        Me.Label11.BackColor = System.Drawing.SystemColors.Highlight
        Me.Label11.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.White
        Me.Label11.Location = New System.Drawing.Point(0, 298)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(396, 74)
        Me.Label11.TabIndex = 37
        Me.Label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'initialbox
        '
        Me.initialbox.Controls.Add(Me.Label15)
        Me.initialbox.Controls.Add(Me.PictureBox1)
        Me.initialbox.Controls.Add(Me.Label12)
        Me.initialbox.Controls.Add(Me.Label21)
        Me.initialbox.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.initialbox.ForeColor = System.Drawing.Color.White
        Me.initialbox.Location = New System.Drawing.Point(210, 52)
        Me.initialbox.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.initialbox.Name = "initialbox"
        Me.initialbox.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.initialbox.Size = New System.Drawing.Size(396, 302)
        Me.initialbox.TabIndex = 40
        Me.initialbox.TabStop = False
        Me.initialbox.Text = "Welcome"
        '
        'Label12
        '
        Me.Label12.BackColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(49, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label12.Font = New System.Drawing.Font("Century Gothic", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.White
        Me.Label12.Location = New System.Drawing.Point(36, 178)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(349, 106)
        Me.Label12.TabIndex = 13
        Me.Label12.Text = "        We need to configure your software before we can start the system properl" &
    "y."
        Me.Label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'set1
        '
        Me.set1.Controls.Add(Me.LinkLabel1)
        Me.set1.Controls.Add(Me.consuccess1)
        Me.set1.Controls.Add(Me.Button2)
        Me.set1.Controls.Add(Me.testconnectcheck)
        Me.set1.Controls.Add(Me.Label9)
        Me.set1.Controls.Add(Me.Label3)
        Me.set1.Controls.Add(Me.ip3)
        Me.set1.Controls.Add(Me.nextbtn)
        Me.set1.Controls.Add(Me.Label1)
        Me.set1.Controls.Add(Me.ip2)
        Me.set1.Controls.Add(Me.ip1)
        Me.set1.Controls.Add(Me.Label2)
        Me.set1.Controls.Add(Me.Label6)
        Me.set1.Controls.Add(Me.dbpass)
        Me.set1.Controls.Add(Me.Label4)
        Me.set1.Controls.Add(Me.dbusername)
        Me.set1.Controls.Add(Me.Label5)
        Me.set1.Controls.Add(Me.ip4)
        Me.set1.Controls.Add(Me.dbip)
        Me.set1.Controls.Add(Me.Label14)
        Me.set1.Font = New System.Drawing.Font("Century Gothic", 12.0!)
        Me.set1.ForeColor = System.Drawing.Color.White
        Me.set1.Location = New System.Drawing.Point(646, 446)
        Me.set1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.set1.Name = "set1"
        Me.set1.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.set1.Size = New System.Drawing.Size(396, 372)
        Me.set1.TabIndex = 33
        Me.set1.TabStop = False
        Me.set1.Text = "Server Database"
        '
        'LinkLabel1
        '
        Me.LinkLabel1.AutoSize = True
        Me.LinkLabel1.LinkColor = System.Drawing.Color.White
        Me.LinkLabel1.Location = New System.Drawing.Point(293, 210)
        Me.LinkLabel1.Name = "LinkLabel1"
        Me.LinkLabel1.Size = New System.Drawing.Size(36, 21)
        Me.LinkLabel1.TabIndex = 46
        Me.LinkLabel1.TabStop = True
        Me.LinkLabel1.Text = "see"
        '
        'consuccess1
        '
        Me.consuccess1.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.consuccess1.ForeColor = System.Drawing.Color.Lime
        Me.consuccess1.Location = New System.Drawing.Point(29, 248)
        Me.consuccess1.Name = "consuccess1"
        Me.consuccess1.Size = New System.Drawing.Size(146, 26)
        Me.consuccess1.TabIndex = 45
        Me.consuccess1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.Color.Maroon
        Me.Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button2.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.Location = New System.Drawing.Point(204, 316)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(88, 39)
        Me.Button2.TabIndex = 43
        Me.Button2.Text = "< Back"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'testconnectcheck
        '
        Me.testconnectcheck.Image = CType(resources.GetObject("testconnectcheck.Image"), System.Drawing.Image)
        Me.testconnectcheck.Location = New System.Drawing.Point(181, 244)
        Me.testconnectcheck.Name = "testconnectcheck"
        Me.testconnectcheck.Size = New System.Drawing.Size(30, 30)
        Me.testconnectcheck.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.testconnectcheck.TabIndex = 28
        Me.testconnectcheck.TabStop = False
        Me.testconnectcheck.Visible = False
        '
        'Label9
        '
        Me.Label9.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.White
        Me.Label9.Location = New System.Drawing.Point(212, 103)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(15, 23)
        Me.Label9.TabIndex = 35
        Me.Label9.Text = "."
        Me.Label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label3
        '
        Me.Label3.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.White
        Me.Label3.Location = New System.Drawing.Point(145, 103)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(15, 23)
        Me.Label3.TabIndex = 33
        Me.Label3.Text = "."
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'ip3
        '
        Me.ip3.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ip3.Location = New System.Drawing.Point(161, 98)
        Me.ip3.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.ip3.MaxLength = 3
        Me.ip3.Name = "ip3"
        Me.ip3.Size = New System.Drawing.Size(50, 23)
        Me.ip3.TabIndex = 3
        Me.ip3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(77, 104)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(15, 23)
        Me.Label1.TabIndex = 31
        Me.Label1.Text = "."
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'ip2
        '
        Me.ip2.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ip2.Location = New System.Drawing.Point(94, 99)
        Me.ip2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.ip2.MaxLength = 3
        Me.ip2.Name = "ip2"
        Me.ip2.Size = New System.Drawing.Size(50, 23)
        Me.ip2.TabIndex = 2
        Me.ip2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'ip1
        '
        Me.ip1.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ip1.Location = New System.Drawing.Point(26, 98)
        Me.ip1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.ip1.MaxLength = 3
        Me.ip1.Name = "ip1"
        Me.ip1.Size = New System.Drawing.Size(50, 23)
        Me.ip1.TabIndex = 1
        Me.ip1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label2
        '
        Me.Label2.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(23, 26)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(347, 34)
        Me.Label2.TabIndex = 20
        Me.Label2.Text = "Login credential for configuring MSSQL server database"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label6
        '
        Me.Label6.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.White
        Me.Label6.Location = New System.Drawing.Point(23, 182)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(77, 26)
        Me.Label6.TabIndex = 16
        Me.Label6.Text = "Password"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'dbpass
        '
        Me.dbpass.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dbpass.Location = New System.Drawing.Point(26, 208)
        Me.dbpass.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.dbpass.Name = "dbpass"
        Me.dbpass.PasswordChar = Global.Microsoft.VisualBasic.ChrW(9679)
        Me.dbpass.Size = New System.Drawing.Size(260, 23)
        Me.dbpass.TabIndex = 6
        '
        'Label4
        '
        Me.Label4.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.White
        Me.Label4.Location = New System.Drawing.Point(23, 128)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(77, 26)
        Me.Label4.TabIndex = 14
        Me.Label4.Text = "Username"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'dbusername
        '
        Me.dbusername.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dbusername.Location = New System.Drawing.Point(26, 155)
        Me.dbusername.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.dbusername.Name = "dbusername"
        Me.dbusername.Size = New System.Drawing.Size(260, 23)
        Me.dbusername.TabIndex = 5
        '
        'Label5
        '
        Me.Label5.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.White
        Me.Label5.Location = New System.Drawing.Point(23, 71)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(87, 26)
        Me.Label5.TabIndex = 12
        Me.Label5.Text = "I.P. address"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label14
        '
        Me.Label14.BackColor = System.Drawing.SystemColors.Highlight
        Me.Label14.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.White
        Me.Label14.Location = New System.Drawing.Point(0, 298)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(396, 74)
        Me.Label14.TabIndex = 41
        Me.Label14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'set3
        '
        Me.set3.Controls.Add(Me.congrats)
        Me.set3.Controls.Add(Me.dbpercent)
        Me.set3.Controls.Add(Me.ProgressBar1)
        Me.set3.Controls.Add(Me.success)
        Me.set3.Controls.Add(Me.dbcheck2)
        Me.set3.Controls.Add(Me.Label18)
        Me.set3.Controls.Add(Me.dbcheck1)
        Me.set3.Controls.Add(Me.Label17)
        Me.set3.Controls.Add(Me.dbmsg)
        Me.set3.Font = New System.Drawing.Font("Century Gothic", 12.0!)
        Me.set3.ForeColor = System.Drawing.Color.White
        Me.set3.Location = New System.Drawing.Point(646, 49)
        Me.set3.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.set3.Name = "set3"
        Me.set3.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.set3.Size = New System.Drawing.Size(396, 372)
        Me.set3.TabIndex = 43
        Me.set3.TabStop = False
        '
        'congrats
        '
        Me.congrats.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.congrats.ForeColor = System.Drawing.Color.LawnGreen
        Me.congrats.Location = New System.Drawing.Point(28, 244)
        Me.congrats.Name = "congrats"
        Me.congrats.Size = New System.Drawing.Size(337, 58)
        Me.congrats.TabIndex = 182
        Me.congrats.Text = "Congratulations! You may now login as server using your default username and pass" &
    "word!"
        Me.congrats.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.congrats.Visible = False
        '
        'dbpercent
        '
        Me.dbpercent.BackColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(49, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.dbpercent.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dbpercent.ForeColor = System.Drawing.Color.White
        Me.dbpercent.Location = New System.Drawing.Point(318, 53)
        Me.dbpercent.Name = "dbpercent"
        Me.dbpercent.Size = New System.Drawing.Size(56, 38)
        Me.dbpercent.TabIndex = 181
        Me.dbpercent.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ProgressBar1
        '
        Me.ProgressBar1.Location = New System.Drawing.Point(28, 94)
        Me.ProgressBar1.Name = "ProgressBar1"
        Me.ProgressBar1.Size = New System.Drawing.Size(346, 29)
        Me.ProgressBar1.TabIndex = 180
        '
        'success
        '
        Me.success.BackColor = System.Drawing.SystemColors.Highlight
        Me.success.Cursor = System.Windows.Forms.Cursors.Hand
        Me.success.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.success.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.success.ForeColor = System.Drawing.Color.White
        Me.success.Location = New System.Drawing.Point(28, 318)
        Me.success.Name = "success"
        Me.success.Size = New System.Drawing.Size(346, 39)
        Me.success.TabIndex = 179
        Me.success.Text = "Finish"
        Me.success.UseVisualStyleBackColor = False
        Me.success.Visible = False
        '
        'dbcheck2
        '
        Me.dbcheck2.Image = CType(resources.GetObject("dbcheck2.Image"), System.Drawing.Image)
        Me.dbcheck2.Location = New System.Drawing.Point(151, 188)
        Me.dbcheck2.Name = "dbcheck2"
        Me.dbcheck2.Size = New System.Drawing.Size(25, 25)
        Me.dbcheck2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.dbcheck2.TabIndex = 178
        Me.dbcheck2.TabStop = False
        Me.dbcheck2.Visible = False
        '
        'Label18
        '
        Me.Label18.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label18.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.ForeColor = System.Drawing.Color.White
        Me.Label18.Location = New System.Drawing.Point(28, 183)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(156, 34)
        Me.Label18.TabIndex = 177
        Me.Label18.Text = "Tables"
        Me.Label18.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'dbcheck1
        '
        Me.dbcheck1.Image = CType(resources.GetObject("dbcheck1.Image"), System.Drawing.Image)
        Me.dbcheck1.Location = New System.Drawing.Point(151, 142)
        Me.dbcheck1.Name = "dbcheck1"
        Me.dbcheck1.Size = New System.Drawing.Size(25, 25)
        Me.dbcheck1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.dbcheck1.TabIndex = 176
        Me.dbcheck1.TabStop = False
        Me.dbcheck1.Visible = False
        '
        'Label17
        '
        Me.Label17.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label17.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.ForeColor = System.Drawing.Color.White
        Me.Label17.Location = New System.Drawing.Point(28, 138)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(156, 34)
        Me.Label17.TabIndex = 48
        Me.Label17.Text = "Database "
        Me.Label17.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'dbmsg
        '
        Me.dbmsg.BackColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(49, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.dbmsg.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dbmsg.ForeColor = System.Drawing.Color.White
        Me.dbmsg.Location = New System.Drawing.Point(24, 53)
        Me.dbmsg.Name = "dbmsg"
        Me.dbmsg.Size = New System.Drawing.Size(278, 38)
        Me.dbmsg.TabIndex = 47
        Me.dbmsg.Text = "Please wait while we check and create parameters to your database..."
        Me.dbmsg.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'closebtn
        '
        Me.closebtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(49, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.closebtn.Image = CType(resources.GetObject("closebtn.Image"), System.Drawing.Image)
        Me.closebtn.ImageActive = Nothing
        Me.closebtn.InitialImage = CType(resources.GetObject("closebtn.InitialImage"), System.Drawing.Image)
        Me.closebtn.Location = New System.Drawing.Point(574, 12)
        Me.closebtn.Name = "closebtn"
        Me.closebtn.Size = New System.Drawing.Size(31, 30)
        Me.closebtn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.closebtn.TabIndex = 165
        Me.closebtn.TabStop = False
        Me.closebtn.Visible = False
        Me.closebtn.Zoom = 10
        '
        'msg
        '
        Me.msg.BackColor = System.Drawing.Color.White
        Me.msg.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.msg.ForeColor = System.Drawing.Color.Maroon
        Me.msg.Location = New System.Drawing.Point(8, 311)
        Me.msg.Name = "msg"
        Me.msg.Size = New System.Drawing.Size(185, 81)
        Me.msg.TabIndex = 39
        Me.msg.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        '
        'Label32
        '
        Me.Label32.BackColor = System.Drawing.Color.White
        Me.Label32.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label32.Location = New System.Drawing.Point(-10, 32)
        Me.Label32.Name = "Label32"
        Me.Label32.Size = New System.Drawing.Size(216, 404)
        Me.Label32.TabIndex = 166
        '
        'Label33
        '
        Me.Label33.AutoSize = True
        Me.Label33.BackColor = System.Drawing.Color.White
        Me.Label33.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label33.Location = New System.Drawing.Point(6, 82)
        Me.Label33.Name = "Label33"
        Me.Label33.Size = New System.Drawing.Size(68, 15)
        Me.Label33.TabIndex = 167
        Me.Label33.Text = "Description"
        '
        'Label34
        '
        Me.Label34.AutoSize = True
        Me.Label34.BackColor = System.Drawing.Color.White
        Me.Label34.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label34.Location = New System.Drawing.Point(155, 81)
        Me.Label34.Name = "Label34"
        Me.Label34.Size = New System.Drawing.Size(38, 15)
        Me.Label34.TabIndex = 168
        Me.Label34.Text = "Status"
        '
        'ch1
        '
        Me.ch1.BackColor = System.Drawing.Color.White
        Me.ch1.Image = CType(resources.GetObject("ch1.Image"), System.Drawing.Image)
        Me.ch1.Location = New System.Drawing.Point(162, 104)
        Me.ch1.Name = "ch1"
        Me.ch1.Size = New System.Drawing.Size(18, 18)
        Me.ch1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.ch1.TabIndex = 52
        Me.ch1.TabStop = False
        Me.ch1.Visible = False
        '
        'Label35
        '
        Me.Label35.AutoSize = True
        Me.Label35.BackColor = System.Drawing.Color.White
        Me.Label35.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label35.Location = New System.Drawing.Point(12, 106)
        Me.Label35.Name = "Label35"
        Me.Label35.Size = New System.Drawing.Size(125, 16)
        Me.Label35.TabIndex = 169
        Me.Label35.Text = "Database credentials"
        '
        'Label36
        '
        Me.Label36.AutoSize = True
        Me.Label36.BackColor = System.Drawing.Color.White
        Me.Label36.Location = New System.Drawing.Point(12, 126)
        Me.Label36.Name = "Label36"
        Me.Label36.Size = New System.Drawing.Size(77, 16)
        Me.Label36.TabIndex = 171
        Me.Label36.Text = "Super admin"
        '
        'ch2
        '
        Me.ch2.BackColor = System.Drawing.Color.White
        Me.ch2.Image = CType(resources.GetObject("ch2.Image"), System.Drawing.Image)
        Me.ch2.Location = New System.Drawing.Point(162, 124)
        Me.ch2.Name = "ch2"
        Me.ch2.Size = New System.Drawing.Size(18, 18)
        Me.ch2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.ch2.TabIndex = 170
        Me.ch2.TabStop = False
        Me.ch2.Visible = False
        '
        'Label37
        '
        Me.Label37.AutoSize = True
        Me.Label37.BackColor = System.Drawing.Color.White
        Me.Label37.Location = New System.Drawing.Point(12, 146)
        Me.Label37.Name = "Label37"
        Me.Label37.Size = New System.Drawing.Size(137, 16)
        Me.Label37.TabIndex = 173
        Me.Label37.Text = "Database configuration"
        '
        'ch3
        '
        Me.ch3.BackColor = System.Drawing.Color.White
        Me.ch3.Image = CType(resources.GetObject("ch3.Image"), System.Drawing.Image)
        Me.ch3.Location = New System.Drawing.Point(162, 144)
        Me.ch3.Name = "ch3"
        Me.ch3.Size = New System.Drawing.Size(18, 18)
        Me.ch3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.ch3.TabIndex = 172
        Me.ch3.TabStop = False
        Me.ch3.Visible = False
        '
        'Label38
        '
        Me.Label38.AutoSize = True
        Me.Label38.BackColor = System.Drawing.Color.White
        Me.Label38.Location = New System.Drawing.Point(12, 167)
        Me.Label38.Name = "Label38"
        Me.Label38.Size = New System.Drawing.Size(70, 16)
        Me.Label38.TabIndex = 175
        Me.Label38.Text = "Completed"
        '
        'ch4
        '
        Me.ch4.BackColor = System.Drawing.Color.White
        Me.ch4.Image = CType(resources.GetObject("ch4.Image"), System.Drawing.Image)
        Me.ch4.Location = New System.Drawing.Point(162, 165)
        Me.ch4.Name = "ch4"
        Me.ch4.Size = New System.Drawing.Size(18, 18)
        Me.ch4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.ch4.TabIndex = 174
        Me.ch4.TabStop = False
        Me.ch4.Visible = False
        '
        'tablescreator
        '
        '
        'testconnection
        '
        '
        'header
        '
        Me.header.BackColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(49, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.header.Font = New System.Drawing.Font("Century Gothic", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.header.ForeColor = System.Drawing.Color.Lime
        Me.header.Location = New System.Drawing.Point(-8, 0)
        Me.header.Name = "header"
        Me.header.Size = New System.Drawing.Size(632, 51)
        Me.header.TabIndex = 176
        Me.header.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'dragger
        '
        Me.dragger.Fixed = True
        Me.dragger.Horizontal = True
        Me.dragger.TargetControl = Me.header
        Me.dragger.Vertical = True
        '
        'PictureBox2
        '
        Me.PictureBox2.BackColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(49, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), System.Drawing.Image)
        Me.PictureBox2.Location = New System.Drawing.Point(-2, 2)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(282, 48)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox2.TabIndex = 177
        Me.PictureBox2.TabStop = False
        '
        'InitialSettings
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(49, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(610, 432)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.Label38)
        Me.Controls.Add(Me.ch4)
        Me.Controls.Add(Me.Label37)
        Me.Controls.Add(Me.ch3)
        Me.Controls.Add(Me.Label36)
        Me.Controls.Add(Me.ch2)
        Me.Controls.Add(Me.Label35)
        Me.Controls.Add(Me.ch1)
        Me.Controls.Add(Me.Label34)
        Me.Controls.Add(Me.Label33)
        Me.Controls.Add(Me.closebtn)
        Me.Controls.Add(Me.set3)
        Me.Controls.Add(Me.continuebtn)
        Me.Controls.Add(Me.set2)
        Me.Controls.Add(Me.msg)
        Me.Controls.Add(Me.initialbox)
        Me.Controls.Add(Me.set1)
        Me.Controls.Add(Me.header)
        Me.Controls.Add(Me.Label32)
        Me.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "InitialSettings"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Initial settings configuration"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.set2.ResumeLayout(False)
        Me.set2.PerformLayout()
        Me.initialbox.ResumeLayout(False)
        Me.set1.ResumeLayout(False)
        Me.set1.PerformLayout()
        CType(Me.testconnectcheck, System.ComponentModel.ISupportInitialize).EndInit()
        Me.set3.ResumeLayout(False)
        CType(Me.dbcheck2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dbcheck1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.closebtn, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ch1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ch2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ch3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ch4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ip4 As TextBox
    Friend WithEvents dbip As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label21 As Label
    Friend WithEvents continuebtn As Button
    Friend WithEvents prevbtn As Button
    Friend WithEvents nextbtn As Button
    Friend WithEvents set2 As GroupBox
    Friend WithEvents Label11 As Label
    Friend WithEvents initialbox As GroupBox
    Friend WithEvents Label12 As Label
    Friend WithEvents set1 As GroupBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents ip3 As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents ip2 As TextBox
    Friend WithEvents ip1 As TextBox
    Friend WithEvents testconnectcheck As PictureBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents dbpass As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents dbusername As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents defaultpass2 As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents defaultpass As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents defaultusername As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents set3 As GroupBox
    Friend WithEvents Label14 As Label
    Friend WithEvents closebtn As Bunifu.Framework.UI.BunifuImageButton
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents msg As Label
    Friend WithEvents Label32 As Label
    Friend WithEvents Label33 As Label
    Friend WithEvents Label34 As Label
    Friend WithEvents ch1 As PictureBox
    Friend WithEvents Label35 As Label
    Friend WithEvents Label36 As Label
    Friend WithEvents ch2 As PictureBox
    Friend WithEvents Label37 As Label
    Friend WithEvents ch3 As PictureBox
    Friend WithEvents Label38 As Label
    Friend WithEvents ch4 As PictureBox
    Friend WithEvents dbmsg As Label
    Friend WithEvents tablescreator As Timer
    Friend WithEvents success As Button
    Friend WithEvents dbcheck2 As PictureBox
    Friend WithEvents dbcheck1 As PictureBox
    Friend WithEvents Label18 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents ProgressBar1 As ProgressBar
    Friend WithEvents dbpercent As Label
    Friend WithEvents testconnection As Timer
    Friend WithEvents consuccess1 As Label
    Friend WithEvents congrats As Label
    Friend WithEvents header As Label
    Friend WithEvents LinkLabel1 As LinkLabel
    Friend WithEvents openpath As Button
    Friend WithEvents backuppath As TextBox
    Friend WithEvents Label20 As Label
    Friend WithEvents FolderBrowserDialog1 As FolderBrowserDialog
    Friend WithEvents dragger As Bunifu.Framework.UI.BunifuDragControl
    Friend WithEvents PictureBox2 As PictureBox
End Class
