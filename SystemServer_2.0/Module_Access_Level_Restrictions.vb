Module Module_Access_Level_Restrictions
    Public Function User_restriction(ByVal access_level As String)
        With GUI


            Select Case access_level


                Case "Administrator"
                    .groupincomeselector.Visible = True
                    .groupsuperuser.Visible = False
                Case "Server"
                    .groupincomeselector.Visible = False
                    .loadtab.Enabled = False
                    .accountsettab.Enabled = False
                    .dvload.DataSource = DS.Tables("none")
                    .dvsystemaccounts.DataSource = DS.Tables("none")
                    .deleteaccountbtn.Visible = False
                    .groupsuperuser.Visible = False
                Case "Super"
                    .groupincomeselector.Visible = False
                    .loadupbtn.Enabled = False
                    .loadupbtn.Enabled = False
            End Select

        End With
    End Function
End Module
