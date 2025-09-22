<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class controller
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(controller))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.closebtn = New Bunifu.Framework.UI.BunifuImageButton()
        Me.header = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.BunifuDragControl1 = New Bunifu.Framework.UI.BunifuDragControl(Me.components)
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.TabPage5 = New System.Windows.Forms.TabPage()
        Me.remainingtime = New System.Windows.Forms.Label()
        Me.usedtime = New System.Windows.Forms.Label()
        Me.Label42 = New System.Windows.Forms.Label()
        Me.Label43 = New System.Windows.Forms.Label()
        Me.Label38 = New System.Windows.Forms.Label()
        Me.Label39 = New System.Windows.Forms.Label()
        Me.logintime = New System.Windows.Forms.Label()
        Me.Label37 = New System.Windows.Forms.Label()
        Me.currentuser = New System.Windows.Forms.Label()
        Me.Label35 = New System.Windows.Forms.Label()
        Me.Label34 = New System.Windows.Forms.Label()
        Me.Label33 = New System.Windows.Forms.Label()
        Me.connectionstatus = New System.Windows.Forms.Label()
        Me.state = New System.Windows.Forms.Label()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.useremtime = New System.Windows.Forms.CheckBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.totalprice = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label24 = New System.Windows.Forms.Label()
        Me.equivpoints = New System.Windows.Forms.Label()
        Me.promoselector = New System.Windows.Forms.ComboBox()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.equivalenttime = New System.Windows.Forms.Label()
        Me.loadquantity = New System.Windows.Forms.TextBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.unitprice = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.totaltime = New System.Windows.Forms.Label()
        Me.autologinbtn = New Bunifu.Framework.UI.BunifuFlatButton()
        Me.datagridview1 = New System.Windows.Forms.DataGridView()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.clientacctloginbtn = New Bunifu.Framework.UI.BunifuFlatButton()
        Me.loginbtn = New System.Windows.Forms.Button()
        Me.accountpassword = New System.Windows.Forms.TextBox()
        Me.currentstatus = New System.Windows.Forms.Label()
        Me.Label31 = New System.Windows.Forms.Label()
        Me.Label27 = New System.Windows.Forms.Label()
        Me.currentbalance = New System.Windows.Forms.Label()
        Me.Label29 = New System.Windows.Forms.Label()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.accountusername = New System.Windows.Forms.TextBox()
        Me.TabPage4 = New System.Windows.Forms.TabPage()
        Me.csystemappclose = New Bunifu.Framework.UI.BunifuFlatButton()
        Me.cturnonbtn = New Bunifu.Framework.UI.BunifuFlatButton()
        Me.cmaintenancebtn = New Bunifu.Framework.UI.BunifuFlatButton()
        Me.clogoffbtn = New Bunifu.Framework.UI.BunifuFlatButton()
        Me.crdv = New Bunifu.Framework.UI.BunifuFlatButton()
        Me.crefreshcon = New Bunifu.Framework.UI.BunifuFlatButton()
        Me.crestartbtn = New Bunifu.Framework.UI.BunifuFlatButton()
        Me.cterminatebtn = New Bunifu.Framework.UI.BunifuFlatButton()
        Me.clogoutbtn = New Bunifu.Framework.UI.BunifuFlatButton()
        Me.cturnoffbtn = New Bunifu.Framework.UI.BunifuFlatButton()
        Me.TabPage3 = New System.Windows.Forms.TabPage()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.autooffswitch = New Bunifu.Framework.UI.BunifuSwitch()
        Me.regportnumber = New System.Windows.Forms.TextBox()
        Me.currentmode = New System.Windows.Forms.Label()
        Me.saveconfigbtn = New System.Windows.Forms.Button()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.regnumber = New System.Windows.Forms.TextBox()
        Me.Label44 = New System.Windows.Forms.Label()
        Me.regautoofftime = New System.Windows.Forms.TextBox()
        Me.Label40 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.regmac = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.selectedpcnumber = New System.Windows.Forms.Label()
        Me.refresher = New System.Windows.Forms.Timer(Me.components)
        CType(Me.closebtn, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.TabPage5.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        CType(Me.datagridview1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage2.SuspendLayout()
        Me.TabPage4.SuspendLayout()
        Me.TabPage3.SuspendLayout()
        Me.SuspendLayout()
        '
        'closebtn
        '
        Me.closebtn.BackColor = System.Drawing.Color.DodgerBlue
        Me.closebtn.Image = CType(resources.GetObject("closebtn.Image"), System.Drawing.Image)
        Me.closebtn.ImageActive = Nothing
        Me.closebtn.InitialImage = CType(resources.GetObject("closebtn.InitialImage"), System.Drawing.Image)
        Me.closebtn.Location = New System.Drawing.Point(444, 10)
        Me.closebtn.Name = "closebtn"
        Me.closebtn.Size = New System.Drawing.Size(26, 25)
        Me.closebtn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.closebtn.TabIndex = 165
        Me.closebtn.TabStop = False
        Me.closebtn.Zoom = 10
        '
        'header
        '
        Me.header.BackColor = System.Drawing.Color.DodgerBlue
        Me.header.Location = New System.Drawing.Point(-2, -10)
        Me.header.Name = "header"
        Me.header.Size = New System.Drawing.Size(808, 54)
        Me.header.TabIndex = 166
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.DodgerBlue
        Me.Label2.Font = New System.Drawing.Font("Century Gothic", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(12, 8)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(249, 29)
        Me.Label2.TabIndex = 167
        Me.Label2.Text = "PC Controller"
        '
        'BunifuDragControl1
        '
        Me.BunifuDragControl1.Fixed = True
        Me.BunifuDragControl1.Horizontal = True
        Me.BunifuDragControl1.TargetControl = Me.header
        Me.BunifuDragControl1.Vertical = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.TabControl1)
        Me.GroupBox1.Controls.Add(Me.selectedpcnumber)
        Me.GroupBox1.Font = New System.Drawing.Font("Century Gothic", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.ForeColor = System.Drawing.Color.White
        Me.GroupBox1.Location = New System.Drawing.Point(12, 47)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(462, 257)
        Me.GroupBox1.TabIndex = 168
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "PC"
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabPage5)
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Controls.Add(Me.TabPage2)
        Me.TabControl1.Controls.Add(Me.TabPage4)
        Me.TabControl1.Controls.Add(Me.TabPage3)
        Me.TabControl1.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControl1.Location = New System.Drawing.Point(6, 30)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(451, 221)
        Me.TabControl1.TabIndex = 169
        '
        'TabPage5
        '
        Me.TabPage5.BackColor = System.Drawing.SystemColors.Control
        Me.TabPage5.Controls.Add(Me.remainingtime)
        Me.TabPage5.Controls.Add(Me.usedtime)
        Me.TabPage5.Controls.Add(Me.Label42)
        Me.TabPage5.Controls.Add(Me.Label43)
        Me.TabPage5.Controls.Add(Me.Label38)
        Me.TabPage5.Controls.Add(Me.Label39)
        Me.TabPage5.Controls.Add(Me.logintime)
        Me.TabPage5.Controls.Add(Me.Label37)
        Me.TabPage5.Controls.Add(Me.currentuser)
        Me.TabPage5.Controls.Add(Me.Label35)
        Me.TabPage5.Controls.Add(Me.Label34)
        Me.TabPage5.Controls.Add(Me.Label33)
        Me.TabPage5.Controls.Add(Me.connectionstatus)
        Me.TabPage5.Controls.Add(Me.state)
        Me.TabPage5.Location = New System.Drawing.Point(4, 26)
        Me.TabPage5.Name = "TabPage5"
        Me.TabPage5.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage5.Size = New System.Drawing.Size(443, 191)
        Me.TabPage5.TabIndex = 4
        Me.TabPage5.Text = "Status"
        '
        'remainingtime
        '
        Me.remainingtime.BackColor = System.Drawing.Color.White
        Me.remainingtime.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.remainingtime.ForeColor = System.Drawing.Color.Black
        Me.remainingtime.Location = New System.Drawing.Point(233, 148)
        Me.remainingtime.Name = "remainingtime"
        Me.remainingtime.Size = New System.Drawing.Size(118, 20)
        Me.remainingtime.TabIndex = 197
        Me.remainingtime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'usedtime
        '
        Me.usedtime.BackColor = System.Drawing.Color.White
        Me.usedtime.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.usedtime.ForeColor = System.Drawing.Color.Black
        Me.usedtime.Location = New System.Drawing.Point(233, 126)
        Me.usedtime.Name = "usedtime"
        Me.usedtime.Size = New System.Drawing.Size(118, 20)
        Me.usedtime.TabIndex = 196
        Me.usedtime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label42
        '
        Me.Label42.BackColor = System.Drawing.Color.White
        Me.Label42.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label42.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label42.ForeColor = System.Drawing.Color.Black
        Me.Label42.Location = New System.Drawing.Point(165, 146)
        Me.Label42.Name = "Label42"
        Me.Label42.Size = New System.Drawing.Size(256, 24)
        Me.Label42.TabIndex = 184
        Me.Label42.Text = "min(s)."
        Me.Label42.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label43
        '
        Me.Label43.ForeColor = System.Drawing.Color.Black
        Me.Label43.Location = New System.Drawing.Point(9, 147)
        Me.Label43.Name = "Label43"
        Me.Label43.Size = New System.Drawing.Size(150, 20)
        Me.Label43.TabIndex = 185
        Me.Label43.Text = "Remaining time :"
        Me.Label43.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label38
        '
        Me.Label38.BackColor = System.Drawing.Color.White
        Me.Label38.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label38.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label38.ForeColor = System.Drawing.Color.Black
        Me.Label38.Location = New System.Drawing.Point(165, 123)
        Me.Label38.Name = "Label38"
        Me.Label38.Size = New System.Drawing.Size(256, 24)
        Me.Label38.TabIndex = 182
        Me.Label38.Text = "min(s)."
        Me.Label38.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label39
        '
        Me.Label39.ForeColor = System.Drawing.Color.Black
        Me.Label39.Location = New System.Drawing.Point(9, 124)
        Me.Label39.Name = "Label39"
        Me.Label39.Size = New System.Drawing.Size(150, 20)
        Me.Label39.TabIndex = 183
        Me.Label39.Text = "Used time :"
        Me.Label39.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'logintime
        '
        Me.logintime.BackColor = System.Drawing.Color.White
        Me.logintime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.logintime.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.logintime.ForeColor = System.Drawing.Color.Black
        Me.logintime.Location = New System.Drawing.Point(165, 100)
        Me.logintime.Name = "logintime"
        Me.logintime.Size = New System.Drawing.Size(256, 24)
        Me.logintime.TabIndex = 180
        Me.logintime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label37
        '
        Me.Label37.ForeColor = System.Drawing.Color.Black
        Me.Label37.Location = New System.Drawing.Point(9, 101)
        Me.Label37.Name = "Label37"
        Me.Label37.Size = New System.Drawing.Size(150, 20)
        Me.Label37.TabIndex = 181
        Me.Label37.Text = "Logon time :"
        Me.Label37.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'currentuser
        '
        Me.currentuser.BackColor = System.Drawing.Color.White
        Me.currentuser.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.currentuser.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.currentuser.ForeColor = System.Drawing.Color.Black
        Me.currentuser.Location = New System.Drawing.Point(165, 77)
        Me.currentuser.Name = "currentuser"
        Me.currentuser.Size = New System.Drawing.Size(256, 24)
        Me.currentuser.TabIndex = 177
        Me.currentuser.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label35
        '
        Me.Label35.ForeColor = System.Drawing.Color.Black
        Me.Label35.Location = New System.Drawing.Point(9, 78)
        Me.Label35.Name = "Label35"
        Me.Label35.Size = New System.Drawing.Size(150, 20)
        Me.Label35.TabIndex = 179
        Me.Label35.Text = "Currently logon user :"
        Me.Label35.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label34
        '
        Me.Label34.ForeColor = System.Drawing.Color.Black
        Me.Label34.Location = New System.Drawing.Point(234, 23)
        Me.Label34.Name = "Label34"
        Me.Label34.Size = New System.Drawing.Size(55, 20)
        Me.Label34.TabIndex = 178
        Me.Label34.Text = "State :"
        Me.Label34.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label33
        '
        Me.Label33.ForeColor = System.Drawing.Color.Black
        Me.Label33.Location = New System.Drawing.Point(10, 21)
        Me.Label33.Name = "Label33"
        Me.Label33.Size = New System.Drawing.Size(73, 20)
        Me.Label33.TabIndex = 177
        Me.Label33.Text = "Network :"
        Me.Label33.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'connectionstatus
        '
        Me.connectionstatus.BackColor = System.Drawing.Color.White
        Me.connectionstatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.connectionstatus.ForeColor = System.Drawing.Color.Black
        Me.connectionstatus.Location = New System.Drawing.Point(89, 19)
        Me.connectionstatus.Name = "connectionstatus"
        Me.connectionstatus.Size = New System.Drawing.Size(139, 22)
        Me.connectionstatus.TabIndex = 1
        Me.connectionstatus.Text = "-"
        Me.connectionstatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'state
        '
        Me.state.BackColor = System.Drawing.Color.White
        Me.state.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.state.ForeColor = System.Drawing.Color.Black
        Me.state.Location = New System.Drawing.Point(293, 21)
        Me.state.Name = "state"
        Me.state.Size = New System.Drawing.Size(139, 22)
        Me.state.TabIndex = 2
        Me.state.Text = "-"
        Me.state.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'TabPage1
        '
        Me.TabPage1.BackColor = System.Drawing.SystemColors.Control
        Me.TabPage1.Controls.Add(Me.useremtime)
        Me.TabPage1.Controls.Add(Me.Label4)
        Me.TabPage1.Controls.Add(Me.totalprice)
        Me.TabPage1.Controls.Add(Me.Label1)
        Me.TabPage1.Controls.Add(Me.Label3)
        Me.TabPage1.Controls.Add(Me.Label24)
        Me.TabPage1.Controls.Add(Me.equivpoints)
        Me.TabPage1.Controls.Add(Me.promoselector)
        Me.TabPage1.Controls.Add(Me.Label23)
        Me.TabPage1.Controls.Add(Me.Label12)
        Me.TabPage1.Controls.Add(Me.equivalenttime)
        Me.TabPage1.Controls.Add(Me.loadquantity)
        Me.TabPage1.Controls.Add(Me.Label18)
        Me.TabPage1.Controls.Add(Me.Label20)
        Me.TabPage1.Controls.Add(Me.unitprice)
        Me.TabPage1.Controls.Add(Me.Label16)
        Me.TabPage1.Controls.Add(Me.Label14)
        Me.TabPage1.Controls.Add(Me.Label13)
        Me.TabPage1.Controls.Add(Me.Label15)
        Me.TabPage1.Controls.Add(Me.totaltime)
        Me.TabPage1.Controls.Add(Me.autologinbtn)
        Me.TabPage1.Controls.Add(Me.datagridview1)
        Me.TabPage1.Location = New System.Drawing.Point(4, 26)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(443, 191)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Auto"
        '
        'useremtime
        '
        Me.useremtime.AutoSize = True
        Me.useremtime.BackColor = System.Drawing.Color.DodgerBlue
        Me.useremtime.Location = New System.Drawing.Point(16, 154)
        Me.useremtime.Name = "useremtime"
        Me.useremtime.Size = New System.Drawing.Size(140, 21)
        Me.useremtime.TabIndex = 202
        Me.useremtime.Text = "Use remaining time"
        Me.useremtime.UseVisualStyleBackColor = False
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.Color.White
        Me.Label4.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(318, 79)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(38, 20)
        Me.Label4.TabIndex = 200
        Me.Label4.Text = "Php."
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'totalprice
        '
        Me.totalprice.BackColor = System.Drawing.Color.White
        Me.totalprice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.totalprice.ForeColor = System.Drawing.Color.Black
        Me.totalprice.Location = New System.Drawing.Point(316, 74)
        Me.totalprice.Name = "totalprice"
        Me.totalprice.Size = New System.Drawing.Size(102, 30)
        Me.totalprice.TabIndex = 199
        Me.totalprice.Text = "0"
        Me.totalprice.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.White
        Me.Label1.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(112, 78)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(38, 20)
        Me.Label1.TabIndex = 198
        Me.Label1.Text = "Php."
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label3
        '
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(229, 107)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(86, 20)
        Me.Label3.TabIndex = 196
        Me.Label3.Text = "Total time :"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label24
        '
        Me.Label24.BackColor = System.Drawing.Color.White
        Me.Label24.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label24.ForeColor = System.Drawing.Color.Black
        Me.Label24.Location = New System.Drawing.Point(368, 110)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(46, 20)
        Me.Label24.TabIndex = 195
        Me.Label24.Text = "mins."
        Me.Label24.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'equivpoints
        '
        Me.equivpoints.BackColor = System.Drawing.Color.White
        Me.equivpoints.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.equivpoints.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.equivpoints.ForeColor = System.Drawing.Color.Black
        Me.equivpoints.Location = New System.Drawing.Point(316, 45)
        Me.equivpoints.Name = "equivpoints"
        Me.equivpoints.Size = New System.Drawing.Size(102, 30)
        Me.equivpoints.TabIndex = 194
        Me.equivpoints.Text = "0"
        Me.equivpoints.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'promoselector
        '
        Me.promoselector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.promoselector.ForeColor = System.Drawing.Color.Black
        Me.promoselector.FormattingEnabled = True
        Me.promoselector.Location = New System.Drawing.Point(110, 10)
        Me.promoselector.Name = "promoselector"
        Me.promoselector.Size = New System.Drawing.Size(300, 25)
        Me.promoselector.TabIndex = 0
        '
        'Label23
        '
        Me.Label23.BackColor = System.Drawing.Color.White
        Me.Label23.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label23.ForeColor = System.Drawing.Color.Black
        Me.Label23.Location = New System.Drawing.Point(164, 107)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(46, 20)
        Me.Label23.TabIndex = 193
        Me.Label23.Text = "mins."
        Me.Label23.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label12
        '
        Me.Label12.ForeColor = System.Drawing.Color.Black
        Me.Label12.Location = New System.Drawing.Point(3, 15)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(101, 20)
        Me.Label12.TabIndex = 178
        Me.Label12.Text = "Promo name :"
        Me.Label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'equivalenttime
        '
        Me.equivalenttime.BackColor = System.Drawing.Color.White
        Me.equivalenttime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.equivalenttime.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.equivalenttime.ForeColor = System.Drawing.Color.Black
        Me.equivalenttime.Location = New System.Drawing.Point(110, 102)
        Me.equivalenttime.Name = "equivalenttime"
        Me.equivalenttime.Size = New System.Drawing.Size(102, 30)
        Me.equivalenttime.TabIndex = 189
        Me.equivalenttime.Text = "0"
        Me.equivalenttime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'loadquantity
        '
        Me.loadquantity.ForeColor = System.Drawing.Color.Black
        Me.loadquantity.Location = New System.Drawing.Point(110, 41)
        Me.loadquantity.MaxLength = 3
        Me.loadquantity.Name = "loadquantity"
        Me.loadquantity.Size = New System.Drawing.Size(77, 22)
        Me.loadquantity.TabIndex = 181
        Me.loadquantity.Text = "1"
        '
        'Label18
        '
        Me.Label18.ForeColor = System.Drawing.Color.Black
        Me.Label18.Location = New System.Drawing.Point(218, 49)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(97, 20)
        Me.Label18.TabIndex = 188
        Me.Label18.Text = "Equiv. point(s) :"
        Me.Label18.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label20
        '
        Me.Label20.ForeColor = System.Drawing.Color.Black
        Me.Label20.Location = New System.Drawing.Point(26, 106)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(83, 20)
        Me.Label20.TabIndex = 186
        Me.Label20.Text = "Equiv. time :"
        Me.Label20.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'unitprice
        '
        Me.unitprice.BackColor = System.Drawing.Color.White
        Me.unitprice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.unitprice.ForeColor = System.Drawing.Color.Black
        Me.unitprice.Location = New System.Drawing.Point(110, 73)
        Me.unitprice.Name = "unitprice"
        Me.unitprice.Size = New System.Drawing.Size(102, 30)
        Me.unitprice.TabIndex = 191
        Me.unitprice.Text = "0"
        Me.unitprice.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label16
        '
        Me.Label16.ForeColor = System.Drawing.Color.Black
        Me.Label16.Location = New System.Drawing.Point(218, 77)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(98, 20)
        Me.Label16.TabIndex = 184
        Me.Label16.Text = "Total price :"
        Me.Label16.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label14
        '
        Me.Label14.ForeColor = System.Drawing.Color.Black
        Me.Label14.Location = New System.Drawing.Point(13, 44)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(91, 20)
        Me.Label14.TabIndex = 179
        Me.Label14.Text = "Quantity :"
        Me.Label14.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label13
        '
        Me.Label13.BackColor = System.Drawing.Color.White
        Me.Label13.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.Black
        Me.Label13.Location = New System.Drawing.Point(150, 79)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(54, 20)
        Me.Label13.TabIndex = 180
        Me.Label13.Text = "15"
        Me.Label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label15
        '
        Me.Label15.ForeColor = System.Drawing.Color.Black
        Me.Label15.Location = New System.Drawing.Point(19, 77)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(91, 20)
        Me.Label15.TabIndex = 182
        Me.Label15.Text = "Unit price :"
        Me.Label15.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'totaltime
        '
        Me.totaltime.BackColor = System.Drawing.Color.White
        Me.totaltime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.totaltime.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.totaltime.ForeColor = System.Drawing.Color.Black
        Me.totaltime.Location = New System.Drawing.Point(316, 103)
        Me.totaltime.Name = "totaltime"
        Me.totaltime.Size = New System.Drawing.Size(102, 30)
        Me.totaltime.TabIndex = 197
        Me.totaltime.Text = "0"
        Me.totaltime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'autologinbtn
        '
        Me.autologinbtn.Activecolor = System.Drawing.Color.OrangeRed
        Me.autologinbtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.autologinbtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.autologinbtn.BorderRadius = 0
        Me.autologinbtn.ButtonText = "Login"
        Me.autologinbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.autologinbtn.DisabledColor = System.Drawing.Color.Gray
        Me.autologinbtn.Enabled = False
        Me.autologinbtn.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.autologinbtn.Iconcolor = System.Drawing.Color.Transparent
        Me.autologinbtn.Iconimage = Nothing
        Me.autologinbtn.Iconimage_right = Nothing
        Me.autologinbtn.Iconimage_right_Selected = Nothing
        Me.autologinbtn.Iconimage_Selected = Nothing
        Me.autologinbtn.IconMarginLeft = 0
        Me.autologinbtn.IconMarginRight = 0
        Me.autologinbtn.IconRightVisible = False
        Me.autologinbtn.IconRightZoom = 0R
        Me.autologinbtn.IconVisible = False
        Me.autologinbtn.IconZoom = 90.0R
        Me.autologinbtn.IsTab = False
        Me.autologinbtn.Location = New System.Drawing.Point(190, 141)
        Me.autologinbtn.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.autologinbtn.Name = "autologinbtn"
        Me.autologinbtn.Normalcolor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.autologinbtn.OnHovercolor = System.Drawing.SystemColors.Highlight
        Me.autologinbtn.OnHoverTextColor = System.Drawing.Color.White
        Me.autologinbtn.selected = False
        Me.autologinbtn.Size = New System.Drawing.Size(228, 43)
        Me.autologinbtn.TabIndex = 177
        Me.autologinbtn.Text = "Login"
        Me.autologinbtn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.autologinbtn.Textcolor = System.Drawing.Color.White
        Me.autologinbtn.TextFont = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        '
        'datagridview1
        '
        Me.datagridview1.AllowUserToAddRows = False
        Me.datagridview1.AllowUserToDeleteRows = False
        Me.datagridview1.BackgroundColor = System.Drawing.Color.White
        Me.datagridview1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.datagridview1.GridColor = System.Drawing.Color.DeepSkyBlue
        Me.datagridview1.Location = New System.Drawing.Point(190, 145)
        Me.datagridview1.Name = "datagridview1"
        Me.datagridview1.ReadOnly = True
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.DeepSkyBlue
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.datagridview1.RowHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.datagridview1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.datagridview1.Size = New System.Drawing.Size(155, 30)
        Me.datagridview1.TabIndex = 201
        '
        'TabPage2
        '
        Me.TabPage2.BackColor = System.Drawing.SystemColors.Control
        Me.TabPage2.Controls.Add(Me.clientacctloginbtn)
        Me.TabPage2.Controls.Add(Me.loginbtn)
        Me.TabPage2.Controls.Add(Me.accountpassword)
        Me.TabPage2.Controls.Add(Me.currentstatus)
        Me.TabPage2.Controls.Add(Me.Label31)
        Me.TabPage2.Controls.Add(Me.Label27)
        Me.TabPage2.Controls.Add(Me.currentbalance)
        Me.TabPage2.Controls.Add(Me.Label29)
        Me.TabPage2.Controls.Add(Me.Label26)
        Me.TabPage2.Controls.Add(Me.accountusername)
        Me.TabPage2.Location = New System.Drawing.Point(4, 26)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(443, 191)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Account"
        '
        'clientacctloginbtn
        '
        Me.clientacctloginbtn.Activecolor = System.Drawing.Color.OrangeRed
        Me.clientacctloginbtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.clientacctloginbtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.clientacctloginbtn.BorderRadius = 0
        Me.clientacctloginbtn.ButtonText = "Login"
        Me.clientacctloginbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.clientacctloginbtn.DisabledColor = System.Drawing.Color.Gray
        Me.clientacctloginbtn.Enabled = False
        Me.clientacctloginbtn.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.clientacctloginbtn.Iconcolor = System.Drawing.Color.Transparent
        Me.clientacctloginbtn.Iconimage = Nothing
        Me.clientacctloginbtn.Iconimage_right = Nothing
        Me.clientacctloginbtn.Iconimage_right_Selected = Nothing
        Me.clientacctloginbtn.Iconimage_Selected = Nothing
        Me.clientacctloginbtn.IconMarginLeft = 0
        Me.clientacctloginbtn.IconMarginRight = 0
        Me.clientacctloginbtn.IconRightVisible = False
        Me.clientacctloginbtn.IconRightZoom = 0R
        Me.clientacctloginbtn.IconVisible = False
        Me.clientacctloginbtn.IconZoom = 90.0R
        Me.clientacctloginbtn.IsTab = False
        Me.clientacctloginbtn.Location = New System.Drawing.Point(110, 141)
        Me.clientacctloginbtn.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.clientacctloginbtn.Name = "clientacctloginbtn"
        Me.clientacctloginbtn.Normalcolor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.clientacctloginbtn.OnHovercolor = System.Drawing.SystemColors.Highlight
        Me.clientacctloginbtn.OnHoverTextColor = System.Drawing.Color.White
        Me.clientacctloginbtn.selected = False
        Me.clientacctloginbtn.Size = New System.Drawing.Size(308, 43)
        Me.clientacctloginbtn.TabIndex = 203
        Me.clientacctloginbtn.Text = "Login"
        Me.clientacctloginbtn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.clientacctloginbtn.Textcolor = System.Drawing.Color.White
        Me.clientacctloginbtn.TextFont = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        '
        'loginbtn
        '
        Me.loginbtn.BackColor = System.Drawing.Color.White
        Me.loginbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.loginbtn.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.loginbtn.ForeColor = System.Drawing.Color.Black
        Me.loginbtn.Location = New System.Drawing.Point(325, 13)
        Me.loginbtn.Name = "loginbtn"
        Me.loginbtn.Size = New System.Drawing.Size(79, 33)
        Me.loginbtn.TabIndex = 202
        Me.loginbtn.Text = "Search"
        Me.loginbtn.UseVisualStyleBackColor = False
        '
        'accountpassword
        '
        Me.accountpassword.ForeColor = System.Drawing.Color.Black
        Me.accountpassword.Location = New System.Drawing.Point(262, 141)
        Me.accountpassword.MaxLength = 20
        Me.accountpassword.Name = "accountpassword"
        Me.accountpassword.Size = New System.Drawing.Size(117, 22)
        Me.accountpassword.TabIndex = 204
        '
        'currentstatus
        '
        Me.currentstatus.BackColor = System.Drawing.Color.White
        Me.currentstatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.currentstatus.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.currentstatus.ForeColor = System.Drawing.Color.Black
        Me.currentstatus.Location = New System.Drawing.Point(110, 90)
        Me.currentstatus.Name = "currentstatus"
        Me.currentstatus.Size = New System.Drawing.Size(144, 30)
        Me.currentstatus.TabIndex = 200
        Me.currentstatus.Text = "Offline"
        Me.currentstatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label31
        '
        Me.Label31.ForeColor = System.Drawing.Color.Black
        Me.Label31.Location = New System.Drawing.Point(18, 94)
        Me.Label31.Name = "Label31"
        Me.Label31.Size = New System.Drawing.Size(86, 20)
        Me.Label31.TabIndex = 199
        Me.Label31.Text = "Status :"
        Me.Label31.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label27
        '
        Me.Label27.BackColor = System.Drawing.Color.White
        Me.Label27.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label27.ForeColor = System.Drawing.Color.Black
        Me.Label27.Location = New System.Drawing.Point(206, 56)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(46, 20)
        Me.Label27.TabIndex = 198
        Me.Label27.Text = "mins."
        Me.Label27.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'currentbalance
        '
        Me.currentbalance.BackColor = System.Drawing.Color.White
        Me.currentbalance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.currentbalance.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.currentbalance.ForeColor = System.Drawing.Color.Black
        Me.currentbalance.Location = New System.Drawing.Point(110, 51)
        Me.currentbalance.Name = "currentbalance"
        Me.currentbalance.Size = New System.Drawing.Size(144, 30)
        Me.currentbalance.TabIndex = 197
        Me.currentbalance.Text = "0"
        Me.currentbalance.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label29
        '
        Me.Label29.ForeColor = System.Drawing.Color.Black
        Me.Label29.Location = New System.Drawing.Point(18, 55)
        Me.Label29.Name = "Label29"
        Me.Label29.Size = New System.Drawing.Size(86, 20)
        Me.Label29.TabIndex = 196
        Me.Label29.Text = "Balance :"
        Me.Label29.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label26
        '
        Me.Label26.ForeColor = System.Drawing.Color.Black
        Me.Label26.Location = New System.Drawing.Point(13, 17)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(91, 20)
        Me.Label26.TabIndex = 183
        Me.Label26.Text = "Username :"
        Me.Label26.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'accountusername
        '
        Me.accountusername.ForeColor = System.Drawing.Color.Black
        Me.accountusername.Location = New System.Drawing.Point(110, 17)
        Me.accountusername.MaxLength = 20
        Me.accountusername.Name = "accountusername"
        Me.accountusername.Size = New System.Drawing.Size(209, 22)
        Me.accountusername.TabIndex = 182
        '
        'TabPage4
        '
        Me.TabPage4.BackColor = System.Drawing.SystemColors.Control
        Me.TabPage4.Controls.Add(Me.csystemappclose)
        Me.TabPage4.Controls.Add(Me.cturnonbtn)
        Me.TabPage4.Controls.Add(Me.cmaintenancebtn)
        Me.TabPage4.Controls.Add(Me.clogoffbtn)
        Me.TabPage4.Controls.Add(Me.crdv)
        Me.TabPage4.Controls.Add(Me.crefreshcon)
        Me.TabPage4.Controls.Add(Me.crestartbtn)
        Me.TabPage4.Controls.Add(Me.cterminatebtn)
        Me.TabPage4.Controls.Add(Me.clogoutbtn)
        Me.TabPage4.Controls.Add(Me.cturnoffbtn)
        Me.TabPage4.Location = New System.Drawing.Point(4, 26)
        Me.TabPage4.Name = "TabPage4"
        Me.TabPage4.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage4.Size = New System.Drawing.Size(443, 191)
        Me.TabPage4.TabIndex = 3
        Me.TabPage4.Text = "Command"
        '
        'csystemappclose
        '
        Me.csystemappclose.Activecolor = System.Drawing.Color.OrangeRed
        Me.csystemappclose.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.csystemappclose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.csystemappclose.BorderRadius = 0
        Me.csystemappclose.ButtonText = "Terminate system"
        Me.csystemappclose.Cursor = System.Windows.Forms.Cursors.Hand
        Me.csystemappclose.DisabledColor = System.Drawing.Color.Gray
        Me.csystemappclose.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.csystemappclose.Iconcolor = System.Drawing.Color.Transparent
        Me.csystemappclose.Iconimage = Nothing
        Me.csystemappclose.Iconimage_right = Nothing
        Me.csystemappclose.Iconimage_right_Selected = Nothing
        Me.csystemappclose.Iconimage_Selected = Nothing
        Me.csystemappclose.IconMarginLeft = 0
        Me.csystemappclose.IconMarginRight = 0
        Me.csystemappclose.IconRightVisible = False
        Me.csystemappclose.IconRightZoom = 0R
        Me.csystemappclose.IconVisible = False
        Me.csystemappclose.IconZoom = 90.0R
        Me.csystemappclose.IsTab = False
        Me.csystemappclose.Location = New System.Drawing.Point(224, 10)
        Me.csystemappclose.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.csystemappclose.Name = "csystemappclose"
        Me.csystemappclose.Normalcolor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.csystemappclose.OnHovercolor = System.Drawing.SystemColors.Highlight
        Me.csystemappclose.OnHoverTextColor = System.Drawing.Color.White
        Me.csystemappclose.selected = False
        Me.csystemappclose.Size = New System.Drawing.Size(105, 53)
        Me.csystemappclose.TabIndex = 188
        Me.csystemappclose.Text = "Terminate system"
        Me.csystemappclose.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.csystemappclose.Textcolor = System.Drawing.Color.White
        Me.csystemappclose.TextFont = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        '
        'cturnonbtn
        '
        Me.cturnonbtn.Activecolor = System.Drawing.Color.OrangeRed
        Me.cturnonbtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.cturnonbtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.cturnonbtn.BorderRadius = 0
        Me.cturnonbtn.ButtonText = "Turn on"
        Me.cturnonbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cturnonbtn.DisabledColor = System.Drawing.Color.Gray
        Me.cturnonbtn.Enabled = False
        Me.cturnonbtn.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cturnonbtn.Iconcolor = System.Drawing.Color.Transparent
        Me.cturnonbtn.Iconimage = Nothing
        Me.cturnonbtn.Iconimage_right = Nothing
        Me.cturnonbtn.Iconimage_right_Selected = Nothing
        Me.cturnonbtn.Iconimage_Selected = Nothing
        Me.cturnonbtn.IconMarginLeft = 0
        Me.cturnonbtn.IconMarginRight = 0
        Me.cturnonbtn.IconRightVisible = False
        Me.cturnonbtn.IconRightZoom = 0R
        Me.cturnonbtn.IconVisible = False
        Me.cturnonbtn.IconZoom = 90.0R
        Me.cturnonbtn.IsTab = False
        Me.cturnonbtn.Location = New System.Drawing.Point(224, 130)
        Me.cturnonbtn.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.cturnonbtn.Name = "cturnonbtn"
        Me.cturnonbtn.Normalcolor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.cturnonbtn.OnHovercolor = System.Drawing.SystemColors.Highlight
        Me.cturnonbtn.OnHoverTextColor = System.Drawing.Color.White
        Me.cturnonbtn.selected = False
        Me.cturnonbtn.Size = New System.Drawing.Size(105, 53)
        Me.cturnonbtn.TabIndex = 187
        Me.cturnonbtn.Text = "Turn on"
        Me.cturnonbtn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cturnonbtn.Textcolor = System.Drawing.Color.White
        Me.cturnonbtn.TextFont = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        '
        'cmaintenancebtn
        '
        Me.cmaintenancebtn.Activecolor = System.Drawing.Color.OrangeRed
        Me.cmaintenancebtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.cmaintenancebtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.cmaintenancebtn.BorderRadius = 0
        Me.cmaintenancebtn.ButtonText = "Maintenance"
        Me.cmaintenancebtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmaintenancebtn.DisabledColor = System.Drawing.Color.Gray
        Me.cmaintenancebtn.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmaintenancebtn.Iconcolor = System.Drawing.Color.Transparent
        Me.cmaintenancebtn.Iconimage = Nothing
        Me.cmaintenancebtn.Iconimage_right = Nothing
        Me.cmaintenancebtn.Iconimage_right_Selected = Nothing
        Me.cmaintenancebtn.Iconimage_Selected = Nothing
        Me.cmaintenancebtn.IconMarginLeft = 0
        Me.cmaintenancebtn.IconMarginRight = 0
        Me.cmaintenancebtn.IconRightVisible = False
        Me.cmaintenancebtn.IconRightZoom = 0R
        Me.cmaintenancebtn.IconVisible = False
        Me.cmaintenancebtn.IconZoom = 90.0R
        Me.cmaintenancebtn.IsTab = False
        Me.cmaintenancebtn.Location = New System.Drawing.Point(115, 70)
        Me.cmaintenancebtn.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.cmaintenancebtn.Name = "cmaintenancebtn"
        Me.cmaintenancebtn.Normalcolor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.cmaintenancebtn.OnHovercolor = System.Drawing.SystemColors.Highlight
        Me.cmaintenancebtn.OnHoverTextColor = System.Drawing.Color.White
        Me.cmaintenancebtn.selected = False
        Me.cmaintenancebtn.Size = New System.Drawing.Size(105, 53)
        Me.cmaintenancebtn.TabIndex = 186
        Me.cmaintenancebtn.Text = "Maintenance"
        Me.cmaintenancebtn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cmaintenancebtn.Textcolor = System.Drawing.Color.White
        Me.cmaintenancebtn.TextFont = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        '
        'clogoffbtn
        '
        Me.clogoffbtn.Activecolor = System.Drawing.Color.OrangeRed
        Me.clogoffbtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.clogoffbtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.clogoffbtn.BorderRadius = 0
        Me.clogoffbtn.ButtonText = "Log off"
        Me.clogoffbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.clogoffbtn.DisabledColor = System.Drawing.Color.Gray
        Me.clogoffbtn.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.clogoffbtn.Iconcolor = System.Drawing.Color.Transparent
        Me.clogoffbtn.Iconimage = Nothing
        Me.clogoffbtn.Iconimage_right = Nothing
        Me.clogoffbtn.Iconimage_right_Selected = Nothing
        Me.clogoffbtn.Iconimage_Selected = Nothing
        Me.clogoffbtn.IconMarginLeft = 0
        Me.clogoffbtn.IconMarginRight = 0
        Me.clogoffbtn.IconRightVisible = False
        Me.clogoffbtn.IconRightZoom = 0R
        Me.clogoffbtn.IconVisible = False
        Me.clogoffbtn.IconZoom = 90.0R
        Me.clogoffbtn.IsTab = False
        Me.clogoffbtn.Location = New System.Drawing.Point(5, 130)
        Me.clogoffbtn.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.clogoffbtn.Name = "clogoffbtn"
        Me.clogoffbtn.Normalcolor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.clogoffbtn.OnHovercolor = System.Drawing.SystemColors.Highlight
        Me.clogoffbtn.OnHoverTextColor = System.Drawing.Color.White
        Me.clogoffbtn.selected = False
        Me.clogoffbtn.Size = New System.Drawing.Size(105, 53)
        Me.clogoffbtn.TabIndex = 185
        Me.clogoffbtn.Text = "Log off"
        Me.clogoffbtn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.clogoffbtn.Textcolor = System.Drawing.Color.White
        Me.clogoffbtn.TextFont = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        '
        'crdv
        '
        Me.crdv.Activecolor = System.Drawing.Color.OrangeRed
        Me.crdv.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.crdv.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.crdv.BorderRadius = 0
        Me.crdv.ButtonText = "Run desktop view"
        Me.crdv.Cursor = System.Windows.Forms.Cursors.Hand
        Me.crdv.DisabledColor = System.Drawing.Color.Gray
        Me.crdv.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.crdv.Iconcolor = System.Drawing.Color.Transparent
        Me.crdv.Iconimage = Nothing
        Me.crdv.Iconimage_right = Nothing
        Me.crdv.Iconimage_right_Selected = Nothing
        Me.crdv.Iconimage_Selected = Nothing
        Me.crdv.IconMarginLeft = 0
        Me.crdv.IconMarginRight = 0
        Me.crdv.IconRightVisible = False
        Me.crdv.IconRightZoom = 0R
        Me.crdv.IconVisible = False
        Me.crdv.IconZoom = 90.0R
        Me.crdv.IsTab = False
        Me.crdv.Location = New System.Drawing.Point(224, 70)
        Me.crdv.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.crdv.Name = "crdv"
        Me.crdv.Normalcolor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.crdv.OnHovercolor = System.Drawing.SystemColors.Highlight
        Me.crdv.OnHoverTextColor = System.Drawing.Color.White
        Me.crdv.selected = False
        Me.crdv.Size = New System.Drawing.Size(105, 53)
        Me.crdv.TabIndex = 184
        Me.crdv.Text = "Run desktop view"
        Me.crdv.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.crdv.Textcolor = System.Drawing.Color.White
        Me.crdv.TextFont = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        '
        'crefreshcon
        '
        Me.crefreshcon.Activecolor = System.Drawing.Color.OrangeRed
        Me.crefreshcon.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.crefreshcon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.crefreshcon.BorderRadius = 0
        Me.crefreshcon.ButtonText = "Refresh connection"
        Me.crefreshcon.Cursor = System.Windows.Forms.Cursors.Hand
        Me.crefreshcon.DisabledColor = System.Drawing.Color.Gray
        Me.crefreshcon.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.crefreshcon.Iconcolor = System.Drawing.Color.Transparent
        Me.crefreshcon.Iconimage = Nothing
        Me.crefreshcon.Iconimage_right = Nothing
        Me.crefreshcon.Iconimage_right_Selected = Nothing
        Me.crefreshcon.Iconimage_Selected = Nothing
        Me.crefreshcon.IconMarginLeft = 0
        Me.crefreshcon.IconMarginRight = 0
        Me.crefreshcon.IconRightVisible = False
        Me.crefreshcon.IconRightZoom = 0R
        Me.crefreshcon.IconVisible = False
        Me.crefreshcon.IconZoom = 90.0R
        Me.crefreshcon.IsTab = False
        Me.crefreshcon.Location = New System.Drawing.Point(115, 130)
        Me.crefreshcon.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.crefreshcon.Name = "crefreshcon"
        Me.crefreshcon.Normalcolor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.crefreshcon.OnHovercolor = System.Drawing.SystemColors.Highlight
        Me.crefreshcon.OnHoverTextColor = System.Drawing.Color.White
        Me.crefreshcon.selected = False
        Me.crefreshcon.Size = New System.Drawing.Size(105, 53)
        Me.crefreshcon.TabIndex = 183
        Me.crefreshcon.Text = "Refresh connection"
        Me.crefreshcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.crefreshcon.Textcolor = System.Drawing.Color.White
        Me.crefreshcon.TextFont = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        '
        'crestartbtn
        '
        Me.crestartbtn.Activecolor = System.Drawing.Color.OrangeRed
        Me.crestartbtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.crestartbtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.crestartbtn.BorderRadius = 0
        Me.crestartbtn.ButtonText = "Restart"
        Me.crestartbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.crestartbtn.DisabledColor = System.Drawing.Color.Gray
        Me.crestartbtn.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.crestartbtn.Iconcolor = System.Drawing.Color.Transparent
        Me.crestartbtn.Iconimage = Nothing
        Me.crestartbtn.Iconimage_right = Nothing
        Me.crestartbtn.Iconimage_right_Selected = Nothing
        Me.crestartbtn.Iconimage_Selected = Nothing
        Me.crestartbtn.IconMarginLeft = 0
        Me.crestartbtn.IconMarginRight = 0
        Me.crestartbtn.IconRightVisible = False
        Me.crestartbtn.IconRightZoom = 0R
        Me.crestartbtn.IconVisible = False
        Me.crestartbtn.IconZoom = 90.0R
        Me.crestartbtn.IsTab = False
        Me.crestartbtn.Location = New System.Drawing.Point(5, 70)
        Me.crestartbtn.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.crestartbtn.Name = "crestartbtn"
        Me.crestartbtn.Normalcolor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.crestartbtn.OnHovercolor = System.Drawing.SystemColors.Highlight
        Me.crestartbtn.OnHoverTextColor = System.Drawing.Color.White
        Me.crestartbtn.selected = False
        Me.crestartbtn.Size = New System.Drawing.Size(105, 53)
        Me.crestartbtn.TabIndex = 174
        Me.crestartbtn.Text = "Restart"
        Me.crestartbtn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.crestartbtn.Textcolor = System.Drawing.Color.White
        Me.crestartbtn.TextFont = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        '
        'cterminatebtn
        '
        Me.cterminatebtn.Activecolor = System.Drawing.Color.OrangeRed
        Me.cterminatebtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.cterminatebtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.cterminatebtn.BorderRadius = 0
        Me.cterminatebtn.ButtonText = "Terminate"
        Me.cterminatebtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cterminatebtn.DisabledColor = System.Drawing.Color.Gray
        Me.cterminatebtn.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cterminatebtn.Iconcolor = System.Drawing.Color.Transparent
        Me.cterminatebtn.Iconimage = Nothing
        Me.cterminatebtn.Iconimage_right = Nothing
        Me.cterminatebtn.Iconimage_right_Selected = Nothing
        Me.cterminatebtn.Iconimage_Selected = Nothing
        Me.cterminatebtn.IconMarginLeft = 0
        Me.cterminatebtn.IconMarginRight = 0
        Me.cterminatebtn.IconRightVisible = False
        Me.cterminatebtn.IconRightZoom = 0R
        Me.cterminatebtn.IconVisible = False
        Me.cterminatebtn.IconZoom = 90.0R
        Me.cterminatebtn.IsTab = False
        Me.cterminatebtn.Location = New System.Drawing.Point(115, 10)
        Me.cterminatebtn.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.cterminatebtn.Name = "cterminatebtn"
        Me.cterminatebtn.Normalcolor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.cterminatebtn.OnHovercolor = System.Drawing.SystemColors.Highlight
        Me.cterminatebtn.OnHoverTextColor = System.Drawing.Color.White
        Me.cterminatebtn.selected = False
        Me.cterminatebtn.Size = New System.Drawing.Size(105, 53)
        Me.cterminatebtn.TabIndex = 180
        Me.cterminatebtn.Text = "Terminate"
        Me.cterminatebtn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cterminatebtn.Textcolor = System.Drawing.Color.White
        Me.cterminatebtn.TextFont = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        '
        'clogoutbtn
        '
        Me.clogoutbtn.Activecolor = System.Drawing.Color.OrangeRed
        Me.clogoutbtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.clogoutbtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.clogoutbtn.BorderRadius = 0
        Me.clogoutbtn.ButtonText = "Logout"
        Me.clogoutbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.clogoutbtn.DisabledColor = System.Drawing.Color.Gray
        Me.clogoutbtn.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.clogoutbtn.Iconcolor = System.Drawing.Color.Transparent
        Me.clogoutbtn.Iconimage = Nothing
        Me.clogoutbtn.Iconimage_right = Nothing
        Me.clogoutbtn.Iconimage_right_Selected = Nothing
        Me.clogoutbtn.Iconimage_Selected = Nothing
        Me.clogoutbtn.IconMarginLeft = 0
        Me.clogoutbtn.IconMarginRight = 0
        Me.clogoutbtn.IconRightVisible = False
        Me.clogoutbtn.IconRightZoom = 0R
        Me.clogoutbtn.IconVisible = False
        Me.clogoutbtn.IconZoom = 90.0R
        Me.clogoutbtn.IsTab = False
        Me.clogoutbtn.Location = New System.Drawing.Point(333, 10)
        Me.clogoutbtn.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.clogoutbtn.Name = "clogoutbtn"
        Me.clogoutbtn.Normalcolor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.clogoutbtn.OnHovercolor = System.Drawing.SystemColors.Highlight
        Me.clogoutbtn.OnHoverTextColor = System.Drawing.Color.White
        Me.clogoutbtn.selected = False
        Me.clogoutbtn.Size = New System.Drawing.Size(105, 53)
        Me.clogoutbtn.TabIndex = 176
        Me.clogoutbtn.Text = "Logout"
        Me.clogoutbtn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.clogoutbtn.Textcolor = System.Drawing.Color.White
        Me.clogoutbtn.TextFont = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        '
        'cturnoffbtn
        '
        Me.cturnoffbtn.Activecolor = System.Drawing.Color.OrangeRed
        Me.cturnoffbtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.cturnoffbtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.cturnoffbtn.BorderRadius = 0
        Me.cturnoffbtn.ButtonText = "Turn off"
        Me.cturnoffbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cturnoffbtn.DisabledColor = System.Drawing.Color.Gray
        Me.cturnoffbtn.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cturnoffbtn.Iconcolor = System.Drawing.Color.Transparent
        Me.cturnoffbtn.Iconimage = Nothing
        Me.cturnoffbtn.Iconimage_right = Nothing
        Me.cturnoffbtn.Iconimage_right_Selected = Nothing
        Me.cturnoffbtn.Iconimage_Selected = Nothing
        Me.cturnoffbtn.IconMarginLeft = 0
        Me.cturnoffbtn.IconMarginRight = 0
        Me.cturnoffbtn.IconRightVisible = False
        Me.cturnoffbtn.IconRightZoom = 0R
        Me.cturnoffbtn.IconVisible = False
        Me.cturnoffbtn.IconZoom = 90.0R
        Me.cturnoffbtn.IsTab = False
        Me.cturnoffbtn.Location = New System.Drawing.Point(5, 10)
        Me.cturnoffbtn.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.cturnoffbtn.Name = "cturnoffbtn"
        Me.cturnoffbtn.Normalcolor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.cturnoffbtn.OnHovercolor = System.Drawing.SystemColors.Highlight
        Me.cturnoffbtn.OnHoverTextColor = System.Drawing.Color.White
        Me.cturnoffbtn.selected = False
        Me.cturnoffbtn.Size = New System.Drawing.Size(105, 53)
        Me.cturnoffbtn.TabIndex = 178
        Me.cturnoffbtn.Text = "Turn off"
        Me.cturnoffbtn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.cturnoffbtn.Textcolor = System.Drawing.Color.White
        Me.cturnoffbtn.TextFont = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        '
        'TabPage3
        '
        Me.TabPage3.BackColor = System.Drawing.SystemColors.Control
        Me.TabPage3.Controls.Add(Me.Label5)
        Me.TabPage3.Controls.Add(Me.autooffswitch)
        Me.TabPage3.Controls.Add(Me.regportnumber)
        Me.TabPage3.Controls.Add(Me.currentmode)
        Me.TabPage3.Controls.Add(Me.saveconfigbtn)
        Me.TabPage3.Controls.Add(Me.Label8)
        Me.TabPage3.Controls.Add(Me.regnumber)
        Me.TabPage3.Controls.Add(Me.Label44)
        Me.TabPage3.Controls.Add(Me.regautoofftime)
        Me.TabPage3.Controls.Add(Me.Label40)
        Me.TabPage3.Controls.Add(Me.Label9)
        Me.TabPage3.Controls.Add(Me.regmac)
        Me.TabPage3.Controls.Add(Me.Label7)
        Me.TabPage3.Controls.Add(Me.Label11)
        Me.TabPage3.Location = New System.Drawing.Point(4, 26)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage3.Size = New System.Drawing.Size(443, 191)
        Me.TabPage3.TabIndex = 2
        Me.TabPage3.Text = "Configuration"
        '
        'Label5
        '
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(19, 142)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(122, 20)
        Me.Label5.TabIndex = 206
        Me.Label5.Text = "if remain idle for :"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'autooffswitch
        '
        Me.autooffswitch.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.autooffswitch.BorderRadius = 0
        Me.autooffswitch.Cursor = System.Windows.Forms.Cursors.Hand
        Me.autooffswitch.ForeColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.autooffswitch.Location = New System.Drawing.Point(118, 116)
        Me.autooffswitch.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.autooffswitch.Name = "autooffswitch"
        Me.autooffswitch.Oncolor = System.Drawing.Color.SeaGreen
        Me.autooffswitch.Onoffcolor = System.Drawing.Color.DarkGray
        Me.autooffswitch.Size = New System.Drawing.Size(51, 19)
        Me.autooffswitch.TabIndex = 205
        Me.autooffswitch.Textcolor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.autooffswitch.Value = True
        '
        'regportnumber
        '
        Me.regportnumber.BackColor = System.Drawing.Color.White
        Me.regportnumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.regportnumber.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.regportnumber.ForeColor = System.Drawing.Color.Black
        Me.regportnumber.Location = New System.Drawing.Point(118, 63)
        Me.regportnumber.MaxLength = 5
        Me.regportnumber.Name = "regportnumber"
        Me.regportnumber.Size = New System.Drawing.Size(125, 23)
        Me.regportnumber.TabIndex = 195
        Me.regportnumber.Text = "-"
        Me.regportnumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'currentmode
        '
        Me.currentmode.BackColor = System.Drawing.Color.White
        Me.currentmode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.currentmode.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.currentmode.ForeColor = System.Drawing.Color.Black
        Me.currentmode.Location = New System.Drawing.Point(118, 88)
        Me.currentmode.Name = "currentmode"
        Me.currentmode.Size = New System.Drawing.Size(178, 24)
        Me.currentmode.TabIndex = 204
        Me.currentmode.Text = "-"
        Me.currentmode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'saveconfigbtn
        '
        Me.saveconfigbtn.BackColor = System.Drawing.Color.White
        Me.saveconfigbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.saveconfigbtn.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.saveconfigbtn.ForeColor = System.Drawing.Color.Black
        Me.saveconfigbtn.Location = New System.Drawing.Point(317, 154)
        Me.saveconfigbtn.Name = "saveconfigbtn"
        Me.saveconfigbtn.Size = New System.Drawing.Size(112, 33)
        Me.saveconfigbtn.TabIndex = 203
        Me.saveconfigbtn.Text = "Save changes"
        Me.saveconfigbtn.UseVisualStyleBackColor = False
        '
        'Label8
        '
        Me.Label8.ForeColor = System.Drawing.Color.Black
        Me.Label8.Location = New System.Drawing.Point(67, 63)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(45, 19)
        Me.Label8.TabIndex = 194
        Me.Label8.Text = "Port :"
        Me.Label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'regnumber
        '
        Me.regnumber.BackColor = System.Drawing.Color.White
        Me.regnumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.regnumber.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.regnumber.ForeColor = System.Drawing.Color.Black
        Me.regnumber.Location = New System.Drawing.Point(118, 38)
        Me.regnumber.MaxLength = 2
        Me.regnumber.Name = "regnumber"
        Me.regnumber.Size = New System.Drawing.Size(125, 23)
        Me.regnumber.TabIndex = 192
        Me.regnumber.Text = "-"
        Me.regnumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label44
        '
        Me.Label44.ForeColor = System.Drawing.Color.Black
        Me.Label44.Location = New System.Drawing.Point(14, 38)
        Me.Label44.Name = "Label44"
        Me.Label44.Size = New System.Drawing.Size(98, 19)
        Me.Label44.TabIndex = 191
        Me.Label44.Text = "Computer no. :"
        Me.Label44.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'regautoofftime
        '
        Me.regautoofftime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.regautoofftime.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.regautoofftime.ForeColor = System.Drawing.Color.Black
        Me.regautoofftime.Location = New System.Drawing.Point(144, 143)
        Me.regautoofftime.MaxLength = 2
        Me.regautoofftime.Name = "regautoofftime"
        Me.regautoofftime.Size = New System.Drawing.Size(45, 23)
        Me.regautoofftime.TabIndex = 189
        Me.regautoofftime.Text = "2"
        Me.regautoofftime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label40
        '
        Me.Label40.ForeColor = System.Drawing.Color.Black
        Me.Label40.Location = New System.Drawing.Point(16, 114)
        Me.Label40.Name = "Label40"
        Me.Label40.Size = New System.Drawing.Size(96, 20)
        Me.Label40.TabIndex = 185
        Me.Label40.Text = "Auto off :"
        Me.Label40.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label9
        '
        Me.Label9.ForeColor = System.Drawing.Color.Black
        Me.Label9.Location = New System.Drawing.Point(58, 88)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(54, 20)
        Me.Label9.TabIndex = 183
        Me.Label9.Text = "Mode :"
        Me.Label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'regmac
        '
        Me.regmac.BackColor = System.Drawing.Color.White
        Me.regmac.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.regmac.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.regmac.ForeColor = System.Drawing.Color.Black
        Me.regmac.Location = New System.Drawing.Point(118, 12)
        Me.regmac.Name = "regmac"
        Me.regmac.Size = New System.Drawing.Size(178, 24)
        Me.regmac.TabIndex = 180
        Me.regmac.Text = "-"
        Me.regmac.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label7
        '
        Me.Label7.ForeColor = System.Drawing.Color.Black
        Me.Label7.Location = New System.Drawing.Point(16, 12)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(96, 20)
        Me.Label7.TabIndex = 181
        Me.Label7.Text = "MAC address :"
        Me.Label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label11
        '
        Me.Label11.BackColor = System.Drawing.SystemColors.Control
        Me.Label11.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.Black
        Me.Label11.Location = New System.Drawing.Point(192, 141)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(61, 27)
        Me.Label11.TabIndex = 190
        Me.Label11.Text = "min(s)."
        Me.Label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'selectedpcnumber
        '
        Me.selectedpcnumber.AutoSize = True
        Me.selectedpcnumber.Location = New System.Drawing.Point(39, 0)
        Me.selectedpcnumber.Name = "selectedpcnumber"
        Me.selectedpcnumber.Size = New System.Drawing.Size(21, 22)
        Me.selectedpcnumber.TabIndex = 0
        Me.selectedpcnumber.Text = "1"
        '
        'refresher
        '
        Me.refresher.Interval = 700
        '
        'controller
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(486, 320)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.closebtn)
        Me.Controls.Add(Me.header)
        Me.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "controller"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "controller"
        CType(Me.closebtn, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.TabControl1.ResumeLayout(False)
        Me.TabPage5.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.TabPage1.PerformLayout()
        CType(Me.datagridview1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage2.ResumeLayout(False)
        Me.TabPage2.PerformLayout()
        Me.TabPage4.ResumeLayout(False)
        Me.TabPage3.ResumeLayout(False)
        Me.TabPage3.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents closebtn As Bunifu.Framework.UI.BunifuImageButton
    Friend WithEvents header As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents BunifuDragControl1 As Bunifu.Framework.UI.BunifuDragControl
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents connectionstatus As Label
    Friend WithEvents selectedpcnumber As Label
    Friend WithEvents equivalenttime As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents loadquantity As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents promoselector As ComboBox
    Friend WithEvents currentuser As Label
    Friend WithEvents state As Label
    Friend WithEvents Label24 As Label
    Friend WithEvents equivpoints As Label
    Friend WithEvents Label23 As Label
    Friend WithEvents unitprice As Label
    Friend WithEvents cterminatebtn As Bunifu.Framework.UI.BunifuFlatButton
    Friend WithEvents cturnoffbtn As Bunifu.Framework.UI.BunifuFlatButton
    Friend WithEvents autologinbtn As Bunifu.Framework.UI.BunifuFlatButton
    Friend WithEvents clogoutbtn As Bunifu.Framework.UI.BunifuFlatButton
    Friend WithEvents crestartbtn As Bunifu.Framework.UI.BunifuFlatButton
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents currentstatus As Label
    Friend WithEvents Label31 As Label
    Friend WithEvents Label27 As Label
    Friend WithEvents currentbalance As Label
    Friend WithEvents Label29 As Label
    Friend WithEvents Label26 As Label
    Friend WithEvents accountusername As TextBox
    Friend WithEvents TabPage4 As TabPage
    Friend WithEvents TabPage5 As TabPage
    Friend WithEvents Label42 As Label
    Friend WithEvents Label43 As Label
    Friend WithEvents Label38 As Label
    Friend WithEvents Label39 As Label
    Friend WithEvents logintime As Label
    Friend WithEvents Label37 As Label
    Friend WithEvents Label35 As Label
    Friend WithEvents Label34 As Label
    Friend WithEvents Label33 As Label
    Friend WithEvents clogoffbtn As Bunifu.Framework.UI.BunifuFlatButton
    Friend WithEvents crdv As Bunifu.Framework.UI.BunifuFlatButton
    Friend WithEvents crefreshcon As Bunifu.Framework.UI.BunifuFlatButton
    Friend WithEvents remainingtime As Label
    Friend WithEvents usedtime As Label
    Friend WithEvents loginbtn As Button
    Friend WithEvents saveconfigbtn As Button
    Friend WithEvents regportnumber As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents regnumber As TextBox
    Friend WithEvents Label44 As Label
    Friend WithEvents regautoofftime As TextBox
    Friend WithEvents Label40 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents regmac As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents refresher As Timer
    Friend WithEvents cmaintenancebtn As Bunifu.Framework.UI.BunifuFlatButton
    Friend WithEvents Label3 As Label
    Friend WithEvents totaltime As Label
    Friend WithEvents clientacctloginbtn As Bunifu.Framework.UI.BunifuFlatButton
    Friend WithEvents Label4 As Label
    Friend WithEvents totalprice As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents datagridview1 As DataGridView
    Friend WithEvents accountpassword As TextBox
    Friend WithEvents csystemappclose As Bunifu.Framework.UI.BunifuFlatButton
    Friend WithEvents cturnonbtn As Bunifu.Framework.UI.BunifuFlatButton
    Friend WithEvents useremtime As CheckBox
    Friend WithEvents currentmode As Label
    Friend WithEvents autooffswitch As Bunifu.Framework.UI.BunifuSwitch
    Friend WithEvents Label5 As Label
End Class
