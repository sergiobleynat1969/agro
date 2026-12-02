Imports System.Data
Imports System.Data.SQLite
Imports System.Text
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Speech.Synthesis
Imports System.Speech.Recognition

Public Class Puntos

#Region "Declaración de Variables"

    'Variables de la base de datos
    Dim Coneccion_db As New OleDb.OleDbConnection
    Dim Thread_de_reconeccion As System.Threading.Thread
    Dim Thread_de_grabacion_de_puntos As System.Threading.Thread
    Dim Thread_de_grabacion_de_puntos_grande As System.Threading.Thread
    Dim Thread_chequeo_de_bases_de_datos As System.Threading.Thread
    Dim Thread_de_lectura_de_puntos As System.Threading.Thread
    Dim Thread_de_lectura_de_puntos_grande As System.Threading.Thread
    Dim Thread_de_disparo_de_alarmas As System.Threading.Thread

    Dim SQL_Puntos As New SQLite.SQLiteConnection()
    Dim SQL_almacenamiento As New SQLite.SQLiteConnection()
    Dim SQL_almacenamiento_grande As New SQLite.SQLiteConnection()
    Dim punto_para_guardar(90) As Puntos

    'Variables de la decodificación
    Dim mensaje As String

    'Variables de la posición
    Dim latitud_cuadrante As Double
    Dim longitud_cuadrante As Double
    Dim latitud_sembradora As Double
    Dim longitud_sembradora As Double
    Dim cuadrante As String
    Dim cuadrante2 As String
    Dim cuadrante_actual As String
    Dim indice_del_punto As Integer

    'variables de graficación
    'Crea el array de puntos para graficar y sus variables
    Dim matriz_visualizable_1 As New List(Of Puntos)
    Dim matriz_visualizable_2 As New List(Of Puntos)
    Dim matriz_buffer_para_visualizacion_1 As New List(Of Puntos)
    Dim matriz_buffer_para_visualizacion_2 As New List(Of Puntos)
    'crea los array de puntos para guardar en buffer
    Dim buffer_de_puntos As New List(Of Puntos)
    Dim buffer_de_puntos_grandes As New List(Of Puntos)
    'crea los array de puntos para grabar
    Dim lista_de_puntos As New List(Of Puntos)
    Dim lista_de_puntos_grandes As New List(Of Puntos)
    Dim lista_de_puntos_grandes_visualizacion As New List(Of Puntos)

    Dim matriz_grafica_1 As Boolean
    Dim matriz_grafica_buffer_1 As Boolean
    Dim matriz_buffer_para_visualizacion_1_x_min As Integer
    Dim matriz_buffer_para_visualizacion_1_x_max As Integer
    Dim matriz_buffer_para_visualizacion_1_y_min As Integer
    Dim matriz_buffer_para_visualizacion_1_y_max As Integer
    Dim matriz_buffer_para_visualizacion_2_x_min As Integer
    Dim matriz_buffer_para_visualizacion_2_x_max As Integer
    Dim matriz_buffer_para_visualizacion_2_y_min As Integer
    Dim matriz_buffer_para_visualizacion_2_y_max As Integer
    Dim matriz_visualizable_1_x_min As Integer
    Dim matriz_visualizable_1_x_max As Integer
    Dim matriz_visualizable_1_y_min As Integer
    Dim matriz_visualizable_1_y_max As Integer
    Dim matriz_visualizable_2_x_min As Integer
    Dim matriz_visualizable_2_x_max As Integer
    Dim matriz_visualizable_2_y_min As Integer
    Dim matriz_visualizable_2_y_max As Integer
    Dim x_minima_de_la_matriz As Integer
    Dim x_maxima_de_la_matriz As Integer
    Dim y_minima_de_la_matriz As Integer
    Dim y_maxima_de_la_matriz As Integer
    Dim x_minima_cuadro As Integer
    Dim x_maxima_cuadro As Integer
    Dim y_minima_cuadro As Integer
    Dim y_maxima_cuadro As Integer

    'Cuadrantes
    Dim el_cuadrante As String
    Dim el_cuadrante_x As Integer
    Dim el_cuadrante_y As Integer
    Dim numero_indice As Integer
    Dim promedio_pin_de_carga As Double
    Dim promedio_alarmas As Integer
    Dim promedio_dobles As Double
    Dim promedio_fallos As Double
    Dim promedio_fertilizante_en_linea As Double
    Dim promedio_fertilizante_lateral As Double
    Dim promedio_valor_semillas As Double
    Dim promedio_valor_separacion_semillas As Double

    'Variables de las alarmas
    'Variables de Alarmas de semillas
    Dim alarma_semillas_metro As Boolean
    Dim cancelar_alarma_semillas_metro(90) As Boolean
    Dim cancelar_alarma_semillas_metro_tiempo(90) As DateTime
    Dim frase_alarma_semillas As String
    Dim frase_alarma_semillas_porcentaje_mas As String
    Dim alarma_semillas_porcentaje As Boolean
    Dim cancelar_alarma_semillas_porcentaje_mas(90) As Boolean
    Dim cancelar_alarma_semillas_porcentaje_mas_tiempo(90) As DateTime
    Dim cancelar_alarma_semillas_porcentaje_menos(90) As Boolean
    Dim cancelar_alarma_semillas_porcentaje_menos_tiempo(90) As DateTime
    Dim aviso_semillas_porcentaje As Boolean
    Dim frase_aviso_semillas_porcentaje_mas As String
    Dim frase_alarma_semillas_porcentaje_menos As String
    Dim frase_aviso_semillas_porcentaje_menos As String
    'Alarma indice D
    Dim alarma_indice_d As Boolean
    Dim cancelar_alarma_indice_d(90) As Boolean
    Dim cancelar_alarma_indice_d_tiempo(90) As DateTime
    Dim frase_alarma_indice_d As String
    'Alarma indice M
    Dim alarma_indice_m As Boolean
    Dim cancelar_alarma_indice_m(90) As Boolean
    Dim cancelar_alarma_indice_m_tiempo(90) As DateTime
    Dim frase_alarma_indice_m As String
    'Alarma indice C
    Dim alarma_indice_c As Boolean
    Dim cancelar_alarma_indice_c(90) As Boolean
    Dim cancelar_alarma_indice_c_tiempo(90) As DateTime
    Dim frase_alarma_indice_c As String
    'Alarma indice A
    Dim alarma_indice_a As Boolean
    Dim cancelar_alarma_indice_a(90) As Boolean
    Dim cancelar_alarma_indice_a_tiempo(90) As DateTime
    Dim frase_alarma_indice_a As String
    'Alarma fertilizante en linea
    Dim alarma_fertilizante_en_linea As Boolean
    Dim cancelar_alarma_fertilizante_en_linea(90) As Boolean
    Dim cancelar_alarma_fertilizante_en_linea_tiempo(90) As DateTime
    Dim frase_alarma_fertilizante_en_linea As String
    'Alarma fertilizante lateral
    Dim alarma_fertilizante_lateral As Boolean
    Dim cancelar_alarma_fertilizante_lateral(90) As Boolean
    Dim cancelar_alarma_fertilizante_lateral_tiempo(90) As DateTime
    Dim frase_alarma_fertilizante_lateral As String
    'Alarma tubo sucio
    Dim alarma_semillas_sucio As Boolean
    Dim cancelar_alarma_semillas_sucio(90) As Boolean
    Dim cancelar_alarma_semillas_sucio_tiempo(90) As DateTime
    Dim frase_alarma_semillas_sucio As String
    'Alarma pin de carga
    Dim alarma_pin_de_carga As Boolean
    Dim cancelar_alarma_pin_de_carga(32) As Boolean
    Dim cancelar_alarma_pin_de_carga_tiempo(32) As DateTime
    Dim frase_alarma_pin_de_carga As String
    Dim alarma_pin_de_carga_porcentaje_1 As Boolean
    Dim cancelar_alarma_pin_de_carga_porcentaje_1_mas(32) As Boolean
    Dim cancelar_alarma_pin_de_carga_porcentaje_1_mas_tiempo(32) As DateTime
    Dim cancelar_alarma_pin_de_carga_porcentaje_1_menos(32) As Boolean
    Dim cancelar_alarma_pin_de_carga_porcentaje_1_menos_tiempo(32) As DateTime
    Dim frase_alarma_pin_de_carga_porcentaje_mas As String
    Dim frase_alarma_pin_de_carga_porcentaje_menos As String
    'Alarma giro eje siembra
    Dim alarma_giro_eje_siembra As Boolean
    Dim cancelar_alarma_giro_eje_siembra(8) As Boolean
    Dim cancelar_alarma_giro_eje_siembra_tiempo(8) As DateTime
    Dim frase_alarma_giro_eje_siembra As String
    'Alarma giro eje fertilizacion en linea
    Dim alarma_giro_eje_fertilizacion_en_linea As Boolean
    Dim cancelar_alarma_giro_eje_fertilizacion_en_linea(8) As Boolean
    Dim cancelar_alarma_giro_eje_fertilizacion_en_linea_tiempo(8) As DateTime
    Dim frase_alarma_giro_eje_fertilizacion_en_linea As String
    'Alarma giro eje fertilizacion lateral
    Dim alarma_giro_eje_fertilizacion_lateral As Boolean
    Dim cancelar_alarma_giro_eje_fertilizacion_lateral(8) As Boolean
    Dim cancelar_alarma_giro_eje_fertilizacion_lateral_tiempo(8) As DateTime
    Dim frase_alarma_giro_eje_fertilizacion_lateral As String
    'Alarma giro palier
    Dim alarma_giro_palier As Boolean
    Dim cancelar_alarma_giro_palier(8) As Boolean
    Dim cancelar_alarma_giro_palier_tiempo(8) As DateTime
    Dim frase_alarma_giro_palier As String
    'Alarma altura de tolva de semillas
    Dim alarma_valor_altura_tolva_semillas As Boolean
    Dim cancelar_alarma_valor_altura_tolva_semillas(8) As Boolean
    Dim cancelar_alarma_valor_altura_tolva_semillas_tiempo(8) As DateTime
    Dim frase_alarma_valor_altura_tolva_semillas As String
    Dim alarma_valor_altura_tolva_semillas_porcentaje As Boolean
    Dim cancelar_alarma_valor_altura_tolva_semillas_porcentaje(8) As Boolean
    Dim cancelar_alarma_valor_altura_tolva_semillas_porcentaje_tiempo(8) As DateTime
    Dim frase_alarma_valor_altura_tolva_semilla_porcentaje_mas As String
    Dim frase_alarma_valor_altura_tolva_semilla_porcentaje_menos As String
    'Alarma altura de tolva de fertilizacion en linea
    Dim alarma_valor_altura_tolva_fertilizacion_en_linea As Boolean
    Dim cancelar_alarma_valor_altura_tolva_fertilizacion_en_linea(8) As Boolean
    Dim cancelar_alarma_valor_altura_tolva_fertilizacion_en_linea_tiempo(8) As DateTime
    Dim frase_alarma_valor_altura_tolva_fertilizacion_en_linea As String
    Dim alarma_altura_tolva_fertilizacion_en_linea_porcentaje As Boolean
    Dim cancelar_alarma_altura_tolva_fertilizacion_en_linea_porcentaje(8) As Boolean
    Dim cancelar_alarma_altura_tolva_fertilizacion_en_linea_porcentaje_tiempo(8) As DateTime
    Dim frase_alarma_valor_altura_tolva_fertilizacion_en_linea_porcentaje_mas As String
    Dim frase_alarma_valor_altura_tolva_fertilizacion_en_linea_porcentaje_menos As String
    'Alarma altura de tolva de fertilizacion lateral
    Dim alarma_valor_altura_tolva_fertilizacion_lateral As Boolean
    Dim cancelar_alarma_valor_altura_tolva_fertilizacion_lateral(8) As Boolean
    Dim cancelar_alarma_valor_altura_tolva_fertilizacion_lateral_tiempo(8) As DateTime
    Dim frase_alarma_valor_altura_tolva_fertilizacion_lateral As String
    Dim alarma_altura_tolva_fertilizacion_lateral_porcentaje As Boolean
    Dim cancelar_alarma_altura_tolva_fertilizacion_lateral_porcentaje(8) As Boolean
    Dim cancelar_alarma_altura_tolva_fertilizacion_lateral_porcentaje_tiempo(8) As DateTime
    Dim frase_alarma_valor_altura_tolva_fertilizacion_lateral_porcentaje_mas As String
    Dim frase_alarma_valor_altura_tolva_fertilizacion_lateral_porcentaje_menos As String

    'Eje x maximo

    Dim alarma_valor_maximo_eje_x_acelerometro As Boolean
    Dim cancelar_alarma_valor_maximo_eje_x_acelerometro(8) As Boolean
    Dim cancelar_alarma_valor_maximo_eje_x_acelerometro_tiempo(8) As DateTime
    Dim frase_alarma_valor_maximo_eje_x_acelerometro As String
    Dim alarma_valor_maximo_eje_x_acelerometro_porcentaje_1 As Boolean
    Dim cancelar_alarma_valor_maximo_eje_x_acelerometro_porcentaje_1(8) As Boolean
    Dim cancelar_alarma_valor_maximo_eje_x_acelerometro_porcentaje_1_tiempo(8) As DateTime
    Dim frase_alarma_valor_maximo_eje_x_acelerometro_porcentaje_mas As String
    'Eje x promedio
    Dim alarma_valor_promedio_eje_x_acelerometro As Boolean
    Dim cancelar_alarma_valor_promedio_eje_x_acelerometro(8) As Boolean
    Dim cancelar_alarma_valor_promedio_eje_x_acelerometro_tiempo(8) As DateTime
    Dim frase_alarma_valor_promedio_eje_x_acelerometro As String
    Dim alarma_valor_promedio_eje_x_acelerometro_porcentaje_1 As Boolean
    Dim cancelar_alarma_valor_promedio_eje_x_acelerometro_porcentaje_1(8) As Boolean
    Dim cancelar_alarma_valor_promedio_eje_x_acelerometro_porcentaje_1_tiempo(8) As DateTime
    Dim frase_alarma_valor_promedio_eje_x_acelerometro_porcentaje_mas As String
    'Eje y maximo
    Dim alarma_valor_maximo_eje_y_acelerometro As Boolean
    Dim cancelar_alarma_valor_maximo_eje_y_acelerometro(8) As Boolean
    Dim cancelar_alarma_valor_maximo_eje_y_acelerometro_tiempo(8) As DateTime
    Dim frase_alarma_valor_maximo_eje_y_acelerometro As String
    Dim alarma_valor_maximo_eje_y_acelerometro_porcentaje_1 As Boolean
    Dim cancelar_alarma_valor_maximo_eje_y_acelerometro_porcentaje_1(8) As Boolean
    Dim cancelar_alarma_valor_maximo_eje_y_acelerometro_porcentaje_1_tiempo(8) As DateTime
    Dim frase_alarma_valor_maximo_eje_y_acelerometro_porcentaje_mas As String
    'Eje y promedio
    Dim alarma_valor_promedio_eje_y_acelerometro As Boolean
    Dim cancelar_alarma_valor_promedio_eje_y_acelerometro(8) As Boolean
    Dim cancelar_alarma_valor_promedio_eje_y_acelerometro_tiempo(8) As DateTime
    Dim frase_alarma_valor_promedio_eje_y_acelerometro As String
    Dim alarma_valor_promedio_eje_y_acelerometro_porcentaje_1 As Boolean
    Dim cancelar_alarma_valor_promedio_eje_y_acelerometro_porcentaje_1(8) As Boolean
    Dim cancelar_alarma_valor_promedio_eje_y_acelerometro_porcentaje_1_tiempo(8) As DateTime
    Dim frase_alarma_valor_promedio_eje_y_acelerometro_porcentaje_mas As String
    'Eje z maximo
    Dim alarma_valor_maximo_eje_z_acelerometro As Boolean
    Dim cancelar_alarma_valor_maximo_eje_z_acelerometro(8) As Boolean
    Dim cancelar_alarma_valor_maximo_eje_z_acelerometro_tiempo(8) As DateTime
    Dim frase_alarma_valor_maximo_eje_z_acelerometro As String
    Dim alarma_valor_maximo_eje_z_acelerometro_porcentaje_1 As Boolean
    Dim cancelar_alarma_valor_maximo_eje_z_acelerometro_porcentaje_1(8) As Boolean
    Dim cancelar_alarma_valor_maximo_eje_z_acelerometro_porcentaje_1_tiempo(8) As DateTime
    Dim frase_alarma_valor_maximo_eje_z_acelerometro_porcentaje_mas As String
    'Eje z promedio
    Dim alarma_valor_promedio_eje_z_acelerometro As Boolean
    Dim cancelar_alarma_valor_promedio_eje_z_acelerometro(8) As Boolean
    Dim cancelar_alarma_valor_promedio_eje_z_acelerometro_tiempo(8) As DateTime
    Dim frase_alarma_valor_promedio_eje_z_acelerometro As String
    Dim alarma_valor_promedio_eje_z_acelerometro_porcentaje_1 As Boolean
    Dim cancelar_alarma_valor_promedio_eje_z_acelerometro_porcentaje_1(8) As Boolean
    Dim cancelar_alarma_valor_promedio_eje_z_acelerometro_porcentaje_1_tiempo(8) As DateTime
    Dim frase_alarma_valor_promedio_eje_z_acelerometro_porcentaje_mas As String


