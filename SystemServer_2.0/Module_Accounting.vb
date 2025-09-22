Imports System.Globalization

Module Module_Accounting
    Public Function Accounting(ByVal numberofrecords As Long)
        Dim start As Integer = 0
        Dim recordsale As Long = numberofrecords

        Dim transactionsale As Integer
        Dim transactiontype As String

        Dim transactiontimefromUI As Long




        Dim temptotalsale As Long
        Dim temptotaldeductsale As Long

        Dim temptotalminute As Long
        Dim temptotalpoints As Long

        Dim temploaduptransaction As Long
        Dim temptotaldeducttransaction As Long

        'reset muna ang mga container para d magdoble pag refresh ng system 
        GUI.totalminute.Text = 0
        GUI.totalpoints.Text = 0

        GUI.totalsale.Text = 0
        GUI.TotalAmount.Text = 0
        GUI.deductamount.Text = 0

        GUI.loaduptransaction.Text = 0
        GUI.deducttransaction.Text = 0
        GUI.totaltransaction.Text = 0
        recordsale = recordsale - 1


        While recordsale > -1
            transactiontype = (GUI.dvsalesreport.Rows(recordsale).Cells(0).Value)
            Select Case transactiontype
                Case "Load up"
                    'kunin ang value mula sa datagridview
                    transactionsale = GUI.dvsalesreport.Rows(recordsale).Cells(6).Value
                    'ipag add ang value mula sa datagrid at nakadisplay
                    temptotalsale = temptotalsale + transactionsale



                    'sa total minute disburse to
                    transactiontimefromUI = GUI.dvsalesreport.Rows(recordsale).Cells(7).Value
                    temptotalminute = transactiontimefromUI + temptotalminute

                    'sa total points disburse to
                    transactiontimefromUI = GUI.dvsalesreport.Rows(recordsale).Cells(8).Value
                    temptotalpoints = transactiontimefromUI + temptotalpoints


                    'add ng number ng transaction
                    temploaduptransaction = temploaduptransaction + 1




                    transactionsale = 0

                Case "Deduct"
                    'kunin ang value mula sa datagridview
                    transactionsale = GUI.dvsalesreport.Rows(recordsale).Cells(6).Value

                    temptotaldeductsale = temptotaldeductsale + transactionsale




                    'add ng number ng transaction
                    temptotaldeducttransaction = temptotaldeducttransaction + 1



            End Select

            recordsale = recordsale - 1


        End While
        'display ng as of

        Dim Splfrom() As String = Split(GUI.fromdate.Value, " ")

        Dim date1 As String = Splfrom(0)
        Dim fromdatetime As String = Splfrom(1)
        Dim fromdateAMPM As String = Splfrom(2)

        Dim Splto() As String = Split(GUI.todate.Value, " ")
        Dim date2 As String = Splto(0)
        Dim todatetime As String = Splto(1)
        Dim todateAMPM As String = Splto(2)
        GUI.asof.Text = "as of " & date1 & "  to  " & date2


        ' display ng total sale ung pwede ireimburse ng server
        GUI.totalsale.Text = (String.Format("{0:C2}", temptotalsale))
        'display ng mga refunded na amount di narereimburse
        GUI.deductamount.Text = (String.Format("{0:C2}", temptotaldeductsale))

        'display ng total amount na sana ay mareimburse
        Dim num1 As Long = temptotalsale
        Dim num2 As Long = temptotaldeductsale
        GUI.TotalAmount.Text = (String.Format("{0:C2}", num1 + num2))

        num1 = 0
        num2 = 0


        'display ng total load up transaction
        Dim temptotalloaduptransactionsstring As String = temploaduptransaction.ToString("N0")
        GUI.loaduptransaction.Text = temptotalloaduptransactionsstring

        'display ng total load down transaction
        Dim temptotaldeducttransactionsstring As String = temptotaldeducttransaction.ToString("N0")
        GUI.deducttransaction.Text = temptotaldeducttransactionsstring

        'display ng lahat ng transaction
        num1 = temploaduptransaction
        num2 = temptotaldeducttransaction
        num1 = num1 + num2
        Dim tempalltransaction As String = num1.ToString("N0")
        GUI.totaltransaction.Text = tempalltransaction

        num1 = Nothing
        num2 = Nothing

        'display ng total minute disburse
        Dim temptotalminutestring As String = temptotalminute.ToString("N0")
        GUI.totalminute.Text = temptotalminutestring & " mins."
        'display ng total points disburse
        Dim temptotalpointsstring As String = temptotalpoints.ToString("N0")
        GUI.totalpoints.Text = temptotalpointsstring & " pnts."





        start = Nothing
        recordsale = Nothing
        transactionsale = Nothing
        transactiontype = Nothing
        transactiontimefromUI = Nothing
        temptotalsale = Nothing
        temptotaldeductsale = Nothing
        temptotalminute = Nothing
        temptotalpoints = Nothing
        temploaduptransaction = Nothing
        temptotaldeducttransaction = Nothing

    End Function
End Module
'ang gamit ng code na toh ay para may comma at decimal sa dulo na .00 pero walang currency
'  Dim dblValue As Double = temptotalminute
' Console.WriteLine(dblValue.ToString("N", CultureInfo.InvariantCulture))