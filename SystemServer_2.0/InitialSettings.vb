Imports System.ComponentModel
Imports System.IO

Public Class InitialSettings
    Private Sub nextbtn_Click(sender As Object, e As EventArgs) Handles nextbtn.Click
        If nextbtn.Text = "Next >" Then
            set2.Location = set1.Location
        Else

            valueofblank = 0
            checknulltextbox(ip1)
            checknulltextbox(ip2)
            checknulltextbox(ip3)
            checknulltextbox(ip4)
            checknulltextbox(dbusername)
            checknulltextbox(dbpass)
            If valueofblank > 0 Then
                msg.Text = "Please fill up all the necessary information above"
            Else

                ' Try na iopen ang database
                dbip.Text = ip1.Text & "." & ip2.Text & "." & ip3.Text & "." & ip4.Text
                DBipReg = dbip.Text
                consuccess1.Text = ""
                consuccess1.Visible = True
                testconnection.Enabled = True
            End If
        End If
        Exit Sub

    End Sub

    Private Sub retrylaterbtn_Click(sender As Object, e As EventArgs)

    End Sub





    Private Sub serverport_KeyPress(sender As Object, e As KeyPressEventArgs)
        numbersonly(e)
    End Sub

    Private Sub prevbtn_Click(sender As Object, e As EventArgs) Handles prevbtn.Click
        set2.Location = set3.Location
    End Sub

    Private Sub InitialSettings_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ip1.Focus()
    End Sub



    Private Sub exitbtn_Click(sender As Object, e As EventArgs)

    End Sub


    Private Sub ip1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles ip1.KeyPress
        numbersonly(e)

    End Sub



    Private Sub ip2_KeyPress(sender As Object, e As KeyPressEventArgs) Handles ip2.KeyPress
        numbersonly(e)
    End Sub


    Private Sub ip3_KeyPress(sender As Object, e As KeyPressEventArgs) Handles ip3.KeyPress
        numbersonly(e)
    End Sub

    Private Sub ip4_TextChanged(sender As Object, e As EventArgs) Handles ip4.TextChanged
        If ip4.Text.Length = ip4.MaxLength Then
            dbusername.Focus()
        End If
        nextbtn.Text = "Connect"
        consuccess1.Visible = False
        testconnectcheck.Visible = False
    End Sub

    Private Sub ip4_KeyPress(sender As Object, e As KeyPressEventArgs) Handles ip4.KeyPress
        numbersonly(e)
    End Sub

    Private Sub ip1_TextChanged(sender As Object, e As EventArgs) Handles ip1.TextChanged
        If ip1.Text.Length = ip1.MaxLength Then
            ip2.Focus()
        End If
        nextbtn.Text = "Connect"
        consuccess1.Visible = False
        testconnectcheck.Visible = False
        ch1.Visible = False

    End Sub

    Private Sub ip2_TextChanged(sender As Object, e As EventArgs) Handles ip2.TextChanged
        If ip2.Text.Length = ip2.MaxLength Then
            ip3.Focus()
        End If
        nextbtn.Text = "Connect"
        consuccess1.Visible = False
        testconnectcheck.Visible = False
        testconnectcheck.Visible = False
        ch1.Visible = False
    End Sub

    Private Sub ip3_TextChanged(sender As Object, e As EventArgs) Handles ip3.TextChanged
        If ip3.Text.Length = ip3.MaxLength Then
            ip4.Focus()
        End If
        nextbtn.Text = "Connect"
        consuccess1.Visible = False
        testconnectcheck.Visible = False
        testconnectcheck.Visible = False
        ch1.Visible = False
    End Sub



    Private Sub msg_Click(sender As Object, e As EventArgs) Handles msg.Click

    End Sub

    Private Sub closebtn_Click(sender As Object, e As EventArgs) Handles closebtn.Click
        Dim res As Integer
        res = MsgBox("Server will not be configured and saved. Do you want to continue?", vbYesNo + vbQuestion, "Register")
        If res = vbYes Then

            End
        Else

        End If
    End Sub

    Private Sub continuebtn_Click(sender As Object, e As EventArgs) Handles continuebtn.Click
        closebtn.Visible = True
        initialbox.SendToBack()
        continuebtn.Visible = False
        set1.Location = initialbox.Location
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        continuebtn.Visible = True
        consuccess1.Text = ""
        set1.Location = set2.Location
        ip1.Text = ""
        ip2.Text = ""
        ip3.Text = ""
        ip4.Text = ""
        dbusername.Text = ""
        dbpass.Text = ""
        consuccess1.Visible = False
        testconnectcheck.Visible = False
        nextbtn.Text = "Connect"
        closebtn.Visible = False
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click


        valueofblank = 0
        checknulltextbox(defaultpass)
        checknulltextbox(defaultpass2)
        checknulltextbox(defaultusername)
        checknulltextbox(backuppath)
        If valueofblank > 0 Then
            msg.Text = "Please fill up all the necessary information above"

        Else
            If defaultpass.Text = defaultpass2.Text Then
                msg.Text = "Saving your settings..."

                ValueToRegistry = dbip.Text & "/" & dbusername.Text & "/" & dbpass.Text & "/" & defaultusername.Text & "/" & defaultpass2.Text & "/" & backuppath.Text & "/60/True"
                CreateRegistry()

                set3.Location = set2.Location
            Else
                defaultpass2.BackColor = Color.Pink
                defaultpass.BackColor = Color.Pink
                msg.Text = "Password do not match, please retype."
            End If
        End If




    End Sub
    Dim delayme As Integer = 0
    Private Sub tablescreator_Tick(sender As Object, e As EventArgs) Handles tablescreator.Tick
        Try
            Select Case delayme
                Case 1
                    dbmsg.Text = "Connecting to SQL Server..."
                Case 5
                    dbmsg.Text = "Checking pre installed database"
                Case 10
                    dbmsg.Text = "Checking pre installed database."
                Case 15
                    dbmsg.Text = "Checking pre installed database.."
                Case 20
                    dbmsg.Text = "Checking pre installed database..."

                Case 25
                    openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "TestDatabase")
                Case 30
                    dbmsg.Text = "Creating your database"
                Case 35
                    dbmsg.Text = "Creating your database."
                Case 40
                    dbmsg.Text = "Creating your database.."
                Case 45
                    dbmsg.Text = "Creating your database..."
                Case 50
                    openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, "Master", "CreateNewDatabase")

                Case 55
                    dbmsg.Text = "Database created successfully."
                Case 60
                    dbmsg.Text = "Creating your tables. "
                Case 65
                    dbmsg.Text = "Creating your tables.. "
                Case 70
                    dbmsg.Text = "Creating your tables... "
                Case 75
                    openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "CreateNewTables")

                Case 80
                    ch4.Visible = True
                    dbcheck2.Visible = True
                    dbcheck2.Visible = True
                    dbmsg.Text = "Saving your settings"
                Case 85
                    dbmsg.Text = "Saving your settings."
                Case 90
                    dbmsg.Text = "Saving your settings.."
                Case 95
                    dbmsg.Text = "Saving your settings..."
                Case 100
                    dbmsg.Text = "SQL server configuration success!"
                    congrats.Visible = True
                    tablescreator.Enabled = False
                    dbpercent.Text = delayme & "%"
                    success.Visible = True
                    closebtn.Visible = False
                    Exit Sub
            End Select

            delayme = delayme + 1
            If ProgressBar1.Value = 100 Then
            Else
                ProgressBar1.Value = ProgressBar1.Value + 1
                dbpercent.Text = delayme & "%"
            End If

        Catch ex As Exception
            MsgBox("There is an error in creating your database and tables! - " & ex.Message, vbCritical, "Database error")
        End Try


    End Sub

    Private Sub success_Click(sender As Object, e As EventArgs) Handles success.Click
        Me.TopMost = False
        Me.Close()
        GetRegistry()

    End Sub

    Private Sub dbusername_TextChanged(sender As Object, e As EventArgs) Handles dbusername.TextChanged
        nextbtn.Text = "Connect"
        consuccess1.Visible = False
        testconnectcheck.Visible = False
        testconnectcheck.Visible = False
        ch1.Visible = False
    End Sub

    Private Sub dbpass_TextChanged(sender As Object, e As EventArgs) Handles dbpass.TextChanged
        nextbtn.Text = "Connect"
        consuccess1.Visible = False
        testconnectcheck.Visible = False
        testconnectcheck.Visible = False
        ch1.Visible = False
    End Sub
    Dim delaytest As Integer = 0
    Private Sub testconnection_Tick(sender As Object, e As EventArgs) Handles testconnection.Tick
        Select Case delaytest
            Case 1
                msg.Text = ""
                consuccess1.Text = "Connecting"
            Case 3
                consuccess1.Text = "Connecting."
            Case 5
                consuccess1.Text = "Connecting.."
            Case 10
                consuccess1.Text = "Connecting..."
            Case 15
                openSQLserver(dbip.Text, dbusername.Text, dbpass.Text, "Master", "TestConnect")
                delaytest = 0
                testconnection.Enabled = False
        End Select
        delaytest = delaytest + 1
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        If dbpass.PasswordChar = "●" Then
            dbpass.PasswordChar = ""
            LinkLabel1.Text = "hide"
        Else
            dbpass.PasswordChar = "●"
            LinkLabel1.Text = "see"
        End If
    End Sub

    Private Sub ip1_KeyDown(sender As Object, e As KeyEventArgs) Handles ip1.KeyDown
        If e.KeyCode = Keys.Enter Then
            If nextbtn.Text = "Next >" Then
                set2.Location = set1.Location
            Else

                valueofblank = 0
                checknulltextbox(ip1)
                checknulltextbox(ip2)
                checknulltextbox(ip3)
                checknulltextbox(ip4)
                checknulltextbox(dbusername)
                checknulltextbox(dbpass)
                If valueofblank > 0 Then
                    msg.Text = "Please fill up all the necessary information above"
                Else

                    ' Try na iopen ang database
                    dbip.Text = ip1.Text & "." & ip2.Text & "." & ip3.Text & "." & ip4.Text
                    DBipReg = dbip.Text
                    consuccess1.Text = ""
                    consuccess1.Visible = True
                    testconnection.Enabled = True
                End If
            End If
            Exit Sub

        End If
    End Sub

    Private Sub ip2_KeyDown(sender As Object, e As KeyEventArgs) Handles ip2.KeyDown
        If e.KeyCode = Keys.Enter Then
            If nextbtn.Text = "Next >" Then
                set2.Location = set1.Location
            Else

                valueofblank = 0
                checknulltextbox(ip1)
                checknulltextbox(ip2)
                checknulltextbox(ip3)
                checknulltextbox(ip4)
                checknulltextbox(dbusername)
                checknulltextbox(dbpass)
                If valueofblank > 0 Then
                    msg.Text = "Please fill up all the necessary information above"
                Else

                    ' Try na iopen ang database
                    dbip.Text = ip1.Text & "." & ip2.Text & "." & ip3.Text & "." & ip4.Text
                    DBipReg = dbip.Text
                    consuccess1.Text = ""
                    consuccess1.Visible = True
                    testconnection.Enabled = True
                End If
            End If
            Exit Sub

        End If
    End Sub

    Private Sub ip3_KeyDown(sender As Object, e As KeyEventArgs) Handles ip3.KeyDown
        If e.KeyCode = Keys.Enter Then
            If nextbtn.Text = "Next >" Then
                set2.Location = set1.Location
            Else

                valueofblank = 0
                checknulltextbox(ip1)
                checknulltextbox(ip2)
                checknulltextbox(ip3)
                checknulltextbox(ip4)
                checknulltextbox(dbusername)
                checknulltextbox(dbpass)
                If valueofblank > 0 Then
                    msg.Text = "Please fill up all the necessary information above"
                Else

                    ' Try na iopen ang database
                    dbip.Text = ip1.Text & "." & ip2.Text & "." & ip3.Text & "." & ip4.Text
                    DBipReg = dbip.Text
                    consuccess1.Text = ""
                    consuccess1.Visible = True
                    testconnection.Enabled = True
                End If
            End If
            Exit Sub

        End If
    End Sub

    Private Sub ip4_KeyDown(sender As Object, e As KeyEventArgs) Handles ip4.KeyDown
        If e.KeyCode = Keys.Enter Then
            If nextbtn.Text = "Next >" Then
                set2.Location = set1.Location
            Else

                valueofblank = 0
                checknulltextbox(ip1)
                checknulltextbox(ip2)
                checknulltextbox(ip3)
                checknulltextbox(ip4)
                checknulltextbox(dbusername)
                checknulltextbox(dbpass)
                If valueofblank > 0 Then
                    msg.Text = "Please fill up all the necessary information above"
                Else

                    ' Try na iopen ang database
                    dbip.Text = ip1.Text & "." & ip2.Text & "." & ip3.Text & "." & ip4.Text
                    DBipReg = dbip.Text
                    consuccess1.Text = ""
                    consuccess1.Visible = True
                    testconnection.Enabled = True
                End If
            End If
            Exit Sub

        End If
    End Sub

    Private Sub dbusername_KeyDown(sender As Object, e As KeyEventArgs) Handles dbusername.KeyDown
        If e.KeyCode = Keys.Enter Then
            If nextbtn.Text = "Next >" Then
                set2.Location = set1.Location
            Else

                valueofblank = 0
                checknulltextbox(ip1)
                checknulltextbox(ip2)
                checknulltextbox(ip3)
                checknulltextbox(ip4)
                checknulltextbox(dbusername)
                checknulltextbox(dbpass)
                If valueofblank > 0 Then
                    msg.Text = "Please fill up all the necessary information above"
                Else

                    ' Try na iopen ang database
                    dbip.Text = ip1.Text & "." & ip2.Text & "." & ip3.Text & "." & ip4.Text
                    DBipReg = dbip.Text
                    consuccess1.Text = ""
                    consuccess1.Visible = True
                    testconnection.Enabled = True
                End If
            End If
            Exit Sub

        End If
    End Sub

    Private Sub dbpass_KeyDown(sender As Object, e As KeyEventArgs) Handles dbpass.KeyDown
        If e.KeyCode = Keys.Enter Then
            If nextbtn.Text = "Next >" Then
                set2.Location = set1.Location
            Else

                valueofblank = 0
                checknulltextbox(ip1)
                checknulltextbox(ip2)
                checknulltextbox(ip3)
                checknulltextbox(ip4)
                checknulltextbox(dbusername)
                checknulltextbox(dbpass)
                If valueofblank > 0 Then
                    msg.Text = "Please fill up all the necessary information above"
                Else

                    ' Try na iopen ang database
                    dbip.Text = ip1.Text & "." & ip2.Text & "." & ip3.Text & "." & ip4.Text
                    DBipReg = dbip.Text
                    consuccess1.Text = ""
                    consuccess1.Visible = True
                    testconnection.Enabled = True
                End If
            End If
            Exit Sub

        End If
    End Sub

    Private Sub defaultusername_TextChanged(sender As Object, e As EventArgs) Handles defaultusername.TextChanged

    End Sub

    Private Sub defaultusername_KeyDown(sender As Object, e As KeyEventArgs) Handles defaultusername.KeyDown
        If e.KeyCode = Keys.Enter Then

            valueofblank = 0
            checknulltextbox(defaultpass)
            checknulltextbox(defaultpass2)
            checknulltextbox(defaultusername)
            checknulltextbox(backuppath)
            If valueofblank > 0 Then
                msg.Text = "Please fill up all the necessary information above"

            Else
                If defaultpass.Text = defaultpass2.Text Then
                    msg.Text = "Saving your settings..."

                    ValueToRegistry = dbip.Text & "/" & dbusername.Text & "/" & dbpass.Text & "/" & defaultusername.Text & "/" & defaultpass2.Text & "/" & backuppath.Text & "/60/True"
                    CreateRegistry()

                    set3.Location = set2.Location
                Else
                    defaultpass2.BackColor = Color.Pink
                    defaultpass.BackColor = Color.Pink
                    msg.Text = "Password do not match, please retype."
                End If
            End If
        End If
    End Sub



    Private Sub defaultpass_KeyDown(sender As Object, e As KeyEventArgs) Handles defaultpass.KeyDown
        If e.KeyCode = Keys.Enter Then

            valueofblank = 0
            checknulltextbox(defaultpass)
            checknulltextbox(defaultpass2)
            checknulltextbox(defaultusername)
            checknulltextbox(backuppath)
            If valueofblank > 0 Then
                msg.Text = "Please fill up all the necessary information above"

            Else
                If defaultpass.Text = defaultpass2.Text Then
                    msg.Text = "Saving your settings..."

                    ValueToRegistry = dbip.Text & "/" & dbusername.Text & "/" & dbpass.Text & "/" & defaultusername.Text & "/" & defaultpass2.Text & "/" & backuppath.Text & "/60/True"
                    CreateRegistry()

                    set3.Location = set2.Location
                Else
                    defaultpass2.BackColor = Color.Pink
                    defaultpass.BackColor = Color.Pink
                    msg.Text = "Password do not match, please retype."
                End If
            End If
        End If
    End Sub



    Private Sub defaultpass2_KeyDown(sender As Object, e As KeyEventArgs) Handles defaultpass2.KeyDown
        If e.KeyCode = Keys.Enter Then

            valueofblank = 0
            checknulltextbox(defaultpass)
            checknulltextbox(defaultpass2)
            checknulltextbox(defaultusername)
            checknulltextbox(backuppath)
            If valueofblank > 0 Then
                msg.Text = "Please fill up all the necessary information above"

            Else
                If defaultpass.Text = defaultpass2.Text Then
                    msg.Text = "Saving your settings..."

                    ValueToRegistry = dbip.Text & "/" & dbusername.Text & "/" & dbpass.Text & "/" & defaultusername.Text & "/" & defaultpass2.Text & "/" & backuppath.Text & "/60/True"
                    CreateRegistry()

                    set3.Location = set2.Location
                Else
                    defaultpass2.BackColor = Color.Pink
                    defaultpass.BackColor = Color.Pink
                    msg.Text = "Password do not match, please retype."
                End If
            End If
        End If
    End Sub

    Private Sub Backuppath_TextChanged(sender As Object, e As EventArgs) Handles backuppath.TextChanged

    End Sub

    Private Sub backuppath_KeyDown(sender As Object, e As KeyEventArgs) Handles backuppath.KeyDown
        If e.KeyCode = Keys.Enter Then

            valueofblank = 0
            checknulltextbox(defaultpass)
            checknulltextbox(defaultpass2)
            checknulltextbox(defaultusername)
            checknulltextbox(backuppath)
            If valueofblank > 0 Then
                msg.Text = "Please fill up all the necessary information above"

            Else
                If defaultpass.Text = defaultpass2.Text Then
                    msg.Text = "Saving your settings..."

                    ValueToRegistry = dbip.Text & "/" & dbusername.Text & "/" & dbpass.Text & "/" & defaultusername.Text & "/" & defaultpass2.Text & "/" & backuppath.Text & "/60/True"
                    CreateRegistry()

                    set3.Location = set2.Location
                Else
                    defaultpass2.BackColor = Color.Pink
                    defaultpass.BackColor = Color.Pink
                    msg.Text = "Password do not match, please retype."
                End If
            End If
        End If
    End Sub

    Private Sub Openpath_Click(sender As Object, e As EventArgs) Handles openpath.Click
        If (FolderBrowserDialog1.ShowDialog() = DialogResult.OK) Then
            backuppath.Text = FolderBrowserDialog1.SelectedPath
        End If
    End Sub
End Class