#End Region

#Region "Graficación"
    Private Function comparacion_remover_matriz_buffer(ByVal pun As Puntos) _
          As Boolean

        If pun.cuadrante_x < x_minima_cuadro Or pun.cuadrante_x > x_maxima_cuadro Or pun.cuadrante_y < y_minima_cuadro Or pun.cuadrante_y > y_maxima_cuadro Then
            Return True
        Else
            Return False
        End If
    End Function
    Private Function comparacion_remover_matriz_visualizable(ByVal pun As Puntos) _
       As Boolean

        If pun.cuadrante_x < x_minima_de_la_matriz Or pun.cuadrante_x > x_maxima_de_la_matriz Or pun.cuadrante_y < y_minima_de_la_matriz Or pun.cuadrante_y > y_maxima_de_la_matriz Then
            Return True
        Else
            Return False
        End If
    End Function
    Private Sub genera_matrices_de_graficacion_trabajos_guardados()

        Try
            'detecta las coordenadas actuales

            'determina el cuadrante2
            If posicion_filtrada.Lat > posicion_inicial.Lat Then
                cuadrante2 = (11000000 + Math.Abs(CInt((Math.Abs(posicion_filtrada.Lat) - Math.Abs(posicion_inicial.Lat) + (latitud_cuadrante / 2)) / latitud_cuadrante))).ToString("00000000")
            Else
                cuadrante2 = Math.Abs(11000000 - Math.Abs(CInt((Math.Abs(posicion_filtrada.Lat) - Math.Abs(posicion_inicial.Lat) + (latitud_cuadrante / 2)) / latitud_cuadrante))).ToString("00000000")
            End If

            If posicion_filtrada.Lng > posicion_inicial.Lng Then
                cuadrante2 = (11000000 + Math.Abs(CInt((Math.Abs(posicion_filtrada.Lng) - Math.Abs(posicion_inicial.Lng) + (longitud_cuadrante / 2)) / longitud_cuadrante))).ToString("00000000") & cuadrante2
            Else
                cuadrante2 = Math.Abs(11000000 - Math.Abs(CInt((Math.Abs(posicion_filtrada.Lng) - Math.Abs(posicion_inicial.Lng) + (longitud_cuadrante / 2)) / longitud_cuadrante))).ToString("00000000") & cuadrante2
            End If


            'determina el cuadrante (x) y el cuadrante (y)
            Dim x_de_la_matriz As Integer = CInt(cuadrante2.Substring(0, 8))
            Dim y_de_la_matriz As Integer = CInt(cuadrante2.Substring(8, 8))
            'La matriz se compone de 11 por 11

            'Determina los valores maximos y minimos de (x) e (y) del cuadro

            x_minima_cuadro = (x_de_la_matriz - 5)
            x_maxima_cuadro = (x_de_la_matriz + 5)
            y_minima_cuadro = (y_de_la_matriz - 5)
            y_maxima_cuadro = (y_de_la_matriz + 5)



            'Aca debe buscar las tablas en la base de datos puntos
            'debe hacer un listado de los cuadrantes totales,
            'recorrer los existentes, y cargar los faltantes
            'recorre los (x) del cuadrante grande
            SQL_Puntos.Open()

            matriz_buffer_para_visualizacion_1.Clear()
            For x As Integer = x_minima_cuadro To x_maxima_cuadro
                'recorre los (y) del cuadrante grande
                For y As Integer = y_minima_cuadro To y_maxima_cuadro
                    'si no existe el cuadrante, lo carga
                    'primero debe chequear si no existe en la matriz vieja

                    'Agrega los puntos de la matriz que estan dentro del rango
                    'carga el cuadrante
                    Dim SQLcommand As SQLiteCommand
                    'Define el sistema de multilectura
                    SQLcommand = SQL_Puntos.CreateCommand
                    SQLcommand.CommandText = "PRAGMA journal_mode = WAL"
                    SQLcommand.ExecuteNonQuery()

                    'verifica si existe la tabla
                    Dim nombre_tabla As String = x.ToString("00000000") & y.ToString("00000000")
                    SQLcommand.CommandText = "SELECT name FROM sqlite_master WHERE name='" & nombre_tabla & "'"
                    Dim SQLreader As SQLiteDataReader = SQLcommand.ExecuteReader()

                    If (SQLreader.HasRows) Then
                        SQLcommand.Dispose()
                        SQLcommand = SQL_Puntos.CreateCommand
                        SQLcommand.CommandText = "SELECT * FROM '" & nombre_tabla & "'"
                        SQLreader = SQLcommand.ExecuteReader()

                        While SQLreader.Read()
                            Dim elpunto As New Puntos
                            elpunto.latitud = SQLreader("latitud")
                            elpunto.longitud = SQLreader("longitud")
                            elpunto.latitud_anterior = SQLreader("latitud_anterior")
                            elpunto.longitud_anterior = SQLreader("longitud_anterior")
                            elpunto.cuadrante = SQLreader("cuadrante")
                            elpunto.cuadrante_x = SQLreader("cuadrante_x")
                            elpunto.cuadrante_y = SQLreader("cuadrante_y")
                            elpunto.pin_de_carga = SQLreader("pin_de_carga")
                            elpunto.valor_alarmas = SQLreader("valor_alarmas")
                            elpunto.valor_dobles = SQLreader("valor_dobles")
                            elpunto.valor_fallos = SQLreader("valor_fallos")
                            elpunto.valor_fertilizante_en_linea = SQLreader("valor_fertilizante_en_linea")
                            elpunto.valor_fertilizante_lateral = SQLreader("valor_fertilizante_lateral")
                            elpunto.valor_semillas = SQLreader("valor_semillas")
                            elpunto.valor_separacion_semillas = SQLreader("valor_separacion_semillas")
                            elpunto.valor_velocidad = SQLreader("valor_velocidad")
                            elpunto.sembrando = SQLreader("sembrando")

                            matriz_buffer_para_visualizacion_1.Add(elpunto)

                            elpunto = Nothing

                        End While
                        SQLreader.Close()

                    End If
                    SQLcommand.Dispose()
                    'End If
                Next
            Next

            SQL_Puntos.Close()

            'carga los valores para la matriz visual

            Try
                'determina el cuadrante (x) y el cuadrante (y) actual del GPS
                Dim x_del_cuadrante As Integer = CInt(cuadrante2.Substring(0, 8))
                Dim y_del_cuadrante As Integer = CInt(cuadrante2.Substring(8, 8))
                'La matriz se compone de 7 por 7

                'Determina los valores maximos y minimos de (x) e (y) de la nueva matriz de visualizacion
                x_minima_de_la_matriz = (x_del_cuadrante - 3)
                x_maxima_de_la_matriz = (x_del_cuadrante + 3)
                y_minima_de_la_matriz = (y_del_cuadrante - 3)
                y_maxima_de_la_matriz = (y_del_cuadrante + 3)


                'Busca dentro de la matriz buffer los valores dentro del nuevo rango y los agrega a la matriz

                For Each recorre_puntos As Puntos In matriz_buffer_para_visualizacion_1
                    'Agrega los puntos de la matriz que estan dentro del rango
                    If (recorre_puntos.cuadrante_x >= x_minima_de_la_matriz And recorre_puntos.cuadrante_x <= x_maxima_de_la_matriz And recorre_puntos.cuadrante_y >= y_minima_de_la_matriz And recorre_puntos.cuadrante_y <= y_maxima_de_la_matriz) Then
                        matriz_visualizable_1.Add(recorre_puntos)
                    End If

                Next
            Catch
            End Try


            'hasta aca la carga de valores en la matriz grafica

            'Habilita el cambio de matriz
            'determina la mayor y menor x e y
            matriz_buffer_para_visualizacion_1_x_min = x_minima_cuadro
            matriz_buffer_para_visualizacion_1_x_max = x_maxima_cuadro
            matriz_buffer_para_visualizacion_1_y_min = y_minima_cuadro
            matriz_buffer_para_visualizacion_1_y_max = y_maxima_cuadro

            matriz_buffer_para_visualizacion_1.RemoveAll(AddressOf comparacion_remover_matriz_buffer)

            matriz_grafica_1 = True
            matriz_grafica_buffer_1 = True

        Catch
            If SQL_Puntos.State <> ConnectionState.Closed Then SQL_Puntos.Close()
        End Try
        'GoTo pafuera
        'carga los puntos grandes
        Try
            SQL_almacenamiento_grande.Open()


            Dim SQLcommand77 As SQLiteCommand

            'Define el sistema de multilectura
            SQLcommand77 = SQL_almacenamiento_grande.CreateCommand
            SQLcommand77.CommandText = "PRAGMA journal_mode = WAL"
            SQLcommand77.ExecuteNonQuery()
            SQLcommand77.CommandText = "SELECT name FROM sqlite_master WHERE type='table' ORDER BY name"
            Dim SQLreader77 As SQLiteDataReader = SQLcommand77.ExecuteReader()
            Dim las_tablas77 As New List(Of String)
            If (SQLreader77.HasRows) Then
                While SQLreader77.Read()
                    las_tablas77.Add(SQLreader77(0))
                End While
            End If
            SQLreader77.Close()
            For x7 As Integer = 0 To las_tablas77.Count - 1
                SQLcommand77.CommandText = "SELECT * FROM '" & las_tablas77.Item(x7) & "'"
                Dim SQLreader87 As SQLiteDataReader = SQLcommand77.ExecuteReader()
                Dim elpaso As Integer
                elpaso = 4
                While SQLreader87.Read
                    'elpaso = elpaso + 1
                    If (SQLreader87.HasRows) Then
                        'If elpaso = 5 Then
                        Dim elpunto As New Puntos
                        elpunto.latitud = SQLreader87("latitud")
                        elpunto.longitud = SQLreader87("longitud")
                        elpunto.latitud_anterior = SQLreader87("latitud_anterior")
                        elpunto.longitud_anterior = SQLreader87("longitud_anterior")
                        elpunto.cuadrante = SQLreader87("cuadrante")
                        elpunto.cuadrante_x = SQLreader87("cuadrante_x")
                        elpunto.cuadrante_y = SQLreader87("cuadrante_y")
                        elpunto.indice = SQLreader87("indice")
                        elpunto.pin_de_carga = SQLreader87("pin_de_carga")
                        elpunto.valor_alarmas = SQLreader87("valor_alarmas")
                        elpunto.valor_dobles = SQLreader87("valor_dobles")
                        elpunto.valor_fallos = SQLreader87("valor_fallos")
                        elpunto.valor_fertilizante_en_linea = SQLreader87("valor_fertilizante_en_linea")
                        elpunto.valor_fertilizante_lateral = SQLreader87("valor_fertilizante_lateral")
                        elpunto.valor_semillas = SQLreader87("valor_semillas")
                        elpunto.valor_separacion_semillas = SQLreader87("valor_separacion_semillas")
                        elpunto.valor_velocidad = SQLreader87("valor_velocidad")
                        elpunto.sembrando = SQLreader87("sembrando")
                        lista_de_puntos_grandes_visualizacion.Add(elpunto)
                        elpunto = Nothing
                        'Else
                        '   Exit For
                        'End If
                        'elpaso = elpaso + 1
                    End If
                End While
                SQLreader87.Close()
            Next
            las_tablas77.Clear()
            SQLcommand77.Dispose()
            SQL_almacenamiento.Close()
            lista_de_puntos_grandes_visualizacion.OrderBy(Function(puntos) puntos.indice)
            'Dim query As IEnumerable(Of Puntos) = lista_de_puntos_grandes_visualizacion.OrderBy(Function(puntos) puntos.indice)
            'For Each pt As Puntos In query
            'ocultar()
            'Next
            For numero = 0 To lista_de_puntos_grandes_visualizacion.Count
                lista_de_puntos_grandes_visualizacion.RemoveAt(numero + 1)
                lista_de_puntos_grandes_visualizacion.RemoveAt(numero + 1)
                'eliminar los puntos que tengan una diferencia menor a X° de bearing con el bearing anterior.
                'en lugar de eliminar uno de cada 3
            Next
        Catch
            If SQL_Puntos.State <> ConnectionState.Closed Then SQL_Puntos.Close()
        End Try

