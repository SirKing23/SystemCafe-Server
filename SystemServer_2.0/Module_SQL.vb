Imports System.Data.SqlClient

Module Module_SQL
    Public conn As SqlConnection
    Public Query As String
    Public DA As SqlDataAdapter
    Public DS As DataSet
    Public Cmd As SqlCommand
    Public dt As DataTable
    Public pcnumbertoreg As Integer
    Public databasename As String = "Settings"
    Public Function openSQLserver(ByVal IPme As String, ByVal Usernameme As String, ByVal Passwordme As String, ByVal DatabaseNameMe As String, ByVal Reason As String)



        conn = New SqlConnection
        conn.ConnectionString = "data source=" & IPme & ";initial catalog=" & DatabaseNameMe & ";user=" & Usernameme & ";password=" & Passwordme & ";MultipleActiveResultSets=true;"



        Try
            If conn.State = ConnectionState.Closed Then
                conn.Open()
                Select Case Reason

                    Case "Testconnectionstartup"
                        'pagloload ng mga accounts galing sa sql server
                        DS = New DataSet
                        Query = "select * from A_RegisteredSystemAccounts"
                        DA = New SqlDataAdapter(Query, conn)
                        DA.Fill(DS, "systemaccounts")
                        GUI.dvsystemaccounts.DataSource = DS.Tables("systemaccounts")

                        'para di makita ang password sa datagridview
                        GUI.dvsystemaccounts.Columns("AccountPassword").Visible = False

                        ' para dun sa drawer lalabas lahat ng account na pwedeng iselect ng administrator para makita kung magkano ang kinita 
                        'ang kasama nito ay nasa userbtn sa mainGUI
                        Try
                            ' naka try sya kasi pag walang nakaregister na account nag eerror sya
                            With GUI.accountselector
                                .DataSource = DS.Tables("systemaccounts")
                                .DisplayMember = "AccountUsername"
                                .ValueMember = "AccountUsername"
                                .SelectedIndex = 0
                            End With
                        Catch ex As Exception

                        End Try




                        'pag di nakaconnect sa sqlserver naka disable ang mga toh pero kung makaconnect naka enable sila
                        With GUI
                            .grouploadadd.Enabled = True
                            .grouploadlist.Enabled = True
                            .groupcreateaccount.Enabled = True
                            .groupaccountlist.Enabled = True
                            .groupgeneralsettings.Enabled = True
                        End With
                        With Login
                            .loginbtn.Enabled = True
                            .msg.Text = ""
                            .connectiontester.Enabled = False
                        End With


                        ' dito na magstart kunin lahat ng settings ng server
                        ' ibig sabihin connection success sa sql server
                        openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "Loadsetsettings")
                        GUI.dbconnectionstat.BackColor = Color.Chartreuse
                        GUI.dbconnectionstat.Text = "Connected"
                        Addlogs("Database connection success. ")
'ACCOUNT LOGIN ====================================================================================================
                    Case "Loginaccount"
                        DS = New DataSet
                        Query = "Select * from A_RegisteredSystemAccounts where AccountUsername = '" & Login.usernametxt.Text & "'"
                        DA = New SqlDataAdapter(Query, conn)
                        DA.Fill(DS, "Loginaccount")
                        Login.dvlogin.DataSource = DS.Tables("Loginaccount")



                        Try

                            myusername = DS.Tables("Loginaccount").Rows(Login.dvlogin.CurrentRow.Index).Item("AccountUsername")
                            mypassword = DS.Tables("Loginaccount").Rows(Login.dvlogin.CurrentRow.Index).Item("AccountPassword")
                            myloginkey = myusername & mypassword
                            myaccesslevel = DS.Tables("Loginaccount").Rows(Login.dvlogin.CurrentRow.Index).Item("Access_Level")
                            myfullname = DS.Tables("Loginaccount").Rows(Login.dvlogin.CurrentRow.Index).Item("Fname")

                            If mypassword = Login.passwordtxt.Text Then
                                With GUI
                                    .logonas.Text = myusername
                                    .accesslevel.Text = myaccesslevel
                                    .User.Text = myusername
                                End With

                                'add ng transaction
                                transactionSystem = "Login"
                                transactionClientusername = "System login"
                                transactionPromo = "-"
                                transactionPrice = 0
                                transactionEquivTime = 0
                                transactionEquivPoints = 0


                                openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "addnewtransaction")





                                'ito ay para sabihin nia sa system kung ilan ang nakaregister na computer sa database
                                'nasa computerregistry timer ang kasunod na code 
                                totalcomputerregistered = GUI.dvnetworks.Rows.Count
                                GUI.computerregistrytimer.Enabled = True



                                GUI.ShowInTaskbar = True
                                Addlogs("Login success.")
                                Addlogs("Welcome " & myusername)
                                Login.Close()
                                Exit Function
                            Else
                                Login.msg.Text = "Wrong username or password"
                            End If




                        Catch ex As Exception
                            Login.msg.Text = "Wrong username or password"

                        End Try

                    Case "TestConnect"
                        InitialSettings.consuccess1.Visible = True
                        InitialSettings.consuccess1.Text = "Connection success!"
                        InitialSettings.testconnectcheck.Visible = True
                        InitialSettings.nextbtn.Text = "Next >"
                        InitialSettings.ch1.Visible = True
                        InitialSettings.msg.Text = ""


                    Case "TestDatabase"

                        InitialSettings.dbcheck1.Visible = True
                        InitialSettings.dbcheck2.Visible = True
                        InitialSettings.dbmsg.Text = "An existing database has been detected! "
                        InitialSettings.success.Visible = True
                        InitialSettings.tablescreator.Enabled = False
                        InitialSettings.ch3.Visible = True
                        InitialSettings.ch4.Visible = True
                        InitialSettings.ProgressBar1.Value = 100
                        InitialSettings.dbpercent.Text = "100%"
                        InitialSettings.congrats.Visible = True
                        InitialSettings.closebtn.Visible = False
                    Case "CreateNewDatabase"
                        'create  the database
                        Dim mycommand As SqlCommand
                        mycommand = conn.CreateCommand
                        mycommand.CommandText = "CREATE DATABASE Settings"
                        mycommand.ExecuteNonQuery()

                        InitialSettings.dbcheck1.Visible = True
                        InitialSettings.ch3.Visible = True







