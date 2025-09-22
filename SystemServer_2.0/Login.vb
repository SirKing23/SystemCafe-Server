Public Class Login
    Private Sub close_Click(sender As Object, e As EventArgs) Handles closebtn.Click
        End
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles loginbtn.Click
        usernametxt.BackColor = Color.White
        passwordtxt.BackColor = Color.White
        If usernametxt.Text = "" Then
            msg.Text = "Please type in your username"
            usernametxt.BackColor = Color.Pink
        Else
            If passwordtxt.Text = "" Then
                msg.Text = "Please type in your password"
                passwordtxt.BackColor = Color.Pink
            Else
                connectionstat = 0
                logintimer.Enabled = True
            End If
        End If


    End Sub

    Private Sub Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'pagbukas ng login form gagana na ang timer. nakay timer ang code para malaman kung may connection 
    End Sub

    Dim connectionstat As Integer = 0
    Private Sub Connectiontester_Tick(sender As Object, e As EventArgs) Handles connectiontester.Tick
        loginbtn.Enabled = False
        Select Case connectionstat
            Case 0
                msg.Text = "Connecting please wait"
                connectionstat = connectionstat + 1
            Case 1
                msg.Text = "Connecting please wait."
                connectionstat = connectionstat + 1
            Case 2
                msg.Text = "Connecting please wait.."
                connectionstat = connectionstat + 1
            Case 3
                msg.Text = "Connecting please wait..."
                connectionstat = connectionstat + 1
            Case 4
                openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "Testconnectionstartup")


        End Select
    End Sub

    Private Sub Reconnectlink_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles reconnectlink.LinkClicked
        msg.Text = ""
        connectionstat = 0
        connectiontester.Enabled = True
        reconnectlink.Visible = False
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles logintimer.Tick


        Select Case connectionstat
            Case 0
                msg.Text = "Logging in please wait"
                connectionstat = connectionstat + 1
            Case 1
                msg.Text = "Logging in please wait."
                connectionstat = connectionstat + 1
            Case 2
                connectionstat = connectionstat + 1
                If usernametxt.Text & passwordtxt.Text = Defaultusername & defaultpassword Then
                    ' login as super user account
                    'dito lalabas si main gui
                    myusername = Defaultusername
                    mypassword = defaultpassword
                    myaccesslevel = "Super"
                    GUI.User.Text = "Super User"
                    GUI.logonas.Text = "Super User"
                    GUI.accesslevel.Text = "Super"
                    Addlogs("Welcome super user!")
                    GUI.Size = New Size(1366, 768)
                    Me.Close()
                Else
                    ' test muna connection kung online ang sql server. pag ok ang Testconnectionstartup, andun na ang code para sa paglogin ng account
                    ' mula sa database, pero kung hindi ok mag memesage galing sa try catch ng module sql na SUper user account lang ang
                    'pwedeng ilogin

                    openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "Loginaccount")
                End If
                connectionstat = 0
                logintimer.Enabled = False
        End Select

    End Sub

    Private Sub Usernametxt_TextChanged(sender As Object, e As EventArgs) Handles usernametxt.TextChanged

    End Sub

    Private Sub usernametxt_KeyPress(sender As Object, e As KeyPressEventArgs) Handles usernametxt.KeyPress

    End Sub

    Private Sub usernametxt_KeyDown(sender As Object, e As KeyEventArgs) Handles usernametxt.KeyDown
        If e.KeyCode = Keys.Enter Then
            loginbtn.PerformClick()
        End If
    End Sub

    Private Sub Passwordtxt_TextChanged(sender As Object, e As EventArgs) Handles passwordtxt.TextChanged

    End Sub

    Private Sub passwordtxt_KeyDown(sender As Object, e As KeyEventArgs) Handles passwordtxt.KeyDown
        If e.KeyCode = Keys.Enter Then
            loginbtn.PerformClick()
        End If
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs)

    End Sub
End Class