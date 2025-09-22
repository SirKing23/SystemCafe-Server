Module Module_declaration
    'Declarations - Special actions
    Public valueofblank As Integer
    Public ValueToRegistry As String
    Public mainsystemclosing As String



    'Declarations - Data from registry
    Public DBipReg As String
    Public DBusernameReg As String
    Public DBpasswordReg As String

    Public Defaultusername As String
    Public defaultpassword As String
    Public defaultbackuplocation As String
    Public backuptime As String
    Public autobackupswitch As String

    Public todeletetxt As String


    'declaration para sa account na nakalogin
    Public myusername As String
    Public mypassword As String
    Public myloginkey As String
    Public myaccesslevel As String
    Public myfullname As String

    'Declaration para sa General settings ng clients
    Public mycomputershopname As String

    'Declaration para sa kung sino ang nanghihingi ng promo details si controller ba o si account management 
    Public Retrieveby As String



    'Declaraion para new inbox
    Public TransactionType As String
    Public table_name As String
    Public clientload As String
    Public DataDescription As String



    'Declaration para sa new transaction

    Public transactionSystem As String
    Public transactionClientusername As String
    Public transactionPromo As String
    Public transactionPrice As String
    Public transactionEquivTime As String
    Public transactionEquivPoints As String
    Public transactionCode As Long



    'Declaration para sa pag register ng mga pc
    Public registeredinpanel As Integer = 0
    Public totalcomputerregistered As Integer

    'Declaration para sa search
    Public wheretosearch As String

    'Declaration para sa pag save ng config
    Public toregmode As String
    Public toregoff As String



    'Declaration para sa pagdelete ng comptuer 
    Public mactodelete As String
    Public pressme As String

End Module