' CREATING TABLES =======================================================================================================================================

                    Case "CreateNewTables"

                        DS = New DataSet
                        Query = "CREATE TABLE " & "A_Load_Setup" & " (Promo_name nvarchar(50) Not NULL,Price nvarchar(50) Not NULL,MinuteLoad nvarchar(50) Not NULL,  Points nvarchar(50) Not null,  ReferenceID nvarchar(50) Not null PRIMARY KEY )"
                        DA = New SqlDataAdapter(Query, conn)
                        DA.Fill(DS, "Loadtable")




                        DS = New DataSet
                        Query = "CREATE TABLE " & "A_SettingsForAll" & " (Website nvarchar(50) Not NULL,Minimum_Load nvarchar(50) Not NULL,Computer_Shop_Name nvarchar(50) Not NULL,  Show_Warning_time nvarchar(50) Not null,  GUIServerIp nvarchar(50) Not null,GUIServerPort nvarchar(50) Not null)"
                        DA = New SqlDataAdapter(Query, conn)
                        DA.Fill(DS, "Settingsforalltable")
                        '|
                        'V
                        ' mag insert ng mga initial value sa general settings 
                        DS = New DataSet
                        Query = "Insert into " & "A_SettingsForAll" & " values ('" & "www.facebook.com/kingmeless" & "','" & 0 & "','" & "System Internet Cafe" & "','" & "2" & "','" & "192.168.1.1" & "','" & "1000" & "')"
                        DA = New SqlDataAdapter(Query, conn)
                        DA.Fill(DS, "InsertInitialValue")



                        DS = New DataSet
                        Query = "CREATE TABLE " & "A_Client_Registry" & " (Client_MAC_Address nvarchar(50) Not NULL,Client_PC_Number nvarchar(50) Not NULL,Client_PC_Mode nvarchar(50) Not NULL,  Client_Auto_Off nvarchar(50) Not null,  Client_Auto_off_time nvarchar(50) Not null,  Client_Port nvarchar(50) Not null)"
                        DA = New SqlDataAdapter(Query, conn)
                        DA.Fill(DS, "Loadtable")


                        DS = New DataSet
                        Query = "CREATE TABLE " & "A_RegisteredClientAccounts" & " (Fname nvarchar(50) Not NULL,Mname nvarchar(50) Not NULL,Lname nvarchar(50) Not NULL,  Birthdate nvarchar(50) Not null,  AccountUsername nvarchar(50) Not null,  AccountPassword nvarchar(50) Not null,  AccountCreatedDate nvarchar(50) Not null,  Remarks nvarchar(50) Not null,  Minuteload nvarchar(50) Not null,  Points nvarchar(50) Not null,  Status nvarchar(50) Not null,  Secret_Question nvarchar(50) Not null,Secret_answer nvarchar(50) Not null,identifier nvarchar(50) Not null)"
                        DA = New SqlDataAdapter(Query, conn)
                        DA.Fill(DS, "Loadtable")


                        DS = New DataSet
                        Query = "CREATE TABLE " & "A_RegisteredSystemAccounts" & " (Fname nvarchar(50) Not NULL,Address nvarchar(50) Not NULL,TIN nvarchar(50) Not NULL,  Birthdate nvarchar(50) Not null,  AccountUsername nvarchar(50) Not null PRIMARY KEY,  AccountPassword nvarchar(50) Not null,  AccountCreatedDate nvarchar(50) Not null,  Access_Level nvarchar(50) Not null)"
                        DA = New SqlDataAdapter(Query, conn)
                        DA.Fill(DS, "Loadtable")




                        DS = New DataSet
                        Query = "CREATE TABLE " & "A_IncomeFromAll" & " (Transaction_Type nvarchar(50) not NULL,Transaction_Time nvarchar(50) not NULL,Transaction_Date nvarchar(50) not NULL,Server nvarchar(50) not NULL,Client_Account nvarchar(50) not NULL,Promo nvarchar(50) not NULL,Price nvarchar(50) not NULL,Minute_Load nvarchar(50) not NULL,Points nvarchar(50) not NULL,Transaction_Number nvarchar(50) not null, ID_column INT NOT NULL IDENTITY(1,1) PRIMARY KEY)"
                        DA = New SqlDataAdapter(Query, conn)
                        DA.Fill(DS, "IncomeForAllTable")




' GENERAL SETTINGS =======================================================================================================================================
                    Case "Loadsetsettings"
                        DS = New DataSet
                        Query = "select * from A_load_setup"
                        DA = New SqlDataAdapter(Query, conn)
                        DA.Fill(DS, "loadsetup")
                        GUI.dvload.DataSource = DS.Tables("loadsetup")

                        '
                        DS = New DataSet
                        Query = "select * from A_SettingsForall"
                        DA = New SqlDataAdapter(Query, conn)
                        DA.Fill(DS, "Gensettings")
                        GUI.dvgensettings.DataSource = DS.Tables("Gensettings")

                        With GUI
                            .comshopname.Text = DS.Tables("Gensettings").Rows(0).Item("Computer_Shop_Name")
                            .guiipaddress.Text = DS.Tables("Gensettings").Rows(0).Item("GUIServerIp")
                            .guiport.Text = DS.Tables("Gensettings").Rows(0).Item("GUIServerPort")
                            .loginbanner.Text = DS.Tables("Gensettings").Rows(0).Item("Website")
                            .minload.Text = DS.Tables("Gensettings").Rows(0).Item("Minimum_Load")
                            .warningtime.Text = DS.Tables("Gensettings").Rows(0).Item("Show_Warning_time")
                        End With

                        'pagbato ng data sa mga container 
                        mycomputershopname = DS.Tables("Gensettings").Rows(0).Item("Computer_Shop_Name")
                        Login.header.Text = mycomputershopname



                        DS = New DataSet
                        Query = "select * from A_Client_Registry"
                        DA = New SqlDataAdapter(Query, conn)
                        DA.Fill(DS, "network")
                        GUI.dvnetworks.DataSource = DS.Tables("network")

                        GUI.comprecord.Text = GUI.dvnetworks.Rows.Count & " registered computer(s)"


                        Addlogs("Settings loaded succesfully.")
' LOAD SETUP =======================================================================================================================================
                    Case "addnewload"
                        Dim res As Integer
                        res = MsgBox("Are you sure you want to add new load promo with promo name " & GUI.newpromoname.Text & " for " & GUI.newpromoequivprice.Text & "Php.?", vbYesNo + vbQuestion, "New promo load")
                        If res = vbYes Then
                            Try
                                DS = New DataSet
                                Query = "Insert into A_Load_Setup values ('" & GUI.newpromoname.Text & "','" & GUI.newpromoequivprice.Text & "','" & GUI.newpromoequivload.Text & "','" & GUI.newpromoequivpoints.Text & "','" & GUI.loadreference.Text & "')"
                                DA = New SqlDataAdapter(Query, conn)
                                DA.Fill(DS, "addnewload")


                                '===== refresh the datagridview of the load 
                                DS = New DataSet
                                Query = "select * from A_load_setup"
                                DA = New SqlDataAdapter(Query, conn)
                                DA.Fill(DS, "loadsetup")
                                With GUI
                                    .dvload.DataSource = DS.Tables("loadsetup")
                                    .newpromoname.Text = ""
                                    .newpromoequivprice.Text = ""
                                    .newpromoequivpoints.Text = ""
                                    .newpromoequivload.Text = ""
                                    .loadreference.Text = ""
                                End With
                                Addlogs("New load registration completed. Load name " & GUI.newpromoname.Text)
                                MsgBox("Your new load has been successfully registered to the system!", vbInformation, "New promo load")
                            Catch ex As Exception
                                MsgBox("Cannot insert multiple Load promo with existing promo name!", vbCritical, "Duplicate promo name")
                                GUI.newpromoname.BackColor = Color.Pink
                            End Try

                        End If

                    Case "deleteload"
                        Dim res1 As Integer
                        res1 = MsgBox("Are you sure you want to delete load promo with promo name " & todeletetxt, vbYesNo + vbQuestion, "Delete load")
                        If res1 = vbYes Then
                            DS = New DataSet
                            Query = "DELETE FROM A_Load_Setup WHERE ReferenceID = '" & todeletetxt & "'"
                            DA = New SqlDataAdapter(Query, conn)
                            DA.Fill(DS, "deleteload")


                            '===== refresh the datagridview of the load 
                            DS = New DataSet
                            Query = "select * from A_load_setup"
                            DA = New SqlDataAdapter(Query, conn)
                            DA.Fill(DS, "loadsetup")
                            GUI.dvload.DataSource = DS.Tables("loadsetup")

                            Addlogs("New load registration completed. Load name " & todeletetxt)
                            MsgBox("Deleted successfully", vbInformation, "Load promo deleted")

                        End If

                    Case "refreshload"
                        DS = New DataSet
                        Query = "select * from A_load_setup"
                        DA = New SqlDataAdapter(Query, conn)
                        DA.Fill(DS, "loadsetup")
                        MsgBox("List refreshed", vbInformation, "Load list")



