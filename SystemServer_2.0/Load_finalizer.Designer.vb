<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Load_finalizer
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
        Me.notifiercolor = New System.Windows.Forms.Label()
        Me.clientusername = New System.Windows.Forms.Label()
        Me.continueloadbtn = New System.Windows.Forms.Button()
        Me.cancelloadbtn = New System.Windows.Forms.Button()
        Me.loadname = New System.Windows.Forms.Label()
        Me.notifier = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'notifiercolor
        '
        Me.notifiercolor.BackColor = System.Drawing.Color.DodgerBlue
        Me.notifiercolor.Location = New System.Drawing.Point(0, 0)
        Me.notifiercolor.Name = "notifiercolor"
        Me.notifiercolor.Size = New System.Drawing.Size(470, 125)
        Me.notifiercolor.TabIndex = 0
        '
        'clientusername
        '
        Me.clientusername.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.clientusername.Font = New System.Drawing.Font("Century Gothic", 48.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.clientusername.ForeColor = System.Drawing.Color.White
        Me.clientusername.Location = New System.Drawing.Point(0, 125)
        Me.clientusername.Name = "clientusername"
        Me.clientusername.Size = New System.Drawing.Size(470, 100)
        Me.clientusername.TabIndex = 1
        Me.clientusername.Text = "Kingme"
        Me.clientusername.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'continueloadbtn
        '
        Me.continueloadbtn.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.continueloadbtn.Location = New System.Drawing.Point(214, 235)
        Me.continueloadbtn.Name = "continueloadbtn"
        Me.continueloadbtn.Size = New System.Drawing.Size(244, 34)
        Me.continueloadbtn.TabIndex = 2
        Me.continueloadbtn.Text = "Continue"
        Me.continueloadbtn.UseVisualStyleBackColor = True
        '
        'cancelloadbtn
        '
        Me.cancelloadbtn.Location = New System.Drawing.Point(86, 235)
        Me.cancelloadbtn.Name = "cancelloadbtn"
        Me.cancelloadbtn.Size = New System.Drawing.Size(122, 34)
        Me.cancelloadbtn.TabIndex = 3
        Me.cancelloadbtn.Text = "Cancel"
        Me.cancelloadbtn.UseVisualStyleBackColor = True
        '
        'loadname
        '
        Me.loadname.BackColor = System.Drawing.Color.DodgerBlue
        Me.loadname.Font = New System.Drawing.Font("Century Gothic", 26.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.loadname.ForeColor = System.Drawing.Color.Chartreuse
        Me.loadname.Location = New System.Drawing.Point(12, 60)
        Me.loadname.Name = "loadname"
        Me.loadname.Size = New System.Drawing.Size(446, 63)
        Me.loadname.TabIndex = 5
        Me.loadname.Text = "Regular 15"
        Me.loadname.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'notifier
        '
        Me.notifier.BackColor = System.Drawing.Color.DodgerBlue
        Me.notifier.Font = New System.Drawing.Font("Century Gothic", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.notifier.ForeColor = System.Drawing.Color.White
        Me.notifier.Location = New System.Drawing.Point(10, 8)
        Me.notifier.Name = "notifier"
        Me.notifier.Size = New System.Drawing.Size(448, 51)
        Me.notifier.TabIndex = 4
        Me.notifier.Text = "Load Up"
        Me.notifier.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Load_finalizer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.OrangeRed
        Me.ClientSize = New System.Drawing.Size(470, 281)
        Me.Controls.Add(Me.loadname)
        Me.Controls.Add(Me.notifier)
        Me.Controls.Add(Me.cancelloadbtn)
        Me.Controls.Add(Me.continueloadbtn)
        Me.Controls.Add(Me.clientusername)
        Me.Controls.Add(Me.notifiercolor)
        Me.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "Load_finalizer"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Load_finalizer"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents notifiercolor As Label
    Friend WithEvents clientusername As Label
    Friend WithEvents continueloadbtn As Button
    Friend WithEvents cancelloadbtn As Button
    Friend WithEvents loadname As Label
    Friend WithEvents notifier As Label
End Class
