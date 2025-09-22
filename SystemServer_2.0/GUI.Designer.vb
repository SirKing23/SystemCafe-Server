<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class GUI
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(GUI))
        Me.maincontrolpanel = New System.Windows.Forms.Panel()
        Me.header = New System.Windows.Forms.Panel()
        Me.selectedpc = New System.Windows.Forms.Label()
        Me.minimizebtn = New Bunifu.Framework.UI.BunifuImageButton()
        Me.closebtn = New Bunifu.Framework.UI.BunifuImageButton()
        Me.timerpanel = New System.Windows.Forms.Panel()
        Me.createpc = New System.Windows.Forms.Timer(Me.components)
        Me.header.SuspendLayout()
        CType(Me.minimizebtn, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.closebtn, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'maincontrolpanel
        '
        Me.maincontrolpanel.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.maincontrolpanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.maincontrolpanel.Dock = System.Windows.Forms.DockStyle.Left
        Me.maincontrolpanel.Location = New System.Drawing.Point(0, 64)
        Me.maincontrolpanel.Name = "maincontrolpanel"
        Me.maincontrolpanel.Size = New System.Drawing.Size(291, 840)
        Me.maincontrolpanel.TabIndex = 168
        '
        'header
        '
        Me.header.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.header.Controls.Add(Me.selectedpc)
        Me.header.Controls.Add(Me.minimizebtn)
        Me.header.Controls.Add(Me.closebtn)
        Me.header.Dock = System.Windows.Forms.DockStyle.Top
        Me.header.Location = New System.Drawing.Point(0, 0)
        Me.header.Name = "header"
        Me.header.Size = New System.Drawing.Size(1604, 64)
        Me.header.TabIndex = 171
        '
        'selectedpc
        '
        Me.selectedpc.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.selectedpc.ForeColor = System.Drawing.Color.White
        Me.selectedpc.Location = New System.Drawing.Point(1583, -20)
        Me.selectedpc.Name = "selectedpc"
        Me.selectedpc.Size = New System.Drawing.Size(166, 96)
        Me.selectedpc.TabIndex = 169
        Me.selectedpc.Text = "1"
        Me.selectedpc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'minimizebtn
        '
        Me.minimizebtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.minimizebtn.Image = CType(resources.GetObject("minimizebtn.Image"), System.Drawing.Image)
        Me.minimizebtn.ImageActive = Nothing
        Me.minimizebtn.InitialImage = CType(resources.GetObject("minimizebtn.InitialImage"), System.Drawing.Image)
        Me.minimizebtn.Location = New System.Drawing.Point(1811, 33)
        Me.minimizebtn.Name = "minimizebtn"
        Me.minimizebtn.Size = New System.Drawing.Size(40, 24)
        Me.minimizebtn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.minimizebtn.TabIndex = 169
        Me.minimizebtn.TabStop = False
        Me.minimizebtn.Zoom = 10
        '
        'closebtn
        '
        Me.closebtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.closebtn.Image = CType(resources.GetObject("closebtn.Image"), System.Drawing.Image)
        Me.closebtn.ImageActive = Nothing
        Me.closebtn.InitialImage = CType(resources.GetObject("closebtn.InitialImage"), System.Drawing.Image)
        Me.closebtn.Location = New System.Drawing.Point(1857, 12)
        Me.closebtn.Name = "closebtn"
        Me.closebtn.Size = New System.Drawing.Size(40, 40)
        Me.closebtn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.closebtn.TabIndex = 168
        Me.closebtn.TabStop = False
        Me.closebtn.Zoom = 10
        '
        'timerpanel
        '
        Me.timerpanel.BackColor = System.Drawing.Color.White
        Me.timerpanel.Location = New System.Drawing.Point(291, 64)
        Me.timerpanel.Name = "timerpanel"
        Me.timerpanel.Size = New System.Drawing.Size(1030, 1020)
        Me.timerpanel.TabIndex = 170
        '
        'createpc
        '
        Me.createpc.Enabled = True
        '
        'GUI
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(49, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1604, 904)
        Me.ControlBox = False
        Me.Controls.Add(Me.timerpanel)
        Me.Controls.Add(Me.maincontrolpanel)
        Me.Controls.Add(Me.header)
        Me.Font = New System.Drawing.Font("Century Gothic", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "GUI"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form1"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.header.ResumeLayout(False)
        CType(Me.minimizebtn, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.closebtn, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents maincontrolpanel As Panel
    Friend WithEvents header As Panel
    Friend WithEvents minimizebtn As Bunifu.Framework.UI.BunifuImageButton
    Friend WithEvents closebtn As Bunifu.Framework.UI.BunifuImageButton
    Friend WithEvents selectedpc As Label
    Friend WithEvents timerpanel As Panel
    Friend WithEvents createpc As Timer
End Class