'SYSTEM ACCOUNT MANAGEMENT ====================================================================================
                    Case "addnewaccount"
                        Dim res As Integer
                        res = MsgBox("Are you sure you want to Register " & GUI.newacctfullname.Text & " as " & GUI.newacctaccesslevel.Text & "?", vbYesNo + vbQuestion, "Register new account")
                        If res = vbYes Then
                            Try
                                DS = New DataSet
                                Query = "Insert into A_RegisteredSystemAccounts values ('" & GUI.newacctfullname.Text & "','" & GUI.newacctaddress.Text & "','" & GUI.newaccttinnumb.Text & "','" & GUI.newacctbday.Text & "','" & GUI.newacctusername.Text & "','" & GUI.newacctpassword2.Text & "','" & Today & "','" & GUI.newacctaccesslevel.Text & "')"
                                DA = New SqlDataAdapter(Query, conn)
                                DA.Fill(DS, "addnewaccount")


                                '======= create ng new table para sa account 
                                DS = New DataSet
                                Query = "CREATE TABLE  A_RegisteredSystemAccountTableFor" & GUI.newacctusername.Text & " (Transaction_Type nvarchar(50) not NULL,Transaction_Time nvarchar(50) not NULL,Transaction_Date nvarchar(50) not NULL,Server nvarchar(50) not NULL,Client_Account nvarchar(50) not NULL,Promo nvarchar(50) not NULL,Price nvarchar(50) not NULL,Minute_Load nvarchar(50) not NULL,Points nvarchar(50) not NULL,Transaction_Number nvarchar(50) not null, ID_column INT NOT NULL IDENTITY(1,1) PRIMARY KEY)"
                                DA = New SqlDataAdapter(Query, conn)
                                DA.Fill(DS, "IncomeforCurrentUser")


                                '===== refresh the datagridview of the load 
                                DS = New DataSet
                                Query = "select * from A_RegisteredSystemAccounts"
                                DA = New SqlDataAdapter(Query, conn)
                                DA.Fill(DS, "systemaccounts")
                                GUI.dvsystemaccounts.Columns("AccountPassword").Visible = False
                                With GUI
                                    .dvsystemaccounts.DataSource = DS.Tables("systemaccounts")
                                    .newacctfullname.Text = ""
                                    .newacctaccesslevel.Text = ""
                                    .newacctaddress.Text = ""
                                    .newacctpassword1.Text = ""
                                    .newacctpassword2.Text = ""
                                    .newaccttinnumb.Text = ""
                                    .newacctusername.Text = ""
                                End With

                                'refresh ng account selector sa drawer
                                With GUI.accountselector
                                    .DataSource = DS.Tables("systemaccounts")
                                    .DisplayMember = "AccountUsername"
                                    .ValueMember = "AccountUsername"
                                    .SelectedIndex = 0
                                End With
                                Addlogs("New account registration completed. Account name " & GUI.newacctusername.Text)
                                MsgBox("Account successfully registered to the system!", vbInformation, "New account")
                            Catch ex As Exception
                                MsgBox(ex.Message)
                                MsgBox("Username already registered! Please type a different username.", vbCritical, "Duplicate username")
                                GUI.newacctusername.BackColor = Color.Pink
                            End Try

                        End If
                        res = Nothing


                    Case "deleteaccount"
                        If todeletetxt = "" Then
                            MsgBox("Select account in the list", vbOKOnly, "No selection")
                            Exit Function
                        Else
                            If todeletetxt = myusername Then
                                MsgBox("Account currently login cannot be deleted", vbCritical, "Access denied")
                                Exit Function
                            End If


                        End If

                        Dim res1 As Integer
                        res1 = MsgBox("If you delete this account all transactions made by this user will also be deleted and cannot be undo. Do you want to delete " & todeletetxt & "?", vbYesNo + vbQuestion, "Delete account confirmation")
                        If res1 = vbYes Then
                            DS = New DataSet
                            Query = "DELETE FROM A_RegisteredSystemAccounts WHERE AccountUsername = '" & todeletetxt & "'"
                            DA = New SqlDataAdapter(Query, conn)
                            DA.Fill(DS, "deleteaccount")

                            '=idrop or idelete ang table mula sa database 

                            DS = New DataSet
                            Query = "Drop table A_RegisteredSystemAccountTableFor" & todeletetxt
                            DA = New SqlDataAdapter(Query, conn)
                            DA.Fill(DS, "systemaccounts")

                            '===== refresh the datagridview of the load 
                            DS = New DataSet
                            Query = "select * from A_RegisteredSystemAccounts"
                            DA = New SqlDataAdapter(Query, conn)
                            DA.Fill(DS, "systemaccounts")
                            GUI.dvsystemaccounts.DataSource = DS.Tables("systemaccounts")

                            GUI.dvsystemaccounts.Columns("AccountPassword").Visible = False

                            'refresh ng account selector sa drawer
                            'nakatry kc pag wlang account nag eerror
                            'kasi walang value na makuha 
                            Try
                                With GUI.accountselector
                                    .DataSource = DS.Tables("systemaccounts")
                                    .DisplayMember = "AccountUsername"
                                    .ValueMember = "AccountUsername"
                                    .SelectedIndex = 0
                                End With
                            Catch ex As Exception

                            End Try


                            todeletetxt = ""
                            Addlogs("Account deleted. Account name " & todeletetxt)
                            MsgBox("Account deleted successfully", vbInformation, "Account Deleted")

                        End If
                        res1 = Nothing

                    Case "addnewtransaction"

                        'add ng bago 


                        Dim Splfrom1() As String = Split(GUI.dateme.Text, "/")
                        Dim dayme As Integer = Splfrom1(0)
                        Dim monthme As Integer = Splfrom1(1) * 100
                        Dim yearme As Integer = Splfrom1(2)
                        transactionCode = yearme + monthme + dayme



                        DS = New DataSet
                        Query = ("Insert into A_RegisteredSystemAccountTableFor" & myusername & " values ('" & transactionSystem & "','" & TimeOfDay & "','" & Today & "','" & Environment.MachineName & " - " & myusername & "','" & transactionClientusername & "','" & transactionPromo & "','" & transactionPrice & "','" & transactionEquivTime & "','" & transactionEquivPoints & "','" & transactionCode & "')")
                        DA = New SqlDataAdapter(Query, conn)
                        DA.Fill(DS, "addsystemtransaction")



                    Case "refreshaccountlist"
                        DS = New DataSet
                        Query = "select * from A_RegisteredSystemAccounts"
                        DA = New SqlDataAdapter(Query, conn)
                        DA.Fill(DS, "systemaccounts")
                        GUI.dvsystemaccounts.Columns("AccountPassword").Visible = False
                        MsgBox("Account list refreshed", vbInformation, "Account list")

