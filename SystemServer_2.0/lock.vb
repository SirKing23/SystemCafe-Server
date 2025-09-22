Public Class lock
    Private Sub Loginbtn_Click(sender As Object, e As EventArgs) Handles loginbtn.Click

        valueofblank = 0
        checknulltextbox(usernametxt)
        checknulltextbox(passwordtxt)
        If valueofblank = 0 Then
            If usernametxt.Text & passwordtxt.Text = Defaultusername & defaultpassword Then
                usernametxt.Text = ""
                passwordtxt.Text = ""
                Me.Close()
            Else
                If usernametxt.Text & passwordtxt.Text = myusername & mypassword Then
                    usernametxt.Text = ""
                    passwordtxt.Text = ""
                    Me.Close()
                Else
                    MsgBox("Access Denied", vbExclamation, "Invalid Credentials")
                End If
            End If
        Else
            MsgBox("Access Denied. Please fill up all neccessary information.", vbExclamation, "Invalid Credentials")
        End If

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
End Class