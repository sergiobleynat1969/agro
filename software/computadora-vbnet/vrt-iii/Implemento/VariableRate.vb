Imports System.Threading
Imports System.Timers
Imports System.IO
Imports DotSpatial.Topology
Imports DotSpatial.Data
Imports DotSpatial.Projections
Imports TriangleNet.Geometry
Imports TriangleNet.IO
Imports TriangleNet

Public Class VariableRate

    Implements IDisposable
    'Private poligono As New List(Of Double)
    Private Declare Auto Function SetProcessWorkingSetSize Lib "kernel32.dll" (ByVal procHandle As IntPtr, ByVal min As Int32, ByVal max As Int32) As Boolean
    'Los puntos del polig0no y los valores de las prescripciones


    Private puntos As New Double
    Private posicion_gps As Coordinate
    '5 prescripciones instantaneas - 90 valores (90 picos/cuerpos)
    Private listado_de_puntos As New List(Of List(Of Coordinate))
    Private las_posiciones_dibujo As New List(Of Puntos)
    
    Private la_prescripcion As New List(Of Double)
    Private la_prescripcion_temporal As New List(Of Double)
    Private encontro As New List(Of Boolean)
    Private la_prescripcion_en_cero As New List(Of Double)
    
    Private los_productos_y_secciones As New List(Of Integer)
    Private los_productos_en_la_misma_posicion As New Boolean
    Private desconecta_cuando_sobrepasa As New Boolean
    Private es_el_mapa1 As String
    Private es_el_mapa2 As String
    Private es_el_mapa3 As String
    Private es_el_mapa4 As String
    Private es_el_mapa5 As String

    Private el_poligono As poligono
    Private bandera_de_trabajo As Boolean

    Public prescripcion_1 As IFeatureSet
    Public prescripcion_2 As IFeatureSet
    Public prescripcion_3 As IFeatureSet
    Public prescripcion_4 As IFeatureSet
    Public prescripcion_5 As IFeatureSet

    Private limpiador As Feature 'Feature en blanco para limpiar el contenido
    Private trabajado As Feature 'todo lo trabajado
    Private trabajado_temporal As Feature 'lo trabajado en los ultimos 5 segundos
    Private trabajado_de_contexto As Feature 'el espacio trabajado dentro del mapa de contexto
    Private mapa_total_de_contexto As Feature 'el mapa definitivo de control
    Private mapa_total_de_contexto_temporal As Feature '



    Private todo_el_mapa1 As New FeatureSet(FeatureType.Polygon) 'mapa de prescripción del producto 1 
    Private todo_el_mapa2 As New FeatureSet(FeatureType.Polygon) 'mapa de prescripción del producto 2
    Private todo_el_mapa3 As New FeatureSet(FeatureType.Polygon) 'mapa de prescripción del producto 3
    Private todo_el_mapa4 As New FeatureSet(FeatureType.Polygon) 'mapa de prescripción del producto 4
    Private todo_el_mapa5 As New FeatureSet(FeatureType.Polygon) 'mapa de prescripción del producto 5

    Private feature_de_contexto As New Feature 'el cuadrado de control dentro del cual se realizarán las comparaciones
    Private fsvr As New FeatureSet(FeatureType.Polygon)
    Private una_feature As IFeature ' Define el poligono temporal para ir agregandole al mapa temporal de lo trabajado
    Private inicia As Boolean = False
    Private inicia2 As Boolean = False


    Private buffer_corte_2 As New List(Of Puntos)
    Private buffer_cortes_2 As New List(Of Puntos)
    Private buffer_corte As New List(Of Puntos)
    Private buffer_corte1 As New List(Of Puntos)
    Private buffer_corte2 As New List(Of Puntos)
    'Private buffer_prueba_2 As New List(Of Puntos)
    Private buffer1 As Boolean = True
    Private buffer2 As Boolean = True
    Private el_cuadrante_x As Integer
    Private el_cuadrante_y As Integer

    Private es_vueltas_x_metro(5) As Integer
    Private es_dist_semillas As Integer

    Private aTimer As System.Timers.Timer
    Private corta As Boolean
    Private corta_0 As Boolean
    Private corta_2 As Boolean
    Private corta_doble As Boolean
    Private controlar As Byte = 0

    Public Sub New()
        ' Crea el timer con un intervalo de 5 segundos
        aTimer = New System.Timers.Timer(1000)
        ' Vincula el evento Elapsed para el timer.  
        AddHandler aTimer.Elapsed, AddressOf OnTimedEvent
        aTimer.Enabled = True
        Dim primera As New List(Of Coordinate)
        Dim segunda As New List(Of Coordinate)
        Dim tercera As New List(Of Coordinate)
        Dim la_coordi As New Coordinate(0, 0)
        For prescripcion_en_cero = 0 To 121
            la_prescripcion_en_cero.Add(0)
            la_prescripcion_temporal.Add(0)
            encontro.Add(False)
            primera.Add(la_coordi)
            segunda.Add(la_coordi)
            tercera.Add(la_coordi)
        Next
        listado_de_puntos.Add(primera)
        listado_de_puntos.Add(segunda)
        listado_de_puntos.Add(tercera)
        la_coordi = Nothing
        primera = Nothing
        segunda = Nothing
        tercera = Nothing
        For p = 1 To 121
            posiciones_dibujo.Add(New Puntos)
        Next

        fsvr.DataTable.Columns.Add(New DataColumn("RATE", GetType(Double)))

    End Sub

 
    Public Property poligono_trabajado As poligono

        Get
            Return el_poligono
        End Get

        Set(ByVal el_poligono_trabajado As poligono)

            el_poligono = el_poligono_trabajado

            carga_poligono(el_poligono)
        End Set

    End Property


    'carga el mapa 1
    Public Property mapa1 As String

        Get
            Return es_el_mapa1
        End Get

        Set(ByVal el_mapa1 As String)

            es_el_mapa1 = el_mapa1

            'Dim Thread_de_carga_de_mapa = New System.Threading.Thread(AddressOf carga_mapa)
            'If Not Thread_de_carga_de_mapa.ThreadState = ThreadState.Running Then
            'Thread_de_carga_de_mapa.Start()
            'End If
            'Thread_de_carga_de_mapa = Nothing
            carga_mapa(es_el_mapa1, 1)
        End Set

    End Property

    'carga el mapa 2
    Public Property mapa2 As String

        Get
            Return es_el_mapa2
        End Get

        Set(ByVal el_mapa2 As String)

            es_el_mapa2 = el_mapa2

            'Dim Thread_de_carga_de_mapa = New System.Threading.Thread(AddressOf carga_mapa)
            'If Not Thread_de_carga_de_mapa.ThreadState = ThreadState.Running Then
            'Thread_de_carga_de_mapa.Start()
            'End If
            'Thread_de_carga_de_mapa = Nothing
            carga_mapa(es_el_mapa2, 2)
        End Set

    End Property

    'carga el mapa 3
    Public Property mapa3 As String

        Get
            Return es_el_mapa3
        End Get

        Set(ByVal el_mapa3 As String)

            es_el_mapa3 = el_mapa3

            'Dim Thread_de_carga_de_mapa = New System.Threading.Thread(AddressOf carga_mapa)
            'If Not Thread_de_carga_de_mapa.ThreadState = ThreadState.Running Then
            'Thread_de_carga_de_mapa.Start()
            'End If
            'Thread_de_carga_de_mapa = Nothing
            carga_mapa(es_el_mapa3, 3)
        End Set

    End Property


    'carga el mapa 4
    Public Property mapa4 As String

        Get
            Return es_el_mapa4
        End Get

        Set(ByVal el_mapa4 As String)

            es_el_mapa4 = el_mapa4

            'Dim Thread_de_carga_de_mapa = New System.Threading.Thread(AddressOf carga_mapa)
            'If Not Thread_de_carga_de_mapa.ThreadState = ThreadState.Running Then
            'Thread_de_carga_de_mapa.Start()
            'End If
            'Thread_de_carga_de_mapa = Nothing
            carga_mapa(es_el_mapa4, 4)
        End Set

    End Property


    'carga el mapa 5
    Public Property mapa5 As String

        Get
            Return es_el_mapa5
        End Get

        Set(ByVal el_mapa5 As String)

            es_el_mapa5 = el_mapa5

            'Dim Thread_de_carga_de_mapa = New System.Threading.Thread(AddressOf carga_mapa)
            'If Not Thread_de_carga_de_mapa.ThreadState = ThreadState.Running Then
            'Thread_de_carga_de_mapa.Start()
            'End If
            'Thread_de_carga_de_mapa = Nothing
            carga_mapa(es_el_mapa5, 5)
        End Set

    End Property


    Public Property posiciones As List(Of List(Of Coordinate))

        Get
            Return listado_de_puntos
        End Get

        Set(ByVal las_posiciones As List(Of List(Of Coordinate)))
            '0 coordenadas izquierda (solo para los actuadores de modulo)
            '1 coordenada central (para todos los actuadores)
            '2 coordenada derecha (solo para los actuadores de modulo)

            listado_de_puntos = las_posiciones
            'Acá iria el cambio de rutina por la de corte y variable para pulverizadoras
            ''controlar = controlar + 1
            ''If controlar = 3 Then
            ''controlar = 0
            VR()
            ''End If

        End Set

    End Property

    Public Property posiciones_dibujo As List(Of Puntos)

        Get
            Return las_posiciones_dibujo
        End Get

        Set(ByVal las_posiciones_dib As List(Of Puntos))
            '0 coordenadas izquierda (solo para los actuadores de modulo)
            '1 coordenada central (para todos los actuadores)
            '2 coordenada derecha (solo para los actuadores de modulo)

            las_posiciones_dibujo = las_posiciones_dib
            'Acá iria el cambio de rutina por la de corte y variable para pulverizadoras

        End Set

    End Property

    Public Property posicion As Coordinate

        Get
            Return posicion_gps
        End Get

        Set(ByVal las_posi As Coordinate)
            '0 coordenadas izquierda (solo para los actuadores de modulo)
            '1 coordenada central (para todos los actuadores)
            '2 coordenada derecha (solo para los actuadores de modulo)

            posicion_gps = las_posi



        End Set

    End Property

    Public Property buffer_de_corte As List(Of Puntos)

        Get
            Return buffer_cortes_2
        End Get

        Set(ByVal buf_cor As List(Of Puntos))
           
            buffer_cortes_2 = buf_cor



        End Set

    End Property


    'cantidad de productos y secciones
    Public Property productos_y_secciones As List(Of Integer)

        Get
            Return los_productos_y_secciones
        End Get

        Set(ByVal cuantos_productos_y_secciones As List(Of Integer))

            los_productos_y_secciones = cuantos_productos_y_secciones

        End Set

    End Property

    'productos en la misma posición
    Public Property productos_en_la_misma_posicion As Boolean

        Get
            Return los_productos_en_la_misma_posicion
        End Get

        Set(ByVal cuantos_productos_en_la_misma_posicion As Boolean)

            los_productos_en_la_misma_posicion = cuantos_productos_en_la_misma_posicion

        End Set

    End Property

   

    'distancia entre semillas
    Public Property dist_semillas As Integer

        Get
            Return es_dist_semillas
        End Get

        Set(ByVal en_el_dist_semillas As Integer)

            es_dist_semillas = en_el_dist_semillas

        End Set

    End Property

    'vueltas por metro
    Public Property vueltas_x_metro As Integer()

        Get
            Return es_vueltas_x_metro
        End Get

        Set(ByVal en_el_vueltas_x_metro As Integer())

            es_vueltas_x_metro = en_el_vueltas_x_metro

        End Set

    End Property

    'desconeccion cuando sobrepasa un area ya trabajada
    Public Property desconecta_sobrepaso As Boolean

        Get
            Return desconecta_cuando_sobrepasa
        End Get

        Set(ByVal si_desconecta_cuando_sobrepasa As Boolean)

            desconecta_cuando_sobrepasa = si_desconecta_cuando_sobrepasa

        End Set

    End Property

    'cuadrante x
    Public Property cuadrante_x As Integer

        Get
            Return el_cuadrante_x
        End Get

        Set(ByVal cuadra_x As Integer)

            el_cuadrante_x = cuadra_x

        End Set

    End Property

    'cuadrante x
    Public Property cuadrante_y As Integer

        Get
            Return el_cuadrante_y
        End Get

        Set(ByVal cuadra_y As Integer)

            el_cuadrante_y = cuadra_y

        End Set

    End Property

    'Prescripción
    Public ReadOnly Property prescripcion As List(Of Double)
        Get
            'Devuelve una lista de 5 prescripciones instantaneas, con 90 valores cada una
            Return la_prescripcion
        End Get
    End Property

    'carga el poligono de lo trabajado
    Private Sub carga_poligono(nombre_poligono As poligono)
        Try

            Dim vertices As New List(Of Coordinate)()
            Dim coordenada1 As New Coordinate
            coordenada1.X = nombre_poligono.longitud1
            coordenada1.Y = nombre_poligono.latitud1
            'una_feature.Coordinates.Add(coordenada)
            vertices.Add(coordenada1)

            Dim coordenada2 As New Coordinate
            coordenada2.X = nombre_poligono.longitud2
            coordenada2.Y = nombre_poligono.latitud2
            'una_feature.Coordinates.Add(coordenada)
            vertices.Add(coordenada2)

            Dim coordenada3 As New Coordinate
            coordenada3.X = nombre_poligono.longitud3
            coordenada3.Y = nombre_poligono.latitud3
            'una_feature.Coordinates.Add(coordenada)
            vertices.Add(coordenada3)

            Dim coordenada4 As New Coordinate
            coordenada4.X = nombre_poligono.longitud4
            coordenada4.Y = nombre_poligono.latitud4
            'una_feature.Coordinates.Add(coordenada)
            vertices.Add(coordenada4)
            vertices.Add(coordenada1)

            coordenada1 = Nothing
            coordenada2 = Nothing
            coordenada3 = Nothing
            coordenada4 = Nothing

            Dim geom As New Polygon(vertices)

            If bandera_de_trabajo = False Then
                'otra_feature = fsvr.AddFeature(geom)
                If inicia = False Then
                    trabajado_temporal = fsvr.AddFeature(geom)
                    inicia = True
                Else
                    una_feature = fsvr.AddFeature(geom)
                    una_feature.DataRow.BeginEdit()
                    una_feature.DataRow("RATE") = 0
                    una_feature.DataRow.EndEdit()
                    'FeatureExt.Union(trabajado_temporal, una_feature)
                End If
            End If
            fsvr.Features.Clear()
            trabajado_temporal.DataRow.BeginEdit()
            trabajado_temporal.DataRow("RATE") = 0
            trabajado_temporal.DataRow.EndEdit()
            vertices = Nothing
            geom = Nothing
        Catch ex As Exception
            Dim fdfdfd As String = ex.Message
            fdfdfd = Nothing
        End Try
        Try
            ClearMemory()
        Catch
        End Try
    End Sub


    Private Sub VR()
        Try
            Dim desde As Date = Now
                Dim cantidad_de_mensajes As Byte = 0

                If Principal.SerialPort3.IsOpen And Principal.Timer6.Enabled = False And Principal.Timer7.Enabled = False Then
                    If Principal.tiempo_desde_señal >= 15 Then
                        Principal.SerialPort3.DiscardOutBuffer()
                        Principal.SerialPort3.DiscardInBuffer()
                        Principal.tiempo_desde_señal = 0
                        Principal.SerialPort3.Write(vbCr)
                        Principal.SerialPort3.Write("F" & vbCr)
                    End If
                    Principal.tiempo_desde_señal = Principal.tiempo_desde_señal + 1
                End If
                'si no hay mapa de prescripcion o no hay posiciones validas, no hace nada

                'calcula las 90 prescripciones instantaneas para cada una de las 5 capas de prescripcion

                'Debe chequear cada uno de los mapas de prescripción habilitados que haya

                'Debe comprobar cada objeto aplicador de ese producto, en el espacio en que se encuentra
                'la_prescripcion_temporal = la_prescripcion_en_cero
                Dim buffer_corte_final As New List(Of Puntos)
                'le da valor al buffer de corte
                buffer_corte_final.AddRange(buffer_corte)

                'primero revisa el corte. Si no tiene que cortar, o si el corte esta desactivado, sigue adelante
                'Cargo los poligonos en una feature
                'agrega las cuatro coordenadas y la primera como quinta al shape para cerrar el poligono

                Dim fs_corte As New FeatureSet(FeatureType.Polygon)

                For lospuntos = 0 To buffer_corte_final.Count - 1
                    Dim vertices As New List(Of Coordinate)
                    Dim las_coo_1 As New Coordinate
                    Dim las_coo_2 As New Coordinate
                    Dim las_coo_3 As New Coordinate
                    Dim las_coo_4 As New Coordinate
                    'aca le tiene que dar valor a las coordenadas 

                    'transforma cada uno de los puntos de los poligonos otra vez en coordenadas
                    Dim lasx_longitud As New metodo_directo
                    Dim lasy_latitud As New metodo_directo

                    Dim punto_para_guardar3 As New Puntos
                    punto_para_guardar3 = buffer_corte_final(lospuntos)
                    If punto_para_guardar3.x_left_ant < 0 Then
                        lasx_longitud = Principal.utiles.directVincenty(Principal.ygpsinicial, Principal.xgpsinicial, 270, Math.Abs(punto_para_guardar3.x_left_ant))
                    Else
                        lasx_longitud = Principal.utiles.directVincenty(Principal.ygpsinicial, Principal.xgpsinicial, 90, Math.Abs(punto_para_guardar3.x_left_ant))
                    End If
                    If punto_para_guardar3.x_left_ant = 0 Then
                        las_coo_1.X = Principal.xgpsinicial
                    Else
                        las_coo_1.X = lasx_longitud.longitud
                    End If

                    If punto_para_guardar3.y_left_ant < 0 Then
                        lasy_latitud = Principal.utiles.directVincenty(Principal.ygpsinicial, las_coo_1.X, 180, Math.Abs(punto_para_guardar3.y_left_ant))
                    Else
                        lasy_latitud = Principal.utiles.directVincenty(Principal.ygpsinicial, las_coo_1.X, 0, Math.Abs(punto_para_guardar3.y_left_ant))
                    End If
                    If punto_para_guardar3.y_left_ant = 0 Then
                        las_coo_1.Y = Principal.ygpsinicial
                    Else
                        las_coo_1.Y = lasy_latitud.latitud
                    End If


                    'punto izquierdo nuevo
                    If punto_para_guardar3.x_left < 0 Then
                        lasx_longitud = Principal.utiles.directVincenty(Principal.ygpsinicial, Principal.xgpsinicial, 270, Math.Abs(punto_para_guardar3.x_left))
                    Else
                        lasx_longitud = Principal.utiles.directVincenty(Principal.ygpsinicial, Principal.xgpsinicial, 90, Math.Abs(punto_para_guardar3.x_left))
                    End If
                    If punto_para_guardar3.x_left = 0 Then
                        las_coo_2.X = Principal.xgpsinicial
                    Else
                        las_coo_2.X = lasx_longitud.longitud
                    End If

                    If punto_para_guardar3.y_left < 0 Then
                        lasy_latitud = Principal.utiles.directVincenty(Principal.ygpsinicial, las_coo_2.X, 180, Math.Abs(punto_para_guardar3.y_left))
                    Else
                        lasy_latitud = Principal.utiles.directVincenty(Principal.ygpsinicial, las_coo_2.X, 0, Math.Abs(punto_para_guardar3.y_left))
                    End If
                    If punto_para_guardar3.y_left = 0 Then
                        las_coo_2.Y = Principal.ygpsinicial
                    Else
                        las_coo_2.Y = lasy_latitud.latitud
                    End If
                    'hasta aca el punto iquierdo nuevo


                    'punto derecho nuevo
                    If punto_para_guardar3.x_right < 0 Then
                        lasx_longitud = Principal.utiles.directVincenty(Principal.ygpsinicial, Principal.xgpsinicial, 270, Math.Abs(punto_para_guardar3.x_right))
                    Else
                        lasx_longitud = Principal.utiles.directVincenty(Principal.ygpsinicial, Principal.xgpsinicial, 90, Math.Abs(punto_para_guardar3.x_right))
                    End If
                    If punto_para_guardar3.x_right = 0 Then
                        las_coo_3.X = Principal.xgpsinicial
                    Else
                        las_coo_3.X = lasx_longitud.longitud
                    End If

                    If punto_para_guardar3.y_right < 0 Then
                        lasy_latitud = Principal.utiles.directVincenty(Principal.ygpsinicial, las_coo_3.X, 180, Math.Abs(punto_para_guardar3.y_right))
                    Else
                        lasy_latitud = Principal.utiles.directVincenty(Principal.ygpsinicial, las_coo_3.X, 0, Math.Abs(punto_para_guardar3.y_right))
                    End If
                    If punto_para_guardar3.y_right = 0 Then
                        las_coo_3.Y = Principal.ygpsinicial
                    Else
                        las_coo_3.Y = lasy_latitud.latitud
                    End If


                    'hasta aca el punto derecho nuevo

                    'punto derecho viejo
                    If punto_para_guardar3.x_right_ant < 0 Then
                        lasx_longitud = Principal.utiles.directVincenty(Principal.ygpsinicial, Principal.xgpsinicial, 270, Math.Abs(punto_para_guardar3.x_right_ant))
                    Else
                        lasx_longitud = Principal.utiles.directVincenty(Principal.ygpsinicial, Principal.xgpsinicial, 90, Math.Abs(punto_para_guardar3.x_right_ant))
                    End If
                    If punto_para_guardar3.x_right_ant = 0 Then
                        las_coo_4.X = Principal.xgpsinicial
                    Else
                        las_coo_4.X = lasx_longitud.longitud
                    End If

                    If punto_para_guardar3.y_right_ant < 0 Then
                        lasy_latitud = Principal.utiles.directVincenty(Principal.ygpsinicial, las_coo_4.X, 180, Math.Abs(punto_para_guardar3.y_right_ant))
                    Else
                        lasy_latitud = Principal.utiles.directVincenty(Principal.ygpsinicial, las_coo_4.X, 0, Math.Abs(punto_para_guardar3.y_right_ant))
                    End If
                    If punto_para_guardar3.y_right_ant = 0 Then
                        las_coo_4.Y = Principal.ygpsinicial
                    Else
                        las_coo_4.Y = lasy_latitud.latitud
                    End If
                    'hasta aca el punto derecho viejo


                    'vertices.Add(las_coo_1)
                    vertices.Add(las_coo_1)
                    vertices.Add(las_coo_2)
                    vertices.Add(las_coo_3)
                    vertices.Add(las_coo_4)
                    vertices.Add(las_coo_1)


                    Dim geom As New Polygon(vertices)

                    '' add the geometry to the featureset. 
                    fs_corte.AddFeature(geom)

                    geom = Nothing
                    vertices = Nothing

                    'la_temporal.Add(la_feature_temporal)
                    las_coo_1 = Nothing
                    las_coo_2 = Nothing
                    las_coo_3 = Nothing
                    las_coo_4 = Nothing

                    punto_para_guardar3 = Nothing
                    lasx_longitud = Nothing
                    lasy_latitud = Nothing
                    ' GC.Collect()
                    'ClearMemory()

                Next

                buffer_corte_final = Nothing
                Try
                If Principal.corte_automatico_1_activado = True Or Principal.CheckBox106.Checked = True Or (Principal.prescripcion_1_activada And Not IsNothing(prescripcion_1)) Then
                    For puntos_pos = 1 To Principal.motores.cantidad_motores 'listado de actuadores 1
                        If Principal.motores.motor_habilitado(puntos_pos) = True Then

                            encontro(puntos_pos) = False
                            Dim no_corta As New Boolean
                            no_corta = True

                            'Chequea el corte
                            If Principal.corte_automatico_1_activado = True Then
                                If Principal.es_centro(1) = True Then
                                    If IsPointInShape2(puntos_pos, listado_de_puntos(1).Item(puntos_pos), fs_corte.Features) = False Or Principal.corte_automatico_1_activado = False Then
                                        no_corta = True
                                    Else
                                        no_corta = False
                                    End If
                                Else
                                    If IsPointInShape3(puntos_pos, listado_de_puntos(0).Item(puntos_pos), listado_de_puntos(2).Item(puntos_pos), fs_corte.Features) = False Then
                                        no_corta = True
                                    Else
                                        no_corta = False
                                    End If
                                End If
                            Else
                                no_corta = True
                            End If
                            'Hasta acá chequea el corte

                            If no_corta = True Then
                                Dim coe As String = ""

                                If Not IsNothing(prescripcion_1) Then
                                    IsPointInShape(Principal.prescripcion_1_activada, Principal.corte_automatico_1_activado, puntos_pos, listado_de_puntos(1).Item(puntos_pos), prescripcion_1.Features)
                                End If
                                If encontro(puntos_pos) = False Then
                                    la_prescripcion_temporal(puntos_pos) = 1000 / Principal.motores.distancia_entre_semillas
                                End If

                                coe = Hex(CLng((Principal.motores.pre_coeficiente_cuerpos / ((1000 / la_prescripcion_temporal(puntos_pos)))) * Principal.motores.coeficiente_de_curva(puntos_pos) * 100000000)).ToString

                                'esta es una prueba//////////////////////////////////////////////////////////
                                If Not la_prescripcion_temporal(puntos_pos) <= 0 Then
                                    Principal.sembradora.semillas_prescriptas_surco(puntos_pos) = la_prescripcion_temporal(puntos_pos)
                                Else
                                    Principal.sembradora.semillas_prescriptas_surco(puntos_pos) = 0
                                End If

                                '////////////////////////////////////////////////////////////////////////////
                                'Convierte a hexadecimal el coeficiente de los motores
                                'If la_prescripcion_temporal(puntos_pos) <> Principal.motores.motor_temp(puntos_pos) Then
                                'Rellena los lugares hasta llegar a los 5 digitos hexa
                                If coe.Length < 7 Then
                                    For rellenar = 1 To 7 - coe.Length
                                        coe = "0" & coe
                                    Next
                                End If

                                'Compone el mensaje, poniendo en hexa la dirección del cuerpo
                                Dim el_hexad As String = puntos_pos
                                If el_hexad.Length = 1 Then el_hexad = "0" & el_hexad
                                el_hexad = "T000035" & el_hexad
                                'Acá va la posicion del cuerpo respecto del encoder

                                Dim mensaje_cuerpos As String = ""

                                mensaje_cuerpos = el_hexad & "8A0" & "0000000" & coe

                                el_hexad = Nothing
                                'Le pone caracteres de inicio y fin al mensaje

                                'If Principal.SerialPort3.IsOpen And Principal.motores.motor_temp(puntos_pos) <> la_prescripcion_temporal(puntos_pos) Then
                                If Principal.SerialPort3.IsOpen Then
                                    'If puntos_pos = 2 Then
                                    'If CDbl(coe) = 0 Then Principal.cortado = "coe SI"
                                    'End If
                                    Principal.SerialPort3.Write(mensaje_cuerpos & vbCr)

                                    'mensaje_can = mensaje_can & vbCr & mensaje_cuerpos & vbCr
                                    If Principal.motores.motor_temp(puntos_pos) <> la_prescripcion_temporal(puntos_pos) Then
                                        Principal.motores.motor_cambio_on(puntos_pos) = Now
                                    End If
                                    Principal.motores.motor_temp(puntos_pos) = la_prescripcion_temporal(puntos_pos)

                                    'Principal.sembradora.semillas_prescriptas_surco(puntos_pos) = CInt((1000 / la_prescripcion_temporal(puntos_pos)))
                                    'Principal.sembradora.semillas_prescriptas_surco(puntos_pos) = (CInt(la_prescripcion_temporal(puntos_pos)))
                                    Principal.sembradora.sensor_siembra_activo(puntos_pos) = Principal.sembradora.sensor_siembra_activo_temporal(puntos_pos)
                                    cantidad_de_mensajes = cantidad_de_mensajes + 1
                                    If cantidad_de_mensajes >= 28 Then
                                        cantidad_de_mensajes = 0
                                        Thread.Sleep(10)
                                    End If
                                End If
                                mensaje_cuerpos = Nothing
                                ' Else
                                'End If

                                coe = Nothing
                            Else
                                'Acá indica el corte

                                'esta es una prueba//////////////////////////////////////////////////////////
                                If Not la_prescripcion_temporal(puntos_pos) = 0 Then Principal.sembradora.semillas_prescriptas_surco(puntos_pos) = CInt(la_prescripcion_temporal(puntos_pos))
                                '////////////////////////////////////////////////////////////////////////////

                                Dim coe As String = "0000000"

                                'Compone el mensaje, poniendo en hexa la dirección del cuerpo
                                Dim el_hexad As String = puntos_pos
                                If el_hexad.Length = 1 Then el_hexad = "0" & el_hexad
                                el_hexad = "T000035" & el_hexad
                                Dim mensaje_cuerpos As String = el_hexad & "8A00000000" & coe
                                el_hexad = Nothing
                                'Le pone caracteres de inicio y fin al mensaje
                                'If Principal.SerialPort3.IsOpen And Principal.motores.motor_temp(puntos_pos) <> 0 Then
                                If Principal.SerialPort3.IsOpen Then

                                    Principal.SerialPort3.Write(mensaje_cuerpos & vbCr)
                                    'If puntos_pos = 2 Then
                                    'Principal.cortado = "SI"
                                    'End If
                                    'mensaje_can = mensaje_can & vbCr & mensaje_cuerpos & vbCr
                                    ' Principal.motores.motor_temp(puntos_pos) = 0
                                    If Principal.motores.motor_temp(puntos_pos) <> la_prescripcion_temporal(puntos_pos) Then
                                        Principal.motores.motor_cambio(puntos_pos) = Now
                                        Principal.motores.motor_temp(puntos_pos) = 0
                                    End If

                                    Principal.sembradora.sensor_siembra_activo(puntos_pos) = False

                                    cantidad_de_mensajes = cantidad_de_mensajes + 1
                                    If cantidad_de_mensajes >= 28 Then
                                        cantidad_de_mensajes = 0
                                        Thread.Sleep(10)
                                    End If
                                End If
                                mensaje_cuerpos = Nothing
                                coe = Nothing
                                'hasta aca

                            End If
                            no_corta = Nothing

                        End If
                    Next
                End If
            Catch
            End Try
                'los motores se numeran asi, porque los motores 1, 2, 3 y 4, se conectan a la primera ecu
                'y corresponden al primer motor de cada eje, y asi sucesivamenet con 5, 6, 7 y 8 para el
                'segundo motor de cada linea de ejes
            Try
                If Principal.corte_automatico_2_activado = True Or Principal.CheckBox106.Checked = True Or (Principal.prescripcion_2_activada And Not IsNothing(prescripcion_2)) Then
                    For puntos_pos = 1 To 8 'listado de actuadores 2 (eje 1)
                        If Principal.motores.motor_de_giro_de_eje_habilitado((1 + ((puntos_pos - 1) * 4))) = True Then
                            encontro((1 + ((puntos_pos - 1) * 4)) + 88) = False
                            Dim no_corta As Boolean = True
                            If Principal.corte_automatico_2_activado = True Then
                                'Chequea el corte
                                If Principal.es_centro(2) = True Then
                                    If IsPointInShape2(((1 + ((puntos_pos - 1) * 4)) + 88), listado_de_puntos(1).Item((1 + ((puntos_pos - 1) * 4)) + 88), fs_corte.Features) = False Or Principal.corte_automatico_2_activado = False Then
                                        no_corta = True
                                    Else
                                        no_corta = False
                                    End If
                                Else
                                    If IsPointInShape3(((1 + ((puntos_pos - 1) * 4)) + 88), listado_de_puntos(0).Item((1 + ((puntos_pos - 1) * 4)) + 88), listado_de_puntos(2).Item((1 + ((puntos_pos - 1) * 4)) + 88), fs_corte.Features) = False Or Principal.corte_automatico_2_activado = False Then
                                        no_corta = True
                                    Else
                                        no_corta = False
                                    End If
                                End If
                            Else
                                no_corta = True
                            End If
                            'Hasta acá chequea el corte

                            If no_corta = True Then
                                Dim coe As String = ""

                                If Not IsNothing(prescripcion_2) Then
                                    IsPointInShape(Principal.prescripcion_2_activada, Principal.corte_automatico_2_activado, ((1 + ((puntos_pos - 1) * 4)) + 88), listado_de_puntos(1).Item((1 + ((puntos_pos - 1) * 4)) + 88), prescripcion_2.Features)
                                End If
                                If encontro(((1 + ((puntos_pos - 1) * 4)) + 88)) = False Then
                                    la_prescripcion_temporal((1 + ((puntos_pos - 1) * 4)) + 88) = Principal.motores.kilos_hectarea(1) ' Prescripción predeterminada por defecto, para la linea 1 de motores
                                End If

                                coe = Hex(CLng((Principal.motores.pre_coeficiente_del_eje_1 * la_prescripcion_temporal((1 + ((puntos_pos - 1) * 4)) + 88)) * Principal.motores.coeficiente_de_curva((1 + ((puntos_pos - 1) * 4)) + 88) * 100000000)).ToString
                                If Not la_prescripcion_temporal((1 + ((puntos_pos - 1) * 4)) + 88) <= 0 Then
                                    Principal.sembradora.vueltas_metro_modulo((1 + ((puntos_pos - 1) * 4))) = (la_prescripcion_temporal((1 + ((puntos_pos - 1) * 4)) + 88)) * vueltas_x_metro(1) / Principal.motores.kilos_hectarea(1)
                                Else
                                    Principal.sembradora.vueltas_metro_modulo((1 + ((puntos_pos - 1) * 4))) = 0
                                End If

                                'Convierte a hexadecimal el coeficiente de los motores
                                'If la_prescripcion_temporal((1 + ((puntos_pos - 1) * 4)) + 88) <> Principal.motores.motor_temp((1 + ((puntos_pos - 1) * 4)) + 88) Then

                                'Rellena los lugares hasta llegar a los 7 digitos hexa
                                If coe.Length < 7 Then
                                    For rellenar = 1 To 7 - coe.Length
                                        coe = "0" & coe
                                    Next
                                End If

                                'Compone el mensaje, poniendo en hexa la dirección del cuerpo
                                Dim el_hexad As String = puntos_pos
                                If el_hexad.Length = 1 Then el_hexad = "0" & el_hexad
                                el_hexad = "T000036" & el_hexad

                                Dim mensaje_eje_1 As String = ""

                                mensaje_eje_1 = el_hexad & "8A0" & "0000000" & coe

                                el_hexad = Nothing

                                'Le pone caracteres de inicio y fin al mensaje
                                'If Principal.SerialPort3.IsOpen And Principal.motores.motor_temp((1 + ((puntos_pos - 1) * 4)) + 88) <> la_prescripcion_temporal((1 + ((puntos_pos - 1) * 4)) + 88) Then
                                If Principal.SerialPort3.IsOpen Then

                                    Principal.SerialPort3.Write(mensaje_eje_1 & vbCr)

                                    'mensaje_can = mensaje_can & vbCr & mensaje_eje_1 & vbCr
                                    Principal.motores.motor_temp((1 + ((puntos_pos - 1) * 4)) + 88) = la_prescripcion_temporal((1 + ((puntos_pos - 1) * 4)) + 88)
                                    'Principal.sembradora.semillas_prescriptas_surco(puntos_pos) = ((CInt((1000 / la_prescripcion_temporal(puntos_pos) * 10)) / 10))
                                    'Tiene que calcular las vueltas x metro del eje a la nueva tasa de fertilizacion
                                    'Principal.sembradora.vueltas_metro_modulo((1 + ((puntos_pos - 1) * 4))) = (la_prescripcion_temporal((1 + ((puntos_pos - 1) * 4)) + 88)) * vueltas_x_metro(1) / Principal.motores.kilos_hectarea(1)
                                    Principal.sembradora.sensor_de_giro_habilitado((1 + ((puntos_pos - 1) * 4))) = Principal.sembradora.sensor_de_giro_habilitado_temporal((1 + ((puntos_pos - 1) * 4)))
                                    cantidad_de_mensajes = cantidad_de_mensajes + 1
                                    If cantidad_de_mensajes >= 28 Then
                                        cantidad_de_mensajes = 0
                                        Thread.Sleep(10)
                                    End If
                                End If
                                mensaje_eje_1 = Nothing
                                'End If

                                coe = Nothing
                            Else
                                'Acá indica el corte

                                If Not la_prescripcion_temporal((1 + ((puntos_pos - 1) * 4)) + 88) = 0 Then Principal.sembradora.vueltas_metro_modulo((1 + ((puntos_pos - 1) * 4)) + 88) = CInt(la_prescripcion_temporal((1 + ((puntos_pos - 1) * 4)) + 88))

                                Dim coe As String = "0000000"

                                'Compone el mensaje, poniendo en hexa la dirección del cuerpo
                                Dim el_hexad As String = puntos_pos
                                If el_hexad.Length = 1 Then el_hexad = "0" & el_hexad
                                el_hexad = "T000036" & el_hexad
                                Dim mensaje_eje_1 As String = el_hexad & "8A00000000" & coe
                                el_hexad = Nothing
                                'Le pone caracteres de inicio y fin al mensaje
                                'If Principal.SerialPort3.IsOpen And Principal.motores.motor_temp((1 + ((puntos_pos - 1) * 4)) + 88) <> 0 Then
                                If Principal.SerialPort3.IsOpen Then

                                    Principal.SerialPort3.Write(mensaje_eje_1 & vbCr)

                                    'mensaje_can = mensaje_can & vbCr & mensaje_eje_1 & vbCr
                                    Principal.motores.motor_temp((1 + ((puntos_pos - 1) * 4)) + 88) = 0
                                    'Principal.sembradora.semillas_prescriptas_surco(puntos_pos) = ((CInt((1000 / la_prescripcion_temporal(puntos_pos) * 10)) / 10))
                                    'Tiene que calcular las vueltas x metro del eje a la nueva tasa de fertilizacion
                                    Principal.sembradora.sensor_de_giro_habilitado((1 + ((puntos_pos - 1) * 4))) = False
                                    mensaje_eje_1 = Nothing
                                    coe = Nothing
                                    'hasta aca
                                    cantidad_de_mensajes = cantidad_de_mensajes + 1
                                    If cantidad_de_mensajes >= 28 Then
                                        cantidad_de_mensajes = 0
                                        Thread.Sleep(10)
                                    End If
                                End If
                            End If
                            no_corta = Nothing
                        End If
                    Next
                End If
            Catch
            End Try
            Try
                If Principal.corte_automatico_3_activado = True Or Principal.CheckBox106.Checked = True Or (Principal.prescripcion_3_activada And Not IsNothing(prescripcion_3)) Then
                    For puntos_pos = 1 To 8 'listado de actuadores 3 (eje 2)
                        If Principal.motores.motor_de_giro_de_eje_habilitado((2 + ((puntos_pos - 1) * 4))) = True Then
                            encontro((2 + ((puntos_pos - 1) * 4)) + 88) = False
                            Dim no_corta As Boolean = True
                            If Principal.corte_automatico_3_activado = True Then
                                'Chequea el corte
                                If Principal.es_centro(3) = True Then
                                    If IsPointInShape2(((2 + ((puntos_pos - 1) * 4)) + 88), listado_de_puntos(1).Item((2 + ((puntos_pos - 1) * 4)) + 88), fs_corte.Features) = False Or Principal.corte_automatico_3_activado = False Then
                                        no_corta = True
                                    Else
                                        no_corta = False
                                    End If
                                Else
                                    If IsPointInShape3(((2 + ((puntos_pos - 1) * 4)) + 88), listado_de_puntos(0).Item((2 + ((puntos_pos - 1) * 4)) + 88), listado_de_puntos(2).Item((2 + ((puntos_pos - 1) * 4)) + 88), fs_corte.Features) = False Or Principal.corte_automatico_3_activado = False Then
                                        no_corta = True
                                    Else
                                        no_corta = False
                                    End If
                                End If
                            Else
                                no_corta = True
                            End If
                            'Hasta acá chequea el corte

                            If no_corta = True Then
                                Dim coe As String = ""

                                If Not IsNothing(prescripcion_3) Then
                                    IsPointInShape(Principal.prescripcion_3_activada, Principal.corte_automatico_3_activado, ((2 + ((puntos_pos - 1) * 4)) + 88), listado_de_puntos(1).Item((2 + ((puntos_pos - 1) * 4)) + 88), prescripcion_3.Features)
                                End If
                                If encontro(((2 + ((puntos_pos - 1) * 4)) + 88)) = False Then
                                    la_prescripcion_temporal((2 + ((puntos_pos - 1) * 4)) + 88) = Principal.motores.kilos_hectarea(2) ' Prescripción predeterminada por defecto, para la linea 2 de motores
                                End If

                                coe = Hex(CLng((Principal.motores.pre_coeficiente_del_eje_2 * la_prescripcion_temporal((2 + ((puntos_pos - 1) * 4)) + 88)) * Principal.motores.coeficiente_de_curva((2 + ((puntos_pos - 1) * 4)) + 88) * 100000000)).ToString
                                If Not la_prescripcion_temporal((2 + ((puntos_pos - 1) * 4)) + 88) <= 0 Then
                                    Principal.sembradora.vueltas_metro_modulo((2 + ((puntos_pos - 1) * 4))) = (la_prescripcion_temporal((2 + ((puntos_pos - 1) * 4)) + 88)) * vueltas_x_metro(2) / Principal.motores.kilos_hectarea(2)
                                Else
                                    Principal.sembradora.vueltas_metro_modulo((2 + ((puntos_pos - 1) * 4))) = 0
                                End If


                                'Convierte a hexadecimal el coeficiente de los motores
                                'If la_prescripcion_temporal((2 + ((puntos_pos - 1) * 4)) + 88) <> Principal.motores.motor_temp((2 + ((puntos_pos - 1) * 4)) + 88) Then

                                'Rellena los lugares hasta llegar a los 7 digitos hexa
                                If coe.Length < 7 Then
                                    For rellenar = 1 To 7 - coe.Length
                                        coe = "0" & coe
                                    Next
                                End If

                                'Compone el mensaje, poniendo en hexa la dirección del cuerpo
                                'Compone el mensaje, poniendo en hexa la dirección del cuerpo
                                Dim el_hexad As String = puntos_pos
                                If el_hexad.Length = 1 Then el_hexad = "0" & el_hexad
                                el_hexad = "T000037" & el_hexad
                                'Acá va la posicion del cuerpo respecto del encoder

                                Dim mensaje_eje_2 As String = ""

                                mensaje_eje_2 = el_hexad & "8A0" & "0000000" & coe

                                el_hexad = Nothing
                                'Le pone caracteres de inicio y fin al mensaje
                                If Principal.SerialPort3.IsOpen Then

                                    Principal.SerialPort3.Write(mensaje_eje_2 & vbCr)

                                    'mensaje_can = mensaje_can & vbCr & mensaje_eje_2 & vbCr
                                    Principal.motores.motor_temp((2 + ((puntos_pos - 1) * 4)) + 88) = la_prescripcion_temporal((2 + ((puntos_pos - 1) * 4)) + 88)
                                    'Principal.sembradora.semillas_prescriptas_surco(puntos_pos) = ((CInt((1000 / la_prescripcion_temporal(puntos_pos) * 10)) / 10))
                                    'Tiene que calcular las vueltas x metro del eje a la nueva tasa de fertilizacion
                                    'Principal.sembradora.vueltas_metro_modulo((2 + ((puntos_pos - 1) * 4))) = (la_prescripcion_temporal((2 + ((puntos_pos - 1) * 4)) + 88)) * vueltas_x_metro(2) / Principal.motores.kilos_hectarea(2)
                                    Principal.sembradora.sensor_de_giro_habilitado((2 + ((puntos_pos - 1) * 4))) = Principal.sembradora.sensor_de_giro_habilitado_temporal((2 + ((puntos_pos - 1) * 4)))
                                    cantidad_de_mensajes = cantidad_de_mensajes + 1
                                    If cantidad_de_mensajes >= 28 Then
                                        cantidad_de_mensajes = 0
                                        Thread.Sleep(10)
                                    End If
                                End If
                                mensaje_eje_2 = Nothing
                                'End If

                                coe = Nothing
                            Else
                                'Acá indica el corte
                                If Not la_prescripcion_temporal((2 + ((puntos_pos - 1) * 4)) + 88) = 0 Then Principal.sembradora.vueltas_metro_modulo((2 + ((puntos_pos - 1) * 4)) + 88) = CInt(la_prescripcion_temporal((2 + ((puntos_pos - 1) * 4)) + 88))
                                Dim coe As String = "0000000"

                                'Compone el mensaje, poniendo en hexa la dirección del cuerpo
                                Dim el_hexad As String = puntos_pos
                                If el_hexad.Length = 1 Then el_hexad = "0" & el_hexad
                                el_hexad = "T000037" & el_hexad
                                Dim mensaje_eje_2 As String = el_hexad & "8A00000000" & coe
                                el_hexad = Nothing
                                'Le pone caracteres de inicio y fin al mensaje
                                If Principal.SerialPort3.IsOpen Then

                                    Principal.SerialPort3.Write(mensaje_eje_2 & vbCr)

                                    'mensaje_can = mensaje_can & vbCr & mensaje_eje_2 & vbCr
                                    Principal.motores.motor_temp((2 + ((puntos_pos - 1) * 4)) + 88) = 0
                                    'Principal.sembradora.semillas_prescriptas_surco(puntos_pos) = ((CInt((1000 / la_prescripcion_temporal(puntos_pos) * 10)) / 10))
                                    'Tiene que calcular las vueltas x metro del eje a la nueva tasa de fertilizacion
                                    Principal.sembradora.sensor_de_giro_habilitado((2 + ((puntos_pos - 1) * 4))) = False
                                    mensaje_eje_2 = Nothing
                                    coe = Nothing
                                    'hasta aca
                                    cantidad_de_mensajes = cantidad_de_mensajes + 1
                                    If cantidad_de_mensajes >= 28 Then
                                        cantidad_de_mensajes = 0
                                        Thread.Sleep(10)
                                    End If
                                End If
                            End If
                            no_corta = Nothing

                        End If
                    Next
                End If
            Catch
            End Try

            Try
                If Principal.corte_automatico_4_activado = True Or Principal.CheckBox106.Checked = True Or (Principal.prescripcion_4_activada And Not IsNothing(prescripcion_4)) Then
                    For puntos_pos = 1 To 8 'listado de actuadores 4 (eje 3)
                        If Principal.motores.motor_de_giro_de_eje_habilitado((3 + ((puntos_pos - 1) * 4))) = True Then
                            encontro((3 + ((puntos_pos - 1) * 4)) + 88) = False
                            Dim no_corta As Boolean = True
                            If Principal.corte_automatico_4_activado = True Then
                                'Chequea el corte
                                If Principal.es_centro(4) = True Then
                                    If IsPointInShape2(((3 + ((puntos_pos - 1) * 4)) + 88), listado_de_puntos(1).Item((3 + ((puntos_pos - 1) * 4)) + 88), fs_corte.Features) = False Or Principal.corte_automatico_4_activado = False Then
                                        no_corta = True
                                    Else
                                        no_corta = False
                                    End If
                                Else
                                    If IsPointInShape3(((3 + ((puntos_pos - 1) * 4)) + 88), listado_de_puntos(0).Item((3 + ((puntos_pos - 1) * 4)) + 88), listado_de_puntos(2).Item((3 + ((puntos_pos - 1) * 4)) + 88), fs_corte.Features) = False Or Principal.corte_automatico_4_activado = False Then
                                        no_corta = True
                                    Else
                                        no_corta = False
                                    End If
                                End If
                            Else
                                no_corta = True
                            End If
                            'Hasta acá chequea el corte

                            If no_corta = True Then
                                Dim coe As String = ""

                                If Not IsNothing(prescripcion_4) Then
                                    IsPointInShape(Principal.prescripcion_4_activada, Principal.corte_automatico_4_activado, ((3 + ((puntos_pos - 1) * 4)) + 88), listado_de_puntos(3).Item((3 + ((puntos_pos - 1) * 4)) + 88), prescripcion_4.Features)
                                End If
                                If encontro(((3 + ((puntos_pos - 1) * 4)) + 88)) = False Then
                                    la_prescripcion_temporal((3 + ((puntos_pos - 1) * 4)) + 88) = Principal.motores.kilos_hectarea(3) ' Prescripción predeterminada por defecto, para la linea 3 de motores
                                End If

                                coe = Hex(CLng((Principal.motores.pre_coeficiente_del_eje_3 * la_prescripcion_temporal((3 + ((puntos_pos - 1) * 4)) + 88)) * Principal.motores.coeficiente_de_curva((3 + ((puntos_pos - 1) * 4)) + 88) * 100000000)).ToString
                                If Not la_prescripcion_temporal((3 + ((puntos_pos - 1) * 4)) + 88) <= 0 Then
                                    Principal.sembradora.vueltas_metro_modulo((3 + ((puntos_pos - 1) * 4))) = (la_prescripcion_temporal((3 + ((puntos_pos - 1) * 4)) + 88)) * vueltas_x_metro(3) / Principal.motores.kilos_hectarea(3)
                                Else
                                    Principal.sembradora.vueltas_metro_modulo((3 + ((puntos_pos - 1) * 4))) = 0
                                End If

                                'Convierte a hexadecimal el coeficiente de los motores
                                'If la_prescripcion_temporal((3 + ((puntos_pos - 1) * 4)) + 88) <> Principal.motores.motor_temp((3 + ((puntos_pos - 1) * 4)) + 88) Then

                                'Rellena los lugares hasta llegar a los 7 digitos hexa
                                If coe.Length < 7 Then
                                    For rellenar = 1 To 7 - coe.Length
                                        coe = "0" & coe
                                    Next
                                End If

                                'Compone el mensaje, poniendo en hexa la dirección del cuerpo
                                'Compone el mensaje, poniendo en hexa la dirección del cuerpo
                                Dim el_hexad As String = puntos_pos
                                If el_hexad.Length = 1 Then el_hexad = "0" & el_hexad
                                el_hexad = "T000038" & el_hexad

                                Dim mensaje_eje_3 As String = ""

                                mensaje_eje_3 = el_hexad & "8A0" & "0000000" & coe

                                el_hexad = Nothing
                                'Le pone caracteres de inicio y fin al mensaje
                                If Principal.SerialPort3.IsOpen Then

                                    Principal.SerialPort3.Write(mensaje_eje_3 & vbCr)

                                    'mensaje_can = mensaje_can & vbCr & mensaje_eje_3 & vbCr
                                    Principal.motores.motor_temp((3 + ((puntos_pos - 1) * 4)) + 88) = la_prescripcion_temporal((3 + ((puntos_pos - 1) * 4)) + 88)
                                    'Principal.sembradora.semillas_prescriptas_surco(puntos_pos) = ((CInt((1000 / la_prescripcion_temporal(puntos_pos) * 10)) / 10))
                                    'Tiene que calcular las vueltas x metro del eje a la nueva tasa de fertilizacion
                                    'Principal.sembradora.vueltas_metro_modulo((3 + ((puntos_pos - 1) * 4))) = (la_prescripcion_temporal((3 + ((puntos_pos - 1) * 4)) + 88)) * vueltas_x_metro(3) / Principal.motores.kilos_hectarea(3)
                                    Principal.sembradora.sensor_de_giro_habilitado((3 + ((puntos_pos - 1) * 4))) = Principal.sembradora.sensor_de_giro_habilitado_temporal((3 + ((puntos_pos - 1) * 4)))
                                    cantidad_de_mensajes = cantidad_de_mensajes + 1
                                    If cantidad_de_mensajes >= 28 Then
                                        cantidad_de_mensajes = 0
                                        Thread.Sleep(10)
                                    End If
                                End If
                                mensaje_eje_3 = Nothing
                                'End If

                                coe = Nothing
                            Else
                                'Acá indica el corte
                                If Not la_prescripcion_temporal((3 + ((puntos_pos - 1) * 4)) + 88) = 0 Then Principal.sembradora.vueltas_metro_modulo((3 + ((puntos_pos - 1) * 4)) + 88) = CInt(la_prescripcion_temporal((3 + ((puntos_pos - 1) * 4)) + 88))
                                Dim coe As String = "0000000"

                                'Compone el mensaje, poniendo en hexa la dirección del cuerpo
                                Dim el_hexad As String = puntos_pos
                                If el_hexad.Length = 1 Then el_hexad = "0" & el_hexad
                                el_hexad = "T000038" & el_hexad
                                Dim mensaje_eje_3 As String = el_hexad & "8A00000000" & coe
                                el_hexad = Nothing
                                'Le pone caracteres de inicio y fin al mensaje
                                'If Principal.SerialPort3.IsOpen And Principal.motores.motor_temp((3 + ((puntos_pos - 1) * 4)) + 88) <> 0 Then

                                Principal.SerialPort3.Write(mensaje_eje_3 & vbCr)

                                'mensaje_can = mensaje_can & vbCr & mensaje_eje_3 & vbCr
                                Principal.motores.motor_temp((3 + ((puntos_pos - 1) * 4)) + 88) = 0
                                'Principal.sembradora.semillas_prescriptas_surco(puntos_pos) = ((CInt((1000 / la_prescripcion_temporal(puntos_pos) * 10)) / 10))
                                'Tiene que calcular las vueltas x metro del eje a la nueva tasa de fertilizacion
                                Principal.sembradora.sensor_de_giro_habilitado((3 + ((puntos_pos - 1) * 4))) = False
                                mensaje_eje_3 = Nothing
                                coe = Nothing
                                'hasta aca
                                'End If
                                cantidad_de_mensajes = cantidad_de_mensajes + 1
                                If cantidad_de_mensajes >= 28 Then
                                    cantidad_de_mensajes = 0
                                    Thread.Sleep(10)
                                End If
                            End If
                            no_corta = Nothing

                        End If
                    Next
                End If
            Catch
            End Try

            Try
                If Principal.corte_automatico_5_activado = True Or Principal.CheckBox106.Checked = True Or (Principal.prescripcion_5_activada And Not IsNothing(prescripcion_5)) Then
                    For puntos_pos = 1 To 8 'listado de actuadores 5 (eje 4)
                        If Principal.motores.motor_de_giro_de_eje_habilitado((4 + ((puntos_pos - 1) * 4))) = True Then
                            encontro((4 + ((puntos_pos - 1) * 4)) + 88) = False
                            Dim no_corta As Boolean = True
                            If Principal.corte_automatico_5_activado = True Then
                                'Chequea el corte
                                If Principal.es_centro(5) = True Then
                                    If IsPointInShape2(((4 + ((puntos_pos - 1) * 4)) + 88), listado_de_puntos(1).Item((4 + ((puntos_pos - 1) * 4)) + 88), fs_corte.Features) = False Or Principal.corte_automatico_5_activado = False Then
                                        no_corta = True
                                    Else
                                        no_corta = False
                                    End If
                                Else
                                    If IsPointInShape3(((4 + ((puntos_pos - 1) * 4)) + 88), listado_de_puntos(0).Item((4 + ((puntos_pos - 1) * 4)) + 88), listado_de_puntos(2).Item((4 + ((puntos_pos - 1) * 4)) + 88), fs_corte.Features) = False Or Principal.corte_automatico_5_activado = False Then
                                        no_corta = True
                                    Else
                                        no_corta = False
                                    End If
                                End If
                            Else
                                no_corta = True
                            End If
                            'Hasta acá chequea el corte

                            If no_corta = True Then
                                Dim coe As String = ""

                                If Not IsNothing(prescripcion_5) Then
                                    IsPointInShape(Principal.prescripcion_5_activada, Principal.corte_automatico_5_activado, ((4 + ((puntos_pos - 1) * 4)) + 88), listado_de_puntos(4).Item((4 + ((puntos_pos - 1) * 4)) + 88), prescripcion_5.Features)
                                End If
                                If encontro(((4 + ((puntos_pos - 1) * 4)) + 88)) = False Then
                                    la_prescripcion_temporal((4 + ((puntos_pos - 1) * 4)) + 88) = Principal.motores.kilos_hectarea(4) ' Prescripción predeterminada por defecto, para la linea 4 de motores
                                End If

                                coe = Hex(CLng((Principal.motores.pre_coeficiente_del_eje_4 * la_prescripcion_temporal((4 + ((puntos_pos - 1) * 4)) + 88)) * Principal.motores.coeficiente_de_curva((4 + ((puntos_pos - 1) * 4)) + 88) * 100000000)).ToString
                                If Not la_prescripcion_temporal((4 + ((puntos_pos - 1) * 4)) + 88) <= 0 Then
                                    Principal.sembradora.vueltas_metro_modulo((4 + ((puntos_pos - 1) * 4))) = (la_prescripcion_temporal((4 + ((puntos_pos - 1) * 4)) + 88)) * vueltas_x_metro(4) / Principal.motores.kilos_hectarea(4)
                                Else
                                    Principal.sembradora.vueltas_metro_modulo((4 + ((puntos_pos - 1) * 4))) = 0
                                End If


                                'Convierte a hexadecimal el coeficiente de los motores
                                'If la_prescripcion_temporal((4 + ((puntos_pos - 1) * 4)) + 88) <> Principal.motores.motor_temp((4 + ((puntos_pos - 1) * 4)) + 88) Then

                                'Rellena los lugares hasta llegar a los 7 digitos hexa
                                If coe.Length < 7 Then
                                    For rellenar = 1 To 7 - coe.Length
                                        coe = "0" & coe
                                    Next
                                End If

                                'Compone el mensaje, poniendo en hexa la dirección del cuerpo
                                'Compone el mensaje, poniendo en hexa la dirección del cuerpo
                                Dim el_hexad As String = puntos_pos
                                If el_hexad.Length = 1 Then el_hexad = "0" & el_hexad
                                el_hexad = "T000039" & el_hexad
                                'Acá va la posicion del cuerpo respecto del encoder

                                Dim mensaje_eje_4 As String = ""

                                mensaje_eje_4 = el_hexad & "8A0" & "0000000" & coe

                                el_hexad = Nothing
                                'Le pone caracteres de inicio y fin al mensaje
                                If Principal.SerialPort3.IsOpen Then

                                    Principal.SerialPort3.Write(mensaje_eje_4 & vbCr)

                                    'mensaje_can = mensaje_can & vbCr & mensaje_eje_4 & vbCr
                                    Principal.motores.motor_temp((4 + ((puntos_pos - 1) * 4)) + 88) = la_prescripcion_temporal((4 + ((puntos_pos - 1) * 4)) + 88)
                                    'Principal.sembradora.semillas_prescriptas_surco(puntos_pos) = ((CInt((1000 / la_prescripcion_temporal(puntos_pos) * 10)) / 10))
                                    'Tiene que calcular las vueltas x metro del eje a la nueva tasa de fertilizacion
                                    'Principal.sembradora.vueltas_metro_modulo((4 + ((puntos_pos - 1) * 4))) = (la_prescripcion_temporal((4 + ((puntos_pos - 1) * 4)) + 88)) * vueltas_x_metro(4) / Principal.motores.kilos_hectarea(4)
                                    Principal.sembradora.sensor_de_giro_habilitado((4 + ((puntos_pos - 1) * 4))) = Principal.sembradora.sensor_de_giro_habilitado_temporal((4 + ((puntos_pos - 1) * 4)))

                                    cantidad_de_mensajes = cantidad_de_mensajes + 1
                                    If cantidad_de_mensajes >= 28 Then
                                        cantidad_de_mensajes = 0
                                        Thread.Sleep(10)
                                    End If
                                End If
                                mensaje_eje_4 = Nothing
                                'End If

                                coe = Nothing
                            Else
                                'Acá indica el corte
                                If Not la_prescripcion_temporal((4 + ((puntos_pos - 1) * 4)) + 88) = 0 Then Principal.sembradora.vueltas_metro_modulo((4 + ((puntos_pos - 1) * 4)) + 88) = CInt(la_prescripcion_temporal((4 + ((puntos_pos - 1) * 4)) + 88))
                                Dim coe As String = "0000000"

                                'Compone el mensaje, poniendo en hexa la dirección del cuerpo
                                Dim el_hexad As String = puntos_pos
                                If el_hexad.Length = 1 Then el_hexad = "0" & el_hexad
                                el_hexad = "T000039" & el_hexad
                                Dim mensaje_eje_4 As String = el_hexad & "8A00000000" & coe
                                el_hexad = Nothing
                                'Le pone caracteres de inicio y fin al mensaje
                                If Principal.SerialPort3.IsOpen Then
                                    'If Principal.SerialPort3.IsOpen And Principal.motores.motor_temp((4 + ((puntos_pos - 1) * 4)) + 88) <> 0 Then

                                    Principal.SerialPort3.Write(mensaje_eje_4 & vbCr)

                                    'mensaje_can = mensaje_can & vbCr & mensaje_eje_4 & vbCr
                                    Principal.motores.motor_temp((4 + ((puntos_pos - 1) * 4)) + 88) = 0
                                    'Principal.sembradora.semillas_prescriptas_surco(puntos_pos) = ((CInt((1000 / la_prescripcion_temporal(puntos_pos) * 10)) / 10))
                                    'Tiene que calcular las vueltas x metro del eje a la nueva tasa de fertilizacion
                                    Principal.sembradora.sensor_de_giro_habilitado((4 + ((puntos_pos - 1) * 4))) = False
                                    mensaje_eje_4 = Nothing
                                    coe = Nothing
                                    'hasta aca

                                    cantidad_de_mensajes = cantidad_de_mensajes + 1
                                    If cantidad_de_mensajes >= 28 Then
                                        cantidad_de_mensajes = 0
                                        Thread.Sleep(10)
                                    End If
                                End If
                            End If
                            no_corta = Nothing

                        End If
                    Next

                    'If Principal.SerialPort3.IsOpen Then
                    'Thread.Sleep(10)

                    'Principal.SerialPort3.Write(vbCr)
                    'Principal.SerialPort3.Write(vbCr)
                    'Principal.SerialPort3.Write(vbCr)
                    'End If
                End If
            Catch
            End Try
                la_prescripcion = la_prescripcion_temporal
                For h = 1 To 121
                    la_prescripcion_temporal.Item(h) = 0
                Next
                'buffer_corte.Clear()

                fs_corte.Features.Clear()
                'vertices.Clear()
                fs_corte = Nothing
                'fs_corte.Dispose()
                'Principal.ciclo2 = (Now - desde).TotalMilliseconds
                desde = Nothing
        Catch ex As Exception
            Dim fhfh As String = ex.Message
            fhfh = Nothing
        End Try

        Try
            ' GC.Collect()
            ClearMemory()
        Catch
        End Try
    End Sub

    Private Sub carga_mapa(nombre As String, numero As Byte)
        'Acá debe cargar el mapa en formato Shape, en las listas

        Try

            If (nombre.Length = 0) OrElse (Not File.Exists(nombre)) Then
                MessageBox.Show("No existe el archivo de prescripción")
                Exit Sub
            End If

            'Dim principal.el_nombre As String = ""
            'If Not IsNothing(Principal.SQL_almacenamiento_grande.ConnectionString) Then
            'If Principal.SQL_almacenamiento_grande.ConnectionString.ToString() <> "" Then
            'principal.el_nombre = Principal.SQL_almacenamiento_grande.ConnectionString.ToString()
            'End If
            'End If
            'If principal.el_nombre <> "" Then
            'principal.el_nombre = principal.el_nombre.Substring(30, (Principal.SQL_almacenamiento_grande.ConnectionString.ToString.Length - 43))
            'End If


            '-------------------------------------------------------------------------

            If numero = 1 Then

                Try
                    prescripcion_1 = DotSpatial.Data.PolygonShapefile.Open(nombre)
                    'Convierte la prescripción a triangulos y los guarda en una lista
                Catch ex As Exception
                    Dim hgf As String = ex.Message
                    hgf = Nothing
                End Try

                Dim lasx As metodo_inverso
                Dim lasy As metodo_inverso
                Dim xgpss As Double
                Dim ygpss As Double
                Dim lista_de_rates As New List(Of Double)
                For Each Feature In prescripcion_1.Features
                    lista_de_rates.Add(Feature.DataRow("RATE"))
                Next
                lista_de_rates.Sort()
                For Each Feature In prescripcion_1.Features
                    Dim numero_valor_color As Byte
                    For control = 0 To prescripcion_1.Features.Count - 1
                        If lista_de_rates(control) = Feature.DataRow("RATE") Then
                            numero_valor_color = control
                        End If
                    Next
                    Try
                        If Feature.NumGeometries > 0 Then
                            For geometrias_ciclo = 0 To Feature.NumGeometries - 1
                                Dim la_mesh As New Mesh, el_poligono As New TriangleNet.Geometry.InputGeometry
                                Try
                                    For coordenandas_del_poligono = 0 To Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Count - 1
                                        lasx = Principal.utiles.inverseVincenty(Principal.ygpsinicial, Principal.xgpsinicial, Principal.ygpsinicial, Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Item(coordenandas_del_poligono).X)
                                        If Principal.xgpsinicial < Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Item(coordenandas_del_poligono).X Then
                                            xgpss = lasx.distancia
                                        Else
                                            xgpss = -lasx.distancia
                                        End If

                                        lasy = Principal.utiles.inverseVincenty(Principal.ygpsinicial, Principal.xgpsinicial, Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Item(coordenandas_del_poligono).Y, Principal.xgpsinicial)
                                        If Principal.ygpsinicial < Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Item(coordenandas_del_poligono).Y Then
                                            ygpss = lasy.distancia
                                        Else
                                            ygpss = -lasy.distancia
                                        End If

                                        el_poligono.AddPoint(xgpss, ygpss)
                                        If el_poligono.Points.Count >= 3 Then
                                            la_mesh.Triangulate(el_poligono)
                                        End If
                                    Next
                                Catch ex As Exception
                                    Dim jhjh As String = ex.Message
                                    jhjh = Nothing
                                End Try

                                If el_poligono.Points.Count >= 3 Then
                                    la_mesh.Triangulate(el_poligono)
                                End If
                                If la_mesh.Triangles.Count > 0 Then

                                    For los_triangulos = 0 To la_mesh.Triangles.Count - 1
                                        Dim el_punto_triangulos As New Triangulos
                                        el_punto_triangulos.color = numero_valor_color + 6
                                        'End If
                                        If el_punto_triangulos.color > 25 Then el_punto_triangulos.color = 25
                                        el_punto_triangulos.x_1 = la_mesh.Triangles(los_triangulos).GetVertex(0).X
                                        el_punto_triangulos.y_1 = la_mesh.Triangles(los_triangulos).GetVertex(0).Y
                                        el_punto_triangulos.x_2 = la_mesh.Triangles(los_triangulos).GetVertex(1).X
                                        el_punto_triangulos.y_2 = la_mesh.Triangles(los_triangulos).GetVertex(1).Y
                                        el_punto_triangulos.x_3 = la_mesh.Triangles(los_triangulos).GetVertex(2).X
                                        el_punto_triangulos.y_3 = la_mesh.Triangles(los_triangulos).GetVertex(2).Y
                                        Principal.matriz_visualizable_prescripcion_1.Add(el_punto_triangulos)
                                        el_punto_triangulos = Nothing
                                    Next

                                End If


                                la_mesh = Nothing
                                el_poligono = Nothing
                            Next
                        End If
                    Catch ex As Exception
                        Dim fghj As String = ex.Message
                        fghj = Nothing
                    End Try
                    'numero_valor_color = Nothing
                    'End If
                Next

                lasx = Nothing
                lasy = Nothing
                xgpss = Nothing
                ygpss = Nothing
                lista_de_rates.Clear()
                lista_de_rates = Nothing
                ClearMemory()
                'Hasta acá
            End If

            '-------------------------------------------------------------------------





            'version vieja
            GoTo vieja_no
            If numero = 1 Then
                ''If Principal.el_nombre <> "" Then
                ''If Not Directory.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\") Then Directory.CreateDirectory(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\")
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.dbf") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.dbf")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".dbf") And (nombre.Substring(0, nombre.Length - 4) & ".dbf" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.dbf") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.dbf", True)
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.prj") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.prj")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".prj") And (nombre.Substring(0, nombre.Length - 4) & ".prj" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.prj") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.prj", True)
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbn") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbn")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".sbn") And (nombre.Substring(0, nombre.Length - 4) & ".sbn" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbn") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbn", True)
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbx") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbx")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".dbf") And (nombre.Substring(0, nombre.Length - 4) & ".sbx" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbx") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbx", True)
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shp") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shp")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".shp") And (nombre.Substring(0, nombre.Length - 4) & ".shp" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shp") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shp", True)
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shx") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shx")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".shx") And (nombre.Substring(0, nombre.Length - 4) & ".shx" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shx") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shx", True)
                ''End If
                Try
                    prescripcion_1 = DotSpatial.Data.PolygonShapefile.Open(nombre)
                    'Convierte la prescripción a triangulos y los guarda en una lista
                Catch ex As Exception
                    Dim hgf As String = ex.Message
                    hgf = Nothing
                End Try

                Dim lasx As metodo_inverso
                Dim lasy As metodo_inverso
                Dim xgpss As Double
                Dim ygpss As Double
                Dim lista_de_rates As New List(Of Double)
                For Each Feature In prescripcion_1.Features
                    lista_de_rates.Add(Feature.DataRow("RATE"))
                Next
                lista_de_rates.Sort()
                'Dim lasf As Integer = prescripcion_1.Features.Count
                For Each Feature In prescripcion_1.Features
                    'lasf = lasf - 1
                    'If lasf = 12 Then

                    Dim numero_valor_color As Byte

                    For control = 0 To prescripcion_1.Features.Count - 1
                        If lista_de_rates(control) = Feature.DataRow("RATE") Then
                            numero_valor_color = control
                        End If
                    Next
                    Dim dfdfd As Integer = Feature.NumGeometries
                    'Dim lageometria As Integer = 0
                    'fdfd = Nothing
                    Try
                        If Feature.NumGeometries > 0 Then
                            For geometrias_ciclo = 0 To Feature.NumGeometries - 1
                                'For Each (PartRange part in Shape.parts)
                                Principal.Delaunay_F.MaxVertices = 10000 'Set these as applicable
                                Principal.Delaunay_F.MaxTriangles = Principal.Delaunay_F.MaxVertices * 3
                                ReDim Principal.Delaunay_F.Vertex(Principal.Delaunay_F.MaxVertices + 2)  'Our points, the extra 2 are for the 3 points of the supertriangle
                                Principal.Delaunay_F.VertexCount = 0
                                ReDim Principal.Delaunay_F.Triangle(Principal.Delaunay_F.MaxTriangles - 1) 'Our Created Triangles, -1 because it is zero based
                                Principal.Delaunay_F.TriangleCount = 0
                                ReDim Principal.Delaunay_F.Edges(1, 0)
                                Dim la_mesh As New Mesh, el_poligono As New TriangleNet.Geometry.InputGeometry
                                Try
                                    Dim dfdjj As Integer = Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Count
                                    For coordenandas_del_poligono = 0 To Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Count - 1
                                        lasx = Principal.utiles.inverseVincenty(Principal.ygpsinicial, Principal.xgpsinicial, Principal.ygpsinicial, Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Item(coordenandas_del_poligono).X)
                                        If Principal.xgpsinicial < Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Item(coordenandas_del_poligono).X Then
                                            xgpss = lasx.distancia
                                        Else
                                            xgpss = -lasx.distancia
                                        End If

                                        lasy = Principal.utiles.inverseVincenty(Principal.ygpsinicial, Principal.xgpsinicial, Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Item(coordenandas_del_poligono).Y, Principal.xgpsinicial)
                                        If Principal.ygpsinicial < Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Item(coordenandas_del_poligono).Y Then
                                            ygpss = lasy.distancia
                                        Else
                                            ygpss = -lasy.distancia
                                        End If
                                        'agrega la coordenada a delanuy
                                        'Dim FoundDup As Boolean = False
                                        'For i = 0 To Principal.Delaunay_F.VertexCount - 1
                                        'If Principal.Delaunay_F.Vertex(i).x = xgpss And Principal.Delaunay_F.Vertex(i).y = ygpss Then
                                        'FoundDup = True
                                        'End If
                                        'Next

                                        'If Not FoundDup Then
                                        GoTo nono
                                        Principal.Delaunay_F.AddVertex(CSng(xgpss), CSng(ygpss), 0)

                                        Dim dftr As Integer = Principal.Delaunay_F.VertexCount
                                        If Principal.Delaunay_F.VertexCount >= 3 Then
                                            Principal.Delaunay_F.CalculateTriangles()
                                            If Principal.Delaunay_F.TriangleCount > 0 Then
                                                For los_triangulos = 0 To Principal.Delaunay_F.TriangleCount - 1
                                                    Dim el_punto_triangulos As New Triangulos
                                                    'Dim f As String = Feature.GetBasicGeometryN(geometrias_ciclo).GeometryType.ToString
                                                    'If Feature.GetBasicGeometryN(geometrias_ciclo).GeometryType = GeometryType.Polygon Then
                                                    el_punto_triangulos.color = numero_valor_color + 6
                                                    'End If
                                                    If el_punto_triangulos.color > 25 Then el_punto_triangulos.color = 25
                                                    el_punto_triangulos.x_1 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv0).x
                                                    el_punto_triangulos.y_1 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv0).y
                                                    el_punto_triangulos.x_2 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv1).x
                                                    el_punto_triangulos.y_2 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv1).y
                                                    el_punto_triangulos.x_3 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv2).x
                                                    el_punto_triangulos.y_3 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv2).y
                                                    Principal.matriz_visualizable_prescripcion_1.Add(el_punto_triangulos)
                                                    el_punto_triangulos = Nothing
                                                    'Hasta aca la carga de los triangulos en la lista
                                                Next
                                            End If
                                        End If
