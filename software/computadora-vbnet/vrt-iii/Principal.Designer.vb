<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Principal
    Inherits System.Windows.Forms.Form
    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
                TripleDes.Dispose()
                gps.Dispose()
                sembradora.Dispose()
                motores.Dispose()
                band.Dispose()
                variableR.Dispose()
                numeros.Dispose()
                numeros2.Dispose()
                numeros3.Dispose()
                numeros4.Dispose()
                letras.Dispose()
                letras2.Dispose()
                letras3.Dispose()
                letras4.Dispose()

            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Dsigner.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.SerialPort1 = New System.IO.Ports.SerialPort(Me.components)
        Me.SerialPort2 = New System.IO.Ports.SerialPort(Me.components)
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GlControl1 = New OpenTK.GLControl()
        Me.TextBox9 = New System.Windows.Forms.TextBox()
        Me.TextBox11 = New System.Windows.Forms.TextBox()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.GroupBox51 = New System.Windows.Forms.GroupBox()
        Me.Button119 = New System.Windows.Forms.Button()
        Me.CheckBox108 = New System.Windows.Forms.CheckBox()
        Me.Button120 = New System.Windows.Forms.Button()
        Me.Label115 = New System.Windows.Forms.Label()
        Me.ComboBox24 = New System.Windows.Forms.ComboBox()
        Me.Label116 = New System.Windows.Forms.Label()
        Me.ComboBox25 = New System.Windows.Forms.ComboBox()
        Me.Button75 = New System.Windows.Forms.Button()
        Me.CheckBox12 = New System.Windows.Forms.CheckBox()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.ComboBox2 = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.GroupBox56 = New System.Windows.Forms.GroupBox()
        Me.CheckBox92 = New System.Windows.Forms.CheckBox()
        Me.CheckBox104 = New System.Windows.Forms.CheckBox()
        Me.CheckBox103 = New System.Windows.Forms.CheckBox()
        Me.ComboBox19 = New System.Windows.Forms.ComboBox()
        Me.Button105 = New System.Windows.Forms.Button()
        Me.Label93 = New System.Windows.Forms.Label()
        Me.TextBox83 = New System.Windows.Forms.TextBox()
        Me.Button100 = New System.Windows.Forms.Button()
        Me.Button101 = New System.Windows.Forms.Button()
        Me.Button102 = New System.Windows.Forms.Button()
        Me.Button103 = New System.Windows.Forms.Button()
        Me.Button104 = New System.Windows.Forms.Button()
        Me.Label91 = New System.Windows.Forms.Label()
        Me.TextBox82 = New System.Windows.Forms.TextBox()
        Me.Label92 = New System.Windows.Forms.Label()
        Me.GroupBox52 = New System.Windows.Forms.GroupBox()
        Me.Button99 = New System.Windows.Forms.Button()
        Me.Button98 = New System.Windows.Forms.Button()
        Me.TextBox81 = New System.Windows.Forms.TextBox()
        Me.TextBox80 = New System.Windows.Forms.TextBox()
        Me.GroupBox48 = New System.Windows.Forms.GroupBox()
        Me.RadioButton30 = New System.Windows.Forms.RadioButton()
        Me.GroupBox55 = New System.Windows.Forms.GroupBox()
        Me.Button76 = New System.Windows.Forms.Button()
        Me.RadioButton29 = New System.Windows.Forms.RadioButton()
        Me.GroupBox53 = New System.Windows.Forms.GroupBox()
        Me.GroupBox54 = New System.Windows.Forms.GroupBox()
        Me.Label90 = New System.Windows.Forms.Label()
        Me.Label89 = New System.Windows.Forms.Label()
        Me.TextBox79 = New System.Windows.Forms.TextBox()
        Me.Label44 = New System.Windows.Forms.Label()
        Me.TextBox78 = New System.Windows.Forms.TextBox()
        Me.Label43 = New System.Windows.Forms.Label()
        Me.RadioButton31 = New System.Windows.Forms.RadioButton()
        Me.RadioButton32 = New System.Windows.Forms.RadioButton()
        Me.GroupBox50 = New System.Windows.Forms.GroupBox()
        Me.Label114 = New System.Windows.Forms.Label()
        Me.TextBox100 = New System.Windows.Forms.TextBox()
        Me.Label113 = New System.Windows.Forms.Label()
        Me.Button118 = New System.Windows.Forms.Button()
        Me.TextBox99 = New System.Windows.Forms.TextBox()
        Me.Label112 = New System.Windows.Forms.Label()
        Me.RadioButton25 = New System.Windows.Forms.RadioButton()
        Me.RadioButton26 = New System.Windows.Forms.RadioButton()
        Me.GroupBox46 = New System.Windows.Forms.GroupBox()
        Me.GroupBox47 = New System.Windows.Forms.GroupBox()
        Me.TextBox14 = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.TextBox6 = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.CheckBox91 = New System.Windows.Forms.CheckBox()
        Me.CheckBox90 = New System.Windows.Forms.CheckBox()
        Me.CheckBox89 = New System.Windows.Forms.CheckBox()
        Me.GroupBox45 = New System.Windows.Forms.GroupBox()
        Me.RadioButton24 = New System.Windows.Forms.RadioButton()
        Me.RadioButton23 = New System.Windows.Forms.RadioButton()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.TextBox3 = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.TextBox2 = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.TabControl2 = New System.Windows.Forms.TabControl()
        Me.TabPage4 = New System.Windows.Forms.TabPage()
        Me.GroupBox59 = New System.Windows.Forms.GroupBox()
        Me.Button112 = New System.Windows.Forms.Button()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.GroupBox7 = New System.Windows.Forms.GroupBox()
        Me.ProgressBar3 = New System.Windows.Forms.ProgressBar()
        Me.Button108 = New System.Windows.Forms.Button()
        Me.TextBox4 = New System.Windows.Forms.TextBox()
        Me.GroupBox60 = New System.Windows.Forms.GroupBox()
        Me.ProgressBar4 = New System.Windows.Forms.ProgressBar()
        Me.Button113 = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.TabPage13 = New System.Windows.Forms.TabPage()
        Me.Label107 = New System.Windows.Forms.Label()
        Me.Button111 = New System.Windows.Forms.Button()
        Me.TextBox91 = New System.Windows.Forms.TextBox()
        Me.TabPage3 = New System.Windows.Forms.TabPage()
        Me.GroupBox6 = New System.Windows.Forms.GroupBox()
        Me.ProgressBar1 = New System.Windows.Forms.ProgressBar()
        Me.Button13 = New System.Windows.Forms.Button()
        Me.ListBox2 = New System.Windows.Forms.ListBox()
        Me.GroupBox29 = New System.Windows.Forms.GroupBox()
        Me.TabControl4 = New System.Windows.Forms.TabControl()
        Me.TabPage10 = New System.Windows.Forms.TabPage()
        Me.CheckBox106 = New System.Windows.Forms.CheckBox()
        Me.TextBox96 = New System.Windows.Forms.TextBox()
        Me.Label108 = New System.Windows.Forms.Label()
        Me.TextBox85 = New System.Windows.Forms.TextBox()
        Me.Label95 = New System.Windows.Forms.Label()
        Me.TextBox84 = New System.Windows.Forms.TextBox()
        Me.Label94 = New System.Windows.Forms.Label()
        Me.ComboBox17 = New System.Windows.Forms.ComboBox()
        Me.GroupBox33 = New System.Windows.Forms.GroupBox()
        Me.TextBox89 = New System.Windows.Forms.TextBox()
        Me.Label99 = New System.Windows.Forms.Label()
        Me.TextBox63 = New System.Windows.Forms.TextBox()
        Me.Label66 = New System.Windows.Forms.Label()
        Me.CheckBox79 = New System.Windows.Forms.CheckBox()
        Me.CheckBox80 = New System.Windows.Forms.CheckBox()
        Me.CheckBox81 = New System.Windows.Forms.CheckBox()
        Me.CheckBox82 = New System.Windows.Forms.CheckBox()
        Me.CheckBox83 = New System.Windows.Forms.CheckBox()
        Me.CheckBox84 = New System.Windows.Forms.CheckBox()
        Me.CheckBox85 = New System.Windows.Forms.CheckBox()
        Me.CheckBox86 = New System.Windows.Forms.CheckBox()
        Me.GroupBox32 = New System.Windows.Forms.GroupBox()
        Me.TextBox88 = New System.Windows.Forms.TextBox()
        Me.Label98 = New System.Windows.Forms.Label()
        Me.TextBox62 = New System.Windows.Forms.TextBox()
        Me.Label65 = New System.Windows.Forms.Label()
        Me.CheckBox71 = New System.Windows.Forms.CheckBox()
        Me.CheckBox72 = New System.Windows.Forms.CheckBox()
        Me.CheckBox73 = New System.Windows.Forms.CheckBox()
        Me.CheckBox74 = New System.Windows.Forms.CheckBox()
        Me.CheckBox75 = New System.Windows.Forms.CheckBox()
        Me.CheckBox76 = New System.Windows.Forms.CheckBox()
        Me.CheckBox77 = New System.Windows.Forms.CheckBox()
        Me.CheckBox78 = New System.Windows.Forms.CheckBox()
        Me.GroupBox31 = New System.Windows.Forms.GroupBox()
        Me.TextBox87 = New System.Windows.Forms.TextBox()
        Me.Label97 = New System.Windows.Forms.Label()
        Me.TextBox61 = New System.Windows.Forms.TextBox()
        Me.Label64 = New System.Windows.Forms.Label()
        Me.CheckBox63 = New System.Windows.Forms.CheckBox()
        Me.CheckBox64 = New System.Windows.Forms.CheckBox()
        Me.CheckBox65 = New System.Windows.Forms.CheckBox()
        Me.CheckBox66 = New System.Windows.Forms.CheckBox()
        Me.CheckBox67 = New System.Windows.Forms.CheckBox()
        Me.CheckBox68 = New System.Windows.Forms.CheckBox()
        Me.CheckBox69 = New System.Windows.Forms.CheckBox()
        Me.CheckBox70 = New System.Windows.Forms.CheckBox()
        Me.TextBox45 = New System.Windows.Forms.TextBox()
        Me.Label48 = New System.Windows.Forms.Label()
        Me.TextBox46 = New System.Windows.Forms.TextBox()
        Me.Label49 = New System.Windows.Forms.Label()
        Me.Button79 = New System.Windows.Forms.Button()
        Me.Button80 = New System.Windows.Forms.Button()
        Me.Button81 = New System.Windows.Forms.Button()
        Me.GroupBox30 = New System.Windows.Forms.GroupBox()
        Me.TextBox86 = New System.Windows.Forms.TextBox()
        Me.Label96 = New System.Windows.Forms.Label()
        Me.TextBox60 = New System.Windows.Forms.TextBox()
        Me.Label50 = New System.Windows.Forms.Label()
        Me.CheckBox34 = New System.Windows.Forms.CheckBox()
        Me.CheckBox56 = New System.Windows.Forms.CheckBox()
        Me.CheckBox57 = New System.Windows.Forms.CheckBox()
        Me.CheckBox58 = New System.Windows.Forms.CheckBox()
        Me.CheckBox59 = New System.Windows.Forms.CheckBox()
        Me.CheckBox60 = New System.Windows.Forms.CheckBox()
        Me.CheckBox61 = New System.Windows.Forms.CheckBox()
        Me.CheckBox62 = New System.Windows.Forms.CheckBox()
        Me.Button82 = New System.Windows.Forms.Button()
        Me.Button83 = New System.Windows.Forms.Button()
        Me.Button84 = New System.Windows.Forms.Button()
        Me.Label47 = New System.Windows.Forms.Label()
        Me.TextBox44 = New System.Windows.Forms.TextBox()
        Me.GroupBox34 = New System.Windows.Forms.GroupBox()
        Me.RadioButton15 = New System.Windows.Forms.RadioButton()
        Me.RadioButton16 = New System.Windows.Forms.RadioButton()
        Me.GroupBox36 = New System.Windows.Forms.GroupBox()
        Me.CheckBox87 = New System.Windows.Forms.CheckBox()
        Me.CheckBox88 = New System.Windows.Forms.CheckBox()
        Me.GroupBox37 = New System.Windows.Forms.GroupBox()
        Me.RadioButton21 = New System.Windows.Forms.RadioButton()
        Me.RadioButton22 = New System.Windows.Forms.RadioButton()
        Me.TextBox48 = New System.Windows.Forms.TextBox()
        Me.Label52 = New System.Windows.Forms.Label()
        Me.TabPage11 = New System.Windows.Forms.TabPage()
        Me.ComboBox15 = New System.Windows.Forms.ComboBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Button85 = New System.Windows.Forms.Button()
        Me.Button86 = New System.Windows.Forms.Button()
        Me.Button87 = New System.Windows.Forms.Button()
        Me.Label53 = New System.Windows.Forms.Label()
        Me.ListBox7 = New System.Windows.Forms.ListBox()
        Me.GroupBox38 = New System.Windows.Forms.GroupBox()
        Me.ComboBox9 = New System.Windows.Forms.ComboBox()
        Me.Label54 = New System.Windows.Forms.Label()
        Me.TextBox49 = New System.Windows.Forms.TextBox()
        Me.Label55 = New System.Windows.Forms.Label()
        Me.TextBox50 = New System.Windows.Forms.TextBox()
        Me.Label56 = New System.Windows.Forms.Label()
        Me.GroupBox39 = New System.Windows.Forms.GroupBox()
        Me.ComboBox10 = New System.Windows.Forms.ComboBox()
        Me.Label57 = New System.Windows.Forms.Label()
        Me.TextBox51 = New System.Windows.Forms.TextBox()
        Me.Label58 = New System.Windows.Forms.Label()
        Me.TextBox52 = New System.Windows.Forms.TextBox()
        Me.Label59 = New System.Windows.Forms.Label()
        Me.GroupBox40 = New System.Windows.Forms.GroupBox()
        Me.ComboBox11 = New System.Windows.Forms.ComboBox()
        Me.Label60 = New System.Windows.Forms.Label()
        Me.TextBox53 = New System.Windows.Forms.TextBox()
        Me.Label61 = New System.Windows.Forms.Label()
        Me.TextBox54 = New System.Windows.Forms.TextBox()
        Me.Label62 = New System.Windows.Forms.Label()
        Me.Button88 = New System.Windows.Forms.Button()
        Me.Button89 = New System.Windows.Forms.Button()
        Me.TextBox55 = New System.Windows.Forms.TextBox()
        Me.Button90 = New System.Windows.Forms.Button()
        Me.Label63 = New System.Windows.Forms.Label()
        Me.ListBox8 = New System.Windows.Forms.ListBox()
        Me.GroupBox41 = New System.Windows.Forms.GroupBox()
        Me.ComboBox12 = New System.Windows.Forms.ComboBox()
        Me.Label68 = New System.Windows.Forms.Label()
        Me.TextBox56 = New System.Windows.Forms.TextBox()
        Me.Label69 = New System.Windows.Forms.Label()
        Me.TextBox57 = New System.Windows.Forms.TextBox()
        Me.Label70 = New System.Windows.Forms.Label()
        Me.TextBox58 = New System.Windows.Forms.TextBox()
        Me.Label71 = New System.Windows.Forms.Label()
        Me.TextBox59 = New System.Windows.Forms.TextBox()
        Me.Label72 = New System.Windows.Forms.Label()
        Me.TabPage12 = New System.Windows.Forms.TabPage()
        Me.GroupBox35 = New System.Windows.Forms.GroupBox()
        Me.GroupBox44 = New System.Windows.Forms.GroupBox()
        Me.Button97 = New System.Windows.Forms.Button()
        Me.TextBox77 = New System.Windows.Forms.TextBox()
        Me.Label88 = New System.Windows.Forms.Label()
        Me.Button96 = New System.Windows.Forms.Button()
        Me.Button95 = New System.Windows.Forms.Button()
        Me.TextBox75 = New System.Windows.Forms.TextBox()
        Me.TextBox76 = New System.Windows.Forms.TextBox()
        Me.Label86 = New System.Windows.Forms.Label()
        Me.Label87 = New System.Windows.Forms.Label()
        Me.Button94 = New System.Windows.Forms.Button()
        Me.TextBox74 = New System.Windows.Forms.TextBox()
        Me.Label84 = New System.Windows.Forms.Label()
        Me.Label83 = New System.Windows.Forms.Label()
        Me.Label82 = New System.Windows.Forms.Label()
        Me.Label81 = New System.Windows.Forms.Label()
        Me.Label80 = New System.Windows.Forms.Label()
        Me.Label77 = New System.Windows.Forms.Label()
        Me.Label76 = New System.Windows.Forms.Label()
        Me.Label75 = New System.Windows.Forms.Label()
        Me.TextBox72 = New System.Windows.Forms.TextBox()
        Me.TextBox73 = New System.Windows.Forms.TextBox()
        Me.TextBox70 = New System.Windows.Forms.TextBox()
        Me.TextBox71 = New System.Windows.Forms.TextBox()
        Me.Label73 = New System.Windows.Forms.Label()
        Me.Label74 = New System.Windows.Forms.Label()
        Me.TextBox68 = New System.Windows.Forms.TextBox()
        Me.TextBox69 = New System.Windows.Forms.TextBox()
        Me.TextBox66 = New System.Windows.Forms.TextBox()
        Me.TextBox67 = New System.Windows.Forms.TextBox()
        Me.TextBox64 = New System.Windows.Forms.TextBox()
        Me.TextBox65 = New System.Windows.Forms.TextBox()
        Me.TextBox47 = New System.Windows.Forms.TextBox()
        Me.TextBox10 = New System.Windows.Forms.TextBox()
        Me.Label67 = New System.Windows.Forms.Label()
        Me.Label51 = New System.Windows.Forms.Label()
        Me.GroupBox43 = New System.Windows.Forms.GroupBox()
        Me.GroupBox61 = New System.Windows.Forms.GroupBox()
        Me.Label110 = New System.Windows.Forms.Label()
        Me.ComboBox23 = New System.Windows.Forms.ComboBox()
        Me.Label109 = New System.Windows.Forms.Label()
        Me.TextBox97 = New System.Windows.Forms.TextBox()
        Me.RadioButton18 = New System.Windows.Forms.RadioButton()
        Me.RadioButton17 = New System.Windows.Forms.RadioButton()
        Me.Button115 = New System.Windows.Forms.Button()
        Me.Button114 = New System.Windows.Forms.Button()
        Me.RadioButton20 = New System.Windows.Forms.RadioButton()
        Me.RadioButton19 = New System.Windows.Forms.RadioButton()
        Me.Button92 = New System.Windows.Forms.Button()
        Me.GroupBox42 = New System.Windows.Forms.GroupBox()
        Me.Label85 = New System.Windows.Forms.Label()
        Me.ComboBox16 = New System.Windows.Forms.ComboBox()
        Me.Button93 = New System.Windows.Forms.Button()
        Me.TabPage14 = New System.Windows.Forms.TabPage()
        Me.GroupBox49 = New System.Windows.Forms.GroupBox()
        Me.Button131 = New System.Windows.Forms.Button()
        Me.CheckBox107 = New System.Windows.Forms.CheckBox()
        Me.Button132 = New System.Windows.Forms.Button()
        Me.Label78 = New System.Windows.Forms.Label()
        Me.ComboBox13 = New System.Windows.Forms.ComboBox()
        Me.Label79 = New System.Windows.Forms.Label()
        Me.ComboBox14 = New System.Windows.Forms.ComboBox()
        Me.GroupBox8 = New System.Windows.Forms.GroupBox()
        Me.TextBox90 = New System.Windows.Forms.TextBox()
        Me.TabControl3 = New System.Windows.Forms.TabControl()
        Me.TabPage5 = New System.Windows.Forms.TabPage()
        Me.ComboBox18 = New System.Windows.Forms.ComboBox()
        Me.Button69 = New System.Windows.Forms.Button()
        Me.Button68 = New System.Windows.Forms.Button()
        Me.Button31 = New System.Windows.Forms.Button()
        Me.GroupBox16 = New System.Windows.Forms.GroupBox()
        Me.CheckBox35 = New System.Windows.Forms.CheckBox()
        Me.CheckBox36 = New System.Windows.Forms.CheckBox()
        Me.CheckBox37 = New System.Windows.Forms.CheckBox()
        Me.CheckBox38 = New System.Windows.Forms.CheckBox()
        Me.CheckBox39 = New System.Windows.Forms.CheckBox()
        Me.CheckBox40 = New System.Windows.Forms.CheckBox()
        Me.CheckBox41 = New System.Windows.Forms.CheckBox()
        Me.CheckBox42 = New System.Windows.Forms.CheckBox()
        Me.GroupBox15 = New System.Windows.Forms.GroupBox()
        Me.CheckBox25 = New System.Windows.Forms.CheckBox()
        Me.CheckBox26 = New System.Windows.Forms.CheckBox()
        Me.CheckBox27 = New System.Windows.Forms.CheckBox()
        Me.CheckBox28 = New System.Windows.Forms.CheckBox()
        Me.CheckBox29 = New System.Windows.Forms.CheckBox()
        Me.CheckBox30 = New System.Windows.Forms.CheckBox()
        Me.CheckBox31 = New System.Windows.Forms.CheckBox()
        Me.CheckBox32 = New System.Windows.Forms.CheckBox()
        Me.GroupBox14 = New System.Windows.Forms.GroupBox()
        Me.CheckBox15 = New System.Windows.Forms.CheckBox()
        Me.CheckBox16 = New System.Windows.Forms.CheckBox()
        Me.CheckBox17 = New System.Windows.Forms.CheckBox()
        Me.CheckBox18 = New System.Windows.Forms.CheckBox()
        Me.CheckBox19 = New System.Windows.Forms.CheckBox()
        Me.CheckBox20 = New System.Windows.Forms.CheckBox()
        Me.CheckBox21 = New System.Windows.Forms.CheckBox()
        Me.CheckBox22 = New System.Windows.Forms.CheckBox()
        Me.Button17 = New System.Windows.Forms.Button()
        Me.Button16 = New System.Windows.Forms.Button()
        Me.Button6 = New System.Windows.Forms.Button()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.TextBox13 = New System.Windows.Forms.TextBox()
        Me.GroupBox13 = New System.Windows.Forms.GroupBox()
        Me.CheckBox10 = New System.Windows.Forms.CheckBox()
        Me.CheckBox9 = New System.Windows.Forms.CheckBox()
        Me.CheckBox8 = New System.Windows.Forms.CheckBox()
        Me.CheckBox7 = New System.Windows.Forms.CheckBox()
        Me.CheckBox6 = New System.Windows.Forms.CheckBox()
        Me.CheckBox5 = New System.Windows.Forms.CheckBox()
        Me.CheckBox4 = New System.Windows.Forms.CheckBox()
        Me.CheckBox3 = New System.Windows.Forms.CheckBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.TextBox12 = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.GroupBox12 = New System.Windows.Forms.GroupBox()
        Me.RadioButton7 = New System.Windows.Forms.RadioButton()
        Me.RadioButton8 = New System.Windows.Forms.RadioButton()
        Me.GroupBox11 = New System.Windows.Forms.GroupBox()
        Me.CheckBox2 = New System.Windows.Forms.CheckBox()
        Me.RadioButton5 = New System.Windows.Forms.RadioButton()
        Me.RadioButton6 = New System.Windows.Forms.RadioButton()
        Me.GroupBox10 = New System.Windows.Forms.GroupBox()
        Me.CheckBox1 = New System.Windows.Forms.CheckBox()
        Me.RadioButton3 = New System.Windows.Forms.RadioButton()
        Me.RadioButton4 = New System.Windows.Forms.RadioButton()
        Me.GroupBox9 = New System.Windows.Forms.GroupBox()
        Me.RadioButton2 = New System.Windows.Forms.RadioButton()
        Me.RadioButton1 = New System.Windows.Forms.RadioButton()
        Me.TextBox8 = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.TextBox7 = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.TabPage6 = New System.Windows.Forms.TabPage()
        Me.Button72 = New System.Windows.Forms.Button()
        Me.Button71 = New System.Windows.Forms.Button()
        Me.Button70 = New System.Windows.Forms.Button()
        Me.Label42 = New System.Windows.Forms.Label()
        Me.ListBox5 = New System.Windows.Forms.ListBox()
        Me.GroupBox20 = New System.Windows.Forms.GroupBox()
        Me.ComboBox6 = New System.Windows.Forms.ComboBox()
        Me.Label39 = New System.Windows.Forms.Label()
        Me.TextBox24 = New System.Windows.Forms.TextBox()
        Me.Label40 = New System.Windows.Forms.Label()
        Me.TextBox25 = New System.Windows.Forms.TextBox()
        Me.Label41 = New System.Windows.Forms.Label()
        Me.GroupBox19 = New System.Windows.Forms.GroupBox()
        Me.ComboBox5 = New System.Windows.Forms.ComboBox()
        Me.Label27 = New System.Windows.Forms.Label()
        Me.TextBox22 = New System.Windows.Forms.TextBox()
        Me.Label28 = New System.Windows.Forms.Label()
        Me.TextBox23 = New System.Windows.Forms.TextBox()
        Me.Label29 = New System.Windows.Forms.Label()
        Me.GroupBox18 = New System.Windows.Forms.GroupBox()
        Me.ComboBox4 = New System.Windows.Forms.ComboBox()
        Me.Label24 = New System.Windows.Forms.Label()
        Me.TextBox20 = New System.Windows.Forms.TextBox()
        Me.Label25 = New System.Windows.Forms.Label()
        Me.TextBox21 = New System.Windows.Forms.TextBox()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.Button29 = New System.Windows.Forms.Button()
        Me.Button30 = New System.Windows.Forms.Button()
        Me.TextBox42 = New System.Windows.Forms.TextBox()
        Me.Button28 = New System.Windows.Forms.Button()
        Me.Label37 = New System.Windows.Forms.Label()
        Me.ListBox4 = New System.Windows.Forms.ListBox()
        Me.Label36 = New System.Windows.Forms.Label()
        Me.Label35 = New System.Windows.Forms.Label()
        Me.Label34 = New System.Windows.Forms.Label()
        Me.Label33 = New System.Windows.Forms.Label()
        Me.TrackBar1 = New System.Windows.Forms.TrackBar()
        Me.GroupBox17 = New System.Windows.Forms.GroupBox()
        Me.ComboBox3 = New System.Windows.Forms.ComboBox()
        Me.Label38 = New System.Windows.Forms.Label()
        Me.TextBox19 = New System.Windows.Forms.TextBox()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.TextBox18 = New System.Windows.Forms.TextBox()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.TextBox17 = New System.Windows.Forms.TextBox()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.TextBox15 = New System.Windows.Forms.TextBox()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.TabPage7 = New System.Windows.Forms.TabPage()
        Me.Button66 = New System.Windows.Forms.Button()
        Me.Button67 = New System.Windows.Forms.Button()
        Me.GroupBox21 = New System.Windows.Forms.GroupBox()
        Me.CheckBox33 = New System.Windows.Forms.CheckBox()
        Me.CheckBox14 = New System.Windows.Forms.CheckBox()
        Me.CheckBox13 = New System.Windows.Forms.CheckBox()
        Me.GroupBox24 = New System.Windows.Forms.GroupBox()
        Me.RadioButton10 = New System.Windows.Forms.RadioButton()
        Me.RadioButton9 = New System.Windows.Forms.RadioButton()
        Me.CheckBox47 = New System.Windows.Forms.CheckBox()
        Me.CheckBox46 = New System.Windows.Forms.CheckBox()
        Me.CheckBox45 = New System.Windows.Forms.CheckBox()
        Me.CheckBox44 = New System.Windows.Forms.CheckBox()
        Me.CheckBox43 = New System.Windows.Forms.CheckBox()
        Me.TabPage8 = New System.Windows.Forms.TabPage()
        Me.TextBox98 = New System.Windows.Forms.TextBox()
        Me.Button116 = New System.Windows.Forms.Button()
        Me.Label111 = New System.Windows.Forms.Label()
        Me.Button117 = New System.Windows.Forms.Button()
        Me.GroupBox25 = New System.Windows.Forms.GroupBox()
        Me.GroupBox28 = New System.Windows.Forms.GroupBox()
        Me.Label46 = New System.Windows.Forms.Label()
        Me.Label45 = New System.Windows.Forms.Label()
        Me.Button77 = New System.Windows.Forms.Button()
        Me.Button78 = New System.Windows.Forms.Button()
        Me.Button14 = New System.Windows.Forms.Button()
        Me.Button15 = New System.Windows.Forms.Button()
        Me.CheckBox24 = New System.Windows.Forms.CheckBox()
        Me.TextBox43 = New System.Windows.Forms.TextBox()
        Me.CheckBox23 = New System.Windows.Forms.CheckBox()
        Me.TextBox16 = New System.Windows.Forms.TextBox()
        Me.GroupBox26 = New System.Windows.Forms.GroupBox()
        Me.RadioButton13 = New System.Windows.Forms.RadioButton()
        Me.RadioButton14 = New System.Windows.Forms.RadioButton()
        Me.GroupBox27 = New System.Windows.Forms.GroupBox()
        Me.RadioButton12 = New System.Windows.Forms.RadioButton()
        Me.RadioButton11 = New System.Windows.Forms.RadioButton()
        Me.Button64 = New System.Windows.Forms.Button()
        Me.Button65 = New System.Windows.Forms.Button()
        Me.GroupBox22 = New System.Windows.Forms.GroupBox()
        Me.Button48 = New System.Windows.Forms.Button()
        Me.Button49 = New System.Windows.Forms.Button()
        Me.Button50 = New System.Windows.Forms.Button()
        Me.Button51 = New System.Windows.Forms.Button()
        Me.Button52 = New System.Windows.Forms.Button()
        Me.Button53 = New System.Windows.Forms.Button()
        Me.Button54 = New System.Windows.Forms.Button()
        Me.Button55 = New System.Windows.Forms.Button()
        Me.Button56 = New System.Windows.Forms.Button()
        Me.Button57 = New System.Windows.Forms.Button()
        Me.Button58 = New System.Windows.Forms.Button()
        Me.Button59 = New System.Windows.Forms.Button()
        Me.Button60 = New System.Windows.Forms.Button()
        Me.Button61 = New System.Windows.Forms.Button()
        Me.Button62 = New System.Windows.Forms.Button()
        Me.Button63 = New System.Windows.Forms.Button()
        Me.Button46 = New System.Windows.Forms.Button()
        Me.Button47 = New System.Windows.Forms.Button()
        Me.Button44 = New System.Windows.Forms.Button()
        Me.Button45 = New System.Windows.Forms.Button()
        Me.Button42 = New System.Windows.Forms.Button()
        Me.Button43 = New System.Windows.Forms.Button()
        Me.Button40 = New System.Windows.Forms.Button()
        Me.Button41 = New System.Windows.Forms.Button()
        Me.Button38 = New System.Windows.Forms.Button()
        Me.Button39 = New System.Windows.Forms.Button()
        Me.Button36 = New System.Windows.Forms.Button()
        Me.Button37 = New System.Windows.Forms.Button()
        Me.Button34 = New System.Windows.Forms.Button()
        Me.Button35 = New System.Windows.Forms.Button()
        Me.Button33 = New System.Windows.Forms.Button()
        Me.Button32 = New System.Windows.Forms.Button()
        Me.TextBox40 = New System.Windows.Forms.TextBox()
        Me.TextBox41 = New System.Windows.Forms.TextBox()
        Me.TextBox38 = New System.Windows.Forms.TextBox()
        Me.TextBox39 = New System.Windows.Forms.TextBox()
        Me.TextBox36 = New System.Windows.Forms.TextBox()
        Me.TextBox37 = New System.Windows.Forms.TextBox()
        Me.TextBox34 = New System.Windows.Forms.TextBox()
        Me.TextBox35 = New System.Windows.Forms.TextBox()
        Me.TextBox32 = New System.Windows.Forms.TextBox()
        Me.TextBox33 = New System.Windows.Forms.TextBox()
        Me.TextBox30 = New System.Windows.Forms.TextBox()
        Me.TextBox31 = New System.Windows.Forms.TextBox()
        Me.TextBox28 = New System.Windows.Forms.TextBox()
        Me.TextBox29 = New System.Windows.Forms.TextBox()
        Me.TextBox27 = New System.Windows.Forms.TextBox()
        Me.TextBox26 = New System.Windows.Forms.TextBox()
        Me.Label32 = New System.Windows.Forms.Label()
        Me.Label31 = New System.Windows.Forms.Label()
        Me.Label30 = New System.Windows.Forms.Label()
        Me.CheckBox55 = New System.Windows.Forms.CheckBox()
        Me.CheckBox54 = New System.Windows.Forms.CheckBox()
        Me.CheckBox53 = New System.Windows.Forms.CheckBox()
        Me.CheckBox48 = New System.Windows.Forms.CheckBox()
        Me.CheckBox49 = New System.Windows.Forms.CheckBox()
        Me.CheckBox50 = New System.Windows.Forms.CheckBox()
        Me.CheckBox51 = New System.Windows.Forms.CheckBox()
        Me.CheckBox52 = New System.Windows.Forms.CheckBox()
        Me.TabPage9 = New System.Windows.Forms.TabPage()
        Me.GroupBox23 = New System.Windows.Forms.GroupBox()
        Me.Button74 = New System.Windows.Forms.Button()
        Me.CheckBox11 = New System.Windows.Forms.CheckBox()
        Me.Button73 = New System.Windows.Forms.Button()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.ComboBox7 = New System.Windows.Forms.ComboBox()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.ComboBox8 = New System.Windows.Forms.ComboBox()
        Me.GroupBox57 = New System.Windows.Forms.GroupBox()
        Me.GroupBox58 = New System.Windows.Forms.GroupBox()
        Me.ComboBox22 = New System.Windows.Forms.ComboBox()
        Me.Button109 = New System.Windows.Forms.Button()
        Me.Button107 = New System.Windows.Forms.Button()
        Me.Label106 = New System.Windows.Forms.Label()
        Me.TextBox95 = New System.Windows.Forms.TextBox()
        Me.Label105 = New System.Windows.Forms.Label()
        Me.TextBox94 = New System.Windows.Forms.TextBox()
        Me.Label104 = New System.Windows.Forms.Label()
        Me.TextBox93 = New System.Windows.Forms.TextBox()
        Me.Label103 = New System.Windows.Forms.Label()
        Me.TextBox92 = New System.Windows.Forms.TextBox()
        Me.Label102 = New System.Windows.Forms.Label()
        Me.Button110 = New System.Windows.Forms.Button()
        Me.Button91 = New System.Windows.Forms.Button()
        Me.CheckBox105 = New System.Windows.Forms.CheckBox()
        Me.Button106 = New System.Windows.Forms.Button()
        Me.Label100 = New System.Windows.Forms.Label()
        Me.ComboBox20 = New System.Windows.Forms.ComboBox()
        Me.Label101 = New System.Windows.Forms.Label()
        Me.ComboBox21 = New System.Windows.Forms.ComboBox()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.TextBox5 = New System.Windows.Forms.TextBox()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.ProgressBar2 = New System.Windows.Forms.ProgressBar()
        Me.Button12 = New System.Windows.Forms.Button()
        Me.Button11 = New System.Windows.Forms.Button()
        Me.Button10 = New System.Windows.Forms.Button()
        Me.Button9 = New System.Windows.Forms.Button()
        Me.Button8 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.ListBox1 = New System.Windows.Forms.ListBox()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.CheckBox98 = New System.Windows.Forms.CheckBox()
        Me.CheckBox99 = New System.Windows.Forms.CheckBox()
        Me.CheckBox100 = New System.Windows.Forms.CheckBox()
        Me.CheckBox101 = New System.Windows.Forms.CheckBox()
        Me.CheckBox102 = New System.Windows.Forms.CheckBox()
        Me.CheckBox97 = New System.Windows.Forms.CheckBox()
        Me.CheckBox96 = New System.Windows.Forms.CheckBox()
        Me.CheckBox95 = New System.Windows.Forms.CheckBox()
        Me.CheckBox94 = New System.Windows.Forms.CheckBox()
        Me.CheckBox93 = New System.Windows.Forms.CheckBox()
        Me.Button23 = New System.Windows.Forms.Button()
        Me.Button24 = New System.Windows.Forms.Button()
        Me.Button25 = New System.Windows.Forms.Button()
        Me.Button26 = New System.Windows.Forms.Button()
        Me.Button27 = New System.Windows.Forms.Button()
        Me.Button22 = New System.Windows.Forms.Button()
        Me.Button21 = New System.Windows.Forms.Button()
        Me.Button20 = New System.Windows.Forms.Button()
        Me.Button19 = New System.Windows.Forms.Button()
        Me.Button7 = New System.Windows.Forms.Button()
        Me.Button18 = New System.Windows.Forms.Button()
        Me.FolderBrowserDialog1 = New System.Windows.Forms.FolderBrowserDialog()
        Me.Timer2 = New System.Timers.Timer()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.SerialPort3 = New System.IO.Ports.SerialPort(Me.components)
        Me.Timer3 = New System.Timers.Timer()
        Me.Timer4 = New System.Timers.Timer()
        Me.SerialPort4 = New System.IO.Ports.SerialPort(Me.components)
        Me.SerialPort5 = New System.IO.Ports.SerialPort(Me.components)
        Me.Timer5 = New System.Timers.Timer()
        Me.Timer6 = New System.Timers.Timer()
        Me.Timer7 = New System.Timers.Timer()
        Me.Timer9 = New System.Timers.Timer()
        Me.Timer8 = New System.Timers.Timer()
        Me.Panel1.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox51.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox56.SuspendLayout()
        Me.GroupBox52.SuspendLayout()
        Me.GroupBox48.SuspendLayout()
        Me.GroupBox55.SuspendLayout()
        Me.GroupBox53.SuspendLayout()
        Me.GroupBox54.SuspendLayout()
        Me.GroupBox50.SuspendLayout()
        Me.GroupBox46.SuspendLayout()
        Me.GroupBox47.SuspendLayout()
        Me.GroupBox45.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.TabControl2.SuspendLayout()
        Me.TabPage4.SuspendLayout()
        Me.GroupBox59.SuspendLayout()
        Me.GroupBox7.SuspendLayout()
        Me.GroupBox60.SuspendLayout()
        Me.TabPage13.SuspendLayout()
        Me.TabPage3.SuspendLayout()
        Me.GroupBox6.SuspendLayout()
        Me.GroupBox29.SuspendLayout()
        Me.TabControl4.SuspendLayout()
        Me.TabPage10.SuspendLayout()
        Me.GroupBox33.SuspendLayout()
        Me.GroupBox32.SuspendLayout()
        Me.GroupBox31.SuspendLayout()
        Me.GroupBox30.SuspendLayout()
        Me.GroupBox34.SuspendLayout()
        Me.GroupBox36.SuspendLayout()
        Me.GroupBox37.SuspendLayout()
        Me.TabPage11.SuspendLayout()
        Me.GroupBox38.SuspendLayout()
        Me.GroupBox39.SuspendLayout()
        Me.GroupBox40.SuspendLayout()
        Me.GroupBox41.SuspendLayout()
        Me.TabPage12.SuspendLayout()
        Me.GroupBox35.SuspendLayout()
        Me.GroupBox44.SuspendLayout()
        Me.GroupBox43.SuspendLayout()
        Me.GroupBox61.SuspendLayout()
        Me.GroupBox42.SuspendLayout()
        Me.TabPage14.SuspendLayout()
        Me.GroupBox49.SuspendLayout()
        Me.GroupBox8.SuspendLayout()
        Me.TabControl3.SuspendLayout()
        Me.TabPage5.SuspendLayout()
        Me.GroupBox16.SuspendLayout()
        Me.GroupBox15.SuspendLayout()
        Me.GroupBox14.SuspendLayout()
        Me.GroupBox13.SuspendLayout()
        Me.GroupBox12.SuspendLayout()
        Me.GroupBox11.SuspendLayout()
        Me.GroupBox10.SuspendLayout()
        Me.GroupBox9.SuspendLayout()
        Me.TabPage6.SuspendLayout()
        Me.GroupBox20.SuspendLayout()
        Me.GroupBox19.SuspendLayout()
        Me.GroupBox18.SuspendLayout()
        CType(Me.TrackBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox17.SuspendLayout()
        Me.TabPage7.SuspendLayout()
        Me.GroupBox21.SuspendLayout()
        Me.GroupBox24.SuspendLayout()
        Me.TabPage8.SuspendLayout()
        Me.GroupBox25.SuspendLayout()
        Me.GroupBox28.SuspendLayout()
        Me.GroupBox26.SuspendLayout()
        Me.GroupBox27.SuspendLayout()
        Me.GroupBox22.SuspendLayout()
        Me.TabPage9.SuspendLayout()
        Me.GroupBox23.SuspendLayout()
        Me.GroupBox57.SuspendLayout()
        Me.GroupBox58.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        Me.TabPage2.SuspendLayout()
        CType(Me.Timer2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Timer3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Timer4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Timer5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Timer6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Timer7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Timer9, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Timer8, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'SerialPort1
        '
        Me.SerialPort1.DtrEnable = True
        Me.SerialPort1.RtsEnable = True
        '
        'SerialPort2
        '
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(890, 503)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(91, 24)
        Me.Button1.TabIndex = 1
        Me.Button1.Text = "Button1"
        Me.Button1.UseVisualStyleBackColor = True
        Me.Button1.Visible = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(87, 113)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(115, 13)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Sentencia Sembradora"
        Me.Label1.Visible = False
        '
        'GlControl1
        '
        Me.GlControl1.BackColor = System.Drawing.Color.Black
        Me.GlControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GlControl1.Location = New System.Drawing.Point(0, 0)
        Me.GlControl1.Name = "GlControl1"
        Me.GlControl1.Size = New System.Drawing.Size(1366, 768)
        Me.GlControl1.TabIndex = 60
        Me.GlControl1.VSync = False
        '
        'TextBox9
        '
        Me.TextBox9.Location = New System.Drawing.Point(194, 506)
        Me.TextBox9.Multiline = True
        Me.TextBox9.Name = "TextBox9"
        Me.TextBox9.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.TextBox9.Size = New System.Drawing.Size(668, 126)
        Me.TextBox9.TabIndex = 67
        Me.TextBox9.Visible = False
        '
        'TextBox11
        '
        Me.TextBox11.BackColor = System.Drawing.Color.Black
        Me.TextBox11.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TextBox11.Font = New System.Drawing.Font("Microsoft Sans Serif", 36.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(2, Byte))
        Me.TextBox11.ForeColor = System.Drawing.Color.Red
        Me.TextBox11.Location = New System.Drawing.Point(0, 75)
        Me.TextBox11.Name = "TextBox11"
        Me.TextBox11.Size = New System.Drawing.Size(1342, 55)
        Me.TextBox11.TabIndex = 82
        Me.TextBox11.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.TextBox11.Visible = False
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(342, 470)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(173, 20)
        Me.TextBox1.TabIndex = 83
        Me.TextBox1.Visible = False
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.GroupBox1)
        Me.Panel1.Controls.Add(Me.GroupBox2)
        Me.Panel1.Controls.Add(Me.GroupBox3)
        Me.Panel1.Controls.Add(Me.GroupBox29)
        Me.Panel1.Controls.Add(Me.GroupBox8)
        Me.Panel1.Controls.Add(Me.GroupBox57)
        Me.Panel1.Controls.Add(Me.GroupBox4)
        Me.Panel1.Controls.Add(Me.Button18)
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1366, 768)
        Me.Panel1.TabIndex = 84
        Me.Panel1.Visible = False
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.GroupBox51)
        Me.GroupBox1.Controls.Add(Me.Button75)
        Me.GroupBox1.Controls.Add(Me.CheckBox12)
        Me.GroupBox1.Controls.Add(Me.Button4)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.ComboBox2)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.ComboBox1)
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(809, 409)
        Me.GroupBox1.TabIndex = 97
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "GPS"
        Me.GroupBox1.Visible = False
        '
        'GroupBox51
        '
        Me.GroupBox51.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.GroupBox51.Controls.Add(Me.Button119)
        Me.GroupBox51.Controls.Add(Me.CheckBox108)
        Me.GroupBox51.Controls.Add(Me.Button120)
        Me.GroupBox51.Controls.Add(Me.Label115)
        Me.GroupBox51.Controls.Add(Me.ComboBox24)
        Me.GroupBox51.Controls.Add(Me.Label116)
        Me.GroupBox51.Controls.Add(Me.ComboBox25)
        Me.GroupBox51.Location = New System.Drawing.Point(378, 28)
        Me.GroupBox51.Name = "GroupBox51"
        Me.GroupBox51.Size = New System.Drawing.Size(412, 367)
        Me.GroupBox51.TabIndex = 8
        Me.GroupBox51.TabStop = False
        Me.GroupBox51.Text = "Implemento"
        Me.GroupBox51.Visible = False
        '
        'Button119
        '
        Me.Button119.Location = New System.Drawing.Point(48, 276)
        Me.Button119.Name = "Button119"
        Me.Button119.Size = New System.Drawing.Size(319, 64)
        Me.Button119.TabIndex = 14
        Me.Button119.Text = "Guardar Configuración"
        Me.Button119.UseVisualStyleBackColor = True
        '
        'CheckBox108
        '
        Me.CheckBox108.AutoSize = True
        Me.CheckBox108.Location = New System.Drawing.Point(48, 151)
        Me.CheckBox108.Name = "CheckBox108"
        Me.CheckBox108.Size = New System.Drawing.Size(310, 24)
        Me.CheckBox108.TabIndex = 13
        Me.CheckBox108.Text = "Conectar automáticamente al inicio"
        Me.CheckBox108.UseVisualStyleBackColor = True
        '
        'Button120
        '
        Me.Button120.Location = New System.Drawing.Point(48, 193)
        Me.Button120.Name = "Button120"
        Me.Button120.Size = New System.Drawing.Size(319, 64)
        Me.Button120.TabIndex = 12
        Me.Button120.Text = "Conectar Implemento"
        Me.Button120.UseVisualStyleBackColor = True
        '
        'Label115
        '
        Me.Label115.AutoSize = True
        Me.Label115.Location = New System.Drawing.Point(46, 98)
        Me.Label115.Name = "Label115"
        Me.Label115.Size = New System.Drawing.Size(88, 20)
        Me.Label115.TabIndex = 11
        Me.Label115.Text = "Velocidad"
        '
        'ComboBox24
        '
        Me.ComboBox24.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ComboBox24.FormattingEnabled = True
        Me.ComboBox24.Location = New System.Drawing.Point(212, 90)
        Me.ComboBox24.Name = "ComboBox24"
        Me.ComboBox24.Size = New System.Drawing.Size(156, 45)
        Me.ComboBox24.TabIndex = 10
        '
        'Label116
        '
        Me.Label116.AutoSize = True
        Me.Label116.Location = New System.Drawing.Point(45, 34)
        Me.Label116.Name = "Label116"
        Me.Label116.Size = New System.Drawing.Size(108, 20)
        Me.Label116.TabIndex = 9
        Me.Label116.Text = "Puerto Com."
        '
        'ComboBox25
        '
        Me.ComboBox25.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ComboBox25.FormattingEnabled = True
        Me.ComboBox25.Location = New System.Drawing.Point(211, 26)
        Me.ComboBox25.Name = "ComboBox25"
        Me.ComboBox25.Size = New System.Drawing.Size(156, 45)
        Me.ComboBox25.TabIndex = 8
        '
        'Button75
        '
        Me.Button75.Location = New System.Drawing.Point(19, 304)
        Me.Button75.Name = "Button75"
        Me.Button75.Size = New System.Drawing.Size(319, 64)
        Me.Button75.TabIndex = 7
        Me.Button75.Text = "Guardar Configuración"
        Me.Button75.UseVisualStyleBackColor = True
        '
        'CheckBox12
        '
        Me.CheckBox12.AutoSize = True
        Me.CheckBox12.Location = New System.Drawing.Point(19, 179)
        Me.CheckBox12.Name = "CheckBox12"
        Me.CheckBox12.Size = New System.Drawing.Size(310, 24)
        Me.CheckBox12.TabIndex = 6
        Me.CheckBox12.Text = "Conectar automáticamente al inicio"
        Me.CheckBox12.UseVisualStyleBackColor = True
        '
        'Button4
        '
        Me.Button4.Location = New System.Drawing.Point(19, 221)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(319, 64)
        Me.Button4.TabIndex = 4
        Me.Button4.Text = "Conectar GPS"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(17, 126)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(88, 20)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Velocidad"
        '
        'ComboBox2
        '
        Me.ComboBox2.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ComboBox2.FormattingEnabled = True
        Me.ComboBox2.Location = New System.Drawing.Point(183, 118)
        Me.ComboBox2.Name = "ComboBox2"
        Me.ComboBox2.Size = New System.Drawing.Size(156, 45)
        Me.ComboBox2.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(16, 62)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(108, 20)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Puerto Com."
        '
        'ComboBox1
        '
        Me.ComboBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Location = New System.Drawing.Point(182, 54)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(156, 45)
        Me.ComboBox1.TabIndex = 0
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.GroupBox56)
        Me.GroupBox2.Controls.Add(Me.ComboBox19)
        Me.GroupBox2.Controls.Add(Me.Button105)
        Me.GroupBox2.Controls.Add(Me.Label93)
        Me.GroupBox2.Controls.Add(Me.TextBox83)
        Me.GroupBox2.Controls.Add(Me.Button100)
        Me.GroupBox2.Controls.Add(Me.Button101)
        Me.GroupBox2.Controls.Add(Me.Button102)
        Me.GroupBox2.Controls.Add(Me.Button103)
        Me.GroupBox2.Controls.Add(Me.Button104)
        Me.GroupBox2.Controls.Add(Me.Label91)
        Me.GroupBox2.Controls.Add(Me.TextBox82)
        Me.GroupBox2.Controls.Add(Me.Label92)
        Me.GroupBox2.Controls.Add(Me.GroupBox52)
        Me.GroupBox2.Controls.Add(Me.GroupBox48)
        Me.GroupBox2.Controls.Add(Me.GroupBox46)
        Me.GroupBox2.Controls.Add(Me.GroupBox45)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.TextBox3)
        Me.GroupBox2.Controls.Add(Me.Label7)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.TextBox2)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(1091, 768)
        Me.GroupBox2.TabIndex = 98
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Mapeador"
        Me.GroupBox2.Visible = False
        '
        'GroupBox56
        '
        Me.GroupBox56.Controls.Add(Me.CheckBox92)
        Me.GroupBox56.Controls.Add(Me.CheckBox104)
        Me.GroupBox56.Controls.Add(Me.CheckBox103)
        Me.GroupBox56.Location = New System.Drawing.Point(17, 595)
        Me.GroupBox56.Name = "GroupBox56"
        Me.GroupBox56.Size = New System.Drawing.Size(404, 150)
        Me.GroupBox56.TabIndex = 43
        Me.GroupBox56.TabStop = False
        Me.GroupBox56.Text = "Habilitación y Grabación Automática"
        '
        'CheckBox92
        '
        Me.CheckBox92.AutoSize = True
        Me.CheckBox92.Location = New System.Drawing.Point(14, 110)
        Me.CheckBox92.Name = "CheckBox92"
        Me.CheckBox92.Size = New System.Drawing.Size(285, 24)
        Me.CheckBox92.TabIndex = 20
        Me.CheckBox92.Text = "Deshabilitar Monitor de Siembra"
        Me.CheckBox92.UseVisualStyleBackColor = True
        '
        'CheckBox104
        '
        Me.CheckBox104.AutoSize = True
        Me.CheckBox104.Location = New System.Drawing.Point(13, 71)
        Me.CheckBox104.Name = "CheckBox104"
        Me.CheckBox104.Size = New System.Drawing.Size(381, 24)
        Me.CheckBox104.TabIndex = 22
        Me.CheckBox104.Text = "Grabación Automática de Datos de Siembra"
        Me.CheckBox104.UseVisualStyleBackColor = True
        '
        'CheckBox103
        '
        Me.CheckBox103.AutoSize = True
        Me.CheckBox103.Location = New System.Drawing.Point(13, 32)
        Me.CheckBox103.Name = "CheckBox103"
        Me.CheckBox103.Size = New System.Drawing.Size(369, 24)
        Me.CheckBox103.TabIndex = 21
        Me.CheckBox103.Text = "Grabación Automática de Datos de Mapeo"
        Me.CheckBox103.UseVisualStyleBackColor = True
        '
        'ComboBox19
        '
        Me.ComboBox19.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox19.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ComboBox19.FormattingEnabled = True
        Me.ComboBox19.Location = New System.Drawing.Point(17, 432)
        Me.ComboBox19.MaxDropDownItems = 15
        Me.ComboBox19.Name = "ComboBox19"
        Me.ComboBox19.Size = New System.Drawing.Size(402, 41)
        Me.ComboBox19.Sorted = True
        Me.ComboBox19.TabIndex = 40
        '
        'Button105
        '
        Me.Button105.Location = New System.Drawing.Point(895, 403)
        Me.Button105.Name = "Button105"
        Me.Button105.Size = New System.Drawing.Size(185, 78)
        Me.Button105.TabIndex = 39
        Me.Button105.Text = "Guardar Como Nueva Configuración de Máquina"
        Me.Button105.UseVisualStyleBackColor = True
        '
        'Label93
        '
        Me.Label93.AutoSize = True
        Me.Label93.Location = New System.Drawing.Point(15, 410)
        Me.Label93.Name = "Label93"
        Me.Label93.Size = New System.Drawing.Size(359, 20)
        Me.Label93.TabIndex = 38
        Me.Label93.Text = "Configuraciones de Máquinas Almacenadas"
        '
        'TextBox83
        '
        Me.TextBox83.Location = New System.Drawing.Point(457, 415)
        Me.TextBox83.Multiline = True
        Me.TextBox83.Name = "TextBox83"
        Me.TextBox83.Size = New System.Drawing.Size(405, 63)
        Me.TextBox83.TabIndex = 37
        '
        'Button100
        '
        Me.Button100.Location = New System.Drawing.Point(675, 496)
        Me.Button100.Name = "Button100"
        Me.Button100.Size = New System.Drawing.Size(186, 78)
        Me.Button100.TabIndex = 33
        Me.Button100.Text = "Establecer como Configuración predeterminada"
        Me.Button100.UseVisualStyleBackColor = True
        '
        'Button101
        '
        Me.Button101.Location = New System.Drawing.Point(15, 496)
        Me.Button101.Name = "Button101"
        Me.Button101.Size = New System.Drawing.Size(186, 78)
        Me.Button101.TabIndex = 32
        Me.Button101.Text = "Limpiar Valores Para Nueva Configuración"
        Me.Button101.UseVisualStyleBackColor = True
        '
        'Button102
        '
        Me.Button102.Location = New System.Drawing.Point(235, 496)
        Me.Button102.Name = "Button102"
        Me.Button102.Size = New System.Drawing.Size(186, 76)
        Me.Button102.TabIndex = 31
        Me.Button102.Text = "Cancelar Modificaciones"
        Me.Button102.UseVisualStyleBackColor = True
        '
        'Button103
        '
        Me.Button103.Location = New System.Drawing.Point(455, 496)
        Me.Button103.Name = "Button103"
        Me.Button103.Size = New System.Drawing.Size(186, 76)
        Me.Button103.TabIndex = 30
        Me.Button103.Text = "Actualizar Datos de Configuración"
        Me.Button103.UseVisualStyleBackColor = True
        '
        'Button104
        '
        Me.Button104.Location = New System.Drawing.Point(895, 496)
        Me.Button104.Name = "Button104"
        Me.Button104.Size = New System.Drawing.Size(185, 78)
        Me.Button104.TabIndex = 29
        Me.Button104.Text = "Eliminar Configuración"
        Me.Button104.UseVisualStyleBackColor = True
        '
        'Label91
        '
        Me.Label91.AutoSize = True
        Me.Label91.Location = New System.Drawing.Point(195, 245)
        Me.Label91.Name = "Label91"
        Me.Label91.Size = New System.Drawing.Size(23, 20)
        Me.Label91.TabIndex = 22
        Me.Label91.Text = "m"
        '
        'TextBox82
        '
        Me.TextBox82.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox82.Location = New System.Drawing.Point(71, 223)
        Me.TextBox82.Name = "TextBox82"
        Me.TextBox82.Size = New System.Drawing.Size(119, 44)
        Me.TextBox82.TabIndex = 21
        Me.TextBox82.Text = "0"
        '
        'Label92
        '
        Me.Label92.AutoSize = True
        Me.Label92.Location = New System.Drawing.Point(44, 196)
        Me.Label92.Name = "Label92"
        Me.Label92.Size = New System.Drawing.Size(162, 20)
        Me.Label92.TabIndex = 20
        Me.Label92.Text = "Offset Lateral GPS"
        '
        'GroupBox52
        '
        Me.GroupBox52.Controls.Add(Me.Button99)
        Me.GroupBox52.Controls.Add(Me.Button98)
        Me.GroupBox52.Controls.Add(Me.TextBox81)
        Me.GroupBox52.Controls.Add(Me.TextBox80)
        Me.GroupBox52.Location = New System.Drawing.Point(438, 592)
        Me.GroupBox52.Name = "GroupBox52"
        Me.GroupBox52.Size = New System.Drawing.Size(639, 141)
        Me.GroupBox52.TabIndex = 18
        Me.GroupBox52.TabStop = False
        Me.GroupBox52.Text = "Licencias"
        '
        'Button99
        '
        Me.Button99.Location = New System.Drawing.Point(351, 96)
        Me.Button99.Name = "Button99"
        Me.Button99.Size = New System.Drawing.Size(251, 34)
        Me.Button99.TabIndex = 10
        Me.Button99.Text = "Cargar Habilitación"
        Me.Button99.UseVisualStyleBackColor = True
        '
        'Button98
        '
        Me.Button98.Location = New System.Drawing.Point(34, 93)
        Me.Button98.Name = "Button98"
        Me.Button98.Size = New System.Drawing.Size(250, 34)
        Me.Button98.TabIndex = 9
        Me.Button98.Text = "Generar Número de Serie"
        Me.Button98.UseVisualStyleBackColor = True
        '
        'TextBox81
        '
        Me.TextBox81.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox81.Location = New System.Drawing.Point(327, 23)
        Me.TextBox81.Multiline = True
        Me.TextBox81.Name = "TextBox81"
        Me.TextBox81.Size = New System.Drawing.Size(301, 62)
        Me.TextBox81.TabIndex = 8
        '
        'TextBox80
        '
        Me.TextBox80.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox80.Location = New System.Drawing.Point(9, 23)
        Me.TextBox80.Multiline = True
        Me.TextBox80.Name = "TextBox80"
        Me.TextBox80.Size = New System.Drawing.Size(301, 62)
        Me.TextBox80.TabIndex = 7
        '
        'GroupBox48
        '
        Me.GroupBox48.Controls.Add(Me.RadioButton30)
        Me.GroupBox48.Controls.Add(Me.GroupBox55)
        Me.GroupBox48.Controls.Add(Me.RadioButton29)
        Me.GroupBox48.Controls.Add(Me.GroupBox53)
        Me.GroupBox48.Controls.Add(Me.GroupBox50)
        Me.GroupBox48.Location = New System.Drawing.Point(507, 29)
        Me.GroupBox48.Name = "GroupBox48"
        Me.GroupBox48.Size = New System.Drawing.Size(573, 361)
        Me.GroupBox48.TabIndex = 17
        Me.GroupBox48.TabStop = False
        '
        'RadioButton30
        '
        Me.RadioButton30.AutoSize = True
        Me.RadioButton30.Location = New System.Drawing.Point(15, 326)
        Me.RadioButton30.Name = "RadioButton30"
        Me.RadioButton30.Size = New System.Drawing.Size(242, 24)
        Me.RadioButton30.TabIndex = 7
        Me.RadioButton30.TabStop = True
        Me.RadioButton30.Text = "M. Cinemático Simplificado"
        Me.RadioButton30.UseVisualStyleBackColor = True
        '
        'GroupBox55
        '
        Me.GroupBox55.Controls.Add(Me.Button76)
        Me.GroupBox55.Location = New System.Drawing.Point(294, 274)
        Me.GroupBox55.Name = "GroupBox55"
        Me.GroupBox55.Size = New System.Drawing.Size(272, 80)
        Me.GroupBox55.TabIndex = 42
        Me.GroupBox55.TabStop = False
        Me.GroupBox55.Text = "Iluminación de Pantalla"
        '
        'Button76
        '
        Me.Button76.Location = New System.Drawing.Point(16, 24)
        Me.Button76.Name = "Button76"
        Me.Button76.Size = New System.Drawing.Size(242, 45)
        Me.Button76.TabIndex = 41
        Me.Button76.Text = "Modo de Pantalla : DIA"
        Me.Button76.UseVisualStyleBackColor = True
        '
        'RadioButton29
        '
        Me.RadioButton29.AutoSize = True
        Me.RadioButton29.Location = New System.Drawing.Point(14, 282)
        Me.RadioButton29.Name = "RadioButton29"
        Me.RadioButton29.Size = New System.Drawing.Size(210, 24)
        Me.RadioButton29.TabIndex = 6
        Me.RadioButton29.TabStop = True
        Me.RadioButton29.Text = "Sin Modelo Cinemático"
        Me.RadioButton29.UseVisualStyleBackColor = True
        '
        'GroupBox53
        '
        Me.GroupBox53.Controls.Add(Me.GroupBox54)
        Me.GroupBox53.Controls.Add(Me.RadioButton31)
        Me.GroupBox53.Controls.Add(Me.RadioButton32)
        Me.GroupBox53.Location = New System.Drawing.Point(341, 27)
        Me.GroupBox53.Name = "GroupBox53"
        Me.GroupBox53.Size = New System.Drawing.Size(211, 239)
        Me.GroupBox53.TabIndex = 5
        Me.GroupBox53.TabStop = False
        Me.GroupBox53.Text = "Implemento de Arrastre"
        '
        'GroupBox54
        '
        Me.GroupBox54.Controls.Add(Me.Label90)
        Me.GroupBox54.Controls.Add(Me.Label89)
        Me.GroupBox54.Controls.Add(Me.TextBox79)
        Me.GroupBox54.Controls.Add(Me.Label44)
        Me.GroupBox54.Controls.Add(Me.TextBox78)
        Me.GroupBox54.Controls.Add(Me.Label43)
        Me.GroupBox54.Location = New System.Drawing.Point(9, 68)
        Me.GroupBox54.Name = "GroupBox54"
        Me.GroupBox54.Size = New System.Drawing.Size(194, 165)
        Me.GroupBox54.TabIndex = 16
        Me.GroupBox54.TabStop = False
        Me.GroupBox54.Text = "Distancias"
        '
        'Label90
        '
        Me.Label90.AutoSize = True
        Me.Label90.Location = New System.Drawing.Point(16, 93)
        Me.Label90.Name = "Label90"
        Me.Label90.Size = New System.Drawing.Size(162, 20)
        Me.Label90.TabIndex = 21
        Me.Label90.Text = "Eng. al implemento"
        '
        'Label89
        '
        Me.Label89.AutoSize = True
        Me.Label89.Location = New System.Drawing.Point(16, 21)
        Me.Label89.Name = "Label89"
        Me.Label89.Size = New System.Drawing.Size(140, 20)
        Me.Label89.TabIndex = 20
        Me.Label89.Text = "Eje al Enganche"
        '
        'TextBox79
        '
        Me.TextBox79.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox79.Location = New System.Drawing.Point(20, 116)
        Me.TextBox79.Name = "TextBox79"
        Me.TextBox79.Size = New System.Drawing.Size(119, 44)
        Me.TextBox79.TabIndex = 18
        Me.TextBox79.Text = "0"
        '
        'Label44
        '
        Me.Label44.AutoSize = True
        Me.Label44.Location = New System.Drawing.Point(144, 139)
        Me.Label44.Name = "Label44"
        Me.Label44.Size = New System.Drawing.Size(23, 20)
        Me.Label44.TabIndex = 19
        Me.Label44.Text = "m"
        '
        'TextBox78
        '
        Me.TextBox78.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox78.Location = New System.Drawing.Point(17, 43)
        Me.TextBox78.Name = "TextBox78"
        Me.TextBox78.Size = New System.Drawing.Size(119, 44)
        Me.TextBox78.TabIndex = 16
        Me.TextBox78.Text = "0"
        '
        'Label43
        '
        Me.Label43.AutoSize = True
        Me.Label43.Location = New System.Drawing.Point(141, 66)
        Me.Label43.Name = "Label43"
        Me.Label43.Size = New System.Drawing.Size(23, 20)
        Me.Label43.TabIndex = 17
        Me.Label43.Text = "m"
        '
        'RadioButton31
        '
        Me.RadioButton31.AutoSize = True
        Me.RadioButton31.Location = New System.Drawing.Point(124, 46)
        Me.RadioButton31.Name = "RadioButton31"
        Me.RadioButton31.Size = New System.Drawing.Size(49, 24)
        Me.RadioButton31.TabIndex = 2
        Me.RadioButton31.TabStop = True
        Me.RadioButton31.Text = "No"
        Me.RadioButton31.UseVisualStyleBackColor = True
        '
        'RadioButton32
        '
        Me.RadioButton32.AutoSize = True
        Me.RadioButton32.Location = New System.Drawing.Point(26, 46)
        Me.RadioButton32.Name = "RadioButton32"
        Me.RadioButton32.Size = New System.Drawing.Size(43, 24)
        Me.RadioButton32.TabIndex = 1
        Me.RadioButton32.TabStop = True
        Me.RadioButton32.Text = "Si"
        Me.RadioButton32.UseVisualStyleBackColor = True
        '
        'GroupBox50
        '
        Me.GroupBox50.Controls.Add(Me.Label114)
        Me.GroupBox50.Controls.Add(Me.TextBox100)
        Me.GroupBox50.Controls.Add(Me.Label113)
        Me.GroupBox50.Controls.Add(Me.Button118)
        Me.GroupBox50.Controls.Add(Me.TextBox99)
        Me.GroupBox50.Controls.Add(Me.Label112)
        Me.GroupBox50.Controls.Add(Me.RadioButton25)
        Me.GroupBox50.Controls.Add(Me.RadioButton26)
        Me.GroupBox50.Location = New System.Drawing.Point(12, 27)
        Me.GroupBox50.Name = "GroupBox50"
        Me.GroupBox50.Size = New System.Drawing.Size(313, 237)
        Me.GroupBox50.TabIndex = 2
        Me.GroupBox50.TabStop = False
        Me.GroupBox50.Text = "Medición de Area"
        '
        'Label114
        '
        Me.Label114.AutoSize = True
        Me.Label114.Location = New System.Drawing.Point(253, 207)
        Me.Label114.Name = "Label114"
        Me.Label114.Size = New System.Drawing.Size(37, 20)
        Me.Label114.TabIndex = 35
        Me.Label114.Text = "Ha."
        '
        'TextBox100
        '
        Me.TextBox100.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox100.Location = New System.Drawing.Point(128, 183)
        Me.TextBox100.Name = "TextBox100"
        Me.TextBox100.Size = New System.Drawing.Size(119, 44)
        Me.TextBox100.TabIndex = 33
        Me.TextBox100.Text = "0"
        '
        'Label113
        '
        Me.Label113.AutoSize = True
        Me.Label113.Location = New System.Drawing.Point(13, 200)
        Me.Label113.Name = "Label113"
        Me.Label113.Size = New System.Drawing.Size(95, 20)
        Me.Label113.TabIndex = 34
        Me.Label113.Text = "Superficie:"
        '
        'Button118
        '
        Me.Button118.Location = New System.Drawing.Point(147, 110)
        Me.Button118.Name = "Button118"
        Me.Button118.Size = New System.Drawing.Size(151, 65)
        Me.Button118.TabIndex = 32
        Me.Button118.Text = "Iniciar Medición"
        Me.Button118.UseVisualStyleBackColor = True
        '
        'TextBox99
        '
        Me.TextBox99.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox99.Location = New System.Drawing.Point(15, 130)
        Me.TextBox99.Name = "TextBox99"
        Me.TextBox99.Size = New System.Drawing.Size(119, 44)
        Me.TextBox99.TabIndex = 10
        Me.TextBox99.Text = "0"
        '
        'Label112
        '
        Me.Label112.AutoSize = True
        Me.Label112.Location = New System.Drawing.Point(15, 106)
        Me.Label112.Name = "Label112"
        Me.Label112.Size = New System.Drawing.Size(100, 20)
        Me.Label112.TabIndex = 11
        Me.Label112.Text = "Ampliar (m)"
        '
        'RadioButton25
        '
        Me.RadioButton25.AutoSize = True
        Me.RadioButton25.Location = New System.Drawing.Point(17, 70)
        Me.RadioButton25.Name = "RadioButton25"
        Me.RadioButton25.Size = New System.Drawing.Size(229, 24)
        Me.RadioButton25.TabIndex = 2
        Me.RadioButton25.Text = "Vuelta en sentido horario"
        Me.RadioButton25.UseVisualStyleBackColor = True
        '
        'RadioButton26
        '
        Me.RadioButton26.AutoSize = True
        Me.RadioButton26.Checked = True
        Me.RadioButton26.Location = New System.Drawing.Point(17, 30)
        Me.RadioButton26.Name = "RadioButton26"
        Me.RadioButton26.Size = New System.Drawing.Size(265, 24)
        Me.RadioButton26.TabIndex = 1
        Me.RadioButton26.TabStop = True
        Me.RadioButton26.Text = "Vuelta en sentido anti-horario"
        Me.RadioButton26.UseVisualStyleBackColor = True
        '
        'GroupBox46
        '
        Me.GroupBox46.Controls.Add(Me.GroupBox47)
        Me.GroupBox46.Controls.Add(Me.CheckBox89)
        Me.GroupBox46.Location = New System.Drawing.Point(264, 29)
        Me.GroupBox46.Name = "GroupBox46"
        Me.GroupBox46.Size = New System.Drawing.Size(228, 361)
        Me.GroupBox46.TabIndex = 16
        Me.GroupBox46.TabStop = False
        Me.GroupBox46.Text = "Sonidos y Alarmas"
        '
        'GroupBox47
        '
        Me.GroupBox47.Controls.Add(Me.TextBox14)
        Me.GroupBox47.Controls.Add(Me.Label11)
        Me.GroupBox47.Controls.Add(Me.TextBox6)
        Me.GroupBox47.Controls.Add(Me.Label10)
        Me.GroupBox47.Controls.Add(Me.CheckBox91)
        Me.GroupBox47.Controls.Add(Me.CheckBox90)
        Me.GroupBox47.Location = New System.Drawing.Point(13, 106)
        Me.GroupBox47.Name = "GroupBox47"
        Me.GroupBox47.Size = New System.Drawing.Size(203, 238)
        Me.GroupBox47.TabIndex = 1
        Me.GroupBox47.TabStop = False
        Me.GroupBox47.Text = "Alarma de Velocidad"
        '
        'TextBox14
        '
        Me.TextBox14.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox14.Location = New System.Drawing.Point(14, 184)
        Me.TextBox14.Name = "TextBox14"
        Me.TextBox14.Size = New System.Drawing.Size(119, 44)
        Me.TextBox14.TabIndex = 8
        Me.TextBox14.Text = "0"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(130, 207)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(69, 20)
        Me.Label11.TabIndex = 10
        Me.Label11.Text = "Km / h. "
        '
        'TextBox6
        '
        Me.TextBox6.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox6.Location = New System.Drawing.Point(14, 74)
        Me.TextBox6.Name = "TextBox6"
        Me.TextBox6.Size = New System.Drawing.Size(119, 44)
        Me.TextBox6.TabIndex = 7
        Me.TextBox6.Text = "0"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(130, 97)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(69, 20)
        Me.Label10.TabIndex = 9
        Me.Label10.Text = "Km / h. "
        '
        'CheckBox91
        '
        Me.CheckBox91.AutoSize = True
        Me.CheckBox91.Location = New System.Drawing.Point(14, 148)
        Me.CheckBox91.Name = "CheckBox91"
        Me.CheckBox91.Size = New System.Drawing.Size(168, 24)
        Me.CheckBox91.TabIndex = 2
        Me.CheckBox91.Text = "Velocidad Mínima"
        Me.CheckBox91.UseVisualStyleBackColor = True
        '
        'CheckBox90
        '
        Me.CheckBox90.AutoSize = True
        Me.CheckBox90.Location = New System.Drawing.Point(14, 35)
        Me.CheckBox90.Name = "CheckBox90"
        Me.CheckBox90.Size = New System.Drawing.Size(172, 24)
        Me.CheckBox90.TabIndex = 1
        Me.CheckBox90.Text = "Velocidad Máxima"
        Me.CheckBox90.UseVisualStyleBackColor = True
        '
        'CheckBox89
        '
        Me.CheckBox89.AutoSize = True
        Me.CheckBox89.Location = New System.Drawing.Point(30, 46)
        Me.CheckBox89.Name = "CheckBox89"
        Me.CheckBox89.Size = New System.Drawing.Size(165, 24)
        Me.CheckBox89.TabIndex = 0
        Me.CheckBox89.Text = "Beep de Pantalla"
        Me.CheckBox89.UseVisualStyleBackColor = True
        '
        'GroupBox45
        '
        Me.GroupBox45.Controls.Add(Me.RadioButton24)
        Me.GroupBox45.Controls.Add(Me.RadioButton23)
        Me.GroupBox45.Location = New System.Drawing.Point(16, 274)
        Me.GroupBox45.Name = "GroupBox45"
        Me.GroupBox45.Size = New System.Drawing.Size(232, 116)
        Me.GroupBox45.TabIndex = 15
        Me.GroupBox45.TabStop = False
        Me.GroupBox45.Text = "Tipo de guiado"
        '
        'RadioButton24
        '
        Me.RadioButton24.AutoSize = True
        Me.RadioButton24.Location = New System.Drawing.Point(32, 78)
        Me.RadioButton24.Name = "RadioButton24"
        Me.RadioButton24.Size = New System.Drawing.Size(136, 24)
        Me.RadioButton24.TabIndex = 1
        Me.RadioButton24.TabStop = True
        Me.RadioButton24.Text = "Guiado Curvo"
        Me.RadioButton24.UseVisualStyleBackColor = True
        '
        'RadioButton23
        '
        Me.RadioButton23.AutoSize = True
        Me.RadioButton23.Location = New System.Drawing.Point(32, 34)
        Me.RadioButton23.Name = "RadioButton23"
        Me.RadioButton23.Size = New System.Drawing.Size(138, 24)
        Me.RadioButton23.TabIndex = 0
        Me.RadioButton23.TabStop = True
        Me.RadioButton23.Text = "Guiado Recto"
        Me.RadioButton23.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(195, 163)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(23, 20)
        Me.Label6.TabIndex = 7
        Me.Label6.Text = "m"
        '
        'TextBox3
        '
        Me.TextBox3.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox3.Location = New System.Drawing.Point(71, 141)
        Me.TextBox3.Name = "TextBox3"
        Me.TextBox3.Size = New System.Drawing.Size(119, 44)
        Me.TextBox3.TabIndex = 6
        Me.TextBox3.Text = "0"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(44, 114)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(174, 20)
        Me.Label7.TabIndex = 5
        Me.Label7.Text = "Distancia GPS al eje"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(194, 76)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(23, 20)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "m"
        '
        'TextBox2
        '
        Me.TextBox2.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox2.Location = New System.Drawing.Point(71, 55)
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.Size = New System.Drawing.Size(119, 44)
        Me.TextBox2.TabIndex = 3
        Me.TextBox2.Text = "0"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(60, 28)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(146, 20)
        Me.Label4.TabIndex = 2
        Me.Label4.Text = "Ancho de trabajo"
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.TabControl2)
        Me.GroupBox3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox3.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(718, 372)
        Me.GroupBox3.TabIndex = 99
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Trabajos"
        Me.GroupBox3.Visible = False
        '
        'TabControl2
        '
        Me.TabControl2.Controls.Add(Me.TabPage4)
        Me.TabControl2.Controls.Add(Me.TabPage13)
        Me.TabControl2.Controls.Add(Me.TabPage3)
        Me.TabControl2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControl2.Location = New System.Drawing.Point(6, 35)
        Me.TabControl2.Name = "TabControl2"
        Me.TabControl2.Padding = New System.Drawing.Point(6, 10)
        Me.TabControl2.SelectedIndex = 0
        Me.TabControl2.Size = New System.Drawing.Size(701, 331)
        Me.TabControl2.TabIndex = 104
        '
        'TabPage4
        '
        Me.TabPage4.BackColor = System.Drawing.SystemColors.Control
        Me.TabPage4.Controls.Add(Me.GroupBox59)
        Me.TabPage4.Controls.Add(Me.GroupBox60)
        Me.TabPage4.Controls.Add(Me.Button113)
        Me.TabPage4.Controls.Add(Me.Button5)
        Me.TabPage4.Location = New System.Drawing.Point(4, 43)
        Me.TabPage4.Name = "TabPage4"
        Me.TabPage4.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage4.Size = New System.Drawing.Size(693, 284)
        Me.TabPage4.TabIndex = 1
        Me.TabPage4.Text = "Guardar el Trabajo Actual"
        '
        'GroupBox59
        '
        Me.GroupBox59.Controls.Add(Me.Button112)
        Me.GroupBox59.Controls.Add(Me.Label8)
        Me.GroupBox59.Controls.Add(Me.GroupBox7)
        Me.GroupBox59.Controls.Add(Me.Button108)
        Me.GroupBox59.Controls.Add(Me.TextBox4)
        Me.GroupBox59.Location = New System.Drawing.Point(1, 4)
        Me.GroupBox59.Name = "GroupBox59"
        Me.GroupBox59.Size = New System.Drawing.Size(690, 270)
        Me.GroupBox59.TabIndex = 114
        Me.GroupBox59.TabStop = False
        Me.GroupBox59.Text = "Exportar Trabajos"
        Me.GroupBox59.Visible = False
        '
        'Button112
        '
        Me.Button112.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button112.Location = New System.Drawing.Point(10, 217)
        Me.Button112.Name = "Button112"
        Me.Button112.Size = New System.Drawing.Size(202, 44)
        Me.Button112.TabIndex = 114
        Me.Button112.Text = "Cancelar"
        Me.Button112.UseVisualStyleBackColor = True
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(8, 25)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(253, 20)
        Me.Label8.TabIndex = 113
        Me.Label8.Text = "Nombre del Trabajo a Exportar"
        '
        'GroupBox7
        '
        Me.GroupBox7.Controls.Add(Me.ProgressBar3)
        Me.GroupBox7.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox7.Location = New System.Drawing.Point(7, 138)
        Me.GroupBox7.Name = "GroupBox7"
        Me.GroupBox7.Size = New System.Drawing.Size(674, 70)
        Me.GroupBox7.TabIndex = 108
        Me.GroupBox7.TabStop = False
        Me.GroupBox7.Text = "Exportando Trabajo"
        Me.GroupBox7.Visible = False
        '
        'ProgressBar3
        '
        Me.ProgressBar3.Location = New System.Drawing.Point(6, 19)
        Me.ProgressBar3.Name = "ProgressBar3"
        Me.ProgressBar3.Size = New System.Drawing.Size(662, 37)
        Me.ProgressBar3.TabIndex = 102
        Me.ProgressBar3.Visible = False
        '
        'Button108
        '
        Me.Button108.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button108.Location = New System.Drawing.Point(476, 217)
        Me.Button108.Name = "Button108"
        Me.Button108.Size = New System.Drawing.Size(202, 44)
        Me.Button108.TabIndex = 109
        Me.Button108.Text = "Exportar trabajo"
        Me.Button108.UseVisualStyleBackColor = True
        '
        'TextBox4
        '
        Me.TextBox4.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox4.Location = New System.Drawing.Point(10, 51)
        Me.TextBox4.Name = "TextBox4"
        Me.TextBox4.Size = New System.Drawing.Size(676, 44)
        Me.TextBox4.TabIndex = 112
        '
        'GroupBox60
        '
        Me.GroupBox60.Controls.Add(Me.ProgressBar4)
        Me.GroupBox60.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox60.Location = New System.Drawing.Point(9, 107)
        Me.GroupBox60.Name = "GroupBox60"
        Me.GroupBox60.Size = New System.Drawing.Size(674, 70)
        Me.GroupBox60.TabIndex = 116
        Me.GroupBox60.TabStop = False
        Me.GroupBox60.Text = "Grabando Trabajo"
        Me.GroupBox60.Visible = False
        '
        'ProgressBar4
        '
        Me.ProgressBar4.Location = New System.Drawing.Point(6, 19)
        Me.ProgressBar4.Name = "ProgressBar4"
        Me.ProgressBar4.Size = New System.Drawing.Size(662, 37)
        Me.ProgressBar4.TabIndex = 102
        '
        'Button113
        '
        Me.Button113.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button113.Location = New System.Drawing.Point(11, 229)
        Me.Button113.Name = "Button113"
        Me.Button113.Size = New System.Drawing.Size(202, 44)
        Me.Button113.TabIndex = 115
        Me.Button113.Text = "Exportar un trabajo"
        Me.Button113.UseVisualStyleBackColor = True
        '
        'Button5
        '
        Me.Button5.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button5.Location = New System.Drawing.Point(477, 228)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(202, 44)
        Me.Button5.TabIndex = 106
        Me.Button5.Text = "Guardar trabajo"
        Me.Button5.UseVisualStyleBackColor = True
        '
        'TabPage13
        '
        Me.TabPage13.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.TabPage13.Controls.Add(Me.Label107)
        Me.TabPage13.Controls.Add(Me.Button111)
        Me.TabPage13.Controls.Add(Me.TextBox91)
        Me.TabPage13.Location = New System.Drawing.Point(4, 43)
        Me.TabPage13.Name = "TabPage13"
        Me.TabPage13.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage13.Size = New System.Drawing.Size(693, 284)
        Me.TabPage13.TabIndex = 2
        Me.TabPage13.Text = "Nuevo Trabajo"
        '
        'Label107
        '
        Me.Label107.AutoSize = True
        Me.Label107.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label107.Location = New System.Drawing.Point(7, 19)
        Me.Label107.Name = "Label107"
        Me.Label107.Size = New System.Drawing.Size(220, 20)
        Me.Label107.TabIndex = 111
        Me.Label107.Text = "Nombre del Nuevo Trabajo"
        '
        'Button111
        '
        Me.Button111.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button111.Location = New System.Drawing.Point(358, 221)
        Me.Button111.Name = "Button111"
        Me.Button111.Size = New System.Drawing.Size(321, 44)
        Me.Button111.TabIndex = 110
        Me.Button111.Text = "Crear Nuevo trabajo"
        Me.Button111.UseVisualStyleBackColor = True
        '
        'TextBox91
        '
        Me.TextBox91.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox91.Location = New System.Drawing.Point(9, 56)
        Me.TextBox91.Name = "TextBox91"
        Me.TextBox91.Size = New System.Drawing.Size(676, 44)
        Me.TextBox91.TabIndex = 109
        '
        'TabPage3
        '
        Me.TabPage3.BackColor = System.Drawing.SystemColors.Control
        Me.TabPage3.Controls.Add(Me.GroupBox6)
        Me.TabPage3.Controls.Add(Me.Button13)
        Me.TabPage3.Controls.Add(Me.ListBox2)
        Me.TabPage3.Location = New System.Drawing.Point(4, 43)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage3.Size = New System.Drawing.Size(693, 284)
        Me.TabPage3.TabIndex = 0
        Me.TabPage3.Text = "Cargar Trabajos Guardados "
        '
        'GroupBox6
        '
        Me.GroupBox6.Controls.Add(Me.ProgressBar1)
        Me.GroupBox6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox6.Location = New System.Drawing.Point(215, 223)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Size = New System.Drawing.Size(472, 62)
        Me.GroupBox6.TabIndex = 104
        Me.GroupBox6.TabStop = False
        Me.GroupBox6.Text = "Cargando Trabajo"
        Me.GroupBox6.Visible = False
        '
        'ProgressBar1
        '
        Me.ProgressBar1.Location = New System.Drawing.Point(6, 19)
        Me.ProgressBar1.Name = "ProgressBar1"
        Me.ProgressBar1.Size = New System.Drawing.Size(460, 37)
        Me.ProgressBar1.TabIndex = 102
        Me.ProgressBar1.Visible = False
        '
        'Button13
        '
        Me.Button13.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button13.Location = New System.Drawing.Point(6, 236)
        Me.Button13.Name = "Button13"
        Me.Button13.Size = New System.Drawing.Size(202, 44)
        Me.Button13.TabIndex = 9
        Me.Button13.Text = "Cargar trabajo"
        Me.Button13.UseVisualStyleBackColor = True
        '
        'ListBox2
        '
        Me.ListBox2.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ListBox2.FormattingEnabled = True
        Me.ListBox2.ItemHeight = 25
        Me.ListBox2.Location = New System.Drawing.Point(6, 12)
        Me.ListBox2.Name = "ListBox2"
        Me.ListBox2.Size = New System.Drawing.Size(681, 204)
        Me.ListBox2.TabIndex = 8
        '
        'GroupBox29
        '
        Me.GroupBox29.Controls.Add(Me.TabControl4)
        Me.GroupBox29.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox29.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox29.Name = "GroupBox29"
        Me.GroupBox29.Size = New System.Drawing.Size(1091, 768)
        Me.GroupBox29.TabIndex = 110
        Me.GroupBox29.TabStop = False
        Me.GroupBox29.Text = "Motores"
        Me.GroupBox29.Visible = False
        '
        'TabControl4
        '
        Me.TabControl4.Controls.Add(Me.TabPage10)
        Me.TabControl4.Controls.Add(Me.TabPage11)
        Me.TabControl4.Controls.Add(Me.TabPage12)
        Me.TabControl4.Controls.Add(Me.TabPage14)
        Me.TabControl4.Location = New System.Drawing.Point(8, 31)
        Me.TabControl4.Name = "TabControl4"
        Me.TabControl4.Padding = New System.Drawing.Point(6, 10)
        Me.TabControl4.SelectedIndex = 0
        Me.TabControl4.Size = New System.Drawing.Size(1079, 732)
        Me.TabControl4.TabIndex = 0
        '
        'TabPage10
        '
        Me.TabPage10.BackColor = System.Drawing.SystemColors.Control
        Me.TabPage10.Controls.Add(Me.CheckBox106)
        Me.TabPage10.Controls.Add(Me.TextBox96)
        Me.TabPage10.Controls.Add(Me.Label108)
        Me.TabPage10.Controls.Add(Me.TextBox85)
        Me.TabPage10.Controls.Add(Me.Label95)
        Me.TabPage10.Controls.Add(Me.TextBox84)
        Me.TabPage10.Controls.Add(Me.Label94)
        Me.TabPage10.Controls.Add(Me.ComboBox17)
        Me.TabPage10.Controls.Add(Me.GroupBox33)
        Me.TabPage10.Controls.Add(Me.GroupBox32)
        Me.TabPage10.Controls.Add(Me.GroupBox31)
        Me.TabPage10.Controls.Add(Me.TextBox45)
        Me.TabPage10.Controls.Add(Me.Label48)
        Me.TabPage10.Controls.Add(Me.TextBox46)
        Me.TabPage10.Controls.Add(Me.Label49)
        Me.TabPage10.Controls.Add(Me.Button79)
        Me.TabPage10.Controls.Add(Me.Button80)
        Me.TabPage10.Controls.Add(Me.Button81)
        Me.TabPage10.Controls.Add(Me.GroupBox30)
        Me.TabPage10.Controls.Add(Me.Button82)
        Me.TabPage10.Controls.Add(Me.Button83)
        Me.TabPage10.Controls.Add(Me.Button84)
        Me.TabPage10.Controls.Add(Me.Label47)
        Me.TabPage10.Controls.Add(Me.TextBox44)
        Me.TabPage10.Controls.Add(Me.GroupBox34)
        Me.TabPage10.Controls.Add(Me.GroupBox36)
        Me.TabPage10.Controls.Add(Me.GroupBox37)
        Me.TabPage10.Controls.Add(Me.TextBox48)
        Me.TabPage10.Controls.Add(Me.Label52)
        Me.TabPage10.Location = New System.Drawing.Point(4, 43)
        Me.TabPage10.Name = "TabPage10"
        Me.TabPage10.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage10.Size = New System.Drawing.Size(1071, 685)
        Me.TabPage10.TabIndex = 0
        Me.TabPage10.Text = "Configurar Motores en Máquina"
        '
        'CheckBox106
        '
        Me.CheckBox106.AutoSize = True
        Me.CheckBox106.Location = New System.Drawing.Point(399, 14)
        Me.CheckBox106.Name = "CheckBox106"
        Me.CheckBox106.Size = New System.Drawing.Size(196, 24)
        Me.CheckBox106.TabIndex = 43
        Me.CheckBox106.Text = "Corrección de curvas"
        Me.CheckBox106.UseVisualStyleBackColor = True
        Me.CheckBox106.Visible = False
        '
        'TextBox96
        '
        Me.TextBox96.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox96.Location = New System.Drawing.Point(303, 88)
        Me.TextBox96.Name = "TextBox96"
        Me.TextBox96.Size = New System.Drawing.Size(73, 31)
        Me.TextBox96.TabIndex = 42
        Me.TextBox96.Text = "0"
        '
        'Label108
        '
        Me.Label108.AutoSize = True
        Me.Label108.Location = New System.Drawing.Point(106, 93)
        Me.Label108.Name = "Label108"
        Me.Label108.Size = New System.Drawing.Size(187, 20)
        Me.Label108.TabIndex = 41
        Me.Label108.Text = "Posición del Encoder :"
        '
        'TextBox85
        '
        Me.TextBox85.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox85.Location = New System.Drawing.Point(712, 91)
        Me.TextBox85.Name = "TextBox85"
        Me.TextBox85.Size = New System.Drawing.Size(114, 31)
        Me.TextBox85.TabIndex = 40
        Me.TextBox85.Text = "0"
        '
        'Label95
        '
        Me.Label95.AutoSize = True
        Me.Label95.Location = New System.Drawing.Point(486, 96)
        Me.Label95.Name = "Label95"
        Me.Label95.Size = New System.Drawing.Size(216, 20)
        Me.Label95.TabIndex = 39
        Me.Label95.Text = "Radio de Carga Encoder :"
        '
        'TextBox84
        '
        Me.TextBox84.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox84.Location = New System.Drawing.Point(753, 51)
        Me.TextBox84.Name = "TextBox84"
        Me.TextBox84.Size = New System.Drawing.Size(73, 31)
        Me.TextBox84.TabIndex = 38
        Me.TextBox84.Text = "0"
        '
        'Label94
        '
        Me.Label94.AutoSize = True
        Me.Label94.Location = New System.Drawing.Point(533, 56)
        Me.Label94.Name = "Label94"
        Me.Label94.Size = New System.Drawing.Size(210, 20)
        Me.Label94.TabIndex = 37
        Me.Label94.Text = "Pulsos x vuelta Encoder :"
        '
        'ComboBox17
        '
        Me.ComboBox17.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox17.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ComboBox17.FormattingEnabled = True
        Me.ComboBox17.Location = New System.Drawing.Point(16, 636)
        Me.ComboBox17.MaxDropDownItems = 15
        Me.ComboBox17.Name = "ComboBox17"
        Me.ComboBox17.Size = New System.Drawing.Size(402, 41)
        Me.ComboBox17.Sorted = True
        Me.ComboBox17.TabIndex = 36
        '
        'GroupBox33
        '
        Me.GroupBox33.Controls.Add(Me.TextBox89)
        Me.GroupBox33.Controls.Add(Me.Label99)
        Me.GroupBox33.Controls.Add(Me.TextBox63)
        Me.GroupBox33.Controls.Add(Me.Label66)
        Me.GroupBox33.Controls.Add(Me.CheckBox79)
        Me.GroupBox33.Controls.Add(Me.CheckBox80)
        Me.GroupBox33.Controls.Add(Me.CheckBox81)
        Me.GroupBox33.Controls.Add(Me.CheckBox82)
        Me.GroupBox33.Controls.Add(Me.CheckBox83)
        Me.GroupBox33.Controls.Add(Me.CheckBox84)
        Me.GroupBox33.Controls.Add(Me.CheckBox85)
        Me.GroupBox33.Controls.Add(Me.CheckBox86)
        Me.GroupBox33.Location = New System.Drawing.Point(16, 392)
        Me.GroupBox33.Name = "GroupBox33"
        Me.GroupBox33.Size = New System.Drawing.Size(838, 49)
        Me.GroupBox33.TabIndex = 35
        Me.GroupBox33.TabStop = False
        Me.GroupBox33.Text = "Motores de Ejes Habilitados en hilera 1"
        '
        'TextBox89
        '
        Me.TextBox89.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox89.Location = New System.Drawing.Point(638, 13)
        Me.TextBox89.Name = "TextBox89"
        Me.TextBox89.Size = New System.Drawing.Size(55, 31)
        Me.TextBox89.TabIndex = 37
        Me.TextBox89.Text = "0"
        '
        'Label99
        '
        Me.Label99.AutoSize = True
        Me.Label99.Location = New System.Drawing.Point(546, 19)
        Me.Label99.Name = "Label99"
        Me.Label99.Size = New System.Drawing.Size(91, 20)
        Me.Label99.TabIndex = 36
        Me.Label99.Text = "D. e/ surc."
        '
        'TextBox63
        '
        Me.TextBox63.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox63.Location = New System.Drawing.Point(773, 13)
        Me.TextBox63.Name = "TextBox63"
        Me.TextBox63.Size = New System.Drawing.Size(55, 31)
        Me.TextBox63.TabIndex = 33
        Me.TextBox63.Text = "0"
        '
        'Label66
        '
        Me.Label66.AutoSize = True
        Me.Label66.Location = New System.Drawing.Point(700, 19)
        Me.Label66.Name = "Label66"
        Me.Label66.Size = New System.Drawing.Size(66, 20)
        Me.Label66.TabIndex = 32
        Me.Label66.Text = "Z Eje 1"
        '
        'CheckBox79
        '
        Me.CheckBox79.AutoSize = True
        Me.CheckBox79.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox79.Location = New System.Drawing.Point(497, 19)
        Me.CheckBox79.Name = "CheckBox79"
        Me.CheckBox79.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox79.TabIndex = 11
        Me.CheckBox79.Text = "8"
        Me.CheckBox79.UseVisualStyleBackColor = True
        '
        'CheckBox80
        '
        Me.CheckBox80.AutoSize = True
        Me.CheckBox80.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox80.Location = New System.Drawing.Point(428, 19)
        Me.CheckBox80.Name = "CheckBox80"
        Me.CheckBox80.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox80.TabIndex = 10
        Me.CheckBox80.Text = "7"
        Me.CheckBox80.UseVisualStyleBackColor = True
        '
        'CheckBox81
        '
        Me.CheckBox81.AutoSize = True
        Me.CheckBox81.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox81.Location = New System.Drawing.Point(359, 19)
        Me.CheckBox81.Name = "CheckBox81"
        Me.CheckBox81.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox81.TabIndex = 9
        Me.CheckBox81.Text = "6"
        Me.CheckBox81.UseVisualStyleBackColor = True
        '
        'CheckBox82
        '
        Me.CheckBox82.AutoSize = True
        Me.CheckBox82.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox82.Location = New System.Drawing.Point(290, 19)
        Me.CheckBox82.Name = "CheckBox82"
        Me.CheckBox82.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox82.TabIndex = 8
        Me.CheckBox82.Text = "5"
        Me.CheckBox82.UseVisualStyleBackColor = True
        '
        'CheckBox83
        '
        Me.CheckBox83.AutoSize = True
        Me.CheckBox83.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox83.Location = New System.Drawing.Point(221, 19)
        Me.CheckBox83.Name = "CheckBox83"
        Me.CheckBox83.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox83.TabIndex = 7
        Me.CheckBox83.Text = "4"
        Me.CheckBox83.UseVisualStyleBackColor = True
        '
        'CheckBox84
        '
        Me.CheckBox84.AutoSize = True
        Me.CheckBox84.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox84.Location = New System.Drawing.Point(152, 19)
        Me.CheckBox84.Name = "CheckBox84"
        Me.CheckBox84.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox84.TabIndex = 6
        Me.CheckBox84.Text = "3"
        Me.CheckBox84.UseVisualStyleBackColor = True
        '
        'CheckBox85
        '
        Me.CheckBox85.AutoSize = True
        Me.CheckBox85.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox85.Location = New System.Drawing.Point(83, 19)
        Me.CheckBox85.Name = "CheckBox85"
        Me.CheckBox85.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox85.TabIndex = 5
        Me.CheckBox85.Text = "2"
        Me.CheckBox85.UseVisualStyleBackColor = True
        '
        'CheckBox86
        '
        Me.CheckBox86.AutoSize = True
        Me.CheckBox86.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox86.Location = New System.Drawing.Point(14, 19)
        Me.CheckBox86.Name = "CheckBox86"
        Me.CheckBox86.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox86.TabIndex = 4
        Me.CheckBox86.Text = "1"
        Me.CheckBox86.UseVisualStyleBackColor = True
        '
        'GroupBox32
        '
        Me.GroupBox32.Controls.Add(Me.TextBox88)
        Me.GroupBox32.Controls.Add(Me.Label98)
        Me.GroupBox32.Controls.Add(Me.TextBox62)
        Me.GroupBox32.Controls.Add(Me.Label65)
        Me.GroupBox32.Controls.Add(Me.CheckBox71)
        Me.GroupBox32.Controls.Add(Me.CheckBox72)
        Me.GroupBox32.Controls.Add(Me.CheckBox73)
        Me.GroupBox32.Controls.Add(Me.CheckBox74)
        Me.GroupBox32.Controls.Add(Me.CheckBox75)
        Me.GroupBox32.Controls.Add(Me.CheckBox76)
        Me.GroupBox32.Controls.Add(Me.CheckBox77)
        Me.GroupBox32.Controls.Add(Me.CheckBox78)
        Me.GroupBox32.Location = New System.Drawing.Point(15, 335)
        Me.GroupBox32.Name = "GroupBox32"
        Me.GroupBox32.Size = New System.Drawing.Size(838, 49)
        Me.GroupBox32.TabIndex = 34
        Me.GroupBox32.TabStop = False
        Me.GroupBox32.Text = "Motores de Ejes Habilitados en hilera 2"
        '
        'TextBox88
        '
        Me.TextBox88.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox88.Location = New System.Drawing.Point(640, 13)
        Me.TextBox88.Name = "TextBox88"
        Me.TextBox88.Size = New System.Drawing.Size(55, 31)
        Me.TextBox88.TabIndex = 37
        Me.TextBox88.Text = "0"
        '
        'Label98
        '
        Me.Label98.AutoSize = True
        Me.Label98.Location = New System.Drawing.Point(548, 19)
        Me.Label98.Name = "Label98"
        Me.Label98.Size = New System.Drawing.Size(91, 20)
        Me.Label98.TabIndex = 36
        Me.Label98.Text = "D. e/ surc."
        '
        'TextBox62
        '
        Me.TextBox62.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox62.Location = New System.Drawing.Point(773, 13)
        Me.TextBox62.Name = "TextBox62"
        Me.TextBox62.Size = New System.Drawing.Size(55, 31)
        Me.TextBox62.TabIndex = 33
        Me.TextBox62.Text = "0"
        '
        'Label65
        '
        Me.Label65.AutoSize = True
        Me.Label65.Location = New System.Drawing.Point(700, 19)
        Me.Label65.Name = "Label65"
        Me.Label65.Size = New System.Drawing.Size(66, 20)
        Me.Label65.TabIndex = 32
        Me.Label65.Text = "Z Eje 2"
        '
        'CheckBox71
        '
        Me.CheckBox71.AutoSize = True
        Me.CheckBox71.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox71.Location = New System.Drawing.Point(497, 19)
        Me.CheckBox71.Name = "CheckBox71"
        Me.CheckBox71.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox71.TabIndex = 11
        Me.CheckBox71.Text = "8"
        Me.CheckBox71.UseVisualStyleBackColor = True
        '
        'CheckBox72
        '
        Me.CheckBox72.AutoSize = True
        Me.CheckBox72.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox72.Location = New System.Drawing.Point(428, 19)
        Me.CheckBox72.Name = "CheckBox72"
        Me.CheckBox72.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox72.TabIndex = 10
        Me.CheckBox72.Text = "7"
        Me.CheckBox72.UseVisualStyleBackColor = True
        '
        'CheckBox73
        '
        Me.CheckBox73.AutoSize = True
        Me.CheckBox73.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox73.Location = New System.Drawing.Point(359, 19)
        Me.CheckBox73.Name = "CheckBox73"
        Me.CheckBox73.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox73.TabIndex = 9
        Me.CheckBox73.Text = "6"
        Me.CheckBox73.UseVisualStyleBackColor = True
        '
        'CheckBox74
        '
        Me.CheckBox74.AutoSize = True
        Me.CheckBox74.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox74.Location = New System.Drawing.Point(290, 19)
        Me.CheckBox74.Name = "CheckBox74"
        Me.CheckBox74.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox74.TabIndex = 8
        Me.CheckBox74.Text = "5"
        Me.CheckBox74.UseVisualStyleBackColor = True
        '
        'CheckBox75
        '
        Me.CheckBox75.AutoSize = True
        Me.CheckBox75.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox75.Location = New System.Drawing.Point(221, 19)
        Me.CheckBox75.Name = "CheckBox75"
        Me.CheckBox75.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox75.TabIndex = 7
        Me.CheckBox75.Text = "4"
        Me.CheckBox75.UseVisualStyleBackColor = True
        '
        'CheckBox76
        '
        Me.CheckBox76.AutoSize = True
        Me.CheckBox76.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox76.Location = New System.Drawing.Point(152, 19)
        Me.CheckBox76.Name = "CheckBox76"
        Me.CheckBox76.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox76.TabIndex = 6
        Me.CheckBox76.Text = "3"
        Me.CheckBox76.UseVisualStyleBackColor = True
        '
        'CheckBox77
        '
        Me.CheckBox77.AutoSize = True
        Me.CheckBox77.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox77.Location = New System.Drawing.Point(83, 19)
        Me.CheckBox77.Name = "CheckBox77"
        Me.CheckBox77.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox77.TabIndex = 5
        Me.CheckBox77.Text = "2"
        Me.CheckBox77.UseVisualStyleBackColor = True
        '
        'CheckBox78
        '
        Me.CheckBox78.AutoSize = True
        Me.CheckBox78.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox78.Location = New System.Drawing.Point(14, 19)
        Me.CheckBox78.Name = "CheckBox78"
        Me.CheckBox78.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox78.TabIndex = 4
        Me.CheckBox78.Text = "1"
        Me.CheckBox78.UseVisualStyleBackColor = True
        '
        'GroupBox31
        '
        Me.GroupBox31.Controls.Add(Me.TextBox87)
        Me.GroupBox31.Controls.Add(Me.Label97)
        Me.GroupBox31.Controls.Add(Me.TextBox61)
        Me.GroupBox31.Controls.Add(Me.Label64)
        Me.GroupBox31.Controls.Add(Me.CheckBox63)
        Me.GroupBox31.Controls.Add(Me.CheckBox64)
        Me.GroupBox31.Controls.Add(Me.CheckBox65)
        Me.GroupBox31.Controls.Add(Me.CheckBox66)
        Me.GroupBox31.Controls.Add(Me.CheckBox67)
        Me.GroupBox31.Controls.Add(Me.CheckBox68)
        Me.GroupBox31.Controls.Add(Me.CheckBox69)
        Me.GroupBox31.Controls.Add(Me.CheckBox70)
        Me.GroupBox31.Location = New System.Drawing.Point(15, 278)
        Me.GroupBox31.Name = "GroupBox31"
        Me.GroupBox31.Size = New System.Drawing.Size(838, 49)
        Me.GroupBox31.TabIndex = 33
        Me.GroupBox31.TabStop = False
        Me.GroupBox31.Text = "Motores de Ejes Habilitados en hilera 3"
        '
        'TextBox87
        '
        Me.TextBox87.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox87.Location = New System.Drawing.Point(640, 13)
        Me.TextBox87.Name = "TextBox87"
        Me.TextBox87.Size = New System.Drawing.Size(55, 31)
        Me.TextBox87.TabIndex = 37
        Me.TextBox87.Text = "0"
        '
        'Label97
        '
        Me.Label97.AutoSize = True
        Me.Label97.Location = New System.Drawing.Point(548, 19)
        Me.Label97.Name = "Label97"
        Me.Label97.Size = New System.Drawing.Size(91, 20)
        Me.Label97.TabIndex = 36
        Me.Label97.Text = "D. e/ surc."
        '
        'TextBox61
        '
        Me.TextBox61.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox61.Location = New System.Drawing.Point(773, 13)
        Me.TextBox61.Name = "TextBox61"
        Me.TextBox61.Size = New System.Drawing.Size(55, 31)
        Me.TextBox61.TabIndex = 33
        Me.TextBox61.Text = "0"
        '
        'Label64
        '
        Me.Label64.AutoSize = True
        Me.Label64.Location = New System.Drawing.Point(700, 19)
        Me.Label64.Name = "Label64"
        Me.Label64.Size = New System.Drawing.Size(66, 20)
        Me.Label64.TabIndex = 32
        Me.Label64.Text = "Z Eje 3"
        '
        'CheckBox63
        '
        Me.CheckBox63.AutoSize = True
        Me.CheckBox63.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox63.Location = New System.Drawing.Point(497, 19)
        Me.CheckBox63.Name = "CheckBox63"
        Me.CheckBox63.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox63.TabIndex = 11
        Me.CheckBox63.Text = "8"
        Me.CheckBox63.UseVisualStyleBackColor = True
        '
        'CheckBox64
        '
        Me.CheckBox64.AutoSize = True
        Me.CheckBox64.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox64.Location = New System.Drawing.Point(428, 19)
        Me.CheckBox64.Name = "CheckBox64"
        Me.CheckBox64.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox64.TabIndex = 10
        Me.CheckBox64.Text = "7"
        Me.CheckBox64.UseVisualStyleBackColor = True
        '
        'CheckBox65
        '
        Me.CheckBox65.AutoSize = True
        Me.CheckBox65.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox65.Location = New System.Drawing.Point(359, 19)
        Me.CheckBox65.Name = "CheckBox65"
        Me.CheckBox65.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox65.TabIndex = 9
        Me.CheckBox65.Text = "6"
        Me.CheckBox65.UseVisualStyleBackColor = True
        '
        'CheckBox66
        '
        Me.CheckBox66.AutoSize = True
        Me.CheckBox66.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox66.Location = New System.Drawing.Point(290, 19)
        Me.CheckBox66.Name = "CheckBox66"
        Me.CheckBox66.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox66.TabIndex = 8
        Me.CheckBox66.Text = "5"
        Me.CheckBox66.UseVisualStyleBackColor = True
        '
        'CheckBox67
        '
        Me.CheckBox67.AutoSize = True
        Me.CheckBox67.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox67.Location = New System.Drawing.Point(221, 19)
        Me.CheckBox67.Name = "CheckBox67"
        Me.CheckBox67.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox67.TabIndex = 7
        Me.CheckBox67.Text = "4"
        Me.CheckBox67.UseVisualStyleBackColor = True
        '
        'CheckBox68
        '
        Me.CheckBox68.AutoSize = True
        Me.CheckBox68.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox68.Location = New System.Drawing.Point(152, 19)
        Me.CheckBox68.Name = "CheckBox68"
        Me.CheckBox68.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox68.TabIndex = 6
        Me.CheckBox68.Text = "3"
        Me.CheckBox68.UseVisualStyleBackColor = True
        '
        'CheckBox69
        '
        Me.CheckBox69.AutoSize = True
        Me.CheckBox69.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox69.Location = New System.Drawing.Point(83, 19)
        Me.CheckBox69.Name = "CheckBox69"
        Me.CheckBox69.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox69.TabIndex = 5
        Me.CheckBox69.Text = "2"
        Me.CheckBox69.UseVisualStyleBackColor = True
        '
        'CheckBox70
        '
        Me.CheckBox70.AutoSize = True
        Me.CheckBox70.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox70.Location = New System.Drawing.Point(14, 19)
        Me.CheckBox70.Name = "CheckBox70"
        Me.CheckBox70.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox70.TabIndex = 4
        Me.CheckBox70.Text = "1"
        Me.CheckBox70.UseVisualStyleBackColor = True
        '
        'TextBox45
        '
        Me.TextBox45.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox45.Location = New System.Drawing.Point(753, 10)
        Me.TextBox45.Name = "TextBox45"
        Me.TextBox45.Size = New System.Drawing.Size(73, 31)
        Me.TextBox45.TabIndex = 32
        Me.TextBox45.Text = "0"
        '
        'Label48
        '
        Me.Label48.AutoSize = True
        Me.Label48.Location = New System.Drawing.Point(616, 15)
        Me.Label48.Name = "Label48"
        Me.Label48.Size = New System.Drawing.Size(127, 20)
        Me.Label48.TabIndex = 31
        Me.Label48.Text = "Z de Encoder :"
        '
        'TextBox46
        '
        Me.TextBox46.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox46.Location = New System.Drawing.Point(303, 49)
        Me.TextBox46.Name = "TextBox46"
        Me.TextBox46.Size = New System.Drawing.Size(73, 31)
        Me.TextBox46.TabIndex = 30
        Me.TextBox46.Text = "0"
        '
        'Label49
        '
        Me.Label49.AutoSize = True
        Me.Label49.Location = New System.Drawing.Point(71, 54)
        Me.Label49.Name = "Label49"
        Me.Label49.Size = New System.Drawing.Size(222, 20)
        Me.Label49.TabIndex = 29
        Me.Label49.Text = "Z de Motores de Cuerpos :"
        '
        'Button79
        '
        Me.Button79.Location = New System.Drawing.Point(870, 274)
        Me.Button79.Name = "Button79"
        Me.Button79.Size = New System.Drawing.Size(186, 78)
        Me.Button79.TabIndex = 28
        Me.Button79.Text = "Establecer como Máquina predeterminada"
        Me.Button79.UseVisualStyleBackColor = True
        '
        'Button80
        '
        Me.Button80.Location = New System.Drawing.Point(870, 607)
        Me.Button80.Name = "Button80"
        Me.Button80.Size = New System.Drawing.Size(185, 78)
        Me.Button80.TabIndex = 27
        Me.Button80.Text = "Guardar Como Nueva Configuración de Máquina"
        Me.Button80.UseVisualStyleBackColor = True
        '
        'Button81
        '
        Me.Button81.Location = New System.Drawing.Point(870, 8)
        Me.Button81.Name = "Button81"
        Me.Button81.Size = New System.Drawing.Size(186, 78)
        Me.Button81.TabIndex = 26
        Me.Button81.Text = "Limpiar Valores Para Configurar Una Maquina Nueva"
        Me.Button81.UseVisualStyleBackColor = True
        '
        'GroupBox30
        '
        Me.GroupBox30.Controls.Add(Me.TextBox86)
        Me.GroupBox30.Controls.Add(Me.Label96)
        Me.GroupBox30.Controls.Add(Me.TextBox60)
        Me.GroupBox30.Controls.Add(Me.Label50)
        Me.GroupBox30.Controls.Add(Me.CheckBox34)
        Me.GroupBox30.Controls.Add(Me.CheckBox56)
        Me.GroupBox30.Controls.Add(Me.CheckBox57)
        Me.GroupBox30.Controls.Add(Me.CheckBox58)
        Me.GroupBox30.Controls.Add(Me.CheckBox59)
        Me.GroupBox30.Controls.Add(Me.CheckBox60)
        Me.GroupBox30.Controls.Add(Me.CheckBox61)
        Me.GroupBox30.Controls.Add(Me.CheckBox62)
        Me.GroupBox30.Location = New System.Drawing.Point(16, 221)
        Me.GroupBox30.Name = "GroupBox30"
        Me.GroupBox30.Size = New System.Drawing.Size(838, 49)
        Me.GroupBox30.TabIndex = 25
        Me.GroupBox30.TabStop = False
        Me.GroupBox30.Text = "Motores de Ejes Habilitados en hilera 4"
        '
        'TextBox86
        '
        Me.TextBox86.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox86.Location = New System.Drawing.Point(639, 13)
        Me.TextBox86.Name = "TextBox86"
        Me.TextBox86.Size = New System.Drawing.Size(55, 31)
        Me.TextBox86.TabIndex = 35
        Me.TextBox86.Text = "0"
        '
        'Label96
        '
        Me.Label96.AutoSize = True
        Me.Label96.Location = New System.Drawing.Point(547, 19)
        Me.Label96.Name = "Label96"
        Me.Label96.Size = New System.Drawing.Size(91, 20)
        Me.Label96.TabIndex = 34
        Me.Label96.Text = "D. e/ surc."
        '
        'TextBox60
        '
        Me.TextBox60.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox60.Location = New System.Drawing.Point(773, 13)
        Me.TextBox60.Name = "TextBox60"
        Me.TextBox60.Size = New System.Drawing.Size(55, 31)
        Me.TextBox60.TabIndex = 33
        Me.TextBox60.Text = "0"
        '
        'Label50
        '
        Me.Label50.AutoSize = True
        Me.Label50.Location = New System.Drawing.Point(700, 19)
        Me.Label50.Name = "Label50"
        Me.Label50.Size = New System.Drawing.Size(66, 20)
        Me.Label50.TabIndex = 32
        Me.Label50.Text = "Z Eje 4"
        '
        'CheckBox34
        '
        Me.CheckBox34.AutoSize = True
        Me.CheckBox34.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox34.Location = New System.Drawing.Point(497, 19)
        Me.CheckBox34.Name = "CheckBox34"
        Me.CheckBox34.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox34.TabIndex = 11
        Me.CheckBox34.Text = "8"
        Me.CheckBox34.UseVisualStyleBackColor = True
        '
        'CheckBox56
        '
        Me.CheckBox56.AutoSize = True
        Me.CheckBox56.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox56.Location = New System.Drawing.Point(428, 19)
        Me.CheckBox56.Name = "CheckBox56"
        Me.CheckBox56.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox56.TabIndex = 10
        Me.CheckBox56.Text = "7"
        Me.CheckBox56.UseVisualStyleBackColor = True
        '
        'CheckBox57
        '
        Me.CheckBox57.AutoSize = True
        Me.CheckBox57.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox57.Location = New System.Drawing.Point(359, 19)
        Me.CheckBox57.Name = "CheckBox57"
        Me.CheckBox57.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox57.TabIndex = 9
        Me.CheckBox57.Text = "6"
        Me.CheckBox57.UseVisualStyleBackColor = True
        '
        'CheckBox58
        '
        Me.CheckBox58.AutoSize = True
        Me.CheckBox58.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox58.Location = New System.Drawing.Point(290, 19)
        Me.CheckBox58.Name = "CheckBox58"
        Me.CheckBox58.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox58.TabIndex = 8
        Me.CheckBox58.Text = "5"
        Me.CheckBox58.UseVisualStyleBackColor = True
        '
        'CheckBox59
        '
        Me.CheckBox59.AutoSize = True
        Me.CheckBox59.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox59.Location = New System.Drawing.Point(221, 19)
        Me.CheckBox59.Name = "CheckBox59"
        Me.CheckBox59.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox59.TabIndex = 7
        Me.CheckBox59.Text = "4"
        Me.CheckBox59.UseVisualStyleBackColor = True
        '
        'CheckBox60
        '
        Me.CheckBox60.AutoSize = True
        Me.CheckBox60.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox60.Location = New System.Drawing.Point(152, 19)
        Me.CheckBox60.Name = "CheckBox60"
        Me.CheckBox60.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox60.TabIndex = 6
        Me.CheckBox60.Text = "3"
        Me.CheckBox60.UseVisualStyleBackColor = True
        '
        'CheckBox61
        '
        Me.CheckBox61.AutoSize = True
        Me.CheckBox61.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox61.Location = New System.Drawing.Point(83, 19)
        Me.CheckBox61.Name = "CheckBox61"
        Me.CheckBox61.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox61.TabIndex = 5
        Me.CheckBox61.Text = "2"
        Me.CheckBox61.UseVisualStyleBackColor = True
        '
        'CheckBox62
        '
        Me.CheckBox62.AutoSize = True
        Me.CheckBox62.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox62.Location = New System.Drawing.Point(14, 19)
        Me.CheckBox62.Name = "CheckBox62"
        Me.CheckBox62.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox62.TabIndex = 4
        Me.CheckBox62.Text = "1"
        Me.CheckBox62.UseVisualStyleBackColor = True
        '
        'Button82
        '
        Me.Button82.Location = New System.Drawing.Point(870, 98)
        Me.Button82.Name = "Button82"
        Me.Button82.Size = New System.Drawing.Size(186, 76)
        Me.Button82.TabIndex = 22
        Me.Button82.Text = "Cancelar Modificaciones"
        Me.Button82.UseVisualStyleBackColor = True
        '
        'Button83
        '
        Me.Button83.Location = New System.Drawing.Point(870, 186)
        Me.Button83.Name = "Button83"
        Me.Button83.Size = New System.Drawing.Size(186, 76)
        Me.Button83.TabIndex = 21
        Me.Button83.Text = "Actualizar Datos de Máquina"
        Me.Button83.UseVisualStyleBackColor = True
        '
        'Button84
        '
        Me.Button84.Location = New System.Drawing.Point(870, 364)
        Me.Button84.Name = "Button84"
        Me.Button84.Size = New System.Drawing.Size(185, 78)
        Me.Button84.TabIndex = 20
        Me.Button84.Text = "Eliminar Configuración de Máquina"
        Me.Button84.UseVisualStyleBackColor = True
        '
        'Label47
        '
        Me.Label47.AutoSize = True
        Me.Label47.Location = New System.Drawing.Point(14, 614)
        Me.Label47.Name = "Label47"
        Me.Label47.Size = New System.Drawing.Size(359, 20)
        Me.Label47.TabIndex = 19
        Me.Label47.Text = "Configuraciones de Máquinas Almacenadas"
        '
        'TextBox44
        '
        Me.TextBox44.Location = New System.Drawing.Point(449, 619)
        Me.TextBox44.Multiline = True
        Me.TextBox44.Name = "TextBox44"
        Me.TextBox44.Size = New System.Drawing.Size(405, 63)
        Me.TextBox44.TabIndex = 18
        '
        'GroupBox34
        '
        Me.GroupBox34.Controls.Add(Me.RadioButton15)
        Me.GroupBox34.Controls.Add(Me.RadioButton16)
        Me.GroupBox34.Location = New System.Drawing.Point(243, 120)
        Me.GroupBox34.Name = "GroupBox34"
        Me.GroupBox34.Size = New System.Drawing.Size(206, 80)
        Me.GroupBox34.TabIndex = 9
        Me.GroupBox34.TabStop = False
        Me.GroupBox34.Text = "Distrib. cuerpos"
        Me.GroupBox34.Visible = False
        '
        'RadioButton15
        '
        Me.RadioButton15.AutoSize = True
        Me.RadioButton15.Checked = True
        Me.RadioButton15.Location = New System.Drawing.Point(28, 51)
        Me.RadioButton15.Name = "RadioButton15"
        Me.RadioButton15.Size = New System.Drawing.Size(146, 24)
        Me.RadioButton15.TabIndex = 1
        Me.RadioButton15.TabStop = True
        Me.RadioButton15.Text = "Pares 2° Hilera"
        Me.RadioButton15.UseVisualStyleBackColor = True
        '
        'RadioButton16
        '
        Me.RadioButton16.AutoSize = True
        Me.RadioButton16.Location = New System.Drawing.Point(28, 21)
        Me.RadioButton16.Name = "RadioButton16"
        Me.RadioButton16.Size = New System.Drawing.Size(146, 24)
        Me.RadioButton16.TabIndex = 0
        Me.RadioButton16.Text = "Pares 1° Hilera"
        Me.RadioButton16.UseVisualStyleBackColor = True
        '
        'GroupBox36
        '
        Me.GroupBox36.Controls.Add(Me.CheckBox87)
        Me.GroupBox36.Controls.Add(Me.CheckBox88)
        Me.GroupBox36.Location = New System.Drawing.Point(465, 121)
        Me.GroupBox36.Name = "GroupBox36"
        Me.GroupBox36.Size = New System.Drawing.Size(388, 79)
        Me.GroupBox36.TabIndex = 7
        Me.GroupBox36.TabStop = False
        Me.GroupBox36.Text = "Habilitación de Hileras"
        '
        'CheckBox87
        '
        Me.CheckBox87.AutoSize = True
        Me.CheckBox87.Location = New System.Drawing.Point(199, 31)
        Me.CheckBox87.Name = "CheckBox87"
        Me.CheckBox87.Size = New System.Drawing.Size(185, 24)
        Me.CheckBox87.TabIndex = 4
        Me.CheckBox87.Text = "Hilera 2 de Motores"
        Me.CheckBox87.UseVisualStyleBackColor = True
        '
        'CheckBox88
        '
        Me.CheckBox88.AutoSize = True
        Me.CheckBox88.Location = New System.Drawing.Point(10, 31)
        Me.CheckBox88.Name = "CheckBox88"
        Me.CheckBox88.Size = New System.Drawing.Size(185, 24)
        Me.CheckBox88.TabIndex = 2
        Me.CheckBox88.Text = "Hilera 1 de Motores"
        Me.CheckBox88.UseVisualStyleBackColor = True
        '
        'GroupBox37
        '
        Me.GroupBox37.Controls.Add(Me.RadioButton21)
        Me.GroupBox37.Controls.Add(Me.RadioButton22)
        Me.GroupBox37.Location = New System.Drawing.Point(14, 118)
        Me.GroupBox37.Name = "GroupBox37"
        Me.GroupBox37.Size = New System.Drawing.Size(216, 82)
        Me.GroupBox37.TabIndex = 6
        Me.GroupBox37.TabStop = False
        Me.GroupBox37.Text = "Distrib. cuerpos"
        '
        'RadioButton21
        '
        Me.RadioButton21.AutoSize = True
        Me.RadioButton21.Location = New System.Drawing.Point(115, 30)
        Me.RadioButton21.Name = "RadioButton21"
        Me.RadioButton21.Size = New System.Drawing.Size(95, 24)
        Me.RadioButton21.TabIndex = 1
        Me.RadioButton21.Text = "2 hileras"
        Me.RadioButton21.UseVisualStyleBackColor = True
        '
        'RadioButton22
        '
        Me.RadioButton22.AutoSize = True
        Me.RadioButton22.Checked = True
        Me.RadioButton22.Location = New System.Drawing.Point(15, 31)
        Me.RadioButton22.Name = "RadioButton22"
        Me.RadioButton22.Size = New System.Drawing.Size(86, 24)
        Me.RadioButton22.TabIndex = 0
        Me.RadioButton22.TabStop = True
        Me.RadioButton22.Text = "1 hilera"
        Me.RadioButton22.UseVisualStyleBackColor = True
        '
        'TextBox48
        '
        Me.TextBox48.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox48.Location = New System.Drawing.Point(303, 10)
        Me.TextBox48.Name = "TextBox48"
        Me.TextBox48.Size = New System.Drawing.Size(73, 31)
        Me.TextBox48.TabIndex = 1
        Me.TextBox48.Text = "0"
        '
        'Label52
        '
        Me.Label52.AutoSize = True
        Me.Label52.Location = New System.Drawing.Point(39, 15)
        Me.Label52.Name = "Label52"
        Me.Label52.Size = New System.Drawing.Size(254, 20)
        Me.Label52.TabIndex = 0
        Me.Label52.Text = "Cant. de Motores de Cuerpos :"
        '
        'TabPage11
        '
        Me.TabPage11.BackColor = System.Drawing.SystemColors.Control
        Me.TabPage11.Controls.Add(Me.ComboBox15)
        Me.TabPage11.Controls.Add(Me.Label14)
        Me.TabPage11.Controls.Add(Me.Button85)
        Me.TabPage11.Controls.Add(Me.Button86)
        Me.TabPage11.Controls.Add(Me.Button87)
        Me.TabPage11.Controls.Add(Me.Label53)
        Me.TabPage11.Controls.Add(Me.ListBox7)
        Me.TabPage11.Controls.Add(Me.GroupBox38)
        Me.TabPage11.Controls.Add(Me.GroupBox39)
        Me.TabPage11.Controls.Add(Me.GroupBox40)
        Me.TabPage11.Controls.Add(Me.Button88)
        Me.TabPage11.Controls.Add(Me.Button89)
        Me.TabPage11.Controls.Add(Me.TextBox55)
        Me.TabPage11.Controls.Add(Me.Button90)
        Me.TabPage11.Controls.Add(Me.Label63)
        Me.TabPage11.Controls.Add(Me.ListBox8)
        Me.TabPage11.Controls.Add(Me.GroupBox41)
        Me.TabPage11.Controls.Add(Me.TextBox58)
        Me.TabPage11.Controls.Add(Me.Label71)
        Me.TabPage11.Controls.Add(Me.TextBox59)
        Me.TabPage11.Controls.Add(Me.Label72)
        Me.TabPage11.Location = New System.Drawing.Point(4, 43)
        Me.TabPage11.Name = "TabPage11"
        Me.TabPage11.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage11.Size = New System.Drawing.Size(1071, 685)
        Me.TabPage11.TabIndex = 1
        Me.TabPage11.Text = "Configurar Motores para Tarea"
        '
        'ComboBox15
        '
        Me.ComboBox15.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox15.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ComboBox15.FormattingEnabled = True
        Me.ComboBox15.Location = New System.Drawing.Point(730, 42)
        Me.ComboBox15.Name = "ComboBox15"
        Me.ComboBox15.Size = New System.Drawing.Size(107, 33)
        Me.ComboBox15.TabIndex = 38
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(418, 45)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(285, 20)
        Me.Label14.TabIndex = 37
        Me.Label14.Text = "Pulsos por vuelta motores cuerpos"
        '
        'Button85
        '
        Me.Button85.Location = New System.Drawing.Point(865, 579)
        Me.Button85.Name = "Button85"
        Me.Button85.Size = New System.Drawing.Size(186, 94)
        Me.Button85.TabIndex = 36
        Me.Button85.Text = "Eliminar configuración de Tarea"
        Me.Button85.UseVisualStyleBackColor = True
        '
        'Button86
        '
        Me.Button86.Location = New System.Drawing.Point(864, 353)
        Me.Button86.Name = "Button86"
        Me.Button86.Size = New System.Drawing.Size(186, 94)
        Me.Button86.TabIndex = 35
        Me.Button86.Text = "Establecer como Tarea predeterminada"
        Me.Button86.UseVisualStyleBackColor = True
        '
        'Button87
        '
        Me.Button87.Location = New System.Drawing.Point(864, 14)
        Me.Button87.Name = "Button87"
        Me.Button87.Size = New System.Drawing.Size(186, 94)
        Me.Button87.TabIndex = 34
        Me.Button87.Text = "Limpiar Valores Para Configurar Una Tarea Nueva"
        Me.Button87.UseVisualStyleBackColor = True
        '
        'Label53
        '
        Me.Label53.AutoSize = True
        Me.Label53.Location = New System.Drawing.Point(414, 118)
        Me.Label53.Name = "Label53"
        Me.Label53.Size = New System.Drawing.Size(359, 20)
        Me.Label53.TabIndex = 33
        Me.Label53.Text = "Configuraciones de Máquinas Almacenadas"
        '
        'ListBox7
        '
        Me.ListBox7.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ListBox7.FormattingEnabled = True
        Me.ListBox7.ItemHeight = 25
        Me.ListBox7.Location = New System.Drawing.Point(422, 141)
        Me.ListBox7.Name = "ListBox7"
        Me.ListBox7.Size = New System.Drawing.Size(418, 154)
        Me.ListBox7.TabIndex = 32
        '
        'GroupBox38
        '
        Me.GroupBox38.Controls.Add(Me.ComboBox9)
        Me.GroupBox38.Controls.Add(Me.Label54)
        Me.GroupBox38.Controls.Add(Me.TextBox49)
        Me.GroupBox38.Controls.Add(Me.Label55)
        Me.GroupBox38.Controls.Add(Me.TextBox50)
        Me.GroupBox38.Controls.Add(Me.Label56)
        Me.GroupBox38.Location = New System.Drawing.Point(35, 536)
        Me.GroupBox38.Name = "GroupBox38"
        Me.GroupBox38.Size = New System.Drawing.Size(348, 136)
        Me.GroupBox38.TabIndex = 31
        Me.GroupBox38.TabStop = False
        Me.GroupBox38.Text = "1° Línea de Ejes"
        '
        'ComboBox9
        '
        Me.ComboBox9.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox9.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ComboBox9.FormattingEnabled = True
        Me.ComboBox9.Location = New System.Drawing.Point(215, 97)
        Me.ComboBox9.Name = "ComboBox9"
        Me.ComboBox9.Size = New System.Drawing.Size(107, 33)
        Me.ComboBox9.TabIndex = 17
        '
        'Label54
        '
        Me.Label54.AutoSize = True
        Me.Label54.Location = New System.Drawing.Point(19, 100)
        Me.Label54.Name = "Label54"
        Me.Label54.Size = New System.Drawing.Size(146, 20)
        Me.Label54.TabIndex = 16
        Me.Label54.Text = "Pulsos por vuelta"
        '
        'TextBox49
        '
        Me.TextBox49.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox49.Location = New System.Drawing.Point(234, 60)
        Me.TextBox49.Name = "TextBox49"
        Me.TextBox49.Size = New System.Drawing.Size(88, 31)
        Me.TextBox49.TabIndex = 15
        Me.TextBox49.Text = "0"
        '
        'Label55
        '
        Me.Label55.AutoSize = True
        Me.Label55.Location = New System.Drawing.Point(19, 65)
        Me.Label55.Name = "Label55"
        Me.Label55.Size = New System.Drawing.Size(210, 20)
        Me.Label55.TabIndex = 14
        Me.Label55.Text = "Gramos por vuelta de eje"
        '
        'TextBox50
        '
        Me.TextBox50.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox50.Location = New System.Drawing.Point(234, 21)
        Me.TextBox50.Name = "TextBox50"
        Me.TextBox50.Size = New System.Drawing.Size(88, 31)
        Me.TextBox50.TabIndex = 13
        Me.TextBox50.Text = "0"
        '
        'Label56
        '
        Me.Label56.AutoSize = True
        Me.Label56.Location = New System.Drawing.Point(19, 32)
        Me.Label56.Name = "Label56"
        Me.Label56.Size = New System.Drawing.Size(207, 20)
        Me.Label56.TabIndex = 12
        Me.Label56.Text = "Kilogramos por Hectárea"
        '
        'GroupBox39
        '
        Me.GroupBox39.Controls.Add(Me.ComboBox10)
        Me.GroupBox39.Controls.Add(Me.Label57)
        Me.GroupBox39.Controls.Add(Me.TextBox51)
        Me.GroupBox39.Controls.Add(Me.Label58)
        Me.GroupBox39.Controls.Add(Me.TextBox52)
        Me.GroupBox39.Controls.Add(Me.Label59)
        Me.GroupBox39.Location = New System.Drawing.Point(34, 397)
        Me.GroupBox39.Name = "GroupBox39"
        Me.GroupBox39.Size = New System.Drawing.Size(348, 136)
        Me.GroupBox39.TabIndex = 30
        Me.GroupBox39.TabStop = False
        Me.GroupBox39.Text = "2° Línea de Ejes"
        '
        'ComboBox10
        '
        Me.ComboBox10.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox10.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ComboBox10.FormattingEnabled = True
        Me.ComboBox10.Location = New System.Drawing.Point(215, 97)
        Me.ComboBox10.Name = "ComboBox10"
        Me.ComboBox10.Size = New System.Drawing.Size(107, 33)
        Me.ComboBox10.TabIndex = 17
        '
        'Label57
        '
        Me.Label57.AutoSize = True
        Me.Label57.Location = New System.Drawing.Point(19, 100)
        Me.Label57.Name = "Label57"
        Me.Label57.Size = New System.Drawing.Size(146, 20)
        Me.Label57.TabIndex = 16
        Me.Label57.Text = "Pulsos por vuelta"
        '
        'TextBox51
        '
        Me.TextBox51.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox51.Location = New System.Drawing.Point(234, 60)
        Me.TextBox51.Name = "TextBox51"
        Me.TextBox51.Size = New System.Drawing.Size(88, 31)
        Me.TextBox51.TabIndex = 15
        Me.TextBox51.Text = "0"
        '
        'Label58
        '
        Me.Label58.AutoSize = True
        Me.Label58.Location = New System.Drawing.Point(19, 65)
        Me.Label58.Name = "Label58"
        Me.Label58.Size = New System.Drawing.Size(210, 20)
        Me.Label58.TabIndex = 14
        Me.Label58.Text = "Gramos por vuelta de eje"
        '
        'TextBox52
        '
        Me.TextBox52.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox52.Location = New System.Drawing.Point(234, 21)
        Me.TextBox52.Name = "TextBox52"
        Me.TextBox52.Size = New System.Drawing.Size(88, 31)
        Me.TextBox52.TabIndex = 13
        Me.TextBox52.Text = "0"
        '
        'Label59
        '
        Me.Label59.AutoSize = True
        Me.Label59.Location = New System.Drawing.Point(19, 32)
        Me.Label59.Name = "Label59"
        Me.Label59.Size = New System.Drawing.Size(207, 20)
        Me.Label59.TabIndex = 12
        Me.Label59.Text = "Kilogramos por Hectárea"
        '
        'GroupBox40
        '
        Me.GroupBox40.Controls.Add(Me.ComboBox11)
        Me.GroupBox40.Controls.Add(Me.Label60)
        Me.GroupBox40.Controls.Add(Me.TextBox53)
        Me.GroupBox40.Controls.Add(Me.Label61)
        Me.GroupBox40.Controls.Add(Me.TextBox54)
        Me.GroupBox40.Controls.Add(Me.Label62)
        Me.GroupBox40.Location = New System.Drawing.Point(34, 258)
        Me.GroupBox40.Name = "GroupBox40"
        Me.GroupBox40.Size = New System.Drawing.Size(348, 136)
        Me.GroupBox40.TabIndex = 29
        Me.GroupBox40.TabStop = False
        Me.GroupBox40.Text = "3° Línea de Ejes"
        '
        'ComboBox11
        '
        Me.ComboBox11.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox11.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ComboBox11.FormattingEnabled = True
        Me.ComboBox11.Location = New System.Drawing.Point(215, 97)
        Me.ComboBox11.Name = "ComboBox11"
        Me.ComboBox11.Size = New System.Drawing.Size(107, 33)
        Me.ComboBox11.TabIndex = 17
        '
        'Label60
        '
        Me.Label60.AutoSize = True
        Me.Label60.Location = New System.Drawing.Point(19, 100)
        Me.Label60.Name = "Label60"
        Me.Label60.Size = New System.Drawing.Size(146, 20)
        Me.Label60.TabIndex = 16
        Me.Label60.Text = "Pulsos por vuelta"
        '
        'TextBox53
        '
        Me.TextBox53.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox53.Location = New System.Drawing.Point(234, 60)
        Me.TextBox53.Name = "TextBox53"
        Me.TextBox53.Size = New System.Drawing.Size(88, 31)
        Me.TextBox53.TabIndex = 15
        Me.TextBox53.Text = "0"
        '
        'Label61
        '
        Me.Label61.AutoSize = True
        Me.Label61.Location = New System.Drawing.Point(19, 65)
        Me.Label61.Name = "Label61"
        Me.Label61.Size = New System.Drawing.Size(210, 20)
        Me.Label61.TabIndex = 14
        Me.Label61.Text = "Gramos por vuelta de eje"
        '
        'TextBox54
        '
        Me.TextBox54.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox54.Location = New System.Drawing.Point(234, 21)
        Me.TextBox54.Name = "TextBox54"
        Me.TextBox54.Size = New System.Drawing.Size(88, 31)
        Me.TextBox54.TabIndex = 13
        Me.TextBox54.Text = "0"
        '
        'Label62
        '
        Me.Label62.AutoSize = True
        Me.Label62.Location = New System.Drawing.Point(19, 32)
        Me.Label62.Name = "Label62"
        Me.Label62.Size = New System.Drawing.Size(207, 20)
        Me.Label62.TabIndex = 12
        Me.Label62.Text = "Kilogramos por Hectárea"
        '
        'Button88
        '
        Me.Button88.Location = New System.Drawing.Point(864, 240)
        Me.Button88.Name = "Button88"
        Me.Button88.Size = New System.Drawing.Size(186, 94)
        Me.Button88.TabIndex = 28
        Me.Button88.Text = "Actualizar Datos de Tarea"
        Me.Button88.UseVisualStyleBackColor = True
        '
        'Button89
        '
        Me.Button89.Location = New System.Drawing.Point(864, 466)
        Me.Button89.Name = "Button89"
        Me.Button89.Size = New System.Drawing.Size(186, 94)
        Me.Button89.TabIndex = 27
        Me.Button89.Text = "Guardar Como Nueva Configuración de Tarea"
        Me.Button89.UseVisualStyleBackColor = True
        '
        'TextBox55
        '
        Me.TextBox55.Location = New System.Drawing.Point(422, 612)
        Me.TextBox55.Multiline = True
        Me.TextBox55.Name = "TextBox55"
        Me.TextBox55.Size = New System.Drawing.Size(418, 60)
        Me.TextBox55.TabIndex = 26
        '
        'Button90
        '
        Me.Button90.Location = New System.Drawing.Point(865, 127)
        Me.Button90.Name = "Button90"
        Me.Button90.Size = New System.Drawing.Size(186, 94)
        Me.Button90.TabIndex = 25
        Me.Button90.Text = "Cancelar Modificaciones"
        Me.Button90.UseVisualStyleBackColor = True
        '
        'Label63
        '
        Me.Label63.AutoSize = True
        Me.Label63.Location = New System.Drawing.Point(414, 343)
        Me.Label63.Name = "Label63"
        Me.Label63.Size = New System.Drawing.Size(337, 20)
        Me.Label63.TabIndex = 24
        Me.Label63.Text = "Configuraciones de Tareas Almacenadas"
        '
        'ListBox8
        '
        Me.ListBox8.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ListBox8.FormattingEnabled = True
        Me.ListBox8.ItemHeight = 25
        Me.ListBox8.Location = New System.Drawing.Point(422, 366)
        Me.ListBox8.Name = "ListBox8"
        Me.ListBox8.Size = New System.Drawing.Size(418, 179)
        Me.ListBox8.TabIndex = 23
        '
        'GroupBox41
        '
        Me.GroupBox41.Controls.Add(Me.ComboBox12)
        Me.GroupBox41.Controls.Add(Me.Label68)
        Me.GroupBox41.Controls.Add(Me.TextBox56)
        Me.GroupBox41.Controls.Add(Me.Label69)
        Me.GroupBox41.Controls.Add(Me.TextBox57)
        Me.GroupBox41.Controls.Add(Me.Label70)
        Me.GroupBox41.Location = New System.Drawing.Point(34, 119)
        Me.GroupBox41.Name = "GroupBox41"
        Me.GroupBox41.Size = New System.Drawing.Size(348, 136)
        Me.GroupBox41.TabIndex = 14
        Me.GroupBox41.TabStop = False
        Me.GroupBox41.Text = "4° Línea de Ejes"
        '
        'ComboBox12
        '
        Me.ComboBox12.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox12.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ComboBox12.FormattingEnabled = True
        Me.ComboBox12.Location = New System.Drawing.Point(215, 97)
        Me.ComboBox12.Name = "ComboBox12"
        Me.ComboBox12.Size = New System.Drawing.Size(107, 33)
        Me.ComboBox12.TabIndex = 17
        '
        'Label68
        '
        Me.Label68.AutoSize = True
        Me.Label68.Location = New System.Drawing.Point(19, 100)
        Me.Label68.Name = "Label68"
        Me.Label68.Size = New System.Drawing.Size(146, 20)
        Me.Label68.TabIndex = 16
        Me.Label68.Text = "Pulsos por vuelta"
        '
        'TextBox56
        '
        Me.TextBox56.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox56.Location = New System.Drawing.Point(234, 21)
        Me.TextBox56.Name = "TextBox56"
        Me.TextBox56.Size = New System.Drawing.Size(88, 31)
        Me.TextBox56.TabIndex = 15
        Me.TextBox56.Text = "0"
        '
        'Label69
        '
        Me.Label69.AutoSize = True
        Me.Label69.Location = New System.Drawing.Point(19, 65)
        Me.Label69.Name = "Label69"
        Me.Label69.Size = New System.Drawing.Size(210, 20)
        Me.Label69.TabIndex = 14
        Me.Label69.Text = "Gramos por vuelta de eje"
        '
        'TextBox57
        '
        Me.TextBox57.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox57.Location = New System.Drawing.Point(235, 60)
        Me.TextBox57.Name = "TextBox57"
        Me.TextBox57.Size = New System.Drawing.Size(88, 31)
        Me.TextBox57.TabIndex = 13
        Me.TextBox57.Text = "0"
        '
        'Label70
        '
        Me.Label70.AutoSize = True
        Me.Label70.Location = New System.Drawing.Point(19, 32)
        Me.Label70.Name = "Label70"
        Me.Label70.Size = New System.Drawing.Size(207, 20)
        Me.Label70.TabIndex = 12
        Me.Label70.Text = "Kilogramos por Hectárea"
        '
        'TextBox58
        '
        Me.TextBox58.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox58.Location = New System.Drawing.Point(294, 58)
        Me.TextBox58.Name = "TextBox58"
        Me.TextBox58.Size = New System.Drawing.Size(88, 31)
        Me.TextBox58.TabIndex = 13
        Me.TextBox58.Text = "0"
        '
        'Label71
        '
        Me.Label71.AutoSize = True
        Me.Label71.Location = New System.Drawing.Point(30, 63)
        Me.Label71.Name = "Label71"
        Me.Label71.Size = New System.Drawing.Size(154, 20)
        Me.Label71.TabIndex = 12
        Me.Label71.Text = "Agujeros de Placa"
        '
        'TextBox59
        '
        Me.TextBox59.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox59.Location = New System.Drawing.Point(294, 20)
        Me.TextBox59.Name = "TextBox59"
        Me.TextBox59.Size = New System.Drawing.Size(88, 31)
        Me.TextBox59.TabIndex = 9
        Me.TextBox59.Text = "0"
        '
        'Label72
        '
        Me.Label72.AutoSize = True
        Me.Label72.Location = New System.Drawing.Point(30, 25)
        Me.Label72.Name = "Label72"
        Me.Label72.Size = New System.Drawing.Size(248, 20)
        Me.Label72.TabIndex = 8
        Me.Label72.Text = "Distancia entre Semillas (mm)"
        '
        'TabPage12
        '
        Me.TabPage12.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.TabPage12.Controls.Add(Me.GroupBox35)
        Me.TabPage12.Controls.Add(Me.GroupBox43)
        Me.TabPage12.Controls.Add(Me.GroupBox42)
        Me.TabPage12.Controls.Add(Me.Button93)
        Me.TabPage12.Location = New System.Drawing.Point(4, 43)
        Me.TabPage12.Name = "TabPage12"
        Me.TabPage12.Size = New System.Drawing.Size(1071, 685)
        Me.TabPage12.TabIndex = 5
        Me.TabPage12.Text = "Posicion, Activación y Pruebas de Motores"
        '
        'GroupBox35
        '
        Me.GroupBox35.Controls.Add(Me.GroupBox44)
        Me.GroupBox35.Controls.Add(Me.Button94)
        Me.GroupBox35.Controls.Add(Me.TextBox74)
        Me.GroupBox35.Controls.Add(Me.Label84)
        Me.GroupBox35.Controls.Add(Me.Label83)
        Me.GroupBox35.Controls.Add(Me.Label82)
        Me.GroupBox35.Controls.Add(Me.Label81)
        Me.GroupBox35.Controls.Add(Me.Label80)
        Me.GroupBox35.Controls.Add(Me.Label77)
        Me.GroupBox35.Controls.Add(Me.Label76)
        Me.GroupBox35.Controls.Add(Me.Label75)
        Me.GroupBox35.Controls.Add(Me.TextBox72)
        Me.GroupBox35.Controls.Add(Me.TextBox73)
        Me.GroupBox35.Controls.Add(Me.TextBox70)
        Me.GroupBox35.Controls.Add(Me.TextBox71)
        Me.GroupBox35.Controls.Add(Me.Label73)
        Me.GroupBox35.Controls.Add(Me.Label74)
        Me.GroupBox35.Controls.Add(Me.TextBox68)
        Me.GroupBox35.Controls.Add(Me.TextBox69)
        Me.GroupBox35.Controls.Add(Me.TextBox66)
        Me.GroupBox35.Controls.Add(Me.TextBox67)
        Me.GroupBox35.Controls.Add(Me.TextBox64)
        Me.GroupBox35.Controls.Add(Me.TextBox65)
        Me.GroupBox35.Controls.Add(Me.TextBox47)
        Me.GroupBox35.Controls.Add(Me.TextBox10)
        Me.GroupBox35.Controls.Add(Me.Label67)
        Me.GroupBox35.Controls.Add(Me.Label51)
        Me.GroupBox35.Location = New System.Drawing.Point(13, 8)
        Me.GroupBox35.Name = "GroupBox35"
        Me.GroupBox35.Size = New System.Drawing.Size(1045, 265)
        Me.GroupBox35.TabIndex = 37
        Me.GroupBox35.TabStop = False
        Me.GroupBox35.Text = "Posicionamiento (medidas en m)"
        Me.GroupBox35.Visible = False
        '
        'GroupBox44
        '
        Me.GroupBox44.Controls.Add(Me.Button97)
        Me.GroupBox44.Controls.Add(Me.TextBox77)
        Me.GroupBox44.Controls.Add(Me.Label88)
        Me.GroupBox44.Controls.Add(Me.Button96)
        Me.GroupBox44.Controls.Add(Me.Button95)
        Me.GroupBox44.Controls.Add(Me.TextBox75)
        Me.GroupBox44.Controls.Add(Me.TextBox76)
        Me.GroupBox44.Controls.Add(Me.Label86)
        Me.GroupBox44.Controls.Add(Me.Label87)
        Me.GroupBox44.Location = New System.Drawing.Point(14, 146)
        Me.GroupBox44.Name = "GroupBox44"
        Me.GroupBox44.Size = New System.Drawing.Size(834, 114)
        Me.GroupBox44.TabIndex = 59
        Me.GroupBox44.TabStop = False
        Me.GroupBox44.Text = "Posicionamiento individual del motor"
        '
        'Button97
        '
        Me.Button97.Location = New System.Drawing.Point(211, 29)
        Me.Button97.Name = "Button97"
        Me.Button97.Size = New System.Drawing.Size(156, 72)
        Me.Button97.TabIndex = 54
        Me.Button97.Text = "Resetear esta Posición Individual"
        Me.Button97.UseVisualStyleBackColor = True
        '
        'TextBox77
        '
        Me.TextBox77.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox77.Location = New System.Drawing.Point(556, 80)
        Me.TextBox77.Name = "TextBox77"
        Me.TextBox77.Size = New System.Drawing.Size(73, 31)
        Me.TextBox77.TabIndex = 53
        Me.TextBox77.Text = "0"
        '
        'Label88
        '
        Me.Label88.AutoSize = True
        Me.Label88.Location = New System.Drawing.Point(392, 83)
        Me.Label88.Name = "Label88"
        Me.Label88.Size = New System.Drawing.Size(160, 20)
        Me.Label88.TabIndex = 52
        Me.Label88.Text = "Ancho de Trabajo :"
        '
        'Button96
        '
        Me.Button96.Location = New System.Drawing.Point(664, 26)
        Me.Button96.Name = "Button96"
        Me.Button96.Size = New System.Drawing.Size(156, 72)
        Me.Button96.TabIndex = 51
        Me.Button96.Text = "Actualizar Posicion Individual"
        Me.Button96.UseVisualStyleBackColor = True
        '
        'Button95
        '
        Me.Button95.Location = New System.Drawing.Point(11, 28)
        Me.Button95.Name = "Button95"
        Me.Button95.Size = New System.Drawing.Size(156, 72)
        Me.Button95.TabIndex = 50
        Me.Button95.Text = "Resetear Todas las Posiciones Individuales"
        Me.Button95.UseVisualStyleBackColor = True
        '
        'TextBox75
        '
        Me.TextBox75.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox75.Location = New System.Drawing.Point(556, 46)
        Me.TextBox75.Name = "TextBox75"
        Me.TextBox75.Size = New System.Drawing.Size(73, 31)
        Me.TextBox75.TabIndex = 49
        Me.TextBox75.Text = "0"
        '
        'TextBox76
        '
        Me.TextBox76.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox76.Location = New System.Drawing.Point(556, 12)
        Me.TextBox76.Name = "TextBox76"
        Me.TextBox76.Size = New System.Drawing.Size(73, 31)
        Me.TextBox76.TabIndex = 48
        Me.TextBox76.Text = "0"
        '
        'Label86
        '
        Me.Label86.AutoSize = True
        Me.Label86.Location = New System.Drawing.Point(393, 50)
        Me.Label86.Name = "Label86"
        Me.Label86.Size = New System.Drawing.Size(134, 20)
        Me.Label86.TabIndex = 47
        Me.Label86.Text = "Coordenada Y :"
        '
        'Label87
        '
        Me.Label87.AutoSize = True
        Me.Label87.Location = New System.Drawing.Point(392, 16)
        Me.Label87.Name = "Label87"
        Me.Label87.Size = New System.Drawing.Size(133, 20)
        Me.Label87.TabIndex = 46
        Me.Label87.Text = "Coordeadas X :"
        '
        'Button94
        '
        Me.Button94.Location = New System.Drawing.Point(882, 169)
        Me.Button94.Name = "Button94"
        Me.Button94.Size = New System.Drawing.Size(152, 86)
        Me.Button94.TabIndex = 58
        Me.Button94.Text = "Terminar Actualización"
        Me.Button94.UseVisualStyleBackColor = True
        '
        'TextBox74
        '
        Me.TextBox74.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox74.Location = New System.Drawing.Point(692, 119)
        Me.TextBox74.Name = "TextBox74"
        Me.TextBox74.Size = New System.Drawing.Size(156, 31)
        Me.TextBox74.TabIndex = 56
        Me.TextBox74.Text = "0"
        '
        'Label84
        '
        Me.Label84.AutoSize = True
        Me.Label84.Location = New System.Drawing.Point(365, 120)
        Me.Label84.Name = "Label84"
        Me.Label84.Size = New System.Drawing.Size(324, 20)
        Me.Label84.TabIndex = 55
        Me.Label84.Text = "Distancia Enganche - Eje de Rotación :"
        '
        'Label83
        '
        Me.Label83.AutoSize = True
        Me.Label83.Location = New System.Drawing.Point(259, 22)
        Me.Label83.Name = "Label83"
        Me.Label83.Size = New System.Drawing.Size(71, 20)
        Me.Label83.TabIndex = 54
        Me.Label83.Text = "Hilera 2"
        '
        'Label82
        '
        Me.Label82.AutoSize = True
        Me.Label82.Location = New System.Drawing.Point(180, 22)
        Me.Label82.Name = "Label82"
        Me.Label82.Size = New System.Drawing.Size(71, 20)
        Me.Label82.TabIndex = 53
        Me.Label82.Text = "Hilera 1"
        '
        'Label81
        '
        Me.Label81.AutoSize = True
        Me.Label81.Location = New System.Drawing.Point(14, 22)
        Me.Label81.Name = "Label81"
        Me.Label81.Size = New System.Drawing.Size(172, 20)
        Me.Label81.TabIndex = 52
        Me.Label81.Text = "Hileras de Cuerpos :"
        '
        'Label80
        '
        Me.Label80.AutoSize = True
        Me.Label80.Location = New System.Drawing.Point(786, 22)
        Me.Label80.Name = "Label80"
        Me.Label80.Size = New System.Drawing.Size(50, 20)
        Me.Label80.TabIndex = 51
        Me.Label80.Text = "Eje 4"
        '
        'Label77
        '
        Me.Label77.AutoSize = True
        Me.Label77.Location = New System.Drawing.Point(704, 22)
        Me.Label77.Name = "Label77"
        Me.Label77.Size = New System.Drawing.Size(50, 20)
        Me.Label77.TabIndex = 50
        Me.Label77.Text = "Eje 3"
        '
        'Label76
        '
        Me.Label76.AutoSize = True
        Me.Label76.Location = New System.Drawing.Point(620, 22)
        Me.Label76.Name = "Label76"
        Me.Label76.Size = New System.Drawing.Size(50, 20)
        Me.Label76.TabIndex = 49
        Me.Label76.Text = "Eje 2"
        '
        'Label75
        '
        Me.Label75.AutoSize = True
        Me.Label75.Location = New System.Drawing.Point(534, 22)
        Me.Label75.Name = "Label75"
        Me.Label75.Size = New System.Drawing.Size(50, 20)
        Me.Label75.TabIndex = 48
        Me.Label75.Text = "Eje 1"
        '
        'TextBox72
        '
        Me.TextBox72.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox72.Location = New System.Drawing.Point(259, 81)
        Me.TextBox72.Name = "TextBox72"
        Me.TextBox72.Size = New System.Drawing.Size(73, 31)
        Me.TextBox72.TabIndex = 47
        Me.TextBox72.Text = "0"
        '
        'TextBox73
        '
        Me.TextBox73.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox73.Location = New System.Drawing.Point(259, 44)
        Me.TextBox73.Name = "TextBox73"
        Me.TextBox73.Size = New System.Drawing.Size(73, 31)
        Me.TextBox73.TabIndex = 46
        Me.TextBox73.Text = "0"
        '
        'TextBox70
        '
        Me.TextBox70.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox70.Location = New System.Drawing.Point(180, 81)
        Me.TextBox70.Name = "TextBox70"
        Me.TextBox70.Size = New System.Drawing.Size(73, 31)
        Me.TextBox70.TabIndex = 45
        Me.TextBox70.Text = "0"
        '
        'TextBox71
        '
        Me.TextBox71.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox71.Location = New System.Drawing.Point(180, 44)
        Me.TextBox71.Name = "TextBox71"
        Me.TextBox71.Size = New System.Drawing.Size(73, 31)
        Me.TextBox71.TabIndex = 44
        Me.TextBox71.Text = "0"
        '
        'Label73
        '
        Me.Label73.AutoSize = True
        Me.Label73.Location = New System.Drawing.Point(16, 83)
        Me.Label73.Name = "Label73"
        Me.Label73.Size = New System.Drawing.Size(160, 20)
        Me.Label73.TabIndex = 43
        Me.Label73.Text = "Ancho de Trabajo :"
        '
        'Label74
        '
        Me.Label74.AutoSize = True
        Me.Label74.Location = New System.Drawing.Point(16, 56)
        Me.Label74.Name = "Label74"
        Me.Label74.Size = New System.Drawing.Size(133, 20)
        Me.Label74.TabIndex = 42
        Me.Label74.Text = "Coordeadas Y :"
        '
        'TextBox68
        '
        Me.TextBox68.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox68.Location = New System.Drawing.Point(775, 81)
        Me.TextBox68.Name = "TextBox68"
        Me.TextBox68.Size = New System.Drawing.Size(73, 31)
        Me.TextBox68.TabIndex = 41
        Me.TextBox68.Text = "0"
        '
        'TextBox69
        '
        Me.TextBox69.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox69.Location = New System.Drawing.Point(775, 44)
        Me.TextBox69.Name = "TextBox69"
        Me.TextBox69.Size = New System.Drawing.Size(73, 31)
        Me.TextBox69.TabIndex = 40
        Me.TextBox69.Text = "0"
        '
        'TextBox66
        '
        Me.TextBox66.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox66.Location = New System.Drawing.Point(692, 81)
        Me.TextBox66.Name = "TextBox66"
        Me.TextBox66.Size = New System.Drawing.Size(73, 31)
        Me.TextBox66.TabIndex = 39
        Me.TextBox66.Text = "0"
        '
        'TextBox67
        '
        Me.TextBox67.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox67.Location = New System.Drawing.Point(692, 44)
        Me.TextBox67.Name = "TextBox67"
        Me.TextBox67.Size = New System.Drawing.Size(73, 31)
        Me.TextBox67.TabIndex = 38
        Me.TextBox67.Text = "0"
        '
        'TextBox64
        '
        Me.TextBox64.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox64.Location = New System.Drawing.Point(608, 81)
        Me.TextBox64.Name = "TextBox64"
        Me.TextBox64.Size = New System.Drawing.Size(73, 31)
        Me.TextBox64.TabIndex = 37
        Me.TextBox64.Text = "0"
        '
        'TextBox65
        '
        Me.TextBox65.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox65.Location = New System.Drawing.Point(608, 44)
        Me.TextBox65.Name = "TextBox65"
        Me.TextBox65.Size = New System.Drawing.Size(73, 31)
        Me.TextBox65.TabIndex = 36
        Me.TextBox65.Text = "0"
        '
        'TextBox47
        '
        Me.TextBox47.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox47.Location = New System.Drawing.Point(523, 81)
        Me.TextBox47.Name = "TextBox47"
        Me.TextBox47.Size = New System.Drawing.Size(73, 31)
        Me.TextBox47.TabIndex = 35
        Me.TextBox47.Text = "0"
        '
        'TextBox10
        '
        Me.TextBox10.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox10.Location = New System.Drawing.Point(523, 44)
        Me.TextBox10.Name = "TextBox10"
        Me.TextBox10.Size = New System.Drawing.Size(73, 31)
        Me.TextBox10.TabIndex = 34
        Me.TextBox10.Text = "0"
        '
        'Label67
        '
        Me.Label67.AutoSize = True
        Me.Label67.Location = New System.Drawing.Point(363, 84)
        Me.Label67.Name = "Label67"
        Me.Label67.Size = New System.Drawing.Size(160, 20)
        Me.Label67.TabIndex = 33
        Me.Label67.Text = "Ancho de Trabajo :"
        '
        'Label51
        '
        Me.Label51.AutoSize = True
        Me.Label51.Location = New System.Drawing.Point(363, 57)
        Me.Label51.Name = "Label51"
        Me.Label51.Size = New System.Drawing.Size(149, 20)
        Me.Label51.TabIndex = 32
        Me.Label51.Text = "Coord. Y del Eje :"
        '
        'GroupBox43
        '
        Me.GroupBox43.Controls.Add(Me.GroupBox61)
        Me.GroupBox43.Controls.Add(Me.Button115)
        Me.GroupBox43.Controls.Add(Me.Button114)
        Me.GroupBox43.Controls.Add(Me.RadioButton20)
        Me.GroupBox43.Controls.Add(Me.RadioButton19)
        Me.GroupBox43.Controls.Add(Me.Button92)
        Me.GroupBox43.Location = New System.Drawing.Point(213, 19)
        Me.GroupBox43.Name = "GroupBox43"
        Me.GroupBox43.Size = New System.Drawing.Size(843, 167)
        Me.GroupBox43.TabIndex = 40
        Me.GroupBox43.TabStop = False
        Me.GroupBox43.Text = "Mensaje"
        '
        'GroupBox61
        '
        Me.GroupBox61.Controls.Add(Me.Label110)
        Me.GroupBox61.Controls.Add(Me.ComboBox23)
        Me.GroupBox61.Controls.Add(Me.Label109)
        Me.GroupBox61.Controls.Add(Me.TextBox97)
        Me.GroupBox61.Controls.Add(Me.RadioButton18)
        Me.GroupBox61.Controls.Add(Me.RadioButton17)
        Me.GroupBox61.Location = New System.Drawing.Point(256, 81)
        Me.GroupBox61.Name = "GroupBox61"
        Me.GroupBox61.Size = New System.Drawing.Size(349, 77)
        Me.GroupBox61.TabIndex = 8
        Me.GroupBox61.TabStop = False
        Me.GroupBox61.Text = "Velocidad"
        '
        'Label110
        '
        Me.Label110.AutoSize = True
        Me.Label110.Location = New System.Drawing.Point(176, 51)
        Me.Label110.Name = "Label110"
        Me.Label110.Size = New System.Drawing.Size(78, 20)
        Me.Label110.TabIndex = 48
        Me.Label110.Text = "Hz. GPS"
        '
        'ComboBox23
        '
        Me.ComboBox23.FormattingEnabled = True
        Me.ComboBox23.Location = New System.Drawing.Point(258, 44)
        Me.ComboBox23.Name = "ComboBox23"
        Me.ComboBox23.Size = New System.Drawing.Size(73, 28)
        Me.ComboBox23.TabIndex = 47
        '
        'Label109
        '
        Me.Label109.AutoSize = True
        Me.Label109.Location = New System.Drawing.Point(34, 52)
        Me.Label109.Name = "Label109"
        Me.Label109.Size = New System.Drawing.Size(54, 20)
        Me.Label109.TabIndex = 46
        Me.Label109.Text = "Km/h."
        '
        'TextBox97
        '
        Me.TextBox97.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox97.Location = New System.Drawing.Point(93, 41)
        Me.TextBox97.Name = "TextBox97"
        Me.TextBox97.Size = New System.Drawing.Size(73, 31)
        Me.TextBox97.TabIndex = 45
        Me.TextBox97.Text = "3.6"
        '
        'RadioButton18
        '
        Me.RadioButton18.AutoSize = True
        Me.RadioButton18.Location = New System.Drawing.Point(17, 19)
        Me.RadioButton18.Name = "RadioButton18"
        Me.RadioButton18.Size = New System.Drawing.Size(85, 24)
        Me.RadioButton18.TabIndex = 7
        Me.RadioButton18.Text = "Manual"
        Me.RadioButton18.UseVisualStyleBackColor = True
        '
        'RadioButton17
        '
        Me.RadioButton17.AutoSize = True
        Me.RadioButton17.Checked = True
        Me.RadioButton17.Location = New System.Drawing.Point(212, 16)
        Me.RadioButton17.Name = "RadioButton17"
        Me.RadioButton17.Size = New System.Drawing.Size(118, 24)
        Me.RadioButton17.TabIndex = 6
        Me.RadioButton17.TabStop = True
        Me.RadioButton17.Text = "Automática"
        Me.RadioButton17.UseVisualStyleBackColor = True
        '
        'Button115
        '
        Me.Button115.BackColor = System.Drawing.Color.Green
        Me.Button115.Location = New System.Drawing.Point(19, 22)
        Me.Button115.Name = "Button115"
        Me.Button115.Size = New System.Drawing.Size(220, 65)
        Me.Button115.TabIndex = 7
        Me.Button115.Text = "Simular Clavado "
        Me.Button115.UseVisualStyleBackColor = False
        '
        'Button114
        '
        Me.Button114.BackColor = System.Drawing.Color.Green
        Me.Button114.Location = New System.Drawing.Point(19, 94)
        Me.Button114.Name = "Button114"
        Me.Button114.Size = New System.Drawing.Size(220, 65)
        Me.Button114.TabIndex = 6
        Me.Button114.Text = "Simular Encoder "
        Me.Button114.UseVisualStyleBackColor = False
        '
        'RadioButton20
        '
        Me.RadioButton20.AutoSize = True
        Me.RadioButton20.Location = New System.Drawing.Point(329, 55)
        Me.RadioButton20.Name = "RadioButton20"
        Me.RadioButton20.Size = New System.Drawing.Size(112, 24)
        Me.RadioButton20.TabIndex = 5
        Me.RadioButton20.Text = "Desactivar"
        Me.RadioButton20.UseVisualStyleBackColor = True
        '
        'RadioButton19
        '
        Me.RadioButton19.AutoSize = True
        Me.RadioButton19.Checked = True
        Me.RadioButton19.Location = New System.Drawing.Point(328, 19)
        Me.RadioButton19.Name = "RadioButton19"
        Me.RadioButton19.Size = New System.Drawing.Size(243, 24)
        Me.RadioButton19.TabIndex = 4
        Me.RadioButton19.TabStop = True
        Me.RadioButton19.Text = "Activar / Enviar Coeficiente"
        Me.RadioButton19.UseVisualStyleBackColor = True
        '
        'Button92
        '
        Me.Button92.Location = New System.Drawing.Point(628, 22)
        Me.Button92.Name = "Button92"
        Me.Button92.Size = New System.Drawing.Size(162, 133)
        Me.Button92.TabIndex = 0
        Me.Button92.Text = "Transmitir Mensaje"
        Me.Button92.UseVisualStyleBackColor = True
        '
        'GroupBox42
        '
        Me.GroupBox42.Controls.Add(Me.Label85)
        Me.GroupBox42.Controls.Add(Me.ComboBox16)
        Me.GroupBox42.Location = New System.Drawing.Point(11, 195)
        Me.GroupBox42.Name = "GroupBox42"
        Me.GroupBox42.Size = New System.Drawing.Size(841, 77)
        Me.GroupBox42.TabIndex = 39
        Me.GroupBox42.TabStop = False
        Me.GroupBox42.Text = "Destino"
        '
        'Label85
        '
        Me.Label85.AutoSize = True
        Me.Label85.Location = New System.Drawing.Point(4, 33)
        Me.Label85.Name = "Label85"
        Me.Label85.Size = New System.Drawing.Size(218, 20)
        Me.Label85.TabIndex = 56
        Me.Label85.Text = "Destinatario del mensaje :"
        '
        'ComboBox16
        '
        Me.ComboBox16.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox16.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ComboBox16.FormattingEnabled = True
        Me.ComboBox16.Location = New System.Drawing.Point(228, 24)
        Me.ComboBox16.Name = "ComboBox16"
        Me.ComboBox16.Size = New System.Drawing.Size(603, 39)
        Me.ComboBox16.TabIndex = 38
        '
        'Button93
        '
        Me.Button93.Location = New System.Drawing.Point(14, 27)
        Me.Button93.Name = "Button93"
        Me.Button93.Size = New System.Drawing.Size(187, 159)
        Me.Button93.TabIndex = 41
        Me.Button93.Text = "Configurar Posiciones de los Motores"
        Me.Button93.UseVisualStyleBackColor = True
        '
        'TabPage14
        '
        Me.TabPage14.BackColor = System.Drawing.SystemColors.Control
        Me.TabPage14.Controls.Add(Me.GroupBox49)
        Me.TabPage14.Location = New System.Drawing.Point(4, 43)
        Me.TabPage14.Name = "TabPage14"
        Me.TabPage14.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage14.Size = New System.Drawing.Size(1071, 685)
        Me.TabPage14.TabIndex = 4
        Me.TabPage14.Text = "Conexión de Motores"
        '
        'GroupBox49
        '
        Me.GroupBox49.Controls.Add(Me.Button131)
        Me.GroupBox49.Controls.Add(Me.CheckBox107)
        Me.GroupBox49.Controls.Add(Me.Button132)
        Me.GroupBox49.Controls.Add(Me.Label78)
        Me.GroupBox49.Controls.Add(Me.ComboBox13)
        Me.GroupBox49.Controls.Add(Me.Label79)
        Me.GroupBox49.Controls.Add(Me.ComboBox14)
        Me.GroupBox49.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox49.Location = New System.Drawing.Point(27, 29)
        Me.GroupBox49.Name = "GroupBox49"
        Me.GroupBox49.Size = New System.Drawing.Size(421, 371)
        Me.GroupBox49.TabIndex = 98
        Me.GroupBox49.TabStop = False
        Me.GroupBox49.Text = "Configuración de la conección con la sembradora"
        '
        'Button131
        '
        Me.Button131.Location = New System.Drawing.Point(27, 286)
        Me.Button131.Name = "Button131"
        Me.Button131.Size = New System.Drawing.Size(367, 64)
        Me.Button131.TabIndex = 6
        Me.Button131.Text = "Guardar Configuración"
        Me.Button131.UseVisualStyleBackColor = True
        '
        'CheckBox107
        '
        Me.CheckBox107.AutoSize = True
        Me.CheckBox107.Location = New System.Drawing.Point(28, 157)
        Me.CheckBox107.Name = "CheckBox107"
        Me.CheckBox107.Size = New System.Drawing.Size(310, 24)
        Me.CheckBox107.TabIndex = 5
        Me.CheckBox107.Text = "Conectar automáticamente al inicio"
        Me.CheckBox107.UseVisualStyleBackColor = True
        '
        'Button132
        '
        Me.Button132.Location = New System.Drawing.Point(27, 200)
        Me.Button132.Name = "Button132"
        Me.Button132.Size = New System.Drawing.Size(367, 64)
        Me.Button132.TabIndex = 4
        Me.Button132.Text = "Conectar Motores"
        Me.Button132.UseVisualStyleBackColor = True
        '
        'Label78
        '
        Me.Label78.AutoSize = True
        Me.Label78.Location = New System.Drawing.Point(25, 101)
        Me.Label78.Name = "Label78"
        Me.Label78.Size = New System.Drawing.Size(88, 20)
        Me.Label78.TabIndex = 3
        Me.Label78.Text = "Velocidad"
        '
        'ComboBox13
        '
        Me.ComboBox13.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ComboBox13.FormattingEnabled = True
        Me.ComboBox13.Location = New System.Drawing.Point(239, 93)
        Me.ComboBox13.Name = "ComboBox13"
        Me.ComboBox13.Size = New System.Drawing.Size(156, 45)
        Me.ComboBox13.TabIndex = 2
        '
        'Label79
        '
        Me.Label79.AutoSize = True
        Me.Label79.Location = New System.Drawing.Point(24, 41)
        Me.Label79.Name = "Label79"
        Me.Label79.Size = New System.Drawing.Size(108, 20)
        Me.Label79.TabIndex = 1
        Me.Label79.Text = "Puerto Com."
        '
        'ComboBox14
        '
        Me.ComboBox14.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ComboBox14.FormattingEnabled = True
        Me.ComboBox14.Location = New System.Drawing.Point(238, 33)
        Me.ComboBox14.Name = "ComboBox14"
        Me.ComboBox14.Size = New System.Drawing.Size(156, 45)
        Me.ComboBox14.TabIndex = 0
        '
        'GroupBox8
        '
        Me.GroupBox8.Controls.Add(Me.TextBox90)
        Me.GroupBox8.Controls.Add(Me.TabControl3)
        Me.GroupBox8.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox8.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox8.Name = "GroupBox8"
        Me.GroupBox8.Size = New System.Drawing.Size(1091, 768)
        Me.GroupBox8.TabIndex = 109
        Me.GroupBox8.TabStop = False
        Me.GroupBox8.Text = "Siembra"
        Me.GroupBox8.Visible = False
        '
        'TextBox90
        '
        Me.TextBox90.Location = New System.Drawing.Point(906, 24)
        Me.TextBox90.Name = "TextBox90"
        Me.TextBox90.Size = New System.Drawing.Size(161, 26)
        Me.TextBox90.TabIndex = 1
        '
        'TabControl3
        '
        Me.TabControl3.Controls.Add(Me.TabPage5)
        Me.TabControl3.Controls.Add(Me.TabPage6)
        Me.TabControl3.Controls.Add(Me.TabPage7)
        Me.TabControl3.Controls.Add(Me.TabPage8)
        Me.TabControl3.Controls.Add(Me.TabPage9)
        Me.TabControl3.Location = New System.Drawing.Point(8, 31)
        Me.TabControl3.Name = "TabControl3"
        Me.TabControl3.Padding = New System.Drawing.Point(6, 10)
        Me.TabControl3.SelectedIndex = 0
        Me.TabControl3.Size = New System.Drawing.Size(1079, 732)
        Me.TabControl3.TabIndex = 0
        '
        'TabPage5
        '
        Me.TabPage5.BackColor = System.Drawing.SystemColors.Control
        Me.TabPage5.Controls.Add(Me.ComboBox18)
        Me.TabPage5.Controls.Add(Me.Button69)
        Me.TabPage5.Controls.Add(Me.Button68)
        Me.TabPage5.Controls.Add(Me.Button31)
        Me.TabPage5.Controls.Add(Me.GroupBox16)
        Me.TabPage5.Controls.Add(Me.GroupBox15)
        Me.TabPage5.Controls.Add(Me.GroupBox14)
        Me.TabPage5.Controls.Add(Me.Button17)
        Me.TabPage5.Controls.Add(Me.Button16)
        Me.TabPage5.Controls.Add(Me.Button6)
        Me.TabPage5.Controls.Add(Me.Label17)
        Me.TabPage5.Controls.Add(Me.TextBox13)
        Me.TabPage5.Controls.Add(Me.GroupBox13)
        Me.TabPage5.Controls.Add(Me.Label16)
        Me.TabPage5.Controls.Add(Me.TextBox12)
        Me.TabPage5.Controls.Add(Me.Label15)
        Me.TabPage5.Controls.Add(Me.GroupBox12)
        Me.TabPage5.Controls.Add(Me.GroupBox11)
        Me.TabPage5.Controls.Add(Me.GroupBox10)
        Me.TabPage5.Controls.Add(Me.GroupBox9)
        Me.TabPage5.Controls.Add(Me.TextBox8)
        Me.TabPage5.Controls.Add(Me.Label13)
        Me.TabPage5.Controls.Add(Me.TextBox7)
        Me.TabPage5.Controls.Add(Me.Label12)
        Me.TabPage5.Location = New System.Drawing.Point(4, 43)
        Me.TabPage5.Name = "TabPage5"
        Me.TabPage5.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage5.Size = New System.Drawing.Size(1071, 685)
        Me.TabPage5.TabIndex = 0
        Me.TabPage5.Text = "Configurar Máquina"
        '
        'ComboBox18
        '
        Me.ComboBox18.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox18.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ComboBox18.FormattingEnabled = True
        Me.ComboBox18.ItemHeight = 33
        Me.ComboBox18.Location = New System.Drawing.Point(16, 638)
        Me.ComboBox18.MaxDropDownItems = 15
        Me.ComboBox18.Name = "ComboBox18"
        Me.ComboBox18.Size = New System.Drawing.Size(425, 41)
        Me.ComboBox18.Sorted = True
        Me.ComboBox18.TabIndex = 29
        '
        'Button69
        '
        Me.Button69.Location = New System.Drawing.Point(870, 361)
        Me.Button69.Name = "Button69"
        Me.Button69.Size = New System.Drawing.Size(186, 94)
        Me.Button69.TabIndex = 28
        Me.Button69.Text = "Establecer como Máquina predeterminada"
        Me.Button69.UseVisualStyleBackColor = True
        '
        'Button68
        '
        Me.Button68.Location = New System.Drawing.Point(870, 582)
        Me.Button68.Name = "Button68"
        Me.Button68.Size = New System.Drawing.Size(186, 94)
        Me.Button68.TabIndex = 27
        Me.Button68.Text = "Guardar Como Nueva Configuración de Máquina"
        Me.Button68.UseVisualStyleBackColor = True
        '
        'Button31
        '
        Me.Button31.Location = New System.Drawing.Point(870, 19)
        Me.Button31.Name = "Button31"
        Me.Button31.Size = New System.Drawing.Size(186, 94)
        Me.Button31.TabIndex = 26
        Me.Button31.Text = "Limpiar Valores Para Configurar Una Maquina Nueva"
        Me.Button31.UseVisualStyleBackColor = True
        '
        'GroupBox16
        '
        Me.GroupBox16.Controls.Add(Me.CheckBox35)
        Me.GroupBox16.Controls.Add(Me.CheckBox36)
        Me.GroupBox16.Controls.Add(Me.CheckBox37)
        Me.GroupBox16.Controls.Add(Me.CheckBox38)
        Me.GroupBox16.Controls.Add(Me.CheckBox39)
        Me.GroupBox16.Controls.Add(Me.CheckBox40)
        Me.GroupBox16.Controls.Add(Me.CheckBox41)
        Me.GroupBox16.Controls.Add(Me.CheckBox42)
        Me.GroupBox16.Location = New System.Drawing.Point(16, 218)
        Me.GroupBox16.Name = "GroupBox16"
        Me.GroupBox16.Size = New System.Drawing.Size(838, 93)
        Me.GroupBox16.TabIndex = 25
        Me.GroupBox16.TabStop = False
        Me.GroupBox16.Text = "Sensores de Ejes Habilitados en hilera 4"
        '
        'CheckBox35
        '
        Me.CheckBox35.AutoSize = True
        Me.CheckBox35.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox35.Location = New System.Drawing.Point(768, 39)
        Me.CheckBox35.Name = "CheckBox35"
        Me.CheckBox35.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox35.TabIndex = 11
        Me.CheckBox35.Text = "8"
        Me.CheckBox35.UseVisualStyleBackColor = True
        '
        'CheckBox36
        '
        Me.CheckBox36.AutoSize = True
        Me.CheckBox36.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox36.Location = New System.Drawing.Point(663, 39)
        Me.CheckBox36.Name = "CheckBox36"
        Me.CheckBox36.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox36.TabIndex = 10
        Me.CheckBox36.Text = "7"
        Me.CheckBox36.UseVisualStyleBackColor = True
        '
        'CheckBox37
        '
        Me.CheckBox37.AutoSize = True
        Me.CheckBox37.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox37.Location = New System.Drawing.Point(558, 39)
        Me.CheckBox37.Name = "CheckBox37"
        Me.CheckBox37.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox37.TabIndex = 9
        Me.CheckBox37.Text = "6"
        Me.CheckBox37.UseVisualStyleBackColor = True
        '
        'CheckBox38
        '
        Me.CheckBox38.AutoSize = True
        Me.CheckBox38.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox38.Location = New System.Drawing.Point(453, 39)
        Me.CheckBox38.Name = "CheckBox38"
        Me.CheckBox38.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox38.TabIndex = 8
        Me.CheckBox38.Text = "5"
        Me.CheckBox38.UseVisualStyleBackColor = True
        '
        'CheckBox39
        '
        Me.CheckBox39.AutoSize = True
        Me.CheckBox39.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox39.Location = New System.Drawing.Point(348, 39)
        Me.CheckBox39.Name = "CheckBox39"
        Me.CheckBox39.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox39.TabIndex = 7
        Me.CheckBox39.Text = "4"
        Me.CheckBox39.UseVisualStyleBackColor = True
        '
        'CheckBox40
        '
        Me.CheckBox40.AutoSize = True
        Me.CheckBox40.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox40.Location = New System.Drawing.Point(243, 39)
        Me.CheckBox40.Name = "CheckBox40"
        Me.CheckBox40.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox40.TabIndex = 6
        Me.CheckBox40.Text = "3"
        Me.CheckBox40.UseVisualStyleBackColor = True
        '
        'CheckBox41
        '
        Me.CheckBox41.AutoSize = True
        Me.CheckBox41.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox41.Location = New System.Drawing.Point(138, 39)
        Me.CheckBox41.Name = "CheckBox41"
        Me.CheckBox41.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox41.TabIndex = 5
        Me.CheckBox41.Text = "2"
        Me.CheckBox41.UseVisualStyleBackColor = True
        '
        'CheckBox42
        '
        Me.CheckBox42.AutoSize = True
        Me.CheckBox42.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox42.Location = New System.Drawing.Point(33, 39)
        Me.CheckBox42.Name = "CheckBox42"
        Me.CheckBox42.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox42.TabIndex = 4
        Me.CheckBox42.Text = "1"
        Me.CheckBox42.UseVisualStyleBackColor = True
        '
        'GroupBox15
        '
        Me.GroupBox15.Controls.Add(Me.CheckBox25)
        Me.GroupBox15.Controls.Add(Me.CheckBox26)
        Me.GroupBox15.Controls.Add(Me.CheckBox27)
        Me.GroupBox15.Controls.Add(Me.CheckBox28)
        Me.GroupBox15.Controls.Add(Me.CheckBox29)
        Me.GroupBox15.Controls.Add(Me.CheckBox30)
        Me.GroupBox15.Controls.Add(Me.CheckBox31)
        Me.GroupBox15.Controls.Add(Me.CheckBox32)
        Me.GroupBox15.Location = New System.Drawing.Point(16, 313)
        Me.GroupBox15.Name = "GroupBox15"
        Me.GroupBox15.Size = New System.Drawing.Size(838, 93)
        Me.GroupBox15.TabIndex = 24
        Me.GroupBox15.TabStop = False
        Me.GroupBox15.Text = "Sensores de Ejes Habilitados en hilera 3"
        '
        'CheckBox25
        '
        Me.CheckBox25.AutoSize = True
        Me.CheckBox25.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox25.Location = New System.Drawing.Point(768, 39)
        Me.CheckBox25.Name = "CheckBox25"
        Me.CheckBox25.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox25.TabIndex = 11
        Me.CheckBox25.Text = "8"
        Me.CheckBox25.UseVisualStyleBackColor = True
        '
        'CheckBox26
        '
        Me.CheckBox26.AutoSize = True
        Me.CheckBox26.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox26.Location = New System.Drawing.Point(663, 39)
        Me.CheckBox26.Name = "CheckBox26"
        Me.CheckBox26.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox26.TabIndex = 10
        Me.CheckBox26.Text = "7"
        Me.CheckBox26.UseVisualStyleBackColor = True
        '
        'CheckBox27
        '
        Me.CheckBox27.AutoSize = True
        Me.CheckBox27.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox27.Location = New System.Drawing.Point(558, 39)
        Me.CheckBox27.Name = "CheckBox27"
        Me.CheckBox27.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox27.TabIndex = 9
        Me.CheckBox27.Text = "6"
        Me.CheckBox27.UseVisualStyleBackColor = True
        '
        'CheckBox28
        '
        Me.CheckBox28.AutoSize = True
        Me.CheckBox28.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox28.Location = New System.Drawing.Point(453, 39)
        Me.CheckBox28.Name = "CheckBox28"
        Me.CheckBox28.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox28.TabIndex = 8
        Me.CheckBox28.Text = "5"
        Me.CheckBox28.UseVisualStyleBackColor = True
        '
        'CheckBox29
        '
        Me.CheckBox29.AutoSize = True
        Me.CheckBox29.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox29.Location = New System.Drawing.Point(348, 39)
        Me.CheckBox29.Name = "CheckBox29"
        Me.CheckBox29.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox29.TabIndex = 7
        Me.CheckBox29.Text = "4"
        Me.CheckBox29.UseVisualStyleBackColor = True
        '
        'CheckBox30
        '
        Me.CheckBox30.AutoSize = True
        Me.CheckBox30.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox30.Location = New System.Drawing.Point(243, 39)
        Me.CheckBox30.Name = "CheckBox30"
        Me.CheckBox30.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox30.TabIndex = 6
        Me.CheckBox30.Text = "3"
        Me.CheckBox30.UseVisualStyleBackColor = True
        '
        'CheckBox31
        '
        Me.CheckBox31.AutoSize = True
        Me.CheckBox31.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox31.Location = New System.Drawing.Point(138, 39)
        Me.CheckBox31.Name = "CheckBox31"
        Me.CheckBox31.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox31.TabIndex = 5
        Me.CheckBox31.Text = "2"
        Me.CheckBox31.UseVisualStyleBackColor = True
        '
        'CheckBox32
        '
        Me.CheckBox32.AutoSize = True
        Me.CheckBox32.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox32.Location = New System.Drawing.Point(33, 39)
        Me.CheckBox32.Name = "CheckBox32"
        Me.CheckBox32.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox32.TabIndex = 4
        Me.CheckBox32.Text = "1"
        Me.CheckBox32.UseVisualStyleBackColor = True
        '
        'GroupBox14
        '
        Me.GroupBox14.Controls.Add(Me.CheckBox15)
        Me.GroupBox14.Controls.Add(Me.CheckBox16)
        Me.GroupBox14.Controls.Add(Me.CheckBox17)
        Me.GroupBox14.Controls.Add(Me.CheckBox18)
        Me.GroupBox14.Controls.Add(Me.CheckBox19)
        Me.GroupBox14.Controls.Add(Me.CheckBox20)
        Me.GroupBox14.Controls.Add(Me.CheckBox21)
        Me.GroupBox14.Controls.Add(Me.CheckBox22)
        Me.GroupBox14.Location = New System.Drawing.Point(16, 408)
        Me.GroupBox14.Name = "GroupBox14"
        Me.GroupBox14.Size = New System.Drawing.Size(838, 93)
        Me.GroupBox14.TabIndex = 23
        Me.GroupBox14.TabStop = False
        Me.GroupBox14.Text = "Sensores de Ejes Habilitados en hilera 2"
        '
        'CheckBox15
        '
        Me.CheckBox15.AutoSize = True
        Me.CheckBox15.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox15.Location = New System.Drawing.Point(768, 39)
        Me.CheckBox15.Name = "CheckBox15"
        Me.CheckBox15.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox15.TabIndex = 11
        Me.CheckBox15.Text = "8"
        Me.CheckBox15.UseVisualStyleBackColor = True
        '
        'CheckBox16
        '
        Me.CheckBox16.AutoSize = True
        Me.CheckBox16.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox16.Location = New System.Drawing.Point(663, 39)
        Me.CheckBox16.Name = "CheckBox16"
        Me.CheckBox16.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox16.TabIndex = 10
        Me.CheckBox16.Text = "7"
        Me.CheckBox16.UseVisualStyleBackColor = True
        '
        'CheckBox17
        '
        Me.CheckBox17.AutoSize = True
        Me.CheckBox17.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox17.Location = New System.Drawing.Point(558, 39)
        Me.CheckBox17.Name = "CheckBox17"
        Me.CheckBox17.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox17.TabIndex = 9
        Me.CheckBox17.Text = "6"
        Me.CheckBox17.UseVisualStyleBackColor = True
        '
        'CheckBox18
        '
        Me.CheckBox18.AutoSize = True
        Me.CheckBox18.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox18.Location = New System.Drawing.Point(453, 39)
        Me.CheckBox18.Name = "CheckBox18"
        Me.CheckBox18.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox18.TabIndex = 8
        Me.CheckBox18.Text = "5"
        Me.CheckBox18.UseVisualStyleBackColor = True
        '
        'CheckBox19
        '
        Me.CheckBox19.AutoSize = True
        Me.CheckBox19.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox19.Location = New System.Drawing.Point(348, 39)
        Me.CheckBox19.Name = "CheckBox19"
        Me.CheckBox19.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox19.TabIndex = 7
        Me.CheckBox19.Text = "4"
        Me.CheckBox19.UseVisualStyleBackColor = True
        '
        'CheckBox20
        '
        Me.CheckBox20.AutoSize = True
        Me.CheckBox20.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox20.Location = New System.Drawing.Point(243, 39)
        Me.CheckBox20.Name = "CheckBox20"
        Me.CheckBox20.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox20.TabIndex = 6
        Me.CheckBox20.Text = "3"
        Me.CheckBox20.UseVisualStyleBackColor = True
        '
        'CheckBox21
        '
        Me.CheckBox21.AutoSize = True
        Me.CheckBox21.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox21.Location = New System.Drawing.Point(138, 39)
        Me.CheckBox21.Name = "CheckBox21"
        Me.CheckBox21.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox21.TabIndex = 5
        Me.CheckBox21.Text = "2"
        Me.CheckBox21.UseVisualStyleBackColor = True
        '
        'CheckBox22
        '
        Me.CheckBox22.AutoSize = True
        Me.CheckBox22.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox22.Location = New System.Drawing.Point(33, 39)
        Me.CheckBox22.Name = "CheckBox22"
        Me.CheckBox22.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox22.TabIndex = 4
        Me.CheckBox22.Text = "1"
        Me.CheckBox22.UseVisualStyleBackColor = True
        '
        'Button17
        '
        Me.Button17.Location = New System.Drawing.Point(870, 133)
        Me.Button17.Name = "Button17"
        Me.Button17.Size = New System.Drawing.Size(186, 94)
        Me.Button17.TabIndex = 22
        Me.Button17.Text = "Cancelar Modificaciones"
        Me.Button17.UseVisualStyleBackColor = True
        '
        'Button16
        '
        Me.Button16.Location = New System.Drawing.Point(870, 247)
        Me.Button16.Name = "Button16"
        Me.Button16.Size = New System.Drawing.Size(186, 94)
        Me.Button16.TabIndex = 21
        Me.Button16.Text = "Actualizar Datos de Máquina"
        Me.Button16.UseVisualStyleBackColor = True
        '
        'Button6
        '
        Me.Button6.Location = New System.Drawing.Point(870, 475)
        Me.Button6.Name = "Button6"
        Me.Button6.Size = New System.Drawing.Size(186, 89)
        Me.Button6.TabIndex = 20
        Me.Button6.Text = "Eliminar Configuración de Máquina"
        Me.Button6.UseVisualStyleBackColor = True
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(14, 612)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(359, 20)
        Me.Label17.TabIndex = 19
        Me.Label17.Text = "Configuraciones de Máquinas Almacenadas"
        '
        'TextBox13
        '
        Me.TextBox13.Location = New System.Drawing.Point(462, 616)
        Me.TextBox13.Multiline = True
        Me.TextBox13.Name = "TextBox13"
        Me.TextBox13.Size = New System.Drawing.Size(392, 64)
        Me.TextBox13.TabIndex = 18
        '
        'GroupBox13
        '
        Me.GroupBox13.Controls.Add(Me.CheckBox10)
        Me.GroupBox13.Controls.Add(Me.CheckBox9)
        Me.GroupBox13.Controls.Add(Me.CheckBox8)
        Me.GroupBox13.Controls.Add(Me.CheckBox7)
        Me.GroupBox13.Controls.Add(Me.CheckBox6)
        Me.GroupBox13.Controls.Add(Me.CheckBox5)
        Me.GroupBox13.Controls.Add(Me.CheckBox4)
        Me.GroupBox13.Controls.Add(Me.CheckBox3)
        Me.GroupBox13.Location = New System.Drawing.Point(16, 503)
        Me.GroupBox13.Name = "GroupBox13"
        Me.GroupBox13.Size = New System.Drawing.Size(838, 93)
        Me.GroupBox13.TabIndex = 13
        Me.GroupBox13.TabStop = False
        Me.GroupBox13.Text = "Sensores de Ejes Habilitados en hilera 1"
        '
        'CheckBox10
        '
        Me.CheckBox10.AutoSize = True
        Me.CheckBox10.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox10.Location = New System.Drawing.Point(768, 39)
        Me.CheckBox10.Name = "CheckBox10"
        Me.CheckBox10.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox10.TabIndex = 11
        Me.CheckBox10.Text = "8"
        Me.CheckBox10.UseVisualStyleBackColor = True
        '
        'CheckBox9
        '
        Me.CheckBox9.AutoSize = True
        Me.CheckBox9.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox9.Location = New System.Drawing.Point(663, 39)
        Me.CheckBox9.Name = "CheckBox9"
        Me.CheckBox9.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox9.TabIndex = 10
        Me.CheckBox9.Text = "7"
        Me.CheckBox9.UseVisualStyleBackColor = True
        '
        'CheckBox8
        '
        Me.CheckBox8.AutoSize = True
        Me.CheckBox8.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox8.Location = New System.Drawing.Point(558, 39)
        Me.CheckBox8.Name = "CheckBox8"
        Me.CheckBox8.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox8.TabIndex = 9
        Me.CheckBox8.Text = "6"
        Me.CheckBox8.UseVisualStyleBackColor = True
        '
        'CheckBox7
        '
        Me.CheckBox7.AutoSize = True
        Me.CheckBox7.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox7.Location = New System.Drawing.Point(453, 39)
        Me.CheckBox7.Name = "CheckBox7"
        Me.CheckBox7.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox7.TabIndex = 8
        Me.CheckBox7.Text = "5"
        Me.CheckBox7.UseVisualStyleBackColor = True
        '
        'CheckBox6
        '
        Me.CheckBox6.AutoSize = True
        Me.CheckBox6.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox6.Location = New System.Drawing.Point(348, 39)
        Me.CheckBox6.Name = "CheckBox6"
        Me.CheckBox6.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox6.TabIndex = 7
        Me.CheckBox6.Text = "4"
        Me.CheckBox6.UseVisualStyleBackColor = True
        '
        'CheckBox5
        '
        Me.CheckBox5.AutoSize = True
        Me.CheckBox5.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox5.Location = New System.Drawing.Point(243, 39)
        Me.CheckBox5.Name = "CheckBox5"
        Me.CheckBox5.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox5.TabIndex = 6
        Me.CheckBox5.Text = "3"
        Me.CheckBox5.UseVisualStyleBackColor = True
        '
        'CheckBox4
        '
        Me.CheckBox4.AutoSize = True
        Me.CheckBox4.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox4.Location = New System.Drawing.Point(138, 39)
        Me.CheckBox4.Name = "CheckBox4"
        Me.CheckBox4.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox4.TabIndex = 5
        Me.CheckBox4.Text = "2"
        Me.CheckBox4.UseVisualStyleBackColor = True
        '
        'CheckBox3
        '
        Me.CheckBox3.AutoSize = True
        Me.CheckBox3.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox3.Location = New System.Drawing.Point(33, 39)
        Me.CheckBox3.Name = "CheckBox3"
        Me.CheckBox3.Size = New System.Drawing.Size(44, 29)
        Me.CheckBox3.TabIndex = 4
        Me.CheckBox3.Text = "1"
        Me.CheckBox3.UseVisualStyleBackColor = True
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(15, 192)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(300, 20)
        Me.Label16.TabIndex = 12
        Me.Label16.Text = "* Expresar todas las medidas en cm."
        '
        'TextBox12
        '
        Me.TextBox12.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox12.Location = New System.Drawing.Point(226, 124)
        Me.TextBox12.Name = "TextBox12"
        Me.TextBox12.Size = New System.Drawing.Size(88, 31)
        Me.TextBox12.TabIndex = 11
        Me.TextBox12.Text = "0"
        '
        'Label15
        '
        Me.Label15.Location = New System.Drawing.Point(15, 100)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(154, 87)
        Me.Label15.TabIndex = 10
        Me.Label15.Text = "Distancia del Enganche al eje  central de la Sembradora"
        '
        'GroupBox12
        '
        Me.GroupBox12.Controls.Add(Me.RadioButton7)
        Me.GroupBox12.Controls.Add(Me.RadioButton8)
        Me.GroupBox12.Location = New System.Drawing.Point(608, 11)
        Me.GroupBox12.Name = "GroupBox12"
        Me.GroupBox12.Size = New System.Drawing.Size(246, 76)
        Me.GroupBox12.TabIndex = 9
        Me.GroupBox12.TabStop = False
        Me.GroupBox12.Text = "Distribución de los cuerpos"
        Me.GroupBox12.Visible = False
        '
        'RadioButton7
        '
        Me.RadioButton7.AutoSize = True
        Me.RadioButton7.Checked = True
        Me.RadioButton7.Location = New System.Drawing.Point(49, 48)
        Me.RadioButton7.Name = "RadioButton7"
        Me.RadioButton7.Size = New System.Drawing.Size(146, 24)
        Me.RadioButton7.TabIndex = 1
        Me.RadioButton7.TabStop = True
        Me.RadioButton7.Text = "Pares 2° Hilera"
        Me.RadioButton7.UseVisualStyleBackColor = True
        '
        'RadioButton8
        '
        Me.RadioButton8.AutoSize = True
        Me.RadioButton8.Location = New System.Drawing.Point(49, 21)
        Me.RadioButton8.Name = "RadioButton8"
        Me.RadioButton8.Size = New System.Drawing.Size(146, 24)
        Me.RadioButton8.TabIndex = 0
        Me.RadioButton8.Text = "Pares 1° Hilera"
        Me.RadioButton8.UseVisualStyleBackColor = True
        '
        'GroupBox11
        '
        Me.GroupBox11.Controls.Add(Me.CheckBox2)
        Me.GroupBox11.Controls.Add(Me.RadioButton5)
        Me.GroupBox11.Controls.Add(Me.RadioButton6)
        Me.GroupBox11.Location = New System.Drawing.Point(340, 154)
        Me.GroupBox11.Name = "GroupBox11"
        Me.GroupBox11.Size = New System.Drawing.Size(514, 62)
        Me.GroupBox11.TabIndex = 8
        Me.GroupBox11.TabStop = False
        Me.GroupBox11.Text = "Hilera 2"
        Me.GroupBox11.Visible = False
        '
        'CheckBox2
        '
        Me.CheckBox2.AutoSize = True
        Me.CheckBox2.Location = New System.Drawing.Point(301, 23)
        Me.CheckBox2.Name = "CheckBox2"
        Me.CheckBox2.Size = New System.Drawing.Size(162, 24)
        Me.CheckBox2.TabIndex = 3
        Me.CheckBox2.Text = "Habilitar Hilera 2"
        Me.CheckBox2.UseVisualStyleBackColor = True
        '
        'RadioButton5
        '
        Me.RadioButton5.AutoSize = True
        Me.RadioButton5.Location = New System.Drawing.Point(139, 23)
        Me.RadioButton5.Name = "RadioButton5"
        Me.RadioButton5.Size = New System.Drawing.Size(93, 24)
        Me.RadioButton5.TabIndex = 1
        Me.RadioButton5.Text = "Chorrillo"
        Me.RadioButton5.UseVisualStyleBackColor = True
        '
        'RadioButton6
        '
        Me.RadioButton6.AutoSize = True
        Me.RadioButton6.Checked = True
        Me.RadioButton6.Location = New System.Drawing.Point(15, 24)
        Me.RadioButton6.Name = "RadioButton6"
        Me.RadioButton6.Size = New System.Drawing.Size(88, 24)
        Me.RadioButton6.TabIndex = 0
        Me.RadioButton6.TabStop = True
        Me.RadioButton6.Text = "Planteo"
        Me.RadioButton6.UseVisualStyleBackColor = True
        '
        'GroupBox10
        '
        Me.GroupBox10.Controls.Add(Me.CheckBox1)
        Me.GroupBox10.Controls.Add(Me.RadioButton3)
        Me.GroupBox10.Controls.Add(Me.RadioButton4)
        Me.GroupBox10.Location = New System.Drawing.Point(340, 92)
        Me.GroupBox10.Name = "GroupBox10"
        Me.GroupBox10.Size = New System.Drawing.Size(514, 59)
        Me.GroupBox10.TabIndex = 7
        Me.GroupBox10.TabStop = False
        Me.GroupBox10.Text = "Hilera 1"
        '
        'CheckBox1
        '
        Me.CheckBox1.AutoSize = True
        Me.CheckBox1.Location = New System.Drawing.Point(301, 23)
        Me.CheckBox1.Name = "CheckBox1"
        Me.CheckBox1.Size = New System.Drawing.Size(162, 24)
        Me.CheckBox1.TabIndex = 2
        Me.CheckBox1.Text = "Habilitar Hilera 1"
        Me.CheckBox1.UseVisualStyleBackColor = True
        '
        'RadioButton3
        '
        Me.RadioButton3.AutoSize = True
        Me.RadioButton3.Location = New System.Drawing.Point(139, 23)
        Me.RadioButton3.Name = "RadioButton3"
        Me.RadioButton3.Size = New System.Drawing.Size(93, 24)
        Me.RadioButton3.TabIndex = 1
        Me.RadioButton3.Text = "Chorrillo"
        Me.RadioButton3.UseVisualStyleBackColor = True
        '
        'RadioButton4
        '
        Me.RadioButton4.AutoSize = True
        Me.RadioButton4.Checked = True
        Me.RadioButton4.Location = New System.Drawing.Point(15, 24)
        Me.RadioButton4.Name = "RadioButton4"
        Me.RadioButton4.Size = New System.Drawing.Size(88, 24)
        Me.RadioButton4.TabIndex = 0
        Me.RadioButton4.TabStop = True
        Me.RadioButton4.Text = "Planteo"
        Me.RadioButton4.UseVisualStyleBackColor = True
        '
        'GroupBox9
        '
        Me.GroupBox9.Controls.Add(Me.RadioButton2)
        Me.GroupBox9.Controls.Add(Me.RadioButton1)
        Me.GroupBox9.Location = New System.Drawing.Point(340, 11)
        Me.GroupBox9.Name = "GroupBox9"
        Me.GroupBox9.Size = New System.Drawing.Size(255, 79)
        Me.GroupBox9.TabIndex = 6
        Me.GroupBox9.TabStop = False
        Me.GroupBox9.Text = "Distribución de los cuerpos"
        '
        'RadioButton2
        '
        Me.RadioButton2.AutoSize = True
        Me.RadioButton2.Location = New System.Drawing.Point(139, 30)
        Me.RadioButton2.Name = "RadioButton2"
        Me.RadioButton2.Size = New System.Drawing.Size(95, 24)
        Me.RadioButton2.TabIndex = 1
        Me.RadioButton2.Text = "2 hileras"
        Me.RadioButton2.UseVisualStyleBackColor = True
        '
        'RadioButton1
        '
        Me.RadioButton1.AutoSize = True
        Me.RadioButton1.Checked = True
        Me.RadioButton1.Location = New System.Drawing.Point(15, 31)
        Me.RadioButton1.Name = "RadioButton1"
        Me.RadioButton1.Size = New System.Drawing.Size(86, 24)
        Me.RadioButton1.TabIndex = 0
        Me.RadioButton1.TabStop = True
        Me.RadioButton1.Text = "1 hilera"
        Me.RadioButton1.UseVisualStyleBackColor = True
        '
        'TextBox8
        '
        Me.TextBox8.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox8.Location = New System.Drawing.Point(227, 52)
        Me.TextBox8.Name = "TextBox8"
        Me.TextBox8.Size = New System.Drawing.Size(88, 31)
        Me.TextBox8.TabIndex = 3
        Me.TextBox8.Text = "0"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(14, 56)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(203, 20)
        Me.Label13.TabIndex = 2
        Me.Label13.Text = "Distancia entre Cuerpos"
        '
        'TextBox7
        '
        Me.TextBox7.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox7.Location = New System.Drawing.Point(227, 11)
        Me.TextBox7.Name = "TextBox7"
        Me.TextBox7.Size = New System.Drawing.Size(88, 31)
        Me.TextBox7.TabIndex = 1
        Me.TextBox7.Text = "0"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(14, 18)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(178, 20)
        Me.Label12.TabIndex = 0
        Me.Label12.Text = "Cantidad de Cuerpos"
        '
        'TabPage6
        '
        Me.TabPage6.BackColor = System.Drawing.SystemColors.Control
        Me.TabPage6.Controls.Add(Me.Button72)
        Me.TabPage6.Controls.Add(Me.Button71)
        Me.TabPage6.Controls.Add(Me.Button70)
        Me.TabPage6.Controls.Add(Me.Label42)
        Me.TabPage6.Controls.Add(Me.ListBox5)
        Me.TabPage6.Controls.Add(Me.GroupBox20)
        Me.TabPage6.Controls.Add(Me.GroupBox19)
        Me.TabPage6.Controls.Add(Me.GroupBox18)
        Me.TabPage6.Controls.Add(Me.Button29)
        Me.TabPage6.Controls.Add(Me.Button30)
        Me.TabPage6.Controls.Add(Me.TextBox42)
        Me.TabPage6.Controls.Add(Me.Button28)
        Me.TabPage6.Controls.Add(Me.Label37)
        Me.TabPage6.Controls.Add(Me.ListBox4)
        Me.TabPage6.Controls.Add(Me.Label36)
        Me.TabPage6.Controls.Add(Me.Label35)
        Me.TabPage6.Controls.Add(Me.Label34)
        Me.TabPage6.Controls.Add(Me.Label33)
        Me.TabPage6.Controls.Add(Me.TrackBar1)
        Me.TabPage6.Controls.Add(Me.GroupBox17)
        Me.TabPage6.Controls.Add(Me.TextBox17)
        Me.TabPage6.Controls.Add(Me.Label21)
        Me.TabPage6.Controls.Add(Me.TextBox15)
        Me.TabPage6.Controls.Add(Me.Label19)
        Me.TabPage6.Location = New System.Drawing.Point(4, 43)
        Me.TabPage6.Name = "TabPage6"
        Me.TabPage6.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage6.Size = New System.Drawing.Size(1071, 685)
        Me.TabPage6.TabIndex = 1
        Me.TabPage6.Text = "Configurar Tarea"
        '
        'Button72
        '
        Me.Button72.Location = New System.Drawing.Point(422, 558)
        Me.Button72.Name = "Button72"
        Me.Button72.Size = New System.Drawing.Size(418, 53)
        Me.Button72.TabIndex = 36
        Me.Button72.Text = "Eliminar configuración de siembra"
        Me.Button72.UseVisualStyleBackColor = True
        '
        'Button71
        '
        Me.Button71.Location = New System.Drawing.Point(864, 440)
        Me.Button71.Name = "Button71"
        Me.Button71.Size = New System.Drawing.Size(186, 94)
        Me.Button71.TabIndex = 35
        Me.Button71.Text = "Establecer como Siembra predeterminada"
        Me.Button71.UseVisualStyleBackColor = True
        '
        'Button70
        '
        Me.Button70.Location = New System.Drawing.Point(864, 14)
        Me.Button70.Name = "Button70"
        Me.Button70.Size = New System.Drawing.Size(186, 94)
        Me.Button70.TabIndex = 34
        Me.Button70.Text = "Limpiar Valores Para Configurar Una Siembra Nueva"
        Me.Button70.UseVisualStyleBackColor = True
        '
        'Label42
        '
        Me.Label42.AutoSize = True
        Me.Label42.Location = New System.Drawing.Point(414, 114)
        Me.Label42.Name = "Label42"
        Me.Label42.Size = New System.Drawing.Size(359, 20)
        Me.Label42.TabIndex = 33
        Me.Label42.Text = "Configuraciones de Máquinas Almacenadas"
        '
        'ListBox5
        '
        Me.ListBox5.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ListBox5.FormattingEnabled = True
        Me.ListBox5.ItemHeight = 25
        Me.ListBox5.Location = New System.Drawing.Point(422, 137)
        Me.ListBox5.Name = "ListBox5"
        Me.ListBox5.Size = New System.Drawing.Size(418, 154)
        Me.ListBox5.TabIndex = 32
        '
        'GroupBox20
        '
        Me.GroupBox20.Controls.Add(Me.ComboBox6)
        Me.GroupBox20.Controls.Add(Me.Label39)
        Me.GroupBox20.Controls.Add(Me.TextBox24)
        Me.GroupBox20.Controls.Add(Me.Label40)
        Me.GroupBox20.Controls.Add(Me.TextBox25)
        Me.GroupBox20.Controls.Add(Me.Label41)
        Me.GroupBox20.Location = New System.Drawing.Point(35, 544)
        Me.GroupBox20.Name = "GroupBox20"
        Me.GroupBox20.Size = New System.Drawing.Size(348, 136)
        Me.GroupBox20.TabIndex = 31
        Me.GroupBox20.TabStop = False
        Me.GroupBox20.Text = "1° Línea de Ejes"
        '
        'ComboBox6
        '
        Me.ComboBox6.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox6.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ComboBox6.FormattingEnabled = True
        Me.ComboBox6.Location = New System.Drawing.Point(91, 97)
        Me.ComboBox6.Name = "ComboBox6"
        Me.ComboBox6.Size = New System.Drawing.Size(230, 33)
        Me.ComboBox6.TabIndex = 17
        '
        'Label39
        '
        Me.Label39.AutoSize = True
        Me.Label39.Location = New System.Drawing.Point(19, 100)
        Me.Label39.Name = "Label39"
        Me.Label39.Size = New System.Drawing.Size(55, 20)
        Me.Label39.TabIndex = 16
        Me.Label39.Text = "Tarea"
        '
        'TextBox24
        '
        Me.TextBox24.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox24.Location = New System.Drawing.Point(234, 59)
        Me.TextBox24.Name = "TextBox24"
        Me.TextBox24.Size = New System.Drawing.Size(88, 31)
        Me.TextBox24.TabIndex = 15
        Me.TextBox24.Text = "0"
        '
        'Label40
        '
        Me.Label40.AutoSize = True
        Me.Label40.Location = New System.Drawing.Point(19, 63)
        Me.Label40.Name = "Label40"
        Me.Label40.Size = New System.Drawing.Size(152, 20)
        Me.Label40.TabIndex = 14
        Me.Label40.Text = "Vueltas por Metro"
        '
        'TextBox25
        '
        Me.TextBox25.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox25.Location = New System.Drawing.Point(234, 21)
        Me.TextBox25.Name = "TextBox25"
        Me.TextBox25.Size = New System.Drawing.Size(88, 31)
        Me.TextBox25.TabIndex = 13
        Me.TextBox25.Text = "0"
        '
        'Label41
        '
        Me.Label41.AutoSize = True
        Me.Label41.Location = New System.Drawing.Point(19, 27)
        Me.Label41.Name = "Label41"
        Me.Label41.Size = New System.Drawing.Size(146, 20)
        Me.Label41.TabIndex = 12
        Me.Label41.Text = "Pulsos por vuelta"
        '
        'GroupBox19
        '
        Me.GroupBox19.Controls.Add(Me.ComboBox5)
        Me.GroupBox19.Controls.Add(Me.Label27)
        Me.GroupBox19.Controls.Add(Me.TextBox22)
        Me.GroupBox19.Controls.Add(Me.Label28)
        Me.GroupBox19.Controls.Add(Me.TextBox23)
        Me.GroupBox19.Controls.Add(Me.Label29)
        Me.GroupBox19.Location = New System.Drawing.Point(34, 405)
        Me.GroupBox19.Name = "GroupBox19"
        Me.GroupBox19.Size = New System.Drawing.Size(348, 136)
        Me.GroupBox19.TabIndex = 30
        Me.GroupBox19.TabStop = False
        Me.GroupBox19.Text = "2° Línea de Ejes"
        '
        'ComboBox5
        '
        Me.ComboBox5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox5.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ComboBox5.FormattingEnabled = True
        Me.ComboBox5.Location = New System.Drawing.Point(91, 97)
        Me.ComboBox5.Name = "ComboBox5"
        Me.ComboBox5.Size = New System.Drawing.Size(230, 33)
        Me.ComboBox5.TabIndex = 17
        '
        'Label27
        '
        Me.Label27.AutoSize = True
        Me.Label27.Location = New System.Drawing.Point(19, 100)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(55, 20)
        Me.Label27.TabIndex = 16
        Me.Label27.Text = "Tarea"
        '
        'TextBox22
        '
        Me.TextBox22.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox22.Location = New System.Drawing.Point(234, 59)
        Me.TextBox22.Name = "TextBox22"
        Me.TextBox22.Size = New System.Drawing.Size(88, 31)
        Me.TextBox22.TabIndex = 15
        Me.TextBox22.Text = "0"
        '
        'Label28
        '
        Me.Label28.AutoSize = True
        Me.Label28.Location = New System.Drawing.Point(19, 63)
        Me.Label28.Name = "Label28"
        Me.Label28.Size = New System.Drawing.Size(152, 20)
        Me.Label28.TabIndex = 14
        Me.Label28.Text = "Vueltas por Metro"
        '
        'TextBox23
        '
        Me.TextBox23.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox23.Location = New System.Drawing.Point(234, 21)
        Me.TextBox23.Name = "TextBox23"
        Me.TextBox23.Size = New System.Drawing.Size(88, 31)
        Me.TextBox23.TabIndex = 13
        Me.TextBox23.Text = "0"
        '
        'Label29
        '
        Me.Label29.AutoSize = True
        Me.Label29.Location = New System.Drawing.Point(19, 27)
        Me.Label29.Name = "Label29"
        Me.Label29.Size = New System.Drawing.Size(146, 20)
        Me.Label29.TabIndex = 12
        Me.Label29.Text = "Pulsos por vuelta"
        '
        'GroupBox18
        '
        Me.GroupBox18.Controls.Add(Me.ComboBox4)
        Me.GroupBox18.Controls.Add(Me.Label24)
        Me.GroupBox18.Controls.Add(Me.TextBox20)
        Me.GroupBox18.Controls.Add(Me.Label25)
        Me.GroupBox18.Controls.Add(Me.TextBox21)
        Me.GroupBox18.Controls.Add(Me.Label26)
        Me.GroupBox18.Location = New System.Drawing.Point(34, 266)
        Me.GroupBox18.Name = "GroupBox18"
        Me.GroupBox18.Size = New System.Drawing.Size(348, 136)
        Me.GroupBox18.TabIndex = 29
        Me.GroupBox18.TabStop = False
        Me.GroupBox18.Text = "3° Línea de Ejes"
        '
        'ComboBox4
        '
        Me.ComboBox4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox4.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ComboBox4.FormattingEnabled = True
        Me.ComboBox4.Location = New System.Drawing.Point(91, 97)
        Me.ComboBox4.Name = "ComboBox4"
        Me.ComboBox4.Size = New System.Drawing.Size(230, 33)
        Me.ComboBox4.TabIndex = 17
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Location = New System.Drawing.Point(19, 100)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(55, 20)
        Me.Label24.TabIndex = 16
        Me.Label24.Text = "Tarea"
        '
        'TextBox20
        '
        Me.TextBox20.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox20.Location = New System.Drawing.Point(234, 59)
        Me.TextBox20.Name = "TextBox20"
        Me.TextBox20.Size = New System.Drawing.Size(88, 31)
        Me.TextBox20.TabIndex = 15
        Me.TextBox20.Text = "0"
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Location = New System.Drawing.Point(19, 62)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(152, 20)
        Me.Label25.TabIndex = 14
        Me.Label25.Text = "Vueltas por Metro"
        '
        'TextBox21
        '
        Me.TextBox21.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox21.Location = New System.Drawing.Point(234, 21)
        Me.TextBox21.Name = "TextBox21"
        Me.TextBox21.Size = New System.Drawing.Size(88, 31)
        Me.TextBox21.TabIndex = 13
        Me.TextBox21.Text = "0"
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.Location = New System.Drawing.Point(19, 27)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(146, 20)
        Me.Label26.TabIndex = 12
        Me.Label26.Text = "Pulsos por vuelta"
        '
        'Button29
        '
        Me.Button29.Location = New System.Drawing.Point(864, 298)
        Me.Button29.Name = "Button29"
        Me.Button29.Size = New System.Drawing.Size(186, 94)
        Me.Button29.TabIndex = 28
        Me.Button29.Text = "Actualizar Datos de Siembra"
        Me.Button29.UseVisualStyleBackColor = True
        '
        'Button30
        '
        Me.Button30.Location = New System.Drawing.Point(864, 582)
        Me.Button30.Name = "Button30"
        Me.Button30.Size = New System.Drawing.Size(186, 94)
        Me.Button30.TabIndex = 27
        Me.Button30.Text = "Guardar Como Nueva Configuración de Siembra"
        Me.Button30.UseVisualStyleBackColor = True
        '
        'TextBox42
        '
        Me.TextBox42.Location = New System.Drawing.Point(422, 627)
        Me.TextBox42.Multiline = True
        Me.TextBox42.Name = "TextBox42"
        Me.TextBox42.Size = New System.Drawing.Size(418, 50)
        Me.TextBox42.TabIndex = 26
        '
        'Button28
        '
        Me.Button28.Location = New System.Drawing.Point(868, 156)
        Me.Button28.Name = "Button28"
        Me.Button28.Size = New System.Drawing.Size(186, 94)
        Me.Button28.TabIndex = 25
        Me.Button28.Text = "Cancelar Modificaciones"
        Me.Button28.UseVisualStyleBackColor = True
        '
        'Label37
        '
        Me.Label37.AutoSize = True
        Me.Label37.Location = New System.Drawing.Point(414, 335)
        Me.Label37.Name = "Label37"
        Me.Label37.Size = New System.Drawing.Size(348, 20)
        Me.Label37.TabIndex = 24
        Me.Label37.Text = "Configuraciones de Siembra Almacenadas"
        '
        'ListBox4
        '
        Me.ListBox4.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ListBox4.FormattingEnabled = True
        Me.ListBox4.ItemHeight = 25
        Me.ListBox4.Location = New System.Drawing.Point(422, 358)
        Me.ListBox4.Name = "ListBox4"
        Me.ListBox4.Size = New System.Drawing.Size(418, 179)
        Me.ListBox4.TabIndex = 23
        '
        'Label36
        '
        Me.Label36.AutoSize = True
        Me.Label36.Location = New System.Drawing.Point(819, 78)
        Me.Label36.Name = "Label36"
        Me.Label36.Size = New System.Drawing.Size(29, 20)
        Me.Label36.TabIndex = 22
        Me.Label36.Text = "50"
        '
        'Label35
        '
        Me.Label35.AutoSize = True
        Me.Label35.Location = New System.Drawing.Point(414, 78)
        Me.Label35.Name = "Label35"
        Me.Label35.Size = New System.Drawing.Size(19, 20)
        Me.Label35.TabIndex = 21
        Me.Label35.Text = "0"
        '
        'Label34
        '
        Me.Label34.AutoSize = True
        Me.Label34.Location = New System.Drawing.Point(720, 14)
        Me.Label34.Name = "Label34"
        Me.Label34.Size = New System.Drawing.Size(19, 20)
        Me.Label34.TabIndex = 20
        Me.Label34.Text = "0"
        '
        'Label33
        '
        Me.Label33.AutoSize = True
        Me.Label33.Location = New System.Drawing.Point(418, 13)
        Me.Label33.Name = "Label33"
        Me.Label33.Size = New System.Drawing.Size(296, 20)
        Me.Label33.TabIndex = 19
        Me.Label33.Text = "Segundos de datos para muestreo :"
        '
        'TrackBar1
        '
        Me.TrackBar1.Location = New System.Drawing.Point(414, 37)
        Me.TrackBar1.Maximum = 50
        Me.TrackBar1.Name = "TrackBar1"
        Me.TrackBar1.Size = New System.Drawing.Size(429, 45)
        Me.TrackBar1.TabIndex = 18
        '
        'GroupBox17
        '
        Me.GroupBox17.Controls.Add(Me.ComboBox3)
        Me.GroupBox17.Controls.Add(Me.Label38)
        Me.GroupBox17.Controls.Add(Me.TextBox19)
        Me.GroupBox17.Controls.Add(Me.Label23)
        Me.GroupBox17.Controls.Add(Me.TextBox18)
        Me.GroupBox17.Controls.Add(Me.Label22)
        Me.GroupBox17.Location = New System.Drawing.Point(34, 127)
        Me.GroupBox17.Name = "GroupBox17"
        Me.GroupBox17.Size = New System.Drawing.Size(348, 136)
        Me.GroupBox17.TabIndex = 14
        Me.GroupBox17.TabStop = False
        Me.GroupBox17.Text = "4° Línea de Ejes"
        '
        'ComboBox3
        '
        Me.ComboBox3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox3.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ComboBox3.FormattingEnabled = True
        Me.ComboBox3.Location = New System.Drawing.Point(91, 97)
        Me.ComboBox3.Name = "ComboBox3"
        Me.ComboBox3.Size = New System.Drawing.Size(230, 33)
        Me.ComboBox3.TabIndex = 17
        '
        'Label38
        '
        Me.Label38.AutoSize = True
        Me.Label38.Location = New System.Drawing.Point(19, 100)
        Me.Label38.Name = "Label38"
        Me.Label38.Size = New System.Drawing.Size(55, 20)
        Me.Label38.TabIndex = 16
        Me.Label38.Text = "Tarea"
        '
        'TextBox19
        '
        Me.TextBox19.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox19.Location = New System.Drawing.Point(234, 21)
        Me.TextBox19.Name = "TextBox19"
        Me.TextBox19.Size = New System.Drawing.Size(88, 31)
        Me.TextBox19.TabIndex = 15
        Me.TextBox19.Text = "0"
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Location = New System.Drawing.Point(19, 62)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(152, 20)
        Me.Label23.TabIndex = 14
        Me.Label23.Text = "Vueltas por Metro"
        '
        'TextBox18
        '
        Me.TextBox18.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox18.Location = New System.Drawing.Point(235, 59)
        Me.TextBox18.Name = "TextBox18"
        Me.TextBox18.Size = New System.Drawing.Size(88, 31)
        Me.TextBox18.TabIndex = 13
        Me.TextBox18.Text = "0"
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Location = New System.Drawing.Point(19, 27)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(146, 20)
        Me.Label22.TabIndex = 12
        Me.Label22.Text = "Pulsos por vuelta"
        '
        'TextBox17
        '
        Me.TextBox17.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox17.Location = New System.Drawing.Point(294, 86)
        Me.TextBox17.Name = "TextBox17"
        Me.TextBox17.Size = New System.Drawing.Size(88, 31)
        Me.TextBox17.TabIndex = 13
        Me.TextBox17.Text = "1800"
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Location = New System.Drawing.Point(30, 89)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(177, 20)
        Me.Label21.TabIndex = 12
        Me.Label21.Text = "Umbral de Detección"
        '
        'TextBox15
        '
        Me.TextBox15.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox15.Location = New System.Drawing.Point(294, 34)
        Me.TextBox15.Name = "TextBox15"
        Me.TextBox15.Size = New System.Drawing.Size(88, 31)
        Me.TextBox15.TabIndex = 9
        Me.TextBox15.Text = "0"
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Location = New System.Drawing.Point(30, 35)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(248, 20)
        Me.Label19.TabIndex = 8
        Me.Label19.Text = "Distancia entre Semillas (mm)"
        '
        'TabPage7
        '
        Me.TabPage7.BackColor = System.Drawing.SystemColors.Control
        Me.TabPage7.Controls.Add(Me.Button66)
        Me.TabPage7.Controls.Add(Me.Button67)
        Me.TabPage7.Controls.Add(Me.GroupBox21)
        Me.TabPage7.Location = New System.Drawing.Point(4, 43)
        Me.TabPage7.Name = "TabPage7"
        Me.TabPage7.Size = New System.Drawing.Size(1071, 685)
        Me.TabPage7.TabIndex = 2
        Me.TabPage7.Text = "Visualización"
        '
        'Button66
        '
        Me.Button66.Location = New System.Drawing.Point(711, 35)
        Me.Button66.Name = "Button66"
        Me.Button66.Size = New System.Drawing.Size(186, 94)
        Me.Button66.TabIndex = 26
        Me.Button66.Text = "Cancelar Modificaciones"
        Me.Button66.UseVisualStyleBackColor = True
        '
        'Button67
        '
        Me.Button67.Location = New System.Drawing.Point(710, 242)
        Me.Button67.Name = "Button67"
        Me.Button67.Size = New System.Drawing.Size(186, 94)
        Me.Button67.TabIndex = 25
        Me.Button67.Text = "Actualizar Visualizaciones"
        Me.Button67.UseVisualStyleBackColor = True
        '
        'GroupBox21
        '
        Me.GroupBox21.Controls.Add(Me.CheckBox33)
        Me.GroupBox21.Controls.Add(Me.CheckBox14)
        Me.GroupBox21.Controls.Add(Me.CheckBox13)
        Me.GroupBox21.Controls.Add(Me.GroupBox24)
        Me.GroupBox21.Controls.Add(Me.CheckBox47)
        Me.GroupBox21.Controls.Add(Me.CheckBox46)
        Me.GroupBox21.Controls.Add(Me.CheckBox45)
        Me.GroupBox21.Controls.Add(Me.CheckBox44)
        Me.GroupBox21.Controls.Add(Me.CheckBox43)
        Me.GroupBox21.Location = New System.Drawing.Point(18, 26)
        Me.GroupBox21.Name = "GroupBox21"
        Me.GroupBox21.Size = New System.Drawing.Size(487, 480)
        Me.GroupBox21.TabIndex = 0
        Me.GroupBox21.TabStop = False
        Me.GroupBox21.Text = "Visualización de Paneles"
        '
        'CheckBox33
        '
        Me.CheckBox33.AutoSize = True
        Me.CheckBox33.Location = New System.Drawing.Point(79, 430)
        Me.CheckBox33.Name = "CheckBox33"
        Me.CheckBox33.Size = New System.Drawing.Size(288, 24)
        Me.CheckBox33.TabIndex = 8
        Me.CheckBox33.Text = "Aplicar filtro inteligente de datos"
        Me.CheckBox33.UseVisualStyleBackColor = True
        '
        'CheckBox14
        '
        Me.CheckBox14.AutoSize = True
        Me.CheckBox14.Location = New System.Drawing.Point(24, 378)
        Me.CheckBox14.Name = "CheckBox14"
        Me.CheckBox14.Size = New System.Drawing.Size(118, 24)
        Me.CheckBox14.TabIndex = 7
        Me.CheckBox14.Text = "Ver Alertas"
        Me.CheckBox14.UseVisualStyleBackColor = True
        '
        'CheckBox13
        '
        Me.CheckBox13.AutoSize = True
        Me.CheckBox13.Location = New System.Drawing.Point(302, 378)
        Me.CheckBox13.Name = "CheckBox13"
        Me.CheckBox13.Size = New System.Drawing.Size(126, 24)
        Me.CheckBox13.TabIndex = 6
        Me.CheckBox13.Text = "Ver Alarmas"
        Me.CheckBox13.UseVisualStyleBackColor = True
        '
        'GroupBox24
        '
        Me.GroupBox24.Controls.Add(Me.RadioButton10)
        Me.GroupBox24.Controls.Add(Me.RadioButton9)
        Me.GroupBox24.Location = New System.Drawing.Point(23, 271)
        Me.GroupBox24.Name = "GroupBox24"
        Me.GroupBox24.Size = New System.Drawing.Size(404, 83)
        Me.GroupBox24.TabIndex = 5
        Me.GroupBox24.TabStop = False
        Me.GroupBox24.Text = "Tipo de Indicadores"
        '
        'RadioButton10
        '
        Me.RadioButton10.AutoSize = True
        Me.RadioButton10.Checked = True
        Me.RadioButton10.Location = New System.Drawing.Point(255, 36)
        Me.RadioButton10.Name = "RadioButton10"
        Me.RadioButton10.Size = New System.Drawing.Size(80, 24)
        Me.RadioButton10.TabIndex = 1
        Me.RadioButton10.TabStop = True
        Me.RadioButton10.Text = "Líneas"
        Me.RadioButton10.UseVisualStyleBackColor = True
        '
        'RadioButton9
        '
        Me.RadioButton9.AutoSize = True
        Me.RadioButton9.Location = New System.Drawing.Point(70, 36)
        Me.RadioButton9.Name = "RadioButton9"
        Me.RadioButton9.Size = New System.Drawing.Size(80, 24)
        Me.RadioButton9.TabIndex = 0
        Me.RadioButton9.Text = "Barras"
        Me.RadioButton9.UseVisualStyleBackColor = True
        '
        'CheckBox47
        '
        Me.CheckBox47.AutoSize = True
        Me.CheckBox47.Location = New System.Drawing.Point(23, 237)
        Me.CheckBox47.Name = "CheckBox47"
        Me.CheckBox47.Size = New System.Drawing.Size(280, 24)
        Me.CheckBox47.TabIndex = 4
        Me.CheckBox47.Text = "Visualizar Panel de Indicadores"
        Me.CheckBox47.UseVisualStyleBackColor = True
        '
        'CheckBox46
        '
        Me.CheckBox46.AutoSize = True
        Me.CheckBox46.Location = New System.Drawing.Point(23, 190)
        Me.CheckBox46.Name = "CheckBox46"
        Me.CheckBox46.Size = New System.Drawing.Size(411, 24)
        Me.CheckBox46.TabIndex = 3
        Me.CheckBox46.Text = "Visualizar Panel de Indice de Planteos Múltiples"
        Me.CheckBox46.UseVisualStyleBackColor = True
        '
        'CheckBox45
        '
        Me.CheckBox45.AutoSize = True
        Me.CheckBox45.Location = New System.Drawing.Point(23, 143)
        Me.CheckBox45.Name = "CheckBox45"
        Me.CheckBox45.Size = New System.Drawing.Size(404, 24)
        Me.CheckBox45.TabIndex = 2
        Me.CheckBox45.Text = "Visualizar Panel de Indice de Fallos de Planteo"
        Me.CheckBox45.UseVisualStyleBackColor = True
        '
        'CheckBox44
        '
        Me.CheckBox44.AutoSize = True
        Me.CheckBox44.Location = New System.Drawing.Point(23, 96)
        Me.CheckBox44.Name = "CheckBox44"
        Me.CheckBox44.Size = New System.Drawing.Size(421, 24)
        Me.CheckBox44.TabIndex = 1
        Me.CheckBox44.Text = "Visualizar Panel de Indice de Calidad de Siembra"
        Me.CheckBox44.UseVisualStyleBackColor = True
        '
        'CheckBox43
        '
        Me.CheckBox43.AutoSize = True
        Me.CheckBox43.Location = New System.Drawing.Point(23, 49)
        Me.CheckBox43.Name = "CheckBox43"
        Me.CheckBox43.Size = New System.Drawing.Size(335, 24)
        Me.CheckBox43.TabIndex = 0
        Me.CheckBox43.Text = "Visualizar Panel de Semillas por Metro"
        Me.CheckBox43.UseVisualStyleBackColor = True
        '
        'TabPage8
        '
        Me.TabPage8.BackColor = System.Drawing.SystemColors.Control
        Me.TabPage8.Controls.Add(Me.TextBox98)
        Me.TabPage8.Controls.Add(Me.Button116)
        Me.TabPage8.Controls.Add(Me.Label111)
        Me.TabPage8.Controls.Add(Me.Button117)
        Me.TabPage8.Controls.Add(Me.GroupBox25)
        Me.TabPage8.Controls.Add(Me.Button64)
        Me.TabPage8.Controls.Add(Me.Button65)
        Me.TabPage8.Controls.Add(Me.GroupBox22)
        Me.TabPage8.Location = New System.Drawing.Point(4, 43)
        Me.TabPage8.Name = "TabPage8"
        Me.TabPage8.Size = New System.Drawing.Size(1071, 685)
        Me.TabPage8.TabIndex = 3
        Me.TabPage8.Text = "Alarmas"
        '
        'TextBox98
        '
        Me.TextBox98.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox98.Location = New System.Drawing.Point(981, 409)
        Me.TextBox98.Name = "TextBox98"
        Me.TextBox98.Size = New System.Drawing.Size(73, 31)
        Me.TextBox98.TabIndex = 49
        Me.TextBox98.Text = "3.6"
        '
        'Button116
        '
        Me.Button116.BackColor = System.Drawing.Color.Green
        Me.Button116.Location = New System.Drawing.Point(747, 481)
        Me.Button116.Name = "Button116"
        Me.Button116.Size = New System.Drawing.Size(220, 65)
        Me.Button116.TabIndex = 48
        Me.Button116.Text = "Simular Clavado "
        Me.Button116.UseVisualStyleBackColor = False
        '
        'Label111
        '
        Me.Label111.AutoSize = True
        Me.Label111.Location = New System.Drawing.Point(977, 447)
        Me.Label111.Name = "Label111"
        Me.Label111.Size = New System.Drawing.Size(54, 20)
        Me.Label111.TabIndex = 50
        Me.Label111.Text = "Km/h."
        '
        'Button117
        '
        Me.Button117.BackColor = System.Drawing.Color.Green
        Me.Button117.Location = New System.Drawing.Point(747, 407)
        Me.Button117.Name = "Button117"
        Me.Button117.Size = New System.Drawing.Size(220, 65)
        Me.Button117.TabIndex = 47
        Me.Button117.Text = "Simular Velocidad "
        Me.Button117.UseVisualStyleBackColor = False
        '
        'GroupBox25
        '
        Me.GroupBox25.Controls.Add(Me.GroupBox28)
        Me.GroupBox25.Controls.Add(Me.GroupBox26)
        Me.GroupBox25.Controls.Add(Me.GroupBox27)
        Me.GroupBox25.Location = New System.Drawing.Point(747, 17)
        Me.GroupBox25.Name = "GroupBox25"
        Me.GroupBox25.Size = New System.Drawing.Size(307, 377)
        Me.GroupBox25.TabIndex = 25
        Me.GroupBox25.TabStop = False
        Me.GroupBox25.Text = "Alarmas sonoras"
        '
        'GroupBox28
        '
        Me.GroupBox28.Controls.Add(Me.Label46)
        Me.GroupBox28.Controls.Add(Me.Label45)
        Me.GroupBox28.Controls.Add(Me.Button77)
        Me.GroupBox28.Controls.Add(Me.Button78)
        Me.GroupBox28.Controls.Add(Me.Button14)
        Me.GroupBox28.Controls.Add(Me.Button15)
        Me.GroupBox28.Controls.Add(Me.CheckBox24)
        Me.GroupBox28.Controls.Add(Me.TextBox43)
        Me.GroupBox28.Controls.Add(Me.CheckBox23)
        Me.GroupBox28.Controls.Add(Me.TextBox16)
        Me.GroupBox28.Location = New System.Drawing.Point(12, 156)
        Me.GroupBox28.Name = "GroupBox28"
        Me.GroupBox28.Size = New System.Drawing.Size(284, 212)
        Me.GroupBox28.TabIndex = 3
        Me.GroupBox28.TabStop = False
        Me.GroupBox28.Text = "Velocidad"
        '
        'Label46
        '
        Me.Label46.AutoSize = True
        Me.Label46.Location = New System.Drawing.Point(129, 166)
        Me.Label46.Name = "Label46"
        Me.Label46.Size = New System.Drawing.Size(54, 20)
        Me.Label46.TabIndex = 54
        Me.Label46.Text = "Km/h."
        '
        'Label45
        '
        Me.Label45.AutoSize = True
        Me.Label45.Location = New System.Drawing.Point(129, 73)
        Me.Label45.Name = "Label45"
        Me.Label45.Size = New System.Drawing.Size(54, 20)
        Me.Label45.TabIndex = 53
        Me.Label45.Text = "Km/h."
        '
        'Button77
        '
        Me.Button77.Location = New System.Drawing.Point(216, 163)
        Me.Button77.Name = "Button77"
        Me.Button77.Size = New System.Drawing.Size(55, 32)
        Me.Button77.TabIndex = 52
        Me.Button77.Text = "-"
        Me.Button77.UseVisualStyleBackColor = True
        '
        'Button78
        '
        Me.Button78.Location = New System.Drawing.Point(216, 124)
        Me.Button78.Name = "Button78"
        Me.Button78.Size = New System.Drawing.Size(55, 32)
        Me.Button78.TabIndex = 51
        Me.Button78.Text = "+"
        Me.Button78.UseVisualStyleBackColor = True
        '
        'Button14
        '
        Me.Button14.Location = New System.Drawing.Point(216, 69)
        Me.Button14.Name = "Button14"
        Me.Button14.Size = New System.Drawing.Size(55, 32)
        Me.Button14.TabIndex = 50
        Me.Button14.Text = "-"
        Me.Button14.UseVisualStyleBackColor = True
        '
        'Button15
        '
        Me.Button15.Location = New System.Drawing.Point(216, 30)
        Me.Button15.Name = "Button15"
        Me.Button15.Size = New System.Drawing.Size(55, 32)
        Me.Button15.TabIndex = 49
        Me.Button15.Text = "+"
        Me.Button15.UseVisualStyleBackColor = True
        '
        'CheckBox24
        '
        Me.CheckBox24.AutoSize = True
        Me.CheckBox24.Location = New System.Drawing.Point(19, 129)
        Me.CheckBox24.Name = "CheckBox24"
        Me.CheckBox24.Size = New System.Drawing.Size(178, 24)
        Me.CheckBox24.TabIndex = 22
        Me.CheckBox24.Text = "Activada - Máxima:"
        Me.CheckBox24.UseVisualStyleBackColor = True
        '
        'TextBox43
        '
        Me.TextBox43.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox43.Location = New System.Drawing.Point(51, 163)
        Me.TextBox43.Name = "TextBox43"
        Me.TextBox43.Size = New System.Drawing.Size(70, 31)
        Me.TextBox43.TabIndex = 21
        Me.TextBox43.Text = "0"
        '
        'CheckBox23
        '
        Me.CheckBox23.AutoSize = True
        Me.CheckBox23.Location = New System.Drawing.Point(19, 33)
        Me.CheckBox23.Name = "CheckBox23"
        Me.CheckBox23.Size = New System.Drawing.Size(174, 24)
        Me.CheckBox23.TabIndex = 20
        Me.CheckBox23.Text = "Activada - Mínima:"
        Me.CheckBox23.UseVisualStyleBackColor = True
        '
        'TextBox16
        '
        Me.TextBox16.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox16.Location = New System.Drawing.Point(51, 72)
        Me.TextBox16.Name = "TextBox16"
        Me.TextBox16.Size = New System.Drawing.Size(70, 31)
        Me.TextBox16.TabIndex = 19
        Me.TextBox16.Text = "0"
        '
        'GroupBox26
        '
        Me.GroupBox26.Controls.Add(Me.RadioButton13)
        Me.GroupBox26.Controls.Add(Me.RadioButton14)
        Me.GroupBox26.Location = New System.Drawing.Point(7, 24)
        Me.GroupBox26.Name = "GroupBox26"
        Me.GroupBox26.Size = New System.Drawing.Size(145, 117)
        Me.GroupBox26.TabIndex = 2
        Me.GroupBox26.TabStop = False
        Me.GroupBox26.Text = "Beep"
        '
        'RadioButton13
        '
        Me.RadioButton13.AutoSize = True
        Me.RadioButton13.Location = New System.Drawing.Point(11, 73)
        Me.RadioButton13.Name = "RadioButton13"
        Me.RadioButton13.Size = New System.Drawing.Size(126, 24)
        Me.RadioButton13.TabIndex = 1
        Me.RadioButton13.TabStop = True
        Me.RadioButton13.Text = "Desactivado"
        Me.RadioButton13.UseVisualStyleBackColor = True
        '
        'RadioButton14
        '
        Me.RadioButton14.AutoSize = True
        Me.RadioButton14.Location = New System.Drawing.Point(11, 33)
        Me.RadioButton14.Name = "RadioButton14"
        Me.RadioButton14.Size = New System.Drawing.Size(96, 24)
        Me.RadioButton14.TabIndex = 0
        Me.RadioButton14.TabStop = True
        Me.RadioButton14.Text = "Activado"
        Me.RadioButton14.UseVisualStyleBackColor = True
        '
        'GroupBox27
        '
        Me.GroupBox27.Controls.Add(Me.RadioButton12)
        Me.GroupBox27.Controls.Add(Me.RadioButton11)
        Me.GroupBox27.Location = New System.Drawing.Point(155, 24)
        Me.GroupBox27.Name = "GroupBox27"
        Me.GroupBox27.Size = New System.Drawing.Size(145, 117)
        Me.GroupBox27.TabIndex = 1
        Me.GroupBox27.TabStop = False
        Me.GroupBox27.Text = "Voz"
        '
        'RadioButton12
        '
        Me.RadioButton12.AutoSize = True
        Me.RadioButton12.Location = New System.Drawing.Point(10, 73)
        Me.RadioButton12.Name = "RadioButton12"
        Me.RadioButton12.Size = New System.Drawing.Size(126, 24)
        Me.RadioButton12.TabIndex = 1
        Me.RadioButton12.TabStop = True
        Me.RadioButton12.Text = "Desactivada"
        Me.RadioButton12.UseVisualStyleBackColor = True
        '
        'RadioButton11
        '
        Me.RadioButton11.AutoSize = True
        Me.RadioButton11.Location = New System.Drawing.Point(10, 33)
        Me.RadioButton11.Name = "RadioButton11"
        Me.RadioButton11.Size = New System.Drawing.Size(96, 24)
        Me.RadioButton11.TabIndex = 0
        Me.RadioButton11.TabStop = True
        Me.RadioButton11.Text = "Activada"
        Me.RadioButton11.UseVisualStyleBackColor = True
        '
        'Button64
        '
        Me.Button64.Location = New System.Drawing.Point(749, 560)
        Me.Button64.Name = "Button64"
        Me.Button64.Size = New System.Drawing.Size(305, 53)
        Me.Button64.TabIndex = 24
        Me.Button64.Text = "Cancelar Modificaciones"
        Me.Button64.UseVisualStyleBackColor = True
        '
        'Button65
        '
        Me.Button65.Location = New System.Drawing.Point(749, 626)
        Me.Button65.Name = "Button65"
        Me.Button65.Size = New System.Drawing.Size(305, 49)
        Me.Button65.TabIndex = 23
        Me.Button65.Text = "Actualizar Alarmas"
        Me.Button65.UseVisualStyleBackColor = True
        '
        'GroupBox22
        '
        Me.GroupBox22.Controls.Add(Me.Button48)
        Me.GroupBox22.Controls.Add(Me.Button49)
        Me.GroupBox22.Controls.Add(Me.Button50)
        Me.GroupBox22.Controls.Add(Me.Button51)
        Me.GroupBox22.Controls.Add(Me.Button52)
        Me.GroupBox22.Controls.Add(Me.Button53)
        Me.GroupBox22.Controls.Add(Me.Button54)
        Me.GroupBox22.Controls.Add(Me.Button55)
        Me.GroupBox22.Controls.Add(Me.Button56)
        Me.GroupBox22.Controls.Add(Me.Button57)
        Me.GroupBox22.Controls.Add(Me.Button58)
        Me.GroupBox22.Controls.Add(Me.Button59)
        Me.GroupBox22.Controls.Add(Me.Button60)
        Me.GroupBox22.Controls.Add(Me.Button61)
        Me.GroupBox22.Controls.Add(Me.Button62)
        Me.GroupBox22.Controls.Add(Me.Button63)
        Me.GroupBox22.Controls.Add(Me.Button46)
        Me.GroupBox22.Controls.Add(Me.Button47)
        Me.GroupBox22.Controls.Add(Me.Button44)
        Me.GroupBox22.Controls.Add(Me.Button45)
        Me.GroupBox22.Controls.Add(Me.Button42)
        Me.GroupBox22.Controls.Add(Me.Button43)
        Me.GroupBox22.Controls.Add(Me.Button40)
        Me.GroupBox22.Controls.Add(Me.Button41)
        Me.GroupBox22.Controls.Add(Me.Button38)
        Me.GroupBox22.Controls.Add(Me.Button39)
        Me.GroupBox22.Controls.Add(Me.Button36)
        Me.GroupBox22.Controls.Add(Me.Button37)
        Me.GroupBox22.Controls.Add(Me.Button34)
        Me.GroupBox22.Controls.Add(Me.Button35)
        Me.GroupBox22.Controls.Add(Me.Button33)
        Me.GroupBox22.Controls.Add(Me.Button32)
        Me.GroupBox22.Controls.Add(Me.TextBox40)
        Me.GroupBox22.Controls.Add(Me.TextBox41)
        Me.GroupBox22.Controls.Add(Me.TextBox38)
        Me.GroupBox22.Controls.Add(Me.TextBox39)
        Me.GroupBox22.Controls.Add(Me.TextBox36)
        Me.GroupBox22.Controls.Add(Me.TextBox37)
        Me.GroupBox22.Controls.Add(Me.TextBox34)
        Me.GroupBox22.Controls.Add(Me.TextBox35)
        Me.GroupBox22.Controls.Add(Me.TextBox32)
        Me.GroupBox22.Controls.Add(Me.TextBox33)
        Me.GroupBox22.Controls.Add(Me.TextBox30)
        Me.GroupBox22.Controls.Add(Me.TextBox31)
        Me.GroupBox22.Controls.Add(Me.TextBox28)
        Me.GroupBox22.Controls.Add(Me.TextBox29)
        Me.GroupBox22.Controls.Add(Me.TextBox27)
        Me.GroupBox22.Controls.Add(Me.TextBox26)
        Me.GroupBox22.Controls.Add(Me.Label32)
        Me.GroupBox22.Controls.Add(Me.Label31)
        Me.GroupBox22.Controls.Add(Me.Label30)
        Me.GroupBox22.Controls.Add(Me.CheckBox55)
        Me.GroupBox22.Controls.Add(Me.CheckBox54)
        Me.GroupBox22.Controls.Add(Me.CheckBox53)
        Me.GroupBox22.Controls.Add(Me.CheckBox48)
        Me.GroupBox22.Controls.Add(Me.CheckBox49)
        Me.GroupBox22.Controls.Add(Me.CheckBox50)
        Me.GroupBox22.Controls.Add(Me.CheckBox51)
        Me.GroupBox22.Controls.Add(Me.CheckBox52)
        Me.GroupBox22.Location = New System.Drawing.Point(31, 17)
        Me.GroupBox22.Name = "GroupBox22"
        Me.GroupBox22.Size = New System.Drawing.Size(702, 659)
        Me.GroupBox22.TabIndex = 1
        Me.GroupBox22.TabStop = False
        Me.GroupBox22.Text = "Habilitación de Alarmas"
        '
        'Button48
        '
        Me.Button48.Location = New System.Drawing.Point(623, 617)
        Me.Button48.Name = "Button48"
        Me.Button48.Size = New System.Drawing.Size(55, 32)
        Me.Button48.TabIndex = 58
        Me.Button48.Text = "-"
        Me.Button48.UseVisualStyleBackColor = True
        '
        'Button49
        '
        Me.Button49.Location = New System.Drawing.Point(623, 578)
        Me.Button49.Name = "Button49"
        Me.Button49.Size = New System.Drawing.Size(55, 32)
        Me.Button49.TabIndex = 57
        Me.Button49.Text = "+"
        Me.Button49.UseVisualStyleBackColor = True
        '
        'Button50
        '
        Me.Button50.Location = New System.Drawing.Point(623, 540)
        Me.Button50.Name = "Button50"
        Me.Button50.Size = New System.Drawing.Size(55, 32)
        Me.Button50.TabIndex = 56
        Me.Button50.Text = "-"
        Me.Button50.UseVisualStyleBackColor = True
        '
        'Button51
        '
        Me.Button51.Location = New System.Drawing.Point(623, 501)
        Me.Button51.Name = "Button51"
        Me.Button51.Size = New System.Drawing.Size(55, 32)
        Me.Button51.TabIndex = 55
        Me.Button51.Text = "+"
        Me.Button51.UseVisualStyleBackColor = True
        '
        'Button52
        '
        Me.Button52.Location = New System.Drawing.Point(623, 462)
        Me.Button52.Name = "Button52"
        Me.Button52.Size = New System.Drawing.Size(55, 32)
        Me.Button52.TabIndex = 54
        Me.Button52.Text = "-"
        Me.Button52.UseVisualStyleBackColor = True
        '
        'Button53
        '
        Me.Button53.Location = New System.Drawing.Point(623, 423)
        Me.Button53.Name = "Button53"
        Me.Button53.Size = New System.Drawing.Size(55, 32)
        Me.Button53.TabIndex = 53
        Me.Button53.Text = "+"
        Me.Button53.UseVisualStyleBackColor = True
        '
        'Button54
        '
        Me.Button54.Location = New System.Drawing.Point(623, 384)
        Me.Button54.Name = "Button54"
        Me.Button54.Size = New System.Drawing.Size(55, 32)
        Me.Button54.TabIndex = 52
        Me.Button54.Text = "-"
        Me.Button54.UseVisualStyleBackColor = True
        '
        'Button55
        '
        Me.Button55.Location = New System.Drawing.Point(623, 345)
        Me.Button55.Name = "Button55"
        Me.Button55.Size = New System.Drawing.Size(55, 32)
        Me.Button55.TabIndex = 51
        Me.Button55.Text = "+"
        Me.Button55.UseVisualStyleBackColor = True
        '
        'Button56
        '
        Me.Button56.Location = New System.Drawing.Point(623, 306)
        Me.Button56.Name = "Button56"
        Me.Button56.Size = New System.Drawing.Size(55, 32)
        Me.Button56.TabIndex = 50
        Me.Button56.Text = "-"
        Me.Button56.UseVisualStyleBackColor = True
        '
        'Button57
        '
        Me.Button57.Location = New System.Drawing.Point(623, 267)
        Me.Button57.Name = "Button57"
        Me.Button57.Size = New System.Drawing.Size(55, 32)
        Me.Button57.TabIndex = 49
        Me.Button57.Text = "+"
        Me.Button57.UseVisualStyleBackColor = True
        '
        'Button58
        '
        Me.Button58.Location = New System.Drawing.Point(623, 228)
        Me.Button58.Name = "Button58"
        Me.Button58.Size = New System.Drawing.Size(55, 32)
        Me.Button58.TabIndex = 48
        Me.Button58.Text = "-"
        Me.Button58.UseVisualStyleBackColor = True
        '
        'Button59
        '
        Me.Button59.Location = New System.Drawing.Point(623, 189)
        Me.Button59.Name = "Button59"
        Me.Button59.Size = New System.Drawing.Size(55, 32)
        Me.Button59.TabIndex = 47
        Me.Button59.Text = "+"
        Me.Button59.UseVisualStyleBackColor = True
        '
        'Button60
        '
        Me.Button60.Location = New System.Drawing.Point(623, 150)
        Me.Button60.Name = "Button60"
        Me.Button60.Size = New System.Drawing.Size(55, 32)
        Me.Button60.TabIndex = 46
        Me.Button60.Text = "-"
        Me.Button60.UseVisualStyleBackColor = True
        '
        'Button61
        '
        Me.Button61.Location = New System.Drawing.Point(623, 111)
        Me.Button61.Name = "Button61"
        Me.Button61.Size = New System.Drawing.Size(55, 32)
        Me.Button61.TabIndex = 45
        Me.Button61.Text = "+"
        Me.Button61.UseVisualStyleBackColor = True
        '
        'Button62
        '
        Me.Button62.Location = New System.Drawing.Point(623, 72)
        Me.Button62.Name = "Button62"
        Me.Button62.Size = New System.Drawing.Size(55, 32)
        Me.Button62.TabIndex = 44
        Me.Button62.Text = "-"
        Me.Button62.UseVisualStyleBackColor = True
        '
        'Button63
        '
        Me.Button63.Location = New System.Drawing.Point(623, 33)
        Me.Button63.Name = "Button63"
        Me.Button63.Size = New System.Drawing.Size(55, 32)
        Me.Button63.TabIndex = 43
        Me.Button63.Text = "+"
        Me.Button63.UseVisualStyleBackColor = True
        '
        'Button46
        '
        Me.Button46.Location = New System.Drawing.Point(445, 617)
        Me.Button46.Name = "Button46"
        Me.Button46.Size = New System.Drawing.Size(55, 32)
        Me.Button46.TabIndex = 42
        Me.Button46.Text = "-"
        Me.Button46.UseVisualStyleBackColor = True
        '
        'Button47
        '
        Me.Button47.Location = New System.Drawing.Point(445, 578)
        Me.Button47.Name = "Button47"
        Me.Button47.Size = New System.Drawing.Size(55, 32)
        Me.Button47.TabIndex = 41
        Me.Button47.Text = "+"
        Me.Button47.UseVisualStyleBackColor = True
        '
        'Button44
        '
        Me.Button44.Location = New System.Drawing.Point(445, 540)
        Me.Button44.Name = "Button44"
        Me.Button44.Size = New System.Drawing.Size(55, 32)
        Me.Button44.TabIndex = 40
        Me.Button44.Text = "-"
        Me.Button44.UseVisualStyleBackColor = True
        '
        'Button45
        '
        Me.Button45.Location = New System.Drawing.Point(445, 501)
        Me.Button45.Name = "Button45"
        Me.Button45.Size = New System.Drawing.Size(55, 32)
        Me.Button45.TabIndex = 39
        Me.Button45.Text = "+"
        Me.Button45.UseVisualStyleBackColor = True
        '
        'Button42
        '
        Me.Button42.Location = New System.Drawing.Point(445, 462)
        Me.Button42.Name = "Button42"
        Me.Button42.Size = New System.Drawing.Size(55, 32)
        Me.Button42.TabIndex = 38
        Me.Button42.Text = "-"
        Me.Button42.UseVisualStyleBackColor = True
        '
        'Button43
        '
        Me.Button43.Location = New System.Drawing.Point(445, 423)
        Me.Button43.Name = "Button43"
        Me.Button43.Size = New System.Drawing.Size(55, 32)
        Me.Button43.TabIndex = 37
        Me.Button43.Text = "+"
        Me.Button43.UseVisualStyleBackColor = True
        '
        'Button40
        '
        Me.Button40.Location = New System.Drawing.Point(445, 384)
        Me.Button40.Name = "Button40"
        Me.Button40.Size = New System.Drawing.Size(55, 32)
        Me.Button40.TabIndex = 36
        Me.Button40.Text = "-"
        Me.Button40.UseVisualStyleBackColor = True
        '
        'Button41
        '
        Me.Button41.Location = New System.Drawing.Point(445, 345)
        Me.Button41.Name = "Button41"
        Me.Button41.Size = New System.Drawing.Size(55, 32)
        Me.Button41.TabIndex = 35
        Me.Button41.Text = "+"
        Me.Button41.UseVisualStyleBackColor = True
        '
        'Button38
        '
        Me.Button38.Location = New System.Drawing.Point(445, 306)
        Me.Button38.Name = "Button38"
        Me.Button38.Size = New System.Drawing.Size(55, 32)
        Me.Button38.TabIndex = 34
        Me.Button38.Text = "-"
        Me.Button38.UseVisualStyleBackColor = True
        '
        'Button39
        '
        Me.Button39.Location = New System.Drawing.Point(445, 267)
        Me.Button39.Name = "Button39"
        Me.Button39.Size = New System.Drawing.Size(55, 32)
        Me.Button39.TabIndex = 33
        Me.Button39.Text = "+"
        Me.Button39.UseVisualStyleBackColor = True
        '
        'Button36
        '
        Me.Button36.Location = New System.Drawing.Point(445, 228)
        Me.Button36.Name = "Button36"
        Me.Button36.Size = New System.Drawing.Size(55, 32)
        Me.Button36.TabIndex = 32
        Me.Button36.Text = "-"
        Me.Button36.UseVisualStyleBackColor = True
        '
        'Button37
        '
        Me.Button37.Location = New System.Drawing.Point(445, 189)
        Me.Button37.Name = "Button37"
        Me.Button37.Size = New System.Drawing.Size(55, 32)
        Me.Button37.TabIndex = 31
        Me.Button37.Text = "+"
        Me.Button37.UseVisualStyleBackColor = True
        '
        'Button34
        '
        Me.Button34.Location = New System.Drawing.Point(445, 150)
        Me.Button34.Name = "Button34"
        Me.Button34.Size = New System.Drawing.Size(55, 32)
        Me.Button34.TabIndex = 30
        Me.Button34.Text = "-"
        Me.Button34.UseVisualStyleBackColor = True
        '
        'Button35
        '
        Me.Button35.Location = New System.Drawing.Point(445, 111)
        Me.Button35.Name = "Button35"
        Me.Button35.Size = New System.Drawing.Size(55, 32)
        Me.Button35.TabIndex = 29
        Me.Button35.Text = "+"
        Me.Button35.UseVisualStyleBackColor = True
        '
        'Button33
        '
        Me.Button33.Location = New System.Drawing.Point(445, 72)
        Me.Button33.Name = "Button33"
        Me.Button33.Size = New System.Drawing.Size(55, 32)
        Me.Button33.TabIndex = 28
        Me.Button33.Text = "-"
        Me.Button33.UseVisualStyleBackColor = True
        '
        'Button32
        '
        Me.Button32.Location = New System.Drawing.Point(445, 33)
        Me.Button32.Name = "Button32"
        Me.Button32.Size = New System.Drawing.Size(55, 32)
        Me.Button32.TabIndex = 27
        Me.Button32.Text = "+"
        Me.Button32.UseVisualStyleBackColor = True
        '
        'TextBox40
        '
        Me.TextBox40.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox40.Location = New System.Drawing.Point(529, 602)
        Me.TextBox40.Name = "TextBox40"
        Me.TextBox40.ReadOnly = True
        Me.TextBox40.Size = New System.Drawing.Size(88, 31)
        Me.TextBox40.TabIndex = 26
        Me.TextBox40.Text = "0"
        '
        'TextBox41
        '
        Me.TextBox41.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox41.Location = New System.Drawing.Point(351, 602)
        Me.TextBox41.Name = "TextBox41"
        Me.TextBox41.ReadOnly = True
        Me.TextBox41.Size = New System.Drawing.Size(88, 31)
        Me.TextBox41.TabIndex = 25
        Me.TextBox41.Text = "0"
        '
        'TextBox38
        '
        Me.TextBox38.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox38.Location = New System.Drawing.Point(529, 525)
        Me.TextBox38.Name = "TextBox38"
        Me.TextBox38.ReadOnly = True
        Me.TextBox38.Size = New System.Drawing.Size(88, 31)
        Me.TextBox38.TabIndex = 24
        Me.TextBox38.Text = "0"
        '
        'TextBox39
        '
        Me.TextBox39.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox39.Location = New System.Drawing.Point(351, 525)
        Me.TextBox39.Name = "TextBox39"
        Me.TextBox39.ReadOnly = True
        Me.TextBox39.Size = New System.Drawing.Size(88, 31)
        Me.TextBox39.TabIndex = 23
        Me.TextBox39.Text = "0"
        '
        'TextBox36
        '
        Me.TextBox36.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox36.Location = New System.Drawing.Point(529, 446)
        Me.TextBox36.Name = "TextBox36"
        Me.TextBox36.ReadOnly = True
        Me.TextBox36.Size = New System.Drawing.Size(88, 31)
        Me.TextBox36.TabIndex = 22
        Me.TextBox36.Text = "0"
        '
        'TextBox37
        '
        Me.TextBox37.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox37.Location = New System.Drawing.Point(351, 446)
        Me.TextBox37.Name = "TextBox37"
        Me.TextBox37.ReadOnly = True
        Me.TextBox37.Size = New System.Drawing.Size(88, 31)
        Me.TextBox37.TabIndex = 21
        Me.TextBox37.Text = "0"
        '
        'TextBox34
        '
        Me.TextBox34.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox34.Location = New System.Drawing.Point(529, 369)
        Me.TextBox34.Name = "TextBox34"
        Me.TextBox34.ReadOnly = True
        Me.TextBox34.Size = New System.Drawing.Size(88, 31)
        Me.TextBox34.TabIndex = 20
        Me.TextBox34.Text = "0"
        '
        'TextBox35
        '
        Me.TextBox35.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox35.Location = New System.Drawing.Point(351, 369)
        Me.TextBox35.Name = "TextBox35"
        Me.TextBox35.ReadOnly = True
        Me.TextBox35.Size = New System.Drawing.Size(88, 31)
        Me.TextBox35.TabIndex = 19
        Me.TextBox35.Text = "0"
        '
        'TextBox32
        '
        Me.TextBox32.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox32.Location = New System.Drawing.Point(529, 289)
        Me.TextBox32.Name = "TextBox32"
        Me.TextBox32.ReadOnly = True
        Me.TextBox32.Size = New System.Drawing.Size(88, 31)
        Me.TextBox32.TabIndex = 18
        Me.TextBox32.Text = "0"
        '
        'TextBox33
        '
        Me.TextBox33.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox33.Location = New System.Drawing.Point(351, 289)
        Me.TextBox33.Name = "TextBox33"
        Me.TextBox33.ReadOnly = True
        Me.TextBox33.Size = New System.Drawing.Size(88, 31)
        Me.TextBox33.TabIndex = 17
        Me.TextBox33.Text = "0"
        '
        'TextBox30
        '
        Me.TextBox30.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox30.Location = New System.Drawing.Point(529, 211)
        Me.TextBox30.Name = "TextBox30"
        Me.TextBox30.ReadOnly = True
        Me.TextBox30.Size = New System.Drawing.Size(88, 31)
        Me.TextBox30.TabIndex = 16
        Me.TextBox30.Text = "0"
        '
        'TextBox31
        '
        Me.TextBox31.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox31.Location = New System.Drawing.Point(351, 211)
        Me.TextBox31.Name = "TextBox31"
        Me.TextBox31.ReadOnly = True
        Me.TextBox31.Size = New System.Drawing.Size(88, 31)
        Me.TextBox31.TabIndex = 15
        Me.TextBox31.Text = "0"
        '
        'TextBox28
        '
        Me.TextBox28.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox28.Location = New System.Drawing.Point(529, 134)
        Me.TextBox28.Name = "TextBox28"
        Me.TextBox28.ReadOnly = True
        Me.TextBox28.Size = New System.Drawing.Size(88, 31)
        Me.TextBox28.TabIndex = 14
        Me.TextBox28.Text = "0"
        '
        'TextBox29
        '
        Me.TextBox29.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox29.Location = New System.Drawing.Point(351, 134)
        Me.TextBox29.Name = "TextBox29"
        Me.TextBox29.ReadOnly = True
        Me.TextBox29.Size = New System.Drawing.Size(88, 31)
        Me.TextBox29.TabIndex = 13
        Me.TextBox29.Text = "0"
        '
        'TextBox27
        '
        Me.TextBox27.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox27.Location = New System.Drawing.Point(529, 55)
        Me.TextBox27.Name = "TextBox27"
        Me.TextBox27.ReadOnly = True
        Me.TextBox27.Size = New System.Drawing.Size(88, 31)
        Me.TextBox27.TabIndex = 12
        Me.TextBox27.Text = "0"
        '
        'TextBox26
        '
        Me.TextBox26.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox26.Location = New System.Drawing.Point(351, 55)
        Me.TextBox26.Name = "TextBox26"
        Me.TextBox26.ReadOnly = True
        Me.TextBox26.Size = New System.Drawing.Size(88, 31)
        Me.TextBox26.TabIndex = 11
        Me.TextBox26.Text = "0"
        '
        'Label32
        '
        Me.Label32.AutoSize = True
        Me.Label32.Location = New System.Drawing.Point(513, 11)
        Me.Label32.Name = "Label32"
        Me.Label32.Size = New System.Drawing.Size(110, 20)
        Me.Label32.TabIndex = 10
        Me.Label32.Text = "% de Alarma"
        '
        'Label31
        '
        Me.Label31.AutoSize = True
        Me.Label31.Location = New System.Drawing.Point(341, 11)
        Me.Label31.Name = "Label31"
        Me.Label31.Size = New System.Drawing.Size(102, 20)
        Me.Label31.TabIndex = 9
        Me.Label31.Text = "% de Alerta"
        '
        'Label30
        '
        Me.Label30.AutoSize = True
        Me.Label30.Location = New System.Drawing.Point(21, 22)
        Me.Label30.Name = "Label30"
        Me.Label30.Size = New System.Drawing.Size(45, 20)
        Me.Label30.TabIndex = 8
        Me.Label30.Text = "Item"
        '
        'CheckBox55
        '
        Me.CheckBox55.AutoSize = True
        Me.CheckBox55.Location = New System.Drawing.Point(28, 604)
        Me.CheckBox55.Name = "CheckBox55"
        Me.CheckBox55.Size = New System.Drawing.Size(161, 24)
        Me.CheckBox55.TabIndex = 7
        Me.CheckBox55.Text = "1° Hilera de Ejes"
        Me.CheckBox55.UseVisualStyleBackColor = True
        '
        'CheckBox54
        '
        Me.CheckBox54.AutoSize = True
        Me.CheckBox54.Location = New System.Drawing.Point(28, 527)
        Me.CheckBox54.Name = "CheckBox54"
        Me.CheckBox54.Size = New System.Drawing.Size(161, 24)
        Me.CheckBox54.TabIndex = 6
        Me.CheckBox54.Text = "2° Hilera de Ejes"
        Me.CheckBox54.UseVisualStyleBackColor = True
        '
        'CheckBox53
        '
        Me.CheckBox53.AutoSize = True
        Me.CheckBox53.Location = New System.Drawing.Point(28, 448)
        Me.CheckBox53.Name = "CheckBox53"
        Me.CheckBox53.Size = New System.Drawing.Size(161, 24)
        Me.CheckBox53.TabIndex = 5
        Me.CheckBox53.Text = "3° Hilera de Ejes"
        Me.CheckBox53.UseVisualStyleBackColor = True
        '
        'CheckBox48
        '
        Me.CheckBox48.AutoSize = True
        Me.CheckBox48.Location = New System.Drawing.Point(28, 368)
        Me.CheckBox48.Name = "CheckBox48"
        Me.CheckBox48.Size = New System.Drawing.Size(161, 24)
        Me.CheckBox48.TabIndex = 4
        Me.CheckBox48.Text = "4° Hilera de Ejes"
        Me.CheckBox48.UseVisualStyleBackColor = True
        '
        'CheckBox49
        '
        Me.CheckBox49.AutoSize = True
        Me.CheckBox49.Location = New System.Drawing.Point(28, 291)
        Me.CheckBox49.Name = "CheckBox49"
        Me.CheckBox49.Size = New System.Drawing.Size(253, 24)
        Me.CheckBox49.TabIndex = 3
        Me.CheckBox49.Text = "Indice de Planteos Múltiples"
        Me.CheckBox49.UseVisualStyleBackColor = True
        '
        'CheckBox50
        '
        Me.CheckBox50.AutoSize = True
        Me.CheckBox50.Location = New System.Drawing.Point(28, 213)
        Me.CheckBox50.Name = "CheckBox50"
        Me.CheckBox50.Size = New System.Drawing.Size(255, 24)
        Me.CheckBox50.TabIndex = 2
        Me.CheckBox50.Text = "Indice de Fallos de Planteos"
        Me.CheckBox50.UseVisualStyleBackColor = True
        '
        'CheckBox51
        '
        Me.CheckBox51.AutoSize = True
        Me.CheckBox51.Location = New System.Drawing.Point(28, 136)
        Me.CheckBox51.Name = "CheckBox51"
        Me.CheckBox51.Size = New System.Drawing.Size(263, 24)
        Me.CheckBox51.TabIndex = 1
        Me.CheckBox51.Text = "Indice de Calidad de Siembra"
        Me.CheckBox51.UseVisualStyleBackColor = True
        '
        'CheckBox52
        '
        Me.CheckBox52.AutoSize = True
        Me.CheckBox52.Location = New System.Drawing.Point(28, 60)
        Me.CheckBox52.Name = "CheckBox52"
        Me.CheckBox52.Size = New System.Drawing.Size(177, 24)
        Me.CheckBox52.TabIndex = 0
        Me.CheckBox52.Text = "Semillas por Metro"
        Me.CheckBox52.UseVisualStyleBackColor = True
        '
        'TabPage9
        '
        Me.TabPage9.BackColor = System.Drawing.SystemColors.Control
        Me.TabPage9.Controls.Add(Me.GroupBox23)
        Me.TabPage9.Location = New System.Drawing.Point(4, 43)
        Me.TabPage9.Name = "TabPage9"
        Me.TabPage9.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage9.Size = New System.Drawing.Size(1071, 685)
        Me.TabPage9.TabIndex = 4
        Me.TabPage9.Text = "Conexión Máquina"
        '
        'GroupBox23
        '
        Me.GroupBox23.Controls.Add(Me.Button74)
        Me.GroupBox23.Controls.Add(Me.CheckBox11)
        Me.GroupBox23.Controls.Add(Me.Button73)
        Me.GroupBox23.Controls.Add(Me.Label18)
        Me.GroupBox23.Controls.Add(Me.ComboBox7)
        Me.GroupBox23.Controls.Add(Me.Label20)
        Me.GroupBox23.Controls.Add(Me.ComboBox8)
        Me.GroupBox23.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox23.Location = New System.Drawing.Point(27, 29)
        Me.GroupBox23.Name = "GroupBox23"
        Me.GroupBox23.Size = New System.Drawing.Size(421, 371)
        Me.GroupBox23.TabIndex = 98
        Me.GroupBox23.TabStop = False
        Me.GroupBox23.Text = "Configuración de la conección con la sembradora"
        '
        'Button74
        '
        Me.Button74.Location = New System.Drawing.Point(27, 286)
        Me.Button74.Name = "Button74"
        Me.Button74.Size = New System.Drawing.Size(367, 64)
        Me.Button74.TabIndex = 6
        Me.Button74.Text = "Guardar Configuración"
        Me.Button74.UseVisualStyleBackColor = True
        '
        'CheckBox11
        '
        Me.CheckBox11.AutoSize = True
        Me.CheckBox11.Location = New System.Drawing.Point(28, 157)
        Me.CheckBox11.Name = "CheckBox11"
        Me.CheckBox11.Size = New System.Drawing.Size(310, 24)
        Me.CheckBox11.TabIndex = 5
        Me.CheckBox11.Text = "Conectar automáticamente al inicio"
        Me.CheckBox11.UseVisualStyleBackColor = True
        '
        'Button73
        '
        Me.Button73.Location = New System.Drawing.Point(27, 200)
        Me.Button73.Name = "Button73"
        Me.Button73.Size = New System.Drawing.Size(367, 64)
        Me.Button73.TabIndex = 4
        Me.Button73.Text = "Conectar Sembradora"
        Me.Button73.UseVisualStyleBackColor = True
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(25, 101)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(88, 20)
        Me.Label18.TabIndex = 3
        Me.Label18.Text = "Velocidad"
        '
        'ComboBox7
        '
        Me.ComboBox7.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ComboBox7.FormattingEnabled = True
        Me.ComboBox7.Location = New System.Drawing.Point(239, 93)
        Me.ComboBox7.Name = "ComboBox7"
        Me.ComboBox7.Size = New System.Drawing.Size(156, 45)
        Me.ComboBox7.TabIndex = 2
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Location = New System.Drawing.Point(24, 41)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(108, 20)
        Me.Label20.TabIndex = 1
        Me.Label20.Text = "Puerto Com."
        '
        'ComboBox8
        '
        Me.ComboBox8.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ComboBox8.FormattingEnabled = True
        Me.ComboBox8.Location = New System.Drawing.Point(238, 33)
        Me.ComboBox8.Name = "ComboBox8"
        Me.ComboBox8.Size = New System.Drawing.Size(156, 45)
        Me.ComboBox8.TabIndex = 0
        '
        'GroupBox57
        '
        Me.GroupBox57.Controls.Add(Me.GroupBox58)
        Me.GroupBox57.Controls.Add(Me.Button110)
        Me.GroupBox57.Controls.Add(Me.Button91)
        Me.GroupBox57.Controls.Add(Me.CheckBox105)
        Me.GroupBox57.Controls.Add(Me.Button106)
        Me.GroupBox57.Controls.Add(Me.Label100)
        Me.GroupBox57.Controls.Add(Me.ComboBox20)
        Me.GroupBox57.Controls.Add(Me.Label101)
        Me.GroupBox57.Controls.Add(Me.ComboBox21)
        Me.GroupBox57.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox57.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox57.Name = "GroupBox57"
        Me.GroupBox57.Size = New System.Drawing.Size(842, 443)
        Me.GroupBox57.TabIndex = 111
        Me.GroupBox57.TabStop = False
        Me.GroupBox57.Text = "Autopiloto"
        Me.GroupBox57.Visible = False
        '
        'GroupBox58
        '
        Me.GroupBox58.Controls.Add(Me.ComboBox22)
        Me.GroupBox58.Controls.Add(Me.Button109)
        Me.GroupBox58.Controls.Add(Me.Button107)
        Me.GroupBox58.Controls.Add(Me.Label106)
        Me.GroupBox58.Controls.Add(Me.TextBox95)
        Me.GroupBox58.Controls.Add(Me.Label105)
        Me.GroupBox58.Controls.Add(Me.TextBox94)
        Me.GroupBox58.Controls.Add(Me.Label104)
        Me.GroupBox58.Controls.Add(Me.TextBox93)
        Me.GroupBox58.Controls.Add(Me.Label103)
        Me.GroupBox58.Controls.Add(Me.TextBox92)
        Me.GroupBox58.Controls.Add(Me.Label102)
        Me.GroupBox58.Location = New System.Drawing.Point(12, 24)
        Me.GroupBox58.Name = "GroupBox58"
        Me.GroupBox58.Size = New System.Drawing.Size(809, 406)
        Me.GroupBox58.TabIndex = 8
        Me.GroupBox58.TabStop = False
        Me.GroupBox58.Text = "Parámetros"
        Me.GroupBox58.Visible = False
        '
        'ComboBox22
        '
        Me.ComboBox22.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ComboBox22.FormattingEnabled = True
        Me.ComboBox22.Location = New System.Drawing.Point(321, 27)
        Me.ComboBox22.Name = "ComboBox22"
        Me.ComboBox22.Size = New System.Drawing.Size(84, 33)
        Me.ComboBox22.TabIndex = 118
        '
        'Button109
        '
        Me.Button109.Location = New System.Drawing.Point(462, 312)
        Me.Button109.Name = "Button109"
        Me.Button109.Size = New System.Drawing.Size(319, 64)
        Me.Button109.TabIndex = 117
        Me.Button109.Text = "Guardar Parametros"
        Me.Button109.UseVisualStyleBackColor = True
        '
        'Button107
        '
        Me.Button107.Location = New System.Drawing.Point(22, 312)
        Me.Button107.Name = "Button107"
        Me.Button107.Size = New System.Drawing.Size(319, 64)
        Me.Button107.TabIndex = 116
        Me.Button107.Text = "Cancelar Cambios"
        Me.Button107.UseVisualStyleBackColor = True
        '
        'Label106
        '
        Me.Label106.AutoSize = True
        Me.Label106.Location = New System.Drawing.Point(6, 210)
        Me.Label106.Name = "Label106"
        Me.Label106.Size = New System.Drawing.Size(296, 20)
        Me.Label106.TabIndex = 115
        Me.Label106.Text = "Distancia Eje Trasero Eje Delantero"
        '
        'TextBox95
        '
        Me.TextBox95.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox95.Location = New System.Drawing.Point(321, 202)
        Me.TextBox95.Name = "TextBox95"
        Me.TextBox95.Size = New System.Drawing.Size(84, 31)
        Me.TextBox95.TabIndex = 114
        Me.TextBox95.Text = "0"
        '
        'Label105
        '
        Me.Label105.AutoSize = True
        Me.Label105.Location = New System.Drawing.Point(6, 167)
        Me.Label105.Name = "Label105"
        Me.Label105.Size = New System.Drawing.Size(166, 20)
        Me.Label105.TabIndex = 113
        Me.Label105.Text = "Vueltas del Volante"
        '
        'TextBox94
        '
        Me.TextBox94.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox94.Location = New System.Drawing.Point(321, 159)
        Me.TextBox94.Name = "TextBox94"
        Me.TextBox94.Size = New System.Drawing.Size(84, 31)
        Me.TextBox94.TabIndex = 112
        Me.TextBox94.Text = "0"
        '
        'Label104
        '
        Me.Label104.AutoSize = True
        Me.Label104.Location = New System.Drawing.Point(6, 123)
        Me.Label104.Name = "Label104"
        Me.Label104.Size = New System.Drawing.Size(256, 20)
        Me.Label104.TabIndex = 111
        Me.Label104.Text = "Grados de Giro de la Dirección"
        '
        'TextBox93
        '
        Me.TextBox93.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox93.Location = New System.Drawing.Point(321, 115)
        Me.TextBox93.Name = "TextBox93"
        Me.TextBox93.Size = New System.Drawing.Size(84, 31)
        Me.TextBox93.TabIndex = 110
        Me.TextBox93.Text = "0"
        '
        'Label103
        '
        Me.Label103.AutoSize = True
        Me.Label103.Location = New System.Drawing.Point(6, 80)
        Me.Label103.Name = "Label103"
        Me.Label103.Size = New System.Drawing.Size(100, 20)
        Me.Label103.TabIndex = 109
        Me.Label103.Text = "Z del motor"
        '
        'TextBox92
        '
        Me.TextBox92.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox92.Location = New System.Drawing.Point(321, 72)
        Me.TextBox92.Name = "TextBox92"
        Me.TextBox92.Size = New System.Drawing.Size(84, 31)
        Me.TextBox92.TabIndex = 108
        Me.TextBox92.Text = "0"
        '
        'Label102
        '
        Me.Label102.AutoSize = True
        Me.Label102.Location = New System.Drawing.Point(6, 36)
        Me.Label102.Name = "Label102"
        Me.Label102.Size = New System.Drawing.Size(226, 20)
        Me.Label102.TabIndex = 107
        Me.Label102.Text = "Pulsos por vuelta del motor"
        '
        'Button110
        '
        Me.Button110.Location = New System.Drawing.Point(20, 361)
        Me.Button110.Name = "Button110"
        Me.Button110.Size = New System.Drawing.Size(319, 64)
        Me.Button110.TabIndex = 9
        Me.Button110.Text = "Configurar Parametros"
        Me.Button110.UseVisualStyleBackColor = True
        '
        'Button91
        '
        Me.Button91.Location = New System.Drawing.Point(19, 278)
        Me.Button91.Name = "Button91"
        Me.Button91.Size = New System.Drawing.Size(319, 64)
        Me.Button91.TabIndex = 7
        Me.Button91.Text = "Guardar Configuración"
        Me.Button91.UseVisualStyleBackColor = True
        '
        'CheckBox105
        '
        Me.CheckBox105.AutoSize = True
        Me.CheckBox105.Location = New System.Drawing.Point(19, 153)
        Me.CheckBox105.Name = "CheckBox105"
        Me.CheckBox105.Size = New System.Drawing.Size(310, 24)
        Me.CheckBox105.TabIndex = 6
        Me.CheckBox105.Text = "Conectar automáticamente al inicio"
        Me.CheckBox105.UseVisualStyleBackColor = True
        '
        'Button106
        '
        Me.Button106.Location = New System.Drawing.Point(19, 195)
        Me.Button106.Name = "Button106"
        Me.Button106.Size = New System.Drawing.Size(319, 64)
        Me.Button106.TabIndex = 4
        Me.Button106.Text = "Conectar con el Autopiloto"
        Me.Button106.UseVisualStyleBackColor = True
        '
        'Label100
        '
        Me.Label100.AutoSize = True
        Me.Label100.Location = New System.Drawing.Point(17, 100)
        Me.Label100.Name = "Label100"
        Me.Label100.Size = New System.Drawing.Size(88, 20)
        Me.Label100.TabIndex = 3
        Me.Label100.Text = "Velocidad"
        '
        'ComboBox20
        '
        Me.ComboBox20.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ComboBox20.FormattingEnabled = True
        Me.ComboBox20.Location = New System.Drawing.Point(183, 92)
        Me.ComboBox20.Name = "ComboBox20"
        Me.ComboBox20.Size = New System.Drawing.Size(156, 45)
        Me.ComboBox20.TabIndex = 2
        '
        'Label101
        '
        Me.Label101.AutoSize = True
        Me.Label101.Location = New System.Drawing.Point(16, 36)
        Me.Label101.Name = "Label101"
        Me.Label101.Size = New System.Drawing.Size(108, 20)
        Me.Label101.TabIndex = 1
        Me.Label101.Text = "Puerto Com."
        '
        'ComboBox21
        '
        Me.ComboBox21.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ComboBox21.FormattingEnabled = True
        Me.ComboBox21.Location = New System.Drawing.Point(182, 28)
        Me.ComboBox21.Name = "ComboBox21"
        Me.ComboBox21.Size = New System.Drawing.Size(156, 45)
        Me.ComboBox21.TabIndex = 0
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.TabControl1)
        Me.GroupBox4.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox4.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(951, 508)
        Me.GroupBox4.TabIndex = 103
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "VRT"
        Me.GroupBox4.Visible = False
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Controls.Add(Me.TabPage2)
        Me.TabControl1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControl1.Location = New System.Drawing.Point(19, 32)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.Padding = New System.Drawing.Point(6, 10)
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(842, 465)
        Me.TabControl1.TabIndex = 103
        '
        'TabPage1
        '
        Me.TabPage1.BackColor = System.Drawing.SystemColors.Control
        Me.TabPage1.Controls.Add(Me.Button2)
        Me.TabPage1.Controls.Add(Me.Label9)
        Me.TabPage1.Controls.Add(Me.TextBox5)
        Me.TabPage1.Controls.Add(Me.GroupBox5)
        Me.TabPage1.Controls.Add(Me.Button12)
        Me.TabPage1.Controls.Add(Me.Button11)
        Me.TabPage1.Controls.Add(Me.Button10)
        Me.TabPage1.Controls.Add(Me.Button9)
        Me.TabPage1.Controls.Add(Me.Button8)
        Me.TabPage1.Controls.Add(Me.Button3)
        Me.TabPage1.Controls.Add(Me.ListBox1)
        Me.TabPage1.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.TabPage1.Location = New System.Drawing.Point(4, 43)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(834, 418)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Importar mapas de prescripción"
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(614, 368)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(204, 39)
        Me.Button2.TabIndex = 106
        Me.Button2.Text = "Guardar nuevo tiempo"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(300, 377)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(218, 20)
        Me.Label9.TabIndex = 105
        Me.Label9.Text = "Reacción en milisegundos"
        '
        'TextBox5
        '
        Me.TextBox5.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox5.Location = New System.Drawing.Point(524, 374)
        Me.TextBox5.Name = "TextBox5"
        Me.TextBox5.Size = New System.Drawing.Size(84, 31)
        Me.TextBox5.TabIndex = 104
        Me.TextBox5.Text = "0"
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.ProgressBar2)
        Me.GroupBox5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox5.Location = New System.Drawing.Point(301, 295)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(518, 62)
        Me.GroupBox5.TabIndex = 103
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Cargando Mapa"
        Me.GroupBox5.Visible = False
        '
        'ProgressBar2
        '
        Me.ProgressBar2.Location = New System.Drawing.Point(6, 19)
        Me.ProgressBar2.Name = "ProgressBar2"
        Me.ProgressBar2.Size = New System.Drawing.Size(506, 37)
        Me.ProgressBar2.TabIndex = 102
        Me.ProgressBar2.Visible = False
        '
        'Button12
        '
        Me.Button12.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button12.Location = New System.Drawing.Point(16, 323)
        Me.Button12.Name = "Button12"
        Me.Button12.Size = New System.Drawing.Size(270, 62)
        Me.Button12.TabIndex = 12
        Me.Button12.Text = "Ver mapas de prescripción disponibles"
        Me.Button12.UseVisualStyleBackColor = True
        '
        'Button11
        '
        Me.Button11.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button11.Location = New System.Drawing.Point(16, 244)
        Me.Button11.Name = "Button11"
        Me.Button11.Size = New System.Drawing.Size(270, 43)
        Me.Button11.TabIndex = 11
        Me.Button11.Text = "Importar mapa del producto 1"
        Me.Button11.UseVisualStyleBackColor = True
        '
        'Button10
        '
        Me.Button10.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button10.Location = New System.Drawing.Point(16, 189)
        Me.Button10.Name = "Button10"
        Me.Button10.Size = New System.Drawing.Size(270, 43)
        Me.Button10.TabIndex = 10
        Me.Button10.Text = "Importar mapa del producto 2"
        Me.Button10.UseVisualStyleBackColor = True
        '
        'Button9
        '
        Me.Button9.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button9.Location = New System.Drawing.Point(16, 134)
        Me.Button9.Name = "Button9"
        Me.Button9.Size = New System.Drawing.Size(270, 43)
        Me.Button9.TabIndex = 9
        Me.Button9.Text = "Importar mapa del producto 3"
        Me.Button9.UseVisualStyleBackColor = True
        '
        'Button8
        '
        Me.Button8.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button8.Location = New System.Drawing.Point(16, 79)
        Me.Button8.Name = "Button8"
        Me.Button8.Size = New System.Drawing.Size(270, 43)
        Me.Button8.TabIndex = 8
        Me.Button8.Text = "Importar mapa del producto 4"
        Me.Button8.UseVisualStyleBackColor = True
        '
        'Button3
        '
        Me.Button3.BackColor = System.Drawing.SystemColors.Control
        Me.Button3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.Location = New System.Drawing.Point(16, 24)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(270, 43)
        Me.Button3.TabIndex = 7
        Me.Button3.Text = "Importar mapa del producto 5"
        Me.Button3.UseVisualStyleBackColor = False
        '
        'ListBox1
        '
        Me.ListBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ListBox1.ItemHeight = 20
        Me.ListBox1.Location = New System.Drawing.Point(301, 24)
        Me.ListBox1.Name = "ListBox1"
        Me.ListBox1.Size = New System.Drawing.Size(518, 264)
        Me.ListBox1.TabIndex = 6
        '
        'TabPage2
        '
        Me.TabPage2.BackColor = System.Drawing.SystemColors.Control
        Me.TabPage2.Controls.Add(Me.CheckBox98)
        Me.TabPage2.Controls.Add(Me.CheckBox99)
        Me.TabPage2.Controls.Add(Me.CheckBox100)
        Me.TabPage2.Controls.Add(Me.CheckBox101)
        Me.TabPage2.Controls.Add(Me.CheckBox102)
        Me.TabPage2.Controls.Add(Me.CheckBox97)
        Me.TabPage2.Controls.Add(Me.CheckBox96)
        Me.TabPage2.Controls.Add(Me.CheckBox95)
        Me.TabPage2.Controls.Add(Me.CheckBox94)
        Me.TabPage2.Controls.Add(Me.CheckBox93)
        Me.TabPage2.Controls.Add(Me.Button23)
        Me.TabPage2.Controls.Add(Me.Button24)
        Me.TabPage2.Controls.Add(Me.Button25)
        Me.TabPage2.Controls.Add(Me.Button26)
        Me.TabPage2.Controls.Add(Me.Button27)
        Me.TabPage2.Controls.Add(Me.Button22)
        Me.TabPage2.Controls.Add(Me.Button21)
        Me.TabPage2.Controls.Add(Me.Button20)
        Me.TabPage2.Controls.Add(Me.Button19)
        Me.TabPage2.Controls.Add(Me.Button7)
        Me.TabPage2.Location = New System.Drawing.Point(4, 43)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(834, 418)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Activar / Desactivar Prescripciones y Cortes Automáticos"
        '
        'CheckBox98
        '
        Me.CheckBox98.AutoSize = True
        Me.CheckBox98.Location = New System.Drawing.Point(298, 360)
        Me.CheckBox98.Name = "CheckBox98"
        Me.CheckBox98.Size = New System.Drawing.Size(89, 24)
        Me.CheckBox98.TabIndex = 37
        Me.CheckBox98.Text = "Mostrar"
        Me.CheckBox98.UseVisualStyleBackColor = True
        '
        'CheckBox99
        '
        Me.CheckBox99.AutoSize = True
        Me.CheckBox99.Location = New System.Drawing.Point(298, 283)
        Me.CheckBox99.Name = "CheckBox99"
        Me.CheckBox99.Size = New System.Drawing.Size(89, 24)
        Me.CheckBox99.TabIndex = 36
        Me.CheckBox99.Text = "Mostrar"
        Me.CheckBox99.UseVisualStyleBackColor = True
        '
        'CheckBox100
        '
        Me.CheckBox100.AutoSize = True
        Me.CheckBox100.Location = New System.Drawing.Point(298, 206)
        Me.CheckBox100.Name = "CheckBox100"
        Me.CheckBox100.Size = New System.Drawing.Size(89, 24)
        Me.CheckBox100.TabIndex = 35
        Me.CheckBox100.Text = "Mostrar"
        Me.CheckBox100.UseVisualStyleBackColor = True
        '
        'CheckBox101
        '
        Me.CheckBox101.AutoSize = True
        Me.CheckBox101.Location = New System.Drawing.Point(298, 126)
        Me.CheckBox101.Name = "CheckBox101"
        Me.CheckBox101.Size = New System.Drawing.Size(89, 24)
        Me.CheckBox101.TabIndex = 34
        Me.CheckBox101.Text = "Mostrar"
        Me.CheckBox101.UseVisualStyleBackColor = True
        '
        'CheckBox102
        '
        Me.CheckBox102.AutoSize = True
        Me.CheckBox102.Location = New System.Drawing.Point(298, 52)
        Me.CheckBox102.Name = "CheckBox102"
        Me.CheckBox102.Size = New System.Drawing.Size(89, 24)
        Me.CheckBox102.TabIndex = 33
        Me.CheckBox102.Text = "Mostrar"
        Me.CheckBox102.UseVisualStyleBackColor = True
        '
        'CheckBox97
        '
        Me.CheckBox97.AutoSize = True
        Me.CheckBox97.Location = New System.Drawing.Point(736, 360)
        Me.CheckBox97.Name = "CheckBox97"
        Me.CheckBox97.Size = New System.Drawing.Size(82, 24)
        Me.CheckBox97.TabIndex = 32
        Me.CheckBox97.Text = "Centro"
        Me.CheckBox97.UseVisualStyleBackColor = True
        '
        'CheckBox96
        '
        Me.CheckBox96.AutoSize = True
        Me.CheckBox96.Location = New System.Drawing.Point(736, 283)
        Me.CheckBox96.Name = "CheckBox96"
        Me.CheckBox96.Size = New System.Drawing.Size(82, 24)
        Me.CheckBox96.TabIndex = 31
        Me.CheckBox96.Text = "Centro"
        Me.CheckBox96.UseVisualStyleBackColor = True
        '
        'CheckBox95
        '
        Me.CheckBox95.AutoSize = True
        Me.CheckBox95.Location = New System.Drawing.Point(736, 206)
        Me.CheckBox95.Name = "CheckBox95"
        Me.CheckBox95.Size = New System.Drawing.Size(82, 24)
        Me.CheckBox95.TabIndex = 30
        Me.CheckBox95.Text = "Centro"
        Me.CheckBox95.UseVisualStyleBackColor = True
        '
        'CheckBox94
        '
        Me.CheckBox94.AutoSize = True
        Me.CheckBox94.Location = New System.Drawing.Point(736, 126)
        Me.CheckBox94.Name = "CheckBox94"
        Me.CheckBox94.Size = New System.Drawing.Size(82, 24)
        Me.CheckBox94.TabIndex = 29
        Me.CheckBox94.Text = "Centro"
        Me.CheckBox94.UseVisualStyleBackColor = True
        '
        'CheckBox93
        '
        Me.CheckBox93.AutoSize = True
        Me.CheckBox93.Location = New System.Drawing.Point(736, 52)
        Me.CheckBox93.Name = "CheckBox93"
        Me.CheckBox93.Size = New System.Drawing.Size(82, 24)
        Me.CheckBox93.TabIndex = 28
        Me.CheckBox93.Text = "Centro"
        Me.CheckBox93.UseVisualStyleBackColor = True
        '
        'Button23
        '
        Me.Button23.BackColor = System.Drawing.Color.Green
        Me.Button23.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button23.Location = New System.Drawing.Point(457, 339)
        Me.Button23.Name = "Button23"
        Me.Button23.Size = New System.Drawing.Size(258, 64)
        Me.Button23.TabIndex = 27
        Me.Button23.Text = "Activar corte automático 1"
        Me.Button23.UseVisualStyleBackColor = False
        '
        'Button24
        '
        Me.Button24.BackColor = System.Drawing.Color.Green
        Me.Button24.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button24.Location = New System.Drawing.Point(457, 262)
        Me.Button24.Name = "Button24"
        Me.Button24.Size = New System.Drawing.Size(258, 64)
        Me.Button24.TabIndex = 26
        Me.Button24.Text = "Activar corte automático 2"
        Me.Button24.UseVisualStyleBackColor = False
        '
        'Button25
        '
        Me.Button25.BackColor = System.Drawing.Color.Green
        Me.Button25.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button25.Location = New System.Drawing.Point(457, 185)
        Me.Button25.Name = "Button25"
        Me.Button25.Size = New System.Drawing.Size(258, 64)
        Me.Button25.TabIndex = 25
        Me.Button25.Text = "Activar corte automático 3"
        Me.Button25.UseVisualStyleBackColor = False
        '
        'Button26
        '
        Me.Button26.BackColor = System.Drawing.Color.Green
        Me.Button26.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button26.Location = New System.Drawing.Point(457, 108)
        Me.Button26.Name = "Button26"
        Me.Button26.Size = New System.Drawing.Size(258, 64)
        Me.Button26.TabIndex = 24
        Me.Button26.Text = "Activar corte automático 4"
        Me.Button26.UseVisualStyleBackColor = False
        '
        'Button27
        '
        Me.Button27.BackColor = System.Drawing.Color.Green
        Me.Button27.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button27.Location = New System.Drawing.Point(457, 31)
        Me.Button27.Name = "Button27"
        Me.Button27.Size = New System.Drawing.Size(258, 64)
        Me.Button27.TabIndex = 23
        Me.Button27.Text = "Activar corte automático 5"
        Me.Button27.UseVisualStyleBackColor = False
        '
        'Button22
        '
        Me.Button22.BackColor = System.Drawing.Color.Green
        Me.Button22.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button22.Location = New System.Drawing.Point(18, 339)
        Me.Button22.Name = "Button22"
        Me.Button22.Size = New System.Drawing.Size(258, 64)
        Me.Button22.TabIndex = 22
        Me.Button22.Text = "Activar prescripción 1"
        Me.Button22.UseVisualStyleBackColor = False
        '
        'Button21
        '
        Me.Button21.BackColor = System.Drawing.Color.Green
        Me.Button21.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button21.Location = New System.Drawing.Point(18, 262)
        Me.Button21.Name = "Button21"
        Me.Button21.Size = New System.Drawing.Size(258, 64)
        Me.Button21.TabIndex = 21
        Me.Button21.Text = "Activar prescripción 2"
        Me.Button21.UseVisualStyleBackColor = False
        '
        'Button20
        '
        Me.Button20.BackColor = System.Drawing.Color.Green
        Me.Button20.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button20.Location = New System.Drawing.Point(18, 185)
        Me.Button20.Name = "Button20"
        Me.Button20.Size = New System.Drawing.Size(258, 64)
        Me.Button20.TabIndex = 20
        Me.Button20.Text = "Activar prescripción 3"
        Me.Button20.UseVisualStyleBackColor = False
        '
        'Button19
        '
        Me.Button19.BackColor = System.Drawing.Color.Green
        Me.Button19.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button19.Location = New System.Drawing.Point(18, 108)
        Me.Button19.Name = "Button19"
        Me.Button19.Size = New System.Drawing.Size(258, 64)
        Me.Button19.TabIndex = 19
        Me.Button19.Text = "Activar prescripción 4"
        Me.Button19.UseVisualStyleBackColor = False
        '
        'Button7
        '
        Me.Button7.BackColor = System.Drawing.Color.Green
        Me.Button7.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button7.Location = New System.Drawing.Point(18, 31)
        Me.Button7.Name = "Button7"
        Me.Button7.Size = New System.Drawing.Size(258, 64)
        Me.Button7.TabIndex = 18
        Me.Button7.Text = "Activar prescripción 5"
        Me.Button7.UseVisualStyleBackColor = False
        '
        'Button18
        '
        Me.Button18.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button18.Location = New System.Drawing.Point(1100, 640)
        Me.Button18.Name = "Button18"
        Me.Button18.Size = New System.Drawing.Size(256, 104)
        Me.Button18.TabIndex = 108
        Me.Button18.Text = "ABANDONAR MENU DE CONFIGURACION"
        Me.Button18.UseVisualStyleBackColor = True
        '
        'FolderBrowserDialog1
        '
        Me.FolderBrowserDialog1.ShowNewFolderButton = False
        '
        'Timer2
        '
        Me.Timer2.Enabled = True
        Me.Timer2.Interval = 500.0R
        Me.Timer2.SynchronizingObject = Me
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        Me.Timer1.Interval = 200
        '
        'SerialPort3
        '
        Me.SerialPort3.ReadBufferSize = 40960
        Me.SerialPort3.WriteBufferSize = 40960
        '
        'Timer3
        '
        Me.Timer3.AutoReset = False
        Me.Timer3.Interval = 200.0R
        Me.Timer3.SynchronizingObject = Me
        '
        'Timer4
        '
        Me.Timer4.Enabled = True
        Me.Timer4.Interval = 3000.0R
        Me.Timer4.SynchronizingObject = Me
        '
        'SerialPort4
        '
        Me.SerialPort4.ReadBufferSize = 16384
        Me.SerialPort4.WriteBufferSize = 16384
        '
        'Timer5
        '
        Me.Timer5.AutoReset = False
        Me.Timer5.Interval = 2000.0R
        Me.Timer5.SynchronizingObject = Me
        '
        'Timer6
        '
        Me.Timer6.Interval = 900.0R
        Me.Timer6.SynchronizingObject = Me
        '
        'Timer7
        '
        Me.Timer7.Interval = 950.0R
        Me.Timer7.SynchronizingObject = Me
        '
        'Timer9
        '
        Me.Timer9.Enabled = True
        Me.Timer9.Interval = 250.0R
        Me.Timer9.SynchronizingObject = Me
        '
        'Timer8
        '
        Me.Timer8.Enabled = True
        Me.Timer8.Interval = 1000.0R
        Me.Timer8.SynchronizingObject = Me
        '
        'Principal
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1366, 768)
        Me.ControlBox = False
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.TextBox1)
        Me.Controls.Add(Me.TextBox11)
        Me.Controls.Add(Me.TextBox9)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.GlControl1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Principal"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.Panel1.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox51.ResumeLayout(False)
        Me.GroupBox51.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox56.ResumeLayout(False)
        Me.GroupBox56.PerformLayout()
        Me.GroupBox52.ResumeLayout(False)
        Me.GroupBox52.PerformLayout()
        Me.GroupBox48.ResumeLayout(False)
        Me.GroupBox48.PerformLayout()
        Me.GroupBox55.ResumeLayout(False)
        Me.GroupBox53.ResumeLayout(False)
        Me.GroupBox53.PerformLayout()
        Me.GroupBox54.ResumeLayout(False)
        Me.GroupBox54.PerformLayout()
        Me.GroupBox50.ResumeLayout(False)
        Me.GroupBox50.PerformLayout()
        Me.GroupBox46.ResumeLayout(False)
        Me.GroupBox46.PerformLayout()
        Me.GroupBox47.ResumeLayout(False)
        Me.GroupBox47.PerformLayout()
        Me.GroupBox45.ResumeLayout(False)
        Me.GroupBox45.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.TabControl2.ResumeLayout(False)
        Me.TabPage4.ResumeLayout(False)
        Me.GroupBox59.ResumeLayout(False)
        Me.GroupBox59.PerformLayout()
        Me.GroupBox7.ResumeLayout(False)
        Me.GroupBox60.ResumeLayout(False)
        Me.TabPage13.ResumeLayout(False)
        Me.TabPage13.PerformLayout()
        Me.TabPage3.ResumeLayout(False)
        Me.GroupBox6.ResumeLayout(False)
        Me.GroupBox29.ResumeLayout(False)
        Me.TabControl4.ResumeLayout(False)
        Me.TabPage10.ResumeLayout(False)
        Me.TabPage10.PerformLayout()
        Me.GroupBox33.ResumeLayout(False)
        Me.GroupBox33.PerformLayout()
        Me.GroupBox32.ResumeLayout(False)
        Me.GroupBox32.PerformLayout()
        Me.GroupBox31.ResumeLayout(False)
        Me.GroupBox31.PerformLayout()
        Me.GroupBox30.ResumeLayout(False)
        Me.GroupBox30.PerformLayout()
        Me.GroupBox34.ResumeLayout(False)
        Me.GroupBox34.PerformLayout()
        Me.GroupBox36.ResumeLayout(False)
        Me.GroupBox36.PerformLayout()
        Me.GroupBox37.ResumeLayout(False)
        Me.GroupBox37.PerformLayout()
        Me.TabPage11.ResumeLayout(False)
        Me.TabPage11.PerformLayout()
        Me.GroupBox38.ResumeLayout(False)
        Me.GroupBox38.PerformLayout()
        Me.GroupBox39.ResumeLayout(False)
        Me.GroupBox39.PerformLayout()
        Me.GroupBox40.ResumeLayout(False)
        Me.GroupBox40.PerformLayout()
        Me.GroupBox41.ResumeLayout(False)
        Me.GroupBox41.PerformLayout()
        Me.TabPage12.ResumeLayout(False)
        Me.GroupBox35.ResumeLayout(False)
        Me.GroupBox35.PerformLayout()
        Me.GroupBox44.ResumeLayout(False)
        Me.GroupBox44.PerformLayout()
        Me.GroupBox43.ResumeLayout(False)
        Me.GroupBox43.PerformLayout()
        Me.GroupBox61.ResumeLayout(False)
        Me.GroupBox61.PerformLayout()
        Me.GroupBox42.ResumeLayout(False)
        Me.GroupBox42.PerformLayout()
        Me.TabPage14.ResumeLayout(False)
        Me.GroupBox49.ResumeLayout(False)
        Me.GroupBox49.PerformLayout()
        Me.GroupBox8.ResumeLayout(False)
        Me.GroupBox8.PerformLayout()
        Me.TabControl3.ResumeLayout(False)
        Me.TabPage5.ResumeLayout(False)
        Me.TabPage5.PerformLayout()
        Me.GroupBox16.ResumeLayout(False)
        Me.GroupBox16.PerformLayout()
        Me.GroupBox15.ResumeLayout(False)
        Me.GroupBox15.PerformLayout()
        Me.GroupBox14.ResumeLayout(False)
        Me.GroupBox14.PerformLayout()
        Me.GroupBox13.ResumeLayout(False)
        Me.GroupBox13.PerformLayout()
        Me.GroupBox12.ResumeLayout(False)
        Me.GroupBox12.PerformLayout()
        Me.GroupBox11.ResumeLayout(False)
        Me.GroupBox11.PerformLayout()
        Me.GroupBox10.ResumeLayout(False)
        Me.GroupBox10.PerformLayout()
        Me.GroupBox9.ResumeLayout(False)
        Me.GroupBox9.PerformLayout()
        Me.TabPage6.ResumeLayout(False)
        Me.TabPage6.PerformLayout()
        Me.GroupBox20.ResumeLayout(False)
        Me.GroupBox20.PerformLayout()
        Me.GroupBox19.ResumeLayout(False)
        Me.GroupBox19.PerformLayout()
        Me.GroupBox18.ResumeLayout(False)
        Me.GroupBox18.PerformLayout()
        CType(Me.TrackBar1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox17.ResumeLayout(False)
        Me.GroupBox17.PerformLayout()
        Me.TabPage7.ResumeLayout(False)
        Me.GroupBox21.ResumeLayout(False)
        Me.GroupBox21.PerformLayout()
        Me.GroupBox24.ResumeLayout(False)
        Me.GroupBox24.PerformLayout()
        Me.TabPage8.ResumeLayout(False)
        Me.TabPage8.PerformLayout()
        Me.GroupBox25.ResumeLayout(False)
        Me.GroupBox28.ResumeLayout(False)
        Me.GroupBox28.PerformLayout()
        Me.GroupBox26.ResumeLayout(False)
        Me.GroupBox26.PerformLayout()
        Me.GroupBox27.ResumeLayout(False)
        Me.GroupBox27.PerformLayout()
        Me.GroupBox22.ResumeLayout(False)
        Me.GroupBox22.PerformLayout()
        Me.TabPage9.ResumeLayout(False)
        Me.GroupBox23.ResumeLayout(False)
        Me.GroupBox23.PerformLayout()
        Me.GroupBox57.ResumeLayout(False)
        Me.GroupBox57.PerformLayout()
        Me.GroupBox58.ResumeLayout(False)
        Me.GroupBox58.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        Me.TabControl1.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.TabPage1.PerformLayout()
        Me.GroupBox5.ResumeLayout(False)
        Me.TabPage2.ResumeLayout(False)
        Me.TabPage2.PerformLayout()
        CType(Me.Timer2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Timer3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Timer4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Timer5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Timer6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Timer7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Timer9, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Timer8, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents SerialPort1 As System.IO.Ports.SerialPort
    Friend WithEvents SerialPort2 As System.IO.Ports.SerialPort
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents GlControl1 As OpenTK.GLControl
    Friend WithEvents TextBox9 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox11 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Button4 As System.Windows.Forms.Button
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents ComboBox2 As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents ComboBox1 As System.Windows.Forms.ComboBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents TextBox3 As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents TextBox2 As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents FolderBrowserDialog1 As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents ListBox1 As System.Windows.Forms.ListBox
    Friend WithEvents Button18 As System.Windows.Forms.Button
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents TabPage2 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage1 As System.Windows.Forms.TabPage
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents ProgressBar2 As System.Windows.Forms.ProgressBar
    Friend WithEvents Button12 As System.Windows.Forms.Button
    Friend WithEvents Button11 As System.Windows.Forms.Button
    Friend WithEvents Button10 As System.Windows.Forms.Button
    Friend WithEvents Button9 As System.Windows.Forms.Button
    Friend WithEvents Button8 As System.Windows.Forms.Button
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents Button23 As System.Windows.Forms.Button
    Friend WithEvents Button24 As System.Windows.Forms.Button
    Friend WithEvents Button25 As System.Windows.Forms.Button
    Friend WithEvents Button26 As System.Windows.Forms.Button
    Friend WithEvents Button27 As System.Windows.Forms.Button
    Friend WithEvents Button22 As System.Windows.Forms.Button
    Friend WithEvents Button21 As System.Windows.Forms.Button
    Friend WithEvents Button20 As System.Windows.Forms.Button
    Friend WithEvents Button19 As System.Windows.Forms.Button
    Friend WithEvents Button7 As System.Windows.Forms.Button
    Friend WithEvents TabControl2 As System.Windows.Forms.TabControl
    Friend WithEvents TabPage3 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage4 As System.Windows.Forms.TabPage
    Friend WithEvents GroupBox7 As System.Windows.Forms.GroupBox
    Friend WithEvents ProgressBar3 As System.Windows.Forms.ProgressBar
    Friend WithEvents Button5 As System.Windows.Forms.Button
    Friend WithEvents GroupBox6 As System.Windows.Forms.GroupBox
    Friend WithEvents ProgressBar1 As System.Windows.Forms.ProgressBar
    Friend WithEvents Button13 As System.Windows.Forms.Button
    Friend WithEvents ListBox2 As System.Windows.Forms.ListBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents TextBox5 As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox8 As System.Windows.Forms.GroupBox
    Friend WithEvents TabControl3 As System.Windows.Forms.TabControl
    Friend WithEvents TabPage5 As System.Windows.Forms.TabPage
    Friend WithEvents TextBox7 As System.Windows.Forms.TextBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents TabPage6 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage7 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage8 As System.Windows.Forms.TabPage
    Friend WithEvents GroupBox12 As System.Windows.Forms.GroupBox
    Friend WithEvents RadioButton7 As System.Windows.Forms.RadioButton
    Friend WithEvents RadioButton8 As System.Windows.Forms.RadioButton
    Friend WithEvents GroupBox11 As System.Windows.Forms.GroupBox
    Friend WithEvents RadioButton5 As System.Windows.Forms.RadioButton
    Friend WithEvents RadioButton6 As System.Windows.Forms.RadioButton
    Friend WithEvents GroupBox10 As System.Windows.Forms.GroupBox
    Friend WithEvents RadioButton3 As System.Windows.Forms.RadioButton
    Friend WithEvents RadioButton4 As System.Windows.Forms.RadioButton
    Friend WithEvents GroupBox9 As System.Windows.Forms.GroupBox
    Friend WithEvents RadioButton2 As System.Windows.Forms.RadioButton
    Friend WithEvents RadioButton1 As System.Windows.Forms.RadioButton
    Friend WithEvents TextBox8 As System.Windows.Forms.TextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents GroupBox13 As System.Windows.Forms.GroupBox
    Friend WithEvents CheckBox10 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox9 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox8 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox7 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox6 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox5 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox4 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox3 As System.Windows.Forms.CheckBox
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents TextBox12 As System.Windows.Forms.TextBox
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents CheckBox2 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox1 As System.Windows.Forms.CheckBox
    Friend WithEvents TextBox13 As System.Windows.Forms.TextBox
    Friend WithEvents Button17 As System.Windows.Forms.Button
    Friend WithEvents Button16 As System.Windows.Forms.Button
    Friend WithEvents Button6 As System.Windows.Forms.Button
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents GroupBox17 As System.Windows.Forms.GroupBox
    Friend WithEvents TextBox19 As System.Windows.Forms.TextBox
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents TextBox18 As System.Windows.Forms.TextBox
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents TextBox17 As System.Windows.Forms.TextBox
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents TextBox15 As System.Windows.Forms.TextBox
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents GroupBox21 As System.Windows.Forms.GroupBox
    Friend WithEvents CheckBox47 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox46 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox45 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox44 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox43 As System.Windows.Forms.CheckBox
    Friend WithEvents GroupBox22 As System.Windows.Forms.GroupBox
    Friend WithEvents CheckBox55 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox54 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox53 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox48 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox49 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox50 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox51 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox52 As System.Windows.Forms.CheckBox
    Friend WithEvents Label32 As System.Windows.Forms.Label
    Friend WithEvents Label31 As System.Windows.Forms.Label
    Friend WithEvents Label30 As System.Windows.Forms.Label
    Friend WithEvents TextBox40 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox41 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox38 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox39 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox36 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox37 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox34 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox35 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox32 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox33 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox30 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox31 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox28 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox29 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox27 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox26 As System.Windows.Forms.TextBox
    Friend WithEvents Label36 As System.Windows.Forms.Label
    Friend WithEvents Label35 As System.Windows.Forms.Label
    Friend WithEvents Label34 As System.Windows.Forms.Label
    Friend WithEvents Label33 As System.Windows.Forms.Label
    Friend WithEvents TrackBar1 As System.Windows.Forms.TrackBar
    Friend WithEvents Button29 As System.Windows.Forms.Button
    Friend WithEvents Button30 As System.Windows.Forms.Button
    Friend WithEvents TextBox42 As System.Windows.Forms.TextBox
    Friend WithEvents Button28 As System.Windows.Forms.Button
    Friend WithEvents Label37 As System.Windows.Forms.Label
    Friend WithEvents ListBox4 As System.Windows.Forms.ListBox
    Friend WithEvents GroupBox20 As System.Windows.Forms.GroupBox
    Friend WithEvents ComboBox6 As System.Windows.Forms.ComboBox
    Friend WithEvents Label39 As System.Windows.Forms.Label
    Friend WithEvents TextBox24 As System.Windows.Forms.TextBox
    Friend WithEvents Label40 As System.Windows.Forms.Label
    Friend WithEvents TextBox25 As System.Windows.Forms.TextBox
    Friend WithEvents Label41 As System.Windows.Forms.Label
    Friend WithEvents GroupBox19 As System.Windows.Forms.GroupBox
    Friend WithEvents ComboBox5 As System.Windows.Forms.ComboBox
    Friend WithEvents Label27 As System.Windows.Forms.Label
    Friend WithEvents TextBox22 As System.Windows.Forms.TextBox
    Friend WithEvents Label28 As System.Windows.Forms.Label
    Friend WithEvents TextBox23 As System.Windows.Forms.TextBox
    Friend WithEvents Label29 As System.Windows.Forms.Label
    Friend WithEvents GroupBox18 As System.Windows.Forms.GroupBox
    Friend WithEvents ComboBox4 As System.Windows.Forms.ComboBox
    Friend WithEvents Label24 As System.Windows.Forms.Label
    Friend WithEvents TextBox20 As System.Windows.Forms.TextBox
    Friend WithEvents Label25 As System.Windows.Forms.Label
    Friend WithEvents TextBox21 As System.Windows.Forms.TextBox
    Friend WithEvents Label26 As System.Windows.Forms.Label
    Friend WithEvents ComboBox3 As System.Windows.Forms.ComboBox
    Friend WithEvents Label38 As System.Windows.Forms.Label
    Friend WithEvents GroupBox16 As System.Windows.Forms.GroupBox
    Friend WithEvents CheckBox35 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox36 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox37 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox38 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox39 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox40 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox41 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox42 As System.Windows.Forms.CheckBox
    Friend WithEvents GroupBox15 As System.Windows.Forms.GroupBox
    Friend WithEvents CheckBox25 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox26 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox27 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox28 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox29 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox30 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox31 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox32 As System.Windows.Forms.CheckBox
    Friend WithEvents GroupBox14 As System.Windows.Forms.GroupBox
    Friend WithEvents CheckBox15 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox16 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox17 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox18 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox19 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox20 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox21 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox22 As System.Windows.Forms.CheckBox
    Friend WithEvents Button31 As System.Windows.Forms.Button
    Friend WithEvents Label42 As System.Windows.Forms.Label
    Friend WithEvents ListBox5 As System.Windows.Forms.ListBox
    Friend WithEvents Button48 As System.Windows.Forms.Button
    Friend WithEvents Button49 As System.Windows.Forms.Button
    Friend WithEvents Button50 As System.Windows.Forms.Button
    Friend WithEvents Button51 As System.Windows.Forms.Button
    Friend WithEvents Button52 As System.Windows.Forms.Button
    Friend WithEvents Button53 As System.Windows.Forms.Button
    Friend WithEvents Button54 As System.Windows.Forms.Button
    Friend WithEvents Button55 As System.Windows.Forms.Button
    Friend WithEvents Button56 As System.Windows.Forms.Button
    Friend WithEvents Button57 As System.Windows.Forms.Button
    Friend WithEvents Button58 As System.Windows.Forms.Button
    Friend WithEvents Button59 As System.Windows.Forms.Button
    Friend WithEvents Button60 As System.Windows.Forms.Button
    Friend WithEvents Button61 As System.Windows.Forms.Button
    Friend WithEvents Button62 As System.Windows.Forms.Button
    Friend WithEvents Button63 As System.Windows.Forms.Button
    Friend WithEvents Button46 As System.Windows.Forms.Button
    Friend WithEvents Button47 As System.Windows.Forms.Button
    Friend WithEvents Button44 As System.Windows.Forms.Button
    Friend WithEvents Button45 As System.Windows.Forms.Button
    Friend WithEvents Button42 As System.Windows.Forms.Button
    Friend WithEvents Button43 As System.Windows.Forms.Button
    Friend WithEvents Button40 As System.Windows.Forms.Button
    Friend WithEvents Button41 As System.Windows.Forms.Button
    Friend WithEvents Button38 As System.Windows.Forms.Button
    Friend WithEvents Button39 As System.Windows.Forms.Button
    Friend WithEvents Button36 As System.Windows.Forms.Button
    Friend WithEvents Button37 As System.Windows.Forms.Button
    Friend WithEvents Button34 As System.Windows.Forms.Button
    Friend WithEvents Button35 As System.Windows.Forms.Button
    Friend WithEvents Button33 As System.Windows.Forms.Button
    Friend WithEvents Button32 As System.Windows.Forms.Button
    Friend WithEvents Button64 As System.Windows.Forms.Button
    Friend WithEvents Button65 As System.Windows.Forms.Button
    Friend WithEvents Button66 As System.Windows.Forms.Button
    Friend WithEvents Button67 As System.Windows.Forms.Button
    Friend WithEvents Button68 As System.Windows.Forms.Button
    Friend WithEvents Button69 As System.Windows.Forms.Button
    Friend WithEvents Button70 As System.Windows.Forms.Button
    Friend WithEvents Button71 As System.Windows.Forms.Button
    Friend WithEvents Button72 As System.Windows.Forms.Button
    Friend WithEvents TabPage9 As System.Windows.Forms.TabPage
    Friend WithEvents GroupBox23 As System.Windows.Forms.GroupBox
    Friend WithEvents CheckBox11 As System.Windows.Forms.CheckBox
    Friend WithEvents Button73 As System.Windows.Forms.Button
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents ComboBox7 As System.Windows.Forms.ComboBox
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents ComboBox8 As System.Windows.Forms.ComboBox
    Friend WithEvents Button74 As System.Windows.Forms.Button
    Friend WithEvents CheckBox12 As System.Windows.Forms.CheckBox
    Friend WithEvents Button75 As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents GroupBox24 As System.Windows.Forms.GroupBox
    Friend WithEvents RadioButton10 As System.Windows.Forms.RadioButton
    Friend WithEvents RadioButton9 As System.Windows.Forms.RadioButton
    Friend WithEvents Timer2 As System.Timers.Timer
    Friend WithEvents CheckBox14 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox13 As System.Windows.Forms.CheckBox
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents GroupBox25 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox26 As System.Windows.Forms.GroupBox
    Friend WithEvents RadioButton13 As System.Windows.Forms.RadioButton
    Friend WithEvents RadioButton14 As System.Windows.Forms.RadioButton
    Friend WithEvents GroupBox27 As System.Windows.Forms.GroupBox
    Friend WithEvents RadioButton12 As System.Windows.Forms.RadioButton
    Friend WithEvents RadioButton11 As System.Windows.Forms.RadioButton
    Friend WithEvents GroupBox28 As System.Windows.Forms.GroupBox
    Friend WithEvents CheckBox24 As System.Windows.Forms.CheckBox
    Friend WithEvents TextBox43 As System.Windows.Forms.TextBox
    Friend WithEvents CheckBox23 As System.Windows.Forms.CheckBox
    Friend WithEvents TextBox16 As System.Windows.Forms.TextBox
    Friend WithEvents Label46 As System.Windows.Forms.Label
    Friend WithEvents Label45 As System.Windows.Forms.Label
    Friend WithEvents Button77 As System.Windows.Forms.Button
    Friend WithEvents Button78 As System.Windows.Forms.Button
    Friend WithEvents Button14 As System.Windows.Forms.Button
    Friend WithEvents Button15 As System.Windows.Forms.Button
    Friend WithEvents CheckBox33 As System.Windows.Forms.CheckBox
    Friend WithEvents GroupBox29 As System.Windows.Forms.GroupBox
    Friend WithEvents TabControl4 As System.Windows.Forms.TabControl
    Friend WithEvents TabPage10 As System.Windows.Forms.TabPage
    Friend WithEvents Button79 As System.Windows.Forms.Button
    Friend WithEvents Button80 As System.Windows.Forms.Button
    Friend WithEvents Button81 As System.Windows.Forms.Button
    Friend WithEvents GroupBox30 As System.Windows.Forms.GroupBox
    Friend WithEvents CheckBox34 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox56 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox57 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox58 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox59 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox60 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox61 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox62 As System.Windows.Forms.CheckBox
    Friend WithEvents Button82 As System.Windows.Forms.Button
    Friend WithEvents Button83 As System.Windows.Forms.Button
    Friend WithEvents Button84 As System.Windows.Forms.Button
    Friend WithEvents Label47 As System.Windows.Forms.Label
    Friend WithEvents TextBox44 As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox34 As System.Windows.Forms.GroupBox
    Friend WithEvents RadioButton15 As System.Windows.Forms.RadioButton
    Friend WithEvents RadioButton16 As System.Windows.Forms.RadioButton
    Friend WithEvents GroupBox36 As System.Windows.Forms.GroupBox
    Friend WithEvents CheckBox88 As System.Windows.Forms.CheckBox
    Friend WithEvents GroupBox37 As System.Windows.Forms.GroupBox
    Friend WithEvents RadioButton21 As System.Windows.Forms.RadioButton
    Friend WithEvents RadioButton22 As System.Windows.Forms.RadioButton
    Friend WithEvents TextBox48 As System.Windows.Forms.TextBox
    Friend WithEvents Label52 As System.Windows.Forms.Label
    Friend WithEvents TabPage11 As System.Windows.Forms.TabPage
    Friend WithEvents Button85 As System.Windows.Forms.Button
    Friend WithEvents Button86 As System.Windows.Forms.Button
    Friend WithEvents Button87 As System.Windows.Forms.Button
    Friend WithEvents Label53 As System.Windows.Forms.Label
    Friend WithEvents ListBox7 As System.Windows.Forms.ListBox
    Friend WithEvents GroupBox38 As System.Windows.Forms.GroupBox
    Friend WithEvents ComboBox9 As System.Windows.Forms.ComboBox
    Friend WithEvents Label54 As System.Windows.Forms.Label
    Friend WithEvents TextBox49 As System.Windows.Forms.TextBox
    Friend WithEvents Label55 As System.Windows.Forms.Label
    Friend WithEvents TextBox50 As System.Windows.Forms.TextBox
    Friend WithEvents Label56 As System.Windows.Forms.Label
    Friend WithEvents GroupBox39 As System.Windows.Forms.GroupBox
    Friend WithEvents ComboBox10 As System.Windows.Forms.ComboBox
    Friend WithEvents Label57 As System.Windows.Forms.Label
    Friend WithEvents TextBox51 As System.Windows.Forms.TextBox
    Friend WithEvents Label58 As System.Windows.Forms.Label
    Friend WithEvents TextBox52 As System.Windows.Forms.TextBox
    Friend WithEvents Label59 As System.Windows.Forms.Label
    Friend WithEvents GroupBox40 As System.Windows.Forms.GroupBox
    Friend WithEvents ComboBox11 As System.Windows.Forms.ComboBox
    Friend WithEvents Label60 As System.Windows.Forms.Label
    Friend WithEvents TextBox53 As System.Windows.Forms.TextBox
    Friend WithEvents Label61 As System.Windows.Forms.Label
    Friend WithEvents TextBox54 As System.Windows.Forms.TextBox
    Friend WithEvents Label62 As System.Windows.Forms.Label
    Friend WithEvents Button88 As System.Windows.Forms.Button
    Friend WithEvents Button89 As System.Windows.Forms.Button
    Friend WithEvents TextBox55 As System.Windows.Forms.TextBox
    Friend WithEvents Button90 As System.Windows.Forms.Button
    Friend WithEvents Label63 As System.Windows.Forms.Label
    Friend WithEvents ListBox8 As System.Windows.Forms.ListBox
    Friend WithEvents GroupBox41 As System.Windows.Forms.GroupBox
    Friend WithEvents ComboBox12 As System.Windows.Forms.ComboBox
    Friend WithEvents Label68 As System.Windows.Forms.Label
    Friend WithEvents TextBox56 As System.Windows.Forms.TextBox
    Friend WithEvents Label69 As System.Windows.Forms.Label
    Friend WithEvents TextBox57 As System.Windows.Forms.TextBox
    Friend WithEvents Label70 As System.Windows.Forms.Label
    Friend WithEvents TextBox58 As System.Windows.Forms.TextBox
    Friend WithEvents Label71 As System.Windows.Forms.Label
    Friend WithEvents TextBox59 As System.Windows.Forms.TextBox
    Friend WithEvents Label72 As System.Windows.Forms.Label
    Friend WithEvents TabPage14 As System.Windows.Forms.TabPage
    Friend WithEvents GroupBox49 As System.Windows.Forms.GroupBox
    Friend WithEvents Button131 As System.Windows.Forms.Button
    Friend WithEvents CheckBox107 As System.Windows.Forms.CheckBox
    Friend WithEvents Button132 As System.Windows.Forms.Button
    Friend WithEvents Label78 As System.Windows.Forms.Label
    Friend WithEvents ComboBox13 As System.Windows.Forms.ComboBox
    Friend WithEvents Label79 As System.Windows.Forms.Label
    Friend WithEvents ComboBox14 As System.Windows.Forms.ComboBox
    Friend WithEvents TabPage12 As System.Windows.Forms.TabPage
    Friend WithEvents TextBox45 As System.Windows.Forms.TextBox
    Friend WithEvents Label48 As System.Windows.Forms.Label
    Friend WithEvents TextBox46 As System.Windows.Forms.TextBox
    Friend WithEvents Label49 As System.Windows.Forms.Label
    Friend WithEvents CheckBox87 As System.Windows.Forms.CheckBox
    Friend WithEvents TextBox60 As System.Windows.Forms.TextBox
    Friend WithEvents Label50 As System.Windows.Forms.Label
    Friend WithEvents GroupBox33 As System.Windows.Forms.GroupBox
    Friend WithEvents TextBox63 As System.Windows.Forms.TextBox
    Friend WithEvents Label66 As System.Windows.Forms.Label
    Friend WithEvents CheckBox79 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox80 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox81 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox82 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox83 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox84 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox85 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox86 As System.Windows.Forms.CheckBox
    Friend WithEvents GroupBox32 As System.Windows.Forms.GroupBox
    Friend WithEvents TextBox62 As System.Windows.Forms.TextBox
    Friend WithEvents Label65 As System.Windows.Forms.Label
    Friend WithEvents CheckBox71 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox72 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox73 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox74 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox75 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox76 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox77 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox78 As System.Windows.Forms.CheckBox
    Friend WithEvents GroupBox31 As System.Windows.Forms.GroupBox
    Friend WithEvents TextBox61 As System.Windows.Forms.TextBox
    Friend WithEvents Label64 As System.Windows.Forms.Label
    Friend WithEvents CheckBox63 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox64 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox65 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox66 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox67 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox68 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox69 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox70 As System.Windows.Forms.CheckBox
    Friend WithEvents ComboBox15 As System.Windows.Forms.ComboBox
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents SerialPort3 As System.IO.Ports.SerialPort
    Friend WithEvents Timer3 As System.Timers.Timer
    Friend WithEvents GroupBox35 As System.Windows.Forms.GroupBox
    Friend WithEvents TextBox74 As System.Windows.Forms.TextBox
    Friend WithEvents Label84 As System.Windows.Forms.Label
    Friend WithEvents Label83 As System.Windows.Forms.Label
    Friend WithEvents Label82 As System.Windows.Forms.Label
    Friend WithEvents Label81 As System.Windows.Forms.Label
    Friend WithEvents Label80 As System.Windows.Forms.Label
    Friend WithEvents Label77 As System.Windows.Forms.Label
    Friend WithEvents Label76 As System.Windows.Forms.Label
    Friend WithEvents Label75 As System.Windows.Forms.Label
    Friend WithEvents TextBox72 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox73 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox70 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox71 As System.Windows.Forms.TextBox
    Friend WithEvents Label73 As System.Windows.Forms.Label
    Friend WithEvents Label74 As System.Windows.Forms.Label
    Friend WithEvents TextBox68 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox69 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox66 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox67 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox64 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox65 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox47 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox10 As System.Windows.Forms.TextBox
    Friend WithEvents Label67 As System.Windows.Forms.Label
    Friend WithEvents Label51 As System.Windows.Forms.Label
    Friend WithEvents GroupBox42 As System.Windows.Forms.GroupBox
    Friend WithEvents ComboBox16 As System.Windows.Forms.ComboBox
    Friend WithEvents GroupBox43 As System.Windows.Forms.GroupBox
    Friend WithEvents RadioButton20 As System.Windows.Forms.RadioButton
    Friend WithEvents RadioButton19 As System.Windows.Forms.RadioButton
    Friend WithEvents Button92 As System.Windows.Forms.Button
    Friend WithEvents Label85 As System.Windows.Forms.Label
    Friend WithEvents Button93 As System.Windows.Forms.Button
    Friend WithEvents Button94 As System.Windows.Forms.Button
    Friend WithEvents GroupBox44 As System.Windows.Forms.GroupBox
    Friend WithEvents Button97 As System.Windows.Forms.Button
    Friend WithEvents TextBox77 As System.Windows.Forms.TextBox
    Friend WithEvents Label88 As System.Windows.Forms.Label
    Friend WithEvents Button96 As System.Windows.Forms.Button
    Friend WithEvents Button95 As System.Windows.Forms.Button
    Friend WithEvents TextBox75 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox76 As System.Windows.Forms.TextBox
    Friend WithEvents Label86 As System.Windows.Forms.Label
    Friend WithEvents Label87 As System.Windows.Forms.Label
    Friend WithEvents GroupBox45 As System.Windows.Forms.GroupBox
    Friend WithEvents RadioButton24 As System.Windows.Forms.RadioButton
    Friend WithEvents RadioButton23 As System.Windows.Forms.RadioButton
    Friend WithEvents GroupBox46 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox47 As System.Windows.Forms.GroupBox
    Friend WithEvents TextBox14 As System.Windows.Forms.TextBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents TextBox6 As System.Windows.Forms.TextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents CheckBox91 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox90 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox89 As System.Windows.Forms.CheckBox
    Friend WithEvents GroupBox48 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox50 As System.Windows.Forms.GroupBox
    Friend WithEvents RadioButton25 As System.Windows.Forms.RadioButton
    Friend WithEvents RadioButton26 As System.Windows.Forms.RadioButton
    Friend WithEvents GroupBox53 As System.Windows.Forms.GroupBox
    Friend WithEvents RadioButton31 As System.Windows.Forms.RadioButton
    Friend WithEvents RadioButton32 As System.Windows.Forms.RadioButton
    Friend WithEvents GroupBox54 As System.Windows.Forms.GroupBox
    Friend WithEvents Label90 As System.Windows.Forms.Label
    Friend WithEvents Label89 As System.Windows.Forms.Label
    Friend WithEvents TextBox79 As System.Windows.Forms.TextBox
    Friend WithEvents Label44 As System.Windows.Forms.Label
    Friend WithEvents TextBox78 As System.Windows.Forms.TextBox
    Friend WithEvents Label43 As System.Windows.Forms.Label
    Friend WithEvents GroupBox52 As System.Windows.Forms.GroupBox
    Friend WithEvents Button99 As System.Windows.Forms.Button
    Friend WithEvents Button98 As System.Windows.Forms.Button
    Friend WithEvents TextBox81 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox80 As System.Windows.Forms.TextBox
    Friend WithEvents RadioButton30 As System.Windows.Forms.RadioButton
    Friend WithEvents RadioButton29 As System.Windows.Forms.RadioButton
    Friend WithEvents ComboBox17 As System.Windows.Forms.ComboBox
    Friend WithEvents ComboBox18 As System.Windows.Forms.ComboBox
    Friend WithEvents Label91 As System.Windows.Forms.Label
    Friend WithEvents TextBox82 As System.Windows.Forms.TextBox
    Friend WithEvents Label92 As System.Windows.Forms.Label
    Friend WithEvents Button100 As System.Windows.Forms.Button
    Friend WithEvents Button101 As System.Windows.Forms.Button
    Friend WithEvents Button102 As System.Windows.Forms.Button
    Friend WithEvents Button103 As System.Windows.Forms.Button
    Friend WithEvents Button104 As System.Windows.Forms.Button
    Friend WithEvents CheckBox92 As System.Windows.Forms.CheckBox
    Friend WithEvents ComboBox19 As System.Windows.Forms.ComboBox
    Friend WithEvents Button105 As System.Windows.Forms.Button
    Friend WithEvents Label93 As System.Windows.Forms.Label
    Friend WithEvents TextBox83 As System.Windows.Forms.TextBox
    Friend WithEvents Button108 As System.Windows.Forms.Button
    Friend WithEvents TextBox85 As System.Windows.Forms.TextBox
    Friend WithEvents Label95 As System.Windows.Forms.Label
    Friend WithEvents TextBox84 As System.Windows.Forms.TextBox
    Friend WithEvents Label94 As System.Windows.Forms.Label
    Friend WithEvents TextBox89 As System.Windows.Forms.TextBox
    Friend WithEvents Label99 As System.Windows.Forms.Label
    Friend WithEvents TextBox88 As System.Windows.Forms.TextBox
    Friend WithEvents Label98 As System.Windows.Forms.Label
    Friend WithEvents TextBox87 As System.Windows.Forms.TextBox
    Friend WithEvents Label97 As System.Windows.Forms.Label
    Friend WithEvents TextBox86 As System.Windows.Forms.TextBox
    Friend WithEvents Label96 As System.Windows.Forms.Label
    Friend WithEvents CheckBox97 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox96 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox95 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox94 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox93 As System.Windows.Forms.CheckBox
    Friend WithEvents TextBox90 As System.Windows.Forms.TextBox
    Friend WithEvents CheckBox98 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox99 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox100 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox101 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox102 As System.Windows.Forms.CheckBox
    Friend WithEvents Timer4 As System.Timers.Timer
    Friend WithEvents Button76 As System.Windows.Forms.Button
    Friend WithEvents GroupBox55 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox56 As System.Windows.Forms.GroupBox
    Friend WithEvents CheckBox104 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox103 As System.Windows.Forms.CheckBox
    Friend WithEvents SerialPort4 As System.IO.Ports.SerialPort
    Friend WithEvents SerialPort5 As System.IO.Ports.SerialPort
    Friend WithEvents Timer5 As System.Timers.Timer
    Friend WithEvents GroupBox57 As System.Windows.Forms.GroupBox
    Friend WithEvents Button91 As System.Windows.Forms.Button
    Friend WithEvents CheckBox105 As System.Windows.Forms.CheckBox
    Friend WithEvents Button106 As System.Windows.Forms.Button
    Friend WithEvents Label100 As System.Windows.Forms.Label
    Friend WithEvents ComboBox20 As System.Windows.Forms.ComboBox
    Friend WithEvents Label101 As System.Windows.Forms.Label
    Friend WithEvents ComboBox21 As System.Windows.Forms.ComboBox
    Friend WithEvents GroupBox58 As System.Windows.Forms.GroupBox
    Friend WithEvents Button109 As System.Windows.Forms.Button
    Friend WithEvents Button107 As System.Windows.Forms.Button
    Friend WithEvents Label106 As System.Windows.Forms.Label
    Friend WithEvents TextBox95 As System.Windows.Forms.TextBox
    Friend WithEvents Label105 As System.Windows.Forms.Label
    Friend WithEvents TextBox94 As System.Windows.Forms.TextBox
    Friend WithEvents Label104 As System.Windows.Forms.Label
    Friend WithEvents TextBox93 As System.Windows.Forms.TextBox
    Friend WithEvents Label103 As System.Windows.Forms.Label
    Friend WithEvents TextBox92 As System.Windows.Forms.TextBox
    Friend WithEvents Label102 As System.Windows.Forms.Label
    Friend WithEvents Button110 As System.Windows.Forms.Button
    Friend WithEvents ComboBox22 As System.Windows.Forms.ComboBox
    Friend WithEvents TabPage13 As System.Windows.Forms.TabPage
    Friend WithEvents Label107 As System.Windows.Forms.Label
    Friend WithEvents Button111 As System.Windows.Forms.Button
    Friend WithEvents TextBox91 As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents TextBox4 As System.Windows.Forms.TextBox
    Friend WithEvents Button113 As System.Windows.Forms.Button
    Friend WithEvents GroupBox59 As System.Windows.Forms.GroupBox
    Friend WithEvents Button112 As System.Windows.Forms.Button
    Friend WithEvents GroupBox60 As System.Windows.Forms.GroupBox
    Friend WithEvents ProgressBar4 As System.Windows.Forms.ProgressBar
    Friend WithEvents TextBox96 As System.Windows.Forms.TextBox
    Friend WithEvents Label108 As System.Windows.Forms.Label
    Friend WithEvents Button115 As System.Windows.Forms.Button
    Friend WithEvents Button114 As System.Windows.Forms.Button
    Friend WithEvents Timer6 As System.Timers.Timer
    Friend WithEvents GroupBox61 As System.Windows.Forms.GroupBox
    Friend WithEvents Label109 As System.Windows.Forms.Label
    Friend WithEvents TextBox97 As System.Windows.Forms.TextBox
    Friend WithEvents RadioButton18 As System.Windows.Forms.RadioButton
    Friend WithEvents RadioButton17 As System.Windows.Forms.RadioButton
    Friend WithEvents Label110 As System.Windows.Forms.Label
    Friend WithEvents ComboBox23 As System.Windows.Forms.ComboBox
    Friend WithEvents TextBox98 As System.Windows.Forms.TextBox
    Friend WithEvents Button116 As System.Windows.Forms.Button
    Friend WithEvents Label111 As System.Windows.Forms.Label
    Friend WithEvents Button117 As System.Windows.Forms.Button
    Friend WithEvents CheckBox106 As System.Windows.Forms.CheckBox
    Friend WithEvents Timer7 As System.Timers.Timer
    Friend WithEvents Label114 As System.Windows.Forms.Label
    Friend WithEvents TextBox100 As System.Windows.Forms.TextBox
    Friend WithEvents Label113 As System.Windows.Forms.Label
    Friend WithEvents Button118 As System.Windows.Forms.Button
    Friend WithEvents TextBox99 As System.Windows.Forms.TextBox
    Friend WithEvents Label112 As System.Windows.Forms.Label
    Friend WithEvents GroupBox51 As System.Windows.Forms.GroupBox
    Friend WithEvents Button119 As System.Windows.Forms.Button
    Friend WithEvents CheckBox108 As System.Windows.Forms.CheckBox
    Friend WithEvents Button120 As System.Windows.Forms.Button
    Friend WithEvents Label115 As System.Windows.Forms.Label
    Friend WithEvents ComboBox24 As System.Windows.Forms.ComboBox
    Friend WithEvents Label116 As System.Windows.Forms.Label
    Friend WithEvents ComboBox25 As System.Windows.Forms.ComboBox
    Friend WithEvents Timer9 As System.Timers.Timer
    Friend WithEvents Timer8 As System.Timers.Timer

End Class