'CLIENT ACCOUNT MANAGEMENT ==============================================================================================
                    Case "addnewclientaccount"
                        Try
                            DS = New DataSet
                            Query = "Select * from A_RegisteredClientAccounts where AccountUsername = '" & GUI.username.Text & "'"
                            DA = New SqlDataAdapter(Query, conn)
                            DA.Fill(DS, "UniqueSearch")
                            GUI.searchclient.DataSource = DS.Tables("UniqueSearch")
                            Dim uniqueistrue As String
                            uniqueistrue = DS.Tables("UniqueSearch").Rows(GUI.searchclient.CurrentRow.Index).Item("Status")

                            MsgBox("Username already exist!", vbCritical, "Already exist")
                            DS = Nothing
                            DA = Nothing

                        Catch ex As Exception
                            'pag wala gagawa na ng bagong account 
                            ' create muna ng unique identifier number 
                            Create_unique_identifier()
                            DS = New DataSet
                            With GUI
                                Query = ("Insert into A_RegisteredClientAccounts values ('" & .fname.Text & "','" & .mname.Text & "','" & .lname.Text & "','" & .bdate.Text & "','" & .username.Text & "','" & .pass2.Text & "','" & Today & "','" & "Activated" & "','" & 0 & "','" & 0 & "','" & "Offline" & "','" & .secquestion.Text & "','" & .secanswer.Text & "','" & unique_identifier_value & "')")
                                DA = New SqlDataAdapter(Query, conn)
                                DA.Fill(DS, "Register")


                                'create new inbox
                                table_name = "Client_Account_" & unique_identifier_value
                                openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "Create_New_Inbox")



                                'add new value in inbox

                                TransactionType = "Welcome " & .username.Text


                                openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "add_data_inbox")

                                With GUI

                                    .fname.Text = ""
                                    .mname.Text = ""
                                    .lname.Text = ""
                                    .username.Text = ""
                                    .pass1.Text = ""
                                    .pass2.Text = ""
                                    .secanswer.Text = ""
                                    .secquestion.Text = ""
                                    .username.Text = ""

                                End With
                                DS = Nothing
                                DA = Nothing
                            End With
                        End Try

                    Case "deleteclientaccount"
                        Dim res1 As Integer
                        res1 = MsgBox("Deleting this account will also delete all of its transaction details including remaining Load and points. Do you want to conitnue deleting " & GUI.displayusername.Text & "?", vbYesNo + vbQuestion, "Delete account confirmation")
                        If res1 = vbYes Then
                            DS = New DataSet
                            Query = "DELETE FROM A_RegisteredClientAccounts WHERE identifier = '" & GUI.displayid.Text & "'"
                            DA = New SqlDataAdapter(Query, conn)
                            DA.Fill(DS, "deleteclientaccount")

                            '=idrop or idelete ang table mula sa database 
                            DS = New DataSet
                            Query = "Drop table Client_Account_" & GUI.displayid.Text
                            DA = New SqlDataAdapter(Query, conn)
                            DA.Fill(DS, "deleteclientaccount")

                            '===== refresh the datagridview 
                            Addlogs("Client account deleted. Account name " & GUI.displayusername.Text)
                            openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "loadallclientaccounts")
                            MsgBox("Account deleted successfully", vbInformation, "Account Deleted")

                        End If
                        res1 = Nothing

                    Case "resetclientpassword"
                        Dim res As Integer
                        res = MsgBox("Do you want to reset password of " & GUI.displayusername.Text & "?", vbYesNo + vbInformation, "Password reset confirmation")
                        If res = vbYes Then

                            DS = New DataSet
                            Query = "Update A_RegisteredClientAccounts Set AccountPassword='" & "12345" & "' where identifier='" & GUI.displayid.Text & "'"
                            DA = New SqlDataAdapter(Query, conn)
                            DA.Fill(DS, "resetclientaccountpassword")
                            MsgBox("Password of " & GUI.displayusername.Text & " has been successfully reset. Please change temporary password immediately" & vbNewLine & "New password is 12345", vbInformation, "Reset success")

                        End If
                    Case "setclientoffline"
                        DS = New DataSet
                        Query = "Update A_RegisteredClientAccounts Set Status='" & "Offline" & "' where identifier='" & GUI.displayid.Text & "'"
                        DA = New SqlDataAdapter(Query, conn)
                        DA.Fill(DS, "setstatus")

                    Case "setclientonline"
                        DS = New DataSet
                        Query = "Update A_RegisteredClientAccounts Set Status='" & "Online" & "' where identifier='" & GUI.displayid.Text & "'"
                        DA = New SqlDataAdapter(Query, conn)
                        DA.Fill(DS, "setstatus")
                    Case "setdeactivated"
                        DS = New DataSet
                        Query = "Update A_RegisteredClientAccounts Set Remarks='" & "Deactivated" & "' where identifier='" & GUI.displayid.Text & "'"
                        DA = New SqlDataAdapter(Query, conn)
                        DA.Fill(DS, "setstatus")
                    Case "setactivated"
                        DS = New DataSet
                        Query = "Update A_RegisteredClientAccounts Set Remarks='" & "Activated" & "' where identifier='" & GUI.displayid.Text & "'"
                        DA = New SqlDataAdapter(Query, conn)
                        DA.Fill(DS, "setstatus")