nono:
                                        ' End If

                                        'Principal.Delaunay_F.CalculateTriangles()

                                        el_poligono.AddPoint(xgpss, ygpss)
                                        'GoTo nono1

nono1:
                                        'hasta aca
                                    Next
                                Catch ex As Exception
                                    Dim jhjh As String = ex.Message
                                    jhjh = Nothing
                                End Try
                                'If Principal.Delaunay_F.VertexCount > 0 Then
                                'Principal.Delaunay_F.AddVertex(Principal.Delaunay_F.Vertex(0).x, Principal.Delaunay_F.Vertex(0).y, 0)
                                'End If
                                'calcula triangulos
                                'GoTo alla
                                If Principal.Delaunay_F.VertexCount > 1 Then
                                    'Principal.Delaunay_F.CalculateTriangles()
                                End If
                                'Carga todos los triangulos en la lista
                                'Dim hhh As Integer = Principal.Delaunay_F.TriangleCount

                                Dim asdfg As Integer = Principal.Delaunay_F.TriangleCount
                                If el_poligono.Points.Count >= 3 Then
                                    la_mesh.Triangulate(el_poligono)
                                End If
                                If la_mesh.Triangles.Count > 0 Then

                                    For los_triangulos = 0 To la_mesh.Triangles.Count - 1
                                        Dim el_punto_triangulos As New Triangulos
                                        el_punto_triangulos.color = numero_valor_color + 6
                                        'End If
                                        If el_punto_triangulos.color > 25 Then el_punto_triangulos.color = 25
                                        el_punto_triangulos.x_1 = la_mesh.Triangles(los_triangulos).GetVertex(0).X
                                        el_punto_triangulos.y_1 = la_mesh.Triangles(los_triangulos).GetVertex(0).Y
                                        el_punto_triangulos.x_2 = la_mesh.Triangles(los_triangulos).GetVertex(1).X
                                        el_punto_triangulos.y_2 = la_mesh.Triangles(los_triangulos).GetVertex(1).Y
                                        el_punto_triangulos.x_3 = la_mesh.Triangles(los_triangulos).GetVertex(2).X
                                        el_punto_triangulos.y_3 = la_mesh.Triangles(los_triangulos).GetVertex(2).Y
                                        Principal.matriz_visualizable_prescripcion_1.Add(el_punto_triangulos)
                                        el_punto_triangulos = Nothing
                                    Next

                                End If

                                GoTo yh
                                If Principal.Delaunay_F.TriangleCount > 0 Then
                                    For los_triangulos = 0 To Principal.Delaunay_F.TriangleCount
                                        Dim el_punto_triangulos As New Triangulos
                                        'Dim f As String = Feature.GetBasicGeometryN(geometrias_ciclo).GeometryType.ToString
                                        'If Feature.GetBasicGeometryN(geometrias_ciclo).GeometryType = GeometryType.Polygon Then
                                        el_punto_triangulos.color = numero_valor_color + 6
                                        'End If
                                        If el_punto_triangulos.color > 25 Then el_punto_triangulos.color = 25
                                        el_punto_triangulos.x_1 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv0).x
                                        el_punto_triangulos.y_1 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv0).y
                                        el_punto_triangulos.x_2 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv1).x
                                        el_punto_triangulos.y_2 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv1).y
                                        el_punto_triangulos.x_3 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv2).x
                                        el_punto_triangulos.y_3 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv2).y
                                        Principal.matriz_visualizable_prescripcion_1.Add(el_punto_triangulos)
                                        el_punto_triangulos = Nothing
                                        'Hasta aca la carga de los triangulos en la lista
                                    Next
                                End If
