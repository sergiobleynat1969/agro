Imports System.Threading
Imports System.Timers
Public Class Sembradora
    Implements IDisposable
    Public Event desconectado()
    'Declaración de la API para liberar memoria
    Private Declare Auto Function SetProcessWorkingSetSize Lib "kernel32.dll" (ByVal procHandle As IntPtr, ByVal min As Int32, ByVal max As Int32) As Boolean
    Private Age As DateTime
    Private aTimer As System.Timers.Timer
    Private esta_desconectado As Boolean = True

    Private el_sim_clavado As Boolean = False
    Private el_sim_velocidad As Boolean = False
    Private la_velocidad_simulada As Double = 0
    Private distancia_recorrida_encoder_s As Double = 0
    Private el_coeficiente_de_curva(121) As Double

    Private cantidad_de_cuerpos As Integer
    Private distancia_entre_los_cuerpos As Double
    Private agujeros_de_la_placa As Integer
    Private distancia_enganche_al_eje As Double
    Private una_sola_hilera As Boolean
    Private pares_en_hilera_uno As Boolean
    Private hilera_uno_es_planteo As Boolean
    Private hilera_uno_esta_habilitada As Boolean
    Private hilera_dos_es_planteo As Boolean
    Private hilera_dos_esta_habilitada As Boolean
    Private sensor_giro_habilitado(33) As Boolean
    Private sensor_giro_habilitado_temporal(33) As Boolean
    Private planteo(91) As Boolean
    Private activo(91) As Boolean
    Private activo_temporal(91) As Boolean
    Private nombre As String
    Private nombre_configuracion As String
    Private pulsos(5) As Double
    Private vueltas(5) As Double
    Private vueltas_modulo(33) As Double
    Private tarea_eje(5) As String
    Private ver_indice_calidad_siembra As Boolean
    Private ver_semillas_por_metro As Boolean
    Private ver_planteos_multiples As Boolean
    Private ver_planteos_fallidos As Boolean
    Private ver_panel_indicadores As Boolean
    Private ver_las_barras As Boolean
    Private alarma_semillas_metro As Boolean
    Private alarma_semillas_metro_porcentaje As Byte
    Private alerta_semillas_metro_porcentaje As Byte
    Private Lista_alarma_semillas_metro As New List(Of Byte)
    Private Lista_alarma_semillas_metro_limpieza As New List(Of Byte)
    Private Lista_alarma_semillas_metro_comparacion As New List(Of Byte)
    Private alarma_indice_calidad_siembra As Boolean
    Private alarma_indice_calidad_siembra_porcentaje As Byte
    Private alerta_indice_calidad_siembra_porcentaje As Byte
    Private Lista_alarma_indice_calidad_siembra As New List(Of Byte)
    Private Lista_alarma_indice_calidad_siembra_limpieza As New List(Of Byte)
    Private Lista_alarma_indice_calidad_siembra_comparacion As New List(Of Byte)
    Private alarma_indice_fallos As Boolean
    Private alarma_indice_fallos_porcentaje As Byte
    Private alerta_indice_fallos_porcentaje As Byte
    Private Lista_alarma_indice_fallos As New List(Of Byte)
    Private Lista_alarma_indice_fallos_limpieza As New List(Of Byte)
    Private Lista_alarma_indice_fallos_comparacion As New List(Of Byte)
    Private alarma_indice_multiples As Boolean
    Private alarma_indice_multiples_porcentaje As Byte
    Private alerta_indice_multiples_porcentaje As Byte
    Private Lista_alarma_indice_multiples As New List(Of Byte)
    Private Lista_alarma_indice_multiples_limpieza As New List(Of Byte)
    Private Lista_alarma_indice_multiples_comparacion As New List(Of Byte)
    Private alarma_hilera(5) As Boolean
    Private alarma_hilera_porcentaje(5) As Byte
    Private alerta_hilera_porcentaje(5) As Byte
    Private Lista_alarma_sensor_hilera1 As New List(Of Byte)
    Private Lista_alarma_sensor_hilera2 As New List(Of Byte)
    Private Lista_alarma_sensor_hilera3 As New List(Of Byte)
    Private Lista_alarma_sensor_hilera4 As New List(Of Byte)
    Private Lista_alarma_sensor_hilera_limpieza As New List(Of Byte)
    Private Lista_alarma_sensor_hilera1_comparacion As New List(Of Byte)
    Private Lista_alarma_sensor_hilera2_comparacion As New List(Of Byte)
    Private Lista_alarma_sensor_hilera3_comparacion As New List(Of Byte)
    Private Lista_alarma_sensor_hilera4_comparacion As New List(Of Byte)

    'listados de los textos e alarmas
    Private listado_alarmas_eje(5) As String
    Private listado_alarmas_semillas As String
    Private listado_alarmas_dobles As String
    Private listado_alarmas_fallos As String
    Private listado_alarmas_calidad_alimentacion As String
    'Private listados de los textos de las alertas
    Private listado_alertas_eje(5) As String
    Private listado_alertas_semillas As String
    Private listado_alertas_dobles As String
    Private listado_alertas_fallos As String
    Private listado_alertas_calidad_alimentacion As String
    'TEMPORALES
    'listados de los textos e alarmas
    Private listado_alarmas_eje2(5) As String
    Private listado_alarmas_semillas2 As String
    Private listado_alarmas_dobles2 As String
    Private listado_alarmas_fallos2 As String
    Private listado_alarmas_calidad_alimentacion2 As String
    'Private listados de los textos de las alertas
    Private listado_alertas_eje2(5) As String
    Private listado_alertas_semillas2 As String
    Private listado_alertas_dobles2 As String
    Private listado_alertas_fallos2 As String
    Private listado_alertas_calidad_alimentacion2 As String
    Private disparar_alarmas As Boolean = False
    Private disparar_alarmas_condicionado As Boolean = False
    Private ver_alarmas As Boolean
    Private ver_alertas As Boolean
    Private hay_alarmas_temp As Boolean
    Private hay_alertas_temp As Boolean
    Private encender_el_beeper As Boolean
    Private el_beeper_habilitado As Boolean
    Private la_voz_habilitada As Boolean
    Private el_menu_visible As Boolean
    Private la_variable_habilitada As Boolean
    Private la_frase_de_alarmas As String
    Private eje_esta_habilitado(5) As Boolean
    Private eje_esta_habilitado_temporal(5) As Boolean
    Private velocidad_minima As Double
    Private velocidad_minima_activada As Boolean
    Private velocidad_maxima As Double
    Private velocidad_maxima_activada As Boolean
    Private filtro As Boolean


    Private promedios As Boolean
    Private la_velocidad As Double
    Private valor_ecus_cuerpo(18) As String
    Private valor_ecus_modulo(8) As String
    Private bytes_recibidos As Integer
    Private mensaje As String
    Private estado_de_habilitacion_del_sensor(91) As Boolean
    Private semillas_independientes(91) As Integer 'se usa para contar las semillas y saber si la maquina esta sembrando
    Private semillas_totales_surco(91) As String
    Private semillas_por_metro_surco(91) As String
    Private totales_d_surco(91) As String
    Private indice_d_surco(91) As String
    Private totales_m_surco(91) As String
    Private indice_m_surco(91) As String
    Private totales_singularidades_surco(91) As String
    Private indice_c_surco(91) As String
    Private indice_a_surco(91) As String
    Private indice_fertilizante_en_linea_surco(91) As String
    Private indice_fertilizante_lateral_surco(91) As String
    Public indice_estado_del_sensor(91) As String
    Private semillas_por_hectarea(91) As String
    Private estado_del_sensor(91) As String
    Private fertilizante_en_linea_surco(91) As String
    Private fertilizante_lateral_surco(91) As String
    Private velocidad_del_cuerpo(91) As String
    Private desviacion_del_espaciado(91) As String


    Private lista_semillas_totales_surco As New List(Of List(Of Double))
    Private lista_totales_d_surco As New List(Of List(Of Double))
    Private lista_totales_m_surco As New List(Of List(Of Double))
    Private lista_indice_c_surco As New List(Of List(Of Double))
    Private lista_fertilizante_en_linea_surco As New List(Of List(Of Double))
    Private lista_fertilizante_lateral_surco As New List(Of List(Of Double))
    Private lista_estado_del_sensor As New List(Of List(Of Double))
    Private lista_velocidad_del_cuerpo As New List(Of List(Of Double))
    Private Lista_altura_tolva_semillas As New List(Of List(Of Double))
    Private Lista_altura_tolva_fertilizante_en_linea As New List(Of List(Of Double))
    Private Lista_altura_tolva_fertilizante_lateral As New List(Of List(Of Double))
    Private lista_total_velocidad_maquina_instantanea As New List(Of Double)
    Private lista_total_velocidad_maquina As New List(Of Double)
    Private lista_semillas_totales_maquina As New List(Of Double)
    Private lista_semillas_por_metro_maquina As New List(Of Double)
    Private Lista_total_d_maquina As New List(Of Double)
    Private Lista_indice_d_maquina As New List(Of Double)
    Private Lista_total_m_maquina As New List(Of Double)
    Private Lista_indice_m_maquina As New List(Of Double)
    Private Lista_total_a_maquina As New List(Of Double)
    Private Lista_indice_a_maquina As New List(Of Double)
    Private Lista_indice_c_maquina As New List(Of Double)


    Private semillas_por_metro_maquina As String = "00.0"
    Private indice_d_maquina As String = "00.0"
    Private indice_m_maquina As String = "00.0"
    Private indice_a_maquina As String = "00.0"
    Private indice_c_maquina As String = "00.0"
    Private mayor_semillas_por_metro_maquina As String = "00.0"
    Private mayor_indice_d_maquina As String = "00.0"
    Private mayor_indice_m_maquina As String = "00.0"
    Private mayor_indice_a_maquina As String = "00.0"
    Private mayor_indice_c_maquina As String = "00.0"
    Private cuerpo_mayor_semillas_por_metro_maquina As String = "00"
    Private cuerpo_mayor_indice_d_maquina As String = "00"
    Private cuerpo_mayor_indice_m_maquina As String = "00"
    Private cuerpo_mayor_indice_a_maquina As String = "00"
    Private cuerpo_mayor_indice_c_maquina As String = "00"
    Private menor_semillas_por_metro_maquina As String = "00.0"
    Private menor_indice_d_maquina As String = "00.0"
    Private menor_indice_m_maquina As String = "00.0"
    Private menor_indice_a_maquina As String = "00.0"
    Private menor_indice_c_maquina As String = "00.0"
    Private cuerpo_menor_semillas_por_metro_maquina As String = "00"
    Private cuerpo_menor_indice_d_maquina As String = "00"
    Private cuerpo_menor_indice_m_maquina As String = "00"
    Private cuerpo_menor_indice_a_maquina As String = "00"
    Private cuerpo_menor_indice_c_maquina As String = "00"
    Private semillas_por_hectarea_maquina As String = "00"


    Private valores_pin_de_carga_surco_estado(9)() As String
    Private lista_valores_pin_de_carga_surco_estado(32) As List(Of Double)
    Private valor_giro_eje_siembra(8) As Integer
    Private valor_giro_eje_fertilizacion_en_linea(8) As Integer
    Private valor_giro_eje_fertilizacion_lateral(8) As Integer
    Private valor_giro_palier(8) As Integer
    Private valor_altura_tolva_semillas(8) As Integer
    Private valor_altura_tolva_fertilizacion_en_linea(8) As Integer
    Private valor_altura_tolva_fertilizacion_lateral(8) As Integer
    Private valor_maximo_eje_x_acelerometro(8) As Integer
    Private valor_promedio_eje_x_acelerometro(8) As Integer
    Private valor_maximo_eje_y_acelerometro(8) As Integer
    Private valor_promedio_eje_y_acelerometro(8) As Integer
    Private valor_maximo_eje_z_acelerometro(8) As Integer
    Private valor_promedio_eje_z_acelerometro(8) As Integer
    Private cantidad_modulos_sembradora As Byte = 8

    Private las_semillas_prescriptas As Double
    Private las_semillas_prescriptas_surco(91) As Double
    Private umbral As Integer
    Private segundos_a_promediar As Integer

    Private coeficiente_ajuste_pulsos_cardan As Double

    Private lista_pulsos_cardan As New List(Of Integer)
    Private lista_pulsos_gps As New List(Of Double)
    Private velocidad_cardan_prom_ms As Double
    Private velocidad_cardan_prom_kmh As Double
    Private velocidad_cardan_ms As Double
    Private velocidad_cardan_kmh As Double
    Private velocidad_gps_ms As Double
    Private velocidad_gps_kmh As Double
    Private velocidad_gps_prom_ms As Double
    Private velocidad_gps_prom_kmh As Double
    Private promediado As Boolean
    Private pasar_velocidad As Boolean
    Private velocidad_gps As Double
    Private mensaje_task As String
    Dim siembra As Boolean
    Private sentencia_sembradora As String
    Public Event sentencia_sembradora_recibida()

    Public Sub New()

        ' Create a timer with a two second interval.
        aTimer = New System.Timers.Timer(2000)
        ' Hook up the Elapsed event for the timer.  
        AddHandler aTimer.Elapsed, AddressOf OnTimedEvent
        aTimer.Enabled = True

        'crea las noventa listas
        Dim lista_de_bytes As New List(Of Byte)
        For numero_de_lista = 1 To 91
            Dim lista_semillas As New List(Of Double)
            lista_semillas_totales_surco.Add(lista_semillas)
            lista_semillas = Nothing

            Dim totales_d As New List(Of Double)
            lista_totales_d_surco.Add(totales_d)
            totales_d = Nothing

            Dim totales_m As New List(Of Double)
            lista_totales_m_surco.Add(totales_m)
            totales_m = Nothing

            Dim totales_c As New List(Of Double)
            lista_indice_c_surco.Add(totales_c)
            totales_c = Nothing

            Dim fertilizante_en_linea_surco As New List(Of Double)
            lista_fertilizante_en_linea_surco.Add(fertilizante_en_linea_surco)
            fertilizante_en_linea_surco = Nothing

            Dim fertilizante_lateral_surco As New List(Of Double)
            lista_fertilizante_lateral_surco.Add(fertilizante_lateral_surco)
            fertilizante_lateral_surco = Nothing

            Dim estado_del_sensor As New List(Of Double)
            lista_estado_del_sensor.Add(estado_del_sensor)
            estado_del_sensor = Nothing

            Dim velocidad_del_cuerpo As New List(Of Double)
            lista_velocidad_del_cuerpo.Add(velocidad_del_cuerpo)
            velocidad_del_cuerpo = Nothing
            Dim elbyte As New Byte
            Lista_alarma_semillas_metro.Add(elbyte)
            Dim elbyte2 As New Byte
            Lista_alarma_semillas_metro_limpieza.Add(elbyte2)
            Dim elbyte3 As New Byte
            Lista_alarma_semillas_metro_comparacion.Add(elbyte3)
            Lista_alarma_indice_calidad_siembra.Add(elbyte)
            Lista_alarma_indice_calidad_siembra_limpieza.Add(elbyte2)
            Lista_alarma_indice_calidad_siembra_comparacion.Add(elbyte3)
            Lista_alarma_indice_fallos.Add(elbyte)
            Lista_alarma_indice_fallos_limpieza.Add(elbyte2)
            Lista_alarma_indice_fallos_comparacion.Add(elbyte3)
            Lista_alarma_indice_multiples.Add(elbyte)
            Lista_alarma_indice_multiples_limpieza.Add(elbyte2)
            Lista_alarma_indice_multiples_comparacion.Add(elbyte3)
            lista_de_bytes.Add(elbyte)

            If numero_de_lista <= 9 Then

                Lista_alarma_sensor_hilera_limpieza.Add(elbyte2)
                Lista_alarma_sensor_hilera1.Add(elbyte)
                Lista_alarma_sensor_hilera1_comparacion.Add(elbyte3)
                Lista_alarma_sensor_hilera2.Add(elbyte)
                Lista_alarma_sensor_hilera2_comparacion.Add(elbyte3)
                Lista_alarma_sensor_hilera3.Add(elbyte)
                Lista_alarma_sensor_hilera3_comparacion.Add(elbyte3)
                Lista_alarma_sensor_hilera4.Add(elbyte)
                Lista_alarma_sensor_hilera4_comparacion.Add(elbyte3)
                For los_modulos = 1 To 5
                    'valores_pin_de_carga_surco_estado(numero_de_lista) = New String() {}
                Next

                Dim altura_de_la_tolva_semillas As New List(Of Double)
                Lista_altura_tolva_semillas.Add((altura_de_la_tolva_semillas))
                altura_de_la_tolva_semillas = Nothing

                Dim altura_de_la_tolva_fertilizante_en_linea As New List(Of Double)
                Lista_altura_tolva_fertilizante_en_linea.Add((altura_de_la_tolva_fertilizante_en_linea))
                altura_de_la_tolva_fertilizante_en_linea = Nothing

                Dim altura_de_la_tolva_fertilizante_lateral As New List(Of Double)
                Lista_altura_tolva_fertilizante_lateral.Add((altura_de_la_tolva_fertilizante_lateral))
                altura_de_la_tolva_fertilizante_lateral = Nothing


            End If

            For t = 1 To 121
                el_coeficiente_de_curva(t) = 1
            Next

            elbyte = Nothing
            elbyte2 = Nothing
            elbyte3 = Nothing

            'pone en cero las variables
            estado_de_habilitacion_del_sensor(numero_de_lista) = False
            semillas_totales_surco(numero_de_lista) = "000.0"
            semillas_por_metro_surco(numero_de_lista) = "000.0"
            totales_d_surco(numero_de_lista) = "000.0"
            indice_d_surco(numero_de_lista) = "00.0"
            totales_m_surco(numero_de_lista) = "000.0"
            indice_m_surco(numero_de_lista) = "00.0"
            totales_singularidades_surco(numero_de_lista) = "000.0"
            indice_c_surco(numero_de_lista) = "00.0"
            indice_a_surco(numero_de_lista) = "00.0"
            indice_fertilizante_en_linea_surco(numero_de_lista) = "00.0"
            indice_fertilizante_lateral_surco(numero_de_lista) = "00.0"
            indice_estado_del_sensor(numero_de_lista) = "00.0"
            semillas_por_hectarea(numero_de_lista) = "000.0"
            'estado_del_sensor(numero_de_lista) = 0
            'fertilizante_en_linea_surco(numero_de_lista) = 0
            'fertilizante_lateral_surco(numero_de_lista) = 0
            'velocidad_del_cuerpo(numero_de_lista) = 0
            desviacion_del_espaciado(numero_de_lista) = "000.0"

        Next

        Dim i, j, h As Byte

        For i = 0 To 8
            'valores_pin_de_carga_surco_estado(i) = New String(5) {}
            For j = 0 To 4
                'valores_pin_de_carga_surco_estado(i)(j) = ""
            Next
        Next



        h = Nothing
        i = Nothing
        j = Nothing
        segundos_a_promediar = 1



    End Sub

    'simulador de clavado
    Public Property sim_clavado As Boolean

        Get
            Return el_sim_clavado
        End Get

        Set(ByVal es_el_sim_clavado As Boolean)
            el_sim_clavado = es_el_sim_clavado
        End Set

    End Property

    'velocidad simulada
    Public Property velocidad_simulada As Double

        Get
            Return la_velocidad_simulada
        End Get

        Set(ByVal es_la_velocidad_simulada As Double)
            la_velocidad_simulada = es_la_velocidad_simulada
        End Set

    End Property

    'simulador de velocidad
    Public Property sim_velocidad As Boolean

        Get
            Return el_sim_velocidad
        End Get

        Set(ByVal es_el_sim_velocidad As Boolean)
            el_sim_velocidad = es_el_sim_velocidad
        End Set

    End Property


    Public Property sentencia() As String

        Get
            Return sentencia_sembradora
        End Get

        Set(ByVal valor_sentencia As String)
            sentencia_sembradora = valor_sentencia
            esta_desconectado = False
            Dim desde As Date = Now
            Age = Now
            'Dim Thread_de_decodificacion = New System.Threading.Thread(AddressOf decodificar)
            'If Not Thread_de_decodificacion.ThreadState = ThreadState.Running Then
            'Thread_de_decodificacion.Start()
            'End If
            'Thread_de_decodificacion = Nothing
            decodificar()
        End Set

    End Property
#Region "propiedades del mensaje al task controller"

    Public Property semillas_prescriptas_surco() As Double()

        Get
            Return las_semillas_prescriptas_surco
        End Get

        Set(ByVal semillas_por_metro_prescriptas_surco As Double())
            las_semillas_prescriptas_surco = semillas_por_metro_prescriptas_surco
        End Set

    End Property

    Public Property semillas_prescriptas() As Double

        Get
            Return las_semillas_prescriptas
        End Get

        Set(ByVal semillas_por_metro_prescriptas As Double)
            las_semillas_prescriptas = semillas_por_metro_prescriptas
            For la_vueltita As Byte = 1 To 88
                las_semillas_prescriptas_surco(la_vueltita) = las_semillas_prescriptas
            Next
        End Set

    End Property

    Public Property velocidad_del_gps() As Double

        Get
            Return la_velocidad
        End Get

        Set(ByVal velocidad As Double)
            la_velocidad = velocidad
            codificar()
        End Set

    End Property

    Public Property umbral_de_deteccion() As Double

        Get
            Return umbral
        End Get

        Set(ByVal el_umbral As Double)
            umbral = el_umbral
        End Set

    End Property

    Public Property coeficiente_pulsos_cardan() As Double

        Get
            Return coeficiente_ajuste_pulsos_cardan
        End Get

        Set(ByVal coeficiente_pulsos As Double)
            coeficiente_ajuste_pulsos_cardan = coeficiente_pulsos
        End Set

    End Property

    Public ReadOnly Property mensaje_task_controller As String
        Get
            Return mensaje_task
        End Get
    End Property

