Imports System.Threading
Imports System.Timers
Public Class Motores
    Implements IDisposable
    Public Event desconectado()
    'Declaración de la API para liberar memoria
    Private Declare Auto Function SetProcessWorkingSetSize Lib "kernel32.dll" (ByVal procHandle As IntPtr, ByVal min As Int32, ByVal max As Int32) As Boolean
    Private Age As DateTime
    Private aTimer As System.Timers.Timer
    Private esta_desconectado As Boolean = True
    Private estado_de_habilitacion_del_motor(92) As Boolean
    Private estado_de_habilitacion_del_motor_temporal(92) As Boolean
    Private gramos(5) As Double
    Private kilos(5) As Double
    Private correccion_de_las_curvas As Boolean
    Private el_coeficiente_de_curva(121) As Double
    Private motor_giro_eje_habilitado(33) As Boolean
    Private motor_giro_eje_x(33) As Double
    Private motor_giro_eje_y(33) As Double
    Private motor_giro_eje_ancho_trabajo(33) As Integer
    Private motor_cuerpo_x(92) As Double
    Private motor_cuerpo_y(92) As Double
    Private motor_cuerpo_ancho_trabajo(92) As Integer
    Private distancia_enganche_eje_giro As Double
    Private indice_estado_del_motor As String()
    Private la_variable_habilitada As Boolean
    Private mensaje_mot As String

    Private el_ancho_de_trabajo_hilera_eje_1 As Integer
    Private la_x_hilera_eje_1 As Integer
    Private la_y_hilera_eje_1 As Integer
    Private el_ancho_de_trabajo_hilera_eje_2 As Integer
    Private la_x_hilera_eje_2 As Integer
    Private la_y_hilera_eje_2 As Integer
    Private el_ancho_de_trabajo_hilera_eje_3 As Integer
    Private la_x_hilera_eje_3 As Integer
    Private la_y_hilera_eje_3 As Integer
    Private el_ancho_de_trabajo_hilera_eje_4 As Integer
    Private la_x_hilera_eje_4 As Integer
    Private la_y_hilera_eje_4 As Integer
    Private el_ancho_de_trabajo_hilera_cuerpo_1 As Integer
    Private la_y_hilera_cuerpo_1 As Integer
    Private el_ancho_de_trabajo_hilera_cuerpo_2 As Integer
    Private la_y_hilera_cuerpo_2 As Integer

    Private cantidad_de_motores As Integer
    Private agujeros_de_la_placa As Integer
    Private una_sola_hilera As Boolean
    Private pares_en_hilera_uno As Boolean
    Private hilera_uno_esta_habilitada As Boolean
    Private hilera_dos_esta_habilitada As Boolean
    Private motor_giro_habilitado(33) As Boolean
    Private activo(92) As Boolean
    Private nombre As String
    Private nombre_configuracion As String
    Private pulsos(5) As Double
    Private z_cuerpo As Double
    Private z_del_encoder As Double
    Private posicion_encoder As Integer
    Private pulsos_del_encoder_metro As Integer
    Private pulsos_del_encoder As Double
    Private radio_de_carga_del_encoder As Double
    Private z_del_eje_1 As Double
    Private z_del_eje_2 As Double
    Private z_del_eje_3 As Double
    Private z_del_eje_4 As Double
    Private pulsos_motores_cuerpos As Double
    Private distancia_surco_del_eje_1 As Double
    Private distancia_surco_del_eje_2 As Double
    Private distancia_surco_del_eje_3 As Double
    Private distancia_surco_del_eje_4 As Double
    Private el_pre_coeficiente_cuerpos As Double
    Private el_pre_coeficiente_del_eje_1 As Double
    Private el_pre_coeficiente_del_eje_2 As Double
    Private el_pre_coeficiente_del_eje_3 As Double
    Private el_pre_coeficiente_del_eje_4 As Double
    Private el_coeficiente_cuerpos As Double
    Private el_coeficiente_del_eje_1 As Double
    Private el_coeficiente_del_eje_2 As Double
    Private el_coeficiente_del_eje_3 As Double
    Private el_coeficiente_del_eje_4 As Double

    'variables del estado de la transmisión de los mensajes al task controller
    Public motor As New List(Of String)
    Public motor_temp As New List(Of Double)
    Public motor_cambio As New List(Of Date)
    Public motor_cambio_on As New List(Of Date)
    Public motor_reintentos As New List(Of Byte)
    Public motor_estado As New List(Of Boolean)

    Private bytes_recibidos As Integer
    Private mensaje As String
    Private sentencia_motores As String
    Private estado_de_habilitacion_del_sensor(92) As Boolean


    Private las_distancia_entre_semillas As Double
    Private las_distancia_entre_semillas_surco(92) As Double

    Private mensaje_task As String

    Public Event sentencia_motores_recibida()

    Public Sub New()

        ' Create a timer with a 0.5 second interval.
        aTimer = New System.Timers.Timer(2000)
        ' Hook up the Elapsed event for the timer.  
        AddHandler aTimer.Elapsed, AddressOf OnTimedEvent
        aTimer.Enabled = True


        For cant_de_motores = 1 To 130
            motor.Add("00A000000")
            motor_temp.Add(0)
            motor_cambio.Add(Now)
            motor_cambio_on.Add(Now)
            motor_reintentos.Add(0)
            motor_estado.Add(False)
            If cant_de_motores < 122 Then
                el_coeficiente_de_curva(cant_de_motores) = 1
            End If
        Next




    End Sub

    Public Property sentencia() As String

        Get
            Return sentencia_motores
        End Get

        Set(ByVal valor_sentencia As String)
            sentencia_motores = valor_sentencia
            esta_desconectado = False
            Dim desde As Date = Now
            Age = Now
            'Dim Thread_de_decodificacion = New System.Threading.Thread(AddressOf decodificar)
            'If Not Thread_de_decodificacion.ThreadState = ThreadState.Running Then
            'Thread_de_decodificacion.Start()
            'End If
            'Thread_de_decodificacion = Nothing
            decodificar(sentencia)
        End Set

    End Property