pafuera:

    End Sub
    Private Sub genera_matrices_grandes_de_graficacion()
        'If Me.InvokeRequired Then
        'Me.Invoke(New MethodInvoker(AddressOf genera_matrices_grandes_de_graficacion))
        Try
            'determina el cuadrante (x) y el cuadrante (y)
            Dim x_de_la_matriz As Integer = CInt(cuadrante2.Substring(0, 8))
            Dim y_de_la_matriz As Integer = CInt(cuadrante2.Substring(8, 8))
            'La matriz se compone de 11 por 11

            'Determina los valores maximos y minimos de (x) e (y) del cuadro

            x_minima_cuadro = (x_de_la_matriz - 5)
            x_maxima_cuadro = (x_de_la_matriz + 5)
            y_minima_cuadro = (y_de_la_matriz - 5)
            y_maxima_cuadro = (y_de_la_matriz + 5)



            'Aca debe buscar las tablas en la base de datos puntos
            'debe hacer un listado de los cuadrantes totales,
            'recorrer los existentes, y cargar los faltantes
            'recorre los (x) del cuadrante grande
            SQL_Puntos.Open()
            If matriz_grafica_buffer_1 = False Then
                matriz_buffer_para_visualizacion_1.Clear()
                For x As Integer = x_minima_cuadro To x_maxima_cuadro
                    'recorre los (y) del cuadrante grande
                    For y As Integer = y_minima_cuadro To y_maxima_cuadro
                        'si no existe el cuadrante, lo carga
                        'primero debe chequear si no existe en la matriz vieja

                        'Agrega los puntos de la matriz que estan dentro del rango
                        If (x < matriz_buffer_para_visualizacion_2_x_min Or x > matriz_buffer_para_visualizacion_2_x_max Or y < matriz_buffer_para_visualizacion_2_y_min Or y > matriz_buffer_para_visualizacion_2_y_max) Then
                            'carga el cuadrante
                            Dim SQLcommand As SQLiteCommand
                            'Define el sistema de multilectura
                            SQLcommand = SQL_Puntos.CreateCommand
                            SQLcommand.CommandText = "PRAGMA journal_mode = WAL"
                            SQLcommand.ExecuteNonQuery()

                            'verifica si existe la tabla
                            Dim nombre_tabla As String = x.ToString("00000000") & y.ToString("00000000")
                            SQLcommand.CommandText = "SELECT name FROM sqlite_master WHERE name='" & nombre_tabla & "'"
                            Dim SQLreader As SQLiteDataReader = SQLcommand.ExecuteReader()

                            If (SQLreader.HasRows) Then
                                SQLcommand.Dispose()
                                SQLcommand = SQL_Puntos.CreateCommand
                                SQLcommand.CommandText = "SELECT * FROM '" & nombre_tabla & "'"
                                SQLreader = SQLcommand.ExecuteReader()

                                While SQLreader.Read()
                                    Dim elpunto As New Puntos
                                    elpunto.latitud = SQLreader("latitud")
                                    elpunto.longitud = SQLreader("longitud")
                                    elpunto.latitud_anterior = SQLreader("latitud_anterior")
                                    elpunto.longitud_anterior = SQLreader("longitud_anterior")
                                    elpunto.cuadrante = SQLreader("cuadrante")
                                    elpunto.cuadrante_x = SQLreader("cuadrante_x")
                                    elpunto.cuadrante_y = SQLreader("cuadrante_y")
                                    elpunto.pin_de_carga = SQLreader("pin_de_carga")
                                    elpunto.valor_alarmas = SQLreader("valor_alarmas")
                                    elpunto.valor_dobles = SQLreader("valor_dobles")
                                    elpunto.valor_fallos = SQLreader("valor_fallos")
                                    elpunto.valor_fertilizante_en_linea = SQLreader("valor_fertilizante_en_linea")
                                    elpunto.valor_fertilizante_lateral = SQLreader("valor_fertilizante_lateral")
                                    elpunto.valor_semillas = SQLreader("valor_semillas")
                                    elpunto.valor_separacion_semillas = SQLreader("valor_separacion_semillas")
                                    elpunto.valor_velocidad = SQLreader("valor_velocidad")
                                    elpunto.sembrando = SQLreader("sembrando")
                                    matriz_buffer_para_visualizacion_1.Add(elpunto)

                                    elpunto = Nothing

                                End While
                                SQLreader.Close()

                            End If
                            SQLcommand.Dispose()
                        End If
                    Next
                Next
            Else
                matriz_buffer_para_visualizacion_2.Clear()
                For x As Integer = x_minima_cuadro To x_maxima_cuadro
                    'recorre los (y) del cuadrante grande
                    For y As Integer = y_minima_cuadro To y_maxima_cuadro
                        'si no existe el cuadrante, lo carga
                        'primero debe chequear si no existe en la matriz vieja

                        'Agrega los puntos de la matriz que estan dentro del rango
                        If (x < matriz_buffer_para_visualizacion_1_x_min Or x > matriz_buffer_para_visualizacion_1_x_max Or y < matriz_buffer_para_visualizacion_1_y_min Or y > matriz_buffer_para_visualizacion_1_y_max) Then
                            'carga el cuadrante

                            Dim SQLcommand As SQLiteCommand
                            'Define el sistema de multilectura
                            SQLcommand = SQL_Puntos.CreateCommand
                            SQLcommand.CommandText = "PRAGMA journal_mode = WAL"
                            SQLcommand.ExecuteNonQuery()

                            'verifica si existe la tabla
                            Dim nombre_tabla As String = x.ToString("00000000") & y.ToString("00000000")
                            SQLcommand.CommandText = "SELECT name FROM sqlite_master WHERE name='" & nombre_tabla & "'"
                            Dim SQLreader As SQLiteDataReader = SQLcommand.ExecuteReader()
                            SQLcommand.Dispose()

                            If (SQLreader.HasRows) Then

                                SQLcommand.Dispose()

                                SQLcommand = SQL_Puntos.CreateCommand
                                SQLcommand.CommandText = "SELECT * FROM '" & nombre_tabla & "'"
                                SQLreader = SQLcommand.ExecuteReader()
                                While SQLreader.Read()
                                    Dim elpunto As New Puntos
                                    elpunto.latitud = SQLreader("latitud")
                                    elpunto.longitud = SQLreader("longitud")
                                    elpunto.latitud_anterior = SQLreader("latitud_anterior")
                                    elpunto.longitud_anterior = SQLreader("longitud_anterior")
                                    elpunto.cuadrante = SQLreader("cuadrante")
                                    elpunto.cuadrante_x = SQLreader("cuadrante_x")
                                    elpunto.cuadrante_y = SQLreader("cuadrante_y")
                                    elpunto.pin_de_carga = SQLreader("pin_de_carga")
                                    elpunto.valor_alarmas = SQLreader("valor_alarmas")
                                    elpunto.valor_dobles = SQLreader("valor_dobles")
                                    elpunto.valor_fallos = SQLreader("valor_fallos")
                                    elpunto.valor_fertilizante_en_linea = SQLreader("valor_fertilizante_en_linea")
                                    elpunto.valor_fertilizante_lateral = SQLreader("valor_fertilizante_lateral")
                                    elpunto.valor_semillas = SQLreader("valor_semillas")
                                    elpunto.valor_separacion_semillas = SQLreader("valor_separacion_semillas")
                                    elpunto.valor_velocidad = SQLreader("valor_velocidad")
                                    elpunto.sembrando = SQLreader("sembrando")
                                    matriz_buffer_para_visualizacion_2.Add(elpunto)

                                    elpunto = Nothing

                                End While

                            End If

                            SQLreader.Close()

                        End If
                    Next
                Next
            End If
            SQL_Puntos.Close()

            'Habilita el cambio de matriz
            If matriz_grafica_buffer_1 = False Then
                'determina la mayor y menor x e y
                matriz_buffer_para_visualizacion_1_x_min = x_minima_cuadro
                matriz_buffer_para_visualizacion_1_x_max = x_maxima_cuadro
                matriz_buffer_para_visualizacion_1_y_min = y_minima_cuadro
                matriz_buffer_para_visualizacion_1_y_max = y_maxima_cuadro

                'remueve los valores fuera del cuadrante de 11 x 11
                matriz_buffer_para_visualizacion_1.AddRange(matriz_buffer_para_visualizacion_2)
                matriz_buffer_para_visualizacion_1.RemoveAll(AddressOf comparacion_remover_matriz_buffer)

                'informa de que la matriz está lista para usarse
                matriz_grafica_buffer_1 = True
            Else
                'determina la mayor y menor x e y
                matriz_buffer_para_visualizacion_2_x_min = x_minima_cuadro
                matriz_buffer_para_visualizacion_2_x_max = x_maxima_cuadro
                matriz_buffer_para_visualizacion_2_y_min = y_minima_cuadro
                matriz_buffer_para_visualizacion_2_y_max = y_maxima_cuadro

                'remueve los valores fuera del cuadrante de 11 x 11
                matriz_buffer_para_visualizacion_2.AddRange(matriz_buffer_para_visualizacion_1)
                matriz_buffer_para_visualizacion_2.RemoveAll(AddressOf comparacion_remover_matriz_buffer)


                'informa de que la matriz está lista para usarse
                matriz_grafica_buffer_1 = False
            End If
            'Else

            'End If
        Catch
            If SQL_Puntos.State <> ConnectionState.Closed Then SQL_Puntos.Close()
        End Try
    End Sub
    Private Sub genera_matrices_graficacion()
        'If Me.InvokeRequired Then
        'Me.Invoke(New MethodInvoker(AddressOf genera_matrices_graficacion))
        Try
            'determina el cuadrante (x) y el cuadrante (y) actual del GPS
            Dim x_del_cuadrante As Integer = CInt(cuadrante2.Substring(0, 8))
            Dim y_del_cuadrante As Integer = CInt(cuadrante2.Substring(8, 8))
            'La matriz se compone de 7 por 7

            'Determina los valores maximos y minimos de (x) e (y) de la nueva matriz de visualizacion
            x_minima_de_la_matriz = (x_del_cuadrante - 3)
            x_maxima_de_la_matriz = (x_del_cuadrante + 3)
            y_minima_de_la_matriz = (y_del_cuadrante - 3)
            y_maxima_de_la_matriz = (y_del_cuadrante + 3)

            'Busca dentro de la matriz los valores obsoletos y los elimina
            If matriz_grafica_1 = False Then
                'Remueve los puntos de la matriz que estan por afuera del rango
                'matriz_visualizable_1.RemoveAll(AddressOf comparacion_remover_matriz_visualizable)
                matriz_visualizable_1.Clear()
            Else
                'Remueve los puntos de la matriz que estan por afuera del rango
                'matriz_visualizable_2.RemoveAll(AddressOf comparacion_remover_matriz_visualizable)
                matriz_visualizable_2.Clear()
            End If

            'Busca dentro de la matriz buffer los valores dentro del nuevo rango y los agrega a la matriz
            If matriz_grafica_buffer_1 = True Then
                For Each recorre_puntos As Puntos In matriz_buffer_para_visualizacion_1
                    'Agrega los puntos de la matriz que estan dentro del rango
                    If matriz_grafica_1 = False Then
                        If (recorre_puntos.cuadrante_x >= x_minima_de_la_matriz And recorre_puntos.cuadrante_x <= x_maxima_de_la_matriz And recorre_puntos.cuadrante_y >= y_minima_de_la_matriz And recorre_puntos.cuadrante_y <= y_maxima_de_la_matriz) And Not (recorre_puntos.cuadrante_x >= matriz_visualizable_2_x_min And recorre_puntos.cuadrante_x <= matriz_visualizable_2_x_max And recorre_puntos.cuadrante_y >= matriz_visualizable_2_y_min And recorre_puntos.cuadrante_y <= matriz_visualizable_2_y_max) Then
                            matriz_visualizable_1.Add(recorre_puntos)
                        End If
                    Else
                        If (recorre_puntos.cuadrante_x >= x_minima_de_la_matriz And recorre_puntos.cuadrante_x <= x_maxima_de_la_matriz And recorre_puntos.cuadrante_y >= y_minima_de_la_matriz And recorre_puntos.cuadrante_y <= y_maxima_de_la_matriz) And Not (recorre_puntos.cuadrante_x >= matriz_visualizable_1_x_min And recorre_puntos.cuadrante_x <= matriz_visualizable_1_x_max And recorre_puntos.cuadrante_y >= matriz_visualizable_1_y_min And recorre_puntos.cuadrante_y <= matriz_visualizable_1_y_max) Then
                            matriz_visualizable_2.Add(recorre_puntos)
                        End If
                    End If
                Next
            Else
                For Each recorre_puntos As Puntos In matriz_buffer_para_visualizacion_2
                    'Agrega los puntos de la matriz que estan dentro del rango
                    If matriz_grafica_1 = False Then
                        If (recorre_puntos.cuadrante_x >= x_minima_de_la_matriz And recorre_puntos.cuadrante_x <= x_maxima_de_la_matriz And recorre_puntos.cuadrante_y >= y_minima_de_la_matriz And recorre_puntos.cuadrante_y <= y_maxima_de_la_matriz) And Not (recorre_puntos.cuadrante_x >= matriz_visualizable_2_x_min And recorre_puntos.cuadrante_x <= matriz_visualizable_2_x_max And recorre_puntos.cuadrante_y >= matriz_visualizable_2_y_min And recorre_puntos.cuadrante_y <= matriz_visualizable_2_y_max) Then
                            matriz_visualizable_1.Add(recorre_puntos)
                        End If
                    Else
                        If (recorre_puntos.cuadrante_x >= x_minima_de_la_matriz And recorre_puntos.cuadrante_x <= x_maxima_de_la_matriz And recorre_puntos.cuadrante_y >= y_minima_de_la_matriz And recorre_puntos.cuadrante_y <= y_maxima_de_la_matriz) And Not (recorre_puntos.cuadrante_x >= matriz_visualizable_1_x_min And recorre_puntos.cuadrante_x <= matriz_visualizable_1_x_max And recorre_puntos.cuadrante_y >= matriz_visualizable_1_y_min And recorre_puntos.cuadrante_y <= matriz_visualizable_1_y_max) Then
                            matriz_visualizable_2.Add(recorre_puntos)
                        End If
                    End If
                Next
            End If

            'Habilita el cambio de matriz
            If matriz_grafica_1 = False Then
                'reasigna maximos y minimos
                matriz_visualizable_1_x_min = x_minima_de_la_matriz
                matriz_visualizable_1_x_max = x_maxima_de_la_matriz
                matriz_visualizable_1_y_min = y_minima_de_la_matriz
                matriz_visualizable_1_y_max = y_maxima_de_la_matriz

                matriz_visualizable_1.AddRange(matriz_visualizable_2)
                matriz_visualizable_1.RemoveAll(AddressOf comparacion_remover_matriz_visualizable)

                'informa de que la matriz está lista para usarse
                matriz_grafica_1 = True
            Else
                'reasigna maximos y minimos
                matriz_visualizable_2_x_min = x_minima_de_la_matriz
                matriz_visualizable_2_x_max = x_maxima_de_la_matriz
                matriz_visualizable_2_y_min = y_minima_de_la_matriz
                matriz_visualizable_2_y_max = y_maxima_de_la_matriz

                matriz_visualizable_2.AddRange(matriz_visualizable_1)
                matriz_visualizable_2.RemoveAll(AddressOf comparacion_remover_matriz_visualizable)

                'informa de que la matriz está lista para usarse
                matriz_grafica_1 = False
            End If
            cuadrante_actual = cuadrante2
        Catch
        End Try

        'Else
        'End If
    End Sub
    Private Sub llamada_matrices_graficas(ByVal la_posicion_actual As PointLatLng)

        'Comparable el cuadrante, si cambió, llama a la matriz grafica
        If cuadrante_actual <> cuadrante2 Then
            'llama el thread de carga de matrices graficas
            'abre el thread de grabacion de datos
            Thread_de_lectura_de_puntos = New System.Threading.Thread(AddressOf genera_matrices_graficacion)
            If Not Thread_de_lectura_de_puntos.ThreadState = ThreadState.Running Then
                Thread_de_lectura_de_puntos.Start()
            End If
            Thread_de_lectura_de_puntos = Nothing

            'Determina si el cuadrante cambio lo suficiente
            'determina el cuadrante (x) y el cuadrante (y) actual del GPS
            Dim x_del_cuadrante_b As Integer = CInt(cuadrante2.Substring(0, 8))
            Dim y_del_cuadrante_b As Integer = CInt(cuadrante2.Substring(8, 8))
            'La matriz se compone de 11 por 11

            Thread_de_lectura_de_puntos_grande = New System.Threading.Thread(AddressOf genera_matrices_grandes_de_graficacion)
            If matriz_grafica_buffer_1 = True Then

                'Determina los valores maximos y minimos de (x) e (y) de la nueva matriz de visualizacion
                If matriz_buffer_para_visualizacion_1_x_min > (x_del_cuadrante_b - 4) Or matriz_buffer_para_visualizacion_1_x_max < (x_del_cuadrante_b + 4) Or matriz_buffer_para_visualizacion_1_y_min > (y_del_cuadrante_b - 4) Or matriz_buffer_para_visualizacion_1_y_max < (y_del_cuadrante_b + 4) Then
                    If Not Thread_de_lectura_de_puntos_grande.ThreadState = ThreadState.Running Then
                        Thread_de_lectura_de_puntos_grande.Start()
                    End If
                End If

            Else
                'Determina los valores maximos y minimos de (x) e (y) de la nueva matriz de visualizacion
                If matriz_buffer_para_visualizacion_2_x_min > (x_del_cuadrante_b - 4) Or matriz_buffer_para_visualizacion_2_x_max < (x_del_cuadrante_b + 4) Or matriz_buffer_para_visualizacion_2_y_min > (y_del_cuadrante_b - 4) Or matriz_buffer_para_visualizacion_2_y_max < (y_del_cuadrante_b + 4) Then
                    If Not Thread_de_lectura_de_puntos_grande.ThreadState = ThreadState.Running Then
                        Thread_de_lectura_de_puntos_grande.Start()
                    End If
                End If
            End If
            Thread_de_lectura_de_puntos_grande = Nothing

        End If

    End Sub
