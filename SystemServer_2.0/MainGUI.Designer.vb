<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class GUI
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(GUI))
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle13 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle14 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle15 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.goviewbtn = New System.Windows.Forms.Button()
        Me.totaltransaction = New System.Windows.Forms.Label()
        Me.totalpoints = New System.Windows.Forms.Label()
        Me.totalminute = New System.Windows.Forms.Label()
        Me.mainsettab = New System.Windows.Forms.TabPage()
        Me.TabControl3 = New System.Windows.Forms.TabControl()
        Me.Gentab = New System.Windows.Forms.TabPage()
        Me.groupgeneralsettings = New System.Windows.Forms.GroupBox()
        Me.Label93 = New System.Windows.Forms.Label()
        Me.Label79 = New System.Windows.Forms.Label()
        Me.updategensetbtn = New System.Windows.Forms.Button()
        Me.Label68 = New System.Windows.Forms.Label()
        Me.guiport = New System.Windows.Forms.TextBox()
        Me.Label70 = New System.Windows.Forms.Label()
        Me.Label67 = New System.Windows.Forms.Label()
        Me.guiipaddress = New System.Windows.Forms.TextBox()
        Me.Label65 = New System.Windows.Forms.Label()
        Me.Label63 = New System.Windows.Forms.Label()
        Me.warningtime = New System.Windows.Forms.TextBox()
        Me.Label64 = New System.Windows.Forms.Label()
        Me.comshopname = New System.Windows.Forms.TextBox()
        Me.Label62 = New System.Windows.Forms.Label()
        Me.Label59 = New System.Windows.Forms.Label()
        Me.minload = New System.Windows.Forms.TextBox()
        Me.Label58 = New System.Windows.Forms.Label()
        Me.Label55 = New System.Windows.Forms.Label()
        Me.loginbanner = New System.Windows.Forms.TextBox()
        Me.Label53 = New System.Windows.Forms.Label()
        Me.dvgensettings = New System.Windows.Forms.DataGridView()
        Me.contab = New System.Windows.Forms.TabPage()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.autobackup = New System.Windows.Forms.CheckBox()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.disconnectdbbtn = New System.Windows.Forms.Button()
        Me.connectdbbtn = New System.Windows.Forms.Button()
        Me.dbpasswordtxt = New System.Windows.Forms.TextBox()
        Me.Label72 = New System.Windows.Forms.Label()
        Me.dbusernametxt = New System.Windows.Forms.TextBox()
        Me.Label74 = New System.Windows.Forms.Label()
        Me.dbiptxt = New System.Windows.Forms.TextBox()
        Me.Label77 = New System.Windows.Forms.Label()
        Me.dbconnectionstat = New System.Windows.Forms.Label()
        Me.Label81 = New System.Windows.Forms.Label()
        Me.updateregistrybtn = New System.Windows.Forms.Button()
        Me.groupautobackup = New System.Windows.Forms.GroupBox()
        Me.timetag = New System.Windows.Forms.Label()
        Me.backupbtn = New System.Windows.Forms.Button()
        Me.backupfindloc = New System.Windows.Forms.Button()
        Me.Label78 = New System.Windows.Forms.Label()
        Me.backuplocation = New System.Windows.Forms.TextBox()
        Me.Label75 = New System.Windows.Forms.Label()
        Me.backuptime = New System.Windows.Forms.TextBox()
        Me.Label76 = New System.Windows.Forms.Label()
        Me.groupsuperuser = New System.Windows.Forms.GroupBox()
        Me.superpassword = New System.Windows.Forms.TextBox()
        Me.Label71 = New System.Windows.Forms.Label()
        Me.superusername = New System.Windows.Forms.TextBox()
        Me.Label73 = New System.Windows.Forms.Label()
        Me.Nettab = New System.Windows.Forms.TabPage()
        Me.dvnetworks = New System.Windows.Forms.DataGridView()
        Me.deletecomp = New System.Windows.Forms.Button()
        Me.refreshcompregistry = New System.Windows.Forms.Button()
        Me.comprecord = New System.Windows.Forms.Label()
        Me.Label82 = New System.Windows.Forms.Label()
        Me.totalsale = New System.Windows.Forms.Label()
        Me.todate = New System.Windows.Forms.DateTimePicker()
        Me.Label34 = New System.Windows.Forms.Label()
        Me.fromdate = New System.Windows.Forms.DateTimePicker()
        Me.createnewacctbtn = New System.Windows.Forms.Button()
        Me.newacctaccesslevel = New System.Windows.Forms.ComboBox()
        Me.Label52 = New System.Windows.Forms.Label()
        Me.newacctpassword2 = New System.Windows.Forms.TextBox()
        Me.Label49 = New System.Windows.Forms.Label()
        Me.newacctpassword1 = New System.Windows.Forms.TextBox()
        Me.maincontrolpanel = New System.Windows.Forms.Panel()
        Me.User = New Bunifu.Framework.UI.BunifuTileButton()
        Me.lockbtn = New Bunifu.Framework.UI.BunifuTileButton()
        Me.acctmngtbtn = New Bunifu.Framework.UI.BunifuTileButton()
        Me.timerbtn = New Bunifu.Framework.UI.BunifuTileButton()
        Me.Label50 = New System.Windows.Forms.Label()
        Me.newacctusername = New System.Windows.Forms.TextBox()
        Me.Label51 = New System.Windows.Forms.Label()
        Me.newacctbday = New System.Windows.Forms.DateTimePicker()
        Me.Label48 = New System.Windows.Forms.Label()
        Me.newaccttinnumb = New System.Windows.Forms.TextBox()
        Me.Label47 = New System.Windows.Forms.Label()
        Me.newacctaddress = New System.Windows.Forms.TextBox()
        Me.Label46 = New System.Windows.Forms.Label()
        Me.newacctfullname = New System.Windows.Forms.TextBox()
        Me.Label57 = New System.Windows.Forms.Label()
        Me.accountsettab = New System.Windows.Forms.TabPage()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.BunifuSeparator1 = New Bunifu.Framework.UI.BunifuSeparator()
        Me.BunifuFlatButton1 = New Bunifu.Framework.UI.BunifuFlatButton()
        Me.Label61 = New System.Windows.Forms.Label()
        Me.groupaccountlist = New System.Windows.Forms.GroupBox()
        Me.Label60 = New System.Windows.Forms.Label()
        Me.dvsystemaccounts = New System.Windows.Forms.DataGridView()
        Me.deleteacctbtn = New System.Windows.Forms.Button()
        Me.Refreshrecbtn = New System.Windows.Forms.Button()
        Me.groupcreateaccount = New System.Windows.Forms.GroupBox()
        Me.Label56 = New System.Windows.Forms.Label()
        Me.Label33 = New System.Windows.Forms.Label()
        Me.totalprice = New System.Windows.Forms.TextBox()
        Me.totaltime = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.unitprice = New System.Windows.Forms.TextBox()
        Me.equivalenttime = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.loadquantity = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.promoselector = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.header = New System.Windows.Forms.Panel()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.minimizedbtn = New Bunifu.Framework.UI.BunifuTileButton()
        Me.closebtn = New Bunifu.Framework.UI.BunifuTileButton()
        Me.accountmngtpanel = New System.Windows.Forms.Panel()
        Me.TabControl2 = New System.Windows.Forms.TabControl()
        Me.TabPage3 = New System.Windows.Forms.TabPage()
        Me.manageacctpanel = New System.Windows.Forms.Panel()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.searchbtn = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.loaddownbtn = New Bunifu.Framework.UI.BunifuFlatButton()
        Me.loadupbtn = New Bunifu.Framework.UI.BunifuFlatButton()
        Me.TextBox4 = New System.Windows.Forms.TextBox()
        Me.TextBox3 = New System.Windows.Forms.TextBox()
        Me.TextBox2 = New System.Windows.Forms.TextBox()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Label107 = New System.Windows.Forms.Label()
        Me.equivpoints = New System.Windows.Forms.TextBox()
        Me.Label97 = New System.Windows.Forms.Label()
        Me.Label106 = New System.Windows.Forms.Label()
        Me.refreshlist = New System.Windows.Forms.Button()
        Me.searchtoselector = New System.Windows.Forms.ComboBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label37 = New System.Windows.Forms.Label()
        Me.Label35 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.showinboxbtn = New System.Windows.Forms.PictureBox()
        Me.deleteaccountbtn = New System.Windows.Forms.PictureBox()
        Me.resetpassaccountbtn = New System.Windows.Forms.PictureBox()
        'Me.AxWinsock33 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock34 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock35 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock36 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock37 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock38 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock39 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock40 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock17 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock18 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock19 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock20 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock21 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock22 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock23 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock24 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock25 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock26 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock27 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock28 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock29 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock30 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock31 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock32 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock9 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock10 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock11 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock12 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock13 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock14 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock15 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock16 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock5 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock6 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock7 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock8 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock3 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock4 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock2 = New AxMSWinsockLib.AxWinsock()
        'Me.AxWinsock1 = New AxMSWinsockLib.AxWinsock()
        Me.recordcount = New System.Windows.Forms.Label()
        Me.dvinbox = New System.Windows.Forms.DataGridView()
        Me.displayid = New System.Windows.Forms.TextBox()
        Me.Label108 = New System.Windows.Forms.Label()
        Me.activationswitch = New Bunifu.Framework.UI.BunifuSwitch()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.displaydatecreated = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.statusswitch = New Bunifu.Framework.UI.BunifuSwitch()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.displaypoints = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.displayload = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.displayfullname = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.displayusername = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.tagme = New System.Windows.Forms.Label()
        Me.BunifuSeparator5 = New Bunifu.Framework.UI.BunifuSeparator()
        Me.BunifuSeparator6 = New Bunifu.Framework.UI.BunifuSeparator()
        Me.searchtxt = New System.Windows.Forms.TextBox()
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        Me.activationselector = New System.Windows.Forms.ComboBox()
        Me.statusselector = New System.Windows.Forms.ComboBox()
        Me.BunifuSeparator4 = New Bunifu.Framework.UI.BunifuSeparator()
        Me.displaypassword = New System.Windows.Forms.TextBox()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.createaccountpanel = New System.Windows.Forms.Panel()
        Me.registernowbtn = New Bunifu.Framework.UI.BunifuTileButton()
        Me.secanswer = New System.Windows.Forms.TextBox()
        Me.Label29 = New System.Windows.Forms.Label()
        Me.Label28 = New System.Windows.Forms.Label()
        Me.secquestion = New System.Windows.Forms.ComboBox()
        Me.pass2 = New System.Windows.Forms.TextBox()
        Me.Label27 = New System.Windows.Forms.Label()
        Me.pass1 = New System.Windows.Forms.TextBox()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.username = New System.Windows.Forms.TextBox()
        Me.Label25 = New System.Windows.Forms.Label()
        Me.Label24 = New System.Windows.Forms.Label()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.bdate = New System.Windows.Forms.DateTimePicker()
        Me.lname = New System.Windows.Forms.TextBox()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.mname = New System.Windows.Forms.TextBox()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.fname = New System.Windows.Forms.TextBox()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.searchclient = New System.Windows.Forms.DataGridView()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.statisticspanel = New System.Windows.Forms.Panel()
        Me.Label41 = New System.Windows.Forms.Label()
        Me.dragger = New Bunifu.Framework.UI.BunifuDragControl(Me.components)
        Me.salesinventorypanel = New System.Windows.Forms.Panel()
        Me.groupincomeselector = New System.Windows.Forms.GroupBox()
        Me.todayincomebtn = New System.Windows.Forms.Button()
        Me.accountselector = New System.Windows.Forms.ComboBox()
        Me.Label31 = New System.Windows.Forms.Label()
        Me.Label30 = New System.Windows.Forms.Label()
        Me.Label32 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.totalrecords = New System.Windows.Forms.Label()
        Me.topme = New System.Windows.Forms.Label()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.asof = New System.Windows.Forms.Label()
        Me.Label95 = New System.Windows.Forms.Label()
        Me.Label45 = New System.Windows.Forms.Label()
        Me.TotalAmount = New System.Windows.Forms.Label()
        Me.Label96 = New System.Windows.Forms.Label()
        Me.Label94 = New System.Windows.Forms.Label()
        Me.Label54 = New System.Windows.Forms.Label()
        Me.loaduptransaction = New System.Windows.Forms.Label()
        Me.Label44 = New System.Windows.Forms.Label()
        Me.deducttransaction = New System.Windows.Forms.Label()
        Me.Label42 = New System.Windows.Forms.Label()
        Me.deductamount = New System.Windows.Forms.Label()
        Me.Label36 = New System.Windows.Forms.Label()
        Me.dvsalesreport = New System.Windows.Forms.DataGridView()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.drawertab = New System.Windows.Forms.TabPage()
        Me.loadtab = New System.Windows.Forms.TabPage()
        Me.Label80 = New System.Windows.Forms.Label()
        Me.grouploadadd = New System.Windows.Forms.GroupBox()
        Me.addnewloadbtn = New System.Windows.Forms.Button()
        Me.loadreference = New System.Windows.Forms.TextBox()
        Me.Label84 = New System.Windows.Forms.Label()
        Me.Label92 = New System.Windows.Forms.Label()
        Me.newpromoname = New System.Windows.Forms.TextBox()
        Me.Label87 = New System.Windows.Forms.Label()
        Me.Label91 = New System.Windows.Forms.Label()
        Me.Label86 = New System.Windows.Forms.Label()
        Me.Label90 = New System.Windows.Forms.Label()
        Me.newpromoequivload = New System.Windows.Forms.TextBox()
        Me.Label89 = New System.Windows.Forms.Label()
        Me.Label85 = New System.Windows.Forms.Label()
        Me.newpromoequivprice = New System.Windows.Forms.TextBox()
        Me.newpromoequivpoints = New System.Windows.Forms.TextBox()
        Me.Label88 = New System.Windows.Forms.Label()
        Me.grouploadlist = New System.Windows.Forms.GroupBox()
        Me.refreshloadbtn = New System.Windows.Forms.Button()
        Me.Label83 = New System.Windows.Forms.Label()
        Me.deleteloadbtn = New System.Windows.Forms.Button()
        Me.dvload = New System.Windows.Forms.DataGridView()
        Me.BunifuSeparator2 = New Bunifu.Framework.UI.BunifuSeparator()
        Me.systempanel = New System.Windows.Forms.Panel()
        Me.FolderBrowserDialog1 = New System.Windows.Forms.FolderBrowserDialog()
        Me.timerofbackup = New System.Windows.Forms.Timer(Me.components)
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.ToolStripStatusLabel1 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.logonas = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel2 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.accesslevel = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel3 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.dateme = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel4 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.timeme = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel5 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.computernumber = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel6 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.onlinepc = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel7 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.offlinepc = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel9 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.selectedpc = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel10 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.registeredpc = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel8 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.unregisteredpc = New System.Windows.Forms.ToolStripStatusLabel()
        Me.realtimeme = New System.Windows.Forms.Timer(Me.components)
        Me.timerpanel = New System.Windows.Forms.Panel()
        Me.Label105 = New System.Windows.Forms.Label()
        Me.Label104 = New System.Windows.Forms.Label()
        Me.Label103 = New System.Windows.Forms.Label()
        Me.Label102 = New System.Windows.Forms.Label()
        Me.Label101 = New System.Windows.Forms.Label()
        Me.Label100 = New System.Windows.Forms.Label()
        Me.Label98 = New System.Windows.Forms.Label()
        Me.headergrouper = New System.Windows.Forms.Label()
        Me.computerregistrytimer = New System.Windows.Forms.Timer(Me.components)
        Me.keylog = New System.Windows.Forms.Timer(Me.components)
        Me.TextBox5 = New System.Windows.Forms.TextBox()
        Me.TextBox6 = New System.Windows.Forms.TextBox()
        Me.TextBox7 = New System.Windows.Forms.TextBox()
        Me.TextBox8 = New System.Windows.Forms.TextBox()
        Me.TextBox9 = New System.Windows.Forms.TextBox()
        Me.TextBox10 = New System.Windows.Forms.TextBox()
        Me.mainsettab.SuspendLayout()
        Me.TabControl3.SuspendLayout()
        Me.Gentab.SuspendLayout()
        Me.groupgeneralsettings.SuspendLayout()
        CType(Me.dvgensettings, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.contab.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        Me.groupautobackup.SuspendLayout()
        Me.groupsuperuser.SuspendLayout()
        Me.Nettab.SuspendLayout()
        CType(Me.dvnetworks, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.maincontrolpanel.SuspendLayout()
        Me.accountsettab.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.groupaccountlist.SuspendLayout()
        CType(Me.dvsystemaccounts, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.groupcreateaccount.SuspendLayout()
        Me.header.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.accountmngtpanel.SuspendLayout()
        Me.TabControl2.SuspendLayout()
        Me.TabPage3.SuspendLayout()
        Me.manageacctpanel.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.showinboxbtn, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deleteaccountbtn, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.resetpassaccountbtn, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock33, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock34, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock35, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock36, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock37, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock38, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock39, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock40, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock17, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock18, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock19, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock20, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock21, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock22, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock23, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock24, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock25, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock26, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock27, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock28, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock29, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock30, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock31, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock32, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock9, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock10, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock11, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock12, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock13, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock14, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock15, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock16, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock5, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock6, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock7, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock8, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock3, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock4, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock2, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.AxWinsock1, System.ComponentModel.ISupportInitialize).BeginInit()
        'CType(Me.dvinbox, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage1.SuspendLayout()
        Me.createaccountpanel.SuspendLayout()
        CType(Me.searchclient, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage2.SuspendLayout()
        Me.statisticspanel.SuspendLayout()
        Me.salesinventorypanel.SuspendLayout()
        Me.groupincomeselector.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.dvsalesreport, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabControl1.SuspendLayout()
        Me.drawertab.SuspendLayout()
        Me.loadtab.SuspendLayout()
        Me.grouploadadd.SuspendLayout()
        Me.grouploadlist.SuspendLayout()
        CType(Me.dvload, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.systempanel.SuspendLayout()
        Me.StatusStrip1.SuspendLayout()
        Me.timerpanel.SuspendLayout()
        Me.SuspendLayout()
        '
        'goviewbtn
        '
        Me.goviewbtn.Location = New System.Drawing.Point(933, 20)
        Me.goviewbtn.Name = "goviewbtn"
        Me.goviewbtn.Size = New System.Drawing.Size(60, 28)
        Me.goviewbtn.TabIndex = 45
        Me.goviewbtn.Text = "Go"
        Me.goviewbtn.UseVisualStyleBackColor = True
        '
        'totaltransaction
        '
        Me.totaltransaction.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.totaltransaction.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.totaltransaction.Location = New System.Drawing.Point(378, 161)
        Me.totaltransaction.Name = "totaltransaction"
        Me.totaltransaction.Size = New System.Drawing.Size(155, 25)
        Me.totaltransaction.TabIndex = 40
        Me.totaltransaction.Text = "0"
        Me.totaltransaction.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'totalpoints
        '
        Me.totalpoints.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.totalpoints.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.totalpoints.Location = New System.Drawing.Point(859, 113)
        Me.totalpoints.Name = "totalpoints"
        Me.totalpoints.Size = New System.Drawing.Size(155, 25)
        Me.totalpoints.TabIndex = 38
        Me.totalpoints.Text = "0"
        Me.totalpoints.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'totalminute
        '
        Me.totalminute.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.totalminute.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.totalminute.Location = New System.Drawing.Point(705, 113)
        Me.totalminute.Name = "totalminute"
        Me.totalminute.Size = New System.Drawing.Size(155, 25)
        Me.totalminute.TabIndex = 36
        Me.totalminute.Text = "0 "
        Me.totalminute.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'mainsettab
        '
        Me.mainsettab.Controls.Add(Me.TabControl3)
        Me.mainsettab.Controls.Add(Me.Label82)
        Me.mainsettab.Location = New System.Drawing.Point(4, 28)
        Me.mainsettab.Name = "mainsettab"
        Me.mainsettab.Size = New System.Drawing.Size(1203, 659)
        Me.mainsettab.TabIndex = 3
        Me.mainsettab.Text = "Settings"
        Me.mainsettab.UseVisualStyleBackColor = True
        '
        'TabControl3
        '
        Me.TabControl3.Controls.Add(Me.Gentab)
        Me.TabControl3.Controls.Add(Me.contab)
        Me.TabControl3.Controls.Add(Me.Nettab)
        Me.TabControl3.Location = New System.Drawing.Point(6, 46)
        Me.TabControl3.Name = "TabControl3"
        Me.TabControl3.SelectedIndex = 0
        Me.TabControl3.Size = New System.Drawing.Size(1194, 592)
        Me.TabControl3.TabIndex = 75
        '
        'Gentab
        '
        Me.Gentab.Controls.Add(Me.groupgeneralsettings)
        Me.Gentab.Location = New System.Drawing.Point(4, 28)
        Me.Gentab.Name = "Gentab"
        Me.Gentab.Padding = New System.Windows.Forms.Padding(3)
        Me.Gentab.Size = New System.Drawing.Size(1186, 560)
        Me.Gentab.TabIndex = 0
        Me.Gentab.Text = "Client PC"
        Me.Gentab.UseVisualStyleBackColor = True
        '
        'groupgeneralsettings
        '
        Me.groupgeneralsettings.Controls.Add(Me.Label93)
        Me.groupgeneralsettings.Controls.Add(Me.Label79)
        Me.groupgeneralsettings.Controls.Add(Me.updategensetbtn)
        Me.groupgeneralsettings.Controls.Add(Me.Label68)
        Me.groupgeneralsettings.Controls.Add(Me.guiport)
        Me.groupgeneralsettings.Controls.Add(Me.Label70)
        Me.groupgeneralsettings.Controls.Add(Me.Label67)
        Me.groupgeneralsettings.Controls.Add(Me.guiipaddress)
        Me.groupgeneralsettings.Controls.Add(Me.Label65)
        Me.groupgeneralsettings.Controls.Add(Me.Label63)
        Me.groupgeneralsettings.Controls.Add(Me.warningtime)
        Me.groupgeneralsettings.Controls.Add(Me.Label64)
        Me.groupgeneralsettings.Controls.Add(Me.comshopname)
        Me.groupgeneralsettings.Controls.Add(Me.Label62)
        Me.groupgeneralsettings.Controls.Add(Me.Label59)
        Me.groupgeneralsettings.Controls.Add(Me.minload)
        Me.groupgeneralsettings.Controls.Add(Me.Label58)
        Me.groupgeneralsettings.Controls.Add(Me.Label55)
        Me.groupgeneralsettings.Controls.Add(Me.loginbanner)
        Me.groupgeneralsettings.Controls.Add(Me.Label53)
        Me.groupgeneralsettings.Controls.Add(Me.dvgensettings)
        Me.groupgeneralsettings.Location = New System.Drawing.Point(14, 16)
        Me.groupgeneralsettings.Name = "groupgeneralsettings"
        Me.groupgeneralsettings.Size = New System.Drawing.Size(1166, 526)
        Me.groupgeneralsettings.TabIndex = 54
        Me.groupgeneralsettings.TabStop = False
        Me.groupgeneralsettings.Text = "Settings for all clients"
        '
        'Label93
        '
        Me.Label93.AutoSize = True
        Me.Label93.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label93.Location = New System.Drawing.Point(421, 126)
        Me.Label93.Name = "Label93"
        Me.Label93.Size = New System.Drawing.Size(67, 17)
        Me.Label93.TabIndex = 74
        Me.Label93.Text = "minute(s)"
        '
        'Label79
        '
        Me.Label79.AutoSize = True
        Me.Label79.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label79.Location = New System.Drawing.Point(415, 228)
        Me.Label79.Name = "Label79"
        Me.Label79.Size = New System.Drawing.Size(67, 17)
        Me.Label79.TabIndex = 73
        Me.Label79.Text = "minute(s)"
        '
        'updategensetbtn
        '
        Me.updategensetbtn.Location = New System.Drawing.Point(820, 451)
        Me.updategensetbtn.Name = "updategensetbtn"
        Me.updategensetbtn.Size = New System.Drawing.Size(200, 47)
        Me.updategensetbtn.TabIndex = 72
        Me.updategensetbtn.Text = "Save settings"
        Me.updategensetbtn.UseVisualStyleBackColor = True
        '
        'Label68
        '
        Me.Label68.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label68.Location = New System.Drawing.Point(192, 338)
        Me.Label68.Name = "Label68"
        Me.Label68.Size = New System.Drawing.Size(301, 37)
        Me.Label68.TabIndex = 67
        Me.Label68.Text = "Open port of PC where Server interface is installed."
        Me.Label68.Visible = False
        '
        'guiport
        '
        Me.guiport.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.guiport.ForeColor = System.Drawing.Color.DodgerBlue
        Me.guiport.Location = New System.Drawing.Point(195, 312)
        Me.guiport.Name = "guiport"
        Me.guiport.Size = New System.Drawing.Size(298, 23)
        Me.guiport.TabIndex = 66
        Me.guiport.Visible = False
        '
        'Label70
        '
        Me.Label70.AutoSize = True
        Me.Label70.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label70.Location = New System.Drawing.Point(86, 314)
        Me.Label70.Name = "Label70"
        Me.Label70.Size = New System.Drawing.Size(103, 17)
        Me.Label70.TabIndex = 65
        Me.Label70.Text = "Interface Port :"
        Me.Label70.Visible = False
        '
        'Label67
        '
        Me.Label67.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label67.Location = New System.Drawing.Point(719, 152)
        Me.Label67.Name = "Label67"
        Me.Label67.Size = New System.Drawing.Size(301, 37)
        Me.Label67.TabIndex = 64
        Me.Label67.Text = "IP address of PC where Server interface is installed."
        '
        'guiipaddress
        '
        Me.guiipaddress.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.guiipaddress.ForeColor = System.Drawing.Color.DodgerBlue
        Me.guiipaddress.Location = New System.Drawing.Point(722, 126)
        Me.guiipaddress.MaxLength = 50
        Me.guiipaddress.Name = "guiipaddress"
        Me.guiipaddress.Size = New System.Drawing.Size(298, 23)
        Me.guiipaddress.TabIndex = 63
        '
        'Label65
        '
        Me.Label65.AutoSize = True
        Me.Label65.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label65.Location = New System.Drawing.Point(575, 129)
        Me.Label65.Name = "Label65"
        Me.Label65.Size = New System.Drawing.Size(141, 17)
        Me.Label65.TabIndex = 62
        Me.Label65.Text = "Interface IP address :"
        '
        'Label63
        '
        Me.Label63.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label63.Location = New System.Drawing.Point(198, 249)
        Me.Label63.Name = "Label63"
        Me.Label63.Size = New System.Drawing.Size(301, 37)
        Me.Label63.TabIndex = 61
        Me.Label63.Text = "Show warning message to client computer when last minutes  is reached"
        '
        'warningtime
        '
        Me.warningtime.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.warningtime.ForeColor = System.Drawing.Color.DodgerBlue
        Me.warningtime.Location = New System.Drawing.Point(201, 223)
        Me.warningtime.MaxLength = 2
        Me.warningtime.Name = "warningtime"
        Me.warningtime.Size = New System.Drawing.Size(212, 23)
        Me.warningtime.TabIndex = 60
        '
        'Label64
        '
        Me.Label64.AutoSize = True
        Me.Label64.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label64.Location = New System.Drawing.Point(94, 226)
        Me.Label64.Name = "Label64"
        Me.Label64.Size = New System.Drawing.Size(103, 17)
        Me.Label64.TabIndex = 59
        Me.Label64.Text = "Warning time :"
        '
        'comshopname
        '
        Me.comshopname.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.comshopname.ForeColor = System.Drawing.Color.DodgerBlue
        Me.comshopname.Location = New System.Drawing.Point(202, 44)
        Me.comshopname.Name = "comshopname"
        Me.comshopname.Size = New System.Drawing.Size(298, 23)
        Me.comshopname.TabIndex = 58
        '
        'Label62
        '
        Me.Label62.AutoSize = True
        Me.Label62.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label62.Location = New System.Drawing.Point(32, 47)
        Me.Label62.Name = "Label62"
        Me.Label62.Size = New System.Drawing.Size(160, 17)
        Me.Label62.TabIndex = 57
        Me.Label62.Text = "Computer shop name :"
        '
        'Label59
        '
        Me.Label59.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label59.Location = New System.Drawing.Point(204, 144)
        Me.Label59.Name = "Label59"
        Me.Label59.Size = New System.Drawing.Size(211, 37)
        Me.Label59.TabIndex = 56
        Me.Label59.Text = "Minimum load of client account to login in PC"
        '
        'minload
        '
        Me.minload.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.minload.ForeColor = System.Drawing.Color.DodgerBlue
        Me.minload.Location = New System.Drawing.Point(203, 118)
        Me.minload.MaxLength = 2
        Me.minload.Name = "minload"
        Me.minload.Size = New System.Drawing.Size(212, 23)
        Me.minload.TabIndex = 55
        '
        'Label58
        '
        Me.Label58.AutoSize = True
        Me.Label58.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label58.Location = New System.Drawing.Point(88, 121)
        Me.Label58.Name = "Label58"
        Me.Label58.Size = New System.Drawing.Size(109, 17)
        Me.Label58.TabIndex = 54
        Me.Label58.Text = "Minimum load :"
        '
        'Label55
        '
        Me.Label55.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label55.Location = New System.Drawing.Point(719, 64)
        Me.Label55.Name = "Label55"
        Me.Label55.Size = New System.Drawing.Size(419, 37)
        Me.Label55.TabIndex = 53
        Me.Label55.Text = "Website link or Publicly shared pictures that will be posted in client login form" &
    ""
        '
        'loginbanner
        '
        Me.loginbanner.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.loginbanner.ForeColor = System.Drawing.Color.DodgerBlue
        Me.loginbanner.Location = New System.Drawing.Point(722, 38)
        Me.loginbanner.Name = "loginbanner"
        Me.loginbanner.Size = New System.Drawing.Size(416, 23)
        Me.loginbanner.TabIndex = 52
        '
        'Label53
        '
        Me.Label53.AutoSize = True
        Me.Label53.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label53.Location = New System.Drawing.Point(615, 41)
        Me.Label53.Name = "Label53"
        Me.Label53.Size = New System.Drawing.Size(101, 17)
        Me.Label53.TabIndex = 51
        Me.Label53.Text = "Login banner :"
        '
        'dvgensettings
        '
        Me.dvgensettings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dvgensettings.Location = New System.Drawing.Point(843, 451)
        Me.dvgensettings.Name = "dvgensettings"
        Me.dvgensettings.Size = New System.Drawing.Size(53, 38)
        Me.dvgensettings.TabIndex = 58
        '
        'contab
        '
        Me.contab.Controls.Add(Me.GroupBox2)
        Me.contab.Location = New System.Drawing.Point(4, 28)
        Me.contab.Name = "contab"
        Me.contab.Padding = New System.Windows.Forms.Padding(3)
        Me.contab.Size = New System.Drawing.Size(1186, 560)
        Me.contab.TabIndex = 1
        Me.contab.Text = "Database"
        Me.contab.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.autobackup)
        Me.GroupBox2.Controls.Add(Me.GroupBox5)
        Me.GroupBox2.Controls.Add(Me.updateregistrybtn)
        Me.GroupBox2.Controls.Add(Me.groupautobackup)
        Me.GroupBox2.Controls.Add(Me.groupsuperuser)
        Me.GroupBox2.Location = New System.Drawing.Point(14, 12)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(1166, 526)
        Me.GroupBox2.TabIndex = 55
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Server settings"
        '
        'autobackup
        '
        Me.autobackup.AutoSize = True
        Me.autobackup.BackColor = System.Drawing.Color.White
        Me.autobackup.Checked = True
        Me.autobackup.CheckState = System.Windows.Forms.CheckState.Checked
        Me.autobackup.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.autobackup.Location = New System.Drawing.Point(568, 52)
        Me.autobackup.Name = "autobackup"
        Me.autobackup.Size = New System.Drawing.Size(179, 20)
        Me.autobackup.TabIndex = 80
        Me.autobackup.Text = "Auto backup database"
        Me.autobackup.UseVisualStyleBackColor = False
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.disconnectdbbtn)
        Me.GroupBox5.Controls.Add(Me.connectdbbtn)
        Me.GroupBox5.Controls.Add(Me.dbpasswordtxt)
        Me.GroupBox5.Controls.Add(Me.Label72)
        Me.GroupBox5.Controls.Add(Me.dbusernametxt)
        Me.GroupBox5.Controls.Add(Me.Label74)
        Me.GroupBox5.Controls.Add(Me.dbiptxt)
        Me.GroupBox5.Controls.Add(Me.Label77)
        Me.GroupBox5.Controls.Add(Me.dbconnectionstat)
        Me.GroupBox5.Controls.Add(Me.Label81)
        Me.GroupBox5.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox5.Location = New System.Drawing.Point(26, 49)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(467, 171)
        Me.GroupBox5.TabIndex = 71
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Database connection"
        '
        'disconnectdbbtn
        '
        Me.disconnectdbbtn.Location = New System.Drawing.Point(205, 130)
        Me.disconnectdbbtn.Name = "disconnectdbbtn"
        Me.disconnectdbbtn.Size = New System.Drawing.Size(106, 36)
        Me.disconnectdbbtn.TabIndex = 76
        Me.disconnectdbbtn.Text = "Disconnect"
        Me.disconnectdbbtn.UseVisualStyleBackColor = True
        '
        'connectdbbtn
        '
        Me.connectdbbtn.Location = New System.Drawing.Point(317, 131)
        Me.connectdbbtn.Name = "connectdbbtn"
        Me.connectdbbtn.Size = New System.Drawing.Size(106, 36)
        Me.connectdbbtn.TabIndex = 75
        Me.connectdbbtn.Text = "Connect"
        Me.connectdbbtn.UseVisualStyleBackColor = True
        '
        'dbpasswordtxt
        '
        Me.dbpasswordtxt.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dbpasswordtxt.ForeColor = System.Drawing.Color.DodgerBlue
        Me.dbpasswordtxt.Location = New System.Drawing.Point(108, 82)
        Me.dbpasswordtxt.Name = "dbpasswordtxt"
        Me.dbpasswordtxt.PasswordChar = Global.Microsoft.VisualBasic.ChrW(9679)
        Me.dbpasswordtxt.Size = New System.Drawing.Size(316, 23)
        Me.dbpasswordtxt.TabIndex = 74
        '
        'Label72
        '
        Me.Label72.AutoSize = True
        Me.Label72.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label72.Location = New System.Drawing.Point(25, 85)
        Me.Label72.Name = "Label72"
        Me.Label72.Size = New System.Drawing.Size(77, 17)
        Me.Label72.TabIndex = 73
        Me.Label72.Text = "Password :"
        '
        'dbusernametxt
        '
        Me.dbusernametxt.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dbusernametxt.ForeColor = System.Drawing.Color.DodgerBlue
        Me.dbusernametxt.Location = New System.Drawing.Point(108, 53)
        Me.dbusernametxt.Name = "dbusernametxt"
        Me.dbusernametxt.Size = New System.Drawing.Size(316, 23)
        Me.dbusernametxt.TabIndex = 72
        '
        'Label74
        '
        Me.Label74.AutoSize = True
        Me.Label74.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label74.Location = New System.Drawing.Point(22, 53)
        Me.Label74.Name = "Label74"
        Me.Label74.Size = New System.Drawing.Size(79, 17)
        Me.Label74.TabIndex = 71
        Me.Label74.Text = "Username :"
        '
        'dbiptxt
        '
        Me.dbiptxt.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dbiptxt.ForeColor = System.Drawing.Color.DodgerBlue
        Me.dbiptxt.Location = New System.Drawing.Point(108, 24)
        Me.dbiptxt.Name = "dbiptxt"
        Me.dbiptxt.Size = New System.Drawing.Size(316, 23)
        Me.dbiptxt.TabIndex = 70
        '
        'Label77
        '
        Me.Label77.AutoSize = True
        Me.Label77.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label77.Location = New System.Drawing.Point(22, 24)
        Me.Label77.Name = "Label77"
        Me.Label77.Size = New System.Drawing.Size(80, 17)
        Me.Label77.TabIndex = 69
        Me.Label77.Text = "IP address :"
        '
        'dbconnectionstat
        '
        Me.dbconnectionstat.AutoSize = True
        Me.dbconnectionstat.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dbconnectionstat.Location = New System.Drawing.Point(106, 111)
        Me.dbconnectionstat.Name = "dbconnectionstat"
        Me.dbconnectionstat.Size = New System.Drawing.Size(97, 17)
        Me.dbconnectionstat.TabIndex = 68
        Me.dbconnectionstat.Text = "Disconnected"
        '
        'Label81
        '
        Me.Label81.AutoSize = True
        Me.Label81.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label81.Location = New System.Drawing.Point(47, 111)
        Me.Label81.Name = "Label81"
        Me.Label81.Size = New System.Drawing.Size(54, 17)
        Me.Label81.TabIndex = 67
        Me.Label81.Text = "Status :"
        '
        'updateregistrybtn
        '
        Me.updateregistrybtn.Location = New System.Drawing.Point(830, 455)
        Me.updateregistrybtn.Name = "updateregistrybtn"
        Me.updateregistrybtn.Size = New System.Drawing.Size(200, 47)
        Me.updateregistrybtn.TabIndex = 70
        Me.updateregistrybtn.Text = "Update credentials"
        Me.updateregistrybtn.UseVisualStyleBackColor = True
        '
        'groupautobackup
        '
        Me.groupautobackup.Controls.Add(Me.timetag)
        Me.groupautobackup.Controls.Add(Me.backupbtn)
        Me.groupautobackup.Controls.Add(Me.backupfindloc)
        Me.groupautobackup.Controls.Add(Me.Label78)
        Me.groupautobackup.Controls.Add(Me.backuplocation)
        Me.groupautobackup.Controls.Add(Me.Label75)
        Me.groupautobackup.Controls.Add(Me.backuptime)
        Me.groupautobackup.Controls.Add(Me.Label76)
        Me.groupautobackup.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.groupautobackup.Location = New System.Drawing.Point(563, 50)
        Me.groupautobackup.Name = "groupautobackup"
        Me.groupautobackup.Size = New System.Drawing.Size(467, 171)
        Me.groupautobackup.TabIndex = 56
        Me.groupautobackup.TabStop = False
        '
        'timetag
        '
        Me.timetag.Cursor = System.Windows.Forms.Cursors.Hand
        Me.timetag.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.timetag.Location = New System.Drawing.Point(19, 82)
        Me.timetag.Name = "timetag"
        Me.timetag.Size = New System.Drawing.Size(404, 17)
        Me.timetag.TabIndex = 79
        '
        'backupbtn
        '
        Me.backupbtn.Location = New System.Drawing.Point(303, 102)
        Me.backupbtn.Name = "backupbtn"
        Me.backupbtn.Size = New System.Drawing.Size(157, 33)
        Me.backupbtn.TabIndex = 77
        Me.backupbtn.Text = "Back up now"
        Me.backupbtn.UseVisualStyleBackColor = True
        '
        'backupfindloc
        '
        Me.backupfindloc.Location = New System.Drawing.Point(381, 52)
        Me.backupfindloc.Name = "backupfindloc"
        Me.backupfindloc.Size = New System.Drawing.Size(36, 24)
        Me.backupfindloc.TabIndex = 78
        Me.backupfindloc.Text = "..."
        Me.backupfindloc.UseVisualStyleBackColor = True
        '
        'Label78
        '
        Me.Label78.AutoSize = True
        Me.Label78.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label78.Location = New System.Drawing.Point(315, 28)
        Me.Label78.Name = "Label78"
        Me.Label78.Size = New System.Drawing.Size(58, 17)
        Me.Label78.TabIndex = 76
        Me.Label78.Text = "minutes"
        '
        'backuplocation
        '
        Me.backuplocation.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.backuplocation.ForeColor = System.Drawing.Color.DodgerBlue
        Me.backuplocation.Location = New System.Drawing.Point(142, 52)
        Me.backuplocation.Name = "backuplocation"
        Me.backuplocation.Size = New System.Drawing.Size(231, 23)
        Me.backuplocation.TabIndex = 74
        '
        'Label75
        '
        Me.Label75.AutoSize = True
        Me.Label75.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label75.Location = New System.Drawing.Point(14, 54)
        Me.Label75.Name = "Label75"
        Me.Label75.Size = New System.Drawing.Size(114, 17)
        Me.Label75.TabIndex = 73
        Me.Label75.Text = "Target location :"
        '
        'backuptime
        '
        Me.backuptime.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.backuptime.ForeColor = System.Drawing.Color.DodgerBlue
        Me.backuptime.Location = New System.Drawing.Point(195, 23)
        Me.backuptime.MaxLength = 2
        Me.backuptime.Name = "backuptime"
        Me.backuptime.Size = New System.Drawing.Size(116, 23)
        Me.backuptime.TabIndex = 72
        '
        'Label76
        '
        Me.Label76.AutoSize = True
        Me.Label76.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label76.Location = New System.Drawing.Point(22, 25)
        Me.Label76.Name = "Label76"
        Me.Label76.Size = New System.Drawing.Size(173, 17)
        Me.Label76.TabIndex = 71
        Me.Label76.Text = "Back up database every :"
        '
        'groupsuperuser
        '
        Me.groupsuperuser.Controls.Add(Me.superpassword)
        Me.groupsuperuser.Controls.Add(Me.Label71)
        Me.groupsuperuser.Controls.Add(Me.superusername)
        Me.groupsuperuser.Controls.Add(Me.Label73)
        Me.groupsuperuser.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.groupsuperuser.Location = New System.Drawing.Point(26, 237)
        Me.groupsuperuser.Name = "groupsuperuser"
        Me.groupsuperuser.Size = New System.Drawing.Size(467, 171)
        Me.groupsuperuser.TabIndex = 55
        Me.groupsuperuser.TabStop = False
        Me.groupsuperuser.Text = "Super user"
        '
        'superpassword
        '
        Me.superpassword.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.superpassword.ForeColor = System.Drawing.Color.DodgerBlue
        Me.superpassword.Location = New System.Drawing.Point(120, 100)
        Me.superpassword.Name = "superpassword"
        Me.superpassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(9679)
        Me.superpassword.Size = New System.Drawing.Size(316, 23)
        Me.superpassword.TabIndex = 74
        '
        'Label71
        '
        Me.Label71.AutoSize = True
        Me.Label71.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label71.Location = New System.Drawing.Point(37, 103)
        Me.Label71.Name = "Label71"
        Me.Label71.Size = New System.Drawing.Size(77, 17)
        Me.Label71.TabIndex = 73
        Me.Label71.Text = "Password :"
        '
        'superusername
        '
        Me.superusername.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.superusername.ForeColor = System.Drawing.Color.DodgerBlue
        Me.superusername.Location = New System.Drawing.Point(120, 52)
        Me.superusername.Name = "superusername"
        Me.superusername.Size = New System.Drawing.Size(316, 23)
        Me.superusername.TabIndex = 72
        '
        'Label73
        '
        Me.Label73.AutoSize = True
        Me.Label73.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label73.Location = New System.Drawing.Point(34, 52)
        Me.Label73.Name = "Label73"
        Me.Label73.Size = New System.Drawing.Size(79, 17)
        Me.Label73.TabIndex = 71
        Me.Label73.Text = "Username :"
        '
        'Nettab
        '
        Me.Nettab.Controls.Add(Me.dvnetworks)
        Me.Nettab.Controls.Add(Me.deletecomp)
        Me.Nettab.Controls.Add(Me.refreshcompregistry)
        Me.Nettab.Controls.Add(Me.comprecord)
        Me.Nettab.Location = New System.Drawing.Point(4, 28)
        Me.Nettab.Name = "Nettab"
        Me.Nettab.Padding = New System.Windows.Forms.Padding(3)
        Me.Nettab.Size = New System.Drawing.Size(1186, 560)
        Me.Nettab.TabIndex = 2
        Me.Nettab.Text = "Networks"
        Me.Nettab.UseVisualStyleBackColor = True
        '
        'dvnetworks
        '
        Me.dvnetworks.AllowUserToAddRows = False
        Me.dvnetworks.AllowUserToDeleteRows = False
        Me.dvnetworks.BackgroundColor = System.Drawing.Color.White
        Me.dvnetworks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dvnetworks.GridColor = System.Drawing.Color.DeepSkyBlue
        Me.dvnetworks.Location = New System.Drawing.Point(14, 16)
        Me.dvnetworks.Name = "dvnetworks"
        Me.dvnetworks.ReadOnly = True
        DataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle11.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle11.SelectionBackColor = System.Drawing.Color.DeepSkyBlue
        DataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dvnetworks.RowHeadersDefaultCellStyle = DataGridViewCellStyle11
        Me.dvnetworks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dvnetworks.Size = New System.Drawing.Size(1125, 379)
        Me.dvnetworks.TabIndex = 77
        '
        'deletecomp
        '
        Me.deletecomp.Location = New System.Drawing.Point(939, 412)
        Me.deletecomp.Name = "deletecomp"
        Me.deletecomp.Size = New System.Drawing.Size(200, 47)
        Me.deletecomp.TabIndex = 76
        Me.deletecomp.Text = "Delete computer"
        Me.deletecomp.UseVisualStyleBackColor = True
        '
        'refreshcompregistry
        '
        Me.refreshcompregistry.Location = New System.Drawing.Point(723, 412)
        Me.refreshcompregistry.Name = "refreshcompregistry"
        Me.refreshcompregistry.Size = New System.Drawing.Size(200, 47)
        Me.refreshcompregistry.TabIndex = 75
        Me.refreshcompregistry.Text = "Refresh record"
        Me.refreshcompregistry.UseVisualStyleBackColor = True
        '
        'comprecord
        '
        Me.comprecord.AutoSize = True
        Me.comprecord.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.comprecord.Location = New System.Drawing.Point(14, 398)
        Me.comprecord.Name = "comprecord"
        Me.comprecord.Size = New System.Drawing.Size(141, 16)
        Me.comprecord.TabIndex = 74
        Me.comprecord.Text = "50 computer records"
        '
        'Label82
        '
        Me.Label82.Font = New System.Drawing.Font("Century Gothic", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label82.ForeColor = System.Drawing.SystemColors.Highlight
        Me.Label82.Location = New System.Drawing.Point(3, 5)
        Me.Label82.Name = "Label82"
        Me.Label82.Size = New System.Drawing.Size(588, 38)
        Me.Label82.TabIndex = 57
        Me.Label82.Text = "General settings"
        Me.Label82.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'totalsale
        '
        Me.totalsale.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.totalsale.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.totalsale.Location = New System.Drawing.Point(532, 113)
        Me.totalsale.Name = "totalsale"
        Me.totalsale.Size = New System.Drawing.Size(155, 25)
        Me.totalsale.TabIndex = 32
        Me.totalsale.Text = "0"
        Me.totalsale.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'todate
        '
        Me.todate.Location = New System.Drawing.Point(683, 23)
        Me.todate.Name = "todate"
        Me.todate.Size = New System.Drawing.Size(244, 23)
        Me.todate.TabIndex = 30
        '
        'Label34
        '
        Me.Label34.AutoSize = True
        Me.Label34.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label34.Location = New System.Drawing.Point(653, 26)
        Me.Label34.Name = "Label34"
        Me.Label34.Size = New System.Drawing.Size(30, 17)
        Me.Label34.TabIndex = 29
        Me.Label34.Text = "To :"
        '
        'fromdate
        '
        Me.fromdate.Location = New System.Drawing.Point(385, 23)
        Me.fromdate.Name = "fromdate"
        Me.fromdate.Size = New System.Drawing.Size(252, 23)
        Me.fromdate.TabIndex = 28
        '
        'createnewacctbtn
        '
        Me.createnewacctbtn.Location = New System.Drawing.Point(242, 418)
        Me.createnewacctbtn.Name = "createnewacctbtn"
        Me.createnewacctbtn.Size = New System.Drawing.Size(200, 47)
        Me.createnewacctbtn.TabIndex = 66
        Me.createnewacctbtn.Text = "Create Account"
        Me.createnewacctbtn.UseVisualStyleBackColor = True
        '
        'newacctaccesslevel
        '
        Me.newacctaccesslevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.newacctaccesslevel.FormattingEnabled = True
        Me.newacctaccesslevel.Items.AddRange(New Object() {"Administrator", "Server"})
        Me.newacctaccesslevel.Location = New System.Drawing.Point(235, 334)
        Me.newacctaccesslevel.Name = "newacctaccesslevel"
        Me.newacctaccesslevel.Size = New System.Drawing.Size(207, 27)
        Me.newacctaccesslevel.TabIndex = 64
        '
        'Label52
        '
        Me.Label52.AutoSize = True
        Me.Label52.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label52.Location = New System.Drawing.Point(101, 340)
        Me.Label52.Name = "Label52"
        Me.Label52.Size = New System.Drawing.Size(93, 17)
        Me.Label52.TabIndex = 63
        Me.Label52.Text = "Access level :"
        '
        'newacctpassword2
        '
        Me.newacctpassword2.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.newacctpassword2.Location = New System.Drawing.Point(235, 305)
        Me.newacctpassword2.Name = "newacctpassword2"
        Me.newacctpassword2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(9679)
        Me.newacctpassword2.Size = New System.Drawing.Size(207, 23)
        Me.newacctpassword2.TabIndex = 62
        '
        'Label49
        '
        Me.Label49.AutoSize = True
        Me.Label49.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label49.Location = New System.Drawing.Point(99, 310)
        Me.Label49.Name = "Label49"
        Me.Label49.Size = New System.Drawing.Size(130, 17)
        Me.Label49.TabIndex = 61
        Me.Label49.Text = "Re type password :"
        '
        'newacctpassword1
        '
        Me.newacctpassword1.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.newacctpassword1.Location = New System.Drawing.Point(175, 276)
        Me.newacctpassword1.Name = "newacctpassword1"
        Me.newacctpassword1.PasswordChar = Global.Microsoft.VisualBasic.ChrW(9679)
        Me.newacctpassword1.Size = New System.Drawing.Size(267, 23)
        Me.newacctpassword1.TabIndex = 60
        '
        'maincontrolpanel
        '
        Me.maincontrolpanel.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.maincontrolpanel.Controls.Add(Me.User)
        Me.maincontrolpanel.Controls.Add(Me.lockbtn)
        Me.maincontrolpanel.Controls.Add(Me.acctmngtbtn)
        Me.maincontrolpanel.Controls.Add(Me.timerbtn)
        Me.maincontrolpanel.Dock = System.Windows.Forms.DockStyle.Left
        Me.maincontrolpanel.Location = New System.Drawing.Point(0, 48)
        Me.maincontrolpanel.Name = "maincontrolpanel"
        Me.maincontrolpanel.Size = New System.Drawing.Size(155, 720)
        Me.maincontrolpanel.TabIndex = 6
        '
        'User
        '
        Me.User.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.User.color = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.User.colorActive = System.Drawing.Color.DodgerBlue
        Me.User.Cursor = System.Windows.Forms.Cursors.Hand
        Me.User.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.User.ForeColor = System.Drawing.Color.White
        Me.User.Image = CType(resources.GetObject("User.Image"), System.Drawing.Image)
        Me.User.ImagePosition = 45
        Me.User.ImageZoom = 30
        Me.User.LabelPosition = 44
        Me.User.LabelText = "Profile"
        Me.User.Location = New System.Drawing.Point(0, 0)
        Me.User.Margin = New System.Windows.Forms.Padding(6)
        Me.User.Name = "User"
        Me.User.Size = New System.Drawing.Size(155, 155)
        Me.User.TabIndex = 18
        '
        'lockbtn
        '
        Me.lockbtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.lockbtn.color = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.lockbtn.colorActive = System.Drawing.Color.DodgerBlue
        Me.lockbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lockbtn.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lockbtn.ForeColor = System.Drawing.Color.White
        Me.lockbtn.Image = CType(resources.GetObject("lockbtn.Image"), System.Drawing.Image)
        Me.lockbtn.ImagePosition = 45
        Me.lockbtn.ImageZoom = 30
        Me.lockbtn.LabelPosition = 44
        Me.lockbtn.LabelText = "Lock"
        Me.lockbtn.Location = New System.Drawing.Point(0, 468)
        Me.lockbtn.Margin = New System.Windows.Forms.Padding(6)
        Me.lockbtn.Name = "lockbtn"
        Me.lockbtn.Size = New System.Drawing.Size(155, 155)
        Me.lockbtn.TabIndex = 19
        '
        'acctmngtbtn
        '
        Me.acctmngtbtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.acctmngtbtn.color = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.acctmngtbtn.colorActive = System.Drawing.Color.DodgerBlue
        Me.acctmngtbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.acctmngtbtn.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.acctmngtbtn.ForeColor = System.Drawing.Color.White
        Me.acctmngtbtn.Image = CType(resources.GetObject("acctmngtbtn.Image"), System.Drawing.Image)
        Me.acctmngtbtn.ImagePosition = 45
        Me.acctmngtbtn.ImageZoom = 30
        Me.acctmngtbtn.LabelPosition = 44
        Me.acctmngtbtn.LabelText = "Account"
        Me.acctmngtbtn.Location = New System.Drawing.Point(0, 312)
        Me.acctmngtbtn.Margin = New System.Windows.Forms.Padding(6)
        Me.acctmngtbtn.Name = "acctmngtbtn"
        Me.acctmngtbtn.Size = New System.Drawing.Size(155, 155)
        Me.acctmngtbtn.TabIndex = 17
        '
        'timerbtn
        '
        Me.timerbtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.timerbtn.color = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.timerbtn.colorActive = System.Drawing.Color.DodgerBlue
        Me.timerbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.timerbtn.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.timerbtn.ForeColor = System.Drawing.Color.White
        Me.timerbtn.Image = CType(resources.GetObject("timerbtn.Image"), System.Drawing.Image)
        Me.timerbtn.ImagePosition = 45
        Me.timerbtn.ImageZoom = 30
        Me.timerbtn.LabelPosition = 44
        Me.timerbtn.LabelText = "Timer"
        Me.timerbtn.Location = New System.Drawing.Point(0, 156)
        Me.timerbtn.Margin = New System.Windows.Forms.Padding(6)
        Me.timerbtn.Name = "timerbtn"
        Me.timerbtn.Size = New System.Drawing.Size(155, 155)
        Me.timerbtn.TabIndex = 16
        '
        'Label50
        '
        Me.Label50.AutoSize = True
        Me.Label50.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label50.Location = New System.Drawing.Point(99, 279)
        Me.Label50.Name = "Label50"
        Me.Label50.Size = New System.Drawing.Size(72, 17)
        Me.Label50.TabIndex = 59
        Me.Label50.Text = "Pasword :"
        '
        'newacctusername
        '
        Me.newacctusername.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.newacctusername.Location = New System.Drawing.Point(175, 246)
        Me.newacctusername.Name = "newacctusername"
        Me.newacctusername.Size = New System.Drawing.Size(267, 23)
        Me.newacctusername.TabIndex = 58
        '
        'Label51
        '
        Me.Label51.AutoSize = True
        Me.Label51.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label51.Location = New System.Drawing.Point(99, 249)
        Me.Label51.Name = "Label51"
        Me.Label51.Size = New System.Drawing.Size(79, 17)
        Me.Label51.TabIndex = 57
        Me.Label51.Text = "Username :"
        '
        'newacctbday
        '
        Me.newacctbday.Location = New System.Drawing.Point(175, 159)
        Me.newacctbday.Name = "newacctbday"
        Me.newacctbday.Size = New System.Drawing.Size(267, 27)
        Me.newacctbday.TabIndex = 56
        '
        'Label48
        '
        Me.Label48.AutoSize = True
        Me.Label48.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label48.Location = New System.Drawing.Point(99, 163)
        Me.Label48.Name = "Label48"
        Me.Label48.Size = New System.Drawing.Size(67, 17)
        Me.Label48.TabIndex = 55
        Me.Label48.Text = "Birthday :"
        '
        'newaccttinnumb
        '
        Me.newaccttinnumb.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.newaccttinnumb.Location = New System.Drawing.Point(175, 130)
        Me.newaccttinnumb.Name = "newaccttinnumb"
        Me.newaccttinnumb.Size = New System.Drawing.Size(267, 23)
        Me.newaccttinnumb.TabIndex = 54
        '
        'Label47
        '
        Me.Label47.AutoSize = True
        Me.Label47.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label47.Location = New System.Drawing.Point(38, 134)
        Me.Label47.Name = "Label47"
        Me.Label47.Size = New System.Drawing.Size(128, 17)
        Me.Label47.TabIndex = 53
        Me.Label47.Text = "TIN/Employee no. :"
        '
        'newacctaddress
        '
        Me.newacctaddress.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.newacctaddress.Location = New System.Drawing.Point(175, 99)
        Me.newacctaddress.Name = "newacctaddress"
        Me.newacctaddress.Size = New System.Drawing.Size(267, 23)
        Me.newacctaddress.TabIndex = 52
        '
        'Label46
        '
        Me.Label46.AutoSize = True
        Me.Label46.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label46.Location = New System.Drawing.Point(101, 103)
        Me.Label46.Name = "Label46"
        Me.Label46.Size = New System.Drawing.Size(65, 17)
        Me.Label46.TabIndex = 51
        Me.Label46.Text = "Address :"
        '
        'newacctfullname
        '
        Me.newacctfullname.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.newacctfullname.Location = New System.Drawing.Point(175, 69)
        Me.newacctfullname.Name = "newacctfullname"
        Me.newacctfullname.Size = New System.Drawing.Size(267, 23)
        Me.newacctfullname.TabIndex = 50
        '
        'Label57
        '
        Me.Label57.Font = New System.Drawing.Font("Century Gothic", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label57.ForeColor = System.Drawing.SystemColors.Highlight
        Me.Label57.Location = New System.Drawing.Point(58, 10)
        Me.Label57.Name = "Label57"
        Me.Label57.Size = New System.Drawing.Size(368, 38)
        Me.Label57.TabIndex = 49
        Me.Label57.Text = "New account"
        Me.Label57.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'accountsettab
        '
        Me.accountsettab.Controls.Add(Me.Panel4)
        Me.accountsettab.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.accountsettab.Location = New System.Drawing.Point(4, 28)
        Me.accountsettab.Name = "accountsettab"
        Me.accountsettab.Padding = New System.Windows.Forms.Padding(3)
        Me.accountsettab.Size = New System.Drawing.Size(1203, 659)
        Me.accountsettab.TabIndex = 1
        Me.accountsettab.Text = "Account"
        Me.accountsettab.UseVisualStyleBackColor = True
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.BunifuSeparator1)
        Me.Panel4.Controls.Add(Me.BunifuFlatButton1)
        Me.Panel4.Controls.Add(Me.Label61)
        Me.Panel4.Controls.Add(Me.groupaccountlist)
        Me.Panel4.Controls.Add(Me.groupcreateaccount)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel4.Location = New System.Drawing.Point(3, 3)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(1197, 653)
        Me.Panel4.TabIndex = 9
        '
        'BunifuSeparator1
        '
        Me.BunifuSeparator1.BackColor = System.Drawing.Color.Transparent
        Me.BunifuSeparator1.LineColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(105, Byte), Integer))
        Me.BunifuSeparator1.LineThickness = 4
        Me.BunifuSeparator1.Location = New System.Drawing.Point(643, 43)
        Me.BunifuSeparator1.Margin = New System.Windows.Forms.Padding(4)
        Me.BunifuSeparator1.Name = "BunifuSeparator1"
        Me.BunifuSeparator1.Size = New System.Drawing.Size(25, 542)
        Me.BunifuSeparator1.TabIndex = 73
        Me.BunifuSeparator1.Transparency = 255
        Me.BunifuSeparator1.Vertical = True
        '
        'BunifuFlatButton1
        '
        Me.BunifuFlatButton1.Activecolor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(87, Byte), Integer))
        Me.BunifuFlatButton1.BackColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(87, Byte), Integer))
        Me.BunifuFlatButton1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.BunifuFlatButton1.BorderRadius = 0
        Me.BunifuFlatButton1.ButtonText = "Create acount"
        Me.BunifuFlatButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BunifuFlatButton1.DisabledColor = System.Drawing.Color.Gray
        Me.BunifuFlatButton1.Iconcolor = System.Drawing.Color.Transparent
        Me.BunifuFlatButton1.Iconimage = CType(resources.GetObject("BunifuFlatButton1.Iconimage"), System.Drawing.Image)
        Me.BunifuFlatButton1.Iconimage_right = Nothing
        Me.BunifuFlatButton1.Iconimage_right_Selected = Nothing
        Me.BunifuFlatButton1.Iconimage_Selected = Nothing
        Me.BunifuFlatButton1.IconMarginLeft = 0
        Me.BunifuFlatButton1.IconMarginRight = 0
        Me.BunifuFlatButton1.IconRightVisible = False
        Me.BunifuFlatButton1.IconRightZoom = 0R
        Me.BunifuFlatButton1.IconVisible = False
        Me.BunifuFlatButton1.IconZoom = 90.0R
        Me.BunifuFlatButton1.IsTab = False
        Me.BunifuFlatButton1.Location = New System.Drawing.Point(1498, 849)
        Me.BunifuFlatButton1.Margin = New System.Windows.Forms.Padding(6)
        Me.BunifuFlatButton1.Name = "BunifuFlatButton1"
        Me.BunifuFlatButton1.Normalcolor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(87, Byte), Integer))
        Me.BunifuFlatButton1.OnHovercolor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(129, Byte), Integer), CType(CType(77, Byte), Integer))
        Me.BunifuFlatButton1.OnHoverTextColor = System.Drawing.Color.White
        Me.BunifuFlatButton1.selected = False
        Me.BunifuFlatButton1.Size = New System.Drawing.Size(262, 67)
        Me.BunifuFlatButton1.TabIndex = 48
        Me.BunifuFlatButton1.Text = "Create acount"
        Me.BunifuFlatButton1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.BunifuFlatButton1.Textcolor = System.Drawing.Color.White
        Me.BunifuFlatButton1.TextFont = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        '
        'Label61
        '
        Me.Label61.Font = New System.Drawing.Font("Century Gothic", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label61.ForeColor = System.Drawing.SystemColors.Highlight
        Me.Label61.Location = New System.Drawing.Point(3, 5)
        Me.Label61.Name = "Label61"
        Me.Label61.Size = New System.Drawing.Size(588, 38)
        Me.Label61.TabIndex = 23
        Me.Label61.Text = "Account management"
        Me.Label61.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'groupaccountlist
        '
        Me.groupaccountlist.Controls.Add(Me.Label60)
        Me.groupaccountlist.Controls.Add(Me.dvsystemaccounts)
        Me.groupaccountlist.Controls.Add(Me.deleteacctbtn)
        Me.groupaccountlist.Controls.Add(Me.Refreshrecbtn)
        Me.groupaccountlist.Location = New System.Drawing.Point(15, 59)
        Me.groupaccountlist.Name = "groupaccountlist"
        Me.groupaccountlist.Size = New System.Drawing.Size(621, 497)
        Me.groupaccountlist.TabIndex = 71
        Me.groupaccountlist.TabStop = False
        '
        'Label60
        '
        Me.Label60.Font = New System.Drawing.Font("Century Gothic", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label60.ForeColor = System.Drawing.SystemColors.Highlight
        Me.Label60.Location = New System.Drawing.Point(7, 15)
        Me.Label60.Name = "Label60"
        Me.Label60.Size = New System.Drawing.Size(606, 38)
        Me.Label60.TabIndex = 70
        Me.Label60.Text = "System account list"
        Me.Label60.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'dvsystemaccounts
        '
        Me.dvsystemaccounts.AllowUserToAddRows = False
        Me.dvsystemaccounts.AllowUserToDeleteRows = False
        Me.dvsystemaccounts.BackgroundColor = System.Drawing.Color.White
        Me.dvsystemaccounts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dvsystemaccounts.GridColor = System.Drawing.Color.DeepSkyBlue
        Me.dvsystemaccounts.Location = New System.Drawing.Point(7, 76)
        Me.dvsystemaccounts.Name = "dvsystemaccounts"
        Me.dvsystemaccounts.ReadOnly = True
        DataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle12.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle12.SelectionBackColor = System.Drawing.Color.DeepSkyBlue
        DataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dvsystemaccounts.RowHeadersDefaultCellStyle = DataGridViewCellStyle12
        Me.dvsystemaccounts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dvsystemaccounts.Size = New System.Drawing.Size(606, 335)
        Me.dvsystemaccounts.TabIndex = 68
        '
        'deleteacctbtn
        '
        Me.deleteacctbtn.Location = New System.Drawing.Point(403, 418)
        Me.deleteacctbtn.Name = "deleteacctbtn"
        Me.deleteacctbtn.Size = New System.Drawing.Size(200, 47)
        Me.deleteacctbtn.TabIndex = 69
        Me.deleteacctbtn.Text = "Delete account"
        Me.deleteacctbtn.UseVisualStyleBackColor = True
        '
        'Refreshrecbtn
        '
        Me.Refreshrecbtn.Location = New System.Drawing.Point(184, 418)
        Me.Refreshrecbtn.Name = "Refreshrecbtn"
        Me.Refreshrecbtn.Size = New System.Drawing.Size(200, 47)
        Me.Refreshrecbtn.TabIndex = 65
        Me.Refreshrecbtn.Text = "Refresh record"
        Me.Refreshrecbtn.UseVisualStyleBackColor = True
        '
        'groupcreateaccount
        '
        Me.groupcreateaccount.Controls.Add(Me.createnewacctbtn)
        Me.groupcreateaccount.Controls.Add(Me.Label56)
        Me.groupcreateaccount.Controls.Add(Me.newacctaccesslevel)
        Me.groupcreateaccount.Controls.Add(Me.Label57)
        Me.groupcreateaccount.Controls.Add(Me.Label52)
        Me.groupcreateaccount.Controls.Add(Me.newacctfullname)
        Me.groupcreateaccount.Controls.Add(Me.newacctpassword2)
        Me.groupcreateaccount.Controls.Add(Me.Label46)
        Me.groupcreateaccount.Controls.Add(Me.Label49)
        Me.groupcreateaccount.Controls.Add(Me.newacctaddress)
        Me.groupcreateaccount.Controls.Add(Me.newacctpassword1)
        Me.groupcreateaccount.Controls.Add(Me.Label47)
        Me.groupcreateaccount.Controls.Add(Me.Label50)
        Me.groupcreateaccount.Controls.Add(Me.newaccttinnumb)
        Me.groupcreateaccount.Controls.Add(Me.newacctusername)
        Me.groupcreateaccount.Controls.Add(Me.Label48)
        Me.groupcreateaccount.Controls.Add(Me.Label51)
        Me.groupcreateaccount.Controls.Add(Me.newacctbday)
        Me.groupcreateaccount.Location = New System.Drawing.Point(674, 59)
        Me.groupcreateaccount.Name = "groupcreateaccount"
        Me.groupcreateaccount.Size = New System.Drawing.Size(476, 497)
        Me.groupcreateaccount.TabIndex = 72
        Me.groupcreateaccount.TabStop = False
        '
        'Label56
        '
        Me.Label56.AutoSize = True
        Me.Label56.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label56.Location = New System.Drawing.Point(88, 72)
        Me.Label56.Name = "Label56"
        Me.Label56.Size = New System.Drawing.Size(78, 17)
        Me.Label56.TabIndex = 31
        Me.Label56.Text = "Full name :"
        '
        'Label33
        '
        Me.Label33.AutoSize = True
        Me.Label33.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label33.Location = New System.Drawing.Point(336, 26)
        Me.Label33.Name = "Label33"
        Me.Label33.Size = New System.Drawing.Size(48, 17)
        Me.Label33.TabIndex = 27
        Me.Label33.Text = "From :"
        '
        'totalprice
        '
        Me.totalprice.BackColor = System.Drawing.Color.DodgerBlue
        Me.totalprice.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.totalprice.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.totalprice.ForeColor = System.Drawing.Color.White
        Me.totalprice.Location = New System.Drawing.Point(168, 280)
        Me.totalprice.Name = "totalprice"
        Me.totalprice.ReadOnly = True
        Me.totalprice.Size = New System.Drawing.Size(59, 20)
        Me.totalprice.TabIndex = 17
        Me.totalprice.Text = "0"
        Me.totalprice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'totaltime
        '
        Me.totaltime.BackColor = System.Drawing.Color.DodgerBlue
        Me.totaltime.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.totaltime.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.totaltime.ForeColor = System.Drawing.Color.White
        Me.totaltime.Location = New System.Drawing.Point(168, 312)
        Me.totaltime.Name = "totaltime"
        Me.totaltime.ReadOnly = True
        Me.totaltime.Size = New System.Drawing.Size(59, 20)
        Me.totaltime.TabIndex = 16
        Me.totaltime.Text = "0"
        Me.totaltime.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label6
        '
        Me.Label6.Font = New System.Drawing.Font("Century Gothic", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(18, 306)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(142, 27)
        Me.Label6.TabIndex = 15
        Me.Label6.Text = "Total time :"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label7
        '
        Me.Label7.Font = New System.Drawing.Font("Century Gothic", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(18, 275)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(142, 27)
        Me.Label7.TabIndex = 14
        Me.Label7.Text = "Total price :"
        Me.Label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'unitprice
        '
        Me.unitprice.BackColor = System.Drawing.Color.DodgerBlue
        Me.unitprice.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.unitprice.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.unitprice.ForeColor = System.Drawing.Color.White
        Me.unitprice.Location = New System.Drawing.Point(167, 187)
        Me.unitprice.Name = "unitprice"
        Me.unitprice.ReadOnly = True
        Me.unitprice.Size = New System.Drawing.Size(59, 20)
        Me.unitprice.TabIndex = 13
        Me.unitprice.Text = "0"
        Me.unitprice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'equivalenttime
        '
        Me.equivalenttime.BackColor = System.Drawing.Color.DodgerBlue
        Me.equivalenttime.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.equivalenttime.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.equivalenttime.ForeColor = System.Drawing.Color.White
        Me.equivalenttime.Location = New System.Drawing.Point(167, 218)
        Me.equivalenttime.Name = "equivalenttime"
        Me.equivalenttime.ReadOnly = True
        Me.equivalenttime.Size = New System.Drawing.Size(59, 20)
        Me.equivalenttime.TabIndex = 12
        Me.equivalenttime.Text = "0"
        Me.equivalenttime.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label5
        '
        Me.Label5.Font = New System.Drawing.Font("Century Gothic", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(27, 213)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(136, 27)
        Me.Label5.TabIndex = 11
        Me.Label5.Text = "Equivalent time :"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label4
        '
        Me.Label4.Font = New System.Drawing.Font("Century Gothic", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(76, 182)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(91, 27)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Unit price :"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'loadquantity
        '
        Me.loadquantity.BackColor = System.Drawing.Color.DodgerBlue
        Me.loadquantity.Font = New System.Drawing.Font("Century Gothic", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.loadquantity.Location = New System.Drawing.Point(107, 88)
        Me.loadquantity.MaxLength = 3
        Me.loadquantity.Name = "loadquantity"
        Me.loadquantity.Size = New System.Drawing.Size(174, 33)
        Me.loadquantity.TabIndex = 5
        Me.loadquantity.Text = "1"
        Me.loadquantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Century Gothic", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(22, 94)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(79, 20)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Quantity :"
        '
        'promoselector
        '
        Me.promoselector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.promoselector.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.promoselector.FormattingEnabled = True
        Me.promoselector.Items.AddRange(New Object() {"Regular 15"})
        Me.promoselector.Location = New System.Drawing.Point(28, 53)
        Me.promoselector.Name = "promoselector"
        Me.promoselector.Size = New System.Drawing.Size(252, 29)
        Me.promoselector.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.DodgerBlue
        Me.Label1.Font = New System.Drawing.Font("Century Gothic", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.OrangeRed
        Me.Label1.Location = New System.Drawing.Point(5, 2)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(294, 45)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Load station"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'header
        '
        Me.header.BackColor = System.Drawing.Color.DodgerBlue
        Me.header.Controls.Add(Me.PictureBox1)
        Me.header.Controls.Add(Me.minimizedbtn)
        Me.header.Controls.Add(Me.closebtn)
        Me.header.Dock = System.Windows.Forms.DockStyle.Top
        Me.header.Location = New System.Drawing.Point(0, 0)
        Me.header.Name = "header"
        Me.header.Size = New System.Drawing.Size(1366, 48)
        Me.header.TabIndex = 5
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(-9, -2)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(282, 48)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 2
        Me.PictureBox1.TabStop = False
        '
        'minimizedbtn
        '
        Me.minimizedbtn.BackColor = System.Drawing.Color.DodgerBlue
        Me.minimizedbtn.color = System.Drawing.Color.DodgerBlue
        Me.minimizedbtn.colorActive = System.Drawing.Color.OrangeRed
        Me.minimizedbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.minimizedbtn.Font = New System.Drawing.Font("Century Gothic", 15.75!)
        Me.minimizedbtn.ForeColor = System.Drawing.Color.White
        Me.minimizedbtn.Image = CType(resources.GetObject("minimizedbtn.Image"), System.Drawing.Image)
        Me.minimizedbtn.ImagePosition = 16
        Me.minimizedbtn.ImageZoom = 50
        Me.minimizedbtn.LabelPosition = 0
        Me.minimizedbtn.LabelText = ""
        Me.minimizedbtn.Location = New System.Drawing.Point(1260, 0)
        Me.minimizedbtn.Margin = New System.Windows.Forms.Padding(6)
        Me.minimizedbtn.Name = "minimizedbtn"
        Me.minimizedbtn.Size = New System.Drawing.Size(50, 50)
        Me.minimizedbtn.TabIndex = 2
        '
        'closebtn
        '
        Me.closebtn.BackColor = System.Drawing.Color.DodgerBlue
        Me.closebtn.color = System.Drawing.Color.DodgerBlue
        Me.closebtn.colorActive = System.Drawing.Color.OrangeRed
        Me.closebtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.closebtn.Font = New System.Drawing.Font("Century Gothic", 15.75!)
        Me.closebtn.ForeColor = System.Drawing.Color.White
        Me.closebtn.Image = CType(resources.GetObject("closebtn.Image"), System.Drawing.Image)
        Me.closebtn.ImagePosition = 16
        Me.closebtn.ImageZoom = 50
        Me.closebtn.LabelPosition = 0
        Me.closebtn.LabelText = ""
        Me.closebtn.Location = New System.Drawing.Point(1316, 0)
        Me.closebtn.Margin = New System.Windows.Forms.Padding(6)
        Me.closebtn.Name = "closebtn"
        Me.closebtn.Size = New System.Drawing.Size(50, 50)
        Me.closebtn.TabIndex = 1
        '
        'accountmngtpanel
        '
        Me.accountmngtpanel.BackColor = System.Drawing.SystemColors.Control
        Me.accountmngtpanel.Controls.Add(Me.TabControl2)
        Me.accountmngtpanel.Location = New System.Drawing.Point(155, 48)
        Me.accountmngtpanel.Name = "accountmngtpanel"
        Me.accountmngtpanel.Size = New System.Drawing.Size(1211, 691)
        Me.accountmngtpanel.TabIndex = 7
        '
        'TabControl2
        '
        Me.TabControl2.Controls.Add(Me.TabPage3)
        Me.TabControl2.Controls.Add(Me.TabPage1)
        Me.TabControl2.Controls.Add(Me.TabPage2)
        Me.TabControl2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl2.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControl2.Location = New System.Drawing.Point(0, 0)
        Me.TabControl2.Name = "TabControl2"
        Me.TabControl2.SelectedIndex = 0
        Me.TabControl2.Size = New System.Drawing.Size(1211, 691)
        Me.TabControl2.TabIndex = 44
        '
        'TabPage3
        '
        Me.TabPage3.Controls.Add(Me.manageacctpanel)
        Me.TabPage3.Location = New System.Drawing.Point(4, 28)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage3.Size = New System.Drawing.Size(1203, 659)
        Me.TabPage3.TabIndex = 2
        Me.TabPage3.Text = "Manage"
        Me.TabPage3.UseVisualStyleBackColor = True
        '
        'manageacctpanel
        '
        Me.manageacctpanel.BackColor = System.Drawing.Color.White
        Me.manageacctpanel.Controls.Add(Me.PictureBox2)
        Me.manageacctpanel.Controls.Add(Me.searchbtn)
        Me.manageacctpanel.Controls.Add(Me.Panel1)
        Me.manageacctpanel.Controls.Add(Me.refreshlist)
        Me.manageacctpanel.Controls.Add(Me.searchtoselector)
        Me.manageacctpanel.Controls.Add(Me.Label17)
        Me.manageacctpanel.Controls.Add(Me.Panel2)
        Me.manageacctpanel.Controls.Add(Me.searchtxt)
        Me.manageacctpanel.Controls.Add(Me.DateTimePicker1)
        Me.manageacctpanel.Controls.Add(Me.activationselector)
        Me.manageacctpanel.Controls.Add(Me.statusselector)
        Me.manageacctpanel.Controls.Add(Me.BunifuSeparator4)
        Me.manageacctpanel.Controls.Add(Me.displaypassword)
        Me.manageacctpanel.Dock = System.Windows.Forms.DockStyle.Left
        Me.manageacctpanel.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.manageacctpanel.Location = New System.Drawing.Point(3, 3)
        Me.manageacctpanel.Name = "manageacctpanel"
        Me.manageacctpanel.Size = New System.Drawing.Size(1197, 653)
        Me.manageacctpanel.TabIndex = 16
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), System.Drawing.Image)
        Me.PictureBox2.Location = New System.Drawing.Point(968, 30)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(121, 86)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox2.TabIndex = 75
        Me.PictureBox2.TabStop = False
        '
        'searchbtn
        '
        Me.searchbtn.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.searchbtn.Location = New System.Drawing.Point(564, 84)
        Me.searchbtn.Name = "searchbtn"
        Me.searchbtn.Size = New System.Drawing.Size(140, 30)
        Me.searchbtn.TabIndex = 73
        Me.searchbtn.Text = "Search"
        Me.searchbtn.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.Window
        Me.Panel1.Controls.Add(Me.TextBox5)
        Me.Panel1.Controls.Add(Me.TextBox4)
        Me.Panel1.Controls.Add(Me.TextBox3)
        Me.Panel1.Controls.Add(Me.TextBox2)
        Me.Panel1.Controls.Add(Me.equivpoints)
        Me.Panel1.Controls.Add(Me.totalprice)
        Me.Panel1.Controls.Add(Me.totaltime)
        Me.Panel1.Controls.Add(Me.equivalenttime)
        Me.Panel1.Controls.Add(Me.TextBox9)
        Me.Panel1.Controls.Add(Me.TextBox10)
        Me.Panel1.Controls.Add(Me.TextBox8)
        Me.Panel1.Controls.Add(Me.TextBox7)
        Me.Panel1.Controls.Add(Me.TextBox1)
        Me.Panel1.Controls.Add(Me.unitprice)
        Me.Panel1.Controls.Add(Me.TextBox6)
        Me.Panel1.Controls.Add(Me.loaddownbtn)
        Me.Panel1.Controls.Add(Me.loadupbtn)
        Me.Panel1.Controls.Add(Me.Label107)
        Me.Panel1.Controls.Add(Me.Label97)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.Label7)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.loadquantity)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.promoselector)
        Me.Panel1.Controls.Add(Me.Label106)
        Me.Panel1.Location = New System.Drawing.Point(888, 119)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(304, 531)
        Me.Panel1.TabIndex = 2
        '
        'loaddownbtn
        '
        Me.loaddownbtn.Activecolor = System.Drawing.Color.OrangeRed
        Me.loaddownbtn.BackColor = System.Drawing.Color.OrangeRed
        Me.loaddownbtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.loaddownbtn.BorderRadius = 0
        Me.loaddownbtn.ButtonText = "Load down"
        Me.loaddownbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.loaddownbtn.DisabledColor = System.Drawing.Color.Gray
        Me.loaddownbtn.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.loaddownbtn.ForeColor = System.Drawing.Color.Black
        Me.loaddownbtn.Iconcolor = System.Drawing.Color.Transparent
        Me.loaddownbtn.Iconimage = Nothing
        Me.loaddownbtn.Iconimage_right = Nothing
        Me.loaddownbtn.Iconimage_right_Selected = Nothing
        Me.loaddownbtn.Iconimage_Selected = Nothing
        Me.loaddownbtn.IconMarginLeft = 0
        Me.loaddownbtn.IconMarginRight = 0
        Me.loaddownbtn.IconRightVisible = False
        Me.loaddownbtn.IconRightZoom = 0R
        Me.loaddownbtn.IconVisible = False
        Me.loaddownbtn.IconZoom = 90.0R
        Me.loaddownbtn.IsTab = False
        Me.loaddownbtn.Location = New System.Drawing.Point(12, 431)
        Me.loaddownbtn.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.loaddownbtn.Name = "loaddownbtn"
        Me.loaddownbtn.Normalcolor = System.Drawing.Color.OrangeRed
        Me.loaddownbtn.OnHovercolor = System.Drawing.Color.SkyBlue
        Me.loaddownbtn.OnHoverTextColor = System.Drawing.Color.White
        Me.loaddownbtn.selected = False
        Me.loaddownbtn.Size = New System.Drawing.Size(272, 78)
        Me.loaddownbtn.TabIndex = 178
        Me.loaddownbtn.Text = "Load down"
        Me.loaddownbtn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.loaddownbtn.Textcolor = System.Drawing.Color.White
        Me.loaddownbtn.TextFont = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        '
        'loadupbtn
        '
        Me.loadupbtn.Activecolor = System.Drawing.Color.OrangeRed
        Me.loadupbtn.BackColor = System.Drawing.Color.OrangeRed
        Me.loadupbtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.loadupbtn.BorderRadius = 0
        Me.loadupbtn.ButtonText = "Load up"
        Me.loadupbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.loadupbtn.DisabledColor = System.Drawing.Color.Gray
        Me.loadupbtn.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.loadupbtn.ForeColor = System.Drawing.Color.Black
        Me.loadupbtn.Iconcolor = System.Drawing.Color.Transparent
        Me.loadupbtn.Iconimage = Nothing
        Me.loadupbtn.Iconimage_right = Nothing
        Me.loadupbtn.Iconimage_right_Selected = Nothing
        Me.loadupbtn.Iconimage_Selected = Nothing
        Me.loadupbtn.IconMarginLeft = 0
        Me.loadupbtn.IconMarginRight = 0
        Me.loadupbtn.IconRightVisible = False
        Me.loadupbtn.IconRightZoom = 0R
        Me.loadupbtn.IconVisible = False
        Me.loadupbtn.IconZoom = 90.0R
        Me.loadupbtn.IsTab = False
        Me.loadupbtn.Location = New System.Drawing.Point(12, 349)
        Me.loadupbtn.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.loadupbtn.Name = "loadupbtn"
        Me.loadupbtn.Normalcolor = System.Drawing.Color.OrangeRed
        Me.loadupbtn.OnHovercolor = System.Drawing.Color.SkyBlue
        Me.loadupbtn.OnHoverTextColor = System.Drawing.Color.White
        Me.loadupbtn.selected = False
        Me.loadupbtn.Size = New System.Drawing.Size(272, 78)
        Me.loadupbtn.TabIndex = 177
        Me.loadupbtn.Text = "Load up"
        Me.loadupbtn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.loadupbtn.Textcolor = System.Drawing.Color.White
        Me.loadupbtn.TextFont = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        '
        'TextBox4
        '
        Me.TextBox4.BackColor = System.Drawing.Color.DodgerBlue
        Me.TextBox4.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TextBox4.Font = New System.Drawing.Font("Century Gothic", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox4.ForeColor = System.Drawing.Color.White
        Me.TextBox4.Location = New System.Drawing.Point(231, 311)
        Me.TextBox4.Name = "TextBox4"
        Me.TextBox4.ReadOnly = True
        Me.TextBox4.Size = New System.Drawing.Size(39, 19)
        Me.TextBox4.TabIndex = 25
        Me.TextBox4.Text = "mins."
        '
        'TextBox3
        '
        Me.TextBox3.BackColor = System.Drawing.Color.DodgerBlue
        Me.TextBox3.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TextBox3.Font = New System.Drawing.Font("Century Gothic", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox3.ForeColor = System.Drawing.Color.White
        Me.TextBox3.Location = New System.Drawing.Point(230, 218)
        Me.TextBox3.Name = "TextBox3"
        Me.TextBox3.ReadOnly = True
        Me.TextBox3.Size = New System.Drawing.Size(39, 19)
        Me.TextBox3.TabIndex = 24
        Me.TextBox3.Text = "mins."
        '
        'TextBox2
        '
        Me.TextBox2.BackColor = System.Drawing.Color.DodgerBlue
        Me.TextBox2.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TextBox2.Font = New System.Drawing.Font("Century Gothic", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox2.ForeColor = System.Drawing.Color.White
        Me.TextBox2.Location = New System.Drawing.Point(231, 281)
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.ReadOnly = True
        Me.TextBox2.Size = New System.Drawing.Size(39, 19)
        Me.TextBox2.TabIndex = 23
        Me.TextBox2.Text = "Php."
        '
        'TextBox1
        '
        Me.TextBox1.BackColor = System.Drawing.Color.DodgerBlue
        Me.TextBox1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TextBox1.Font = New System.Drawing.Font("Century Gothic", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox1.ForeColor = System.Drawing.Color.White
        Me.TextBox1.Location = New System.Drawing.Point(234, 188)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.ReadOnly = True
        Me.TextBox1.Size = New System.Drawing.Size(36, 19)
        Me.TextBox1.TabIndex = 22
        Me.TextBox1.Text = "Php."
        '
        'Label107
        '
        Me.Label107.Font = New System.Drawing.Font("Century Gothic", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label107.ForeColor = System.Drawing.Color.White
        Me.Label107.Location = New System.Drawing.Point(21, 143)
        Me.Label107.Name = "Label107"
        Me.Label107.Size = New System.Drawing.Size(257, 21)
        Me.Label107.TabIndex = 21
        Me.Label107.Text = "Load details"
        Me.Label107.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'equivpoints
        '
        Me.equivpoints.BackColor = System.Drawing.Color.DodgerBlue
        Me.equivpoints.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.equivpoints.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.equivpoints.ForeColor = System.Drawing.Color.White
        Me.equivpoints.Location = New System.Drawing.Point(167, 249)
        Me.equivpoints.Name = "equivpoints"
        Me.equivpoints.ReadOnly = True
        Me.equivpoints.Size = New System.Drawing.Size(59, 20)
        Me.equivpoints.TabIndex = 19
        Me.equivpoints.Text = "0"
        Me.equivpoints.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label97
        '
        Me.Label97.Font = New System.Drawing.Font("Century Gothic", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label97.Location = New System.Drawing.Point(21, 244)
        Me.Label97.Name = "Label97"
        Me.Label97.Size = New System.Drawing.Size(142, 27)
        Me.Label97.TabIndex = 18
        Me.Label97.Text = "Equivalent points :"
        Me.Label97.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label106
        '
        Me.Label106.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label106.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label106.Location = New System.Drawing.Point(7, 128)
        Me.Label106.Name = "Label106"
        Me.Label106.Size = New System.Drawing.Size(282, 385)
        Me.Label106.TabIndex = 20
        '
        'refreshlist
        '
        Me.refreshlist.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.refreshlist.Location = New System.Drawing.Point(706, 84)
        Me.refreshlist.Name = "refreshlist"
        Me.refreshlist.Size = New System.Drawing.Size(139, 30)
        Me.refreshlist.TabIndex = 72
        Me.refreshlist.Text = "View all accounts"
        Me.refreshlist.UseVisualStyleBackColor = True
        '
        'searchtoselector
        '
        Me.searchtoselector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.searchtoselector.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.searchtoselector.FormattingEnabled = True
        Me.searchtoselector.Items.AddRange(New Object() {"Username", "Status", "First name", "Last name", "Date created", "Activation"})
        Me.searchtoselector.Location = New System.Drawing.Point(27, 87)
        Me.searchtoselector.Name = "searchtoselector"
        Me.searchtoselector.Size = New System.Drawing.Size(173, 25)
        Me.searchtoselector.TabIndex = 23
        '
        'Label17
        '
        Me.Label17.Font = New System.Drawing.Font("Century Gothic", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.ForeColor = System.Drawing.SystemColors.Highlight
        Me.Label17.Location = New System.Drawing.Point(3, 3)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(588, 38)
        Me.Label17.TabIndex = 22
        Me.Label17.Text = "Client Account management system"
        Me.Label17.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.White
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        'Me.Panel2.Controls.Add(Me.Label37)
        'Me.Panel2.Controls.Add(Me.Label35)
        'Me.Panel2.Controls.Add(Me.Label2)
        'Me.Panel2.Controls.Add(Me.showinboxbtn)
        'Me.Panel2.Controls.Add(Me.deleteaccountbtn)
        'Me.Panel2.Controls.Add(Me.resetpassaccountbtn)
        'Me.Panel2.Controls.Add(Me.AxWinsock33)
        'Me.Panel2.Controls.Add(Me.AxWinsock34)
        'Me.Panel2.Controls.Add(Me.AxWinsock35)
        'Me.Panel2.Controls.Add(Me.AxWinsock36)
        'Me.Panel2.Controls.Add(Me.AxWinsock37)
        'Me.Panel2.Controls.Add(Me.AxWinsock38)
        'Me.Panel2.Controls.Add(Me.AxWinsock39)
        'Me.Panel2.Controls.Add(Me.AxWinsock40)
        'Me.Panel2.Controls.Add(Me.AxWinsock17)
        'Me.Panel2.Controls.Add(Me.AxWinsock18)
        'Me.Panel2.Controls.Add(Me.AxWinsock19)
        'Me.Panel2.Controls.Add(Me.AxWinsock20)
        'Me.Panel2.Controls.Add(Me.AxWinsock21)
        'Me.Panel2.Controls.Add(Me.AxWinsock22)
        'Me.Panel2.Controls.Add(Me.AxWinsock23)
        'Me.Panel2.Controls.Add(Me.AxWinsock24)
        'Me.Panel2.Controls.Add(Me.AxWinsock25)
        'Me.Panel2.Controls.Add(Me.AxWinsock26)
        'Me.Panel2.Controls.Add(Me.AxWinsock27)
        'Me.Panel2.Controls.Add(Me.AxWinsock28)
        'Me.Panel2.Controls.Add(Me.AxWinsock29)
        'Me.Panel2.Controls.Add(Me.AxWinsock30)
        'Me.Panel2.Controls.Add(Me.AxWinsock31)
        'Me.Panel2.Controls.Add(Me.AxWinsock32)
        'Me.Panel2.Controls.Add(Me.AxWinsock9)
        'Me.Panel2.Controls.Add(Me.AxWinsock10)
        'Me.Panel2.Controls.Add(Me.AxWinsock11)
        'Me.Panel2.Controls.Add(Me.AxWinsock12)
        'Me.Panel2.Controls.Add(Me.AxWinsock13)
        'Me.Panel2.Controls.Add(Me.AxWinsock14)
        'Me.Panel2.Controls.Add(Me.AxWinsock15)
        'Me.Panel2.Controls.Add(Me.AxWinsock16)
        'Me.Panel2.Controls.Add(Me.AxWinsock5)
        'Me.Panel2.Controls.Add(Me.AxWinsock6)
        'Me.Panel2.Controls.Add(Me.AxWinsock7)
        'Me.Panel2.Controls.Add(Me.AxWinsock8)
        'Me.Panel2.Controls.Add(Me.AxWinsock3)
        'Me.Panel2.Controls.Add(Me.AxWinsock4)
        'Me.Panel2.Controls.Add(Me.AxWinsock2)
        'Me.Panel2.Controls.Add(Me.AxWinsock1)
        Me.Panel2.Controls.Add(Me.recordcount)
        Me.Panel2.Controls.Add(Me.dvinbox)
        Me.Panel2.Controls.Add(Me.displayid)
        Me.Panel2.Controls.Add(Me.Label108)
        Me.Panel2.Controls.Add(Me.activationswitch)
        Me.Panel2.Controls.Add(Me.Label16)
        Me.Panel2.Controls.Add(Me.Label15)
        Me.Panel2.Controls.Add(Me.displaydatecreated)
        Me.Panel2.Controls.Add(Me.Label14)
        Me.Panel2.Controls.Add(Me.statusswitch)
        Me.Panel2.Controls.Add(Me.Label13)
        Me.Panel2.Controls.Add(Me.Label12)
        Me.Panel2.Controls.Add(Me.displaypoints)
        Me.Panel2.Controls.Add(Me.Label11)
        Me.Panel2.Controls.Add(Me.displayload)
        Me.Panel2.Controls.Add(Me.Label10)
        Me.Panel2.Controls.Add(Me.displayfullname)
        Me.Panel2.Controls.Add(Me.Label9)
        Me.Panel2.Controls.Add(Me.displayusername)
        Me.Panel2.Controls.Add(Me.Label8)
        Me.Panel2.Controls.Add(Me.tagme)
        Me.Panel2.Controls.Add(Me.BunifuSeparator5)
        Me.Panel2.Controls.Add(Me.BunifuSeparator6)
        Me.Panel2.Location = New System.Drawing.Point(17, 118)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(841, 495)
        Me.Panel2.TabIndex = 3
        '
        'Label37
        '
        Me.Label37.Location = New System.Drawing.Point(652, 121)
        Me.Label37.Name = "Label37"
        Me.Label37.Size = New System.Drawing.Size(124, 20)
        Me.Label37.TabIndex = 127
        Me.Label37.Text = "Inbox"
        Me.Label37.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label35
        '
        Me.Label35.Location = New System.Drawing.Point(652, 77)
        Me.Label35.Name = "Label35"
        Me.Label35.Size = New System.Drawing.Size(124, 20)
        Me.Label35.TabIndex = 126
        Me.Label35.Text = "Delete Account"
        Me.Label35.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label2
        '
        Me.Label2.Location = New System.Drawing.Point(652, 29)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(124, 20)
        Me.Label2.TabIndex = 125
        Me.Label2.Text = "Reset password"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'showinboxbtn
        '
        Me.showinboxbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.showinboxbtn.Image = CType(resources.GetObject("showinboxbtn.Image"), System.Drawing.Image)
        Me.showinboxbtn.Location = New System.Drawing.Point(782, 96)
        Me.showinboxbtn.Name = "showinboxbtn"
        Me.showinboxbtn.Size = New System.Drawing.Size(45, 45)
        Me.showinboxbtn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.showinboxbtn.TabIndex = 124
        Me.showinboxbtn.TabStop = False
        '
        'deleteaccountbtn
        '
        Me.deleteaccountbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.deleteaccountbtn.Image = CType(resources.GetObject("deleteaccountbtn.Image"), System.Drawing.Image)
        Me.deleteaccountbtn.Location = New System.Drawing.Point(782, 50)
        Me.deleteaccountbtn.Name = "deleteaccountbtn"
        Me.deleteaccountbtn.Size = New System.Drawing.Size(45, 45)
        Me.deleteaccountbtn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.deleteaccountbtn.TabIndex = 123
        Me.deleteaccountbtn.TabStop = False
        '
        'resetpassaccountbtn
        '
        Me.resetpassaccountbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.resetpassaccountbtn.Image = CType(resources.GetObject("resetpassaccountbtn.Image"), System.Drawing.Image)
        Me.resetpassaccountbtn.Location = New System.Drawing.Point(782, 9)
        Me.resetpassaccountbtn.Name = "resetpassaccountbtn"
        Me.resetpassaccountbtn.Size = New System.Drawing.Size(45, 40)
        Me.resetpassaccountbtn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.resetpassaccountbtn.TabIndex = 76
        Me.resetpassaccountbtn.TabStop = False
        '
        'AxWinsock33
        '
        'Me.AxWinsock33.Enabled = True
        'Me.AxWinsock33.Location = New System.Drawing.Point(495, 234)
        'Me.AxWinsock33.Name = "AxWinsock33"
        'Me.AxWinsock33.OcxState = CType(resources.GetObject("AxWinsock33.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock33.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock33.TabIndex = 119
        ''
        ''AxWinsock34
        ''
        'Me.AxWinsock34.Enabled = True
        'Me.AxWinsock34.Location = New System.Drawing.Point(461, 234)
        'Me.AxWinsock34.Name = "AxWinsock34"
        'Me.AxWinsock34.OcxState = CType(resources.GetObject("AxWinsock34.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock34.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock34.TabIndex = 118
        ''
        ''AxWinsock35
        ''
        'Me.AxWinsock35.Enabled = True
        'Me.AxWinsock35.Location = New System.Drawing.Point(421, 234)
        'Me.AxWinsock35.Name = "AxWinsock35"
        'Me.AxWinsock35.OcxState = CType(resources.GetObject("AxWinsock35.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock35.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock35.TabIndex = 117
        ''
        ''AxWinsock36
        ''
        'Me.AxWinsock36.Enabled = True
        'Me.AxWinsock36.Location = New System.Drawing.Point(387, 234)
        'Me.AxWinsock36.Name = "AxWinsock36"
        'Me.AxWinsock36.OcxState = CType(resources.GetObject("AxWinsock36.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock36.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock36.TabIndex = 116
        ''
        ''AxWinsock37
        ''
        'Me.AxWinsock37.Enabled = True
        'Me.AxWinsock37.Location = New System.Drawing.Point(350, 234)
        'Me.AxWinsock37.Name = "AxWinsock37"
        'Me.AxWinsock37.OcxState = CType(resources.GetObject("AxWinsock37.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock37.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock37.TabIndex = 115
        ''
        ''AxWinsock38
        ''
        'Me.AxWinsock38.Enabled = True
        'Me.AxWinsock38.Location = New System.Drawing.Point(316, 234)
        'Me.AxWinsock38.Name = "AxWinsock38"
        'Me.AxWinsock38.OcxState = CType(resources.GetObject("AxWinsock38.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock38.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock38.TabIndex = 114
        ''
        ''AxWinsock39
        ''
        'Me.AxWinsock39.Enabled = True
        'Me.AxWinsock39.Location = New System.Drawing.Point(275, 234)
        'Me.AxWinsock39.Name = "AxWinsock39"
        'Me.AxWinsock39.OcxState = CType(resources.GetObject("AxWinsock39.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock39.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock39.TabIndex = 113
        ''
        ''AxWinsock40
        ''
        'Me.AxWinsock40.Enabled = True
        'Me.AxWinsock40.Location = New System.Drawing.Point(241, 234)
        'Me.AxWinsock40.Name = "AxWinsock40"
        'Me.AxWinsock40.OcxState = CType(resources.GetObject("AxWinsock40.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock40.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock40.TabIndex = 112
        ''
        ''AxWinsock17
        ''
        'Me.AxWinsock17.Enabled = True
        'Me.AxWinsock17.Location = New System.Drawing.Point(566, 200)
        'Me.AxWinsock17.Name = "AxWinsock17"
        'Me.AxWinsock17.OcxState = CType(resources.GetObject("AxWinsock17.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock17.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock17.TabIndex = 105
        ''
        ''AxWinsock18
        ''
        'Me.AxWinsock18.Enabled = True
        'Me.AxWinsock18.Location = New System.Drawing.Point(532, 200)
        'Me.AxWinsock18.Name = "AxWinsock18"
        'Me.AxWinsock18.OcxState = CType(resources.GetObject("AxWinsock18.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock18.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock18.TabIndex = 104
        ''
        ''AxWinsock19
        ''
        'Me.AxWinsock19.Enabled = True
        'Me.AxWinsock19.Location = New System.Drawing.Point(495, 200)
        'Me.AxWinsock19.Name = "AxWinsock19"
        'Me.AxWinsock19.OcxState = CType(resources.GetObject("AxWinsock19.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock19.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock19.TabIndex = 103
        ''
        ''AxWinsock20
        ''
        'Me.AxWinsock20.Enabled = True
        'Me.AxWinsock20.Location = New System.Drawing.Point(461, 200)
        'Me.AxWinsock20.Name = "AxWinsock20"
        'Me.AxWinsock20.OcxState = CType(resources.GetObject("AxWinsock20.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock20.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock20.TabIndex = 102
        ''
        ''AxWinsock21
        ''
        'Me.AxWinsock21.Enabled = True
        'Me.AxWinsock21.Location = New System.Drawing.Point(421, 200)
        'Me.AxWinsock21.Name = "AxWinsock21"
        'Me.AxWinsock21.OcxState = CType(resources.GetObject("AxWinsock21.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock21.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock21.TabIndex = 101
        ''
        ''AxWinsock22
        ''
        'Me.AxWinsock22.Enabled = True
        'Me.AxWinsock22.Location = New System.Drawing.Point(387, 200)
        'Me.AxWinsock22.Name = "AxWinsock22"
        'Me.AxWinsock22.OcxState = CType(resources.GetObject("AxWinsock22.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock22.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock22.TabIndex = 100
        ''
        ''AxWinsock23
        ''
        'Me.AxWinsock23.Enabled = True
        'Me.AxWinsock23.Location = New System.Drawing.Point(350, 200)
        'Me.AxWinsock23.Name = "AxWinsock23"
        'Me.AxWinsock23.OcxState = CType(resources.GetObject("AxWinsock23.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock23.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock23.TabIndex = 99
        ''
        ''AxWinsock24
        ''
        'Me.AxWinsock24.Enabled = True
        'Me.AxWinsock24.Location = New System.Drawing.Point(316, 200)
        'Me.AxWinsock24.Name = "AxWinsock24"
        'Me.AxWinsock24.OcxState = CType(resources.GetObject("AxWinsock24.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock24.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock24.TabIndex = 98
        ''
        ''AxWinsock25
        ''
        'Me.AxWinsock25.Enabled = True
        'Me.AxWinsock25.Location = New System.Drawing.Point(275, 200)
        'Me.AxWinsock25.Name = "AxWinsock25"
        'Me.AxWinsock25.OcxState = CType(resources.GetObject("AxWinsock25.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock25.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock25.TabIndex = 97
        ''
        ''AxWinsock26
        ''
        'Me.AxWinsock26.Enabled = True
        'Me.AxWinsock26.Location = New System.Drawing.Point(241, 200)
        'Me.AxWinsock26.Name = "AxWinsock26"
        'Me.AxWinsock26.OcxState = CType(resources.GetObject("AxWinsock26.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock26.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock26.TabIndex = 96
        ''
        ''AxWinsock27
        ''
        'Me.AxWinsock27.Enabled = True
        'Me.AxWinsock27.Location = New System.Drawing.Point(204, 200)
        'Me.AxWinsock27.Name = "AxWinsock27"
        'Me.AxWinsock27.OcxState = CType(resources.GetObject("AxWinsock27.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock27.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock27.TabIndex = 95
        ''
        ''AxWinsock28
        ''
        'Me.AxWinsock28.Enabled = True
        'Me.AxWinsock28.Location = New System.Drawing.Point(170, 200)
        'Me.AxWinsock28.Name = "AxWinsock28"
        'Me.AxWinsock28.OcxState = CType(resources.GetObject("AxWinsock28.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock28.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock28.TabIndex = 94
        ''
        ''AxWinsock29
        ''
        'Me.AxWinsock29.Enabled = True
        'Me.AxWinsock29.Location = New System.Drawing.Point(130, 200)
        'Me.AxWinsock29.Name = "AxWinsock29"
        'Me.AxWinsock29.OcxState = CType(resources.GetObject("AxWinsock29.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock29.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock29.TabIndex = 93
        ''
        ''AxWinsock30
        ''
        'Me.AxWinsock30.Enabled = True
        'Me.AxWinsock30.Location = New System.Drawing.Point(96, 200)
        'Me.AxWinsock30.Name = "AxWinsock30"
        'Me.AxWinsock30.OcxState = CType(resources.GetObject("AxWinsock30.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock30.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock30.TabIndex = 92
        ''
        ''AxWinsock31
        ''
        'Me.AxWinsock31.Enabled = True
        'Me.AxWinsock31.Location = New System.Drawing.Point(60, 238)
        'Me.AxWinsock31.Name = "AxWinsock31"
        'Me.AxWinsock31.OcxState = CType(resources.GetObject("AxWinsock31.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock31.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock31.TabIndex = 91
        ''
        ''AxWinsock32
        ''
        'Me.AxWinsock32.Enabled = True
        'Me.AxWinsock32.Location = New System.Drawing.Point(26, 238)
        'Me.AxWinsock32.Name = "AxWinsock32"
        'Me.AxWinsock32.OcxState = CType(resources.GetObject("AxWinsock32.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock32.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock32.TabIndex = 90
        ''
        ''AxWinsock9
        ''
        'Me.AxWinsock9.Enabled = True
        'Me.AxWinsock9.Location = New System.Drawing.Point(566, 166)
        'Me.AxWinsock9.Name = "AxWinsock9"
        'Me.AxWinsock9.OcxState = CType(resources.GetObject("AxWinsock9.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock9.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock9.TabIndex = 89
        ''
        ''AxWinsock10
        ''
        'Me.AxWinsock10.Enabled = True
        'Me.AxWinsock10.Location = New System.Drawing.Point(532, 166)
        'Me.AxWinsock10.Name = "AxWinsock10"
        'Me.AxWinsock10.OcxState = CType(resources.GetObject("AxWinsock10.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock10.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock10.TabIndex = 88
        ''
        ''AxWinsock11
        ''
        'Me.AxWinsock11.Enabled = True
        'Me.AxWinsock11.Location = New System.Drawing.Point(495, 166)
        'Me.AxWinsock11.Name = "AxWinsock11"
        'Me.AxWinsock11.OcxState = CType(resources.GetObject("AxWinsock11.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock11.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock11.TabIndex = 87
        ''
        ''AxWinsock12
        ''
        'Me.AxWinsock12.Enabled = True
        'Me.AxWinsock12.Location = New System.Drawing.Point(461, 166)
        'Me.AxWinsock12.Name = "AxWinsock12"
        'Me.AxWinsock12.OcxState = CType(resources.GetObject("AxWinsock12.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock12.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock12.TabIndex = 86
        ''
        ''AxWinsock13
        ''
        'Me.AxWinsock13.Enabled = True
        'Me.AxWinsock13.Location = New System.Drawing.Point(421, 166)
        'Me.AxWinsock13.Name = "AxWinsock13"
        'Me.AxWinsock13.OcxState = CType(resources.GetObject("AxWinsock13.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock13.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock13.TabIndex = 85
        ''
        ''AxWinsock14
        ''
        'Me.AxWinsock14.Enabled = True
        'Me.AxWinsock14.Location = New System.Drawing.Point(387, 166)
        'Me.AxWinsock14.Name = "AxWinsock14"
        'Me.AxWinsock14.OcxState = CType(resources.GetObject("AxWinsock14.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock14.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock14.TabIndex = 84
        ''
        ''AxWinsock15
        ''
        'Me.AxWinsock15.Enabled = True
        'Me.AxWinsock15.Location = New System.Drawing.Point(350, 166)
        'Me.AxWinsock15.Name = "AxWinsock15"
        'Me.AxWinsock15.OcxState = CType(resources.GetObject("AxWinsock15.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock15.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock15.TabIndex = 83
        ''
        ''AxWinsock16
        ''
        'Me.AxWinsock16.Enabled = True
        'Me.AxWinsock16.Location = New System.Drawing.Point(316, 166)
        'Me.AxWinsock16.Name = "AxWinsock16"
        'Me.AxWinsock16.OcxState = CType(resources.GetObject("AxWinsock16.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock16.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock16.TabIndex = 82
        ''
        ''AxWinsock5
        ''
        'Me.AxWinsock5.Enabled = True
        'Me.AxWinsock5.Location = New System.Drawing.Point(275, 166)
        'Me.AxWinsock5.Name = "AxWinsock5"
        'Me.AxWinsock5.OcxState = CType(resources.GetObject("AxWinsock5.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock5.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock5.TabIndex = 81
        ''
        ''AxWinsock6
        ''
        'Me.AxWinsock6.Enabled = True
        'Me.AxWinsock6.Location = New System.Drawing.Point(241, 166)
        'Me.AxWinsock6.Name = "AxWinsock6"
        'Me.AxWinsock6.OcxState = CType(resources.GetObject("AxWinsock6.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock6.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock6.TabIndex = 80
        ''
        ''AxWinsock7
        ''
        'Me.AxWinsock7.Enabled = True
        'Me.AxWinsock7.Location = New System.Drawing.Point(204, 166)
        'Me.AxWinsock7.Name = "AxWinsock7"
        'Me.AxWinsock7.OcxState = CType(resources.GetObject("AxWinsock7.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock7.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock7.TabIndex = 79
        ''
        ''AxWinsock8
        ''
        'Me.AxWinsock8.Enabled = True
        'Me.AxWinsock8.Location = New System.Drawing.Point(170, 166)
        'Me.AxWinsock8.Name = "AxWinsock8"
        'Me.AxWinsock8.OcxState = CType(resources.GetObject("AxWinsock8.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock8.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock8.TabIndex = 78
        ''
        ''AxWinsock3
        ''
        'Me.AxWinsock3.Enabled = True
        'Me.AxWinsock3.Location = New System.Drawing.Point(130, 166)
        'Me.AxWinsock3.Name = "AxWinsock3"
        'Me.AxWinsock3.OcxState = CType(resources.GetObject("AxWinsock3.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock3.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock3.TabIndex = 77
        ''
        ''AxWinsock4
        ''
        'Me.AxWinsock4.Enabled = True
        'Me.AxWinsock4.Location = New System.Drawing.Point(96, 166)
        'Me.AxWinsock4.Name = "AxWinsock4"
        'Me.AxWinsock4.OcxState = CType(resources.GetObject("AxWinsock4.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock4.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock4.TabIndex = 76
        ''
        ''AxWinsock2
        ''
        'Me.AxWinsock2.Enabled = True
        'Me.AxWinsock2.Location = New System.Drawing.Point(60, 204)
        'Me.AxWinsock2.Name = "AxWinsock2"
        'Me.AxWinsock2.OcxState = CType(resources.GetObject("AxWinsock2.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock2.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock2.TabIndex = 75
        ''
        ''AxWinsock1
        ''
        'Me.AxWinsock1.Enabled = True
        'Me.AxWinsock1.Location = New System.Drawing.Point(26, 204)
        'Me.AxWinsock1.Name = "AxWinsock1"
        'Me.AxWinsock1.OcxState = CType(resources.GetObject("AxWinsock1.OcxState"), System.Windows.Forms.AxHost.State)
        'Me.AxWinsock1.Size = New System.Drawing.Size(28, 28)
        'Me.AxWinsock1.TabIndex = 74
        ''
        'recordcount
        '
        Me.recordcount.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.recordcount.ForeColor = System.Drawing.Color.Black
        Me.recordcount.Location = New System.Drawing.Point(9, 470)
        Me.recordcount.Name = "recordcount"
        Me.recordcount.Size = New System.Drawing.Size(288, 22)
        Me.recordcount.TabIndex = 71
        Me.recordcount.Text = "Record count"
        Me.recordcount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'dvinbox
        '
        Me.dvinbox.AllowUserToAddRows = False
        Me.dvinbox.AllowUserToDeleteRows = False
        Me.dvinbox.BackgroundColor = System.Drawing.Color.White
        Me.dvinbox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dvinbox.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dvinbox.GridColor = System.Drawing.Color.DeepSkyBlue
        Me.dvinbox.Location = New System.Drawing.Point(9, 166)
        Me.dvinbox.Name = "dvinbox"
        Me.dvinbox.ReadOnly = True
        DataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle13.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle13.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle13.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle13.SelectionBackColor = System.Drawing.Color.DeepSkyBlue
        DataGridViewCellStyle13.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dvinbox.RowHeadersDefaultCellStyle = DataGridViewCellStyle13
        Me.dvinbox.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dvinbox.Size = New System.Drawing.Size(821, 300)
        Me.dvinbox.TabIndex = 70
        '
        'displayid
        '
        Me.displayid.BackColor = System.Drawing.Color.White
        Me.displayid.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.displayid.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.displayid.ForeColor = System.Drawing.Color.DodgerBlue
        Me.displayid.Location = New System.Drawing.Point(448, 16)
        Me.displayid.Name = "displayid"
        Me.displayid.ReadOnly = True
        Me.displayid.Size = New System.Drawing.Size(148, 20)
        Me.displayid.TabIndex = 40
        Me.displayid.Text = "-"
        '
        'Label108
        '
        Me.Label108.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label108.ForeColor = System.Drawing.Color.Black
        Me.Label108.Location = New System.Drawing.Point(399, 14)
        Me.Label108.Name = "Label108"
        Me.Label108.Size = New System.Drawing.Size(47, 22)
        Me.Label108.TabIndex = 39
        Me.Label108.Text = "ID :"
        Me.Label108.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'activationswitch
        '
        Me.activationswitch.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.activationswitch.BorderRadius = 0
        Me.activationswitch.Cursor = System.Windows.Forms.Cursors.Hand
        Me.activationswitch.ForeColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.activationswitch.Location = New System.Drawing.Point(451, 98)
        Me.activationswitch.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.activationswitch.Name = "activationswitch"
        Me.activationswitch.Oncolor = System.Drawing.Color.SeaGreen
        Me.activationswitch.Onoffcolor = System.Drawing.Color.DarkGray
        Me.activationswitch.Size = New System.Drawing.Size(51, 19)
        Me.activationswitch.TabIndex = 38
        Me.activationswitch.Textcolor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.activationswitch.Value = False
        '
        'Label16
        '
        Me.Label16.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.ForeColor = System.Drawing.Color.Black
        Me.Label16.Location = New System.Drawing.Point(506, 98)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(99, 21)
        Me.Label16.TabIndex = 35
        Me.Label16.Text = "Activated"
        Me.Label16.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label15
        '
        Me.Label15.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.Black
        Me.Label15.Location = New System.Drawing.Point(348, 98)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(97, 21)
        Me.Label15.TabIndex = 33
        Me.Label15.Text = "Activation :"
        Me.Label15.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'displaydatecreated
        '
        Me.displaydatecreated.BackColor = System.Drawing.Color.White
        Me.displaydatecreated.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.displaydatecreated.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.displaydatecreated.ForeColor = System.Drawing.Color.DodgerBlue
        Me.displaydatecreated.Location = New System.Drawing.Point(448, 44)
        Me.displaydatecreated.Name = "displaydatecreated"
        Me.displaydatecreated.ReadOnly = True
        Me.displaydatecreated.Size = New System.Drawing.Size(148, 20)
        Me.displaydatecreated.TabIndex = 32
        Me.displaydatecreated.Text = "-"
        '
        'Label14
        '
        Me.Label14.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.Black
        Me.Label14.Location = New System.Drawing.Point(338, 42)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(108, 22)
        Me.Label14.TabIndex = 31
        Me.Label14.Text = "Date created :"
        Me.Label14.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'statusswitch
        '
        Me.statusswitch.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.statusswitch.BorderRadius = 0
        Me.statusswitch.Cursor = System.Windows.Forms.Cursors.Hand
        Me.statusswitch.ForeColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.statusswitch.Location = New System.Drawing.Point(451, 78)
        Me.statusswitch.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.statusswitch.Name = "statusswitch"
        Me.statusswitch.Oncolor = System.Drawing.Color.SeaGreen
        Me.statusswitch.Onoffcolor = System.Drawing.Color.DarkGray
        Me.statusswitch.Size = New System.Drawing.Size(51, 19)
        Me.statusswitch.TabIndex = 28
        Me.statusswitch.Textcolor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.statusswitch.Value = False
        '
        'Label13
        '
        Me.Label13.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.Black
        Me.Label13.Location = New System.Drawing.Point(508, 76)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(44, 21)
        Me.Label13.TabIndex = 30
        Me.Label13.Text = "line"
        Me.Label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label12
        '
        Me.Label12.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.Black
        Me.Label12.Location = New System.Drawing.Point(375, 75)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(70, 21)
        Me.Label12.TabIndex = 29
        Me.Label12.Text = "Status :"
        Me.Label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'displaypoints
        '
        Me.displaypoints.BackColor = System.Drawing.Color.White
        Me.displaypoints.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.displaypoints.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.displaypoints.ForeColor = System.Drawing.Color.DodgerBlue
        Me.displaypoints.Location = New System.Drawing.Point(180, 98)
        Me.displaypoints.Name = "displaypoints"
        Me.displaypoints.ReadOnly = True
        Me.displaypoints.Size = New System.Drawing.Size(148, 20)
        Me.displaypoints.TabIndex = 27
        Me.displaypoints.Text = "-"
        '
        'Label11
        '
        Me.Label11.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.Black
        Me.Label11.Location = New System.Drawing.Point(9, 96)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(165, 22)
        Me.Label11.TabIndex = 26
        Me.Label11.Text = "Points earned :"
        Me.Label11.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'displayload
        '
        Me.displayload.BackColor = System.Drawing.Color.White
        Me.displayload.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.displayload.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.displayload.ForeColor = System.Drawing.Color.DodgerBlue
        Me.displayload.Location = New System.Drawing.Point(180, 70)
        Me.displayload.Name = "displayload"
        Me.displayload.ReadOnly = True
        Me.displayload.Size = New System.Drawing.Size(148, 20)
        Me.displayload.TabIndex = 25
        Me.displayload.Text = "-"
        '
        'Label10
        '
        Me.Label10.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.Black
        Me.Label10.Location = New System.Drawing.Point(10, 69)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(164, 22)
        Me.Label10.TabIndex = 24
        Me.Label10.Text = "Remaining load :"
        Me.Label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'displayfullname
        '
        Me.displayfullname.BackColor = System.Drawing.Color.White
        Me.displayfullname.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.displayfullname.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.displayfullname.ForeColor = System.Drawing.Color.DodgerBlue
        Me.displayfullname.Location = New System.Drawing.Point(180, 42)
        Me.displayfullname.Name = "displayfullname"
        Me.displayfullname.ReadOnly = True
        Me.displayfullname.Size = New System.Drawing.Size(148, 20)
        Me.displayfullname.TabIndex = 23
        Me.displayfullname.Text = "-"
        '
        'Label9
        '
        Me.Label9.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.Black
        Me.Label9.Location = New System.Drawing.Point(35, 41)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(139, 22)
        Me.Label9.TabIndex = 22
        Me.Label9.Text = "Full name :"
        Me.Label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'displayusername
        '
        Me.displayusername.BackColor = System.Drawing.Color.White
        Me.displayusername.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.displayusername.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.displayusername.ForeColor = System.Drawing.Color.DodgerBlue
        Me.displayusername.Location = New System.Drawing.Point(180, 14)
        Me.displayusername.Name = "displayusername"
        Me.displayusername.ReadOnly = True
        Me.displayusername.Size = New System.Drawing.Size(148, 20)
        Me.displayusername.TabIndex = 21
        Me.displayusername.Text = "-"
        '
        'Label8
        '
        Me.Label8.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.Black
        Me.Label8.Location = New System.Drawing.Point(41, 12)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(139, 22)
        Me.Label8.TabIndex = 20
        Me.Label8.Text = "Username : "
        Me.Label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'tagme
        '
        Me.tagme.AutoSize = True
        Me.tagme.BackColor = System.Drawing.Color.White
        Me.tagme.Location = New System.Drawing.Point(11, 148)
        Me.tagme.Name = "tagme"
        Me.tagme.Size = New System.Drawing.Size(82, 16)
        Me.tagme.TabIndex = 73
        Me.tagme.Text = "Search result"
        '
        'BunifuSeparator5
        '
        Me.BunifuSeparator5.BackColor = System.Drawing.Color.Transparent
        Me.BunifuSeparator5.LineColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(105, Byte), Integer))
        Me.BunifuSeparator5.LineThickness = 1
        Me.BunifuSeparator5.Location = New System.Drawing.Point(9, 124)
        Me.BunifuSeparator5.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.BunifuSeparator5.Name = "BunifuSeparator5"
        Me.BunifuSeparator5.Size = New System.Drawing.Size(821, 37)
        Me.BunifuSeparator5.TabIndex = 121
        Me.BunifuSeparator5.Transparency = 255
        Me.BunifuSeparator5.Vertical = False
        '
        'BunifuSeparator6
        '
        Me.BunifuSeparator6.BackColor = System.Drawing.Color.Transparent
        Me.BunifuSeparator6.LineColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(105, Byte), Integer))
        Me.BunifuSeparator6.LineThickness = 1
        Me.BunifuSeparator6.Location = New System.Drawing.Point(5, 446)
        Me.BunifuSeparator6.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.BunifuSeparator6.Name = "BunifuSeparator6"
        Me.BunifuSeparator6.Size = New System.Drawing.Size(822, 46)
        Me.BunifuSeparator6.TabIndex = 122
        Me.BunifuSeparator6.Transparency = 255
        Me.BunifuSeparator6.Vertical = False
        '
        'searchtxt
        '
        Me.searchtxt.Font = New System.Drawing.Font("Century Gothic", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.searchtxt.Location = New System.Drawing.Point(204, 84)
        Me.searchtxt.Name = "searchtxt"
        Me.searchtxt.Size = New System.Drawing.Size(357, 31)
        Me.searchtxt.TabIndex = 24
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.Font = New System.Drawing.Font("Century Gothic", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DateTimePicker1.Location = New System.Drawing.Point(204, 84)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(357, 31)
        Me.DateTimePicker1.TabIndex = 71
        '
        'activationselector
        '
        Me.activationselector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.activationselector.Font = New System.Drawing.Font("Century Gothic", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.activationselector.FormattingEnabled = True
        Me.activationselector.Items.AddRange(New Object() {"Activated", "Deactivated"})
        Me.activationselector.Location = New System.Drawing.Point(204, 84)
        Me.activationselector.Name = "activationselector"
        Me.activationselector.Size = New System.Drawing.Size(357, 30)
        Me.activationselector.TabIndex = 27
        '
        'statusselector
        '
        Me.statusselector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.statusselector.Font = New System.Drawing.Font("Century Gothic", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.statusselector.FormattingEnabled = True
        Me.statusselector.Items.AddRange(New Object() {"Online", "Offline"})
        Me.statusselector.Location = New System.Drawing.Point(204, 84)
        Me.statusselector.Name = "statusselector"
        Me.statusselector.Size = New System.Drawing.Size(357, 30)
        Me.statusselector.TabIndex = 28
        '
        'BunifuSeparator4
        '
        Me.BunifuSeparator4.BackColor = System.Drawing.Color.Transparent
        Me.BunifuSeparator4.LineColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(105, Byte), Integer))
        Me.BunifuSeparator4.LineThickness = 1
        Me.BunifuSeparator4.Location = New System.Drawing.Point(858, 63)
        Me.BunifuSeparator4.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.BunifuSeparator4.Name = "BunifuSeparator4"
        Me.BunifuSeparator4.Size = New System.Drawing.Size(30, 572)
        Me.BunifuSeparator4.TabIndex = 74
        Me.BunifuSeparator4.Transparency = 255
        Me.BunifuSeparator4.Vertical = True
        '
        'displaypassword
        '
        Me.displaypassword.BackColor = System.Drawing.Color.White
        Me.displaypassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.displaypassword.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.displaypassword.ForeColor = System.Drawing.Color.DodgerBlue
        Me.displaypassword.Location = New System.Drawing.Point(759, 87)
        Me.displaypassword.Name = "displaypassword"
        Me.displaypassword.Size = New System.Drawing.Size(27, 27)
        Me.displaypassword.TabIndex = 120
        Me.displaypassword.Text = "-"
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.createaccountpanel)
        Me.TabPage1.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabPage1.Location = New System.Drawing.Point(4, 28)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(1203, 659)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Create"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'createaccountpanel
        '
        Me.createaccountpanel.BackColor = System.Drawing.Color.White
        Me.createaccountpanel.Controls.Add(Me.registernowbtn)
        Me.createaccountpanel.Controls.Add(Me.secanswer)
        Me.createaccountpanel.Controls.Add(Me.Label29)
        Me.createaccountpanel.Controls.Add(Me.Label28)
        Me.createaccountpanel.Controls.Add(Me.secquestion)
        Me.createaccountpanel.Controls.Add(Me.pass2)
        Me.createaccountpanel.Controls.Add(Me.Label27)
        Me.createaccountpanel.Controls.Add(Me.pass1)
        Me.createaccountpanel.Controls.Add(Me.Label26)
        Me.createaccountpanel.Controls.Add(Me.username)
        Me.createaccountpanel.Controls.Add(Me.Label25)
        Me.createaccountpanel.Controls.Add(Me.Label24)
        Me.createaccountpanel.Controls.Add(Me.Label23)
        Me.createaccountpanel.Controls.Add(Me.bdate)
        Me.createaccountpanel.Controls.Add(Me.lname)
        Me.createaccountpanel.Controls.Add(Me.Label22)
        Me.createaccountpanel.Controls.Add(Me.mname)
        Me.createaccountpanel.Controls.Add(Me.Label21)
        Me.createaccountpanel.Controls.Add(Me.fname)
        Me.createaccountpanel.Controls.Add(Me.Label20)
        Me.createaccountpanel.Controls.Add(Me.Label19)
        Me.createaccountpanel.Controls.Add(Me.Label18)
        Me.createaccountpanel.Controls.Add(Me.searchclient)
        Me.createaccountpanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.createaccountpanel.Location = New System.Drawing.Point(3, 3)
        Me.createaccountpanel.Name = "createaccountpanel"
        Me.createaccountpanel.Size = New System.Drawing.Size(1197, 653)
        Me.createaccountpanel.TabIndex = 23
        '
        'registernowbtn
        '
        Me.registernowbtn.BackColor = System.Drawing.Color.OrangeRed
        Me.registernowbtn.color = System.Drawing.Color.OrangeRed
        Me.registernowbtn.colorActive = System.Drawing.Color.LightSalmon
        Me.registernowbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.registernowbtn.Font = New System.Drawing.Font("Century Gothic", 15.75!)
        Me.registernowbtn.ForeColor = System.Drawing.Color.White
        Me.registernowbtn.Image = CType(resources.GetObject("registernowbtn.Image"), System.Drawing.Image)
        Me.registernowbtn.ImagePosition = 20
        Me.registernowbtn.ImageZoom = 50
        Me.registernowbtn.LabelPosition = 41
        Me.registernowbtn.LabelText = "Register"
        Me.registernowbtn.Location = New System.Drawing.Point(261, 472)
        Me.registernowbtn.Margin = New System.Windows.Forms.Padding(6)
        Me.registernowbtn.Name = "registernowbtn"
        Me.registernowbtn.Size = New System.Drawing.Size(154, 154)
        Me.registernowbtn.TabIndex = 10
        '
        'secanswer
        '
        Me.secanswer.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.secanswer.Location = New System.Drawing.Point(168, 433)
        Me.secanswer.Name = "secanswer"
        Me.secanswer.Size = New System.Drawing.Size(247, 23)
        Me.secanswer.TabIndex = 9
        '
        'Label29
        '
        Me.Label29.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label29.Location = New System.Drawing.Point(39, 430)
        Me.Label29.Name = "Label29"
        Me.Label29.Size = New System.Drawing.Size(123, 19)
        Me.Label29.TabIndex = 42
        Me.Label29.Text = "Secret answer :"
        Me.Label29.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label28
        '
        Me.Label28.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label28.Location = New System.Drawing.Point(36, 398)
        Me.Label28.Name = "Label28"
        Me.Label28.Size = New System.Drawing.Size(126, 19)
        Me.Label28.TabIndex = 41
        Me.Label28.Text = "Secret question :"
        Me.Label28.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'secquestion
        '
        Me.secquestion.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.secquestion.FormattingEnabled = True
        Me.secquestion.Location = New System.Drawing.Point(168, 398)
        Me.secquestion.Name = "secquestion"
        Me.secquestion.Size = New System.Drawing.Size(247, 25)
        Me.secquestion.TabIndex = 8
        '
        'pass2
        '
        Me.pass2.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pass2.Location = New System.Drawing.Point(168, 361)
        Me.pass2.Name = "pass2"
        Me.pass2.Size = New System.Drawing.Size(247, 23)
        Me.pass2.TabIndex = 7
        '
        'Label27
        '
        Me.Label27.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label27.Location = New System.Drawing.Point(61, 363)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(101, 19)
        Me.Label27.TabIndex = 38
        Me.Label27.Text = "Retype :"
        Me.Label27.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pass1
        '
        Me.pass1.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pass1.Location = New System.Drawing.Point(168, 329)
        Me.pass1.Name = "pass1"
        Me.pass1.Size = New System.Drawing.Size(247, 23)
        Me.pass1.TabIndex = 6
        '
        'Label26
        '
        Me.Label26.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label26.Location = New System.Drawing.Point(61, 331)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(101, 19)
        Me.Label26.TabIndex = 36
        Me.Label26.Text = "Password :"
        Me.Label26.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'username
        '
        Me.username.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.username.Location = New System.Drawing.Point(168, 296)
        Me.username.Name = "username"
        Me.username.Size = New System.Drawing.Size(247, 23)
        Me.username.TabIndex = 5
        '
        'Label25
        '
        Me.Label25.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label25.Location = New System.Drawing.Point(61, 300)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(101, 19)
        Me.Label25.TabIndex = 34
        Me.Label25.Text = "Username :"
        Me.Label25.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label24
        '
        Me.Label24.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label24.Location = New System.Drawing.Point(91, 261)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(369, 19)
        Me.Label24.TabIndex = 33
        Me.Label24.Text = "Account Information"
        Me.Label24.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label23
        '
        Me.Label23.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label23.Location = New System.Drawing.Point(57, 215)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(101, 19)
        Me.Label23.TabIndex = 31
        Me.Label23.Text = "Birthdate :"
        Me.Label23.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'bdate
        '
        Me.bdate.Location = New System.Drawing.Point(166, 216)
        Me.bdate.Name = "bdate"
        Me.bdate.Size = New System.Drawing.Size(249, 27)
        Me.bdate.TabIndex = 4
        '
        'lname
        '
        Me.lname.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lname.Location = New System.Drawing.Point(166, 183)
        Me.lname.Name = "lname"
        Me.lname.Size = New System.Drawing.Size(247, 23)
        Me.lname.TabIndex = 3
        '
        'Label22
        '
        Me.Label22.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label22.Location = New System.Drawing.Point(59, 185)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(101, 19)
        Me.Label22.TabIndex = 28
        Me.Label22.Text = "Last name :"
        Me.Label22.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'mname
        '
        Me.mname.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mname.Location = New System.Drawing.Point(166, 154)
        Me.mname.Name = "mname"
        Me.mname.Size = New System.Drawing.Size(247, 23)
        Me.mname.TabIndex = 2
        '
        'Label21
        '
        Me.Label21.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.Location = New System.Drawing.Point(59, 156)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(101, 19)
        Me.Label21.TabIndex = 26
        Me.Label21.Text = "Middle name :"
        Me.Label21.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'fname
        '
        Me.fname.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.fname.Location = New System.Drawing.Point(166, 125)
        Me.fname.Name = "fname"
        Me.fname.Size = New System.Drawing.Size(247, 23)
        Me.fname.TabIndex = 1
        '
        'Label20
        '
        Me.Label20.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.Location = New System.Drawing.Point(59, 127)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(101, 19)
        Me.Label20.TabIndex = 24
        Me.Label20.Text = "First name :"
        Me.Label20.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.Location = New System.Drawing.Point(203, 78)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(166, 19)
        Me.Label19.TabIndex = 23
        Me.Label19.Text = "Personal Information"
        '
        'Label18
        '
        Me.Label18.Font = New System.Drawing.Font("Century Gothic", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.ForeColor = System.Drawing.SystemColors.Highlight
        Me.Label18.Location = New System.Drawing.Point(3, 3)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(588, 38)
        Me.Label18.TabIndex = 22
        Me.Label18.Text = "Create new client account"
        Me.Label18.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'searchclient
        '
        Me.searchclient.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.searchclient.Location = New System.Drawing.Point(276, 526)
        Me.searchclient.Name = "searchclient"
        Me.searchclient.Size = New System.Drawing.Size(125, 66)
        Me.searchclient.TabIndex = 43
        '
        'TabPage2
        '
        Me.TabPage2.Controls.Add(Me.statisticspanel)
        Me.TabPage2.Location = New System.Drawing.Point(4, 28)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(1203, 659)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Statistics"
        Me.TabPage2.UseVisualStyleBackColor = True
        '
        'statisticspanel
        '
        Me.statisticspanel.BackColor = System.Drawing.Color.White
        Me.statisticspanel.Controls.Add(Me.Label41)
        Me.statisticspanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.statisticspanel.Location = New System.Drawing.Point(3, 3)
        Me.statisticspanel.Name = "statisticspanel"
        Me.statisticspanel.Size = New System.Drawing.Size(1197, 653)
        Me.statisticspanel.TabIndex = 43
        '
        'Label41
        '
        Me.Label41.Font = New System.Drawing.Font("Century Gothic", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label41.ForeColor = System.Drawing.SystemColors.Highlight
        Me.Label41.Location = New System.Drawing.Point(3, 3)
        Me.Label41.Name = "Label41"
        Me.Label41.Size = New System.Drawing.Size(588, 38)
        Me.Label41.TabIndex = 22
        Me.Label41.Text = "Statistics"
        Me.Label41.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'dragger
        '
        Me.dragger.Fixed = True
        Me.dragger.Horizontal = True
        Me.dragger.TargetControl = Me.header
        Me.dragger.Vertical = True
        '
        'salesinventorypanel
        '
        Me.salesinventorypanel.Controls.Add(Me.groupincomeselector)
        Me.salesinventorypanel.Controls.Add(Me.Label30)
        Me.salesinventorypanel.Controls.Add(Me.Label32)
        Me.salesinventorypanel.Controls.Add(Me.GroupBox1)
        Me.salesinventorypanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.salesinventorypanel.Location = New System.Drawing.Point(3, 3)
        Me.salesinventorypanel.Name = "salesinventorypanel"
        Me.salesinventorypanel.Size = New System.Drawing.Size(1197, 653)
        Me.salesinventorypanel.TabIndex = 8
        '
        'groupincomeselector
        '
        Me.groupincomeselector.Controls.Add(Me.todayincomebtn)
        Me.groupincomeselector.Controls.Add(Me.todate)
        Me.groupincomeselector.Controls.Add(Me.accountselector)
        Me.groupincomeselector.Controls.Add(Me.Label31)
        Me.groupincomeselector.Controls.Add(Me.Label34)
        Me.groupincomeselector.Controls.Add(Me.goviewbtn)
        Me.groupincomeselector.Controls.Add(Me.fromdate)
        Me.groupincomeselector.Controls.Add(Me.Label33)
        Me.groupincomeselector.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.groupincomeselector.Location = New System.Drawing.Point(17, 44)
        Me.groupincomeselector.Name = "groupincomeselector"
        Me.groupincomeselector.Size = New System.Drawing.Size(1162, 71)
        Me.groupincomeselector.TabIndex = 67
        Me.groupincomeselector.TabStop = False
        Me.groupincomeselector.Text = "Income Selector"
        '
        'todayincomebtn
        '
        Me.todayincomebtn.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.todayincomebtn.Location = New System.Drawing.Point(997, 20)
        Me.todayincomebtn.Name = "todayincomebtn"
        Me.todayincomebtn.Size = New System.Drawing.Size(134, 28)
        Me.todayincomebtn.TabIndex = 70
        Me.todayincomebtn.Text = "View today"
        Me.todayincomebtn.UseVisualStyleBackColor = True
        '
        'accountselector
        '
        Me.accountselector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.accountselector.Font = New System.Drawing.Font("Century Gothic", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.accountselector.FormattingEnabled = True
        Me.accountselector.Location = New System.Drawing.Point(133, 19)
        Me.accountselector.Name = "accountselector"
        Me.accountselector.Size = New System.Drawing.Size(194, 28)
        Me.accountselector.TabIndex = 24
        '
        'Label31
        '
        Me.Label31.AutoSize = True
        Me.Label31.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label31.Location = New System.Drawing.Point(20, 25)
        Me.Label31.Name = "Label31"
        Me.Label31.Size = New System.Drawing.Size(107, 17)
        Me.Label31.TabIndex = 25
        Me.Label31.Text = "View account :"
        '
        'Label30
        '
        Me.Label30.Font = New System.Drawing.Font("Century Gothic", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label30.ForeColor = System.Drawing.SystemColors.Highlight
        Me.Label30.Location = New System.Drawing.Point(3, 5)
        Me.Label30.Name = "Label30"
        Me.Label30.Size = New System.Drawing.Size(588, 38)
        Me.Label30.TabIndex = 23
        Me.Label30.Text = "Sale Inventory"
        Me.Label30.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label32
        '
        Me.Label32.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label32.ForeColor = System.Drawing.SystemColors.Highlight
        Me.Label32.Location = New System.Drawing.Point(30, 59)
        Me.Label32.Name = "Label32"
        Me.Label32.Size = New System.Drawing.Size(588, 38)
        Me.Label32.TabIndex = 69
        Me.Label32.Text = "Today's Income"
        Me.Label32.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.totalrecords)
        Me.GroupBox1.Controls.Add(Me.topme)
        Me.GroupBox1.Controls.Add(Me.GroupBox3)
        Me.GroupBox1.Controls.Add(Me.dvsalesreport)
        Me.GroupBox1.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(17, 122)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(1161, 513)
        Me.GroupBox1.TabIndex = 68
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Sales history"
        '
        'totalrecords
        '
        Me.totalrecords.AutoSize = True
        Me.totalrecords.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.totalrecords.Location = New System.Drawing.Point(26, 240)
        Me.totalrecords.Name = "totalrecords"
        Me.totalrecords.Size = New System.Drawing.Size(63, 16)
        Me.totalrecords.TabIndex = 70
        Me.totalrecords.Text = "- records"
        '
        'topme
        '
        Me.topme.BackColor = System.Drawing.Color.Gainsboro
        Me.topme.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.topme.Font = New System.Drawing.Font("Century Gothic", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.topme.ForeColor = System.Drawing.SystemColors.Highlight
        Me.topme.Location = New System.Drawing.Point(352, 265)
        Me.topme.Name = "topme"
        Me.topme.Size = New System.Drawing.Size(542, 41)
        Me.topme.TabIndex = 85
        Me.topme.Text = "Sales Summary"
        Me.topme.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.asof)
        Me.GroupBox3.Controls.Add(Me.Label95)
        Me.GroupBox3.Controls.Add(Me.Label45)
        Me.GroupBox3.Controls.Add(Me.TotalAmount)
        Me.GroupBox3.Controls.Add(Me.totalminute)
        Me.GroupBox3.Controls.Add(Me.Label96)
        Me.GroupBox3.Controls.Add(Me.totalpoints)
        Me.GroupBox3.Controls.Add(Me.Label94)
        Me.GroupBox3.Controls.Add(Me.totalsale)
        Me.GroupBox3.Controls.Add(Me.Label54)
        Me.GroupBox3.Controls.Add(Me.totaltransaction)
        Me.GroupBox3.Controls.Add(Me.loaduptransaction)
        Me.GroupBox3.Controls.Add(Me.Label44)
        Me.GroupBox3.Controls.Add(Me.deducttransaction)
        Me.GroupBox3.Controls.Add(Me.Label42)
        Me.GroupBox3.Controls.Add(Me.deductamount)
        Me.GroupBox3.Controls.Add(Me.Label36)
        Me.GroupBox3.Location = New System.Drawing.Point(17, 277)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(1130, 214)
        Me.GroupBox3.TabIndex = 86
        Me.GroupBox3.TabStop = False
        '
        'asof
        '
        Me.asof.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.asof.Location = New System.Drawing.Point(209, 40)
        Me.asof.Name = "asof"
        Me.asof.Size = New System.Drawing.Size(790, 25)
        Me.asof.TabIndex = 90
        Me.asof.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label95
        '
        Me.Label95.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label95.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label95.Location = New System.Drawing.Point(532, 89)
        Me.Label95.Name = "Label95"
        Me.Label95.Size = New System.Drawing.Size(155, 25)
        Me.Label95.TabIndex = 82
        Me.Label95.Text = "Amount"
        Me.Label95.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label45
        '
        Me.Label45.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label45.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label45.Location = New System.Drawing.Point(705, 89)
        Me.Label45.Name = "Label45"
        Me.Label45.Size = New System.Drawing.Size(155, 25)
        Me.Label45.TabIndex = 79
        Me.Label45.Text = "Disburse time"
        Me.Label45.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'TotalAmount
        '
        Me.TotalAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TotalAmount.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TotalAmount.Location = New System.Drawing.Point(532, 161)
        Me.TotalAmount.Name = "TotalAmount"
        Me.TotalAmount.Size = New System.Drawing.Size(155, 25)
        Me.TotalAmount.TabIndex = 84
        Me.TotalAmount.Text = "0"
        Me.TotalAmount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label96
        '
        Me.Label96.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label96.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label96.Location = New System.Drawing.Point(224, 161)
        Me.Label96.Name = "Label96"
        Me.Label96.Size = New System.Drawing.Size(155, 25)
        Me.Label96.TabIndex = 83
        Me.Label96.Text = "Total"
        Me.Label96.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label94
        '
        Me.Label94.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label94.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label94.Location = New System.Drawing.Point(378, 89)
        Me.Label94.Name = "Label94"
        Me.Label94.Size = New System.Drawing.Size(155, 25)
        Me.Label94.TabIndex = 81
        Me.Label94.Text = "Count"
        Me.Label94.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label54
        '
        Me.Label54.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label54.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label54.Location = New System.Drawing.Point(859, 89)
        Me.Label54.Name = "Label54"
        Me.Label54.Size = New System.Drawing.Size(155, 25)
        Me.Label54.TabIndex = 80
        Me.Label54.Text = "Disburse points"
        Me.Label54.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'loaduptransaction
        '
        Me.loaduptransaction.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.loaduptransaction.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.loaduptransaction.Location = New System.Drawing.Point(378, 113)
        Me.loaduptransaction.Name = "loaduptransaction"
        Me.loaduptransaction.Size = New System.Drawing.Size(155, 25)
        Me.loaduptransaction.TabIndex = 72
        Me.loaduptransaction.Text = "0"
        Me.loaduptransaction.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label44
        '
        Me.Label44.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label44.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label44.Location = New System.Drawing.Point(224, 137)
        Me.Label44.Name = "Label44"
        Me.Label44.Size = New System.Drawing.Size(155, 25)
        Me.Label44.TabIndex = 78
        Me.Label44.Text = "Load Deduction"
        Me.Label44.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'deducttransaction
        '
        Me.deducttransaction.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.deducttransaction.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.deducttransaction.Location = New System.Drawing.Point(378, 137)
        Me.deducttransaction.Name = "deducttransaction"
        Me.deducttransaction.Size = New System.Drawing.Size(155, 25)
        Me.deducttransaction.TabIndex = 74
        Me.deducttransaction.Text = "0"
        Me.deducttransaction.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label42
        '
        Me.Label42.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label42.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label42.Location = New System.Drawing.Point(224, 113)
        Me.Label42.Name = "Label42"
        Me.Label42.Size = New System.Drawing.Size(155, 25)
        Me.Label42.TabIndex = 77
        Me.Label42.Text = "Load Up"
        Me.Label42.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'deductamount
        '
        Me.deductamount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.deductamount.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.deductamount.Location = New System.Drawing.Point(532, 137)
        Me.deductamount.Name = "deductamount"
        Me.deductamount.Size = New System.Drawing.Size(155, 25)
        Me.deductamount.TabIndex = 75
        Me.deductamount.Text = "0"
        Me.deductamount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label36
        '
        Me.Label36.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label36.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label36.Location = New System.Drawing.Point(224, 89)
        Me.Label36.Name = "Label36"
        Me.Label36.Size = New System.Drawing.Size(155, 25)
        Me.Label36.TabIndex = 76
        Me.Label36.Text = "Transaction type"
        Me.Label36.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'dvsalesreport
        '
        Me.dvsalesreport.AllowUserToAddRows = False
        Me.dvsalesreport.AllowUserToDeleteRows = False
        Me.dvsalesreport.BackgroundColor = System.Drawing.Color.White
        Me.dvsalesreport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dvsalesreport.GridColor = System.Drawing.Color.DeepSkyBlue
        Me.dvsalesreport.Location = New System.Drawing.Point(22, 22)
        Me.dvsalesreport.Name = "dvsalesreport"
        Me.dvsalesreport.ReadOnly = True
        DataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle14.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle14.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle14.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle14.SelectionBackColor = System.Drawing.Color.DeepSkyBlue
        DataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dvsalesreport.RowHeadersDefaultCellStyle = DataGridViewCellStyle14
        Me.dvsalesreport.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dvsalesreport.Size = New System.Drawing.Size(1125, 216)
        Me.dvsalesreport.TabIndex = 69
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.drawertab)
        Me.TabControl1.Controls.Add(Me.mainsettab)
        Me.TabControl1.Controls.Add(Me.accountsettab)
        Me.TabControl1.Controls.Add(Me.loadtab)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(1211, 691)
        Me.TabControl1.TabIndex = 40
        '
        'drawertab
        '
        Me.drawertab.Controls.Add(Me.salesinventorypanel)
        Me.drawertab.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.drawertab.Location = New System.Drawing.Point(4, 28)
        Me.drawertab.Name = "drawertab"
        Me.drawertab.Padding = New System.Windows.Forms.Padding(3)
        Me.drawertab.Size = New System.Drawing.Size(1203, 659)
        Me.drawertab.TabIndex = 0
        Me.drawertab.Text = "Drawer"
        Me.drawertab.UseVisualStyleBackColor = True
        '
        'loadtab
        '
        Me.loadtab.Controls.Add(Me.Label80)
        Me.loadtab.Controls.Add(Me.grouploadadd)
        Me.loadtab.Controls.Add(Me.grouploadlist)
        Me.loadtab.Controls.Add(Me.BunifuSeparator2)
        Me.loadtab.Location = New System.Drawing.Point(4, 28)
        Me.loadtab.Name = "loadtab"
        Me.loadtab.Padding = New System.Windows.Forms.Padding(3)
        Me.loadtab.Size = New System.Drawing.Size(1203, 659)
        Me.loadtab.TabIndex = 4
        Me.loadtab.Text = "Load"
        Me.loadtab.UseVisualStyleBackColor = True
        '
        'Label80
        '
        Me.Label80.Font = New System.Drawing.Font("Century Gothic", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label80.ForeColor = System.Drawing.SystemColors.Highlight
        Me.Label80.Location = New System.Drawing.Point(3, 5)
        Me.Label80.Name = "Label80"
        Me.Label80.Size = New System.Drawing.Size(588, 38)
        Me.Label80.TabIndex = 24
        Me.Label80.Text = "Load management"
        Me.Label80.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'grouploadadd
        '
        Me.grouploadadd.Controls.Add(Me.addnewloadbtn)
        Me.grouploadadd.Controls.Add(Me.loadreference)
        Me.grouploadadd.Controls.Add(Me.Label84)
        Me.grouploadadd.Controls.Add(Me.Label92)
        Me.grouploadadd.Controls.Add(Me.newpromoname)
        Me.grouploadadd.Controls.Add(Me.Label87)
        Me.grouploadadd.Controls.Add(Me.Label91)
        Me.grouploadadd.Controls.Add(Me.Label86)
        Me.grouploadadd.Controls.Add(Me.Label90)
        Me.grouploadadd.Controls.Add(Me.newpromoequivload)
        Me.grouploadadd.Controls.Add(Me.Label89)
        Me.grouploadadd.Controls.Add(Me.Label85)
        Me.grouploadadd.Controls.Add(Me.newpromoequivprice)
        Me.grouploadadd.Controls.Add(Me.newpromoequivpoints)
        Me.grouploadadd.Controls.Add(Me.Label88)
        Me.grouploadadd.Location = New System.Drawing.Point(657, 59)
        Me.grouploadadd.Name = "grouploadadd"
        Me.grouploadadd.Size = New System.Drawing.Size(512, 495)
        Me.grouploadadd.TabIndex = 78
        Me.grouploadadd.TabStop = False
        '
        'addnewloadbtn
        '
        Me.addnewloadbtn.Location = New System.Drawing.Point(253, 427)
        Me.addnewloadbtn.Name = "addnewloadbtn"
        Me.addnewloadbtn.Size = New System.Drawing.Size(200, 47)
        Me.addnewloadbtn.TabIndex = 5
        Me.addnewloadbtn.Text = "Create promo"
        Me.addnewloadbtn.UseVisualStyleBackColor = True
        '
        'loadreference
        '
        Me.loadreference.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.loadreference.Location = New System.Drawing.Point(195, 200)
        Me.loadreference.Name = "loadreference"
        Me.loadreference.ReadOnly = True
        Me.loadreference.Size = New System.Drawing.Size(267, 23)
        Me.loadreference.TabIndex = 76
        '
        'Label84
        '
        Me.Label84.Font = New System.Drawing.Font("Century Gothic", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label84.ForeColor = System.Drawing.SystemColors.Highlight
        Me.Label84.Location = New System.Drawing.Point(67, 23)
        Me.Label84.Name = "Label84"
        Me.Label84.Size = New System.Drawing.Size(386, 38)
        Me.Label84.TabIndex = 52
        Me.Label84.Text = "Add new promo load"
        Me.Label84.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label92
        '
        Me.Label92.AutoSize = True
        Me.Label92.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label92.Location = New System.Drawing.Point(22, 203)
        Me.Label92.Name = "Label92"
        Me.Label92.Size = New System.Drawing.Size(118, 17)
        Me.Label92.TabIndex = 75
        Me.Label92.Text = "Reference code :"
        '
        'newpromoname
        '
        Me.newpromoname.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.newpromoname.Location = New System.Drawing.Point(195, 84)
        Me.newpromoname.MaxLength = 15
        Me.newpromoname.Name = "newpromoname"
        Me.newpromoname.Size = New System.Drawing.Size(267, 23)
        Me.newpromoname.TabIndex = 1
        '
        'Label87
        '
        Me.Label87.AutoSize = True
        Me.Label87.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label87.Location = New System.Drawing.Point(22, 86)
        Me.Label87.Name = "Label87"
        Me.Label87.Size = New System.Drawing.Size(101, 17)
        Me.Label87.TabIndex = 55
        Me.Label87.Text = "Promo name :"
        '
        'Label91
        '
        Me.Label91.AutoSize = True
        Me.Label91.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label91.Location = New System.Drawing.Point(334, 116)
        Me.Label91.Name = "Label91"
        Me.Label91.Size = New System.Drawing.Size(58, 17)
        Me.Label91.TabIndex = 73
        Me.Label91.Text = "minutes"
        '
        'Label86
        '
        Me.Label86.AutoSize = True
        Me.Label86.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label86.Location = New System.Drawing.Point(22, 116)
        Me.Label86.Name = "Label86"
        Me.Label86.Size = New System.Drawing.Size(167, 17)
        Me.Label86.TabIndex = 57
        Me.Label86.Text = "Equivalent minute load :"
        '
        'Label90
        '
        Me.Label90.AutoSize = True
        Me.Label90.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label90.Location = New System.Drawing.Point(334, 147)
        Me.Label90.Name = "Label90"
        Me.Label90.Size = New System.Drawing.Size(47, 17)
        Me.Label90.TabIndex = 72
        Me.Label90.Text = "points"
        '
        'newpromoequivload
        '
        Me.newpromoequivload.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.newpromoequivload.Location = New System.Drawing.Point(195, 113)
        Me.newpromoequivload.MaxLength = 3
        Me.newpromoequivload.Name = "newpromoequivload"
        Me.newpromoequivload.Size = New System.Drawing.Size(133, 23)
        Me.newpromoequivload.TabIndex = 2
        '
        'Label89
        '
        Me.Label89.AutoSize = True
        Me.Label89.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label89.Location = New System.Drawing.Point(334, 177)
        Me.Label89.Name = "Label89"
        Me.Label89.Size = New System.Drawing.Size(37, 17)
        Me.Label89.TabIndex = 71
        Me.Label89.Text = "Php."
        '
        'Label85
        '
        Me.Label85.AutoSize = True
        Me.Label85.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label85.Location = New System.Drawing.Point(22, 147)
        Me.Label85.Name = "Label85"
        Me.Label85.Size = New System.Drawing.Size(122, 17)
        Me.Label85.TabIndex = 59
        Me.Label85.Text = "Equivalent point :"
        '
        'newpromoequivprice
        '
        Me.newpromoequivprice.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.newpromoequivprice.Location = New System.Drawing.Point(195, 171)
        Me.newpromoequivprice.MaxLength = 3
        Me.newpromoequivprice.Name = "newpromoequivprice"
        Me.newpromoequivprice.Size = New System.Drawing.Size(133, 23)
        Me.newpromoequivprice.TabIndex = 4
        '
        'newpromoequivpoints
        '
        Me.newpromoequivpoints.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.newpromoequivpoints.Location = New System.Drawing.Point(195, 141)
        Me.newpromoequivpoints.MaxLength = 3
        Me.newpromoequivpoints.Name = "newpromoequivpoints"
        Me.newpromoequivpoints.Size = New System.Drawing.Size(133, 23)
        Me.newpromoequivpoints.TabIndex = 3
        '
        'Label88
        '
        Me.Label88.AutoSize = True
        Me.Label88.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label88.Location = New System.Drawing.Point(22, 177)
        Me.Label88.Name = "Label88"
        Me.Label88.Size = New System.Drawing.Size(76, 17)
        Me.Label88.TabIndex = 61
        Me.Label88.Text = "Php Price :"
        '
        'grouploadlist
        '
        Me.grouploadlist.Controls.Add(Me.refreshloadbtn)
        Me.grouploadlist.Controls.Add(Me.Label83)
        Me.grouploadlist.Controls.Add(Me.deleteloadbtn)
        Me.grouploadlist.Controls.Add(Me.dvload)
        Me.grouploadlist.Location = New System.Drawing.Point(9, 59)
        Me.grouploadlist.Name = "grouploadlist"
        Me.grouploadlist.Size = New System.Drawing.Size(621, 495)
        Me.grouploadlist.TabIndex = 79
        Me.grouploadlist.TabStop = False
        '
        'refreshloadbtn
        '
        Me.refreshloadbtn.Location = New System.Drawing.Point(188, 424)
        Me.refreshloadbtn.Name = "refreshloadbtn"
        Me.refreshloadbtn.Size = New System.Drawing.Size(200, 47)
        Me.refreshloadbtn.TabIndex = 77
        Me.refreshloadbtn.Text = "Refresh"
        Me.refreshloadbtn.UseVisualStyleBackColor = True
        '
        'Label83
        '
        Me.Label83.Font = New System.Drawing.Font("Century Gothic", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label83.ForeColor = System.Drawing.SystemColors.Highlight
        Me.Label83.Location = New System.Drawing.Point(17, 20)
        Me.Label83.Name = "Label83"
        Me.Label83.Size = New System.Drawing.Size(577, 38)
        Me.Label83.TabIndex = 50
        Me.Label83.Text = "Load list"
        Me.Label83.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'deleteloadbtn
        '
        Me.deleteloadbtn.Location = New System.Drawing.Point(394, 424)
        Me.deleteloadbtn.Name = "deleteloadbtn"
        Me.deleteloadbtn.Size = New System.Drawing.Size(200, 47)
        Me.deleteloadbtn.TabIndex = 74
        Me.deleteloadbtn.Text = "Delete"
        Me.deleteloadbtn.UseVisualStyleBackColor = True
        '
        'dvload
        '
        Me.dvload.AllowUserToAddRows = False
        Me.dvload.AllowUserToDeleteRows = False
        Me.dvload.BackgroundColor = System.Drawing.Color.White
        Me.dvload.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dvload.GridColor = System.Drawing.Color.DeepSkyBlue
        Me.dvload.Location = New System.Drawing.Point(17, 61)
        Me.dvload.Name = "dvload"
        Me.dvload.ReadOnly = True
        DataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle15.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle15.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle15.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle15.SelectionBackColor = System.Drawing.Color.DeepSkyBlue
        DataGridViewCellStyle15.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dvload.RowHeadersDefaultCellStyle = DataGridViewCellStyle15
        Me.dvload.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dvload.Size = New System.Drawing.Size(577, 335)
        Me.dvload.TabIndex = 34
        '
        'BunifuSeparator2
        '
        Me.BunifuSeparator2.BackColor = System.Drawing.Color.Transparent
        Me.BunifuSeparator2.LineColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(105, Byte), Integer))
        Me.BunifuSeparator2.LineThickness = 4
        Me.BunifuSeparator2.Location = New System.Drawing.Point(566, 48)
        Me.BunifuSeparator2.Margin = New System.Windows.Forms.Padding(4)
        Me.BunifuSeparator2.Name = "BunifuSeparator2"
        Me.BunifuSeparator2.Size = New System.Drawing.Size(156, 540)
        Me.BunifuSeparator2.TabIndex = 80
        Me.BunifuSeparator2.Transparency = 255
        Me.BunifuSeparator2.Vertical = True
        '
        'systempanel
        '
        Me.systempanel.BackColor = System.Drawing.SystemColors.Control
        Me.systempanel.Controls.Add(Me.TabControl1)
        Me.systempanel.Location = New System.Drawing.Point(155, 48)
        Me.systempanel.Name = "systempanel"
        Me.systempanel.Size = New System.Drawing.Size(1211, 691)
        Me.systempanel.TabIndex = 9
        '
        'timerofbackup
        '
        Me.timerofbackup.Enabled = True
        Me.timerofbackup.Interval = 60000
        '
        'StatusStrip1
        '
        Me.StatusStrip1.BackColor = System.Drawing.Color.DodgerBlue
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripStatusLabel1, Me.logonas, Me.ToolStripStatusLabel2, Me.accesslevel, Me.ToolStripStatusLabel3, Me.dateme, Me.ToolStripStatusLabel4, Me.timeme, Me.ToolStripStatusLabel5, Me.computernumber, Me.ToolStripStatusLabel6, Me.onlinepc, Me.ToolStripStatusLabel7, Me.offlinepc, Me.ToolStripStatusLabel9, Me.selectedpc, Me.ToolStripStatusLabel10, Me.registeredpc, Me.ToolStripStatusLabel8, Me.unregisteredpc})
        Me.StatusStrip1.Location = New System.Drawing.Point(155, 742)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(1211, 26)
        Me.StatusStrip1.TabIndex = 10
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'ToolStripStatusLabel1
        '
        Me.ToolStripStatusLabel1.Name = "ToolStripStatusLabel1"
        Me.ToolStripStatusLabel1.Size = New System.Drawing.Size(61, 21)
        Me.ToolStripStatusLabel1.Text = "Logon as :"
        '
        'logonas
        '
        Me.logonas.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.logonas.ForeColor = System.Drawing.Color.White
        Me.logonas.Name = "logonas"
        Me.logonas.Size = New System.Drawing.Size(62, 21)
        Me.logonas.Text = "Admin"
        '
        'ToolStripStatusLabel2
        '
        Me.ToolStripStatusLabel2.Name = "ToolStripStatusLabel2"
        Me.ToolStripStatusLabel2.Size = New System.Drawing.Size(76, 21)
        Me.ToolStripStatusLabel2.Text = "Access level :"
        '
        'accesslevel
        '
        Me.accesslevel.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.accesslevel.ForeColor = System.Drawing.Color.White
        Me.accesslevel.Name = "accesslevel"
        Me.accesslevel.Size = New System.Drawing.Size(72, 21)
        Me.accesslevel.Text = "Superior"
        '
        'ToolStripStatusLabel3
        '
        Me.ToolStripStatusLabel3.Name = "ToolStripStatusLabel3"
        Me.ToolStripStatusLabel3.Size = New System.Drawing.Size(37, 21)
        Me.ToolStripStatusLabel3.Text = "Date :"
        '
        'dateme
        '
        Me.dateme.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dateme.ForeColor = System.Drawing.Color.White
        Me.dateme.Name = "dateme"
        Me.dateme.Size = New System.Drawing.Size(16, 21)
        Me.dateme.Text = "-"
        '
        'ToolStripStatusLabel4
        '
        Me.ToolStripStatusLabel4.Name = "ToolStripStatusLabel4"
        Me.ToolStripStatusLabel4.Size = New System.Drawing.Size(39, 21)
        Me.ToolStripStatusLabel4.Text = "Time :"
        '
        'timeme
        '
        Me.timeme.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.timeme.ForeColor = System.Drawing.Color.White
        Me.timeme.Name = "timeme"
        Me.timeme.Size = New System.Drawing.Size(16, 21)
        Me.timeme.Text = "-"
        '
        'ToolStripStatusLabel5
        '
        Me.ToolStripStatusLabel5.Name = "ToolStripStatusLabel5"
        Me.ToolStripStatusLabel5.Size = New System.Drawing.Size(72, 21)
        Me.ToolStripStatusLabel5.Text = "Total count :"
        '
        'computernumber
        '
        Me.computernumber.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.computernumber.Name = "computernumber"
        Me.computernumber.Size = New System.Drawing.Size(19, 21)
        Me.computernumber.Text = "0"
        '
        'ToolStripStatusLabel6
        '
        Me.ToolStripStatusLabel6.Name = "ToolStripStatusLabel6"
        Me.ToolStripStatusLabel6.Size = New System.Drawing.Size(66, 21)
        Me.ToolStripStatusLabel6.Text = "Online PC :"
        '
        'onlinepc
        '
        Me.onlinepc.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.onlinepc.ForeColor = System.Drawing.Color.White
        Me.onlinepc.Name = "onlinepc"
        Me.onlinepc.Size = New System.Drawing.Size(19, 21)
        Me.onlinepc.Text = "0"
        '
        'ToolStripStatusLabel7
        '
        Me.ToolStripStatusLabel7.Name = "ToolStripStatusLabel7"
        Me.ToolStripStatusLabel7.Size = New System.Drawing.Size(67, 21)
        Me.ToolStripStatusLabel7.Text = "Offline PC :"
        '
        'offlinepc
        '
        Me.offlinepc.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.offlinepc.ForeColor = System.Drawing.Color.Red
        Me.offlinepc.Name = "offlinepc"
        Me.offlinepc.Size = New System.Drawing.Size(19, 21)
        Me.offlinepc.Text = "0"
        '
        'ToolStripStatusLabel9
        '
        Me.ToolStripStatusLabel9.Name = "ToolStripStatusLabel9"
        Me.ToolStripStatusLabel9.Size = New System.Drawing.Size(75, 21)
        Me.ToolStripStatusLabel9.Text = "Selected PC :"
        '
        'selectedpc
        '
        Me.selectedpc.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.selectedpc.ForeColor = System.Drawing.Color.White
        Me.selectedpc.Name = "selectedpc"
        Me.selectedpc.Size = New System.Drawing.Size(19, 21)
        Me.selectedpc.Text = "1"
        '
        'ToolStripStatusLabel10
        '
        Me.ToolStripStatusLabel10.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripStatusLabel10.ForeColor = System.Drawing.Color.Black
        Me.ToolStripStatusLabel10.Name = "ToolStripStatusLabel10"
        Me.ToolStripStatusLabel10.Size = New System.Drawing.Size(83, 21)
        Me.ToolStripStatusLabel10.Text = "Registered PC:"
        '
        'registeredpc
        '
        Me.registeredpc.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.registeredpc.ForeColor = System.Drawing.Color.White
        Me.registeredpc.Name = "registeredpc"
        Me.registeredpc.Size = New System.Drawing.Size(19, 21)
        Me.registeredpc.Text = "0"
        '
        'ToolStripStatusLabel8
        '
        Me.ToolStripStatusLabel8.Name = "ToolStripStatusLabel8"
        Me.ToolStripStatusLabel8.Size = New System.Drawing.Size(98, 21)
        Me.ToolStripStatusLabel8.Text = "Unregistered PC :"
        '
        'unregisteredpc
        '
        Me.unregisteredpc.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.unregisteredpc.ForeColor = System.Drawing.Color.Maroon
        Me.unregisteredpc.Name = "unregisteredpc"
        Me.unregisteredpc.Size = New System.Drawing.Size(19, 21)
        Me.unregisteredpc.Text = "0"
        '
        'realtimeme
        '
        Me.realtimeme.Enabled = True
        Me.realtimeme.Interval = 1000
        '
        'timerpanel
        '
        Me.timerpanel.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.timerpanel.Controls.Add(Me.Label105)
        Me.timerpanel.Controls.Add(Me.Label104)
        Me.timerpanel.Controls.Add(Me.Label103)
        Me.timerpanel.Controls.Add(Me.Label102)
        Me.timerpanel.Controls.Add(Me.Label101)
        Me.timerpanel.Controls.Add(Me.Label100)
        Me.timerpanel.Controls.Add(Me.Label98)
        Me.timerpanel.Controls.Add(Me.headergrouper)
        Me.timerpanel.Location = New System.Drawing.Point(155, 47)
        Me.timerpanel.Name = "timerpanel"
        Me.timerpanel.Size = New System.Drawing.Size(1211, 691)
        Me.timerpanel.TabIndex = 11
        '
        'Label105
        '
        Me.Label105.BackColor = System.Drawing.Color.OrangeRed
        Me.Label105.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label105.Location = New System.Drawing.Point(847, 3)
        Me.Label105.Name = "Label105"
        Me.Label105.Size = New System.Drawing.Size(154, 25)
        Me.Label105.TabIndex = 33
        Me.Label105.Text = "Remarks"
        Me.Label105.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label104
        '
        Me.Label104.BackColor = System.Drawing.Color.OrangeRed
        Me.Label104.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label104.Location = New System.Drawing.Point(711, 3)
        Me.Label104.Name = "Label104"
        Me.Label104.Size = New System.Drawing.Size(150, 25)
        Me.Label104.TabIndex = 33
        Me.Label104.Text = "Account name"
        Me.Label104.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label103
        '
        Me.Label103.BackColor = System.Drawing.Color.OrangeRed
        Me.Label103.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label103.Location = New System.Drawing.Point(570, 3)
        Me.Label103.Name = "Label103"
        Me.Label103.Size = New System.Drawing.Size(150, 25)
        Me.Label103.TabIndex = 32
        Me.Label103.Text = "Remaining time"
        Me.Label103.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label102
        '
        Me.Label102.BackColor = System.Drawing.Color.OrangeRed
        Me.Label102.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label102.Location = New System.Drawing.Point(426, 3)
        Me.Label102.Name = "Label102"
        Me.Label102.Size = New System.Drawing.Size(150, 25)
        Me.Label102.TabIndex = 31
        Me.Label102.Text = "Used time"
        Me.Label102.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label101
        '
        Me.Label101.BackColor = System.Drawing.Color.OrangeRed
        Me.Label101.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label101.Location = New System.Drawing.Point(298, 3)
        Me.Label101.Name = "Label101"
        Me.Label101.Size = New System.Drawing.Size(129, 25)
        Me.Label101.TabIndex = 30
        Me.Label101.Text = "Login time"
        Me.Label101.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label100
        '
        Me.Label100.BackColor = System.Drawing.Color.OrangeRed
        Me.Label100.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label100.Location = New System.Drawing.Point(144, 3)
        Me.Label100.Name = "Label100"
        Me.Label100.Size = New System.Drawing.Size(148, 25)
        Me.Label100.TabIndex = 30
        Me.Label100.Text = "Status"
        Me.Label100.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label98
        '
        Me.Label98.BackColor = System.Drawing.Color.OrangeRed
        Me.Label98.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label98.Location = New System.Drawing.Point(2, 3)
        Me.Label98.Name = "Label98"
        Me.Label98.Size = New System.Drawing.Size(145, 25)
        Me.Label98.TabIndex = 27
        Me.Label98.Text = "Computer no."
        Me.Label98.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'headergrouper
        '
        Me.headergrouper.BackColor = System.Drawing.Color.OrangeRed
        Me.headergrouper.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.headergrouper.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.headergrouper.Location = New System.Drawing.Point(0, 0)
        Me.headergrouper.Name = "headergrouper"
        Me.headergrouper.Size = New System.Drawing.Size(1004, 30)
        Me.headergrouper.TabIndex = 34
        Me.headergrouper.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'computerregistrytimer
        '
        '
        'keylog
        '
        '
        'TextBox5
        '
        Me.TextBox5.BackColor = System.Drawing.Color.DodgerBlue
        Me.TextBox5.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TextBox5.Font = New System.Drawing.Font("Century Gothic", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox5.ForeColor = System.Drawing.Color.White
        Me.TextBox5.Location = New System.Drawing.Point(231, 249)
        Me.TextBox5.Name = "TextBox5"
        Me.TextBox5.ReadOnly = True
        Me.TextBox5.Size = New System.Drawing.Size(39, 19)
        Me.TextBox5.TabIndex = 179
        Me.TextBox5.Text = "pts."
        '
        'TextBox6
        '
        Me.TextBox6.BackColor = System.Drawing.Color.DodgerBlue
        Me.TextBox6.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox6.ForeColor = System.Drawing.Color.Black
        Me.TextBox6.Location = New System.Drawing.Point(163, 183)
        Me.TextBox6.Name = "TextBox6"
        Me.TextBox6.ReadOnly = True
        Me.TextBox6.Size = New System.Drawing.Size(109, 27)
        Me.TextBox6.TabIndex = 180
        Me.TextBox6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TextBox7
        '
        Me.TextBox7.BackColor = System.Drawing.Color.DodgerBlue
        Me.TextBox7.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox7.ForeColor = System.Drawing.Color.Black
        Me.TextBox7.Location = New System.Drawing.Point(163, 215)
        Me.TextBox7.Name = "TextBox7"
        Me.TextBox7.ReadOnly = True
        Me.TextBox7.Size = New System.Drawing.Size(109, 27)
        Me.TextBox7.TabIndex = 181
        Me.TextBox7.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TextBox8
        '
        Me.TextBox8.BackColor = System.Drawing.Color.DodgerBlue
        Me.TextBox8.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox8.ForeColor = System.Drawing.Color.Black
        Me.TextBox8.Location = New System.Drawing.Point(163, 246)
        Me.TextBox8.Name = "TextBox8"
        Me.TextBox8.ReadOnly = True
        Me.TextBox8.Size = New System.Drawing.Size(109, 27)
        Me.TextBox8.TabIndex = 182
        Me.TextBox8.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TextBox9
        '
        Me.TextBox9.BackColor = System.Drawing.Color.DodgerBlue
        Me.TextBox9.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox9.ForeColor = System.Drawing.Color.Black
        Me.TextBox9.Location = New System.Drawing.Point(163, 308)
        Me.TextBox9.Name = "TextBox9"
        Me.TextBox9.ReadOnly = True
        Me.TextBox9.Size = New System.Drawing.Size(109, 27)
        Me.TextBox9.TabIndex = 184
        Me.TextBox9.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TextBox10
        '
        Me.TextBox10.BackColor = System.Drawing.Color.DodgerBlue
        Me.TextBox10.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox10.ForeColor = System.Drawing.Color.Black
        Me.TextBox10.Location = New System.Drawing.Point(163, 277)
        Me.TextBox10.Name = "TextBox10"
        Me.TextBox10.ReadOnly = True
        Me.TextBox10.Size = New System.Drawing.Size(109, 27)
        Me.TextBox10.TabIndex = 183
        Me.TextBox10.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'GUI
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1366, 768)
        Me.Controls.Add(Me.accountmngtpanel)
        Me.Controls.Add(Me.systempanel)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.maincontrolpanel)
        Me.Controls.Add(Me.header)
        Me.Controls.Add(Me.timerpanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "GUI"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "MainGUI"
        Me.mainsettab.ResumeLayout(False)
        Me.TabControl3.ResumeLayout(False)
        Me.Gentab.ResumeLayout(False)
        Me.groupgeneralsettings.ResumeLayout(False)
        Me.groupgeneralsettings.PerformLayout()
        CType(Me.dvgensettings, System.ComponentModel.ISupportInitialize).EndInit()
        Me.contab.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.groupautobackup.ResumeLayout(False)
        Me.groupautobackup.PerformLayout()
        Me.groupsuperuser.ResumeLayout(False)
        Me.groupsuperuser.PerformLayout()
        Me.Nettab.ResumeLayout(False)
        Me.Nettab.PerformLayout()
        CType(Me.dvnetworks, System.ComponentModel.ISupportInitialize).EndInit()
        Me.maincontrolpanel.ResumeLayout(False)
        Me.accountsettab.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        Me.groupaccountlist.ResumeLayout(False)
        CType(Me.dvsystemaccounts, System.ComponentModel.ISupportInitialize).EndInit()
        Me.groupcreateaccount.ResumeLayout(False)
        Me.groupcreateaccount.PerformLayout()
        Me.header.ResumeLayout(False)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.accountmngtpanel.ResumeLayout(False)
        Me.TabControl2.ResumeLayout(False)
        Me.TabPage3.ResumeLayout(False)
        Me.manageacctpanel.ResumeLayout(False)
        Me.manageacctpanel.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.showinboxbtn, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deleteaccountbtn, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.resetpassaccountbtn, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock33, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock34, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock35, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock36, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock37, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock38, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock39, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock40, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock17, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock18, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock19, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock20, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock21, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock22, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock23, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock24, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock25, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock26, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock27, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock28, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock29, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock30, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock31, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock32, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock9, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock10, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock11, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock12, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock13, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock14, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock15, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock16, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock5, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock6, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock7, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock8, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock3, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock4, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock2, System.ComponentModel.ISupportInitialize).EndInit()
        'CType(Me.AxWinsock1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dvinbox, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage1.ResumeLayout(False)
        Me.createaccountpanel.ResumeLayout(False)
        Me.createaccountpanel.PerformLayout()
        CType(Me.searchclient, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage2.ResumeLayout(False)
        Me.statisticspanel.ResumeLayout(False)
        Me.salesinventorypanel.ResumeLayout(False)
        Me.groupincomeselector.ResumeLayout(False)
        Me.groupincomeselector.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        CType(Me.dvsalesreport, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabControl1.ResumeLayout(False)
        Me.drawertab.ResumeLayout(False)
        Me.loadtab.ResumeLayout(False)
        Me.grouploadadd.ResumeLayout(False)
        Me.grouploadadd.PerformLayout()
        Me.grouploadlist.ResumeLayout(False)
        CType(Me.dvload, System.ComponentModel.ISupportInitialize).EndInit()
        Me.systempanel.ResumeLayout(False)
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.timerpanel.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents goviewbtn As Button
    Friend WithEvents totaltransaction As Label
    Friend WithEvents totalpoints As Label
    Friend WithEvents totalminute As Label
    Friend WithEvents mainsettab As TabPage
    Friend WithEvents Label82 As Label
    Friend WithEvents totalsale As Label
    Friend WithEvents todate As DateTimePicker
    Friend WithEvents Label34 As Label
    Friend WithEvents fromdate As DateTimePicker
    Friend WithEvents createnewacctbtn As Button
    Friend WithEvents newacctaccesslevel As ComboBox
    Friend WithEvents Label52 As Label
    Friend WithEvents newacctpassword2 As TextBox
    Friend WithEvents Label49 As Label
    Friend WithEvents newacctpassword1 As TextBox
    Friend WithEvents maincontrolpanel As Panel
    Friend WithEvents acctmngtbtn As Bunifu.Framework.UI.BunifuTileButton
    Friend WithEvents timerbtn As Bunifu.Framework.UI.BunifuTileButton
    Friend WithEvents Label50 As Label
    Friend WithEvents newacctusername As TextBox
    Friend WithEvents Label51 As Label
    Friend WithEvents newacctbday As DateTimePicker
    Friend WithEvents Label48 As Label
    Friend WithEvents newaccttinnumb As TextBox
    Friend WithEvents Label47 As Label
    Friend WithEvents newacctaddress As TextBox
    Friend WithEvents Label46 As Label
    Friend WithEvents newacctfullname As TextBox
    Friend WithEvents Label57 As Label
    Friend WithEvents accountsettab As TabPage
    Friend WithEvents Panel4 As Panel
    Friend WithEvents BunifuFlatButton1 As Bunifu.Framework.UI.BunifuFlatButton
    Friend WithEvents Label56 As Label
    Friend WithEvents Label61 As Label
    Friend WithEvents Label33 As Label
    Friend WithEvents totalprice As TextBox
    Friend WithEvents totaltime As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents unitprice As TextBox
    Friend WithEvents equivalenttime As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents loadquantity As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents promoselector As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents header As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents minimizedbtn As Bunifu.Framework.UI.BunifuTileButton
    Friend WithEvents closebtn As Bunifu.Framework.UI.BunifuTileButton
    Friend WithEvents accountmngtpanel As Panel
    Friend WithEvents manageacctpanel As Panel
    Friend WithEvents Label17 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents statisticspanel As Panel
    Friend WithEvents Label41 As Label
    Friend WithEvents createaccountpanel As Panel
    Friend WithEvents registernowbtn As Bunifu.Framework.UI.BunifuTileButton
    Friend WithEvents secanswer As TextBox
    Friend WithEvents Label29 As Label
    Friend WithEvents Label28 As Label
    Friend WithEvents secquestion As ComboBox
    Friend WithEvents pass2 As TextBox
    Friend WithEvents Label27 As Label
    Friend WithEvents pass1 As TextBox
    Friend WithEvents Label26 As Label
    Friend WithEvents username As TextBox
    Friend WithEvents Label25 As Label
    Friend WithEvents Label24 As Label
    Friend WithEvents Label23 As Label
    Friend WithEvents bdate As DateTimePicker
    Friend WithEvents lname As TextBox
    Friend WithEvents Label22 As Label
    Friend WithEvents mname As TextBox
    Friend WithEvents Label21 As Label
    Friend WithEvents fname As TextBox
    Friend WithEvents Label20 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents dragger As Bunifu.Framework.UI.BunifuDragControl
    Friend WithEvents salesinventorypanel As Panel
    Friend WithEvents Label31 As Label
    Friend WithEvents accountselector As ComboBox
    Friend WithEvents Label30 As Label
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents drawertab As TabPage
    Friend WithEvents systempanel As Panel
    Friend WithEvents groupcreateaccount As GroupBox
    Friend WithEvents FolderBrowserDialog1 As FolderBrowserDialog
    Friend WithEvents timerofbackup As Timer
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents ToolStripStatusLabel1 As ToolStripStatusLabel
    Friend WithEvents logonas As ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel2 As ToolStripStatusLabel
    Friend WithEvents accesslevel As ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel3 As ToolStripStatusLabel
    Friend WithEvents dateme As ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel4 As ToolStripStatusLabel
    Friend WithEvents timeme As ToolStripStatusLabel
    Friend WithEvents realtimeme As Timer
    Friend WithEvents groupincomeselector As GroupBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label32 As Label
    Friend WithEvents dvsalesreport As DataGridView
    Friend WithEvents totalrecords As Label
    Friend WithEvents deducttransaction As Label
    Friend WithEvents loaduptransaction As Label
    Friend WithEvents deductamount As Label
    Friend WithEvents TotalAmount As Label
    Friend WithEvents Label96 As Label
    Friend WithEvents Label95 As Label
    Friend WithEvents Label94 As Label
    Friend WithEvents Label54 As Label
    Friend WithEvents Label45 As Label
    Friend WithEvents Label44 As Label
    Friend WithEvents Label42 As Label
    Friend WithEvents Label36 As Label
    Friend WithEvents topme As Label
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents timerpanel As Panel
    Friend WithEvents Label98 As Label
    Friend WithEvents Label101 As Label
    Friend WithEvents Label100 As Label
    Friend WithEvents Label103 As Label
    Friend WithEvents Label102 As Label
    Friend WithEvents Label105 As Label
    Friend WithEvents Label104 As Label
    Friend WithEvents headergrouper As Label
    Friend WithEvents TabControl2 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents searchtxt As TextBox
    Friend WithEvents searchtoselector As ComboBox
    Friend WithEvents ToolStripStatusLabel5 As ToolStripStatusLabel
    Friend WithEvents computernumber As ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel6 As ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel7 As ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel9 As ToolStripStatusLabel
    Friend WithEvents selectedpc As ToolStripStatusLabel
    Friend WithEvents equivpoints As TextBox
    Friend WithEvents Label97 As Label
    Friend WithEvents Label107 As Label
    Friend WithEvents Label106 As Label
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents loaddownbtn As Bunifu.Framework.UI.BunifuFlatButton
    Friend WithEvents loadupbtn As Bunifu.Framework.UI.BunifuFlatButton
    Friend WithEvents searchclient As DataGridView
    Friend WithEvents statusselector As ComboBox
    Friend WithEvents activationselector As ComboBox
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents refreshlist As Button
    Friend WithEvents searchbtn As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents recordcount As Label
    Friend WithEvents dvinbox As DataGridView
    Friend WithEvents displayid As TextBox
    Friend WithEvents Label108 As Label
    Friend WithEvents activationswitch As Bunifu.Framework.UI.BunifuSwitch
    Friend WithEvents Label16 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents displaydatecreated As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents statusswitch As Bunifu.Framework.UI.BunifuSwitch
    Friend WithEvents Label13 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents displaypoints As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents displayload As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents displayfullname As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents displayusername As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents tagme As Label
    Friend WithEvents asof As Label
    Friend WithEvents todayincomebtn As Button
    Friend WithEvents User As Bunifu.Framework.UI.BunifuTileButton
    Friend WithEvents computerregistrytimer As Timer
    Friend WithEvents ToolStripStatusLabel8 As ToolStripStatusLabel
    Friend WithEvents unregisteredpc As ToolStripStatusLabel
    Friend WithEvents AxWinsock1 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock33 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock34 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock35 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock36 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock37 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock38 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock39 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock40 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock17 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock18 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock19 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock20 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock21 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock22 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock23 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock24 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock25 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock26 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock27 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock28 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock29 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock30 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock31 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock32 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock9 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock10 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock11 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock12 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock13 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock14 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock15 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock16 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock5 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock6 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock7 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock8 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock3 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock4 As AxMSWinsockLib.AxWinsock
    Friend WithEvents AxWinsock2 As AxMSWinsockLib.AxWinsock
    Friend WithEvents onlinepc As ToolStripStatusLabel
    Friend WithEvents offlinepc As ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel10 As ToolStripStatusLabel
    Friend WithEvents registeredpc As ToolStripStatusLabel
    Friend WithEvents displaypassword As TextBox
    Friend WithEvents BunifuSeparator4 As Bunifu.Framework.UI.BunifuSeparator
    Friend WithEvents BunifuSeparator5 As Bunifu.Framework.UI.BunifuSeparator
    Friend WithEvents BunifuSeparator6 As Bunifu.Framework.UI.BunifuSeparator
    Friend WithEvents keylog As Timer
    Friend WithEvents lockbtn As Bunifu.Framework.UI.BunifuTileButton
    Friend WithEvents loadtab As TabPage
    Friend WithEvents Label80 As Label
    Friend WithEvents grouploadadd As GroupBox
    Friend WithEvents addnewloadbtn As Button
    Friend WithEvents loadreference As TextBox
    Friend WithEvents Label84 As Label
    Friend WithEvents Label92 As Label
    Friend WithEvents newpromoname As TextBox
    Friend WithEvents Label87 As Label
    Friend WithEvents Label91 As Label
    Friend WithEvents Label86 As Label
    Friend WithEvents Label90 As Label
    Friend WithEvents newpromoequivload As TextBox
    Friend WithEvents Label89 As Label
    Friend WithEvents Label85 As Label
    Friend WithEvents newpromoequivprice As TextBox
    Friend WithEvents newpromoequivpoints As TextBox
    Friend WithEvents Label88 As Label
    Friend WithEvents grouploadlist As GroupBox
    Friend WithEvents refreshloadbtn As Button
    Friend WithEvents Label83 As Label
    Friend WithEvents deleteloadbtn As Button
    Friend WithEvents dvload As DataGridView
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents showinboxbtn As PictureBox
    Friend WithEvents deleteaccountbtn As PictureBox
    Friend WithEvents resetpassaccountbtn As PictureBox
    Friend WithEvents Label37 As Label
    Friend WithEvents Label35 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents TabControl3 As TabControl
    Friend WithEvents Gentab As TabPage
    Friend WithEvents groupgeneralsettings As GroupBox
    Friend WithEvents Label93 As Label
    Friend WithEvents Label79 As Label
    Friend WithEvents updategensetbtn As Button
    Friend WithEvents Label68 As Label
    Friend WithEvents guiport As TextBox
    Friend WithEvents Label70 As Label
    Friend WithEvents Label67 As Label
    Friend WithEvents guiipaddress As TextBox
    Friend WithEvents Label65 As Label
    Friend WithEvents Label63 As Label
    Friend WithEvents warningtime As TextBox
    Friend WithEvents Label64 As Label
    Friend WithEvents comshopname As TextBox
    Friend WithEvents Label62 As Label
    Friend WithEvents Label59 As Label
    Friend WithEvents minload As TextBox
    Friend WithEvents Label58 As Label
    Friend WithEvents Label55 As Label
    Friend WithEvents loginbanner As TextBox
    Friend WithEvents Label53 As Label
    Friend WithEvents dvgensettings As DataGridView
    Friend WithEvents contab As TabPage
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents autobackup As CheckBox
    Friend WithEvents GroupBox5 As GroupBox
    Friend WithEvents disconnectdbbtn As Button
    Friend WithEvents connectdbbtn As Button
    Friend WithEvents dbpasswordtxt As TextBox
    Friend WithEvents Label72 As Label
    Friend WithEvents dbusernametxt As TextBox
    Friend WithEvents Label74 As Label
    Friend WithEvents dbiptxt As TextBox
    Friend WithEvents Label77 As Label
    Friend WithEvents dbconnectionstat As Label
    Friend WithEvents Label81 As Label
    Friend WithEvents updateregistrybtn As Button
    Friend WithEvents groupautobackup As GroupBox
    Friend WithEvents timetag As Label
    Friend WithEvents backupbtn As Button
    Friend WithEvents backupfindloc As Button
    Friend WithEvents Label78 As Label
    Friend WithEvents backuplocation As TextBox
    Friend WithEvents Label75 As Label
    Friend WithEvents backuptime As TextBox
    Friend WithEvents Label76 As Label
    Friend WithEvents groupsuperuser As GroupBox
    Friend WithEvents superpassword As TextBox
    Friend WithEvents Label71 As Label
    Friend WithEvents superusername As TextBox
    Friend WithEvents Label73 As Label
    Friend WithEvents Nettab As TabPage
    Friend WithEvents dvnetworks As DataGridView
    Friend WithEvents deletecomp As Button
    Friend WithEvents refreshcompregistry As Button
    Friend WithEvents comprecord As Label
    Friend WithEvents groupaccountlist As GroupBox
    Friend WithEvents Label60 As Label
    Friend WithEvents dvsystemaccounts As DataGridView
    Friend WithEvents deleteacctbtn As Button
    Friend WithEvents Refreshrecbtn As Button
    Friend WithEvents BunifuSeparator1 As Bunifu.Framework.UI.BunifuSeparator
    Friend WithEvents BunifuSeparator2 As Bunifu.Framework.UI.BunifuSeparator
    Friend WithEvents TextBox5 As TextBox
    Friend WithEvents TextBox6 As TextBox
    Friend WithEvents TextBox9 As TextBox
    Friend WithEvents TextBox10 As TextBox
    Friend WithEvents TextBox8 As TextBox
    Friend WithEvents TextBox7 As TextBox
End Class
