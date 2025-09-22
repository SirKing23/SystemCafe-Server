Module Module_Socket_handler
    Public Function socket_register_port(ByVal pcnumber As String, ByVal port_number As String)
        With GUI

            Select Case pcnumber

                Case 1
                    .AxWinsock1.LocalPort = port_number
                    .AxWinsock1.Listen()

                Case 2
                    .AxWinsock2.LocalPort = port_number
                    .AxWinsock2.Listen()

                Case 3
                    .AxWinsock3.LocalPort = port_number
                    .AxWinsock3.Listen()

                Case 4
                    .AxWinsock4.LocalPort = port_number
                    .AxWinsock4.Listen()
                Case 5
                    .AxWinsock5.LocalPort = port_number
                    .AxWinsock5.Listen()
                Case 6
                    .AxWinsock6.LocalPort = port_number
                    .AxWinsock6.Listen()
                Case 7
                    .AxWinsock7.LocalPort = port_number
                    .AxWinsock7.Listen()
                Case 8
                    .AxWinsock8.LocalPort = port_number
                    .AxWinsock8.Listen()
                Case 9
                    .AxWinsock9.LocalPort = port_number
                    .AxWinsock9.Listen()
                Case 10
                    .AxWinsock10.LocalPort = port_number
                    .AxWinsock10.Listen()
                Case 11
                    .AxWinsock11.LocalPort = port_number
                    .AxWinsock11.Listen()
                Case 12
                    .AxWinsock12.LocalPort = port_number
                    .AxWinsock12.Listen()
                Case 13
                    .AxWinsock13.LocalPort = port_number
                    .AxWinsock13.Listen()
                Case 14
                    .AxWinsock14.LocalPort = port_number
                    .AxWinsock14.Listen()
                Case 15
                    .AxWinsock15.LocalPort = port_number
                    .AxWinsock15.Listen()
                Case 16
                    .AxWinsock16.LocalPort = port_number
                    .AxWinsock16.Listen()
                Case 17
                    .AxWinsock17.LocalPort = port_number
                    .AxWinsock17.Listen()
                Case 18
                    .AxWinsock18.LocalPort = port_number
                    .AxWinsock18.Listen()
                Case 19
                    .AxWinsock19.LocalPort = port_number
                    .AxWinsock19.Listen()
                Case 20
                    .AxWinsock20.LocalPort = port_number
                    .AxWinsock20.Listen()
                Case 21
                    .AxWinsock21.LocalPort = port_number
                    .AxWinsock21.Listen()
                Case 22
                    .AxWinsock22.LocalPort = port_number
                    .AxWinsock22.Listen()
                Case 23
                    .AxWinsock23.LocalPort = port_number
                    .AxWinsock23.Listen()
                Case 24
                    .AxWinsock24.LocalPort = port_number
                    .AxWinsock24.Listen()
                Case 25
                    .AxWinsock25.LocalPort = port_number
                    .AxWinsock25.Listen()
                Case 26
                    .AxWinsock26.LocalPort = port_number
                    .AxWinsock26.Listen()
                Case 27
                    .AxWinsock27.LocalPort = port_number
                    .AxWinsock27.Listen()
                Case 28
                    .AxWinsock28.LocalPort = port_number
                    .AxWinsock28.Listen()
                Case 29
                    .AxWinsock29.LocalPort = port_number
                    .AxWinsock29.Listen()
                Case 30
                    .AxWinsock30.LocalPort = port_number
                    .AxWinsock30.Listen()
                Case 31
                    .AxWinsock31.LocalPort = port_number
                    .AxWinsock31.Listen()
                Case 32
                    .AxWinsock32.LocalPort = port_number
                    .AxWinsock32.Listen()
                Case 33
                    .AxWinsock33.LocalPort = port_number
                    .AxWinsock33.Listen()
                Case 34
                    .AxWinsock34.LocalPort = port_number
                    .AxWinsock34.Listen()
                Case 35
                    .AxWinsock35.LocalPort = port_number
                    .AxWinsock35.Listen()
                Case 36
                    .AxWinsock36.LocalPort = port_number
                    .AxWinsock36.Listen()
                Case 37
                    .AxWinsock37.LocalPort = port_number
                    .AxWinsock37.Listen()
                Case 38
                    .AxWinsock38.LocalPort = port_number
                    .AxWinsock38.Listen()
                Case 39
                    .AxWinsock39.LocalPort = port_number
                    .AxWinsock39.Listen()
                Case 40
                    .AxWinsock40.LocalPort = port_number
                    .AxWinsock40.Listen()
                Case Else

            End Select
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & pcnumber).Controls("Remarks" & pcnumber).Text = "Connecting..."
        End With


    End Function

    Public Function socket_connected(ByVal sockets As AxMSWinsockLib.AxWinsock)
        Dim pcnumber As String
        Dim container As String
        Dim spl() As String = Split(sockets.Name, "k")
        container = spl(0)
        pcnumber = spl(1)
        CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & pcnumber).Controls("Status" & pcnumber).Text = "Online"
        CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & pcnumber).Controls("Status" & pcnumber).ForeColor = Color.Blue
        CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & pcnumber).Controls("Remarks" & pcnumber).Text = "Standby"


        'para sa counter sa GUI
        Dim num1 As Integer = GUI.offlinepc.Text
        Dim num2 As Integer = GUI.onlinepc.Text

        With GUI
            num1 = num1 - 1
            .offlinepc.Text = num1

            num2 = num2 + 1
            .onlinepc.Text = num2
        End With



    End Function
    Public Function socket_connection_close(ByVal sockets As AxMSWinsockLib.AxWinsock)
        Dim pcnumber As String
        Dim container As String
        Dim spl() As String = Split(sockets.Name, "k")
        container = spl(0)
        pcnumber = spl(1)

        Select Case CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & pcnumber).Controls("Account name" & pcnumber).Text

            Case "-" ' walang account 
                CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & pcnumber).Controls("Remarks" & pcnumber).Text = "Connecting.."
                CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & pcnumber).Controls("Status" & pcnumber).Text = "Offline"
                CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & pcnumber).Controls("Status" & pcnumber).ForeColor = Color.Red

            Case "PC" & pcnumber 'systemaccount nakalogin

                CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & pcnumber).Controls("Remarks" & pcnumber).Text = "Connecting.."
                CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & pcnumber).Controls("Status" & pcnumber).Text = "Offline"
                CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & pcnumber).Controls("Status" & pcnumber).ForeColor = Color.Red
            Case Else ' client account ang nakalogin 

                CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & pcnumber).Controls("Remarks" & pcnumber).Text = "Connecting.."
                CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & pcnumber).Controls("Status" & pcnumber).Text = "Offline"
                CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & pcnumber).Controls("Status" & pcnumber).ForeColor = Color.Red
                CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & pcnumber).Controls("Time in" & pcnumber).Text = "-"
                CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & pcnumber).Controls("used time" & pcnumber).Text = "-"
                CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & pcnumber).Controls("Remaining load" & pcnumber).Text = "-"
                CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & pcnumber).Controls("Account name" & pcnumber).Text = "-"

        End Select


        'para sa counter sa GUI
        Dim num1 As Integer = GUI.offlinepc.Text
        Dim num2 As Integer = GUI.onlinepc.Text

        With GUI
            num1 = num1 + 1
            .offlinepc.Text = num1

            num2 = num2 - 1
            .onlinepc.Text = num2
        End With

        sockets.Close()
        sockets.Listen() ' pag close mag lilisten ulit para pwede ulit mag connect :) ganern!


    End Function
    Public Function socket_connection_request(ByVal sockets As AxMSWinsockLib.AxWinsock, ByVal e As AxMSWinsockLib.DMSWinsockControlEvents_ConnectionRequestEvent)

        If sockets.CtlState <> MSWinsockLib.StateConstants.sckConnected Then
            sockets.Close()

        End If
        sockets.Accept(e.requestID)
        socket_connected(sockets)
    End Function
    Public Function socket_dataarrival(ByVal sockets As AxMSWinsockLib.AxWinsock)
        Dim tstring As String
        tstring = ""
        sockets.GetData(tstring)

        decode(tstring, sockets)

    End Function
    Public Function decode(ByVal coded As String, ByVal sockets As AxMSWinsockLib.AxWinsock)
        Dim fi As String  ' first part = main command
        Dim se As String '  second part
        Dim th As String     ' third part
        Dim fo As String  ' fourt part.
        Dim fif As String
        Dim six As String
        Dim Spl() As String = Split(coded, "/")

        fi = Spl(0)
        se = Spl(1)
        th = Spl(2)
        fo = Spl(3)
        fif = Spl(4)
        six = Spl(5)

        Dim pcnumber As String
        Dim container As String
        Dim spl2() As String = Split(sockets.Name, "k")
        container = spl2(0)
        pcnumber = spl2(1)

        Select Case fi

            Case "Updatedisplay"
                'ClientAccessPoint.AxWinsock1.SendData("Updatedisplay/" & ClientAccessPoint.usedtime.Text & "/" & ClientAccessPoint.remloadtime.Text & "/-")
                CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & pcnumber).Controls("Account name" & pcnumber).Text = se
                ' naka if to kc pag unang login ng client irerecord nia ung time pero pag may laman na hindi nia na uupdate ung time
                If CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & pcnumber).Controls("Time in" & pcnumber).Text = "-" Then
                    CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & pcnumber).Controls("Time in" & pcnumber).Text = TimeOfDay
                Else

                End If

                CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & pcnumber).Controls("Used time" & pcnumber).Text = fo
                CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & pcnumber).Controls("Remaining Load" & pcnumber).Text = fif
                CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & pcnumber).Controls("Remarks" & pcnumber).Text = "Active"
            Case "ClientLogout"
                CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & pcnumber).Controls("Account name" & pcnumber).Text = "-"
                CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & pcnumber).Controls("Time in" & pcnumber).Text = "-"
                CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & pcnumber).Controls("Used time" & pcnumber).Text = "-"
                CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & pcnumber).Controls("Remaining Load" & pcnumber).Text = "-"
                CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & pcnumber).Controls("Remarks" & pcnumber).Text = "Standby"

        End Select
    End Function
    Public Function sendcommand(ByVal command As String, ByVal pcnumber As String)
        ', ByVal first As String, ByVal second As String, ByVal third As String, ByVal fourth As String, ByVal fif As String, ByVal six As String)

        Dim first As String
        Dim secondtxt As String
        Dim third As String
        Dim fourth As String
        Dim fif As String
        Dim six As String



        Select Case command
            Case "AutologinSystemAccount"

                command = "AutoLogin"
                first = "PC" & pcnumber
                secondtxt = "Iamthesystemaccount"
                fourth = "-"
                fif = "-"
                six = "-"

            Case "AutologinClientAccount"
                command = "AutoLogin"
                first = controller.accountusername.Text
                secondtxt = controller.accountpassword.Text
                third = "-"
                fourth = "-"
                fif = "-"
                six = "-"
            Case "Logoutaccount"
                first = "Logoutaccount"
                secondtxt = "-"
                third = "-"
                fourth = "-"
                fif = "-"
                six = "-"
            Case "fix"
                first = "fix"
                secondtxt = "-"
                third = "-"
                fourth = "-"
                fif = "-"
                six = "-"
            Case "logoff"
                first = "logoff"
                secondtxt = "-"
                third = "-"
                fourth = "-"
                fif = "-"
                six = "-"

            Case "restart"
                first = "restart"
                secondtxt = "-"
                third = "-"
                fourth = "-"
                fif = "-"
                six = "-"

            Case "shutdown"
                first = "shutdown"
                secondtxt = "-"
                third = "-"
                fourth = "-"
                fif = "-"
                six = "-"
            Case "RDVenable"
                first = "RDVenable"
                secondtxt = "-"
                third = "-"
                fourth = "-"
                fif = "-"
                six = "-"
            Case "RDVdisable"
                first = "RDVdisable"
                secondtxt = "-"
                third = "-"
                fourth = "-"
                fif = "-"
                six = "-"
            Case "killmenow"
                first = "killmenow"
                secondtxt = "-"
                third = "-"
                fourth = "-"
                fif = "-"
                six = "-"
            Case "killall"
                first = "killall"
                secondtxt = "-"
                third = "-"
                fourth = "-"
                fif = "-"
                six = "-"
                'para lang to sa refresh 
            Case "-"
                first = "-"
                secondtxt = "-"
                third = "-"
                fourth = "-"
                fif = "-"
                six = "-"
        End Select


        Try
            With GUI
                Select Case pcnumber
                    Case 1
                        .AxWinsock1.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 2
                        .AxWinsock2.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 3
                        .AxWinsock3.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 4
                        .AxWinsock4.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 5
                        .AxWinsock5.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 6
                        .AxWinsock6.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 7
                        .AxWinsock7.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 8
                        .AxWinsock8.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 9
                        .AxWinsock9.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 10
                        .AxWinsock10.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 11
                        .AxWinsock11.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 12
                        .AxWinsock12.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 13
                        .AxWinsock13.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 14
                        .AxWinsock14.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 15
                        .AxWinsock15.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 16
                        .AxWinsock16.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 17
                        .AxWinsock17.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 18
                        .AxWinsock18.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 19
                        .AxWinsock19.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 20
                        .AxWinsock20.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 21
                        .AxWinsock21.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 22
                        .AxWinsock22.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 23
                        .AxWinsock23.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 24
                        .AxWinsock24.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 25
                        .AxWinsock25.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 26
                        .AxWinsock26.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 27
                        .AxWinsock27.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 28
                        .AxWinsock28.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 29
                        .AxWinsock29.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 30
                        .AxWinsock30.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 31
                        .AxWinsock31.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 32
                        .AxWinsock32.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 33
                        .AxWinsock33.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 34
                        .AxWinsock34.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 35
                        .AxWinsock35.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 36
                        .AxWinsock36.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 37
                        .AxWinsock37.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 38
                        .AxWinsock38.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 39
                        .AxWinsock39.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case 40
                        .AxWinsock40.SendData(command & "/" & first & "/" & secondtxt & "/" & third & "/" & fourth & "/" & fif & "/" & six)
                    Case Else

                End Select
            End With
        Catch ex As Exception
            Select Case command
                Case "-"
                    MsgBox("Connection refreshed", vbInformation, "Connection")

                Case Else
                    MsgBox("An error occured while sending the command. Please make sure that the client computer is online. Code - " & vbNewLine & ex.Message, vbCritical, "Command error")
            End Select

        End Try



    End Function
    Public Function refreshconnection(ByVal pcnumber As String)
        Try
            With GUI
                Select Case pcnumber
                    Case 1
                        .AxWinsock1.Close()
                        .AxWinsock1.Listen()
                    Case 2
                        .AxWinsock2.Close()
                        .AxWinsock2.Listen()
                    Case 3
                        .AxWinsock3.Close()
                        .AxWinsock3.Listen()
                    Case 4
                        .AxWinsock4.Close()
                        .AxWinsock4.Listen()
                    Case 5
                        .AxWinsock5.Close()
                        .AxWinsock5.Listen()
                    Case 6
                        .AxWinsock6.Close()
                        .AxWinsock6.Listen()
                    Case 7
                        .AxWinsock7.Close()
                        .AxWinsock7.Listen()
                    Case 8
                        .AxWinsock8.Close()
                        .AxWinsock8.Listen()
                    Case 9
                        .AxWinsock9.Close()
                        .AxWinsock9.Listen()
                    Case 10
                        .AxWinsock10.Close()
                        .AxWinsock10.Listen()
                    Case 11
                        .AxWinsock11.Close()
                        .AxWinsock11.Listen()

                    Case 12
                        .AxWinsock12.Close()
                        .AxWinsock12.Listen()
                    Case 13
                        .AxWinsock13.Close()
                        .AxWinsock13.Listen()
                    Case 14
                        .AxWinsock14.Close()
                        .AxWinsock14.Listen()

                    Case 15
                        .AxWinsock15.Close()
                        .AxWinsock15.Listen()
                    Case 16
                        .AxWinsock16.Close()
                        .AxWinsock16.Listen()

                    Case 17
                        .AxWinsock17.Close()
                        .AxWinsock17.Listen()
                    Case 18
                        .AxWinsock18.Close()
                        .AxWinsock18.Listen()
                    Case 19
                        .AxWinsock19.Close()
                        .AxWinsock19.Listen()
                    Case 20
                        .AxWinsock20.Close()
                        .AxWinsock20.Listen()
                    Case 21
                        .AxWinsock21.Close()
                        .AxWinsock21.Listen()
                    Case 22
                        .AxWinsock22.Close()
                        .AxWinsock22.Listen()
                    Case 23
                        .AxWinsock23.Close()
                        .AxWinsock23.Listen()
                    Case 24
                        .AxWinsock24.Close()
                        .AxWinsock24.Listen()
                    Case 25
                        .AxWinsock25.Close()
                        .AxWinsock25.Listen()
                    Case 26
                        .AxWinsock26.Close()
                        .AxWinsock26.Listen()
                    Case 27
                        .AxWinsock27.Close()
                        .AxWinsock27.Listen()
                    Case 28
                        .AxWinsock28.Close()
                        .AxWinsock28.Listen()
                    Case 29
                        .AxWinsock29.Close()
                        .AxWinsock29.Listen()
                    Case 30
                        .AxWinsock30.Close()
                        .AxWinsock30.Listen()
                    Case 31
                        .AxWinsock31.Close()
                        .AxWinsock31.Listen()
                    Case 32
                        .AxWinsock32.Close()
                        .AxWinsock32.Listen()
                    Case 33
                        .AxWinsock33.Close()
                        .AxWinsock33.Listen()
                    Case 34
                        .AxWinsock34.Close()
                        .AxWinsock34.Listen()
                    Case 35
                        .AxWinsock35.Close()
                        .AxWinsock35.Listen()
                    Case 37
                        .AxWinsock37.Close()
                        .AxWinsock37.Listen()
                    Case 38
                        .AxWinsock38.Close()
                        .AxWinsock38.Listen()
                    Case 39
                        .AxWinsock39.Close()
                        .AxWinsock39.Listen()
                    Case 40
                        .AxWinsock40.Close()
                        .AxWinsock40.Listen()


                End Select

            End With
            sendcommand("-", pcnumber)

        Catch ex As Exception
            MsgBox("Connection refreshed", vbInformation, "Connection")
        End Try



    End Function
End Module
