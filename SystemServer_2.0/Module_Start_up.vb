Module Module_Start_up
    Public Function GetRegistry()
        'check muna kung nakaregister sa Registry ng computer para kung hindi itetreat sya as new installation
        '        kaya lalabas ang configuration

        'tatakbo sa initialsettings, CreateRegistry

        If My.Computer.Registry.GetValue("HKEY_CURRENT_USER\SystemApp", "SystemInformationServer", Nothing) Is Nothing Then

            InitialSettings.ShowDialog()


        Else
            ' ibig sabihin nakaregister sya sa registry ng computer kaya kukunin nalang nia lahat ng value
            Dim RegistryValue = My.Computer.Registry.GetValue(
                "HKEY_CURRENT_USER\SystemApp", "SystemInformationServer", Nothing)

            ' pag nabasa nia na lahat ng value mula sa registry ibabato nia to sa mga public declarations

            Dim Spl() As String = Split(RegistryValue, "/")
            DBipReg = Spl(0)
            DBusernameReg = Spl(1)
            DBpasswordReg = Spl(2)
            Defaultusername = Spl(3)
            defaultpassword = Spl(4)
            defaultbackuplocation = Spl(5)
            backuptime = Spl(6)
            autobackupswitch = Spl(7)


            '===== load ng value mula sa registry papunta sa settings ng GUI
            With GUI
                .dbiptxt.Text = DBipReg
                .dbusernametxt.Text = DBusernameReg
                .dbpasswordtxt.Text = DBpasswordReg
                .superusername.Text = Defaultusername
                .superpassword.Text = defaultpassword
                .backuptime.Text = backuptime
                .backuplocation.Text = defaultbackuplocation
                Dim timeme As Long = .backuptime.Text
                .timerofbackup.Interval = timeme * 60000

                If autobackupswitch = "True" Then
                    .autobackup.Checked = True
                    .timerofbackup.Enabled = True
                Else
                    .autobackup.Checked = False
                    .timerofbackup.Enabled = False
                End If
            End With

            ' mag start na ang system
            'lalabas muna si login. nasa timer ng login ang code para itest ang connection sa database 

            If myusername = "" Then
                'papasok dito kasi ibig sabihin wala pang nakalogin na account kaya lalabas ung login form
                Addlogs("Initiate User login")
                Login.ShowDialog()
            Else
                'dito papasok pag nag update ng credentials ang user para hindi na lalabas ang login form
            End If



        End If

    End Function
    Public Function CreateRegistry()
        My.Computer.Registry.CurrentUser.CreateSubKey("SystemApp")
        My.Computer.Registry.SetValue("HKEY_CURRENT_USER\SystemApp", "SystemInformationServer", ValueToRegistry)


        InitialSettings.msg.Text = ""
            DBipReg = InitialSettings.dbip.Text
            DBusernameReg = InitialSettings.dbusername.Text
            DBpasswordReg = InitialSettings.dbpass.Text

            InitialSettings.ch2.Visible = True
            InitialSettings.set3.BringToFront()
            InitialSettings.set3.Location = InitialSettings.set2.Location
            InitialSettings.msg.Text = ""
            InitialSettings.tablescreator.Enabled = True




        'bago babalik sa Getregistry checheck muna ang database at ung mga laman 
        '    

    End Function
End Module
