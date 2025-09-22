Imports System.Data.SqlClient
Imports System.Security.AccessControl
Imports System.Security.Permissions
Imports AxMSWinsockLib

Public Class GUI
    Private Sub GUI_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        createpanel()



        Addlogs("System started.")
        GetRegistry()

        '======= para timer panel agad lalabas


        timerbtn.color = Color.OrangeRed
        timerpanel.BringToFront()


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
        searchtxt.AutoCompleteSource = AutoCompleteSource.CustomSource
        searchtxt.AutoCompleteCustomSource = col
        searchtxt.AutoCompleteMode = AutoCompleteMode.Suggest



    End Sub
    Private Sub Closebtn_Click(sender As Object, e As EventArgs) Handles closebtn.Click
        keylog.Enabled = False
        Dim res As Integer
        res = MsgBox("System will also end. Do you want to logout from the system?", vbYesNo, "Account logout")
        If res = vbYes Then
            If myaccesslevel = "Super" Then
                End
            Else
                transactionSystem = "Logout"
                transactionClientusername = "System logout"
                transactionPromo = "-"
                transactionPrice = 0
                transactionEquivTime = 0
                transactionEquivPoints = 0
                openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "addnewtransaction")
                End
            End If

        Else

        End If


    End Sub

    Private Sub Minimizedbtn_Click(sender As Object, e As EventArgs) Handles minimizedbtn.Click
        Me.WindowState = FormWindowState.Minimized
        keylog.Enabled = False
    End Sub

    Dim maincontrolpanelsize As Boolean = False





    Private Sub header_DoubleClick(sender As Object, e As EventArgs) Handles header.DoubleClick
        If Me.WindowState = FormWindowState.Maximized Then
            Me.WindowState = FormWindowState.Normal
        Else
            Me.WindowState = FormWindowState.Maximized
        End If

    End Sub





    Private Sub GUI_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        accountmngtpanel.Visible = False
        accountmngtpanel.Size = New Size(0, 768)
    End Sub
    Dim x As Integer

    Private Sub Acctmngtbtn_Click(sender As Object, e As EventArgs) Handles acctmngtbtn.Click

        'para sa restriction
        User_restriction(myaccesslevel)

        'para sa pag retrieve ng load promo
        Retrieveby = "acctmngt"
        openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "loadpromoname")
        'para maload lahat ng client account 
        openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "loadallclientaccounts")
        searchtoselector.Text = "Username"



        timerbtn.color = maincontrolpanel.BackColor
        acctmngtbtn.color = Color.OrangeRed
        User.color = maincontrolpanel.BackColor


        systempanel.SendToBack()
        accountmngtpanel.BringToFront()
        timerpanel.SendToBack()
        'para sa keylog timer pra hindi nia macatch pag nag enter sa ibang panel
        keylog.Enabled = False

        '============== Para account management agad lalabas



    End Sub

    Private Sub Timerbtn_Click(sender As Object, e As EventArgs) Handles timerbtn.Click
        timerbtn.color = Color.OrangeRed
        acctmngtbtn.color = maincontrolpanel.BackColor
        User.color = maincontrolpanel.BackColor


        systempanel.SendToBack()
        accountmngtpanel.SendToBack()
        timerpanel.BringToFront()

        'naka if pero walang laman para kung nag click ng enter ung user sa previous panel walang 
        'mangyayari pag click dito 
        If (GetAsyncKeyState(13)) Then

        End If
        'para sa keylog timer pra hindi nia macatch pag nag enter sa ibang panel
        keylog.Enabled = True

    End Sub

    Private Sub Addacctbtn_Click(sender As Object, e As EventArgs)
        statisticspanel.Dock = DockStyle.None
        manageacctpanel.Dock = DockStyle.None
        createaccountpanel.BringToFront()
        createaccountpanel.Dock = DockStyle.Left
        createaccountpanel.Size = New Size(1076, 745)

    End Sub

    Private Sub Statisticsbtn_Click(sender As Object, e As EventArgs)
        createaccountpanel.Dock = DockStyle.None
        manageacctpanel.Dock = DockStyle.None
        statisticspanel.BringToFront()
        statisticspanel.Dock = DockStyle.Left
        statisticspanel.Size = New Size(1076, 745)

    End Sub

    Private Sub Maincontrolpanel_Paint(sender As Object, e As PaintEventArgs) Handles maincontrolpanel.Paint

    End Sub

    Private Sub Drawerbtn_Click(sender As Object, e As EventArgs)
        salesinventorypanel.Size = New Size(1057, 718)
        salesinventorypanel.Dock = DockStyle.Left
        salesinventorypanel.BringToFront()
    End Sub
    Dim pc As Integer = 0

    Private Sub Addnewloadbtn_Click(sender As Object, e As EventArgs) Handles addnewloadbtn.Click

        valueofblank = 0
        checknulltextbox(newpromoname)
        checknulltextbox(newpromoequivload)
        checknulltextbox(newpromoequivpoints)
        checknulltextbox(newpromoequivprice)
        If valueofblank = 0 Then
            openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "addnewload")
        Else

        End If

    End Sub

    Private Sub newpromoequivload_KeyPress(sender As Object, e As KeyPressEventArgs) Handles newpromoequivload.KeyPress
        numbersonly(e)
    End Sub

    Private Sub newpromoequivpoints_KeyPress(sender As Object, e As KeyPressEventArgs) Handles newpromoequivpoints.KeyPress
        numbersonly(e)
    End Sub



    Private Sub newpromoequivprice_KeyPress(sender As Object, e As KeyPressEventArgs) Handles newpromoequivprice.KeyPress
        numbersonly(e)
    End Sub


    Private Sub Deleteloadbtn_Click(sender As Object, e As EventArgs) Handles deleteloadbtn.Click
        openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "deleteload")

    End Sub


    Private Sub newpromoname_KeyUp(sender As Object, e As KeyEventArgs) Handles newpromoname.KeyUp
        Dim s As String = newpromoname.Text
        s = s.Replace(" ", "")
        loadreference.Text = s
    End Sub

    Private Sub dvload_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dvload.CellClick
        Dim promonameselected As String = dvload.SelectedRows(0).Cells("ReferenceID").Value
        todeletetxt = promonameselected
    End Sub

    Private Sub Refreshloadbtn_Click(sender As Object, e As EventArgs) Handles refreshloadbtn.Click
        openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "refreshload")

    End Sub

    Private Sub Createnewacctbtn_Click(sender As Object, e As EventArgs) Handles createnewacctbtn.Click
        newacctpassword1.BackColor = Color.White
        newacctpassword2.BackColor = Color.White
        valueofblank = 0
        checknulltextbox(newacctfullname)
        checknulltextbox(newacctaddress)
        checknulltextbox(newaccttinnumb)
        checknulltextbox(newacctpassword1)
        checknulltextbox(newacctpassword2)
        checknulltextbox(newacctusername)
        checknullcombo(newacctaccesslevel)

        If valueofblank = 0 Then
            If newacctpassword1.Text = newacctpassword2.Text Then
                openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "addnewaccount")
            Else
                newacctpassword1.BackColor = Color.Pink
                newacctpassword2.BackColor = Color.Pink
                MsgBox("Password do not match. Please retype!", vbCritical, "Password mismatch")
            End If

        Else

        End If
    End Sub


    Private Sub dvsystemaccounts_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dvsystemaccounts.CellClick
        Dim accountnameselected As String = dvsystemaccounts.SelectedRows(0).Cells("AccountUsername").Value
        todeletetxt = accountnameselected
    End Sub

    Private Sub Deleteacctbtn_Click(sender As Object, e As EventArgs) Handles deleteacctbtn.Click
        openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "deleteaccount")
    End Sub

    Private Sub Refreshrecbtn_Click(sender As Object, e As EventArgs) Handles Refreshrecbtn.Click
        openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "refreshaccountlist")
    End Sub














    Private Sub Timerofbackup_Tick(sender As Object, e As EventArgs) Handles timerofbackup.Tick
        backupbtn.PerformClick()
    End Sub


    Private Sub Realtimeme_Tick(sender As Object, e As EventArgs) Handles realtimeme.Tick
        timeme.Text = TimeOfDay
        dateme.Text = Today
    End Sub



    Private Sub guiport_KeyPress(sender As Object, e As KeyPressEventArgs) Handles guiport.KeyPress
        numbersonly(e)
    End Sub




    Private Sub Goviewbtn_Click(sender As Object, e As EventArgs) Handles goviewbtn.Click

        If accountselector.Text = "" Then
            MsgBox("No account selected", vbOKOnly, "No account")
        Else
            loadquantity.Text = 1
            openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "LoadIncome")
        End If

    End Sub

    Private Sub Promoselector_SelectedIndexChanged(sender As Object, e As EventArgs) Handles promoselector.SelectedIndexChanged


        openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "retrievepromodetails")

    End Sub

    Private Sub loadquantity_KeyUp(sender As Object, e As KeyEventArgs) Handles loadquantity.KeyUp
        If loadquantity.Text = "" Then
            loadquantity.BackColor = Color.Pink
            loaddownbtn.Enabled = False
            loadupbtn.Enabled = False
            totalprice.Text = 0
            totaltime.Text = 0
        Else
            If displayusername.Text = "" Then
                loaddownbtn.Enabled = False
                loadupbtn.Enabled = False
            Else
                loadquantity.BackColor = Color.White
                loaddownbtn.Enabled = True
                loadupbtn.Enabled = True
                openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "retrievepromodetails")
            End If

        End If
    End Sub

    Private Sub Registernowbtn_Click(sender As Object, e As EventArgs) Handles registernowbtn.Click
        valueofblank = 0
        checknulltextbox(fname)
        checknulltextbox(mname)
        checknulltextbox(lname)
        checknulltextbox(username)
        checknulltextbox(pass1)
        checknulltextbox(pass2)
        checknullcombo(secquestion)
        checknulltextbox(secanswer)
        If valueofblank > 0 Then
            MsgBox("Please fill up all necessary information.", vbExclamation, "Missing information")
        Else
            openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "addnewclientaccount")
        End If

    End Sub


    Private Sub searchtxt_KeyDown(sender As Object, e As KeyEventArgs) Handles searchtxt.KeyDown
        searchtxt.BackColor = Color.White
        If e.KeyCode = Keys.Enter Then
            If searchtxt.Text = "" Then
                searchtxt.BackColor = Color.Pink
            Else
                openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "searchclientaccount")
            End If

        End If
    End Sub





    Private Sub Searchtoselector_SelectedIndexChanged(sender As Object, e As EventArgs) Handles searchtoselector.SelectedIndexChanged
        Select Case searchtoselector.Text
            Case "Username"
                searchtxt.BringToFront()
            Case "Status"
                statusselector.BringToFront()
            Case "First name"
                searchtxt.BringToFront()
            Case "Last name"
                searchtxt.BringToFront()
            Case "Date created"
                DateTimePicker1.BringToFront()
            Case "Activation"
                activationselector.BringToFront()
        End Select
    End Sub


    Private Sub Loadupbtn_Click(sender As Object, e As EventArgs) Handles loadupbtn.Click
        loadquantity.BackColor = Color.White
        If loadquantity.Text = "" Then
            loadquantity.BackColor = Color.Pink

        Else
            If promoselector.Text = "" Then
                MsgBox("Please select promo load first.", vbInformation, "No promo selected")
            Else
                With Load_finalizer
                    .loadname.Text = promoselector.Text & " x" & loadquantity.Text
                    .loadname.BackColor = Color.DodgerBlue
                    .notifiercolor.BackColor = Color.DodgerBlue
                    .notifier.BackColor = Color.DodgerBlue
                    .notifier.Text = "Load up"
                    .ShowDialog()
                End With

            End If

        End If

    End Sub

    Private Sub Loaddownbtn_Click(sender As Object, e As EventArgs) Handles loaddownbtn.Click
        loadquantity.BackColor = Color.White
        If loadquantity.Text = "" Then
            loadquantity.BackColor = Color.Pink
        Else
            With Load_finalizer
                .loadname.Text = promoselector.Text & " x" & loadquantity.Text
                .loadname.BackColor = Color.Maroon
                .notifiercolor.BackColor = Color.Maroon
                .notifier.BackColor = Color.Maroon
                .notifier.Text = "Load Down"
                .ShowDialog()
            End With
        End If


    End Sub

    Private Sub Refreshlist_Click(sender As Object, e As EventArgs) Handles refreshlist.Click
        openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "loadallclientaccounts")
    End Sub

    Private Sub Searchbtn_Click(sender As Object, e As EventArgs) Handles searchbtn.Click
        If searchtoselector.Text = "Username" Then
            If searchtxt.Text = "" Then
                searchtxt.BackColor = Color.Pink
            Else
                openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "searchclientaccount")
            End If
        Else
            openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "searchclientaccount")
        End If

    End Sub



    Private Sub dvinbox_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dvinbox.CellClick
        Try
            With Me
                .displayfullname.Text = DS.Tables("Search").Rows(.dvinbox.CurrentRow.Index).Item("Fname") & " " & DS.Tables("Search").Rows(.dvinbox.CurrentRow.Index).Item("Mname") & " " & DS.Tables("Search").Rows(.dvinbox.CurrentRow.Index).Item("Lname")
                .displayusername.Text = DS.Tables("Search").Rows(.dvinbox.CurrentRow.Index).Item("AccountUsername")
                .displaydatecreated.Text = DS.Tables("Search").Rows(.dvinbox.CurrentRow.Index).Item("AccountCreatedDate")
                .displayload.Text = DS.Tables("Search").Rows(.dvinbox.CurrentRow.Index).Item("Minuteload")
                .displaypoints.Text = DS.Tables("Search").Rows(.dvinbox.CurrentRow.Index).Item("Points")
                .displayid.Text = DS.Tables("Search").Rows(.dvinbox.CurrentRow.Index).Item("identifier")
                Dim statusme As String = DS.Tables("Search").Rows(.dvinbox.CurrentRow.Index).Item("Status")
                Dim activationme As String = DS.Tables("Search").Rows(.dvinbox.CurrentRow.Index).Item("Remarks")

                If statusme = "Offline" Then
                    .statusswitch.Value = False
                Else
                    .statusswitch.Value = True
                End If


                If activationme = "Activated" Then
                    .activationswitch.Value = True
                Else
                    .activationswitch.Value = False
                End If
                .deleteaccountbtn.Enabled = True
                .resetpassaccountbtn.Enabled = True
                .deleteaccountbtn.Enabled = True
                .showinboxbtn.Enabled = True
                .loadupbtn.Enabled = True
                .loaddownbtn.Enabled = True

            End With
        Catch ex As Exception

        End Try
    End Sub

    Private Sub dvinbox_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dvinbox.CellDoubleClick
        Try
            With Me
                .displayfullname.Text = DS.Tables("Search").Rows(.dvinbox.CurrentRow.Index).Item("Fname") & " " & DS.Tables("Search").Rows(.dvinbox.CurrentRow.Index).Item("Mname") & " " & DS.Tables("Search").Rows(.dvinbox.CurrentRow.Index).Item("Lname")
                .displayusername.Text = DS.Tables("Search").Rows(.dvinbox.CurrentRow.Index).Item("AccountUsername")
                .displaydatecreated.Text = DS.Tables("Search").Rows(.dvinbox.CurrentRow.Index).Item("AccountCreatedDate")
                .displayload.Text = DS.Tables("Search").Rows(.dvinbox.CurrentRow.Index).Item("Minuteload")
                .displaypoints.Text = DS.Tables("Search").Rows(.dvinbox.CurrentRow.Index).Item("Points")
                .displayid.Text = DS.Tables("Search").Rows(.dvinbox.CurrentRow.Index).Item("identifier")
                Dim statusme As String = DS.Tables("Search").Rows(.dvinbox.CurrentRow.Index).Item("Status")
                Dim activationme As String = DS.Tables("Search").Rows(.dvinbox.CurrentRow.Index).Item("Remarks")

                If statusme = "Offline" Then
                    .statusswitch.Value = False
                Else
                    .statusswitch.Value = True
                End If


                If activationme = "Activated" Then
                    .activationswitch.Value = True
                Else
                    .activationswitch.Value = False
                End If
                .deleteaccountbtn.Enabled = True
                .resetpassaccountbtn.Enabled = True
                .deleteaccountbtn.Enabled = True
                .showinboxbtn.Enabled = True
                .loadupbtn.Enabled = True
                .loaddownbtn.Enabled = True
                openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "viewinbox")
            End With
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles todayincomebtn.Click
        If accountselector.Text = "" Then
            MsgBox("No account selected", vbOKOnly, "No account")
        Else
            fromdate.Value = Today & " 1:00:00 " & "AM"
            todate.Value = Today & " 1:00:00 " & "AM"
            openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "LoadIncome")
        End If

    End Sub

    Private Sub User_Click(sender As Object, e As EventArgs) Handles User.Click
        'para sa keylog timer pra hindi nia macatch pag nag enter sa ibang panel
        keylog.Enabled = False

        timerbtn.color = maincontrolpanel.BackColor
        acctmngtbtn.color = maincontrolpanel.BackColor
        User.color = Color.OrangeRed



        systempanel.BringToFront()
        accountmngtpanel.SendToBack()
        timerpanel.SendToBack()


        ' ung account income selector sa Drawer tab ay lalabas lang kung ang naglogin ay administrator ang access level nai pag hindi
        'hindi lalabas 
        User_restriction(myaccesslevel)

        'pag super user ang naglogin hindi magcocompute ng sale kc wala nmang sariling database ang SUper user
        If myaccesslevel = "Super" Then
            groupincomeselector.Visible = True
        Else
            openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "LoadIncome")

        End If

    End Sub

    Private Sub Statusswitch_Click(sender As Object, e As EventArgs) Handles statusswitch.Click
        If statusswitch.Value = False Then
            openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "setclientoffline")
        Else
            openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "setclientonline")
        End If
    End Sub

    Private Sub Activationswitch_Click(sender As Object, e As EventArgs) Handles activationswitch.Click
        If activationswitch.Value = False Then
            openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "setdeactivated")
        Else
            openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "setactivated")
        End If
    End Sub

    Private Sub Computerregistrytimer_Tick(sender As Object, e As EventArgs) Handles computerregistrytimer.Tick
        With Me


            If totalcomputerregistered > 0 Then
                If registeredinpanel = totalcomputerregistered Then
                    computerregistrytimer.Enabled = False
                Else
                    registeredinpanel = registeredinpanel + 1
                    create_client_computer(Me, registeredinpanel)
                    openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "ComputerRegistration")

                End If
            Else
                keylog.Enabled = False
                computerregistrytimer.Enabled = False
                selectedpc.Text = "0"
                MsgBox("There is no registered client computer in the system - " & totalcomputerregistered, vbInformation, "Computer registry")

            End If
        End With
    End Sub
    Private Sub AxWinsock1_ConnectEvent(sender As Object, e As EventArgs) Handles AxWinsock1.ConnectEvent
        socket_connected(AxWinsock1)
    End Sub

    Private Sub AxWinsock1_CloseEvent(sender As Object, e As EventArgs) Handles AxWinsock1.CloseEvent
        socket_connection_close(AxWinsock1)
    End Sub

    Private Sub AxWinsock1_ConnectionRequest(sender As Object, e As DMSWinsockControlEvents_ConnectionRequestEvent) Handles AxWinsock1.ConnectionRequest

        socket_connection_request(AxWinsock1, e)
    End Sub
    Private Sub AxWinsock1_DataArrival(sender As Object, e As DMSWinsockControlEvents_DataArrivalEvent) Handles AxWinsock1.DataArrival
        socket_dataarrival(AxWinsock1)
    End Sub


    Private Sub AxWinsock2_ConnectEvent(sender As Object, e As EventArgs) Handles AxWinsock2.ConnectEvent
        socket_connected(AxWinsock2)
    End Sub

    Private Sub AxWinsock2_CloseEvent(sender As Object, e As EventArgs) Handles AxWinsock2.CloseEvent
        socket_connection_close(AxWinsock2)
    End Sub

    Private Sub AxWinsock2_ConnectionRequest(sender As Object, e As DMSWinsockControlEvents_ConnectionRequestEvent) Handles AxWinsock2.ConnectionRequest
        socket_connection_request(AxWinsock2, e)
    End Sub
    Private Sub AxWinsock2_DataArrival(sender As Object, e As DMSWinsockControlEvents_DataArrivalEvent) Handles AxWinsock2.DataArrival
        socket_dataarrival(AxWinsock2)
    End Sub


    Private Sub AxWinsock3_ConnectEvent(sender As Object, e As EventArgs) Handles AxWinsock3.ConnectEvent
        socket_connected(AxWinsock3)
    End Sub

    Private Sub AxWinsock3_CloseEvent(sender As Object, e As EventArgs) Handles AxWinsock3.CloseEvent
        socket_connection_close(AxWinsock3)
    End Sub

    Private Sub AxWinsock3_ConnectionRequest(sender As Object, e As DMSWinsockControlEvents_ConnectionRequestEvent) Handles AxWinsock3.ConnectionRequest
        socket_connection_request(AxWinsock3, e)
    End Sub
    Private Sub AxWinsock3_DataArrival(sender As Object, e As DMSWinsockControlEvents_DataArrivalEvent) Handles AxWinsock3.DataArrival
        socket_dataarrival(AxWinsock3)
    End Sub
    Private Sub AxWinsock4_ConnectEvent(sender As Object, e As EventArgs) Handles AxWinsock4.ConnectEvent
        socket_connected(AxWinsock4)
    End Sub

    Private Sub AxWinsock4_CloseEvent(sender As Object, e As EventArgs) Handles AxWinsock4.CloseEvent
        socket_connection_close(AxWinsock4)
    End Sub

    Private Sub AxWinsock4_ConnectionRequest(sender As Object, e As DMSWinsockControlEvents_ConnectionRequestEvent) Handles AxWinsock4.ConnectionRequest
        socket_connection_request(AxWinsock4, e)
    End Sub
    Private Sub AxWinsock4_DataArrival(sender As Object, e As DMSWinsockControlEvents_DataArrivalEvent) Handles AxWinsock4.DataArrival
        socket_dataarrival(AxWinsock4)
    End Sub
    Private Sub AxWinsock5_ConnectEvent(sender As Object, e As EventArgs) Handles AxWinsock5.ConnectEvent
        socket_connected(AxWinsock5)
    End Sub

    Private Sub AxWinsock5_CloseEvent(sender As Object, e As EventArgs) Handles AxWinsock5.CloseEvent
        socket_connection_close(AxWinsock5)
    End Sub

    Private Sub AxWinsock5_ConnectionRequest(sender As Object, e As DMSWinsockControlEvents_ConnectionRequestEvent) Handles AxWinsock5.ConnectionRequest
        socket_connection_request(AxWinsock5, e)
    End Sub
    Private Sub AxWinsock5_DataArrival(sender As Object, e As DMSWinsockControlEvents_DataArrivalEvent) Handles AxWinsock5.DataArrival
        socket_dataarrival(AxWinsock5)
    End Sub

    Private Sub AxWinsock6_ConnectEvent(sender As Object, e As EventArgs) Handles AxWinsock6.ConnectEvent
        socket_connected(AxWinsock6)
    End Sub

    Private Sub AxWinsock6_CloseEvent(sender As Object, e As EventArgs) Handles AxWinsock6.CloseEvent
        socket_connection_close(AxWinsock6)
    End Sub

    Private Sub AxWinsock6_ConnectionRequest(sender As Object, e As DMSWinsockControlEvents_ConnectionRequestEvent) Handles AxWinsock6.ConnectionRequest
        socket_connection_request(AxWinsock6, e)
    End Sub
    Private Sub AxWinsock6_DataArrival(sender As Object, e As DMSWinsockControlEvents_DataArrivalEvent) Handles AxWinsock6.DataArrival
        socket_dataarrival(AxWinsock6)
    End Sub
    Private Sub AxWinsock7_ConnectEvent(sender As Object, e As EventArgs) Handles AxWinsock7.ConnectEvent
        socket_connected(AxWinsock7)
    End Sub

    Private Sub AxWinsock7_CloseEvent(sender As Object, e As EventArgs) Handles AxWinsock7.CloseEvent
        socket_connection_close(AxWinsock7)
    End Sub

    Private Sub AxWinsock7_ConnectionRequest(sender As Object, e As DMSWinsockControlEvents_ConnectionRequestEvent) Handles AxWinsock7.ConnectionRequest
        socket_connection_request(AxWinsock7, e)
    End Sub
    Private Sub AxWinsock7_DataArrival(sender As Object, e As DMSWinsockControlEvents_DataArrivalEvent) Handles AxWinsock7.DataArrival
        socket_dataarrival(AxWinsock7)
    End Sub
    Private Sub AxWinsock8_ConnectEvent(sender As Object, e As EventArgs) Handles AxWinsock8.ConnectEvent
        socket_connected(AxWinsock8)
    End Sub

    Private Sub AxWinsock8_CloseEvent(sender As Object, e As EventArgs) Handles AxWinsock8.CloseEvent
        socket_connection_close(AxWinsock8)
    End Sub

    Private Sub AxWinsock8_ConnectionRequest(sender As Object, e As DMSWinsockControlEvents_ConnectionRequestEvent) Handles AxWinsock8.ConnectionRequest
        socket_connection_request(AxWinsock8, e)
    End Sub
    Private Sub AxWinsock8_DataArrival(sender As Object, e As DMSWinsockControlEvents_DataArrivalEvent) Handles AxWinsock8.DataArrival
        socket_dataarrival(AxWinsock8)
    End Sub
    Private Sub AxWinsock9_ConnectEvent(sender As Object, e As EventArgs) Handles AxWinsock9.ConnectEvent
        socket_connected(AxWinsock9)
    End Sub

    Private Sub AxWinsock9_CloseEvent(sender As Object, e As EventArgs) Handles AxWinsock9.CloseEvent
        socket_connection_close(AxWinsock9)
    End Sub

    Private Sub AxWinsock9_ConnectionRequest(sender As Object, e As DMSWinsockControlEvents_ConnectionRequestEvent) Handles AxWinsock9.ConnectionRequest
        socket_connection_request(AxWinsock9, e)
    End Sub
    Private Sub AxWinsock9_DataArrival(sender As Object, e As DMSWinsockControlEvents_DataArrivalEvent) Handles AxWinsock9.DataArrival
        socket_dataarrival(AxWinsock9)
    End Sub
    Private Sub AxWinsock10_ConnectEvent(sender As Object, e As EventArgs) Handles AxWinsock10.ConnectEvent
        socket_connected(AxWinsock10)
    End Sub

    Private Sub AxWinsock10_CloseEvent(sender As Object, e As EventArgs) Handles AxWinsock10.CloseEvent
        socket_connection_close(AxWinsock10)
    End Sub

    Private Sub AxWinsock10_ConnectionRequest(sender As Object, e As DMSWinsockControlEvents_ConnectionRequestEvent) Handles AxWinsock10.ConnectionRequest
        socket_connection_request(AxWinsock10, e)
    End Sub
    Private Sub AxWinsock10_DataArrival(sender As Object, e As DMSWinsockControlEvents_DataArrivalEvent) Handles AxWinsock10.DataArrival
        socket_dataarrival(AxWinsock10)
    End Sub
    Private Sub AxWinsock11_ConnectEvent(sender As Object, e As EventArgs) Handles AxWinsock11.ConnectEvent
        socket_connected(AxWinsock11)
    End Sub

    Private Sub AxWinsock11_CloseEvent(sender As Object, e As EventArgs) Handles AxWinsock11.CloseEvent
        socket_connection_close(AxWinsock11)
    End Sub

    Private Sub AxWinsock11_ConnectionRequest(sender As Object, e As DMSWinsockControlEvents_ConnectionRequestEvent) Handles AxWinsock11.ConnectionRequest
        socket_connection_request(AxWinsock11, e)
    End Sub
    Private Sub AxWinsock11_DataArrival(sender As Object, e As DMSWinsockControlEvents_DataArrivalEvent) Handles AxWinsock11.DataArrival
        socket_dataarrival(AxWinsock11)
    End Sub
    Private Sub AxWinsock12_ConnectEvent(sender As Object, e As EventArgs) Handles AxWinsock12.ConnectEvent
        socket_connected(AxWinsock12)
    End Sub

    Private Sub AxWinsock12_CloseEvent(sender As Object, e As EventArgs) Handles AxWinsock12.CloseEvent
        socket_connection_close(AxWinsock12)
    End Sub

    Private Sub AxWinsock12_ConnectionRequest(sender As Object, e As DMSWinsockControlEvents_ConnectionRequestEvent) Handles AxWinsock12.ConnectionRequest
        socket_connection_request(AxWinsock12, e)
    End Sub
    Private Sub AxWinsock12_DataArrival(sender As Object, e As DMSWinsockControlEvents_DataArrivalEvent) Handles AxWinsock12.DataArrival
        socket_dataarrival(AxWinsock12)
    End Sub
    Private Sub AxWinsock13_ConnectEvent(sender As Object, e As EventArgs) Handles AxWinsock13.ConnectEvent
        socket_connected(AxWinsock13)
    End Sub

    Private Sub AxWinsock13_CloseEvent(sender As Object, e As EventArgs) Handles AxWinsock13.CloseEvent
        socket_connection_close(AxWinsock13)
    End Sub

    Private Sub AxWinsock13_ConnectionRequest(sender As Object, e As DMSWinsockControlEvents_ConnectionRequestEvent) Handles AxWinsock13.ConnectionRequest
        socket_connection_request(AxWinsock13, e)
    End Sub
    Private Sub AxWinsock13_DataArrival(sender As Object, e As DMSWinsockControlEvents_DataArrivalEvent) Handles AxWinsock13.DataArrival
        socket_dataarrival(AxWinsock13)
    End Sub
    Private Sub AxWinsock14_ConnectEvent(sender As Object, e As EventArgs) Handles AxWinsock14.ConnectEvent
        socket_connected(AxWinsock14)
    End Sub

    Private Sub AxWinsock14_CloseEvent(sender As Object, e As EventArgs) Handles AxWinsock14.CloseEvent
        socket_connection_close(AxWinsock14)
    End Sub

    Private Sub AxWinsock14_ConnectionRequest(sender As Object, e As DMSWinsockControlEvents_ConnectionRequestEvent) Handles AxWinsock14.ConnectionRequest
        socket_connection_request(AxWinsock14, e)
    End Sub
    Private Sub AxWinsock14_DataArrival(sender As Object, e As DMSWinsockControlEvents_DataArrivalEvent) Handles AxWinsock14.DataArrival
        socket_dataarrival(AxWinsock14)
    End Sub
    Private Sub AxWinsock15_ConnectEvent(sender As Object, e As EventArgs) Handles AxWinsock15.ConnectEvent
        socket_connected(AxWinsock15)
    End Sub

    Private Sub AxWinsock15_CloseEvent(sender As Object, e As EventArgs) Handles AxWinsock15.CloseEvent
        socket_connection_close(AxWinsock15)
    End Sub

    Private Sub AxWinsock15_ConnectionRequest(sender As Object, e As DMSWinsockControlEvents_ConnectionRequestEvent) Handles AxWinsock15.ConnectionRequest
        socket_connection_request(AxWinsock15, e)
    End Sub
    Private Sub AxWinsock15_DataArrival(sender As Object, e As DMSWinsockControlEvents_DataArrivalEvent) Handles AxWinsock15.DataArrival
        socket_dataarrival(AxWinsock15)
    End Sub
    Private Sub AxWinsock16_ConnectEvent(sender As Object, e As EventArgs) Handles AxWinsock16.ConnectEvent
        socket_connected(AxWinsock16)
    End Sub

    Private Sub AxWinsock16_CloseEvent(sender As Object, e As EventArgs) Handles AxWinsock16.CloseEvent
        socket_connection_close(AxWinsock16)
    End Sub

    Private Sub AxWinsock16_ConnectionRequest(sender As Object, e As DMSWinsockControlEvents_ConnectionRequestEvent) Handles AxWinsock16.ConnectionRequest
        socket_connection_request(AxWinsock16, e)
    End Sub
    Private Sub AxWinsock16_DataArrival(sender As Object, e As DMSWinsockControlEvents_DataArrivalEvent) Handles AxWinsock16.DataArrival
        socket_dataarrival(AxWinsock16)
    End Sub
    Private Sub AxWinsock17_ConnectEvent(sender As Object, e As EventArgs) Handles AxWinsock17.ConnectEvent
        socket_connected(AxWinsock17)
    End Sub

    Private Sub AxWinsock17_CloseEvent(sender As Object, e As EventArgs) Handles AxWinsock17.CloseEvent
        socket_connection_close(AxWinsock17)
    End Sub

    Private Sub AxWinsock17_ConnectionRequest(sender As Object, e As DMSWinsockControlEvents_ConnectionRequestEvent) Handles AxWinsock17.ConnectionRequest
        socket_connection_request(AxWinsock17, e)
    End Sub
    Private Sub AxWinsock17_DataArrival(sender As Object, e As DMSWinsockControlEvents_DataArrivalEvent) Handles AxWinsock17.DataArrival
        socket_dataarrival(AxWinsock17)
    End Sub

    Private Sub Dvnetworks_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)

    End Sub






    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Panel2.Paint

    End Sub



    Private Sub Keylog_Tick(sender As Object, e As EventArgs) Handles keylog.Tick
        'para di mag error pag wala pang nakaregister na client 
        If totalcomputerregistered = 0 Then
            keylog.Enabled = False
        End If

        previous_selected = selectedpc.Text

        If (GetAsyncKeyState(13)) Then
            If controller.Visible = True Then

            Else
                'naka select ito  para pag unregistered un PC di mag eerror si controller. mag eexit na ang code 
                Select Case CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & selectedpc.Text).Controls("Remarks" & selectedpc.Text).Text
                    Case "Unregistered"
                        keylog.Enabled = False
                        MsgBox("No registration found. This PC has no record in the client computer database, it is either deleted or the computer number was skipped during PC registration.", vbInformation, "Unregistered PC")
                        If (GetAsyncKeyState(13)) Then
                        End If
                        keylog.Enabled = True
                        Exit Sub
                End Select

                controller.selectedpcnumber.Text = selectedpc.Text
                Retrieveby = "controller"
                openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "loadpromoname")
                controller.ShowDialog()
            End If


        End If


        'Delete key sa keyboard
        If (GetAsyncKeyState(46)) Then
            'naka select ito  para pag unregistered un PC di mag eerror si controller. mag eexit na ang code 
            Select Case CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & selectedpc.Text).Controls("Remarks" & selectedpc.Text).Text
                Case "Unregistered"
                    keylog.Enabled = False
                    MsgBox("No registration found. This PC has no record in the client computer database, it is either deleted or the computer number was skipped during PC registration.", vbInformation, "Unregistered PC")
                    If (GetAsyncKeyState(13)) Then
                    End If
                    keylog.Enabled = True
                    Exit Sub
            End Select

            If CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & selectedpc.Text).Controls("Remarks" & selectedpc.Text).Text = "Standby" Then
                Dim res As Integer
                res = MsgBox("You are about to SHUTDOWN client PC" & selectedpc.Text & " ?. Do you want to continue?", vbYesNo, "Terminate system application")
                If res = vbYes Then
                    sendcommand("shutdown", selectedpc.Text)
                End If
            End If


        End If


        'Arrow key up
        If (GetAsyncKeyState(38)) Then

            Dim num1 As Integer = selectedpc.Text
            num1 = num1 - 1
            'naka if dito kasi pag 0 na ung selected pc nag eerrror
            If num1 = 0 Then
                Exit Sub
            End If

            selectedpc.Text = num1
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).BackColor = Color.LightBlue
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("pcnumber" & previous_selected).BackColor = Color.LightBlue
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("Status" & previous_selected).BackColor = Color.LightBlue
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("Time in" & previous_selected).BackColor = Color.LightBlue
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("used time" & previous_selected).BackColor = Color.LightBlue
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("Remaining load" & previous_selected).BackColor = Color.LightBlue
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("Account name" & previous_selected).BackColor = Color.LightBlue
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("Remarks" & previous_selected).BackColor = Color.LightBlue

            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & selectedpc.Text).Controls("pcnumber" & selectedpc.Text).Select()
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & selectedpc.Text).BackColor = Color.Red
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & selectedpc.Text).Controls("pcnumber" & selectedpc.Text).BackColor = Color.White
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & selectedpc.Text).Controls("status" & selectedpc.Text).BackColor = Color.White
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & selectedpc.Text).Controls("Time in" & selectedpc.Text).BackColor = Color.White
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & selectedpc.Text).Controls("used time" & selectedpc.Text).BackColor = Color.White
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & selectedpc.Text).Controls("Remaining load" & selectedpc.Text).BackColor = Color.White
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & selectedpc.Text).Controls("Account name" & selectedpc.Text).BackColor = Color.White
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & selectedpc.Text).Controls("Remarks" & selectedpc.Text).BackColor = Color.White
        End If

        'arrow key down
        If (GetAsyncKeyState(40)) Then

            Dim num1 As Integer = selectedpc.Text
            num1 = num1 + 1
            'naka if dito kasi pag sobra na sa nakaregister na number nag eerrror
            If num1 > computernumber.Text Then
                Exit Sub
            End If

            selectedpc.Text = num1
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).BackColor = Color.LightBlue
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("pcnumber" & previous_selected).BackColor = Color.LightBlue
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("Status" & previous_selected).BackColor = Color.LightBlue
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("Time in" & previous_selected).BackColor = Color.LightBlue
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("used time" & previous_selected).BackColor = Color.LightBlue
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("Remaining load" & previous_selected).BackColor = Color.LightBlue
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("Account name" & previous_selected).BackColor = Color.LightBlue
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("Remarks" & previous_selected).BackColor = Color.LightBlue

            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & selectedpc.Text).Controls("pcnumber" & selectedpc.Text).Select()
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & selectedpc.Text).BackColor = Color.Red
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & selectedpc.Text).Controls("pcnumber" & selectedpc.Text).BackColor = Color.White
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & selectedpc.Text).Controls("status" & selectedpc.Text).BackColor = Color.White
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & selectedpc.Text).Controls("Time in" & selectedpc.Text).BackColor = Color.White
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & selectedpc.Text).Controls("used time" & selectedpc.Text).BackColor = Color.White
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & selectedpc.Text).Controls("Remaining load" & selectedpc.Text).BackColor = Color.White
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & selectedpc.Text).Controls("Account name" & selectedpc.Text).BackColor = Color.White
            CType(timerpanel.Controls("buttonpanel"), Panel).Controls("group" & selectedpc.Text).Controls("Remarks" & selectedpc.Text).BackColor = Color.White
        End If
    End Sub

    Private Sub loadquantity_KeyDown(sender As Object, e As KeyEventArgs) Handles loadquantity.KeyDown
        If e.KeyCode = Keys.Enter Then
            loadquantity.BackColor = Color.White
            If loadquantity.Text = "" Then
                loadquantity.BackColor = Color.Pink
            Else
                With Load_finalizer
                    .loadname.Text = promoselector.Text & " x" & loadquantity.Text
                    .loadname.BackColor = Color.DodgerBlue
                    .notifiercolor.BackColor = Color.DodgerBlue
                    .notifier.BackColor = Color.DodgerBlue
                    .notifier.Text = "Load up"
                    .ShowDialog()
                End With

            End If

        End If
    End Sub

    Private Declare Function GetAsyncKeyState Lib "user32" (ByVal vKey As Integer) As Short

    Private Sub Timerpanel_Paint(sender As Object, e As PaintEventArgs) Handles timerpanel.Paint

    End Sub


    Private Sub Lockbtn_Click(sender As Object, e As EventArgs) Handles lockbtn.Click
        'para sa keylog timer pra hindi nia macatch pag nag enter sa ibang panel
        keylog.Enabled = False
        lock.ShowDialog()
    End Sub

    Private Sub Resetpassword_Click(sender As Object, e As EventArgs) Handles resetpassaccountbtn.Click
        If displaypassword.Text = "Iamthesystemaccount" Then
            MsgBox("Password reset denied. System account can't be change password.", vbExclamation, "Reset password denied")
        Else
            openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "resetclientpassword")
        End If
    End Sub

    Private Sub Deleteclientaccount_Click(sender As Object, e As EventArgs) Handles deleteaccountbtn.Click
        openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "deleteclientaccount")
    End Sub

    Private Sub Openclientinbox_Click(sender As Object, e As EventArgs) Handles showinboxbtn.Click
        openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "viewinbox")
    End Sub

    Private Sub Updategensetbtn_Click_1(sender As Object, e As EventArgs) Handles updategensetbtn.Click
        Dim res As Integer
        res = MsgBox("You are about to save changes in your general settings for your client computers. Do you want to continue?", vbYesNo, "Save changes")
        If res = vbYes Then
            'bale ang gagamiting reference para madelete ung laman ng table ay ung computershop name
            ' delete muna lahat ng record sa table
            DS = New DataSet
            Query = "Delete from A_SettingsForall  WHERE Computer_Shop_Name = '" & mycomputershopname & "'"
            DA = New SqlDataAdapter(Query, conn)
            DA.Fill(DS, "Gensettings")
            dvgensettings.DataSource = DS.Tables("Gensettings")

            'magadd ng bagong data sa table 
            DS = New DataSet
            Query = "Insert into " & "A_SettingsForAll" & " values ('" & loginbanner.Text & "','" & minload.Text & "','" & comshopname.Text & "','" & warningtime.Text & "','" & guiipaddress.Text & "','" & guiport.Text & "')"
            DA = New SqlDataAdapter(Query, conn)
            DA.Fill(DS, "Gensettings")
            dvgensettings.DataSource = DS.Tables("Gensettings")


            mycomputershopname = comshopname.Text


            MsgBox("Settings save successfully", vbInformation, "Saved")
        End If
    End Sub

    Private Sub Deletecomp_Click(sender As Object, e As EventArgs) Handles deletecomp.Click
        If mactodelete = "" Then
            MsgBox("Please select computer to delete.", vbInformation, "No selection")
        Else
            openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "deletecomputer")
        End If
    End Sub

    Private Sub Updateregistrybtn_Click(sender As Object, e As EventArgs) Handles updateregistrybtn.Click
        valueofblank = 0
        checknulltextbox(dbiptxt)
        checknulltextbox(dbusernametxt)
        checknulltextbox(dbpasswordtxt)
        checknulltextbox(backuptime)
        checknulltextbox(backuplocation)
        checknulltextbox(superusername)
        checknulltextbox(superpassword)
        If valueofblank = 0 Then
            Dim res As Integer
            res = MsgBox("Do you want to update your credentials?", vbQuestion + vbYesNo, "Server credentials")
            If res = vbYes Then
                Dim autome As String
                If autobackup.Checked = True Then
                    autome = "True"
                Else
                    autome = "False"
                End If
                With Me
                    ValueToRegistry = .dbiptxt.Text & "/" & .dbusernametxt.Text & "/" & .dbpasswordtxt.Text & "/" & .superusername.Text & "/" & .superpassword.Text & "/" & .backuplocation.Text & "/" & .backuptime.Text & "/" & autome
                End With

                My.Computer.Registry.SetValue("HKEY_CURRENT_USER\SystemApp", "SystemInformation", ValueToRegistry)
                MsgBox("Server credentials updated successfully", vbInformation, "Server credentials")
                GetRegistry()

            End If

        Else

        End If
    End Sub

    Private Sub Backupfindloc_Click(sender As Object, e As EventArgs) Handles backupfindloc.Click
        If (FolderBrowserDialog1.ShowDialog() = DialogResult.OK) Then
            backuplocation.Text = FolderBrowserDialog1.SelectedPath
        End If
    End Sub

    Private Sub Disconnectdbbtn_Click(sender As Object, e As EventArgs) Handles disconnectdbbtn.Click
        Dim res As Integer
        res = MsgBox("You are about to disconnect this system from the SQL server database. Do you want to continue?", vbYesNo + vbQuestion, "Disconnection from SQL server database")
        databasename = "Nodatabase"
        If res = vbYes Then
            openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "Testconnectionstartup")
            conn.Close()
        End If
    End Sub

    Private Sub Connectdbbtn_Click(sender As Object, e As EventArgs) Handles connectdbbtn.Click
        dbconnectionstat.Text = "Connecting..."
        databasename = "Settings"
        openSQLserver(dbiptxt.Text, dbusernametxt.Text, dbpasswordtxt.Text, databasename, "Testconnectionstartup")
    End Sub

    Private Sub Backupbtn_Click(sender As Object, e As EventArgs) Handles backupbtn.Click
        timetag.Text = "Backing up..."
        Try
            Dim filepath As String = backuplocation.Text & "\SCS_DB_Backup"

            '====check muna kung existing ang folder
            'pag wala magcecreate ng bago
            If (Not System.IO.Directory.Exists(filepath)) Then
                System.IO.Directory.CreateDirectory(filepath)
            End If

            ' pag nacreate na lalagyan ngaun ng permission ang folder para pwede magsave ng database 
            Dim UserAccount As String = "NT Service\MSSQLSERVER"
            Dim FolderInfo As IO.DirectoryInfo = New IO.DirectoryInfo(filepath)
            Dim FolderAcl As New DirectorySecurity
            FolderAcl.AddAccessRule(New FileSystemAccessRule(UserAccount, FileSystemRights.Modify, InheritanceFlags.ContainerInherit Or InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow))
            FolderAcl.SetAccessRuleProtection(False, False) 'uncomment to remove existing permissions
            FolderInfo.SetAccessControl(FolderAcl)

            ' pag ok na ung security permission mag backup na 
            Dim cmd As New SqlCommand
            cmd.CommandType = CommandType.Text
            cmd.CommandText = "backup database Settings to disk= '" & filepath & "\Sys.bak" & "'"
            cmd.Connection = conn
            cmd.ExecuteNonQuery()

            timetag.Text = "Backup success at " & TimeOfDay & " " & Today
            timetag.BackColor = Color.Chartreuse
        Catch ex As Exception
            timetag.Text = "Backup Failed at " & TimeOfDay & " " & Today & " Error code - " & ex.Message
            timetag.BackColor = Color.Red
        End Try
    End Sub

    Private Sub Timetag_Click(sender As Object, e As EventArgs) Handles timetag.Click
        MsgBox(timetag.Text)
    End Sub

    Private Sub Autobackup_CheckedChanged(sender As Object, e As EventArgs) Handles autobackup.CheckedChanged
        'naka if para kung bagong bukas ung system hindi magmemessage box kc nabago ang check properties
        If timetag.Text = "" Then
        Else
            If autobackup.Checked = True Then
                groupautobackup.Enabled = True
                timerofbackup.Enabled = True
                MsgBox("System will be backup in " & backuptime.Text & " minute(s). Please save credentials to take effect in the next restart", vbInformation, "System backup")
            Else
                groupautobackup.Enabled = False
                timerofbackup.Enabled = False
                MsgBox("Auto backup disabled. Timer will be reset. Please save credentials to take effect in the next restart", vbInformation, "System backup")
            End If
        End If
        ' meron nito para pagbukas ng system may tuldok na sya sa dulo. yan ang magsasabi na pag nagchange na ng properties ng check pwede na mag message box ung nasa taas 
        timetag.Text = "- Backup not yet initialized."
    End Sub

    Private Sub Dvnetworks_CellContentClick_1(sender As Object, e As DataGridViewCellEventArgs) Handles dvnetworks.CellContentClick
        Dim computerselected As String = dvnetworks.SelectedRows(0).Cells("Client_MAC_Address").Value
        mactodelete = computerselected
    End Sub

    Private Sub Refreshcompregistry_Click(sender As Object, e As EventArgs) Handles refreshcompregistry.Click
        DS = New DataSet
        Query = "Select * from A_Client_Registry"
        DA = New SqlDataAdapter(Query, conn)
        DA.Fill(DS, "allcomputer")
        dvnetworks.DataSource = DS.Tables("allcomputer")
        MsgBox("List refreshed", vbInformation, "Computer registry")
    End Sub

    Private Sub dvnetworks_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dvnetworks.CellClick
        Dim computerselected As String = dvnetworks.SelectedRows(0).Cells("Client_MAC_Address").Value
        mactodelete = computerselected
    End Sub


    Private Sub minload_KeyPress(sender As Object, e As KeyPressEventArgs) Handles minload.KeyPress
        numbersonly(e)
    End Sub



    Private Sub warningtime_KeyPress(sender As Object, e As KeyPressEventArgs) Handles warningtime.KeyPress
        numbersonly(e)
    End Sub

    Private Sub Backuptime_TextChanged(sender As Object, e As EventArgs) Handles backuptime.TextChanged

    End Sub

    Private Sub backuptime_KeyPress(sender As Object, e As KeyPressEventArgs) Handles backuptime.KeyPress
        numbersonly(e)
    End Sub

    Private Sub Groupgeneralsettings_Enter(sender As Object, e As EventArgs) Handles groupgeneralsettings.Enter

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub Label106_Click(sender As Object, e As EventArgs) Handles Label106.Click

    End Sub

    Private Sub Totalprice_TextChanged(sender As Object, e As EventArgs) Handles totalprice.TextChanged

    End Sub

    Private Sub Equivpoints_TextChanged(sender As Object, e As EventArgs) Handles equivpoints.TextChanged

    End Sub

    Private Sub Equivalenttime_TextChanged(sender As Object, e As EventArgs) Handles equivalenttime.TextChanged

    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TextBox2.TextChanged

    End Sub

    Private Sub Totaltime_TextChanged(sender As Object, e As EventArgs) Handles totaltime.TextChanged

    End Sub

    Private Sub Label107_Click(sender As Object, e As EventArgs) Handles Label107.Click

    End Sub
End Class