'INBOX MANAGEMENT ==============================================================================================================

                    Case "Create_New_Inbox"
                        Try
                            Query = "CREATE TABLE " & table_name & " (Transaction_Type nvarchar(50) not NULL,Transaction_Time nvarchar(50) not NULL,Transaction_Date nvarchar(50) not NULL,PCno nvarchar(50) not NULL,Load nvarchar(50) not NULL, Description nvarchar(50) not null, ID_column INT NOT NULL IDENTITY(1,1) PRIMARY KEY)"
                            DA = New SqlDataAdapter(Query, conn)
                            DA.Fill(DS, "NewClientHistorytable")
                            'dahil bagong gawa ang load nia ay 0
                            clientload = 0
                            MsgBox("Tagumpay! Salamat sa pagtangkilik. Na i-register na ang iyong account. Maari ka nang mag laro at mag internet gamit ang iyong personal na account. Mag load lamang ng kahit anong promo para magamit ang iyong account! " & vbNewLine & "Ang iyong Unique Account number ay " & unique_identifier_value, vbInformation, "Congratulations")
                        Catch ex As Exception
                            MsgBox("Old inbox augemented -" & ex.Message, vbInformation, "Inbox exist")
                        End Try


                    Case "add_data_inbox"

                        'add ng bago 
                        DS = New DataSet
                        Query = ("Insert into " & table_name & " values ('" & TransactionType & "','" & TimeOfDay & "','" & Today & "','" & Environment.MachineName & " - " & myusername & "','" & clientload & "','" & DataDescription & "')")
                        DA = New SqlDataAdapter(Query, conn)
                        DA.Fill(DS, "Addtoinbox")



                    Case "viewinbox"

                        DS = New DataSet
                        Query = "Select * from Client_Account_" & GUI.displayid.Text
                        DA = New SqlDataAdapter(Query, conn)
                        DA.Fill(DS, "viewinbox")
                        GUI.dvinbox.DataSource = DS.Tables("viewinbox")
                        GUI.recordcount.Text = GUI.dvinbox.Rows.Count & " record(s) found"
                        GUI.tagme.Text = "Inbox"

 'Search account===================================================================================================
                    Case "searchclientaccount"
                        GUI.recordcount.Text = "Searching..."
                        wheretosearch = GUI.searchtoselector.Text

                        Select Case wheretosearch
                            Case "Username"
                                Query = "Select * from A_RegisteredClientAccounts where AccountUsername = '" & GUI.searchtxt.Text & "'"
                            Case "Status"
                                Query = "Select * from A_RegisteredClientAccounts where Status = '" & GUI.statusselector.Text & "'"
                            Case "First name"
                                Query = "Select * from A_RegisteredClientAccounts where Fname = '" & GUI.searchtxt.Text & "'"
                            Case "Last name"
                                Query = "Select * from A_RegisteredClientAccounts where Lname = '" & GUI.searchtxt.Text & "'"
                            Case "Date created"
                                Query = "Select * from A_RegisteredClientAccounts where AccountCreatedDate = '" & GUI.DateTimePicker1.Text & "'"
                            Case "Activation"
                                Query = "Select * from A_RegisteredClientAccounts where Remarks = '" & GUI.activationselector.Text & "'"
                        End Select


                        Try
                            DS = New DataSet
                            DA = New SqlDataAdapter(Query, conn)
                            DA.Fill(DS, "Search")
                            GUI.dvinbox.DataSource = DS.Tables("Search")
                            GUI.recordcount.Text = GUI.dvinbox.Rows.Count & " record(s) found"

                            With GUI
                                .displayfullname.Text = DS.Tables("Search").Rows(GUI.dvinbox.CurrentRow.Index).Item("Fname") & " " & DS.Tables("Search").Rows(GUI.dvinbox.CurrentRow.Index).Item("Mname") & " " & DS.Tables("Search").Rows(GUI.dvinbox.CurrentRow.Index).Item("Lname")
                                .displayusername.Text = DS.Tables("Search").Rows(GUI.dvinbox.CurrentRow.Index).Item("AccountUsername")
                                .displaypassword.Text = DS.Tables("Search").Rows(GUI.dvinbox.CurrentRow.Index).Item("AccountPassword")
                                .displaydatecreated.Text = DS.Tables("Search").Rows(GUI.dvinbox.CurrentRow.Index).Item("AccountCreatedDate")
                                .displayload.Text = DS.Tables("Search").Rows(GUI.dvinbox.CurrentRow.Index).Item("Minuteload")
                                .displaypoints.Text = DS.Tables("Search").Rows(GUI.dvinbox.CurrentRow.Index).Item("Points")
                                .displayid.Text = DS.Tables("Search").Rows(GUI.dvinbox.CurrentRow.Index).Item("identifier")

                                Dim statusme As String = DS.Tables("Search").Rows(GUI.dvinbox.CurrentRow.Index).Item("Status")
                                Dim activationme As String = DS.Tables("Search").Rows(GUI.dvinbox.CurrentRow.Index).Item("Remarks")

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
                            GUI.tagme.Text = "Search result"
                            openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "viewinbox")
                            '  GUI.dvinbox.Columns("AccountPassword").Visible = False
                            '  GUI.dvinbox.Columns("Secret_Question").Visible = False
                            '  GUI.dvinbox.Columns("Secret_answer").Visible = False
                        Catch ex As Exception

                            With GUI
                                .displayfullname.Text = ""
                                .displayusername.Text = ""
                                .displaydatecreated.Text = ""
                                .displayload.Text = ""
                                .displaypoints.Text = ""
                                .displayid.Text = ""
                                .deleteaccountbtn.Enabled = False
                                .resetpassaccountbtn.Enabled = False
                                .showinboxbtn.Enabled = False
                                .loadupbtn.Enabled = False
                                .loaddownbtn.Enabled = False
                                .tagme.Text = "Search result"
                                .dvinbox.Columns("AccountPassword").Visible = False
                                .dvinbox.Columns("Secret_Question").Visible = False
                                .dvinbox.Columns("Secret_answer").Visible = False
                            End With

                            MsgBox("No result found", vbInformation, "Search")
                        End Try


                    Case "loadallclientaccounts"
                        GUI.recordcount.Text = "Loading..."
                        DS = New DataSet
                        Query = "Select * from A_RegisteredClientAccounts"
                        DA = New SqlDataAdapter(Query, conn)
                        DA.Fill(DS, "Search")
                        GUI.dvinbox.DataSource = DS.Tables("Search")
                        GUI.dvinbox.Columns("AccountPassword").Visible = False
                        GUI.dvinbox.Columns("Secret_Question").Visible = False
                        GUI.dvinbox.Columns("Secret_answer").Visible = False
                        GUI.recordcount.Text = GUI.dvinbox.Rows.Count & " record(s) found"
                        GUI.tagme.Text = "Client list"
                        GUI.deleteaccountbtn.Enabled = False
                        GUI.resetpassaccountbtn.Enabled = False
                        GUI.showinboxbtn.Enabled = False
                        With GUI
                            .displayfullname.Text = ""
                            .displayusername.Text = ""
                            .displaydatecreated.Text = ""
                            .displayload.Text = ""
                            .displaypoints.Text = ""
                            .displayid.Text = ""
                            .deleteaccountbtn.Enabled = False
                            .resetpassaccountbtn.Enabled = False
                            .showinboxbtn.Enabled = False
                            .loadupbtn.Enabled = False
                            .loaddownbtn.Enabled = False
                            .tagme.Text = "Search result"
                        End With
'INCOME MANAGEMENT ==============================================================================================