#Region "propiedades del mensaje al task controller"

    Public Property distancia_entre_semillas_surco() As Double()

        Get
            Return las_distancia_entre_semillas_surco
        End Get

        Set(ByVal distancia_entre_semillas_surco As Double())
            las_distancia_entre_semillas_surco = distancia_entre_semillas_surco
        End Set

    End Property

    Public Property distancia_entre_semillas As Double

        Get
            Return las_distancia_entre_semillas
        End Get

        Set(ByVal distancia_entre_las_semillas As Double)
            las_distancia_entre_semillas = distancia_entre_las_semillas
            If Principal.autorizacion_variable <> Principal.dosificacion_variable Then
                For la_vueltita As Byte = 1 To 88
                    las_distancia_entre_semillas_surco(la_vueltita) = las_distancia_entre_semillas
                Next
            End If
        End Set

    End Property

    Public ReadOnly Property mensaje_task_controller As String
        Get
            Return mensaje_task
        End Get
    End Property

#End Region

    'Cantidad de cuerpos
    Public Property cantidad_motores As Integer

        Get
            Return cantidad_de_motores
        End Get

        Set(ByVal motores As Integer)
            cantidad_de_motores = motores
        End Set

    End Property


    'Cantidad de agujeos de la placa de siembra
    Public Property agujeros_de_placa As Integer

        Get
            Return agujeros_de_la_placa
        End Get

        Set(ByVal agujeros_placa As Integer)
            agujeros_de_la_placa = agujeros_placa
        End Set

    End Property

    'posicion del encoder
    Public Property posicion_del_encoder As Integer

        Get
            Return posicion_encoder
        End Get

        Set(ByVal la_posicion_del_encoder As Integer)
            posicion_encoder = la_posicion_del_encoder
        End Set

    End Property

    'z del encoder
    Public Property z_encoder As Double

        Get
            Return z_del_encoder
        End Get

        Set(ByVal el_z_del_encoder As Double)
            z_del_encoder = el_z_del_encoder
        End Set

    End Property

    'pulsos del encoder
    Public Property pulsos_encoder_metro As Integer

        Get
            Return pulsos_del_encoder_metro
        End Get

        Set(ByVal los_pulsos_del_encoder_metro As Integer)
            pulsos_del_encoder_metro = los_pulsos_del_encoder_metro
        End Set

    End Property

    'pulsos del encoder
    Public Property pulsos_encoder As Double

        Get
            Return pulsos_del_encoder
        End Get

        Set(ByVal los_pulsos_del_encoder As Double)
            pulsos_del_encoder = los_pulsos_del_encoder
        End Set

    End Property

    'radio de carga del encoder
    Public Property radio_de_carga As Double

        Get
            Return radio_de_carga_del_encoder
        End Get

        Set(ByVal el_radio_de_carga_del_encoder As Double)
            radio_de_carga_del_encoder = el_radio_de_carga_del_encoder
        End Set

    End Property

    'z de los motores de cuerpo
    Public Property z_motores_cuerpo As Double

        Get
            Return z_cuerpo
        End Get

        Set(ByVal z_de_los_motores_de_cuerpo As Double)
            z_cuerpo = z_de_los_motores_de_cuerpo
        End Set

    End Property

    'pre coeficiente de los motores de cuerpo
    Public Property pre_coeficiente_cuerpos As Double

        Get
            Return el_pre_coeficiente_cuerpos
        End Get

        Set(ByVal pre_coef_cuerpos As Double)
            el_pre_coeficiente_cuerpos = pre_coef_cuerpos
        End Set

    End Property

    'coeficiente de los motores de cuerpo
    Public Property coeficiente_cuerpos As Double

        Get
            Return el_coeficiente_cuerpos
        End Get

        Set(ByVal coef_cuerpos As Double)
            el_coeficiente_cuerpos = coef_cuerpos
        End Set

    End Property

    'z de los motores del eje 1
    Public Property z_eje_1 As Double

        Get
            Return z_del_eje_1
        End Get

        Set(ByVal el_z_del_eje_1 As Double)
            z_del_eje_1 = el_z_del_eje_1
        End Set

    End Property

    'distancia entre surcos del eje 1
    Public Property distancia_surco_eje_1 As Double

        Get
            Return distancia_surco_del_eje_1
        End Get

        Set(ByVal la_distancia_surco_del_eje_1 As Double)
            distancia_surco_del_eje_1 = la_distancia_surco_del_eje_1
        End Set

    End Property

    'pre coeficiente de los motores del eje 1
    Public Property pre_coeficiente_del_eje_1 As Double

        Get
            Return el_pre_coeficiente_del_eje_1
        End Get

        Set(ByVal pre_coef_del_eje_1 As Double)
            el_pre_coeficiente_del_eje_1 = pre_coef_del_eje_1
        End Set

    End Property

    'coeficiente de los motores del eje 1
    Public Property coeficiente_del_eje_1 As Double

        Get
            Return el_coeficiente_del_eje_1
        End Get

        Set(ByVal coef_del_eje_1 As Double)
            el_coeficiente_del_eje_1 = coef_del_eje_1
        End Set

    End Property

    'z de los motores del eje 2
    Public Property z_eje_2 As Double

        Get
            Return z_del_eje_2
        End Get

        Set(ByVal el_z_del_eje_2 As Double)
            z_del_eje_2 = el_z_del_eje_2
        End Set

    End Property

    'distancia entre surcos del eje 2
    Public Property distancia_surco_eje_2 As Double

        Get
            Return distancia_surco_del_eje_2
        End Get

        Set(ByVal la_distancia_surco_del_eje_2 As Double)
            distancia_surco_del_eje_2 = la_distancia_surco_del_eje_2
        End Set

    End Property

    'pre coeficiente de los motores del eje 2
    Public Property pre_coeficiente_del_eje_2 As Double

        Get
            Return el_pre_coeficiente_del_eje_2
        End Get

        Set(ByVal pre_coef_del_eje_2 As Double)
            el_pre_coeficiente_del_eje_2 = pre_coef_del_eje_2
        End Set

    End Property

    'pre coeficiente de los motores del eje 2
    Public Property coeficiente_del_eje_2 As Double

        Get
            Return el_coeficiente_del_eje_2
        End Get

        Set(ByVal coef_del_eje_2 As Double)
            el_coeficiente_del_eje_2 = coef_del_eje_2
        End Set

    End Property

    'z de los motores del eje 3
    Public Property z_eje_3 As Double

        Get
            Return z_del_eje_3
        End Get

        Set(ByVal el_z_del_eje_3 As Double)
            z_del_eje_3 = el_z_del_eje_3
        End Set

    End Property

    'distancia entre surcos del eje 3
    Public Property distancia_surco_eje_3 As Double

        Get
            Return distancia_surco_del_eje_3
        End Get

        Set(ByVal la_distancia_surco_del_eje_3 As Double)
            distancia_surco_del_eje_3 = la_distancia_surco_del_eje_3
        End Set

    End Property

    'pre coeficiente de los motores del eje 3
    Public Property pre_coeficiente_del_eje_3 As Double

        Get
            Return el_pre_coeficiente_del_eje_3
        End Get

        Set(ByVal pre_coef_del_eje_3 As Double)
            el_pre_coeficiente_del_eje_3 = pre_coef_del_eje_3
        End Set

    End Property

    'coeficiente de los motores del eje 3
    Public Property coeficiente_del_eje_3 As Double

        Get
            Return el_coeficiente_del_eje_3
        End Get

        Set(ByVal coef_del_eje_3 As Double)
            el_coeficiente_del_eje_3 = coef_del_eje_3
        End Set

    End Property

    'z de los motores del eje 4
    Public Property z_eje_4 As Double

        Get
            Return z_del_eje_4
        End Get

        Set(ByVal el_z_del_eje_4 As Double)
            z_del_eje_4 = el_z_del_eje_4
        End Set

    End Property

    'distancia entre surcos del eje 4
    Public Property distancia_surco_eje_4 As Double

        Get
            Return distancia_surco_del_eje_4
        End Get

        Set(ByVal la_distancia_surco_del_eje_4 As Double)
            distancia_surco_del_eje_4 = la_distancia_surco_del_eje_4
        End Set

    End Property

    'pre coeficiente de los motores del eje 4
    Public Property pre_coeficiente_del_eje_4 As Double

        Get
            Return el_pre_coeficiente_del_eje_4
        End Get

        Set(ByVal pre_coef_del_eje_4 As Double)
            el_pre_coeficiente_del_eje_4 = pre_coef_del_eje_4
        End Set

    End Property

    'coeficiente de los motores del eje 4
    Public Property coeficiente_del_eje_4 As Double

        Get
            Return el_coeficiente_del_eje_4
        End Get

        Set(ByVal coef_del_eje_4 As Double)
            el_coeficiente_del_eje_4 = coef_del_eje_4
        End Set

    End Property

    'Define si hay uno o dos hileras en la configuracion de la sembradora
    Public Property una_hilera As Boolean

        Get
            Return una_sola_hilera
        End Get

        Set(ByVal unahilera As Boolean)
            una_sola_hilera = unahilera
        End Set

    End Property

    'define si los cuerpos pares van en la hilera uno o en la dos
    Public Property pares_hilera_uno As Boolean

        Get
            Return pares_en_hilera_uno
        End Get

        Set(ByVal pares_h_uno As Boolean)
            pares_en_hilera_uno = pares_h_uno
        End Set

    End Property


    'define si la hilera uno está habilitada
    Public Property hilera_uno_habilitada As Boolean

        Get
            Return hilera_uno_esta_habilitada
        End Get

        Set(ByVal hilera_2_habilitada As Boolean)
            hilera_uno_esta_habilitada = hilera_2_habilitada
        End Set

    End Property

    'define si la hilera dos está habilitada
    Public Property hilera_dos_habilitada As Boolean

        Get
            Return hilera_dos_esta_habilitada
        End Get

        Set(ByVal hilera_2_habilitada As Boolean)
            hilera_dos_esta_habilitada = hilera_2_habilitada
        End Set

    End Property

    'define la x de los motores de eje
    Public Property motor_de_giro_de_eje_x() As Double()

        Get
            Return motor_giro_eje_x
        End Get

        Set(ByVal motores_de_giro_de_ejes_x As Double())
            motor_giro_eje_x = motores_de_giro_de_ejes_x
        End Set

    End Property

    'define la y de los motores de eje
    Public Property motor_de_giro_de_eje_y() As Double()

        Get
            Return motor_giro_eje_y
        End Get

        Set(ByVal motores_de_giro_de_ejes_y As Double())
            motor_giro_eje_y = motores_de_giro_de_ejes_y
        End Set

    End Property

    'define el ancho de trabajo de los motores de eje
    Public Property motor_de_giro_de_eje_ancho_de_trabajo() As Integer()

        Get
            Return motor_giro_eje_ancho_trabajo
        End Get

        Set(ByVal motores_de_giro_de_ejes_ancho_de_trabajo As Integer())
            motor_giro_eje_ancho_trabajo = motores_de_giro_de_ejes_ancho_de_trabajo
        End Set

    End Property



    'define la x de los motores de eje
    Public Property motor_de_cuerpo_x() As Double()

        Get
            Return motor_cuerpo_x
        End Get

        Set(ByVal motores_de_cuerpos_x As Double())
            motor_cuerpo_x = motores_de_cuerpos_x
        End Set

    End Property

    'define la y de los motores de eje
    Public Property motor_de_cuerpo_y() As Double()

        Get
            Return motor_cuerpo_y
        End Get

        Set(ByVal motores_de_cuerpos_y As Double())
            motor_cuerpo_y = motores_de_cuerpos_y
        End Set

    End Property

    'define el ancho de trabajo de los motores de eje
    Public Property motor_de_cuerpo_ancho_de_trabajo() As Integer()

        Get
            Return motor_cuerpo_ancho_trabajo
        End Get

        Set(ByVal motores_de_cuerpos_ancho_de_trabajo As Integer())
            motor_cuerpo_ancho_trabajo = motores_de_cuerpos_ancho_de_trabajo
        End Set

    End Property

    'Define la posicion y de la hilera de ejes 4
    Public Property y_hilera_eje_4 As Integer

        Get
            Return la_y_hilera_eje_4
        End Get

        Set(ByVal es_la_y_hilera_eje_4 As Integer)
            la_y_hilera_eje_4 = es_la_y_hilera_eje_4
        End Set

    End Property

    'Define la posicion x de la hilera de ejes 4
    Public Property x_hilera_eje_4 As Integer

        Get
            Return la_x_hilera_eje_4
        End Get

        Set(ByVal es_la_x_hilera_eje_4 As Integer)
            la_x_hilera_eje_4 = es_la_x_hilera_eje_4
        End Set

    End Property

    'Define el ancho de trabajo de los motores de la hilera de ejes 4
    Public Property ancho_de_trabajo_hilera_eje_4 As Integer

        Get
            Return el_ancho_de_trabajo_hilera_eje_4
        End Get

        Set(ByVal es_el_ancho_de_trabajo_hilera_eje_4 As Integer)
            el_ancho_de_trabajo_hilera_eje_4 = es_el_ancho_de_trabajo_hilera_eje_4
        End Set

    End Property

    'Define la posicion y de la hilera de ejes 3
    Public Property y_hilera_eje_3 As Integer

        Get
            Return la_y_hilera_eje_3
        End Get

        Set(ByVal es_la_y_hilera_eje_3 As Integer)
            la_y_hilera_eje_3 = es_la_y_hilera_eje_3
        End Set

    End Property

    'Define la posicion x de la hilera de ejes 3
    Public Property x_hilera_eje_3 As Integer

        Get
            Return la_x_hilera_eje_3
        End Get

        Set(ByVal es_la_x_hilera_eje_3 As Integer)
            la_x_hilera_eje_3 = es_la_x_hilera_eje_3
        End Set

    End Property

    'Define el ancho de trabajo de los motores de la hilera de ejes 3
    Public Property ancho_de_trabajo_hilera_eje_3 As Integer

        Get
            Return el_ancho_de_trabajo_hilera_eje_3
        End Get

        Set(ByVal es_el_ancho_de_trabajo_hilera_eje_3 As Integer)
            el_ancho_de_trabajo_hilera_eje_3 = es_el_ancho_de_trabajo_hilera_eje_3
        End Set

    End Property

    'Define la posicion y de la hilera de ejes 2
    Public Property y_hilera_eje_2 As Integer

        Get
            Return la_y_hilera_eje_2
        End Get

        Set(ByVal es_la_y_hilera_eje_2 As Integer)
            la_y_hilera_eje_2 = es_la_y_hilera_eje_2
        End Set

    End Property

    'Define la posicion x de la hilera de ejes 2
    Public Property x_hilera_eje_2 As Integer

        Get
            Return la_x_hilera_eje_2
        End Get

        Set(ByVal es_la_x_hilera_eje_2 As Integer)
            la_x_hilera_eje_2 = es_la_x_hilera_eje_2
        End Set

    End Property

    'Define el ancho de trabajo de los motores de la hilera de ejes 2
    Public Property ancho_de_trabajo_hilera_eje_2 As Integer

        Get
            Return el_ancho_de_trabajo_hilera_eje_2
        End Get

        Set(ByVal es_el_ancho_de_trabajo_hilera_eje_2 As Integer)
            el_ancho_de_trabajo_hilera_eje_2 = es_el_ancho_de_trabajo_hilera_eje_2
        End Set

    End Property

    'Define la posicion y de la hilera de ejes 1
    Public Property y_hilera_eje_1 As Integer

        Get
            Return la_y_hilera_eje_1
        End Get

        Set(ByVal es_la_y_hilera_eje_1 As Integer)
            la_y_hilera_eje_1 = es_la_y_hilera_eje_1
        End Set

    End Property

    'Define la posicion x de la hilera de ejes 1
    Public Property x_hilera_eje_1 As Integer

        Get
            Return la_x_hilera_eje_1
        End Get

        Set(ByVal es_la_x_hilera_eje_1 As Integer)
            la_x_hilera_eje_1 = es_la_x_hilera_eje_1
        End Set

    End Property

    

    'Define el ancho de trabajo de los motores de la hilera de ejes 1
    Public Property ancho_de_trabajo_hilera_eje_1 As Integer

        Get
            Return el_ancho_de_trabajo_hilera_eje_1
        End Get

        Set(ByVal es_el_ancho_de_trabajo_hilera_eje_1 As Integer)
            el_ancho_de_trabajo_hilera_eje_1 = es_el_ancho_de_trabajo_hilera_eje_1
        End Set

    End Property

    'Define la posicion y de la hilera de cuerpos 1
    Public Property y_hilera_cuerpo_1 As Integer

        Get
            Return la_y_hilera_cuerpo_1
        End Get

        Set(ByVal es_la_y_hilera_cuerpo_1 As Integer)
            la_y_hilera_cuerpo_1 = es_la_y_hilera_cuerpo_1
            Principal.cinematico.y_de_la_hilera_uno = es_la_y_hilera_cuerpo_1
        End Set

    End Property

    'Define el ancho de trabajo de los motores de la hilera de cuerpos 1
    Public Property ancho_de_trabajo_hilera_cuerpo_1 As Integer

        Get
            Return el_ancho_de_trabajo_hilera_cuerpo_1
        End Get

        Set(ByVal es_el_ancho_de_trabajo_hilera_cuerpo_1 As Integer)
            el_ancho_de_trabajo_hilera_cuerpo_1 = es_el_ancho_de_trabajo_hilera_cuerpo_1
        End Set

    End Property

    'Define la posicion y de la hilera de cuerpos 2
    Public Property y_hilera_cuerpo_2 As Integer

        Get
            Return la_y_hilera_cuerpo_2
        End Get

        Set(ByVal es_la_y_hilera_cuerpo_2 As Integer)
            la_y_hilera_cuerpo_2 = es_la_y_hilera_cuerpo_2
            Principal.cinematico.y_de_la_hilera_dos = es_la_y_hilera_cuerpo_2
        End Set

    End Property

    'Define el ancho de trabajo de los motores de la hilera de cuerpos 2
    Public Property ancho_de_trabajo_hilera_cuerpo_2 As Integer

        Get
            Return el_ancho_de_trabajo_hilera_cuerpo_2
        End Get

        Set(ByVal es_el_ancho_de_trabajo_hilera_cuerpo_2 As Integer)
            el_ancho_de_trabajo_hilera_cuerpo_2 = es_el_ancho_de_trabajo_hilera_cuerpo_2
        End Set

    End Property

    'define el ancho de trabajo de los motores de eje
    Public Property distancia_enganche_centro_eje_giro As Double

        Get
            Return distancia_enganche_eje_giro
        End Get

        Set(ByVal distancia_enganche_eje_de_giro As Double)
            distancia_enganche_eje_giro = distancia_enganche_eje_de_giro
        End Set

    End Property


    'define la habilitacion / deshabiltacion de los 40 sensores de giro
    Public Property motor_de_giro_de_eje_habilitado() As Boolean()

        Get
            Return motor_giro_eje_habilitado
        End Get

        Set(ByVal motores_de_giro_de_ejes_habilitados As Boolean())
            motor_giro_eje_habilitado = motores_de_giro_de_ejes_habilitados
        End Set

    End Property

    'define la habilitacion /deshabilitacion de los 90 motores de cuerpo
    Public Property motor_siembra_activo() As Boolean()

        Get
            Return activo
        End Get

        Set(ByVal el_motor_activo As Boolean())
            activo = el_motor_activo
        End Set

    End Property

    'define los pulsos por vuelta
    Public Property pulsos_por_vuelta_motores_eje() As Double()

        Get
            Return pulsos
        End Get

        Set(ByVal pulsos_por_vuelta As Double())
            pulsos = pulsos_por_vuelta
        End Set

    End Property

    'pulsos por vuelta de los motores de cuerpo
    Public Property pulsos_por_vuelta_motores_cuerpos As Double

        Get
            Return pulsos_motores_cuerpos
        End Get

        Set(ByVal pulsos_x_vuelta_motores_cuerpos As Double)
            pulsos_motores_cuerpos = pulsos_x_vuelta_motores_cuerpos
        End Set

    End Property


    'define el nombre de la máquina
    Public Property nombre_maquina As String

        Get
            Return nombre
        End Get

        Set(ByVal nombre_de_la_maquina As String)
            nombre = nombre_de_la_maquina
        End Set

    End Property

    'define el nombre de la configuración de la máquina
    Public Property nombre_configuracion_maquina As String

        Get
            Return nombre_configuracion
        End Get

        Set(ByVal nombre_configuracion_de_la_maquina As String)
            nombre_configuracion = nombre_configuracion_de_la_maquina
        End Set

    End Property

    'define los kilos por hectarea
    Public Property kilos_hectarea() As Double()

        Get
            Return kilos
        End Get

        Set(ByVal kilos_por_hectarea As Double())
            kilos = kilos_por_hectarea
        End Set

    End Property

    'define gramos por vuelta
    Public Property gramos_vuelta() As Double()

        Get
            Return gramos
        End Get

        Set(ByVal gramos_por_vuelta As Double())
            gramos = gramos_por_vuelta
        End Set

    End Property

    'determina si esta habilitada correccion de curvas
    Public Property correccion_curvas As Boolean
        Get
            Return correccion_de_las_curvas
        End Get
        Set(la_correccion_curvas As Boolean)
            correccion_de_las_curvas = la_correccion_curvas
        End Set

    End Property

    Public Property coeficiente_de_curva() As Double()

        Get
            Return el_coeficiente_de_curva
        End Get

        Set(ByVal es_el_coeficiente_de_curva As Double())
            el_coeficiente_de_curva = es_el_coeficiente_de_curva

        End Set

    End Property

    'Define si los motores de paso de semilla estan habilitados
    Public Property motor_habilitado() As Boolean()

        Get
            Return estado_de_habilitacion_del_motor
        End Get

        Set(ByVal motor_habilitado As Boolean())
            estado_de_habilitacion_del_motor = motor_habilitado
            estado_de_habilitacion_del_motor_temporal = motor_habilitado
        End Set

    End Property

    'Define si los motores de paso de semilla estan habilitados
    Public Property motor_habilitado_temporal() As Boolean()

        Get
            Return estado_de_habilitacion_del_motor_temporal
        End Get

        Set(ByVal motor_habilitado_temporal As Boolean())
            estado_de_habilitacion_del_motor_temporal = motor_habilitado_temporal
        End Set

    End Property


    Public ReadOnly Property estado_motor() As String()
        Get
            Return indice_estado_del_motor
        End Get
    End Property






    'determina si esta habilitada la siembra variable
    Public Property variable_habilitada As Boolean
        Get
            Return la_variable_habilitada
        End Get
        Set(variable_esta_habilitada As Boolean)
            la_variable_habilitada = variable_esta_habilitada
        End Set

    End Property

    'estado de la conexion
    Public ReadOnly Property desconexion() As Boolean

        Get
            Return esta_desconectado
        End Get

    End Property


    Public Property mensaje_motores As String
        Get
            Return mensaje_mot
        End Get
        Set(ByVal men_motores As String)
            mensaje_mot = men_motores
        End Set
    End Property

    Private Sub codificar()
        Try



            Dim mensaje_salida As String = ""
            Dim mensaje_salida_temporal As String = ""

            'Numero Hexa de 2 digitos (semillas prescriptas)


            mensaje_salida_temporal = CStr(Hex(CLng((distancia_entre_semillas * 10))))
            If mensaje_salida_temporal.Length = 2 Then mensaje_salida_temporal = "00" & mensaje_salida_temporal
            If mensaje_salida_temporal.Length = 2 Then mensaje_salida_temporal = "0" & mensaje_salida_temporal
            'Agrega el texto a la cadena
            mensaje_salida = mensaje_salida & mensaje_salida_temporal
            'Agrega el texto a la cadena
            mensaje_salida = mensaje_salida & mensaje_salida_temporal

            mensaje_salida = "L" & mensaje_salida & "Z"

            mensaje_task = mensaje_salida

        Catch
        End Try
    End Sub
    Private Sub decodificar(deco)
        Dim timestart As DateTime = Now
        Try
            If Not deco = "" Then

                If deco.Length = 13 Then
                    If deco.Substring(0, 1) = "L" Or deco.Substring(deco.Length - 2, 1) = "Z" Then

                        Try
                            Dim mensaje_retornado As String = ""
                            mensaje_retornado = deco.Substring(1, deco.Length - 1)
                            mensaje_retornado = mensaje_retornado.Substring(0, mensaje_retornado.Length - 2)
                            'aca procesa el mensaje
                            Dim elmotor As Byte = Convert.ToInt32(mensaje_retornado.Substring(0, 2), 16)
                            motor(elmotor) = mensaje_retornado.Substring(2, mensaje_retornado.Length - 2)
                            motor_reintentos(elmotor) = 0
                            motor_estado(elmotor) = False

                            RaiseEvent sentencia_motores_recibida()
                        Catch
                        End Try
                        Try
                            ClearMemory()
                        Catch
                        End Try

                    Else
                        'al mensaje le faltan los caracteres de inicio y fin
                    End If
                Else
                    'El mensaje no tiene el tamaño adecuado
                End If
            Else
                'El mensaje está vacio
            End If
        Catch ex As Exception
            Dim hhgfhfg As Boolean = True
            hhgfhfg = Nothing
        End Try
    End Sub


    ' The event handler for the Timer.Elapsed event.  
    Private Sub OnTimedEvent(source As Object, e As ElapsedEventArgs)
        If Age <> #12:00:00 AM# Then
            If (Now - Age).TotalSeconds > 2 Then

                RaiseEvent desconectado()
                esta_desconectado = True

            End If
        End If
        'If Not Thread_de_decodificacion.ThreadState = ThreadState.Running Then
        'Thread_de_decodificacion.Start()
        'End If
        Try
            ClearMemory()
        Catch ex As Exception

        End Try

    End Sub
    'Funcion de liberacion de memoria
    Private Sub ClearMemory()

        Try

            Dim Mem As Process
            Mem = Process.GetCurrentProcess()
            SetProcessWorkingSetSize(Mem.Handle, -2, -2)

        Catch ex As Exception
            'Control de errores
        End Try

    End Sub