#End Region

    'Cantidad de cuerpos
    Public Property cantidad_cuerpos As Integer

        Get
            Return cantidad_de_cuerpos
        End Get

        Set(ByVal cuerpos As Integer)
            cantidad_de_cuerpos = cuerpos
        End Set

    End Property

    'Distancia entre los cuerpos de siembra
    Public Property distancia_entre_cuerpos As Double

        Get
            Return distancia_entre_los_cuerpos
        End Get

        Set(ByVal distancia_cuerpos As Double)
            distancia_entre_los_cuerpos = distancia_cuerpos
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

    'distancia recorrida por el encoder
    Public Property distancia_encoder_s As Double
        Get
            Return distancia_recorrida_encoder_s
        End Get
        Set(ByVal la_distancia_recorrida_encoder_s As Double)
            distancia_recorrida_encoder_s = la_distancia_recorrida_encoder_s
        End Set
    End Property

    'Distania entre el enganche de la sembradora y el eje central de la misma
    Public Property distancia_enganche_eje_sembradora As Double

        Get
            Return distancia_enganche_al_eje
        End Get

        Set(ByVal distancia_enganche_eje As Double)
            distancia_enganche_al_eje = distancia_enganche_eje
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

    'define si la hilera uno está configurada para chorrrillo o para planteo
    Public Property hilera_uno_planteo As Double

        Get
            Return hilera_uno_es_planteo
        End Get

        Set(ByVal distancia_enganche_eje As Double)
            hilera_uno_es_planteo = distancia_enganche_eje
        End Set

    End Property

    'define si la hilera uno está habilitada
    Public Property hilera_uno_habilitada As Boolean

        Get
            Return hilera_uno_esta_habilitada
        End Get

        Set(ByVal hilera_1_habilitada As Boolean)
            hilera_uno_esta_habilitada = hilera_1_habilitada
        End Set

    End Property

    'define si la hilera dos está configurada para chorrrillo o para planteo
    Public Property hilera_dos_planteo As Double

        Get
            Return hilera_dos_es_planteo
        End Get

        Set(ByVal distancia_enganche_eje As Double)
            hilera_dos_es_planteo = distancia_enganche_eje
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

    'define la habilitacion / deshabiltacion de los 40 sensores de giro
    Public Property sensor_de_giro_habilitado() As Boolean()

        Get
            Return sensor_giro_habilitado
        End Get

        Set(ByVal sensores_de_giro_habilitados As Boolean())
            sensor_giro_habilitado = sensores_de_giro_habilitados
        End Set

    End Property

    'define la habilitacion / deshabiltacion de los 40 sensores de giro (variable temporal)
    Public Property sensor_de_giro_habilitado_temporal() As Boolean()

        Get
            Return sensor_giro_habilitado_temporal
        End Get

        Set(ByVal sensores_de_giro_habilitados_temporal As Boolean())
            sensor_giro_habilitado_temporal = sensores_de_giro_habilitados_temporal
        End Set

    End Property

    'define la habilitacion /deshabilitacion de los 90 sensores de granos
    Public Property sensor_siembra_activo() As Boolean()

        Get
            Return activo
        End Get

        Set(ByVal el_sensor_activo As Boolean())
            activo = el_sensor_activo
        End Set

    End Property

    'define la habilitacion /deshabilitacion de los 90 sensores de granos
    Public Property sensor_siembra_activo_temporal() As Boolean()

        Get
            Return activo_temporal
        End Get

        Set(ByVal el_sensor_activo_temporal As Boolean())
            activo_temporal = el_sensor_activo_temporal
        End Set

    End Property

    'define si el sensor de semilla esta configurado para sensar planteo o chorrillo
    Public Property sensor_planteo() As Boolean()

        Get
            Return planteo
        End Get

        Set(ByVal el_sensor_planteo As Boolean())
            planteo = el_sensor_planteo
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

    'define los pulsos por vuelta
    Public Property pulsos_vuelta() As Double()

        Get
            Return pulsos
        End Get

        Set(ByVal pulsos_por_vuelta As Double())
            pulsos = pulsos_por_vuelta
        End Set

    End Property

    'define las vueltas por metro de los sensores de giro de eje
    Public Property vueltas_metro() As Double()

        Get
            For la_vueltita As Byte = 1 To 8
                vueltas_modulo((1 + ((la_vueltita - 1) * 4))) = vueltas(1)
                vueltas_modulo((2 + ((la_vueltita - 1) * 4))) = vueltas(2)
                vueltas_modulo((3 + ((la_vueltita - 1) * 4))) = vueltas(3)
                vueltas_modulo((4 + ((la_vueltita - 1) * 4))) = vueltas(4)
            Next
            Return vueltas
        End Get

        Set(ByVal vueltas_por_metro As Double())
            vueltas = vueltas_por_metro
        End Set

    End Property

    'define las vueltas por metro de los sensores de giro de eje de cada modulo
    Public Property vueltas_metro_modulo() As Double()

        Get
            Return vueltas_modulo
        End Get

        Set(ByVal vueltas_por_metro_modulo As Double())
            vueltas_modulo = vueltas_por_metro_modulo
        End Set

    End Property

    'define la tarea en cada uno de los ejes
    Public Property tarea_del_eje() As String()

        Get
            Return tarea_eje
        End Get

        Set(ByVal la_tarea_del_eje As String())
            tarea_eje = la_tarea_del_eje
        End Set

    End Property

    'define la cantidad de segundos a promediar
    Public Property segundos_para_promediar As Double

        Get
            Return segundos_a_promediar
        End Get

        Set(ByVal seg_promediar As Double)
            segundos_a_promediar = seg_promediar
        End Set

    End Property

    'define la visualizacion el panel de semillas por metro
    Public Property ver_barras As Boolean

        Get
            Return ver_las_barras
        End Get

        Set(ByVal ver_a_las_barras As Boolean)
            ver_las_barras = ver_a_las_barras
        End Set

    End Property

    'define la visualizacion el panel de semillas por metro
    Public Property ver_panel_semillas_por_metro As Boolean

        Get
            Return ver_semillas_por_metro
        End Get

        Set(ByVal ver_semillas_metro As Boolean)
            ver_semillas_por_metro = ver_semillas_metro
        End Set

    End Property

    'define la visualizacion de el panel de calidad de siembra
    Public Property ver_panel_indice_calidad_siembra As Boolean

        Get
            Return ver_indice_calidad_siembra
        End Get

        Set(ByVal ver_indice_calidad As Boolean)
            ver_indice_calidad_siembra = ver_indice_calidad
        End Set

    End Property

    'define la visualizacion de el panel de fallos
    Public Property ver_panel_de_planteos_fallados As Boolean

        Get
            Return ver_planteos_fallidos
        End Get

        Set(ByVal ver_fallos As Boolean)
            ver_planteos_fallidos = ver_fallos
        End Set

    End Property

    'define la visualizacion de el panel de planteos_multiples
    Public Property ver_panel_de_planteos_multiples As Boolean

        Get
            Return ver_planteos_multiples
        End Get

        Set(ByVal ver_multiples As Boolean)
            ver_planteos_multiples = ver_multiples
        End Set

    End Property


    'define la visualizacion de el panel de calidad de siembra
    Public Property ver_panel_de_indicadores As Boolean

        Get
            Return ver_panel_indicadores
        End Get

        Set(ByVal ver_indicadores As Boolean)
            ver_panel_indicadores = ver_indicadores
        End Set

    End Property

    'define la activacion de la alarma de semillas por metro
    Public Property alarma_semillas_por_metro As Boolean

        Get
            Return alarma_semillas_metro
        End Get

        Set(ByVal activar_alarma_semillas_por_metro As Boolean)
            alarma_semillas_metro = activar_alarma_semillas_por_metro
        End Set

    End Property

    'define el % de alerta de semillas por metro
    Public Property alerta_semillas_por_metro_porcentaje As Byte

        Get
            Return alerta_semillas_metro_porcentaje
        End Get

        Set(ByVal porcentaje_alerta_semillas_por_metro As Byte)
            alerta_semillas_metro_porcentaje = porcentaje_alerta_semillas_por_metro
        End Set

    End Property

    'define el % de alarma de semillas por metro
    Public Property alarma_semillas_por_metro_porcentaje As Byte

        Get
            Return alarma_semillas_metro_porcentaje
        End Get

        Set(ByVal porcentaje_alarma_semillas_por_metro As Byte)
            alarma_semillas_metro_porcentaje = porcentaje_alarma_semillas_por_metro
        End Set

    End Property



    'define la activacion de la alarma de indice de calidad de siembra
    Public Property alarma_indice_de_calidad_de_siembra As Boolean

        Get
            Return alarma_indice_calidad_siembra
        End Get

        Set(ByVal activar_alarma_indice_calidad_siembra As Boolean)
            alarma_indice_calidad_siembra = activar_alarma_indice_calidad_siembra
        End Set

    End Property

    'define el % de alerta del indice de calidad de siembra
    Public Property alerta_indice_de_calidad_de_siembra_porcentaje As Byte

        Get
            Return alerta_indice_calidad_siembra_porcentaje
        End Get

        Set(ByVal porcentaje_alerta_indice_calidad_siembra As Byte)
            alerta_indice_calidad_siembra_porcentaje = porcentaje_alerta_indice_calidad_siembra
        End Set

    End Property

    'define el % de alarma del indice de calidad de siembra
    Public Property alarma_indice_de_calidad_de_siembra_porcentaje As Byte

        Get
            Return alarma_indice_calidad_siembra_porcentaje
        End Get

        Set(ByVal porcentaje_alarma_indice_calidad_siembra As Byte)
            alarma_indice_calidad_siembra_porcentaje = porcentaje_alarma_indice_calidad_siembra
        End Set

    End Property


    'define la activacion de indice de fallos
    Public Property alarma_indice_de_fallos As Boolean

        Get
            Return alarma_indice_fallos
        End Get

        Set(ByVal activar_alarma_indice_de_fallos As Boolean)
            alarma_indice_fallos = activar_alarma_indice_de_fallos
        End Set

    End Property

    'define el % de alerta del indice de calidad de siembra
    Public Property alerta_indice_de_fallos_porcentaje As Byte

        Get
            Return alerta_indice_fallos_porcentaje
        End Get

        Set(ByVal porcentaje_alerta_indice_de_fallos As Byte)
            alerta_indice_fallos_porcentaje = porcentaje_alerta_indice_de_fallos
        End Set

    End Property

    'define el % de alarma del indice de calidad de siembra
    Public Property alarma_indice_de_fallos_porcentaje As Byte

        Get
            Return alarma_indice_fallos_porcentaje
        End Get

        Set(ByVal porcentaje_alarma_indice_fallos As Byte)
            alarma_indice_fallos_porcentaje = porcentaje_alarma_indice_fallos
        End Set

    End Property


    'define la activacion de indice de fallos
    Public Property alarma_indice_de_multiples As Boolean

        Get
            Return alarma_indice_multiples
        End Get

        Set(ByVal activar_alarma_indice_de_multiples As Boolean)
            alarma_indice_multiples = activar_alarma_indice_de_multiples
        End Set

    End Property

    'define el % de alerta del indice de calidad de siembra
    Public Property alerta_indice_de_multiples_porcentaje As Byte

        Get
            Return alerta_indice_multiples_porcentaje
        End Get

        Set(ByVal porcentaje_alerta_indice_de_multiples As Byte)
            alerta_indice_multiples_porcentaje = porcentaje_alerta_indice_de_multiples
        End Set

    End Property

    'define el % de alarma del indice de calidad de siembra
    Public Property alarma_indice_de_multiples_porcentaje As Byte

        Get
            Return alarma_indice_multiples_porcentaje
        End Get

        Set(ByVal porcentaje_alarma_indice_multiples As Byte)
            alarma_indice_multiples_porcentaje = porcentaje_alarma_indice_multiples
        End Set

    End Property



    'define la activacion de la hilera numero
    Public Property alarma_de_hilera() As Boolean()

        Get
            Return alarma_hilera
        End Get

        Set(ByVal activar_alarma_hilera As Boolean())
            alarma_hilera = activar_alarma_hilera
        End Set

    End Property

    'define el % de alerta del indice de calidad de siembra
    Public Property alerta_de_hilera_porcentaje() As Byte()

        Get
            Return alerta_hilera_porcentaje
        End Get

        Set(ByVal porcentaje_alerta_hilera As Byte())
            alerta_hilera_porcentaje = porcentaje_alerta_hilera
        End Set

    End Property

    'define el % de alarma del indice de calidad de siembra
    Public Property alarma_de_hilera_porcentaje() As Byte()

        Get
            Return alarma_hilera_porcentaje
        End Get

        Set(ByVal porcentaje_alarma_hilera As Byte())
            alarma_hilera_porcentaje = porcentaje_alarma_hilera
        End Set

    End Property


    'Define si los sensores de paso de semilla estan habilitados
    Public Property sensor_habilitado() As Boolean()

        Get
            Return estado_de_habilitacion_del_sensor
        End Get

        Set(ByVal sensor_habilitado As Boolean())
            estado_de_habilitacion_del_sensor = sensor_habilitado
        End Set

    End Property

    'semillas por metro
    Public ReadOnly Property semillas_metro() As String()
        Get
            Return semillas_por_metro_surco
        End Get
    End Property
    'Indice D
    Public ReadOnly Property indice_d() As String()
        Get
            Return indice_d_surco
        End Get
    End Property
    'Indice M
    Public ReadOnly Property indice_m() As String()
        Get
            Return indice_m_surco
        End Get
    End Property
    'Indice A
    Public ReadOnly Property indice_a() As String()
        Get
            Return indice_a_surco
        End Get
    End Property
    'Indice C
    Public ReadOnly Property indice_c() As String()
        Get
            Return indice_c_surco
        End Get
    End Property
    'Velocidad del cuerpo
    Public ReadOnly Property velocidad_cuerpo() As String()
        Get
            Return velocidad_del_cuerpo
        End Get
    End Property
    'Fertilizante en linea
    Public ReadOnly Property fertilizante_linea() As String()
        Get
            Return indice_fertilizante_en_linea_surco
        End Get
    End Property
    'Fertilizante lateral
    Public ReadOnly Property fertilizante_lateral() As String()
        Get
            Return indice_fertilizante_lateral_surco
        End Get
    End Property
    'Estado del cuerpo
    Public ReadOnly Property estado_cuerpo() As String()
        Get
            Return indice_estado_del_sensor
        End Get
    End Property

    'Estado del cuerpo crudo (transmitido por el sensor)
    Public ReadOnly Property estado_cuerpo_c() As String()
        Get
            Return estado_del_sensor
        End Get
    End Property

    'valores_pin_de_carga_surco_estado((((vuelta_modulo - 1) * 4) + pines_de_carga))
    'Pin de carga 1
    'Public ReadOnly Property pin_de_carga() As String()()
    'Get
    'Return valores_pin_de_carga_surco_estado
    'End Get
    'End Property

    'Giro de eje de siembra
    Public ReadOnly Property giro_de_eje_siembra() As Integer()
        Get
            Return valor_giro_eje_siembra
        End Get
    End Property
    'Giro de eje de Fertilizacion en linea
    Public ReadOnly Property giro_de_eje_fertilizacion_en_linea() As Integer()
        Get
            Return valor_giro_eje_fertilizacion_en_linea
        End Get
    End Property

    'Giro de eje de Fertilizacion lateral
    Public ReadOnly Property giro_de_eje_fertilizacion_lateral() As Integer()
        Get
            Return valor_giro_eje_fertilizacion_lateral
        End Get
    End Property

    'Giro de palir
    Public ReadOnly Property giro_de_palier() As Integer()
        Get
            Return valor_giro_palier
        End Get
    End Property

    'Altura de tolva de siembra
    Public ReadOnly Property altura_tolva_semillas() As Integer()
        Get
            Return valor_altura_tolva_semillas
        End Get
    End Property
    'Altura de tolva de Fertilizacion en linea
    Public ReadOnly Property altura_tolva_fertilizacion_en_linea() As Integer()
        Get
            Return valor_altura_tolva_fertilizacion_en_linea
        End Get
    End Property

    'Altura Tolva de Fertilizacion lateral
    Public ReadOnly Property altura_tolva_fertilizacion_lateral() As Integer()
        Get
            Return valor_altura_tolva_fertilizacion_lateral
        End Get
    End Property

    'Valor maximo acelerometro eje x
    Public ReadOnly Property valor_max_acelerometro_eje_x() As Integer()
        Get
            Return valor_maximo_eje_x_acelerometro
        End Get
    End Property
    'Valor maximo acelerometro eje y
    Public ReadOnly Property valor_max_acelerometro_eje_y() As Integer()
        Get
            Return valor_maximo_eje_y_acelerometro
        End Get
    End Property
    'Valor maximo acelerometro eje z
    Public ReadOnly Property valor_max_acelerometro_eje_z() As Integer()
        Get
            Return valor_maximo_eje_z_acelerometro
        End Get
    End Property
    'Valor promedio acelerometro eje x
    Public ReadOnly Property valor_prom_acelerometro_eje_x() As Integer()
        Get
            Return valor_promedio_eje_x_acelerometro
        End Get
    End Property
    'Valor promedio acelerometro eje y
    Public ReadOnly Property valor_prom_acelerometro_eje_y() As Integer()
        Get
            Return valor_promedio_eje_y_acelerometro
        End Get
    End Property
    'Valor promedio acelerometro eje z
    Public ReadOnly Property valor_prom_acelerometro_eje_z() As Integer()
        Get
            Return valor_promedio_eje_z_acelerometro
        End Get
    End Property
    'Valor semillas por metro máquina
    Public ReadOnly Property semillas_x_metro_maquina As String
        Get
            Return semillas_por_metro_maquina
        End Get
    End Property

    'Valor indice d
    Public ReadOnly Property ind_d_maquina As String
        Get
            Return indice_d_maquina
        End Get
    End Property

    'Valor indice m
    Public ReadOnly Property ind_m_maquina As String
        Get
            Return indice_m_maquina
        End Get
    End Property

    'Valor indice a
    Public ReadOnly Property ind_a_maquina As String
        Get
            Return indice_a_maquina
        End Get
    End Property

    'Valor indice c
    Public ReadOnly Property ind_c_maquina As String
        Get
            Return indice_c_maquina
        End Get
    End Property

    'Menor valor semillas por metro máquina
    Public ReadOnly Property menor_semillas_x_metro_maquina As String
        Get
            Return menor_semillas_por_metro_maquina
        End Get
    End Property

    Public ReadOnly Property menor_cuerpo_semillas_por_metro_maquina As String
        Get
            Return cuerpo_menor_semillas_por_metro_maquina
        End Get
    End Property

    'Menor valor indice d
    Public ReadOnly Property menor_ind_d_maquina As String
        Get
            Return menor_indice_d_maquina
        End Get
    End Property

    Public ReadOnly Property menor_cuerpo_ind_d_maquina As String
        Get
            Return cuerpo_menor_indice_d_maquina
        End Get
    End Property

    'Menor valor indice m
    Public ReadOnly Property menor_ind_m_maquina As String
        Get
            Return menor_indice_m_maquina
        End Get
    End Property

    Public ReadOnly Property menor_cuerpo_ind_m_maquina As String
        Get
            Return cuerpo_menor_indice_m_maquina
        End Get
    End Property

    'Menor valor indice a
    Public ReadOnly Property menor_ind_a_maquina As String
        Get
            Return menor_indice_a_maquina
        End Get
    End Property

    Public ReadOnly Property menor_cuerpo_ind_a_maquina As String
        Get
            Return cuerpo_menor_indice_a_maquina
        End Get
    End Property

    'Menor valor indice c
    Public ReadOnly Property menor_ind_c_maquina As String
        Get
            Return menor_indice_c_maquina
        End Get
    End Property

    Public ReadOnly Property menor_cuerpo_ind_c_maquina As String
        Get
            Return cuerpo_menor_indice_c_maquina
        End Get
    End Property

    'Mayor valor semillas por metro máquina
    Public ReadOnly Property mayor_semillas_x_metro_maquina As String
        Get
            Return mayor_semillas_por_metro_maquina
        End Get
    End Property

    Public ReadOnly Property mayor_cuerpo_semillas_por_metro_maquina As String
        Get
            Return cuerpo_mayor_semillas_por_metro_maquina
        End Get
    End Property

    'Mayor valor indice d
    Public ReadOnly Property mayor_ind_d_maquina As String
        Get
            Return mayor_indice_d_maquina
        End Get
    End Property

    Public ReadOnly Property mayor_cuerpo_indice_d_maquina As String
        Get
            Return cuerpo_mayor_indice_d_maquina
        End Get
    End Property

    'mayor valor indice m
    Public ReadOnly Property mayor_ind_m_maquina As String
        Get
            Return mayor_indice_m_maquina
        End Get
    End Property

    Public ReadOnly Property mayor_cuerpo_indice_m_maquina As String
        Get
            Return cuerpo_mayor_indice_m_maquina
        End Get
    End Property

    'Mayor valor indice a
    Public ReadOnly Property mayor_ind_a_maquina As String
        Get
            Return mayor_indice_a_maquina
        End Get
    End Property

    Public ReadOnly Property mayor_cuerpo_indice_a_maquina As String
        Get
            Return cuerpo_mayor_indice_a_maquina
        End Get
    End Property

    'Mayor valor indice c
    Public ReadOnly Property mayor_ind_c_maquina As String
        Get
            Return mayor_indice_c_maquina
        End Get
    End Property

    Public ReadOnly Property mayor_cuerpo_indice_c_maquina As String
        Get
            Return cuerpo_mayor_indice_c_maquina
        End Get
    End Property

    'Esta sembrando
    Public ReadOnly Property sembrando As Boolean
        Get
            Return siembra
        End Get
    End Property

    'alarmas

    'listado de alarmas de los ejes
    Public ReadOnly Property listado_de_alarmas_eje As String()
        Get
            Return listado_alarmas_eje
        End Get
    End Property

    'listado de alarmas semillas
    Public ReadOnly Property listado_de_alarmas_semillas As String
        Get
            Return listado_alarmas_semillas
        End Get
    End Property

    'listado de alarmas dobles
    Public ReadOnly Property listado_de_alarmas_dobles As String
        Get
            Return listado_alarmas_dobles
        End Get
    End Property

    'listado de alarmas fallos
    Public ReadOnly Property listado_de_alarmas_fallos As String
        Get
            Return listado_alarmas_fallos
        End Get
    End Property

    'listado de alarmas calidad
    Public ReadOnly Property listado_de_alarmas_calidad_alimentacion As String
        Get
            Return listado_alarmas_calidad_alimentacion
        End Get
    End Property

    'alertas
    'listado de alertas de los ejes
    Public ReadOnly Property listado_de_alertas_eje As String()
        Get
            Return listado_alertas_eje
        End Get
    End Property

    'listado de alertas semillas
    Public ReadOnly Property listado_de_alertas_semillas As String
        Get
            Return listado_alertas_semillas
        End Get
    End Property

    'listado de alertas dobles
    Public ReadOnly Property listado_de_alertas_dobles As String
        Get
            Return listado_alertas_dobles
        End Get
    End Property

    'listado de alertas fallos
    Public ReadOnly Property listado_de_alertas_fallos As String
        Get
            Return listado_alertas_fallos
        End Get
    End Property

    'listado de alertas calidad
    Public ReadOnly Property listado_de_alertas_calidad_alimentacion As String
        Get
            Return listado_alertas_calidad_alimentacion
        End Get
    End Property

    Public Property ver_las_alarmas As Boolean
        Get
            Return ver_alarmas
        End Get
        Set(alarmas As Boolean)
            ver_alarmas = alarmas
        End Set
    End Property

    Public Property ver_las_alertas As Boolean
        Get
            Return ver_alertas
        End Get
        Set(alertas As Boolean)
            ver_alertas = alertas
        End Set
    End Property

    'dispara alarmas
    Public ReadOnly Property dispara_alarmas As Boolean
        Get
            Return disparar_alarmas
        End Get
    End Property

    'dispara alarmas condicionado
    Public Property dispara_alarmas_condicionado As Boolean
        Get
            Return disparar_alarmas_condicionado
        End Get
        Set(dispara_las_alarmas_condicionado As Boolean)
            disparar_alarmas_condicionado = dispara_las_alarmas_condicionado
        End Set

    End Property

    'hay alarmas
    Public ReadOnly Property hay_alarmas As Boolean
        Get
            Return hay_alarmas_temp
        End Get
    End Property

    'hay alarmas
    Public ReadOnly Property hay_alertas As Boolean
        Get
            Return hay_alertas_temp
        End Get
    End Property
    'encender la alarma sonora
    Public Property beeper_encendido As Boolean
        Get
            Return encender_el_beeper
        End Get
        Set(enciende_el_beeper As Boolean)
            encender_el_beeper = enciende_el_beeper
        End Set

    End Property

    'habilitacion del beeper
    Public Property beeper_habilitado As Boolean
        Get
            Return el_beeper_habilitado
        End Get
        Set(beeperhabilitado As Boolean)
            el_beeper_habilitado = beeperhabilitado
        End Set

    End Property

    'habilitacion de la voz
    Public Property voz_habilitada As Boolean
        Get
            Return la_voz_habilitada
        End Get
        Set(vozhabilitada As Boolean)
            la_voz_habilitada = vozhabilitada
        End Set

    End Property

    'determina si el menu de principal esta visible o no
    Public Property menu_visible As Boolean
        Get
            Return el_menu_visible
        End Get
        Set(menu_esta_visible As Boolean)
            el_menu_visible = menu_esta_visible
        End Set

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


    'recibe la frase de las alarmas
    Public Property frase As String
        Get
            Return la_frase_de_alarmas
        End Get
        Set(frase_de_alarmas As String)
            la_frase_de_alarmas = frase_de_alarmas
        End Set

    End Property

    'estado de la conexion
    Public ReadOnly Property desconexion() As Boolean

        Get
            Return esta_desconectado
        End Get

    End Property

    'estado de la habilitacion de los ejes
    Public ReadOnly Property eje_habilitado() As Boolean()

        Get
            Return eje_esta_habilitado
        End Get

    End Property

    'recibe veocidad minima
    Public Property vel_minima As Double
        Get
            Return velocidad_minima
        End Get
        Set(la_velocidad_minima As Double)
            velocidad_minima = la_velocidad_minima
        End Set

    End Property

    'activa veocidad minima
    Public Property vel_minima_activada As Boolean
        Get
            Return velocidad_minima_activada
        End Get
        Set(la_velocidad_minima_activada As Boolean)
            velocidad_minima_activada = la_velocidad_minima_activada
        End Set

    End Property

    'recibe veocidad maxima
    Public Property vel_maxima As Double
        Get
            Return velocidad_maxima
        End Get
        Set(la_velocidad_maxima As Double)
            velocidad_maxima = la_velocidad_maxima
        End Set

    End Property

    Public Property vel_maxima_activada As Boolean
        Get
            Return velocidad_maxima_activada
        End Get
        Set(la_velocidad_maxima_activada As Boolean)
            velocidad_maxima_activada = la_velocidad_maxima_activada
        End Set

    End Property
    'determina si se activa el filtro inteligente de semillas
    Public Property filtrado As Boolean
        Get
            Return filtro
        End Get
        Set(el_filtro As Boolean)
            filtro = el_filtro
        End Set

    End Property
    Private Sub codificar()
        Try



            Dim mensaje_salida As String = ""
            Dim mensaje_salida_temporal As String = ""

            'Numero Hexa de 3 digitos (semillas prescriptas)


            mensaje_salida_temporal = CStr(Hex(CLng((semillas_prescriptas * 10))))
            If mensaje_salida_temporal.Length = 1 Then mensaje_salida_temporal = "00" & mensaje_salida_temporal
            If mensaje_salida_temporal.Length = 2 Then mensaje_salida_temporal = "0" & mensaje_salida_temporal
            If mensaje_salida_temporal.Length > 3 Or mensaje_salida_temporal.Length <= 0 Then mensaje_salida_temporal = "000"
            'Agrega el texto a la cadena
            mensaje_salida = mensaje_salida & mensaje_salida_temporal

            'numero hexa de  3 digitos (velocidad)


            la_velocidad = CStr(Format(CInt((velocidad_del_gps) * 100), "0000"))

            If CInt(la_velocidad) > 4095 Then la_velocidad = ("4095")

            mensaje_salida_temporal = CStr(Hex(CLng(la_velocidad)))
            If mensaje_salida_temporal.Length = 1 Then mensaje_salida_temporal = "00" & mensaje_salida_temporal
            If mensaje_salida_temporal.Length = 2 Then mensaje_salida_temporal = "0" & mensaje_salida_temporal
            If mensaje_salida_temporal.Length > 3 Or mensaje_salida_temporal.Length <= 0 Then mensaje_salida_temporal = "000"
            'Agrega el texto a la cadena
            mensaje_salida = mensaje_salida & mensaje_salida_temporal

            'numero hexa de 3 digitos (valor umbral)

            mensaje_salida_temporal = CStr(Hex(CLng(umbral)))
            If mensaje_salida_temporal.Length = 1 Then mensaje_salida_temporal = "00" & mensaje_salida_temporal
            If mensaje_salida_temporal.Length = 2 Then mensaje_salida_temporal = "0" & mensaje_salida_temporal
            If mensaje_salida_temporal.Length > 3 Or mensaje_salida_temporal.Length <= 0 Then mensaje_salida_temporal = "000"
            'Agrega el texto a la cadena
            mensaje_salida = mensaje_salida & mensaje_salida_temporal


            'Numero Hexa de 2 digitos (valor aviso de semillas)
            mensaje_salida_temporal = CStr(Hex(CLng(20)))
            If mensaje_salida_temporal.Length = 1 Then mensaje_salida_temporal = "0" & mensaje_salida_temporal
            If mensaje_salida_temporal.Length > 2 Or mensaje_salida_temporal.Length <= 0 Then mensaje_salida_temporal = "00"
            'Agrega el texto a la cadena
            mensaje_salida = mensaje_salida & mensaje_salida_temporal


            'Numero Hexa de 2 digitos (valor alarma de semillas)
            mensaje_salida_temporal = CStr(Hex(CLng(80)))
            If mensaje_salida_temporal.Length = 1 Then mensaje_salida_temporal = "0" & mensaje_salida_temporal
            If mensaje_salida_temporal.Length > 2 Or mensaje_salida_temporal.Length <= 0 Then mensaje_salida_temporal = "00"
            'Agrega el texto a la cadena
            mensaje_salida = mensaje_salida & mensaje_salida_temporal

            'Numero Hexa de 3 digitos (valor del coeficiente de los pulsos del cardan)
            mensaje_salida_temporal = CStr(Hex(CLng(coeficiente_ajuste_pulsos_cardan * 100000)))
            If mensaje_salida_temporal.Length = 1 Then mensaje_salida_temporal = "00" & mensaje_salida_temporal
            If mensaje_salida_temporal.Length = 2 Then mensaje_salida_temporal = "0" & mensaje_salida_temporal
            If mensaje_salida_temporal.Length > 3 Or mensaje_salida_temporal.Length <= 0 Then mensaje_salida_temporal = "000"
            'Agrega el texto a la cadena
            mensaje_salida = mensaje_salida & mensaje_salida_temporal
            mensaje_salida = "L" & mensaje_salida & "Z"
            If mensaje_salida.Length <> 18 Then mensaje_salida_temporal = "L0000000000000000Z"
            mensaje_task = mensaje_salida

        Catch
        End Try
    End Sub
    Private Sub decodificar()
        Dim timestart As DateTime = Now
        Try
            If Not sentencia_sembradora = "" Then

                If sentencia_sembradora.Length = 1623 Then
                    If sentencia_sembradora.Substring(0, 1) = "L" And sentencia_sembradora.Substring(1621, 1) = "Z" Then



                        Dim mensaje_temporal As Integer
                        Dim palier_girando As Boolean
                        Dim maquina_clavada As Boolean
                        Dim hay_alarmas_temp2 As Boolean = False
                        Dim hay_alertas_temp2 As Boolean = False
                        Dim cuenta_alarmas_semillas As Byte
                        Dim cuenta_alarmas_dobles As Byte
                        Dim cuenta_alarmas_fallos As Byte
                        Dim cuenta_alarmas_incice_c As Byte
                        Dim cuenta_alertas_semillas As Byte
                        Dim cuenta_alertas_dobles As Byte
                        Dim cuenta_alertas_fallos As Byte
                        Dim cuenta_alertas_incice_c As Byte
                        Dim inicio_de_mensaje As Integer = 1247
                        'muestra el valor en las cajas
                        Dim men_temporal As String = ""

                        For darlavuelta = 1 To cantidad_cuerpos
                            If darlavuelta < 9 Then
                                Lista_alarma_sensor_hilera1.Item(darlavuelta) = 0
                                Lista_alarma_sensor_hilera2.Item(darlavuelta) = 0
                                Lista_alarma_sensor_hilera3.Item(darlavuelta) = 0
                                Lista_alarma_sensor_hilera4.Item(darlavuelta) = 0

                                Lista_alarma_sensor_hilera_limpieza.Item(darlavuelta) = 0


                            End If

                            'vuelve atras tambien las listas de los cuerpos
                            Lista_alarma_semillas_metro.Item(darlavuelta) = 0
                            Lista_alarma_indice_calidad_siembra.Item(darlavuelta) = 0
                            Lista_alarma_indice_fallos.Item(darlavuelta) = 0
                            Lista_alarma_indice_multiples.Item(darlavuelta) = 0

                            Lista_alarma_semillas_metro_limpieza.Item(darlavuelta) = 0
                            Lista_alarma_indice_calidad_siembra_limpieza.Item(darlavuelta) = 0
                            Lista_alarma_indice_fallos_limpieza.Item(darlavuelta) = 0
                            Lista_alarma_indice_multiples_limpieza.Item(darlavuelta) = 0
                        Next

                        'ya que no está sembrando, vuelve atrás las alarmas de los módulos
                        Lista_alarma_sensor_hilera1 = Lista_alarma_sensor_hilera_limpieza
                        Lista_alarma_sensor_hilera2 = Lista_alarma_sensor_hilera_limpieza
                        Lista_alarma_sensor_hilera3 = Lista_alarma_sensor_hilera_limpieza
                        Lista_alarma_sensor_hilera4 = Lista_alarma_sensor_hilera_limpieza
                        'vuelve atras tambien las listas de los cuerpos
                        Lista_alarma_semillas_metro = Lista_alarma_semillas_metro_limpieza
                        Lista_alarma_indice_calidad_siembra = Lista_alarma_indice_calidad_siembra_limpieza
                        Lista_alarma_indice_fallos = Lista_alarma_indice_fallos_limpieza
                        Lista_alarma_indice_multiples = Lista_alarma_indice_multiples_limpieza

                        Try
                            'mensaje_temporal = Convert.ToInt32(sentencia_sembradora.Substring(inicio_de_mensaje, 3), 16)
                            mensaje_temporal = sentencia_sembradora.Substring(inicio_de_mensaje, 4)
                            'Toma los valores independientes, para saber si está sembrando
                        Catch
                            'Carga los valores si hubo un error
                            mensaje_temporal = "000"
                        End Try

                        If CInt(mensaje_temporal) < 0 Or CInt(mensaje_temporal) > 25 Then mensaje_temporal = "000"
                        If mensaje_temporal = 25 Then
                            maquina_clavada = True
                        End If
                        If sim_clavado = True Then
                            maquina_clavada = True
                        End If
                        'calcula la velocidad promedio de la maquina
                        inicio_de_mensaje = 4
                        For dar_vuelta As Integer = 1 To cantidad_cuerpos
                            If sensor_siembra_activo(dar_vuelta) Then
                                Try
                                    mensaje_temporal = Convert.ToInt32(sentencia_sembradora.Substring(inicio_de_mensaje, 3), 16)
                                    'Estados del sensor
                                    velocidad_del_cuerpo(dar_vuelta) = CStr(Format((mensaje_temporal / 100), "00.00"))
                                Catch
                                    velocidad_del_cuerpo(dar_vuelta) = "00.00"
                                End Try

                                

                                'chequea que los valores estén dentro del rango
                                Try
                                    If CInt(velocidad_del_cuerpo(dar_vuelta)) < 0 Then velocidad_del_cuerpo(dar_vuelta) = "00.00"

                                    If velocidad_del_gps > 0 Then
                                        velocidad_del_cuerpo(dar_vuelta) = CStr(Format((velocidad_del_gps / 100), "00.00"))
                                    Else
                                        velocidad_del_cuerpo(dar_vuelta) = "00.00"
                                    End If
                                    'agregar que este seleccionada la compensacion de cuvas

                                    If Principal.autorizacion_siete = Principal.numero_siete And coeficiente_de_curva(dar_vuelta) <> 1 And Principal.CheckBox106.Checked = True Then
                                        velocidad_del_cuerpo(dar_vuelta) = CStr(Format((distancia_encoder_s * coeficiente_de_curva(dar_vuelta)), "00.00"))
                                    End If
                                Catch
                                    velocidad_del_cuerpo(dar_vuelta) = "00.00"
                                End Try
                                If sim_velocidad = True Then
                                    If CDbl(velocidad_simulada) > 0 Then
                                        velocidad_del_cuerpo(dar_vuelta) = CStr(Format((CDbl(velocidad_simulada) / 3.6), "00.00"))
                                    Else
                                        velocidad_del_cuerpo(dar_vuelta) = "00.00"
                                    End If
                                    'velocidad_del_gps = CInt(CDbl(velocidad_simulada))
                                End If
                                lista_total_velocidad_maquina_instantanea.Add(CDbl(velocidad_del_cuerpo(dar_vuelta)))
                            End If
                            inicio_de_mensaje = inicio_de_mensaje + 14
                        Next
                        Dim velocidad_promedio As Double = 0
                        If Not lista_total_velocidad_maquina_instantanea.Count = 0 Then

                            velocidad_promedio = (lista_total_velocidad_maquina_instantanea.Sum / lista_total_velocidad_maquina_instantanea.Count)
                            'velocidad_promedio = 1
                        Else
                            If velocidad_del_gps > 0 Then
                                velocidad_promedio = (velocidad_del_gps / 100)
                            Else
                                velocidad_promedio = 0
                            End If

                        End If
                        lista_total_velocidad_maquina_instantanea.Clear()

                        'limpia los listados de los textos de las alarmas
                        listado_alarmas_eje2(1) = ""
                        listado_alarmas_eje2(2) = ""
                        listado_alarmas_eje2(3) = ""
                        listado_alarmas_eje2(4) = ""
                        listado_alarmas_semillas2 = ""
                        listado_alarmas_dobles2 = ""
                        listado_alarmas_fallos2 = ""
                        listado_alarmas_calidad_alimentacion2 = ""
                        'limpia los listados de los textos de las alertas
                        listado_alertas_eje2(1) = ""
                        listado_alertas_eje2(2) = ""
                        listado_alertas_eje2(3) = ""
                        listado_alertas_eje2(4) = ""
                        listado_alertas_semillas2 = ""
                        listado_alertas_dobles2 = ""
                        listado_alertas_fallos2 = ""
                        listado_alertas_calidad_alimentacion2 = ""

                        'Lee los modulos
                        'palier_girando = False
                        'maquina_clavada = False
                        'Acá Lee las 8 ECU de Módulo
                        inicio_de_mensaje = 1261
                        eje_esta_habilitado_temporal(1) = False
                        eje_esta_habilitado_temporal(2) = False
                        eje_esta_habilitado_temporal(3) = False
                        eje_esta_habilitado_temporal(4) = False
                        For vuelta_modulo = 1 To cantidad_modulos_sembradora

                            'valores de pines de carga
                            For pines_de_carga = 1 To 4
                                'Lee los valores en la cadena
                                Try
                                    'mensaje_temporal = Convert.ToInt32(sentencia_sembradora.Substring(inicio_de_mensaje, 4), 16)
                                    'Carga los valores
                                    'valores_pin_de_carga_surco_estado(vuelta_modulo)(pines_de_carga) = CStr(Format(mensaje_temporal, "00000"))
                                Catch
                                    'valores_pin_de_carga_surco_estado(vuelta_modulo)(pines_de_carga) = "00000"
                                End Try
                                'chequea que los valores estén dentro del rango

                                Try
                                    'If CInt(valores_pin_de_carga_surco_estado(vuelta_modulo)(pines_de_carga)) < 0 Or CInt(valores_pin_de_carga_surco_estado(vuelta_modulo)(pines_de_carga)) > 65535 Then valores_pin_de_carga_surco_estado(vuelta_modulo)(pines_de_carga) = "00000"
                                Catch
                                End Try
                                'Corre el lugar de lectura Hex
                                inicio_de_mensaje = inicio_de_mensaje + 4
                            Next

                            'valores giro eje siembra hex
                            'Lee los valores en la cadena
                            Try
                                mensaje_temporal = Convert.ToInt32(sentencia_sembradora.Substring(inicio_de_mensaje, 2), 16)
                                'Carga los valores
                                valor_giro_eje_siembra(vuelta_modulo) = CStr(Format(mensaje_temporal, "000"))
                            Catch
                                valor_giro_eje_siembra(vuelta_modulo) = "000"
                            End Try
                            'chequea que los valores estén dentro del rango
                            Try
                                If CInt(valor_giro_eje_siembra(vuelta_modulo)) < 0 Or CInt(valor_giro_eje_siembra(vuelta_modulo)) > 255 Then valor_giro_eje_siembra(vuelta_modulo) = "000"
                            Catch
                            End Try
                            If valor_giro_eje_siembra(vuelta_modulo) > 0 And tarea_del_eje(1) = "Cardan" And sensor_de_giro_habilitado((1 + ((vuelta_modulo - 1) * 4))) = True Then
                                palier_girando = True
                            End If
                            If sensor_de_giro_habilitado((1 + ((vuelta_modulo - 1) * 4))) = True Then
                                eje_esta_habilitado_temporal(1) = True
                            End If

                            'Alarma
                            If ((CDbl(valor_giro_eje_siembra(vuelta_modulo) / velocidad_promedio) <= ((vueltas_metro(1) * pulsos_vuelta(1)) - ((vueltas_metro(1) * pulsos_vuelta(1)) * alarma_hilera_porcentaje(1) / 100))) Or (CDbl(valor_giro_eje_siembra(vuelta_modulo) / velocidad_promedio) >= ((vueltas_metro(1) * pulsos_vuelta(1)) + ((vueltas_metro(1) * pulsos_vuelta(1)) * alarma_hilera_porcentaje(1) / 100)))) And sensor_de_giro_habilitado((1 + ((vuelta_modulo - 1) * 4))) = True And alarma_hilera(1) = True Then
                                Lista_alarma_sensor_hilera1.Item(vuelta_modulo) = 2
                                listado_alarmas_eje2(1) = listado_alarmas_eje2(1) & ", " & vuelta_modulo
                                hay_alarmas_temp2 = True
                            Else
                                If ((CDbl(valor_giro_eje_siembra(vuelta_modulo) / velocidad_promedio) <= ((vueltas_metro(1) * pulsos_vuelta(1)) - ((vueltas_metro(1) * pulsos_vuelta(1)) * alerta_hilera_porcentaje(1) / 100))) Or (CDbl(valor_giro_eje_siembra(vuelta_modulo) / velocidad_promedio) >= ((vueltas_metro(1) * pulsos_vuelta(1)) + ((vueltas_metro(1) * pulsos_vuelta(1)) * alerta_hilera_porcentaje(1) / 100)))) And sensor_de_giro_habilitado((1 + ((vuelta_modulo - 1) * 4))) = True And alarma_hilera(1) = True Then
                                    Lista_alarma_sensor_hilera1.Item(vuelta_modulo) = 1
                                    listado_alertas_eje2(1) = listado_alertas_eje2(1) & ", " & vuelta_modulo
                                    hay_alertas_temp2 = True
                                Else
                                    Lista_alarma_sensor_hilera1.Item(vuelta_modulo) = 0
                                End If
                            End If

                            'Corre el lugar de lectura Hex
                            inicio_de_mensaje = inicio_de_mensaje + 2



                            'valores giro eje fertilizante en linea hex
                            'Lee los valores en la cadena
                            Try
                                mensaje_temporal = Convert.ToInt32(sentencia_sembradora.Substring(inicio_de_mensaje, 2), 16)
                                'Carga los valores
                                valor_giro_eje_fertilizacion_en_linea(vuelta_modulo) = CStr(Format(mensaje_temporal, "000"))
                            Catch
                                valor_giro_eje_fertilizacion_en_linea(vuelta_modulo) = "000"
                            End Try
                            'chequea que los valores estén dentro del rango
                            Try
                                If CInt(valor_giro_eje_fertilizacion_en_linea(vuelta_modulo)) < 0 Or CInt(valor_giro_eje_fertilizacion_en_linea(vuelta_modulo)) > 255 Then valor_giro_eje_fertilizacion_en_linea(vuelta_modulo) = "000"
                            Catch
                            End Try
                            If valor_giro_eje_fertilizacion_en_linea(vuelta_modulo) > 0 And tarea_del_eje(2) = "Cardan" And sensor_de_giro_habilitado((2 + ((vuelta_modulo - 1) * 4))) = True Then
                                palier_girando = True
                            End If
                            If sensor_de_giro_habilitado((2 + ((vuelta_modulo - 1) * 4))) = True Then
                                eje_esta_habilitado_temporal(2) = True
                            End If

                            'Alarma
                            If ((CDbl(valor_giro_eje_fertilizacion_en_linea(vuelta_modulo) / velocidad_promedio) <= ((vueltas_metro(2) * pulsos_vuelta(2)) - ((vueltas_metro(2) * pulsos_vuelta(2)) * alarma_hilera_porcentaje(2) / 100))) Or (CDbl(valor_giro_eje_fertilizacion_en_linea(vuelta_modulo) / velocidad_promedio) >= ((vueltas_metro(2) * pulsos_vuelta(2)) + ((vueltas_metro(2) * pulsos_vuelta(2)) * alarma_hilera_porcentaje(2) / 100)))) And sensor_de_giro_habilitado((2 + ((vuelta_modulo - 1) * 4))) = True And alarma_hilera(2) = True Then
                                Lista_alarma_sensor_hilera2.Item(vuelta_modulo) = 2
                                listado_alarmas_eje2(2) = listado_alarmas_eje2(2) & ", " & vuelta_modulo
                                hay_alarmas_temp2 = True
                            Else
                                If ((CDbl(valor_giro_eje_fertilizacion_en_linea(vuelta_modulo) / velocidad_promedio) <= ((vueltas_metro(2) * pulsos_vuelta(2)) - ((vueltas_metro(2) * pulsos_vuelta(2)) * alerta_hilera_porcentaje(2) / 100))) Or (CDbl(valor_giro_eje_fertilizacion_en_linea(vuelta_modulo) / velocidad_promedio) >= ((vueltas_metro(2) * pulsos_vuelta(2)) + ((vueltas_metro(2) * pulsos_vuelta(2)) * alerta_hilera_porcentaje(2) / 100)))) And sensor_de_giro_habilitado((2 + ((vuelta_modulo - 1) * 4))) = True And alarma_hilera(2) = True Then
                                    Lista_alarma_sensor_hilera2.Item(vuelta_modulo) = 1
                                    listado_alertas_eje2(2) = listado_alertas_eje2(2) & ", " & vuelta_modulo
                                    hay_alertas_temp2 = True
                                Else
                                    Lista_alarma_sensor_hilera2.Item(vuelta_modulo) = 0
                                End If
                            End If

                            'Corre el lugar de lectura Hex
                            inicio_de_mensaje = inicio_de_mensaje + 2

                            'valores giro eje fertilizante lateral hex
                            'Lee los valores en la cadena
                            Try
                                mensaje_temporal = Convert.ToInt32(sentencia_sembradora.Substring(inicio_de_mensaje, 2), 16)
                                'Carga los valores
                                valor_giro_eje_fertilizacion_lateral(vuelta_modulo) = CStr(Format(mensaje_temporal, "000"))
                            Catch
                                valor_giro_eje_fertilizacion_lateral(vuelta_modulo) = "000"
                            End Try
                            'chequea que los valores estén dentro del rango
                            Try
                                If CInt(valor_giro_eje_fertilizacion_lateral(vuelta_modulo)) < 0 Or CInt(valor_giro_eje_fertilizacion_lateral(vuelta_modulo)) > 255 Then valor_giro_eje_fertilizacion_lateral(vuelta_modulo) = "000"
                            Catch
                            End Try

                            If valor_giro_eje_fertilizacion_lateral(vuelta_modulo) > 0 And sensor_de_giro_habilitado((3 + ((vuelta_modulo - 1) * 4))) = True And tarea_del_eje(3) = "Cardan" Then
                                palier_girando = True
                            End If

                            If sensor_de_giro_habilitado((3 + ((vuelta_modulo - 1) * 4))) = True Then
                                eje_esta_habilitado_temporal(3) = True
                            End If

                            'Alarma
                            If ((CDbl(valor_giro_eje_fertilizacion_lateral(vuelta_modulo) / velocidad_promedio) <= ((vueltas_metro(3) * pulsos_vuelta(3)) - ((vueltas_metro(3) * pulsos_vuelta(3)) * alarma_hilera_porcentaje(3) / 100))) Or (CDbl(valor_giro_eje_fertilizacion_lateral(vuelta_modulo) / velocidad_promedio) >= ((vueltas_metro(3) * pulsos_vuelta(3)) + ((vueltas_metro(3) * pulsos_vuelta(3)) * alarma_hilera_porcentaje(3) / 100)))) And sensor_de_giro_habilitado((3 + ((vuelta_modulo - 1) * 4))) = True And alarma_hilera(3) = True Then
                                Lista_alarma_sensor_hilera3.Item(vuelta_modulo) = 2
                                listado_alarmas_eje2(3) = listado_alarmas_eje2(3) & ", " & vuelta_modulo
                                hay_alarmas_temp2 = True
                            Else
                                If ((CDbl(valor_giro_eje_fertilizacion_lateral(vuelta_modulo) / velocidad_promedio) <= ((vueltas_metro(3) * pulsos_vuelta(3)) - ((vueltas_metro(3) * pulsos_vuelta(3)) * alerta_hilera_porcentaje(3) / 100))) Or (CDbl(valor_giro_eje_fertilizacion_lateral(vuelta_modulo) / velocidad_promedio) >= ((vueltas_metro(3) * pulsos_vuelta(3)) + ((vueltas_metro(3) * pulsos_vuelta(3)) * alerta_hilera_porcentaje(3) / 100)))) And sensor_de_giro_habilitado((3 + ((vuelta_modulo - 1) * 4))) = True And alarma_hilera(3) = True Then
                                    Lista_alarma_sensor_hilera3.Item(vuelta_modulo) = 1
                                    listado_alertas_eje2(3) = listado_alertas_eje2(3) & ", " & vuelta_modulo
                                    hay_alertas_temp2 = True
                                Else
                                    Lista_alarma_sensor_hilera3.Item(vuelta_modulo) = 0
                                End If
                            End If

                            'Corre el lugar de lectura Hex
                            inicio_de_mensaje = inicio_de_mensaje + 2


                            'valores giro palier hex
                            'Lee los valores en la cadena
                            Try
                                mensaje_temporal = Convert.ToInt32(sentencia_sembradora.Substring(inicio_de_mensaje, 2), 16)
                                'Carga los valores
                                valor_giro_palier(vuelta_modulo) = CStr(Format(mensaje_temporal, "000"))
                            Catch
                                valor_giro_palier(vuelta_modulo) = "000"
                            End Try
                            'chequea que los valores estén dentro del rango
                            Try
                                If CInt(valor_giro_palier(vuelta_modulo)) < 0 Or CInt(valor_giro_palier(vuelta_modulo)) > 255 Then valor_giro_palier(vuelta_modulo) = "000"

                            Catch
                            End Try

                            If valor_giro_palier(vuelta_modulo) > 0 And tarea_del_eje(4) = "Cardan" And sensor_de_giro_habilitado((4 + ((vuelta_modulo - 1) * 4))) = True Then
                                palier_girando = True
                            End If
                            If sensor_de_giro_habilitado((4 + ((vuelta_modulo - 1) * 4))) = True Then
                                eje_esta_habilitado_temporal(4) = True
                            End If
                            'Alarma
                            If ((CDbl(valor_giro_palier(vuelta_modulo) / velocidad_promedio) <= ((vueltas_metro(4) * pulsos_vuelta(4)) - ((vueltas_metro(4) * pulsos_vuelta(4)) * alarma_hilera_porcentaje(4) / 100))) Or (CDbl(valor_giro_palier(vuelta_modulo) / velocidad_promedio) >= ((vueltas_metro(4) * pulsos_vuelta(4)) + ((vueltas_metro(4) * pulsos_vuelta(4)) * alarma_hilera_porcentaje(4) / 100)))) And sensor_de_giro_habilitado((4 + ((vuelta_modulo - 1) * 4))) = True And alarma_hilera(4) = True Then
                                Lista_alarma_sensor_hilera4.Item(vuelta_modulo) = 2
                                listado_alarmas_eje2(4) = listado_alarmas_eje2(4) & ", " & vuelta_modulo
                                hay_alarmas_temp2 = True
                            Else
                                If ((CDbl(valor_giro_palier(vuelta_modulo) / velocidad_promedio) <= ((vueltas_metro(4) * pulsos_vuelta(4)) - ((vueltas_metro(4) * pulsos_vuelta(4)) * alarma_hilera_porcentaje(4) / 100))) Or (CDbl(valor_giro_palier(vuelta_modulo) / velocidad_promedio) >= ((vueltas_metro(4) * pulsos_vuelta(4)) + ((vueltas_metro(4) * pulsos_vuelta(4)) * alarma_hilera_porcentaje(4) / 100)))) And sensor_de_giro_habilitado((4 + ((vuelta_modulo - 1) * 4))) = True And alarma_hilera(4) = True Then
                                    Lista_alarma_sensor_hilera4.Item(vuelta_modulo) = 1
                                    listado_alertas_eje2(4) = listado_alertas_eje2(4) & ", " & vuelta_modulo
                                    hay_alertas_temp2 = True
                                Else
                                    Lista_alarma_sensor_hilera4.Item(vuelta_modulo) = 0
                                End If
                            End If


                            'Corre el lugar de lectura Hex
                            inicio_de_mensaje = inicio_de_mensaje + 2



                            'valores altura tolva semilla hex
                            'Lee los valores en la cadena
                            Try
                                mensaje_temporal = Convert.ToInt32(sentencia_sembradora.Substring(inicio_de_mensaje, 2), 16)
                                'Carga los valores
                                valor_altura_tolva_semillas(vuelta_modulo) = CStr(Format(mensaje_temporal, "000"))
                            Catch
                                valor_altura_tolva_semillas(vuelta_modulo) = "000"
                            End Try
                            'chequea que los valores estén dentro del rango
                            Try
                                If CInt(valor_altura_tolva_semillas(vuelta_modulo)) < 0 Or CInt(valor_altura_tolva_semillas(vuelta_modulo)) > 255 Then valor_altura_tolva_semillas(vuelta_modulo) = "000"
                            Catch
                            End Try
                            Try
                                'Guarda los valores en la lista de altura de tolva de semillas
                                Lista_altura_tolva_semillas(vuelta_modulo).Add(CDbl(valor_altura_tolva_semillas(vuelta_modulo)))
                                If Lista_altura_tolva_semillas(vuelta_modulo).Count > 10 Then Lista_altura_tolva_semillas(vuelta_modulo).RemoveRange(0, (Lista_altura_tolva_semillas(vuelta_modulo).Count - 10))
                                If Lista_altura_tolva_semillas(vuelta_modulo).Count > 0 Then
                                    valor_altura_tolva_semillas(vuelta_modulo) = Format((Lista_altura_tolva_semillas(vuelta_modulo).Sum / Lista_altura_tolva_semillas(vuelta_modulo).Count), "000")
                                End If
                            Catch
                            End Try

                            'Corre el lugar de lectura Hex
                            inicio_de_mensaje = inicio_de_mensaje + 2

                            'valores altura tolva fertilizante en linea hex
                            'Lee los valores en la cadena
                            Try
                                mensaje_temporal = Convert.ToInt32(sentencia_sembradora.Substring(inicio_de_mensaje, 2), 16)
                                'Carga los valores
                                valor_altura_tolva_fertilizacion_en_linea(vuelta_modulo) = CStr(Format(mensaje_temporal, "000"))
                            Catch
                                valor_altura_tolva_fertilizacion_en_linea(vuelta_modulo) = "000"
                            End Try
                            'chequea que los valores estén dentro del rango

                            Try
                                If CInt(valor_altura_tolva_fertilizacion_en_linea(vuelta_modulo)) < 0 Or CInt(valor_altura_tolva_fertilizacion_en_linea(vuelta_modulo)) > 255 Then valor_altura_tolva_fertilizacion_en_linea(vuelta_modulo) = "000"
                            Catch
                            End Try
                            'Corre el lugar de lectura Hex
                            inicio_de_mensaje = inicio_de_mensaje + 2

                            'valores altura tolva fertilizante lateral hex
                            'Lee los valores en la cadena
                            Try
                                mensaje_temporal = Convert.ToInt32(sentencia_sembradora.Substring(inicio_de_mensaje, 2), 16)
                                'Carga los valores
                                valor_altura_tolva_fertilizacion_lateral(vuelta_modulo) = CStr(Format(mensaje_temporal, "000"))
                            Catch
                                valor_altura_tolva_fertilizacion_lateral(vuelta_modulo) = "000"
                            End Try
                            'chequea que los valores estén dentro del rango
                            Try
                                If CInt(valor_altura_tolva_fertilizacion_lateral(vuelta_modulo)) < 0 Or CInt(valor_altura_tolva_fertilizacion_lateral(vuelta_modulo)) > 255 Then valor_altura_tolva_fertilizacion_lateral(vuelta_modulo) = "000"
                            Catch
                            End Try
                            'Corre el lugar de lectura Hex
                            inicio_de_mensaje = inicio_de_mensaje + 2

                            'valores acelerómetro hex

                            'Lee los valores de maxima del eje x en la cadena
                            Try
                                mensaje_temporal = Convert.ToInt32(sentencia_sembradora.Substring(inicio_de_mensaje, 3), 16)
                                'Carga los valores
                                valor_maximo_eje_x_acelerometro(vuelta_modulo) = CStr(Format(mensaje_temporal, "0000"))
                            Catch
                                valor_maximo_eje_x_acelerometro(vuelta_modulo) = "0000"
                            End Try
                            'chequea que los valores estén dentro del rango

                            Try
                                If CInt(valor_maximo_eje_x_acelerometro(vuelta_modulo)) < 0 Or CInt(valor_maximo_eje_x_acelerometro(vuelta_modulo)) > 4095 Then valor_maximo_eje_x_acelerometro(vuelta_modulo) = "0000"
                            Catch
                            End Try
                            'Corre el lugar de lectura Hex
                            inicio_de_mensaje = inicio_de_mensaje + 3

                            'Lee los valores promedio del eje x en la cadena
                            Try
                                mensaje_temporal = Convert.ToInt32(sentencia_sembradora.Substring(inicio_de_mensaje, 2), 16)
                                'Carga los valores
                                valor_promedio_eje_x_acelerometro(vuelta_modulo) = CStr(Format(mensaje_temporal, "000"))
                            Catch
                                valor_promedio_eje_x_acelerometro(vuelta_modulo) = "000"
                            End Try
                            'chequea que los valores estén dentro del rango
                            Try
                                If CInt(valor_promedio_eje_x_acelerometro(vuelta_modulo)) < 0 Or CInt(valor_promedio_eje_x_acelerometro(vuelta_modulo)) > 4095 Then valor_promedio_eje_x_acelerometro(vuelta_modulo) = "0000"
                            Catch
                            End Try
                            'Corre el lugar de lectura Hex
                            inicio_de_mensaje = inicio_de_mensaje + 2

                            'Lee los valores de maxima del eje y en la cadena
                            Try
                                mensaje_temporal = Convert.ToInt32(sentencia_sembradora.Substring(inicio_de_mensaje, 3), 16)
                                'Carga los valores
                                valor_maximo_eje_y_acelerometro(vuelta_modulo) = CStr(Format(mensaje_temporal, "0000"))
                            Catch
                                valor_maximo_eje_y_acelerometro(vuelta_modulo) = "0000"
                            End Try
                            'chequea que los valores estén dentro del rango
                            Try
                                If CInt(valor_maximo_eje_y_acelerometro(vuelta_modulo)) < 0 Or CInt(valor_maximo_eje_y_acelerometro(vuelta_modulo)) > 4095 Then valor_maximo_eje_y_acelerometro(vuelta_modulo) = "0000"
                            Catch
                            End Try
                            'Corre el lugar de lectura Hex
                            inicio_de_mensaje = inicio_de_mensaje + 3

                            'Lee los valores promedio del eje y en la cadena
                            Try
                                mensaje_temporal = Convert.ToInt32(sentencia_sembradora.Substring(inicio_de_mensaje, 2), 16)
                                'Carga los valores
                                valor_promedio_eje_y_acelerometro(vuelta_modulo) = CStr(Format(mensaje_temporal, "000"))
                            Catch
                                valor_promedio_eje_y_acelerometro(vuelta_modulo) = "000"
                            End Try
                            'chequea que los valores estén dentro del rango
                            Try
                                If CInt(valor_promedio_eje_y_acelerometro(vuelta_modulo)) < 0 Or CInt(valor_promedio_eje_y_acelerometro(vuelta_modulo)) > 4095 Then valor_promedio_eje_y_acelerometro(vuelta_modulo) = "0000"
                            Catch
                            End Try
                            'Corre el lugar de lectura Hex
                            inicio_de_mensaje = inicio_de_mensaje + 2


                            'Lee los valores de maxima del eje z en la cadena
                            Try
                                mensaje_temporal = Convert.ToInt32(sentencia_sembradora.Substring(inicio_de_mensaje, 3), 16)
                                'Carga los valores
                                valor_maximo_eje_z_acelerometro(vuelta_modulo) = CStr(Format(mensaje_temporal, "0000"))
                            Catch
                                valor_maximo_eje_z_acelerometro(vuelta_modulo) = "0000"
                            End Try
                            'chequea que los valores estén dentro del rango
                            Try
                                If CInt(valor_maximo_eje_z_acelerometro(vuelta_modulo)) < 0 Or CInt(valor_maximo_eje_z_acelerometro(vuelta_modulo)) > 4095 Then valor_maximo_eje_z_acelerometro(vuelta_modulo) = "0000"
                            Catch
                            End Try

                            'Corre el lugar de lectura Hex
                            inicio_de_mensaje = inicio_de_mensaje + 3

                            'Lee los valores promedio del eje z en la cadena
                            Try
                                mensaje_temporal = Convert.ToInt32(sentencia_sembradora.Substring(inicio_de_mensaje, 2), 16)
                                'Carga los valores
                                valor_promedio_eje_z_acelerometro(vuelta_modulo) = CStr(Format(mensaje_temporal, "000"))
                            Catch
                                valor_promedio_eje_z_acelerometro(vuelta_modulo) = "000"
                            End Try
                            'chequea que los valores estén dentro del rango
                            Try
                                If CInt(valor_promedio_eje_z_acelerometro(vuelta_modulo)) < 0 Or CInt(valor_promedio_eje_z_acelerometro(vuelta_modulo)) > 4095 Then valor_promedio_eje_z_acelerometro(vuelta_modulo) = "0000"
                            Catch
                            End Try
                            'Corre el lugar de lectura Hex
                            inicio_de_mensaje = inicio_de_mensaje + 2

                            'valores sensor posicion cuchillas hex
                            'por ahora no se usan
                        Next
                        eje_esta_habilitado(1) = eje_esta_habilitado_temporal(1)
                        eje_esta_habilitado(2) = eje_esta_habilitado_temporal(2)
                        eje_esta_habilitado(3) = eje_esta_habilitado_temporal(3)
                        eje_esta_habilitado(4) = eje_esta_habilitado_temporal(4)
                        'se fija si se dan las condiciones de siembra
                        'palier_girando, velocidad mayor a 2.5 km y sensor clavado
                        If (palier_girando = False And maquina_clavada = False) Or velocidad_promedio < 0.7 Then
                            siembra = False
                            'pone en cero los valores que muestra en pantalla en los paneles
                            semillas_por_metro_maquina = "00.00"
                            indice_d_maquina = "00.0"
                            indice_m_maquina = "00.0"
                            indice_a_maquina = "00.0"
                            indice_c_maquina = "00.0"
                            menor_semillas_por_metro_maquina = "00.00"
                            cuerpo_menor_semillas_por_metro_maquina = "0"
                            menor_indice_d_maquina = "00.0"
                            cuerpo_menor_indice_d_maquina = "0"
                            menor_indice_m_maquina = "00.0"
                            cuerpo_menor_indice_m_maquina = "0"
                            menor_indice_a_maquina = "00.0"
                            cuerpo_menor_indice_a_maquina = "0"
                            menor_indice_c_maquina = "00.0"
                            cuerpo_menor_indice_c_maquina = "0"
                            mayor_semillas_por_metro_maquina = "00.00"
                            cuerpo_mayor_semillas_por_metro_maquina = "0"
                            mayor_indice_d_maquina = "00.0"
                            cuerpo_mayor_indice_d_maquina = "0"
                            mayor_indice_m_maquina = "00.0"
                            cuerpo_mayor_indice_m_maquina = "0"
                            mayor_indice_a_maquina = "00.0"
                            cuerpo_mayor_indice_a_maquina = "0"
                            mayor_indice_c_maquina = "00.0"
                            cuerpo_mayor_indice_c_maquina = "0"

                            'pone todo en cero, con estado 7 y no saltan las alarmas
                            For giro As Integer = 1 To cantidad_cuerpos
                                semillas_totales_surco(giro) = "000"
                                lista_semillas_totales_surco(giro).Clear()
                                velocidad_del_cuerpo(giro) = "00.00"
                                lista_velocidad_del_cuerpo(giro).Clear()
                                totales_d_surco(giro) = "00.0"
                                lista_totales_d_surco(giro).Clear()
                                totales_m_surco(giro) = "00.0"
                                lista_totales_m_surco(giro).Clear()
                                indice_c_surco(giro) = "00.0"
                                lista_indice_c_surco(giro).Clear()
                                fertilizante_en_linea_surco(giro) = "0"
                                lista_fertilizante_en_linea_surco(giro).Clear()
                                fertilizante_lateral_surco(giro) = "0"
                                lista_fertilizante_lateral_surco(giro).Clear()
                                estado_del_sensor(giro) = "0"
                                semillas_por_metro_surco(giro) = "00.0"
                                indice_d_surco(giro) = "00.0"
                                indice_m_surco(giro) = "00.0"
                                indice_a_surco(giro) = "00.0"
                                indice_fertilizante_en_linea_surco(giro) = 0
                                indice_fertilizante_lateral_surco(giro) = 0

                                lista_semillas_totales_surco(giro).Clear()
                                lista_velocidad_del_cuerpo(giro).Clear()
                                lista_totales_d_surco(giro).Clear()
                                lista_totales_m_surco(giro).Clear()
                                lista_indice_c_surco(giro).Clear()
                                lista_fertilizante_en_linea_surco(giro).Clear()
                                lista_fertilizante_lateral_surco(giro).Clear()


                                If sensor_siembra_activo(giro) = True Then
                                    indice_estado_del_sensor(giro) = 7
                                End If

                            Next
                            velocidad_promedio = Nothing

                            'ya que no está sembrando, vuelve atrás las alarmas de los módulos
                            Lista_alarma_sensor_hilera1 = Lista_alarma_sensor_hilera_limpieza
                            Lista_alarma_sensor_hilera2 = Lista_alarma_sensor_hilera_limpieza
                            Lista_alarma_sensor_hilera3 = Lista_alarma_sensor_hilera_limpieza
                            Lista_alarma_sensor_hilera4 = Lista_alarma_sensor_hilera_limpieza
                            'vuelve atras tambien las listas de los cuerpos
                            Lista_alarma_semillas_metro = Lista_alarma_semillas_metro_limpieza
                            Lista_alarma_indice_calidad_siembra = Lista_alarma_indice_calidad_siembra_limpieza
                            Lista_alarma_indice_fallos = Lista_alarma_indice_fallos_limpieza
                            Lista_alarma_indice_multiples = Lista_alarma_indice_multiples_limpieza

                            listado_alarmas_eje(1) = ""
                            listado_alarmas_eje(2) = ""
                            listado_alarmas_eje(3) = ""
                            listado_alarmas_eje(4) = ""
                            listado_alarmas_semillas = ""
                            listado_alarmas_dobles = ""
                            listado_alarmas_fallos = ""
                            listado_alarmas_calidad_alimentacion = ""

                            listado_alertas_eje(1) = ""
                            listado_alertas_eje(2) = ""
                            listado_alertas_eje(3) = ""
                            listado_alertas_eje(4) = ""
                            listado_alertas_semillas = ""
                            listado_alertas_dobles = ""
                            listado_alertas_fallos = ""
                            listado_alertas_calidad_alimentacion = ""




                            'limpia los listados de los textos de las alarmas
                            listado_alarmas_eje2(1) = ""
                            listado_alarmas_eje2(2) = ""
                            listado_alarmas_eje2(3) = ""
                            listado_alarmas_eje2(4) = ""
                            listado_alarmas_semillas2 = ""
                            listado_alarmas_dobles2 = ""
                            listado_alarmas_fallos2 = ""
                            listado_alarmas_calidad_alimentacion2 = ""
                            'limpia los listados de los textos de las alertas
                            listado_alertas_eje2(1) = ""
                            listado_alertas_eje2(2) = ""
                            listado_alertas_eje2(3) = ""
                            listado_alertas_eje2(4) = ""
                            listado_alertas_semillas2 = ""
                            listado_alertas_dobles2 = ""
                            listado_alertas_fallos2 = ""
                            listado_alertas_calidad_alimentacion2 = ""

                            hay_alarmas_temp2 = False
                            hay_alertas_temp2 = False
                            hay_alarmas_temp = False
                            hay_alertas_temp = False

                        Else

                            'hasta aca lee los modulos

                            'corrobora las alarmas de velocidad
                            If menu_visible = False Then
                                If velocidad_del_gps > 0 Then
                                    If vel_minima_activada = True Then
                                        If velocidad_del_gps * 0.036 < vel_minima Then
                                            My.Computer.Audio.Play(Application.StartupPath & "\sonidos\beep_vel.wav")
                                        End If
                                    End If
                                    If vel_maxima_activada = True Then
                                        If velocidad_del_gps * 0.036 > vel_maxima Then
                                            My.Computer.Audio.Play(Application.StartupPath & "\sonidos\beep_vel.wav")
                                        End If
                                    End If
                                End If
                            End If

                            siembra = True
                            inicio_de_mensaje = 1
                            'Acá lee las 90 ECU de Cuerpo
                            'busca los valores de los menores y mayores cuerpos
                            'cuerpo_mayor_indice_a_maquina = 0
                            'cuerpo_mayor_indice_c_maquina = 0
                            'cuerpo_mayor_indice_d_maquina = 0
                            'cuerpo_mayor_indice_m_maquina = 0
                            'cuerpo_mayor_semillas_por_metro_maquina = 0
                            'cuerpo_menor_indice_a_maquina = 91
                            'cuerpo_menor_indice_c_maquina = 91
                            'cuerpo_menor_indice_d_maquina = 91
                            'cuerpo_menor_indice_m_maquina = 91
                            'cuerpo_menor_semillas_por_metro_maquina = 91
                            semillas_por_metro_surco(91) = 300
                            indice_a_surco(91) = 100
                            indice_c_surco(91) = 100
                            indice_d_surco(91) = 100
                            indice_m_surco(91) = 100

                            Dim cuerpo_mayor_semillas_por_metro_maquina_temporal As String = 0
                            Dim cuerpo_mayor_indice_a_maquina_temporal As String = 0
                            Dim cuerpo_mayor_indice_c_maquina_temporal As String = 0
                            Dim cuerpo_mayor_indice_d_maquina_temporal As String = 0
                            Dim cuerpo_mayor_indice_m_maquina_temporal As String = 0

                            Dim cuerpo_menor_semillas_por_metro_maquina_temporal As String = 91
                            Dim cuerpo_menor_indice_a_maquina_temporal As String = 91
                            Dim cuerpo_menor_indice_c_maquina_temporal As String = 91
                            Dim cuerpo_menor_indice_d_maquina_temporal As String = 91
                            Dim cuerpo_menor_indice_m_maquina_temporal As String = 91

                            For vuelta_cuerpo = 1 To cantidad_cuerpos
                                If sensor_siembra_activo(vuelta_cuerpo) = True Then
                                    'Lee los valores en la cadena
                                    'Semillas totales en Hexa

                                    Try
                                        mensaje_temporal = Convert.ToInt32(sentencia_sembradora.Substring(inicio_de_mensaje, 3), 16)
                                        'Toma los valores independientes, para saber si está sembrando
                                        semillas_independientes(vuelta_cuerpo) = mensaje_temporal
                                        'Carga los valores
                                        semillas_totales_surco(vuelta_cuerpo) = CStr(Format(mensaje_temporal, "000"))
                                    Catch
                                        'Carga los valores si hubo un error
                                        semillas_totales_surco(vuelta_cuerpo) = "000"
                                    End Try
                                    If sensor_planteo(vuelta_cuerpo) = True Then
                                        'chequea que los valores estén dentro del rango
                                        Try
                                            If CInt(semillas_totales_surco(vuelta_cuerpo)) < 0 Or CInt(semillas_totales_surco(vuelta_cuerpo)) > 200 Then semillas_totales_surco(vuelta_cuerpo) = "000"
                                            'Guarda los valores en la lista de semillas totales del cuerpo
                                            lista_semillas_totales_surco(vuelta_cuerpo).Add(CDbl(semillas_totales_surco(vuelta_cuerpo)))
                                            If lista_semillas_totales_surco(vuelta_cuerpo).Count > segundos_para_promediar Then lista_semillas_totales_surco(vuelta_cuerpo).RemoveRange(0, (lista_semillas_totales_surco(vuelta_cuerpo).Count - segundos_para_promediar))
                                            If segundos_para_promediar > 0 And lista_semillas_totales_surco(vuelta_cuerpo).Count > 0 Then
                                                semillas_totales_surco(vuelta_cuerpo) = Format((lista_semillas_totales_surco(vuelta_cuerpo).Sum / lista_semillas_totales_surco(vuelta_cuerpo).Count), "00.0")
                                            End If
                                            If lista_semillas_totales_surco(vuelta_cuerpo).Sum = 0 Then lista_semillas_totales_surco(vuelta_cuerpo).Clear()
                                        Catch
                                        End Try

                                        'Corre el lugar de lectura Hex
                                        inicio_de_mensaje = inicio_de_mensaje + 3

                                        'Velocidad Hex

                                        Try
                                            mensaje_temporal = Convert.ToInt32(sentencia_sembradora.Substring(inicio_de_mensaje, 3), 16)
                                            'Estados del sensor
                                            velocidad_del_cuerpo(vuelta_cuerpo) = CStr(Format((mensaje_temporal / 100), "00.00"))
                                        Catch
                                            velocidad_del_cuerpo(vuelta_cuerpo) = "00.00"
                                        End Try
                                        'chequea que los valores estén dentro del rango
                                        Try
                                            If CInt(velocidad_del_cuerpo(vuelta_cuerpo)) < 0 Then velocidad_del_cuerpo(vuelta_cuerpo) = "00.00"

                                            If velocidad_del_gps > 0 And velocidad_del_cuerpo(vuelta_cuerpo) = "00.00" Then
                                                velocidad_del_cuerpo(vuelta_cuerpo) = CStr(Format((velocidad_del_gps / 100), "00.00"))
                                            Else
                                                velocidad_del_cuerpo(vuelta_cuerpo) = "00.00"
                                            End If
                                            If Principal.autorizacion_siete = Principal.numero_siete And coeficiente_de_curva(vuelta_cuerpo) <> 1 Then
                                                velocidad_del_cuerpo(vuelta_cuerpo) = CStr(Format((distancia_encoder_s * coeficiente_de_curva(vuelta_cuerpo)), "00.00"))
                                            End If
                                        Catch
                                            velocidad_del_cuerpo(vuelta_cuerpo) = "00.00"
                                        End Try

                                        If sim_velocidad = True Then
                                            If CDbl(velocidad_simulada) > 0 Then
                                                velocidad_del_cuerpo(vuelta_cuerpo) = CStr(Format((CDbl(velocidad_simulada) / 3.6), "00.00"))
                                            Else
                                                velocidad_del_cuerpo(vuelta_cuerpo) = "00.00"
                                            End If
                                            'velocidad_del_gps = CInt(CDbl(velocidad_simulada))
                                        End If
                                        'chequea que los valores estén dentro del rango
                                        Try
                                            If CInt(velocidad_del_cuerpo(vuelta_cuerpo)) < 0 Then velocidad_del_cuerpo(vuelta_cuerpo) = "00.00"
                                            'Guarda los valores en la lista de velocidad del cuerpo
                                            'fffff
                                            lista_semillas_totales_surco(vuelta_cuerpo).Add(CDbl(semillas_totales_surco(vuelta_cuerpo)))
                                            If lista_semillas_totales_surco(vuelta_cuerpo).Count > segundos_para_promediar Then lista_semillas_totales_surco(vuelta_cuerpo).RemoveRange(0, (lista_semillas_totales_surco(vuelta_cuerpo).Count - segundos_para_promediar))
                                            If segundos_para_promediar > 0 And lista_semillas_totales_surco(vuelta_cuerpo).Count > 0 Then
                                                semillas_totales_surco(vuelta_cuerpo) = Format((lista_semillas_totales_surco(vuelta_cuerpo).Sum / lista_semillas_totales_surco(vuelta_cuerpo).Count), "00.0")
                                            End If
                                            If lista_semillas_totales_surco(vuelta_cuerpo).Sum = 0 Then lista_semillas_totales_surco(vuelta_cuerpo).Clear()
                                            'fffff


                                            lista_velocidad_del_cuerpo(vuelta_cuerpo).Add(CDbl(velocidad_del_cuerpo(vuelta_cuerpo)))
                                            If lista_velocidad_del_cuerpo(vuelta_cuerpo).Count > segundos_para_promediar Then lista_velocidad_del_cuerpo(vuelta_cuerpo).RemoveRange(0, (lista_velocidad_del_cuerpo(vuelta_cuerpo).Count - segundos_para_promediar))
                                            If segundos_para_promediar > 0 And lista_velocidad_del_cuerpo(vuelta_cuerpo).Count > 0 Then
                                                velocidad_del_cuerpo(vuelta_cuerpo) = (lista_velocidad_del_cuerpo(vuelta_cuerpo).Sum / lista_velocidad_del_cuerpo(vuelta_cuerpo).Count)
                                                'If lista_velocidad_del_cuerpo(vuelta_cuerpo).Item(2) > 2 And lista_velocidad_del_cuerpo(vuelta_cuerpo).Item(1) > 2 Then
                                                'If (lista_velocidad_del_cuerpo(vuelta_cuerpo).Item(2) > (lista_velocidad_del_cuerpo(vuelta_cuerpo).Item(1) + 2)) Or lista_velocidad_del_cuerpo(vuelta_cuerpo).Item(2) > 5 Then lista_velocidad_del_cuerpo(vuelta_cuerpo).Item(2) = lista_velocidad_del_cuerpo(vuelta_cuerpo).Item(1)
                                            End If
                                            If lista_velocidad_del_cuerpo(vuelta_cuerpo).Sum = 0 Then lista_velocidad_del_cuerpo(vuelta_cuerpo).Clear()
                                            'velocidad_del_cuerpo(vuelta_cuerpo) = Format((lista_velocidad_del_cuerpo(vuelta_cuerpo).Sum / lista_velocidad_del_cuerpo(vuelta_cuerpo).Count), "00.00")
                                            'End If
                                        Catch
                                        End Try

                                        If velocidad_del_cuerpo(vuelta_cuerpo) <= 0.7 Then
                                            'suma la cantidad de registros
                                            'pone todos los valores en cero y corre el inicio de la lectura
                                            inicio_de_mensaje = inicio_de_mensaje + 11

                                            'pone los valores del sensor en cero
                                            semillas_independientes(vuelta_cuerpo) = 0
                                            semillas_totales_surco(vuelta_cuerpo) = "000"
                                            lista_semillas_totales_surco(vuelta_cuerpo).Clear()
                                            velocidad_del_cuerpo(vuelta_cuerpo) = "00.00"
                                            lista_velocidad_del_cuerpo(vuelta_cuerpo).Clear()
                                            totales_d_surco(vuelta_cuerpo) = "00.0"
                                            lista_totales_d_surco(vuelta_cuerpo).Clear()
                                            totales_m_surco(vuelta_cuerpo) = "00.0"
                                            lista_totales_m_surco(vuelta_cuerpo).Clear()
                                            indice_c_surco(vuelta_cuerpo) = "00.0"
                                            lista_indice_c_surco(vuelta_cuerpo).Clear()
                                            fertilizante_en_linea_surco(vuelta_cuerpo) = "0"
                                            lista_fertilizante_en_linea_surco(vuelta_cuerpo).Clear()
                                            fertilizante_lateral_surco(vuelta_cuerpo) = "0"
                                            lista_fertilizante_lateral_surco(vuelta_cuerpo).Clear()
                                            estado_del_sensor(vuelta_cuerpo) = "0"
                                            semillas_por_metro_surco(vuelta_cuerpo) = "00.0"
                                            indice_d_surco(vuelta_cuerpo) = "00.0"
                                            indice_m_surco(vuelta_cuerpo) = "00.0"
                                            indice_a_surco(vuelta_cuerpo) = "00.0"
                                            indice_fertilizante_en_linea_surco(vuelta_cuerpo) = 0
                                            indice_fertilizante_lateral_surco(vuelta_cuerpo) = 0

                                            lista_semillas_totales_surco(vuelta_cuerpo).Clear()
                                            lista_velocidad_del_cuerpo(vuelta_cuerpo).Clear()
                                            lista_totales_d_surco(vuelta_cuerpo).Clear()
                                            lista_totales_m_surco(vuelta_cuerpo).Clear()
                                            lista_indice_c_surco(vuelta_cuerpo).Clear()
                                            lista_fertilizante_en_linea_surco(vuelta_cuerpo).Clear()
                                            lista_fertilizante_lateral_surco(vuelta_cuerpo).Clear()
                                            If sensor_siembra_activo(vuelta_cuerpo) = True Then
                                                indice_estado_del_sensor(vuelta_cuerpo) = 7
                                            End If

                                            'pone la alarma en cero
                                            Lista_alarma_semillas_metro.Item(vuelta_cuerpo) = 0
                                            Lista_alarma_indice_calidad_siembra.Item(vuelta_cuerpo) = 0
                                            Lista_alarma_indice_fallos.Item(vuelta_cuerpo) = 0
                                            Lista_alarma_indice_multiples.Item(vuelta_cuerpo) = 0
                                        Else
                                            'Corre el lugar de lectura
                                            inicio_de_mensaje = inicio_de_mensaje + 3

                                            'Totales D en Hexa
                                            Try
                                                mensaje_temporal = Convert.ToInt32(sentencia_sembradora.Substring(inicio_de_mensaje, 2), 16)
                                                'Carga los valores
                                                totales_d_surco(vuelta_cuerpo) = CStr(Format(mensaje_temporal, "00.0"))
                                            Catch
                                                'Carga los valores si hubo error
                                                totales_d_surco(vuelta_cuerpo) = "00.0"
                                            End Try
                                            'chequea que los valores estén dentro del rango
                                            Try
                                                If CInt(totales_d_surco(vuelta_cuerpo)) < 0 Or CInt(totales_d_surco(vuelta_cuerpo)) > 100 Then totales_d_surco(vuelta_cuerpo) = "00.0"
                                                'Guarda los valores en la lista de totales D del cuerpo
                                                lista_totales_d_surco(vuelta_cuerpo).Add(CDbl(totales_d_surco(vuelta_cuerpo)))
                                                If lista_totales_d_surco(vuelta_cuerpo).Count > segundos_para_promediar Then lista_totales_d_surco(vuelta_cuerpo).RemoveRange(0, (lista_totales_d_surco(vuelta_cuerpo).Count - segundos_para_promediar))
                                                If segundos_para_promediar > 0 And lista_totales_d_surco(vuelta_cuerpo).Count > 0 Then
                                                    totales_d_surco(vuelta_cuerpo) = Format((lista_totales_d_surco(vuelta_cuerpo).Sum / lista_totales_d_surco(vuelta_cuerpo).Count), "00.0")
                                                End If
                                            Catch
                                            End Try

                                            'Corre el lugar de lectura Hex
                                            inicio_de_mensaje = inicio_de_mensaje + 2

                                            'Indice M en Hexa
                                            Try
                                                mensaje_temporal = Convert.ToInt32(sentencia_sembradora.Substring(inicio_de_mensaje, 2), 16)
                                                'Carga los valores
                                                totales_m_surco(vuelta_cuerpo) = CStr(Format(mensaje_temporal, "00.0"))
                                            Catch
                                                'Carga los valores si hubo error
                                                totales_m_surco(vuelta_cuerpo) = "00.0"
                                            End Try
                                            'chequea que los valores estén dentro del rango
                                            Try
                                                If CInt(totales_m_surco(vuelta_cuerpo)) < 0 Or CInt(totales_m_surco(vuelta_cuerpo)) > 100 Then totales_m_surco(vuelta_cuerpo) = "00.0"
                                                'Guarda los valores en la lista de totales M del cuerpo
                                                lista_totales_m_surco(vuelta_cuerpo).Add(CDbl(totales_m_surco(vuelta_cuerpo)))
                                                If lista_totales_m_surco(vuelta_cuerpo).Count > segundos_para_promediar Then lista_totales_m_surco(vuelta_cuerpo).RemoveRange(0, (lista_totales_m_surco(vuelta_cuerpo).Count - segundos_para_promediar))
                                                If segundos_para_promediar > 0 And lista_totales_m_surco(vuelta_cuerpo).Count > 0 Then
                                                    totales_m_surco(vuelta_cuerpo) = Format((lista_totales_m_surco(vuelta_cuerpo).Sum / lista_totales_m_surco(vuelta_cuerpo).Count), "00.00")
                                                End If
                                            Catch
                                            End Try
                                            'Corre el lugar de lectura Hex
                                            inicio_de_mensaje = inicio_de_mensaje + 2

                                            'Indice C en Hexa
                                            Try
                                                mensaje_temporal = Convert.ToInt32(sentencia_sembradora.Substring(inicio_de_mensaje, 2), 16)
                                                'Carga los valores
                                                indice_c_surco(vuelta_cuerpo) = CStr(Format(mensaje_temporal, "00.0"))
                                            Catch
                                                'Carga los valores si hubo error
                                                indice_c_surco(vuelta_cuerpo) = "00.0"
                                            End Try

                                            'Convierte los valores de indice C de acuerdo a la tasa de prescripción de las semillas
                                            If CDbl(indice_c_surco(vuelta_cuerpo)) > 0 And semillas_prescriptas > 0 And semillas_prescriptas_surco(vuelta_cuerpo) > 0 Then
                                                indice_c_surco(vuelta_cuerpo) = CStr(Format(((CDbl(indice_c_surco(vuelta_cuerpo)) / semillas_prescriptas) * semillas_prescriptas_surco(vuelta_cuerpo)), "00.0"))
                                            End If
                                            'Hasta acá

                                            'chequea que los valores estén dentro del rango
                                            Try
                                                If CInt(indice_c_surco(vuelta_cuerpo)) < 0 Or CInt(indice_c_surco(vuelta_cuerpo)) > 100 Then indice_c_surco(vuelta_cuerpo) = "00.0"
                                                'Guarda los valores en la lista de indices C del cuerpo
                                                lista_indice_c_surco(vuelta_cuerpo).Add(CDbl(indice_c_surco(vuelta_cuerpo)))
                                                If lista_indice_c_surco(vuelta_cuerpo).Count > segundos_para_promediar Then lista_indice_c_surco(vuelta_cuerpo).RemoveRange(0, (lista_indice_c_surco(vuelta_cuerpo).Count - segundos_para_promediar))
                                                If segundos_para_promediar > 0 And lista_indice_c_surco(vuelta_cuerpo).Count > 0 Then
                                                    indice_c_surco(vuelta_cuerpo) = Format((lista_indice_c_surco(vuelta_cuerpo).Sum / lista_indice_c_surco(vuelta_cuerpo).Count), "00.0")
                                                End If
                                            Catch
                                            End Try

                                            'Acá se podrian aplicar los filtros de
                                            'Semillaspormeto
                                            'Dobles
                                            'fallos
                                            'indice C
                                            'se corren los filtros para cada uno de los valores, y se reemplaza el ultimo item de la
                                            'lista correspondiente, con el valor filtrado, luego se recalculan los valores de
                                            'lista.sum/lista.count
                                            If filtrado = True And estado_del_sensor(vuelta_cuerpo) <> "7" Then
                                                'declara las variables
                                                Dim valor_semillas As Double, valor_dobles As Double, valor_fallos As Double, valor_c As Double
                                                Dim nuevo_valor_semillas As Double, nuevo_valor_dobles As Double, nuevo_valor_fallos As Double, nuevo_valor_c As Double
                                                'Toma los valores crudos de las listas
                                                valor_semillas = lista_semillas_totales_surco(vuelta_cuerpo).Item(lista_semillas_totales_surco(vuelta_cuerpo).Count - 1)
                                                valor_dobles = lista_totales_d_surco(vuelta_cuerpo).Item(lista_totales_d_surco(vuelta_cuerpo).Count - 1)
                                                valor_fallos = lista_totales_m_surco(vuelta_cuerpo).Item(lista_totales_m_surco(vuelta_cuerpo).Count - 1)
                                                valor_c = lista_indice_c_surco(vuelta_cuerpo).Item(lista_indice_c_surco(vuelta_cuerpo).Count - 1)

                                                'ACA VA EL ALGORITMO DE CORRECCION


                                                'FILTRO DE SEMILLAS POR METRO
                                                If valor_semillas > (2 + (semillas_prescriptas_surco(vuelta_cuerpo) * (1.12) * velocidad_del_cuerpo(vuelta_cuerpo))) Then
                                                    If valor_semillas > 0 And valor_dobles > 2 Then
                                                        nuevo_valor_semillas = valor_semillas - valor_dobles + (1 + CInt(0.12 * valor_semillas))
                                                        nuevo_valor_c = 23
                                                        If nuevo_valor_semillas > (1.5 * semillas_prescriptas_surco(vuelta_cuerpo)) Then
                                                            nuevo_valor_dobles = (nuevo_valor_semillas - semillas_prescriptas_surco(vuelta_cuerpo))
                                                            nuevo_valor_c = 37
                                                        Else
                                                            nuevo_valor_dobles = valor_dobles
                                                            nuevo_valor_fallos = valor_fallos
                                                        End If
                                                    Else
                                                        nuevo_valor_semillas = valor_semillas
                                                        nuevo_valor_dobles = valor_dobles
                                                        nuevo_valor_fallos = valor_fallos
                                                        nuevo_valor_c = valor_c
                                                    End If
                                                Else
                                                    nuevo_valor_semillas = valor_semillas
                                                    nuevo_valor_dobles = valor_dobles
                                                    nuevo_valor_fallos = valor_fallos
                                                    nuevo_valor_c = valor_c
                                                End If

                                                'FILTO DE MULTIPLES
                                                'FILTRO DE FALLOS
                                                'FILTRO DE CALIDAD DE ALIMENTACION
                                                'HASTA ACA EL ALGORITMO DE CORRECCION


                                                'asigna los nuevos valores

                                                lista_semillas_totales_surco(vuelta_cuerpo).Item(lista_semillas_totales_surco(vuelta_cuerpo).Count - 1) = nuevo_valor_semillas
                                                lista_totales_d_surco(vuelta_cuerpo).Item(lista_totales_d_surco(vuelta_cuerpo).Count - 1) = nuevo_valor_dobles
                                                lista_totales_m_surco(vuelta_cuerpo).Item(lista_totales_m_surco(vuelta_cuerpo).Count - 1) = nuevo_valor_fallos
                                                lista_indice_c_surco(vuelta_cuerpo).Item(lista_indice_c_surco(vuelta_cuerpo).Count - 1) = nuevo_valor_c
                                                'limpia las variables
                                                valor_semillas = Nothing
                                                valor_dobles = Nothing
                                                valor_fallos = Nothing
                                                valor_c = Nothing
                                                nuevo_valor_semillas = Nothing
                                                nuevo_valor_dobles = Nothing
                                                nuevo_valor_fallos = Nothing
                                                nuevo_valor_c = Nothing
                                                'calcula los nuevos valores
                                                semillas_totales_surco(vuelta_cuerpo) = (lista_semillas_totales_surco(vuelta_cuerpo).Sum / lista_semillas_totales_surco(vuelta_cuerpo).Count)
                                                totales_d_surco(vuelta_cuerpo) = (lista_totales_d_surco(vuelta_cuerpo).Sum / lista_totales_d_surco(vuelta_cuerpo).Count)
                                                totales_m_surco(vuelta_cuerpo) = (lista_totales_m_surco(vuelta_cuerpo).Sum / lista_totales_m_surco(vuelta_cuerpo).Count)
                                                indice_c_surco(vuelta_cuerpo) = CStr(Format((lista_indice_c_surco(vuelta_cuerpo).Sum / lista_indice_c_surco(vuelta_cuerpo).Count), "00.0"))

                                            End If



                                            'fin del filtrado

                                            'Corre el lugar de lectura Hex
                                            inicio_de_mensaje = inicio_de_mensaje + 2

                                            'Estado de los sensores de fertilizante Hex

                                            'lee el estado del sensor de fertilizante en linea
                                            Try
                                                mensaje_temporal = Val(CStr(Format((Convert.ToInt32(sentencia_sembradora.Substring(inicio_de_mensaje, 1), 16)), "00").Substring(0, 1)))
                                                'Fertilizante el linea
                                                fertilizante_en_linea_surco(vuelta_cuerpo) = CStr(Format(mensaje_temporal, "0"))
                                            Catch
                                                fertilizante_en_linea_surco(vuelta_cuerpo) = "0"
                                            End Try
                                            'chequea que los valores estén dentro del rango
                                            Try
                                                If CInt(fertilizante_en_linea_surco(vuelta_cuerpo)) <> 0 And CInt(fertilizante_en_linea_surco(vuelta_cuerpo)) <> 1 Then fertilizante_en_linea_surco(vuelta_cuerpo) = "0"
                                                'Guarda los valores en la lista de fertilizante en linea
                                                lista_fertilizante_en_linea_surco(vuelta_cuerpo).Add(CDbl(fertilizante_en_linea_surco(vuelta_cuerpo)))
                                                If lista_fertilizante_en_linea_surco(vuelta_cuerpo).Count > segundos_para_promediar Then lista_fertilizante_en_linea_surco(vuelta_cuerpo).RemoveRange(0, (lista_fertilizante_en_linea_surco(vuelta_cuerpo).Count - segundos_para_promediar))
                                                If segundos_para_promediar > 0 And lista_fertilizante_en_linea_surco(vuelta_cuerpo).Count > 0 Then
                                                    fertilizante_en_linea_surco(vuelta_cuerpo) = Format((lista_fertilizante_en_linea_surco(vuelta_cuerpo).Sum / lista_fertilizante_en_linea_surco(vuelta_cuerpo).Count), "0.00")
                                                End If
                                            Catch
                                            End Try
                                            'lee el estado del sensor de fertilizante fuera de linea
                                            Try
                                                mensaje_temporal = Val(CStr(Format((Convert.ToInt32(sentencia_sembradora.Substring(inicio_de_mensaje, 1), 16)), "00").Substring(1, 1)))
                                                'Fertilizante fuera de linea
                                                fertilizante_lateral_surco(vuelta_cuerpo) = CStr(Format(mensaje_temporal, "0"))
                                            Catch
                                                fertilizante_lateral_surco(vuelta_cuerpo) = "0"
                                            End Try
                                            'chequea que los valores estén dentro del rango
                                            Try
                                                If CInt(fertilizante_lateral_surco(vuelta_cuerpo)) <> 0 And CInt(fertilizante_lateral_surco(vuelta_cuerpo)) <> 1 Then fertilizante_lateral_surco(vuelta_cuerpo) = "0"
                                                'Guarda los valores en la lista de fertilizante en linea
                                                lista_fertilizante_lateral_surco(vuelta_cuerpo).Add(CDbl(fertilizante_lateral_surco(vuelta_cuerpo)))
                                                If lista_fertilizante_lateral_surco(vuelta_cuerpo).Count > segundos_para_promediar Then lista_fertilizante_lateral_surco(vuelta_cuerpo).RemoveRange(0, (lista_fertilizante_lateral_surco(vuelta_cuerpo).Count - segundos_para_promediar))
                                                If segundos_para_promediar > 0 And lista_fertilizante_lateral_surco(vuelta_cuerpo).Count > 0 Then
                                                    fertilizante_lateral_surco(vuelta_cuerpo) = Format((lista_fertilizante_lateral_surco(vuelta_cuerpo).Sum / lista_fertilizante_lateral_surco(vuelta_cuerpo).Count), "0.00")
                                                End If
                                            Catch
                                            End Try
                                            'Corre el lugar de lectura
                                            inicio_de_mensaje = inicio_de_mensaje + 1

                                            'Acá lee el estado del sensor tal como viene del sensor (ademas lo calcula acá) este lo usaria para el modo chorrillo
                                            'Estado del sensor de siembra Hex
                                            Try
                                                mensaje_temporal = Convert.ToInt32(sentencia_sembradora.Substring(inicio_de_mensaje, 1), 16)
                                                'Estados del sensor
                                                estado_del_sensor(vuelta_cuerpo) = CStr(Format(mensaje_temporal, "0"))
                                            Catch
                                                estado_del_sensor(vuelta_cuerpo) = "0"
                                            End Try
                                            'chequea que los valores estén dentro del rango
                                            If CInt(estado_del_sensor(vuelta_cuerpo)) < 0 Or CInt(estado_del_sensor(vuelta_cuerpo)) > 5 Then estado_del_sensor(vuelta_cuerpo) = "0"


                                            inicio_de_mensaje = inicio_de_mensaje + 1

                                            'Hasta acá leyó los valores del sensor
                                            'Ahora hay que construir los valores de los promedios
                                            'Tiene que hacer los calculos
                                            'Calcula semillas por metro
                                            Try
                                                If velocidad_del_cuerpo(vuelta_cuerpo) > 0.2 And semillas_totales_surco(vuelta_cuerpo) > 0 Then
                                                    semillas_por_metro_surco(vuelta_cuerpo) = CStr(Format((semillas_totales_surco(vuelta_cuerpo) / velocidad_del_cuerpo(vuelta_cuerpo)), "00.0"))
                                                Else
                                                    semillas_por_metro_surco(vuelta_cuerpo) = "00.0"
                                                End If
                                            Catch
                                                semillas_por_metro_surco(vuelta_cuerpo) = "00.0"
                                            End Try

                                            'Alarma
                                            If ((CDbl(semillas_por_metro_surco(vuelta_cuerpo)) <= (semillas_prescriptas_surco(vuelta_cuerpo) - (semillas_prescriptas_surco(vuelta_cuerpo) * alarma_semillas_por_metro_porcentaje / 100))) Or (CDbl(semillas_por_metro_surco(vuelta_cuerpo)) >= (semillas_prescriptas_surco(vuelta_cuerpo) + (semillas_prescriptas_surco(vuelta_cuerpo) * alarma_semillas_por_metro_porcentaje / 100)))) And alarma_semillas_por_metro = True Then
                                                Lista_alarma_semillas_metro.Item(vuelta_cuerpo) = 2
                                                cuenta_alarmas_semillas = cuenta_alarmas_semillas + 1
                                                If cuenta_alarmas_semillas <= 8 Then
                                                    listado_alarmas_semillas2 = listado_alarmas_semillas2 & ", " & vuelta_cuerpo
                                                End If
                                                hay_alarmas_temp2 = True
                                            Else
                                                If ((CDbl(semillas_por_metro_surco(vuelta_cuerpo)) <= (semillas_prescriptas_surco(vuelta_cuerpo) - (semillas_prescriptas_surco(vuelta_cuerpo) * alerta_semillas_por_metro_porcentaje / 100))) Or (CDbl(semillas_por_metro_surco(vuelta_cuerpo)) >= (semillas_prescriptas_surco(vuelta_cuerpo) + (semillas_prescriptas_surco(vuelta_cuerpo) * alerta_semillas_por_metro_porcentaje / 100)))) And alarma_semillas_por_metro = True Then
                                                    Lista_alarma_semillas_metro.Item(vuelta_cuerpo) = 1
                                                    cuenta_alertas_semillas = cuenta_alertas_semillas + 1
                                                    If cuenta_alertas_semillas <= 8 Then
                                                        listado_alertas_semillas2 = listado_alertas_semillas2 & ", " & vuelta_cuerpo
                                                    End If
                                                    hay_alertas_temp2 = True
                                                Else
                                                    Lista_alarma_semillas_metro.Item(vuelta_cuerpo) = 0
                                                End If
                                            End If

                                            'Calcula indice D (multiples)
                                            Try
                                                If semillas_totales_surco(vuelta_cuerpo) > 1 Then
                                                    If (totales_d_surco(vuelta_cuerpo) * 100 / (semillas_totales_surco(vuelta_cuerpo))) = 100 Then
                                                        indice_d_surco(vuelta_cuerpo) = CStr(100)
                                                    Else
                                                        indice_d_surco(vuelta_cuerpo) = CStr(Format((totales_d_surco(vuelta_cuerpo) * 100 / (semillas_totales_surco(vuelta_cuerpo))), "00.0"))
                                                    End If
                                                Else
                                                    indice_d_surco(vuelta_cuerpo) = "00.0"
                                                End If
                                            Catch
                                                indice_d_surco(vuelta_cuerpo) = "00.0"
                                            End Try

                                            'Alarma
                                            If CDbl(indice_d_surco(vuelta_cuerpo)) >= alarma_indice_de_multiples_porcentaje And alarma_indice_de_multiples = True Then
                                                Lista_alarma_indice_multiples.Item(vuelta_cuerpo) = 2
                                                cuenta_alarmas_dobles = cuenta_alarmas_dobles + 1
                                                If cuenta_alarmas_dobles <= 8 Then
                                                    listado_alarmas_dobles2 = listado_alarmas_dobles2 & ", " & vuelta_cuerpo
                                                End If
                                                hay_alarmas_temp2 = True
                                            Else
                                                If CDbl(indice_d_surco(vuelta_cuerpo)) >= alerta_indice_de_multiples_porcentaje And alarma_indice_de_multiples = True Then
                                                    Lista_alarma_indice_multiples.Item(vuelta_cuerpo) = 1
                                                    cuenta_alertas_dobles = cuenta_alertas_dobles + 1
                                                    If cuenta_alertas_dobles <= 8 Then
                                                        listado_alertas_dobles2 = listado_alertas_dobles2 & ", " & vuelta_cuerpo
                                                    End If
                                                    hay_alertas_temp2 = True
                                                Else
                                                    Lista_alarma_indice_multiples.Item(vuelta_cuerpo) = 0

                                                End If
                                            End If

                                            'Calcula indice M (fallos)
                                            Try
                                                If semillas_totales_surco(vuelta_cuerpo) > 1 Then
                                                    If indice_m_surco(vuelta_cuerpo) = 100 Then
                                                        indice_m_surco(vuelta_cuerpo) = CStr(100)
                                                    Else
                                                        indice_m_surco(vuelta_cuerpo) = CStr(Format((totales_m_surco(vuelta_cuerpo) * 100 / (semillas_totales_surco(vuelta_cuerpo))), "00.0"))
                                                    End If
                                                Else
                                                    indice_m_surco(vuelta_cuerpo) = "00.0"
                                                End If
                                            Catch
                                                indice_m_surco(vuelta_cuerpo) = "00.0"
                                            End Try

                                            'Alarma
                                            If CDbl(indice_m_surco(vuelta_cuerpo)) >= alarma_indice_de_fallos_porcentaje And alarma_indice_de_fallos = True Then
                                                Lista_alarma_indice_fallos.Item(vuelta_cuerpo) = 2
                                                cuenta_alarmas_fallos = cuenta_alarmas_fallos + 1
                                                If cuenta_alarmas_fallos <= 8 Then
                                                    listado_alarmas_fallos2 = listado_alarmas_fallos2 & ", " & vuelta_cuerpo
                                                End If
                                                hay_alertas_temp2 = True
                                            Else
                                                If CDbl(indice_m_surco(vuelta_cuerpo)) >= alerta_indice_de_fallos_porcentaje And alarma_indice_de_fallos = True Then
                                                    Lista_alarma_indice_fallos.Item(vuelta_cuerpo) = 1
                                                    cuenta_alertas_fallos = cuenta_alertas_fallos + 1
                                                    If cuenta_alertas_fallos <= 8 Then
                                                        listado_alertas_fallos2 = listado_alertas_fallos2 & ", " & vuelta_cuerpo
                                                    End If
                                                    hay_alertas_temp2 = True
                                                Else
                                                    Lista_alarma_indice_fallos.Item(vuelta_cuerpo) = 0
                                                End If
                                            End If

                                            'Calcula indice A (singularidades o NII)
                                            Try
                                                If semillas_totales_surco(vuelta_cuerpo) > 1 Then
                                                    If (((semillas_totales_surco(vuelta_cuerpo) - totales_d_surco(vuelta_cuerpo) - totales_m_surco(vuelta_cuerpo)) * 100) / semillas_totales_surco(vuelta_cuerpo)) = 100 Then
                                                        indice_a_surco(vuelta_cuerpo) = CStr(100)
                                                    Else
                                                        indice_a_surco(vuelta_cuerpo) = CStr(Format((((semillas_totales_surco(vuelta_cuerpo) - totales_d_surco(vuelta_cuerpo) - totales_m_surco(vuelta_cuerpo)) * 100) / semillas_totales_surco(vuelta_cuerpo)), "00.0"))
                                                        'indice_a_surco(vuelta_cuerpo) = CStr(Format((((CInt((semillas_totales_surco(vuelta_cuerpo))) - CInt((totales_d_surco(vuelta_cuerpo)))) * 100) / CInt(semillas_totales_surco(vuelta_cuerpo))), "00.0"))
                                                    End If
                                                Else
                                                    indice_a_surco(vuelta_cuerpo) = "00.0"
                                                End If
                                            Catch
                                                indice_a_surco(vuelta_cuerpo) = "00.0"
                                            End Try

                                            'El indice C ya está calculado arriba

                                            'Alarma
                                            If CDbl(indice_c_surco(vuelta_cuerpo)) >= alarma_indice_de_calidad_de_siembra_porcentaje And alarma_indice_de_calidad_de_siembra = True Then
                                                Lista_alarma_indice_calidad_siembra.Item(vuelta_cuerpo) = 2
                                                cuenta_alarmas_incice_c = cuenta_alarmas_incice_c + 1
                                                If cuenta_alarmas_incice_c <= 8 Then
                                                    listado_alarmas_calidad_alimentacion2 = listado_alarmas_calidad_alimentacion2 & ", " & vuelta_cuerpo
                                                End If
                                                hay_alarmas_temp2 = True
                                            Else
                                                If CDbl(indice_c_surco(vuelta_cuerpo)) >= alerta_indice_de_calidad_de_siembra_porcentaje And alarma_indice_de_calidad_de_siembra = True Then
                                                    Lista_alarma_indice_calidad_siembra.Item(vuelta_cuerpo) = 1
                                                    cuenta_alertas_incice_c = cuenta_alertas_incice_c + 1
                                                    If cuenta_alertas_incice_c <= 8 Then
                                                        listado_alertas_calidad_alimentacion2 = listado_alertas_calidad_alimentacion2 & ", " & vuelta_cuerpo
                                                    End If
                                                    hay_alertas_temp2 = True
                                                Else
                                                    Lista_alarma_indice_calidad_siembra.Item(vuelta_cuerpo) = 0

                                                End If
                                            End If

                                            'Calcula el valor del fertilizante en linea (promedia)
                                            Try
                                                If fertilizante_en_linea_surco(vuelta_cuerpo) < 0.7 Then
                                                    indice_fertilizante_en_linea_surco(vuelta_cuerpo) = 0
                                                Else
                                                    indice_fertilizante_en_linea_surco(vuelta_cuerpo) = 1
                                                End If
                                            Catch
                                                indice_fertilizante_en_linea_surco(vuelta_cuerpo) = 0
                                            End Try
                                            'Calcula el valor del fertilizante lateral (promedia)
                                            Try
                                                If fertilizante_lateral_surco(vuelta_cuerpo) < 0.7 Then
                                                    indice_fertilizante_lateral_surco(vuelta_cuerpo) = 0
                                                Else
                                                    indice_fertilizante_lateral_surco(vuelta_cuerpo) = 1
                                                End If
                                            Catch
                                                indice_fertilizante_lateral_surco(vuelta_cuerpo) = 0
                                            End Try
                                            'Calcula el estado del sensor
                                            Try
                                                If semillas_por_metro_surco(vuelta_cuerpo) > 0 Then
                                                    If semillas_prescriptas_surco(vuelta_cuerpo) > 0 Then
                                                        'acá calcula el estado del sensor
                                                        Dim diferencia As Double = (semillas_por_metro_surco(vuelta_cuerpo) - semillas_prescriptas_surco(vuelta_cuerpo)) * 100 / semillas_prescriptas_surco(vuelta_cuerpo)
                                                        'Arranca con estado de error por si no cae dentro de ningun rango
                                                        indice_estado_del_sensor(vuelta_cuerpo) = 0
                                                        'si está entre el -20% y el 20%, lo considera normal
                                                        If diferencia > -alerta_semillas_metro_porcentaje And diferencia < alerta_semillas_metro_porcentaje Then indice_estado_del_sensor(vuelta_cuerpo) = 1
                                                        'aviso alto
                                                        If diferencia >= alerta_semillas_metro_porcentaje And diferencia < alarma_semillas_metro_porcentaje Then indice_estado_del_sensor(vuelta_cuerpo) = 2
                                                        'aviso bajo
                                                        If diferencia <= -alerta_semillas_metro_porcentaje And diferencia > -alarma_semillas_metro_porcentaje Then indice_estado_del_sensor(vuelta_cuerpo) = 3
                                                        'alarma alto
                                                        If diferencia >= alarma_semillas_metro_porcentaje Then indice_estado_del_sensor(vuelta_cuerpo) = 4
                                                        'alarma bajo
                                                        'pongo el valor tambien n 4 para faccilitar la graficacion
                                                        If diferencia <= -alarma_semillas_metro_porcentaje Then indice_estado_del_sensor(vuelta_cuerpo) = 5
                                                    Else
                                                        indice_estado_del_sensor(vuelta_cuerpo) = 0
                                                    End If
                                                Else
                                                    indice_estado_del_sensor(vuelta_cuerpo) = 5
                                                End If

                                            Catch
                                                indice_estado_del_sensor(vuelta_cuerpo) = 0
                                            End Try



                                            'Ahora tiene que construir los listados de los valores promediados de la sembradora 
                                            'para cada cuerpo y tiene que informar el promedio, el mejor y el peor de cada uno
                                            'Guarda los valores en la lista de velocidad del cuerpo
                                            Try
                                                lista_total_velocidad_maquina.Add(velocidad_del_cuerpo(vuelta_cuerpo))
                                            Catch
                                            End Try
                                            Try
                                                lista_semillas_totales_maquina.Add(semillas_totales_surco(vuelta_cuerpo))
                                            Catch
                                            End Try
                                            Try
                                                Lista_total_d_maquina.Add(totales_d_surco(vuelta_cuerpo))
                                            Catch
                                            End Try
                                            Try
                                                Lista_total_m_maquina.Add(totales_m_surco(vuelta_cuerpo))
                                            Catch
                                            End Try
                                            Try
                                                Lista_total_a_maquina.Add(semillas_por_metro_surco(vuelta_cuerpo) - totales_d_surco(vuelta_cuerpo) - totales_m_surco(vuelta_cuerpo))
                                            Catch
                                            End Try
                                            Try
                                                lista_semillas_por_metro_maquina.Add(semillas_por_metro_surco(vuelta_cuerpo))
                                            Catch
                                            End Try
                                            Try
                                                Lista_indice_d_maquina.Add(indice_d_surco(vuelta_cuerpo))
                                            Catch
                                            End Try
                                            Try
                                                Lista_indice_m_maquina.Add(indice_m_surco(vuelta_cuerpo))
                                            Catch
                                            End Try
                                            Try
                                                Lista_indice_a_maquina.Add(100 - indice_d_surco(vuelta_cuerpo) - indice_m_surco(vuelta_cuerpo))
                                            Catch
                                            End Try
                                            Try
                                                Lista_indice_c_maquina.Add(indice_c_surco(vuelta_cuerpo))
                                            Catch
                                            End Try

                                        End If
                                    Else
                                        If velocidad_del_cuerpo(vuelta_cuerpo) > 0.7 Then
                                            If (semillas_independientes(vuelta_cuerpo)) > 0 Then
                                                indice_estado_del_sensor(vuelta_cuerpo) = 1
                                                semillas_por_metro_surco(vuelta_cuerpo) = "1"
                                                semillas_totales_surco(vuelta_cuerpo) = "000"
                                                Lista_alarma_semillas_metro.Item(vuelta_cuerpo) = 0
                                                Lista_alarma_indice_calidad_siembra.Item(vuelta_cuerpo) = 0
                                                Lista_alarma_indice_fallos.Item(vuelta_cuerpo) = 0
                                                Lista_alarma_indice_multiples.Item(vuelta_cuerpo) = 0
                                            Else
                                                indice_estado_del_sensor(vuelta_cuerpo) = 1
                                                semillas_por_metro_surco(vuelta_cuerpo) = "0"
                                                semillas_totales_surco(vuelta_cuerpo) = "000"

                                                Lista_alarma_semillas_metro.Item(vuelta_cuerpo) = 2
                                                cuenta_alarmas_semillas = cuenta_alarmas_semillas + 1
                                                If cuenta_alarmas_semillas <= 8 Then
                                                    listado_alarmas_semillas2 = listado_alarmas_semillas2 & ", " & vuelta_cuerpo
                                                End If
                                                hay_alarmas_temp2 = True

                                                'Lista_alarma_semillas_metro.Item(vuelta_cuerpo) = 2
                                                Lista_alarma_indice_calidad_siembra.Item(vuelta_cuerpo) = 0
                                                Lista_alarma_indice_fallos.Item(vuelta_cuerpo) = 0
                                                Lista_alarma_indice_multiples.Item(vuelta_cuerpo) = 0
                                            End If
                                        Else
                                            indice_estado_del_sensor(vuelta_cuerpo) = 1
                                            Lista_alarma_semillas_metro.Item(vuelta_cuerpo) = 0
                                            semillas_por_metro_surco(vuelta_cuerpo) = "0"
                                            semillas_totales_surco(vuelta_cuerpo) = "000"
                                            Lista_alarma_indice_calidad_siembra.Item(vuelta_cuerpo) = 0
                                            Lista_alarma_indice_fallos.Item(vuelta_cuerpo) = 0
                                            Lista_alarma_indice_multiples.Item(vuelta_cuerpo) = 0
                                        End If
                                        inicio_de_mensaje = inicio_de_mensaje + 14
                                    End If
                                Else
                                    'si el sensor no está habilitado, corre el mensage 
                                    inicio_de_mensaje = inicio_de_mensaje + 14

                                    'pone los valores del sensor en cero
                                    semillas_totales_surco(vuelta_cuerpo) = "000"
                                    lista_semillas_totales_surco(vuelta_cuerpo).Clear()
                                    velocidad_del_cuerpo(vuelta_cuerpo) = "00.00"
                                    lista_velocidad_del_cuerpo(vuelta_cuerpo).Clear()
                                    totales_d_surco(vuelta_cuerpo) = "00.0"
                                    lista_totales_d_surco(vuelta_cuerpo).Clear()
                                    totales_m_surco(vuelta_cuerpo) = "00.0"
                                    lista_totales_m_surco(vuelta_cuerpo).Clear()
                                    indice_c_surco(vuelta_cuerpo) = "00.0"
                                    lista_indice_c_surco(vuelta_cuerpo).Clear()
                                    fertilizante_en_linea_surco(vuelta_cuerpo) = "0"
                                    lista_fertilizante_en_linea_surco(vuelta_cuerpo).Clear()
                                    fertilizante_lateral_surco(vuelta_cuerpo) = "0"
                                    lista_fertilizante_lateral_surco(vuelta_cuerpo).Clear()
                                    estado_del_sensor(vuelta_cuerpo) = "0"
                                    semillas_por_metro_surco(vuelta_cuerpo) = "00.0"
                                    indice_d_surco(vuelta_cuerpo) = "00.0"
                                    indice_m_surco(vuelta_cuerpo) = "00.0"
                                    indice_a_surco(vuelta_cuerpo) = "00.0"
                                    indice_fertilizante_en_linea_surco(vuelta_cuerpo) = 0
                                    indice_fertilizante_lateral_surco(vuelta_cuerpo) = 0

                                    lista_semillas_totales_surco(vuelta_cuerpo).Clear()
                                    lista_velocidad_del_cuerpo(vuelta_cuerpo).Clear()
                                    lista_totales_d_surco(vuelta_cuerpo).Clear()
                                    lista_totales_m_surco(vuelta_cuerpo).Clear()
                                    lista_indice_c_surco(vuelta_cuerpo).Clear()
                                    lista_fertilizante_en_linea_surco(vuelta_cuerpo).Clear()
                                    lista_fertilizante_lateral_surco(vuelta_cuerpo).Clear()

                                    Lista_alarma_semillas_metro.Item(vuelta_cuerpo) = 0
                                    Lista_alarma_indice_calidad_siembra.Item(vuelta_cuerpo) = 0
                                    Lista_alarma_indice_fallos.Item(vuelta_cuerpo) = 0
                                    Lista_alarma_indice_multiples.Item(vuelta_cuerpo) = 0

                                End If

                                If vuelta_cuerpo <= cantidad_cuerpos Then
                                    If sensor_siembra_activo(vuelta_cuerpo) = True And sensor_planteo(vuelta_cuerpo) = True Then
                                        If CDbl(semillas_por_metro_surco(vuelta_cuerpo)) >= CDbl(semillas_por_metro_surco(cuerpo_mayor_semillas_por_metro_maquina_temporal)) Then cuerpo_mayor_semillas_por_metro_maquina_temporal = vuelta_cuerpo
                                        If CDbl(indice_a_surco(vuelta_cuerpo)) >= CDbl(indice_a_surco(cuerpo_mayor_indice_a_maquina_temporal)) Then cuerpo_mayor_indice_a_maquina_temporal = vuelta_cuerpo
                                        If CDbl(indice_c_surco(vuelta_cuerpo)) >= CDbl(indice_c_surco(cuerpo_mayor_indice_c_maquina_temporal)) Then cuerpo_mayor_indice_c_maquina_temporal = vuelta_cuerpo
                                        If CDbl(indice_d_surco(vuelta_cuerpo)) >= CDbl(indice_d_surco(cuerpo_mayor_indice_d_maquina_temporal)) Then cuerpo_mayor_indice_d_maquina_temporal = vuelta_cuerpo
                                        If CDbl(indice_m_surco(vuelta_cuerpo)) >= CDbl(indice_m_surco(cuerpo_mayor_indice_m_maquina_temporal)) Then cuerpo_mayor_indice_m_maquina_temporal = vuelta_cuerpo

                                        If CDbl(semillas_por_metro_surco(vuelta_cuerpo)) <= CDbl(semillas_por_metro_surco(cuerpo_menor_semillas_por_metro_maquina_temporal)) Then cuerpo_menor_semillas_por_metro_maquina_temporal = vuelta_cuerpo
                                        If CDbl(indice_a_surco(vuelta_cuerpo)) <= CDbl(indice_a_surco(cuerpo_menor_indice_a_maquina_temporal)) Then cuerpo_menor_indice_a_maquina_temporal = vuelta_cuerpo
                                        If CDbl(indice_c_surco(vuelta_cuerpo)) <= CDbl(indice_c_surco(cuerpo_menor_indice_c_maquina_temporal)) Then cuerpo_menor_indice_c_maquina_temporal = vuelta_cuerpo
                                        If CDbl(indice_d_surco(vuelta_cuerpo)) <= CDbl(indice_d_surco(cuerpo_menor_indice_d_maquina_temporal)) Then cuerpo_menor_indice_d_maquina_temporal = vuelta_cuerpo
                                        If CDbl(indice_m_surco(vuelta_cuerpo)) <= CDbl(indice_m_surco(cuerpo_menor_indice_m_maquina_temporal)) Then cuerpo_menor_indice_m_maquina_temporal = vuelta_cuerpo
                                    End If
                                End If
                            Next

                            cuerpo_mayor_semillas_por_metro_maquina = cuerpo_mayor_semillas_por_metro_maquina_temporal
                            cuerpo_mayor_indice_a_maquina = cuerpo_mayor_indice_a_maquina_temporal
                            cuerpo_mayor_indice_c_maquina = cuerpo_mayor_indice_c_maquina_temporal
                            cuerpo_mayor_indice_d_maquina = cuerpo_mayor_indice_d_maquina_temporal
                            cuerpo_mayor_indice_m_maquina = cuerpo_mayor_indice_m_maquina_temporal

                            cuerpo_menor_semillas_por_metro_maquina = cuerpo_menor_semillas_por_metro_maquina_temporal
                            cuerpo_menor_indice_a_maquina = cuerpo_menor_indice_a_maquina_temporal
                            cuerpo_menor_indice_c_maquina = cuerpo_menor_indice_c_maquina_temporal
                            cuerpo_menor_indice_d_maquina = cuerpo_menor_indice_d_maquina_temporal
                            cuerpo_menor_indice_m_maquina = cuerpo_menor_indice_m_maquina_temporal

                            cuerpo_mayor_semillas_por_metro_maquina_temporal = Nothing
                            cuerpo_mayor_indice_a_maquina_temporal = Nothing
                            cuerpo_mayor_indice_c_maquina_temporal = Nothing
                            cuerpo_mayor_indice_d_maquina_temporal = Nothing
                            cuerpo_mayor_indice_m_maquina_temporal = Nothing

                            cuerpo_menor_semillas_por_metro_maquina_temporal = Nothing
                            cuerpo_menor_indice_a_maquina_temporal = Nothing
                            cuerpo_menor_indice_c_maquina_temporal = Nothing
                            cuerpo_menor_indice_d_maquina_temporal = Nothing
                            cuerpo_menor_indice_m_maquina_temporal = Nothing

                            'Acá le da valor a los promedios, maximos y minimos para toda la maquina
                            'Semillas por metro máquina promedio
                            Try
                                If lista_semillas_totales_maquina.Count > 0 Then
                                    If CStr(Format((lista_semillas_totales_maquina.Sum / lista_total_velocidad_maquina.Sum), "00.00")) = "NuN" Then
                                        semillas_por_metro_maquina = "00.00"
                                    Else
                                        semillas_por_metro_maquina = CStr(Format((lista_semillas_totales_maquina.Sum / lista_total_velocidad_maquina.Sum), "00.00"))
                                    End If
                                Else
                                    semillas_por_metro_maquina = "00.00"
                                End If

                            Catch
                                semillas_por_metro_maquina = "00.00"
                            End Try

                            'indice d maquina promedio
                            Try
                                If Lista_total_d_maquina.Count > 0 Then
                                    If CStr(Format((Lista_total_d_maquina.Sum * 100 / lista_semillas_totales_maquina.Sum), "00.0")) = "NuN" Then
                                        indice_d_maquina = "00.0"
                                    Else
                                        indice_d_maquina = CStr(Format((Lista_total_d_maquina.Sum * 100 / lista_semillas_totales_maquina.Sum), "00.0"))
                                    End If
                                Else
                                    indice_d_maquina = "00.0"
                                End If
                            Catch
                                indice_d_maquina = "00.0"
                            End Try

                            'indice m maquina promedio
                            Try
                                If Lista_total_m_maquina.Count > 0 Then
                                    If CStr(Format((Lista_total_m_maquina.Sum * 100 / lista_semillas_totales_maquina.Sum), "00.0")) = "NuN" Then
                                        indice_m_maquina = "00.0"
                                    Else
                                        indice_m_maquina = CStr(Format((Lista_total_m_maquina.Sum * 100 / lista_semillas_totales_maquina.Sum), "00.0"))
                                    End If
                                Else
                                    indice_m_maquina = "00.0"
                                End If
                            Catch
                                indice_m_maquina = "00.0"
                            End Try

                            'indice a maquina promedio
                            Try
                                If Lista_total_a_maquina.Count > 0 Then
                                    If CStr(Format((Lista_total_a_maquina.Sum * 100 / lista_semillas_totales_maquina.Sum), "00.0")) = "NuN" Then
                                        indice_a_maquina = "00.0"
                                    Else
                                        indice_a_maquina = CStr(Format((Lista_total_a_maquina.Sum * 100 / lista_semillas_totales_maquina.Sum), "00.0"))
                                    End If
                                Else
                                    indice_a_maquina = "00.0"
                                End If
                            Catch
                                indice_a_maquina = "00.0"
                            End Try

                            Dim sem As Integer = Lista_indice_c_maquina.Sum
                            Dim metro As Double = Lista_indice_c_maquina.Count
                            'indice c maquina promedio
                            Try
                                If Lista_indice_c_maquina.Count > 0 Then
                                    If CStr(Format((Lista_indice_c_maquina.Sum / Lista_indice_c_maquina.Count), "00.0")) = "NuN" Then
                                        indice_c_maquina = "00.0"
                                    Else
                                        indice_c_maquina = CStr(Format((Lista_indice_c_maquina.Sum / Lista_indice_c_maquina.Count), "00.0"))
                                    End If
                                Else
                                    indice_c_maquina = "00.0"
                                End If
                            Catch
                                indice_c_maquina = "00.0"
                            End Try

                            'menores valores
                            'Semillas por metro máquina menor valor
                            Try
                                If lista_semillas_por_metro_maquina.Count > 0 Then
                                    menor_semillas_por_metro_maquina = CStr(Format((lista_semillas_por_metro_maquina.Min), "00.00"))
                                Else
                                    menor_semillas_por_metro_maquina = "00.00"
                                End If

                            Catch
                                menor_semillas_por_metro_maquina = "00.00"
                            End Try



                            'indice d maquina menor valor
                            Try
                                If Lista_indice_d_maquina.Count > 0 Then
                                    menor_indice_d_maquina = CStr(Format((Lista_indice_d_maquina.Min), "00.0"))
                                Else
                                    menor_indice_d_maquina = "00.0"
                                End If
                            Catch
                                menor_indice_d_maquina = "00.0"
                            End Try

                            'indice m maquina menor valor
                            Try
                                If Lista_indice_m_maquina.Count > 0 Then
                                    menor_indice_m_maquina = CStr(Format((Lista_indice_m_maquina.Min), "00.0"))
                                Else
                                    menor_indice_m_maquina = "00.0"
                                End If
                            Catch
                                menor_indice_m_maquina = "00.0"
                            End Try

                            'indice a maquina menor valor
                            Try
                                If Lista_indice_a_maquina.Count > 0 Then
                                    menor_indice_a_maquina = CStr(Format((Lista_indice_a_maquina.Min), "00.0"))
                                Else
                                    menor_indice_a_maquina = "00.0"
                                End If
                            Catch
                                menor_indice_a_maquina = "00.0"
                            End Try

                            'indice c maquina menor valor
                            Try
                                If Lista_indice_c_maquina.Count > 0 Then
                                    menor_indice_c_maquina = CStr(Format((Lista_indice_c_maquina.Min), "00.0"))
                                Else
                                    menor_indice_c_maquina = "00.0"
                                End If
                            Catch
                                menor_indice_c_maquina = "00.0"
                            End Try

                            'mayores valores
                            'Semillas por metro máquina mayor valor
                            Try
                                If lista_semillas_por_metro_maquina.Count > 0 Then
                                    mayor_semillas_por_metro_maquina = CStr(Format((lista_semillas_por_metro_maquina.Max), "00.00"))
                                Else
                                    mayor_semillas_por_metro_maquina = "00.00"
                                End If

                            Catch
                                mayor_semillas_por_metro_maquina = "00.00"
                            End Try

                            'indice d maquina mayor valor
                            Try
                                If Lista_indice_d_maquina.Count > 0 Then
                                    mayor_indice_d_maquina = CStr(Format((Lista_indice_d_maquina.Max), "00.0"))
                                Else
                                    mayor_indice_d_maquina = "00.0"
                                End If
                            Catch
                                mayor_indice_d_maquina = "00.0"
                            End Try

                            'indice m maquina mayor valor
                            Try
                                If Lista_indice_m_maquina.Count > 0 Then
                                    mayor_indice_m_maquina = CStr(Format((Lista_indice_m_maquina.Max), "00.0"))
                                Else
                                    mayor_indice_m_maquina = "00.0"
                                End If
                            Catch
                                mayor_indice_m_maquina = "00.0"
                            End Try

                            'indice a maquina mayor valor
                            Try
                                If Lista_indice_a_maquina.Count > 0 Then
                                    mayor_indice_a_maquina = CStr(Format((Lista_indice_a_maquina.Max), "00.0"))
                                Else
                                    mayor_indice_a_maquina = "00.0"
                                End If
                            Catch
                                mayor_indice_a_maquina = "00.0"
                            End Try

                            'indice c maquina mayor valor
                            Try
                                If Lista_indice_c_maquina.Count > 0 Then
                                    mayor_indice_c_maquina = CStr(Format((Lista_indice_c_maquina.Max), "00.0"))
                                Else
                                    mayor_indice_c_maquina = "00.0"
                                End If
                            Catch
                                mayor_indice_c_maquina = "00.0"
                            End Try



                            'Limpiar las listas de promedio de maquinas
                            Try
                                lista_total_velocidad_maquina.Clear()
                            Catch
                            End Try
                            Try
                                lista_semillas_totales_maquina.Clear()
                            Catch
                            End Try
                            Try
                                Lista_total_d_maquina.Clear()
                            Catch
                            End Try
                            Try
                                Lista_total_m_maquina.Clear()
                            Catch
                            End Try
                            Try
                                Lista_total_a_maquina.Clear()
                            Catch
                            End Try
                            Try
                                lista_semillas_por_metro_maquina.Clear()
                            Catch
                            End Try
                            Try
                                Lista_indice_d_maquina.Clear()
                            Catch
                            End Try
                            Try
                                Lista_indice_m_maquina.Clear()
                            Catch
                            End Try
                            Try
                                Lista_indice_a_maquina.Clear()
                            Catch
                            End Try
                            Try
                                Lista_indice_c_maquina.Clear()
                            Catch
                            End Try
                        End If

                        'Si se desean visualizar los valores como vienen del task controller
                        'sensor
                        'semillas_totales_surco(cuerpo)
                        'totales_d_surco(cuerpo)
                        'totales_m_surco(cuerpo)
                        'indice_c_surco(cuerpo)
                        'velocidad_del_cuerpo(cuerpo)
                        'fertilizante_en_linea_surco(cuerpo)
                        'fertilizante_lateral_surco(cuerpo) 
                        'estado_del_sensor(cuerpo)

                        'Si se desean visualizar los valores en % y /m
                        'sensor
                        'semillas_por_metro_surco(cuerpo)
                        'indice_d_surco(cuerpo)
                        'indice_m_surco(cuerpo)
                        'indice_c_surco(cuerpo)
                        'velocidad_del_cuerpo(cuerpo)
                        'indice_fertilizante_en_linea_surco(cuerpo)
                        'indice_fertilizante_lateral_surco(cuerpo)

                        'Muestra los valores de los módulos
                        'Giros
                        'valor_giro_eje_siembra(modulo)
                        'valor_giro_eje_fertilizacion_en_linea(modulo)
                        'valor_giro_eje_fertilizacion_lateral(modulo)
                        'valor_giro_palier(modulo)
                        'Tolvas
                        'valor_altura_tolva_semillas(modulo)
                        'valor_altura_tolva_fertilizacion_en_linea(modulo)
                        'valor_altura_tolva_fertilizacion_lateral(modulo)
                        'Acelerómetros - Valores máximos
                        'valor_maximo_eje_x_acelerometro(modulo)
                        'valor_maximo_eje_y_acelerometro(modulo)
                        'valor_maximo_eje_z_acelerometro(modulo)
                        'Acelerómetros - Valores promedios
                        'valor_promedio_eje_x_acelerometro(modulo)
                        'valor_promedio_eje_y_acelerometro(modulo)
                        'valor_promedio_eje_z_acelerometro(modulo)
                        'velocidad
                        palier_girando = Nothing
                        mensaje_temporal = Nothing
                        inicio_de_mensaje = Nothing
                        men_temporal = Nothing
                        'Dim timeend As DateTime = Now
                        'mayor_indice_c_maquina = (((timeend - timestart).Seconds).ToString()) & "." & (((timeend - timestart).Milliseconds).ToString())

                        'Alarmas
                        'si la lista actual es igual a la lista anterior, no hace nada
                        'si hay cambios, resetea el timer de las alarmas para que se dispare ahora
                        Dim disparar_alarmas_temp As Boolean = False
                        For pasa_lista = 1 To cantidad_cuerpos
                            If ver_alarmas = True And ver_alertas = True Then
                                If pasa_lista < 9 Then
                                    If Lista_alarma_sensor_hilera1.Item(pasa_lista) <> Lista_alarma_sensor_hilera1_comparacion.Item(pasa_lista) And Lista_alarma_sensor_hilera1.Item(pasa_lista) <> 0 Then
                                        disparar_alarmas_temp = True
                                    End If
                                    If Lista_alarma_sensor_hilera2.Item(pasa_lista) <> Lista_alarma_sensor_hilera2_comparacion.Item(pasa_lista) And Lista_alarma_sensor_hilera2.Item(pasa_lista) <> 0 Then
                                        disparar_alarmas_temp = True
                                    End If
                                    If Lista_alarma_sensor_hilera3.Item(pasa_lista) <> Lista_alarma_sensor_hilera3_comparacion.Item(pasa_lista) And Lista_alarma_sensor_hilera3.Item(pasa_lista) <> 0 Then
                                        disparar_alarmas_temp = True
                                    End If
                                    If Lista_alarma_sensor_hilera4.Item(pasa_lista) <> Lista_alarma_sensor_hilera4_comparacion.Item(pasa_lista) And Lista_alarma_sensor_hilera4.Item(pasa_lista) <> 0 Then
                                        disparar_alarmas_temp = True
                                    End If
                                End If
                                If Lista_alarma_semillas_metro.Item(pasa_lista) <> Lista_alarma_semillas_metro_comparacion.Item(pasa_lista) And Lista_alarma_semillas_metro.Item(pasa_lista) <> 0 Then
                                    disparar_alarmas_temp = True
                                End If
                                If Lista_alarma_indice_multiples.Item(pasa_lista) <> Lista_alarma_indice_multiples_comparacion.Item(pasa_lista) And Lista_alarma_indice_multiples.Item(pasa_lista) <> 0 Then
                                    disparar_alarmas_temp = True
                                End If
                                If Lista_alarma_indice_fallos.Item(pasa_lista) <> Lista_alarma_indice_fallos_comparacion.Item(pasa_lista) And Lista_alarma_indice_fallos.Item(pasa_lista) <> 0 Then
                                    disparar_alarmas_temp = True
                                End If
                                If Lista_alarma_indice_calidad_siembra.Item(pasa_lista) <> Lista_alarma_indice_calidad_siembra_comparacion.Item(pasa_lista) And Lista_alarma_indice_calidad_siembra.Item(pasa_lista) <> 0 Then
                                    disparar_alarmas_temp = True
                                End If
                            End If

                            If ver_alarmas = True And ver_alertas = False Then
                                If pasa_lista < 9 Then
                                    If Lista_alarma_sensor_hilera1.Item(pasa_lista) <> Lista_alarma_sensor_hilera1_comparacion.Item(pasa_lista) And Lista_alarma_sensor_hilera1.Item(pasa_lista) <> 0 And Lista_alarma_sensor_hilera1.Item(pasa_lista) <> 1 Then
                                        disparar_alarmas_temp = True
                                    End If

                                    If Lista_alarma_sensor_hilera2.Item(pasa_lista) <> Lista_alarma_sensor_hilera2_comparacion.Item(pasa_lista) And Lista_alarma_sensor_hilera2.Item(pasa_lista) <> 0 And Lista_alarma_sensor_hilera2.Item(pasa_lista) <> 1 Then
                                        disparar_alarmas_temp = True
                                    End If
                                    If Lista_alarma_sensor_hilera3.Item(pasa_lista) <> Lista_alarma_sensor_hilera3_comparacion.Item(pasa_lista) And Lista_alarma_sensor_hilera3.Item(pasa_lista) <> 0 And Lista_alarma_sensor_hilera3.Item(pasa_lista) <> 1 Then
                                        disparar_alarmas_temp = True
                                    End If
                                    If Lista_alarma_sensor_hilera4.Item(pasa_lista) <> Lista_alarma_sensor_hilera4_comparacion.Item(pasa_lista) And Lista_alarma_sensor_hilera4.Item(pasa_lista) <> 0 And Lista_alarma_sensor_hilera4.Item(pasa_lista) <> 1 Then
                                        disparar_alarmas_temp = True
                                    End If
                                End If
                                If Lista_alarma_semillas_metro.Item(pasa_lista) <> Lista_alarma_semillas_metro_comparacion.Item(pasa_lista) And Lista_alarma_semillas_metro.Item(pasa_lista) <> 0 And Lista_alarma_semillas_metro.Item(pasa_lista) <> 1 Then
                                    disparar_alarmas_temp = True
                                End If
                                If Lista_alarma_indice_multiples.Item(pasa_lista) <> Lista_alarma_indice_multiples_comparacion.Item(pasa_lista) And Lista_alarma_indice_multiples.Item(pasa_lista) <> 0 And Lista_alarma_indice_multiples.Item(pasa_lista) <> 1 Then
                                    disparar_alarmas_temp = True
                                End If
                                If Lista_alarma_indice_fallos.Item(pasa_lista) <> Lista_alarma_indice_fallos_comparacion.Item(pasa_lista) And Lista_alarma_indice_fallos.Item(pasa_lista) <> 0 And Lista_alarma_indice_fallos.Item(pasa_lista) <> 1 Then
                                    disparar_alarmas_temp = True
                                End If
                                If Lista_alarma_indice_calidad_siembra.Item(pasa_lista) <> Lista_alarma_indice_calidad_siembra_comparacion.Item(pasa_lista) And Lista_alarma_indice_calidad_siembra.Item(pasa_lista) <> 0 And Lista_alarma_indice_calidad_siembra.Item(pasa_lista) <> 1 Then
                                    disparar_alarmas_temp = True
                                End If
                            End If

                            If ver_alertas = True And ver_alarmas = False Then
                                If pasa_lista < 9 Then
                                    If Lista_alarma_sensor_hilera1.Item(pasa_lista) <> Lista_alarma_sensor_hilera1_comparacion.Item(pasa_lista) And Lista_alarma_sensor_hilera1.Item(pasa_lista) <> 0 And Lista_alarma_sensor_hilera1.Item(pasa_lista) <> 2 Then
                                        disparar_alarmas_temp = True
                                    End If

                                    If Lista_alarma_sensor_hilera2.Item(pasa_lista) <> Lista_alarma_sensor_hilera2_comparacion.Item(pasa_lista) And Lista_alarma_sensor_hilera2.Item(pasa_lista) <> 0 And Lista_alarma_sensor_hilera2.Item(pasa_lista) <> 2 Then
                                        disparar_alarmas_temp = True
                                    End If
                                    If Lista_alarma_sensor_hilera3.Item(pasa_lista) <> Lista_alarma_sensor_hilera3_comparacion.Item(pasa_lista) And Lista_alarma_sensor_hilera3.Item(pasa_lista) <> 0 And Lista_alarma_sensor_hilera3.Item(pasa_lista) <> 2 Then
                                        disparar_alarmas_temp = True
                                    End If
                                    If Lista_alarma_sensor_hilera4.Item(pasa_lista) <> Lista_alarma_sensor_hilera4_comparacion.Item(pasa_lista) And Lista_alarma_sensor_hilera4.Item(pasa_lista) <> 0 And Lista_alarma_sensor_hilera4.Item(pasa_lista) <> 2 Then
                                        disparar_alarmas_temp = True
                                    End If
                                End If
                                If Lista_alarma_semillas_metro.Item(pasa_lista) <> Lista_alarma_semillas_metro_comparacion.Item(pasa_lista) And Lista_alarma_semillas_metro.Item(pasa_lista) <> 0 And Lista_alarma_semillas_metro.Item(pasa_lista) <> 2 Then
                                    disparar_alarmas_temp = True
                                End If
                                If Lista_alarma_indice_multiples.Item(pasa_lista) <> Lista_alarma_indice_multiples_comparacion.Item(pasa_lista) And Lista_alarma_indice_multiples.Item(pasa_lista) <> 0 And Lista_alarma_indice_multiples.Item(pasa_lista) <> 2 Then
                                    disparar_alarmas_temp = True
                                End If
                                If Lista_alarma_indice_fallos.Item(pasa_lista) <> Lista_alarma_indice_fallos_comparacion.Item(pasa_lista) And Lista_alarma_indice_fallos.Item(pasa_lista) <> 0 And Lista_alarma_indice_fallos.Item(pasa_lista) <> 2 Then
                                    disparar_alarmas_temp = True
                                End If
                                If Lista_alarma_indice_calidad_siembra.Item(pasa_lista) <> Lista_alarma_indice_calidad_siembra_comparacion.Item(pasa_lista) And Lista_alarma_indice_calidad_siembra.Item(pasa_lista) <> 0 And Lista_alarma_indice_calidad_siembra.Item(pasa_lista) <> 2 Then
                                    disparar_alarmas_temp = True
                                End If
                            End If

                        Next




                        listado_alarmas_eje(1) = listado_alarmas_eje2(1)
                        listado_alarmas_eje(2) = listado_alarmas_eje2(2)
                        listado_alarmas_eje(3) = listado_alarmas_eje2(3)
                        listado_alarmas_eje(4) = listado_alarmas_eje2(4)
                        listado_alarmas_semillas = listado_alarmas_semillas2
                        listado_alarmas_dobles = listado_alarmas_dobles2
                        listado_alarmas_fallos = listado_alarmas_fallos2
                        listado_alarmas_calidad_alimentacion = listado_alarmas_calidad_alimentacion2
                        'Private listados de los textos de las alertas
                        listado_alertas_eje(1) = listado_alertas_eje2(1)
                        listado_alertas_eje(2) = listado_alertas_eje2(2)
                        listado_alertas_eje(3) = listado_alertas_eje2(3)
                        listado_alertas_eje(4) = listado_alertas_eje2(4)
                        listado_alertas_semillas = listado_alertas_semillas2
                        listado_alertas_dobles = listado_alertas_dobles2
                        listado_alertas_fallos = listado_alertas_fallos2
                        listado_alertas_calidad_alimentacion = listado_alertas_calidad_alimentacion2


                        'carga los nuevos valores para comparar la proxima vuelta
                        For dandolavuelta = 1 To cantidad_cuerpos
                            If dandolavuelta < 9 Then
                                Lista_alarma_sensor_hilera1_comparacion.Item(dandolavuelta) = Lista_alarma_sensor_hilera1.Item(dandolavuelta)
                                Lista_alarma_sensor_hilera2_comparacion.Item(dandolavuelta) = Lista_alarma_sensor_hilera2.Item(dandolavuelta)
                                Lista_alarma_sensor_hilera3_comparacion.Item(dandolavuelta) = Lista_alarma_sensor_hilera3.Item(dandolavuelta)
                                Lista_alarma_sensor_hilera4_comparacion.Item(dandolavuelta) = Lista_alarma_sensor_hilera4.Item(dandolavuelta)
                            End If
                            Lista_alarma_semillas_metro_comparacion.Item(dandolavuelta) = Lista_alarma_semillas_metro.Item(dandolavuelta)
                            Lista_alarma_indice_multiples_comparacion.Item(dandolavuelta) = Lista_alarma_indice_multiples.Item(dandolavuelta)
                            Lista_alarma_indice_fallos_comparacion.Item(dandolavuelta) = Lista_alarma_indice_fallos.Item(dandolavuelta)
                            Lista_alarma_indice_calidad_siembra_comparacion.Item(dandolavuelta) = Lista_alarma_indice_calidad_siembra.Item(dandolavuelta)
                        Next
                        'disparar_alarmas = True
                        hay_alarmas_temp = hay_alarmas_temp2
                        hay_alertas_temp = hay_alertas_temp2
                        hay_alarmas_temp2 = Nothing
                        hay_alertas_temp2 = Nothing


                        disparar_alarmas = disparar_alarmas_temp
                        If disparar_alarmas = False Then disparar_alarmas = dispara_alarmas_condicionado

                        If disparar_alarmas_temp = True Then
                            Principal.Opengl.alarma_on = True
                            Principal.Opengl.alarma_off = False
                            encender_el_beeper = True
                            dispara_alarmas_condicionado = True
                            Principal.Opengl.tao = 0
                            Principal.Opengl.tao = 0
                            disparar_alarmas = True
                        End If
                        If beeper_encendido = True And Principal.Opengl.alarma_on = True And ((ver_alarmas = True And hay_alarmas = True) Or (ver_alertas = True And hay_alertas = True)) Then
                            If menu_visible = False Then
                                If Not IsNothing(frase) Then
                                    If Not frase = "" Then
                                        If voz_habilitada = True Then
                                            Principal.mensajero(frase)
                                        End If
                                        frase = ""
                                    End If
                                End If
                                If beeper_habilitado = True Then
                                    My.Computer.Audio.Play(Application.StartupPath & "\sonidos\beep.wav")
                                End If
                                encender_el_beeper = False
                            End If
                        End If
                        disparar_alarmas_temp = Nothing
                        cuenta_alarmas_semillas = Nothing
                        cuenta_alarmas_dobles = Nothing
                        cuenta_alarmas_fallos = Nothing
                        cuenta_alarmas_incice_c = Nothing
                        cuenta_alertas_semillas = Nothing
                        cuenta_alertas_dobles = Nothing
                        cuenta_alertas_fallos = Nothing
                        cuenta_alertas_incice_c = Nothing
                        Try
                            RaiseEvent sentencia_sembradora_recibida()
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
        Try
            ClearMemory()
        Catch
        End Try
    End Sub


    ' The event handler for the Timer.Elapsed event.  
    Private Sub OnTimedEvent(source As Object, e As ElapsedEventArgs)
        If Age <> #12:00:00 AM# Then
            If (Now - Age).TotalSeconds > 2 Then

                RaiseEvent desconectado()
                esta_desconectado = True

                'limpia los valores de la máquina
                'pone en cero los valores que muestra en pantalla en los paneles
                semillas_por_metro_maquina = "00.00"
                indice_d_maquina = "00.0"
                indice_m_maquina = "00.0"
                indice_a_maquina = "00.0"
                indice_c_maquina = "00.0"
                menor_semillas_por_metro_maquina = "00.00"
                cuerpo_menor_semillas_por_metro_maquina = "0"
                menor_indice_d_maquina = "00.0"
                cuerpo_menor_indice_d_maquina = "0"
                menor_indice_m_maquina = "00.0"
                cuerpo_menor_indice_m_maquina = "0"
                menor_indice_a_maquina = "00.0"
                cuerpo_menor_indice_a_maquina = "0"
                menor_indice_c_maquina = "00.0"
                cuerpo_menor_indice_c_maquina = "0"
                mayor_semillas_por_metro_maquina = "00.00"
                cuerpo_mayor_semillas_por_metro_maquina = "0"
                mayor_indice_d_maquina = "00.0"
                cuerpo_mayor_indice_d_maquina = "0"
                mayor_indice_m_maquina = "00.0"
                cuerpo_mayor_indice_m_maquina = "0"
                mayor_indice_a_maquina = "00.0"
                cuerpo_mayor_indice_a_maquina = "0"
                mayor_indice_c_maquina = "00.0"
                cuerpo_mayor_indice_c_maquina = "0"

                'pone todo en cero, con estado 7 y no saltan las alarmas
                For giro As Integer = 1 To cantidad_cuerpos
                    semillas_totales_surco(giro) = "000"
                    lista_semillas_totales_surco(giro).Clear()
                    velocidad_del_cuerpo(giro) = "00.00"
                    lista_velocidad_del_cuerpo(giro).Clear()
                    totales_d_surco(giro) = "00.0"
                    lista_totales_d_surco(giro).Clear()
                    totales_m_surco(giro) = "00.0"
                    lista_totales_m_surco(giro).Clear()
                    indice_c_surco(giro) = "00.0"
                    lista_indice_c_surco(giro).Clear()
                    fertilizante_en_linea_surco(giro) = "0"
                    lista_fertilizante_en_linea_surco(giro).Clear()
                    fertilizante_lateral_surco(giro) = "0"
                    lista_fertilizante_lateral_surco(giro).Clear()
                    estado_del_sensor(giro) = "0"
                    semillas_por_metro_surco(giro) = "00.0"
                    indice_d_surco(giro) = "00.0"
                    indice_m_surco(giro) = "00.0"
                    indice_a_surco(giro) = "00.0"
                    indice_fertilizante_en_linea_surco(giro) = 0
                    indice_fertilizante_lateral_surco(giro) = 0

                    lista_semillas_totales_surco(giro).Clear()
                    lista_velocidad_del_cuerpo(giro).Clear()
                    lista_totales_d_surco(giro).Clear()
                    lista_totales_m_surco(giro).Clear()
                    lista_indice_c_surco(giro).Clear()
                    lista_fertilizante_en_linea_surco(giro).Clear()
                    lista_fertilizante_lateral_surco(giro).Clear()


                    If sensor_siembra_activo(giro) = True Then
                        indice_estado_del_sensor(giro) = 7
                    End If

                Next

                'ya que no está sembrando, vuelve atrás las alarmas de los módulos
                Lista_alarma_sensor_hilera1 = Lista_alarma_sensor_hilera_limpieza
                Lista_alarma_sensor_hilera2 = Lista_alarma_sensor_hilera_limpieza
                Lista_alarma_sensor_hilera3 = Lista_alarma_sensor_hilera_limpieza
                Lista_alarma_sensor_hilera4 = Lista_alarma_sensor_hilera_limpieza
                'vuelve atras tambien las listas de los cuerpos
                Lista_alarma_semillas_metro = Lista_alarma_semillas_metro_limpieza
                Lista_alarma_indice_calidad_siembra = Lista_alarma_indice_calidad_siembra_limpieza
                Lista_alarma_indice_fallos = Lista_alarma_indice_fallos_limpieza
                Lista_alarma_indice_multiples = Lista_alarma_indice_multiples_limpieza

                listado_alarmas_eje(1) = ""
                listado_alarmas_eje(2) = ""
                listado_alarmas_eje(3) = ""
                listado_alarmas_eje(4) = ""
                listado_alarmas_semillas = ""
                listado_alarmas_dobles = ""
                listado_alarmas_fallos = ""
                listado_alarmas_calidad_alimentacion = ""

                listado_alertas_eje(1) = ""
                listado_alertas_eje(2) = ""
                listado_alertas_eje(3) = ""
                listado_alertas_eje(4) = ""
                listado_alertas_semillas = ""
                listado_alertas_dobles = ""
                listado_alertas_fallos = ""
                listado_alertas_calidad_alimentacion = ""




                'limpia los listados de los textos de las alarmas
                listado_alarmas_eje2(1) = ""
                listado_alarmas_eje2(2) = ""
                listado_alarmas_eje2(3) = ""
                listado_alarmas_eje2(4) = ""
                listado_alarmas_semillas2 = ""
                listado_alarmas_dobles2 = ""
                listado_alarmas_fallos2 = ""
                listado_alarmas_calidad_alimentacion2 = ""
                'limpia los listados de los textos de las alertas
                listado_alertas_eje2(1) = ""
                listado_alertas_eje2(2) = ""
                listado_alertas_eje2(3) = ""
                listado_alertas_eje2(4) = ""
                listado_alertas_semillas2 = ""
                listado_alertas_dobles2 = ""
                listado_alertas_fallos2 = ""
                listado_alertas_calidad_alimentacion2 = ""

                hay_alarmas_temp = False
                hay_alertas_temp = False

                siembra = False
                'hasta aca limpia los valores de la maquina

                'aTimer.Stop()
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
            SetProcessWorkingSetSize(Mem.Handle, -1, -1)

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


    Private Sub Sembradora_desconectado() Handles Me.desconectado
        Try
            ClearMemory()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Sembradora_sentencia_sembradora_recibida() Handles Me.sentencia_sembradora_recibida
        Try
            ClearMemory()
        Catch ex As Exception

        End Try
    End Sub
End Class