' iloload nito ang income ng current user 
                    Case "LoadIncome"

                        GUI.totalrecords.Text = "Retrieving..."
                        Dim accounttoviewsale As String
                        Dim fromdatetime As String
                        Dim fromdateAMPM As String
                        Dim todatetime As String
                        Dim todateAMPM As String
                        Dim date1 As String
                        Dim date2 As String
                        ' pag server ang access level nia ung mismong username lang nia ang magloload pero kung hindi .. dedepende sa account selector sa drawer




                        accounttoviewsale = GUI.accountselector.Text

                        'hatiin muna ang date value 
                        Dim Splfrom() As String = Split(GUI.fromdate.Value, " ")

                            date1 = Splfrom(0)
                            fromdatetime = Splfrom(1)
                            fromdateAMPM = Splfrom(2)

                        'hatiin ng mas maliliit 
                        Dim Splfrom1() As String = Split(date1, "/")
                            Dim dayme As Integer = Splfrom1(0) * 1
                            Dim monthme As Integer = Splfrom1(1) * 100
                            Dim yearme As Integer = Splfrom1(2)
                        'ipag add lahat ng value - ibig sabihin each day represent 1 number plus ung taon
                        date1 = dayme + monthme + yearme

                        'hatiin ng mas maliliit 
                        Dim Splto() As String = Split(GUI.todate.Value, " ")
                            date2 = Splto(0)
                            todatetime = Splto(1)
                            todateAMPM = Splto(2)


                            Dim Splto1() As String = Split(date2, "/")
                            Dim daymeto As Integer = Splto1(0) * 1
                            Dim monthmeto As Integer = Splto1(1) * 100
                            Dim yearmeto As Integer = Splto1(2)
                        'ipag add lahat ng value - ibig sabihin each day represent 1 number plus ung taon
                        date2 = daymeto + monthmeto + yearmeto

                        Dim num1 As Integer = date1
                        Dim num2 As Integer = date2
                        If num2 < num1 Then
                            MsgBox("Search parameter is incorrect." & vbNewLine & "Please make sure that (From Date) is earlier than (To Date).", vbExclamation, "Date error")
                            Exit Function
                        Else

                        End If


                        DS = New DataSet
                        Query = "select * from A_RegisteredSystemAccountTableFor" & accounttoviewsale & " where Transaction_Number between " & "'" & date1 & "'" & " AND " & "'" & date2 & "'"

                        DA = New SqlDataAdapter(Query, conn)
                        DA.Fill(DS, "sortedincome")
                        GUI.dvsalesreport.DataSource = DS.Tables("sortedincome")

                        Dim count As Long = GUI.dvsalesreport.Rows.Count
                        If count > 0 Then
                            GUI.totalrecords.Text = count & " transaction(s)"
                            Accounting(count)
                        Else
                            With GUI
                                .loaduptransaction.Text = 0
                                .deducttransaction.Text = 0
                                .totaltransaction.Text = 0
                                .totalsale.Text = 0
                                .deductamount.Text = 0
                                .TotalAmount.Text = 0
                                .totalminute.Text = 0
                                .totalpoints.Text = 0
                                .totalrecords.Text = "No recorded transaction"
                            End With

                        End If
