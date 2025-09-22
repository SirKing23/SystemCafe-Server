Module Module_Special_Actions
    Public Function numbersonly(ByVal e As KeyPressEventArgs)

        Select Case e.KeyChar
            Case "0", "1", "2", "3", "4", "5", "6", "7", "8", "9", vbBack
                e.Handled = False

            Case Else
                e.Handled = True
        End Select


    End Function

    Public Function avoidspecialcharacter(ByVal e As KeyPressEventArgs)
        Select Case e.KeyChar
            Case "*", "'", ",", "=", "(", ")", "-", "/", "\"

                e.Handled = True

            Case Else
                e.Handled = False
        End Select
    End Function

    Public Function checknulltextbox(ByVal textboxme As TextBox)
        If textboxme.Text = "" Then
            valueofblank = valueofblank + 1
            textboxme.BackColor = Color.Pink
        Else
            textboxme.BackColor = Color.White

        End If
    End Function
    Public Function checknullcombo(ByVal comboboxme As ComboBox)
        If comboboxme.Text = "" Then
            valueofblank = valueofblank + 1
            comboboxme.BackColor = Color.Pink
        Else
            comboboxme.BackColor = Color.White

        End If
    End Function


    Public unique_identifier_value As String
    Public Function Create_unique_identifier()

        Dim fi As String  ' first part = main command
        Dim se As String '  second part
        Dim th As String     ' third part

        Dim Spl() As String = Split(TimeOfDay, ":")
        fi = Spl(0)
        se = Spl(1)
        th = Spl(2)
        Dim numb As String
        Dim txtme As String
        Dim spl1() As String = Split(th, " ")

        numb = spl1(0)
        txtme = spl1(1)

        If txtme = "AM" Then
            txtme = 1
        Else
            txtme = 0
        End If

        Dim fi1 As String  ' first part = main command
        Dim se1 As String '  second part
        Dim th1 As String     ' third part

        Dim Spl2() As String = Split(Today, "/")
        fi1 = Spl2(0)
        se1 = Spl2(1)
        th1 = Spl2(2)




        unique_identifier_value = se1 & fi1 & th1 & fi & se & numb & txtme
    End Function
    Public Function terminateprocess(ByVal processname As String)
        Try
            For Each prog As Process In Process.GetProcesses
                If prog.ProcessName = processname Then
                    prog.Kill()
                End If
            Next
        Catch ex As Exception

        End Try

    End Function
    Public Function textonly()
        Dim e As KeyPressEventArgs
        If Char.IsLetter(e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If
    End Function
    Public Function notyping(ByVal e As KeyPressEventArgs)

        e.Handled = True

    End Function

    Public Function restrictspecialcharater(ByVal e As KeyPressEventArgs)
        Select Case e.KeyChar
            Case "*", "=", "(", ")", "-", "/", "\", ",", ";", ":", "'"
                e.Handled = True

            Case Else
                e.Handled = False
        End Select
    End Function
    Public Function Addlogs(ByVal message As String)
        '   If GUI.mainlogs.Text = "" Then
        '   'ibig sabihin wala pang laman ung logs para di sya mag laktaw ng space sa taas 
        '   GUI.mainlogs.Text = message
        '   Else
        '   GUI.mainlogs.Text = GUI.mainlogs.Text & vbNewLine & message
        '
        '        End If

    End Function
End Module