#End Region

#Region "Grabación"
    Private Sub graba_puntos()
        'If Me.InvokeRequired Then
        'Me.Invoke(New MethodInvoker(AddressOf graba_puntos))
        Try
            If SQL_almacenamiento.State <> ConnectionState.Open Then

                Do While SQL_almacenamiento.State <> ConnectionState.Open
                    Thread.Sleep(50)
                    If SQL_almacenamiento.State = ConnectionState.Open Then
                    Else
                        SQL_almacenamiento.Open()
                    End If
                Loop
            End If

            Dim SQLcommand As SQLiteCommand
            'Define el sistema de multilectura
            SQLcommand = SQL_almacenamiento.CreateCommand
            SQLcommand.CommandText = "PRAGMA journal_mode = WAL"
            SQLcommand.ExecuteNonQuery()
            Dim este_cuadrante As String
            For los_puntos_en_la_lista As Integer = 0 To lista_de_puntos.Count - 1
                este_cuadrante = lista_de_puntos(los_puntos_en_la_lista).cuadrante
                'Graba en la base de datos
                'Tabla puntos
                SQLcommand = SQL_almacenamiento.CreateCommand
                SQLcommand.CommandText = "CREATE TABLE if not exists [" & este_cuadrante & "] (" _
                & "[latitud] FLOAT  NULL," _
                & "[longitud] FLOAT  NULL," _
                & "[latitud_anterior] FLOAT  NULL," _
                & "[longitud_anterior] FLOAT  NULL," _
                & "[cuadrante] STRING  NULL," _
                & "[cuadrante_x] FLOAT  NULL," _
                & "[cuadrante_y] FLOAT  NULL," _
                & "[indice] FLOAT  NULL," _
                & "[pin_de_carga] FLOAT  NULL," _
                & "[valor_alarmas] FLOAT  NULL," _
                & "[valor_dobles] FLOAT  NULL," _
                & "[valor_fallos] FLOAT  NULL," _
                & "[valor_fertilizante_en_linea] FLOAT  NULL," _
                & "[valor_fertilizante_lateral] FLOAT  NULL," _
                & "[valor_semillas] FLOAT  NULL," _
                & "[valor_separacion_semillas] FLOAT  NULL," _
                & "[sembrando] FLOAT  NULL," _
                & "[valor_velocidad] FLOAT  NULL);"
                SQLcommand.ExecuteNonQuery()

                SQLcommand.CommandText = "INSERT INTO [" & este_cuadrante & "] (" _
                    & "latitud, " _
                    & "longitud, " _
                    & "latitud_anterior, " _
                    & "longitud_anterior, " _
                    & "cuadrante," _
                    & "cuadrante_x," _
                    & "cuadrante_y," _
                    & "indice," _
                    & "pin_de_carga, " _
                    & "valor_alarmas, " _
                    & "valor_dobles, " _
                    & "valor_fallos, " _
                    & "valor_fertilizante_en_linea, " _
                    & "valor_fertilizante_lateral, " _
                    & "valor_semillas, " _
                    & "valor_separacion_semillas, " _
                    & "sembrando, " _
                    & "valor_velocidad) " _
                    & " VALUES (" _
                    & lista_de_puntos(los_puntos_en_la_lista).latitud & ", " _
                    & lista_de_puntos(los_puntos_en_la_lista).longitud & ", " _
                    & lista_de_puntos(los_puntos_en_la_lista).latitud_anterior & ", " _
                    & lista_de_puntos(los_puntos_en_la_lista).longitud_anterior & ", '" _
                    & este_cuadrante & "', " _
                    & lista_de_puntos(los_puntos_en_la_lista).cuadrante_x & ", " _
                    & lista_de_puntos(los_puntos_en_la_lista).cuadrante_y & ", " _
                    & lista_de_puntos(los_puntos_en_la_lista).indice & ", " _
                    & lista_de_puntos(los_puntos_en_la_lista).pin_de_carga & ", " _
                    & lista_de_puntos(los_puntos_en_la_lista).valor_alarmas & ", " _
                    & lista_de_puntos(los_puntos_en_la_lista).valor_dobles & ", " _
                    & lista_de_puntos(los_puntos_en_la_lista).valor_fallos & ", " _
                    & lista_de_puntos(los_puntos_en_la_lista).valor_fertilizante_en_linea & ", " _
                    & lista_de_puntos(los_puntos_en_la_lista).valor_fertilizante_lateral & ", " _
                    & lista_de_puntos(los_puntos_en_la_lista).valor_semillas & ", " _
                    & lista_de_puntos(los_puntos_en_la_lista).valor_separacion_semillas & ", " _
                    & lista_de_puntos(los_puntos_en_la_lista).sembrando & ", " _
                    & lista_de_puntos(los_puntos_en_la_lista).valor_velocidad & ")"
                SQLcommand.ExecuteNonQuery()
                SQLcommand.Dispose()


            Next

            If SQL_almacenamiento.State <> ConnectionState.Closed Then

                Do While SQL_almacenamiento.State <> ConnectionState.Closed
                    Thread.Sleep(50)
                    If SQL_almacenamiento.State = ConnectionState.Closed Then
                    Else
                        SQL_almacenamiento.Close()
                    End If
                Loop
            End If
            lista_de_puntos.Clear()
            'Else
            'If Invoke required
            'End If
        Catch
            If SQL_almacenamiento.State <> ConnectionState.Closed Then SQL_almacenamiento.Close()
        End Try

    End Sub
    Private Sub graba_puntos_grandes()
        'If Me.InvokeRequired Then
        'Me.Invoke(New MethodInvoker(AddressOf graba_puntos_grandes))
        Try
            If SQL_almacenamiento_grande.State <> ConnectionState.Open Then

                Do While SQL_almacenamiento_grande.State <> ConnectionState.Open
                    Thread.Sleep(50)
                    If SQL_almacenamiento_grande.State = ConnectionState.Open Then
                    Else
                        SQL_almacenamiento_grande.Open()
                    End If
                Loop
            End If
            Dim SQLcommand As SQLiteCommand
            'Define el sistema de multilectura
            SQLcommand = SQL_almacenamiento_grande.CreateCommand
            SQLcommand.CommandText = "PRAGMA journal_mode = WAL"
            SQLcommand.ExecuteNonQuery()
            Dim este_cuadrante As String
            For los_puntos_en_la_lista_grande As Integer = 0 To lista_de_puntos_grandes.Count - 1


                este_cuadrante = lista_de_puntos_grandes(los_puntos_en_la_lista_grande).cuadrante
                'Graba en la base de datos

                'Graba en la base de datos de puntos (tabla de ruta individual)
                SQLcommand = SQL_almacenamiento_grande.CreateCommand
                SQLcommand.CommandText = "CREATE TABLE if not exists [" & este_cuadrante & "] (" _
                & "[latitud] FLOAT  NULL," _
                & "[longitud] FLOAT  NULL," _
                & "[latitud_anterior] FLOAT  NULL," _
                & "[longitud_anterior] FLOAT  NULL," _
                & "[cuadrante] STRING  NULL," _
                & "[cuadrante_x] FLOAT  NULL," _
                & "[cuadrante_y] FLOAT  NULL," _
                & "[indice] FLOAT  NULL," _
                & "[pin_de_carga] FLOAT  NULL," _
                & "[valor_alarmas] FLOAT  NULL," _
                & "[valor_dobles] FLOAT  NULL," _
                & "[valor_fallos] FLOAT  NULL," _
                & "[valor_fertilizante_en_linea] FLOAT  NULL," _
                & "[valor_fertilizante_lateral] FLOAT  NULL," _
                & "[valor_semillas] FLOAT  NULL," _
                & "[valor_separacion_semillas] FLOAT  NULL," _
                & "[sembrando] FLOAT  NULL," _
                & "[valor_velocidad] FLOAT  NULL);"
                SQLcommand.ExecuteNonQuery()


                'Insert Record 
                SQLcommand.CommandText = "INSERT INTO [" & este_cuadrante & "] (" _
                & "latitud, " _
                & "longitud, " _
                & "latitud_anterior, " _
                & "longitud_anterior, " _
                & "cuadrante," _
                & "cuadrante_x," _
                & "cuadrante_y," _
                & "indice," _
                & "pin_de_carga, " _
                & "valor_alarmas, " _
                & "valor_dobles, " _
                & "valor_fallos, " _
                & "valor_fertilizante_en_linea, " _
                & "valor_fertilizante_lateral, " _
                & "valor_semillas, " _
                & "valor_separacion_semillas, " _
                & "sembrando, " _
                & "valor_velocidad) " _
                & " VALUES (" _
                & lista_de_puntos_grandes(los_puntos_en_la_lista_grande).latitud & ", " _
                & lista_de_puntos_grandes(los_puntos_en_la_lista_grande).longitud & ", " _
                & lista_de_puntos_grandes(los_puntos_en_la_lista_grande).latitud_anterior & ", " _
                & lista_de_puntos_grandes(los_puntos_en_la_lista_grande).longitud_anterior & ", '" _
                & el_cuadrante & "', " _
                & lista_de_puntos_grandes(los_puntos_en_la_lista_grande).cuadrante_x & ", " _
                & lista_de_puntos_grandes(los_puntos_en_la_lista_grande).cuadrante_y & ", " _
                & lista_de_puntos_grandes(los_puntos_en_la_lista_grande).indice & ", " _
                & lista_de_puntos_grandes(los_puntos_en_la_lista_grande).pin_de_carga & ", " _
                & lista_de_puntos_grandes(los_puntos_en_la_lista_grande).valor_alarmas & ", " _
                & lista_de_puntos_grandes(los_puntos_en_la_lista_grande).valor_dobles & ", " _
                & lista_de_puntos_grandes(los_puntos_en_la_lista_grande).valor_fallos & ", " _
                & lista_de_puntos_grandes(los_puntos_en_la_lista_grande).valor_fertilizante_en_linea & ", " _
                & lista_de_puntos_grandes(los_puntos_en_la_lista_grande).valor_fertilizante_lateral & ", " _
                & lista_de_puntos_grandes(los_puntos_en_la_lista_grande).valor_semillas & ", " _
                & lista_de_puntos_grandes(los_puntos_en_la_lista_grande).valor_separacion_semillas & ", " _
                & lista_de_puntos_grandes(los_puntos_en_la_lista_grande).sembrando & ", " _
                & lista_de_puntos_grandes(los_puntos_en_la_lista_grande).valor_semillas & ")"

                SQLcommand.ExecuteNonQuery()
                SQLcommand.Dispose()
            Next
            lista_de_puntos_grandes.Clear()
            If SQL_almacenamiento_grande.State <> ConnectionState.Closed Then

                Do While SQL_almacenamiento_grande.State <> ConnectionState.Closed
                    Thread.Sleep(50)
                    If SQL_almacenamiento_grande.State = ConnectionState.Closed Then
                    Else
                        SQL_almacenamiento_grande.Close()
                    End If
                Loop
            End If

            'Else
            'If Invoke required
            'End If
        Catch
            If SQL_almacenamiento_grande.State <> ConnectionState.Closed Then SQL_almacenamiento_grande.Close()
        End Try
    End Sub