'LOADING SECTION====================================================================================================================                                               
                    Case "loadpromoname"
                        DS = New DataSet
                        Query = "select * from A_Load_Setup"
                        DA = New SqlDataAdapter(Query, conn)
                        DA.Fill(DS, "loadpromo")
                        ' naka try kasi mag eerror pag wala pang load na nakalagay 
                        If Retrieveby = "controller" Then
                            Try
                                With controller.promoselector
                                    .DataSource = DS.Tables("loadpromo")
                                    .DisplayMember = "Promo_name"
                                    .ValueMember = "Promo_name"
                                    .SelectedIndex = 0
                                End With

                            Catch ex As Exception

                            End Try

                        Else
                            Try
                                With GUI.promoselector
                                    .DataSource = DS.Tables("loadpromo")
                                    .DisplayMember = "Promo_name"
                                    .ValueMember = "Promo_name"
                                    .SelectedIndex = 0
                                End With
                            Catch ex As Exception

                            End Try

                        End If

                        'para marefresh ung mga value 


                        openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "retrievepromodetails")

                    Case "retrievepromodetails"
                        ' naka try kasi sa unang bukas ng system pag lalagyan palang ng value ung selector ang lumalabas na value ay
                        ' datarow kaya nag eerror 
                        Try
                            If Retrieveby = "controller" Then
                                Query = "select * from A_Load_Setup WHERE Promo_name = '" & controller.promoselector.SelectedValue & "'"
                            Else
                                Query = "select * from A_Load_Setup WHERE Promo_name = '" & GUI.promoselector.SelectedValue & "'"
                            End If


                            DS = New DataSet
                            DA = New SqlDataAdapter(Query, conn)
                            DA.Fill(DS, "promoselect")
                            controller.datagridview1.DataSource = DS.Tables("promoselect")

                            If Retrieveby = "controller" Then
                                With controller
                                    .unitprice.Text = DS.Tables("promoselect").Rows(0).Item("Price")
                                    Dim num1 As Integer = .loadquantity.Text
                                    Dim num2 As Integer = .unitprice.Text
                                    num1 = num1 * num2
                                    .totalprice.Text = num1

                                    .equivalenttime.Text = DS.Tables("promoselect").Rows(0).Item("MinuteLoad")
                                    Dim num3 As Integer = .loadquantity.Text
                                    Dim num4 As Integer = .equivalenttime.Text
                                    num3 = num3 * num4
                                    .totaltime.Text = num3



                                    .equivpoints.Text = DS.Tables("promoselect").Rows(0).Item("Points")
                                    Dim num5 As Integer = .equivpoints.Text
                                    Dim num6 As Integer = .loadquantity.Text
                                    num5 = num5 * num6
                                    .equivpoints.Text = num5

                                    num1 = Nothing
                                    num2 = Nothing
                                    num3 = Nothing
                                    num4 = Nothing
                                    num5 = Nothing
                                    num6 = Nothing

                                End With

                            Else
                                With GUI
                                    .unitprice.Text = DS.Tables("promoselect").Rows(0).Item("Price")
                                    Dim num1 As Integer = .loadquantity.Text
                                    Dim num2 As Integer = .unitprice.Text
                                    num1 = num1 * num2
                                    .totalprice.Text = num1

                                    .equivalenttime.Text = DS.Tables("promoselect").Rows(0).Item("MinuteLoad")
                                    Dim num3 As Integer = .loadquantity.Text
                                    Dim num4 As Integer = .equivalenttime.Text
                                    num3 = num3 * num4
                                    .totaltime.Text = num3



                                    .equivpoints.Text = DS.Tables("promoselect").Rows(0).Item("Points")
                                    Dim num5 As Integer = .equivpoints.Text
                                    Dim num6 As Integer = .loadquantity.Text
                                    num5 = num5 * num6
                                    .equivpoints.Text = num5

                                    num1 = Nothing
                                    num2 = Nothing
                                    num3 = Nothing
                                    num4 = Nothing
                                    num5 = Nothing
                                    num6 = Nothing

                                End With

                            End If
                        Catch ex As Exception

                        End Try

 'Loadup>>>>>>>>>>>>>>>>>>
                    Case "loadup"
                        Dim num1 As Long = GUI.displayload.Text
                        Dim num2 As Long = GUI.totaltime.Text
                        Dim newload As Long = num1 + num2
                        Dim num3 As Long = GUI.displaypoints.Text
                        Dim num4 As Long = GUI.equivpoints.Text
                        Dim newpoints As Long = num3 + num4

                        'iupdate ang load at points 
                        DS = New DataSet
                        Query = "Update A_RegisteredClientAccounts Set Minuteload='" & newload & "' where identifier='" & GUI.displayid.Text & "'"
                        DA = New SqlDataAdapter(Query, conn)
                        DA.Fill(DS, "loadupaccount")

                        DS = New DataSet
                        Query = "Update A_RegisteredClientAccounts Set Points='" & newpoints & "' where identifier='" & GUI.displayid.Text & "'"
                        DA = New SqlDataAdapter(Query, conn)
                        DA.Fill(DS, "loadupaccount")

                        GUI.displayload.Text = newload
                        GUI.displaypoints.Text = newpoints


                        'mag add ng entry sa inbox 
                        DataDescription = GUI.promoselector.Text & "  x " & GUI.loadquantity.Text & " = ET : " & num2 & ", EP : " & num4
                        TransactionType = "Load up"
                        clientload = "New Load : " & newload & ", New Point(s) : " & newpoints
                        table_name = "Client_Account_" & GUI.displayid.Text
                        openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "add_data_inbox")

                        'refresh ang inbox 
                        openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "viewinbox")


                        'mag add ng entry sa account ng systemaccount 
                        transactionSystem = "Load up"
                        transactionClientusername = GUI.displayusername.Text
                        transactionPromo = GUI.promoselector.Text
                        transactionPrice = GUI.totalprice.Text
                        transactionEquivTime = GUI.equivalenttime.Text
                        transactionEquivPoints = GUI.equivpoints.Text

                        openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "addnewtransaction")




                        MsgBox(GUI.promoselector.Text & " x " & GUI.loadquantity.Text & " has been successfully loaded to " & GUI.displayusername.Text & vbNewLine & "New load is " & newload & vbNewLine & "New point(s) is " & newpoints, vbInformation, "Load up success")
                        Load_finalizer.Close()


                    Case "loaddown"
                        Dim num1 As Long = GUI.displayload.Text
                        Dim num2 As Long = GUI.totaltime.Text
                        Dim newload As Long = num1 - num2
                        Dim num3 As Long = GUI.displaypoints.Text
                        Dim num4 As Long = GUI.equivpoints.Text
                        Dim newpoints As Long = num3 - num4

                        If num2 > num1 Then ' mas mataas ang deduct na load kesa sa load 
                            If num4 > num3 Then ' mas mataas ang deduct na points kesa sa points 
                                MsgBox("Deduction from this account cannot be proceed because remaining load and total points earned is lower than the load to be deducted." & vbNewLine & "Remaining Load :" & num1 & vbNewLine & "Load to deduct :" & GUI.totaltime.Text & vbNewLine & "Remaining point(s) :" & GUI.displaypoints.Text & vbNewLine & "Points to deduct :" & num4, vbExclamation, "Load deduction aborted")
                                Load_finalizer.Close()
                            Else
                                ' pwede sa points d pwede sa load 
                                Dim res As Integer
                                res = MsgBox("Deduction will only be made in Earned points but not in minute load. Do you want to continue?", vbYesNo + vbQuestion, "Deduct point(s) only")
                                If res = vbYes Then
                                    DS = New DataSet
                                    Query = "Update A_RegisteredClientAccounts Set Points='" & newpoints & "' where identifier='" & GUI.displayid.Text & "'"
                                    DA = New SqlDataAdapter(Query, conn)
                                    DA.Fill(DS, "loaddown")
                                    GUI.displaypoints.Text = newpoints


                                    'mag add ng entry sa inbox 
                                    DataDescription = GUI.promoselector.Text & "  x " & GUI.loadquantity.Text & " = ET : " & "Insufficient" & ", EP : " & num4
                                    TransactionType = "Loaddownp"
                                    clientload = " New Point(s) : " & newpoints
                                    table_name = "Client_Account_" & GUI.displayid.Text
                                    openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "add_data_inbox")

                                    'add ng transaction
                                    transactionSystem = "Deduct"
                                    transactionClientusername = GUI.displayusername.Text
                                    transactionPromo = GUI.promoselector.Text
                                    transactionPrice = GUI.totalprice.Text
                                    transactionEquivTime = 0
                                    transactionEquivPoints = GUI.equivpoints.Text

                                    openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "addnewtransaction")

                                    MsgBox(GUI.promoselector.Text & " x " & GUI.loadquantity.Text & " has been successfully deducted to " & GUI.displayusername.Text & vbNewLine & "New point(s) is " & newpoints, vbInformation, "Load down success")
                                    Load_finalizer.Close()
                                End If

                            End If

                        Else
                            'mas mataas ang actual load kesa sa ideduct
                            If num4 > num3 Then ' mas mataas ang deduct na points kesa sa points 
                                Dim res As Integer
                                res = MsgBox("Deduction will only be made in Minute load but not in earned point(s). Do you want to continue?", vbYesNo + vbQuestion, "Deduct load time only")
                                If res = vbYes Then
                                    DS = New DataSet
                                    Query = "Update A_RegisteredClientAccounts Set MinuteLoad='" & newload & "' where identifier='" & GUI.displayid.Text & "'"
                                    DA = New SqlDataAdapter(Query, conn)
                                    DA.Fill(DS, "loaddown")
                                    GUI.displayload.Text = newload


                                    'mag add ng entry sa inbox 
                                    DataDescription = GUI.promoselector.Text & "  x " & GUI.loadquantity.Text & " = ET : " & num4 & ", EP : " & "Insufficient"
                                    TransactionType = "Load down"
                                    clientload = " New Load : " & newload
                                    table_name = "Client_Account_" & GUI.displayid.Text
                                    openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "add_data_inbox")

                                    'add ng entry sa transaction
                                    transactionSystem = "Deduct"
                                    transactionClientusername = GUI.displayusername.Text
                                    transactionPromo = GUI.promoselector.Text
                                    transactionPrice = GUI.totalprice.Text
                                    transactionEquivTime = GUI.equivalenttime.Text
                                    transactionEquivPoints = 0


                                    openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "addnewtransaction")

                                    MsgBox(GUI.promoselector.Text & " x " & GUI.loadquantity.Text & " has been successfully deducted to " & GUI.displayusername.Text & vbNewLine & "New load is " & newload, vbInformation, "Load down success")
                                    Load_finalizer.Close()
                                End If

                            Else
                                'mas mataas ang actual load at points ng client kesa sa idededuct
                                DS = New DataSet
                                Query = "Update A_RegisteredClientAccounts Set MinuteLoad='" & newload & "' where identifier='" & GUI.displayid.Text & "'"
                                DA = New SqlDataAdapter(Query, conn)
                                DA.Fill(DS, "loaddown")

                                DS = New DataSet
                                Query = "Update A_RegisteredClientAccounts Set Points='" & newpoints & "' where identifier='" & GUI.displayid.Text & "'"
                                DA = New SqlDataAdapter(Query, conn)
                                DA.Fill(DS, "loaddown")
                                GUI.displayload.Text = newload
                                GUI.displaypoints.Text = newpoints

                                'mag add ng entry sa inbox 
                                DataDescription = GUI.promoselector.Text & "  x " & GUI.loadquantity.Text & " = ET : " & num2 & ", EP : " & num4
                                TransactionType = "Load down"
                                clientload = "New Load : " & newload & ", New Point(s) : " & newpoints
                                table_name = "Client_Account_" & GUI.displayid.Text
                                openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "add_data_inbox")


                                ' add ng entry sa transaction
                                transactionSystem = "Deduct"
                                transactionClientusername = GUI.displayusername.Text
                                transactionPromo = GUI.promoselector.Text
                                transactionPrice = GUI.totalprice.Text
                                transactionEquivTime = GUI.equivalenttime.Text
                                transactionEquivPoints = GUI.equivpoints.Text


                                openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "addnewtransaction")
                                MsgBox(GUI.promoselector.Text & " x " & GUI.loadquantity.Text & " has been successfully deducted to " & GUI.displayusername.Text & vbNewLine & "New load is " & newload & vbNewLine & "New point(s) is " & newpoints, vbInformation, "Load down success")
                                Load_finalizer.Close()
                            End If

                        End If
                        'refreshinbox
                        openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "viewinbox")
