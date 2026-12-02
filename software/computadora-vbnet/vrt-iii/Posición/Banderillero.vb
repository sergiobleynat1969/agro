Public Class Banderillero
    Implements IDisposable
    Private Declare Auto Function SetProcessWorkingSetSize Lib "kernel32.dll" (ByVal procHandle As IntPtr, ByVal min As Int32, ByVal max As Int32) As Boolean
    Dim xright_b_ant As Double, yright_b_ant As Double, xleft_b_ant As Double, yleft_b_ant As Double
    Dim xright_b_ant2 As Double, yright_b_ant2 As Double, xleft_b_ant2 As Double, yleft_b_ant2 As Double
    Dim eldirecto7 As New metodo_directo
    'prolongo los puntos de la linea
    Dim met_inv7 As New metodo_inverso
    Public numero_de_curva As Integer
    Private Punto_A_original_i As puntogps
    Private Punto_B_original_i As puntogps
    Public pasada1 As Double
    Private pasada2 As Double
    Private el_numero_de_la_pasada As Double
    Private opengl_local As OGL
    Private gps As New GPS
    Public puntoA_coord As coord
    Public puntoB_coord As coord
    Public punto_curva_coord As coord
    Public punto_curva_xy As puntogps
    Public puntoA_coord_segmento As coord
    Public puntoB_coord_segmento As coord
    Public puntoA_coord_original As coord
    Public puntoB_coord_original As coord
    Public puntoA_curva_ab_original As coord
    Public puntoB_curva_ab_original As coord
    Private ultima_pasada_temp As List(Of coord)
    Public curva_i As New List(Of coord)
    Public curva_i_cero As New List(Of coord)
    Public curva_i_mas_uno As New List(Of coord)
    Public curva_i_mas_dos As New List(Of coord)
    Public curva_i_menos_uno As New List(Of coord)
    Public curva_i_menos_dos As New List(Of coord)
    Public curva_i_temporal As New List(Of coord)
    Public Ultima_Pasada_i As List(Of coord)
    Public curva_i_xy As New List(Of puntogps)
    Public curva_i_xy_cero As New List(Of puntogps)
    Public curva_i_xy_mas_uno As New List(Of puntogps)
    Public curva_i_xy_mas_dos As New List(Of puntogps)
    Public curva_i_xy_menos_uno As New List(Of puntogps)
    Public curva_i_xy_menos_dos As New List(Of puntogps)
    Public curva_i_xy_temporal As New List(Of puntogps)
    Public Ultima_Pasada_i_xy As List(Of puntogps)
    Public lista_de_curvas_ab As New List(Of List(Of coord))
    Private lista_de_curvas_ultima_pasada As New List(Of List(Of coord))
    Public modo_i As Byte
    Private Posicion_Gps As coord
    Private desfasage_i As Double
    Private mensaje_i As String = "wwwwwwwwwwwwwwwpvvvvvvvvvvvvvvv"
    Public indi As Byte = 0
    Private tramo_luz_i As Double = 0.2
    Private umbral_desviacion_i As Double = 0.22
    Private derecha_i As Boolean
    Private izquierda_i As Boolean
    Private utiles As New Utilidades
    Public linea_AB_temporal As New linea
    Public linea_AB As New linea
    Public linea_AB_izq As New linea
    Public linea_AB_der As New linea
    Public curvas_AB_temporal As New List(Of linea)
    Public curvas_AB_temporal_derecha As New List(Of linea)
    Public curvas_AB_temporal_derecha_2 As New List(Of linea)
    Public curvas_AB_temporal_izquierda As New List(Of linea)
    Public curvas_AB_temporal_izquierda_2 As New List(Of linea)
    Private curvas_AB As New List(Of linea)
    Private curvas_AB_izq As New List(Of linea)
    Private curvas_AB_der As New List(Of linea)
    Private curvas_ult As New List(Of linea)
    Private curvas_ult_izq As New List(Of linea)
    Private curvas_ult_der As New List(Of linea)
    Private Posicion_inicial_Gps_i As coord
    Public xgps_a As Double, ygps_a As Double
    Public xgps_b As Double, ygps_b As Double
    Public bearing_AB As Double
    Public recta_ab As Boolean
    Public curva_ab As Boolean
    Public curva_ultima_pasada As Boolean
    Private la_curva_ab As List(Of coord)
    Private la_curva_ultima_pasada As List(Of coord)
    Public curso As Double
    Private cabecera_A_i As linea
    Private cabecera_B_i As linea
    Private CabeceraA_coord_1 As coord
    Private CabeceraA_coord_2 As coord
    Private CabeceraB_coord_1 As coord
    Private CabeceraB_coord_2 As coord

    'Con el modo define cual va a ser el modo de la guía
    '1- es A-B
    '2- es Curva
    '3- es última pasada
    Private cambio1 As Boolean, cambio2 As Boolean
    'Modo
    Public Property Modo() As Byte

        Get
            Return modo_i
        End Get

        Set(ByVal valor_modo_i As Byte)
            modo_i = valor_modo_i
        End Set

    End Property

    'PuntoA
    Public Property PuntoA_Coordenadas() As coord

        Get
            Return puntoA_coord
        End Get

        Set(ByVal puntoA_coord_i As coord)
            puntoA_coord = puntoA_coord_i
            puntoA_coord_original = puntoA_coord_i
            'posicion_lineas()
        End Set

    End Property

    'PuntoB
    Public Property PuntoB_Coordenadas() As coord

        Get
            Return puntoB_coord
        End Get

        Set(ByVal puntoB_coord_i As coord)
            puntoB_coord = puntoB_coord_i
            puntoB_coord_original = puntoB_coord_i
            'posicion_lineas()
        End Set

    End Property


    'Punto A original
    Public Property Punto_A_original() As puntogps

        Get
            Return Punto_A_original_i
        End Get

        Set(ByVal Punto_A_original_i_2 As puntogps)
            Punto_A_original_i = Punto_A_original_i_2
        End Set

    End Property


    'Punto A original
    Public Property Punto_B_original() As puntogps

        Get
            Return Punto_B_original_i
        End Get

        Set(ByVal Punto_B_original_i_2 As puntogps)
            Punto_B_original_i = Punto_B_original_i_2
        End Set

    End Property

    'Cabecera A Punto 1
    Public Property CabeceraA_Coordenada_1() As coord

        Get
            Return CabeceraA_coord_1
        End Get

        Set(ByVal CabeceraA_coord_1_i As coord)
            CabeceraA_coord_1 = CabeceraA_coord_1_i
        End Set

    End Property

    'Cabecera A Punto 2
    Public Property CabeceraA_Coordenada_2() As coord

        Get
            Return CabeceraA_coord_2
        End Get

        Set(ByVal CabeceraA_coord_2_i As coord)
            CabeceraA_coord_2 = CabeceraA_coord_2_i
        End Set

    End Property

    'Cabecera B Punto 1
    Public Property CabeceraB_Coordenada_1() As coord

        Get
            Return CabeceraB_coord_1
        End Get

        Set(ByVal CabeceraB_coord_1_i As coord)
            CabeceraB_coord_1 = CabeceraB_coord_1_i
        End Set

    End Property

    'Cabecera B Punto 2
    Public Property CabeceraB_Coordenada_2() As coord

        Get
            Return CabeceraB_coord_2
        End Get

        Set(ByVal CabeceraB_coord_2_i As coord)
            CabeceraB_coord_2 = CabeceraB_coord_2_i
        End Set

    End Property


    'Curva
    Public Property Curva() As List(Of coord)

        Get
            Return curva_i
        End Get

        Set(ByVal valor_curva_i As List(Of coord))
            curva_i = valor_curva_i
        End Set

    End Property

    'Curva cero
    Public Property Curva_cero() As List(Of coord)

        Get
            Return curva_i_cero
        End Get

        Set(ByVal valor_curva_i_cero As List(Of coord))
            curva_i_cero = valor_curva_i_cero
        End Set

    End Property


    'Curva mas uno
    Public Property Curva_mas_uno() As List(Of coord)

        Get
            Return curva_i_mas_uno
        End Get

        Set(ByVal valor_curva_i_mas_uno As List(Of coord))
            curva_i_mas_uno = valor_curva_i_mas_uno
        End Set

    End Property

    'Curva mas dos
    Public Property Curva_mas_dos() As List(Of coord)

        Get
            Return curva_i_mas_dos
        End Get

        Set(ByVal valor_curva_i_mas_dos As List(Of coord))
            curva_i_mas_dos = valor_curva_i_mas_dos
        End Set

    End Property

    'Curva menos uno
    Public Property Curva_menos_uno() As List(Of coord)

        Get
            Return curva_i_menos_uno
        End Get

        Set(ByVal valor_curva_i_menos_uno As List(Of coord))
            curva_i_menos_uno = valor_curva_i_menos_uno
        End Set

    End Property

    'Curva menos dos
    Public Property Curva_menos_dos() As List(Of coord)

        Get
            Return curva_i_menos_dos
        End Get

        Set(ByVal valor_curva_i_menos_dos As List(Of coord))
            curva_i_menos_dos = valor_curva_i_menos_dos
        End Set

    End Property

    'Curva temporal
    Public Property Curva_temporal() As List(Of coord)

        Get
            Return curva_i_temporal
        End Get

        Set(ByVal valor_curva_i_temporal As List(Of coord))
            curva_i_temporal = valor_curva_i_temporal
        End Set

    End Property

    'Ultima Pasada
    Public Property Ultima_Pasada() As List(Of coord)

        Get
            Return Ultima_Pasada_i
        End Get

        Set(ByVal valor_Ultima_Pasada_i As List(Of coord))
            Ultima_Pasada_i = valor_Ultima_Pasada_i
        End Set

    End Property

    'Curva xy
    Public Property Curva_xy() As List(Of puntogps)

        Get
            Return curva_i_xy
        End Get

        Set(ByVal valor_curva_i_xy As List(Of puntogps))
            curva_i_xy = valor_curva_i_xy
        End Set

    End Property


    'Curva xy cero
    Public Property Curva_xy_cero() As List(Of puntogps)

        Get
            Return curva_i_xy_cero
        End Get

        Set(ByVal valor_curva_i_xy_cero As List(Of puntogps))
            curva_i_xy_cero = valor_curva_i_xy_cero
        End Set

    End Property


    'Curva xy mas uno
    Public Property Curva_xy_mas_uno() As List(Of puntogps)

        Get
            Return curva_i_xy_mas_uno
        End Get

        Set(ByVal valor_curva_i_xy_mas_uno As List(Of puntogps))
            curva_i_xy_mas_uno = valor_curva_i_xy_mas_uno
        End Set

    End Property

    'Curva xy mas dos
    Public Property Curva_xy_mas_dos() As List(Of puntogps)

        Get
            Return curva_i_xy_mas_dos
        End Get

        Set(ByVal valor_curva_i_xy_mas_dos As List(Of puntogps))
            curva_i_xy_mas_dos = valor_curva_i_xy_mas_dos
        End Set

    End Property

    'Curva xy menos uno
    Public Property Curva_xy_menos_uno() As List(Of puntogps)

        Get
            Return curva_i_xy_menos_uno
        End Get

        Set(ByVal valor_curva_i_xy_menos_uno As List(Of puntogps))
            curva_i_xy_menos_uno = valor_curva_i_xy_menos_uno
        End Set

    End Property

    'Curva xy menos dos
    Public Property Curva_xy_menos_dos() As List(Of puntogps)

        Get
            Return curva_i_xy_menos_dos
        End Get

        Set(ByVal valor_curva_i_xy_menos_dos As List(Of puntogps))
            curva_i_xy_menos_dos = valor_curva_i_xy_menos_dos
        End Set

    End Property

    'Curva xy temporal
    Public Property Curva_xy_temporal() As List(Of puntogps)

        Get
            Return curva_i_xy_temporal
        End Get

        Set(ByVal valor_curva_i_xy_temporal As List(Of puntogps))
            curva_i_xy_temporal = valor_curva_i_xy_temporal
        End Set

    End Property

    'Ultima Pasada
    Public Property Ultima_Pasada_xy() As List(Of puntogps)

        Get
            Return Ultima_Pasada_i_xy
        End Get

        Set(ByVal valor_Ultima_Pasada_i_xy As List(Of puntogps))
            Ultima_Pasada_i_xy = valor_Ultima_Pasada_i_xy
        End Set

    End Property

    'Posición inicial GPS
    Public Property Posicion_inicial_gps() As coord

        Get
            Return Posicion_inicial_Gps_i
        End Get

        Set(ByVal valor_Posicion_inicial_Gps_i As coord)
            Posicion_inicial_Gps_i = valor_Posicion_inicial_Gps_i
        End Set

    End Property

    'Posición
    Public Property Posicion() As coord

        Get
            Return Posicion_Gps
        End Get

        Set(ByVal Posicion_Gps_i As coord)
            Posicion_Gps = Posicion_Gps_i
        End Set

    End Property

    'Ancho del tramo que indica cada luz (en cm)
    Public Property tramo_luz() As Double

        Get
            Return tramo_luz_i
        End Get

        Set(ByVal valor_tramo_luz_i As Double)
            tramo_luz_i = valor_tramo_luz_i
        End Set

    End Property

    'Umbral minimo de desviación (en cm)
    Public Property Umbral_Desviacion() As Double

        Get
            Return umbral_desviacion_i
        End Get

        Set(ByVal valor_Umbral_Desviacion_i As Double)
            umbral_desviacion_i = valor_Umbral_Desviacion_i
        End Set

    End Property

    'desfasage
    Public Property desfasage() As Double

        Get
            Return desfasage_i
        End Get

        Set(ByVal valor_desfasage_i As Double)
            desfasage_i = valor_desfasage_i
        End Set
    End Property

    'mensaje
    Public ReadOnly Property mensaje() As String

        Get
            Return mensaje_i
        End Get

    End Property
    'mensaje
    Public ReadOnly Property indice() As String

        Get
            Return indi
        End Get

    End Property

    'mensaje
    Public ReadOnly Property derecha() As Boolean

        Get
            Return derecha_i
        End Get

    End Property
    Public ReadOnly Property izquierda() As Boolean

        Get
            Return izquierda_i
        End Get

    End Property

    'Cabecera A
    Public ReadOnly Property Cabecera_A() As linea

        Get
            Return cabecera_A_i
        End Get

    End Property

    'Cabecera B
    Public ReadOnly Property Cabecera_B() As linea

        Get
            Return cabecera_B_i
        End Get

    End Property

    'linea
    Public ReadOnly Property linea_A_B() As linea

        Get
            Return linea_AB
        End Get

    End Property

    'linea A_B Temporal
    Public Property linea_A_B_temporal() As linea

        Get
            Return linea_AB_temporal
        End Get

        Set(ByVal linea_AB_temporal_i As linea)
            linea_AB_temporal = linea_AB_temporal_i
        End Set

    End Property


    'curva ab
    Public ReadOnly Property lacurva_A_B() As List(Of linea)

        Get
            Return curvas_AB
        End Get

    End Property

    'curva ab Temporal
    Public Property lacurva_A_B_Temporal() As List(Of linea)

        Get
            Return curvas_AB_temporal
        End Get

        Set(ByVal curvas_AB_temporal_i As List(Of linea))
            curvas_AB_temporal = curvas_AB_temporal_i
        End Set

    End Property

    'curva ab Temporal derecha
    Public Property lacurva_A_B_Temporal_derecha() As List(Of linea)

        Get
            Return curvas_AB_temporal_derecha
        End Get

        Set(ByVal curvas_AB_temporal_i_derecha As List(Of linea))
            curvas_AB_temporal_derecha = curvas_AB_temporal_i_derecha
        End Set

    End Property

    'curva ab Temporal derecha 2
    Public Property lacurva_A_B_Temporal_derecha_2() As List(Of linea)

        Get
            Return curvas_AB_temporal_derecha_2
        End Get

        Set(ByVal curvas_AB_temporal_i_derecha_2 As List(Of linea))
            curvas_AB_temporal_derecha_2 = curvas_AB_temporal_i_derecha_2
        End Set

    End Property

    'curva ab Temporal izquierda
    Public Property lacurva_A_B_Temporal_izquierda() As List(Of linea)

        Get
            Return curvas_AB_temporal_izquierda
        End Get

        Set(ByVal curvas_AB_temporal_i_izquierda As List(Of linea))
            curvas_AB_temporal_izquierda = curvas_AB_temporal_i_izquierda
        End Set

    End Property

    'curva ab Temporal izquierda 2
    Public Property lacurva_A_B_Temporal_izquierda_2() As List(Of linea)

        Get
            Return curvas_AB_temporal_izquierda_2
        End Get

        Set(ByVal curvas_AB_temporal_i_izquierda_2 As List(Of linea))
            curvas_AB_temporal_izquierda_2 = curvas_AB_temporal_i_izquierda_2
        End Set

    End Property

    'linea izquierda
    Public ReadOnly Property linea_A_B_izq() As linea

        Get
            Return linea_AB_izq
        End Get

    End Property

    'curva izquierda ab
    Public ReadOnly Property lacurva_A_B_izq() As List(Of linea)

        Get
            Return curvas_AB_izq
        End Get

    End Property

    'linea derecha
    Public ReadOnly Property linea_A_B_der() As linea

        Get
            Return linea_AB_der
        End Get

    End Property

    'linea derecha
    Public ReadOnly Property lacurva_A_B_der() As List(Of linea)

        Get
            Return curvas_AB_der
        End Get

    End Property

    Public Property pasada() As Double

        Get
            Return el_numero_de_la_pasada
        End Get

        Set(ByVal valor_pasada As Double)
            el_numero_de_la_pasada = valor_pasada
        End Set

    End Property


    'Calcula la posicin en modo A-B
    Public Sub calcula_posicion()
        Try
            If modo_i < 1 Or modo_i > 3 Then modo_i = 1

            Dim distancia_a As Double
            Dim distancia_b As Double
            Dim distancia_c As Double

            If (puntoA_coord_original.latitud <> 0 And puntoA_coord_original.longitud <> 0 And puntoB_coord_original.latitud <> 0 And puntoB_coord_original.longitud <> 0 And Modo = 1) Or (Modo = 2 And (Not Curva.Count = 0) And (Not Curva_xy.Count = 0)) Then
                'Debe encontrar el punto mas cercano.
                Dim elnumero As Integer


                'MODO RECTO
                '##### NUEVO calculo de la distancia a la linea
                Dim desfasage_absoluto As Double
                If Modo = 1 Then
                    'desfasage_i = linePointDist(xgps_a, ygps_a, xgps_b, ygps_b, principal.xgps, principal.ygps, False)
                    If Principal.el_modelo_cinematico = 0 Then
                        'desfasage_i = DistanceFromLine(Principal.xgps, Principal.ygps, xgps_a, ygps_a, xgps_b, ygps_b)
                        desfasage_absoluto = DistanceFromLine(Principal.xgps, Principal.ygps, Punto_A_original.xpunto, Punto_A_original.ypunto, Punto_B_original.xpunto, Punto_B_original.ypunto)
                    Else
                        'desfasage_i = DistanceFromLine(Principal.xgps_cinematico, Principal.ygps_cinematico, xgps_a, ygps_a, xgps_b, ygps_b)
                        desfasage_absoluto = DistanceFromLine(Principal.xgps_cinematico, Principal.ygps_cinematico, Punto_A_original.xpunto, Punto_A_original.ypunto, Punto_B_original.xpunto, Punto_B_original.ypunto)
                    End If
                    desfasage_i = Math.Abs(desfasage_absoluto - (Math.Abs(pasada1) * Principal.ancho_de_trabajo))

                    Dim bearing_baderillero_nuevo As Double, curso_nuevo As Double
                    Dim bearing_AB_nuevo As Double

                    'Acá determina el curso entre el punto actual y el punto 

                    Try

                        Try
                            Dim met_inv_nuevo As metodo_inverso
                            If Principal.el_modelo_cinematico = 0 Then
                                met_inv_nuevo = utiles.inverseVincenty(Principal.nueva_pos.latitud, Principal.nueva_pos.longitud, puntoB_coord_original.latitud, puntoB_coord_original.longitud)
                            Else
                                met_inv_nuevo = utiles.inverseVincenty(Principal.cinematico.IRP.latitud, Principal.cinematico.IRP.longitud, puntoB_coord_original.latitud, puntoB_coord_original.longitud)
                            End If
                            'met_inv = utiles.inverseVincenty(Principal.coordGps.y, Principal.coordGps.x, PuntoB_Coordenadas.latitud, PuntoB_Coordenadas.longitud)
                            bearing_baderillero_nuevo = met_inv_nuevo.bearing_inicial
                            met_inv_nuevo = Nothing
                        Catch
                            bearing_baderillero_nuevo = 0
                        End Try

                        Try
                            Dim met_inv_nuevo As metodo_inverso
                            met_inv_nuevo = utiles.inverseVincenty(PuntoA_Coordenadas.latitud, PuntoA_Coordenadas.longitud, PuntoB_Coordenadas.latitud, PuntoB_Coordenadas.longitud)
                            bearing_AB_nuevo = met_inv_nuevo.bearing_inicial
                            met_inv_nuevo = Nothing
                        Catch
                            bearing_AB_nuevo = 0
                        End Try

                        curso_nuevo = (bearing_baderillero_nuevo - bearing_AB_nuevo + 360) Mod 360
                        'bearing_AB = Nothing
                        bearing_baderillero_nuevo = Nothing
                    Catch
                        curso_nuevo = 0
                    End Try
                    'hasta acá lo nuevo para el desfasaje absoluto

                    Dim derecha_i_a As Boolean = False
                    Dim izquierda_i_a As Boolean = False

                    If curso_nuevo >= 180 And curso_nuevo < 360 Then derecha_i_a = True
                    If curso_nuevo >= 0 And curso_nuevo < 180 Then izquierda_i_a = True

                    curso_nuevo = Nothing

                    Dim bearing_cambio_nuevo As Double
                    If izquierda_i_a = True Then
                        bearing_cambio_nuevo = ((bearing_AB_nuevo - 90) + 360) Mod 360
                    End If
                    'si está a la derecha
                    If derecha_i_a = True Then
                        bearing_cambio_nuevo = ((bearing_AB_nuevo + 90) + 360) Mod 360
                    End If
                    bearing_AB_nuevo = Nothing
                    Dim pasada_anterior_ As Integer = pasada1
                    pasada1 = CInt((CInt(desfasage_absoluto - (Principal.ancho_de_trabajo / 2)) / Principal.ancho_de_trabajo) + 0.5)
                    If CInt(pasada1) < 1 And CInt(pasada1) > -1 Then
                        pasada1 = 0
                    Else
                        If derecha_i_a Then
                            pasada1 = pasada1
                        End If
                        If izquierda_i_a Then
                            pasada1 = -pasada1
                        End If
                    End If
                    el_numero_de_la_pasada = pasada1

                    If (pasada_anterior_ <> pasada1) Or Principal.cargado = True Then
                        Dim elcorredor As Double = (((CInt((CInt(desfasage_absoluto - (Principal.ancho_de_trabajo / 2)) / Principal.ancho_de_trabajo) + 0.5)) * Principal.ancho_de_trabajo))
                        'Aca arranca el codigo e prueba
                        Dim eldirecto3 As metodo_directo = utiles.directVincenty(puntoA_coord_original.latitud, puntoA_coord_original.longitud, bearing_cambio_nuevo, elcorredor)
                        puntoA_coord.latitud = eldirecto3.latitud
                        puntoA_coord.longitud = eldirecto3.longitud

                        eldirecto3 = utiles.directVincenty(puntoB_coord_original.latitud, puntoB_coord_original.longitud, bearing_cambio_nuevo, elcorredor)
                        puntoB_coord.latitud = eldirecto3.latitud
                        puntoB_coord.longitud = eldirecto3.longitud
                        eldirecto3 = Nothing

                        elcorredor = Nothing
                        Principal.cargado = False
                        posicion_lineas()
                    End If
                    bearing_cambio_nuevo = Nothing
                End If

                desfasage_absoluto = Nothing
                'HASTA ACÁ EL MODO RECTO




                'MODO CURVAS
                If Modo = 2 Then
                    'aca calcula la distancia a cada segmento de la curva AB
                    If (Not Curva.Count = 0) And (Not Curva_xy.Count = 0) Then
                        Try

                            'Encuentra el segmento que está mas cerca del punto (tractor o sembradora) actual
                            Dim desfasage_i_temp As Double
                            Dim desfasage_i_temp2 As Double = 1000000000
                            For elgiro = 0 To Curva_xy.Count - 2
                                If Principal.limpieza = True Then
                                    desfasage_i = 0
                                    Exit Sub
                                End If
                                If Principal.el_modelo_cinematico = 0 Then
                                    desfasage_i_temp = DistanceFromSegment(Principal.xgps, Principal.ygps, Curva_xy.Item(elgiro).xpunto, Curva_xy.Item(elgiro).ypunto, Curva_xy.Item(elgiro + 1).xpunto, Curva_xy.Item(elgiro + 1).ypunto)
                                Else
                                    desfasage_i_temp = DistanceFromSegment(Principal.xgps_cinematico, Principal.ygps_cinematico, Curva_xy.Item(elgiro).xpunto, Curva_xy.Item(elgiro).ypunto, Curva_xy.Item(elgiro + 1).xpunto, Curva_xy.Item(elgiro + 1).ypunto)
                                End If
                                If desfasage_i_temp2 > desfasage_i_temp Then
                                    desfasage_i_temp2 = desfasage_i_temp
                                    elnumero = elgiro
                                End If
                            Next
                            'este es el desfasaje
                            desfasage_i = desfasage_i_temp2
                            desfasage_i_temp = Nothing
                            desfasage_i_temp2 = Nothing

                            'Si el desfasaje es mayor a la mitad del ancho de trabajo
                            'determina en que dirección es, y corre la curva
                            If (desfasage_i > (Principal.ancho_de_trabajo / 2)) Then

                                'El segmeno mas cercano es el elgiro hacia elgiro + 1

                                'Acá empieza a correr la curva

                                'calcula de que lado del segmento está

                                'Acá debe calcular la distacia entre la linea A/B original y la linea A/B actual
                                '-------------------------------------------------------------------------------
                                Dim bearing_banderillero2 As Double, bearing_ab2 As Double, curso2 As Double


                                'calcula de que lado está

                                Try
                                    If Principal.limpieza = True Then
                                        Exit Sub
                                    End If
                                    Dim met_inv As metodo_inverso
                                    met_inv = utiles.inverseVincenty(Curva.Item(elnumero).latitud, Curva.Item(elnumero).longitud, Curva.Item(elnumero + 1).latitud, Curva.Item(elnumero + 1).longitud)
                                    bearing_ab2 = met_inv.bearing_inicial
                                    met_inv = Nothing
                                Catch
                                    bearing_ab2 = 0
                                End Try


                                'Acá determina el curso entre el punto actual y el punto B
                                Try
                                    Dim met_inv As metodo_inverso
                                    If Principal.limpieza = True Then
                                        desfasage_i = 0
                                        Exit Sub
                                    End If
                                    If Principal.el_modelo_cinematico = 0 Then
                                        met_inv = utiles.inverseVincenty(Principal.nueva_pos.latitud, Principal.nueva_pos.longitud, Curva.Item(elnumero + 1).latitud, Curva.Item(elnumero + 1).longitud)
                                    Else
                                        met_inv = utiles.inverseVincenty(Principal.cinematico.IRP.latitud, Principal.cinematico.IRP.longitud, Curva.Item(elnumero + 1).latitud, Curva.Item(elnumero + 1).longitud)
                                    End If
                                    bearing_banderillero2 = met_inv.bearing_inicial
                                    met_inv = Nothing
                                Catch
                                    bearing_banderillero2 = 0
                                End Try

                                elnumero = Nothing

                                curso2 = (bearing_banderillero2 - bearing_ab2 + 360) Mod 360
                                bearing_banderillero2 = Nothing
                                bearing_ab2 = Nothing
                                derecha_i = False
                                izquierda_i = False
                                'determina de que lado del segmento está
                                If curso2 > 180 And curso2 < 360 Then derecha_i = True
                                If curso2 > 0 And curso2 < 180 Then izquierda_i = True
                                If curso2 = 0 Or curso2 = 180 Or curso2 = 360 Then
                                    derecha_i = False
                                    izquierda_i = False
                                End If
                                curso2 = Nothing
                                'Hasta acá determina de ue lado del segmento está
                                '-------------------------------------------------------------------------------
                                If derecha_i = True Then

                                    numero_de_curva = numero_de_curva + 1
                                    If numero_de_curva > 2 Then numero_de_curva = 2

                                End If

                                If izquierda_i = True Then

                                    numero_de_curva = numero_de_curva - 1
                                    If numero_de_curva < -2 Then numero_de_curva = -2

                                End If

                                el_numero_de_la_pasada = numero_de_curva


                                'Determina el número de pasada de la curva

                                If Principal.limpieza = True Then
                                    Exit Sub
                                End If
                                If Not (izquierda = False And derecha = False) Then



                                    'hasta acá el calculo de que lado

                                    'Acá empiea a correr la curva
                                    '----


                                    If Principal.limpieza = True Then
                                        Exit Sub
                                    End If

                                    If numero_de_curva = -2 Then
                                        'cambia la curva por el valor de la curva temporal
                                        If Not IsNothing(Curva_menos_dos) Then
                                            If Not Curva_menos_dos.Count = 0 Then
                                                Curva.Clear()
                                                Curva.AddRange(Curva_menos_dos)
                                                If (Curva.Item(0).latitud = Curva.Item(1).latitud) And (Curva.Item(0).longitud = Curva.Item(1).longitud) Then
                                                    Curva.RemoveAt(0)
                                                End If
                                                If (Curva.Item(Curva.Count - 1).longitud = Curva.Item(Curva.Count - 2).longitud) And (Curva.Item(Curva.Count - 1).latitud = Curva.Item(Curva.Count - 2).latitud) Then
                                                    Curva.RemoveAt(Curva.Count - 1)
                                                End If
                                            End If
                                        End If
                                        If Not IsNothing(Curva_xy_menos_dos) Then
                                            If Not Curva_xy_menos_dos.Count = 0 Then
                                                Curva_xy.Clear()
                                                Curva_xy.AddRange(Curva_xy_menos_dos)
                                                If (Curva_xy.Item(0).xpunto = Curva_xy.Item(1).xpunto) And (Curva_xy.Item(0).ypunto = Curva_xy.Item(1).ypunto) Then
                                                    Curva_xy.RemoveAt(0)
                                                End If
                                                If (Curva_xy.Item(Curva_xy.Count - 1).xpunto = Curva_xy.Item(Curva_xy.Count - 2).xpunto) And (Curva_xy.Item(Curva_xy.Count - 1).ypunto = Curva_xy.Item(Curva_xy.Count - 2).ypunto) Then
                                                    Curva_xy.RemoveAt(Curva_xy.Count - 1)
                                                End If
                                                If (Curva_xy.Item(Curva_xy.Count - 1).xpunto = 0) And (Curva_xy.Item(Curva_xy.Count - 1).ypunto = 0) Then
                                                    Curva_xy.RemoveAt(Curva_xy.Count - 1)
                                                    Curva.RemoveAt(Curva.Count - 1)
                                                End If
                                                If (Curva_xy.Item(0).xpunto = 0) And (Curva_xy.Item(0).ypunto = 0) Then
                                                    Curva_xy.RemoveAt(0)
                                                    Curva.RemoveAt(0)
                                                End If
                                            End If
                                        End If
                                    End If

                                    If numero_de_curva = -1 Then
                                        'cambia la curva por el valor de la curva temporal
                                        If Not IsNothing(Curva_menos_uno) Then
                                            If Not Curva_menos_uno.Count = 0 Then
                                                Curva.Clear()
                                                Curva.AddRange(Curva_menos_uno)
                                                If (Curva.Item(0).latitud = Curva.Item(1).latitud) And (Curva.Item(0).longitud = Curva.Item(1).longitud) Then
                                                    Curva.RemoveAt(0)
                                                End If
                                                If (Curva.Item(Curva.Count - 1).longitud = Curva.Item(Curva.Count - 2).longitud) And (Curva.Item(Curva.Count - 1).latitud = Curva.Item(Curva.Count - 2).latitud) Then
                                                    Curva.RemoveAt(Curva.Count - 1)
                                                End If
                                            End If
                                        End If
                                        If Not IsNothing(Curva_xy_menos_uno) Then
                                            If Not Curva_xy_menos_uno.Count = 0 Then
                                                Curva_xy.Clear()
                                                Curva_xy.AddRange(Curva_xy_menos_uno)
                                                If (Curva_xy.Item(0).xpunto = Curva_xy.Item(1).xpunto) And (Curva_xy.Item(0).ypunto = Curva_xy.Item(1).ypunto) Then
                                                    Curva_xy.RemoveAt(0)
                                                End If
                                                If (Curva_xy.Item(Curva_xy.Count - 1).xpunto = Curva_xy.Item(Curva_xy.Count - 2).xpunto) And (Curva_xy.Item(Curva_xy.Count - 1).ypunto = Curva_xy.Item(Curva_xy.Count - 2).ypunto) Then
                                                    Curva_xy.RemoveAt(Curva_xy.Count - 1)
                                                End If
                                                If (Curva_xy.Item(Curva_xy.Count - 1).xpunto = 0) And (Curva_xy.Item(Curva_xy.Count - 1).ypunto = 0) Then
                                                    Curva_xy.RemoveAt(Curva_xy.Count - 1)
                                                    Curva.RemoveAt(Curva.Count - 1)
                                                End If
                                                If (Curva_xy.Item(0).xpunto = 0) And (Curva_xy.Item(0).ypunto = 0) Then
                                                    Curva_xy.RemoveAt(0)
                                                    Curva.RemoveAt(0)
                                                End If
                                            End If
                                        End If
                                    End If

                                    If numero_de_curva = 0 Then
                                        'cambia la curva por el valor de la curva temporal
                                        If Not IsNothing(Curva_cero) Then
                                            If Not Curva_cero.Count = 0 Then
                                                Curva.Clear()
                                                Curva.AddRange(Curva_cero)
                                                If (Curva.Item(0).latitud = Curva.Item(1).latitud) And (Curva.Item(0).longitud = Curva.Item(1).longitud) Then
                                                    Curva.RemoveAt(0)
                                                End If
                                                If (Curva.Item(Curva.Count - 1).longitud = Curva.Item(Curva.Count - 2).longitud) And (Curva.Item(Curva.Count - 1).latitud = Curva.Item(Curva.Count - 2).latitud) Then
                                                    Curva.RemoveAt(Curva.Count - 1)
                                                End If
                                            End If
                                        End If
                                        If Not IsNothing(Curva_xy_cero) Then
                                            If Not Curva_xy_cero.Count = 0 Then
                                                Curva_xy.Clear()
                                                Curva_xy.AddRange(Curva_xy_cero)
                                                If (Curva_xy.Item(0).xpunto = Curva_xy.Item(1).xpunto) And (Curva_xy.Item(0).ypunto = Curva_xy.Item(1).ypunto) Then
                                                    Curva_xy.RemoveAt(0)
                                                End If
                                                If (Curva_xy.Item(Curva_xy.Count - 1).xpunto = Curva_xy.Item(Curva_xy.Count - 2).xpunto) And (Curva_xy.Item(Curva_xy.Count - 1).ypunto = Curva_xy.Item(Curva_xy.Count - 2).ypunto) Then
                                                    Curva_xy.RemoveAt(Curva_xy.Count - 1)
                                                End If
                                                If (Curva_xy.Item(Curva_xy.Count - 1).xpunto = 0) And (Curva_xy.Item(Curva_xy.Count - 1).ypunto = 0) Then
                                                    Curva_xy.RemoveAt(Curva_xy.Count - 1)
                                                    Curva.RemoveAt(Curva.Count - 1)
                                                End If
                                                If (Curva_xy.Item(0).xpunto = 0) And (Curva_xy.Item(0).ypunto = 0) Then
                                                    Curva_xy.RemoveAt(0)
                                                    Curva.RemoveAt(0)
                                                End If
                                            End If
                                        End If
                                    End If

                                    If numero_de_curva = 1 Then
                                        'cambia la curva por el valor de la curva temporal
                                        If Not IsNothing(Curva_mas_uno) Then
                                            If Not Curva_mas_uno.Count = 0 Then
                                                Curva.Clear()
                                                Curva.AddRange(Curva_mas_uno)
                                                If (Curva.Item(0).latitud = Curva.Item(1).latitud) And (Curva.Item(0).longitud = Curva.Item(1).longitud) Then
                                                    Curva.RemoveAt(0)
                                                End If
                                                If (Curva.Item(Curva.Count - 1).longitud = Curva.Item(Curva.Count - 2).longitud) And (Curva.Item(Curva.Count - 1).latitud = Curva.Item(Curva.Count - 2).latitud) Then
                                                    Curva.RemoveAt(Curva.Count - 1)
                                                End If
                                            End If
                                        End If
                                        If Not IsNothing(Curva_xy_mas_uno) Then
                                            If Not Curva_xy_mas_uno.Count = 0 Then
                                                Curva_xy.Clear()
                                                Curva_xy.AddRange(Curva_xy_mas_uno)
                                                If (Curva_xy.Item(0).xpunto = Curva_xy.Item(1).xpunto) And (Curva_xy.Item(0).ypunto = Curva_xy.Item(1).ypunto) Then
                                                    Curva_xy.RemoveAt(0)
                                                End If
                                                If (Curva_xy.Item(Curva_xy.Count - 1).xpunto = Curva_xy.Item(Curva_xy.Count - 2).xpunto) And (Curva_xy.Item(Curva_xy.Count - 1).ypunto = Curva_xy.Item(Curva_xy.Count - 2).ypunto) Then
                                                    Curva_xy.RemoveAt(Curva_xy.Count - 1)
                                                End If
                                                If (Curva_xy.Item(Curva_xy.Count - 1).xpunto = 0) And (Curva_xy.Item(Curva_xy.Count - 1).ypunto = 0) Then
                                                    Curva_xy.RemoveAt(Curva_xy.Count - 1)
                                                    Curva.RemoveAt(Curva.Count - 1)
                                                End If
                                                If (Curva_xy.Item(0).xpunto = 0) And (Curva_xy.Item(0).ypunto = 0) Then
                                                    Curva_xy.RemoveAt(0)
                                                    Curva.RemoveAt(0)
                                                End If
                                            End If
                                        End If
                                    End If

                                    If numero_de_curva = 2 Then
                                        'cambia la curva por el valor de la curva temporal
                                        If Not IsNothing(Curva_mas_dos) Then
                                            If Not Curva_mas_dos.Count = 0 Then
                                                Curva.Clear()
                                                Curva.AddRange(Curva_mas_dos)
                                                If (Curva.Item(0).latitud = Curva.Item(1).latitud) And (Curva.Item(0).longitud = Curva.Item(1).longitud) Then
                                                    Curva.RemoveAt(0)
                                                End If
                                                If (Curva.Item(Curva.Count - 1).longitud = Curva.Item(Curva.Count - 2).longitud) And (Curva.Item(Curva.Count - 1).latitud = Curva.Item(Curva.Count - 2).latitud) Then
                                                    Curva.RemoveAt(Curva.Count - 1)
                                                End If
                                            End If
                                        End If
                                        If Not IsNothing(Curva_xy_mas_dos) Then
                                            If Not Curva_xy_mas_dos.Count = 0 Then
                                                Curva_xy.Clear()
                                                Curva_xy.AddRange(Curva_xy_mas_dos)
                                                If (Curva_xy.Item(0).xpunto = Curva_xy.Item(1).xpunto) And (Curva_xy.Item(0).ypunto = Curva_xy.Item(1).ypunto) Then
                                                    Curva_xy.RemoveAt(0)
                                                End If
                                                If (Curva_xy.Item(Curva_xy.Count - 1).xpunto = Curva_xy.Item(Curva_xy.Count - 2).xpunto) And (Curva_xy.Item(Curva_xy.Count - 1).ypunto = Curva_xy.Item(Curva_xy.Count - 2).ypunto) Then
                                                    Curva_xy.RemoveAt(Curva_xy.Count - 1)
                                                End If
                                                If (Curva_xy.Item(Curva_xy.Count - 1).xpunto = 0) And (Curva_xy.Item(Curva_xy.Count - 1).ypunto = 0) Then
                                                    Curva_xy.RemoveAt(Curva_xy.Count - 1)
                                                    Curva.RemoveAt(Curva.Count - 1)
                                                End If
                                                If (Curva_xy.Item(0).xpunto = 0) And (Curva_xy.Item(0).ypunto = 0) Then
                                                    Curva_xy.RemoveAt(0)
                                                    Curva.RemoveAt(0)
                                                End If
                                            End If
                                        End If
                                    End If







                                    'tengo que proyectar el ultimo punto


                                    'PROLONGA PUNTO A Y B

                                    Dim punto_a_prolongado As Banderillero.coord
                                    Dim punto_b_prolongado As Banderillero.coord

                                    Try
                                        met_inv7 = utiles.inverseVincenty(Curva.Item(Curva.Count - 1).latitud, Curva.Item(Curva.Count - 1).longitud, Curva.Item(0).latitud, Curva.Item(0).longitud)

                                        eldirecto7 = utiles.directVincenty(Curva.Item(0).latitud, Curva.Item(0).longitud, met_inv7.bearing_inicial, 10000)
                                        punto_a_prolongado.latitud = eldirecto7.latitud
                                        punto_a_prolongado.longitud = eldirecto7.longitud
                                    Catch
                                    End Try


                                    Try
                                        'met_inv7 = utiles.inverseVincenty(Curva.Item(Curva.Count - 2).latitud, Curva.Item(Curva.Count - 2).longitud, Curva.Item(Curva.Count - 1).latitud, Curva.Item(Curva.Count - 1).longitud)

                                        'eldirecto7 = utiles.directVincenty(Curva.Item(Curva.Count - 1).latitud, Curva.Item(Curva.Count - 1).longitud, met_inv7.bearing_inicial, 10000)
                                        eldirecto7 = utiles.directVincenty(Curva.Item(Curva.Count - 1).latitud, Curva.Item(Curva.Count - 1).longitud, met_inv7.bearing_final, 10000)
                                        punto_b_prolongado.latitud = eldirecto7.latitud
                                        punto_b_prolongado.longitud = eldirecto7.longitud
                                    Catch
                                    End Try





                                    Curva.Item(0) = punto_a_prolongado
                                    'band.lista_de_curvas_ab.Item(0) = band.Curva
                                    Curva.Item(Curva.Count - 1) = punto_b_prolongado

                                    punto_a_prolongado = Nothing
                                    punto_b_prolongado = Nothing

                                    'arma la x y la y
                                    Dim lasx
                                    Dim lasy
                                    Dim xgps As Double
                                    Dim ygps As Double
                                    Dim punto_curva_xy As Banderillero.puntogps

                                    'PUNTO A
                                    xgps = 0
                                    lasx = utiles.inverseVincenty(Principal.ygpsinicial, Principal.xgpsinicial, Principal.ygpsinicial, Curva.Item(0).longitud)
                                    If Principal.xgpsinicial < Curva.Item(0).longitud Then
                                        xgps = lasx.distancia
                                    Else
                                        xgps = -lasx.distancia
                                    End If
                                    ygps = 0
                                    lasy = utiles.inverseVincenty(Principal.ygpsinicial, Principal.xgpsinicial, Curva.Item(0).latitud, Principal.xgpsinicial)
                                    If Principal.ygpsinicial < Curva.Item(0).latitud Then
                                        ygps = lasy.distancia
                                    Else
                                        ygps = -lasy.distancia
                                    End If

                                    punto_curva_xy.xpunto = xgps
                                    punto_curva_xy.ypunto = ygps
                                    'hasta aca calculo la posicion de la nueva curva_xy
                                    Curva_xy.Item(0) = punto_curva_xy

                                    'PUNTO B
                                    xgps = 0
                                    lasx = utiles.inverseVincenty(Principal.ygpsinicial, Principal.xgpsinicial, Principal.ygpsinicial, Curva.Item(Curva.Count - 1).longitud)
                                    If Principal.xgpsinicial < Curva.Item(Curva.Count - 1).longitud Then
                                        xgps = lasx.distancia
                                    Else
                                        xgps = -lasx.distancia
                                    End If
                                    ygps = 0
                                    lasy = utiles.inverseVincenty(Principal.ygpsinicial, Principal.xgpsinicial, Curva.Item(Curva.Count - 1).latitud, Principal.xgpsinicial)
                                    If Principal.ygpsinicial < Curva.Item(Curva.Count - 1).latitud Then
                                        ygps = lasy.distancia
                                    Else
                                        ygps = -lasy.distancia
                                    End If

                                    punto_curva_xy.xpunto = xgps
                                    punto_curva_xy.ypunto = ygps
                                    'hasta aca calculo la posicion de la nueva curva_xy
                                    Curva_xy.Item(Curva_xy.Count - 1) = (punto_curva_xy)

                                    lasx = Nothing
                                    lasy = Nothing
                                    xgps = Nothing
                                    ygps = Nothing
                                    punto_curva_xy = Nothing
                                    'HASTA ACA PROLONGO LOS PUNTOS A Y B



                                    Curva_xy_temporal.Clear()
                                    Curva_temporal.Clear()
                                    '----
                                    'Hasta acá corre la curva
                                    'muestra la curva
                                    posicion_curvas_Ab()
                                End If
                            End If
                        Catch ex As Exception
                            Dim eee As String = ex.Message
                            eee = Nothing
                        End Try
                    End If
                    'hasta aca el calculo de la distancia a los segmentos de la curva AB
                End If

                'HASTA ACA EL MODO CURVAS

                '##### hasta aca NUEVO calculo de la distancia a la linea


                posicion_cabeceras()



                'Dibuja los indicadores del banderillero 1 x cada 30cm de desfasaje

                Dim el_desfasage As Double
                el_desfasage = desfasage_i

                Dim el_curso As Double
                Dim iz As Boolean = False, der As Boolean = False

                Try
                    el_curso = Math.Abs(((Principal.gradoGps - bearing_AB) + 360) Mod 360)
                    If derecha = True Then
                        If el_curso >= 0 And el_curso < 90 Then
                            '">>> "
                            iz = True
                        End If
                        If el_curso > 90 And el_curso <= 180 Then
                            'TextBox10.Text = "<<< "
                            der = True
                        End If
                        If el_curso >= 180 And el_curso < 270 Then
                            'TextBox10.Text = "<<< "
                            der = True
                        End If
                        If el_curso > 270 And el_curso <= 360 Then
                            'TextBox10.Text = ">>> "
                            '">>> "
                            iz = True
                        End If
                    Else
                        If el_curso >= 0 And el_curso < 90 Then
                            'TextBox10.Text = "<<< "
                            der = True
                        End If
                        If el_curso > 90 And el_curso <= 180 Then
                            'TextBox10.Text = ">>> "
                            '">>> "
                            iz = True
                        End If
                        If el_curso >= 180 And el_curso < 270 Then
                            'TextBox10.Text = ">>> "
                            '">>> "
                            iz = True
                        End If
                        If el_curso > 270 And el_curso <= 360 Then
                            'TextBox10.Text = "<<< "
                            der = True
                        End If
                    End If
                Catch
                End Try

                el_curso = Nothing
                mensaje_i = "wwwwwwwwwwwwwwwpvvvvvvvvvvvvvvv"
                indi = 0
                If iz = True Then
                    'dibuja a la izquierda indicando a la derecha
                    'If el_desfasage <= (umbral_desviacion_i + (tramo_luz * 15)) And el_desfasage > (umbral_desviacion_i + (tramo_luz * 14)) Then
                    If el_desfasage > (umbral_desviacion_i + (tramo_luz * 14)) Then
                        indi = 1
                        mensaje_i = "uuuuuuuuuuuuuuurvvvvvvvvvvvvvvv"
                    ElseIf el_desfasage <= (umbral_desviacion_i + (tramo_luz * 14)) And el_desfasage > (umbral_desviacion_i + (tramo_luz * 13)) Then
                        indi = 2
                        mensaje_i = "wuuuuuuuuuuuuuurvvvvvvvvvvvvvvv"
                    ElseIf el_desfasage <= (umbral_desviacion_i + (tramo_luz * 13)) And el_desfasage > (umbral_desviacion_i + (tramo_luz * 12)) Then
                        indi = 3
                        mensaje_i = "wwuuuuuuuuuuuuurvvvvvvvvvvvvvvv"
                    ElseIf el_desfasage <= (umbral_desviacion_i + (tramo_luz * 12)) And el_desfasage > (umbral_desviacion_i + (tramo_luz * 11)) Then
                        indi = 4
                        mensaje_i = "wwwuuuuuuuuuuuurvvvvvvvvvvvvvvv"
                    ElseIf el_desfasage <= (umbral_desviacion_i + (tramo_luz * 11)) And el_desfasage > (umbral_desviacion_i + (tramo_luz * 10)) Then
                        indi = 5
                        mensaje_i = "wwwwuuuuuuuuuuurvvvvvvvvvvvvvvv"
                    ElseIf el_desfasage <= (umbral_desviacion_i + (tramo_luz * 10)) And el_desfasage > (umbral_desviacion_i + (tramo_luz * 9)) Then
                        indi = 6
                        mensaje_i = "wwwwwuuuuuuuuuurvvvvvvvvvvvvvvv"
                    ElseIf el_desfasage <= (umbral_desviacion_i + (tramo_luz * 9)) And el_desfasage > (umbral_desviacion_i + (tramo_luz * 8)) Then
                        indi = 7
                        mensaje_i = "wwwwwwuuuuuuuuurvvvvvvvvvvvvvvv"
                    ElseIf el_desfasage <= (umbral_desviacion_i + (tramo_luz * 8)) And el_desfasage > (umbral_desviacion_i + (tramo_luz * 7)) Then
                        indi = 8
                        mensaje_i = "wwwwwwwuuuuuuuurvvvvvvvvvvvvvvv"
                    ElseIf el_desfasage <= (umbral_desviacion_i + (tramo_luz * 7)) And el_desfasage > (umbral_desviacion_i + (tramo_luz * 6)) Then
                        indi = 9
                        mensaje_i = "wwwwwwwwuuuuuuurvvvvvvvvvvvvvvv"
                    ElseIf el_desfasage <= (umbral_desviacion_i + (tramo_luz * 6)) And el_desfasage > (umbral_desviacion_i + (tramo_luz * 5)) Then
                        indi = 10
                        mensaje_i = "wwwwwwwwwuuuuuurvvvvvvvvvvvvvvv"
                    ElseIf el_desfasage <= (umbral_desviacion_i + (tramo_luz * 5)) And el_desfasage > (umbral_desviacion_i + (tramo_luz * 4)) Then
                        indi = 11
                        mensaje_i = "wwwwwwwwwwuuuuurvvvvvvvvvvvvvvv"
                    ElseIf el_desfasage <= (umbral_desviacion_i + (tramo_luz * 4)) And el_desfasage > (umbral_desviacion_i + (tramo_luz * 3)) Then
                        indi = 12
                        mensaje_i = "wwwwwwwwwwwuuuurvvvvvvvvvvvvvvv"
                        'GMapControl1.Invalidate()
                    ElseIf el_desfasage <= (umbral_desviacion_i + (tramo_luz * 3)) And el_desfasage > (umbral_desviacion_i + (tramo_luz * 2)) Then
                        indi = 13
                        mensaje_i = "wwwwwwwwwwwwuuurvvvvvvvvvvvvvvv"
                        'GMapControl1.Invalidate()
                    ElseIf el_desfasage <= (umbral_desviacion_i + (tramo_luz * 2)) And el_desfasage > (umbral_desviacion_i + (tramo_luz * 1)) Then
                        indi = 14
                        mensaje_i = "wwwwwwwwwwwwwuurvvvvvvvvvvvvvvv"
                        'GMapControl1.Invalidate()
                    ElseIf el_desfasage <= (umbral_desviacion_i + (tramo_luz * 1)) And el_desfasage > umbral_desviacion_i Then
                        indi = 15
                        mensaje_i = "wwwwwwwwwwwwwwurvvvvvvvvvvvvvvv"
                    End If

                End If
                If der = True Then
                    'dibuja a la derecha indicando a la izquierda
                    'If el_desfasage <= (umbral_desviacion_i + (tramo_luz * 15)) And el_desfasage > (umbral_desviacion_i + (tramo_luz * 14)) Then
                    If el_desfasage > (umbral_desviacion_i + (tramo_luz * 14)) Then
                        indi = 16
                        mensaje_i = "wwwwwwwwwwwwwwwrttttttttttttttt"
                    ElseIf el_desfasage <= (umbral_desviacion_i + (tramo_luz * 14)) And el_desfasage > (umbral_desviacion_i + (tramo_luz * 13)) Then
                        indi = 17
                        mensaje_i = "wwwwwwwwwwwwwwwrttttttttttttttv"
                    ElseIf el_desfasage <= (umbral_desviacion_i + (tramo_luz * 13)) And el_desfasage > (umbral_desviacion_i + (tramo_luz * 12)) Then
                        indi = 18
                        mensaje_i = "wwwwwwwwwwwwwwwrtttttttttttttvv"
                    ElseIf el_desfasage <= (umbral_desviacion_i + (tramo_luz * 12)) And el_desfasage > (umbral_desviacion_i + (tramo_luz * 11)) Then
                        indi = 19
                        mensaje_i = "wwwwwwwwwwwwwwwrttttttttttttvvv"
                    ElseIf el_desfasage <= (umbral_desviacion_i + (tramo_luz * 11)) And el_desfasage > (umbral_desviacion_i + (tramo_luz * 10)) Then
                        indi = 20
                        mensaje_i = "wwwwwwwwwwwwwwwrtttttttttttvvvv"
                    ElseIf el_desfasage <= (umbral_desviacion_i + (tramo_luz * 10)) And el_desfasage > (umbral_desviacion_i + (tramo_luz * 9)) Then
                        indi = 21
                        mensaje_i = "wwwwwwwwwwwwwwwrttttttttttvvvvv"
                    ElseIf el_desfasage <= (umbral_desviacion_i + (tramo_luz * 9)) And el_desfasage > (umbral_desviacion_i + (tramo_luz * 8)) Then
                        indi = 22
                        mensaje_i = "wwwwwwwwwwwwwwwrtttttttttvvvvvv"
                    ElseIf el_desfasage <= (umbral_desviacion_i + (tramo_luz * 8)) And el_desfasage > (umbral_desviacion_i + (tramo_luz * 7)) Then
                        indi = 23
                        mensaje_i = "wwwwwwwwwwwwwwwrttttttttvvvvvvv"
                    ElseIf el_desfasage <= (umbral_desviacion_i + (tramo_luz * 7)) And el_desfasage > (umbral_desviacion_i + (tramo_luz * 6)) Then
                        indi = 24
                        mensaje_i = "wwwwwwwwwwwwwwwrtttttttvvvvvvvv"
                    ElseIf el_desfasage <= (umbral_desviacion_i + (tramo_luz * 6)) And el_desfasage > (umbral_desviacion_i + (tramo_luz * 5)) Then
                        indi = 25
                        mensaje_i = "wwwwwwwwwwwwwwwrttttttvvvvvvvvv"
                    ElseIf el_desfasage <= (umbral_desviacion_i + (tramo_luz * 5)) And el_desfasage > (umbral_desviacion_i + (tramo_luz * 4)) Then
                        indi = 26
                        mensaje_i = "wwwwwwwwwwwwwwwrtttttvvvvvvvvvv"
                    ElseIf el_desfasage <= (umbral_desviacion_i + (tramo_luz * 4)) And el_desfasage > (umbral_desviacion_i + (tramo_luz * 3)) Then
                        indi = 27
                        mensaje_i = "wwwwwwwwwwwwwwwrttttvvvvvvvvvvv"
                    ElseIf el_desfasage <= (umbral_desviacion_i + (tramo_luz * 3)) And el_desfasage > (umbral_desviacion_i + (tramo_luz * 2)) Then
                        indi = 28
                        mensaje_i = "wwwwwwwwwwwwwwwrtttvvvvvvvvvvvv"
                    ElseIf el_desfasage <= (umbral_desviacion_i + (tramo_luz * 2)) And el_desfasage > (umbral_desviacion_i + (tramo_luz * 1)) Then
                        indi = 29
                        mensaje_i = "wwwwwwwwwwwwwwwrttvvvvvvvvvvvvv"
                    ElseIf el_desfasage <= (umbral_desviacion_i + (tramo_luz * 1)) And el_desfasage > umbral_desviacion_i Then
                        indi = 30
                        mensaje_i = "wwwwwwwwwwwwwwwrtvvvvvvvvvvvvvv"
                    End If
                End If

                el_desfasage = Nothing

                curso = Nothing
            End If


            distancia_a = Nothing
            distancia_b = Nothing
            distancia_c = Nothing

        Catch
        End Try
        Try
            ClearMemory()
        Catch
        End Try
    End Sub
    Public Function calcula_posicion_autopiloto(ByVal x_lookahead As Double, y_lookahead As Double) As punto_y_distancia
        Dim resultado_punto_y_distancia As New punto_y_distancia
        Try

            If modo_i < 1 Or modo_i > 3 Then modo_i = 1


            If puntoA_coord_original.latitud <> 0 And puntoA_coord_original.longitud <> 0 And puntoB_coord_original.latitud <> 0 And puntoB_coord_original.longitud <> 0 Then

                If Modo = 1 Then

                    Try

                        'Encuentra el segmento que está mas cerca del punto (tractor o sembradora) actual

                        If Principal.limpieza = True Then
                            Exit Function
                        End If
                        Dim desfasage_i_temp As punto_y_distancia
                        Dim desfasage_i_temp2 As Double


                        'prolongo los puntos de la linea
                        Dim xgps_b1 As Double, ygps_b1 As Double
                        Dim xgps_a1 As Double, ygps_a1 As Double
                        Dim a1 As Double, b1 As Double, c1 As Double
                        Dim a As Double, b As Double
                        Dim alfa As Double
                        a = Math.Abs(xgps_b - xgps_a)
                        b = Math.Abs(ygps_b - ygps_a)
                        'c = Math.Sqrt(Math.Pow(a, 2) * Math.Pow(b, 2))
                        alfa = Math.Atan(a / b)
                        c1 = 100000
                        a1 = c1 * Math.Sin(alfa)
                        b1 = c1 * Math.Cos(alfa)

                        If a1 <= 0 Or b1 <= 0 Or alfa <= 0 Then
                            MessageBox.Show("hay un problema")
                        End If

                        'punto b y punto a

                        If xgps_b < xgps_a Then
                            xgps_b1 = xgps_b - a1
                            xgps_a1 = xgps_a + a1
                        Else
                            xgps_b1 = xgps_b + a1
                            xgps_a1 = xgps_a - a1
                        End If
                        If xgps_b = xgps_a Then
                            xgps_b1 = xgps_b
                            xgps_a1 = xgps_a
                        End If

                        If ygps_b < ygps_a Then
                            ygps_b1 = ygps_b - b1
                            ygps_a1 = ygps_a + b1
                        Else
                            ygps_b1 = ygps_b + b1
                            ygps_a1 = ygps_a - b1
                        End If
                        If ygps_b = ygps_a Then
                            ygps_b1 = ygps_b
                            ygps_a1 = ygps_a
                        End If

                        'xgps_b1 = xgps_b
                        'xgps_a1 = xgps_a
                        'ygps_b1 = ygps_b
                        'ygps_a1 = ygps_a


                        'hasta acá prolongo los puntos de la linea

                        desfasage_i_temp = DistanceFromSegmentAutopiloto(x_lookahead, y_lookahead, xgps_a1, ygps_a1, xgps_b1, ygps_b1)

                        xgps_b1 = Nothing
                        ygps_b1 = Nothing
                        xgps_a1 = Nothing
                        ygps_a1 = Nothing
                        a1 = Nothing
                        b1 = Nothing
                        c1 = Nothing
                        a = Nothing
                        b = Nothing
                        alfa = Nothing

                        resultado_punto_y_distancia.distancia = desfasage_i_temp.distancia
                        resultado_punto_y_distancia.x = desfasage_i_temp.x
                        resultado_punto_y_distancia.y = desfasage_i_temp.y

                        desfasage_i_temp = Nothing
                        desfasage_i_temp2 = Nothing


                    Catch ex As Exception
                        Dim eee As String = ex.Message
                        eee = Nothing
                    End Try

                End If

                'Debe encontrar el punto mas cercano.
                If Modo = 2 Then
                    'aca calcula la distancia a cada segmento de la curva AB
                    If (Not Curva.Count = 0) And (Not Curva_xy.Count = 0) Then
                        Try

                            'Encuentra el segmento que está mas cerca del punto (tractor o sembradora) actual
                            Dim desfasage_i_temp As punto_y_distancia
                            Dim desfasage_i_temp2 As Double = 1000000000
                            For elgiro = 0 To Curva_xy.Count - 2
                                If Principal.limpieza = True Then
                                    Exit Function
                                End If

                                desfasage_i_temp = DistanceFromSegmentAutopiloto(x_lookahead, y_lookahead, Curva_xy.Item(elgiro).xpunto, Curva_xy.Item(elgiro).ypunto, Curva_xy.Item(elgiro + 1).xpunto, Curva_xy.Item(elgiro + 1).ypunto)

                                If desfasage_i_temp2 > desfasage_i_temp.distancia Then
                                    desfasage_i_temp2 = desfasage_i_temp.distancia
                                    resultado_punto_y_distancia.distancia = desfasage_i_temp.distancia
                                    resultado_punto_y_distancia.x = desfasage_i_temp.x
                                    resultado_punto_y_distancia.y = desfasage_i_temp.y
                                    'tiene que devolver tambien x e y del punto
                                End If
                            Next
                            'este es el desfasaje

                            desfasage_i_temp = Nothing
                            desfasage_i_temp2 = Nothing


                        Catch ex As Exception
                            Dim eee As String = ex.Message
                            eee = Nothing
                        End Try
                    End If
                    'hasta aca el calculo de la distancia a los segmentos de la curva AB
                End If

                'HASTA ACA EL MODO CURVAS
            End If

        Catch
        End Try

        Return resultado_punto_y_distancia

        Try
            ClearMemory()
        Catch
        End Try
    End Function

    Public Sub posicion_cabeceras()
        Try
            If puntoA_coord.latitud <> 0 And puntoA_coord.longitud <> 0 And puntoB_coord.latitud <> 0 And puntoB_coord.longitud <> 0 Then
                Dim punto_cabecera As Banderillero.coord
                Dim bearing_ab7 As Double
                If Modo = 1 Then
                    Try
                        met_inv7 = utiles.inverseVincenty(puntoA_coord.latitud, puntoA_coord.longitud, puntoB_coord.latitud, puntoB_coord.longitud)
                        bearing_ab7 = met_inv7.bearing_inicial
                        'met_inv7 = Nothing
                    Catch
                        bearing_ab7 = 0
                    End Try
                    eldirecto7 = utiles.directVincenty(puntoA_coord.latitud, puntoA_coord.longitud, ((bearing_ab7 + 90) Mod 360), 200)
                    punto_cabecera.latitud = eldirecto7.latitud
                    punto_cabecera.longitud = eldirecto7.longitud
                    CabeceraA_Coordenada_1 = punto_cabecera
                    'punto a 2
                    eldirecto7 = utiles.directVincenty(puntoA_coord.latitud, puntoA_coord.longitud, ((bearing_ab7 - 90) Mod 360), 200)
                    punto_cabecera.latitud = eldirecto7.latitud
                    punto_cabecera.longitud = eldirecto7.longitud
                    CabeceraA_Coordenada_2 = punto_cabecera
                    'punto b 1
                    eldirecto7 = utiles.directVincenty(puntoB_coord.latitud, puntoB_coord.longitud, ((bearing_ab7 - 90) Mod 360), 200)
                    punto_cabecera.latitud = eldirecto7.latitud
                    punto_cabecera.longitud = eldirecto7.longitud
                    CabeceraB_Coordenada_1 = punto_cabecera
                    'punto b 2
                    eldirecto7 = utiles.directVincenty(puntoB_coord.latitud, puntoB_coord.longitud, ((bearing_ab7 + 90) Mod 360), 200)
                    punto_cabecera.latitud = eldirecto7.latitud
                    punto_cabecera.longitud = eldirecto7.longitud
                    CabeceraB_Coordenada_2 = punto_cabecera
                Else
                    Try
                        met_inv7 = utiles.inverseVincenty(Curva.Item(1).latitud, Curva.Item(1).longitud, Curva.Item(Curva.Count - 2).latitud, Curva.Item(Curva.Count - 2).longitud)
                        bearing_ab7 = met_inv7.bearing_inicial
                        'met_inv7 = Nothing
                    Catch
                        bearing_ab7 = 0
                    End Try
                    eldirecto7 = utiles.directVincenty(Curva.Item(1).latitud, Curva.Item(1).longitud, ((bearing_ab7 + 90) Mod 360), 200)
                    punto_cabecera.latitud = eldirecto7.latitud
                    punto_cabecera.longitud = eldirecto7.longitud
                    CabeceraA_Coordenada_1 = punto_cabecera
                    'punto a 2
                    eldirecto7 = utiles.directVincenty(Curva.Item(1).latitud, Curva.Item(1).longitud, ((bearing_ab7 - 90) Mod 360), 200)
                    punto_cabecera.latitud = eldirecto7.latitud
                    punto_cabecera.longitud = eldirecto7.longitud
                    CabeceraA_Coordenada_2 = punto_cabecera
                    'punto b 1
                    eldirecto7 = utiles.directVincenty(Curva.Item(Curva.Count - 2).latitud, Curva.Item(Curva.Count - 2).longitud, ((bearing_ab7 - 90) Mod 360), 200)
                    punto_cabecera.latitud = eldirecto7.latitud
                    punto_cabecera.longitud = eldirecto7.longitud
                    CabeceraB_Coordenada_1 = punto_cabecera
                    'punto b 2
                    eldirecto7 = utiles.directVincenty(Curva.Item(Curva.Count - 2).latitud, Curva.Item(Curva.Count - 2).longitud, ((bearing_ab7 + 90) Mod 360), 200)
                    punto_cabecera.latitud = eldirecto7.latitud
                    punto_cabecera.longitud = eldirecto7.longitud
                    CabeceraB_Coordenada_2 = punto_cabecera
                End If

                punto_cabecera = Nothing
                bearing_ab7 = Nothing

                'cabecera A
                Dim xgps_a7 As Double
                Dim ygps_a7 As Double
                Dim xgps_b7 As Double
                Dim ygps_b7 As Double
                Dim curso_AB7 As metodo_inverso = utiles.inverseVincenty(CabeceraA_Coordenada_1.latitud, CabeceraA_Coordenada_1.longitud, CabeceraA_Coordenada_2.latitud, CabeceraA_Coordenada_2.longitud)
                Dim cursoab7 = (-1 * curso_AB7.bearing_final)
                'Con el curso, corro los puntos 10000 metros para cada lado
                'Dim nuevo_puntoA As metodo_directo = utiles.directVincenty(puntoA_coord.latitud, puntoA_coord.longitud, curso_AB7.bearing_inicial, 1)

                Dim lasx7 As Double, lasy7 As Double

                lasx7 = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Principal.posicion_inicial.latitud, CabeceraA_Coordenada_1.longitud).distancia
                'lasx7 = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, principal.posicion_inicial.latitud, nuevo_puntoA.longitud).distancia
                ' If principal.posicion_inicial.longitud < nuevo_puntoA.longitud Then
                If Principal.posicion_inicial.longitud < CabeceraA_Coordenada_1.longitud Then
                    xgps_a7 = lasx7
                Else
                    xgps_a7 = -lasx7
                End If

                'lasy7 = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, nuevo_puntoA.latitud, principal.posicion_inicial.longitud).distancia
                lasy7 = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, CabeceraA_Coordenada_1.latitud, Principal.posicion_inicial.longitud).distancia
                'If principal.posicion_inicial.latitud < nuevo_puntoA.latitud Then
                If Principal.posicion_inicial.latitud < CabeceraA_Coordenada_1.latitud Then
                    ygps_a7 = lasy7
                Else
                    ygps_a7 = -lasy7
                End If



                'Dim nuevo_puntoB As metodo_directo = utiles.directVincenty(puntoB_coord.latitud, puntoB_coord.longitud, curso_AB7.bearing_final, 1)


                'lasx7 = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, principal.posicion_inicial.latitud, nuevo_puntoB.longitud).distancia
                lasx7 = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Principal.posicion_inicial.latitud, CabeceraA_Coordenada_2.longitud).distancia
                'If principal.posicion_inicial.longitud < nuevo_puntoB.longitud Then
                If Principal.posicion_inicial.longitud < CabeceraA_Coordenada_2.longitud Then
                    xgps_b7 = lasx7
                Else
                    xgps_b7 = -lasx7
                End If
                'lasy7 = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, nuevo_puntoB.latitud, principal.posicion_inicial.longitud).distancia
                lasy7 = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, CabeceraA_Coordenada_2.latitud, Principal.posicion_inicial.longitud).distancia
                If Principal.posicion_inicial.latitud < CabeceraA_Coordenada_2.latitud Then
                    ygps_b7 = lasy7
                Else
                    ygps_b7 = -lasy7
                End If



                Dim factor As Double = ((Principal.Opengl.pers - 10) * 0.0018) + 0.03

                'el factor original era 0.1
                Dim xright_a As Double, yright_a As Double, xleft_a As Double, yleft_a As Double
                Dim xright_b As Double, yright_b As Double, xleft_b As Double, yleft_b As Double
                xright_a = (xgps_a7 + Math.Cos(Math.PI * (cursoab7) / 180.0R) * factor)
                yright_a = (ygps_a7 + Math.Sin(Math.PI * (cursoab7) / 180.0R) * factor)
                xleft_a = (xgps_a7 - Math.Cos(Math.PI * (cursoab7) / 180.0R) * factor)
                yleft_a = (ygps_a7 - Math.Sin(Math.PI * (cursoab7) / 180.0R) * factor)
                xright_b = (xgps_b7 + Math.Cos(Math.PI * (cursoab7) / 180.0R) * factor)
                yright_b = (ygps_b7 + Math.Sin(Math.PI * (cursoab7) / 180.0R) * factor)
                xleft_b = (xgps_b7 - Math.Cos(Math.PI * (cursoab7) / 180.0R) * factor)
                yleft_b = (ygps_b7 - Math.Sin(Math.PI * (cursoab7) / 180.0R) * factor)


                Dim linea_A As linea


                linea_A.xleft_a = xleft_a
                linea_A.yleft_a = yleft_a
                linea_A.xright_a = xright_a
                linea_A.yright_a = yright_a

                linea_A.xleft_b = xleft_b
                linea_A.yleft_b = yleft_b
                linea_A.xright_b = xright_b
                linea_A.yright_b = yright_b

                cabecera_A_i = linea_A
                linea_A = Nothing


                'cabecera B
                curso_AB7 = utiles.inverseVincenty(CabeceraB_Coordenada_1.latitud, CabeceraB_Coordenada_1.longitud, CabeceraB_Coordenada_2.latitud, CabeceraB_Coordenada_2.longitud)
                cursoab7 = (-1 * curso_AB7.bearing_final)
                'Con el curso, corro los puntos 10000 metros para cada lado
                'Dim nuevo_puntoA As metodo_directo = utiles.directVincenty(puntoA_coord.latitud, puntoA_coord.longitud, curso_AB7.bearing_inicial, 1)


                lasx7 = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Principal.posicion_inicial.latitud, CabeceraB_Coordenada_1.longitud).distancia
                'lasx7 = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, principal.posicion_inicial.latitud, nuevo_puntoA.longitud).distancia
                ' If principal.posicion_inicial.longitud < nuevo_puntoA.longitud Then
                If Principal.posicion_inicial.longitud < CabeceraB_Coordenada_1.longitud Then
                    xgps_a7 = lasx7
                Else
                    xgps_a7 = -lasx7
                End If

                'lasy7 = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, nuevo_puntoA.latitud, principal.posicion_inicial.longitud).distancia
                lasy7 = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, CabeceraB_Coordenada_1.latitud, Principal.posicion_inicial.longitud).distancia
                'If principal.posicion_inicial.latitud < nuevo_puntoA.latitud Then
                If Principal.posicion_inicial.latitud < CabeceraB_Coordenada_1.latitud Then
                    ygps_a7 = lasy7
                Else
                    ygps_a7 = -lasy7
                End If



                'Dim nuevo_puntoB As metodo_directo = utiles.directVincenty(puntoB_coord.latitud, puntoB_coord.longitud, curso_AB7.bearing_final, 1)


                'lasx7 = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, principal.posicion_inicial.latitud, nuevo_puntoB.longitud).distancia
                lasx7 = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Principal.posicion_inicial.latitud, CabeceraB_Coordenada_2.longitud).distancia
                'If principal.posicion_inicial.longitud < nuevo_puntoB.longitud Then
                If Principal.posicion_inicial.longitud < CabeceraB_Coordenada_2.longitud Then
                    xgps_b7 = lasx7
                Else
                    xgps_b7 = -lasx7
                End If
                'lasy7 = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, nuevo_puntoB.latitud, principal.posicion_inicial.longitud).distancia
                lasy7 = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, CabeceraB_Coordenada_2.latitud, Principal.posicion_inicial.longitud).distancia
                If Principal.posicion_inicial.latitud < CabeceraB_Coordenada_2.latitud Then
                    ygps_b7 = lasy7
                Else
                    ygps_b7 = -lasy7
                End If



                'el factor original era 0.1
                xright_a = (xgps_a7 + Math.Cos(Math.PI * (cursoab7) / 180.0R) * factor)
                yright_a = (ygps_a7 + Math.Sin(Math.PI * (cursoab7) / 180.0R) * factor)
                xleft_a = (xgps_a7 - Math.Cos(Math.PI * (cursoab7) / 180.0R) * factor)
                yleft_a = (ygps_a7 - Math.Sin(Math.PI * (cursoab7) / 180.0R) * factor)
                xright_b = (xgps_b7 + Math.Cos(Math.PI * (cursoab7) / 180.0R) * factor)
                yright_b = (ygps_b7 + Math.Sin(Math.PI * (cursoab7) / 180.0R) * factor)
                xleft_b = (xgps_b7 - Math.Cos(Math.PI * (cursoab7) / 180.0R) * factor)
                yleft_b = (ygps_b7 - Math.Sin(Math.PI * (cursoab7) / 180.0R) * factor)


                Dim linea_B As linea


                linea_B.xleft_a = xleft_a
                linea_B.yleft_a = yleft_a
                linea_B.xright_a = xright_a
                linea_B.yright_a = yright_a

                linea_B.xleft_b = xleft_b
                linea_B.yleft_b = yleft_b
                linea_B.xright_b = xright_b
                linea_B.yright_b = yright_b

                cabecera_B_i = linea_B
                linea_B = Nothing


                cursoab7 = Nothing
                lasx7 = Nothing
                lasy7 = Nothing
                xgps_a7 = Nothing
                ygps_a7 = Nothing
                xgps_b7 = Nothing
                ygps_b7 = Nothing

                xright_a = Nothing
                yright_a = Nothing
                xleft_a = Nothing
                yleft_a = Nothing
                xright_b = Nothing
                yright_b = Nothing
                xleft_b = Nothing
                yleft_b = Nothing
                factor = Nothing

            End If
        Catch
        End Try
    End Sub


    Public Sub posicion_lineas777()
        If puntoA_coord.latitud <> 0 And puntoA_coord.longitud <> 0 And puntoB_coord.latitud <> 0 And puntoB_coord.longitud <> 0 Then
            Dim curso_AB As metodo_inverso = utiles.inverseVincenty(puntoA_coord.latitud, puntoA_coord.longitud, puntoB_coord.latitud, puntoB_coord.longitud)
            Dim cursoAB = (-1 * curso_AB.bearing_final)
            'Con el curso, corro los puntos 10000 metros para cada lado
            'Dim nuevo_puntoA As metodo_directo = utiles.directVincenty(puntoA_coord.latitud, puntoA_coord.longitud, curso_AB.bearing_inicial, 1)



            Dim lasx As Double, lasy As Double
            'Dim xgps_a As Double,ygps_aAs Double, xgps_b As Double, ygps_b As Double


            lasx = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Principal.posicion_inicial.latitud, puntoA_coord.longitud).distancia
            'lasx = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, principal.posicion_inicial.latitud, nuevo_puntoA.longitud).distancia
            ' If principal.posicion_inicial.longitud < nuevo_puntoA.longitud Then
            xgps_a = 0
            If Principal.posicion_inicial.longitud < puntoA_coord.longitud Then
                xgps_a = lasx
            Else
                xgps_a = -lasx
            End If
            ygps_a = 0
            'lasy = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, nuevo_puntoA.latitud, principal.posicion_inicial.longitud).distancia
            lasy = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, puntoA_coord.latitud, Principal.posicion_inicial.longitud).distancia
            'If principal.posicion_inicial.latitud < nuevo_puntoA.latitud Then
            If Principal.posicion_inicial.latitud < puntoA_coord.latitud Then
                ygps_a = lasy
            Else
                ygps_a = -lasy
            End If



            'Dim nuevo_puntoB As metodo_directo = utiles.directVincenty(puntoB_coord.latitud, puntoB_coord.longitud, curso_AB.bearing_final, 1)

            xgps_b = 0
            'lasx = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, principal.posicion_inicial.latitud, nuevo_puntoB.longitud).distancia
            lasx = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Principal.posicion_inicial.latitud, puntoB_coord.longitud).distancia
            'If principal.posicion_inicial.longitud < nuevo_puntoB.longitud Then
            If Principal.posicion_inicial.longitud < puntoB_coord.longitud Then
                xgps_b = lasx
            Else
                xgps_b = -lasx
            End If
            ygps_b = 0
            'lasy = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, nuevo_puntoB.latitud, principal.posicion_inicial.longitud).distancia
            lasy = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, puntoB_coord.latitud, Principal.posicion_inicial.longitud).distancia
            If Principal.posicion_inicial.latitud < puntoB_coord.latitud Then
                ygps_b = lasy
            Else
                ygps_b = -lasy
            End If



            'prolongo los puntos de la linea
            Dim xgps_b1 As Double, ygps_b1 As Double
            Dim xgps_a1 As Double, ygps_a1 As Double
            Dim a1 As Double, b1 As Double, c1 As Double
            Dim a As Double, b As Double, c As Double
            Dim alfa As Double
            a = Math.Abs(Math.Abs(xgps_a) - Math.Abs(xgps_b))
            b = Math.Abs(Math.Abs(ygps_b) - Math.Abs(ygps_a))
            c = Math.Sqrt(Math.Pow(a, 2) * Math.Pow(b, 2))
            alfa = Math.Atan(a / b)
            c1 = c + 10000
            a1 = c1 * Math.Sin(alfa)
            b1 = c1 * Math.Cos(alfa)

            'punto b y punto a

            If xgps_b < xgps_a Then
                xgps_b1 = xgps_b - a1
                xgps_a1 = xgps_a + a1
            Else
                xgps_b1 = xgps_b + a1
                xgps_a1 = xgps_a - a1
            End If
            If xgps_b = xgps_a Then
                xgps_b1 = xgps_b
                xgps_a1 = xgps_a
            End If

            If ygps_b < ygps_a Then
                ygps_b1 = ygps_b - b1
                ygps_a1 = ygps_a + b1
            Else
                ygps_b1 = ygps_b + b1
                ygps_a1 = ygps_a - b1
            End If
            If ygps_b = ygps_a Then
                ygps_b1 = ygps_b
                ygps_a1 = ygps_a
            End If



            'hasta acá prolongo los puntos de la linea

            Dim factor As Double = ((Principal.Opengl.pers - 10) * 0.0018) + 0.03

            'el factor original era 0.1
            Dim xright_a As Double, yright_a As Double, xleft_a As Double, yleft_a As Double
            Dim xright_b As Double, yright_b As Double, xleft_b As Double, yleft_b As Double
            xright_a = (xgps_a1 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_a = (ygps_a1 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_a = (xgps_a1 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_a = (ygps_a1 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xright_b = (xgps_b1 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_b = (ygps_b1 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_b = (xgps_b1 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_b = (ygps_b1 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)


            Dim linea_AB_int As linea


            linea_AB_int.xleft_a = xleft_a
            linea_AB_int.yleft_a = yleft_a
            linea_AB_int.xright_a = xright_a
            linea_AB_int.yright_a = yright_a

            linea_AB_int.xleft_b = xleft_b
            linea_AB_int.yleft_b = yleft_b
            linea_AB_int.xright_b = xright_b
            linea_AB_int.yright_b = yright_b

            linea_AB = linea_AB_int
            linea_AB_int = Nothing

            'calcula el nuevo xgps e y el nuevo ygps para la linea izquierda
            Dim xgps_b2 As Double, ygps_b2 As Double
            Dim xgps_a2 As Double, ygps_a2 As Double
            c = Principal.ancho_de_trabajo / 2
            b = c * Math.Cos(alfa)
            a = c * Math.Sin(alfa)


            'punto b y punto a

            If xgps_b1 < xgps_a1 Then
                xgps_b2 = xgps_b1 - b
                xgps_a2 = xgps_a1 - b
            Else
                xgps_b2 = xgps_b1 + b
                xgps_a2 = xgps_a1 + b
            End If
            If xgps_b1 = xgps_a1 Then
                xgps_b2 = xgps_b1
                xgps_a2 = xgps_a1
            End If


            If ygps_b1 < ygps_a1 Then
                ygps_b2 = ygps_b1 + a
                ygps_a2 = ygps_a1 + a
            Else
                ygps_b2 = ygps_b1 - a
                ygps_a2 = ygps_a1 - a
            End If
            If ygps_b1 = ygps_a1 Then
                ygps_b2 = ygps_b1
                ygps_a2 = ygps_a1
            End If


            'hasta acá prolongo los puntos de la linea

            'ahora calcula los puntos izquierdo y derecho

            xright_a = (xgps_a2 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_a = (ygps_a2 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_a = (xgps_a2 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_a = (ygps_a2 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)

            xright_b = (xgps_b2 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_b = (ygps_b2 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_b = (xgps_b2 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_b = (ygps_b2 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)


            Dim linea_AB_int_izq As linea


            linea_AB_int_izq.xleft_a = xleft_a
            linea_AB_int_izq.yleft_a = yleft_a
            linea_AB_int_izq.xright_a = xright_a
            linea_AB_int_izq.yright_a = yright_a

            linea_AB_int_izq.xleft_b = xleft_b
            linea_AB_int_izq.yleft_b = yleft_b
            linea_AB_int_izq.xright_b = xright_b
            linea_AB_int_izq.yright_b = yright_b

            linea_AB_izq = linea_AB_int_izq
            linea_AB_int_izq = Nothing


            'calcula el nuevo xgps e y el nuevo ygps para la linea derecha

            'punto b y punto a
            If xgps_b1 < xgps_a1 Then
                xgps_b2 = xgps_b1 + b
                xgps_a2 = xgps_a1 + b
            Else
                xgps_b2 = xgps_b1 - b
                xgps_a2 = xgps_a1 - b
            End If
            If xgps_b1 = xgps_a1 Then
                xgps_b2 = xgps_b1
                xgps_a2 = xgps_a1
            End If

            If ygps_b1 < ygps_a1 Then
                ygps_b2 = ygps_b1 - a
                ygps_a2 = ygps_a1 - a
            Else
                ygps_b2 = ygps_b1 + a
                ygps_a2 = ygps_a1 + a
            End If
            If ygps_b1 = ygps_a1 Then
                ygps_b2 = ygps_b1
                ygps_a2 = ygps_a1
            End If


            'hasta acá prolongo los puntos de la linea

            xright_a = (xgps_a2 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_a = (ygps_a2 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_a = (xgps_a2 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_a = (ygps_a2 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)

            xright_b = (xgps_b2 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_b = (ygps_b2 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_b = (xgps_b2 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_b = (ygps_b2 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)


            Dim linea_AB_int_der As linea


            linea_AB_int_der.xleft_a = xleft_a
            linea_AB_int_der.yleft_a = yleft_a
            linea_AB_int_der.xright_a = xright_a
            linea_AB_int_der.yright_a = yright_a

            linea_AB_int_der.xleft_b = xleft_b
            linea_AB_int_der.yleft_b = yleft_b
            linea_AB_int_der.xright_b = xright_b
            linea_AB_int_der.yright_b = yright_b

            linea_AB_der = linea_AB_int_der
            linea_AB_int_der = Nothing

            cursoAB = Nothing
            lasx = Nothing
            lasy = Nothing
            'xgps_a = Nothing
            'ygps_a = Nothing
            'xgps_b = Nothing
            'ygps_b = Nothing
            xgps_b1 = Nothing
            ygps_b1 = Nothing
            xgps_a1 = Nothing
            ygps_a1 = Nothing
            a1 = Nothing
            b1 = Nothing
            c1 = Nothing
            a = Nothing
            b = Nothing
            c = Nothing
            alfa = Nothing
            xright_a = Nothing
            yright_a = Nothing
            xleft_a = Nothing
            yleft_a = Nothing
            xright_b = Nothing
            yright_b = Nothing
            xleft_b = Nothing
            yleft_b = Nothing
            xgps_b2 = Nothing
            ygps_b2 = Nothing
            xgps_a2 = Nothing
            ygps_a2 = Nothing
            factor = Nothing
            'xgps_a = Nothing
            'ygps_a = Nothing
            'xgps_b = Nothing
            'ygps_b = Nothing
        End If
    End Sub

    Public Sub posicion_lineas()
        If puntoA_coord.latitud <> 0 And puntoA_coord.longitud <> 0 And puntoB_coord.latitud <> 0 And puntoB_coord.longitud <> 0 Then
            Dim curso_AB As metodo_inverso = utiles.inverseVincenty(puntoA_coord.latitud, puntoA_coord.longitud, puntoB_coord.latitud, puntoB_coord.longitud)
            Dim cursoAB = (-1 * curso_AB.bearing_final)
            'Con el curso, corro los puntos 10000 metros para cada lado
            'Dim nuevo_puntoA As metodo_directo = utiles.directVincenty(puntoA_coord.latitud, puntoA_coord.longitud, curso_AB.bearing_inicial, 1)

            'Dim direa = utiles.directVincenty(puntoA_coord.latitud, puntoA_coord.longitud, (curso_AB.bearing_inicial + 180) Mod 360, 500)
            'Dim direb = utiles.directVincenty(puntoB_coord.latitud, puntoB_coord.longitud, (curso_AB.bearing_final + 180) Mod 360, 500)


            Dim direa As coord = puntoA_coord
            Dim direb As coord = puntoB_coord

            Dim lasx As Double, lasy As Double
            'Dim xgps_a As Double,ygps_aAs Double, xgps_b As Double, ygps_b As Double


            lasx = utiles.inverseVincenty(Principal.ygpsinicial, Principal.xgpsinicial, Principal.ygpsinicial, direa.longitud).distancia
            'lasx = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, principal.posicion_inicial.latitud, nuevo_puntoA.longitud).distancia
            ' If principal.posicion_inicial.longitud < nuevo_puntoA.longitud Then
            xgps_a = 0
            If Principal.xgpsinicial < direa.longitud Then
                xgps_a = lasx
            Else
                xgps_a = -lasx
            End If
            ygps_a = 0
            'lasy = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, nuevo_puntoA.latitud, principal.posicion_inicial.longitud).distancia
            lasy = utiles.inverseVincenty(Principal.ygpsinicial, Principal.xgpsinicial, direa.latitud, Principal.xgpsinicial).distancia
            'If principal.posicion_inicial.latitud < nuevo_puntoA.latitud Then
            If Principal.ygpsinicial < direa.latitud Then
                ygps_a = lasy
            Else
                ygps_a = -lasy
            End If



            'Dim nuevo_puntoB As metodo_directo = utiles.directVincenty(puntoB_coord.latitud, puntoB_coord.longitud, curso_AB.bearing_final, 1)

            xgps_b = 0
            'lasx = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, principal.posicion_inicial.latitud, nuevo_puntoB.longitud).distancia
            lasx = utiles.inverseVincenty(Principal.ygpsinicial, Principal.xgpsinicial, Principal.ygpsinicial, direb.longitud).distancia
            'If principal.posicion_inicial.longitud < nuevo_puntoB.longitud Then
            If Principal.xgpsinicial < direb.longitud Then
                xgps_b = lasx
            Else
                xgps_b = -lasx
            End If
            ygps_b = 0
            'lasy = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, nuevo_puntoB.latitud, principal.posicion_inicial.longitud).distancia
            lasy = utiles.inverseVincenty(Principal.ygpsinicial, Principal.xgpsinicial, direb.latitud, Principal.xgpsinicial).distancia
            If Principal.ygpsinicial < direb.latitud Then
                ygps_b = lasy
            Else
                ygps_b = -lasy
            End If

            direa = Nothing
            direb = Nothing


            'prolongo los puntos de la linea
            Dim xgps_b1 As Double, ygps_b1 As Double
            Dim xgps_a1 As Double, ygps_a1 As Double
            Dim a1 As Double, b1 As Double, c1 As Double
            Dim a As Double, b As Double, c As Double
            Dim alfa As Double
            a = Math.Abs(xgps_b - xgps_a)
            b = Math.Abs(ygps_b - ygps_a)
            'c = Math.Sqrt(Math.Pow(a, 2) * Math.Pow(b, 2))
            alfa = Math.Atan(a / b)
            c1 = 100000
            a1 = c1 * Math.Sin(alfa)
            b1 = c1 * Math.Cos(alfa)

            If a1 <= 0 Or b1 <= 0 Or alfa <= 0 Then
                MessageBox.Show("hay un problema")
            End If

            'punto b y punto a

            If xgps_b < xgps_a Then
                xgps_b1 = xgps_b - a1
                xgps_a1 = xgps_a + a1
            Else
                xgps_b1 = xgps_b + a1
                xgps_a1 = xgps_a - a1
            End If
            If xgps_b = xgps_a Then
                xgps_b1 = xgps_b
                xgps_a1 = xgps_a
            End If

            If ygps_b < ygps_a Then
                ygps_b1 = ygps_b - b1
                ygps_a1 = ygps_a + b1
            Else
                ygps_b1 = ygps_b + b1
                ygps_a1 = ygps_a - b1
            End If
            If ygps_b = ygps_a Then
                ygps_b1 = ygps_b
                ygps_a1 = ygps_a
            End If

            'xgps_b1 = xgps_b
            'xgps_a1 = xgps_a
            'ygps_b1 = ygps_b
            'ygps_a1 = ygps_a


            'hasta acá prolongo los puntos de la linea

            Dim factor As Double = ((Principal.Opengl.pers - 10) * 0.0018) + 0.03

            'el factor original era 0.1
            Dim xright_a As Double, yright_a As Double, xleft_a As Double, yleft_a As Double
            Dim xright_b As Double, yright_b As Double, xleft_b As Double, yleft_b As Double
            xright_a = (xgps_a1 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_a = (ygps_a1 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_a = (xgps_a1 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_a = (ygps_a1 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xright_b = (xgps_b1 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_b = (ygps_b1 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_b = (xgps_b1 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_b = (ygps_b1 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)


            Dim linea_AB_int As linea


            linea_AB_int.xleft_a = xleft_a
            linea_AB_int.yleft_a = yleft_a
            linea_AB_int.xright_a = xright_a
            linea_AB_int.yright_a = yright_a

            linea_AB_int.xleft_b = xleft_b
            linea_AB_int.yleft_b = yleft_b
            linea_AB_int.xright_b = xright_b
            linea_AB_int.yright_b = yright_b

            linea_AB = linea_AB_int
            linea_AB_int = Nothing

            'calcula el nuevo xgps e y el nuevo ygps para la linea izquierda
            Dim xgps_b2 As Double, ygps_b2 As Double
            Dim xgps_a2 As Double, ygps_a2 As Double
            c = Principal.ancho_de_trabajo / 2
            b = c * Math.Cos(alfa)
            a = c * Math.Sin(alfa)


            'punto b y punto a

            If xgps_b1 < xgps_a1 Then
                xgps_b2 = xgps_b1 - b
                xgps_a2 = xgps_a1 - b
            Else
                xgps_b2 = xgps_b1 + b
                xgps_a2 = xgps_a1 + b
            End If
            If xgps_b1 = xgps_a1 Then
                xgps_b2 = xgps_b1
                xgps_a2 = xgps_a1
            End If


            If ygps_b1 < ygps_a1 Then
                ygps_b2 = ygps_b1 + a
                ygps_a2 = ygps_a1 + a
            Else
                ygps_b2 = ygps_b1 - a
                ygps_a2 = ygps_a1 - a
            End If
            If ygps_b1 = ygps_a1 Then
                ygps_b2 = ygps_b1
                ygps_a2 = ygps_a1
            End If


            'hasta acá prolongo los puntos de la linea

            'ahora calcula los puntos izquierdo y derecho

            xright_a = (xgps_a2 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_a = (ygps_a2 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_a = (xgps_a2 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_a = (ygps_a2 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)

            xright_b = (xgps_b2 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_b = (ygps_b2 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_b = (xgps_b2 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_b = (ygps_b2 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)


            Dim linea_AB_int_izq As linea


            linea_AB_int_izq.xleft_a = xleft_a
            linea_AB_int_izq.yleft_a = yleft_a
            linea_AB_int_izq.xright_a = xright_a
            linea_AB_int_izq.yright_a = yright_a

            linea_AB_int_izq.xleft_b = xleft_b
            linea_AB_int_izq.yleft_b = yleft_b
            linea_AB_int_izq.xright_b = xright_b
            linea_AB_int_izq.yright_b = yright_b

            linea_AB_izq = linea_AB_int_izq
            linea_AB_int_izq = Nothing


            'calcula el nuevo xgps e y el nuevo ygps para la linea derecha

            'punto b y punto a
            If xgps_b1 < xgps_a1 Then
                xgps_b2 = xgps_b1 + b
                xgps_a2 = xgps_a1 + b
            Else
                xgps_b2 = xgps_b1 - b
                xgps_a2 = xgps_a1 - b
            End If
            If xgps_b1 = xgps_a1 Then
                xgps_b2 = xgps_b1
                xgps_a2 = xgps_a1
            End If

            If ygps_b1 < ygps_a1 Then
                ygps_b2 = ygps_b1 - a
                ygps_a2 = ygps_a1 - a
            Else
                ygps_b2 = ygps_b1 + a
                ygps_a2 = ygps_a1 + a
            End If
            If ygps_b1 = ygps_a1 Then
                ygps_b2 = ygps_b1
                ygps_a2 = ygps_a1
            End If


            'hasta acá prolongo los puntos de la linea

            xright_a = (xgps_a2 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_a = (ygps_a2 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_a = (xgps_a2 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_a = (ygps_a2 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)

            xright_b = (xgps_b2 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_b = (ygps_b2 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_b = (xgps_b2 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_b = (ygps_b2 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)


            Dim linea_AB_int_der As linea


            linea_AB_int_der.xleft_a = xleft_a
            linea_AB_int_der.yleft_a = yleft_a
            linea_AB_int_der.xright_a = xright_a
            linea_AB_int_der.yright_a = yright_a

            linea_AB_int_der.xleft_b = xleft_b
            linea_AB_int_der.yleft_b = yleft_b
            linea_AB_int_der.xright_b = xright_b
            linea_AB_int_der.yright_b = yright_b

            linea_AB_der = linea_AB_int_der
            linea_AB_int_der = Nothing

            cursoAB = Nothing
            lasx = Nothing
            lasy = Nothing
            'xgps_a = Nothing
            'ygps_a = Nothing
            'xgps_b = Nothing
            'ygps_b = Nothing
            xgps_b1 = Nothing
            ygps_b1 = Nothing
            xgps_a1 = Nothing
            ygps_a1 = Nothing
            a1 = Nothing
            b1 = Nothing
            c1 = Nothing
            a = Nothing
            b = Nothing
            c = Nothing
            alfa = Nothing
            xright_a = Nothing
            yright_a = Nothing
            xleft_a = Nothing
            yleft_a = Nothing
            xright_b = Nothing
            yright_b = Nothing
            xleft_b = Nothing
            yleft_b = Nothing
            xgps_b2 = Nothing
            ygps_b2 = Nothing
            xgps_a2 = Nothing
            ygps_a2 = Nothing
            factor = Nothing
            'xgps_a = Nothing
            'ygps_a = Nothing
            'xgps_b = Nothing
            'ygps_b = Nothing
            xgps_a2 = Nothing
            xgps_b2 = Nothing
            ygps_a2 = Nothing
            ygps_b2 = Nothing

        End If
        Try
            ClearMemory()
        Catch
        End Try
    End Sub

    Public Sub posicion_lineas_inicial()
        If Principal.puntoA.latitud <> 0 And Principal.puntoA.longitud <> 0 And Principal.puntoB.latitud <> 0 And Principal.puntoB.longitud <> 0 Then
            Dim curso_AB As metodo_inverso = utiles.inverseVincenty(Principal.puntoA.latitud, Principal.puntoA.longitud, Principal.puntoB.latitud, Principal.puntoB.longitud)
            Dim cursoAB = (-1 * curso_AB.bearing_final)
            'Con el curso, corro los puntos 10000 metros para cada lado
            'Dim nuevo_puntoA As metodo_directo = utiles.directVincenty(Principal.puntoA.latitud, Principal.puntoA.longitud, curso_AB.bearing_inicial, 1)

            'Dim direa As metodo_directo = utiles.directVincenty(Principal.puntoA.latitud, Principal.puntoA.longitud, curso_AB.bearing_inicial, 10000)
            ' Dim direb As metodo_directo = utiles.directVincenty(Principal.puntoB.latitud, Principal.puntoB.longitud, curso_AB.bearing_inicial, 10000)
            'Dim direa = utiles.directVincenty(Principal.puntoA.latitud, Principal.puntoA.longitud, (curso_AB.bearing_inicial + 180) Mod 360, 500)
            'Dim direb = utiles.directVincenty(Principal.puntoB.latitud, Principal.puntoB.longitud, (curso_AB.bearing_final + 180) Mod 360, 500)

            Dim direa As coord = Principal.puntoA
            Dim direb As coord = Principal.puntoB

            Dim lasx As Double, lasy As Double
            'Dim xgps_a As Double,ygps_aAs Double, xgps_b As Double, ygps_b As Double

            lasx = utiles.inverseVincenty(Principal.ygpsinicial, Principal.xgpsinicial, Principal.ygpsinicial, direa.longitud).distancia
            'lasx = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Principal.posicion_inicial.latitud, Principal.puntoA.longitud).distancia
            'lasx = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, principal.posicion_inicial.latitud, nuevo_puntoA.longitud).distancia
            ' If principal.posicion_inicial.longitud < nuevo_puntoA.longitud Then
            xgps_a = 0
            If Principal.posicion_inicial.longitud < direa.longitud Then
                xgps_a = lasx
            Else
                xgps_a = -lasx
            End If
            ygps_a = 0
            'lasy = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, nuevo_puntoA.latitud, principal.posicion_inicial.longitud).distancia
            lasy = utiles.inverseVincenty(Principal.ygpsinicial, Principal.xgpsinicial, direa.latitud, Principal.xgpsinicial).distancia
            'If principal.posicion_inicial.latitud < nuevo_puntoA.latitud Then
            If Principal.posicion_inicial.latitud < direa.latitud Then
                ygps_a = lasy
            Else
                ygps_a = -lasy
            End If



            'Dim nuevo_puntoB As metodo_directo = utiles.directVincenty(Principal.puntoB.latitud, Principal.puntoB.longitud, curso_AB.bearing_final, 1)

            xgps_b = 0
            lasx = utiles.inverseVincenty(Principal.ygpsinicial, Principal.xgpsinicial, Principal.ygpsinicial, direb.longitud).distancia
            'lasx = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, principal.posicion_inicial.latitud, nuevo_puntoB.longitud).distancia
            'lasx = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Principal.posicion_inicial.latitud, Principal.puntoB.longitud).distancia
            'If principal.posicion_inicial.longitud < nuevo_puntoB.longitud Then
            If Principal.posicion_inicial.longitud < direb.longitud Then
                xgps_b = lasx
            Else
                xgps_b = -lasx
            End If
            ygps_b = 0
            'lasy = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, nuevo_puntoB.latitud, principal.posicion_inicial.longitud).distancia
            lasy = utiles.inverseVincenty(Principal.ygpsinicial, Principal.xgpsinicial, direb.latitud, Principal.xgpsinicial).distancia
            If Principal.posicion_inicial.latitud < direb.latitud Then
                ygps_b = lasy
            Else
                ygps_b = -lasy
            End If
            direa = Nothing
            direb = Nothing




            'prolongo los puntos de la linea
            Dim xgps_b1 As Double, ygps_b1 As Double
            Dim xgps_a1 As Double, ygps_a1 As Double
            Dim a1 As Double, b1 As Double, c1 As Double
            Dim a As Double, b As Double, c As Double
            Dim alfa As Double
            a = Math.Abs(xgps_a - xgps_b)
            b = Math.Abs(ygps_a - ygps_b)

            c = Math.Sqrt(Math.Pow(a, 2) * Math.Pow(b, 2))
            alfa = Math.Atan(a / b)
            c1 = 10000
            a1 = c1 * Math.Sin(alfa)
            b1 = c1 * Math.Cos(alfa)

            'punto b y punto a

            If xgps_b < xgps_a Then
                xgps_b1 = xgps_b - a1
                xgps_a1 = xgps_a + a1
            Else
                xgps_b1 = xgps_b + a1
                xgps_a1 = xgps_a - a1
            End If
            If xgps_b = xgps_a Then
                xgps_b1 = xgps_b
                xgps_a1 = xgps_a
            End If


            If ygps_b < ygps_a Then
                ygps_b1 = ygps_b - b1
                ygps_a1 = ygps_a + b1
            Else
                ygps_b1 = ygps_b + b1
                ygps_a1 = ygps_a - b1
            End If
            If ygps_b = ygps_a Then
                ygps_b1 = ygps_b
                ygps_a1 = ygps_a
            End If


            'xgps_b1 = xgps_b
            'xgps_a1 = xgps_a
            'ygps_b1 = ygps_b
            'ygps_a1 = ygps_a


            'cargo el punto A y el punto B grafico
            Dim punto_temporal As New puntogps
            punto_temporal.xpunto = xgps_a1
            punto_temporal.ypunto = ygps_a1
            Punto_A_original_i = punto_temporal
            punto_temporal.xpunto = xgps_b1
            punto_temporal.ypunto = ygps_b1
            Punto_B_original_i = punto_temporal
            punto_temporal = Nothing
            'hasta acá


            'hasta acá prolongo los puntos de la linea

            Dim factor As Double = ((Principal.Opengl.pers - 10) * 0.0018) + 0.03

            'el factor original era 0.1
            Dim xright_a As Double, yright_a As Double, xleft_a As Double, yleft_a As Double
            Dim xright_b As Double, yright_b As Double, xleft_b As Double, yleft_b As Double
            xright_a = (xgps_a1 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_a = (ygps_a1 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_a = (xgps_a1 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_a = (ygps_a1 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xright_b = (xgps_b1 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_b = (ygps_b1 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_b = (xgps_b1 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_b = (ygps_b1 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)


            Dim linea_AB_int As linea


            linea_AB_int.xleft_a = xleft_a
            linea_AB_int.yleft_a = yleft_a
            linea_AB_int.xright_a = xright_a
            linea_AB_int.yright_a = yright_a

            linea_AB_int.xleft_b = xleft_b
            linea_AB_int.yleft_b = yleft_b
            linea_AB_int.xright_b = xright_b
            linea_AB_int.yright_b = yright_b

            linea_AB = linea_AB_int
            linea_AB_int = Nothing

            'calcula el nuevo xgps e y el nuevo ygps para la linea izquierda
            Dim xgps_b2 As Double, ygps_b2 As Double
            Dim xgps_a2 As Double, ygps_a2 As Double
            c = Principal.ancho_de_trabajo / 2
            b = c * Math.Cos(alfa)
            a = c * Math.Sin(alfa)


            'punto b y punto a

            If xgps_b1 < xgps_a1 Then
                xgps_b2 = xgps_b1 - b
                xgps_a2 = xgps_a1 - b
            Else
                xgps_b2 = xgps_b1 + b
                xgps_a2 = xgps_a1 + b
            End If
            If xgps_b1 = xgps_a1 Then
                xgps_b2 = xgps_b1
                xgps_a2 = xgps_a1
            End If


            If ygps_b1 < ygps_a1 Then
                ygps_b2 = ygps_b1 + a
                ygps_a2 = ygps_a1 + a
            Else
                ygps_b2 = ygps_b1 - a
                ygps_a2 = ygps_a1 - a
            End If
            If ygps_b1 = ygps_a1 Then
                ygps_b2 = ygps_b1
                ygps_a2 = ygps_a1
            End If


            'hasta acá prolongo los puntos de la linea

            'ahora calcula los puntos izquierdo y derecho

            xright_a = (xgps_a2 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_a = (ygps_a2 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_a = (xgps_a2 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_a = (ygps_a2 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)

            xright_b = (xgps_b2 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_b = (ygps_b2 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_b = (xgps_b2 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_b = (ygps_b2 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)


            Dim linea_AB_int_izq As linea


            linea_AB_int_izq.xleft_a = xleft_a
            linea_AB_int_izq.yleft_a = yleft_a
            linea_AB_int_izq.xright_a = xright_a
            linea_AB_int_izq.yright_a = yright_a

            linea_AB_int_izq.xleft_b = xleft_b
            linea_AB_int_izq.yleft_b = yleft_b
            linea_AB_int_izq.xright_b = xright_b
            linea_AB_int_izq.yright_b = yright_b

            linea_AB_izq = linea_AB_int_izq
            linea_AB_int_izq = Nothing


            'calcula el nuevo xgps e y el nuevo ygps para la linea derecha

            'punto b y punto a
            If xgps_b1 < xgps_a1 Then
                xgps_b2 = xgps_b1 + b
                xgps_a2 = xgps_a1 + b
            Else
                xgps_b2 = xgps_b1 - b
                xgps_a2 = xgps_a1 - b
            End If
            If xgps_b1 = xgps_a1 Then
                xgps_b2 = xgps_b1
                xgps_a2 = xgps_a1
            End If

            If ygps_b1 < ygps_a1 Then
                ygps_b2 = ygps_b1 - a
                ygps_a2 = ygps_a1 - a
            Else
                ygps_b2 = ygps_b1 + a
                ygps_a2 = ygps_a1 + a
            End If
            If ygps_b1 = ygps_a1 Then
                ygps_b2 = ygps_b1
                ygps_a2 = ygps_a1
            End If


            'hasta acá prolongo los puntos de la linea

            xright_a = (xgps_a2 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_a = (ygps_a2 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_a = (xgps_a2 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_a = (ygps_a2 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)

            xright_b = (xgps_b2 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_b = (ygps_b2 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_b = (xgps_b2 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_b = (ygps_b2 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)


            Dim linea_AB_int_der As linea


            linea_AB_int_der.xleft_a = xleft_a
            linea_AB_int_der.yleft_a = yleft_a
            linea_AB_int_der.xright_a = xright_a
            linea_AB_int_der.yright_a = yright_a

            linea_AB_int_der.xleft_b = xleft_b
            linea_AB_int_der.yleft_b = yleft_b
            linea_AB_int_der.xright_b = xright_b
            linea_AB_int_der.yright_b = yright_b

            linea_AB_der = linea_AB_int_der
            linea_AB_int_der = Nothing

            cursoAB = Nothing
            lasx = Nothing
            lasy = Nothing
            'xgps_a = Nothing
            'ygps_a = Nothing
            'xgps_b = Nothing
            'ygps_b = Nothing
            xgps_b1 = Nothing
            ygps_b1 = Nothing
            xgps_a1 = Nothing
            ygps_a1 = Nothing
            a1 = Nothing
            b1 = Nothing
            c1 = Nothing
            a = Nothing
            b = Nothing
            c = Nothing
            alfa = Nothing
            xright_a = Nothing
            yright_a = Nothing
            xleft_a = Nothing
            yleft_a = Nothing
            xright_b = Nothing
            yright_b = Nothing
            xleft_b = Nothing
            yleft_b = Nothing
            xgps_b2 = Nothing
            ygps_b2 = Nothing
            xgps_a2 = Nothing
            ygps_a2 = Nothing
            factor = Nothing
            'xgps_a = Nothing
            'ygps_a = Nothing
            'xgps_b = Nothing
            'ygps_b = Nothing
        End If
        Try
            ClearMemory()
        Catch
        End Try
    End Sub

    Public Sub posicion_lineas_inicial777()
        If Principal.puntoA.latitud <> 0 And Principal.puntoA.longitud <> 0 And Principal.puntoB.latitud <> 0 And Principal.puntoB.longitud <> 0 Then
            Dim curso_AB As metodo_inverso = utiles.inverseVincenty(Principal.puntoA.latitud, Principal.puntoA.longitud, Principal.puntoB.latitud, Principal.puntoB.longitud)
            Dim cursoAB = (-1 * curso_AB.bearing_final)
            'Con el curso, corro los puntos 10000 metros para cada lado
            'Dim nuevo_puntoA As metodo_directo = utiles.directVincenty(Principal.puntoA.latitud, Principal.puntoA.longitud, curso_AB.bearing_inicial, 1)


            Dim lasx As Double, lasy As Double
            'Dim xgps_a As Double,ygps_aAs Double, xgps_b As Double, ygps_b As Double

            lasx = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Principal.posicion_inicial.latitud, Principal.puntoA.longitud).distancia
            'lasx = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Principal.posicion_inicial.latitud, Principal.puntoA.longitud).distancia
            'lasx = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, principal.posicion_inicial.latitud, nuevo_puntoA.longitud).distancia
            ' If principal.posicion_inicial.longitud < nuevo_puntoA.longitud Then
            xgps_a = 0
            If Principal.posicion_inicial.longitud < Principal.puntoA.longitud Then
                xgps_a = lasx
            Else
                xgps_a = -lasx
            End If
            ygps_a = 0
            'lasy = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, nuevo_puntoA.latitud, principal.posicion_inicial.longitud).distancia
            lasy = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Principal.puntoA.latitud, Principal.posicion_inicial.longitud).distancia
            'If principal.posicion_inicial.latitud < nuevo_puntoA.latitud Then
            If Principal.posicion_inicial.latitud < Principal.puntoA.latitud Then
                ygps_a = lasy
            Else
                ygps_a = -lasy
            End If



            'Dim nuevo_puntoB As metodo_directo = utiles.directVincenty(Principal.puntoB.latitud, Principal.puntoB.longitud, curso_AB.bearing_final, 1)

            xgps_b = 0
            lasx = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Principal.posicion_inicial.latitud, Principal.puntoB.longitud).distancia
            'lasx = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, principal.posicion_inicial.latitud, nuevo_puntoB.longitud).distancia
            'lasx = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Principal.posicion_inicial.latitud, Principal.puntoB.longitud).distancia
            'If principal.posicion_inicial.longitud < nuevo_puntoB.longitud Then
            If Principal.posicion_inicial.longitud < Principal.puntoB.longitud Then
                xgps_b = lasx
            Else
                xgps_b = -lasx
            End If
            ygps_b = 0
            'lasy = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, nuevo_puntoB.latitud, principal.posicion_inicial.longitud).distancia
            lasy = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Principal.puntoB.latitud, Principal.posicion_inicial.longitud).distancia
            If Principal.posicion_inicial.latitud < Principal.puntoB.latitud Then
                ygps_b = lasy
            Else
                ygps_b = -lasy
            End If


            'prolongo los puntos de la linea
            Dim xgps_b1 As Double, ygps_b1 As Double
            Dim xgps_a1 As Double, ygps_a1 As Double
            Dim a1 As Double, b1 As Double, c1 As Double
            Dim a As Double, b As Double, c As Double
            Dim alfa As Double
            a = Math.Abs(Math.Abs(xgps_a) - Math.Abs(xgps_b))
            b = Math.Abs(Math.Abs(ygps_b) - Math.Abs(ygps_a))
            c = Math.Sqrt(Math.Pow(a, 2) * Math.Pow(b, 2))
            alfa = Math.Atan(a / b)
            c1 = c + 1000
            a1 = c1 * Math.Sin(alfa)
            b1 = c1 * Math.Cos(alfa)

            'punto b y punto a

            If xgps_b < xgps_a Then
                xgps_b1 = xgps_b - a1
                xgps_a1 = xgps_a + a1
            Else
                xgps_b1 = xgps_b + a1
                xgps_a1 = xgps_a - a1
            End If
            If xgps_b = xgps_a Then
                xgps_b1 = xgps_b
                xgps_a1 = xgps_a
            End If



            If ygps_b < ygps_a Then
                ygps_b1 = ygps_b - b1
                ygps_a1 = ygps_a + b1
            Else
                ygps_b1 = ygps_b + b1
                ygps_a1 = ygps_a - b1
            End If
            If ygps_b = ygps_a Then
                ygps_b1 = ygps_b
                ygps_a1 = ygps_a
            End If




            'hasta acá prolongo los puntos de la linea

            Dim factor As Double = ((Principal.Opengl.pers - 10) * 0.0018) + 0.03

            'el factor original era 0.1
            Dim xright_a As Double, yright_a As Double, xleft_a As Double, yleft_a As Double
            Dim xright_b As Double, yright_b As Double, xleft_b As Double, yleft_b As Double
            xright_a = (xgps_a1 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_a = (ygps_a1 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_a = (xgps_a1 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_a = (ygps_a1 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xright_b = (xgps_b1 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_b = (ygps_b1 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_b = (xgps_b1 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_b = (ygps_b1 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)


            Dim linea_AB_int As linea


            linea_AB_int.xleft_a = xleft_a
            linea_AB_int.yleft_a = yleft_a
            linea_AB_int.xright_a = xright_a
            linea_AB_int.yright_a = yright_a

            linea_AB_int.xleft_b = xleft_b
            linea_AB_int.yleft_b = yleft_b
            linea_AB_int.xright_b = xright_b
            linea_AB_int.yright_b = yright_b

            linea_AB = linea_AB_int
            linea_AB_int = Nothing

            'calcula el nuevo xgps e y el nuevo ygps para la linea izquierda
            Dim xgps_b2 As Double, ygps_b2 As Double
            Dim xgps_a2 As Double, ygps_a2 As Double
            c = Principal.ancho_de_trabajo / 2
            b = c * Math.Cos(alfa)
            a = c * Math.Sin(alfa)


            'punto b y punto a

            If xgps_b1 < xgps_a1 Then
                xgps_b2 = xgps_b1 - b
                xgps_a2 = xgps_a1 - b
            Else
                xgps_b2 = xgps_b1 + b
                xgps_a2 = xgps_a1 + b
            End If
            If xgps_b1 = xgps_a1 Then
                xgps_b2 = xgps_b1
                xgps_a2 = xgps_a1
            End If


            If ygps_b1 < ygps_a1 Then
                ygps_b2 = ygps_b1 + a
                ygps_a2 = ygps_a1 + a
            Else
                ygps_b2 = ygps_b1 - a
                ygps_a2 = ygps_a1 - a
            End If
            If ygps_b1 = ygps_a1 Then
                ygps_b2 = ygps_b1
                ygps_a2 = ygps_a1
            End If


            'hasta acá prolongo los puntos de la linea

            'ahora calcula los puntos izquierdo y derecho

            xright_a = (xgps_a2 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_a = (ygps_a2 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_a = (xgps_a2 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_a = (ygps_a2 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)

            xright_b = (xgps_b2 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_b = (ygps_b2 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_b = (xgps_b2 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_b = (ygps_b2 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)


            Dim linea_AB_int_izq As linea


            linea_AB_int_izq.xleft_a = xleft_a
            linea_AB_int_izq.yleft_a = yleft_a
            linea_AB_int_izq.xright_a = xright_a
            linea_AB_int_izq.yright_a = yright_a

            linea_AB_int_izq.xleft_b = xleft_b
            linea_AB_int_izq.yleft_b = yleft_b
            linea_AB_int_izq.xright_b = xright_b
            linea_AB_int_izq.yright_b = yright_b

            linea_AB_izq = linea_AB_int_izq
            linea_AB_int_izq = Nothing


            'calcula el nuevo xgps e y el nuevo ygps para la linea derecha

            'punto b y punto a
            If xgps_b1 < xgps_a1 Then
                xgps_b2 = xgps_b1 + b
                xgps_a2 = xgps_a1 + b
            Else
                xgps_b2 = xgps_b1 - b
                xgps_a2 = xgps_a1 - b
            End If
            If xgps_b1 = xgps_a1 Then
                xgps_b2 = xgps_b1
                xgps_a2 = xgps_a1
            End If

            If ygps_b1 < ygps_a1 Then
                ygps_b2 = ygps_b1 - a
                ygps_a2 = ygps_a1 - a
            Else
                ygps_b2 = ygps_b1 + a
                ygps_a2 = ygps_a1 + a
            End If
            If ygps_b1 = ygps_a1 Then
                ygps_b2 = ygps_b1
                ygps_a2 = ygps_a1
            End If


            'hasta acá prolongo los puntos de la linea

            xright_a = (xgps_a2 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_a = (ygps_a2 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_a = (xgps_a2 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_a = (ygps_a2 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)

            xright_b = (xgps_b2 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_b = (ygps_b2 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_b = (xgps_b2 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_b = (ygps_b2 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)


            Dim linea_AB_int_der As linea


            linea_AB_int_der.xleft_a = xleft_a
            linea_AB_int_der.yleft_a = yleft_a
            linea_AB_int_der.xright_a = xright_a
            linea_AB_int_der.yright_a = yright_a

            linea_AB_int_der.xleft_b = xleft_b
            linea_AB_int_der.yleft_b = yleft_b
            linea_AB_int_der.xright_b = xright_b
            linea_AB_int_der.yright_b = yright_b

            linea_AB_der = linea_AB_int_der
            linea_AB_int_der = Nothing

            cursoAB = Nothing
            lasx = Nothing
            lasy = Nothing
            'xgps_a = Nothing
            'ygps_a = Nothing
            'xgps_b = Nothing
            'ygps_b = Nothing
            xgps_b1 = Nothing
            ygps_b1 = Nothing
            xgps_a1 = Nothing
            ygps_a1 = Nothing
            a1 = Nothing
            b1 = Nothing
            c1 = Nothing
            a = Nothing
            b = Nothing
            c = Nothing
            alfa = Nothing
            xright_a = Nothing
            yright_a = Nothing
            xleft_a = Nothing
            yleft_a = Nothing
            xright_b = Nothing
            yright_b = Nothing
            xleft_b = Nothing
            yleft_b = Nothing
            xgps_b2 = Nothing
            ygps_b2 = Nothing
            xgps_a2 = Nothing
            ygps_a2 = Nothing
            factor = Nothing
            'xgps_a = Nothing
            'ygps_a = Nothing
            'xgps_b = Nothing
            'ygps_b = Nothing
        End If
    End Sub



    Public Sub posicion_linea_temporal()
        If Principal.contador_tiempoA = True Then
            Dim curso_AB As metodo_inverso = utiles.inverseVincenty(Principal.puntoA.latitud, Principal.puntoA.longitud, Principal.nueva_pos.latitud, Principal.nueva_pos.longitud)
            Dim cursoAB = (-1 * curso_AB.bearing_final)
            'Con el curso, corro los puntos 10000 metros para cada lado
            'Dim nuevo_puntoA As metodo_directo = utiles.directVincenty(principal.puntoA.latitud, principal.puntoA.longitud, curso_AB.bearing_inicial, 1)

            Dim lasx As Double, lasy As Double
            Dim exgps_a As Double, eygps_a As Double, exgps_b As Double, eygps_b As Double

            lasx = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Principal.posicion_inicial.latitud, Principal.puntoA.longitud).distancia
            'lasx = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, principal.posicion_inicial.latitud, nuevo_puntoA.longitud).distancia
            ' If principal.posicion_inicial.longitud < nuevo_puntoA.longitud Then
            If Principal.posicion_inicial.longitud < Principal.puntoA.longitud Then
                exgps_a = lasx
            Else
                exgps_a = -lasx
            End If

            'lasy = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, nuevo_puntoA.latitud, principal.posicion_inicial.longitud).distancia
            lasy = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Principal.puntoA.latitud, Principal.posicion_inicial.longitud).distancia
            'If principal.posicion_inicial.latitud < nuevo_puntoA.latitud Then
            If Principal.posicion_inicial.latitud < Principal.puntoA.latitud Then
                eygps_a = lasy
            Else
                eygps_a = -lasy
            End If



            'Dim nuevo_puntoB As metodo_directo = utiles.directVincenty(puntoB_coord.latitud, puntoB_coord.longitud, curso_AB.bearing_final, 1)

            If Principal.contador_tiempoB = False Then
                If Principal.el_modelo_cinematico = 0 Then
                    'lasx = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, principal.posicion_inicial.latitud, nuevo_puntoB.longitud).distancia
                    lasx = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Principal.posicion_inicial.latitud, Principal.nueva_pos.longitud).distancia
                    'If principal.posicion_inicial.longitud < nuevo_puntoB.longitud Then
                    If Principal.posicion_inicial.longitud < Principal.nueva_pos.longitud Then
                        exgps_b = lasx
                    Else
                        exgps_b = -lasx
                    End If
                    'lasy = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, nuevo_puntoB.latitud, principal.posicion_inicial.longitud).distancia
                    lasy = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Principal.nueva_pos.latitud, Principal.posicion_inicial.longitud).distancia
                    If Principal.posicion_inicial.latitud < Principal.nueva_pos.latitud Then
                        eygps_b = lasy
                    Else
                        eygps_b = -lasy
                    End If
                Else
                    'lasx = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, principal.posicion_inicial.latitud, nuevo_puntoB.longitud).distancia
                    lasx = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Principal.posicion_inicial.latitud, Principal.cinematico.IRP.longitud).distancia
                    'If principal.posicion_inicial.longitud < nuevo_puntoB.longitud Then
                    If Principal.posicion_inicial.longitud < Principal.cinematico.IRP.longitud Then
                        exgps_b = lasx
                    Else
                        exgps_b = -lasx
                    End If
                    'lasy = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, nuevo_puntoB.latitud, principal.posicion_inicial.longitud).distancia
                    lasy = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Principal.cinematico.IRP.latitud, Principal.posicion_inicial.longitud).distancia
                    If Principal.posicion_inicial.latitud < Principal.cinematico.IRP.latitud Then
                        eygps_b = lasy
                    Else
                        eygps_b = -lasy
                    End If
                End If
            Else
                'lasx = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, principal.posicion_inicial.latitud, nuevo_puntoB.longitud).distancia
                lasx = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Principal.posicion_inicial.latitud, Principal.puntoB.longitud).distancia
                'If principal.posicion_inicial.longitud < nuevo_puntoB.longitud Then
                If Principal.posicion_inicial.longitud < Principal.puntoB.longitud Then
                    exgps_b = lasx
                Else
                    exgps_b = -lasx
                End If
                'lasy = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, nuevo_puntoB.latitud, principal.posicion_inicial.longitud).distancia
                lasy = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Principal.puntoB.latitud, Principal.posicion_inicial.longitud).distancia
                If Principal.posicion_inicial.latitud < Principal.puntoB.latitud Then
                    eygps_b = lasy
                Else
                    eygps_b = -lasy
                End If
            End If

            'prolongo los puntos de la linea
            Dim exgps_b1 As Double, eygps_b1 As Double
            Dim exgps_a1 As Double, eygps_a1 As Double
            Dim a1 As Double, b1 As Double, c1 As Double
            Dim a As Double, b As Double, c As Double
            Dim alfa As Double
            a = Math.Abs(exgps_a - exgps_b)
            b = Math.Abs(eygps_a - eygps_b)
            c = Math.Sqrt(Math.Pow(a, 2) * Math.Pow(b, 2))
            alfa = Math.Atan(a / b)
            c1 = 10000
            a1 = c1 * Math.Sin(alfa)
            b1 = c1 * Math.Cos(alfa)

            'punto b y punto a

            If exgps_b < exgps_a Then
                'exgps_b1 = exgps_b - a1
                'exgps_a1 = exgps_a + a1
                exgps_b1 = exgps_b
                exgps_a1 = exgps_a
            Else
                'exgps_b1 = exgps_b + a1
                'exgps_a1 = exgps_a - a1
                exgps_b1 = exgps_b
                exgps_a1 = exgps_a
            End If
            If exgps_b = exgps_a Then
                exgps_b1 = exgps_b
                exgps_a1 = exgps_a
            End If
            If eygps_b < eygps_a Then
                'eygps_b1 = eygps_b - b1
                'eygps_a1 = eygps_a + b1
                eygps_b1 = eygps_b
                eygps_a1 = eygps_a
            Else
                'eygps_b1 = eygps_b + b1
                'eygps_a1 = eygps_a - b1
                eygps_b1 = eygps_b
                eygps_a1 = eygps_a
            End If
            If eygps_b = eygps_a Then
                eygps_b1 = eygps_b
                eygps_a1 = eygps_a
            End If



            'hasta acá prolongo los puntos de la linea

            Dim factor As Double = ((Principal.Opengl.pers - 10) * 0.0018) + 0.03

            'el factor original era 0.1
            Dim xright_a As Double, yright_a As Double, xleft_a As Double, yleft_a As Double
            Dim xright_b As Double, yright_b As Double, xleft_b As Double, yleft_b As Double
            xright_a = (exgps_a1 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_a = (eygps_a1 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_a = (exgps_a1 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_a = (eygps_a1 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xright_b = (exgps_b1 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_b = (eygps_b1 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_b = (exgps_b1 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_b = (eygps_b1 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)


            Dim linea_AB_int As linea


            linea_AB_int.xleft_a = xleft_a
            linea_AB_int.yleft_a = yleft_a
            linea_AB_int.xright_a = xright_a
            linea_AB_int.yright_a = yright_a

            linea_AB_int.xleft_b = xleft_b
            linea_AB_int.yleft_b = yleft_b
            linea_AB_int.xright_b = xright_b
            linea_AB_int.yright_b = yright_b

            linea_AB_temporal = linea_AB_int
            linea_AB_int = Nothing

            cursoAB = Nothing
            lasx = Nothing
            lasy = Nothing
            'exgps_a = Nothing
            'eygps_a = Nothing
            'exgps_b = Nothing
            'eygps_b = Nothing
            exgps_b1 = Nothing
            eygps_b1 = Nothing
            exgps_a1 = Nothing
            eygps_a1 = Nothing
            a1 = Nothing
            b1 = Nothing
            c1 = Nothing
            a = Nothing
            b = Nothing
            c = Nothing
            alfa = Nothing
            xright_a = Nothing
            yright_a = Nothing
            xleft_a = Nothing
            yleft_a = Nothing
            xright_b = Nothing
            yright_b = Nothing
            xleft_b = Nothing
            yleft_b = Nothing
            factor = Nothing

            exgps_a = Nothing
            eygps_a = Nothing
            exgps_b = Nothing
            eygps_b = Nothing

        End If
    End Sub


    Public Sub posicion_curvas_Ab()
        Try
            If (puntoA_coord.latitud <> 0 And puntoA_coord.longitud <> 0 And puntoB_coord.latitud <> 0 And puntoB_coord.longitud <> 0) Or Curva.Count > 0 Then
                If Curva.Count > 0 Then
                    Dim linea_AB_int As linea
                    Dim lista_de_lineas As New List(Of linea)
                    For todoslospuntos = 0 To Curva.Count - 2
                        Dim curso_inicio As metodo_inverso = utiles.inverseVincenty(Curva.Item(todoslospuntos).latitud, Curva.Item(todoslospuntos).longitud, Curva.Item(todoslospuntos + 1).latitud, Curva.Item(todoslospuntos + 1).longitud)
                        Dim cursoinicio = -curso_inicio.bearing_final

                        'calcula los puntos para onstrir el ancho de la linea
                        Dim factor As Double = ((Principal.Opengl.pers - 10) * 0.0018) + 0.03

                        'el factor original era 0.1
                        Dim xright_a As Double, yright_a As Double, xleft_a As Double, yleft_a As Double
                        Dim xright_b As Double, yright_b As Double, xleft_b As Double, yleft_b As Double
                        xright_a = (Curva_xy.Item(todoslospuntos).xpunto + Math.Cos(Math.PI * (cursoinicio) / 180.0R) * factor)
                        yright_a = (Curva_xy.Item(todoslospuntos).ypunto + Math.Sin(Math.PI * (cursoinicio) / 180.0R) * factor)
                        xleft_a = (Curva_xy.Item(todoslospuntos).xpunto - Math.Cos(Math.PI * (cursoinicio) / 180.0R) * factor)
                        yleft_a = (Curva_xy.Item(todoslospuntos).ypunto - Math.Sin(Math.PI * (cursoinicio) / 180.0R) * factor)
                        xright_b = (Curva_xy.Item(todoslospuntos + 1).xpunto + Math.Cos(Math.PI * (cursoinicio) / 180.0R) * factor)
                        yright_b = (Curva_xy.Item(todoslospuntos + 1).ypunto + Math.Sin(Math.PI * (cursoinicio) / 180.0R) * factor)
                        xleft_b = (Curva_xy.Item(todoslospuntos + 1).xpunto - Math.Cos(Math.PI * (cursoinicio) / 180.0R) * factor)
                        yleft_b = (Curva_xy.Item(todoslospuntos + 1).ypunto - Math.Sin(Math.PI * (cursoinicio) / 180.0R) * factor)


                        linea_AB_int.xleft_a = xleft_a
                        linea_AB_int.yleft_a = yleft_a
                        linea_AB_int.xright_a = xright_a
                        linea_AB_int.yright_a = yright_a

                        linea_AB_int.xleft_b = xleft_b
                        linea_AB_int.yleft_b = yleft_b
                        linea_AB_int.xright_b = xright_b
                        linea_AB_int.yright_b = yright_b

                        lista_de_lineas.Add(linea_AB_int)


                    Next
                    linea_AB_int = Nothing
                    curvas_AB = lista_de_lineas
                End If
                xright_b_ant = 0
                yright_b_ant = 0
                xleft_b_ant = 0
                yleft_b_ant = 0
                xright_b_ant2 = 0
                yright_b_ant2 = 0
                xleft_b_ant2 = 0
                yleft_b_ant2 = 0
                cambio1 = False
                cambio2 = False
            End If
        Catch ex As Exception
            Dim ssss As String = ex.Message
            ssss = Nothing
        End Try
        Try
            ClearMemory()
        Catch
        End Try
    End Sub

    Public Sub posicion_curvas_Ab_temporal()
        Try
            If Principal.contador_tiempoA = True Then
                If Curva_cero.Count > 0 Then
                    'curvas_AB_temporal.Clear()
                    Dim inicio As Integer, fin As Integer
                    'If Not (Principal.puntoB.latitud <> 0 And Principal.puntoB.longitud <> 0) Then
                    inicio = 0
                    fin = Curva_cero.Count - 2
                    'Else
                    'inicio = 1
                    'fin = curva_cero.Count - 3
                    'End If
                    Dim curso_inicio As metodo_inverso
                    Dim cursoinicio As Double
                    If Curva_cero.Count > 1 Then
                        Dim todoslospuntos As Long = Curva_cero.Count - 2
                        If Curva_cero.Count > 2 And todoslospuntos > 2 Then

                            'For todoslospuntos = inicio To fin
                            curso_inicio = utiles.inverseVincenty(Curva_cero.Item(todoslospuntos).latitud, Curva_cero.Item(todoslospuntos).longitud, Curva_cero.Item(todoslospuntos + 1).latitud, Curva_cero.Item(todoslospuntos + 1).longitud)
                            cursoinicio = (-1 * curso_inicio.bearing_final)
                            'Con el curso, corro los puntos 10000 metros para cada lado
                            'Dim nuevo_puntoA As metodo_directo = utiles.directVincenty(puntoA_coord.latitud, puntoA_coord.longitud, curso_AB.bearing_inicial, 1)

                            Dim lasx As Double, lasy As Double
                            Dim lxgps_a As Double, lygps_a As Double, lxgps_b As Double, lygps_b As Double
                            lasx = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Principal.posicion_inicial.latitud, Curva_cero.Item(todoslospuntos).longitud).distancia
                            'lasx = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, principal.posicion_inicial.latitud, nuevo_puntoA.longitud).distancia
                            ' If principal.posicion_inicial.longitud < nuevo_puntoA.longitud Then
                            If Principal.posicion_inicial.longitud < Curva_cero.Item(todoslospuntos).longitud Then
                                lxgps_a = lasx
                            Else
                                lxgps_a = -lasx
                            End If

                            'lasy = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, nuevo_puntoA.latitud, principal.posicion_inicial.longitud).distancia
                            lasy = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Curva_cero.Item(todoslospuntos).latitud, Principal.posicion_inicial.longitud).distancia
                            'If principal.posicion_inicial.latitud < nuevo_puntoA.latitud Then
                            If Principal.posicion_inicial.latitud < Curva_cero.Item(todoslospuntos).latitud Then
                                lygps_a = lasy
                            Else
                                lygps_a = -lasy
                            End If



                            'Dim nuevo_puntoB As metodo_directo = utiles.directVincenty(puntoB_coord.latitud, puntoB_coord.longitud, curso_AB.bearing_final, 1)


                            'lasx = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, principal.posicion_inicial.latitud, nuevo_puntoB.longitud).distancia
                            lasx = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Principal.posicion_inicial.latitud, Curva_cero.Item(todoslospuntos + 1).longitud).distancia
                            'If principal.posicion_inicial.longitud < nuevo_puntoB.longitud Then
                            If Principal.posicion_inicial.longitud < Curva_cero.Item(todoslospuntos + 1).longitud Then
                                lxgps_b = lasx
                            Else
                                lxgps_b = -lasx
                            End If
                            'lasy = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, nuevo_puntoB.latitud, principal.posicion_inicial.longitud).distancia
                            lasy = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Curva_cero.Item(todoslospuntos + 1).latitud, Principal.posicion_inicial.longitud).distancia
                            If Principal.posicion_inicial.latitud < Curva_cero.Item(todoslospuntos + 1).latitud Then
                                lygps_b = lasy
                            Else
                                lygps_b = -lasy
                            End If



                            'calcula los puntos para onstrir el ancho de la linea
                            Dim factor As Double = ((Principal.Opengl.pers - 10) * 0.0018) + 0.03

                            'el factor original era 0.1
                            Dim xright_a As Double, yright_a As Double, xleft_a As Double, yleft_a As Double
                            Dim xright_b As Double, yright_b As Double, xleft_b As Double, yleft_b As Double
                            xright_a = (lxgps_a + Math.Cos(Math.PI * (cursoinicio) / 180.0R) * factor)
                            yright_a = (lygps_a + Math.Sin(Math.PI * (cursoinicio) / 180.0R) * factor)
                            xleft_a = (lxgps_a - Math.Cos(Math.PI * (cursoinicio) / 180.0R) * factor)
                            yleft_a = (lygps_a - Math.Sin(Math.PI * (cursoinicio) / 180.0R) * factor)
                            xright_b = (lxgps_b + Math.Cos(Math.PI * (cursoinicio) / 180.0R) * factor)
                            yright_b = (lygps_b + Math.Sin(Math.PI * (cursoinicio) / 180.0R) * factor)
                            xleft_b = (lxgps_b - Math.Cos(Math.PI * (cursoinicio) / 180.0R) * factor)
                            yleft_b = (lygps_b - Math.Sin(Math.PI * (cursoinicio) / 180.0R) * factor)


                            Dim linea_AB_int As linea


                            linea_AB_int.xleft_a = xleft_a
                            linea_AB_int.yleft_a = yleft_a
                            linea_AB_int.xright_a = xright_a
                            linea_AB_int.yright_a = yright_a

                            linea_AB_int.xleft_b = xleft_b
                            linea_AB_int.yleft_b = yleft_b
                            linea_AB_int.xright_b = xright_b
                            linea_AB_int.yright_b = yright_b
                            'lacurva_A_B_Temporal.Clear()
                            lacurva_A_B_Temporal.Add(linea_AB_int)


                            'Inicio de la parte de pueba de la cuerva paralela a la derecha

                            'Después calcula el bearing entre el punto todoslospuntos + 1 y el punto todoslospuntos +2
                            Dim eldirecto2 As metodo_directo
                            Dim elinverso2 As metodo_inverso
                            Dim angulo_cambio As Double
                            Dim punto_curva_temporal As New coord


                            'Empieza a calcular el desplazamiento
                            Dim bearing_punto_menos_uno As Double
                            Dim bearing_punto_mas_uno As Double
                            'Calcula el bearing desde corrimiento hasta corrimiento - 1
                            elinverso2 = utiles.inverseVincenty(Curva_cero.Item(todoslospuntos - 1).latitud, Curva_cero.Item(todoslospuntos - 1).longitud, Curva_cero.Item(todoslospuntos - 2).latitud, Curva_cero.Item(todoslospuntos - 2).longitud)
                            bearing_punto_menos_uno = elinverso2.bearing_inicial
                            'Calcula el bearing desde corrimiento hasta corrimiento + 1
                            elinverso2 = utiles.inverseVincenty(Curva_cero.Item(todoslospuntos - 1).latitud, Curva_cero.Item(todoslospuntos - 1).longitud, Curva_cero.Item(todoslospuntos).latitud, Curva_cero.Item(todoslospuntos).longitud)
                            bearing_punto_mas_uno = elinverso2.bearing_inicial

                            If bearing_punto_mas_uno > bearing_punto_menos_uno Then
                                angulo_cambio = ((360 - bearing_punto_mas_uno) + bearing_punto_menos_uno) Mod 360
                            End If
                            If bearing_punto_mas_uno < bearing_punto_menos_uno Then
                                angulo_cambio = (bearing_punto_menos_uno - bearing_punto_mas_uno) Mod 360
                            End If

                            If Not (bearing_punto_mas_uno = bearing_punto_menos_uno) Then
                                angulo_cambio = Math.Abs((bearing_punto_mas_uno + (Math.Abs(angulo_cambio) / 2)) Mod 360)
                            Else
                                angulo_cambio = Math.Abs((bearing_punto_menos_uno + 270) Mod 360)
                            End If

                            Dim angulo_a As Double = angulo_cambio

                            'proyecta el punto
                            eldirecto2 = utiles.directVincenty(Curva_cero.Item(todoslospuntos - 1).latitud, Curva_cero.Item(todoslospuntos - 1).longitud, Math.Abs(angulo_cambio), Principal.ancho_de_trabajo)
                            'eldirecto2 = utiles.directVincenty(curva_cero.Item(todoslospuntos).latitud, curva_cero.Item(todoslospuntos).longitud, (bearing_punto_mas_uno + 90) Mod 360, Principal.ancho_de_trabajo)

                            Dim punto_curva_temporal2 As New coord
                            punto_curva_temporal2.latitud = eldirecto2.latitud
                            punto_curva_temporal2.longitud = eldirecto2.longitud


                            Dim punto_curva_temporal3 As New coord
                            punto_curva_temporal3.latitud = eldirecto2.latitud
                            punto_curva_temporal3.longitud = eldirecto2.longitud


                            curso_inicio = utiles.inverseVincenty(Curva_cero.Item(todoslospuntos).latitud, Curva_cero.Item(todoslospuntos).longitud, Curva_cero.Item(todoslospuntos + 1).latitud, Curva_cero.Item(todoslospuntos + 1).longitud)
                            cursoinicio = (-1 * curso_inicio.bearing_final)
                            'Con el curso, corro los puntos 10000 metros para cada lado
                            'Dim nuevo_puntoA As metodo_directo = utiles.directVincenty(puntoA_coord.latitud, puntoA_coord.longitud, curso_AB.bearing_inicial, 1)

                            lasx = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Principal.posicion_inicial.latitud, punto_curva_temporal2.longitud).distancia
                            'lasx = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, principal.posicion_inicial.latitud, nuevo_puntoA.longitud).distancia
                            ' If principal.posicion_inicial.longitud < nuevo_puntoA.longitud Then
                            If Principal.posicion_inicial.longitud < punto_curva_temporal2.longitud Then
                                lxgps_a = lasx
                            Else
                                lxgps_a = -lasx
                            End If

                            'lasy = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, nuevo_puntoA.latitud, principal.posicion_inicial.longitud).distancia
                            lasy = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, punto_curva_temporal2.latitud, Principal.posicion_inicial.longitud).distancia
                            'If principal.posicion_inicial.latitud < nuevo_puntoA.latitud Then
                            If Principal.posicion_inicial.latitud < punto_curva_temporal2.latitud Then
                                lygps_a = lasy
                            Else
                                lygps_a = -lasy
                            End If


                            'hasta acá el control de superposición de los tramos de la curva
                            Dim elpuntocoordenada As New coord
                            elpuntocoordenada.latitud = punto_curva_temporal2.latitud
                            elpuntocoordenada.longitud = punto_curva_temporal2.longitud
                            Curva_mas_uno.Add(elpuntocoordenada)
                            elpuntocoordenada = Nothing

                            Dim elpuntogps As New puntogps
                            elpuntogps.xpunto = lxgps_a
                            elpuntogps.ypunto = lygps_a
                            Curva_xy_mas_uno.Add(elpuntogps)
                            elpuntogps = Nothing
                            'calcula los puntos para onstrir el ancho de la linea



                            'Tira el la segunda curva a la derecha

                            'Empieza a calcular el desplazamiento

                            'proyecta el punto
                            eldirecto2 = utiles.directVincenty(Curva_cero.Item(todoslospuntos - 1).latitud, Curva_cero.Item(todoslospuntos - 1).longitud, Math.Abs(angulo_a), (2 * Principal.ancho_de_trabajo))
                            'eldirecto2 = utiles.directVincenty(curva_cero.Item(todoslospuntos).latitud, curva_cero.Item(todoslospuntos).longitud, (bearing_punto_mas_uno + 90) Mod 360, Principal.ancho_de_trabajo)


                            punto_curva_temporal2.latitud = eldirecto2.latitud
                            punto_curva_temporal2.longitud = eldirecto2.longitud


                            angulo_a = Nothing
                            angulo_cambio = Nothing

                            bearing_punto_menos_uno = Nothing
                            bearing_punto_mas_uno = Nothing




                            curso_inicio = utiles.inverseVincenty(Curva_cero.Item(todoslospuntos).latitud, Curva_cero.Item(todoslospuntos).longitud, Curva_cero.Item(todoslospuntos + 1).latitud, Curva_cero.Item(todoslospuntos + 1).longitud)
                            cursoinicio = (-1 * curso_inicio.bearing_final)
                            'Con el curso, corro los puntos 10000 metros para cada lado
                            'Dim nuevo_puntoA As metodo_directo = utiles.directVincenty(puntoA_coord.latitud, puntoA_coord.longitud, curso_AB.bearing_inicial, 1)

                            lasx = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Principal.posicion_inicial.latitud, punto_curva_temporal2.longitud).distancia
                            'lasx = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, principal.posicion_inicial.latitud, nuevo_puntoA.longitud).distancia
                            ' If principal.posicion_inicial.longitud < nuevo_puntoA.longitud Then
                            If Principal.posicion_inicial.longitud < punto_curva_temporal2.longitud Then
                                lxgps_a = lasx
                            Else
                                lxgps_a = -lasx
                            End If

                            'lasy = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, nuevo_puntoA.latitud, principal.posicion_inicial.longitud).distancia
                            lasy = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, punto_curva_temporal2.latitud, Principal.posicion_inicial.longitud).distancia
                            'If principal.posicion_inicial.latitud < nuevo_puntoA.latitud Then
                            If Principal.posicion_inicial.latitud < punto_curva_temporal2.latitud Then
                                lygps_a = lasy
                            Else
                                lygps_a = -lasy
                            End If


                            'hasta acá el control de superposición de los tramos de la curva
                            Dim elpuntocoordenada2 As New coord
                            elpuntocoordenada2.latitud = punto_curva_temporal2.latitud
                            elpuntocoordenada2.longitud = punto_curva_temporal2.longitud
                            Curva_mas_dos.Add(elpuntocoordenada2)
                            elpuntocoordenada2 = Nothing

                            Dim elpuntogps2 As New puntogps
                            elpuntogps2.xpunto = lxgps_a
                            elpuntogps2.ypunto = lygps_a
                            Curva_xy_mas_dos.Add(elpuntogps2)
                            elpuntogps2 = Nothing
                            'calcula los puntos para onstrir el ancho de la linea

                            punto_curva_temporal2 = Nothing
                            elpuntogps2 = Nothing
                            'Hasta acá tira el segundo punto a la derecha


                            'TIRA LA CURVA IZQUIERDA

                            'Después calcula el bearing entre el punto todoslospuntos + 1 y el punto todoslospuntos +2



                            'Empieza a calcular el desplazamiento
                            'Calcula el bearing desde corrimiento hasta corrimiento - 1
                            elinverso2 = utiles.inverseVincenty(Curva_cero.Item(todoslospuntos - 1).latitud, Curva_cero.Item(todoslospuntos - 1).longitud, Curva_cero.Item(todoslospuntos - 2).latitud, Curva_cero.Item(todoslospuntos - 2).longitud)
                            bearing_punto_menos_uno = elinverso2.bearing_inicial
                            'Calcula el bearing desde corrimiento hasta corrimiento + 1
                            elinverso2 = utiles.inverseVincenty(Curva_cero.Item(todoslospuntos - 1).latitud, Curva_cero.Item(todoslospuntos - 1).longitud, Curva_cero.Item(todoslospuntos).latitud, Curva_cero.Item(todoslospuntos).longitud)
                            bearing_punto_mas_uno = elinverso2.bearing_inicial

                            If bearing_punto_mas_uno < bearing_punto_menos_uno Then
                                angulo_cambio = ((360 - bearing_punto_menos_uno) + bearing_punto_mas_uno) Mod 360
                            End If
                            If bearing_punto_mas_uno > bearing_punto_menos_uno Then
                                angulo_cambio = (bearing_punto_mas_uno - bearing_punto_menos_uno) Mod 360
                            End If

                            If Not (bearing_punto_mas_uno = bearing_punto_menos_uno) Then
                                angulo_cambio = Math.Abs((bearing_punto_menos_uno + (Math.Abs(angulo_cambio) / 2)) Mod 360)
                            Else
                                angulo_cambio = Math.Abs((bearing_punto_menos_uno + 90) Mod 360)
                            End If


                            'proyecta el punto
                            eldirecto2 = utiles.directVincenty(Curva_cero.Item(todoslospuntos - 1).latitud, Curva_cero.Item(todoslospuntos - 1).longitud, Math.Abs(angulo_cambio), Principal.ancho_de_trabajo)
                            'eldirecto2 = utiles.directVincenty(curva_cero.Item(todoslospuntos).latitud, curva_cero.Item(todoslospuntos).longitud, (bearing_punto_mas_uno + 90) Mod 360, Principal.ancho_de_trabajo)


                            punto_curva_temporal2.latitud = eldirecto2.latitud
                            punto_curva_temporal2.longitud = eldirecto2.longitud


                            Dim angulo_a_izquierda As Double = angulo_cambio
                            angulo_cambio = Nothing

                            bearing_punto_menos_uno = Nothing
                            bearing_punto_mas_uno = Nothing




                            curso_inicio = utiles.inverseVincenty(Curva_cero.Item(todoslospuntos).latitud, Curva_cero.Item(todoslospuntos).longitud, Curva_cero.Item(todoslospuntos + 1).latitud, Curva_cero.Item(todoslospuntos + 1).longitud)
                            cursoinicio = (-1 * curso_inicio.bearing_final)
                            'Con el curso, corro los puntos 10000 metros para cada lado
                            'Dim nuevo_puntoA As metodo_directo = utiles.directVincenty(puntoA_coord.latitud, puntoA_coord.longitud, curso_AB.bearing_inicial, 1)

                            lasx = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Principal.posicion_inicial.latitud, punto_curva_temporal2.longitud).distancia
                            'lasx = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, principal.posicion_inicial.latitud, nuevo_puntoA.longitud).distancia
                            ' If principal.posicion_inicial.longitud < nuevo_puntoA.longitud Then
                            If Principal.posicion_inicial.longitud < punto_curva_temporal2.longitud Then
                                lxgps_a = lasx
                            Else
                                lxgps_a = -lasx
                            End If

                            'lasy = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, nuevo_puntoA.latitud, principal.posicion_inicial.longitud).distancia
                            lasy = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, punto_curva_temporal2.latitud, Principal.posicion_inicial.longitud).distancia
                            'If principal.posicion_inicial.latitud < nuevo_puntoA.latitud Then
                            If Principal.posicion_inicial.latitud < punto_curva_temporal2.latitud Then
                                lygps_a = lasy
                            Else
                                lygps_a = -lasy
                            End If


                            'hasta acá el control de superposición de los tramos de la curva
                            Dim elpuntocoordenada3 As New coord
                            elpuntocoordenada3.latitud = punto_curva_temporal2.latitud
                            elpuntocoordenada3.longitud = punto_curva_temporal2.longitud
                            Curva_menos_uno.Add(elpuntocoordenada3)
                            elpuntocoordenada3 = Nothing

                            Dim elpuntogps3 As New puntogps
                            elpuntogps3.xpunto = lxgps_a
                            elpuntogps3.ypunto = lygps_a
                            Curva_xy_menos_uno.Add(elpuntogps3)
                            elpuntogps3 = Nothing
                            'calcula los puntos para onstrir el ancho de la linea

                            elpuntogps3 = Nothing
                            punto_curva_temporal3 = Nothing


                            'Segnda curva a la izuierda

                            'Empieza a calcular el desplazamiento

                            'proyecta el punto
                            eldirecto2 = utiles.directVincenty(Curva_cero.Item(todoslospuntos - 1).latitud, Curva_cero.Item(todoslospuntos - 1).longitud, Math.Abs(angulo_a_izquierda), (2 * Principal.ancho_de_trabajo))
                            'eldirecto2 = utiles.directVincenty(curva_cero.Item(todoslospuntos).latitud, curva_cero.Item(todoslospuntos).longitud, (bearing_punto_mas_uno + 90) Mod 360, Principal.ancho_de_trabajo)


                            punto_curva_temporal2.latitud = eldirecto2.latitud
                            punto_curva_temporal2.longitud = eldirecto2.longitud

                            angulo_a_izquierda = Nothing
                            'SEGUNDO PUNTO

                            angulo_cambio = Nothing

                            bearing_punto_menos_uno = Nothing
                            bearing_punto_mas_uno = Nothing




                            curso_inicio = utiles.inverseVincenty(Curva_cero.Item(todoslospuntos).latitud, Curva_cero.Item(todoslospuntos).longitud, Curva_cero.Item(todoslospuntos + 1).latitud, Curva_cero.Item(todoslospuntos + 1).longitud)
                            cursoinicio = (-1 * curso_inicio.bearing_final)
                            'Con el curso, corro los puntos 10000 metros para cada lado
                            'Dim nuevo_puntoA As metodo_directo = utiles.directVincenty(puntoA_coord.latitud, puntoA_coord.longitud, curso_AB.bearing_inicial, 1)

                            lasx = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Principal.posicion_inicial.latitud, punto_curva_temporal2.longitud).distancia
                            'lasx = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, principal.posicion_inicial.latitud, nuevo_puntoA.longitud).distancia
                            ' If principal.posicion_inicial.longitud < nuevo_puntoA.longitud Then
                            If Principal.posicion_inicial.longitud < punto_curva_temporal2.longitud Then
                                lxgps_a = lasx
                            Else
                                lxgps_a = -lasx
                            End If

                            'lasy = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, nuevo_puntoA.latitud, principal.posicion_inicial.longitud).distancia
                            lasy = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, punto_curva_temporal2.latitud, Principal.posicion_inicial.longitud).distancia
                            'If principal.posicion_inicial.latitud < nuevo_puntoA.latitud Then
                            If Principal.posicion_inicial.latitud < punto_curva_temporal2.latitud Then
                                lygps_a = lasy
                            Else
                                lygps_a = -lasy
                            End If




                            'hasta acá el control de superposición de los tramos de la curva
                            Dim elpuntocoordenada4 As New coord
                            elpuntocoordenada4.latitud = punto_curva_temporal2.latitud
                            elpuntocoordenada4.longitud = punto_curva_temporal2.longitud
                            Curva_menos_dos.Add(elpuntocoordenada4)
                            elpuntocoordenada4 = Nothing

                            Dim elpuntogps4 As New puntogps
                            elpuntogps4.xpunto = lxgps_a
                            elpuntogps4.ypunto = lygps_a
                            Curva_xy_menos_dos.Add(elpuntogps4)
                            elpuntogps4 = Nothing
                            'calcula los puntos para onstrir el ancho de la linea
                            elpuntogps4 = Nothing
                            punto_curva_temporal2 = Nothing

                            'Segunda  curva a la izquierda


                            lasx = Nothing
                            lasy = Nothing
                            lxgps_a = Nothing
                            lygps_a = Nothing
                            lxgps_b = Nothing
                            lygps_b = Nothing

                            xright_a = Nothing
                            yright_a = Nothing
                            xleft_a = Nothing
                            yleft_a = Nothing
                            xright_b = Nothing
                            yright_b = Nothing
                            xleft_b = Nothing
                            yleft_b = Nothing
                            factor = Nothing
                            punto_curva_temporal = Nothing
                            punto_curva_temporal2 = Nothing
                            punto_curva_temporal3 = Nothing
                        End If


                        'fin de la prueba de curva paralela a la derecha




                        cursoinicio = Nothing

                        ' Next
                        inicio = Nothing
                        fin = Nothing

                        'GoTo porahorano
                        'Acá controla que no se superpongan los tramos de la curva
                        If Curva_xy_mas_uno.Count > 3 Then
                            Dim recorte As Integer = Curva_xy_mas_uno.Count - 1000
                            If recorte < 0 Then recorte = 0
                            Dim larecorrida As Long = Curva_xy_mas_uno.Count - 1
                            For larecorrida2 = recorte To Curva_xy_mas_uno.Count - 3
                                If larecorrida2 > Curva_xy_mas_uno.Count - 1 Then Exit For
                                Dim punto_de_control1 As New Point(intercetion(Curva_xy_mas_uno.Item(larecorrida).xpunto, Curva_xy_mas_uno.Item(larecorrida).ypunto, Curva_xy_mas_uno.Item(larecorrida - 1).xpunto, Curva_xy_mas_uno.Item(larecorrida - 1).ypunto, Curva_xy_mas_uno.Item(larecorrida2).xpunto, Curva_xy_mas_uno.Item(larecorrida2).ypunto, Curva_xy_mas_uno.Item(larecorrida2 + 1).xpunto, Curva_xy_mas_uno.Item(larecorrida2 + 1).ypunto))
                                Dim punto_cero = New Point(-1, -1)
                                If Not punto_de_control1 = punto_cero Then
                                    Dim cantidades As Integer = larecorrida - larecorrida2
                                    Curva_xy_mas_uno.RemoveRange(larecorrida2, cantidades)
                                    Curva_mas_uno.RemoveRange(larecorrida2, cantidades)
                                    cantidades = Nothing
                                    Exit For
                                End If
                                punto_de_control1 = Nothing
                                punto_cero = Nothing
                            Next
                            recorte = Nothing
                            larecorrida = Nothing
                        End If

                        'Acá controla que no se superpongan los tramos de la segunda curva a la derecha
                        If Curva_xy_mas_dos.Count > 3 Then
                            Dim recorte As Integer = Curva_xy_mas_dos.Count - 1000
                            If recorte < 0 Then recorte = 0
                            Dim larecorrida As Long = Curva_xy_mas_dos.Count - 1
                            For larecorrida2 = recorte To Curva_xy_mas_dos.Count - 3
                                If larecorrida2 > Curva_xy_mas_dos.Count - 1 Then Exit For
                                Dim punto_de_control1 As New Point(intercetion(Curva_xy_mas_dos.Item(larecorrida).xpunto, Curva_xy_mas_dos.Item(larecorrida).ypunto, Curva_xy_mas_dos.Item(larecorrida - 1).xpunto, Curva_xy_mas_dos.Item(larecorrida - 1).ypunto, Curva_xy_mas_dos.Item(larecorrida2).xpunto, Curva_xy_mas_dos.Item(larecorrida2).ypunto, Curva_xy_mas_dos.Item(larecorrida2 + 1).xpunto, Curva_xy_mas_dos.Item(larecorrida2 + 1).ypunto))
                                Dim punto_cero = New Point(-1, -1)
                                If Not punto_de_control1 = punto_cero Then
                                    Dim cantidades As Integer = larecorrida - larecorrida2
                                    Curva_xy_mas_dos.RemoveRange(larecorrida2, cantidades)
                                    Curva_mas_dos.RemoveRange(larecorrida2, cantidades)
                                    cantidades = Nothing
                                    Exit For
                                End If
                                punto_de_control1 = Nothing
                                punto_cero = Nothing
                            Next
                            recorte = Nothing
                            larecorrida = Nothing
                        End If

                        'Acá controla que no se superpongan los tramos de la curva izquierda
                        If Curva_xy_menos_uno.Count > 3 Then
                            Dim recorte As Integer = Curva_xy_menos_uno.Count - 1000
                            If recorte < 0 Then recorte = 0
                            Dim larecorrida As Long = Curva_xy_menos_uno.Count - 1
                            For larecorrida2 = recorte To Curva_xy_menos_uno.Count - 3
                                If larecorrida2 > Curva_xy_menos_uno.Count - 1 Then Exit For
                                Dim punto_de_control1 As New Point(intercetion(Curva_xy_menos_uno.Item(larecorrida).xpunto, Curva_xy_menos_uno.Item(larecorrida).ypunto, Curva_xy_menos_uno.Item(larecorrida - 1).xpunto, Curva_xy_menos_uno.Item(larecorrida - 1).ypunto, Curva_xy_menos_uno.Item(larecorrida2).xpunto, Curva_xy_menos_uno.Item(larecorrida2).ypunto, Curva_xy_menos_uno.Item(larecorrida2 + 1).xpunto, Curva_xy_menos_uno.Item(larecorrida2 + 1).ypunto))
                                Dim punto_cero = New Point(-1, -1)
                                If Not punto_de_control1 = punto_cero Then
                                    Dim cantidades As Integer = larecorrida - larecorrida2
                                    Curva_xy_menos_uno.RemoveRange(larecorrida2, cantidades)
                                    Curva_menos_uno.RemoveRange(larecorrida2, cantidades)
                                    cantidades = Nothing
                                    Exit For
                                End If
                                punto_de_control1 = Nothing
                                punto_cero = Nothing
                            Next
                            recorte = Nothing
                            larecorrida = Nothing
                        End If

                        'Acá controla que no se superpongan los tramos de la segunda curva a la izquierda
                        If Curva_xy_menos_dos.Count > 3 Then
                            Dim recorte As Integer = Curva_xy_menos_dos.Count - 1000
                            If recorte < 0 Then recorte = 0
                            Dim larecorrida As Long = Curva_xy_menos_dos.Count - 1
                            For larecorrida2 = recorte To Curva_xy_menos_dos.Count - 3
                                If larecorrida2 > Curva_xy_menos_dos.Count - 1 Then Exit For
                                Dim punto_de_control1 As New Point(intercetion(Curva_xy_menos_dos.Item(larecorrida).xpunto, Curva_xy_menos_dos.Item(larecorrida).ypunto, Curva_xy_menos_dos.Item(larecorrida - 1).xpunto, Curva_xy_menos_dos.Item(larecorrida - 1).ypunto, Curva_xy_menos_dos.Item(larecorrida2).xpunto, Curva_xy_menos_dos.Item(larecorrida2).ypunto, Curva_xy_menos_dos.Item(larecorrida2 + 1).xpunto, Curva_xy_menos_dos.Item(larecorrida2 + 1).ypunto))
                                Dim punto_cero = New Point(-1, -1)
                                If Not punto_de_control1 = punto_cero Then
                                    Dim cantidades As Integer = larecorrida - larecorrida2
                                    Curva_xy_menos_dos.RemoveRange(larecorrida2, cantidades)
                                    Curva_menos_dos.RemoveRange(larecorrida2, cantidades)
                                    cantidades = Nothing
                                    Exit For
                                End If
                                punto_de_control1 = Nothing
                                punto_cero = Nothing
                            Next
                            recorte = Nothing
                            larecorrida = Nothing
                        End If

                    End If
                    'porahorano:

                End If
                xright_b_ant = 0
                yright_b_ant = 0
                xleft_b_ant = 0
                yleft_b_ant = 0
                xright_b_ant2 = 0
                yright_b_ant2 = 0
                xleft_b_ant2 = 0
                yleft_b_ant2 = 0
                cambio1 = False
                cambio2 = False
            End If
            posicion_curvas_Ab()
        Catch ex As Exception
            Dim ssss As String = ex.Message
            ssss = Nothing
        End Try
    End Sub



    Public Sub posicion_curvas_ultima_pasada()
        If puntoA_coord.latitud <> 0 And puntoA_coord.longitud <> 0 And puntoB_coord.latitud <> 0 And puntoB_coord.longitud <> 0 Then
            Dim curso_AB As metodo_inverso = utiles.inverseVincenty(puntoA_coord.latitud, puntoA_coord.longitud, puntoB_coord.latitud, puntoB_coord.longitud)
            Dim cursoAB = (-1 * curso_AB.bearing_final)
            'Con el curso, corro los puntos 10000 metros para cada lado
            'Dim nuevo_puntoA As metodo_directo = utiles.directVincenty(puntoA_coord.latitud, puntoA_coord.longitud, curso_AB.bearing_inicial, 1)

            Dim lasx As Double, lasy As Double

            lasx = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Principal.posicion_inicial.latitud, puntoA_coord.longitud).distancia
            'lasx = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, principal.posicion_inicial.latitud, nuevo_puntoA.longitud).distancia
            ' If principal.posicion_inicial.longitud < nuevo_puntoA.longitud Then
            If Principal.posicion_inicial.longitud < puntoA_coord.longitud Then
                xgps_a = lasx
            Else
                xgps_a = -lasx
            End If

            'lasy = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, nuevo_puntoA.latitud, principal.posicion_inicial.longitud).distancia
            lasy = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, puntoA_coord.latitud, Principal.posicion_inicial.longitud).distancia
            'If principal.posicion_inicial.latitud < nuevo_puntoA.latitud Then
            If Principal.posicion_inicial.latitud < puntoA_coord.latitud Then
                ygps_a = lasy
            Else
                ygps_a = -lasy
            End If



            'Dim nuevo_puntoB As metodo_directo = utiles.directVincenty(puntoB_coord.latitud, puntoB_coord.longitud, curso_AB.bearing_final, 1)


            'lasx = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, principal.posicion_inicial.latitud, nuevo_puntoB.longitud).distancia
            lasx = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, Principal.posicion_inicial.latitud, puntoB_coord.longitud).distancia
            'If principal.posicion_inicial.longitud < nuevo_puntoB.longitud Then
            If Principal.posicion_inicial.longitud < puntoB_coord.longitud Then
                xgps_b = lasx
            Else
                xgps_b = -lasx
            End If
            'lasy = utiles.inverseVincenty(principal.posicion_inicial.latitud, principal.posicion_inicial.longitud, nuevo_puntoB.latitud, principal.posicion_inicial.longitud).distancia
            lasy = utiles.inverseVincenty(Principal.posicion_inicial.latitud, Principal.posicion_inicial.longitud, puntoB_coord.latitud, Principal.posicion_inicial.longitud).distancia
            If Principal.posicion_inicial.latitud < puntoB_coord.latitud Then
                ygps_b = lasy
            Else
                ygps_b = -lasy
            End If


            'prolongo los puntos de la linea
            Dim xgps_b1 As Double, ygps_b1 As Double
            Dim xgps_a1 As Double, ygps_a1 As Double
            Dim a1 As Double, b1 As Double, c1 As Double
            Dim a As Double, b As Double, c As Double
            Dim alfa As Double
            a = Math.Abs(xgps_a - xgps_b)
            b = Math.Abs(ygps_a - ygps_b)
            c = Math.Sqrt(Math.Pow(a, 2) * Math.Pow(b, 2))
            alfa = Math.Atan(a / b)
            c1 = 10000
            a1 = c1 * Math.Sin(alfa)
            b1 = c1 * Math.Cos(alfa)

            'punto b y punto a

            If xgps_b < xgps_a Then
                xgps_b1 = xgps_b - a1
                xgps_a1 = xgps_a + a1
            Else
                xgps_b1 = xgps_b + a1
                xgps_a1 = xgps_a - a1
            End If
            If xgps_b = xgps_a Then
                xgps_b1 = xgps_b
                xgps_a1 = xgps_a
            End If
            If ygps_b < ygps_a Then
                ygps_b1 = ygps_b - b1
                ygps_a1 = ygps_a + b1
            Else
                ygps_b1 = ygps_b + b1
                ygps_a1 = ygps_a - b1
            End If
            If ygps_b = ygps_a Then
                ygps_b1 = ygps_b
                ygps_a1 = ygps_a
            End If



            'hasta acá prolongo los puntos de la linea

            Dim factor As Double = ((Principal.Opengl.pers - 10) * 0.0018) + 0.03

            'el factor original era 0.1
            Dim xright_a As Double, yright_a As Double, xleft_a As Double, yleft_a As Double
            Dim xright_b As Double, yright_b As Double, xleft_b As Double, yleft_b As Double
            xright_a = (xgps_a1 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_a = (ygps_a1 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_a = (xgps_a1 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_a = (ygps_a1 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xright_b = (xgps_b1 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_b = (ygps_b1 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_b = (xgps_b1 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_b = (ygps_b1 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)


            Dim linea_AB_int As linea


            linea_AB_int.xleft_a = xleft_a
            linea_AB_int.yleft_a = yleft_a
            linea_AB_int.xright_a = xright_a
            linea_AB_int.yright_a = yright_a

            linea_AB_int.xleft_b = xleft_b
            linea_AB_int.yleft_b = yleft_b
            linea_AB_int.xright_b = xright_b
            linea_AB_int.yright_b = yright_b

            linea_AB = linea_AB_int
            linea_AB_int = Nothing

            'calcula el nuevo xgps e y el nuevo ygps para la linea izquierda
            Dim xgps_b2 As Double, ygps_b2 As Double
            Dim xgps_a2 As Double, ygps_a2 As Double
            c = Principal.ancho_de_trabajo / 2
            b = c * Math.Cos(alfa)
            a = c * Math.Sin(alfa)


            'punto b y punto a

            If xgps_b1 < xgps_a1 Then
                xgps_b2 = xgps_b1 - b
                xgps_a2 = xgps_a1 - b
            Else
                xgps_b2 = xgps_b1 + b
                xgps_a2 = xgps_a1 + b
            End If
            If xgps_b1 = xgps_a1 Then
                xgps_b2 = xgps_b1
                xgps_a2 = xgps_a1
            End If


            If ygps_b1 < ygps_a1 Then
                ygps_b2 = ygps_b1 + a
                ygps_a2 = ygps_a1 + a
            Else
                ygps_b2 = ygps_b1 - a
                ygps_a2 = ygps_a1 - a
            End If
            If ygps_b1 = ygps_a1 Then
                ygps_b2 = ygps_b1
                ygps_a2 = ygps_a1
            End If


            'hasta acá prolongo los puntos de la linea

            'ahora calcula los puntos izquierdo y derecho

            xright_a = (xgps_a2 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_a = (ygps_a2 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_a = (xgps_a2 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_a = (ygps_a2 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)

            xright_b = (xgps_b2 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_b = (ygps_b2 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_b = (xgps_b2 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_b = (ygps_b2 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)


            Dim linea_AB_int_izq As linea


            linea_AB_int_izq.xleft_a = xleft_a
            linea_AB_int_izq.yleft_a = yleft_a
            linea_AB_int_izq.xright_a = xright_a
            linea_AB_int_izq.yright_a = yright_a

            linea_AB_int_izq.xleft_b = xleft_b
            linea_AB_int_izq.yleft_b = yleft_b
            linea_AB_int_izq.xright_b = xright_b
            linea_AB_int_izq.yright_b = yright_b

            linea_AB_izq = linea_AB_int_izq
            linea_AB_int_izq = Nothing


            'calcula el nuevo xgps e y el nuevo ygps para la linea derecha

            'punto b y punto a
            If xgps_b1 < xgps_a1 Then
                xgps_b2 = xgps_b1 + b
                xgps_a2 = xgps_a1 + b
            Else
                xgps_b2 = xgps_b1 - b
                xgps_a2 = xgps_a1 - b
            End If
            If xgps_b1 = xgps_a1 Then
                xgps_b2 = xgps_b1
                xgps_a2 = xgps_a1
            End If

            If ygps_b1 < ygps_a1 Then
                ygps_b2 = ygps_b1 - a
                ygps_a2 = ygps_a1 - a
            Else
                ygps_b2 = ygps_b1 + a
                ygps_a2 = ygps_a1 + a
            End If
            If ygps_b1 = ygps_a1 Then
                ygps_b2 = ygps_b1
                ygps_a2 = ygps_a1
            End If


            'hasta acá prolongo los puntos de la linea

            xright_a = (xgps_a2 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_a = (ygps_a2 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_a = (xgps_a2 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_a = (ygps_a2 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)

            xright_b = (xgps_b2 + Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yright_b = (ygps_b2 + Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)
            xleft_b = (xgps_b2 - Math.Cos(Math.PI * (cursoAB) / 180.0R) * factor)
            yleft_b = (ygps_b2 - Math.Sin(Math.PI * (cursoAB) / 180.0R) * factor)


            Dim linea_AB_int_der As linea


            linea_AB_int_der.xleft_a = xleft_a
            linea_AB_int_der.yleft_a = yleft_a
            linea_AB_int_der.xright_a = xright_a
            linea_AB_int_der.yright_a = yright_a

            linea_AB_int_der.xleft_b = xleft_b
            linea_AB_int_der.yleft_b = yleft_b
            linea_AB_int_der.xright_b = xright_b
            linea_AB_int_der.yright_b = yright_b

            linea_AB_der = linea_AB_int_der
            linea_AB_int_der = Nothing

            cursoAB = Nothing
            lasx = Nothing
            lasy = Nothing
            'xgps_a = Nothing
            'ygps_a = Nothing
            'xgps_b = Nothing
            'ygps_b = Nothing
            xgps_b1 = Nothing
            ygps_b1 = Nothing
            xgps_a1 = Nothing
            ygps_a1 = Nothing
            a1 = Nothing
            b1 = Nothing
            c1 = Nothing
            a = Nothing
            b = Nothing
            c = Nothing
            alfa = Nothing
            xright_a = Nothing
            yright_a = Nothing
            xleft_a = Nothing
            yleft_a = Nothing
            xright_b = Nothing
            yright_b = Nothing
            xleft_b = Nothing
            yleft_b = Nothing
            xgps_b2 = Nothing
            ygps_b2 = Nothing
            xgps_a2 = Nothing
            ygps_a2 = Nothing
            factor = Nothing

        End If
        Try
            ClearMemory()
        Catch
        End Try
    End Sub


    'estructura puntosgps
    Public Structure puntogps
        Public xpunto As Double
        Public ypunto As Double
    End Structure

    'estructura coordenadas
    Public Structure coord
        Public latitud As Double
        Public longitud As Double
    End Structure

    'estructura punto_y_distancia
    Public Structure punto_y_distancia
        Public x As Double
        Public y As Double
        Public distancia As Double
    End Structure

    'estructura lineas
    Public Structure linea

        Public xright_a As Double
        Public yright_a As Double
        Public xleft_a As Double
        Public yleft_a As Double

        Public xright_b As Double
        Public yright_b As Double
        Public xleft_b As Double
        Public yleft_b As Double

        Public x_a As Double
        Public y_a As Double
        Public x_b As Double
        Public y_b As Double

    End Structure




    Public Function DistanceFromLine(ByVal cx As Double, ByVal cy As Double, ByVal ax As Double, ByVal ay As Double, ByVal bx As Double, ByVal by As Double) As Double


        '
        ' find the distance from the point (cx,cy) to the line
        ' determined by the points (ax,ay) and (bx,by)
        '
        ' distanceSegment = distance from the point to the line segment
        ' distanceLine = distance from the point to the line (assuming
        '					infinite extent in both directions
        '

        '

        'Subject 1.02: How do I find the distance from a point to a line?


        'Let the point be C (Cx,Cy) and the line be AB (Ax,Ay) to (Bx,By).
        'Let P be the point of perpendicular projection of C on AB.  The parameter
        'r, which indicates P's position along AB, is computed by the dot product 
        'of AC and AB divided by the square of the length of AB:

        '    (1)     AC dot AB
        '       r = ---------  
        '          ||AB||^2

        '    r has the following meaning:

        'r=0      P = A
        'r=1      P = B
        'r<0      P is on the backward extension of AB
        'r>1      P is on the forward extension of AB
        '0<r<1    P is interior to AB

        '    The length of a line segment in d dimensions, AB is computed by:

        'L = Math.sqrt( (Bx-Ax)^2 + (By-Ay)^2 + ... + (Bd-Ad)^2)

        'so in 2D:   

        'Dim L As Double = Math.Sqrt((bx - ax) ^ 2 + (by - ay) ^ 2)
        '
        'and the dot product of two vectors in d dimensions, U dot V is computed:

        'D = (Ux * Vx) + (Uy * Vy) + ... + (Ud * Vd)

        'so in 2D:   

        'D = (Ux * Vx) + (Uy * Vy)

        'So (1) expands to:

        ' (Cx-Ax)(Bx-Ax) + (Cy-Ay)(By-Ay)
        'r = -------------------------------
        '                 L^2

        'Dim r As Double = ((cx - ax)(bx - ax) + (cy - ay)(by - ay)) / L ^ 2
        ' The point P can then be found:

        'Px = ax + r(bx - ax)
        'Py = ay + r(by - ay)

        'And the distance from A to P = r*L.

        'Use another parameter s to indicate the location along PC, with the 
        'following(meaning)
        '  s<0      C is left of AB
        ' s>0      C is right of AB
        's=0      C is on AB

        'Compute s as follows:

        '    (Ay-Cy)(Bx-Ax)-(Ax-Cx)(By-Ay)
        's = -----------------------------
        '               L^2


        'Then the distance from C to P = |s|*L.

        '*/


        Dim r_numerator As Double = (cx - ax) * (bx - ax) + (cy - ay) * (by - ay)
        Dim r_denomenator As Double = (bx - ax) * (bx - ax) + (by - ay) * (by - ay)
        Dim r As Double = r_numerator / r_denomenator
        '//
        Dim px As Double = ax + r * (bx - ax)
        Dim py As Double = ay + r * (by - ay)
        '//     
        Dim s As Double = ((ay - cy) * (bx - ax) - (ax - cx) * (by - ay)) / r_denomenator

        Dim distanceLine As Double = Math.Abs(s) * Math.Sqrt(r_denomenator)

        r_numerator = Nothing
        r_denomenator = Nothing
        px = Nothing
        py = Nothing
        s = Nothing
        r = Nothing
        '//
        '// (xx,yy) is the point on the lineSegment closest to (cx,cy)
        '//
        'Dim xx As Double = px
        'Dim yy As Double = py
        'Dim distancesegment As Double = distanceLine
        'If ((r >= 0) And (r <= 1)) Then

        'distancesegment = distanceLine
        'End If
        'Else
        '

        'Dim dist1 As Double = (cx - ax) * (cx - ax) + (cy - ay) * (cy - ay)
        'Dim dist2 As Double = (cx - bx) * (cx - bx) + (cy - by) * (cy - by)
        'If (dist1 = dist2) Then
        'xx = ax
        'yy = ay
        'distancesegment = Math.Sqrt(dist1)
        'End If
        'If (dist1 < dist2) Then

        'xx = ax
        'yy = ay
        'distancesegment = Math.Sqrt(dist1)

        'Else

        'xx = bx
        'yy = by
        'distancesegment = Math.Sqrt(dist2)
        'End If


        'End If

        Return distanceLine

        distanceLine = Nothing

    End Function

    Public Function DistanceFromSegment(ByVal cx As Double, ByVal cy As Double, ByVal ax As Double, ByVal ay As Double, ByVal bx As Double, ByVal by As Double) As Double


        '
        ' find the distance from the point (cx,cy) to the line
        ' determined by the points (ax,ay) and (bx,by)
        '
        ' distanceSegment = distance from the point to the line segment
        ' distanceLine = distance from the point to the line (assuming
        '					infinite extent in both directions
        '

        '

        'Subject 1.02: How do I find the distance from a point to a line?


        'Let the point be C (Cx,Cy) and the line be AB (Ax,Ay) to (Bx,By).
        'Let P be the point of perpendicular projection of C on AB.  The parameter
        'r, which indicates P's position along AB, is computed by the dot product 
        'of AC and AB divided by the square of the length of AB:

        '    (1)     AC dot AB
        '       r = ---------  
        '          ||AB||^2

        '    r has the following meaning:

        'r=0      P = A
        'r=1      P = B
        'r<0      P is on the backward extension of AB
        'r>1      P is on the forward extension of AB
        '0<r<1    P is interior to AB

        '    The length of a line segment in d dimensions, AB is computed by:

        'L = Math.sqrt( (Bx-Ax)^2 + (By-Ay)^2 + ... + (Bd-Ad)^2)

        'so in 2D:   

        'Dim L As Double = Math.Sqrt((bx - ax) ^ 2 + (by - ay) ^ 2)
        '
        'and the dot product of two vectors in d dimensions, U dot V is computed:

        'D = (Ux * Vx) + (Uy * Vy) + ... + (Ud * Vd)

        'so in 2D:   

        'D = (Ux * Vx) + (Uy * Vy)

        'So (1) expands to:

        ' (Cx-Ax)(Bx-Ax) + (Cy-Ay)(By-Ay)
        'r = -------------------------------
        '                 L^2

        'Dim r As Double = ((cx - ax)(bx - ax) + (cy - ay)(by - ay)) / L ^ 2
        ' The point P can then be found:

        'Px = ax + r(bx - ax)
        'Py = ay + r(by - ay)

        'And the distance from A to P = r*L.

        'Use another parameter s to indicate the location along PC, with the 
        'following(meaning)
        '  s<0      C is left of AB
        ' s>0      C is right of AB
        's=0      C is on AB

        'Compute s as follows:

        '    (Ay-Cy)(Bx-Ax)-(Ax-Cx)(By-Ay)
        's = -----------------------------
        '               L^2


        'Then the distance from C to P = |s|*L.

        '*/


        Dim r_numerator As Double = (cx - ax) * (bx - ax) + (cy - ay) * (by - ay)
        Dim r_denomenator As Double = (bx - ax) * (bx - ax) + (by - ay) * (by - ay)
        Dim r As Double = r_numerator / r_denomenator
        '//
        Dim px As Double = ax + r * (bx - ax)
        Dim py As Double = ay + r * (by - ay)
        '//     
        Dim s As Double = ((ay - cy) * (bx - ax) - (ax - cx) * (by - ay)) / r_denomenator

        Dim distanceLine As Double = Math.Abs(s) * Math.Sqrt(r_denomenator)


        '//
        '// (xx,yy) is the point on the lineSegment closest to (cx,cy)
        '//
        Dim xx As Double = px
        Dim yy As Double = py
        Dim distancesegment As Double = distanceLine
        If ((r >= 0) And (r <= 1)) Then

            distancesegment = distanceLine

        Else
            '

            Dim dist1 As Double = (cx - ax) * (cx - ax) + (cy - ay) * (cy - ay)
            Dim dist2 As Double = (cx - bx) * (cx - bx) + (cy - by) * (cy - by)
            If (dist1 = dist2) Then
                xx = ax
                yy = ay
                distancesegment = Math.Sqrt(dist1)
            End If
            If (dist1 < dist2) Then

                xx = ax
                yy = ay
                distancesegment = Math.Sqrt(dist1)

            Else

                xx = bx
                yy = by
                distancesegment = Math.Sqrt(dist2)
            End If


        End If

        Return distancesegment
        r_numerator = Nothing
        r_denomenator = Nothing
        px = Nothing
        py = Nothing
        s = Nothing
        r = Nothing
        xx = Nothing
        curva_i_xy = Nothing
        distanceLine = Nothing
        DistanceFromSegment = Nothing
    End Function

    Public Function DistanceFromSegmentAutopiloto(ByVal cx As Double, ByVal cy As Double, ByVal ax As Double, ByVal ay As Double, ByVal bx As Double, ByVal by As Double) As punto_y_distancia


        '
        ' find the distance from the point (cx,cy) to the line
        ' determined by the points (ax,ay) and (bx,by)
        '
        ' distanceSegment = distance from the point to the line segment
        ' distanceLine = distance from the point to the line (assuming
        '					infinite extent in both directions
        '

        '

        'Subject 1.02: How do I find the distance from a point to a line?


        'Let the point be C (Cx,Cy) and the line be AB (Ax,Ay) to (Bx,By).
        'Let P be the point of perpendicular projection of C on AB.  The parameter
        'r, which indicates P's position along AB, is computed by the dot product 
        'of AC and AB divided by the square of the length of AB:

        '    (1)     AC dot AB
        '       r = ---------  
        '          ||AB||^2

        '    r has the following meaning:

        'r=0      P = A
        'r=1      P = B
        'r<0      P is on the backward extension of AB
        'r>1      P is on the forward extension of AB
        '0<r<1    P is interior to AB

        '    The length of a line segment in d dimensions, AB is computed by:

        'L = Math.sqrt( (Bx-Ax)^2 + (By-Ay)^2 + ... + (Bd-Ad)^2)

        'so in 2D:   

        'Dim L As Double = Math.Sqrt((bx - ax) ^ 2 + (by - ay) ^ 2)
        '
        'and the dot product of two vectors in d dimensions, U dot V is computed:

        'D = (Ux * Vx) + (Uy * Vy) + ... + (Ud * Vd)

        'so in 2D:   

        'D = (Ux * Vx) + (Uy * Vy)

        'So (1) expands to:

        ' (Cx-Ax)(Bx-Ax) + (Cy-Ay)(By-Ay)
        'r = -------------------------------
        '                 L^2

        'Dim r As Double = ((cx - ax)(bx - ax) + (cy - ay)(by - ay)) / L ^ 2
        ' The point P can then be found:

        'Px = ax + r(bx - ax)
        'Py = ay + r(by - ay)

        'And the distance from A to P = r*L.

        'Use another parameter s to indicate the location along PC, with the 
        'following(meaning)
        '  s<0      C is left of AB
        ' s>0      C is right of AB
        's=0      C is on AB

        'Compute s as follows:

        '    (Ay-Cy)(Bx-Ax)-(Ax-Cx)(By-Ay)
        's = -----------------------------
        '               L^2


        'Then the distance from C to P = |s|*L.

        '*/


        Dim r_numerator As Double = (cx - ax) * (bx - ax) + (cy - ay) * (by - ay)
        Dim r_denomenator As Double = (bx - ax) * (bx - ax) + (by - ay) * (by - ay)
        Dim r As Double = r_numerator / r_denomenator
        '//
        Dim px As Double = ax + r * (bx - ax)
        Dim py As Double = ay + r * (by - ay)
        '//     
        Dim s As Double = ((ay - cy) * (bx - ax) - (ax - cx) * (by - ay)) / r_denomenator

        Dim distanceLine As Double = Math.Abs(s) * Math.Sqrt(r_denomenator)


        '//
        '// (xx,yy) is the point on the lineSegment closest to (cx,cy)
        '//
        Dim xx As Double = px
        Dim yy As Double = py
        Dim distancesegment As Double = distanceLine
        If ((r >= 0) And (r <= 1)) Then

            distancesegment = distanceLine

        Else
            '

            Dim dist1 As Double = (cx - ax) * (cx - ax) + (cy - ay) * (cy - ay)
            Dim dist2 As Double = (cx - bx) * (cx - bx) + (cy - by) * (cy - by)
            If (dist1 = dist2) Then
                xx = ax
                yy = ay
                distancesegment = Math.Sqrt(dist1)
            End If
            If (dist1 < dist2) Then

                xx = ax
                yy = ay
                distancesegment = Math.Sqrt(dist1)

            Else

                xx = bx
                yy = by
                distancesegment = Math.Sqrt(dist2)
            End If


        End If

        Dim el_punto_y_la_distancia As New punto_y_distancia
        el_punto_y_la_distancia.distancia = distancesegment
        el_punto_y_la_distancia.x = xx
        el_punto_y_la_distancia.y = yy
        Return el_punto_y_la_distancia
        el_punto_y_la_distancia = Nothing
        r_numerator = Nothing
        r_denomenator = Nothing
        px = Nothing
        py = Nothing
        s = Nothing
        r = Nothing
        xx = Nothing
        curva_i_xy = Nothing
        distanceLine = Nothing
        DistanceFromSegmentAutopiloto = Nothing
    End Function


    Public Function intercetion(ByVal ax As Double, ByVal ay As Double, ByVal bx As Double, ByVal by As Double, ByVal cx As Double, ByVal cy As Double, ByVal dx As Double, ByVal dy As Double) As Point
        '//  Determines the intersection point of the line segment defined by points A and B
        '//  with the line segment defined by points C and D.
        '//
        '//  Returns YES if the intersection point was found, and stores that point in X,Y.
        '//  Returns NO if there is no determinable intersection point, in which case X,Y will
        '//  be unmodified.

        Dim distAB, theCos, theSin, newX, ABpos As Double

        '//  Fail if either line segment is zero-length.
        If ax = bx And ay = by Or cx = dx And cy = dy Then Return New Point(-1, -1)

        '//  Fail if the segments share an end-point.
        If ax = cx And ay = cy Or bx = cx And by = cy Or ax = dx And ay = dy Or bx = dx And by = dy Then Return New Point(-1, -1)

        '//  (1) Translate the system so that point A is on the origin.
        bx -= ax
        by -= ay
        cx -= ax
        cy -= ay
        dx -= ax
        dy -= ay

        '//  Discover the length of segment A-B.
        distAB = Math.Sqrt(bx * bx + by * by)

        '//  (2) Rotate the system so that point B is on the positive X axis.
        theCos = bx / distAB
        theSin = by / distAB
        newX = cx * theCos + cy * theSin
        cy = cy * theCos - cx * theSin
        cx = newX
        newX = dx * theCos + dy * theSin
        dy = dy * theCos - dx * theSin
        dx = newX

        '//  Fail if segment C-D doesn't cross line A-B.
        If cy < 0 And dy < 0 Or cy >= 0 And dy >= 0 Then Return New Point(-1, -1)

        '//  (3) Discover the position of the intersection point along line A-B.
        ABpos = dx + (cx - dx) * dy / (dy - cy)

        '//  Fail if segment C-D crosses line A-B outside of segment A-B.
        If ABpos < 0 Or ABpos > distAB Then Return New Point(-1, -1)

        '//  (4) Apply the discovered position to line A-B in the original coordinate system.
        '*X=Ax+ABpos*theCos
        '*Y=Ay+ABpos*theSin

        '//  Success.
        Return New Point(ax + ABpos * theCos, ay + ABpos * theSin)
    End Function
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
                gps.Dispose()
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


    Public Sub New()

    End Sub


End Class
