Module Module_TimerPanel
    Public newpanel As Panel
    Public newgroupbox As Label
    Public newlabel As TextBox
    Public previous_selected As String

    Public Function createpanel()
        newpanel = New Panel                        '===========
        newpanel.Location = New Point(0, 0)  '(52, 105)       '============
        newpanel.Width = 1023          '=============
        newpanel.Height = 690 '700                  '==============      creating new panel
        newpanel.BorderStyle = BorderStyle.None '=============
        newpanel.BackColor = GUI.BackColor 'Color.White   '===========
        newpanel.AutoScroll = True                  '=========
        newpanel.SendToBack()
        newpanel.Name = "buttonpanel"

        GUI.timerpanel.Controls.Add(newpanel)
    End Function
    Public Function create_client_computer(ByVal formname As Form, ByVal number_of_pc As Integer)



        newgroupbox = New Label
        newgroupbox.Location = New Point(2, (6 * number_of_pc) * 5) ' distance in left ,spacing, distance in top,
        newgroupbox.Width = 1000
        newgroupbox.Height = 30
        newgroupbox.Name = "group" & number_of_pc
        newgroupbox.SendToBack()
        newgroupbox.BackColor = Color.LightBlue
        newgroupbox.BorderStyle = BorderStyle.FixedSingle
        newpanel.Controls.Add(newgroupbox)



        Dim numberoflabel As Integer
        numberoflabel = 6

        For i As Integer = 0 To numberoflabel
            newlabel = New TextBox
            newlabel.Size = New Drawing.Size(150, 30) ' width,height
            newlabel.AutoSize = False
            newlabel.TextAlign = HorizontalAlignment.Center
            newlabel.BorderStyle = BorderStyle.None
            newlabel.Cursor = Cursors.Hand
            newlabel.Font = New Drawing.Font("Arial", 15, FontStyle.Regular)
            newlabel.Location = New Point(0 + (i * 140), 0) ' distance in left ,spacing, distance in top,
            newlabel.TabIndex = number_of_pc
            newlabel.ForeColor = Color.Black
            newlabel.Text = "-"
            newlabel.ReadOnly = True
            newlabel.BackColor = Color.LightBlue
            Select Case i

                Case 0
                    newlabel.Name = "PCnumber" & number_of_pc '== pcname
                    newlabel.Text = "PC" & number_of_pc

                    newlabel.TextAlign = HorizontalAlignment.Center

                Case 1
                    newlabel.Name = "status" & number_of_pc '== status
                    newlabel.Text = "Offline"
                    newlabel.ForeColor = Color.Red

                Case 2
                    newlabel.Name = "Time in" & number_of_pc '== time in

                Case 3
                    newlabel.Name = "Used time" & number_of_pc ' used time

                Case 4
                    newlabel.Name = "Remaining Load" & number_of_pc ' remaining time

                Case 5
                    newlabel.Name = "Account name" & number_of_pc

                Case 6
                    newlabel.Name = "Remarks" & number_of_pc
                    ' si socket_register_port ang magpapalit nito para gawing connecting.. 
                    newlabel.Text = "-"

            End Select
            AddHandler newlabel.MouseHover, AddressOf label_backcolor_hoverin
            AddHandler newlabel.MouseLeave, AddressOf label_backcolor_hoverout
            AddHandler newlabel.Click, AddressOf monitoring_single_click
            AddHandler newlabel.DoubleClick, AddressOf monitoring_double_click
            'nilipat na to sa keylog sa GUI timer
            '    AddHandler newlabel.KeyDown, AddressOf monitoring_key_press

            If number_of_pc = 0 Then
                newlabel.BackColor = Color.LightBlue
                Select Case i

                    Case 0
                        newlabel.Name = "PCnumber" & number_of_pc '== pcname
                        newlabel.Text = "PC no."

                    Case 1
                        newlabel.Name = "status" & number_of_pc '== status
                        newlabel.Text = "Status"
                        newlabel.ForeColor = Color.Black

                    Case 2
                        newlabel.Name = "time in" & number_of_pc '== time in
                        newlabel.Text = "Time In"
                    Case 3
                        newlabel.Name = "used time" & number_of_pc ' used time
                        newlabel.Text = "Used Time"
                    Case 4
                        newlabel.Name = "remaining load" & number_of_pc ' remaining time
                        newlabel.Text = "Remaining load"

                    Case 5
                        newlabel.Name = "Account name" & number_of_pc
                        newlabel.Text = "Account name"
                    Case 6
                        newlabel.Name = "remarks" & number_of_pc
                        newlabel.Text = "Remarks"
                End Select
            Else

            End If
            newgroupbox.Controls.Add(newlabel)


        Next

        ''para to sa pag count ng registered computer na nakadisplay sa GUI .. sa may baba
        Dim num1 As Integer
        num1 = GUI.computernumber.Text
        num1 = num1 + 1
        GUI.computernumber.Text = num1
        num1 = 0

        num1 = GUI.offlinepc.Text
        num1 = num1 + 1
        GUI.offlinepc.Text = num1
        num1 = Nothing




        If GUI.keylog.Enabled = False Then
            GUI.keylog.Enabled = True
        Else

        End If

        '  socket_register_port(number)

        'for button enablity
        '  systempanelproperty()


    End Function
    Public Sub newbutton_click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim buttonclick As Button = CType(sender, Button)
        'MsgBox(buttonclick.Text)
        '   generalcommand(buttonclick)
    End Sub
    Public Sub button_backcolor_hoverin(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim buttoncolor As Button = CType(sender, Button)
        buttoncolor.BackColor = Color.Lavender
    End Sub
    Public Sub button_backcolor_hoverout(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim buttoncolor As Button = CType(sender, Button)
        buttoncolor.BackColor = Color.GreenYellow
    End Sub
    Public Sub label_backcolor_hoverin(ByVal sender As System.Object, ByVal e As System.EventArgs)
        ' Dim labelcolor As TextBox = CType(sender, TextBox)
        '   labelcolor.BackColor = Color.Chartreuse


    End Sub
    Public Sub label_backcolor_hoverout(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '   Dim labelcolor As TextBox = CType(sender, TextBox)
        ' labelcolor.BackColor = Color.LightBlue
    End Sub
    Public Sub monitoring_single_click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        previous_selected = GUI.selectedpc.Text

        Dim clicklabel As TextBox = CType(sender, TextBox)
        GUI.selectedpc.Text = clicklabel.TabIndex

        CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).BackColor = Color.LightBlue
        CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("pcnumber" & previous_selected).BackColor = Color.LightBlue
        CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("Status" & previous_selected).BackColor = Color.LightBlue
        CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("Time in" & previous_selected).BackColor = Color.LightBlue
        CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("used time" & previous_selected).BackColor = Color.LightBlue
        CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("Remaining load" & previous_selected).BackColor = Color.LightBlue
        CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("Account name" & previous_selected).BackColor = Color.LightBlue
        CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("Remarks" & previous_selected).BackColor = Color.LightBlue


        CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).BackColor = Color.Red
        CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("pcnumber" & GUI.selectedpc.Text).BackColor = Color.White
        CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("status" & GUI.selectedpc.Text).BackColor = Color.White
        CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("Time in" & GUI.selectedpc.Text).BackColor = Color.White
        CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("used time" & GUI.selectedpc.Text).BackColor = Color.White
        CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("Remaining load" & GUI.selectedpc.Text).BackColor = Color.White
        CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("Account name" & GUI.selectedpc.Text).BackColor = Color.White
        CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("Remarks" & GUI.selectedpc.Text).BackColor = Color.White

        If GUI.keylog.Enabled = False Then
            GUI.keylog.Enabled = True
        Else
        End If
        'button availability
        ' systempanelproperty()
        ' If UI.autorefresher.Enabled = True Then
        ' Else
        ' UI.autorefresher.Enabled = True
        ' End If

    End Sub
    Public Sub monitoring_double_click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Select Case CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("Remarks" & GUI.selectedpc.Text).Text
            Case "Unregistered"

                MsgBox("No registration found. This PC has no record in the client computer database, it is either deleted or the computer number was skipped during PC registration.", vbInformation, "Unregistered PC")
                Exit Sub
        End Select



        controller.selectedpcnumber.Text = GUI.selectedpc.Text
        Retrieveby = "controller"
        openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "loadpromoname")
        controller.ShowDialog()



    End Sub
    Dim meme As String
    Public Sub monitoring_key_press(ByVal sender As System.Object, ByVal e As System.EventArgs)
        previous_selected = GUI.selectedpc.Text

        If (GetAsyncKeyState(13)) Then
            If controller.Visible = True Then

            Else

                controller.selectedpcnumber.Text = GUI.selectedpc.Text
                Retrieveby = "controller"
                openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "loadpromoname")
                controller.ShowDialog()
            End If


        End If


        'Delete key sa keyboard
        If (GetAsyncKeyState(46)) Then

            If CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("Remarks" & GUI.selectedpc.Text).Text = "Standby" Then
                Dim res As Integer
                res = MsgBox("You are about to SHUTDOWN client PC" & GUI.selectedpc.Text & " ?. Do you want to continue?", vbYesNo, "Terminate system application")
                If res = vbYes Then
                    sendcommand("shutdown", GUI.selectedpc.Text)
                End If
            End If


        End If


        'Arrow key up
        If (GetAsyncKeyState(38)) Then

            Dim num1 As Integer = GUI.selectedpc.Text
            num1 = num1 - 1
            'naka if dito kasi pag 0 na ung selected pc nag eerrror
            If num1 = 0 Then
                Exit Sub
            End If

            GUI.selectedpc.Text = num1
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).BackColor = Color.LightBlue
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("pcnumber" & previous_selected).BackColor = Color.LightBlue
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("Status" & previous_selected).BackColor = Color.LightBlue
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("Time in" & previous_selected).BackColor = Color.LightBlue
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("used time" & previous_selected).BackColor = Color.LightBlue
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("Remaining load" & previous_selected).BackColor = Color.LightBlue
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("Account name" & previous_selected).BackColor = Color.LightBlue
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("Remarks" & previous_selected).BackColor = Color.LightBlue

            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("pcnumber" & GUI.selectedpc.Text).Select()
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).BackColor = Color.Red
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("pcnumber" & GUI.selectedpc.Text).BackColor = Color.White
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("status" & GUI.selectedpc.Text).BackColor = Color.White
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("Time in" & GUI.selectedpc.Text).BackColor = Color.White
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("used time" & GUI.selectedpc.Text).BackColor = Color.White
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("Remaining load" & GUI.selectedpc.Text).BackColor = Color.White
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("Account name" & GUI.selectedpc.Text).BackColor = Color.White
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("Remarks" & GUI.selectedpc.Text).BackColor = Color.White
        End If

        'arrow key down
        If (GetAsyncKeyState(40)) Then

            Dim num1 As Integer = GUI.selectedpc.Text
            num1 = num1 + 1
            'naka if dito kasi pag sobra na sa nakaregister na number nag eerrror
            If num1 > GUI.computernumber.Text Then
                Exit Sub
            End If

            GUI.selectedpc.Text = num1
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).BackColor = Color.LightBlue
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("pcnumber" & previous_selected).BackColor = Color.LightBlue
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("Status" & previous_selected).BackColor = Color.LightBlue
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("Time in" & previous_selected).BackColor = Color.LightBlue
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("used time" & previous_selected).BackColor = Color.LightBlue
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("Remaining load" & previous_selected).BackColor = Color.LightBlue
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("Account name" & previous_selected).BackColor = Color.LightBlue
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & previous_selected).Controls("Remarks" & previous_selected).BackColor = Color.LightBlue

            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("pcnumber" & GUI.selectedpc.Text).Select()
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).BackColor = Color.Red
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("pcnumber" & GUI.selectedpc.Text).BackColor = Color.White
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("status" & GUI.selectedpc.Text).BackColor = Color.White
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("Time in" & GUI.selectedpc.Text).BackColor = Color.White
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("used time" & GUI.selectedpc.Text).BackColor = Color.White
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("Remaining load" & GUI.selectedpc.Text).BackColor = Color.White
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("Account name" & GUI.selectedpc.Text).BackColor = Color.White
            CType(GUI.timerpanel.Controls("buttonpanel"), Panel).Controls("group" & GUI.selectedpc.Text).Controls("Remarks" & GUI.selectedpc.Text).BackColor = Color.White

        End If

        ' source
        '    If (GetAsyncKeyState(65)) Then
        'ressme = pressme + "A"
        '  ElseIf (GetAsyncKeyState(66)) Then
        '      pressme = pressme + "B"
        '  ElseIf (GetAsyncKeyState(67)) Then
        '      pressme = pressme + "C"
        '  ElseIf (GetAsyncKeyState(68)) Then
        '      pressme = pressme + "D"
        '  ElseIf (GetAsyncKeyState(69)) Then
        '      pressme = pressme + "E"
        '  ElseIf (GetAsyncKeyState(70)) Then
        '      pressme = pressme + "F"
        '  ElseIf (GetAsyncKeyState(71)) Then
        '      pressme = pressme + "G"
        '  ElseIf (GetAsyncKeyState(72)) Then
        '      pressme = pressme + "H"
        '  ElseIf (GetAsyncKeyState(73)) Then
        '      pressme = pressme + "I"
        ' ElseIf (GetAsyncKeyState(74)) Then
        '     pressme = pressme + "J"
        ' ElseIf (GetAsyncKeyState(75)) Then
        '     pressme = pressme + "K"
        ' ElseIf (GetAsyncKeyState(76)) Then
        '     pressme = pressme + "L"
        ' ElseIf (GetAsyncKeyState(77)) Then
        '     pressme = pressme + "M"
        ' ElseIf (GetAsyncKeyState(78)) Then
        '     pressme = pressme + "N"
        ' ElseIf (GetAsyncKeyState(79)) Then
        '     pressme = pressme + "O"
        ' ElseIf (GetAsyncKeyState(80)) Then
        '     pressme = pressme + "P"
        ' ElseIf (GetAsyncKeyState(81)) Then
        ''    pressme = pressme + "Q"
        'ElseIf (GetAsyncKeyState(82)) Then
        '    pressme = pressme + "R"
        ' ElseIf (GetAsyncKeyState(83)) Then
        '     pressme = pressme + "S"
        ' ElseIf (GetAsyncKeyState(84)) Then
        '     pressme = pressme + "T"
        ' ElseIf (GetAsyncKeyState(85)) Then
        '     pressme = pressme + "U"
        ' ElseIf (GetAsyncKeyState(86)) Then
        '     pressme = pressme + "V"
        ' ElseIf (GetAsyncKeyState(87)) Then
        '     pressme = pressme + "W"
        ' ElseIf (GetAsyncKeyState(88)) Then
        '    pressme = pressme + "X"
        '  ElseIf (GetAsyncKeyState(89)) Then
        '      pressme = pressme + "Y"
        '  ElseIf (GetAsyncKeyState(90)) Then
        '      pressme = pressme + "Z"
        '  ElseIf (GetAsyncKeyState(48)) Then
        '      pressme = pressme + "0"
        '  ElseIf (GetAsyncKeyState(49)) Then
        '      pressme = pressme + "1"
        '  ElseIf (GetAsyncKeyState(50)) Then
        '      pressme = pressme + "2"
        '  ElseIf (GetAsyncKeyState(51)) Then
        '      pressme = pressme + "3"
        '  ElseIf (GetAsyncKeyState(52)) Then
        '      pressme = pressme + "4"
        '  ElseIf (GetAsyncKeyState(53)) Then
        '      pressme = pressme + "5"
        '  ElseIf (GetAsyncKeyState(54)) Then
        '      pressme = pressme + "6"
        '  ElseIf (GetAsyncKeyState(55)) Then
        '      pressme = pressme + "7"
        '  ElseIf (GetAsyncKeyState(56)) Then
        '      pressme = pressme + "8"
        '  ElseIf (GetAsyncKeyState(57)) Then
        '      pressme = pressme + "9"
        '  ElseIf (GetAsyncKeyState(96)) Then
        '      pressme = pressme + "{Num0}"
        '  ElseIf (GetAsyncKeyState(97)) Then
        '      pressme = pressme + "{Num1}"
        '  ElseIf (GetAsyncKeyState(98)) Then
        '      pressme = pressme + "{Num2}"
        '  ElseIf (GetAsyncKeyState(99)) Then
        '      pressme = pressme + "{Num3}"
        '  ElseIf (GetAsyncKeyState(100)) Then
        '      pressme = pressme + "{Num4}"
        '  ElseIf (GetAsyncKeyState(101)) Then
        '      pressme = pressme + "{Num5}"
        '  ElseIf (GetAsyncKeyState(102)) Then
        '      pressme = pressme + "{Num6}"
        '  ElseIf (GetAsyncKeyState(103)) Then
        ''      pressme = pressme + "{Num7}"
        'ElseIf (GetAsyncKeyState(104)) Then
        '     pressme = pressme + "{Num8}"
        'ElseIf (GetAsyncKeyState(105)) Then
        '    pressme = pressme + "{Num9}"
        'ElseIf (GetAsyncKeyState(106)) Then
        '    pressme = pressme + "{Num*}"
        'ElseIf (GetAsyncKeyState(107)) Then
        '    pressme = pressme + "{Num+}"
        '  ElseIf (GetAsyncKeyState(13)) Then
        '  pressme = "Enter"
        ' ElseIf (GetAsyncKeyState(109)) Then
        '     pressme = pressme + "{Num-}"
        ' ElseIf (GetAsyncKeyState(110)) Then
        '     pressme = pressme + "{Num.}"
        ' ElseIf (GetAsyncKeyState(111)) Then
        '     pressme = pressme + "{Num/}"
        ' ElseIf (GetAsyncKeyState(32)) Then
        '     pressme = pressme + " "
        ' ElseIf (GetAsyncKeyState(8)) Then
        '     pressme = pressme + "{Backspace}"
        'ElseIf (GetAsyncKeyState(9)) Then
        '    pressme = pressme + "{Tab}"
        'ElseIf (GetAsyncKeyState(16)) Then
        '    pressme = pressme + "{Shift}"
        'ElseIf (GetAsyncKeyState(17)) Then
        '    pressme = pressme + "{Control}"
        'ElseIf (GetAsyncKeyState(20)) Then
        '    pressme = pressme + "{Caps}"
        'ElseIf (GetAsyncKeyState(27)) Then
        '    pressme = pressme + "{Esc}"
        '  ElseIf (GetAsyncKeyState(33)) Then
        '  pressme = "PGup"
        '  ElseIf (GetAsyncKeyState(34)) Then
        '  pressme = "PGdown"
        '  ElseIf (GetAsyncKeyState(35)) Then
        '  pressme = "End"
        '  ElseIf (GetAsyncKeyState(36)) Then
        '  pressme = "Home"
        '  ElseIf (GetAsyncKeyState(37)) Then
        '  pressme = pressme + "{LArrow}"
        ' ElseIf (GetAsyncKeyState(38)) Then
        '    pressme = pressme + "{UArrow}"
        '  ElseIf (GetAsyncKeyState(39)) Then
        '  pressme = pressme + "{RArrow}"
        '  ElseIf (GetAsyncKeyState(40)) Then
        '  pressme = pressme + "{DArrow}"
        '  ElseIf (GetAsyncKeyState(45)) Then
        '  pressme = pressme + "{Insert}"
        '  ElseIf (GetAsyncKeyState(46)) Then
        '  pressme = pressme + "{Del}"
        '  '   ElseIf (GetAsyncKeyState(144)) Then
        '  '       pressme = pressme + "{NumLock}"
        '  '  ElseIf (GetAsyncKeyState(188)) Then
        '      pressme = pressme + "{,}"
        ' End If





    End Sub
    Private Declare Function GetAsyncKeyState Lib "user32" (ByVal vKey As Integer) As Short

End Module