'COMPUTER REGISTRATION=======================================================================
                    Case "ComputerRegistration"
                        Try
                            DS = New DataSet
                            Query = "Select * from A_Client_Registry where Client_PC_Number = '" & registeredinpanel & "'"
                            DA = New SqlDataAdapter(Query, conn)
                            DA.Fill(DS, "regpc")
                            'kukunin ang port number sa database
                            Dim pcport As Integer
                            pcport = DS.Tables("regpc").Rows(0).Item("Client_Port")
                            'ireregister na ang winsock ng pc - ibabato kay socket handler module 
                            socket_register_port(registeredinpanel, pcport)
                            Dim num1 As Integer = GUI.registeredpc.Text
                            num1 = num1 + 1
                            GUI.registeredpc.Text = num1

                        Catch ex As Exception
                            'pag di nasearch sa database ung number nia ibig sabihin nalktawan ung computer na un. hindi sya naregister sa server
                            'nung nagiinstall palang ng client 
                            'wala syang port kaya unregistered 
                            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & registeredinpanel).Controls("Remarks" & registeredinpanel).Text = "Unregistered"
                            'magadd ng 1 para malaktawan ang mga unregistered na pc 
                            totalcomputerregistered = totalcomputerregistered + 1
                            Dim num1 As Integer = GUI.unregisteredpc.Text
                            num1 = GUI.unregisteredpc.Text + 1
                            GUI.unregisteredpc.Text = num1
                        End Try


                    Case "RegisterMode-MUA-Main"

                        DS = New DataSet
                        Query = "Insert into " & "A_Client_Registry" & " values ('" & controller.regmac.Text & "','" & 0 & "','" & "MUA - Main Client" & "','" & toregoff & "','" & controller.regautoofftime.Text & "','" & controller.regportnumber.Text & "')"
                        DA = New SqlDataAdapter(Query, conn)
                        DA.Fill(DS, "RegisterMode")


                        MsgBox("Successfully registered as Main Client.", vbInformation, "Registered")


                    Case "RegisterMode-MUA-Sub"

                        DS = New DataSet
                        Query = "Insert into " & "A_Client_Registry" & " values ('" & controller.regmac.Text & "','" & controller.regnumber.Text & "','" & "MUA - Sub Client" & "','" & toregoff & "','" & controller.regautoofftime.Text & "','" & controller.regportnumber.Text & "')"
                        DA = New SqlDataAdapter(Query, conn)
                        DA.Fill(DS, "RegisterMode")

                        MsgBox("Successfully registered as Sub Client - PC " & pcnumbertoreg, vbInformation, "Registered")

                    Case "SA"
                        MsgBox("hi")
                        DS = New DataSet
                        Query = "Insert into " & "A_Client_Registry" & " values ('" & controller.regmac.Text & "','" & controller.regnumber.Text & "','" & "Stand Alone Client" & "','" & toregoff & "','" & controller.regautoofftime.Text & "','" & controller.regportnumber.Text & "')"
                        DA = New SqlDataAdapter(Query, conn)
                        DA.Fill(DS, "RegisterMode")


                        MsgBox("Successfully registered as Stand alone client - PC " & controller.regnumber.Text, vbInformation, "Registered")

                    Case "deletecomputer"
                        Try
                            Dim res1 As Integer
                            res1 = MsgBox("Deleting this registered computer will also delete it's transaction history and system account" & vbNewLine & "Do you want to continue?" & vbNewLine & "MAC address : " & mactodelete, vbYesNo + vbQuestion, "Delete account")
                            If res1 = vbYes Then
                                DS = New DataSet
                                Query = "DELETE FROM A_Client_Registry WHERE Client_MAC_Address = '" & mactodelete & "'"
                                DA = New SqlDataAdapter(Query, conn)
                                DA.Fill(DS, "deletecomputer")

                                DS = New DataSet
                                Query = "DELETE FROM A_RegisteredClientAccounts WHERE identifier = '" & mactodelete & "'"
                                DA = New SqlDataAdapter(Query, conn)
                                DA.Fill(DS, "deletecomputer")

                                DS = New DataSet
                                Query = "Drop table Client_Account_" & mactodelete
                                DA = New SqlDataAdapter(Query, conn)
                                DA.Fill(DS, "deletecomputer")

                                DS = New DataSet
                                Query = "Select * from A_Client_Registry"
                                DA = New SqlDataAdapter(Query, conn)
                                DA.Fill(DS, "allcomputer")
                                GUI.dvnetworks.DataSource = DS.Tables("allcomputer")

                                MsgBox("Computer Network registry, System account and Inbox has been deleted successfully.", vbInformation, "Delete success")

                            End If
                        Catch ex1 As Exception
                            MsgBox(ex1.Message)
                        End Try


                End Select
            End If


        Catch ex As Exception



            Select Case Reason
                Case "TestConnect"

                    InitialSettings.msg.Text = "Can't connect to server. Make sure that the server is online or you have entered the correct credentials."
                    InitialSettings.consuccess1.Text = ""
                    Exit Function
                Case "TestDatabase"

                    InitialSettings.dbmsg.Text = "Creating your database"
                Case "Testconnectionstartup"

                    GUI.dbconnectionstat.BackColor = Color.Red
                    GUI.dbconnectionstat.Text = "Disconnected"
                    With GUI
                        .grouploadadd.Enabled = False
                        .grouploadlist.Enabled = False
                        .groupcreateaccount.Enabled = False
                        .groupaccountlist.Enabled = False
                        .groupgeneralsettings.Enabled = False
                    End With

                    '=====pag maglologin palang ang server lalabas itong error para sabihin na superaccount lang ang pwedeng ilogin
                    'pero kung nakalogin na ang account na galing sa database tapos biglang binago ang credentials at sinave sa registry
                    'hindi na lalabas ang error message na to :)
                    If Login.Visible = True Then
                        Login.connectiontester.Enabled = False
                        Login.msg.Text = "Database is offline. Please login only using the super user account."
                        Login.reconnectlink.Visible = True
                        Login.loginbtn.Enabled = True
                        Addlogs("Connection to database at startup failed with error - " & ex.Message)
                        MsgBox("Database server is offline. Please make sure that this computer is connected to a network, you may continue logging in but using the Super user account only.", vbCritical, "System Server database offline")
                        MsgBox(ex.Message)
                    Else

                    End If


                Case "Loginaccount"
                    'erro pag nagtry mag login kahit na offline ang server 
                    Login.connectiontester.Enabled = False
                    Login.msg.Text = "Database is offline. Please login only using the super user account."
                    Login.reconnectlink.Visible = True
                    Login.loginbtn.Enabled = True
                    MsgBox("Database server is offline. Please make sure that this computer is connected to a network, you may continue logging in but using the Super user account only.", vbCritical, "System Server database offline")














                Case Else
                    MsgBox(Reason)
                    MsgBox(ex.Message & " dito") ' ibang error 


            End Select


        End Try
    End Function
End Module
