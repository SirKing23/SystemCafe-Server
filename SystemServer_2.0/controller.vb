Imports System.Data.SqlClient

Public Class controller
    Private Declare Function GetAsyncKeyState Lib "user32" (ByVal vKey As Integer) As Short

    Private Sub Closebtn_Click(sender As Object, e As EventArgs) Handles closebtn.Click
        'naka if pero walang laman para kung nag click ng enter ung user sa previous panel walang 
        'mangyayari pag click dito 
        If (GetAsyncKeyState(13)) Then

        End If
        refresher.Enabled = False
        GUI.keylog.Enabled = True
        Me.Close()
    End Sub

    Private Sub Controller_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        GUI.keylog.Enabled = False
        refresher.Enabled = True

        Dim cmd As New SqlCommand("Select AccountUsername FROM A_RegisteredClientAccounts", conn)
        If conn.State = ConnectionState.Closed Then conn.Open()
        Dim ds As New DataSet
        Dim da As New SqlDataAdapter(cmd)
        da.Fill(ds, "Autofill")

        Dim col As New AutoCompleteStringCollection
        Dim i As Integer
        For i = 0 To ds.Tables(0).Rows.Count - 1
            col.Add(ds.Tables(0).Rows(i)("AccountUsername").ToString())
        Next
        accountusername.AutoCompleteSource = AutoCompleteSource.CustomSource
        accountusername.AutoCompleteCustomSource = col
        accountusername.AutoCompleteMode = AutoCompleteMode.Suggest

        'para sa configuration
        selectedpcnumber.Text = GUI.selectedpc.Text
        Dim currentautooff As String
        ds = New DataSet
        Query = "Select * from A_Client_Registry where Client_PC_Number = '" & selectedpcnumber.Text & "'"
        da = New SqlDataAdapter(Query, conn)
        da.Fill(ds, "Searchpc")
        regnumber.Text = ds.Tables("Searchpc").Rows(0).Item("Client_PC_Number")
        regportnumber.Text = ds.Tables("Searchpc").Rows(0).Item("Client_Port")
        regmac.Text = ds.Tables("Searchpc").Rows(0).Item("Client_MAC_Address")
        currentmode.Text = ds.Tables("Searchpc").Rows(0).Item("Client_PC_Mode")
        currentautooff = ds.Tables("Searchpc").Rows(0).Item("Client_Auto_Off")
        regautoofftime.Text = ds.Tables("Searchpc").Rows(0).Item("Client_Auto_off_time")

        If currentautooff = "Off" Then
            autooffswitch.Value = False
            regautoofftime.Enabled = False
        Else
            autooffswitch.Value = True
            regautoofftime.Enabled = True
        End If



    End Sub

    Private Sub Refresher_Tick(sender As Object, e As EventArgs) Handles refresher.Tick
        If selectedpcnumber.ForeColor = Color.White Then
            selectedpcnumber.ForeColor = Color.Chartreuse
        Else
            selectedpcnumber.ForeColor = Color.White
        End If

        'naka if to kasi pwede magbago bago ung selected number kahit naka load si controller
        ' basta pinipindot lang ung arrow key 
        ' narerefresh lang ung kinukuha sa database

        If GUI.selectedpc.Text = selectedpcnumber.Text Then
        Else
            selectedpcnumber.Text = GUI.selectedpc.Text
            Dim currentautooff As String
            DS = New DataSet
            Query = "Select * from A_Client_Registry where Client_PC_Number = '" & selectedpcnumber.Text & "'"
            DA = New SqlDataAdapter(Query, conn)
            DA.Fill(DS, "Searchpc")
            regnumber.Text = DS.Tables("Searchpc").Rows(0).Item("Client_PC_Number")
            regportnumber.Text = DS.Tables("Searchpc").Rows(0).Item("Client_Port")
            regmac.Text = DS.Tables("Searchpc").Rows(0).Item("Client_MAC_Address")
            currentmode.Text = DS.Tables("Searchpc").Rows(0).Item("Client_PC_Mode")
            currentautooff = DS.Tables("Searchpc").Rows(0).Item("Client_Auto_Off")
            regautoofftime.Text = DS.Tables("Searchpc").Rows(0).Item("Client_Auto_off_time")

            If currentautooff = "Off" Then
                autooffswitch.Value = False
                regautoofftime.Enabled = False
            Else
                autooffswitch.Value = True
                regautoofftime.Enabled = True
            End If

        End If


        connectionstatus.Text = CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("status" & GUI.selectedpc.Text).Text
        state.Text = CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("Remarks" & GUI.selectedpc.Text).Text
        currentuser.Text = CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("Account name" & GUI.selectedpc.Text).Text
        logintime.Text = CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("Time in" & GUI.selectedpc.Text).Text
        usedtime.Text = CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("Used time" & GUI.selectedpc.Text).Text
        remainingtime.Text = CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("Remaining load" & GUI.selectedpc.Text).Text
        If connectionstatus.Text = "Offline" Then
            connectionstatus.BackColor = Color.Red
        Else
            connectionstatus.BackColor = Color.Chartreuse
        End If




        Select Case state.Text
            Case "Standby"
                clogoffbtn.Enabled = False
                cturnoffbtn.Enabled = True
                cterminatebtn.Enabled = True
                crestartbtn.Enabled = True
                cmaintenancebtn.Enabled = True
                crefreshcon.Enabled = True
                csystemappclose.Enabled = True
                crdv.Enabled = True
                clogoutbtn.Enabled = False
                autologinbtn.Enabled = True
            Case "Connecting..."
                cturnoffbtn.Enabled = False
                cterminatebtn.Enabled = False
                clogoffbtn.Enabled = False
                crestartbtn.Enabled = False
                cmaintenancebtn.Enabled = False
                crefreshcon.Enabled = Enabled
                csystemappclose.Enabled = False
                crdv.Enabled = False
                clogoutbtn.Enabled = False
                autologinbtn.Enabled = False
            Case "Maintenenace"
                cturnoffbtn.Enabled = True
                cterminatebtn.Enabled = False
                clogoffbtn.Enabled = False
                crestartbtn.Enabled = True
                cmaintenancebtn.Enabled = True
                crefreshcon.Enabled = False
                csystemappclose.Enabled = False
                crdv.Enabled = False
                clogoutbtn.Enabled = False
                autologinbtn.Enabled = False
            Case "Active"
                clogoffbtn.Enabled = False
                cturnoffbtn.Enabled = True
                cterminatebtn.Enabled = True
                crestartbtn.Enabled = True
                cmaintenancebtn.Enabled = False
                crefreshcon.Enabled = True
                csystemappclose.Enabled = True
                crdv.Enabled = True
                clogoutbtn.Enabled = True
                autologinbtn.Enabled = False
                clientacctloginbtn.Enabled = False
        End Select
    End Sub


    Private Sub loadquantity_KeyPress(sender As Object, e As KeyPressEventArgs) Handles loadquantity.KeyPress
        numbersonly(e)


    End Sub



    Private Sub loadquantity_KeyUp(sender As Object, e As KeyEventArgs) Handles loadquantity.KeyUp
        If loadquantity.Text = "" Then
            loadquantity.BackColor = Color.Pink
            autologinbtn.Enabled = False
            totalprice.Text = 0
            totaltime.Text = 0
        Else
            loadquantity.BackColor = Color.White
            autologinbtn.Enabled = True
            openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "retrievepromodetails")
        End If
    End Sub

    Private Sub Promoselector_SelectedIndexChanged(sender As Object, e As EventArgs) Handles promoselector.SelectedIndexChanged
        openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "retrievepromodetails")
        '  autologinbtn.Enabled = True
    End Sub

    Private Sub Loadquantity_TextChanged(sender As Object, e As EventArgs) Handles loadquantity.TextChanged

    End Sub

    Private Sub loadquantity_ModifiedChanged(sender As Object, e As EventArgs) Handles loadquantity.ModifiedChanged

    End Sub

    Private Sub Cturnoffbtn_Click(sender As Object, e As EventArgs) Handles cturnoffbtn.Click
        Dim res As Integer
        res = MsgBox("You are about to SHUTDOWN client PC" & selectedpcnumber.Text & " ?. Do you want to continue?", vbYesNo, "Terminate system application")
        If res = vbYes Then
            sendcommand("shutdown", selectedpcnumber.Text)
        End If


    End Sub

    Private Sub Crestartbtn_Click(sender As Object, e As EventArgs) Handles crestartbtn.Click
        Dim res As Integer
        res = MsgBox("You are about to RESTART client PC" & selectedpcnumber.Text & " ?. Do you want to continue?", vbYesNo, "Terminate system application")
        If res = vbYes Then
            sendcommand("restart", selectedpcnumber.Text)
        End If


    End Sub

    Private Sub Clogoffbtn_Click(sender As Object, e As EventArgs) Handles clogoffbtn.Click
        Dim res As Integer
        res = MsgBox("You are about to LOGOFF client PC" & selectedpcnumber.Text & " ?. Do you want to continue?", vbYesNo, "Terminate system application")
        If res = vbYes Then
            sendcommand("logoff", selectedpcnumber.Text)
        End If

    End Sub



    Private Sub Cterminatebtn_Click(sender As Object, e As EventArgs) Handles cterminatebtn.Click
        Dim res As Integer
        res = MsgBox("You are about to TERMINATE ALL APPLICATION in client PC" & selectedpcnumber.Text & " ?. Do you want to continue?", vbYesNo, "Terminate system application")
        If res = vbYes Then
            sendcommand("killall", selectedpcnumber.Text)
        End If

    End Sub

    Private Sub Cmaintenancebtn_Click(sender As Object, e As EventArgs) Handles cmaintenancebtn.Click
        If state.Text = "Active" Then
            MsgBox("Cannot set to under maintenace. COmputer is currently active.", vbInformation, "Maintenance")
        Else
            If state.Text = "Maintenance" Then
                sendcommand("fix", selectedpcnumber.Text)
            Else
                Dim res As Integer
                res = MsgBox("You are about to DISPLAY UNDERMAINTENANCE in client PC" & selectedpcnumber.Text & " ?. Do you want to continue?", vbYesNo, "Terminate system application")
                If res = vbYes Then
                    sendcommand("fix", selectedpcnumber.Text)
                End If
            End If

        End If




    End Sub



    Private Sub Clogoutbtn_Click(sender As Object, e As EventArgs) Handles clogoutbtn.Click
        Dim res As Integer
        res = MsgBox("Are you sure you want to log out " & currentuser.Text & "?.", vbYesNo + vbQuestion, "Logout confirmation")
        If res = vbYes Then
            sendcommand("Logoutaccount", selectedpcnumber.Text)
        End If


    End Sub

    Private Sub Crdv_Click(sender As Object, e As EventArgs) Handles crdv.Click
        sendcommand("RDVenable", selectedpcnumber.Text)
    End Sub

    Private Sub Csystemappclose_Click(sender As Object, e As EventArgs) Handles csystemappclose.Click
        Dim res As Integer
        res = MsgBox("You wont be able to control Client PC anymore.Are you sure you want to terminate the sytem application on this PC?", vbYesNo, "Terminate system application")
        If res = vbYes Then
            sendcommand("killmenow", selectedpcnumber.Text)
        End If

    End Sub

    Private Sub Loginbtn_Click(sender As Object, e As EventArgs) Handles loginbtn.Click

        Try
            DS = New DataSet
            Query = "Select * from A_RegisteredClientAccounts where AccountUsername = '" & accountusername.Text & "'"
            DA = New SqlDataAdapter(Query, conn)
            DA.Fill(DS, "Search")
            accountpassword.Text = DS.Tables("Search").Rows(0).Item("AccountPassword")
            currentbalance.Text = DS.Tables("Search").Rows(0).Item("MinuteLoad")
            currentstatus.Text = DS.Tables("Search").Rows(0).Item("Status")
            Select Case state.Text
                Case "Standby"
                    If currentbalance.Text < GUI.minload.Text Then
                        If currentstatus.Text = "Offline" Then
                            clientacctloginbtn.Enabled = True
                        Else
                            MsgBox("Cannot login " & accountusername.Text & ". Account is currently ONLINE. ", vbInformation, "Login denied")
                            clientacctloginbtn.Enabled = False
                        End If

                    Else
                        MsgBox("Cannot login " & accountusername.Text & ". Remaining load is lower than the minimum load required. ", vbInformation, "Login denied")
                        clientacctloginbtn.Enabled = False
                    End If

                Case Else
                    clientacctloginbtn.Enabled = False
                    MsgBox("Cannot login any client username. Computer is not in Standby mode.", vbInformation, "Login denied")
            End Select

        Catch ex As Exception
            clientacctloginbtn.Enabled = False
            MsgBox("No result found", vbInformation, "Search completed")
        End Try



    End Sub

    Private Sub Crefreshcon_Click(sender As Object, e As EventArgs) Handles crefreshcon.Click
        refreshconnection(selectedpcnumber.Text)
    End Sub

    Private Sub Accountusername_TextChanged(sender As Object, e As EventArgs) Handles accountusername.TextChanged

    End Sub

    Private Sub Clientacctloginbtn_Click(sender As Object, e As EventArgs) Handles clientacctloginbtn.Click
        sendcommand("AutologinClientAccount", selectedpcnumber.Text)
    End Sub

    Private Sub Useremtime_CheckedChanged(sender As Object, e As EventArgs) Handles useremtime.CheckedChanged
        If useremtime.Checked = True Then
            promoselector.Enabled = False

        Else
            promoselector.Enabled = True
        End If
    End Sub

    Private Sub Autologinbtn_Click(sender As Object, e As EventArgs) Handles autologinbtn.Click
        Dim autologinbalance As Integer
        Dim autologinstate As String
        Dim minimumload As Integer = GUI.minload.Text

        Dim identifier As String
        DS = New DataSet
        Query = "Select * from A_RegisteredClientAccounts where AccountUsername = '" & "PC" & selectedpcnumber.Text & "'"
        DA = New SqlDataAdapter(Query, conn)
        DA.Fill(DS, "Search")


        autologinbalance = DS.Tables("Search").Rows(0).Item("MinuteLoad")
        autologinstate = DS.Tables("Search").Rows(0).Item("Status")
        identifier = DS.Tables("Search").Rows(0).Item("identifier")


        If useremtime.Checked = True Then
            'gagamitin ung natirang load ng client 

            If autologinbalance > minimumload Then
                If autologinstate = "Offline" Then
                    Dim res1 As Integer
                    res1 = MsgBox("You are about to initiate autologin system account using it's remaining time. Do you want to continue?", vbYesNo, "Login confirmation")
                    If res1 = vbYes Then
                        sendcommand("AutologinSystemAccount", selectedpcnumber.Text)
                        MsgBox("Autologin initiated successfully", vbInformation, "Auto login initiated")
                    End If


                Else
                    MsgBox("Cannot login PC" & selectedpcnumber.Text & ". Account is currently ONLINE. ", vbInformation, "Login denied")
                End If
            Else
                MsgBox("Cannot login PC" & selectedpcnumber.Text & ". Remaining load is lower than the minimum load required. " & vbNewLine & "Remaining load : " & autologinbalance & " minute(s)", vbInformation, "Login denied")
            End If

        Else

            Dim res1 As Integer
            res1 = MsgBox("You are about to initiate autologin system account with " & vbNewLine & promoselector.Text & " x " & loadquantity.Text & vbNewLine & "Do you want to continue?", vbYesNo, "Login confirmation")
            If res1 = vbYes Then
                'loadan muna ang account ng system
                If autologinbalance > 0 Then
                    Dim res As Integer
                    res = MsgBox("PC" & selectedpcnumber.Text & " has a remaining load of " & autologinbalance & " minute(s)." & vbNewLine & "If you continue to login this PC, any remaining load will be replaced with the selected promo load." & vbNewLine & "Do you want to continue?", vbYesNo, "Load confimation")
                    If res = vbYes Then
                        If CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("Remarks" & GUI.selectedpc.Text).Text = "Standby" Then
                            DS = New DataSet
                            Query = "Update A_RegisteredClientAccounts Set Minuteload='" & totaltime.Text & "' where identifier='" & identifier & "'"
                            DA = New SqlDataAdapter(Query, conn)
                            DA.Fill(DS, "loadupaccount")



                            'mag add ng entry sa inbox 
                            DataDescription = promoselector.Text & "  x " & loadquantity.Text & " = ET : " & totaltime.Text & ", EP : " & equivpoints.Text
                            TransactionType = "Load up"
                            clientload = "New Load : " & totaltime.Text & ", New Point(s) : " & equivpoints.Text
                            table_name = "Client_Account_" & identifier
                            openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "add_data_inbox")


                            'mag add ng entry sa account ng systemaccount 
                            transactionSystem = "Load up"
                            transactionClientusername = "PC" & selectedpcnumber.Text
                            transactionPromo = promoselector.Text
                            transactionPrice = totalprice.Text
                            transactionEquivTime = totaltime.Text
                            transactionEquivPoints = equivpoints.Text

                            openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "addnewtransaction")
                            sendcommand("AutologinSystemAccount", selectedpcnumber.Text)
                            MsgBox("PC" & selectedpcnumber.Text & " remaining load updated. Autologin initiated successfully", vbInformation, "Auto login initiated")
                        Else
                            MsgBox("Cannot initiate Autologin. Selected computer is not in Standby mode.", vbExclamation, "Login denied")
                        End If

                    Else
                        'para may change pa na hindi ioverwrite ung load na remaining 
                    End If
                Else
                    If CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("Remarks" & GUI.selectedpc.Text).Text = "Standby" Then
                        DS = New DataSet
                        Query = "Update A_RegisteredClientAccounts Set Minuteload='" & totaltime.Text & "' where identifier='" & identifier & "'"
                        DA = New SqlDataAdapter(Query, conn)
                        DA.Fill(DS, "loadupaccount")



                        'mag add ng entry sa inbox 
                        DataDescription = promoselector.Text & "  x " & loadquantity.Text & " = ET : " & totaltime.Text & ", EP : " & equivpoints.Text
                        TransactionType = "Load up"
                        clientload = "New Load : " & totaltime.Text & ", New Point(s) : " & equivpoints.Text
                        table_name = "Client_Account_" & identifier
                        openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "add_data_inbox")


                        'mag add ng entry sa account ng systemaccount 
                        transactionSystem = "Load up"
                        transactionClientusername = "PC" & selectedpcnumber.Text
                        transactionPromo = promoselector.Text
                        transactionPrice = totalprice.Text
                        transactionEquivTime = totaltime.Text
                        transactionEquivPoints = equivpoints.Text

                        openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "addnewtransaction")


                        sendcommand("AutologinSystemAccount", selectedpcnumber.Text)
                        MsgBox("Load up success. Autologin initiated successfully", vbInformation, "Auto login initiated")
                    Else
                        MsgBox("Cannot initiate Autologin. Selected computer is not in Standby mode.", vbExclamation, "Login denied")
                    End If

                End If
                End If


            End If

    End Sub

    Private Sub Reportnumber_TextChanged(sender As Object, e As EventArgs) Handles regportnumber.TextChanged

    End Sub

    Private Sub reportnumber_HandleDestroyed(sender As Object, e As EventArgs) Handles regportnumber.HandleDestroyed

    End Sub

    Private Sub reportnumber_KeyPress(sender As Object, e As KeyPressEventArgs) Handles regportnumber.KeyPress
        numbersonly(e)
    End Sub

    Private Sub Regnumber_TextChanged(sender As Object, e As EventArgs) Handles regnumber.TextChanged

    End Sub

    Private Sub regnumber_KeyPress(sender As Object, e As KeyPressEventArgs) Handles regnumber.KeyPress
        numbersonly(e)
    End Sub

    Private Sub Autooffswitch_Click(sender As Object, e As EventArgs) Handles autooffswitch.Click
        If autooffswitch.Value = True Then
            regautoofftime.Enabled = True
        Else
            regautoofftime.Enabled = False
        End If
    End Sub

    Private Sub Saveconfigbtn_Click(sender As Object, e As EventArgs) Handles saveconfigbtn.Click
        Dim res As Integer
        res = MsgBox("Save changes made in PC settings?", vbYesNo, "PC settings")
        If res = vbYes Then

            If autooffswitch.Value = True Then
                toregoff = "On"
                If regautoofftime.Text > 0 Then

                Else
                    MsgBox("Time cannot be zero.", vbExclamation, "Auto off computer")
                    Exit Sub
                End If

            Else
                toregoff = "Off"
            End If



            DS = New DataSet
            Query = "Update A_Client_Registry Set Client_Auto_Off='" & toregoff & "' where Client_MAC_Address='" & regmac.Text & "'"
            DA = New SqlDataAdapter(Query, conn)
            DA.Fill(DS, "setstatus")

            DS = New DataSet
            Query = "Update A_Client_Registry Set Client_Auto_off_time='" & regautoofftime.Text & "' where Client_MAC_Address='" & regmac.Text & "'"
            DA = New SqlDataAdapter(Query, conn)
            DA.Fill(DS, "setstatus")

            DS = New DataSet
            Query = "Update A_Client_Registry Set Client_PC_Number='" & regnumber.Text & "' where Client_MAC_Address='" & regmac.Text & "'"
            DA = New SqlDataAdapter(Query, conn)
            DA.Fill(DS, "setnumber")

            DS = New DataSet
            Query = "Update A_Client_Registry Set Client_Port='" & regportnumber.Text & "' where Client_MAC_Address='" & regmac.Text & "'"
            DA = New SqlDataAdapter(Query, conn)
            DA.Fill(DS, "setport")



            MsgBox("Changes saved successfully", vbInformation, "PC settings")



        End If








    End Sub

    Private Sub Regautoofftime_TextChanged(sender As Object, e As EventArgs) Handles regautoofftime.TextChanged

    End Sub

    Private Sub regautoofftime_KeyPress(sender As Object, e As KeyPressEventArgs) Handles regautoofftime.KeyPress
        numbersonly(e)
    End Sub

    Private Sub accountusername_KeyDown(sender As Object, e As KeyEventArgs) Handles accountusername.KeyDown
        If e.KeyCode = Keys.Enter Then
            Try
                DS = New DataSet
                Query = "Select * from A_RegisteredClientAccounts where AccountUsername = '" & accountusername.Text & "'"
                DA = New SqlDataAdapter(Query, conn)
                DA.Fill(DS, "Search")
                accountpassword.Text = DS.Tables("Search").Rows(0).Item("AccountPassword")
                currentbalance.Text = DS.Tables("Search").Rows(0).Item("MinuteLoad")
                currentstatus.Text = DS.Tables("Search").Rows(0).Item("Status")
                Select Case state.Text
                    Case "Standby"
                        If currentbalance.Text < GUI.minload.Text Then
                            If currentstatus.Text = "Offline" Then
                                clientacctloginbtn.Enabled = True
                            Else
                                MsgBox("Cannot login " & accountusername.Text & ". Account is currently ONLINE. ", vbInformation, "Login denied")
                                clientacctloginbtn.Enabled = False
                            End If

                        Else
                            MsgBox("Cannot login " & accountusername.Text & ". Remaining load is lower than the minimum load required. ", vbInformation, "Login denied")
                            clientacctloginbtn.Enabled = False
                        End If

                    Case Else
                        clientacctloginbtn.Enabled = False
                        MsgBox("Cannot login any client username. Computer is not in Standby mode.", vbInformation, "Login denied")
                End Select

            Catch ex As Exception
                clientacctloginbtn.Enabled = False
                MsgBox("No result found", vbInformation, "Search completed")
            End Try

        End If
    End Sub
End Class