yh:
                                'numero_valor_color = Nothing
                                la_mesh = Nothing
                                el_poligono = Nothing
                                Principal.Delaunay_F.EmptyVertexList()
                                Principal.Delaunay_F.TriangleCount = 0
                                Principal.Delaunay_F.VertexCount = 0
                                ReDim Principal.Delaunay_F.Vertex(0)
                                ReDim Principal.Delaunay_F.Triangle(0)
                                ReDim Principal.Delaunay_F.Edges(1, 0)
                                Principal.Delaunay_F.TriangleCount = 0
                                Principal.Delaunay_F.MaxVertices = 0 'Set these as applicable
                                Principal.Delaunay_F.MaxTriangles = 0
alla:
                            Next
                        End If
                    Catch ex As Exception
                        Dim fghj As String = ex.Message
                        fghj = Nothing
                    End Try
                    'numero_valor_color = Nothing
                    'End If
                Next

                lasx = Nothing
                lasy = Nothing
                xgpss = Nothing
                ygpss = Nothing
                lista_de_rates.Clear()
                lista_de_rates = Nothing
                ClearMemory()
                'Hasta acá
            End If
vieja_no:
            ''''' hasta aca version vieja
            GoTo nueva_no
            If numero = 1 Then
                ''If Principal.el_nombre <> "" Then
                ''If Not Directory.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\") Then Directory.CreateDirectory(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\")
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.dbf") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.dbf")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".dbf") And (nombre.Substring(0, nombre.Length - 4) & ".dbf" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.dbf") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.dbf", True)
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.prj") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.prj")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".prj") And (nombre.Substring(0, nombre.Length - 4) & ".prj" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.prj") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.prj", True)
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbn") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbn")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".sbn") And (nombre.Substring(0, nombre.Length - 4) & ".sbn" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbn") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbn", True)
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbx") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbx")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".dbf") And (nombre.Substring(0, nombre.Length - 4) & ".sbx" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbx") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbx", True)
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shp") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shp")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".shp") And (nombre.Substring(0, nombre.Length - 4) & ".shp" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shp") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shp", True)
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shx") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shx")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".shx") And (nombre.Substring(0, nombre.Length - 4) & ".shx" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shx") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shx", True)
                ''End If
                prescripcion_1 = DotSpatial.Data.PolygonShapefile.Open(nombre)
                'Convierte la prescripción a triangulos y los guarda en una lista
                Dim lasx As metodo_inverso
                Dim lasy As metodo_inverso
                Dim xgpss As Double
                Dim ygpss As Double
                Dim lista_de_rates As New List(Of Double)
                For Each Feature In prescripcion_1.Features
                    lista_de_rates.Add(Feature.DataRow("RATE"))
                Next
                lista_de_rates.Sort()
                For Each Feature In prescripcion_1.Features


                    Dim numero_valor_color As Byte

                    For control = 0 To prescripcion_1.Features.Count - 1
                        If lista_de_rates(control) = Feature.DataRow("RATE") Then
                            numero_valor_color = control
                        End If
                    Next
                    'Dim dfdfd As Integer = Feature.NumGeometries
                    'Dim lageometria As Integer = 0
                    'fdfd = Nothing
                    Try
                        If Feature.NumGeometries > 0 Then
                            For geometrias_ciclo = 0 To Feature.NumGeometries - 1
                                'For Each (PartRange part in Shape.parts)
                                Principal.Delaunay_F.MaxVertices = 10000 'Set these as applicable
                                Principal.Delaunay_F.MaxTriangles = Principal.Delaunay_F.MaxVertices * 3
                                ReDim Principal.Delaunay_F.Vertex(Principal.Delaunay_F.MaxVertices + 2)  'Our points, the extra 2 are for the 3 points of the supertriangle
                                Principal.Delaunay_F.VertexCount = -1
                                ReDim Principal.Delaunay_F.Triangle(Principal.Delaunay_F.MaxTriangles - 1) 'Our Created Triangles, -1 because it is zero based
                                Principal.Delaunay_F.TriangleCount = -1
                                ReDim Principal.Delaunay_F.Edges(1, -1)
                                Try
                                    'Dim dfdjj As Integer = Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Count
                                    For coordenandas_del_poligono = 0 To Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Count - 1
                                        lasx = Principal.utiles.inverseVincenty(Principal.ygpsinicial, Principal.xgpsinicial, Principal.ygpsinicial, Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Item(coordenandas_del_poligono).X)
                                        If Principal.xgpsinicial < Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Item(coordenandas_del_poligono).X Then
                                            xgpss = lasx.distancia
                                        Else
                                            xgpss = -lasx.distancia
                                        End If

                                        lasy = Principal.utiles.inverseVincenty(Principal.ygpsinicial, Principal.xgpsinicial, Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Item(coordenandas_del_poligono).Y, Principal.xgpsinicial)
                                        If Principal.ygpsinicial < Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Item(coordenandas_del_poligono).Y Then
                                            ygpss = lasy.distancia
                                        Else
                                            ygpss = -lasy.distancia
                                        End If
                                        'agrega la coordenada a delanuy
                                        Dim FoundDup As Boolean = False
                                        For i = 0 To Principal.Delaunay_F.VertexCount - 1
                                            If Principal.Delaunay_F.Vertex(i).x = xgpss And Principal.Delaunay_F.Vertex(i).y = ygpss Then
                                                FoundDup = True
                                            End If
                                        Next

                                        If Not FoundDup Then
                                            Principal.Delaunay_F.AddVertex(CSng(xgpss), CSng(ygpss), 0)
                                            'Dim dftr As Integer = Principal.Delaunay_F.VertexCount
                                            If Principal.Delaunay_F.VertexCount > 1 Then
                                                Principal.Delaunay_F.CalculateTriangles()
                                            End If
                                        End If


                                        'hasta aca
                                    Next
                                Catch ex As Exception
                                    'Dim jhjh As String = ex.Message
                                    'jhjh = Nothing
                                End Try
                                'If Principal.Delaunay_F.VertexCount > 0 Then
                                'Principal.Delaunay_F.AddVertex(Principal.Delaunay_F.Vertex(0).x, Principal.Delaunay_F.Vertex(0).y, 0)
                                'End If
                                'calcula triangulos
                                If Principal.Delaunay_F.VertexCount > 1 Then
                                    Principal.Delaunay_F.CalculateTriangles()
                                End If
                                'Carga todos los triangulos en la lista
                                'Dim hhh As Integer = Principal.Delaunay_F.TriangleCount
                                If Principal.Delaunay_F.TriangleCount > 0 Then
                                    For los_triangulos = 0 To Principal.Delaunay_F.TriangleCount
                                        Dim el_punto_triangulos As New Triangulos
                                        'Dim f As String = Feature.GetBasicGeometryN(geometrias_ciclo).GeometryType.ToString
                                        'If Feature.GetBasicGeometryN(geometrias_ciclo).GeometryType = GeometryType.Polygon Then
                                        el_punto_triangulos.color = numero_valor_color + 6
                                        'End If
                                        If el_punto_triangulos.color > 25 Then el_punto_triangulos.color = 25
                                        el_punto_triangulos.x_1 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv0).x
                                        el_punto_triangulos.y_1 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv0).y
                                        el_punto_triangulos.x_2 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv1).x
                                        el_punto_triangulos.y_2 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv1).y
                                        el_punto_triangulos.x_3 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv2).x
                                        el_punto_triangulos.y_3 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv2).y
                                        Principal.matriz_visualizable_prescripcion_1.Add(el_punto_triangulos)
                                        el_punto_triangulos = Nothing
                                        'Hasta aca la carga de los triangulos en la lista
                                    Next
                                End If
                                'numero_valor_color = Nothing
                                Principal.Delaunay_F.EmptyVertexList()
                                Principal.Delaunay_F.TriangleCount = -1
                                Principal.Delaunay_F.VertexCount = -1
                                ReDim Principal.Delaunay_F.Vertex(-1)
                                ReDim Principal.Delaunay_F.Triangle(-1)
                                ReDim Principal.Delaunay_F.Edges(1, -1)
                                Principal.Delaunay_F.TriangleCount = -1
                                Principal.Delaunay_F.MaxVertices = -1 'Set these as applicable
                                Principal.Delaunay_F.MaxTriangles = -1
                            Next
                        End If
                    Catch
                    End Try
                    'numero_valor_color = Nothing
                Next

                lasx = Nothing
                lasy = Nothing
                xgpss = Nothing
                ygpss = Nothing
                lista_de_rates.Clear()
                lista_de_rates = Nothing
                ClearMemory()
                'Hasta acá
            End If

nueva_no:


            If numero = 2 Then
                ''If Principal.el_nombre <> "" Then
                ''If Not Directory.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\") Then Directory.CreateDirectory(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\")
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.dbf") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.dbf")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".dbf") And (nombre.Substring(0, nombre.Length - 4) & ".dbf" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.dbf") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.dbf", True)
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.prj") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.prj")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".prj") And (nombre.Substring(0, nombre.Length - 4) & ".prj" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.prj") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.prj", True)
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbn") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbn")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".sbn") And (nombre.Substring(0, nombre.Length - 4) & ".sbn" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbn") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbn", True)
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbx") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbx")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".dbf") And (nombre.Substring(0, nombre.Length - 4) & ".sbx" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbx") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbx", True)
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shp") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shp")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".shp") And (nombre.Substring(0, nombre.Length - 4) & ".shp" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shp") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shp", True)
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shx") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shx")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".shx") And (nombre.Substring(0, nombre.Length - 4) & ".shx" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shx") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shx", True)
                ''End If
                prescripcion_2 = DotSpatial.Data.PolygonShapefile.Open(nombre)
                'Convierte la prescripción a triangulos y los guarda en una lista
                Dim lasx As metodo_inverso
                Dim lasy As metodo_inverso
                Dim xgpss As Double
                Dim ygpss As Double
                Dim lista_de_rates As New List(Of Double)
                For Each Feature In prescripcion_2.Features
                    lista_de_rates.Add(Feature.DataRow("RATE"))
                Next
                lista_de_rates.Sort()
                For Each Feature In prescripcion_2.Features


                    Dim numero_valor_color As Byte

                    For control = 0 To prescripcion_2.Features.Count - 1
                        If lista_de_rates(control) = Feature.DataRow("RATE") Then
                            numero_valor_color = control
                        End If
                    Next
                    'Dim dfdfd As Integer = Feature.NumGeometries
                    'Dim lageometria As Integer = 0
                    'fdfd = Nothing
                    Try
                        If Feature.NumGeometries > 0 Then
                            For geometrias_ciclo = 0 To Feature.NumGeometries - 1
                                'For Each (PartRange part in Shape.parts)
                                Principal.Delaunay_F.MaxVertices = 10000 'Set these as applicable
                                Principal.Delaunay_F.MaxTriangles = Principal.Delaunay_F.MaxVertices * 3
                                ReDim Principal.Delaunay_F.Vertex(Principal.Delaunay_F.MaxVertices + 2)  'Our points, the extra 2 are for the 3 points of the supertriangle
                                Principal.Delaunay_F.VertexCount = -1
                                ReDim Principal.Delaunay_F.Triangle(Principal.Delaunay_F.MaxTriangles - 1) 'Our Created Triangles, -1 because it is zero based
                                Principal.Delaunay_F.TriangleCount = -1
                                ReDim Principal.Delaunay_F.Edges(1, -1)
                                Try
                                    'Dim dfdjj As Integer = Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Count
                                    For coordenandas_del_poligono = 0 To Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Count - 1
                                        lasx = Principal.utiles.inverseVincenty(Principal.ygpsinicial, Principal.xgpsinicial, Principal.ygpsinicial, Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Item(coordenandas_del_poligono).X)
                                        If Principal.xgpsinicial < Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Item(coordenandas_del_poligono).X Then
                                            xgpss = lasx.distancia
                                        Else
                                            xgpss = -lasx.distancia
                                        End If

                                        lasy = Principal.utiles.inverseVincenty(Principal.ygpsinicial, Principal.xgpsinicial, Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Item(coordenandas_del_poligono).Y, Principal.xgpsinicial)
                                        If Principal.ygpsinicial < Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Item(coordenandas_del_poligono).Y Then
                                            ygpss = lasy.distancia
                                        Else
                                            ygpss = -lasy.distancia
                                        End If
                                        'agrega la coordenada a delanuy
                                        Dim FoundDup As Boolean = False
                                        For i = 0 To Principal.Delaunay_F.VertexCount - 1
                                            If Principal.Delaunay_F.Vertex(i).x = xgpss And Principal.Delaunay_F.Vertex(i).y = ygpss Then
                                                FoundDup = True
                                            End If
                                        Next

                                        If Not FoundDup Then
                                            Principal.Delaunay_F.AddVertex(CSng(xgpss), CSng(ygpss), 0)
                                            'Dim dftr As Integer = Principal.Delaunay_F.VertexCount
                                            If Principal.Delaunay_F.VertexCount > 1 Then
                                                Principal.Delaunay_F.CalculateTriangles()
                                            End If
                                        End If


                                        'hasta aca
                                    Next
                                Catch ex As Exception
                                    'Dim jhjh As String = ex.Message
                                    'jhjh = Nothing
                                End Try
                                'If Principal.Delaunay_F.VertexCount > 0 Then
                                'Principal.Delaunay_F.AddVertex(Principal.Delaunay_F.Vertex(0).x, Principal.Delaunay_F.Vertex(0).y, 0)
                                'End If
                                'calcula triangulos
                                If Principal.Delaunay_F.VertexCount > 1 Then
                                    Principal.Delaunay_F.CalculateTriangles()
                                End If
                                'Carga todos los triangulos en la lista
                                'Dim hhh As Integer = Principal.Delaunay_F.TriangleCount
                                If Principal.Delaunay_F.TriangleCount > 0 Then
                                    For los_triangulos = 0 To Principal.Delaunay_F.TriangleCount
                                        Dim el_punto_triangulos As New Triangulos
                                        'Dim f As String = Feature.GetBasicGeometryN(geometrias_ciclo).GeometryType.ToString
                                        'If Feature.GetBasicGeometryN(geometrias_ciclo).GeometryType = GeometryType.Polygon Then
                                        el_punto_triangulos.color = numero_valor_color + 6
                                        'End If
                                        If el_punto_triangulos.color > 25 Then el_punto_triangulos.color = 25
                                        el_punto_triangulos.x_1 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv0).x
                                        el_punto_triangulos.y_1 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv0).y
                                        el_punto_triangulos.x_2 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv1).x
                                        el_punto_triangulos.y_2 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv1).y
                                        el_punto_triangulos.x_3 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv2).x
                                        el_punto_triangulos.y_3 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv2).y
                                        Principal.matriz_visualizable_prescripcion_2.Add(el_punto_triangulos)
                                        el_punto_triangulos = Nothing
                                        'Hasta aca la carga de los triangulos en la lista
                                    Next
                                End If
                                'numero_valor_color = Nothing
                                Principal.Delaunay_F.EmptyVertexList()
                                Principal.Delaunay_F.TriangleCount = -1
                                Principal.Delaunay_F.VertexCount = -1
                                ReDim Principal.Delaunay_F.Vertex(-1)
                                ReDim Principal.Delaunay_F.Triangle(-1)
                                ReDim Principal.Delaunay_F.Edges(1, -1)
                                Principal.Delaunay_F.TriangleCount = -1
                                Principal.Delaunay_F.MaxVertices = -1 'Set these as applicable
                                Principal.Delaunay_F.MaxTriangles = -1
                            Next
                        End If
                    Catch
                    End Try
                    'numero_valor_color = Nothing
                Next

                lasx = Nothing
                lasy = Nothing
                xgpss = Nothing
                ygpss = Nothing
                lista_de_rates.Clear()
                lista_de_rates = Nothing
                ClearMemory()
                'Hasta acá
            End If


            If numero = 3 Then
                ''If Principal.el_nombre <> "" Then
                ''If Not Directory.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\") Then Directory.CreateDirectory(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\")
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.dbf") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.dbf")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".dbf") And (nombre.Substring(0, nombre.Length - 4) & ".dbf" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.dbf") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.dbf", True)
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.prj") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.prj")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".prj") And (nombre.Substring(0, nombre.Length - 4) & ".prj" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.prj") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.prj", True)
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbn") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbn")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".sbn") And (nombre.Substring(0, nombre.Length - 4) & ".sbn" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbn") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbn", True)
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbx") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbx")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".dbf") And (nombre.Substring(0, nombre.Length - 4) & ".sbx" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbx") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbx", True)
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shp") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shp")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".shp") And (nombre.Substring(0, nombre.Length - 4) & ".shp" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shp") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shp", True)
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shx") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shx")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".shx") And (nombre.Substring(0, nombre.Length - 4) & ".shx" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shx") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shx", True)
                ''End If
                prescripcion_3 = DotSpatial.Data.PolygonShapefile.Open(nombre)
                'Convierte la prescripción a triangulos y los guarda en una lista
                Dim lasx As metodo_inverso
                Dim lasy As metodo_inverso
                Dim xgpss As Double
                Dim ygpss As Double
                Dim lista_de_rates As New List(Of Double)
                For Each Feature In prescripcion_3.Features
                    lista_de_rates.Add(Feature.DataRow("RATE"))
                Next
                lista_de_rates.Sort()
                For Each Feature In prescripcion_3.Features


                    Dim numero_valor_color As Byte

                    For control = 0 To prescripcion_3.Features.Count - 1
                        If lista_de_rates(control) = Feature.DataRow("RATE") Then
                            numero_valor_color = control
                        End If
                    Next
                    'Dim dfdfd As Integer = Feature.NumGeometries
                    'Dim lageometria As Integer = 0
                    'fdfd = Nothing
                    Try
                        If Feature.NumGeometries > 0 Then
                            For geometrias_ciclo = 0 To Feature.NumGeometries - 1
                                'For Each (PartRange part in Shape.parts)
                                Principal.Delaunay_F.MaxVertices = 10000 'Set these as applicable
                                Principal.Delaunay_F.MaxTriangles = Principal.Delaunay_F.MaxVertices * 3
                                ReDim Principal.Delaunay_F.Vertex(Principal.Delaunay_F.MaxVertices + 2)  'Our points, the extra 2 are for the 3 points of the supertriangle
                                Principal.Delaunay_F.VertexCount = -1
                                ReDim Principal.Delaunay_F.Triangle(Principal.Delaunay_F.MaxTriangles - 1) 'Our Created Triangles, -1 because it is zero based
                                Principal.Delaunay_F.TriangleCount = -1
                                ReDim Principal.Delaunay_F.Edges(1, -1)
                                Try
                                    'Dim dfdjj As Integer = Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Count
                                    For coordenandas_del_poligono = 0 To Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Count - 1
                                        lasx = Principal.utiles.inverseVincenty(Principal.ygpsinicial, Principal.xgpsinicial, Principal.ygpsinicial, Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Item(coordenandas_del_poligono).X)
                                        If Principal.xgpsinicial < Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Item(coordenandas_del_poligono).X Then
                                            xgpss = lasx.distancia
                                        Else
                                            xgpss = -lasx.distancia
                                        End If

                                        lasy = Principal.utiles.inverseVincenty(Principal.ygpsinicial, Principal.xgpsinicial, Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Item(coordenandas_del_poligono).Y, Principal.xgpsinicial)
                                        If Principal.ygpsinicial < Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Item(coordenandas_del_poligono).Y Then
                                            ygpss = lasy.distancia
                                        Else
                                            ygpss = -lasy.distancia
                                        End If
                                        'agrega la coordenada a delanuy
                                        Dim FoundDup As Boolean = False
                                        For i = 0 To Principal.Delaunay_F.VertexCount - 1
                                            If Principal.Delaunay_F.Vertex(i).x = xgpss And Principal.Delaunay_F.Vertex(i).y = ygpss Then
                                                FoundDup = True
                                            End If
                                        Next

                                        If Not FoundDup Then
                                            Principal.Delaunay_F.AddVertex(CSng(xgpss), CSng(ygpss), 0)
                                            'Dim dftr As Integer = Principal.Delaunay_F.VertexCount
                                            If Principal.Delaunay_F.VertexCount > 1 Then
                                                Principal.Delaunay_F.CalculateTriangles()
                                            End If
                                        End If


                                        'hasta aca
                                    Next
                                Catch ex As Exception
                                    'Dim jhjh As String = ex.Message
                                    'jhjh = Nothing
                                End Try
                                'If Principal.Delaunay_F.VertexCount > 0 Then
                                'Principal.Delaunay_F.AddVertex(Principal.Delaunay_F.Vertex(0).x, Principal.Delaunay_F.Vertex(0).y, 0)
                                'End If
                                'calcula triangulos
                                If Principal.Delaunay_F.VertexCount > 1 Then
                                    Principal.Delaunay_F.CalculateTriangles()
                                End If
                                'Carga todos los triangulos en la lista
                                'Dim hhh As Integer = Principal.Delaunay_F.TriangleCount
                                If Principal.Delaunay_F.TriangleCount > 0 Then
                                    For los_triangulos = 0 To Principal.Delaunay_F.TriangleCount
                                        Dim el_punto_triangulos As New Triangulos
                                        'Dim f As String = Feature.GetBasicGeometryN(geometrias_ciclo).GeometryType.ToString
                                        'If Feature.GetBasicGeometryN(geometrias_ciclo).GeometryType = GeometryType.Polygon Then
                                        el_punto_triangulos.color = numero_valor_color + 6
                                        'End If
                                        If el_punto_triangulos.color > 25 Then el_punto_triangulos.color = 25
                                        el_punto_triangulos.x_1 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv0).x
                                        el_punto_triangulos.y_1 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv0).y
                                        el_punto_triangulos.x_2 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv1).x
                                        el_punto_triangulos.y_2 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv1).y
                                        el_punto_triangulos.x_3 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv2).x
                                        el_punto_triangulos.y_3 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv2).y
                                        Principal.matriz_visualizable_prescripcion_3.Add(el_punto_triangulos)
                                        el_punto_triangulos = Nothing
                                        'Hasta aca la carga de los triangulos en la lista
                                    Next
                                End If
                                'numero_valor_color = Nothing
                                Principal.Delaunay_F.EmptyVertexList()
                                Principal.Delaunay_F.TriangleCount = -1
                                Principal.Delaunay_F.VertexCount = -1
                                ReDim Principal.Delaunay_F.Vertex(-1)
                                ReDim Principal.Delaunay_F.Triangle(-1)
                                ReDim Principal.Delaunay_F.Edges(1, -1)
                                Principal.Delaunay_F.TriangleCount = -1
                                Principal.Delaunay_F.MaxVertices = -1 'Set these as applicable
                                Principal.Delaunay_F.MaxTriangles = -1
                            Next
                        End If
                    Catch
                    End Try
                    'numero_valor_color = Nothing
                Next

                lasx = Nothing
                lasy = Nothing
                xgpss = Nothing
                ygpss = Nothing
                lista_de_rates.Clear()
                lista_de_rates = Nothing
                ClearMemory()
                'Hasta acá
            End If


            If numero = 4 Then
                ''If Principal.el_nombre <> "" Then
                ''If Not Directory.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\") Then Directory.CreateDirectory(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\")
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.dbf") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.dbf")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".dbf") And (nombre.Substring(0, nombre.Length - 4) & ".dbf" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.dbf") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.dbf", True)
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.prj") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.prj")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".prj") And (nombre.Substring(0, nombre.Length - 4) & ".prj" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.prj") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.prj", True)
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbn") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbn")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".sbn") And (nombre.Substring(0, nombre.Length - 4) & ".sbn" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbn") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbn", True)
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbx") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbx")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".dbf") And (nombre.Substring(0, nombre.Length - 4) & ".sbx" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbx") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbx", True)
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shp") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shp")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".shp") And (nombre.Substring(0, nombre.Length - 4) & ".shp" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shp") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shp", True)
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shx") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shx")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".shx") And (nombre.Substring(0, nombre.Length - 4) & ".shx" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shx") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shx", True)
                ''End If
                prescripcion_4 = DotSpatial.Data.PolygonShapefile.Open(nombre)
                'Convierte la prescripción a triangulos y los guarda en una lista
                Dim lasx As metodo_inverso
                Dim lasy As metodo_inverso
                Dim xgpss As Double
                Dim ygpss As Double
                Dim lista_de_rates As New List(Of Double)
                For Each Feature In prescripcion_4.Features
                    lista_de_rates.Add(Feature.DataRow("RATE"))
                Next
                lista_de_rates.Sort()
                For Each Feature In prescripcion_4.Features


                    Dim numero_valor_color As Byte

                    For control = 0 To prescripcion_4.Features.Count - 1
                        If lista_de_rates(control) = Feature.DataRow("RATE") Then
                            numero_valor_color = control
                        End If
                    Next
                    'Dim dfdfd As Integer = Feature.NumGeometries
                    'Dim lageometria As Integer = 0
                    'fdfd = Nothing
                    Try
                        If Feature.NumGeometries > 0 Then
                            For geometrias_ciclo = 0 To Feature.NumGeometries - 1
                                'For Each (PartRange part in Shape.parts)
                                Principal.Delaunay_F.MaxVertices = 10000 'Set these as applicable
                                Principal.Delaunay_F.MaxTriangles = Principal.Delaunay_F.MaxVertices * 3
                                ReDim Principal.Delaunay_F.Vertex(Principal.Delaunay_F.MaxVertices + 2)  'Our points, the extra 2 are for the 3 points of the supertriangle
                                Principal.Delaunay_F.VertexCount = -1
                                ReDim Principal.Delaunay_F.Triangle(Principal.Delaunay_F.MaxTriangles - 1) 'Our Created Triangles, -1 because it is zero based
                                Principal.Delaunay_F.TriangleCount = -1
                                ReDim Principal.Delaunay_F.Edges(1, -1)
                                Try
                                    'Dim dfdjj As Integer = Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Count
                                    For coordenandas_del_poligono = 0 To Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Count - 1
                                        lasx = Principal.utiles.inverseVincenty(Principal.ygpsinicial, Principal.xgpsinicial, Principal.ygpsinicial, Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Item(coordenandas_del_poligono).X)
                                        If Principal.xgpsinicial < Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Item(coordenandas_del_poligono).X Then
                                            xgpss = lasx.distancia
                                        Else
                                            xgpss = -lasx.distancia
                                        End If

                                        lasy = Principal.utiles.inverseVincenty(Principal.ygpsinicial, Principal.xgpsinicial, Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Item(coordenandas_del_poligono).Y, Principal.xgpsinicial)
                                        If Principal.ygpsinicial < Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Item(coordenandas_del_poligono).Y Then
                                            ygpss = lasy.distancia
                                        Else
                                            ygpss = -lasy.distancia
                                        End If
                                        'agrega la coordenada a delanuy
                                        Dim FoundDup As Boolean = False
                                        For i = 0 To Principal.Delaunay_F.VertexCount - 1
                                            If Principal.Delaunay_F.Vertex(i).x = xgpss And Principal.Delaunay_F.Vertex(i).y = ygpss Then
                                                FoundDup = True
                                            End If
                                        Next

                                        If Not FoundDup Then
                                            Principal.Delaunay_F.AddVertex(CSng(xgpss), CSng(ygpss), 0)
                                            'Dim dftr As Integer = Principal.Delaunay_F.VertexCount
                                            If Principal.Delaunay_F.VertexCount > 1 Then
                                                Principal.Delaunay_F.CalculateTriangles()
                                            End If
                                        End If


                                        'hasta aca
                                    Next
                                Catch ex As Exception
                                    'Dim jhjh As String = ex.Message
                                    'jhjh = Nothing
                                End Try
                                'If Principal.Delaunay_F.VertexCount > 0 Then
                                'Principal.Delaunay_F.AddVertex(Principal.Delaunay_F.Vertex(0).x, Principal.Delaunay_F.Vertex(0).y, 0)
                                'End If
                                'calcula triangulos
                                If Principal.Delaunay_F.VertexCount > 1 Then
                                    Principal.Delaunay_F.CalculateTriangles()
                                End If
                                'Carga todos los triangulos en la lista
                                'Dim hhh As Integer = Principal.Delaunay_F.TriangleCount
                                If Principal.Delaunay_F.TriangleCount > 0 Then
                                    For los_triangulos = 0 To Principal.Delaunay_F.TriangleCount
                                        Dim el_punto_triangulos As New Triangulos
                                        'Dim f As String = Feature.GetBasicGeometryN(geometrias_ciclo).GeometryType.ToString
                                        'If Feature.GetBasicGeometryN(geometrias_ciclo).GeometryType = GeometryType.Polygon Then
                                        el_punto_triangulos.color = numero_valor_color + 6
                                        'End If
                                        If el_punto_triangulos.color > 25 Then el_punto_triangulos.color = 25
                                        el_punto_triangulos.x_1 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv0).x
                                        el_punto_triangulos.y_1 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv0).y
                                        el_punto_triangulos.x_2 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv1).x
                                        el_punto_triangulos.y_2 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv1).y
                                        el_punto_triangulos.x_3 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv2).x
                                        el_punto_triangulos.y_3 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv2).y
                                        Principal.matriz_visualizable_prescripcion_4.Add(el_punto_triangulos)
                                        el_punto_triangulos = Nothing
                                        'Hasta aca la carga de los triangulos en la lista
                                    Next
                                End If
                                'numero_valor_color = Nothing
                                Principal.Delaunay_F.EmptyVertexList()
                                Principal.Delaunay_F.TriangleCount = -1
                                Principal.Delaunay_F.VertexCount = -1
                                ReDim Principal.Delaunay_F.Vertex(-1)
                                ReDim Principal.Delaunay_F.Triangle(-1)
                                ReDim Principal.Delaunay_F.Edges(1, -1)
                                Principal.Delaunay_F.TriangleCount = -1
                                Principal.Delaunay_F.MaxVertices = -1 'Set these as applicable
                                Principal.Delaunay_F.MaxTriangles = -1
                            Next
                        End If
                    Catch
                    End Try
                    'numero_valor_color = Nothing
                Next

                lasx = Nothing
                lasy = Nothing
                xgpss = Nothing
                ygpss = Nothing
                lista_de_rates.Clear()
                lista_de_rates = Nothing
                ClearMemory()
                'Hasta acá
            End If


            If numero = 5 Then
                ''If Principal.el_nombre <> "" Then
                ''If Not Directory.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\") Then Directory.CreateDirectory(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\")
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.dbf") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.dbf")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".dbf") And (nombre.Substring(0, nombre.Length - 4) & ".dbf" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.dbf") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.dbf", True)
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.prj") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.prj")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".prj") And (nombre.Substring(0, nombre.Length - 4) & ".prj" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.prj") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.prj", True)
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbn") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbn")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".sbn") And (nombre.Substring(0, nombre.Length - 4) & ".sbn" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbn") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbn", True)
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbx") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbx")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".dbf") And (nombre.Substring(0, nombre.Length - 4) & ".sbx" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbx") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.sbx", True)
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shp") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shp")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".shp") And (nombre.Substring(0, nombre.Length - 4) & ".shp" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shp") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shp", True)
                'If File.Exists(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shx") Then File.Delete(Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shx")
                ''If File.Exists(nombre.Substring(0, nombre.Length - 4) & ".shx") And (nombre.Substring(0, nombre.Length - 4) & ".shx" <> Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shx") Then File.Copy(nombre, Application.StartupPath & "\Base de datos\" & Principal.el_nombre & "\uno.shx", True)
                ''End If
                prescripcion_5 = DotSpatial.Data.PolygonShapefile.Open(nombre)
                'Convierte la prescripción a triangulos y los guarda en una lista
                Dim lasx As metodo_inverso
                Dim lasy As metodo_inverso
                Dim xgpss As Double
                Dim ygpss As Double
                Dim lista_de_rates As New List(Of Double)
                For Each Feature In prescripcion_5.Features
                    lista_de_rates.Add(Feature.DataRow("RATE"))
                Next
                lista_de_rates.Sort()
                For Each Feature In prescripcion_5.Features


                    Dim numero_valor_color As Byte

                    For control = 0 To prescripcion_5.Features.Count - 1
                        If lista_de_rates(control) = Feature.DataRow("RATE") Then
                            numero_valor_color = control
                        End If
                    Next
                    'Dim dfdfd As Integer = Feature.NumGeometries
                    'Dim lageometria As Integer = 0
                    'fdfd = Nothing
                    Try
                        If Feature.NumGeometries > 0 Then
                            For geometrias_ciclo = 0 To Feature.NumGeometries - 1
                                'For Each (PartRange part in Shape.parts)
                                Principal.Delaunay_F.MaxVertices = 10000 'Set these as applicable
                                Principal.Delaunay_F.MaxTriangles = Principal.Delaunay_F.MaxVertices * 3
                                ReDim Principal.Delaunay_F.Vertex(Principal.Delaunay_F.MaxVertices + 2)  'Our points, the extra 2 are for the 3 points of the supertriangle
                                Principal.Delaunay_F.VertexCount = -1
                                ReDim Principal.Delaunay_F.Triangle(Principal.Delaunay_F.MaxTriangles - 1) 'Our Created Triangles, -1 because it is zero based
                                Principal.Delaunay_F.TriangleCount = -1
                                ReDim Principal.Delaunay_F.Edges(1, -1)
                                Try
                                    'Dim dfdjj As Integer = Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Count
                                    For coordenandas_del_poligono = 0 To Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Count - 1
                                        lasx = Principal.utiles.inverseVincenty(Principal.ygpsinicial, Principal.xgpsinicial, Principal.ygpsinicial, Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Item(coordenandas_del_poligono).X)
                                        If Principal.xgpsinicial < Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Item(coordenandas_del_poligono).X Then
                                            xgpss = lasx.distancia
                                        Else
                                            xgpss = -lasx.distancia
                                        End If

                                        lasy = Principal.utiles.inverseVincenty(Principal.ygpsinicial, Principal.xgpsinicial, Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Item(coordenandas_del_poligono).Y, Principal.xgpsinicial)
                                        If Principal.ygpsinicial < Feature.GetBasicGeometryN(geometrias_ciclo).Coordinates.Item(coordenandas_del_poligono).Y Then
                                            ygpss = lasy.distancia
                                        Else
                                            ygpss = -lasy.distancia
                                        End If
                                        'agrega la coordenada a delanuy
                                        Dim FoundDup As Boolean = False
                                        For i = 0 To Principal.Delaunay_F.VertexCount - 1
                                            If Principal.Delaunay_F.Vertex(i).x = xgpss And Principal.Delaunay_F.Vertex(i).y = ygpss Then
                                                FoundDup = True
                                            End If
                                        Next

                                        If Not FoundDup Then
                                            Principal.Delaunay_F.AddVertex(CSng(xgpss), CSng(ygpss), 0)
                                            'Dim dftr As Integer = Principal.Delaunay_F.VertexCount
                                            If Principal.Delaunay_F.VertexCount > 1 Then
                                                Principal.Delaunay_F.CalculateTriangles()
                                            End If
                                        End If


                                        'hasta aca
                                    Next
                                Catch ex As Exception
                                    'Dim jhjh As String = ex.Message
                                    'jhjh = Nothing
                                End Try
                                'If Principal.Delaunay_F.VertexCount > 0 Then
                                'Principal.Delaunay_F.AddVertex(Principal.Delaunay_F.Vertex(0).x, Principal.Delaunay_F.Vertex(0).y, 0)
                                'End If
                                'calcula triangulos
                                If Principal.Delaunay_F.VertexCount > 1 Then
                                    Principal.Delaunay_F.CalculateTriangles()
                                End If
                                'Carga todos los triangulos en la lista
                                'Dim hhh As Integer = Principal.Delaunay_F.TriangleCount
                                If Principal.Delaunay_F.TriangleCount > 0 Then
                                    For los_triangulos = 0 To Principal.Delaunay_F.TriangleCount
                                        Dim el_punto_triangulos As New Triangulos
                                        'Dim f As String = Feature.GetBasicGeometryN(geometrias_ciclo).GeometryType.ToString
                                        'If Feature.GetBasicGeometryN(geometrias_ciclo).GeometryType = GeometryType.Polygon Then
                                        el_punto_triangulos.color = numero_valor_color + 6
                                        'End If
                                        If el_punto_triangulos.color > 25 Then el_punto_triangulos.color = 25
                                        el_punto_triangulos.x_1 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv0).x
                                        el_punto_triangulos.y_1 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv0).y
                                        el_punto_triangulos.x_2 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv1).x
                                        el_punto_triangulos.y_2 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv1).y
                                        el_punto_triangulos.x_3 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv2).x
                                        el_punto_triangulos.y_3 = Principal.Delaunay_F.Vertex(Principal.Delaunay_F.Triangle(los_triangulos).vv2).y
                                        Principal.matriz_visualizable_prescripcion_5.Add(el_punto_triangulos)
                                        el_punto_triangulos = Nothing
                                        'Hasta aca la carga de los triangulos en la lista
                                    Next
                                End If
                                'numero_valor_color = Nothing
                                Principal.Delaunay_F.EmptyVertexList()
                                Principal.Delaunay_F.TriangleCount = -1
                                Principal.Delaunay_F.VertexCount = -1
                                ReDim Principal.Delaunay_F.Vertex(-1)
                                ReDim Principal.Delaunay_F.Triangle(-1)
                                ReDim Principal.Delaunay_F.Edges(1, -1)
                                Principal.Delaunay_F.TriangleCount = -1
                                Principal.Delaunay_F.MaxVertices = -1 'Set these as applicable
                                Principal.Delaunay_F.MaxTriangles = -1
                            Next
                        End If
                    Catch
                    End Try
                    'numero_valor_color = Nothing
                Next

                lasx = Nothing
                lasy = Nothing
                xgpss = Nothing
                ygpss = Nothing
                lista_de_rates.Clear()
                lista_de_rates = Nothing
                ClearMemory()
                'Hasta acá
            End If


        Catch ex As Exception
            Dim fsds As Boolean = False
            fsds = Nothing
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


    Private Sub IsPointInShape(habilita_variable As Boolean, habilita_corte As Boolean, punto As Byte, point As Coordinate, features As FeatureList)
        For Each feature In features
            If (habilita_variable = False And habilita_corte = True And feature Is features.Item(features.Count - 1)) Or (habilita_variable = True And habilita_corte = False And Not (feature Is features.Item(features.Count - 1))) Or (habilita_variable = True And habilita_corte = True) Then
                If Not PointInBoundingBox(point, feature.Coordinates) Then
                    Continue For
                End If
                If IsPointInPolygon(point, feature.Coordinates.ToArray()) Then
                    la_prescripcion_temporal.Item(punto) = (feature.DataRow("RATE")) ' ver cual es el nombre de la columna de los valores de prescripcion
                    encontro(punto) = True
                    Continue For
                End If
            End If
        Next
        habilita_variable = Nothing
        habilita_corte = Nothing
        punto = Nothing
        point = Nothing
        'features.Clear()
        'features = Nothing

        ClearMemory()
    End Sub

    Private Function IsPointInShape2(punto As Byte, point As Coordinate, features As FeatureList) As Boolean
        corta = False
        For Each feature In features
            If (feature Is features.Item(features.Count - 1)) Or (Not (feature Is features.Item(features.Count - 1))) Then
                If Not PointInBoundingBox(point, feature.Coordinates) Then
                    Continue For
                End If
                If IsPointInPolygon(point, feature.Coordinates.ToArray()) Then
                    corta = True
                    Continue For
                End If
            End If
        Next
        punto = Nothing
        point = Nothing
        'features.Clear()
        'features = Nothing
        Return corta
    End Function

    Private Function IsPointInShape3(punto As Byte, point_0 As Coordinate, point_2 As Coordinate, features As FeatureList) As Boolean
        corta_0 = False
        For Each feature In features
            If (feature Is features.Item(features.Count - 1)) Or (Not (feature Is features.Item(features.Count - 1))) Then
                If Not PointInBoundingBox(point_0, feature.Coordinates) Then
                    Continue For
                End If
                If IsPointInPolygon(point_0, feature.Coordinates.ToArray()) Then
                    corta_0 = True
                    Continue For
                End If
            End If
        Next

        corta_2 = False
        For Each feature In features
            If (feature Is features.Item(features.Count - 1)) Or (Not (feature Is features.Item(features.Count - 1))) Then
                If Not PointInBoundingBox(point_2, feature.Coordinates) Then
                    Continue For
                End If
                If IsPointInPolygon(point_2, feature.Coordinates.ToArray()) Then
                    corta_2 = True
                    Continue For
                End If
            End If
        Next

        If corta_0 = True And corta_2 = True Then
            corta_doble = True
        Else
            corta_doble = False
        End If
        punto = Nothing
        point_0 = Nothing
        point_2 = Nothing
        'features.Clear()
        features = Nothing
        Return corta_doble
    End Function



    Private Shared Function PointInBoundingBox(point As Coordinate, vertices As IList(Of Coordinate)) As Boolean
        Dim minX As Double = vertices.Min(Function(v) v.X)
        Dim maxX As Double = vertices.Max(Function(v) v.X)
        Dim minY As Double = vertices.Min(Function(v) v.Y)
        Dim maxY As Double = vertices.Max(Function(v) v.Y)

        Dim x As Double = point.X
        Dim y As Double = point.Y

        Dim outsideBox As Boolean = x > maxX OrElse x < minX OrElse y > maxY OrElse y < minY
        minX = Nothing
        maxX = Nothing
        minY = Nothing
        maxY = Nothing
        point = Nothing
        vertices.Clear()
        vertices = Nothing
        Return Not outsideBox

    End Function


    ''' <summary>
    ''' Determines if the given point is inside the polygon
    ''' </summary>
    ''' <param name="polygon">the vertices of polygon</param>
    ''' <param name="testPoint">the given point</param>
    ''' <returns>true if the point is inside the polygon; otherwise, false</returns>
    Public Shared Function IsPointInPolygon(testPoint As Coordinate, polygon As Coordinate()) As Boolean
        Dim result As New Boolean
        result = False
        Dim j As New Integer
        j = polygon.Count() - 1
        For i As Integer = 0 To polygon.Count() - 1
            If polygon(i).Y < testPoint.Y AndAlso polygon(j).Y >= testPoint.Y OrElse polygon(j).Y < testPoint.Y AndAlso polygon(i).Y >= testPoint.Y Then
                If polygon(i).X + (testPoint.Y - polygon(i).Y) / (polygon(j).Y - polygon(i).Y) * (polygon(j).X - polygon(i).X) < testPoint.X Then
                    result = Not result
                End If
            End If
            j = i
        Next
        testPoint = Nothing
        ReDim polygon(-1)
        polygon = Nothing
        Return result
        result = Nothing
        j = Nothing
    End Function


    'hasta aca funcion de prueba

    Public Structure coordenadas
        Public latitud As Double
        Public longitud As Double
    End Structure

    Public Structure poligono
        Public latitud1 As Double
        Public longitud1 As Double
        Public latitud2 As Double
        Public longitud2 As Double
        Public latitud3 As Double
        Public longitud3 As Double
        Public latitud4 As Double
        Public longitud4 As Double
    End Structure


#Region "IDisposable Support"

    Private disposedValue As Boolean ' Para detectar llamadas redundantes



    ' IDisposable

    Protected Overridable Sub Dispose(disposing As Boolean)

        If Not Me.disposedValue Then

            If disposing Then
                aTimer.Dispose()
                fsvr.Dispose()
                todo_el_mapa1.Dispose()
                todo_el_mapa2.Dispose()
                todo_el_mapa3.Dispose()
                todo_el_mapa4.Dispose()
                todo_el_mapa5.Dispose()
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

  

    Private Sub OnTimedEvent(source As Object, e As ElapsedEventArgs)
        Try
            buffer_corte.Clear()
            buffer_corte.AddRange(buffer_de_corte)

        Catch

        End Try
    End Sub

    ' Visual Basic agregó este código para implementar correctamente el modelo descartable.

    Public Sub Dispose() Implements IDisposable.Dispose

        ' No cambie este código. Coloque el código de limpieza en Dispose (ByVal que se dispone como Boolean).

        Dispose(True)

        'GC.SuppressFinalize(Me)

    End Sub

#End Region


End Class
