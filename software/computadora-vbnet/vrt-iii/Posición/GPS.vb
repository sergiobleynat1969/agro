Imports System.Threading
Imports System.Timers

Public Class GPS
    Implements IDisposable
    'Declaración de la API para liberar memoria
    Private Declare Auto Function SetProcessWorkingSetSize Lib "kernel32.dll" (ByVal procHandle As IntPtr, ByVal min As Int32, ByVal max As Int32) As Boolean

    Private sentencia_gps As String
    Private latitud_gps As Double
    Private longitud_gps As Double
    Private curso_gps As Double
    Private velocidad_gps_kmh As Double
    Private velocidad_gps_ms As Double
    Private SNR_gps As Double
    Private coordenadas_gps As coord
    Private Age As DateTime
    Private aTimer As System.Timers.Timer
    Private es_valida As Boolean
    Private anterior As String
    Private flag_gps As Boolean
    Private es_de_prueba As String
    Private es_sentencia_decodificada As String
    Private contador As Integer
    Private HDOP_I As Double
    Private PDOP_I As Double
    Private VDOP_I As Double
    Private sat_inView As Byte
    Private esta_desconectado As Boolean
    Public Event sentencia_gps_recibida()
    Public Event desconectado()


    Public Sub New()


        'Thread_de_decodificacion = Nothing

        ' Create a timer with a two second interval.
        aTimer = New System.Timers.Timer(2000)
        ' Hook up the Elapsed event for the timer.  
        AddHandler aTimer.Elapsed, AddressOf OnTimedEvent
        aTimer.Enabled = True

    End Sub

    ' The event handler for the Timer.Elapsed event.  
    Private Sub OnTimedEvent(source As Object, e As ElapsedEventArgs)
        If Age <> #12:00:00 AM# Then
            If (Now - Age).TotalSeconds > 2 Then
                coordenadas_gps.latitud = 0
                coordenadas_gps.longitud = 0
                velocidad_gps_kmh = 0
                velocidad_gps_ms = 0
                curso_gps = 0
                es_valida = False
                RaiseEvent desconectado()
                esta_desconectado = True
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


    Public Property sentencia() As String

        Get
            Return sentencia_gps
        End Get

        Set(ByVal valor_sentencia As String)
            sentencia_gps = valor_sentencia
            esta_desconectado = False
            Dim desde As Date = Now
            Age = Now
            decodificar()
        End Set

    End Property

    'estructura coordenadas
    Public ReadOnly Property coordenadas() As coord

        Get
            Return coordenadas_gps
        End Get

    End Property
    'latitud
    Public ReadOnly Property latitud() As Double

        Get
            Return latitud_gps
        End Get

    End Property
    'longitud
    Public ReadOnly Property longitud() As Double

        Get
            Return longitud_gps
        End Get

    End Property
    'curso
    Public ReadOnly Property curso() As Double

        Get
            Return curso_gps
        End Get

    End Property
    'velocidad en km/h
    Public ReadOnly Property velocidad_Kmh() As Double

        Get
            Return velocidad_gps_kmh
        End Get

    End Property
    'velocidad en m/s
    Public ReadOnly Property velocidad_ms() As Double

        Get
            Return velocidad_gps_ms
        End Get

    End Property

    'validez
    Public ReadOnly Property validez() As Boolean

        Get
            Return es_valida
        End Get

    End Property

    'es de prueba
    Public ReadOnly Property de_prueba() As String

        Get
            Return es_de_prueba
        End Get

    End Property

    'sentencia decodificada
    Public ReadOnly Property sentencia_decodificada() As String

        Get
            Return es_sentencia_decodificada
        End Get

    End Property

    'HDOP
    Public ReadOnly Property HDOP() As Double

        Get
            Return HDOP_I
        End Get

    End Property

    'PDOP
    Public ReadOnly Property PDOP() As Double

        Get
            Return PDOP_I
        End Get

    End Property

    'VDOP
    Public ReadOnly Property VDOP() As Double

        Get
            Return VDOP_I
        End Get

    End Property

    'Satelites Visibles
    Public ReadOnly Property Satelites_visibles As Double

        Get
            Return sat_inView
        End Get

    End Property
    'estado de la conexion
    Public ReadOnly Property desconexion() As Boolean

        Get
            Return esta_desconectado
        End Get

    End Property
    'rutina de decodificación de sentencias
    Private Sub decodificar()
        '        Do
        Try

            'le da valor al instante en el que se recibe la sentencia
            'If (Now - Age).TotalMilliseconds > 2000 Then
            'aTimer.Start()
            'End If
            If sentencia_gps <> "" And flag_gps = False Then
                

                flag_gps = True
                anterior = sentencia_gps

                'Interprets a "Fixed Satellites and DOP" NMEA sentence
                If anterior.Substring(3, 3) = "GSV" Then
                    Dim validez As String = ""
                    Try
                        validez = GetChecksum(anterior)
                    Catch
                    End Try
                    If anterior.Substring((anterior.Length - 3), 2) = validez Then
                        validez = Nothing
                        Dim array() As String
                        array = anterior.Split(",")
                        Try
                            If array(3) <> "" Then
                                sat_inView = 0
                                sat_inView = CDbl(array(3).Substring(0, 2))
                            End If

                        Catch
                        End Try
                        array = Nothing
                        Try
                            ClearMemory()
                        Catch
                        End Try
                    End If
                End If


                'corrobora que el checksum esté correcto

                'separa los valores
                If anterior.Substring(3, 3) = "RMC" Then
                    es_valida = True
                    es_de_prueba = ""

                    Dim validez As String = ""
                    Try
                        validez = GetChecksum(anterior)
                    Catch
                    End Try
                    If anterior.Substring((anterior.Length - 3), 2) = validez Then
                        validez = Nothing
                        'Acá empieza a decodificar

                        '$GPRMC
                        Dim array() As String
                        array = anterior.Split(",")
                        'Controla que sea una sentencia $GPRMC
                        Try
                            Dim temp As String
                            'Controla que la sentencia sea valida
                            If array(2) = "V" Then
                                es_valida = False
                            End If
                            'extrae la velocidad en m/s
                            velocidad_gps_kmh = 0
                            velocidad_gps_ms = 0
                            If array(7) <> "" Then
                                If IsNumeric(array(7)) Then
                                    velocidad_gps_kmh = CDbl(array(7)) * 0.51444444444 * 3.6
                                    velocidad_gps_ms = CDbl(array(7)) * 0.51444444444
                                End If
                            End If
                            'Extrae y calcula latitud
                            temp = 0
                            temp = CDbl(array(3).Substring(0, 2)) + (CDbl(array(3).Substring(2, (array(3).Length - 2))) / 60)
                            If array(4) = "S" Then temp = temp * -1
                            latitud_gps = 0
                            latitud_gps = temp
                            'Extrae y calcula longitud
                            temp = 0
                            temp = CDbl(array(5).Substring(0, 3)) + (CDbl(array(5).Substring(3, (array(5).Length - 3))) / 60)
                            If array(6) = "W" Then temp = temp * -1
                            longitud_gps = 0
                            longitud_gps = temp
                            'Extrae el curso
                            curso_gps = 0
                            If array(8) <> "" Then curso_gps = CDbl(array(8))
                            temp = Nothing
                            If latitud_gps <> 0 And longitud_gps <> 0 Then
                                coordenadas_gps.latitud = latitud_gps
                                coordenadas_gps.longitud = longitud_gps
                            Else
                                es_valida = False
                            End If
                        Catch ex As Exception
                            Dim algo As String = ex.Message
                            algo = Nothing
                        End Try
                        array = Nothing
                        Try
                            contador = contador + 1
                            es_de_prueba = contador
                            es_sentencia_decodificada = anterior
                            RaiseEvent sentencia_gps_recibida()
                        Catch
                        End Try
                    End If
                End If



                If anterior.Substring(3, 3) = "GSA" Then
                    Dim validez2 As String = ""
                    Try
                        validez2 = GetChecksum(anterior)
                    Catch
                    End Try
                    If anterior.Substring((anterior.Length - 3), 2) = validez2 Then
                        validez2 = Nothing
                        'Acá empieza a decodificar

                        '$GPGSA
                        Dim array() As String

                        array = anterior.Split(",")
                        Try
                            'Controla que la sentencia sea valida
                            ' Update the DOP values
                            If array(15) <> "" Then
                                'PDOP
                                PDOP_I = CDbl(array(15))
                            End If
                            If array(16) <> "" Then
                                'HDOP
                                HDOP_I = CDbl(array(16))
                            End If
                            If array(17) <> "" Then
                                'VDOP
                                VDOP_I = CDbl(array(17))
                            End If

                            If array(19) = "" Then Exit Sub
                            SNR_gps = 0
                            SNR_gps = CDbl(array(19).Substring(0, 2))
                        Catch
                        End Try
                        array = Nothing
                    End If
                    Try
                        ClearMemory()
                    Catch
                    End Try
                End If



            End If

        Catch ex As Exception
            Dim wefwef As Integer = 10
            wefwef = Nothing
        End Try
        flag_gps = False
        'Loop
    End Sub
    'corrobora el checksum de la sentencia
    Private Function GetChecksum(ByVal sentence As String) As String
        ' Loop through all chars to get a checksum

        Dim Character As Char
        Dim Checksum As Integer
        For Each Character In sentence
            Select Case Character
                Case "$"c
                    ' Ignore the dollar sign
                Case "*"c
                    ' Stop processing before the asterisk
                    Exit For
                Case Else
                    ' Is this the first value for the checksum?
                    If Checksum = 0 Then
                        ' Yes. Set the checksum to the value
                        Checksum = Convert.ToByte(Character)
                    Else
                        ' No. XOR the checksum with this character's value
                        Checksum = Checksum Xor Convert.ToByte(Character)
                    End If
            End Select
        Next

        ' Return the checksum formatted as a two-character hexadecimal
        Return Checksum.ToString("X2")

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
    'estructura coordenadas
    Public Structure coord
        Public latitud As Double
        Public longitud As Double
    End Structure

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