#End Region
#Region "Alarmas"
    Private Sub dispara_alarmas()
        'Chequea las alarmas y dispara los mensajeros (escrito y voz)
        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf dispara_alarmas))
        Else
            Dim frase_final As String = ""
            'cheque el estado de los palieres
            If alarma_giro_palier = True And frase_alarma_giro_palier <> "" Then
                'Hay algún palier con problemas
                If frase_alarma_giro_palier.Split(",").Count = 1 Then
                    frase_final = frase_final & "Problema en el palier número " & frase_alarma_giro_palier & ". "
                Else
                    Dim el_mensajero_temporal As String
                    el_mensajero_temporal = frase_alarma_giro_palier.Substring(frase_alarma_giro_palier.Length - 4, 4)
                    el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                    frase_alarma_giro_palier = frase_alarma_giro_palier.Substring(0, (frase_alarma_giro_palier.Length - 4)) & el_mensajero_temporal
                    el_mensajero_temporal = ""
                    el_mensajero_temporal = Nothing
                    frase_final = frase_final & "Problema en los palieres número " & frase_alarma_giro_palier & ". "
                End If
            Else
                'Los'si no se cortó algún eje de giro de semillas, chequea los sensores de granos
                If alarma_giro_eje_siembra = True And frase_alarma_giro_eje_siembra <> "" Then
                    'Hay algún eje de siembra con problemas
                    If frase_alarma_giro_eje_siembra.Split(",").Count = 1 Then
                        frase_final = frase_final & "Problema en el eje de siembra número " & frase_alarma_giro_eje_siembra & ". "
                    Else
                        Dim el_mensajero_temporal As String
                        el_mensajero_temporal = frase_alarma_giro_eje_siembra.Substring(frase_alarma_giro_eje_siembra.Length - 4, 4)
                        el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                        frase_alarma_giro_eje_siembra = frase_alarma_giro_eje_siembra.Substring(0, (frase_alarma_giro_eje_siembra.Length - 4)) & el_mensajero_temporal
                        el_mensajero_temporal = ""
                        el_mensajero_temporal = Nothing
                        frase_final = frase_final & "Problema en los ejes de siembra número " & frase_alarma_giro_eje_siembra & ". "
                    End If
                Else
                    'los ejes de siembra funcionan correctamente, chequea sensores de granos
                    'alarma de falla semillas por metro
                    If alarma_semillas_metro = True And frase_alarma_semillas <> "" Then
                        If frase_alarma_semillas.Split(",").Count = 1 Then
                            frase_final = frase_final & "Tubo de semillas numero " & frase_alarma_semillas & " tapado, o sensor desconectado. "
                        Else
                            Dim el_mensajero_temporal As String
                            el_mensajero_temporal = frase_alarma_semillas.Substring(frase_alarma_semillas.Length - 4, 4)
                            el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                            frase_alarma_semillas = frase_alarma_semillas.Substring(0, (frase_alarma_semillas.Length - 4)) & el_mensajero_temporal
                            el_mensajero_temporal = ""
                            el_mensajero_temporal = Nothing
                            frase_final = frase_final & "Tubos de semillas número " & frase_alarma_semillas & " tapados, o sensores desconectados. "
                        End If
                    End If

                    'Alarma de desvio de porcentajes
                    If alarma_semillas_porcentaje = True Then

                        'Desvio mas
                        If frase_alarma_semillas_porcentaje_mas <> "" Then
                            If frase_alarma_semillas_porcentaje_mas.Split(",").Count = 1 Then
                                frase_final = frase_final & "Está planteando mas semillas de las prescriptas en el tubo " & frase_alarma_semillas_porcentaje_mas & ". "
                            Else
                                Dim el_mensajero_temporal As String
                                el_mensajero_temporal = frase_alarma_semillas_porcentaje_mas.Substring(frase_alarma_semillas_porcentaje_mas.Length - 4, 4)
                                el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                                frase_alarma_semillas_porcentaje_mas = frase_alarma_semillas_porcentaje_mas.Substring(0, (frase_alarma_semillas_porcentaje_mas.Length - 4)) & el_mensajero_temporal
                                el_mensajero_temporal = ""
                                el_mensajero_temporal = Nothing
                                frase_final = frase_final & "Está planteando mas semillas de las prescriptas en los tubos " & frase_alarma_semillas_porcentaje_mas & ". "
                            End If
                        End If
                        'Desvio menos
                        If frase_alarma_semillas_porcentaje_menos <> "" Then
                            If frase_alarma_semillas_porcentaje_menos.Split(",").Count = 1 Then
                                frase_final = frase_final & "Está planteando menos semillas de las prescriptas en el tubo " & frase_alarma_semillas_porcentaje_menos & ". "
                            Else
                                Dim el_mensajero_temporal As String
                                el_mensajero_temporal = frase_alarma_semillas_porcentaje_menos.Substring(frase_alarma_semillas_porcentaje_menos.Length - 4, 4)
                                el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                                frase_alarma_semillas_porcentaje_menos = frase_alarma_semillas_porcentaje_menos.Substring(0, (frase_alarma_semillas_porcentaje_menos.Length - 4)) & el_mensajero_temporal
                                el_mensajero_temporal = ""
                                el_mensajero_temporal = Nothing
                                frase_final = frase_final & "Está planteando menos semillas de las prescriptas en los tubos " & frase_alarma_semillas_porcentaje_menos & ". "
                            End If
                        End If
                    End If
                    'dejar el aviso para cambio de color de numero a amarillo
                    If aviso_semillas_porcentaje = True Then
                    End If
                    If alarma_indice_d = True And frase_alarma_indice_d <> "" Then
                        If frase_alarma_indice_d.Split(",").Count = 1 Then
                            frase_final = frase_final & "Cantidad de semillas múltiples muy alta en el tubo número  " & frase_alarma_indice_d & ". "
                        Else
                            Dim el_mensajero_temporal As String
                            el_mensajero_temporal = frase_alarma_indice_d.Substring(frase_alarma_indice_d.Length - 4, 4)
                            el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                            frase_alarma_indice_d = frase_alarma_indice_d.Substring(0, (frase_alarma_indice_d.Length - 4)) & el_mensajero_temporal
                            el_mensajero_temporal = ""
                            el_mensajero_temporal = Nothing
                            frase_final = frase_final & "Cantidad de semillas múltiples muy alta en los tubos número  " & frase_alarma_indice_d & ". "
                        End If
                    End If
                    If alarma_indice_m = True And frase_alarma_indice_m <> "" Then
                        If frase_alarma_indice_m.Split(",").Count = 1 Then
                            frase_final = frase_final & "Cantidad de fallos muy alto en el tubo de semilla número " & frase_alarma_indice_m & ". "
                        Else
                            Dim el_mensajero_temporal As String
                            el_mensajero_temporal = frase_alarma_indice_m.Substring(frase_alarma_indice_m.Length - 4, 4)
                            el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                            frase_alarma_indice_m = frase_alarma_indice_m.Substring(0, (frase_alarma_indice_m.Length - 4)) & el_mensajero_temporal
                            el_mensajero_temporal = ""
                            el_mensajero_temporal = Nothing
                            frase_final = frase_final & "Cantidad de fallos muy alto en los tubos de semilla número " & frase_alarma_indice_m & ". "
                        End If
                    End If
                    If alarma_indice_c = True And frase_alarma_indice_c <> "" Then
                        If frase_alarma_indice_c.Split(",").Count = 1 Then
                            frase_final = frase_final & "Indice de presición muy alto en el tubo número " & frase_alarma_indice_c & ". "
                        Else
                            Dim el_mensajero_temporal As String
                            el_mensajero_temporal = frase_alarma_indice_c.Substring(frase_alarma_indice_c.Length - 4, 4)
                            el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                            frase_alarma_indice_c = frase_alarma_indice_c.Substring(0, (frase_alarma_indice_c.Length - 4)) & el_mensajero_temporal
                            el_mensajero_temporal = ""
                            el_mensajero_temporal = Nothing
                            frase_final = frase_final & "Indice de presición muy alto en los tubos número " & frase_alarma_indice_c & ". "
                        End If
                    End If
                    If alarma_indice_a = True And frase_alarma_indice_a <> "" Then
                        If frase_alarma_indice_a.Split(",").Count = 1 Then
                            frase_final = frase_final & "Calidad de alimentación baja en el tubo número " & frase_alarma_indice_a & ". "
                        Else
                            Dim el_mensajero_temporal As String
                            el_mensajero_temporal = frase_alarma_indice_a.Substring(frase_alarma_indice_a.Length - 4, 4)
                            el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                            frase_alarma_indice_a = frase_alarma_indice_a.Substring(0, (frase_alarma_indice_a.Length - 4)) & el_mensajero_temporal
                            el_mensajero_temporal = ""
                            el_mensajero_temporal = Nothing
                            frase_final = frase_final & "Calidad de alimentación baja en los tubos número " & frase_alarma_indice_a & ". "
                        End If
                    End If
                    If alarma_semillas_sucio = True And frase_alarma_semillas_sucio <> "" Then
                        If frase_alarma_semillas_sucio.Split(",").Count = 1 Then
                            frase_final = frase_final & "Se está ensuciando el sensor del tubo de semillas número " & frase_alarma_semillas_sucio & ". "
                        Else
                            Dim el_mensajero_temporal As String
                            el_mensajero_temporal = frase_alarma_semillas_sucio.Substring(frase_alarma_semillas_sucio.Length - 4, 4)
                            el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                            frase_alarma_semillas_sucio = frase_alarma_semillas_sucio.Substring(0, (frase_alarma_semillas_sucio.Length - 4)) & el_mensajero_temporal
                            el_mensajero_temporal = ""
                            el_mensajero_temporal = Nothing
                            frase_final = frase_final & "Se están ensuciando los sensores de los tubos de semillas número " & frase_alarma_semillas_sucio & ". "
                        End If
                    End If
                End If

                'Cheuqea si no falló el eje de fertilizacion en línea
                If alarma_giro_eje_fertilizacion_en_linea = True And frase_alarma_giro_eje_fertilizacion_en_linea <> "" Then
                    'fallo en el eje de fertilización en linea
                    If frase_alarma_giro_eje_fertilizacion_en_linea.Split(",").Count = 1 Then
                        frase_final = frase_final & "Problema en el eje de fertilización en línea número " & frase_alarma_giro_eje_fertilizacion_en_linea & ". "
                    Else
                        Dim el_mensajero_temporal As String
                        el_mensajero_temporal = frase_alarma_giro_eje_fertilizacion_en_linea.Substring(frase_alarma_giro_eje_fertilizacion_en_linea.Length - 4, 4)
                        el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                        frase_alarma_giro_eje_fertilizacion_en_linea = frase_alarma_giro_eje_fertilizacion_en_linea.Substring(0, (frase_alarma_giro_eje_fertilizacion_en_linea.Length - 4)) & el_mensajero_temporal
                        el_mensajero_temporal = ""
                        el_mensajero_temporal = Nothing
                        frase_final = frase_final & "Problema en los ejes de fertilización en línea número " & frase_alarma_giro_eje_fertilizacion_en_linea & ". "
                    End If
                Else
                    'No hay fallo en el eje de FeL. Chequea los sensores
                    If alarma_fertilizante_en_linea = True And frase_alarma_fertilizante_en_linea <> "" Then
                        If frase_alarma_fertilizante_en_linea.Split(",").Count = 1 Then
                            frase_final = frase_final & "Problema en el tubo de fertilización en línea número " & frase_alarma_fertilizante_en_linea & ". "
                        Else
                            Dim el_mensajero_temporal As String
                            el_mensajero_temporal = frase_alarma_fertilizante_en_linea.Substring(frase_alarma_fertilizante_en_linea.Length - 4, 4)
                            el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                            frase_alarma_fertilizante_en_linea = frase_alarma_fertilizante_en_linea.Substring(0, (frase_alarma_fertilizante_en_linea.Length - 4)) & el_mensajero_temporal
                            el_mensajero_temporal = ""
                            el_mensajero_temporal = Nothing
                            frase_final = frase_final & "Problema en los tubos de fertilización en línea número " & frase_alarma_fertilizante_en_linea & ". "
                        End If
                    End If
                End If

                If alarma_giro_eje_fertilizacion_lateral = True And frase_alarma_giro_eje_fertilizacion_lateral <> "" Then
                    If frase_alarma_giro_eje_fertilizacion_lateral.Split(",").Count = 1 Then
                        frase_final = frase_final & "Problema en el eje de fertilización lateral número " & frase_alarma_giro_eje_fertilizacion_lateral & ". "
                    Else
                        Dim el_mensajero_temporal As String
                        el_mensajero_temporal = frase_alarma_giro_eje_fertilizacion_lateral.Substring(frase_alarma_giro_eje_fertilizacion_lateral.Length - 4, 4)
                        el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                        frase_alarma_giro_eje_fertilizacion_lateral = frase_alarma_giro_eje_fertilizacion_lateral.Substring(0, (frase_alarma_giro_eje_fertilizacion_lateral.Length - 4)) & el_mensajero_temporal
                        el_mensajero_temporal = ""
                        el_mensajero_temporal = Nothing
                        frase_final = frase_final & "Problema en los ejes de fertilización lateral número " & frase_alarma_giro_eje_fertilizacion_lateral & ". "
                    End If
                Else
                    'No hay fallo en el eje de FLat. Chequea los sensores
                    If alarma_fertilizante_lateral = True And frase_alarma_fertilizante_lateral <> "" Then
                        If frase_alarma_fertilizante_lateral.Split(",").Count = 1 Then
                            frase_final = frase_final & "Problema en el tubo de fertilización lateral número " & frase_alarma_fertilizante_lateral & ". "
                        Else
                            Dim el_mensajero_temporal As String
                            el_mensajero_temporal = frase_alarma_fertilizante_lateral.Substring(frase_alarma_fertilizante_lateral.Length - 4, 4)
                            el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                            frase_alarma_fertilizante_lateral = frase_alarma_fertilizante_lateral.Substring(0, (frase_alarma_fertilizante_lateral.Length - 4)) & el_mensajero_temporal
                            el_mensajero_temporal = ""
                            el_mensajero_temporal = Nothing
                            frase_final = frase_final & "Problema en los tubos de fertilización lateral número " & frase_alarma_fertilizante_lateral & ". "
                        End If
                    End If
                End If

            End If

            If alarma_pin_de_carga = True And frase_alarma_pin_de_carga <> "" Then
                If frase_alarma_pin_de_carga.Split(",").Count = 1 Then
                    frase_final = frase_final & "Problema en el pin de carga número " & frase_alarma_pin_de_carga & ". "
                Else
                    Dim el_mensajero_temporal As String
                    el_mensajero_temporal = frase_alarma_pin_de_carga.Substring(frase_alarma_pin_de_carga.Length - 4, 4)
                    el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                    frase_alarma_pin_de_carga = frase_alarma_pin_de_carga.Substring(0, (frase_alarma_pin_de_carga.Length - 4)) & el_mensajero_temporal
                    el_mensajero_temporal = ""
                    el_mensajero_temporal = Nothing
                    frase_final = frase_final & "Problema en los pines de carga número " & frase_alarma_pin_de_carga & ". "
                End If
            End If

            'mas
            If alarma_pin_de_carga_porcentaje_1 = True Then
                If frase_alarma_pin_de_carga_porcentaje_mas <> "" Then
                    If frase_alarma_pin_de_carga_porcentaje_mas.Split(",").Count = 1 Then
                        frase_final = frase_final & "Hay demasiada carga en el pin número " & frase_alarma_pin_de_carga_porcentaje_mas & ". "
                    Else
                        Dim el_mensajero_temporal As String
                        el_mensajero_temporal = frase_alarma_pin_de_carga_porcentaje_mas.Substring(frase_alarma_pin_de_carga_porcentaje_mas.Length - 4, 4)
                        el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                        frase_alarma_pin_de_carga_porcentaje_mas = frase_alarma_pin_de_carga_porcentaje_mas.Substring(0, (frase_alarma_pin_de_carga_porcentaje_mas.Length - 4)) & el_mensajero_temporal
                        el_mensajero_temporal = ""
                        el_mensajero_temporal = Nothing
                        frase_final = frase_final & "Hay demasiada carga en los pines número " & frase_alarma_pin_de_carga_porcentaje_mas & ". "
                    End If
                End If

                'Menos
                If frase_alarma_pin_de_carga_porcentaje_menos <> "" Then
                    If frase_alarma_pin_de_carga_porcentaje_menos.Split(",").Count = 1 Then
                        frase_final = frase_final & "Hay poca carga en el pin número " & frase_alarma_pin_de_carga_porcentaje_menos & ". "
                    Else
                        Dim el_mensajero_temporal As String
                        el_mensajero_temporal = frase_alarma_pin_de_carga_porcentaje_menos.Substring(frase_alarma_pin_de_carga_porcentaje_menos.Length - 4, 4)
                        el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                        frase_alarma_pin_de_carga_porcentaje_menos = frase_alarma_pin_de_carga_porcentaje_menos.Substring(0, (frase_alarma_pin_de_carga_porcentaje_menos.Length - 4)) & el_mensajero_temporal
                        el_mensajero_temporal = ""
                        el_mensajero_temporal = Nothing
                        frase_final = frase_final & "Hay poca carga en los pines número " & frase_alarma_pin_de_carga_porcentaje_menos & ". "
                    End If
                End If
            End If

            If alarma_valor_altura_tolva_semillas = True And frase_alarma_valor_altura_tolva_semillas <> "" Then
                If frase_alarma_valor_altura_tolva_semillas.Split(",").Count = 1 Then
                    frase_final = frase_final & "Hay un problema en el sensor de altura de tolva de semillas número " & frase_alarma_valor_altura_tolva_semillas & ". "
                Else
                    Dim el_mensajero_temporal As String
                    el_mensajero_temporal = frase_alarma_valor_altura_tolva_semillas.Substring(frase_alarma_valor_altura_tolva_semillas.Length - 4, 4)
                    el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                    frase_alarma_valor_altura_tolva_semillas = frase_alarma_valor_altura_tolva_semillas.Substring(0, (frase_alarma_valor_altura_tolva_semillas.Length - 4)) & el_mensajero_temporal
                    el_mensajero_temporal = ""
                    el_mensajero_temporal = Nothing
                    frase_final = frase_final & "Hay un problema en los sensores de altura de tolva de semillas número " & frase_alarma_valor_altura_tolva_semillas & ". "
                End If
            End If

            If alarma_valor_altura_tolva_semillas_porcentaje = True And frase_alarma_valor_altura_tolva_semilla_porcentaje_menos <> "" Then
                If frase_alarma_valor_altura_tolva_semilla_porcentaje_menos.Split(",").Count = 1 Then
                    frase_final = frase_final & "Está en reserva la tolva de semillas número " & frase_alarma_valor_altura_tolva_semilla_porcentaje_menos & ". "
                Else
                    Dim el_mensajero_temporal As String
                    el_mensajero_temporal = frase_alarma_valor_altura_tolva_semilla_porcentaje_menos.Substring(frase_alarma_valor_altura_tolva_semilla_porcentaje_menos.Length - 4, 4)
                    el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                    frase_alarma_valor_altura_tolva_semilla_porcentaje_menos = frase_alarma_valor_altura_tolva_semilla_porcentaje_menos.Substring(0, (frase_alarma_valor_altura_tolva_semilla_porcentaje_menos.Length - 4)) & el_mensajero_temporal
                    el_mensajero_temporal = ""
                    el_mensajero_temporal = Nothing
                    frase_final = frase_final & "Están en reserva las tolvas de semillas número " & frase_alarma_valor_altura_tolva_semilla_porcentaje_menos & ". "
                End If
            End If

            If alarma_valor_altura_tolva_fertilizacion_en_linea = True And frase_alarma_valor_altura_tolva_fertilizacion_en_linea <> "" Then
                If frase_alarma_valor_altura_tolva_fertilizacion_en_linea.Split(",").Count = 1 Then
                    frase_final = frase_final & "Hay un error en el sensor de altura de tolva de fertilizante en línea número " & frase_alarma_valor_altura_tolva_fertilizacion_en_linea & ". "
                Else
                    Dim el_mensajero_temporal As String
                    el_mensajero_temporal = frase_alarma_valor_altura_tolva_fertilizacion_en_linea.Substring(frase_alarma_valor_altura_tolva_fertilizacion_en_linea.Length - 4, 4)
                    el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                    frase_alarma_valor_altura_tolva_fertilizacion_en_linea = frase_alarma_valor_altura_tolva_fertilizacion_en_linea.Substring(0, (frase_alarma_valor_altura_tolva_fertilizacion_en_linea.Length - 4)) & el_mensajero_temporal
                    el_mensajero_temporal = ""
                    el_mensajero_temporal = Nothing
                    frase_final = frase_final & "Hay errores en los sensores de altura de tolva de fertilizante en línea número " & frase_alarma_valor_altura_tolva_fertilizacion_en_linea & ". "
                End If
            End If

            If alarma_altura_tolva_fertilizacion_en_linea_porcentaje = True And frase_alarma_valor_altura_tolva_fertilizacion_en_linea_porcentaje_menos <> "" Then
                If frase_alarma_valor_altura_tolva_fertilizacion_en_linea_porcentaje_menos.Split(",").Count = 1 Then
                    frase_final = frase_final & "Está en reserva la tolva de fertilizante en línea número " & frase_alarma_valor_altura_tolva_fertilizacion_en_linea_porcentaje_menos & ". "
                Else
                    Dim el_mensajero_temporal As String
                    el_mensajero_temporal = frase_alarma_valor_altura_tolva_fertilizacion_en_linea_porcentaje_menos.Substring(frase_alarma_valor_altura_tolva_fertilizacion_en_linea_porcentaje_menos.Length - 4, 4)
                    el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                    frase_alarma_valor_altura_tolva_fertilizacion_en_linea_porcentaje_menos = frase_alarma_valor_altura_tolva_fertilizacion_en_linea_porcentaje_menos.Substring(0, (frase_alarma_valor_altura_tolva_fertilizacion_en_linea_porcentaje_menos.Length - 4)) & el_mensajero_temporal
                    el_mensajero_temporal = ""
                    el_mensajero_temporal = Nothing
                    frase_final = frase_final & "Estánn en reserva las tolvas de fertilizante en línea número " & frase_alarma_valor_altura_tolva_fertilizacion_en_linea_porcentaje_menos & ". "
                End If
            End If

            If alarma_valor_altura_tolva_fertilizacion_lateral = True And frase_alarma_valor_altura_tolva_fertilizacion_lateral <> "" Then
                If frase_alarma_valor_altura_tolva_fertilizacion_lateral.Split(",").Count = 1 Then
                    frase_final = frase_final & "Hay un error en el sensor de altura de tolva de fertilizante lateral número " & frase_alarma_valor_altura_tolva_fertilizacion_lateral & ". "
                Else
                    Dim el_mensajero_temporal As String
                    el_mensajero_temporal = frase_alarma_valor_altura_tolva_fertilizacion_lateral.Substring(frase_alarma_valor_altura_tolva_fertilizacion_lateral.Length - 4, 4)
                    el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                    frase_alarma_valor_altura_tolva_fertilizacion_lateral = frase_alarma_valor_altura_tolva_fertilizacion_lateral.Substring(0, (frase_alarma_valor_altura_tolva_fertilizacion_lateral.Length - 4)) & el_mensajero_temporal
                    el_mensajero_temporal = ""
                    el_mensajero_temporal = Nothing
                    frase_final = frase_final & "Hay errores en los sensores de altura de tolva de fertilizante lateral número " & frase_alarma_valor_altura_tolva_fertilizacion_en_linea & ". "
                End If
            End If

            If alarma_altura_tolva_fertilizacion_lateral_porcentaje = True And frase_alarma_valor_altura_tolva_fertilizacion_lateral_porcentaje_menos <> "" Then
                If frase_alarma_valor_altura_tolva_fertilizacion_lateral_porcentaje_menos.Split(",").Count = 1 Then
                    frase_final = frase_final & "Está en reserva la tolva de fertilizante lateral número " & frase_alarma_valor_altura_tolva_fertilizacion_lateral_porcentaje_menos & ". "
                Else
                    Dim el_mensajero_temporal As String
                    el_mensajero_temporal = frase_alarma_valor_altura_tolva_fertilizacion_lateral_porcentaje_menos.Substring(frase_alarma_valor_altura_tolva_fertilizacion_lateral_porcentaje_menos.Length - 4, 4)
                    el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                    frase_alarma_valor_altura_tolva_fertilizacion_lateral_porcentaje_menos = frase_alarma_valor_altura_tolva_fertilizacion_lateral_porcentaje_menos.Substring(0, (frase_alarma_valor_altura_tolva_fertilizacion_lateral_porcentaje_menos.Length - 4)) & el_mensajero_temporal
                    el_mensajero_temporal = ""
                    el_mensajero_temporal = Nothing
                    frase_final = frase_final & "Están en reserva las tolvas de fertilizante lateral número " & frase_alarma_valor_altura_tolva_fertilizacion_lateral_porcentaje_menos & ". "
                End If
            End If

            If alarma_valor_maximo_eje_x_acelerometro = True And frase_alarma_valor_maximo_eje_x_acelerometro <> "" Then
                If frase_alarma_valor_maximo_eje_x_acelerometro.Split(",").Count = 1 Then
                    frase_final = frase_final & "Problema en el eje x del acelerómetro del módulo número " & frase_alarma_valor_maximo_eje_x_acelerometro & ". "
                Else
                    Dim el_mensajero_temporal As String
                    el_mensajero_temporal = frase_alarma_valor_maximo_eje_x_acelerometro.Substring(frase_alarma_valor_maximo_eje_x_acelerometro.Length - 4, 4)
                    el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                    frase_alarma_valor_maximo_eje_x_acelerometro = frase_alarma_valor_maximo_eje_x_acelerometro.Substring(0, (frase_alarma_valor_maximo_eje_x_acelerometro.Length - 4)) & el_mensajero_temporal
                    el_mensajero_temporal = ""
                    el_mensajero_temporal = Nothing
                    frase_final = frase_final & "Problema en los ejes x de los acelerómetros de los módulos número " & frase_alarma_valor_maximo_eje_x_acelerometro & ". "
                End If
            End If

            If alarma_valor_promedio_eje_x_acelerometro = True And frase_alarma_valor_promedio_eje_x_acelerometro <> "" Then
                If frase_alarma_valor_promedio_eje_x_acelerometro.Split(",").Count = 1 Then
                    frase_final = frase_final & "Problema en el eje x del acelerómetro del módulo número " & frase_alarma_valor_promedio_eje_x_acelerometro & ". "
                Else
                    Dim el_mensajero_temporal As String
                    el_mensajero_temporal = frase_alarma_valor_promedio_eje_x_acelerometro.Substring(frase_alarma_valor_promedio_eje_x_acelerometro.Length - 4, 4)
                    el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                    frase_alarma_valor_promedio_eje_x_acelerometro = frase_alarma_valor_promedio_eje_x_acelerometro.Substring(0, (frase_alarma_valor_promedio_eje_x_acelerometro.Length - 4)) & el_mensajero_temporal
                    el_mensajero_temporal = ""
                    el_mensajero_temporal = Nothing
                    frase_final = frase_final & "Problema en los ejes x de los acelerómetros de los módulos número " & frase_alarma_valor_promedio_eje_x_acelerometro & ". "
                End If
            End If

            If alarma_valor_maximo_eje_y_acelerometro = True And frase_alarma_valor_maximo_eje_y_acelerometro <> "" Then
                If frase_alarma_valor_maximo_eje_y_acelerometro.Split(",").Count = 1 Then
                    frase_final = frase_final & "Problema en el eje 'Y' del acelerómetro del módulo número " & frase_alarma_valor_maximo_eje_y_acelerometro & ". "
                Else
                    Dim el_mensajero_temporal As String
                    el_mensajero_temporal = frase_alarma_valor_maximo_eje_y_acelerometro.Substring(frase_alarma_valor_maximo_eje_y_acelerometro.Length - 4, 4)
                    el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                    frase_alarma_valor_maximo_eje_y_acelerometro = frase_alarma_valor_maximo_eje_y_acelerometro.Substring(0, (frase_alarma_valor_maximo_eje_y_acelerometro.Length - 4)) & el_mensajero_temporal
                    el_mensajero_temporal = ""
                    el_mensajero_temporal = Nothing
                    frase_final = frase_final & "Problema en los ejes 'Y' de los acelerómetros de los módulos número " & frase_alarma_valor_maximo_eje_y_acelerometro & ". "
                End If
            End If

            If alarma_valor_promedio_eje_y_acelerometro And frase_alarma_valor_promedio_eje_y_acelerometro <> "" = True Then
                If frase_alarma_valor_promedio_eje_y_acelerometro.Split(",").Count = 1 Then
                    frase_final = frase_final & "Problema en el eje 'Y' del acelerómetro del módulo número " & frase_alarma_valor_promedio_eje_y_acelerometro & ". "
                Else
                    Dim el_mensajero_temporal As String
                    el_mensajero_temporal = frase_alarma_valor_promedio_eje_y_acelerometro.Substring(frase_alarma_valor_promedio_eje_y_acelerometro.Length - 4, 4)
                    el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                    frase_alarma_valor_promedio_eje_y_acelerometro = frase_alarma_valor_promedio_eje_y_acelerometro.Substring(0, (frase_alarma_valor_promedio_eje_y_acelerometro.Length - 4)) & el_mensajero_temporal
                    el_mensajero_temporal = ""
                    el_mensajero_temporal = Nothing
                    frase_final = frase_final & "Problema en los ejes 'Y' de los acelerómetros de los módulos número " & frase_alarma_valor_promedio_eje_y_acelerometro & ". "
                End If
            End If

            If alarma_valor_maximo_eje_z_acelerometro = True And frase_alarma_valor_maximo_eje_z_acelerometro <> "" Then
                If frase_alarma_valor_maximo_eje_z_acelerometro.Split(",").Count = 1 Then
                    frase_final = frase_final & "Problema en el eje z del acelerómetro del módulo número " & frase_alarma_valor_maximo_eje_z_acelerometro & ". "
                Else
                    Dim el_mensajero_temporal As String
                    el_mensajero_temporal = frase_alarma_valor_maximo_eje_z_acelerometro.Substring(frase_alarma_valor_maximo_eje_z_acelerometro.Length - 4, 4)
                    el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                    frase_alarma_valor_maximo_eje_z_acelerometro = frase_alarma_valor_maximo_eje_z_acelerometro.Substring(0, (frase_alarma_valor_maximo_eje_z_acelerometro.Length - 4)) & el_mensajero_temporal
                    el_mensajero_temporal = ""
                    el_mensajero_temporal = Nothing
                    frase_final = frase_final & "Problema en los ejes z de los acelerómetros de los módulos número " & frase_alarma_valor_maximo_eje_z_acelerometro & ". "
                End If
            End If

            If alarma_valor_promedio_eje_z_acelerometro = True And frase_alarma_valor_promedio_eje_z_acelerometro <> "" Then
                If frase_alarma_valor_promedio_eje_z_acelerometro.Split(",").Count = 1 Then
                    frase_final = frase_final & "Problema en el eje z del acelerómetro del módulo número " & frase_alarma_valor_promedio_eje_z_acelerometro & ". "
                Else
                    Dim el_mensajero_temporal As String
                    el_mensajero_temporal = frase_alarma_valor_promedio_eje_z_acelerometro.Substring(frase_alarma_valor_promedio_eje_z_acelerometro.Length - 4, 4)
                    el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                    frase_alarma_valor_promedio_eje_z_acelerometro = frase_alarma_valor_promedio_eje_z_acelerometro.Substring(0, (frase_alarma_valor_promedio_eje_z_acelerometro.Length - 4)) & el_mensajero_temporal
                    el_mensajero_temporal = ""
                    el_mensajero_temporal = Nothing
                    frase_final = frase_final & "Problema en los ejes z de los acelerómetros de los módulos número " & frase_alarma_valor_promedio_eje_z_acelerometro & ". "
                End If
            End If

            'alarma de porcentajes en los acelerometros
            If alarma_valor_maximo_eje_x_acelerometro_porcentaje_1 = True And frase_alarma_valor_maximo_eje_x_acelerometro_porcentaje_mas <> "" Then
                If frase_alarma_valor_maximo_eje_x_acelerometro_porcentaje_mas.Split(",").Count = 1 Then
                    frase_final = frase_final & "Se ha superado el máximo de vibración en el eje x del acelerómetro del módulo número " & frase_alarma_valor_maximo_eje_x_acelerometro_porcentaje_mas & ". "
                Else
                    Dim el_mensajero_temporal As String
                    el_mensajero_temporal = frase_alarma_valor_maximo_eje_x_acelerometro_porcentaje_mas.Substring(frase_alarma_valor_maximo_eje_x_acelerometro_porcentaje_mas.Length - 4, 4)
                    el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                    frase_alarma_valor_maximo_eje_x_acelerometro_porcentaje_mas = frase_alarma_valor_maximo_eje_x_acelerometro_porcentaje_mas.Substring(0, (frase_alarma_valor_maximo_eje_x_acelerometro_porcentaje_mas.Length - 4)) & el_mensajero_temporal
                    el_mensajero_temporal = ""
                    el_mensajero_temporal = Nothing
                    frase_final = frase_final & "Se ha superado el máximo de vibración en los ejes x de los acelerómetros de los módulos número " & frase_alarma_valor_maximo_eje_x_acelerometro & ". "
                End If
            End If

            If alarma_valor_promedio_eje_x_acelerometro_porcentaje_1 = True And frase_alarma_valor_promedio_eje_x_acelerometro_porcentaje_mas <> "" Then
                If frase_alarma_valor_promedio_eje_x_acelerometro_porcentaje_mas.Split(",").Count = 1 Then
                    frase_final = frase_final & "Se ha superado el promedio de vibracion en el eje x del acelerómetro del módulo número " & frase_alarma_valor_promedio_eje_x_acelerometro_porcentaje_mas & ". "
                Else
                    Dim el_mensajero_temporal As String
                    el_mensajero_temporal = frase_alarma_valor_promedio_eje_x_acelerometro_porcentaje_mas.Substring(frase_alarma_valor_promedio_eje_x_acelerometro_porcentaje_mas.Length - 4, 4)
                    el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                    frase_alarma_valor_promedio_eje_x_acelerometro_porcentaje_mas = frase_alarma_valor_promedio_eje_x_acelerometro_porcentaje_mas.Substring(0, (frase_alarma_valor_promedio_eje_x_acelerometro_porcentaje_mas.Length - 4)) & el_mensajero_temporal
                    el_mensajero_temporal = ""
                    el_mensajero_temporal = Nothing
                    frase_final = frase_final & "Se ha superado el promedio de vibracion en los ejes x de los acelerómetros de los módulos número " & frase_alarma_valor_promedio_eje_x_acelerometro_porcentaje_mas & ". "
                End If
            End If

            If alarma_valor_maximo_eje_y_acelerometro_porcentaje_1 = True And frase_alarma_valor_maximo_eje_y_acelerometro_porcentaje_mas <> "" Then
                If frase_alarma_valor_maximo_eje_y_acelerometro_porcentaje_mas.Split(",").Count = 1 Then
                    frase_final = frase_final & "Se ha superado el máximo de vibración en el eje. Y. Del acelerómetro del módulo número " & frase_alarma_valor_maximo_eje_y_acelerometro_porcentaje_mas & ". "
                Else
                    Dim el_mensajero_temporal As String
                    el_mensajero_temporal = frase_alarma_valor_maximo_eje_y_acelerometro.Substring(frase_alarma_valor_maximo_eje_y_acelerometro_porcentaje_mas.Length - 4, 4)
                    el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                    frase_alarma_valor_maximo_eje_y_acelerometro_porcentaje_mas = frase_alarma_valor_maximo_eje_y_acelerometro_porcentaje_mas.Substring(0, (frase_alarma_valor_maximo_eje_y_acelerometro_porcentaje_mas.Length - 4)) & el_mensajero_temporal
                    el_mensajero_temporal = ""
                    el_mensajero_temporal = Nothing
                    frase_final = frase_final & "Se ha superado el máximo de vibración en los ejes. Y. De los acelerómetros de los módulos número " & frase_alarma_valor_maximo_eje_y_acelerometro_porcentaje_mas & ". "
                End If
            End If

            If alarma_valor_promedio_eje_y_acelerometro_porcentaje_1 = True And frase_alarma_valor_promedio_eje_y_acelerometro_porcentaje_mas <> "" Then
                If frase_alarma_valor_promedio_eje_y_acelerometro_porcentaje_mas.Split(",").Count = 1 Then
                    frase_final = frase_final & "se ha superado el promedio de vibración en el eje. Y. Del acelerómetro del módulo número " & frase_alarma_valor_promedio_eje_y_acelerometro_porcentaje_mas & ". "
                Else
                    Dim el_mensajero_temporal As String
                    el_mensajero_temporal = frase_alarma_valor_promedio_eje_y_acelerometro_porcentaje_mas.Substring(frase_alarma_valor_promedio_eje_y_acelerometro_porcentaje_mas.Length - 4, 4)
                    el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                    frase_alarma_valor_promedio_eje_y_acelerometro_porcentaje_mas = frase_alarma_valor_promedio_eje_y_acelerometro_porcentaje_mas.Substring(0, (frase_alarma_valor_promedio_eje_y_acelerometro_porcentaje_mas.Length - 4)) & el_mensajero_temporal
                    el_mensajero_temporal = ""
                    el_mensajero_temporal = Nothing
                    frase_final = frase_final & "Se ha superado el promedio de vibración en los ejes. Y. De los acelerómetros de los módulos número " & frase_alarma_valor_promedio_eje_y_acelerometro_porcentaje_mas & ". "
                End If
            End If

            If alarma_valor_maximo_eje_z_acelerometro_porcentaje_1 = True And frase_alarma_valor_maximo_eje_z_acelerometro_porcentaje_mas <> "" Then
                If frase_alarma_valor_maximo_eje_z_acelerometro_porcentaje_mas.Split(",").Count = 1 Then
                    frase_final = frase_final & "Se ha superado el máximo de vibración en el eje z del acelerómetro del módulo número " & frase_alarma_valor_maximo_eje_z_acelerometro_porcentaje_mas & ". "
                Else
                    Dim el_mensajero_temporal As String
                    el_mensajero_temporal = frase_alarma_valor_maximo_eje_z_acelerometro_porcentaje_mas.Substring(frase_alarma_valor_maximo_eje_z_acelerometro_porcentaje_mas.Length - 4, 4)
                    el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                    frase_alarma_valor_maximo_eje_z_acelerometro_porcentaje_mas = frase_alarma_valor_maximo_eje_z_acelerometro_porcentaje_mas.Substring(0, (frase_alarma_valor_maximo_eje_z_acelerometro_porcentaje_mas.Length - 4)) & el_mensajero_temporal
                    el_mensajero_temporal = ""
                    el_mensajero_temporal = Nothing
                    frase_final = frase_final & "se ha superado el máximo de vibració en los ejes z de los acelerómetros de los módulos número " & frase_alarma_valor_maximo_eje_z_acelerometro_porcentaje_mas & ". "
                End If
            End If

            If alarma_valor_promedio_eje_z_acelerometro_porcentaje_1 = True And frase_alarma_valor_promedio_eje_z_acelerometro_porcentaje_mas <> "" Then
                If frase_alarma_valor_promedio_eje_z_acelerometro_porcentaje_mas.Split(",").Count = 1 Then
                    frase_final = frase_final & "Se ha superado el promedio de vibración en el eje z del acelerómetro del módulo número " & frase_alarma_valor_promedio_eje_z_acelerometro_porcentaje_mas & ". "
                Else
                    Dim el_mensajero_temporal As String
                    el_mensajero_temporal = frase_alarma_valor_promedio_eje_z_acelerometro_porcentaje_mas.Substring(frase_alarma_valor_promedio_eje_z_acelerometro_porcentaje_mas.Length - 4, 4)
                    el_mensajero_temporal = el_mensajero_temporal.Replace(",", " y")
                    frase_alarma_valor_promedio_eje_z_acelerometro_porcentaje_mas = frase_alarma_valor_promedio_eje_z_acelerometro_porcentaje_mas.Substring(0, (frase_alarma_valor_promedio_eje_z_acelerometro_porcentaje_mas.Length - 4)) & el_mensajero_temporal
                    el_mensajero_temporal = ""
                    el_mensajero_temporal = Nothing
                    frase_final = frase_final & "Se ha superado el promedio de vibración en los ejes z de los acelerómetros de los módulos número " & frase_alarma_valor_promedio_eje_z_acelerometro_porcentaje_mas & ". "
                End If
            End If
            'hasta aca las alarmas de los porcentajes de acelerometros




            If Not frase_final = "" Then
                'actualiza la pantalla
                If alarma_voz = True Then
                    'si está habilitada la alarma de texto y voz 
                    el_mensajero("Atención, " & frase_final, True)
                Else
                    'si está habilitada la alarma de texto
                    el_mensajero(frase_final, False)
                End If
            End If
        End If

    End Sub