#Region "IDisposable Support"

    Private disposedValue As Boolean ' Para detectar llamadas redundantes



    ' IDisposable

    Protected Overridable Sub Dispose(disposing As Boolean)

        If Not Me.disposedValue Then

            If disposing Then
                aTimer.Dispose()
                ' TODO: eliminar estado administrado (objetos administrados).

            End If



            ' TODO: liberar recursos no administrados (objetos no administrados) e invalidar Finalize() below.

            ' TODO: Establecer campos grandes como Null.

        End If

        Me.disposedValue = True

    End Sub



    ' TODO: invalidar Finalize() sólo si la instrucción Dispose(ByVal disposing As Boolean) anterior tiene código para liberar recursos no administrados.

    Protected Overrides Sub Finalize()

        ' No cambie este código. Ponga el código de limpieza en la instrucción Dispose(ByVal disposing As Boolean) anterior.

        Dispose(False)

        MyBase.Finalize()

    End Sub



    ' Visual Basic agregó este código para implementar correctamente el modelo descartable.

    Public Sub Dispose() Implements IDisposable.Dispose

        ' No cambie este código. Coloque el código de limpieza en Dispose (ByVal que se dispone como Boolean).

        Dispose(True)

        'GC.SuppressFinalize(Me)

    End Sub

#End Region


End Class
