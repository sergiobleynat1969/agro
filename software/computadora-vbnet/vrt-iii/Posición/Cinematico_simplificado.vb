
Imports DotSpatial.Topology
Imports DotSpatial.Data
Imports DotSpatial.Projections

Public Class Cinematico_simplificado
    Private Declare Auto Function SetProcessWorkingSetSize Lib "kernel32.dll" (ByVal procHandle As IntPtr, ByVal min As Int32, ByVal max As Int32) As Boolean
    Private la_y_de_la_hilera_uno As New Double
    Private la_y_de_la_hilera_dos As New Double
    Private la_coordenada As New coordenadas
    Private primera_pasada As New Boolean
    Public primera_pasada2 As New Boolean
    Private utiles As New Utilidades
    Private corregidas As New metodo_directo
    Private actual As New coordenadas
    Private tractor_corregida As New coordenadas
    Private la_distancia_eje_trasero_gps As New Double
    Private distancia_pos_anterior_pos_actual_enganche As New Double
    Private la_distancia_enganche_centro_implemento As New Double
    Private la_distancia_centro_enganche As New Double
    Private I_implemento As New Boolean
    Private gps_anterior As New coordenadas
    Private implemento_corregida As New coordenadas
    Private coordenada_tractor As New coordenadas
    Private coordenada_enganche As New coordenadas
    Public coordenada_implemento As New coordenadas
    Private coordenada_implemento_grafico As New coordenadas
    Private coordenada_tractor_grafico As New coordenadas
    Public bearing_tractor As New Double
    Public bearing_implemento As New Double
    Private distancia_recorrida_encoder As New Double
    Private posiciones As New List(Of List(Of Coordinate))
    Private Idimensiones As New Dimensiones 'crea una instancia de dimensiones
    Private Ihabilitaciones As New Habilitaciones 'crea una instancia de habilitaciones
    Public Sub New()
        'crea las noventa listas

        Dim primera As New List(Of Coordinate)
        Dim segunda As New List(Of Coordinate)
        Dim tercera As New List(Of Coordinate)
        Dim cuarta As New List(Of Coordinate)
        For prescripcion_en_cero = 0 To 121
            Dim la_coordi As New Coordinate(0, 0)
            primera.Add(la_coordi)
            la_coordi = Nothing
            Dim la_coordi2 As New Coordinate(0, 0)
            segunda.Add(la_coordi2)
            la_coordi2 = Nothing
            Dim la_coordi3 As New Coordinate(0, 0)
            tercera.Add(la_coordi3)
            la_coordi3 = Nothing
            Dim la_coordi4 As New Coordinate(0, 0)
            cuarta.Add(la_coordi4)
            la_coordi4 = Nothing
        Next
        posiciones.Add(primera)
        posiciones.Add(segunda)
        posiciones.Add(tercera)
        posiciones.Add(cuarta)
        primera = Nothing
        segunda = Nothing
        tercera = Nothing
        cuarta = Nothing


    End Sub

    'distancia recorrida por el encoder
    Public ReadOnly Property distancia_encoder As Double
        Get
            Return distancia_recorrida_encoder
        End Get

    End Property

    Public Property coordenada As coordenadas

        Get
            Return la_coordenada
        End Get

        Set(ByVal valor_coordenada As coordenadas)
            la_coordenada = valor_coordenada

            'Dim Thread_de_modelar = New System.Threading.Thread(AddressOf modelar)
            'If Not Thread_de_modelar.ThreadState = ThreadState.Running Then
            'Thread_de_modelar.Start()
            'End If
            'Thread_de_modelar = Nothing
            modelar()
        End Set

    End Property

    Public Property distancia_enganche_centro_implemento As Double

        Get
            Return la_distancia_enganche_centro_implemento
        End Get

        Set(ByVal es_la_distancia_enganche_centro_implemento As Double)
            la_distancia_enganche_centro_implemento = es_la_distancia_enganche_centro_implemento
        End Set

    End Property

    Public Property distancia_eje_trasero_gps As Double

        Get
            Return la_distancia_eje_trasero_gps
        End Get

        Set(ByVal es_la_distancia_eje_trasero_gps As Double)
            la_distancia_eje_trasero_gps = es_la_distancia_eje_trasero_gps
        End Set

    End Property

    Public Property y_de_la_hilera_uno As Double

        Get
            Return la_y_de_la_hilera_uno
        End Get

        Set(ByVal es_la_y_de_la_hilera_uno As Double)
            la_y_de_la_hilera_uno = es_la_y_de_la_hilera_uno
        End Set

    End Property


    Public Property y_de_la_hilera_dos As Double

        Get
            Return la_y_de_la_hilera_dos
        End Get

        Set(ByVal es_la_y_de_la_hilera_dos As Double)
            la_y_de_la_hilera_dos = es_la_y_de_la_hilera_dos
        End Set

    End Property


    Public Property distancia_centro_enganche As Double

        Get
            Return la_distancia_centro_enganche
        End Get

        Set(ByVal es_la_distancia_centro_enganche As Double)
            la_distancia_centro_enganche = es_la_distancia_centro_enganche
        End Set

    End Property

    Public Property implemento() As Boolean

        Get
            Return I_implemento
        End Get

        Set(ByVal valor_implemento As Boolean)
            I_implemento = valor_implemento
        End Set

    End Property

    'posición del GPS
    Public ReadOnly Property NRP() As coordenadas
        Get
            Return coordenada
        End Get
    End Property

    'posición del Centro del Eje Trasero del Tractor
    Public ReadOnly Property TRP() As coordenadas
        Get
            Return coordenada_tractor
        End Get
    End Property


    'bearing del Centro del Eje Trasero del Tractor
    Public ReadOnly Property TB() As Double
        Get
            Return bearing_tractor
        End Get
    End Property

    'posición del Centro del tractor
    Public ReadOnly Property TRP_grafico() As coordenadas
        Get
            Return coordenada_tractor_grafico
        End Get
    End Property

    'posición del Enganche
    Public ReadOnly Property ERP() As coordenadas
        Get
            Return coordenada_enganche
        End Get
    End Property
    'posición del Centro del eje del implemento
    Public ReadOnly Property IRP() As coordenadas
        Get
            Return coordenada_implemento
        End Get
    End Property
    'posición del Centro del eje del implemento
    Public ReadOnly Property IRP_grafico() As coordenadas
        Get
            Return coordenada_implemento_grafico
        End Get
    End Property
    'bearing del Centro del eje del implemento
    Public ReadOnly Property IB() As Double
        Get
            Return bearing_implemento
        End Get
    End Property
    'lista de coordenadas de los 90 elementos de cada uno de los 5 insumos
    Public ReadOnly Property posicion_elemento() As List(Of List(Of Coordinate))
        Get
            Return posiciones
        End Get
    End Property

    Private Sub modelar()
        'toma el valor de coordenadas y calcula el modelo cinematico
        Dim ahora As Date = Now
        Try

            'ACA VA LA PARTE DE PROCESAMIENTO DEL ALGORITMO SIMPLIFICADO

            'Este encuentra la posición corregida simplificada del centro del eje trasero del tractor
            'Para encontrar la posición del centro del eje de la sembradora con el metodo simplificado,
            ' tengo que pasarle la posición actual del enganche del tractor 
            '(calculada desde la posicion del centro, con bearing invero e inverse vincenty's) y la posición
            ' corregida anterior del centro de la sembradora, a la función EncontrarPosicion_sembradora
            'Dim coef_comun As Integer
            Dim distancia_recorrida_encoder2 As Double
            If primera_pasada = False Then
                primera_pasada = True
                coordenada_tractor.latitud = la_coordenada.latitud
                coordenada_tractor.longitud = la_coordenada.longitud
                gps_anterior = la_coordenada
            Else
                primera_pasada2 = True
                'Acá corrige la posición del tractor
                corregidas = EncontrarPosicion(la_coordenada, coordenada_tractor, distancia_eje_trasero_gps)

                'revisar el bearing

                'aca tiene que calcular el anulo entre la posicion anterior y la posicion actual del implemento
                'con ese angulo calcula el coeficiente_comun
                Dim titat As Double = 0
                titat = ((corregidas.bearing + 180) Mod 360 - bearing_tractor) Mod 360
                Principal.angulo_direccion = titat
                'hasta acá
                'distancia recorrida por el encoder
                Dim dist_encoder2 As metodo_inverso
                Dim uno_encoder2 As Double
                'Dim dist_gps As Double
                'dist_gps = utiles.inverseVincenty(gps_anterior.latitud, gps_anterior.longitud, la_coordenada.latitud, la_coordenada.longitud).distancia
                dist_encoder2 = utiles.inverseVincenty(corregidas.latitud, corregidas.longitud, coordenada_tractor.latitud, coordenada_tractor.longitud)
                'If Not dist_gps = 0 And Not (Principal.gps.velocidad_ms + Principal.gps_velocidad_2 + Principal.gps_velocidad_3) = 0 Then
                'If Not (dist_encoder2.distancia = Double.NaN) And Not (dist_gps = Double.NaN) Then
                'dist_gps = (dist_encoder2.distancia / dist_gps) * ((Principal.gps.velocidad_ms + Principal.gps_velocidad_2 + Principal.gps_velocidad_3) / 3)

                If titat = 0 Or Not (Principal.numero_siete = Principal.autorizacion_siete) Or Principal.motores.correccion_curvas = False Then
                    distancia_recorrida_encoder2 = dist_encoder2.distancia * 1000
                    uno_encoder2 = dist_encoder2.distancia * 1000
                    'distancia_recorrida_encoder2 = dist_gps * 1000
                    'uno_encoder2 = dist_gps * 1000
                Else
                    'distancia_recorrida_encoder2 = (((dist_encoder2.distancia / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) - Principal.motores.posicion_del_encoder) * utiles.grados_a_radianes(Math.Abs(titat)))
                    If titat < 0 Then
                        distancia_recorrida_encoder2 = (((((dist_encoder2.distancia / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat))) * 1000) + Principal.motores.posicion_del_encoder) * Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 2)
                        uno_encoder2 = (((((dist_encoder2.distancia / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat))) * 1000) + Principal.motores.posicion_del_encoder) * Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 2)

                        'distancia_recorrida_encoder2 = (((((dist_gps / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat))) * 1000) + Principal.motores.posicion_del_encoder) * Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 2)
                        'uno_encoder2 = (((((dist_gps / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat))) * 1000) + Principal.motores.posicion_del_encoder) * Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 2)

                    Else
                        'distancia_recorrida_encoder2 = (((((dist_gps / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat))) * 1000) - Principal.motores.posicion_del_encoder) * Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 2)
                        'uno_encoder2 = (((((dist_gps / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat))) * 1000) - Principal.motores.posicion_del_encoder) * Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 2)
                        distancia_recorrida_encoder2 = (((((dist_encoder2.distancia / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat))) * 1000) - Principal.motores.posicion_del_encoder) * Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 2)
                        uno_encoder2 = (((((dist_encoder2.distancia / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat))) * 1000) - Principal.motores.posicion_del_encoder) * Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 2)

                    End If
                End If
                If distancia_recorrida_encoder2 > 0 Then
                    'distancia_recorrida_encoder2 = ((distancia_recorrida_encoder2 * CInt(Principal.ComboBox23.Text)) / 1000)
                    distancia_recorrida_encoder2 = ((distancia_recorrida_encoder2) * CInt(Val(Principal.ComboBox23.Text)) / 1000)
                Else
                    distancia_recorrida_encoder2 = 0
                    uno_encoder2 = 0
                    'Principal.ciclo2 = 1
                End If
                'Else
                'distancia_recorrida_encoder2 = 0
                'uno_encoder2 = 0
                'Principal.ciclo2 = 2
                'End If
                'Else
                'distancia_recorrida_encoder2 = 0
                'uno_encoder2 = 0
                'Principal.ciclo2 = 3

                'End If
                'dist_encoder2 = Nothing
                'titat = Nothing
                'dist_gps = Nothing
                coordenada_tractor.latitud = corregidas.latitud
                coordenada_tractor.longitud = corregidas.longitud
                bearing_tractor = (corregidas.bearing + 180) Mod 360

                'con inverse vincentis calculo la posicion del enganche dando corregidas.elbearing
                'y la distancia de centro del eje al enganche
                'Si está habilitado el implemento, corrige la posición
                If Principal.el_modelo_cinematico = 1 Or Principal.el_modelo_cinematico = 2 Then
                    Dim enganche As metodo_directo = utiles.directVincenty(corregidas.latitud, corregidas.longitud, corregidas.bearing, distancia_centro_enganche)
                    'para la sembradora

                    coordenada_enganche.latitud = enganche.latitud
                    coordenada_enganche.longitud = enganche.longitud

                    If coordenada_implemento.latitud = 0 And coordenada_implemento.longitud = 0 Then
                        corregidas = utiles.directVincenty(coordenada_enganche.latitud, coordenada_enganche.longitud, corregidas.bearing, distancia_enganche_centro_implemento)
                    Else
                        corregidas = EncontrarPosicion(coordenada_enganche, coordenada_implemento, distancia_enganche_centro_implemento)
                    End If
                    enganche = Nothing

                    'aca tiene que calcular el anulo entre la posicion anterior y la posicion actual del implemento
                    'con ese angulo calcula el coeficiente_comun
                    Dim tita As Double = 0
                    tita = (bearing_implemento - corregidas.bearing) Mod 360
                    Principal.angulo_direccion = ((((bearing_tractor + 180) - bearing_implemento) + 180) Mod 360) - 180
                    'Principal.angulo_direccion = ((((bearing_tractor + 180) - bearing_implemento)) Mod 360)
                    'hasta acá
                    'distancia recorrida por el encoder
                    Dim dist_encoder As metodo_inverso
                    Dim uno_encoder As Double = 1

                    Dim dist_gps2 As Double
                    dist_gps2 = utiles.inverseVincenty(gps_anterior.latitud, gps_anterior.longitud, la_coordenada.latitud, la_coordenada.longitud).distancia


                    dist_encoder = utiles.inverseVincenty(corregidas.latitud, corregidas.longitud, coordenada_implemento.latitud, coordenada_implemento.longitud)
                    'If Not dist_gps2 = 0 And Not (Principal.gps.velocidad_ms + Principal.gps_velocidad_2 + Principal.gps_velocidad_3) = 0 Then
                    'dist_gps2 = (dist_encoder2.distancia / dist_gps2) * ((Principal.gps.velocidad_ms + Principal.gps_velocidad_2 + Principal.gps_velocidad_3) / 3)
                    'If Not (dist_encoder.distancia = Double.NaN) And Not (dist_gps2 = Double.NaN) Then
                    If tita = 0 Or Not (Principal.numero_siete = Principal.autorizacion_siete) Or Principal.motores.correccion_curvas = False Then
                        distancia_recorrida_encoder2 = dist_encoder.distancia * 1000
                        uno_encoder = dist_encoder.distancia * 1000
                        'distancia_recorrida_encoder2 = dist_gps2 * 1000
                        'uno_encoder = dist_gps2 * 1000
                    Else
                        'distancia_recorrida_encoder2 = (((((dist_encoder2.distancia / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) + Principal.motores.posicion_del_encoder) * Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 2)
                        'uno_encoder = (((((dist_encoder2.distancia / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) + Principal.motores.posicion_del_encoder) * Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 2)
                        If tita > 0 Then
                            'distancia_recorrida_encoder2 = (((((((dist_gps2) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) + Principal.motores.posicion_del_encoder) * Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 2)
                            'uno_encoder = (((((((dist_gps2) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) + Principal.motores.posicion_del_encoder) * Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 2)
                            distancia_recorrida_encoder2 = ((((((dist_encoder2.distancia / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) + Principal.motores.posicion_del_encoder) * Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 2)
                            uno_encoder = ((((((dist_encoder2.distancia / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) + Principal.motores.posicion_del_encoder) * Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 2)
                        Else
                            'distancia_recorrida_encoder2 = (((((((dist_gps2) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) - Principal.motores.posicion_del_encoder) * Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 2)
                            'uno_encoder = (((((((dist_gps2) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) - Principal.motores.posicion_del_encoder) * Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 2)
                            distancia_recorrida_encoder2 = ((((((dist_encoder2.distancia / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) - Principal.motores.posicion_del_encoder) * Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 2)
                            uno_encoder = ((((((dist_encoder2.distancia / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) - Principal.motores.posicion_del_encoder) * Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 2)

                        End If
                    End If
                    If distancia_recorrida_encoder2 > 0 Then
                        ' distancia_recorrida_encoder2 = ((distancia_recorrida_encoder2) / 1000)
                        distancia_recorrida_encoder2 = ((distancia_recorrida_encoder2) * CInt(Val(Principal.ComboBox23.Text)) / 1000)
                    Else
                        distancia_recorrida_encoder2 = 0
                        uno_encoder = 0
                        'Principal.ciclo2 = 4
                    End If
                    'Else
                    'distancia_recorrida_encoder2 = 0
                    'uno_encoder = 0
                    'Principal.ciclo2 = 5
                    'End If
                    'Else
                    'distancia_recorrida_encoder2 = 0
                    'uno_encoder = 0
                    'Principal.ciclo2 = 6

                    'End If
                    'dist_encoder = Nothing
                    'tita = Nothing

                    coordenada_implemento.latitud = corregidas.latitud
                    coordenada_implemento.longitud = corregidas.longitud
                    bearing_implemento = corregidas.bearing

                    'prepara los valores del grafico de ancho de maquina a la altura de la
                    'ultima linea de cuerpos
                    If Principal.autorizacion_variable = Principal.dosificacion_variable And (Principal.motores.hilera_uno_habilitada = True Or Principal.motores.hilera_dos_habilitada = True) Then
                        Dim corr2 As New metodo_directo
                        If Principal.motores.hilera_uno_habilitada = True Then
                            Dim dist_uno As New Double
                            If Math.Abs(y_de_la_hilera_uno) > 0 Then
                                dist_uno = y_de_la_hilera_uno / 1000
                            Else
                                dist_uno = 0
                            End If
                            corr2 = EncontrarPosicion(coordenada_enganche, coordenada_implemento, distancia_enganche_centro_implemento - dist_uno)
                            dist_uno = Nothing
                        Else
                            Dim dist_uno As New Double
                            If Math.Abs(y_de_la_hilera_dos) > 0 Then
                                dist_uno = y_de_la_hilera_dos / 1000
                            Else
                                dist_uno = 0
                            End If
                            corr2 = EncontrarPosicion(coordenada_enganche, coordenada_implemento, distancia_enganche_centro_implemento - dist_uno)
                            dist_uno = Nothing
                        End If
                        coordenada_implemento_grafico.latitud = corr2.latitud
                        coordenada_implemento_grafico.longitud = corr2.longitud
                        corr2 = Nothing
                    Else
                        coordenada_implemento_grafico.latitud = coordenada_implemento.latitud
                        coordenada_implemento_grafico.longitud = coordenada_implemento.longitud
                    End If
                    'hasta aca

                    'Ahora debe calcular las posiciones de los 90 elementos de cada una de las
                    'Linea e cuerpos de siembra en el implemento


                    'Si tiene implemento
                    Dim coordenada_corregida_temporal As New Coordinate
                    Dim met_dir As New metodo_directo
                    Dim met_dir_0 As New metodo_directo
                    Dim met_dir_2 As New metodo_directo
                    Dim met_dir_4 As New metodo_directo

                    Dim retardo_en_mm As Integer = 0
                    If ((Principal.gps.velocidad_ms + Principal.gps_velocidad_2 + Principal.gps_velocidad_3)) = 0 Then
                        retardo_en_mm = 0
                    Else
                        retardo_en_mm = Principal.tiempo_de_retardo_vrt * ((Principal.gps.velocidad_ms + Principal.gps_velocidad_2 + Principal.gps_velocidad_3) / 3)
                    End If

                    If Principal.motores.una_hilera = True Or (Principal.motores.una_hilera = False And (Principal.motores.hilera_uno_habilitada = True And Principal.motores.hilera_dos_habilitada = True)) Then
                        For elementos As Byte = 1 To Principal.motores.cantidad_motores
                            'calcula la posición de cada uno de los 90 elementos de
                            'cada uno de los 5 insumos

                            'Chequea si está habilitado
                            If Principal.motores.motor_habilitado(elementos) = True Then
                                Try
                                    'definir la coordenada central
                                    'La coordenada central es coordenada implemento
                                    'Calcula la posición
                                    'hago la correccion de la coordenada y



                                    met_dir_4.latitud = coordenada_implemento.latitud
                                    met_dir_4.longitud = coordenada_implemento.longitud
                                    met_dir_4.bearing = bearing_implemento

                                    If Principal.motores.motor_de_cuerpo_y(elementos) + retardo_en_mm < 0 Then
                                        met_dir = utiles.directVincenty(coordenada_implemento.latitud, coordenada_implemento.longitud, (bearing_implemento) Mod 360, Math.Abs((Principal.motores.motor_de_cuerpo_y(elementos) + retardo_en_mm) / 1000))
                                        If Principal.es_centro(1) = False Then
                                            met_dir_0 = met_dir
                                            met_dir_2 = met_dir
                                        End If
                                    Else
                                        If Principal.motores.motor_de_cuerpo_y(elementos) + retardo_en_mm = 0 Then
                                            'If retardo_en_mm = 0 Then
                                            met_dir.latitud = coordenada_implemento.latitud
                                            met_dir.longitud = coordenada_implemento.longitud
                                            met_dir.bearing = bearing_implemento
                                            If Principal.es_centro(1) = False Then
                                                met_dir_0.latitud = coordenada_implemento.latitud
                                                met_dir_0.longitud = coordenada_implemento.longitud
                                                met_dir_0.bearing = bearing_implemento
                                                met_dir_2.latitud = coordenada_implemento.latitud
                                                met_dir_2.longitud = coordenada_implemento.longitud
                                                met_dir_2.bearing = bearing_implemento
                                            End If
                                            'Else
                                            '   met_dir = utiles.directVincenty(coordenada_implemento.latitud, coordenada_implemento.longitud, (bearing_implemento) Mod 360, Math.Abs(retardo_en_mm / 1000))
                                            '  If Principal.es_centro(1) = False Then
                                            'met_dir_0 = met_dir
                                            'met_dir_2 = met_dir
                                            'End If
                                            'End If
                                        Else
                                            met_dir = utiles.directVincenty(coordenada_implemento.latitud, coordenada_implemento.longitud, (bearing_implemento + 180) Mod 360, Math.Abs((Principal.motores.motor_de_cuerpo_y(elementos) + retardo_en_mm) / 1000))
                                            If Principal.es_centro(1) = False Then
                                                met_dir_0 = met_dir
                                                met_dir_2 = met_dir
                                            End If
                                        End If
                                    End If


                                    'corregimos la coordenada x

                                    If Principal.motores.motor_de_cuerpo_x(elementos) < 0 Then
                                        met_dir = utiles.directVincenty(met_dir.latitud, met_dir.longitud, (bearing_implemento + 90) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000))
                                        met_dir_4 = utiles.directVincenty(met_dir_4.latitud, met_dir_4.longitud, (bearing_implemento + 90) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000))
                                        If Principal.es_centro(1) = False Then
                                            met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_implemento + 90) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000) + Math.Abs((Principal.motores.motor_de_cuerpo_ancho_de_trabajo(elementos)) / (1000 * 2)))
                                            met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_implemento + 90) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000) - Math.Abs((Principal.motores.motor_de_cuerpo_ancho_de_trabajo(elementos)) / (1000 * 2)))
                                        End If
                                    Else
                                        If Principal.motores.motor_de_cuerpo_x(elementos) = 0 Then
                                            If Principal.es_centro(1) = False Then
                                                met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_implemento + 270) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000) - Math.Abs((Principal.motores.motor_de_cuerpo_ancho_de_trabajo(elementos)) / (1000 * 2)))
                                                met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_implemento + 270) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000) + Math.Abs((Principal.motores.motor_de_cuerpo_ancho_de_trabajo(elementos)) / (1000 * 2)))
                                            End If
                                        Else
                                            met_dir = utiles.directVincenty(met_dir.latitud, met_dir.longitud, (bearing_implemento + 270) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000))
                                            met_dir_4 = utiles.directVincenty(met_dir_4.latitud, met_dir_4.longitud, (bearing_implemento + 270) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000))
                                            If Principal.es_centro(1) = False Then
                                                met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_implemento + 270) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000) - Math.Abs((Principal.motores.motor_de_cuerpo_ancho_de_trabajo(elementos)) / (1000 * 2)))
                                                met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_implemento + 270) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000) + Math.Abs((Principal.motores.motor_de_cuerpo_ancho_de_trabajo(elementos)) / (1000 * 2)))
                                            End If
                                        End If
                                    End If
                                    If IsNumeric(met_dir.longitud) And IsNumeric(met_dir.latitud) Then
                                        posiciones(1).Item(elementos).X = met_dir.longitud
                                        posiciones(1).Item(elementos).Y = met_dir.latitud

                                        posiciones(3).Item(elementos).X = met_dir_4.longitud
                                        posiciones(3).Item(elementos).Y = met_dir_4.latitud


                                        If Principal.es_centro(1) = False Then
                                            posiciones(0).Item(elementos).X = met_dir_0.longitud
                                            posiciones(0).Item(elementos).Y = met_dir_0.latitud
                                            posiciones(2).Item(elementos).X = met_dir_2.longitud
                                            posiciones(2).Item(elementos).Y = met_dir_2.latitud
                                        End If
                                    Else
                                        posiciones(1).Item(elementos).X = coordenada_implemento.longitud
                                        posiciones(1).Item(elementos).Y = coordenada_implemento.latitud

                                        posiciones(3).Item(elementos).X = coordenada_implemento.longitud
                                        posiciones(3).Item(elementos).Y = coordenada_implemento.latitud
                                        If Principal.es_centro(1) = False Then
                                            posiciones(0).Item(elementos).X = coordenada_implemento.longitud
                                            posiciones(0).Item(elementos).Y = coordenada_implemento.latitud
                                            posiciones(2).Item(elementos).X = coordenada_implemento.longitud
                                            posiciones(2).Item(elementos).Y = coordenada_implemento.latitud
                                        End If
                                    End If
                                    'Principal.motores.motor_de_cuerpo_x
                                    'Principal.motores.motor_de_cuerpo_y
                                    'Principal.motores.motor_de_cuerpo_ancho_de_trabajo
                                    Principal.motores.coeficiente_de_curva(elementos) = 1
                                    If Principal.numero_siete = Principal.autorizacion_siete And Principal.motores.correccion_curvas Then
                                        'If Principal.numero_siete = "66" And Principal.motores.correccion_curvas Then
                                        If tita > 0 Then
                                            If (((((uno_encoder / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) - Principal.motores.posicion_del_encoder + Principal.motores.motor_de_cuerpo_x(elementos)) > 0 And uno_encoder > 0 Then
                                                Principal.motores.coeficiente_de_curva(elementos) = (((((((uno_encoder / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) - Principal.motores.posicion_del_encoder + Principal.motores.motor_de_cuerpo_x(elementos)) * Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 2) / uno_encoder
                                            Else
                                                Principal.motores.coeficiente_de_curva(elementos) = 0

                                            End If
                                        End If
                                        If tita < 0 Then
                                            If (((((uno_encoder / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) + Principal.motores.posicion_del_encoder - Principal.motores.motor_de_cuerpo_x(elementos)) > 0 And uno_encoder > 0 Then
                                                Principal.motores.coeficiente_de_curva(elementos) = (((((((uno_encoder / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) + Principal.motores.posicion_del_encoder - Principal.motores.motor_de_cuerpo_x(elementos)) * Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 2) / uno_encoder
                                            Else
                                                Principal.motores.coeficiente_de_curva(elementos) = 0

                                            End If
                                        End If
                                    End If
                                Catch ex As Exception
                                    Dim fgfg As Boolean = False
                                    fgfg = Nothing

                                End Try
                            End If
                        Next

                    Else

                        For elementos As Byte = 1 To Principal.motores.cantidad_motores
                            'calcula la posición de cada uno de los 90 elementos de
                            'cada uno de los 5 insumos

                            'Chequea si está habilitado
                            If Principal.motores.motor_habilitado(elementos) = True Then
                                Try
                                    'definir la coordenada central
                                    'La coordenada central es coordenada implemento
                                    'Calcula la posición
                                    'hago la correccion de la coordenada y



                                    met_dir_4.latitud = coordenada_implemento.latitud
                                    met_dir_4.longitud = coordenada_implemento.longitud
                                    met_dir_4.bearing = bearing_implemento

                                    If Principal.motores.motor_de_cuerpo_y(elementos) + retardo_en_mm < 0 Then
                                        met_dir = utiles.directVincenty(coordenada_implemento.latitud, coordenada_implemento.longitud, (bearing_implemento) Mod 360, Math.Abs((Principal.motores.motor_de_cuerpo_y(elementos) + retardo_en_mm) / 1000))
                                        If Principal.es_centro(1) = False Then
                                            met_dir_0 = met_dir
                                            met_dir_2 = met_dir
                                        End If
                                    Else
                                        If Principal.motores.motor_de_cuerpo_y(elementos) + retardo_en_mm = 0 Then

                                            ' If retardo_en_mm = 0 Then
                                            met_dir.latitud = coordenada_implemento.latitud
                                            met_dir.longitud = coordenada_implemento.longitud
                                            met_dir.bearing = bearing_implemento
                                            If Principal.es_centro(1) = False Then
                                                met_dir_0.latitud = coordenada_implemento.latitud
                                                met_dir_0.longitud = coordenada_implemento.longitud
                                                met_dir_0.bearing = bearing_implemento
                                                met_dir_2.latitud = coordenada_implemento.latitud
                                                met_dir_2.longitud = coordenada_implemento.longitud
                                                met_dir_2.bearing = bearing_implemento
                                            End If
                                            'Else
                                            'met_dir = utiles.directVincenty(coordenada_implemento.latitud, coordenada_implemento.longitud, (bearing_implemento) Mod 360, Math.Abs(retardo_en_mm / 1000))
                                            'If Principal.es_centro(1) = False Then
                                            'met_dir_0 = met_dir
                                            'met_dir_2 = met_dir
                                            'End If
                                            'End If
                                        Else
                                            met_dir = utiles.directVincenty(coordenada_implemento.latitud, coordenada_implemento.longitud, (bearing_implemento + 180) Mod 360, Math.Abs((Principal.motores.motor_de_cuerpo_y(elementos) + retardo_en_mm) / 1000))
                                            If Principal.es_centro(1) = False Then
                                                met_dir_0 = met_dir
                                                met_dir_2 = met_dir
                                            End If
                                        End If
                                    End If


                                    'corregimos la coordenada x

                                    If Principal.motores.motor_de_cuerpo_x(elementos) < 0 Then
                                        met_dir = utiles.directVincenty(met_dir.latitud, met_dir.longitud, (bearing_implemento + 90) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000))
                                        met_dir_4 = utiles.directVincenty(met_dir_4.latitud, met_dir_4.longitud, (bearing_implemento + 90) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000))
                                        If Principal.es_centro(1) = False Then
                                            met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_implemento + 90) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000) + Math.Abs((Principal.motores.motor_de_cuerpo_ancho_de_trabajo(elementos) * 2) / (1000 * 2)))
                                            met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_implemento + 90) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000) - Math.Abs((Principal.motores.motor_de_cuerpo_ancho_de_trabajo(elementos) * 2) / (1000 * 2)))
                                        End If
                                    Else
                                        If Principal.motores.motor_de_cuerpo_x(elementos) = 0 Then
                                            If Principal.es_centro(1) = False Then
                                                met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_implemento + 270) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000) - Math.Abs((Principal.motores.motor_de_cuerpo_ancho_de_trabajo(elementos) * 2) / (1000 * 2)))
                                                met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_implemento + 270) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000) + Math.Abs((Principal.motores.motor_de_cuerpo_ancho_de_trabajo(elementos) * 2) / (1000 * 2)))
                                            End If
                                        Else
                                            met_dir = utiles.directVincenty(met_dir.latitud, met_dir.longitud, (bearing_implemento + 270) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000))
                                            met_dir_4 = utiles.directVincenty(met_dir_4.latitud, met_dir_4.longitud, (bearing_implemento + 270) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000))
                                            If Principal.es_centro(1) = False Then
                                                met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_implemento + 270) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000) - Math.Abs((Principal.motores.motor_de_cuerpo_ancho_de_trabajo(elementos) * 2) / (1000 * 2)))
                                                met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_implemento + 270) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000) + Math.Abs((Principal.motores.motor_de_cuerpo_ancho_de_trabajo(elementos) * 2) / (1000 * 2)))
                                            End If
                                        End If
                                    End If
                                    If IsNumeric(met_dir.longitud) And IsNumeric(met_dir.latitud) Then
                                        posiciones(1).Item(elementos).X = met_dir.longitud
                                        posiciones(1).Item(elementos).Y = met_dir.latitud

                                        posiciones(3).Item(elementos).X = met_dir_4.longitud
                                        posiciones(3).Item(elementos).Y = met_dir_4.latitud

                                        If Principal.es_centro(1) = False Then
                                            posiciones(0).Item(elementos).X = met_dir_0.longitud
                                            posiciones(0).Item(elementos).Y = met_dir_0.latitud
                                            posiciones(2).Item(elementos).X = met_dir_2.longitud
                                            posiciones(2).Item(elementos).Y = met_dir_2.latitud
                                        End If
                                    Else
                                        posiciones(1).Item(elementos).X = coordenada_implemento.longitud
                                        posiciones(1).Item(elementos).Y = coordenada_implemento.latitud

                                        posiciones(3).Item(elementos).X = coordenada_implemento.longitud
                                        posiciones(3).Item(elementos).Y = coordenada_implemento.latitud
                                        If Principal.es_centro(1) = False Then
                                            posiciones(0).Item(elementos).X = coordenada_implemento.longitud
                                            posiciones(0).Item(elementos).Y = coordenada_implemento.latitud
                                            posiciones(2).Item(elementos).X = coordenada_implemento.longitud
                                            posiciones(2).Item(elementos).Y = coordenada_implemento.latitud
                                        End If
                                    End If
                                    'Principal.motores.motor_de_cuerpo_x
                                    'Principal.motores.motor_de_cuerpo_y
                                    'Principal.motores.motor_de_cuerpo_ancho_de_trabajo

                                    Principal.motores.coeficiente_de_curva(elementos) = 1

                                    If Principal.numero_siete = Principal.autorizacion_siete And Principal.motores.correccion_curvas Then
                                        'If Principal.numero_siete = "66" And Principal.motores.correccion_curvas Then


                                        If tita > 0 Then
                                            If (((((uno_encoder / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) - Principal.motores.posicion_del_encoder + Principal.motores.motor_de_cuerpo_x(elementos)) > 0 And uno_encoder > 0 Then
                                                Principal.motores.coeficiente_de_curva(elementos) = (((((((uno_encoder / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) - Principal.motores.posicion_del_encoder + Principal.motores.motor_de_cuerpo_x(elementos)) * Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 2) / uno_encoder
                                            Else
                                                Principal.motores.coeficiente_de_curva(elementos) = 1

                                            End If
                                        End If
                                        If tita < 0 Then
                                            If (((((uno_encoder / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) + Principal.motores.posicion_del_encoder - Principal.motores.motor_de_cuerpo_x(elementos)) > 0 And uno_encoder > 0 Then
                                                Principal.motores.coeficiente_de_curva(elementos) = (((((((uno_encoder / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) + Principal.motores.posicion_del_encoder - Principal.motores.motor_de_cuerpo_x(elementos)) * Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 2) / uno_encoder
                                            Else
                                                Principal.motores.coeficiente_de_curva(elementos) = 1

                                            End If
                                        End If
                                    End If
                                Catch
                                    Dim ert As Boolean = False
                                    ert = Nothing
                                End Try
                            End If
                        Next

                    End If

                    retardo_en_mm = Nothing

                    'Linea 1 de actuadores en el implemento
                    For elementos2 As Byte = 1 To 8
                        'calcula la posición de cada uno de los 8 elementos

                        'Cheque si está habilitado
                        If Principal.motores.motor_de_giro_de_eje_habilitado((1 + ((elementos2 - 1) * 4))) = True Then
                            Try
                                'Calcula la posición
                                'definir la coordenada central
                                'La coordenada central es coordenada implemento
                                'Calcula la posición
                                'hago la correccion de la coordenada y
                                If Principal.motores.motor_de_giro_de_eje_y((1 + ((elementos2 - 1) * 4))) < 0 Then
                                    met_dir = utiles.directVincenty(coordenada_implemento.latitud, coordenada_implemento.longitud, (bearing_implemento) Mod 360, Math.Abs(Principal.motores.motor_de_giro_de_eje_y((1 + ((elementos2 - 1) * 4))) / 1000))
                                    If Principal.es_centro(2) = False Then
                                        met_dir_0 = met_dir
                                        met_dir_2 = met_dir
                                    End If
                                Else
                                    If Principal.motores.motor_de_giro_de_eje_y((1 + ((elementos2 - 1) * 4))) = 0 Then
                                        met_dir.latitud = coordenada_implemento.latitud
                                        met_dir.longitud = coordenada_implemento.longitud
                                        met_dir.bearing = bearing_implemento
                                        If Principal.es_centro(2) = False Then
                                            met_dir_0.latitud = coordenada_implemento.latitud
                                            met_dir_0.longitud = coordenada_implemento.longitud
                                            met_dir_0.bearing = bearing_implemento
                                            met_dir_2.latitud = coordenada_implemento.latitud
                                            met_dir_2.longitud = coordenada_implemento.longitud
                                            met_dir_2.bearing = bearing_implemento
                                        End If
                                    Else
                                        met_dir = utiles.directVincenty(coordenada_implemento.latitud, coordenada_implemento.longitud, (bearing_implemento + 180), Math.Abs(Principal.motores.motor_de_cuerpo_y((1 + ((elementos2 - 1) * 4))) / 1000))
                                        If Principal.es_centro(2) = False Then
                                            met_dir_0 = met_dir
                                            met_dir_2 = met_dir
                                        End If
                                    End If
                                End If


                                'corregimos la coordenada x
                                If Principal.motores.motor_de_giro_de_eje_x((1 + ((elementos2 - 1) * 4))) < 0 Then
                                    met_dir = utiles.directVincenty(met_dir.latitud, met_dir.longitud, (bearing_implemento + 90) Mod 360, Math.Abs(Principal.motores.motor_de_giro_de_eje_x((1 + ((elementos2 - 1) * 4))) / 1000))
                                    If Principal.es_centro(2) = False Then
                                        met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_implemento + 90) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((1 + ((elementos2 - 1) * 4)))) / 1000) + (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((1 + ((elementos2 - 1) * 4))) / (1000 * 2))))
                                        met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_implemento + 90) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((1 + ((elementos2 - 1) * 4)))) / 1000) - (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((1 + ((elementos2 - 1) * 4))) / (1000 * 2))))
                                    End If
                                Else
                                    If Principal.motores.motor_de_giro_de_eje_x((1 + ((elementos2 - 1) * 4))) = 0 Then
                                        If Principal.es_centro(2) = False Then
                                            met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_implemento + 270) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((1 + ((elementos2 - 1) * 4)))) / 1000) - (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((1 + ((elementos2 - 1) * 4))) / (1000 * 2))))
                                            met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_implemento + 270) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((1 + ((elementos2 - 1) * 4)))) / 1000) + (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((1 + ((elementos2 - 1) * 4))) / (1000 * 2))))
                                        End If
                                    Else
                                        met_dir = utiles.directVincenty(met_dir.latitud, met_dir.longitud, (bearing_implemento + 270) Mod 360, Math.Abs(Principal.motores.motor_de_giro_de_eje_x((1 + ((elementos2 - 1) * 4))) / 1000))
                                        If Principal.es_centro(2) = False Then
                                            met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_implemento + 270) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((1 + ((elementos2 - 1) * 4)))) / 1000) - (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((1 + ((elementos2 - 1) * 4))) / (1000 * 2))))
                                            met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_implemento + 270) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((1 + ((elementos2 - 1) * 4)))) / 1000) + (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((1 + ((elementos2 - 1) * 4))) / (1000 * 2))))
                                        End If
                                    End If
                                End If
                                If IsNumeric(met_dir.longitud) And IsNumeric(met_dir.latitud) Then
                                    posiciones(1).Item((1 + ((elementos2 - 1) * 4)) + 88).X = met_dir.longitud
                                    posiciones(1).Item((1 + ((elementos2 - 1) * 4)) + 88).Y = met_dir.latitud
                                    If Principal.es_centro(2) = False Then
                                        posiciones(0).Item((1 + ((elementos2 - 1) * 4)) + 88).X = met_dir_0.longitud
                                        posiciones(0).Item((1 + ((elementos2 - 1) * 4)) + 88).Y = met_dir_0.latitud
                                        posiciones(2).Item((1 + ((elementos2 - 1) * 4)) + 88).X = met_dir_2.longitud
                                        posiciones(2).Item((1 + ((elementos2 - 1) * 4)) + 88).Y = met_dir_2.latitud
                                    End If
                                Else
                                    posiciones(1).Item((1 + ((elementos2 - 1) * 4)) + 88).X = coordenada_implemento.longitud
                                    posiciones(1).Item((1 + ((elementos2 - 1) * 4)) + 88).Y = coordenada_implemento.latitud
                                    If Principal.es_centro(2) = False Then
                                        posiciones(0).Item((1 + ((elementos2 - 1) * 4)) + 88).X = coordenada_implemento.longitud
                                        posiciones(0).Item((1 + ((elementos2 - 1) * 4)) + 88).Y = coordenada_implemento.latitud
                                        posiciones(2).Item((1 + ((elementos2 - 1) * 4)) + 88).X = coordenada_implemento.longitud
                                        posiciones(2).Item((1 + ((elementos2 - 1) * 4)) + 88).Y = coordenada_implemento.latitud
                                    End If
                                End If

                                Principal.motores.coeficiente_de_curva((1 + ((elementos2 - 1) * 4)) + 88) = 1

                                If Principal.numero_siete = Principal.autorizacion_siete And Principal.motores.correccion_curvas Then
                                    'If Principal.numero_siete = "66" And Principal.motores.correccion_curvas Then
                                    If tita > 0 Then
                                        If (((((uno_encoder / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) - Principal.motores.posicion_del_encoder + Principal.motores.motor_de_giro_de_eje_x((1 + ((elementos2 - 1) * 4)) + 88)) > 0 And uno_encoder > 0 Then
                                            Principal.motores.coeficiente_de_curva((1 + ((elementos2 - 1) * 4)) + 88) = (((((((uno_encoder / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) - Principal.motores.posicion_del_encoder + Principal.motores.motor_de_cuerpo_x((1 + ((elementos2 - 1) * 4)) + 88)) * Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 2) / uno_encoder
                                        Else
                                            Principal.motores.coeficiente_de_curva((1 + ((elementos2 - 1) * 4)) + 88) = 0

                                        End If
                                    End If
                                    If tita < 0 Then
                                        If (((((uno_encoder / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) + Principal.motores.posicion_del_encoder - Principal.motores.motor_de_giro_de_eje_x((1 + ((elementos2 - 1) * 4)) + 88)) > 0 And uno_encoder > 0 Then
                                            Principal.motores.coeficiente_de_curva((1 + ((elementos2 - 1) * 4)) + 88) = (((((((uno_encoder / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) + Principal.motores.posicion_del_encoder - Principal.motores.motor_de_cuerpo_x((1 + ((elementos2 - 1) * 4)) + 88)) * Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 2) / uno_encoder
                                        Else
                                            Principal.motores.coeficiente_de_curva((1 + ((elementos2 - 1) * 4)) + 88) = 0

                                        End If
                                    End If
                                End If

                            Catch ex As Exception
                                Dim sdsd As String = ex.Message
                                sdsd = Nothing
                            End Try
                        End If

                    Next

                    'Linea 2 de actuadores en el implemento
                    For elementos3 As Byte = 1 To 8
                        'calcula la posición de cada uno de los 8 elementos


                        'Cheque si está habilitado
                        If Principal.motores.motor_de_giro_de_eje_habilitado((2 + ((elementos3 - 1) * 4))) = True Then
                            Try
                                'Calcula la posición
                                'definir la coordenada central
                                'La coordenada central es coordenada implemento
                                'Calcula la posición
                                'hago la correccion de la coordenada y
                                If Principal.motores.motor_de_giro_de_eje_y((2 + ((elementos3 - 1) * 4))) < 0 Then
                                    met_dir = utiles.directVincenty(coordenada_implemento.latitud, coordenada_implemento.longitud, (bearing_implemento) Mod 360, Math.Abs(Principal.motores.motor_de_giro_de_eje_y((2 + ((elementos3 - 1) * 4))) / 1000))
                                    If Principal.es_centro(3) = False Then
                                        met_dir_0 = met_dir
                                        met_dir_2 = met_dir
                                    End If
                                Else
                                    If Principal.motores.motor_de_giro_de_eje_y((2 + ((elementos3 - 1) * 4))) = 0 Then
                                        met_dir.latitud = coordenada_implemento.latitud
                                        met_dir.longitud = coordenada_implemento.longitud
                                        met_dir.bearing = bearing_implemento
                                        If Principal.es_centro(3) = False Then
                                            met_dir_0.latitud = coordenada_implemento.latitud
                                            met_dir_0.longitud = coordenada_implemento.longitud
                                            met_dir_0.bearing = bearing_implemento
                                            met_dir_2.latitud = coordenada_implemento.latitud
                                            met_dir_2.longitud = coordenada_implemento.longitud
                                            met_dir_2.bearing = bearing_implemento
                                        End If
                                    Else
                                        met_dir = utiles.directVincenty(coordenada_implemento.latitud, coordenada_implemento.longitud, (bearing_implemento + 180), Math.Abs(Principal.motores.motor_de_cuerpo_y((2 + ((elementos3 - 1) * 4))) / 1000))
                                        If Principal.es_centro(3) = False Then
                                            met_dir_0 = met_dir
                                            met_dir_2 = met_dir
                                        End If
                                    End If
                                End If


                                'corregimos la coordenada x
                                If Principal.motores.motor_de_giro_de_eje_x((2 + ((elementos3 - 1) * 4))) < 0 Then
                                    met_dir = utiles.directVincenty(met_dir.latitud, met_dir.longitud, (bearing_implemento + 90) Mod 360, Math.Abs(Principal.motores.motor_de_giro_de_eje_x((2 + ((elementos3 - 1) * 4))) / 1000))
                                    If Principal.es_centro(3) = False Then
                                        met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_implemento + 90) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((2 + ((elementos3 - 1) * 4)))) / 1000) + (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((2 + ((elementos3 - 1) * 4))) / (1000 * 2))))
                                        met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_implemento + 90) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((2 + ((elementos3 - 1) * 4)))) / 1000) - (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((2 + ((elementos3 - 1) * 4))) / (1000 * 2))))
                                    End If
                                Else
                                    If Principal.motores.motor_de_giro_de_eje_x((2 + ((elementos3 - 1) * 4))) = 0 Then
                                        If Principal.es_centro(3) = False Then
                                            met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_implemento + 270) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((2 + ((elementos3 - 1) * 4)))) / 1000) - (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((2 + ((elementos3 - 1) * 4))) / (1000 * 2))))
                                            met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_implemento + 270) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((2 + ((elementos3 - 1) * 4)))) / 1000) + (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((2 + ((elementos3 - 1) * 4))) / (1000 * 2))))
                                        End If
                                    Else
                                        met_dir = utiles.directVincenty(met_dir.latitud, met_dir.longitud, (bearing_implemento + 270) Mod 360, Math.Abs(Principal.motores.motor_de_giro_de_eje_x((2 + ((elementos3 - 1) * 4))) / 1000))
                                        If Principal.es_centro(3) = False Then
                                            met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_implemento + 270) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((2 + ((elementos3 - 1) * 4)))) / 1000) - (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((2 + ((elementos3 - 1) * 4))) / (1000 * 2))))
                                            met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_implemento + 270) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((2 + ((elementos3 - 1) * 4)))) / 1000) + (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((2 + ((elementos3 - 1) * 4))) / (1000 * 2))))
                                        End If
                                    End If
                                End If
                                If IsNumeric(met_dir.longitud) And IsNumeric(met_dir.latitud) Then
                                    posiciones(1).Item((2 + ((elementos3 - 1) * 4)) + 88).X = met_dir.longitud
                                    posiciones(1).Item((2 + ((elementos3 - 1) * 4)) + 88).Y = met_dir.latitud
                                    If Principal.es_centro(3) = False Then
                                        posiciones(0).Item((2 + ((elementos3 - 1) * 4)) + 88).X = met_dir_0.longitud
                                        posiciones(0).Item((2 + ((elementos3 - 1) * 4)) + 88).Y = met_dir_0.latitud
                                        posiciones(2).Item((2 + ((elementos3 - 1) * 4)) + 88).X = met_dir_2.longitud
                                        posiciones(2).Item((2 + ((elementos3 - 1) * 4)) + 88).Y = met_dir_2.latitud
                                    End If
                                Else
                                    posiciones(1).Item((2 + ((elementos3 - 1) * 4)) + 88).X = coordenada_implemento.longitud
                                    posiciones(1).Item((2 + ((elementos3 - 1) * 4)) + 88).Y = coordenada_implemento.latitud
                                    If Principal.es_centro(3) = False Then
                                        posiciones(0).Item((2 + ((elementos3 - 1) * 4)) + 88).X = coordenada_implemento.longitud
                                        posiciones(0).Item((2 + ((elementos3 - 1) * 4)) + 88).Y = coordenada_implemento.latitud
                                        posiciones(2).Item((2 + ((elementos3 - 1) * 4)) + 88).X = coordenada_implemento.longitud
                                        posiciones(2).Item((2 + ((elementos3 - 1) * 4)) + 88).Y = coordenada_implemento.latitud
                                    End If
                                End If

                                Principal.motores.coeficiente_de_curva((2 + ((elementos3 - 1) * 4)) + 88) = 1

                                If Principal.numero_siete = Principal.autorizacion_siete And Principal.motores.correccion_curvas Then

                                    'If Principal.numero_siete = "66" And Principal.motores.correccion_curvas Then

                                    If tita > 0 Then
                                        If (((((uno_encoder / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) - Principal.motores.posicion_del_encoder + Principal.motores.motor_de_giro_de_eje_x((2 + ((elementos3 - 1) * 4)) + 88)) > 0 And uno_encoder > 0 Then
                                            Principal.motores.coeficiente_de_curva((2 + ((elementos3 - 1) * 4)) + 88) = (((((((uno_encoder / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) - Principal.motores.posicion_del_encoder + Principal.motores.motor_de_cuerpo_x((2 + ((elementos3 - 1) * 4)) + 88)) * Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 2) / uno_encoder
                                        Else
                                            Principal.motores.coeficiente_de_curva((2 + ((elementos3 - 1) * 4)) + 88) = 0

                                        End If
                                    End If
                                    If tita < 0 Then
                                        If (((((uno_encoder / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) + Principal.motores.posicion_del_encoder - Principal.motores.motor_de_giro_de_eje_x((2 + ((elementos3 - 1) * 4)) + 88)) > 0 And uno_encoder > 0 Then
                                            Principal.motores.coeficiente_de_curva((2 + ((elementos3 - 1) * 4)) + 88) = (((((((uno_encoder / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) + Principal.motores.posicion_del_encoder - Principal.motores.motor_de_cuerpo_x((2 + ((elementos3 - 1) * 4)) + 88)) * Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 2) / uno_encoder
                                        Else
                                            Principal.motores.coeficiente_de_curva((2 + ((elementos3 - 1) * 4)) + 88) = 0

                                        End If
                                    End If
                                End If
                            Catch
                            End Try
                        End If

                    Next

                    'Linea 3 de actuadores en el implemento
                    For elementos4 As Byte = 1 To 8
                        'calcula la posición de cada uno de los 8 elementos

                        'Cheque si está habilitado
                        If Principal.motores.motor_de_giro_de_eje_habilitado((3 + ((elementos4 - 1) * 4))) = True Then

                            Try
                                'Calcula la posición
                                'definir la coordenada central
                                'La coordenada central es coordenada implemento
                                'Calcula la posición
                                'hago la correccion de la coordenada y
                                If Principal.motores.motor_de_giro_de_eje_y((3 + ((elementos4 - 1) * 4))) < 0 Then
                                    met_dir = utiles.directVincenty(coordenada_implemento.latitud, coordenada_implemento.longitud, (bearing_implemento) Mod 360, Math.Abs(Principal.motores.motor_de_giro_de_eje_y((3 + ((elementos4 - 1) * 4))) / 1000))
                                    If Principal.es_centro(4) = False Then
                                        met_dir_0 = met_dir
                                        met_dir_2 = met_dir
                                    End If
                                Else
                                    If Principal.motores.motor_de_giro_de_eje_y((3 + ((elementos4 - 1) * 4))) = 0 Then
                                        met_dir.latitud = coordenada_implemento.latitud
                                        met_dir.longitud = coordenada_implemento.longitud
                                        met_dir.bearing = bearing_implemento
                                        If Principal.es_centro(4) = False Then
                                            met_dir_0.latitud = coordenada_implemento.latitud
                                            met_dir_0.longitud = coordenada_implemento.longitud
                                            met_dir_0.bearing = bearing_implemento
                                            met_dir_2.latitud = coordenada_implemento.latitud
                                            met_dir_2.longitud = coordenada_implemento.longitud
                                            met_dir_2.bearing = bearing_implemento
                                        End If
                                    Else
                                        met_dir = utiles.directVincenty(coordenada_implemento.latitud, coordenada_implemento.longitud, (bearing_implemento + 180), Math.Abs(Principal.motores.motor_de_cuerpo_y((3 + ((elementos4 - 1) * 4))) / 1000))
                                        If Principal.es_centro(4) = False Then
                                            met_dir_0 = met_dir
                                            met_dir_2 = met_dir
                                        End If
                                    End If
                                End If


                                'corregimos la coordenada x
                                If Principal.motores.motor_de_giro_de_eje_x((3 + ((elementos4 - 1) * 4))) < 0 Then
                                    met_dir = utiles.directVincenty(met_dir.latitud, met_dir.longitud, (bearing_implemento + 90) Mod 360, Math.Abs(Principal.motores.motor_de_giro_de_eje_x((3 + ((elementos4 - 1) * 4))) / 1000))
                                    If Principal.es_centro(4) = False Then
                                        If Principal.es_centro(4) = False Then
                                            met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_implemento + 90) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((3 + ((elementos4 - 1) * 4)))) / 1000) + (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((3 + ((elementos4 - 1) * 4))) / (1000 * 2))))
                                            met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_implemento + 90) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((3 + ((elementos4 - 1) * 4)))) / 1000) - (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((3 + ((elementos4 - 1) * 4))) / (1000 * 2))))
                                        End If
                                    End If
                                Else
                                    If Principal.motores.motor_de_giro_de_eje_x((3 + ((elementos4 - 1) * 4))) = 0 Then
                                        If Principal.es_centro(4) = False Then
                                            If Principal.es_centro(4) = False Then
                                                met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_implemento + 270) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((3 + ((elementos4 - 1) * 4)))) / 1000) + (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((3 + ((elementos4 - 1) * 4))) / (1000 * 2))))
                                                met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_implemento + 270) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((3 + ((elementos4 - 1) * 4)))) / 1000) - (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((3 + ((elementos4 - 1) * 4))) / (1000 * 2))))
                                            End If
                                        End If
                                    Else
                                        met_dir = utiles.directVincenty(met_dir.latitud, met_dir.longitud, (bearing_implemento + 270) Mod 360, Math.Abs(Principal.motores.motor_de_giro_de_eje_x((3 + ((elementos4 - 1) * 4))) / 1000))
                                        If Principal.es_centro(4) = False Then
                                            If Principal.es_centro(4) = False Then
                                                met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_implemento + 270) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((3 + ((elementos4 - 1) * 4)))) / 1000) + (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((3 + ((elementos4 - 1) * 4))) / (1000 * 2))))
                                                met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_implemento + 270) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((3 + ((elementos4 - 1) * 4)))) / 1000) - (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((3 + ((elementos4 - 1) * 4))) / (1000 * 2))))
                                            End If
                                        End If
                                    End If
                                End If
                                If IsNumeric(met_dir.longitud) And IsNumeric(met_dir.latitud) Then
                                    posiciones(1).Item((3 + ((elementos4 - 1) * 4)) + 88).X = met_dir.longitud
                                    posiciones(1).Item((3 + ((elementos4 - 1) * 4)) + 88).Y = met_dir.latitud
                                    If Principal.es_centro(4) = False Then
                                        posiciones(0).Item((3 + ((elementos4 - 1) * 4)) + 88).X = met_dir_0.longitud
                                        posiciones(0).Item((3 + ((elementos4 - 1) * 4)) + 88).Y = met_dir_0.latitud
                                        posiciones(2).Item((3 + ((elementos4 - 1) * 4)) + 88).X = met_dir_2.longitud
                                        posiciones(2).Item((3 + ((elementos4 - 1) * 4)) + 88).Y = met_dir_2.latitud
                                    End If
                                Else
                                    posiciones(1).Item((3 + ((elementos4 - 1) * 4)) + 88).X = coordenada_implemento.longitud
                                    posiciones(1).Item((3 + ((elementos4 - 1) * 4)) + 88).Y = coordenada_implemento.latitud
                                    If Principal.es_centro(4) = False Then
                                        posiciones(0).Item((3 + ((elementos4 - 1) * 4)) + 88).X = coordenada_implemento.longitud
                                        posiciones(0).Item((3 + ((elementos4 - 1) * 4)) + 88).Y = coordenada_implemento.latitud
                                        posiciones(2).Item((3 + ((elementos4 - 1) * 4)) + 88).X = coordenada_implemento.longitud
                                        posiciones(2).Item((3 + ((elementos4 - 1) * 4)) + 88).Y = coordenada_implemento.latitud
                                    End If
                                End If

                                Principal.motores.coeficiente_de_curva((3 + ((elementos4 - 1) * 4)) + 88) = 1

                                If Principal.numero_siete = Principal.autorizacion_siete And Principal.motores.correccion_curvas Then
                                    'If Principal.numero_siete = "66" And Principal.motores.correccion_curvas Then
                                    If tita > 0 Then
                                        If (((((uno_encoder / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) - Principal.motores.posicion_del_encoder + Principal.motores.motor_de_giro_de_eje_x((3 + ((elementos4 - 1) * 4)) + 88)) > 0 And uno_encoder > 0 Then
                                            Principal.motores.coeficiente_de_curva((3 + ((elementos4 - 1) * 4)) + 88) = (((((((uno_encoder / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) - Principal.motores.posicion_del_encoder + Principal.motores.motor_de_cuerpo_x((3 + ((elementos4 - 1) * 4)) + 88)) * Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 2) / uno_encoder
                                        Else
                                            Principal.motores.coeficiente_de_curva((3 + ((elementos4 - 1) * 4)) + 88) = 0
                                        End If
                                    End If
                                    If tita < 0 Then
                                        If (((((uno_encoder / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) + Principal.motores.posicion_del_encoder - Principal.motores.motor_de_giro_de_eje_x((3 + ((elementos4 - 1) * 4)) + 88)) > 0 And uno_encoder > 0 Then
                                            Principal.motores.coeficiente_de_curva((3 + ((elementos4 - 1) * 4)) + 88) = (((((((uno_encoder / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) + Principal.motores.posicion_del_encoder - Principal.motores.motor_de_cuerpo_x((3 + ((elementos4 - 1) * 4)) + 88)) * Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 2) / uno_encoder
                                        Else
                                            Principal.motores.coeficiente_de_curva((3 + ((elementos4 - 1) * 4)) + 88) = 0
                                        End If
                                    End If
                                End If

                            Catch
                            End Try
                        End If

                    Next

                    'Linea 4 de actuadores en el implemento
                    For elementos5 As Byte = 1 To 8
                        'calcula la posición de cada uno de los 8 elementos 

                        'Cheque si está habilitado
                        If Principal.motores.motor_de_giro_de_eje_habilitado((4 + ((elementos5 - 1) * 4))) = True Then
                            Try
                                'Calcula la posición
                                'definir la coordenada central
                                'La coordenada central es coordenada implemento
                                'Calcula la posición
                                'hago la correccion de la coordenada y
                                If Principal.motores.motor_de_giro_de_eje_y((4 + ((elementos5 - 1) * 4))) < 0 Then
                                    met_dir = utiles.directVincenty(coordenada_implemento.latitud, coordenada_implemento.longitud, (bearing_implemento) Mod 360, Math.Abs(Principal.motores.motor_de_giro_de_eje_y((4 + ((elementos5 - 1) * 4))) / 1000))
                                    If Principal.es_centro(5) = False Then
                                        met_dir_0 = met_dir
                                        met_dir_2 = met_dir
                                    End If
                                Else
                                    If Principal.motores.motor_de_giro_de_eje_y((4 + ((elementos5 - 1) * 4))) = 0 Then
                                        met_dir.latitud = coordenada_implemento.latitud
                                        met_dir.longitud = coordenada_implemento.longitud
                                        met_dir.bearing = bearing_implemento
                                        If Principal.es_centro(5) = False Then
                                            met_dir_0.latitud = coordenada_implemento.latitud
                                            met_dir_0.longitud = coordenada_implemento.longitud
                                            met_dir_0.bearing = bearing_implemento
                                            met_dir_2.latitud = coordenada_implemento.latitud
                                            met_dir_2.longitud = coordenada_implemento.longitud
                                            met_dir_2.bearing = bearing_implemento
                                        End If
                                    Else
                                        met_dir = utiles.directVincenty(coordenada_implemento.latitud, coordenada_implemento.longitud, (bearing_implemento + 180), Math.Abs(Principal.motores.motor_de_cuerpo_y((4 + ((elementos5 - 1) * 4))) / 1000))
                                        If Principal.es_centro(5) = False Then
                                            met_dir_0 = met_dir
                                            met_dir_2 = met_dir
                                        End If
                                    End If
                                End If


                                'corregimos la coordenada x
                                If Principal.motores.motor_de_giro_de_eje_x((4 + ((elementos5 - 1) * 4))) < 0 Then
                                    met_dir = utiles.directVincenty(met_dir.latitud, met_dir.longitud, (bearing_implemento + 90) Mod 360, Math.Abs(Principal.motores.motor_de_giro_de_eje_x((4 + ((elementos5 - 1) * 4))) / 1000))
                                    If Principal.es_centro(5) = False Then
                                        If Principal.es_centro(4) = False Then
                                            met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_implemento + 90) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((4 + ((elementos5 - 1) * 4)))) / 1000) + (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((4 + ((elementos5 - 1) * 4))) / (1000 * 2))))
                                            met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_implemento + 90) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((4 + ((elementos5 - 1) * 4)))) / 1000) - (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((4 + ((elementos5 - 1) * 4))) / (1000 * 2))))
                                        End If
                                    End If
                                Else
                                    If Principal.motores.motor_de_giro_de_eje_x((4 + ((elementos5 - 1) * 4))) = 0 Then
                                        If Principal.es_centro(5) = False Then
                                            met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_implemento + 270) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((4 + ((elementos5 - 1) * 4)))) / 1000) + (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((4 + ((elementos5 - 1) * 4))) / (1000 * 2))))
                                            met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_implemento + 270) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((4 + ((elementos5 - 1) * 4)))) / 1000) - (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((4 + ((elementos5 - 1) * 4))) / (1000 * 2))))
                                        End If
                                    Else
                                        met_dir = utiles.directVincenty(met_dir.latitud, met_dir.longitud, (bearing_implemento + 270) Mod 360, Math.Abs(Principal.motores.motor_de_giro_de_eje_x((4 + ((elementos5 - 1) * 4))) / 1000))
                                        If Principal.es_centro(5) = False Then
                                            met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_implemento + 270) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((4 + ((elementos5 - 1) * 4)))) / 1000) + (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((4 + ((elementos5 - 1) * 4))) / (1000 * 2))))
                                            met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_implemento + 270) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((4 + ((elementos5 - 1) * 4)))) / 1000) - (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((4 + ((elementos5 - 1) * 4))) / (1000 * 2))))
                                        End If
                                    End If
                                End If
                                If IsNumeric(met_dir.longitud) And IsNumeric(met_dir.latitud) Then
                                    posiciones(1).Item((4 + ((elementos5 - 1) * 4)) + 88).X = met_dir.longitud
                                    posiciones(1).Item((4 + ((elementos5 - 1) * 4)) + 88).Y = met_dir.latitud
                                    If Principal.es_centro(5) = False Then
                                        posiciones(0).Item((4 + ((elementos5 - 1) * 4)) + 88).X = met_dir_0.longitud
                                        posiciones(0).Item((4 + ((elementos5 - 1) * 4)) + 88).Y = met_dir_0.latitud
                                        posiciones(2).Item((4 + ((elementos5 - 1) * 4)) + 88).X = met_dir_2.longitud
                                        posiciones(2).Item((4 + ((elementos5 - 1) * 4)) + 88).Y = met_dir_2.latitud
                                    End If
                                Else
                                    posiciones(1).Item((4 + ((elementos5 - 1) * 4)) + 88).X = coordenada_implemento.longitud
                                    posiciones(1).Item((4 + ((elementos5 - 1) * 4)) + 88).Y = coordenada_implemento.latitud
                                    If Principal.es_centro(5) = False Then
                                        posiciones(0).Item((4 + ((elementos5 - 1) * 4)) + 88).X = coordenada_implemento.longitud
                                        posiciones(0).Item((4 + ((elementos5 - 1) * 4)) + 88).Y = coordenada_implemento.latitud
                                        posiciones(2).Item((4 + ((elementos5 - 1) * 4)) + 88).X = coordenada_implemento.longitud
                                        posiciones(2).Item((4 + ((elementos5 - 1) * 4)) + 88).Y = coordenada_implemento.latitud
                                    End If
                                End If

                                Principal.motores.coeficiente_de_curva((4 + ((elementos5 - 1) * 4)) + 88) = 1

                                If Principal.numero_siete = Principal.autorizacion_siete And Principal.motores.correccion_curvas Then
                                    'If Principal.numero_siete = "66" And Principal.motores.correccion_curvas Then
                                    If tita > 0 Then
                                        If (((((uno_encoder / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) - Principal.motores.posicion_del_encoder + Principal.motores.motor_de_giro_de_eje_x((4 + ((elementos5 - 1) * 4)) + 88)) > 0 And uno_encoder > 0 Then
                                            Principal.motores.coeficiente_de_curva((4 + ((elementos5 - 1) * 4)) + 88) = (((((((uno_encoder / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) - Principal.motores.posicion_del_encoder + Principal.motores.motor_de_cuerpo_x((4 + ((elementos5 - 1) * 4)) + 88)) * Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 2) / uno_encoder
                                        Else
                                            Principal.motores.coeficiente_de_curva((4 + ((elementos5 - 1) * 4)) + 88) = 0
                                        End If
                                    End If
                                    If tita < 0 Then
                                        If (((((uno_encoder / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) + Principal.motores.posicion_del_encoder - Principal.motores.motor_de_giro_de_eje_x((4 + ((elementos5 - 1) * 4)) + 88)) > 0 And uno_encoder > 0 Then
                                            Principal.motores.coeficiente_de_curva((4 + ((elementos5 - 1) * 4)) + 88) = (((((((uno_encoder / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 1000) + Principal.motores.posicion_del_encoder - Principal.motores.motor_de_cuerpo_x((4 + ((elementos5 - 1) * 4)) + 88)) * Math.Sin(utiles.grados_a_radianes(Math.Abs(tita)))) * 2) / uno_encoder
                                        Else
                                            Principal.motores.coeficiente_de_curva((4 + ((elementos5 - 1) * 4)) + 88) = 0
                                        End If
                                    End If
                                End If

                            Catch
                            End Try
                        End If

                    Next
                    dist_encoder = Nothing
                    tita = Nothing
                    uno_encoder = Nothing
                    coordenada_corregida_temporal = Nothing
                    met_dir = Nothing
                    met_dir_0 = Nothing
                    met_dir_2 = Nothing

                Else

                    'Si no tiene implemento
                    '--------------




                    'Si tiene tractor
                    Dim coordenada_corregida_temporal As New Coordinate
                    Dim met_dir As New metodo_directo
                    Dim met_dir_0 As New metodo_directo
                    Dim met_dir_2 As New metodo_directo
                    Dim met_dir_4 As New metodo_directo

                    'prepara los valores del grafico de ancho de maquina a la altura de la
                    'ultima linea de cuerpos
                    If Principal.autorizacion_variable = Principal.dosificacion_variable And (Principal.motores.hilera_uno_habilitada = True Or Principal.motores.hilera_dos_habilitada = True) Then
                        Dim corr2 As New metodo_directo
                        If Principal.motores.hilera_uno_habilitada = True Then
                            Dim dist_uno As New Double
                            If Math.Abs(y_de_la_hilera_uno) > 0 Then
                                dist_uno = y_de_la_hilera_uno / 1000
                            Else
                                dist_uno = 0
                            End If
                            If dist_uno < 0 Then
                                corr2 = utiles.directVincenty(TRP.latitud, TRP.longitud, (TB) Mod 360, dist_uno)
                            Else
                                If dist_uno = 0 Then
                                    corr2.latitud = TRP.latitud
                                    corr2.longitud = TRP.longitud
                                    corr2.bearing = TB
                                Else
                                    corr2 = utiles.directVincenty(TRP.latitud, TRP.longitud, (TB + 180) Mod 360, dist_uno)
                                End If
                            End If
                            dist_uno = Nothing
                        Else
                            Dim dist_uno As New Double
                            If Math.Abs(y_de_la_hilera_dos) > 0 Then
                                dist_uno = y_de_la_hilera_dos / 1000
                            Else
                                dist_uno = 0
                            End If
                            If dist_uno > 0 Then
                                corr2 = utiles.directVincenty(TRP.latitud, TRP.longitud, (TB), dist_uno)
                            Else
                                If dist_uno = 0 Then
                                    corr2.latitud = TRP.latitud
                                    corr2.longitud = TRP.longitud
                                    corr2.bearing = TB
                                Else
                                    corr2 = utiles.directVincenty(TRP.latitud, TRP.longitud, (TB + 180) Mod 360, dist_uno)
                                End If
                            End If
                            dist_uno = Nothing
                        End If
                        coordenada_tractor_grafico.latitud = corr2.latitud
                        coordenada_tractor_grafico.longitud = corr2.longitud
                        corr2 = Nothing
                    Else
                        coordenada_tractor_grafico.latitud = TRP.latitud
                        coordenada_tractor_grafico.longitud = TRP.longitud
                    End If
                    'hasta aca

                    If Principal.motores.una_hilera = True Or (Principal.motores.una_hilera = False And (Principal.motores.hilera_uno_habilitada = True And Principal.motores.hilera_dos_habilitada = True)) Then
                        For elementos As Byte = 1 To Principal.motores.cantidad_motores
                            'calcula la posición de cada uno de los 90 elementos de
                            'cada uno de los 5 insumos

                            'Chequea si está habilitado
                            If Principal.motores.motor_habilitado(elementos) = True Then
                                Try
                                    'definir la coordenada central
                                    'La coordenada central es coordenada implemento
                                    'Calcula la posición
                                    'hago la correccion de la coordenada y



                                    met_dir_4.latitud = coordenada_tractor.latitud
                                    met_dir_4.longitud = coordenada_tractor.longitud
                                    met_dir_4.bearing = bearing_tractor

                                    If Principal.motores.motor_de_cuerpo_y(elementos) < 0 Then
                                        met_dir = utiles.directVincenty(coordenada_tractor.latitud, coordenada_tractor.longitud, (bearing_tractor + 180) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_y(elementos) / 1000))
                                        If Principal.es_centro(1) = False Then
                                            met_dir_0 = met_dir
                                            met_dir_2 = met_dir
                                        End If
                                    Else
                                        If Principal.motores.motor_de_cuerpo_y(elementos) = 0 Then
                                            met_dir.latitud = coordenada_tractor.latitud
                                            met_dir.longitud = coordenada_tractor.longitud
                                            met_dir.bearing = bearing_tractor
                                            If Principal.es_centro(1) = False Then
                                                met_dir_0.latitud = coordenada_tractor.latitud
                                                met_dir_0.longitud = coordenada_tractor.longitud
                                                met_dir_0.bearing = bearing_tractor
                                                met_dir_2.latitud = coordenada_tractor.latitud
                                                met_dir_2.longitud = coordenada_tractor.longitud
                                                met_dir_2.bearing = bearing_tractor
                                            End If
                                        Else
                                            met_dir = utiles.directVincenty(coordenada_tractor.latitud, coordenada_tractor.longitud, (bearing_tractor) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_y(elementos) / 1000))
                                            If Principal.es_centro(1) = False Then
                                                met_dir_0 = met_dir
                                                met_dir_2 = met_dir
                                            End If
                                        End If
                                    End If


                                    'corregimos la coordenada x

                                    If Principal.motores.motor_de_cuerpo_x(elementos) < 0 Then
                                        met_dir = utiles.directVincenty(met_dir.latitud, met_dir.longitud, (bearing_tractor + 270) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000))
                                        met_dir_4 = utiles.directVincenty(met_dir_4.latitud, met_dir_4.longitud, (bearing_tractor + 270) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000))
                                        If Principal.es_centro(1) = False Then
                                            met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_tractor + 270) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000) + Math.Abs((Principal.motores.motor_de_cuerpo_ancho_de_trabajo(elementos)) / (1000 * 2)))
                                            met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_tractor + 270) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000) - Math.Abs((Principal.motores.motor_de_cuerpo_ancho_de_trabajo(elementos)) / (1000 * 2)))
                                        End If
                                    Else
                                        If Principal.motores.motor_de_cuerpo_x(elementos) = 0 Then
                                            If Principal.es_centro(1) = False Then
                                                met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_tractor + 90) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000) - Math.Abs((Principal.motores.motor_de_cuerpo_ancho_de_trabajo(elementos)) / (1000 * 2)))
                                                met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_tractor + 90) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000) + Math.Abs((Principal.motores.motor_de_cuerpo_ancho_de_trabajo(elementos)) / (1000 * 2)))
                                            End If
                                        Else
                                            met_dir = utiles.directVincenty(met_dir.latitud, met_dir.longitud, (bearing_tractor + 90) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000))
                                            met_dir_4 = utiles.directVincenty(met_dir_4.latitud, met_dir_4.longitud, (bearing_tractor + 90) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000))
                                            If Principal.es_centro(1) = False Then
                                                met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_tractor + 90) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000) - Math.Abs((Principal.motores.motor_de_cuerpo_ancho_de_trabajo(elementos)) / (1000 * 2)))
                                                met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_tractor + 90) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000) + Math.Abs((Principal.motores.motor_de_cuerpo_ancho_de_trabajo(elementos)) / (1000 * 2)))
                                            End If
                                        End If
                                    End If
                                    If IsNumeric(met_dir.longitud) And IsNumeric(met_dir.latitud) Then
                                        posiciones(1).Item(elementos).X = met_dir.longitud
                                        posiciones(1).Item(elementos).Y = met_dir.latitud

                                        posiciones(3).Item(elementos).X = met_dir_4.longitud
                                        posiciones(3).Item(elementos).Y = met_dir_4.latitud


                                        If Principal.es_centro(1) = False Then
                                            posiciones(0).Item(elementos).X = met_dir_0.longitud
                                            posiciones(0).Item(elementos).Y = met_dir_0.latitud
                                            posiciones(2).Item(elementos).X = met_dir_2.longitud
                                            posiciones(2).Item(elementos).Y = met_dir_2.latitud
                                        End If
                                    Else
                                        posiciones(1).Item(elementos).X = coordenada_tractor.longitud
                                        posiciones(1).Item(elementos).Y = coordenada_tractor.latitud

                                        posiciones(3).Item(elementos).X = coordenada_tractor.longitud
                                        posiciones(3).Item(elementos).Y = coordenada_tractor.latitud
                                        If Principal.es_centro(1) = False Then
                                            posiciones(0).Item(elementos).X = coordenada_tractor.longitud
                                            posiciones(0).Item(elementos).Y = coordenada_tractor.latitud
                                            posiciones(2).Item(elementos).X = coordenada_tractor.longitud
                                            posiciones(2).Item(elementos).Y = coordenada_tractor.latitud
                                        End If
                                    End If
                                    'Principal.motores.motor_de_cuerpo_x
                                    'Principal.motores.motor_de_cuerpo_y
                                    'Principal.motores.motor_de_cuerpo_ancho_de_trabajo

                                    Principal.motores.coeficiente_de_curva(elementos) = 1
                                    If Principal.numero_siete = Principal.autorizacion_siete And Principal.motores.correccion_curvas Then
                                        'If Principal.numero_siete = "66" And Principal.motores.correccion_curvas Then
                                        If titat < 0 Then
                                            If (((((uno_encoder2 / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 1000) - Principal.motores.posicion_del_encoder + Principal.motores.motor_de_cuerpo_x(elementos)) > 0 And uno_encoder2 > 0 Then
                                                Principal.motores.coeficiente_de_curva(elementos) = (((((((uno_encoder2 / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 1000) - Principal.motores.posicion_del_encoder + Principal.motores.motor_de_cuerpo_x(elementos)) * Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 2) / uno_encoder2
                                            Else
                                                Principal.motores.coeficiente_de_curva(elementos) = 0

                                            End If
                                        End If
                                        If titat > 0 Then
                                            If (((((uno_encoder2 / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 1000) + Principal.motores.posicion_del_encoder - Principal.motores.motor_de_cuerpo_x(elementos)) > 0 And uno_encoder2 > 0 Then
                                                Principal.motores.coeficiente_de_curva(elementos) = (((((((uno_encoder2 / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 1000) + Principal.motores.posicion_del_encoder - Principal.motores.motor_de_cuerpo_x(elementos)) * Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 2) / uno_encoder2
                                            Else
                                                Principal.motores.coeficiente_de_curva(elementos) = 0

                                            End If
                                        End If
                                    End If

                                Catch
                                End Try
                            End If
                        Next

                    Else

                        For elementos As Byte = 1 To Principal.motores.cantidad_motores
                            'calcula la posición de cada uno de los 90 elementos de
                            'cada uno de los 5 insumos

                            'Chequea si está habilitado
                            If Principal.motores.motor_habilitado(elementos) = True Then
                                Try
                                    'definir la coordenada central
                                    'La coordenada central es coordenada implemento
                                    'Calcula la posición
                                    'hago la correccion de la coordenada y



                                    met_dir_4.latitud = coordenada_tractor.latitud
                                    met_dir_4.longitud = coordenada_tractor.longitud
                                    met_dir_4.bearing = bearing_tractor

                                    If Principal.motores.motor_de_cuerpo_y(elementos) < 0 Then
                                        met_dir = utiles.directVincenty(coordenada_tractor.latitud, coordenada_tractor.longitud, (bearing_tractor + 180) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_y(elementos) / 1000))
                                        If Principal.es_centro(1) = False Then
                                            met_dir_0 = met_dir
                                            met_dir_2 = met_dir
                                        End If
                                    Else
                                        If Principal.motores.motor_de_cuerpo_y(elementos) = 0 Then
                                            met_dir.latitud = coordenada_tractor.latitud
                                            met_dir.longitud = coordenada_tractor.longitud
                                            met_dir.bearing = bearing_tractor
                                            If Principal.es_centro(1) = False Then
                                                met_dir_0.latitud = coordenada_tractor.latitud
                                                met_dir_0.longitud = coordenada_tractor.longitud
                                                met_dir_0.bearing = bearing_tractor
                                                met_dir_2.latitud = coordenada_tractor.latitud
                                                met_dir_2.longitud = coordenada_tractor.longitud
                                                met_dir_2.bearing = bearing_tractor
                                            End If
                                        Else
                                            met_dir = utiles.directVincenty(coordenada_tractor.latitud, coordenada_tractor.longitud, (bearing_tractor) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_y(elementos) / 1000))
                                            If Principal.es_centro(1) = False Then
                                                met_dir_0 = met_dir
                                                met_dir_2 = met_dir
                                            End If
                                        End If
                                    End If


                                    'corregimos la coordenada x

                                    If Principal.motores.motor_de_cuerpo_x(elementos) < 0 Then
                                        met_dir = utiles.directVincenty(met_dir.latitud, met_dir.longitud, (bearing_tractor + 270) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000))
                                        met_dir_4 = utiles.directVincenty(met_dir_4.latitud, met_dir_4.longitud, (bearing_tractor + 270) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000))
                                        If Principal.es_centro(1) = False Then
                                            met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_tractor + 270) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000) + Math.Abs((Principal.motores.motor_de_cuerpo_ancho_de_trabajo(elementos) * 2) / (1000 * 2)))
                                            met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_tractor + 270) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000) - Math.Abs((Principal.motores.motor_de_cuerpo_ancho_de_trabajo(elementos) * 2) / (1000 * 2)))
                                        End If
                                    Else
                                        If Principal.motores.motor_de_cuerpo_x(elementos) = 0 Then
                                            If Principal.es_centro(1) = False Then
                                                met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_tractor + 90) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000) - Math.Abs((Principal.motores.motor_de_cuerpo_ancho_de_trabajo(elementos) * 2) / (1000 * 2)))
                                                met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_tractor + 90) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000) + Math.Abs((Principal.motores.motor_de_cuerpo_ancho_de_trabajo(elementos) * 2) / (1000 * 2)))
                                            End If
                                        Else
                                            met_dir = utiles.directVincenty(met_dir.latitud, met_dir.longitud, (bearing_tractor + 90) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000))
                                            met_dir_4 = utiles.directVincenty(met_dir_4.latitud, met_dir_4.longitud, (bearing_tractor + 90) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000))
                                            If Principal.es_centro(1) = False Then
                                                met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_tractor + 90) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000) - Math.Abs((Principal.motores.motor_de_cuerpo_ancho_de_trabajo(elementos) * 2) / (1000 * 2)))
                                                met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_tractor + 90) Mod 360, Math.Abs(Principal.motores.motor_de_cuerpo_x(elementos) / 1000) + Math.Abs((Principal.motores.motor_de_cuerpo_ancho_de_trabajo(elementos) * 2) / (1000 * 2)))
                                            End If
                                        End If
                                    End If
                                    If IsNumeric(met_dir.longitud) And IsNumeric(met_dir.latitud) Then
                                        posiciones(1).Item(elementos).X = met_dir.longitud
                                        posiciones(1).Item(elementos).Y = met_dir.latitud

                                        posiciones(3).Item(elementos).X = met_dir_4.longitud
                                        posiciones(3).Item(elementos).Y = met_dir_4.latitud


                                        If Principal.es_centro(1) = False Then
                                            posiciones(0).Item(elementos).X = met_dir_0.longitud
                                            posiciones(0).Item(elementos).Y = met_dir_0.latitud
                                            posiciones(2).Item(elementos).X = met_dir_2.longitud
                                            posiciones(2).Item(elementos).Y = met_dir_2.latitud
                                        End If
                                    Else
                                        posiciones(1).Item(elementos).X = coordenada_tractor.longitud
                                        posiciones(1).Item(elementos).Y = coordenada_tractor.latitud

                                        posiciones(3).Item(elementos).X = coordenada_tractor.longitud
                                        posiciones(3).Item(elementos).Y = coordenada_tractor.latitud
                                        If Principal.es_centro(1) = False Then
                                            posiciones(0).Item(elementos).X = coordenada_tractor.longitud
                                            posiciones(0).Item(elementos).Y = coordenada_tractor.latitud
                                            posiciones(2).Item(elementos).X = coordenada_tractor.longitud
                                            posiciones(2).Item(elementos).Y = coordenada_tractor.latitud
                                        End If
                                    End If
                                    'Principal.motores.motor_de_cuerpo_x
                                    'Principal.motores.motor_de_cuerpo_y
                                    'Principal.motores.motor_de_cuerpo_ancho_de_trabajo

                                    Principal.motores.coeficiente_de_curva(elementos) = 1

                                    If Principal.numero_siete = Principal.autorizacion_siete And Principal.motores.correccion_curvas Then
                                        'If Principal.numero_siete = "66" And Principal.motores.correccion_curvas Then
                                        If titat < 0 Then
                                            If (((((uno_encoder2 / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 1000) - Principal.motores.posicion_del_encoder + Principal.motores.motor_de_cuerpo_x(elementos)) > 0 And uno_encoder2 > 0 Then
                                                Principal.motores.coeficiente_de_curva(elementos) = (((((((uno_encoder2 / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 1000) - Principal.motores.posicion_del_encoder + Principal.motores.motor_de_cuerpo_x(elementos)) * Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 2) / uno_encoder2
                                            Else
                                                Principal.motores.coeficiente_de_curva(elementos) = 0

                                            End If
                                        End If
                                        If titat > 0 Then
                                            If (((((uno_encoder2 / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 1000) + Principal.motores.posicion_del_encoder - Principal.motores.motor_de_cuerpo_x(elementos)) > 0 And uno_encoder2 > 0 Then
                                                Principal.motores.coeficiente_de_curva(elementos) = (((((((uno_encoder2 / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 1000) + Principal.motores.posicion_del_encoder - Principal.motores.motor_de_cuerpo_x(elementos)) * Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 2) / uno_encoder2
                                            Else
                                                Principal.motores.coeficiente_de_curva(elementos) = 0

                                            End If
                                        End If
                                    End If

                                Catch
                                End Try
                            End If
                        Next

                    End If

                    'Linea 1 de actuadores en el implemento
                    For elementos2 As Byte = 1 To 8
                        'calcula la posición de cada uno de los 8 elementos

                        'Cheque si está habilitado
                        If Principal.motores.motor_de_giro_de_eje_habilitado((1 + ((elementos2 - 1) * 4))) = True Then
                            Try
                                'Calcula la posición
                                'definir la coordenada central
                                'La coordenada central es coordenada implemento
                                'Calcula la posición
                                'hago la correccion de la coordenada y
                                If Principal.motores.motor_de_giro_de_eje_y((1 + ((elementos2 - 1) * 4))) < 0 Then
                                    met_dir = utiles.directVincenty(coordenada_tractor.latitud, coordenada_tractor.longitud, (bearing_tractor + 180) Mod 360, Math.Abs(Principal.motores.motor_de_giro_de_eje_y((1 + ((elementos2 - 1) * 4))) / 1000))
                                    If Principal.es_centro(2) = False Then
                                        met_dir_0 = met_dir
                                        met_dir_2 = met_dir
                                    End If
                                Else
                                    If Principal.motores.motor_de_giro_de_eje_y((1 + ((elementos2 - 1) * 4))) = 0 Then
                                        met_dir.latitud = coordenada_tractor.latitud
                                        met_dir.longitud = coordenada_tractor.longitud
                                        met_dir.bearing = bearing_tractor
                                        If Principal.es_centro(2) = False Then
                                            met_dir_0.latitud = coordenada_tractor.latitud
                                            met_dir_0.longitud = coordenada_tractor.longitud
                                            met_dir_0.bearing = bearing_tractor
                                            met_dir_2.latitud = coordenada_tractor.latitud
                                            met_dir_2.longitud = coordenada_tractor.longitud
                                            met_dir_2.bearing = bearing_tractor
                                        End If
                                    Else
                                        met_dir = utiles.directVincenty(coordenada_tractor.latitud, coordenada_tractor.longitud, (bearing_tractor), Math.Abs(Principal.motores.motor_de_cuerpo_y((1 + ((elementos2 - 1) * 4))) / 1000))
                                        If Principal.es_centro(2) = False Then
                                            met_dir_0 = met_dir
                                            met_dir_2 = met_dir
                                        End If
                                    End If
                                End If


                                'corregimos la coordenada x
                                If Principal.motores.motor_de_giro_de_eje_x((1 + ((elementos2 - 1) * 4))) < 0 Then
                                    met_dir = utiles.directVincenty(met_dir.latitud, met_dir.longitud, (bearing_tractor + 270) Mod 360, Math.Abs(Principal.motores.motor_de_giro_de_eje_x((1 + ((elementos2 - 1) * 4))) / 1000))
                                    If Principal.es_centro(2) = False Then
                                        met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_tractor + 270) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((1 + ((elementos2 - 1) * 4)))) / 1000) + (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((1 + ((elementos2 - 1) * 4))) / (1000 * 2))))
                                        met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_tractor + 270) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((1 + ((elementos2 - 1) * 4)))) / 1000) - (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((1 + ((elementos2 - 1) * 4))) / (1000 * 2))))
                                    End If
                                Else
                                    If Principal.motores.motor_de_giro_de_eje_x((1 + ((elementos2 - 1) * 4))) = 0 Then
                                        If Principal.es_centro(2) = False Then
                                            met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_tractor + 90) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((1 + ((elementos2 - 1) * 4)))) / 1000) - (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((1 + ((elementos2 - 1) * 4))) / (1000 * 2))))
                                            met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_tractor + 90) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((1 + ((elementos2 - 1) * 4)))) / 1000) + (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((1 + ((elementos2 - 1) * 4))) / (1000 * 2))))
                                        End If
                                    Else
                                        met_dir = utiles.directVincenty(met_dir.latitud, met_dir.longitud, (bearing_tractor + 90) Mod 360, Math.Abs(Principal.motores.motor_de_giro_de_eje_x((1 + ((elementos2 - 1) * 4))) / 1000))
                                        If Principal.es_centro(2) = False Then
                                            met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_tractor + 90) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((1 + ((elementos2 - 1) * 4)))) / 1000) - (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((1 + ((elementos2 - 1) * 4))) / (1000 * 2))))
                                            met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_tractor + 90) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((1 + ((elementos2 - 1) * 4)))) / 1000) + (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((1 + ((elementos2 - 1) * 4))) / (1000 * 2))))
                                        End If
                                    End If
                                End If
                                If IsNumeric(met_dir.longitud) And IsNumeric(met_dir.latitud) Then
                                    posiciones(1).Item((1 + ((elementos2 - 1) * 4)) + 88).X = met_dir.longitud
                                    posiciones(1).Item((1 + ((elementos2 - 1) * 4)) + 88).Y = met_dir.latitud
                                    If Principal.es_centro(2) = False Then
                                        posiciones(0).Item((1 + ((elementos2 - 1) * 4)) + 88).X = met_dir_0.longitud
                                        posiciones(0).Item((1 + ((elementos2 - 1) * 4)) + 88).Y = met_dir_0.latitud
                                        posiciones(2).Item((1 + ((elementos2 - 1) * 4)) + 88).X = met_dir_2.longitud
                                        posiciones(2).Item((1 + ((elementos2 - 1) * 4)) + 88).Y = met_dir_2.latitud
                                    End If
                                Else
                                    posiciones(1).Item((1 + ((elementos2 - 1) * 4)) + 88).X = coordenada_tractor.longitud
                                    posiciones(1).Item((1 + ((elementos2 - 1) * 4)) + 88).Y = coordenada_tractor.latitud
                                    If Principal.es_centro(2) = False Then
                                        posiciones(0).Item((1 + ((elementos2 - 1) * 4)) + 88).X = coordenada_tractor.longitud
                                        posiciones(0).Item((1 + ((elementos2 - 1) * 4)) + 88).Y = coordenada_tractor.latitud
                                        posiciones(2).Item((1 + ((elementos2 - 1) * 4)) + 88).X = coordenada_tractor.longitud
                                        posiciones(2).Item((1 + ((elementos2 - 1) * 4)) + 88).Y = coordenada_tractor.latitud
                                    End If
                                End If

                                Principal.motores.coeficiente_de_curva((1 + ((elementos2 - 1) * 4)) + 88) = 1

                                If Principal.numero_siete = Principal.autorizacion_siete And Principal.motores.correccion_curvas Then
                                    'If Principal.numero_siete = "66" And Principal.motores.correccion_curvas Then
                                    If titat < 0 Then
                                        If (((((uno_encoder2 / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 1000) - Principal.motores.posicion_del_encoder + Principal.motores.motor_de_giro_de_eje_x((1 + ((elementos2 - 1) * 4)) + 88)) > 0 And uno_encoder2 > 0 Then
                                            Principal.motores.coeficiente_de_curva((1 + ((elementos2 - 1) * 4)) + 88) = (((((((uno_encoder2 / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 1000) - Principal.motores.posicion_del_encoder + Principal.motores.motor_de_cuerpo_x((1 + ((elementos2 - 1) * 4)) + 88)) * Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 2) / uno_encoder2
                                        Else
                                            Principal.motores.coeficiente_de_curva((1 + ((elementos2 - 1) * 4)) + 88) = 0
                                        End If
                                    End If
                                    If titat > 0 Then
                                        If (((((uno_encoder2 / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 1000) + Principal.motores.posicion_del_encoder - Principal.motores.motor_de_giro_de_eje_x((1 + ((elementos2 - 1) * 4)) + 88)) > 0 And uno_encoder2 > 0 Then
                                            Principal.motores.coeficiente_de_curva((1 + ((elementos2 - 1) * 4)) + 88) = (((((((uno_encoder2 / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 1000) + Principal.motores.posicion_del_encoder - Principal.motores.motor_de_cuerpo_x((1 + ((elementos2 - 1) * 4)) + 88)) * Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 2) / uno_encoder2
                                        Else
                                            Principal.motores.coeficiente_de_curva((1 + ((elementos2 - 1) * 4)) + 88) = 0
                                        End If
                                    End If
                                End If

                            Catch ex As Exception
                                Dim sdsd As String = ex.Message
                                sdsd = Nothing
                            End Try
                        End If

                    Next

                    'Linea 2 de actuadores en el implemento
                    For elementos3 As Byte = 1 To 8
                        'calcula la posición de cada uno de los 8 elementos


                        'Cheque si está habilitado
                        If Principal.motores.motor_de_giro_de_eje_habilitado((2 + ((elementos3 - 1) * 4))) = True Then
                            Try
                                'Calcula la posición
                                'definir la coordenada central
                                'La coordenada central es coordenada implemento
                                'Calcula la posición
                                'hago la correccion de la coordenada y
                                If Principal.motores.motor_de_giro_de_eje_y((2 + ((elementos3 - 1) * 4))) < 0 Then
                                    met_dir = utiles.directVincenty(coordenada_tractor.latitud, coordenada_tractor.longitud, (bearing_tractor + 180) Mod 360, Math.Abs(Principal.motores.motor_de_giro_de_eje_y((2 + ((elementos3 - 1) * 4))) / 1000))
                                    If Principal.es_centro(3) = False Then
                                        met_dir_0 = met_dir
                                        met_dir_2 = met_dir
                                    End If
                                Else
                                    If Principal.motores.motor_de_giro_de_eje_y((2 + ((elementos3 - 1) * 4))) = 0 Then
                                        met_dir.latitud = coordenada_tractor.latitud
                                        met_dir.longitud = coordenada_tractor.longitud
                                        met_dir.bearing = bearing_tractor
                                        If Principal.es_centro(3) = False Then
                                            met_dir_0.latitud = coordenada_tractor.latitud
                                            met_dir_0.longitud = coordenada_tractor.longitud
                                            met_dir_0.bearing = bearing_tractor
                                            met_dir_2.latitud = coordenada_tractor.latitud
                                            met_dir_2.longitud = coordenada_tractor.longitud
                                            met_dir_2.bearing = bearing_tractor
                                        End If
                                    Else
                                        met_dir = utiles.directVincenty(coordenada_tractor.latitud, coordenada_tractor.longitud, (bearing_tractor), Math.Abs(Principal.motores.motor_de_cuerpo_y((2 + ((elementos3 - 1) * 4))) / 1000))
                                        If Principal.es_centro(3) = False Then
                                            met_dir_0 = met_dir
                                            met_dir_2 = met_dir
                                        End If
                                    End If
                                End If


                                'corregimos la coordenada x
                                If Principal.motores.motor_de_giro_de_eje_x((2 + ((elementos3 - 1) * 4))) < 0 Then
                                    met_dir = utiles.directVincenty(met_dir.latitud, met_dir.longitud, (bearing_tractor + 270) Mod 360, Math.Abs(Principal.motores.motor_de_giro_de_eje_x((2 + ((elementos3 - 1) * 4))) / 1000))
                                    If Principal.es_centro(3) = False Then
                                        met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_tractor + 270) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((2 + ((elementos3 - 1) * 4)))) / 1000) + (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((2 + ((elementos3 - 1) * 4))) / (1000 * 2))))
                                        met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_tractor + 270) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((2 + ((elementos3 - 1) * 4)))) / 1000) - (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((2 + ((elementos3 - 1) * 4))) / (1000 * 2))))
                                    End If
                                Else
                                    If Principal.motores.motor_de_giro_de_eje_x((2 + ((elementos3 - 1) * 4))) = 0 Then
                                        If Principal.es_centro(3) = False Then
                                            met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_tractor + 90) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((2 + ((elementos3 - 1) * 4)))) / 1000) - (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((2 + ((elementos3 - 1) * 4))) / (1000 * 2))))
                                            met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_tractor + 90) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((2 + ((elementos3 - 1) * 4)))) / 1000) + (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((2 + ((elementos3 - 1) * 4))) / (1000 * 2))))
                                        End If
                                    Else
                                        met_dir = utiles.directVincenty(met_dir.latitud, met_dir.longitud, (bearing_tractor + 90) Mod 360, Math.Abs(Principal.motores.motor_de_giro_de_eje_x((2 + ((elementos3 - 1) * 4))) / 1000))
                                        If Principal.es_centro(3) = False Then
                                            met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_tractor + 90) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((2 + ((elementos3 - 1) * 4)))) / 1000) - (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((2 + ((elementos3 - 1) * 4))) / (1000 * 2))))
                                            met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_tractor + 90) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((2 + ((elementos3 - 1) * 4)))) / 1000) + (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((2 + ((elementos3 - 1) * 4))) / (1000 * 2))))
                                        End If
                                    End If
                                End If
                                If IsNumeric(met_dir.longitud) And IsNumeric(met_dir.latitud) Then
                                    posiciones(1).Item((2 + ((elementos3 - 1) * 4)) + 88).X = met_dir.longitud
                                    posiciones(1).Item((2 + ((elementos3 - 1) * 4)) + 88).Y = met_dir.latitud
                                    If Principal.es_centro(3) = False Then
                                        posiciones(0).Item((2 + ((elementos3 - 1) * 4)) + 88).X = met_dir_0.longitud
                                        posiciones(0).Item((2 + ((elementos3 - 1) * 4)) + 88).Y = met_dir_0.latitud
                                        posiciones(2).Item((2 + ((elementos3 - 1) * 4)) + 88).X = met_dir_2.longitud
                                        posiciones(2).Item((2 + ((elementos3 - 1) * 4)) + 88).Y = met_dir_2.latitud
                                    End If
                                Else
                                    posiciones(1).Item((2 + ((elementos3 - 1) * 4)) + 88).X = coordenada_tractor.longitud
                                    posiciones(1).Item((2 + ((elementos3 - 1) * 4)) + 88).Y = coordenada_tractor.latitud
                                    If Principal.es_centro(3) = False Then
                                        posiciones(0).Item((2 + ((elementos3 - 1) * 4)) + 88).X = coordenada_tractor.longitud
                                        posiciones(0).Item((2 + ((elementos3 - 1) * 4)) + 88).Y = coordenada_tractor.latitud
                                        posiciones(2).Item((2 + ((elementos3 - 1) * 4)) + 88).X = coordenada_tractor.longitud
                                        posiciones(2).Item((2 + ((elementos3 - 1) * 4)) + 88).Y = coordenada_tractor.latitud
                                    End If
                                End If

                                Principal.motores.coeficiente_de_curva((2 + ((elementos3 - 1) * 4)) + 88) = 1

                                If Principal.numero_siete = Principal.autorizacion_siete And Principal.motores.correccion_curvas Then
                                    'If Principal.numero_siete = "66" And Principal.motores.correccion_curvas Then
                                    If titat < 0 Then
                                        If (((((uno_encoder2 / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 1000) - Principal.motores.posicion_del_encoder + Principal.motores.motor_de_giro_de_eje_x((2 + ((elementos3 - 1) * 4)) + 88)) > 0 And uno_encoder2 > 0 Then
                                            Principal.motores.coeficiente_de_curva((2 + ((elementos3 - 1) * 4)) + 88) = (((((((uno_encoder2 / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 1000) - Principal.motores.posicion_del_encoder + Principal.motores.motor_de_cuerpo_x((2 + ((elementos3 - 1) * 4)) + 88)) * Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 2) / uno_encoder2
                                        Else
                                            Principal.motores.coeficiente_de_curva((2 + ((elementos3 - 1) * 4)) + 88) = 0
                                        End If
                                    End If
                                    If titat > 0 Then
                                        If (((((uno_encoder2 / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 1000) + Principal.motores.posicion_del_encoder - Principal.motores.motor_de_giro_de_eje_x((2 + ((elementos3 - 1) * 4)) + 88)) > 0 And uno_encoder2 > 0 Then
                                            Principal.motores.coeficiente_de_curva((2 + ((elementos3 - 1) * 4)) + 88) = (((((((uno_encoder2 / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 1000) + Principal.motores.posicion_del_encoder - Principal.motores.motor_de_cuerpo_x((2 + ((elementos3 - 1) * 4)) + 88)) * Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 2) / uno_encoder2
                                        Else
                                            Principal.motores.coeficiente_de_curva((2 + ((elementos3 - 1) * 4)) + 88) = 0
                                        End If
                                    End If
                                End If

                            Catch
                            End Try
                        End If

                    Next

                    'Linea 3 de actuadores en el implemento
                    For elementos4 As Byte = 1 To 8
                        'calcula la posición de cada uno de los 8 elementos

                        'Cheque si está habilitado
                        If Principal.motores.motor_de_giro_de_eje_habilitado((3 + ((elementos4 - 1) * 4))) = True Then

                            Try
                                'Calcula la posición
                                'definir la coordenada central
                                'La coordenada central es coordenada implemento
                                'Calcula la posición
                                'hago la correccion de la coordenada y
                                If Principal.motores.motor_de_giro_de_eje_y((3 + ((elementos4 - 1) * 4))) < 0 Then
                                    met_dir = utiles.directVincenty(coordenada_tractor.latitud, coordenada_tractor.longitud, (bearing_tractor + 180) Mod 360, Math.Abs(Principal.motores.motor_de_giro_de_eje_y((3 + ((elementos4 - 1) * 4))) / 1000))
                                    If Principal.es_centro(4) = False Then
                                        met_dir_0 = met_dir
                                        met_dir_2 = met_dir
                                    End If
                                Else
                                    If Principal.motores.motor_de_giro_de_eje_y((3 + ((elementos4 - 1) * 4))) = 0 Then
                                        met_dir.latitud = coordenada_tractor.latitud
                                        met_dir.longitud = coordenada_tractor.longitud
                                        met_dir.bearing = bearing_tractor
                                        If Principal.es_centro(4) = False Then
                                            met_dir_0.latitud = coordenada_tractor.latitud
                                            met_dir_0.longitud = coordenada_tractor.longitud
                                            met_dir_0.bearing = bearing_tractor
                                            met_dir_2.latitud = coordenada_tractor.latitud
                                            met_dir_2.longitud = coordenada_tractor.longitud
                                            met_dir_2.bearing = bearing_tractor
                                        End If
                                    Else
                                        met_dir = utiles.directVincenty(coordenada_tractor.latitud, coordenada_tractor.longitud, (bearing_tractor), Math.Abs(Principal.motores.motor_de_cuerpo_y((3 + ((elementos4 - 1) * 4))) / 1000))
                                        If Principal.es_centro(4) = False Then
                                            met_dir_0 = met_dir
                                            met_dir_2 = met_dir
                                        End If
                                    End If
                                End If


                                'corregimos la coordenada x
                                If Principal.motores.motor_de_giro_de_eje_x((3 + ((elementos4 - 1) * 4))) < 0 Then
                                    met_dir = utiles.directVincenty(met_dir.latitud, met_dir.longitud, (bearing_tractor + 270) Mod 360, Math.Abs(Principal.motores.motor_de_giro_de_eje_x((3 + ((elementos4 - 1) * 4))) / 1000))
                                    If Principal.es_centro(4) = False Then
                                        If Principal.es_centro(4) = False Then
                                            met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_tractor + 270) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((3 + ((elementos4 - 1) * 4)))) / 1000) + (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((3 + ((elementos4 - 1) * 4))) / (1000 * 2))))
                                            met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_tractor + 270) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((3 + ((elementos4 - 1) * 4)))) / 1000) - (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((3 + ((elementos4 - 1) * 4))) / (1000 * 2))))
                                        End If
                                    End If
                                Else
                                    If Principal.motores.motor_de_giro_de_eje_x((3 + ((elementos4 - 1) * 4))) = 0 Then
                                        If Principal.es_centro(4) = False Then
                                            If Principal.es_centro(4) = False Then
                                                met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_tractor + 90) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((3 + ((elementos4 - 1) * 4)))) / 1000) + (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((3 + ((elementos4 - 1) * 4))) / (1000 * 2))))
                                                met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_tractor + 90) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((3 + ((elementos4 - 1) * 4)))) / 1000) - (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((3 + ((elementos4 - 1) * 4))) / (1000 * 2))))
                                            End If
                                        End If
                                    Else
                                        met_dir = utiles.directVincenty(met_dir.latitud, met_dir.longitud, (bearing_tractor + 90) Mod 360, Math.Abs(Principal.motores.motor_de_giro_de_eje_x((3 + ((elementos4 - 1) * 4))) / 1000))
                                        If Principal.es_centro(4) = False Then
                                            If Principal.es_centro(4) = False Then
                                                met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_tractor + 90) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((3 + ((elementos4 - 1) * 4)))) / 1000) + (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((3 + ((elementos4 - 1) * 4))) / (1000 * 2))))
                                                met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_tractor + 90) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((3 + ((elementos4 - 1) * 4)))) / 1000) - (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((3 + ((elementos4 - 1) * 4))) / (1000 * 2))))
                                            End If
                                        End If
                                    End If
                                End If
                                If IsNumeric(met_dir.longitud) And IsNumeric(met_dir.latitud) Then
                                    posiciones(1).Item((3 + ((elementos4 - 1) * 4)) + 88).X = met_dir.longitud
                                    posiciones(1).Item((3 + ((elementos4 - 1) * 4)) + 88).Y = met_dir.latitud
                                    If Principal.es_centro(4) = False Then
                                        posiciones(0).Item((3 + ((elementos4 - 1) * 4)) + 88).X = met_dir_0.longitud
                                        posiciones(0).Item((3 + ((elementos4 - 1) * 4)) + 88).Y = met_dir_0.latitud
                                        posiciones(2).Item((3 + ((elementos4 - 1) * 4)) + 88).X = met_dir_2.longitud
                                        posiciones(2).Item((3 + ((elementos4 - 1) * 4)) + 88).Y = met_dir_2.latitud
                                    End If
                                Else
                                    posiciones(1).Item((3 + ((elementos4 - 1) * 4)) + 88).X = coordenada_tractor.longitud
                                    posiciones(1).Item((3 + ((elementos4 - 1) * 4)) + 88).Y = coordenada_tractor.latitud
                                    If Principal.es_centro(4) = False Then
                                        posiciones(0).Item((3 + ((elementos4 - 1) * 4)) + 88).X = coordenada_tractor.longitud
                                        posiciones(0).Item((3 + ((elementos4 - 1) * 4)) + 88).Y = coordenada_tractor.latitud
                                        posiciones(2).Item((3 + ((elementos4 - 1) * 4)) + 88).X = coordenada_tractor.longitud
                                        posiciones(2).Item((3 + ((elementos4 - 1) * 4)) + 88).Y = coordenada_tractor.latitud
                                    End If
                                End If

                                Principal.motores.coeficiente_de_curva((3 + ((elementos4 - 1) * 4)) + 88) = 1

                                If Principal.numero_siete = Principal.autorizacion_siete And Principal.motores.correccion_curvas Then
                                    'If Principal.numero_siete = "66" And Principal.motores.correccion_curvas Then
                                    If titat < 0 Then
                                        If (((((uno_encoder2 / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 1000) - Principal.motores.posicion_del_encoder + Principal.motores.motor_de_giro_de_eje_x((3 + ((elementos4 - 1) * 4)) + 88)) > 0 And uno_encoder2 > 0 Then
                                            Principal.motores.coeficiente_de_curva((3 + ((elementos4 - 1) * 4)) + 88) = (((((((uno_encoder2 / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 1000) - Principal.motores.posicion_del_encoder + Principal.motores.motor_de_cuerpo_x((3 + ((elementos4 - 1) * 4)) + 88)) * Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 2) / uno_encoder2
                                        Else
                                            Principal.motores.coeficiente_de_curva((3 + ((elementos4 - 1) * 4)) + 88) = 0
                                        End If
                                    End If
                                    If titat > 0 Then
                                        If (((((uno_encoder2 / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 1000) + Principal.motores.posicion_del_encoder - Principal.motores.motor_de_giro_de_eje_x((3 + ((elementos4 - 1) * 4)) + 88)) > 0 And uno_encoder2 > 0 Then
                                            Principal.motores.coeficiente_de_curva((3 + ((elementos4 - 1) * 4)) + 88) = (((((((uno_encoder2 / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 1000) + Principal.motores.posicion_del_encoder - Principal.motores.motor_de_cuerpo_x((3 + ((elementos4 - 1) * 4)) + 88)) * Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 2) / uno_encoder2
                                        Else
                                            Principal.motores.coeficiente_de_curva((3 + ((elementos4 - 1) * 4)) + 88) = 0
                                        End If
                                    End If
                                End If

                            Catch
                            End Try
                        End If

                    Next

                    'Linea 4 de actuadores en el implemento
                    For elementos5 As Byte = 1 To 8
                        'calcula la posición de cada uno de los 8 elementos 

                        'Cheque si está habilitado
                        If Principal.motores.motor_de_giro_de_eje_habilitado((4 + ((elementos5 - 1) * 4))) = True Then
                            Try
                                'Calcula la posición
                                'definir la coordenada central
                                'La coordenada central es coordenada implemento
                                'Calcula la posición
                                'hago la correccion de la coordenada y
                                If Principal.motores.motor_de_giro_de_eje_y((4 + ((elementos5 - 1) * 4))) < 0 Then
                                    met_dir = utiles.directVincenty(coordenada_tractor.latitud, coordenada_tractor.longitud, (bearing_tractor + 180) Mod 360, Math.Abs(Principal.motores.motor_de_giro_de_eje_y((4 + ((elementos5 - 1) * 4))) / 1000))
                                    If Principal.es_centro(5) = False Then
                                        met_dir_0 = met_dir
                                        met_dir_2 = met_dir
                                    End If
                                Else
                                    If Principal.motores.motor_de_giro_de_eje_y((4 + ((elementos5 - 1) * 4))) = 0 Then
                                        met_dir.latitud = coordenada_tractor.latitud
                                        met_dir.longitud = coordenada_tractor.longitud
                                        met_dir.bearing = bearing_tractor
                                        If Principal.es_centro(5) = False Then
                                            met_dir_0.latitud = coordenada_tractor.latitud
                                            met_dir_0.longitud = coordenada_tractor.longitud
                                            met_dir_0.bearing = bearing_tractor
                                            met_dir_2.latitud = coordenada_tractor.latitud
                                            met_dir_2.longitud = coordenada_tractor.longitud
                                            met_dir_2.bearing = bearing_tractor
                                        End If
                                    Else
                                        met_dir = utiles.directVincenty(coordenada_tractor.latitud, coordenada_tractor.longitud, (bearing_tractor), Math.Abs(Principal.motores.motor_de_cuerpo_y((4 + ((elementos5 - 1) * 4))) / 1000))
                                        If Principal.es_centro(5) = False Then
                                            met_dir_0 = met_dir
                                            met_dir_2 = met_dir
                                        End If
                                    End If
                                End If


                                'corregimos la coordenada x
                                If Principal.motores.motor_de_giro_de_eje_x((4 + ((elementos5 - 1) * 4))) < 0 Then
                                    met_dir = utiles.directVincenty(met_dir.latitud, met_dir.longitud, (bearing_tractor + 270) Mod 360, Math.Abs(Principal.motores.motor_de_giro_de_eje_x((4 + ((elementos5 - 1) * 4))) / 1000))
                                    If Principal.es_centro(5) = False Then
                                        If Principal.es_centro(4) = False Then
                                            met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_tractor + 270) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((4 + ((elementos5 - 1) * 4)))) / 1000) + (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((4 + ((elementos5 - 1) * 4))) / (1000 * 2))))
                                            met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_tractor + 270) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((4 + ((elementos5 - 1) * 4)))) / 1000) - (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((4 + ((elementos5 - 1) * 4))) / (1000 * 2))))
                                        End If
                                    End If
                                Else
                                    If Principal.motores.motor_de_giro_de_eje_x((4 + ((elementos5 - 1) * 4))) = 0 Then
                                        If Principal.es_centro(5) = False Then
                                            met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_tractor + 90) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((4 + ((elementos5 - 1) * 4)))) / 1000) + (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((4 + ((elementos5 - 1) * 4))) / (1000 * 2))))
                                            met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_tractor + 90) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((4 + ((elementos5 - 1) * 4)))) / 1000) - (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((4 + ((elementos5 - 1) * 4))) / (1000 * 2))))
                                        End If
                                    Else
                                        met_dir = utiles.directVincenty(met_dir.latitud, met_dir.longitud, (bearing_tractor + 90) Mod 360, Math.Abs(Principal.motores.motor_de_giro_de_eje_x((4 + ((elementos5 - 1) * 4))) / 1000))
                                        If Principal.es_centro(5) = False Then
                                            met_dir_0 = utiles.directVincenty(met_dir_0.latitud, met_dir_0.longitud, (bearing_tractor + 90) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((4 + ((elementos5 - 1) * 4)))) / 1000) + (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((4 + ((elementos5 - 1) * 4))) / (1000 * 2))))
                                            met_dir_2 = utiles.directVincenty(met_dir_2.latitud, met_dir_2.longitud, (bearing_tractor + 90) Mod 360, (Math.Abs((Principal.motores.motor_de_giro_de_eje_x((4 + ((elementos5 - 1) * 4)))) / 1000) - (Principal.motores.motor_de_giro_de_eje_ancho_de_trabajo((4 + ((elementos5 - 1) * 4))) / (1000 * 2))))
                                        End If
                                    End If
                                End If
                                If IsNumeric(met_dir.longitud) And IsNumeric(met_dir.latitud) Then
                                    posiciones(1).Item((4 + ((elementos5 - 1) * 4)) + 88).X = met_dir.longitud
                                    posiciones(1).Item((4 + ((elementos5 - 1) * 4)) + 88).Y = met_dir.latitud
                                    If Principal.es_centro(5) = False Then
                                        posiciones(0).Item((4 + ((elementos5 - 1) * 4)) + 88).X = met_dir_0.longitud
                                        posiciones(0).Item((4 + ((elementos5 - 1) * 4)) + 88).Y = met_dir_0.latitud
                                        posiciones(2).Item((4 + ((elementos5 - 1) * 4)) + 88).X = met_dir_2.longitud
                                        posiciones(2).Item((4 + ((elementos5 - 1) * 4)) + 88).Y = met_dir_2.latitud
                                    End If
                                Else
                                    posiciones(1).Item((4 + ((elementos5 - 1) * 4)) + 88).X = coordenada_tractor.longitud
                                    posiciones(1).Item((4 + ((elementos5 - 1) * 4)) + 88).Y = coordenada_tractor.latitud
                                    If Principal.es_centro(5) = False Then
                                        posiciones(0).Item((4 + ((elementos5 - 1) * 4)) + 88).X = coordenada_tractor.longitud
                                        posiciones(0).Item((4 + ((elementos5 - 1) * 4)) + 88).Y = coordenada_tractor.latitud
                                        posiciones(2).Item((4 + ((elementos5 - 1) * 4)) + 88).X = coordenada_tractor.longitud
                                        posiciones(2).Item((4 + ((elementos5 - 1) * 4)) + 88).Y = coordenada_tractor.latitud
                                    End If
                                End If

                                Principal.motores.coeficiente_de_curva((4 + ((elementos5 - 1) * 4)) + 88) = 1

                                If Principal.numero_siete = Principal.autorizacion_siete And Principal.motores.correccion_curvas Then
                                    'If Principal.numero_siete = "66" And Principal.motores.correccion_curvas Then
                                    If titat < 0 Then
                                        If (((((uno_encoder2 / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 1000) - Principal.motores.posicion_del_encoder + Principal.motores.motor_de_giro_de_eje_x((4 + ((elementos5 - 1) * 4)) + 88)) > 0 And uno_encoder2 > 0 Then
                                            Principal.motores.coeficiente_de_curva((4 + ((elementos5 - 1) * 4)) + 88) = (((((((uno_encoder2 / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 1000) - Principal.motores.posicion_del_encoder + Principal.motores.motor_de_cuerpo_x((4 + ((elementos5 - 1) * 4)) + 88)) * Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 2) / uno_encoder2
                                        Else
                                            Principal.motores.coeficiente_de_curva((4 + ((elementos5 - 1) * 4)) + 88) = 0
                                        End If
                                    End If
                                    If titat > 0 Then
                                        If (((((uno_encoder2 / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 1000) + Principal.motores.posicion_del_encoder - Principal.motores.motor_de_giro_de_eje_x((4 + ((elementos5 - 1) * 4)) + 88)) > 0 And uno_encoder2 > 0 Then
                                            Principal.motores.coeficiente_de_curva((4 + ((elementos5 - 1) * 4)) + 88) = (((((((uno_encoder2 / 1000) / 2) / Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 1000) + Principal.motores.posicion_del_encoder - Principal.motores.motor_de_cuerpo_x((4 + ((elementos5 - 1) * 4)) + 88)) * Math.Sin(utiles.grados_a_radianes(Math.Abs(titat)))) * 2) / uno_encoder2
                                        Else
                                            Principal.motores.coeficiente_de_curva((4 + ((elementos5 - 1) * 4)) + 88) = 0
                                        End If
                                    End If
                                End If

                            Catch
                            End Try
                        End If

                    Next
                    dist_encoder2 = Nothing
                    titat = Nothing
                    uno_encoder2 = Nothing
                    coordenada_corregida_temporal = Nothing
                    met_dir = Nothing
                    met_dir_0 = Nothing
                    met_dir_2 = Nothing
                End If
                gps_anterior = la_coordenada
            End If
                    'HASTA ACÁ EL ALGORITMO SIMPLIFICADO
                    distancia_recorrida_encoder = distancia_recorrida_encoder2

                    distancia_recorrida_encoder2 = Nothing
                    If Principal.autorizacion_variable = Principal.dosificacion_variable Then
                        Principal.variableR.posiciones = posiciones
                    End If


        Catch ex As Exception
            Dim sdsdsd As String = ex.Message
            sdsdsd = Nothing
        End Try
        Dim ahora2 As Date = Now
        Dim difff As Double = (ahora2 - ahora).TotalMilliseconds
        ahora = Nothing
        ahora2 = Nothing
        difff = Nothing
        Try
            ClearMemory()
        Catch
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


    Public Function EncontrarPosicion(ByVal actual As coordenadas, anterior_corregida As coordenadas, distancia_entre_puntos As Double) As metodo_directo

        Dim el_resultado As New metodo_directo

        Dim inverso As metodo_inverso
        inverso = utiles.inverseVincenty(CDbl(actual.latitud), CDbl(actual.longitud), CDbl(anterior_corregida.latitud), CDbl(anterior_corregida.longitud))

        If Not inverso.bearing_final = Double.NaN And Not inverso.bearing_inicial = Double.NaN And Not inverso.distancia = Double.NaN Then
            'El resultado es correcto
            el_resultado = utiles.directVincenty(CDbl(actual.latitud), CDbl(actual.longitud), CDbl(inverso.bearing_inicial), CDbl(distancia_entre_puntos))
        Else
            'Resultado incorrecto
            el_resultado.bearing = Double.NaN
            el_resultado.latitud = Double.NaN
            el_resultado.longitud = Double.NaN
        End If

        'Devuelve la posición corregida y el bearing corregido
        Return el_resultado

    End Function

    Public Function EncontrarPosicion_sembradora(ByVal actual As coordenadas, anterior_corregida As coordenadas) As metodo_directo

        Dim el_resultado As New metodo_directo

        Dim inverso As metodo_inverso
        inverso = utiles.inverseVincenty(CDbl(actual.latitud), CDbl(actual.longitud), CDbl(anterior_corregida.latitud), CDbl(anterior_corregida.longitud))

        If Not inverso.bearing_final = Double.NaN And Not inverso.bearing_inicial = Double.NaN And Not inverso.distancia = Double.NaN Then
            'El resultado es correcto
            el_resultado = utiles.directVincenty(CDbl(actual.latitud), CDbl(actual.longitud), CDbl(inverso.bearing_inicial), CDbl(distancia_pos_anterior_pos_actual_enganche))
        Else
            'Resultado incorrecto
            el_resultado.bearing = Double.NaN
            el_resultado.latitud = Double.NaN
            el_resultado.longitud = Double.NaN
        End If

        'Devuelve la posición corregida y el bearing corregido
        Return el_resultado

    End Function


    Public Structure coordenadas
        Public latitud As Double
        Public longitud As Double
    End Structure

    Public Structure dimension
        Public gps_x As Double
        Public gps_y As Double
    End Structure

End Class