#End Region
#Region "subrutina de mensajero"
    Public Sub el_mensajero(ByVal mens As String, ByVal alarma As Boolean)

        If Mensajero.Enabled = True Then
            If el_mensaje1 <> "" Then
                el_mensaje = el_mensaje1
                el_mensaje1 = mens
            Else
                el_mensaje1 = mens
            End If
            mostrar_mensaje = True
            Mensajero.Enabled = False
            Mensajero.Enabled = True
        Else
            el_mensaje = mens
            mostrar_mensaje = True
            Mensajero.Enabled = True
        End If
        If alarma = True Then
            'My.Computer.Audio.Play(cadena & "\alerta.wav")
            'Else
            'My.Computer.Audio.Play(cadena & "\aviso.wav")
            engSS.SelectVoice("Ximena")
            engSS.Rate = -1
            engSS.Volume = 100

            engSS.SpeakAsync(mens)
        End If


    End Sub
#End Region

#Region "Variables de Alarma"
    'Variables de tiempo de delay de alarma
    Dim alarma_semilla_tiempo_delay As Byte
    Dim alarma_fertilizante_en_linea_tiempo_delay As Byte
    Dim alarma_fertilizante_lateral_tiempo_delay As Byte

    'Variable de tiempo de delay de alarma giro de ejes
    Dim alarma_giro_eje_semilla_tiempo_delay As Byte
    Dim alarma_giro_eje_fertilizante_en_linea_tiempo_delay As Byte
    Dim alarma_giro_eje_fertilizante_lateral_tiempo_delay As Byte

    'Variables de alarma tiempo de delay de tolva
    Dim alarma_nivel_de_tolva_semilla_tiempo_delay As Byte
    Dim alarma_nivel_de_tolva_fertilizante_en_linea_tiempo_delay As Byte
    Dim alarma_nivel_de_tolva_fertilizante_lateral_tiempo_delay As Byte

    'Variables de coeficientes
    'coeficientes de cantidades
    Dim coef_semillas As Double
    Dim coef_fertilizante_en_linea As Double
    Dim coef_fertilizante_lateral As Double

    'coeficientes de alarmas
    Dim coef_alarma_semillas As Double
    Dim coef_alarma_fertilizante_en_linea As Double
    Dim coef_alarma_fertilizante_lateral As Double

    'Variables de cantidad total en el lote
    Dim semilla_surco_cantidad_lote As Integer
    'Variable indicativa de la cantidad de fertilizante en linea en el surco del indice
    Dim fertilizante_en_linea_surco_cantidad_lote As Integer
    'Variable indicativa de la cantidad de fertilizante fuera de linea en el surco del indice
    Dim fertilizante_lateral_surco_cantidad_lote As Integer

    'Variables a mostrar en los displays generales
    Dim velocidad As Double
    Dim hora As Date
    Dim hectareas_totales As Double
    Dim hectareas_parciales As Double
    Dim hectareas_restantes As Double
    Dim horas_totales As Double
    Dim horas_parciales As Double
    Dim horas_restantes As Double
    Dim semillas_por_metro_promedio As Single
    Dim semillas_espaciado_promedio As Single
    Dim semillas_kg_por_hectarea_promedio As Double
    Dim fertilizante_en_linea_kg_por_hectarea_promedio As Double
    Dim fertilizante_lateral_kg_por_hectarea_promedio As Double
    Dim km_recorridos As Double
    Dim la_imagen As System.Drawing.Image

    'Variables de visualización
    Dim ver_brujula_e_indicadores As Boolean
    Dim ver_niveles_de_tolvas As Boolean
    Dim ver_giro_de_ejes As Boolean
    Dim ver_datos As Boolean
    Dim ver_trabajo As Boolean
    Dim ver_siembra As Boolean
    Dim ver_indicadores_lineas As Byte = 2
    Dim avatar As Byte
    Dim detalle_surcos As Boolean

#End Region
    'Speech machine & speech recognition
    Private WithEvents engSR As New System.Speech.Recognition.SpeechRecognitionEngine()
    'Private WithEvents engSR As New System.Speech.Recognition.SpeechRecognizer
    Private WithEvents engSS As New System.Speech.Synthesis.SpeechSynthesizer()

    Dim el_mensaje As String
    Dim el_mensaje1 As String

    Public Structure Puntos
        Public cuadrante As String
        Public cuadrante_x As Integer
        Public cuadrante_y As Integer
        Public indice As Long
        Public latitud As Double
        Public longitud As Double
        Public latitud_anterior As Double
        Public longitud_anterior As Double
        Public valor_semillas As Double
        Public valor_fertilizante_en_linea As Integer
        Public valor_fertilizante_lateral As Integer
        Public valor_velocidad As Double
        Public valor_dobles As Double
        Public valor_fallos As Double
        Public valor_alarmas As Integer
        Public pin_de_carga As Double
        Public valor_separacion_semillas As Double
        Public sembrando As Integer
    End Structure

    Public Structure PuntoGrafico
        Public x As Integer
        Public y As Integer
        Public x_ant As Integer
        Public y_ant As Integer
        Public color As Pen
    End Structure
End Class
