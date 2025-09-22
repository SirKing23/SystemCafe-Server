Public Class Load_finalizer
    Private Sub Cancelloadbtn_Click(sender As Object, e As EventArgs) Handles cancelloadbtn.Click
        Close()
    End Sub

    Private Sub Continueloadbtn_Click(sender As Object, e As EventArgs) Handles continueloadbtn.Click
        If notifier.Text = "Load up" Then
            openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "loadup")
        Else
            openSQLserver(DBipReg, DBusernameReg, DBpasswordReg, databasename, "loaddown")
        End If

    End Sub

    Private Sub Load_finalizer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        clientusername.Text = GUI.displayusername.Text
    End Sub
End Class