
Imports System
Imports System.Drawing.Imaging
Imports QuickFont
Imports OpenTK.Graphics.OpenGL
Imports OpenTK


Public Class OGL

#Region "Variables Globales  "
    Private Declare Auto Function SetProcessWorkingSetSize Lib "kernel32.dll" (ByVal procHandle As IntPtr, ByVal min As Int32, ByVal max As Int32) As Boolean
    Public frase_anterior As String
    Public cuentapasadas As Byte
    Private renglon(9) As String

    Dim lookat As OpenTK.Matrix4

    'variable clase para marcar mapa
    Public utiles As New Utilidades
    Public azimut As Double = 20.0R
    Private azimut_rad As Double

    Public contador_desactivar As Byte

    Public x_gps As Double
    Public y_gps As Double
    Public grados As Double

    Public indicadores() As Double = New Double(728) {}
    Private leds() As Integer = New Integer(248) {}
    Private color_leds() As System.Drawing.Color = New Color(3) {}
    Private cx As Double
    Private cy As Double
    Private cz As Double

    Private widthview As Double
    Private heightview As Double
    Public mpath As New PathCreated
    Public msuelo As New Suelo()
    Private mvehicle As New Vehicle

    Private numlinea As Integer = 0
    
    'angulo de pespectiva
    Public pers As Double = 55.0F
    Public pointOfViewx As Single = 0.0F
    Public pointOfViewy As Single = 0.0F
    Public pointOfViewz As Single = 0.0F

    Public rotRadFixed As Double
    Private rot_rad As Double


    Public flagInicializacion As Boolean = False

    Dim pos As New OpenTK.Vector2

    Dim el_inicio_x_indicador As Double
    Dim el_inicio_y_indicador As Double
    Dim espacio As Double


    Public alarma_on As Boolean = True
    Public alarma_off As Boolean
    Public tao As Byte
    Public taoff As Byte

#End Region
#Region "inicializaciones  "
    Public Sub Inicializaciones()
        If flagInicializacion = False Then


            Dim inicio_x As Integer = 2, inicio_y As Integer = 1, alto_led As Integer, ancho_led As Integer
            alto_led = CInt(30 * Principal.ScaleFactorY)
            ancho_led = CInt(41 * Principal.ScaleFactorX)
            'construye los leds
            For los_leds As Integer = 8 To 248 Step 8
                If los_leds / 8 = 16 Then
                    ancho_led = CInt(42 * Principal.ScaleFactorX)
                Else
                    ancho_led = CInt(41 * Principal.ScaleFactorX)
                End If
                leds(los_leds - 7) = inicio_x
                leds(los_leds - 6) = inicio_y + alto_led
                leds(los_leds - 5) = inicio_x + ancho_led
                leds(los_leds - 4) = inicio_y + alto_led
                leds(los_leds - 3) = inicio_x + ancho_led
                leds(los_leds - 2) = inicio_y
                leds(los_leds - 1) = inicio_x
                leds(los_leds) = inicio_y

                inicio_x = inicio_x + CInt(44 * Principal.ScaleFactorX)

            Next

            color_leds(1) = Color.Red
            color_leds(2) = Color.Yellow
            color_leds(3) = Color.Green


            GL.ClearColor(Color.White)
            widthview = 1
            heightview = 1
            'se pondra la inicializacion del imagenes para poder mostrar
            GL.ShadeModel(ShadingModel.Smooth)
            GL.ClearColor(Color.White)
            GL.ClearDepth(1.0)
            GL.Enable(EnableCap.Texture2D)
            GL.Enable(EnableCap.DepthTest)
            GL.Enable(EnableCap.CullFace)
            GL.CullFace(CullFaceMode.Back)

            GL.DepthFunc(DepthFunction.Lequal)
            GL.Hint(HintTarget.PerspectiveCorrectionHint, HintMode.Nicest)
            GL.BlendFunc(BlendingFactorSrc.SrcAlpha, BlendingFactorDest.One)
            GL.Enable(EnableCap.Blend)
            flagInicializacion = True

        End If

        dibujar_indicadores()

    End Sub
#End Region



#Region "camara"

    Public Sub cameraWord()
        GL.MatrixMode(MatrixMode.Projection)
        GL.LoadIdentity()
        Dim perspective As OpenTK.Matrix4 = OpenTK.Matrix4.CreatePerspectiveFieldOfView(((pers * System.Math.PI) / 180), 1.0F * Principal.GlControl1.AspectRatio, 0.1F, 1000.0F)
        GL.MultMatrix(perspective)

        GL.MatrixMode(MatrixMode.Modelview)
        If azimut <> 90 Then
            azimut_rad = (3.1415926535897931R * azimut / 180.0R)
        Else
            azimut_rad = 1.57079632679
        End If

        pointOfViewx = (x_gps)
        pointOfViewy = (y_gps)
        pointOfViewz = 0.0F

        rotRadFixed = (3.1415926535897931R * grados / 180.0R)

        cx = (20.0R * Math.Cos(azimut_rad) * Math.Sin(rotRadFixed) + pointOfViewx)
        cy = (-20.0R * Math.Cos(azimut_rad) * Math.Cos(rotRadFixed) + pointOfViewy)
        cz = (20.0R * Math.Sin(azimut_rad))
        lookat = OpenTK.Matrix4.LookAt(cx, cy, cz, pointOfViewx, pointOfViewy, pointOfViewz, 0.0F, 0.0F, 1.0F)
        GL.MatrixMode(MatrixMode.Modelview)
        GL.LoadMatrix(lookat)



    End Sub

    

#End Region
#Region "render"

    Public Sub BucleOpenGl()
        Render()
    End Sub

    Private Sub Render()
        Try
            If Principal.el_modelo_cinematico = 0 Then
                'x_gps = Principal.xgps
                'y_gps = Principal.ygps
                'grados = Principal.rot
                x_gps = Principal.xgps_cinematico
                y_gps = Principal.ygps_cinematico
                grados = Principal.rot_cinematico
            Else
                x_gps = Principal.xgps_cinematico
                y_gps = Principal.ygps_cinematico
                grados = Principal.rot_cinematico
            End If
            GL.Clear(ClearBufferMask.ColorBufferBit Or ClearBufferMask.DepthBufferBit)

            GL.LoadIdentity()

            GL.Disable(EnableCap.Texture2D)

            cameraWord()

            msuelo.posicion(x_gps, y_gps, cx, cy, cz)

            draw_skybox()

            msuelo.draw()

            mpath.drawcomplete()

            If Principal.lineas_de_guia = True Then
                dibuja_lineas_guia()
            End If

            If Principal.contador_tiempoA = True Then
                dibuja_lineas_guia_temporales()
            End If

            GL.Translate(x_gps, y_gps, 0.0F)

            GL.Rotate(grados, 0.0F, 0.0F, 1.0F)

            mvehicle.draw()

            dibujar_pantalla()

            Principal.GlControl1.SwapBuffers()

        Catch ex As Exception

        End Try
        Try
            ClearMemory()
        Catch
        End Try
    End Sub

#End Region
   

    Public Function loadTexture_icono(filename As String) As Integer

        If [String].IsNullOrEmpty(filename) Then
            Throw New ArgumentException("Error cargando el icono")
        End If

        Dim icono As Integer = GL.GenTexture()
        GL.BindTexture(TextureTarget.Texture2D, icono)

        'LOAD FILE
        Dim image As Bitmap
        Try
            image = New Bitmap(filename)
        Catch ex As Exception
            Console.WriteLine("Error cargando archivo del icono" & ex.Message)
            Return -1
        End Try



        Dim imageData As BitmapData = image.LockBits(New Rectangle(0, 0, image.Width, image.Height), ImageLockMode.[ReadOnly], System.Drawing.Imaging.PixelFormat.Format32bppArgb)
        GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba, imageData.Width, imageData.Height, 0, _
         OpenTK.Graphics.OpenGL.PixelFormat.Bgra, PixelType.UnsignedByte, imageData.Scan0)
        image.UnlockBits(imageData)

        'TEXTURE PROPERTY

        'esta es la linea que me tiñe toda la imagen
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, CInt(TextureMinFilter.Linear))
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, CInt(TextureMagFilter.Linear))

        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, Convert.ToInt32(TextureWrapMode.ClampToEdge))
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, Convert.ToInt32(TextureWrapMode.ClampToEdge))
        Return icono
    End Function

    Public Function loadColor(filename As String) As Integer

        If [String].IsNullOrEmpty(filename) Then
            Throw New ArgumentException("Error cargando el color")
        End If

        Dim id As Integer = GL.GenTexture()
        GL.BindTexture(TextureTarget.Texture2D, id)

        'LOAD FILE
        Dim image As Bitmap
        Try
            image = New Bitmap(filename)
        Catch
            Console.WriteLine("Error cargando archivo del color " & filename)
            Return -1
        End Try



        Dim imageData As BitmapData = image.LockBits(New Rectangle(0, 0, image.Width, image.Height), ImageLockMode.[ReadOnly], System.Drawing.Imaging.PixelFormat.Format32bppRgb)
        GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgb, imageData.Width, imageData.Height, 0, _
         OpenTK.Graphics.OpenGL.PixelFormat.Bgra, PixelType.UnsignedByte, imageData.Scan0)
        image.UnlockBits(imageData)

        'TEXTURE PROPERTY

        'esta es la linea que me tiñe toda la imagen
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, CInt(TextureMinFilter.Linear))
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, CInt(TextureMagFilter.Linear))

        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, Convert.ToInt32(TextureWrapMode.Repeat))
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, Convert.ToInt32(TextureWrapMode.Repeat))
        Return id
    End Function


    Public Function loadTexture(filename As String) As Integer

        If [String].IsNullOrEmpty(filename) Then
            Throw New ArgumentException("Error cargando el suelo")
        End If

        Dim id As Integer = GL.GenTexture()
        GL.BindTexture(TextureTarget.Texture2D, id)

        'LOAD FILE
        Dim image As Bitmap
        Try
            image = New Bitmap(filename)
        Catch
            Console.WriteLine("Error cargando archivo del suelo")
            Return -1
        End Try



        Dim imageData As BitmapData = image.LockBits(New Rectangle(0, 0, image.Width, image.Height), ImageLockMode.[ReadOnly], System.Drawing.Imaging.PixelFormat.Format32bppRgb)
        GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgb, imageData.Width, imageData.Height, 0, _
         OpenTK.Graphics.OpenGL.PixelFormat.Bgra, PixelType.UnsignedByte, imageData.Scan0)
        image.UnlockBits(imageData)

        'TEXTURE PROPERTY

        'esta es la linea que me tiñe toda la imagen
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, CInt(TextureMinFilter.Linear))
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, CInt(TextureMagFilter.Linear))

        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, Convert.ToInt32(TextureWrapMode.Repeat))
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, Convert.ToInt32(TextureWrapMode.Repeat))
        Return id
    End Function

    Public Function loadTexture_skybox(filename As String) As Integer

        If [String].IsNullOrEmpty(filename) Then
            Throw New ArgumentException("Error al cargar el cielo")
        End If

        Dim id As Integer = GL.GenTexture()
        GL.BindTexture(TextureTarget.Texture2D, id)

        'LOAD FILE
        Dim image As Bitmap
        Try
            image = New Bitmap(filename)
        Catch
            Console.WriteLine("Error cargando archivo del cielo")
            Return -1
        End Try



        Dim imageData As BitmapData = image.LockBits(New Rectangle(0, 0, image.Width, image.Height), ImageLockMode.[ReadOnly], System.Drawing.Imaging.PixelFormat.Format32bppRgb)
        GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgb, imageData.Width, imageData.Height, 0, _
         OpenTK.Graphics.OpenGL.PixelFormat.Bgra, PixelType.UnsignedByte, imageData.Scan0)
        image.UnlockBits(imageData)

        'TEXTURE PROPERTY

        'esta es la linea que me tiñe toda la imagen
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, CInt(TextureMinFilter.Linear))
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, CInt(TextureMagFilter.Linear))

        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, Convert.ToInt32(TextureWrapMode.Clamp))
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, Convert.ToInt32(TextureWrapMode.Clamp))
        'GL.TexParameter(TextureTarget.TextureCubeMap, TextureParameterName.TextureWrapR, Convert.ToInt32(TextureWrapMode.Clamp))
        Return id
    End Function
    Public Sub dibujar_indicadores()
        Try
            espacio = ((1346 * Principal.ScaleFactorX) - (Principal.sembradora.cantidad_cuerpos * (20 * Principal.ScaleFactorX))) / (Principal.sembradora.cantidad_cuerpos + 1)
            Dim diferencia As New Double
            diferencia = ((espacio - Int(espacio)) * (Principal.sembradora.cantidad_cuerpos + 1) / 2)
            el_inicio_x_indicador = Principal.inicio_x_indicador + Int(espacio) + diferencia
            el_inicio_y_indicador = 665
            Dim lacantidad As New Boolean
            lacantidad = Principal.sembradora.una_hilera
            For los_indicadores As Integer = 8 To (8 * Principal.sembradora.cantidad_cuerpos) Step 8
                If Principal.sembradora.una_hilera = False Then
                    If Principal.sembradora.pares_hilera_uno = False Then
                        If (los_indicadores / 8) Mod 2 = 0 Then
                            el_inicio_y_indicador = CInt(627 * Principal.ScaleFactorY)
                        Else
                            el_inicio_y_indicador = CInt(693 * Principal.ScaleFactorY)
                        End If
                    Else
                        If (los_indicadores / 8) Mod 2 = 0 Then
                            el_inicio_y_indicador = CInt(693 * Principal.ScaleFactorY)
                        Else
                            el_inicio_y_indicador = CInt(627 * Principal.ScaleFactorY)
                        End If
                    End If
                    Principal.alto_indicador = CInt(60 * Principal.ScaleFactorY)
                Else
                    el_inicio_y_indicador = CInt(637 * Principal.ScaleFactorY)
                    Principal.alto_indicador = CInt(110 * Principal.ScaleFactorY)
                End If
                indicadores(los_indicadores - 7) = el_inicio_x_indicador
                indicadores(los_indicadores - 6) = el_inicio_y_indicador + Principal.alto_indicador
                indicadores(los_indicadores - 5) = el_inicio_x_indicador + Principal.ancho_indicador
                indicadores(los_indicadores - 4) = el_inicio_y_indicador + Principal.alto_indicador
                indicadores(los_indicadores - 3) = el_inicio_x_indicador + Principal.ancho_indicador
                indicadores(los_indicadores - 2) = el_inicio_y_indicador
                indicadores(los_indicadores - 1) = el_inicio_x_indicador
                indicadores(los_indicadores) = el_inicio_y_indicador
                el_inicio_x_indicador = el_inicio_x_indicador + CInt(20 * Principal.ScaleFactorX) + Int(espacio)
            Next

            diferencia = Nothing
            lacantidad = Nothing
        Catch ex As Exception
            Dim sdfsdf As String = 1
            sdfsdf = Nothing
        End Try
        GL.Flush()
        Try
            ClearMemory()
        Catch
        End Try
    End Sub
    Public Sub dibujar_pantalla()
        '

        Try




            'tiempos de mostrar y ocultar alarmas
            If alarma_on = True Then
                tao = tao + 1
                If tao >= 35 Then
                    alarma_off = True
                    alarma_on = False
                    tao = 0
                    Principal.sembradora.dispara_alarmas_condicionado = False
                End If
            End If

            If alarma_off = True Then
                taoff = taoff + 1
                If taoff >= 75 Then
                    alarma_on = True
                    alarma_off = False
                    taoff = 0
                    Principal.sembradora.dispara_alarmas_condicionado = True
                    Principal.sembradora.beeper_encendido = True
                End If
            End If
            'hasta aca los tiempos de mostrar y ocultar las alarmas

            'Mostrar y ocultar las letras A y B si es pertinente
            If Principal.contador_tiempoA = True And Principal.contador_tiempoB = True Then
                contador_desactivar = contador_desactivar + 1
                If contador_desactivar >= 20 Then

                    contador_desactivar = 0
                    Principal.contador_tiempoA = False
                    Principal.contador_tiempoB = False
                    Principal.metros_recorridos = 0
                    Dim li_temp As New Banderillero.linea
                    li_temp.xleft_a = 0
                    li_temp.xleft_b = 0
                    li_temp.xright_a = 0
                    li_temp.xright_b = 0
                    li_temp.yleft_a = 0
                    li_temp.yleft_b = 0
                    li_temp.yright_a = 0
                    li_temp.yright_b = 0

                    Principal.band.linea_A_B_temporal = li_temp
                    li_temp = Nothing
                    'Principal.band.lacurva_A_B_Temporal.Clear()
                End If
            End If
            'Hasta aca mostrar y ocultar las letras A y B

            GL.MatrixMode(MatrixMode.Projection)
            GL.LoadIdentity()
            GL.Ortho(0, Principal.GlControl1.Width, Principal.GlControl1.Height, 0, 0.0, 4.0)
            GL.MatrixMode(MatrixMode.Modelview)
            GL.LoadIdentity()

            GL.Begin(BeginMode.Quads)

            If Principal.lineas_de_guia = True Then
                If Principal.band.indi < 16 And Principal.band.indi > 0 Then
                    'For los_leds As Integer = (8 * principal.band.indi) To 248 Step 8

                    For los_leds As Integer = (8 * Principal.band.indi) To 120 Step 8
                        'controla que leds enciende
                        '
                        If (los_leds / 8) <= 10 Or (los_leds / 8) >= 22 Then
                            GL.Color3(color_leds(1))
                        Else
                            If (((los_leds / 8) > 10 And (los_leds / 8) < 16) Or ((los_leds / 8) > 16 And (los_leds / 8) < 22)) Then
                                GL.Color3(color_leds(2))
                            Else

                                If (los_leds / 8) = 16 Then
                                    GL.Color3(color_leds(3))
                                End If
                            End If
                        End If

                        GL.Vertex2(leds(los_leds - 7), leds(los_leds - 6))
                        GL.Vertex2(leds(los_leds - 5), leds(los_leds - 4))
                        GL.Vertex2(leds(los_leds - 3), leds(los_leds - 2))
                        GL.Vertex2(leds(los_leds - 1), leds(los_leds - 0))
                        'Hasta acá que leds encienden

                    Next
                End If

                'Led central (color verde)
                GL.Color3(Color.GreenYellow)
                GL.Vertex2(leds(121), leds(122))
                GL.Vertex2(leds(123), leds(124))
                GL.Vertex2(leds(125), leds(126))
                GL.Vertex2(leds(127), leds(128))


                If Principal.band.indi >= 16 Then

                    For los_leds1 As Integer = 136 To 136 + (8 * (30 - Principal.band.indi)) Step 8
                        'controla que leds enciende

                        If (los_leds1 / 8) <= 10 Or (los_leds1 / 8) >= 22 Then

                            GL.Color3(color_leds(1))
                        Else
                            If (((los_leds1 / 8) > 10 And (los_leds1 / 8) < 16) Or ((los_leds1 / 8) > 16 And (los_leds1 / 8) < 22)) Then
                                GL.Color3(color_leds(2))
                            Else

                                If (los_leds1 / 8) = 16 Then
                                    GL.Color3(color_leds(3))
                                End If
                            End If
                        End If

                        GL.Vertex2(leds(los_leds1 - 7), leds(los_leds1 - 6))
                        GL.Vertex2(leds(los_leds1 - 5), leds(los_leds1 - 4))
                        GL.Vertex2(leds(los_leds1 - 3), leds(los_leds1 - 2))
                        GL.Vertex2(leds(los_leds1 - 1), leds(los_leds1 - 0))

                        'Hasta acá que leds encienden

                    Next
                End If

                If (Principal.contador_tiempoA = False And Principal.contador_tiempoB = False) Then
                    GL.Color4(Color.FromArgb(125, Color.Black))
                    'Panel central de desvios
                    GL.Vertex2(613 * Principal.ScaleFactorX, 115 * Principal.ScaleFactorY)
                    GL.Vertex2(753 * Principal.ScaleFactorX, 115 * Principal.ScaleFactorY)
                    GL.Vertex2(753 * Principal.ScaleFactorX, 35 * Principal.ScaleFactorY)
                    GL.Vertex2(613 * Principal.ScaleFactorX, 35 * Principal.ScaleFactorY)

                    'Panel central de pasada
                    GL.Vertex2(623 * Principal.ScaleFactorX, 185 * Principal.ScaleFactorY)
                    GL.Vertex2(743 * Principal.ScaleFactorX, 185 * Principal.ScaleFactorY)
                    GL.Vertex2(743 * Principal.ScaleFactorX, 125 * Principal.ScaleFactorY)
                    GL.Vertex2(623 * Principal.ScaleFactorX, 125 * Principal.ScaleFactorY)
                End If

                
            End If
            If Not (Principal.contador_tiempoA = False And Principal.contador_tiempoB = False) Then
                'If Principal.contador_tiempoA = True Then
                'Panel central de desvios
                GL.Color4(Color.FromArgb(125, Color.Black))
                GL.Vertex2(563 * Principal.ScaleFactorX, 115 * Principal.ScaleFactorY)
                GL.Vertex2(803 * Principal.ScaleFactorX, 115 * Principal.ScaleFactorY)
                GL.Vertex2(803 * Principal.ScaleFactorX, 35 * Principal.ScaleFactorY)
                GL.Vertex2(563 * Principal.ScaleFactorX, 35 * Principal.ScaleFactorY)
                'End If
            End If




            GL.Color4(Color.FromArgb(125, Color.Black))
            'panel izquierdo velocidad
            GL.Vertex2(10 * Principal.ScaleFactorX, 200 * Principal.ScaleFactorY)
            GL.Vertex2(300 * Principal.ScaleFactorX, 200 * Principal.ScaleFactorY)
            GL.Vertex2(300 * Principal.ScaleFactorX, 50 * Principal.ScaleFactorY)
            GL.Vertex2(10 * Principal.ScaleFactorX, 50 * Principal.ScaleFactorY)
            GL.End()

            GL.Disable(EnableCap.Texture2D)
            GL.Enable(EnableCap.Texture2D)
            GL.Disable(EnableCap.DepthTest)
            GL.Enable(EnableCap.Blend)

            GL.Color4(Color.White)

            If Principal.Button76.Text = "Modo de Pantalla : DIA" Then
                GL.BindTexture(TextureTarget.Texture2D, Principal.icono_sol)
            Else
                GL.BindTexture(TextureTarget.Texture2D, Principal.icono_luna)
            End If
            GL.Begin(BeginMode.Quads)
            'panel  (2) B
            GL.TexCoord2(0, 1)
            GL.Vertex2(15 * Principal.ScaleFactorX, 195 * Principal.ScaleFactorY)
            GL.TexCoord2(1, 1)
            GL.Vertex2((15 * Principal.ScaleFactorX) + (30 * Principal.factor), 195 * Principal.ScaleFactorY)
            GL.TexCoord2(1, 0)
            GL.Vertex2((15 * Principal.ScaleFactorX) + (30 * Principal.factor), (195 * Principal.ScaleFactorY) - (30 * Principal.factor))
            GL.TexCoord2(0, 0)
            GL.Vertex2(15 * Principal.ScaleFactorX, (195 * Principal.ScaleFactorY) - (30 * Principal.factor))
            GL.End()


            If Principal.SerialPort1.IsOpen Then
                If Principal.gps.desconexion = True Then
                    GL.BindTexture(TextureTarget.Texture2D, Principal.gps_desc)
                Else
                    If Principal.gps.validez = False Then
                        GL.BindTexture(TextureTarget.Texture2D, Principal.gps_alarma)
                    Else
                        If Principal.gps.HDOP > 20 Then
                            GL.BindTexture(TextureTarget.Texture2D, Principal.gps_alerta)
                        Else
                            If Principal.gps.HDOP > 15 Then
                                GL.BindTexture(TextureTarget.Texture2D, Principal.gps_1)
                            Else
                                If Principal.gps.HDOP > 7 Then
                                    GL.BindTexture(TextureTarget.Texture2D, Principal.gps_2)
                                Else
                                    If Principal.gps.HDOP > 2.5 Then
                                        GL.BindTexture(TextureTarget.Texture2D, Principal.gps_3)
                                    Else
                                        If Principal.gps.HDOP > 1 Then
                                            GL.BindTexture(TextureTarget.Texture2D, Principal.gps_4)
                                        Else
                                            GL.BindTexture(TextureTarget.Texture2D, Principal.gps_5)
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If
            Else
                GL.BindTexture(TextureTarget.Texture2D, Principal.gps_error)
            End If
            ' Just in case we set all vertices to white.

            GL.Begin(BeginMode.Quads)

            GL.TexCoord2(0, 1)
            GL.Vertex2(230 * Principal.ScaleFactorX, 106 * Principal.ScaleFactorY)
            GL.TexCoord2(1, 1)
            GL.Vertex2(290 * Principal.ScaleFactorX, 106 * Principal.ScaleFactorY)
            GL.TexCoord2(1, 0)
            GL.Vertex2(290 * Principal.ScaleFactorX, 60 * Principal.ScaleFactorY)
            GL.TexCoord2(0, 0)
            GL.Vertex2(230 * Principal.ScaleFactorX, 60 * Principal.ScaleFactorY)
            GL.End()

            GL.Disable(EnableCap.AlphaTest)
            GL.Disable(EnableCap.Texture2D)


            'Acá dibuja los indicadores de punto A y punto B y los metros-------------------------------------------------------

            GL.Disable(EnableCap.Texture2D)
            GL.Enable(EnableCap.Texture2D)
            GL.Disable(EnableCap.DepthTest)
            GL.Enable(EnableCap.Blend)



            ' Just in case we set all vertices to white.
            If Principal.band.Modo = 2 Then
                GL.Color4(Color.White)

                If Principal.contador_tiempoA = True Then
                    GL.BindTexture(TextureTarget.Texture2D, Principal.icono_punto_a2)
                Else
                    GL.BindTexture(TextureTarget.Texture2D, Principal.icono_punto_a)
                End If

                GL.Begin(BeginMode.Quads)

                GL.TexCoord2(0, 1)
                'panel (1) A
                GL.Vertex2(429 * Principal.ScaleFactorX, 200 * Principal.ScaleFactorY) '130 alto 130 ancho
                GL.TexCoord2(1, 1)
                GL.Vertex2((429 * Principal.ScaleFactorX) + (130 * Principal.factor), 200 * Principal.ScaleFactorY)
                GL.TexCoord2(1, 0)
                GL.Vertex2((429 * Principal.ScaleFactorX) + (130 * Principal.factor), (200 * Principal.ScaleFactorY) - (130 * Principal.factor))
                GL.TexCoord2(0, 0)
                GL.Vertex2(429 * Principal.ScaleFactorX, (200 * Principal.ScaleFactorY) - (130 * Principal.factor))
                GL.End()


                If Principal.contador_tiempoB = True Then
                    GL.BindTexture(TextureTarget.Texture2D, Principal.icono_punto_b2)
                Else
                    GL.BindTexture(TextureTarget.Texture2D, Principal.icono_punto_b)
                End If

                GL.Begin(BeginMode.Quads)
                'panel  (2) B
                GL.TexCoord2(0, 1)
                GL.Vertex2(807 * Principal.ScaleFactorX, 200 * Principal.ScaleFactorY)
                GL.TexCoord2(1, 1)
                GL.Vertex2((807 * Principal.ScaleFactorX) + (130 * Principal.factor), 200 * Principal.ScaleFactorY)
                GL.TexCoord2(1, 0)
                GL.Vertex2((807 * Principal.ScaleFactorX) + (130 * Principal.factor), (200 * Principal.ScaleFactorY) - (130 * Principal.factor))
                GL.TexCoord2(0, 0)
                GL.Vertex2(807 * Principal.ScaleFactorX, (200 * Principal.ScaleFactorY) - (130 * Principal.factor))
                GL.End()

            End If

            If Principal.SerialPort4.IsOpen Then
                If Principal.auto_piloto_conectado = True Then
                    GL.BindTexture(TextureTarget.Texture2D, Principal.icono_autopiloto_on)
                Else
                    GL.BindTexture(TextureTarget.Texture2D, Principal.icono_autopiloto_off)
                End If
                GL.Begin(BeginMode.Quads)
                'Autopiloto
                'x=1180
                'y=360
                If Principal.menu_visible = False And Principal.monitor_siembra = Principal.autorizacion_monitor Then
                    GL.TexCoord2(0, 1)
                    GL.Vertex2((1060 * Principal.ScaleFactorX) - (130 * Principal.factor), 349 * Principal.ScaleFactorY)
                    GL.TexCoord2(1, 1)
                    GL.Vertex2(1060 * Principal.ScaleFactorX, 349 * Principal.ScaleFactorY)
                    GL.TexCoord2(1, 0)
                    GL.Vertex2(1060 * Principal.ScaleFactorX, (349 * Principal.ScaleFactorY) - (130 * Principal.factor))
                    GL.TexCoord2(0, 0)
                    GL.Vertex2((1060 * Principal.ScaleFactorX) - (130 * Principal.factor), (349 * Principal.ScaleFactorY) - (130 * Principal.factor))
                Else
                    GL.TexCoord2(0, 1)
                    GL.Vertex2((1180 * Principal.ScaleFactorX) - (130 * Principal.factor), 360 * Principal.ScaleFactorY)
                    GL.TexCoord2(1, 1)
                    GL.Vertex2(1180 * Principal.ScaleFactorX, 360 * Principal.ScaleFactorY)
                    GL.TexCoord2(1, 0)
                    GL.Vertex2(1180 * Principal.ScaleFactorX, (360 * Principal.ScaleFactorY) - (130 * Principal.factor))
                    GL.TexCoord2(0, 0)
                    GL.Vertex2((1180 * Principal.ScaleFactorX) - (130 * Principal.factor), (360 * Principal.ScaleFactorY) - (130 * Principal.factor))

                End If
                GL.End()
            End If

                GL.Disable(EnableCap.AlphaTest)
                GL.Disable(EnableCap.Texture2D)
                '--------------------------------------------------------------------------------------------------------------------------

                'panel derecho hectareas trabajadas
                GL.Color4(Color.FromArgb(125, Color.Black))

                GL.Begin(BeginMode.Quads)
                GL.Vertex2(1066 * Principal.ScaleFactorX, 200 * Principal.ScaleFactorY)
                GL.Vertex2(1356 * Principal.ScaleFactorX, 200 * Principal.ScaleFactorY)
                GL.Vertex2(1356 * Principal.ScaleFactorX, 50 * Principal.ScaleFactorY)
                GL.Vertex2(1066 * Principal.ScaleFactorX, 50 * Principal.ScaleFactorY)
                GL.End()

                If Principal.autorizacion_monitor = Principal.monitor_siembra And Principal.menu_visible = False Then
                    'empieza con lo de la sembradorita
                    GL.Disable(EnableCap.Texture2D)
                    GL.Enable(EnableCap.Texture2D)
                    GL.Disable(EnableCap.DepthTest)
                    GL.Enable(EnableCap.Blend)


                    GL.Color4(Color.White)
                    If Principal.SerialPort2.IsOpen Then
                        If Principal.sembradora.desconexion = True Then
                            'dibuja la sembradora esconectada
                            GL.BindTexture(TextureTarget.Texture2D, Principal.tractor_gris)
                        Else
                            'dibuja la sembradora conectada
                            GL.BindTexture(TextureTarget.Texture2D, Principal.tractor_verde)
                        End If
                    Else
                        GL.BindTexture(TextureTarget.Texture2D, Principal.tractor_negro)
                    End If

                    GL.Begin(BeginMode.Quads)

                    GL.TexCoord2(0, 1)
                    GL.Vertex2(1076 * Principal.ScaleFactorX, 97 * Principal.ScaleFactorY)
                    GL.TexCoord2(1, 1)
                    GL.Vertex2(1136 * Principal.ScaleFactorX, 97 * Principal.ScaleFactorY)
                    GL.TexCoord2(1, 0)
                    GL.Vertex2(1136 * Principal.ScaleFactorX, 51 * Principal.ScaleFactorY)
                    GL.TexCoord2(0, 0)
                    GL.Vertex2(1076 * Principal.ScaleFactorX, 51 * Principal.ScaleFactorY)
                    GL.End()


                    'Dibuja los 4 engranajes

                    'engranaje 1
                    GL.Color4(Color.White)
                    If Principal.SerialPort2.IsOpen And Principal.sembradora.desconexion = False And Principal.sembradora.sembrando = True And Principal.sembradora.eje_habilitado(1) = True Then
                        If Principal.sembradora.listado_de_alarmas_eje(1) <> "" Then
                            'dibuja el eje en alarma
                            GL.BindTexture(TextureTarget.Texture2D, Principal.eng_rojo)
                        Else
                            If Principal.sembradora.listado_de_alertas_eje(1) <> "" Then
                                'dibuja el eje en alerta
                                GL.BindTexture(TextureTarget.Texture2D, Principal.eng_amarillo)
                            Else
                                'dibuja el eje en estado normal
                                GL.BindTexture(TextureTarget.Texture2D, Principal.eng_verde)
                            End If
                        End If
                    Else
                        'dibuja el eje en gris
                        GL.BindTexture(TextureTarget.Texture2D, Principal.eng_gris)
                    End If

                    GL.Begin(BeginMode.Quads)

                    GL.TexCoord2(0, 1)
                    GL.Vertex2(1196 * Principal.ScaleFactorX, 196 * Principal.ScaleFactorY)
                    GL.TexCoord2(1, 1)
                    GL.Vertex2(1226 * Principal.ScaleFactorX, 196 * Principal.ScaleFactorY)
                    GL.TexCoord2(1, 0)
                    GL.Vertex2(1226 * Principal.ScaleFactorX, 166 * Principal.ScaleFactorY)
                    GL.TexCoord2(0, 0)
                    GL.Vertex2(1196 * Principal.ScaleFactorX, 166 * Principal.ScaleFactorY)
                    GL.End()

                    'engranaje 2
                    GL.Color4(Color.White)
                    If Principal.SerialPort2.IsOpen And Principal.sembradora.desconexion = False And Principal.sembradora.sembrando = True And Principal.sembradora.eje_habilitado(2) = True Then
                        If Principal.sembradora.listado_de_alarmas_eje(2) <> "" = True Then
                            'dibuja el eje en alarma
                            GL.BindTexture(TextureTarget.Texture2D, Principal.eng_rojo)
                        Else
                            If Principal.sembradora.listado_de_alertas_eje(2) <> "" Then
                                'dibuja el eje en alerta
                                GL.BindTexture(TextureTarget.Texture2D, Principal.eng_amarillo)
                            Else
                                'dibuja el eje en estado normal
                                GL.BindTexture(TextureTarget.Texture2D, Principal.eng_verde)
                            End If
                        End If
                    Else
                        'dibuja el eje en gris
                        GL.BindTexture(TextureTarget.Texture2D, Principal.eng_gris)
                    End If

                    GL.Begin(BeginMode.Quads)

                    GL.TexCoord2(0, 1)
                    GL.Vertex2(1236 * Principal.ScaleFactorX, 196 * Principal.ScaleFactorY)
                    GL.TexCoord2(1, 1)
                    GL.Vertex2(1266 * Principal.ScaleFactorX, 196 * Principal.ScaleFactorY)
                    GL.TexCoord2(1, 0)
                    GL.Vertex2(1266 * Principal.ScaleFactorX, 166 * Principal.ScaleFactorY)
                    GL.TexCoord2(0, 0)
                    GL.Vertex2(1236 * Principal.ScaleFactorX, 166 * Principal.ScaleFactorY)
                    GL.End()

                    'engranaje 3
                    GL.Color4(Color.White)
                    If Principal.SerialPort2.IsOpen And Principal.sembradora.desconexion = False And Principal.sembradora.sembrando = True And Principal.sembradora.eje_habilitado(3) = True Then
                        If Principal.sembradora.listado_de_alarmas_eje(3) <> "" = True Then
                            'dibuja el eje en alarma
                            GL.BindTexture(TextureTarget.Texture2D, Principal.eng_rojo)
                        Else
                            If Principal.sembradora.listado_de_alertas_eje(3) <> "" Then
                                'dibuja el eje en alerta
                                GL.BindTexture(TextureTarget.Texture2D, Principal.eng_amarillo)
                            Else
                                'dibuja el eje en estado normal
                                GL.BindTexture(TextureTarget.Texture2D, Principal.eng_verde)
                            End If
                        End If
                    Else
                        'dibuja el eje en gris
                        GL.BindTexture(TextureTarget.Texture2D, Principal.eng_gris)
                    End If

                    GL.Begin(BeginMode.Quads)

                    GL.TexCoord2(0, 1)
                    GL.Vertex2(1276 * Principal.ScaleFactorX, 196 * Principal.ScaleFactorY)
                    GL.TexCoord2(1, 1)
                    GL.Vertex2(1306 * Principal.ScaleFactorX, 196 * Principal.ScaleFactorY)
                    GL.TexCoord2(1, 0)
                    GL.Vertex2(1306 * Principal.ScaleFactorX, 166 * Principal.ScaleFactorY)
                    GL.TexCoord2(0, 0)
                    GL.Vertex2(1276 * Principal.ScaleFactorX, 166 * Principal.ScaleFactorY)
                    GL.End()


                    'engranaje 4
                    GL.Color4(Color.White)
                    If Principal.SerialPort2.IsOpen And Principal.sembradora.desconexion = False And Principal.sembradora.sembrando = True And Principal.sembradora.eje_habilitado(4) = True Then
                        If Principal.sembradora.listado_de_alarmas_eje(4) <> "" = True Then
                            'dibuja el eje en alarma
                            GL.BindTexture(TextureTarget.Texture2D, Principal.eng_rojo)
                        Else
                            If Principal.sembradora.listado_de_alertas_eje(4) <> "" Then
                                'dibuja el eje en alerta
                                GL.BindTexture(TextureTarget.Texture2D, Principal.eng_amarillo)
                            Else
                                'dibuja el eje en estado normal
                                GL.BindTexture(TextureTarget.Texture2D, Principal.eng_verde)
                            End If
                        End If
                    Else
                        'dibuja el eje en gris
                        GL.BindTexture(TextureTarget.Texture2D, Principal.eng_gris)
                    End If

                    GL.Begin(BeginMode.Quads)

                    GL.TexCoord2(0, 1)
                    GL.Vertex2(1316 * Principal.ScaleFactorX, 196 * Principal.ScaleFactorY)
                    GL.TexCoord2(1, 1)
                    GL.Vertex2(1346 * Principal.ScaleFactorX, 196 * Principal.ScaleFactorY)
                    GL.TexCoord2(1, 0)
                    GL.Vertex2(1346 * Principal.ScaleFactorX, 166 * Principal.ScaleFactorY)
                    GL.TexCoord2(0, 0)
                    GL.Vertex2(1316 * Principal.ScaleFactorX, 166 * Principal.ScaleFactorY)
                    GL.End()

                    GL.Disable(EnableCap.AlphaTest)
                    GL.Disable(EnableCap.Texture2D)
                End If
                'termina con lo de la sembradora
                GL.Color4(Color.FromArgb(125, Color.Black))
                GL.Begin(BeginMode.Quads)
                'Si el menu no está visible, y monitor_siembra=true
                If Principal.menu_visible = False And Principal.monitor_siembra = Principal.autorizacion_monitor Then
                    If Principal.sembradora.ver_panel_semillas_por_metro = True Then
                        '2° panel izquierdo 
                        GL.Vertex2(10 * Principal.ScaleFactorX, 400 * Principal.ScaleFactorY)
                        GL.Vertex2(300 * Principal.ScaleFactorX, 400 * Principal.ScaleFactorY)
                        GL.Vertex2(300 * Principal.ScaleFactorX, 220 * Principal.ScaleFactorY)
                        GL.Vertex2(10 * Principal.ScaleFactorX, 220 * Principal.ScaleFactorY)
                    End If
                    If Principal.sembradora.ver_panel_indice_calidad_siembra = True Then
                        '2° panel derecho
                        GL.Vertex2(1066 * Principal.ScaleFactorX, 400 * Principal.ScaleFactorY)
                        GL.Vertex2(1356 * Principal.ScaleFactorX, 400 * Principal.ScaleFactorY)
                        GL.Vertex2(1356 * Principal.ScaleFactorX, 220 * Principal.ScaleFactorY)
                        GL.Vertex2(1066 * Principal.ScaleFactorX, 220 * Principal.ScaleFactorY)
                    End If
                    If Principal.sembradora.ver_panel_de_planteos_fallados = True Then
                        '3° panel izquierdo 
                        GL.Vertex2(10 * Principal.ScaleFactorX, 600 * Principal.ScaleFactorY)
                        GL.Vertex2(300 * Principal.ScaleFactorX, 600 * Principal.ScaleFactorY)
                        GL.Vertex2(300 * Principal.ScaleFactorX, 420 * Principal.ScaleFactorY)
                        GL.Vertex2(10 * Principal.ScaleFactorX, 420 * Principal.ScaleFactorY)
                    End If
                    If Principal.sembradora.ver_panel_de_planteos_multiples = True Then
                        '3° panel derecho
                        GL.Vertex2(1066 * Principal.ScaleFactorX, 600 * Principal.ScaleFactorY)
                        GL.Vertex2(1356 * Principal.ScaleFactorX, 600 * Principal.ScaleFactorY)
                        GL.Vertex2(1356 * Principal.ScaleFactorX, 420 * Principal.ScaleFactorY)
                        GL.Vertex2(1066 * Principal.ScaleFactorX, 420 * Principal.ScaleFactorY)
                    End If
                End If


                If Principal.menu_visible = True Then


                    'panel izquierdo pausar trabajo
                    'GL.Vertex2(10, 360)
                    'GL.Vertex2(190, 360)
                    'GL.Vertex2(190, 230)
                    'GL.Vertex2(10, 230)

                    GL.End()



                    GL.Disable(EnableCap.Texture2D)
                    GL.Enable(EnableCap.Texture2D)
                    GL.Disable(EnableCap.DepthTest)
                    GL.Enable(EnableCap.Blend)



                    ' Just in case we set all vertices to white.
                    GL.Color4(Color.White)
                    GL.BindTexture(TextureTarget.Texture2D, Principal.pausa_cont)
                    GL.Begin(BeginMode.Quads)


                    'panel izquierdo pausa / cont
                    GL.TexCoord2(0, 1)
                    GL.Vertex2(35 * Principal.ScaleFactorX, 360 * Principal.ScaleFactorY)
                    GL.TexCoord2(1, 1)
                    GL.Vertex2(((35 * Principal.ScaleFactorX) + (130 * Principal.factor)), 360 * Principal.ScaleFactorY)
                    GL.TexCoord2(1, 0)
                    GL.Vertex2(((35 * Principal.ScaleFactorX) + (130 * Principal.factor)), ((360 * Principal.ScaleFactorY) - (130 * Principal.factor)))
                    GL.TexCoord2(0, 0)
                    GL.Vertex2(35 * Principal.ScaleFactorX, ((360 * Principal.ScaleFactorY) - (130 * Principal.factor)))
                    GL.End()

                    GL.BindTexture(TextureTarget.Texture2D, Principal.grabar_cargar)
                    GL.Begin(BeginMode.Quads)


                    'panel izquierdo grabar trabajo
                    GL.TexCoord2(0, 1)
                    GL.Vertex2(35 * Principal.ScaleFactorX, 550 * Principal.ScaleFactorY)
                    GL.TexCoord2(1, 1)
                    GL.Vertex2((35 * Principal.ScaleFactorX) + (130 * Principal.factor), 550 * Principal.ScaleFactorY)
                    GL.TexCoord2(1, 0)
                    GL.Vertex2((35 * Principal.ScaleFactorX) + (130 * Principal.factor), (550 * Principal.ScaleFactorY) - (130 * Principal.factor))
                    GL.TexCoord2(0, 0)
                    GL.Vertex2(35 * Principal.ScaleFactorX, (550 * Principal.ScaleFactorY) - (130 * Principal.factor))
                    GL.End()

                    GL.BindTexture(TextureTarget.Texture2D, Principal.icono_configuracion)
                    GL.Begin(BeginMode.Quads)

                    'panel izquierdo configuración
                    GL.TexCoord2(0, 1)
                    GL.Vertex2(35 * Principal.ScaleFactorX, 740 * Principal.ScaleFactorY)
                    GL.TexCoord2(1, 1)
                    GL.Vertex2((35 * Principal.ScaleFactorX) + (130 * Principal.factor), 740 * Principal.ScaleFactorY)
                    GL.TexCoord2(1, 0)
                    GL.Vertex2((35 * Principal.ScaleFactorX) + (130 * Principal.factor), (740 * Principal.ScaleFactorY) - (130 * Principal.factor))
                    GL.TexCoord2(0, 0)
                    GL.Vertex2(35 * Principal.ScaleFactorX, (740 * Principal.ScaleFactorY) - (130 * Principal.factor))
                    GL.End()

                    GL.BindTexture(TextureTarget.Texture2D, Principal.mapeo_guia)
                    GL.Begin(BeginMode.Quads)
                    'panel derecho mapeo y guia
                    GL.TexCoord2(0, 1)
                    GL.Vertex2((1331 * Principal.ScaleFactorX) - (130 * Principal.factor), 360 * Principal.ScaleFactorY)
                    GL.TexCoord2(1, 1)
                    GL.Vertex2(1331 * Principal.ScaleFactorX, 360 * Principal.ScaleFactorY)
                    GL.TexCoord2(1, 0)
                    GL.Vertex2(1331 * Principal.ScaleFactorX, (360 * Principal.ScaleFactorY) - (130 * Principal.factor))
                    GL.TexCoord2(0, 0)
                    GL.Vertex2((1331 * Principal.ScaleFactorX) - (130 * Principal.factor), (360 * Principal.ScaleFactorY) - (130 * Principal.factor))

                    GL.End()

                    GL.BindTexture(TextureTarget.Texture2D, Principal.vista_zoom)
                    GL.Begin(BeginMode.Quads)

                    'panel derecho vista
                    GL.TexCoord2(0, 1)
                    GL.Vertex2((1331 * Principal.ScaleFactorX) - (130 * Principal.factor), 550 * Principal.ScaleFactorY)
                    GL.TexCoord2(1, 1)
                    GL.Vertex2(1331 * Principal.ScaleFactorX, 550 * Principal.ScaleFactorY)
                    GL.TexCoord2(1, 0)
                    GL.Vertex2(1331 * Principal.ScaleFactorX, (550 * Principal.ScaleFactorY) - (130 * Principal.factor))
                    GL.TexCoord2(0, 0)
                    GL.Vertex2((1331 * Principal.ScaleFactorX) - (130 * Principal.factor), (550 * Principal.ScaleFactorY) - (130 * Principal.factor))

                    GL.End()

                    GL.BindTexture(TextureTarget.Texture2D, Principal.salir)
                    GL.Begin(BeginMode.Quads)

                    'panel derecho salir
                    GL.TexCoord2(0, 1)
                    GL.Vertex2((1331 * Principal.ScaleFactorX) - (130 * Principal.factor), 740 * Principal.ScaleFactorY)
                    GL.TexCoord2(1, 1)
                    GL.Vertex2(1331 * Principal.ScaleFactorX, 740 * Principal.ScaleFactorY)
                    GL.TexCoord2(1, 0)
                    GL.Vertex2(1331 * Principal.ScaleFactorX, (740 * Principal.ScaleFactorY) - (130 * Principal.factor))
                    GL.TexCoord2(0, 0)
                    GL.Vertex2((1331 * Principal.ScaleFactorX) - (130 * Principal.factor), (740 * Principal.ScaleFactorY) - (130 * Principal.factor))
                    GL.End()

                    GL.Disable(EnableCap.AlphaTest)
                    GL.Disable(EnableCap.Texture2D)
                    GL.Color4(Color.FromArgb(125, Color.Black))
                    GL.Begin(BeginMode.Quads)


                    'Panel central inferior
                    If Principal.menu_inferior Then
                        GL.Vertex2(210 * Principal.ScaleFactorX, 740 * Principal.ScaleFactorY)
                        GL.Vertex2(1156 * Principal.ScaleFactorX, 740 * Principal.ScaleFactorY)
                        GL.Vertex2(1156 * Principal.ScaleFactorX, 550 * Principal.ScaleFactorY)
                        GL.Vertex2(210 * Principal.ScaleFactorX, 550 * Principal.ScaleFactorY)
                    End If

                    If Principal.pausar_trabajo = True Then
                        'GL.Color4(Color.FromArgb(1, Color.Red)) = true
                        'panel (1)
                        'GL.Vertex2(240, 710) '130 alto 130 ancho
                        'GL.Vertex2(370, 710)
                        'GL.Vertex2(370, 580)
                        'GL.Vertex2(240, 580)

                        'panel de pausar trabajo (2)
                        GL.End()



                        GL.Disable(EnableCap.Texture2D)
                        GL.Enable(EnableCap.Texture2D)
                        GL.Disable(EnableCap.DepthTest)
                        GL.Enable(EnableCap.Blend)



                        ' Just in case we set all vertices to white.
                        GL.Color4(Color.White)
                        GL.BindTexture(TextureTarget.Texture2D, Principal.icono_pausar)
                        GL.Begin(BeginMode.Quads)
                        'panel (2)
                        GL.TexCoord2(0, 1)
                        GL.Vertex2(429 * Principal.ScaleFactorX, 710 * Principal.ScaleFactorY)
                        GL.TexCoord2(1, 1)
                        GL.Vertex2((429 * Principal.ScaleFactorX) + (130 * Principal.factor), 710 * Principal.ScaleFactorY)
                        GL.TexCoord2(1, 0)
                        GL.Vertex2((429 * Principal.ScaleFactorX) + (130 * Principal.factor), (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                        GL.TexCoord2(0, 0)
                        GL.Vertex2(429 * Principal.ScaleFactorX, (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                        GL.End()

                        'panel (3)
                        'GL.Vertex2(618, 710)
                        'GL.Vertex2(748, 710)
                        'GL.Vertex2(748, 580)
                        'GL.Vertex2(618, 580)


                        GL.BindTexture(TextureTarget.Texture2D, Principal.icono_continuar)
                        GL.Begin(BeginMode.Quads)

                        GL.TexCoord2(0, 1)
                        'panel de continuar trabajo (4)
                        GL.Vertex2(807 * Principal.ScaleFactorX, 710 * Principal.ScaleFactorY)
                        GL.TexCoord2(1, 1)
                        GL.Vertex2((807 * Principal.ScaleFactorX) + (130 * Principal.factor), 710 * Principal.ScaleFactorY)
                        GL.TexCoord2(1, 0)
                        GL.Vertex2((807 * Principal.ScaleFactorX) + (130 * Principal.factor), (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                        GL.TexCoord2(0, 0)
                        GL.Vertex2(807 * Principal.ScaleFactorX, (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                        GL.End()
                        GL.Disable(EnableCap.AlphaTest)
                        GL.Disable(EnableCap.Texture2D)
                        'panel 5
                        'GL.Vertex2(996, 710)
                        'GL.Vertex2(1126, 710)
                        'GL.Vertex2(1126, 580)
                        'GL.Vertex2(996, 580)

                    End If

                    If Principal.grabar_trabajo Then
                        'GL.Color4(Color.FromArgb(1, Color.Red)) = true
                        'panel (1)
                        'GL.Vertex2(240, 710) '130 alto 130 ancho
                        'GL.Vertex2(370, 710)
                        'GL.Vertex2(370, 580)
                        'GL.Vertex2(240, 580)
                        GL.End()



                        GL.Disable(EnableCap.Texture2D)
                        GL.Enable(EnableCap.Texture2D)
                        GL.Disable(EnableCap.DepthTest)
                        GL.Enable(EnableCap.Blend)



                        ' Just in case we set all vertices to white.
                        GL.Color4(Color.White)
                        GL.BindTexture(TextureTarget.Texture2D, Principal.icono_grabar)
                        GL.Begin(BeginMode.Quads)

                        GL.TexCoord2(0, 1)
                        'panel de pausar trabajo (2)
                        GL.Vertex2(429 * Principal.ScaleFactorX, 710 * Principal.ScaleFactorY)
                        GL.TexCoord2(1, 1)
                        GL.Vertex2((429 * Principal.ScaleFactorX) + (130 * Principal.factor), 710 * Principal.ScaleFactorY)
                        GL.TexCoord2(1, 0)
                        GL.Vertex2((429 * Principal.ScaleFactorX) + (130 * Principal.factor), (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                        GL.TexCoord2(0, 0)
                        GL.Vertex2(429 * Principal.ScaleFactorX, (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                        GL.End()
                        'panel (3)
                        'GL.Vertex2(618, 710)
                        'GL.Vertex2(748, 710)
                        'GL.Vertex2(748, 580)
                        'GL.Vertex2(618, 580)

                        GL.BindTexture(TextureTarget.Texture2D, Principal.icono_nuevo)
                        GL.Begin(BeginMode.Quads)
                        'panel de continuar trabajo (4)
                        GL.TexCoord2(0, 1)
                        GL.Vertex2(618 * Principal.ScaleFactorX, 710 * Principal.ScaleFactorY)
                        GL.TexCoord2(1, 1)
                        GL.Vertex2((618 * Principal.ScaleFactorX) + (130 * Principal.factor), 710 * Principal.ScaleFactorY)
                        GL.TexCoord2(1, 0)
                        GL.Vertex2((618 * Principal.ScaleFactorX) + (130 * Principal.factor), (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                        GL.TexCoord2(0, 0)
                        GL.Vertex2(618 * Principal.ScaleFactorX, (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                        GL.End()

                        GL.BindTexture(TextureTarget.Texture2D, Principal.icono_cargar)
                        GL.Begin(BeginMode.Quads)
                        'panel de continuar trabajo (4)
                        GL.TexCoord2(0, 1)
                        GL.Vertex2(807 * Principal.ScaleFactorX, 710 * Principal.ScaleFactorY)
                        GL.TexCoord2(1, 1)
                        GL.Vertex2((807 * Principal.ScaleFactorX) + (130 * Principal.factor), 710 * Principal.ScaleFactorY)
                        GL.TexCoord2(1, 0)
                        GL.Vertex2((807 * Principal.ScaleFactorX) + (130 * Principal.factor), (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                        GL.TexCoord2(0, 0)
                        GL.Vertex2(807 * Principal.ScaleFactorX, (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                        GL.End()
                        GL.Disable(EnableCap.AlphaTest)
                        GL.Disable(EnableCap.Texture2D)
                        'panel 5
                        'GL.Vertex2(996, 710)
                        'GL.Vertex2(1126, 710)
                        'GL.Vertex2(1126, 580)
                        'GL.Vertex2(996, 580)

                    End If

                    If Principal.configuracion Then
                        'GL.Color4(Color.FromArgb(1, Color.Red)) = true
                        GL.End()



                        GL.Disable(EnableCap.Texture2D)
                        GL.Enable(EnableCap.Texture2D)
                        GL.Disable(EnableCap.DepthTest)
                        GL.Enable(EnableCap.Blend)



                        ' Just in case we set all vertices to white.
                        GL.Color4(Color.White)

                        If Principal.dosificacion_variable = Principal.autorizacion_variable Then
                            GL.BindTexture(TextureTarget.Texture2D, Principal.icono_vrt)
                            GL.Begin(BeginMode.Quads)

                            GL.TexCoord2(0, 1)
                            'panel (1) A
                            GL.Vertex2(240 * Principal.ScaleFactorX, 710 * Principal.ScaleFactorY) '130 alto 130 ancho
                            GL.TexCoord2(1, 1)
                            GL.Vertex2((240 * Principal.ScaleFactorX) + (130 * Principal.factor), 710 * Principal.ScaleFactorY)
                            GL.TexCoord2(1, 0)
                            GL.Vertex2((240 * Principal.ScaleFactorX) + (130 * Principal.factor), (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                            GL.TexCoord2(0, 0)
                            GL.Vertex2(240 * Principal.ScaleFactorX, (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                            GL.End()
                        End If

                        GL.BindTexture(TextureTarget.Texture2D, Principal.icono_gps)
                        GL.Begin(BeginMode.Quads)
                        'panel  (2) B
                        GL.TexCoord2(0, 1)
                        GL.Vertex2(429 * Principal.ScaleFactorX, 710 * Principal.ScaleFactorY)
                        GL.TexCoord2(1, 1)
                        GL.Vertex2((429 * Principal.ScaleFactorX) + (130 * Principal.factor), 710 * Principal.ScaleFactorY)
                        GL.TexCoord2(1, 0)
                        GL.Vertex2((429 * Principal.ScaleFactorX) + (130 * Principal.factor), (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                        GL.TexCoord2(0, 0)
                        GL.Vertex2(429 * Principal.ScaleFactorX, (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                        GL.End()


                        If Principal.monitor_siembra = Principal.autorizacion_monitor Then
                            GL.BindTexture(TextureTarget.Texture2D, Principal.icono_siembra)
                            GL.Begin(BeginMode.Quads)

                            'panel (3) Trazar
                            GL.TexCoord2(0, 1)
                            GL.Vertex2(618 * Principal.ScaleFactorX, 710 * Principal.ScaleFactorY)
                            GL.TexCoord2(1, 1)
                            GL.Vertex2((618 * Principal.ScaleFactorX) + (130 * Principal.factor), 710 * Principal.ScaleFactorY)
                            GL.TexCoord2(1, 0)
                            GL.Vertex2((618 * Principal.ScaleFactorX) + (130 * Principal.factor), (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                            GL.TexCoord2(0, 0)
                            GL.Vertex2(618 * Principal.ScaleFactorX, (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                            GL.End()
                        End If

                        GL.BindTexture(TextureTarget.Texture2D, Principal.icono_mapeador)
                        GL.Begin(BeginMode.Quads)
                        'panel  (4) Ocultar
                        GL.TexCoord2(0, 1)
                        GL.Vertex2(807 * Principal.ScaleFactorX, 710 * Principal.ScaleFactorY)
                        GL.TexCoord2(1, 1)
                        GL.Vertex2((807 * Principal.ScaleFactorX) + (130 * Principal.factor), 710 * Principal.ScaleFactorY)
                        GL.TexCoord2(1, 0)
                        GL.Vertex2((807 * Principal.ScaleFactorX) + (130 * Principal.factor), (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                        GL.TexCoord2(0, 0)
                        GL.Vertex2(807 * Principal.ScaleFactorX, (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                        GL.End()

                        If Principal.motor_autorizacion = Principal.autorizacion_motores Then
                            GL.BindTexture(TextureTarget.Texture2D, Principal.icono_motores)
                            GL.Begin(BeginMode.Quads)
                            'panel 5 Corregir Offset
                            GL.TexCoord2(0, 1)
                            GL.Vertex2(996 * Principal.ScaleFactorX, 710 * Principal.ScaleFactorY)
                            GL.TexCoord2(1, 1)
                            GL.Vertex2((996 * Principal.ScaleFactorX) + (130 * Principal.factor), 710 * Principal.ScaleFactorY)
                            GL.TexCoord2(1, 0)
                            GL.Vertex2((996 * Principal.ScaleFactorX) + (130 * Principal.factor), (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                            GL.TexCoord2(0, 0)
                            GL.Vertex2(996 * Principal.ScaleFactorX, (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                            GL.End()
                        End If

                        GL.Disable(EnableCap.AlphaTest)
                        GL.Disable(EnableCap.Texture2D)
                    End If

                    If Principal.mapeo_y_guia Then
                        'GL.Color4(Color.FromArgb(1, Color.Red)) = true
                        GL.End()



                        GL.Disable(EnableCap.Texture2D)
                        GL.Enable(EnableCap.Texture2D)
                        GL.Disable(EnableCap.DepthTest)
                        GL.Enable(EnableCap.Blend)



                        ' Just in case we set all vertices to white.
                        GL.Color4(Color.White)
                        GL.BindTexture(TextureTarget.Texture2D, Principal.icono_punto_a)
                        GL.Begin(BeginMode.Quads)

                        GL.TexCoord2(0, 1)
                        'panel (1) A
                        GL.Vertex2(240 * Principal.ScaleFactorX, 710 * Principal.ScaleFactorY) '130 alto 130 ancho
                        GL.TexCoord2(1, 1)
                        GL.Vertex2((240 * Principal.ScaleFactorX) + (130 * Principal.factor), 710 * Principal.ScaleFactorY)
                        GL.TexCoord2(1, 0)
                        GL.Vertex2((240 * Principal.ScaleFactorX) + (130 * Principal.factor), (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                        GL.TexCoord2(0, 0)
                        GL.Vertex2(240 * Principal.ScaleFactorX, (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                        GL.End()

                        GL.BindTexture(TextureTarget.Texture2D, Principal.icono_punto_b)
                        GL.Begin(BeginMode.Quads)
                        'panel  (2) B
                        GL.TexCoord2(0, 1)
                        GL.Vertex2(429 * Principal.ScaleFactorX, 710 * Principal.ScaleFactorY)
                        GL.TexCoord2(1, 1)
                        GL.Vertex2((429 * Principal.ScaleFactorX) + (130 * Principal.factor), 710 * Principal.ScaleFactorY)
                        GL.TexCoord2(1, 0)
                        GL.Vertex2((429 * Principal.ScaleFactorX) + (130 * Principal.factor), (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                        GL.TexCoord2(0, 0)
                        GL.Vertex2(429 * Principal.ScaleFactorX, (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                        GL.End()

                        GL.BindTexture(TextureTarget.Texture2D, Principal.icono_trazar_lineas)
                        GL.Begin(BeginMode.Quads)

                        'panel (3) Trazar
                        GL.TexCoord2(0, 1)
                        GL.Vertex2(618 * Principal.ScaleFactorX, 710 * Principal.ScaleFactorY)
                        GL.TexCoord2(1, 1)
                        GL.Vertex2((618 * Principal.ScaleFactorX) + (130 * Principal.factor), 710 * Principal.ScaleFactorY)
                        GL.TexCoord2(1, 0)
                        GL.Vertex2((618 * Principal.ScaleFactorX) + (130 * Principal.factor), (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                        GL.TexCoord2(0, 0)
                        GL.Vertex2(618 * Principal.ScaleFactorX, (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                        GL.End()

                        GL.BindTexture(TextureTarget.Texture2D, Principal.icono_ocultar_lineas)
                        GL.Begin(BeginMode.Quads)
                        'panel  (4) Ocultar
                        GL.TexCoord2(0, 1)
                        GL.Vertex2(807 * Principal.ScaleFactorX, 710 * Principal.ScaleFactorY)
                        GL.TexCoord2(1, 1)
                        GL.Vertex2((807 * Principal.ScaleFactorX) + (130 * Principal.factor), 710 * Principal.ScaleFactorY)
                        GL.TexCoord2(1, 0)
                        GL.Vertex2((807 * Principal.ScaleFactorX) + (130 * Principal.factor), (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                        GL.TexCoord2(0, 0)
                        GL.Vertex2(807 * Principal.ScaleFactorX, (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                        GL.End()
                        If Principal.auto_piloto = Principal.autorizacion_autopiloto Then
                            GL.BindTexture(TextureTarget.Texture2D, Principal.icono_autopiloto)
                            GL.Begin(BeginMode.Quads)
                            'panel 5 Autopiloto
                            GL.TexCoord2(0, 1)
                            GL.Vertex2(996 * Principal.ScaleFactorX, 710 * Principal.ScaleFactorY)
                            GL.TexCoord2(1, 1)
                            GL.Vertex2((996 * Principal.ScaleFactorX) + (130 * Principal.factor), 710 * Principal.ScaleFactorY)
                            GL.TexCoord2(1, 0)
                            GL.Vertex2((996 * Principal.ScaleFactorX) + (130 * Principal.factor), (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                            GL.TexCoord2(0, 0)
                            GL.Vertex2(996 * Principal.ScaleFactorX, (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                            GL.End()
                        End If
                        GL.Disable(EnableCap.AlphaTest)
                        GL.Disable(EnableCap.Texture2D)

                    End If

                    If Principal.vista Then
                        GL.End()



                        GL.Disable(EnableCap.Texture2D)
                        GL.Enable(EnableCap.Texture2D)
                        GL.Disable(EnableCap.DepthTest)
                        GL.Enable(EnableCap.Blend)



                        ' Just in case we set all vertices to white.
                        GL.Color4(Color.White)
                        GL.BindTexture(TextureTarget.Texture2D, Principal.icono_2d3d)
                        GL.Begin(BeginMode.Quads)

                        GL.TexCoord2(0, 1)
                        'panel (1) A
                        GL.Vertex2(240 * Principal.ScaleFactorX, 710 * Principal.ScaleFactorY) '130 alto 130 ancho
                        GL.TexCoord2(1, 1)
                        GL.Vertex2((240 * Principal.ScaleFactorX) + (130 * Principal.factor), 710 * Principal.ScaleFactorY)
                        GL.TexCoord2(1, 0)
                        GL.Vertex2((240 * Principal.ScaleFactorX) + (130 * Principal.factor), (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                        GL.TexCoord2(0, 0)
                        GL.Vertex2(240 * Principal.ScaleFactorX, (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                        GL.End()

                        GL.BindTexture(TextureTarget.Texture2D, Principal.icono_zoom_menos)
                        GL.Begin(BeginMode.Quads)
                        'panel  (2) B
                        GL.TexCoord2(0, 1)
                        GL.Vertex2(429 * Principal.ScaleFactorX, 710 * Principal.ScaleFactorY)
                        GL.TexCoord2(1, 1)
                        GL.Vertex2((429 * Principal.ScaleFactorX) + (130 * Principal.factor), 710 * Principal.ScaleFactorY)
                        GL.TexCoord2(1, 0)
                        GL.Vertex2((429 * Principal.ScaleFactorX) + (130 * Principal.factor), (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                        GL.TexCoord2(0, 0)
                        GL.Vertex2(429 * Principal.ScaleFactorX, (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                        GL.End()

                        GL.BindTexture(TextureTarget.Texture2D, Principal.icono_zoom_mas)
                        GL.Begin(BeginMode.Quads)

                        'panel (3) Trazar
                        GL.TexCoord2(0, 1)
                        GL.Vertex2(618 * Principal.ScaleFactorX, 710 * Principal.ScaleFactorY)
                        GL.TexCoord2(1, 1)
                        GL.Vertex2((618 * Principal.ScaleFactorX) + (130 * Principal.factor), 710 * Principal.ScaleFactorY)
                        GL.TexCoord2(1, 0)
                        GL.Vertex2((618 * Principal.ScaleFactorX) + (130 * Principal.factor), (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                        GL.TexCoord2(0, 0)
                        GL.Vertex2(618 * Principal.ScaleFactorX, (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                        GL.End()

                        GL.BindTexture(TextureTarget.Texture2D, Principal.icono_inclinacion_menos)
                        GL.Begin(BeginMode.Quads)
                        'panel  (4) Ocultar
                        GL.TexCoord2(0, 1)
                        GL.Vertex2(807 * Principal.ScaleFactorX, 710 * Principal.ScaleFactorY)
                        GL.TexCoord2(1, 1)
                        GL.Vertex2((807 * Principal.ScaleFactorX) + (130 * Principal.factor), 710 * Principal.ScaleFactorY)
                        GL.TexCoord2(1, 0)
                        GL.Vertex2((807 * Principal.ScaleFactorX) + (130 * Principal.factor), (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                        GL.TexCoord2(0, 0)
                        GL.Vertex2(807 * Principal.ScaleFactorX, (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                        GL.End()

                        GL.BindTexture(TextureTarget.Texture2D, Principal.icono_inclinacion_mas)
                        GL.Begin(BeginMode.Quads)
                        'panel 5 Corregir Offset
                        GL.TexCoord2(0, 1)
                        GL.Vertex2(996 * Principal.ScaleFactorX, 710 * Principal.ScaleFactorY)
                        GL.TexCoord2(1, 1)
                        GL.Vertex2((996 * Principal.ScaleFactorX) + (130 * Principal.factor), 710 * Principal.ScaleFactorY)
                        GL.TexCoord2(1, 0)
                        GL.Vertex2((996 * Principal.ScaleFactorX) + (130 * Principal.factor), (710 * Principal.ScaleFactorY) - (130 * Principal.factor))
                        GL.TexCoord2(0, 0)
                        GL.Vertex2(996 * Principal.ScaleFactorX, (710 * Principal.ScaleFactorY) - (130 * Principal.factor))

                        GL.End()
                        GL.Disable(EnableCap.AlphaTest)
                        GL.Disable(EnableCap.Texture2D)


                    End If
                Else
                    If Principal.monitor_siembra = Principal.autorizacion_monitor Then
                        If Principal.sembradora.dispara_alarmas = True And ((Principal.sembradora.ver_las_alarmas = True And Principal.sembradora.hay_alarmas = True) Or (Principal.sembradora.ver_las_alertas = True And Principal.sembradora.hay_alertas = True)) Then
                            If Principal.detalle_sensor = True Then
                                GL.Vertex2(310 * Principal.ScaleFactorX, 400 * Principal.ScaleFactorY)
                                GL.Vertex2(1056 * Principal.ScaleFactorX, 400 * Principal.ScaleFactorY)
                                GL.Vertex2(1056 * Principal.ScaleFactorX, 220 * Principal.ScaleFactorY)
                                GL.Vertex2(310 * Principal.ScaleFactorX, 220 * Principal.ScaleFactorY)
                            Else
                                GL.Vertex2(310 * Principal.ScaleFactorX, 600 * Principal.ScaleFactorY)
                                GL.Vertex2(1056 * Principal.ScaleFactorX, 600 * Principal.ScaleFactorY)
                                GL.Vertex2(1056 * Principal.ScaleFactorX, 420 * Principal.ScaleFactorY)
                                GL.Vertex2(310 * Principal.ScaleFactorX, 420 * Principal.ScaleFactorY)
                            End If
                        End If
                        If Principal.detalle_sensor = True Then
                            If Principal.sembradora.ver_panel_de_indicadores = True Then
                                'dibuja un panel negro para el detalle de cada surco
                                GL.Vertex2(310 * Principal.ScaleFactorX, 600 * Principal.ScaleFactorY)
                                GL.Vertex2(1056 * Principal.ScaleFactorX, 600 * Principal.ScaleFactorY)
                                GL.Vertex2(1056 * Principal.ScaleFactorX, 500 * Principal.ScaleFactorY)
                                GL.Vertex2(310 * Principal.ScaleFactorX, 500 * Principal.ScaleFactorY)
                                'dibuja el panel de chorrillo/planteo (colores blue para chorrillo / violet para planteo)
                                If Principal.sembradora.sensor_planteo(Principal.detalle_numero) = True Then
                                    GL.Color4(Color.FromArgb(125, Color.Violet))
                                Else
                                    GL.Color4(Color.FromArgb(125, Color.Blue))
                                End If
                                GL.Vertex2(852 * Principal.ScaleFactorX, 590 * Principal.ScaleFactorY)
                                GL.Vertex2(944 * Principal.ScaleFactorX, 590 * Principal.ScaleFactorY)
                                GL.Vertex2(944 * Principal.ScaleFactorX, 510 * Principal.ScaleFactorY)
                                GL.Vertex2(852 * Principal.ScaleFactorX, 510 * Principal.ScaleFactorY)
                                'dibuja el panel de activacion (red para inactivo / green para activo)
                                If Principal.sembradora.sensor_siembra_activo(Principal.detalle_numero) = True Then
                                    GL.Color4(Color.FromArgb(125, Color.Green))
                                Else
                                    GL.Color4(Color.FromArgb(125, Color.Red))
                                End If

                                GL.Vertex2(954 * Principal.ScaleFactorX, 590 * Principal.ScaleFactorY)
                                GL.Vertex2(1046 * Principal.ScaleFactorX, 590 * Principal.ScaleFactorY)
                                GL.Vertex2(1046 * Principal.ScaleFactorX, 510 * Principal.ScaleFactorY)
                                GL.Vertex2(954 * Principal.ScaleFactorX, 510 * Principal.ScaleFactorY)
                                GL.Color4(Color.FromArgb(125, Color.Black))
                            End If
                        End If
                        'dibuja un panel negro a todo lo ancho, y dibuja las barritas indicadoras
                        If Principal.sembradora.ver_panel_de_indicadores = True Then
                            GL.Vertex2(10 * Principal.ScaleFactorX, 760 * Principal.ScaleFactorY)
                            GL.Vertex2(1356 * Principal.ScaleFactorX, 760 * Principal.ScaleFactorY)
                            GL.Vertex2(1356 * Principal.ScaleFactorX, 620 * Principal.ScaleFactorY)
                            GL.Vertex2(10 * Principal.ScaleFactorX, 620 * Principal.ScaleFactorY)
                            'diuja las barritas indicadoras



                            'Cada indicador tiene que tener la altura acorde al valor de su cuerpo
                            For los_indicadores As Integer = 8 To (8 * Principal.sembradora.cantidad_cuerpos) Step 8
                                Try
                                    'Acá tiene que poner el color de la barrita
                                    GL.Color4(Color.FromArgb(50, Color.DarkGray))
                                    GL.Vertex2(indicadores(los_indicadores - 7), indicadores(los_indicadores - 6))
                                    GL.Vertex2(indicadores(los_indicadores - 5), indicadores(los_indicadores - 4))
                                    GL.Vertex2(indicadores(los_indicadores - 3), indicadores(los_indicadores - 2))
                                    GL.Vertex2(indicadores(los_indicadores - 1), indicadores(los_indicadores - 0))
                                    'Acá tiene que poner el color de acuerdo al estado del sensor
                                    'pone los colores para los indicadores de semillas x metro
                                    If Principal.semuestra = 0 Then
                                        If Principal.sembradora.indice_estado_del_sensor(los_indicadores / 8) = "0" Then
                                            GL.Color4(Color.FromArgb(255, Color.Black))
                                        End If
                                        If Principal.sembradora.indice_estado_del_sensor(los_indicadores / 8) = "1" Then
                                            GL.Color4(Color.FromArgb(255, Color.LawnGreen))
                                        End If
                                        If Principal.sembradora.indice_estado_del_sensor(los_indicadores / 8) = "2" Or Principal.sembradora.indice_estado_del_sensor(los_indicadores / 8) = "3" Then
                                            GL.Color4(Color.FromArgb(255, Color.Yellow))
                                        End If
                                        If Principal.sembradora.indice_estado_del_sensor(los_indicadores / 8) = "4" Or Principal.sembradora.indice_estado_del_sensor(los_indicadores / 8) = "5" Then
                                            GL.Color4(Color.FromArgb(255, Color.Red))
                                        End If
                                    End If

                                    'pone los colores para los indicadores de indice c
                                    If Principal.semuestra = 1 Then
                                        If IsNumeric(CDbl(Principal.sembradora.indice_c(los_indicadores / 8))) Then
                                            If CDbl(Principal.sembradora.indice_c(los_indicadores / 8)) > 0 Then
                                                If (CDbl(Principal.sembradora.indice_c(los_indicadores / 8))) >= Principal.sembradora.alarma_indice_de_calidad_de_siembra_porcentaje Then
                                                    GL.Color4(Color.FromArgb(255, Color.Red))
                                                Else
                                                    If (CDbl(Principal.sembradora.indice_c(los_indicadores / 8))) >= Principal.sembradora.alerta_indice_de_calidad_de_siembra_porcentaje Then
                                                        GL.Color4(Color.FromArgb(255, Color.Yellow))
                                                    Else
                                                        GL.Color4(Color.FromArgb(255, Color.LawnGreen))
                                                    End If
                                                End If
                                            End If
                                        End If
                                    End If

                                    'pone los colores para los indicadores de fallos
                                    If Principal.semuestra = 2 Then
                                        If IsNumeric(CDbl(Principal.sembradora.indice_m(los_indicadores / 8))) Then
                                            If CDbl(Principal.sembradora.indice_m(los_indicadores / 8)) > 0 Then
                                                If (CDbl(Principal.sembradora.indice_m(los_indicadores / 8))) >= Principal.sembradora.alarma_indice_de_fallos_porcentaje Then
                                                    GL.Color4(Color.FromArgb(255, Color.Red))
                                                Else
                                                    If (CDbl(Principal.sembradora.indice_m(los_indicadores / 8))) >= Principal.sembradora.alerta_indice_de_fallos_porcentaje Then
                                                        GL.Color4(Color.FromArgb(255, Color.Yellow))
                                                    Else
                                                        GL.Color4(Color.FromArgb(255, Color.LawnGreen))
                                                    End If
                                                End If
                                            End If
                                        End If
                                    End If

                                    'pone los colores para los indicadores de multiples
                                    If Principal.semuestra = 3 Then
                                        If IsNumeric(CDbl(Principal.sembradora.indice_d(los_indicadores / 8))) Then
                                            If CDbl(Principal.sembradora.indice_d(los_indicadores / 8)) > 0 Then
                                                If (CDbl(Principal.sembradora.indice_d(los_indicadores / 8))) >= Principal.sembradora.alarma_indice_de_multiples_porcentaje Then
                                                    GL.Color4(Color.FromArgb(255, Color.Red))
                                                Else
                                                    If (CDbl(Principal.sembradora.indice_d(los_indicadores / 8))) >= Principal.sembradora.alerta_indice_de_multiples_porcentaje Then
                                                        GL.Color4(Color.FromArgb(255, Color.Yellow))
                                                    Else
                                                        GL.Color4(Color.FromArgb(255, Color.LawnGreen))
                                                    End If
                                                End If
                                            End If
                                        End If
                                    End If
                                    '
                                    Dim nivel As Integer
                                    If Principal.alto_indicador = 110 Then
                                        nivel = 45
                                        If Principal.sembradora.sensor_siembra_activo(los_indicadores / 8) = False Or Principal.sembradora.indice_estado_del_sensor(los_indicadores / 8) = "7" Then
                                            nivel = 22
                                            GL.Color4(Color.FromArgb(50, Color.DarkGray))
                                        Else
                                            If Principal.sembradora.sensor_planteo(los_indicadores / 8) = True Then
                                                'muestra semillas x metro
                                                If Principal.semuestra = 0 Then
                                                    nivel = nivel * (1 + (((CDbl(Principal.sembradora.semillas_metro(los_indicadores / 8)) - Principal.sembradora.semillas_prescriptas_surco(los_indicadores / 8)) / Principal.sembradora.semillas_prescriptas_surco(los_indicadores / 8))))
                                                End If
                                                'muestra indice c
                                                If Principal.semuestra = 1 Then

                                                    If IsNumeric(CDbl(Principal.sembradora.indice_c(los_indicadores / 8))) Then
                                                        If CDbl(Principal.sembradora.indice_c(los_indicadores / 8)) > 0 Then
                                                            nivel = ((CDbl(Principal.sembradora.indice_c(los_indicadores / 8)) / 100) * 90)
                                                        Else
                                                            nivel = 0
                                                        End If
                                                    Else
                                                        nivel = 0
                                                    End If
                                                End If
                                                'muestra fallos
                                                If Principal.semuestra = 2 Then

                                                    If IsNumeric(CDbl(Principal.sembradora.indice_m(los_indicadores / 8))) Then
                                                        If CDbl(Principal.sembradora.indice_m(los_indicadores / 8)) > 0 Then
                                                            nivel = ((CDbl(Principal.sembradora.indice_m(los_indicadores / 8)) / 100) * 90)
                                                        Else
                                                            nivel = 0
                                                        End If
                                                    Else
                                                        nivel = 0
                                                    End If
                                                End If
                                                'muestra muliples
                                                If Principal.semuestra = 3 Then

                                                    If IsNumeric(CDbl(Principal.sembradora.indice_d(los_indicadores / 8))) Then
                                                        If CDbl(Principal.sembradora.indice_d(los_indicadores / 8)) > 0 Then
                                                            nivel = ((CDbl(Principal.sembradora.indice_d(los_indicadores / 8)) / 100) * 90)
                                                        Else
                                                            nivel = 0
                                                        End If
                                                    Else
                                                        nivel = 0
                                                    End If
                                                End If
                                                nivel = nivel + 20
                                                If nivel < 24 Then nivel = 24
                                                If nivel > 106 Then nivel = 106
                                            Else
                                                nivel = 65
                                                If CDbl(Principal.sembradora.semillas_metro(los_indicadores / 8)) > 0 Then
                                                    GL.Color4(Color.FromArgb(255, Color.GreenYellow))
                                                Else
                                                    GL.Color4(Color.FromArgb(255, Color.Red))
                                                End If
                                            End If
                                        End If
                                        'altura = 110
                                        'nivel = 65
                                        '-20 es 0 (o -100%), -65 es semillas prescriptas y -110 es +100%

                                        GL.Vertex2(indicadores(los_indicadores - 7) + 1, indicadores(los_indicadores - 6) - (nivel - 4))
                                        GL.Vertex2(indicadores(los_indicadores - 5) - 1, indicadores(los_indicadores - 4) - (nivel - 4))
                                        If Principal.sembradora.ver_barras = False Then
                                            'Hace la línea
                                            GL.Vertex2(indicadores(los_indicadores - 3) - 1, indicadores(los_indicadores - 6) - (nivel + 4))
                                            GL.Vertex2(indicadores(los_indicadores - 1) + 1, indicadores(los_indicadores - 4) - (nivel + 4))
                                        Else
                                            'hace la barrita completa
                                            GL.Vertex2(indicadores(los_indicadores - 3) - 1, indicadores(los_indicadores - 6) - (20))
                                            GL.Vertex2(indicadores(los_indicadores - 1) + 1, indicadores(los_indicadores - 4) - (20))
                                        End If
                                    Else
                                        nivel = 20
                                        If Principal.sembradora.sensor_siembra_activo(los_indicadores / 8) = False Or Principal.sembradora.indice_estado_del_sensor(los_indicadores / 8) = "7" Then
                                            nivel = 22
                                            GL.Color4(Color.FromArgb(50, Color.DarkGray))
                                        Else
                                            If Principal.sembradora.sensor_planteo(los_indicadores / 8) = True Then

                                                'muestra semillas x metro
                                                If Principal.semuestra = 0 Then
                                                    nivel = nivel * (1 + (((CDbl(Principal.sembradora.semillas_metro(los_indicadores / 8)) - Principal.sembradora.semillas_prescriptas_surco(los_indicadores / 8)) / Principal.sembradora.semillas_prescriptas_surco(los_indicadores / 8))))
                                                End If
                                                'muestra indice c
                                                If Principal.semuestra = 1 Then

                                                    If IsNumeric(CDbl(Principal.sembradora.indice_c(los_indicadores / 8))) Then
                                                        If CDbl(Principal.sembradora.indice_c(los_indicadores / 8)) > 0 Then
                                                            nivel = ((CDbl(Principal.sembradora.indice_c(los_indicadores / 8)) / 100) * 40)
                                                        Else
                                                            nivel = 0
                                                        End If
                                                    Else
                                                        nivel = 0
                                                    End If
                                                End If
                                                'muestra fallos
                                                If Principal.semuestra = 2 Then

                                                    If IsNumeric(CDbl(Principal.sembradora.indice_m(los_indicadores / 8))) Then
                                                        If CDbl(Principal.sembradora.indice_m(los_indicadores / 8)) > 0 Then
                                                            nivel = ((CDbl(Principal.sembradora.indice_m(los_indicadores / 8)) / 100) * 40)
                                                        Else
                                                            nivel = 0
                                                        End If
                                                    Else
                                                        nivel = 0
                                                    End If
                                                End If
                                                'muestra muliples
                                                If Principal.semuestra = 3 Then

                                                    If IsNumeric(CDbl(Principal.sembradora.indice_d(los_indicadores / 8))) Then
                                                        If CDbl(Principal.sembradora.indice_d(los_indicadores / 8)) > 0 Then
                                                            nivel = ((CDbl(Principal.sembradora.indice_d(los_indicadores / 8)) / 100) * 40)
                                                        Else
                                                            nivel = 0
                                                        End If
                                                    Else
                                                        nivel = 0
                                                    End If
                                                End If
                                                nivel = nivel + 20
                                                If nivel < 22 Then nivel = 22
                                                If nivel > 58 Then nivel = 58
                                            Else
                                                nivel = 42
                                                If CDbl(Principal.sembradora.semillas_metro(los_indicadores / 8)) > 0 Then
                                                    GL.Color4(Color.FromArgb(255, Color.GreenYellow))
                                                Else
                                                    GL.Color4(Color.FromArgb(255, Color.Red))
                                                End If
                                            End If
                                        End If
                                        'hasta aca los indicadores de semillas


                                        'altura 60
                                        'nivel = 40
                                        '-20 es 0 (o -100%), -45 es semillas prescriptas y 0 es +100%
                                        GL.Vertex2(indicadores(los_indicadores - 7) + 1, indicadores(los_indicadores - 6) - (nivel - 2))
                                        GL.Vertex2(indicadores(los_indicadores - 5) - 1, indicadores(los_indicadores - 4) - (nivel - 2))
                                        If Principal.sembradora.ver_barras = False Then
                                            'Hace la línea
                                            GL.Vertex2(indicadores(los_indicadores - 3) - 1, indicadores(los_indicadores - 6) - (nivel + 2))
                                            GL.Vertex2(indicadores(los_indicadores - 1) + 1, indicadores(los_indicadores - 4) - (nivel + 2))
                                        Else
                                            'hace la barra completa
                                            GL.Vertex2(indicadores(los_indicadores - 3) - 1, indicadores(los_indicadores - 6) - (20))
                                            GL.Vertex2(indicadores(los_indicadores - 1) + 1, indicadores(los_indicadores - 4) - (20))
                                        End If
                                    End If
                                    nivel = Nothing
                                    'dibuja el cuadradio de fondo del numero de la barrita
                                    If Principal.sembradora.sensor_planteo(los_indicadores / 8) = True Then
                                        GL.Color4(Color.FromArgb(125, Color.Black))
                                    Else
                                        GL.Color4(Color.FromArgb(125, Color.Blue))
                                    End If
                                    GL.Vertex2(indicadores(los_indicadores - 7), indicadores(los_indicadores - 6))
                                    GL.Vertex2(indicadores(los_indicadores - 5), indicadores(los_indicadores - 4))
                                    GL.Vertex2(indicadores(los_indicadores - 3), indicadores(los_indicadores - 6) - 20)
                                    GL.Vertex2(indicadores(los_indicadores - 1), indicadores(los_indicadores - 4) - 20)
                                Catch
                                End Try
                            Next

                        End If
                    End If
                End If
                GL.End()
                'GL.Disable(EnableCap.CullFace)
                GL.Disable(EnableCap.DepthTest)
                'GoTo vb2012
                QFont.Begin()
                If Principal.sembradora.ver_panel_de_indicadores = True Then
                    'Número en la barra indicadora
                    If Principal.monitor_siembra = Principal.autorizacion_monitor And Principal.menu_visible = False Then
                        For los_indicadores As Integer = 8 To (8 * Principal.sembradora.cantidad_cuerpos) Step 8
                            pos.X = indicadores(los_indicadores - 7) + 10
                            pos.Y = indicadores(los_indicadores - 6) - 17
                            Principal.letras4.Print(Format((los_indicadores / 8), "00"), QFontAlignment.Centre, pos)
                        Next

                        If Principal.detalle_sensor = True Then
                            If Principal.sembradora.sensor_planteo(Principal.detalle_numero) = True Then
                                'nombre del surco
                                pos.X = 585 * Principal.ScaleFactorX
                                pos.Y = 505 * Principal.ScaleFactorY
                                Principal.letras2.Print("Datos del sensor: " & Format(Principal.detalle_numero, "00") & "  -  Estado: Normal", QFontAlignment.Centre, pos)
                                'semillas prescriptas
                                pos.X = 365 * Principal.ScaleFactorX
                                pos.Y = 532 * Principal.ScaleFactorY
                                Principal.letras4.Print("Prescrip.", QFontAlignment.Centre, pos)
                                pos.X = 365 * Principal.ScaleFactorX
                                pos.Y = 555 * Principal.ScaleFactorY
                                Principal.numeros2.Print(Format(Principal.sembradora.semillas_prescriptas_surco(Principal.detalle_numero), "00.0"), QFontAlignment.Centre, pos)
                                'semillas x metro
                                pos.X = 460 * Principal.ScaleFactorX
                                pos.Y = 532 * Principal.ScaleFactorY
                                Principal.letras4.Print("Sem. x m.", QFontAlignment.Centre, pos)
                                pos.X = 460 * Principal.ScaleFactorX
                                pos.Y = 555 * Principal.ScaleFactorY
                                'Principal.numeros2.Print(Principal.sembradora.semillas_metro(Principal.detalle_numero), QFontAlignment.Centre, pos)
                            Principal.numeros2.Print(Principal.sembradora.semillas_metro(Principal.detalle_numero), QFontAlignment.Centre, pos)
                                'semillas simples
                                pos.X = 555 * Principal.ScaleFactorX
                                pos.Y = 532 * Principal.ScaleFactorY
                                Principal.letras4.Print("Simples", QFontAlignment.Centre, pos)
                                pos.X = 555 * Principal.ScaleFactorX
                                pos.Y = 555 * Principal.ScaleFactorY
                                Principal.numeros2.Print(Principal.sembradora.indice_a(Principal.detalle_numero), QFontAlignment.Centre, pos)
                                'semillas multiples
                                pos.X = 637 * Principal.ScaleFactorX
                                pos.Y = 532 * Principal.ScaleFactorY
                                Principal.letras4.Print("Multiples", QFontAlignment.Centre, pos)
                                pos.X = 637 * Principal.ScaleFactorX
                                pos.Y = 555 * Principal.ScaleFactorY
                                Principal.numeros2.Print(Principal.sembradora.indice_d(Principal.detalle_numero), QFontAlignment.Centre, pos)
                                'semillas fallidas
                                pos.X = 719 * Principal.ScaleFactorX
                                pos.Y = 532 * Principal.ScaleFactorY
                                Principal.letras4.Print("Fallidas", QFontAlignment.Centre, pos)
                                pos.X = 719 * Principal.ScaleFactorX
                                pos.Y = 555 * Principal.ScaleFactorY
                                Principal.numeros2.Print(Principal.sembradora.indice_m(Principal.detalle_numero), QFontAlignment.Centre, pos)
                                'Indice C
                                pos.X = 802 * Principal.ScaleFactorX
                                pos.Y = 532 * Principal.ScaleFactorY
                                Principal.letras4.Print("Indice C", QFontAlignment.Centre, pos)
                                pos.X = 802 * Principal.ScaleFactorX
                                pos.Y = 555 * Principal.ScaleFactorY
                                Principal.numeros2.Print(Principal.sembradora.indice_c(Principal.detalle_numero), QFontAlignment.Centre, pos)
                                'indice C
                                'pos.X = 908
                                'pos.Y = 532
                                'Principal.letras4.Print("Indice C", QFontAlignment.Centre, pos)
                                'pos.X = 908
                                'pos.Y = 555
                                'Principal.numeros2.Print("00.0", QFontAlignment.Centre, pos)
                                pos.X = 898 * Principal.ScaleFactorX
                                pos.Y = 541 * Principal.ScaleFactorY
                                If Principal.sembradora.sensor_planteo(Principal.detalle_numero) = True Then
                                    Principal.letras4.Print("Planteo", QFontAlignment.Centre, pos)
                                Else
                                    Principal.letras4.Print("Chorrillo", QFontAlignment.Centre, pos)
                                End If
                                'estado del sensor
                                pos.X = 1000 * Principal.ScaleFactorX
                                pos.Y = 541 * Principal.ScaleFactorY
                                If Principal.sembradora.sensor_siembra_activo(Principal.detalle_numero) = True Then
                                    Principal.letras4.Print("Activo", QFontAlignment.Centre, pos)
                                Else
                                    Principal.letras4.Print("Inactivo", QFontAlignment.Centre, pos)
                                End If

                                'pos.X = 998
                                'pos.Y = 564
                                'Principal.letras2.Print("Normal", QFontAlignment.Centre, pos)
                            Else
                                'EL SENSOR ESTÁ TRABAJANDO A CHORRILLO
                                'nombre del surco
                                pos.X = 585 * Principal.ScaleFactorX
                                pos.Y = 505 * Principal.ScaleFactorY
                                Principal.letras2.Print("Datos del sensor: " & Format(Principal.detalle_numero, "00") & "  -  Estado: Chorrillo", QFontAlignment.Centre, pos)
                                'semillas prescriptas
                                pos.X = 365 * Principal.ScaleFactorX
                                pos.Y = 532 * Principal.ScaleFactorY
                                Principal.letras4.Print("Prescrip.", QFontAlignment.Centre, pos)
                                pos.X = 365 * Principal.ScaleFactorX
                                pos.Y = 555 * Principal.ScaleFactorY
                                Principal.numeros2.Print("00.0", QFontAlignment.Centre, pos)
                                'semillas x metro
                                pos.X = 460 * Principal.ScaleFactorX
                                pos.Y = 532 * Principal.ScaleFactorY
                                Principal.letras4.Print("Sem. x m.", QFontAlignment.Centre, pos)
                                pos.X = 460 * Principal.ScaleFactorX
                                pos.Y = 555 * Principal.ScaleFactorY
                                'Principal.numeros2.Print(Principal.sembradora.semillas_metro(Principal.detalle_numero), QFontAlignment.Centre, pos)
                                Principal.numeros2.Print("00.0", QFontAlignment.Centre, pos)
                                'semillas simples
                                pos.X = 555 * Principal.ScaleFactorX
                                pos.Y = 532 * Principal.ScaleFactorY
                                Principal.letras4.Print("Simples", QFontAlignment.Centre, pos)
                                pos.X = 555 * Principal.ScaleFactorX
                                pos.Y = 555 * Principal.ScaleFactorY
                                Principal.numeros2.Print("00.0", QFontAlignment.Centre, pos)
                                'semillas multiples
                                pos.X = 637 * Principal.ScaleFactorX
                                pos.Y = 532 * Principal.ScaleFactorY
                                Principal.letras4.Print("Multiples", QFontAlignment.Centre, pos)
                                pos.X = 637 * Principal.ScaleFactorX
                                pos.Y = 555 * Principal.ScaleFactorY
                                Principal.numeros2.Print("00.0", QFontAlignment.Centre, pos)
                                'semillas fallidas
                                pos.X = 719 * Principal.ScaleFactorX
                                pos.Y = 532 * Principal.ScaleFactorY
                                Principal.letras4.Print("Fallidas", QFontAlignment.Centre, pos)
                                pos.X = 719 * Principal.ScaleFactorX
                                pos.Y = 555 * Principal.ScaleFactorY
                                Principal.numeros2.Print("00.0", QFontAlignment.Centre, pos)
                                'Indice C
                                pos.X = 802 * Principal.ScaleFactorX
                                pos.Y = 532 * Principal.ScaleFactorY
                                Principal.letras4.Print("Indice C", QFontAlignment.Centre, pos)
                                pos.X = 802 * Principal.ScaleFactorX
                                pos.Y = 555 * Principal.ScaleFactorY
                                Principal.numeros2.Print("00.0", QFontAlignment.Centre, pos)
                                'indice C
                                'pos.X = 908
                                'pos.Y = 532
                                'Principal.letras4.Print("Indice C", QFontAlignment.Centre, pos)
                                'pos.X = 908
                                'pos.Y = 555
                                'Principal.numeros2.Print("00.0", QFontAlignment.Centre, pos)
                                pos.X = 898 * Principal.ScaleFactorX
                                pos.Y = 541 * Principal.ScaleFactorY
                                If Principal.sembradora.sensor_planteo(Principal.detalle_numero) = True Then
                                    Principal.letras4.Print("Planteo", QFontAlignment.Centre, pos)
                                Else
                                    Principal.letras4.Print("Chorrillo", QFontAlignment.Centre, pos)
                                End If
                                'estado del sensor
                                pos.X = 1000 * Principal.ScaleFactorX
                                pos.Y = 541 * Principal.ScaleFactorY
                                If Principal.sembradora.sensor_siembra_activo(Principal.detalle_numero) = True Then
                                    Principal.letras4.Print("Activo", QFontAlignment.Centre, pos)
                                Else
                                    Principal.letras4.Print("Inactivo", QFontAlignment.Centre, pos)
                                End If

                                'pos.X = 998
                                'pos.Y = 564
                                'Principal.letras2.Print("Normal", QFontAlignment.Centre, pos)
                            End If
                        End If
                    End If
                End If
                'Panel izquierdo velocidad
                pos.X = 155 * Principal.ScaleFactorX
                pos.Y = 90 * Principal.ScaleFactorY
                'corrobora las alarmas de velocidad
                Principal.numeros.Options.Colour = Color.GreenYellow
                If Principal.monitor_siembra = Principal.autorizacion_monitor And Principal.menu_visible = False And Principal.sembradora.sembrando = True Then
                    If Principal.sembradora.velocidad_del_gps > 0 Then
                        If Principal.sembradora.vel_minima_activada = True Then
                            If Principal.sembradora.velocidad_del_gps * 0.036 < Principal.sembradora.vel_minima Then
                                Principal.numeros.Options.Colour = Color.Red
                            End If
                        End If
                        If Principal.sembradora.vel_maxima_activada = True Then
                            If Principal.sembradora.velocidad_del_gps * 0.036 > Principal.sembradora.vel_maxima Then
                                Principal.numeros.Options.Colour = Color.Red
                            End If
                        End If
                    End If
                End If
                If Principal.monitor_siembra <> Principal.autorizacion_monitor Then
                    If Principal.gps.velocidad_Kmh > 0 Then
                        If Principal.velocidad_minima_activada = True Then
                            If Principal.gps.velocidad_Kmh < Principal.velocidad_minima Then
                                Principal.numeros.Options.Colour = Color.Red
                            End If
                        End If
                        If Principal.velocidad_maxima_activada = True Then
                            If Principal.gps.velocidad_Kmh > Principal.velocidad_maxima Then
                                Principal.numeros.Options.Colour = Color.Red
                            End If
                        End If
                    End If
                End If
                If Principal.gps.velocidad_Kmh > 0.5 Then
                    Principal.numeros.Print(Format(Principal.gps.velocidad_Kmh, "0.00"), QFontAlignment.Centre, pos)
                Else
                    Principal.numeros.Print("0.00", QFontAlignment.Centre, pos)
                End If
                Principal.numeros.Options.Colour = Color.GreenYellow
            If Ypixels <> 728 Then
                pos.X = 70 * Principal.ScaleFactorX
            Else
                pos.X = 85 * Principal.ScaleFactorX
            End If
            pos.Y = 55 * Principal.ScaleFactorY
            Principal.letras.Print("Velocidad", QFontAlignment.Centre, pos)
            pos.X = 270 * Principal.ScaleFactorX
            pos.Y = 175 * Principal.ScaleFactorY
            Principal.letras2.Print("Km./h.", QFontAlignment.Centre, pos)

            'Panel derecho hectareas trabajadas
            pos.X = 1211 * Principal.ScaleFactorX
            pos.Y = 90 * Principal.ScaleFactorY
            Principal.numeros.Print(Format(Principal.workArea, "0.00"), QFontAlignment.Centre, pos)
            If Ypixels <> 728 Then
                pos.X = 1260 * Principal.ScaleFactorX
            Else
                pos.X = 1235 * Principal.ScaleFactorX
            End If
            pos.Y = 55 * Principal.ScaleFactorY
            Principal.letras.Print("Area Trabajada", QFontAlignment.Centre, pos)
            pos.X = 1090 * Principal.ScaleFactorX
            pos.Y = 175 * Principal.ScaleFactorY
            Principal.letras2.Print("Has.", QFontAlignment.Centre, pos)

            'PRUEBAAAAAAAAAAAAAAAAAAAAAAAAAAA
            'pos.X = 500 * Principal.ScaleFactorX
            'pos.Y = 90 * Principal.ScaleFactorY
            'Principal.letras2.Print("Cortado: " & Principal.cortado, QFontAlignment.Left, pos)

            'pos.X = 500 * Principal.ScaleFactorX
            'pos.Y = 190 * Principal.ScaleFactorY
            'Principal.letras2.Print("Angulo correccion: " & (Principal.direc2), QFontAlignment.Left, pos)
            'pos.X = 500 * Principal.ScaleFactorX
            'pos.Y = 230 * Principal.ScaleFactorY
            'Principal.letras2.Print("Angulo Direccion: " & Principal.angulo_direccion, QFontAlignment.Left, pos)
            'pos.X = 500 * Principal.ScaleFactorX
            'pos.Y = 270 * Principal.ScaleFactorY
            'Principal.letras2.Print("Angulo hacia donde: " & Principal.direc, QFontAlignment.Left, pos)

            'FIN PRUEBAAAAAAAAAAAAAAAAAAAAAAA

            If Principal.menu_visible = False And Principal.monitor_siembra = Principal.autorizacion_monitor Then
                'escribe los 4 paneles de siembra

                '2° Panel izquierdo
                If Principal.sembradora.ver_panel_semillas_por_metro = True Then
                    pos.X = 155 * Principal.ScaleFactorX
                    pos.Y = 225 * Principal.ScaleFactorY
                    If Principal.semuestra = 0 Then Principal.letras2.Options.Colour = Color.LawnGreen
                    Principal.letras2.Print("Semillas por metro", QFontAlignment.Centre, pos)
                    Principal.letras2.Options.Colour = Color.White

                    pos.X = 155 * Principal.ScaleFactorX
                    pos.Y = 247 * Principal.ScaleFactorY
                    Principal.letras2.Print("Promedio", QFontAlignment.Centre, pos)

                    pos.X = 155 * Principal.ScaleFactorX
                    pos.Y = 270 * Principal.ScaleFactorY



                    If IsNumeric(CDbl(Principal.sembradora.semillas_x_metro_maquina)) Then
                        If CDbl(Principal.sembradora.semillas_x_metro_maquina) > 0 Then
                            If Principal.sembradora.variable_habilitada = False Then
                                'acá calcula el estado del sensor
                                Dim diferencia As Double = ((CDbl(Principal.sembradora.semillas_x_metro_maquina) - CDbl(Principal.sembradora.semillas_prescriptas)) * 100 / CDbl(Principal.sembradora.semillas_x_metro_maquina))
                                'si está entre el -20% y el 20%, lo considera normal
                                If diferencia > -Principal.sembradora.alerta_semillas_por_metro_porcentaje And diferencia < Principal.sembradora.alerta_semillas_por_metro_porcentaje Then Principal.numeros.Options.Colour = Color.GreenYellow
                                'aviso alto
                                If diferencia >= Principal.sembradora.alerta_semillas_por_metro_porcentaje And diferencia < Principal.sembradora.alarma_semillas_por_metro_porcentaje Then Principal.numeros.Options.Colour = Color.Yellow
                                'aviso bajo
                                If diferencia <= -Principal.sembradora.alerta_semillas_por_metro_porcentaje And diferencia > -Principal.sembradora.alarma_semillas_por_metro_porcentaje Then Principal.numeros.Options.Colour = Color.Yellow
                                'alarma alto
                                If diferencia >= Principal.sembradora.alarma_semillas_por_metro_porcentaje Then Principal.numeros.Options.Colour = Color.Red
                                'alarma bajo
                                'pongo el valor tambien n 4 para faccilitar la graficacion
                                If diferencia <= -Principal.sembradora.alarma_semillas_por_metro_porcentaje Then Principal.numeros.Options.Colour = Color.Red
                                diferencia = Nothing
                            Else
                                Principal.numeros.Options.Colour = Color.GreenYellow
                            End If
                            Principal.numeros.Print(Principal.sembradora.semillas_x_metro_maquina, QFontAlignment.Centre, pos)
                        Else
                            Principal.numeros.Options.Colour = Color.GreenYellow
                            Principal.numeros.Print("00.00", QFontAlignment.Centre, pos)
                        End If
                    Else
                        Principal.numeros.Options.Colour = Color.GreenYellow
                        Principal.numeros.Print("00.00", QFontAlignment.Centre, pos)
                    End If
                    Principal.numeros.Options.Colour = Color.GreenYellow

                    pos.X = 48 * Principal.ScaleFactorX
                    pos.Y = 330 * Principal.ScaleFactorY
                    Principal.letras2.Print("Min. " & Principal.sembradora.menor_cuerpo_semillas_por_metro_maquina, QFontAlignment.Centre, pos)

                    pos.X = 70 * Principal.ScaleFactorX
                    pos.Y = 355 * Principal.ScaleFactorY
                    If IsNumeric(CDbl(Principal.sembradora.menor_semillas_x_metro_maquina)) Then
                        If CDbl(Principal.sembradora.menor_semillas_x_metro_maquina) > 0 Or Principal.sembradora.indice_estado_del_sensor(CDbl(Principal.sembradora.menor_cuerpo_semillas_por_metro_maquina)) <> 7 Then
                            'acá calcula el estado del sensor
                            Dim diferencia As Double = ((CDbl(Principal.sembradora.menor_semillas_x_metro_maquina) - CDbl(Principal.sembradora.semillas_prescriptas_surco(CDbl(Principal.sembradora.menor_cuerpo_semillas_por_metro_maquina)))) * 100 / CDbl(Principal.sembradora.menor_semillas_x_metro_maquina))
                            'si está entre el -20% y el 20%, lo considera normal
                            If diferencia > -Principal.sembradora.alerta_semillas_por_metro_porcentaje And diferencia < Principal.sembradora.alerta_semillas_por_metro_porcentaje Then Principal.numeros2.Options.Colour = Color.GreenYellow
                            'aviso alto
                            If diferencia >= Principal.sembradora.alerta_semillas_por_metro_porcentaje And diferencia < Principal.sembradora.alarma_semillas_por_metro_porcentaje Then Principal.numeros2.Options.Colour = Color.Yellow
                            'aviso bajo
                            If diferencia <= -Principal.sembradora.alerta_semillas_por_metro_porcentaje And diferencia > -Principal.sembradora.alarma_semillas_por_metro_porcentaje Then Principal.numeros2.Options.Colour = Color.Yellow
                            'alarma alto
                            If diferencia >= Principal.sembradora.alarma_semillas_por_metro_porcentaje Then Principal.numeros2.Options.Colour = Color.Red
                            'alarma bajo
                            'pongo el valor tambien n 4 para faccilitar la graficacion
                            If diferencia <= -Principal.sembradora.alarma_semillas_por_metro_porcentaje Then Principal.numeros2.Options.Colour = Color.Red
                            diferencia = Nothing
                            Principal.numeros2.Print(Principal.sembradora.menor_semillas_x_metro_maquina, QFontAlignment.Centre, pos)
                        Else
                            Principal.numeros2.Options.Colour = Color.GreenYellow
                            Principal.numeros2.Print("00.00", QFontAlignment.Centre, pos)
                        End If
                    Else
                        Principal.numeros2.Options.Colour = Color.GreenYellow
                        Principal.numeros2.Print("00.00", QFontAlignment.Centre, pos)
                    End If
                    Principal.numeros2.Options.Colour = Color.GreenYellow


                    pos.X = 261 * Principal.ScaleFactorX
                    pos.Y = 330 * Principal.ScaleFactorY
                    Principal.letras2.Print("Max. " & Principal.sembradora.mayor_cuerpo_semillas_por_metro_maquina, QFontAlignment.Centre, pos)

                    pos.X = 240 * Principal.ScaleFactorX
                    pos.Y = 355 * Principal.ScaleFactorY
                    If IsNumeric(CDbl(Principal.sembradora.mayor_semillas_x_metro_maquina)) Then
                        If CDbl(Principal.sembradora.mayor_semillas_x_metro_maquina) > 0 Or Principal.sembradora.indice_estado_del_sensor(CDbl(Principal.sembradora.mayor_cuerpo_semillas_por_metro_maquina)) <> 7 Then
                            'acá calcula el estado del sensor
                            Dim diferencia As Double = ((CDbl(Principal.sembradora.mayor_semillas_x_metro_maquina) - CDbl(Principal.sembradora.semillas_prescriptas_surco(CDbl(Principal.sembradora.mayor_cuerpo_semillas_por_metro_maquina)))) * 100 / CDbl(Principal.sembradora.mayor_semillas_x_metro_maquina))
                            'si está entre el -20% y el 20%, lo considera normal
                            If diferencia > -Principal.sembradora.alerta_semillas_por_metro_porcentaje And diferencia < Principal.sembradora.alerta_semillas_por_metro_porcentaje Then Principal.numeros2.Options.Colour = Color.GreenYellow
                            'aviso alto
                            If diferencia >= Principal.sembradora.alerta_semillas_por_metro_porcentaje And diferencia < Principal.sembradora.alarma_semillas_por_metro_porcentaje Then Principal.numeros2.Options.Colour = Color.Yellow
                            'aviso bajo
                            If diferencia <= -Principal.sembradora.alerta_semillas_por_metro_porcentaje And diferencia > -Principal.sembradora.alarma_semillas_por_metro_porcentaje Then Principal.numeros2.Options.Colour = Color.Yellow
                            'alarma alto
                            If diferencia >= Principal.sembradora.alarma_semillas_por_metro_porcentaje Then Principal.numeros2.Options.Colour = Color.Red
                            'alarma bajo
                            'pongo el valor tambien n 4 para faccilitar la graficacion
                            If diferencia <= -Principal.sembradora.alarma_semillas_por_metro_porcentaje Then Principal.numeros2.Options.Colour = Color.Red
                            diferencia = Nothing
                            Principal.numeros2.Print(Principal.sembradora.mayor_semillas_x_metro_maquina, QFontAlignment.Centre, pos)
                        Else
                            Principal.numeros2.Options.Colour = Color.GreenYellow
                            Principal.numeros2.Print("00.00", QFontAlignment.Centre, pos)
                        End If
                    Else
                        Principal.numeros2.Options.Colour = Color.GreenYellow
                        Principal.numeros2.Print("00.00", QFontAlignment.Centre, pos)
                    End If
                    Principal.numeros2.Options.Colour = Color.GreenYellow

                End If
                '2° Panel derecho
                If Principal.sembradora.ver_panel_indice_calidad_siembra Then
                    pos.X = 1211 * Principal.ScaleFactorX
                    pos.Y = 225 * Principal.ScaleFactorY
                    If Principal.semuestra = 1 Then Principal.letras2.Options.Colour = Color.LawnGreen
                    Principal.letras2.Print("Indice de Calidad de siembra", QFontAlignment.Centre, pos)
                    Principal.letras2.Options.Colour = Color.White

                    pos.X = 1211 * Principal.ScaleFactorX
                    pos.Y = 247 * Principal.ScaleFactorY
                    Principal.letras2.Print("% Promedio", QFontAlignment.Centre, pos)

                    pos.X = 1211 * Principal.ScaleFactorX
                    pos.Y = 270 * Principal.ScaleFactorY
                    If IsNumeric(CDbl(Principal.sembradora.ind_c_maquina)) Then
                        If CDbl(Principal.sembradora.ind_c_maquina) > 0 Or Principal.sembradora.sembrando = True Then
                            If Principal.sembradora.ind_c_maquina >= Principal.sembradora.alarma_indice_de_calidad_de_siembra_porcentaje Then
                                Principal.numeros.Options.Colour = Color.Red
                            Else
                                If Principal.sembradora.ind_c_maquina >= Principal.sembradora.alerta_indice_de_calidad_de_siembra_porcentaje Then
                                    Principal.numeros.Options.Colour = Color.Yellow
                                Else
                                    Principal.numeros.Options.Colour = Color.GreenYellow
                                End If
                            End If
                            Principal.numeros.Print(Principal.sembradora.ind_c_maquina, QFontAlignment.Centre, pos)
                        Else
                            Principal.numeros.Options.Colour = Color.GreenYellow
                            Principal.numeros.Print("00.0", QFontAlignment.Centre, pos)
                        End If
                    Else
                        Principal.numeros.Options.Colour = Color.GreenYellow
                        Principal.numeros.Print("00.0", QFontAlignment.Centre, pos)
                    End If
                    Principal.numeros.Options.Colour = Color.GreenYellow


                    pos.X = 1104 * Principal.ScaleFactorX
                    pos.Y = 330 * Principal.ScaleFactorY
                    Principal.letras2.Print("Min. " & Principal.sembradora.menor_cuerpo_ind_c_maquina, QFontAlignment.Centre, pos)

                    pos.X = 1126 * Principal.ScaleFactorX
                    pos.Y = 355 * Principal.ScaleFactorY
                    If IsNumeric(CDbl(Principal.sembradora.menor_ind_c_maquina)) Then
                        If CDbl(Principal.sembradora.menor_ind_c_maquina) > 0 Or Principal.sembradora.sembrando = True Then
                            If Principal.sembradora.menor_ind_c_maquina >= Principal.sembradora.alarma_indice_de_calidad_de_siembra_porcentaje Then
                                Principal.numeros2.Options.Colour = Color.Red
                            Else
                                If Principal.sembradora.menor_ind_c_maquina >= Principal.sembradora.alerta_indice_de_calidad_de_siembra_porcentaje Then
                                    Principal.numeros2.Options.Colour = Color.Yellow
                                Else
                                    Principal.numeros2.Options.Colour = Color.GreenYellow
                                End If
                            End If
                            Principal.numeros2.Print(Principal.sembradora.menor_ind_c_maquina, QFontAlignment.Centre, pos)
                        Else
                            Principal.numeros2.Options.Colour = Color.GreenYellow
                            Principal.numeros2.Print("00.0", QFontAlignment.Centre, pos)
                        End If
                    Else
                        Principal.numeros2.Options.Colour = Color.GreenYellow
                        Principal.numeros2.Print("00.0", QFontAlignment.Centre, pos)
                    End If
                    Principal.numeros2.Options.Colour = Color.GreenYellow


                    pos.X = 1317 * Principal.ScaleFactorX
                    pos.Y = 330 * Principal.ScaleFactorY
                    Principal.letras2.Print("Max. " & Principal.sembradora.mayor_cuerpo_indice_c_maquina, QFontAlignment.Centre, pos)

                    pos.X = 1296 * Principal.ScaleFactorX
                    pos.Y = 355 * Principal.ScaleFactorY
                    If IsNumeric(CDbl(Principal.sembradora.mayor_ind_c_maquina)) Then
                        If CDbl(Principal.sembradora.mayor_ind_c_maquina) > 0 Or Principal.sembradora.sembrando = True Then
                            If Principal.sembradora.mayor_ind_c_maquina >= Principal.sembradora.alarma_indice_de_calidad_de_siembra_porcentaje Then
                                Principal.numeros2.Options.Colour = Color.Red
                            Else
                                If Principal.sembradora.mayor_ind_c_maquina >= Principal.sembradora.alerta_indice_de_calidad_de_siembra_porcentaje Then
                                    Principal.numeros2.Options.Colour = Color.Yellow
                                Else
                                    Principal.numeros2.Options.Colour = Color.GreenYellow
                                End If
                            End If
                            Principal.numeros2.Print(Principal.sembradora.mayor_ind_c_maquina, QFontAlignment.Centre, pos)
                        Else
                            Principal.numeros2.Options.Colour = Color.GreenYellow
                            Principal.numeros2.Print("00.0", QFontAlignment.Centre, pos)
                        End If
                    Else
                        Principal.numeros2.Options.Colour = Color.GreenYellow
                        Principal.numeros2.Print("00.0", QFontAlignment.Centre, pos)
                    End If
                    Principal.numeros2.Options.Colour = Color.GreenYellow

                End If
                If Principal.sembradora.ver_panel_de_planteos_fallados = True Then
                    '3° Panel izquierdo

                    pos.X = 155 * Principal.ScaleFactorX
                    pos.Y = 425 * Principal.ScaleFactorY
                    If Principal.semuestra = 2 Then Principal.letras2.Options.Colour = Color.LawnGreen
                    Principal.letras2.Print("Indice de planteo fallido", QFontAlignment.Centre, pos)
                    Principal.letras2.Options.Colour = Color.White

                    pos.X = 155 * Principal.ScaleFactorX
                    pos.Y = 447 * Principal.ScaleFactorY
                    Principal.letras2.Print("% Promedio", QFontAlignment.Centre, pos)

                    pos.X = 155 * Principal.ScaleFactorX
                    pos.Y = 470 * Principal.ScaleFactorY
                    If IsNumeric(CDbl(Principal.sembradora.ind_m_maquina)) Then
                        If CDbl(Principal.sembradora.ind_m_maquina) > 0 Or Principal.sembradora.sembrando = True Then
                            If Principal.sembradora.ind_m_maquina >= Principal.sembradora.alarma_indice_de_fallos_porcentaje Then
                                Principal.numeros.Options.Colour = Color.Red
                            Else
                                If Principal.sembradora.ind_m_maquina >= Principal.sembradora.alerta_indice_de_fallos_porcentaje Then
                                    Principal.numeros.Options.Colour = Color.Yellow
                                Else
                                    Principal.numeros.Options.Colour = Color.GreenYellow
                                End If
                            End If
                            Principal.numeros.Print(Principal.sembradora.ind_m_maquina, QFontAlignment.Centre, pos)
                        Else
                            Principal.numeros.Options.Colour = Color.GreenYellow
                            Principal.numeros.Print("00.0", QFontAlignment.Centre, pos)
                        End If
                    Else
                        Principal.numeros.Options.Colour = Color.GreenYellow
                        Principal.numeros.Print("00.0", QFontAlignment.Centre, pos)
                    End If
                    Principal.numeros.Options.Colour = Color.GreenYellow


                    pos.X = 48 * Principal.ScaleFactorX
                    pos.Y = 530 * Principal.ScaleFactorY
                    Principal.letras2.Print("Min. " & Principal.sembradora.menor_cuerpo_ind_m_maquina, QFontAlignment.Centre, pos)

                    pos.X = 80 * Principal.ScaleFactorX
                    pos.Y = 555 * Principal.ScaleFactorY
                    If IsNumeric(CDbl(Principal.sembradora.menor_ind_m_maquina)) Then
                        If CDbl(Principal.sembradora.menor_ind_m_maquina) > 0 Or Principal.sembradora.sembrando = True Then
                            If Principal.sembradora.menor_ind_m_maquina >= Principal.sembradora.alarma_indice_de_fallos_porcentaje Then
                                Principal.numeros2.Options.Colour = Color.Red
                            Else
                                If Principal.sembradora.menor_ind_m_maquina >= Principal.sembradora.alerta_indice_de_fallos_porcentaje Then
                                    Principal.numeros2.Options.Colour = Color.Yellow
                                Else
                                    Principal.numeros2.Options.Colour = Color.GreenYellow
                                End If
                            End If
                            Principal.numeros2.Print(Principal.sembradora.menor_ind_m_maquina, QFontAlignment.Centre, pos)
                        Else
                            Principal.numeros2.Options.Colour = Color.GreenYellow
                            Principal.numeros2.Print("00.0", QFontAlignment.Centre, pos)
                        End If
                    Else
                        Principal.numeros2.Options.Colour = Color.GreenYellow
                        Principal.numeros2.Print("00.0", QFontAlignment.Centre, pos)
                    End If
                    Principal.numeros2.Options.Colour = Color.GreenYellow


                    pos.X = 261 * Principal.ScaleFactorX
                    pos.Y = 530 * Principal.ScaleFactorY
                    Principal.letras2.Print("Max. " & Principal.sembradora.mayor_cuerpo_indice_m_maquina, QFontAlignment.Centre, pos)

                    pos.X = 230 * Principal.ScaleFactorX
                    pos.Y = 555 * Principal.ScaleFactorY
                    If IsNumeric(CDbl(Principal.sembradora.mayor_ind_m_maquina)) Then
                        If CDbl(Principal.sembradora.mayor_ind_m_maquina) > 0 Or Principal.sembradora.sembrando = True Then
                            If Principal.sembradora.mayor_ind_m_maquina >= Principal.sembradora.alarma_indice_de_fallos_porcentaje Then
                                Principal.numeros2.Options.Colour = Color.Red
                            Else
                                If Principal.sembradora.mayor_ind_m_maquina >= Principal.sembradora.alerta_indice_de_fallos_porcentaje Then
                                    Principal.numeros2.Options.Colour = Color.Yellow
                                Else
                                    Principal.numeros2.Options.Colour = Color.GreenYellow
                                End If
                            End If
                            Principal.numeros2.Print(Principal.sembradora.mayor_ind_m_maquina, QFontAlignment.Centre, pos)
                        Else
                            Principal.numeros2.Options.Colour = Color.GreenYellow
                            Principal.numeros2.Print("00.0", QFontAlignment.Centre, pos)
                        End If
                    Else
                        Principal.numeros2.Options.Colour = Color.GreenYellow
                        Principal.numeros2.Print("00.0", QFontAlignment.Centre, pos)
                    End If
                    Principal.numeros2.Options.Colour = Color.GreenYellow

                End If
                '3° panel derecho
                If Principal.sembradora.ver_panel_de_planteos_multiples = True Then
                    pos.X = 1211 * Principal.ScaleFactorX
                    pos.Y = 425 * Principal.ScaleFactorY
                    If Principal.semuestra = 3 Then Principal.letras2.Options.Colour = Color.LawnGreen
                    Principal.letras2.Print("Indice de planteo multiple", QFontAlignment.Centre, pos)
                    Principal.letras2.Options.Colour = Color.White

                    pos.X = 1211 * Principal.ScaleFactorX
                    pos.Y = 447 * Principal.ScaleFactorY
                    Principal.letras2.Print("% Promedio", QFontAlignment.Centre, pos)

                    pos.X = 1211 * Principal.ScaleFactorX
                    pos.Y = 470 * Principal.ScaleFactorY
                    If IsNumeric(CDbl(Principal.sembradora.ind_d_maquina)) Then
                        If CDbl(Principal.sembradora.ind_d_maquina) > 0 Or Principal.sembradora.sembrando = True Then
                            If Principal.sembradora.ind_d_maquina >= Principal.sembradora.alarma_indice_de_multiples_porcentaje Then
                                Principal.numeros.Options.Colour = Color.Red
                            Else
                                If Principal.sembradora.ind_d_maquina >= Principal.sembradora.alerta_indice_de_multiples_porcentaje Then
                                    Principal.numeros.Options.Colour = Color.Yellow
                                Else
                                    Principal.numeros.Options.Colour = Color.GreenYellow
                                End If
                            End If
                            Principal.numeros.Print(Principal.sembradora.ind_d_maquina, QFontAlignment.Centre, pos)
                        Else
                            Principal.numeros.Options.Colour = Color.GreenYellow
                            Principal.numeros.Print("00.0", QFontAlignment.Centre, pos)
                        End If
                    Else
                        Principal.numeros.Options.Colour = Color.GreenYellow
                        Principal.numeros.Print("00.0", QFontAlignment.Centre, pos)
                    End If
                    Principal.numeros.Options.Colour = Color.GreenYellow


                    pos.X = 1104 * Principal.ScaleFactorX
                    pos.Y = 530 * Principal.ScaleFactorY
                    Principal.letras2.Print("Min. " & Principal.sembradora.menor_cuerpo_ind_d_maquina, QFontAlignment.Centre, pos)

                    pos.X = 1126 * Principal.ScaleFactorX
                    pos.Y = 555 * Principal.ScaleFactorY
                    If IsNumeric(CDbl(Principal.sembradora.menor_ind_d_maquina)) Then
                        If CDbl(Principal.sembradora.menor_ind_d_maquina) > 0 Or Principal.sembradora.sembrando = True Then
                            If Principal.sembradora.menor_ind_d_maquina >= Principal.sembradora.alarma_indice_de_multiples_porcentaje Then
                                Principal.numeros2.Options.Colour = Color.Red
                            Else
                                If Principal.sembradora.menor_ind_d_maquina >= Principal.sembradora.alerta_indice_de_multiples_porcentaje Then
                                    Principal.numeros2.Options.Colour = Color.Yellow
                                Else
                                    Principal.numeros2.Options.Colour = Color.GreenYellow
                                End If
                            End If
                            Principal.numeros2.Print(Principal.sembradora.menor_ind_d_maquina, QFontAlignment.Centre, pos)
                        Else
                            Principal.numeros2.Options.Colour = Color.GreenYellow
                            Principal.numeros2.Print("00.0", QFontAlignment.Centre, pos)
                        End If
                    Else
                        Principal.numeros2.Options.Colour = Color.GreenYellow
                        Principal.numeros2.Print("00.0", QFontAlignment.Centre, pos)
                    End If
                    Principal.numeros2.Options.Colour = Color.GreenYellow


                    pos.X = 1317 * Principal.ScaleFactorX
                    pos.Y = 530 * Principal.ScaleFactorY
                    Principal.letras2.Print("Max. " & Principal.sembradora.mayor_cuerpo_indice_d_maquina, QFontAlignment.Centre, pos)

                    pos.X = 1296 * Principal.ScaleFactorX
                    pos.Y = 555 * Principal.ScaleFactorY
                    If IsNumeric(CDbl(Principal.sembradora.mayor_ind_d_maquina)) Then
                        If CDbl(Principal.sembradora.mayor_ind_d_maquina) > 0 Or Principal.sembradora.sembrando = True Then
                            If Principal.sembradora.mayor_ind_d_maquina >= Principal.sembradora.alarma_indice_de_multiples_porcentaje Then
                                Principal.numeros2.Options.Colour = Color.Red
                            Else
                                If Principal.sembradora.mayor_ind_d_maquina >= Principal.sembradora.alerta_indice_de_multiples_porcentaje Then
                                    Principal.numeros2.Options.Colour = Color.Yellow
                                Else
                                    Principal.numeros2.Options.Colour = Color.GreenYellow
                                End If
                            End If
                            Principal.numeros2.Print(Principal.sembradora.mayor_ind_d_maquina, QFontAlignment.Centre, pos)
                        Else
                            Principal.numeros2.Options.Colour = Color.GreenYellow
                            Principal.numeros2.Print("00.0", QFontAlignment.Centre, pos)
                        End If
                    Else
                        Principal.numeros2.Options.Colour = Color.GreenYellow
                        Principal.numeros2.Print("00.0", QFontAlignment.Centre, pos)
                    End If
                    Principal.numeros2.Options.Colour = Color.GreenYellow

                End If
            End If

            'Principal.contador_tiempoA = False
            'Principal.contador_tiempoB = False

            'Panel central desvio
            If Principal.Button118.Text = "Finalizar Medición" Then
                pos.X = 683 * Principal.ScaleFactorX
                pos.Y = 37 * Principal.ScaleFactorY
                Principal.numeros3.Print(Format(Principal.contar_metros_perimetro, "0.00"), QFontAlignment.Centre, pos)
                pos.X = 683 * Principal.ScaleFactorX
                pos.Y = 93 * Principal.ScaleFactorY
                Principal.letras3.Print("Perímetro (m)", QFontAlignment.Centre, pos)
            Else
                If Principal.lineas_de_guia = True And (Principal.contador_tiempoA = False And Principal.contador_tiempoB = False) Then

                    pos.X = 683 * Principal.ScaleFactorX
                    pos.Y = 37 * Principal.ScaleFactorY
                    Principal.numeros3.Print(Format(Principal.band.desfasage, "0.00"), QFontAlignment.Centre, pos)
                    pos.X = 683 * Principal.ScaleFactorX
                    pos.Y = 93 * Principal.ScaleFactorY
                    Principal.letras3.Print("Desvio (m)", QFontAlignment.Centre, pos)


                    pos.X = 683 * Principal.ScaleFactorX
                    pos.Y = 128 * Principal.ScaleFactorY
                    Principal.numeros4.Print(Format(Principal.band.pasada, "000"), QFontAlignment.Centre, pos)
                    pos.X = 683 * Principal.ScaleFactorX
                    pos.Y = 165 * Principal.ScaleFactorY
                    Principal.letras4.Print("Pasada", QFontAlignment.Centre, pos)
                End If
            End If

                If Not (Principal.contador_tiempoA = False And Principal.contador_tiempoB = False) Then
                    pos.X = 683 * Principal.ScaleFactorX
                    pos.Y = 37 * Principal.ScaleFactorY
                    Principal.numeros3.Print(Format(Principal.metros_recorridos, "0.00"), QFontAlignment.Centre, pos)
                    pos.X = 683 * Principal.ScaleFactorX
                    pos.Y = 93 * Principal.ScaleFactorY
                    Principal.letras3.Print("Recorrido (m)", QFontAlignment.Centre, pos)
                End If

                If Principal.menu_visible = True Then
                    'pausar / continuar trabajo
                    pos.X = 100 * Principal.ScaleFactorX
                    pos.Y = 335 * Principal.ScaleFactorY
                    Principal.letras3.Print("Pausa /" & vbCrLf & "Continuar", QFontAlignment.Centre, pos)
                    'grabar / recuperar trabajo
                    pos.X = 100 * Principal.ScaleFactorX
                    pos.Y = 525 * Principal.ScaleFactorY
                    Principal.letras3.Print("Grabar/ " & vbCrLf & "Nuevo/" & vbCrLf & "Cargar", QFontAlignment.Centre, pos)
                    'configuración
                    pos.X = 100 * Principal.ScaleFactorX
                    pos.Y = 715 * Principal.ScaleFactorY
                    Principal.letras3.Print("Configuracion", QFontAlignment.Centre, pos)

                    'pausar / continuar trabajo
                    pos.X = 1266 * Principal.ScaleFactorX
                    pos.Y = 335 * Principal.ScaleFactorY
                    Principal.letras3.Print("Mapeo /" & vbCrLf & "Guia", QFontAlignment.Centre, pos)
                    'grabar / recuperar trabajo
                    pos.X = 1266 * Principal.ScaleFactorX
                    pos.Y = 525 * Principal.ScaleFactorY
                    Principal.letras3.Print("Vista /" & vbCrLf & " Zoom", QFontAlignment.Centre, pos)
                    'configuración
                    pos.X = 1266 * Principal.ScaleFactorX
                    pos.Y = 715 * Principal.ScaleFactorY
                    Principal.letras3.Print("SALIR", QFontAlignment.Centre, pos)
                End If

                If Principal.pausar_trabajo = True Then
                    pos.X = 683 * Principal.ScaleFactorX
                    pos.Y = 557 * Principal.ScaleFactorY
                    Principal.letras3.Print("Menu Pausar / Continuar Trabajo", QFontAlignment.Centre, pos)
                    pos.X = 494 * Principal.ScaleFactorX
                    pos.Y = 715 * Principal.ScaleFactorY
                    Principal.letras3.Print("Pausar Trabajo", QFontAlignment.Centre, pos)
                    pos.X = 872 * Principal.ScaleFactorX
                    pos.Y = 715 * Principal.ScaleFactorY
                    Principal.letras3.Print("continuar Trabajo", QFontAlignment.Centre, pos)
                End If

                If Principal.grabar_trabajo = True Then
                    pos.X = 683 * Principal.ScaleFactorX
                    pos.Y = 557 * Principal.ScaleFactorY
                    Principal.letras3.Print("Menu Guardar / Nuevo / Cargar Trabajo", QFontAlignment.Centre, pos)
                    pos.X = 494 * Principal.ScaleFactorX
                    pos.Y = 715 * Principal.ScaleFactorY
                    Principal.letras3.Print("Guardar", QFontAlignment.Centre, pos)
                    pos.X = 683 * Principal.ScaleFactorX
                    pos.Y = 715 * Principal.ScaleFactorY
                    Principal.letras3.Print("Nuevo", QFontAlignment.Centre, pos)
                    pos.X = 872 * Principal.ScaleFactorX
                    pos.Y = 715 * Principal.ScaleFactorY
                    Principal.letras3.Print("Cargar", QFontAlignment.Centre, pos)
                End If

                If Principal.configuracion = True Then
                    pos.X = 683 * Principal.ScaleFactorX
                    pos.Y = 557 * Principal.ScaleFactorY
                    Principal.letras3.Print("Menu de Configuracion", QFontAlignment.Centre, pos)
                    If Principal.dosificacion_variable = Principal.autorizacion_variable Then
                        pos.X = 305 * Principal.ScaleFactorX
                        pos.Y = 715 * Principal.ScaleFactorY
                        Principal.letras3.Print("VRT", QFontAlignment.Centre, pos)
                    End If
                    pos.X = 494 * Principal.ScaleFactorX
                    pos.Y = 715 * Principal.ScaleFactorY
                    Principal.letras3.Print("GPS", QFontAlignment.Centre, pos)
                    If Principal.monitor_siembra = Principal.autorizacion_monitor Then
                        pos.X = 683 * Principal.ScaleFactorX
                        pos.Y = 715 * Principal.ScaleFactorY
                        Principal.letras3.Print("Siembra", QFontAlignment.Centre, pos)
                    End If
                    pos.X = 872 * Principal.ScaleFactorX
                    pos.Y = 715 * Principal.ScaleFactorY
                    Principal.letras3.Print("Mapeador", QFontAlignment.Centre, pos)

                    If Principal.motor_autorizacion = Principal.autorizacion_motores Then
                        pos.X = 1057 * Principal.ScaleFactorX
                        pos.Y = 715 * Principal.ScaleFactorY
                        Principal.letras3.Print("Motores", QFontAlignment.Centre, pos)
                    End If
                End If

                If Principal.mapeo_y_guia = True Then
                    pos.X = 683 * Principal.ScaleFactorX
                    pos.Y = 557 * Principal.ScaleFactorY
                    Principal.letras3.Print("Menu de Mapeo y Guia", QFontAlignment.Centre, pos)
                    pos.X = 305 * Principal.ScaleFactorX
                    pos.Y = 715 * Principal.ScaleFactorY
                    Principal.letras3.Print("Punto A", QFontAlignment.Centre, pos)
                    pos.X = 494 * Principal.ScaleFactorX
                    pos.Y = 715 * Principal.ScaleFactorY
                    Principal.letras3.Print("Punto B", QFontAlignment.Centre, pos)
                    pos.X = 683 * Principal.ScaleFactorX
                    pos.Y = 715 * Principal.ScaleFactorY
                    Principal.letras3.Print("Trazar", QFontAlignment.Centre, pos)
                    pos.X = 872 * Principal.ScaleFactorX
                    pos.Y = 715 * Principal.ScaleFactorY
                    Principal.letras3.Print("Ocultar", QFontAlignment.Centre, pos)
                    If Principal.auto_piloto = Principal.autorizacion_autopiloto Then
                        pos.X = 1057 * Principal.ScaleFactorX
                        pos.Y = 715 * Principal.ScaleFactorY
                        Principal.letras3.Print("Autopiloto", QFontAlignment.Centre, pos)
                    End If
                End If

                If Principal.vista = True Then
                    pos.X = 683 * Principal.ScaleFactorX
                    pos.Y = 557 * Principal.ScaleFactorY
                    Principal.letras3.Print("Menu de Vista", QFontAlignment.Centre, pos)
                    pos.X = 305 * Principal.ScaleFactorX
                    pos.Y = 715 * Principal.ScaleFactorY
                    Principal.letras3.Print("2D / 3D", QFontAlignment.Centre, pos)
                    pos.X = 494 * Principal.ScaleFactorX
                    pos.Y = 715 * Principal.ScaleFactorY
                    Principal.letras3.Print("Zoom -", QFontAlignment.Centre, pos)
                    pos.X = 683 * Principal.ScaleFactorX
                    pos.Y = 715 * Principal.ScaleFactorY
                    Principal.letras3.Print("Zoom +", QFontAlignment.Centre, pos)
                    pos.X = 872 * Principal.ScaleFactorX
                    pos.Y = 715 * Principal.ScaleFactorY
                    Principal.letras3.Print("Inclinacion -", QFontAlignment.Centre, pos)
                    pos.X = 1057 * Principal.ScaleFactorX
                    pos.Y = 715 * Principal.ScaleFactorY
                    Principal.letras3.Print("Inclinacion +", QFontAlignment.Centre, pos)
                End If

                If Principal.alarmas = True Then
                    pos.X = 683 * Principal.ScaleFactorX
                    pos.Y = 557 * Principal.ScaleFactorY
                    Principal.letras3.Print("Menu de Alarmas", QFontAlignment.Centre, pos)
                End If
                If Principal.sembradora.dispara_alarmas = True Then
                    'sdsd()
                    'prueba de alarmas
                    Dim cuentarenglones As Byte, cambia_color As Byte
                    For cuentarenglones = 0 To 9
                        renglon(cuentarenglones) = ""
                    Next

                    'alarmas
                    If Principal.sembradora.ver_las_alarmas = True Then
                        cuentarenglones = 1
                        If Principal.sembradora.listado_de_alarmas_semillas <> "" Then
                            If Principal.sembradora.listado_de_alarmas_semillas.Length = 3 Or Principal.sembradora.listado_de_alarmas_semillas.Length = 4 Then
                                renglon(cuentarenglones) = "Semillas por metro incorrectas en el tubo " & Principal.sembradora.listado_de_alarmas_semillas.Substring(1, (Principal.sembradora.listado_de_alarmas_semillas.Length - 1))
                            Else
                                renglon(cuentarenglones) = "Semillas por metro incorrectas en los tubos  " & Principal.sembradora.listado_de_alarmas_semillas.Substring(1, (Principal.sembradora.listado_de_alarmas_semillas.Length - 1))
                            End If

                            If frase_anterior = renglon(1) Then
                                cuentapasadas = cuentapasadas + 1
                                If cuentapasadas >= 20 Then
                                    renglon(1) = renglon(1).Substring(0, (renglon(1).Length - 5)) & Replace(renglon(1), ",", " y", (renglon(1).Length - 4), 1, CompareMethod.Text)
                                    Principal.sembradora.frase = renglon(1)
                                    cuentapasadas = 0
                                    frase_anterior = ""
                                Else
                                    'Principal.sembradora.frase = ""
                                End If

                            Else
                                frase_anterior = renglon(1)
                                'Principal.sembradora.frase = ""
                            End If
                            cuentarenglones = cuentarenglones + 1

                        End If


                        If Principal.sembradora.listado_de_alarmas_dobles <> "" Then
                            If Principal.sembradora.listado_de_alarmas_dobles.Length = 3 Or Principal.sembradora.listado_de_alarmas_dobles.Length = 4 Then
                                renglon(cuentarenglones) = "Semillas multiples en el tubo " & Principal.sembradora.listado_de_alarmas_dobles.Substring(1, (Principal.sembradora.listado_de_alarmas_dobles.Length - 1))
                            Else
                                renglon(cuentarenglones) = "Semillas multiples en los tubos " & Principal.sembradora.listado_de_alarmas_dobles.Substring(1, (Principal.sembradora.listado_de_alarmas_dobles.Length - 1))
                            End If
                            cuentarenglones = cuentarenglones + 1
                        End If

                        If Principal.sembradora.listado_de_alarmas_fallos <> "" Then
                            If Principal.sembradora.listado_de_alarmas_fallos.Length = 3 Or Principal.sembradora.listado_de_alarmas_fallos.Length = 4 Then
                                renglon(cuentarenglones) = "Fallos de semillas en el tubo " & Principal.sembradora.listado_de_alarmas_fallos.Substring(1, (Principal.sembradora.listado_de_alarmas_fallos.Length - 1))
                            Else
                                renglon(cuentarenglones) = "Fallos de semillas en los tubos " & Principal.sembradora.listado_de_alarmas_fallos.Substring(1, (Principal.sembradora.listado_de_alarmas_fallos.Length - 1))
                            End If
                            cuentarenglones = cuentarenglones + 1
                        End If

                        If Principal.sembradora.listado_de_alarmas_calidad_alimentacion <> "" Then
                            If Principal.sembradora.listado_de_alarmas_calidad_alimentacion.Length = 3 Or Principal.sembradora.listado_de_alarmas_calidad_alimentacion.Length = 4 Then
                                renglon(cuentarenglones) = "Mala calidad de alimentacion en el tubo " & Principal.sembradora.listado_de_alarmas_calidad_alimentacion.Substring(1, (Principal.sembradora.listado_de_alarmas_calidad_alimentacion.Length - 1))
                            Else
                                renglon(cuentarenglones) = "Mala calidad de alimentacion en los tubos " & Principal.sembradora.listado_de_alarmas_calidad_alimentacion.Substring(1, (Principal.sembradora.listado_de_alarmas_calidad_alimentacion.Length - 1))
                            End If
                            cuentarenglones = cuentarenglones + 1
                        End If

                        If Principal.sembradora.listado_de_alarmas_eje(1) <> "" Then
                            If Principal.sembradora.listado_de_alarmas_eje(1).Length = 3 Or Principal.sembradora.listado_de_alarmas_eje(1).Length = 4 Then
                                renglon(cuentarenglones) = "Fallo del sensor de giro de " & Principal.sembradora.tarea_del_eje(1) & " en el eje " & Principal.sembradora.listado_de_alarmas_eje(1).Substring(1, (Principal.sembradora.listado_de_alarmas_eje(1).Length - 1))
                            Else
                                renglon(cuentarenglones) = "Fallo de los sensores de giro de " & Principal.sembradora.tarea_del_eje(1) & " en los ejes " & Principal.sembradora.listado_de_alarmas_eje(1).Substring(1, (Principal.sembradora.listado_de_alarmas_eje(1).Length - 1))
                            End If
                            cuentarenglones = cuentarenglones + 1
                        End If

                        If Principal.sembradora.listado_de_alarmas_eje(2) <> "" Then
                            If Principal.sembradora.listado_de_alarmas_eje(2).Length = 3 Or Principal.sembradora.listado_de_alarmas_eje(2).Length = 4 Then
                                renglon(cuentarenglones) = "Fallo del sensor de giro de " & Principal.sembradora.tarea_del_eje(2) & " en el eje " & Principal.sembradora.listado_de_alarmas_eje(2).Substring(1, (Principal.sembradora.listado_de_alarmas_eje(2).Length - 1))
                            Else
                                renglon(cuentarenglones) = "Sensores de giro de " & Principal.sembradora.tarea_del_eje(2) & " en los ejes " & Principal.sembradora.listado_de_alarmas_eje(2).Substring(1, (Principal.sembradora.listado_de_alarmas_eje(2).Length - 1))
                            End If
                            cuentarenglones = cuentarenglones + 1
                        End If

                        If Principal.sembradora.listado_de_alarmas_eje(3) <> "" Then
                            If Principal.sembradora.listado_de_alarmas_eje(3).Length = 3 Or Principal.sembradora.listado_de_alarmas_eje(3).Length = 4 Then
                                renglon(cuentarenglones) = "Fallo del sensor de giro de " & Principal.sembradora.tarea_del_eje(3) & " en el eje " & Principal.sembradora.listado_de_alarmas_eje(3).Substring(1, (Principal.sembradora.listado_de_alarmas_eje(3).Length - 1))
                            Else
                                renglon(cuentarenglones) = "Fallo de los sensores de giro de " & Principal.sembradora.tarea_del_eje(3) & " en los ejes " & Principal.sembradora.listado_de_alarmas_eje(3).Substring(1, (Principal.sembradora.listado_de_alarmas_eje(3).Length - 1))
                            End If
                            cuentarenglones = cuentarenglones + 1
                        End If

                        If Principal.sembradora.listado_de_alarmas_eje(4) <> "" Then
                            If Principal.sembradora.listado_de_alarmas_eje(4).Length = 3 Or Principal.sembradora.listado_de_alarmas_eje(4).Length = 4 Then
                                renglon(cuentarenglones) = "Fallo del sensor de giro de " & Principal.sembradora.tarea_del_eje(4) & " en el eje " & Principal.sembradora.listado_de_alarmas_eje(4).Substring(1, (Principal.sembradora.listado_de_alarmas_eje(4).Length - 1))
                            Else
                                renglon(cuentarenglones) = "Fallo de los sensores de giro de " & Principal.sembradora.tarea_del_eje(4) & " en los ejes " & Principal.sembradora.listado_de_alarmas_eje(4).Substring(1, (Principal.sembradora.listado_de_alarmas_eje(4).Length - 1))
                            End If
                            cuentarenglones = cuentarenglones + 1
                        End If

                    End If

                    'alertas
                    If Principal.sembradora.ver_las_alertas = True Then

                        cambia_color = cuentarenglones

                        If cuentarenglones <= 8 Then
                            If Principal.sembradora.listado_de_alertas_semillas <> "" Then
                                If Principal.sembradora.listado_de_alertas_semillas.Length = 3 Or Principal.sembradora.listado_de_alertas_semillas.Length = 4 Then
                                    renglon(cuentarenglones) = "Semillas por metro: tubo " & Principal.sembradora.listado_de_alertas_semillas.Substring(1, (Principal.sembradora.listado_de_alertas_semillas.Length - 1))
                                Else
                                    renglon(cuentarenglones) = "Semillas por metro: tubos " & Principal.sembradora.listado_de_alertas_semillas.Substring(1, (Principal.sembradora.listado_de_alertas_semillas.Length - 1))
                                End If
                                cuentarenglones = cuentarenglones + 1
                            End If
                        End If
                        If cuentarenglones <= 8 Then
                            If Principal.sembradora.listado_de_alertas_dobles <> "" Then
                                If Principal.sembradora.listado_de_alertas_dobles.Length = 3 Or Principal.sembradora.listado_de_alertas_dobles.Length = 4 Then
                                    renglon(cuentarenglones) = "Caida multiple " & Principal.sembradora.listado_de_alertas_dobles.Substring(1, (Principal.sembradora.listado_de_alertas_dobles.Length - 1))
                                Else
                                    renglon(cuentarenglones) = "Caida multiple " & Principal.sembradora.listado_de_alertas_dobles.Substring(1, (Principal.sembradora.listado_de_alertas_dobles.Length - 1))
                                End If
                                cuentarenglones = cuentarenglones + 1
                            End If
                        End If
                        If cuentarenglones <= 8 Then
                            If Principal.sembradora.listado_de_alertas_fallos <> "" Then
                                If Principal.sembradora.listado_de_alertas_fallos.Length = 3 Or Principal.sembradora.listado_de_alertas_fallos.Length = 4 Then
                                    renglon(cuentarenglones) = "Fallos en la caida " & Principal.sembradora.listado_de_alertas_fallos.Substring(1, (Principal.sembradora.listado_de_alertas_fallos.Length - 1))
                                Else
                                    renglon(cuentarenglones) = "Fallos en la caida " & Principal.sembradora.listado_de_alertas_fallos.Substring(1, (Principal.sembradora.listado_de_alertas_fallos.Length - 1))
                                End If
                                cuentarenglones = cuentarenglones + 1
                            End If
                        End If

                        If cuentarenglones <= 8 Then
                            If Principal.sembradora.listado_de_alertas_calidad_alimentacion <> "" Then
                                If Principal.sembradora.listado_de_alertas_calidad_alimentacion.Length = 3 Or Principal.sembradora.listado_de_alertas_calidad_alimentacion.Length = 4 Then
                                    renglon(cuentarenglones) = "Calidad de alimentacion " & Principal.sembradora.listado_de_alertas_calidad_alimentacion.Substring(1, (Principal.sembradora.listado_de_alertas_calidad_alimentacion.Length - 1))
                                Else
                                    renglon(cuentarenglones) = "Calidad de alimentacion " & Principal.sembradora.listado_de_alertas_calidad_alimentacion.Substring(1, (Principal.sembradora.listado_de_alertas_calidad_alimentacion.Length - 1))
                                End If
                                cuentarenglones = cuentarenglones + 1
                            End If
                        End If

                        If cuentarenglones <= 8 Then
                            If Principal.sembradora.listado_de_alertas_eje(1) <> "" Then
                                If Principal.sembradora.listado_de_alertas_eje(1).Length = 3 Or Principal.sembradora.listado_de_alertas_eje(1).Length = 4 Then
                                    renglon(cuentarenglones) = "Fallo Sensor de giro " & Principal.sembradora.tarea_del_eje(1) & " en el modulo " & Principal.sembradora.listado_de_alertas_eje(1).Substring(1, (Principal.sembradora.listado_de_alertas_eje(1).Length - 1))
                                Else
                                    renglon(cuentarenglones) = "Fallo sensores de giro " & Principal.sembradora.tarea_del_eje(1) & " en los modulos " & Principal.sembradora.listado_de_alertas_eje(1).Substring(1, (Principal.sembradora.listado_de_alertas_eje(1).Length - 1))
                                End If
                                cuentarenglones = cuentarenglones + 1
                            End If
                        End If
                        If cuentarenglones <= 8 Then
                            If Principal.sembradora.listado_de_alertas_eje(2) <> "" Then
                                If Principal.sembradora.listado_de_alertas_eje(2).Length = 3 Or Principal.sembradora.listado_de_alertas_eje(2).Length = 4 Then
                                    renglon(cuentarenglones) = "Fallo sensor de giro " & Principal.sembradora.tarea_del_eje(2) & " en el modulo " & Principal.sembradora.listado_de_alertas_eje(2).Substring(1, (Principal.sembradora.listado_de_alertas_eje(2).Length - 1))
                                Else
                                    renglon(cuentarenglones) = "Fallo sensores de giro " & Principal.sembradora.tarea_del_eje(2) & " en los modulos " & Principal.sembradora.listado_de_alertas_eje(2).Substring(1, (Principal.sembradora.listado_de_alertas_eje(2).Length - 1))
                                End If
                                cuentarenglones = cuentarenglones + 1
                            End If
                        End If
                        If cuentarenglones <= 8 Then
                            If Principal.sembradora.listado_de_alertas_eje(3) <> "" Then
                                If Principal.sembradora.listado_de_alertas_eje(3).Length = 3 Or Principal.sembradora.listado_de_alertas_eje(3).Length = 4 Then
                                    renglon(cuentarenglones) = "Fallo sensor de giro " & Principal.sembradora.tarea_del_eje(3) & " en el modulo " & Principal.sembradora.listado_de_alertas_eje(3).Substring(1, (Principal.sembradora.listado_de_alertas_eje(3).Length - 1))
                                Else
                                    renglon(cuentarenglones) = "Fallo sensores de giro " & Principal.sembradora.tarea_del_eje(3) & " en los modulos " & Principal.sembradora.listado_de_alertas_eje(3).Substring(1, (Principal.sembradora.listado_de_alertas_eje(3).Length - 1))
                                End If
                                cuentarenglones = cuentarenglones + 1
                            End If
                        End If
                        If cuentarenglones <= 8 Then
                            If Principal.sembradora.listado_de_alertas_eje(4) <> "" Then
                                If Principal.sembradora.listado_de_alertas_eje(4).Length = 3 Or Principal.sembradora.listado_de_alertas_eje(4).Length = 4 Then
                                    renglon(cuentarenglones) = "Fallo sensor de giro " & Principal.sembradora.tarea_del_eje(4) & " en el modulo " & Principal.sembradora.listado_de_alertas_eje(4).Substring(1, (Principal.sembradora.listado_de_alertas_eje(4).Length - 1))
                                Else
                                    renglon(cuentarenglones) = "Fallo sensores de giro " & Principal.sembradora.tarea_del_eje(4) & " en los modulos " & Principal.sembradora.listado_de_alertas_eje(4).Substring(1, (Principal.sembradora.listado_de_alertas_eje(4).Length - 1))
                                End If
                                cuentarenglones = cuentarenglones + 1
                            End If
                        End If

                        cuentarenglones = Nothing
                    End If
                    If renglon(1).Length > 78 Then renglon(1).Substring(0, 78)
                    If renglon(2).Length > 78 Then renglon(2).Substring(0, 78)
                    If renglon(3).Length > 78 Then renglon(3).Substring(0, 78)
                    If renglon(4).Length > 78 Then renglon(4).Substring(0, 78)
                    If renglon(5).Length > 78 Then renglon(5).Substring(0, 78)
                    If renglon(6).Length > 78 Then renglon(6).Substring(0, 78)
                    If renglon(7).Length > 78 Then renglon(7).Substring(0, 78)
                    If renglon(8).Length > 78 Then renglon(8).Substring(0, 78)
                    If Principal.sembradora.dispara_alarmas = True And (Principal.sembradora.ver_las_alertas = True Or Principal.sembradora.ver_las_alarmas = True) And Principal.menu_visible = False Then
                        If Principal.detalle_sensor = False Then
                            Principal.letras2.Options.Colour = (Color.Red)
                            If cambia_color = 1 Then Principal.letras2.Options.Colour = (Color.Yellow)
                            pos.X = 340 * Principal.ScaleFactorX
                            pos.Y = 427 * Principal.ScaleFactorY
                            Principal.letras2.Print(renglon(1), QFontAlignment.Left, pos)
                            If cambia_color = 2 Then Principal.letras2.Options.Colour = (Color.Yellow)
                            pos.X = 340 * Principal.ScaleFactorX
                            pos.Y = 448 * Principal.ScaleFactorY
                            Principal.letras2.Print(renglon(2), QFontAlignment.Left, pos)
                            If cambia_color = 3 Then Principal.letras2.Options.Colour = (Color.Yellow)
                            pos.X = 340 * Principal.ScaleFactorX
                            pos.Y = 470 * Principal.ScaleFactorY
                            Principal.letras2.Print(renglon(3), QFontAlignment.Left, pos)
                            If cambia_color = 4 Then Principal.letras2.Options.Colour = (Color.Yellow)
                            pos.X = 340 * Principal.ScaleFactorX
                            pos.Y = 491 * Principal.ScaleFactorY
                            Principal.letras2.Print(renglon(4), QFontAlignment.Left, pos)
                            If cambia_color = 5 Then Principal.letras2.Options.Colour = (Color.Yellow)
                            pos.X = 340 * Principal.ScaleFactorX
                            pos.Y = 513 * Principal.ScaleFactorY
                            Principal.letras2.Print(renglon(5), QFontAlignment.Left, pos)
                            If cambia_color = 6 Then Principal.letras2.Options.Colour = (Color.Yellow)
                            pos.X = 340 * Principal.ScaleFactorX
                            pos.Y = 534 * Principal.ScaleFactorY
                            Principal.letras2.Print(renglon(6), QFontAlignment.Left, pos)
                            If cambia_color = 7 Then Principal.letras2.Options.Colour = (Color.Yellow)
                            pos.X = 340 * Principal.ScaleFactorX
                            pos.Y = 556 * Principal.ScaleFactorY
                            Principal.letras2.Print(renglon(7), QFontAlignment.Left, pos)
                            If cambia_color = 8 Then Principal.letras2.Options.Colour = (Color.Yellow)
                            pos.X = 340 * Principal.ScaleFactorX
                            pos.Y = 577 * Principal.ScaleFactorY
                            Principal.letras2.Print(renglon(8), QFontAlignment.Left, pos)
                        Else
                            Principal.letras2.Options.Colour = (Color.Red)
                            If cambia_color = 1 Then Principal.letras2.Options.Colour = (Color.Yellow)
                            pos.X = 340 * Principal.ScaleFactorX
                            pos.Y = 227 * Principal.ScaleFactorY
                            Principal.letras2.Print(renglon(1), QFontAlignment.Left, pos)
                            If cambia_color = 2 Then Principal.letras2.Options.Colour = (Color.Yellow)
                            pos.X = 340 * Principal.ScaleFactorX
                            pos.Y = 248 * Principal.ScaleFactorY
                            Principal.letras2.Print(renglon(2), QFontAlignment.Left, pos)
                            If cambia_color = 3 Then Principal.letras2.Options.Colour = (Color.Yellow)
                            pos.X = 340 * Principal.ScaleFactorX
                            pos.Y = 270 * Principal.ScaleFactorY
                            Principal.letras2.Print(renglon(3), QFontAlignment.Left, pos)
                            If cambia_color = 4 Then Principal.letras2.Options.Colour = (Color.Yellow)
                            pos.X = 340 * Principal.ScaleFactorX
                            pos.Y = 291 * Principal.ScaleFactorY
                            Principal.letras2.Print(renglon(4), QFontAlignment.Left, pos)
                            If cambia_color = 5 Then Principal.letras2.Options.Colour = (Color.Yellow)
                            pos.X = 340 * Principal.ScaleFactorX
                            pos.Y = 313 * Principal.ScaleFactorY
                            Principal.letras2.Print(renglon(5), QFontAlignment.Left, pos)
                            If cambia_color = 6 Then Principal.letras2.Options.Colour = (Color.Yellow)
                            pos.X = 340 * Principal.ScaleFactorX
                            pos.Y = 331 * Principal.ScaleFactorY
                            Principal.letras2.Print(renglon(6), QFontAlignment.Left, pos)
                            If cambia_color = 7 Then Principal.letras2.Options.Colour = (Color.Yellow)
                            pos.X = 340 * Principal.ScaleFactorX
                            pos.Y = 356 * Principal.ScaleFactorY
                            Principal.letras2.Print(renglon(7), QFontAlignment.Left, pos)
                            If cambia_color = 8 Then Principal.letras2.Options.Colour = (Color.Yellow)
                            pos.X = 340 * Principal.ScaleFactorX
                            pos.Y = 377 * Principal.ScaleFactorY
                            Principal.letras2.Print(renglon(8), QFontAlignment.Left, pos)
                        End If
                    End If
                    Principal.letras2.Options.Colour = (Color.White)

                    cambia_color = Nothing

                End If

                QFont.End()


                GL.Enable(EnableCap.DepthTest)
        Catch ex As Exception
            Dim ghghghgh As String = ex.Message
            ghghghgh = Nothing
        End Try

        GL.Flush()
        Try
            ClearMemory()
        Catch
        End Try

    End Sub

    Public Sub dibuja_lineas_guia_temporales()


        If Principal.band.Modo = 1 Then

            If Principal.contador_tiempoA = True Then
                Try


                    GL.Enable(EnableCap.Texture2D)
                    GL.Disable(EnableCap.DepthTest)
                    GL.Enable(EnableCap.Blend)
                    GL.Color4(Color.White)
                    GL.BindTexture(TextureTarget.Texture2D, Principal.color_rojo)

                    GL.Begin(BeginMode.Quads)
                    GL.TexCoord2(0, 1)
                    GL.Vertex2(Principal.band.linea_A_B_temporal.xleft_b, Principal.band.linea_A_B_temporal.yleft_b)
                    GL.TexCoord2(1, 1)
                    GL.Vertex2(Principal.band.linea_A_B_temporal.xright_b, Principal.band.linea_A_B_temporal.yright_b)
                    GL.TexCoord2(1, 0)
                    GL.Vertex2(Principal.band.linea_A_B_temporal.xright_a, Principal.band.linea_A_B_temporal.yright_a)
                    GL.TexCoord2(0, 0)
                    GL.Vertex2(Principal.band.linea_A_B_temporal.xleft_a, Principal.band.linea_A_B_temporal.yleft_a)
                    GL.End()

                    GL.Disable(EnableCap.AlphaTest)
                    GL.Disable(EnableCap.Texture2D)

                Catch ex As Exception
                End Try
            End If
        End If
        'hasta acá lineas guia

        'modelos de curva guia A_B
        If Principal.band.Modo = 2 Then
            If Principal.band.Curva.Count = 0 Then
                If Principal.band.lacurva_A_B_Temporal.Count > 0 Then
                    Try


                        GL.Enable(EnableCap.Texture2D)
                        GL.Disable(EnableCap.DepthTest)
                        GL.Enable(EnableCap.Blend)
                        GL.Color4(Color.White)
                        GL.BindTexture(TextureTarget.Texture2D, Principal.color_rojo)

                        GL.Begin(BeginMode.Quads)
                        If Principal.band.lacurva_A_B_Temporal.Count > 0 Then
                            For las_lineas_en_la_curva = 0 To Principal.band.lacurva_A_B_Temporal.Count - 1
                                GL.TexCoord2(0, 1)
                                GL.Vertex2(Principal.band.lacurva_A_B_Temporal.Item(las_lineas_en_la_curva).xleft_b, Principal.band.lacurva_A_B_Temporal.Item(las_lineas_en_la_curva).yleft_b)
                                GL.TexCoord2(1, 1)
                                GL.Vertex2(Principal.band.lacurva_A_B_Temporal.Item(las_lineas_en_la_curva).xright_b, Principal.band.lacurva_A_B_Temporal.Item(las_lineas_en_la_curva).yright_b)
                                GL.TexCoord2(1, 0)
                                GL.Vertex2(Principal.band.lacurva_A_B_Temporal.Item(las_lineas_en_la_curva).xright_a, Principal.band.lacurva_A_B_Temporal.Item(las_lineas_en_la_curva).yright_a)
                                GL.TexCoord2(0, 0)
                                GL.Vertex2(Principal.band.lacurva_A_B_Temporal.Item(las_lineas_en_la_curva).xleft_a, Principal.band.lacurva_A_B_Temporal.Item(las_lineas_en_la_curva).yleft_a)
                            Next
                        End If



                        GoTo afuera_alla
                        'dibuja la linea derecha
                        If Principal.band.lacurva_A_B_Temporal_derecha.Count > 0 Then
                            For las_lineas_en_la_curva = 0 To Principal.band.lacurva_A_B_Temporal_derecha.Count - 1
                                GL.TexCoord2(0, 1)
                                GL.Vertex2(Principal.band.lacurva_A_B_Temporal_derecha.Item(las_lineas_en_la_curva).xleft_b, Principal.band.lacurva_A_B_Temporal_derecha.Item(las_lineas_en_la_curva).yleft_b)
                                GL.TexCoord2(1, 1)
                                GL.Vertex2(Principal.band.lacurva_A_B_Temporal_derecha.Item(las_lineas_en_la_curva).xright_b, Principal.band.lacurva_A_B_Temporal_derecha.Item(las_lineas_en_la_curva).yright_b)
                                GL.TexCoord2(1, 0)
                                GL.Vertex2(Principal.band.lacurva_A_B_Temporal_derecha.Item(las_lineas_en_la_curva).xright_a, Principal.band.lacurva_A_B_Temporal_derecha.Item(las_lineas_en_la_curva).yright_a)
                                GL.TexCoord2(0, 0)
                                GL.Vertex2(Principal.band.lacurva_A_B_Temporal_derecha.Item(las_lineas_en_la_curva).xleft_a, Principal.band.lacurva_A_B_Temporal_derecha.Item(las_lineas_en_la_curva).yleft_a)
                            Next
                        End If

                        If Principal.band.lacurva_A_B_Temporal_derecha_2.Count > 0 Then
                            For las_lineas_en_la_curva = 0 To Principal.band.lacurva_A_B_Temporal_derecha_2.Count - 1
                                GL.TexCoord2(0, 1)
                                GL.Vertex2(Principal.band.lacurva_A_B_Temporal_derecha_2.Item(las_lineas_en_la_curva).xleft_b, Principal.band.lacurva_A_B_Temporal_derecha_2.Item(las_lineas_en_la_curva).yleft_b)
                                GL.TexCoord2(1, 1)
                                GL.Vertex2(Principal.band.lacurva_A_B_Temporal_derecha_2.Item(las_lineas_en_la_curva).xright_b, Principal.band.lacurva_A_B_Temporal_derecha_2.Item(las_lineas_en_la_curva).yright_b)
                                GL.TexCoord2(1, 0)
                                GL.Vertex2(Principal.band.lacurva_A_B_Temporal_derecha_2.Item(las_lineas_en_la_curva).xright_a, Principal.band.lacurva_A_B_Temporal_derecha_2.Item(las_lineas_en_la_curva).yright_a)
                                GL.TexCoord2(0, 0)
                                GL.Vertex2(Principal.band.lacurva_A_B_Temporal_derecha_2.Item(las_lineas_en_la_curva).xleft_a, Principal.band.lacurva_A_B_Temporal_derecha_2.Item(las_lineas_en_la_curva).yleft_a)
                            Next
                        End If

                        'dibuja la linea izquierda
                        If Principal.band.lacurva_A_B_Temporal_izquierda.Count > 0 Then
                            For las_lineas_en_la_curva = 0 To Principal.band.lacurva_A_B_Temporal_izquierda.Count - 1
                                GL.TexCoord2(0, 1)
                                GL.Vertex2(Principal.band.lacurva_A_B_Temporal_izquierda.Item(las_lineas_en_la_curva).xleft_b, Principal.band.lacurva_A_B_Temporal_izquierda.Item(las_lineas_en_la_curva).yleft_b)
                                GL.TexCoord2(1, 1)
                                GL.Vertex2(Principal.band.lacurva_A_B_Temporal_izquierda.Item(las_lineas_en_la_curva).xright_b, Principal.band.lacurva_A_B_Temporal_izquierda.Item(las_lineas_en_la_curva).yright_b)
                                GL.TexCoord2(1, 0)
                                GL.Vertex2(Principal.band.lacurva_A_B_Temporal_izquierda.Item(las_lineas_en_la_curva).xright_a, Principal.band.lacurva_A_B_Temporal_izquierda.Item(las_lineas_en_la_curva).yright_a)
                                GL.TexCoord2(0, 0)
                                GL.Vertex2(Principal.band.lacurva_A_B_Temporal_izquierda.Item(las_lineas_en_la_curva).xleft_a, Principal.band.lacurva_A_B_Temporal_izquierda.Item(las_lineas_en_la_curva).yleft_a)
                            Next
                        End If

                        'dibuja la linea izquierda
                        If Principal.band.lacurva_A_B_Temporal_izquierda_2.Count > 0 Then
                            For las_lineas_en_la_curva = 0 To Principal.band.lacurva_A_B_Temporal_izquierda_2.Count - 1
                                GL.TexCoord2(0, 1)
                                GL.Vertex2(Principal.band.lacurva_A_B_Temporal_izquierda_2.Item(las_lineas_en_la_curva).xleft_b, Principal.band.lacurva_A_B_Temporal_izquierda_2.Item(las_lineas_en_la_curva).yleft_b)
                                GL.TexCoord2(1, 1)
                                GL.Vertex2(Principal.band.lacurva_A_B_Temporal_izquierda_2.Item(las_lineas_en_la_curva).xright_b, Principal.band.lacurva_A_B_Temporal_izquierda_2.Item(las_lineas_en_la_curva).yright_b)
                                GL.TexCoord2(1, 0)
                                GL.Vertex2(Principal.band.lacurva_A_B_Temporal_izquierda_2.Item(las_lineas_en_la_curva).xright_a, Principal.band.lacurva_A_B_Temporal_izquierda_2.Item(las_lineas_en_la_curva).yright_a)
                                GL.TexCoord2(0, 0)
                                GL.Vertex2(Principal.band.lacurva_A_B_Temporal_izquierda_2.Item(las_lineas_en_la_curva).xleft_a, Principal.band.lacurva_A_B_Temporal_izquierda_2.Item(las_lineas_en_la_curva).yleft_a)
                            Next
                        End If
afuera_alla:
                        GL.End()

                        GL.Disable(EnableCap.AlphaTest)
                        GL.Disable(EnableCap.Texture2D)

                    Catch ex As Exception
                        Dim EEE As String = ex.Message
                        EEE = Nothing
                    End Try
                End If
            End If
        End If
        GL.Flush()
        Try
            ClearMemory()
        Catch
        End Try
        'hasta aca los modelos de curva guia A_B
    End Sub


    Public Sub dibuja_lineas_guia()


        If Principal.band.Modo = 1 Then

            If Principal.band.PuntoA_Coordenadas.latitud <> 0 And Principal.band.PuntoA_Coordenadas.longitud <> 0 And Principal.band.PuntoB_Coordenadas.latitud <> 0 And Principal.band.PuntoB_Coordenadas.longitud <> 0 Then
                Try


                    GL.Enable(EnableCap.Texture2D)
                    GL.Disable(EnableCap.DepthTest)
                    GL.Enable(EnableCap.Blend)
                    GL.Color4(Color.White)
                    GL.BindTexture(TextureTarget.Texture2D, Principal.color_rojo)

                    GL.Begin(BeginMode.Quads)
                    GL.TexCoord2(0, 1)
                    GL.Vertex2(Principal.band.linea_A_B.xleft_b, Principal.band.linea_A_B.yleft_b)
                    GL.TexCoord2(1, 1)
                    GL.Vertex2(Principal.band.linea_A_B.xright_b, Principal.band.linea_A_B.yright_b)
                    GL.TexCoord2(1, 0)
                    GL.Vertex2(Principal.band.linea_A_B.xright_a, Principal.band.linea_A_B.yright_a)
                    GL.TexCoord2(0, 0)
                    GL.Vertex2(Principal.band.linea_A_B.xleft_a, Principal.band.linea_A_B.yleft_a)

                    GL.End()

                    GL.Disable(EnableCap.AlphaTest)
                    GL.Disable(EnableCap.Texture2D)

                    GL.Enable(EnableCap.Texture2D)
                    GL.Disable(EnableCap.DepthTest)
                    GL.Enable(EnableCap.Blend)
                    GL.Color4(Color.White)
                    GL.BindTexture(TextureTarget.Texture2D, Principal.color_azul)

                    GL.Begin(BeginMode.Quads)

                    GL.TexCoord2(0, 1)
                    GL.Vertex2(Principal.band.linea_A_B_izq.xleft_b, Principal.band.linea_A_B_izq.yleft_b)
                    GL.TexCoord2(1, 1)
                    GL.Vertex2(Principal.band.linea_A_B_izq.xright_b, Principal.band.linea_A_B_izq.yright_b)
                    GL.TexCoord2(1, 0)
                    GL.Vertex2(Principal.band.linea_A_B_izq.xright_a, Principal.band.linea_A_B_izq.yright_a)
                    GL.TexCoord2(0, 0)
                    GL.Vertex2(Principal.band.linea_A_B_izq.xleft_a, Principal.band.linea_A_B_izq.yleft_a)

                    GL.End()

                    GL.Disable(EnableCap.AlphaTest)
                    GL.Disable(EnableCap.Texture2D)

                    GL.Enable(EnableCap.Texture2D)
                    GL.Disable(EnableCap.DepthTest)
                    GL.Enable(EnableCap.Blend)
                    GL.Color4(Color.White)
                    GL.BindTexture(TextureTarget.Texture2D, Principal.color_violeta)
                    GL.Begin(BeginMode.Quads)

                    GL.TexCoord2(0, 1)
                    GL.Vertex2(Principal.band.linea_A_B_der.xleft_b, Principal.band.linea_A_B_der.yleft_b)
                    GL.TexCoord2(1, 1)
                    GL.Vertex2(Principal.band.linea_A_B_der.xright_b, Principal.band.linea_A_B_der.yright_b)
                    GL.TexCoord2(1, 0)
                    GL.Vertex2(Principal.band.linea_A_B_der.xright_a, Principal.band.linea_A_B_der.yright_a)
                    GL.TexCoord2(0, 0)
                    GL.Vertex2(Principal.band.linea_A_B_der.xleft_a, Principal.band.linea_A_B_der.yleft_a)

                    GL.End()

                    GL.Disable(EnableCap.AlphaTest)
                    GL.Disable(EnableCap.Texture2D)


                    'cabeceras
                    GL.Enable(EnableCap.Texture2D)
                    GL.Disable(EnableCap.DepthTest)
                    GL.Enable(EnableCap.Blend)
                    GL.Color4(Color.White)
                    GL.BindTexture(TextureTarget.Texture2D, Principal.color_blanco)

                    GL.Begin(BeginMode.Quads)



                    GL.TexCoord2(0, 1)
                    GL.Vertex2(Principal.band.Cabecera_A.xleft_b, Principal.band.Cabecera_A.yleft_b)
                    GL.TexCoord2(1, 1)
                    GL.Vertex2(Principal.band.Cabecera_A.xright_b, Principal.band.Cabecera_A.yright_b)
                    GL.TexCoord2(1, 0)
                    GL.Vertex2(Principal.band.Cabecera_A.xright_a, Principal.band.Cabecera_A.yright_a)
                    GL.TexCoord2(0, 0)
                    GL.Vertex2(Principal.band.Cabecera_A.xleft_a, Principal.band.Cabecera_A.yleft_a)

                    GL.TexCoord2(0, 1)
                    GL.Vertex2(Principal.band.Cabecera_B.xleft_b, Principal.band.Cabecera_B.yleft_b)
                    GL.TexCoord2(1, 1)
                    GL.Vertex2(Principal.band.Cabecera_B.xright_b, Principal.band.Cabecera_B.yright_b)
                    GL.TexCoord2(1, 0)
                    GL.Vertex2(Principal.band.Cabecera_B.xright_a, Principal.band.Cabecera_B.yright_a)
                    GL.TexCoord2(0, 0)
                    GL.Vertex2(Principal.band.Cabecera_B.xleft_a, Principal.band.Cabecera_B.yleft_a)

                    GL.End()

                    GL.Disable(EnableCap.AlphaTest)
                    GL.Disable(EnableCap.Texture2D)
                    'hasta aca cabeceras


                Catch ex As Exception
                End Try
            End If
        End If
        'hasta acá lineas guia

        'modelos de curva guia A_B
        If Principal.band.Modo = 2 Then
            If Principal.band.Curva.Count > 0 Then
                Try


                    GL.Enable(EnableCap.Texture2D)
                    GL.Disable(EnableCap.DepthTest)
                    GL.Enable(EnableCap.Blend)
                    GL.Color4(Color.White)
                    GL.BindTexture(TextureTarget.Texture2D, Principal.color_rojo)

                    GL.Begin(BeginMode.Quads)
                    If Principal.band.lacurva_A_B.Count > 0 Then
                        For las_lineas_en_la_curva = 0 To Principal.band.lacurva_A_B.Count - 1
                            GL.TexCoord2(0, 1)
                            GL.Vertex2(Principal.band.lacurva_A_B.Item(las_lineas_en_la_curva).xleft_b, Principal.band.lacurva_A_B.Item(las_lineas_en_la_curva).yleft_b)
                            GL.TexCoord2(1, 1)
                            GL.Vertex2(Principal.band.lacurva_A_B.Item(las_lineas_en_la_curva).xright_b, Principal.band.lacurva_A_B.Item(las_lineas_en_la_curva).yright_b)
                            GL.TexCoord2(1, 0)
                            GL.Vertex2(Principal.band.lacurva_A_B.Item(las_lineas_en_la_curva).xright_a, Principal.band.lacurva_A_B.Item(las_lineas_en_la_curva).yright_a)
                            GL.TexCoord2(0, 0)
                            GL.Vertex2(Principal.band.lacurva_A_B.Item(las_lineas_en_la_curva).xleft_a, Principal.band.lacurva_A_B.Item(las_lineas_en_la_curva).yleft_a)
                        Next
                    End If
                    GL.End()

                    GL.Disable(EnableCap.AlphaTest)
                    GL.Disable(EnableCap.Texture2D)

                    GL.Enable(EnableCap.Texture2D)
                    GL.Disable(EnableCap.DepthTest)
                    GL.Enable(EnableCap.Blend)
                    GL.Color4(Color.White)
                    GL.BindTexture(TextureTarget.Texture2D, Principal.color_azul)

                    GL.Begin(BeginMode.Quads)

                    If Principal.band.lacurva_A_B_izq.Count > 0 Then
                        For las_lineas_en_la_curva = 0 To Principal.band.lacurva_A_B_izq.Count - 1
                            GL.TexCoord2(0, 1)
                            GL.Vertex2(Principal.band.lacurva_A_B_izq.Item(las_lineas_en_la_curva).xleft_b, Principal.band.lacurva_A_B_izq.Item(las_lineas_en_la_curva).yleft_b)
                            GL.TexCoord2(1, 1)
                            GL.Vertex2(Principal.band.lacurva_A_B_izq.Item(las_lineas_en_la_curva).xright_b, Principal.band.lacurva_A_B_izq.Item(las_lineas_en_la_curva).yright_b)
                            GL.TexCoord2(1, 0)
                            GL.Vertex2(Principal.band.lacurva_A_B_izq.Item(las_lineas_en_la_curva).xright_a, Principal.band.lacurva_A_B_izq.Item(las_lineas_en_la_curva).yright_a)
                            GL.TexCoord2(0, 0)
                            GL.Vertex2(Principal.band.lacurva_A_B_izq.Item(las_lineas_en_la_curva).xleft_a, Principal.band.lacurva_A_B_izq.Item(las_lineas_en_la_curva).yleft_a)
                        Next
                    End If

                    GL.End()

                    GL.Disable(EnableCap.AlphaTest)
                    GL.Disable(EnableCap.Texture2D)

                    GL.Enable(EnableCap.Texture2D)
                    GL.Disable(EnableCap.DepthTest)
                    GL.Enable(EnableCap.Blend)
                    GL.Color4(Color.White)
                    GL.BindTexture(TextureTarget.Texture2D, Principal.color_violeta)
                    GL.Begin(BeginMode.Quads)

                    If Principal.band.lacurva_A_B_izq.Count > 0 Then
                        For las_lineas_en_la_curva = 0 To Principal.band.lacurva_A_B_der.Count - 1
                            GL.TexCoord2(0, 1)
                            GL.Vertex2(Principal.band.lacurva_A_B_der.Item(las_lineas_en_la_curva).xleft_b, Principal.band.lacurva_A_B_der.Item(las_lineas_en_la_curva).yleft_b)
                            GL.TexCoord2(1, 1)
                            GL.Vertex2(Principal.band.lacurva_A_B_der.Item(las_lineas_en_la_curva).xright_b, Principal.band.lacurva_A_B_der.Item(las_lineas_en_la_curva).yright_b)
                            GL.TexCoord2(1, 0)
                            GL.Vertex2(Principal.band.lacurva_A_B_der.Item(las_lineas_en_la_curva).xright_a, Principal.band.lacurva_A_B_der.Item(las_lineas_en_la_curva).yright_a)
                            GL.TexCoord2(0, 0)
                            GL.Vertex2(Principal.band.lacurva_A_B_der.Item(las_lineas_en_la_curva).xleft_a, Principal.band.lacurva_A_B_der.Item(las_lineas_en_la_curva).yleft_a)
                        Next
                    End If

                    GL.End()

                    GL.Disable(EnableCap.AlphaTest)
                    GL.Disable(EnableCap.Texture2D)

                    'cabeceras
                    GL.Enable(EnableCap.Texture2D)
                    GL.Disable(EnableCap.DepthTest)
                    GL.Enable(EnableCap.Blend)
                    GL.Color4(Color.White)
                    GL.BindTexture(TextureTarget.Texture2D, Principal.color_blanco)

                    GL.Begin(BeginMode.Quads)



                    GL.TexCoord2(0, 1)
                    GL.Vertex2(Principal.band.Cabecera_A.xleft_b, Principal.band.Cabecera_A.yleft_b)
                    GL.TexCoord2(1, 1)
                    GL.Vertex2(Principal.band.Cabecera_A.xright_b, Principal.band.Cabecera_A.yright_b)
                    GL.TexCoord2(1, 0)
                    GL.Vertex2(Principal.band.Cabecera_A.xright_a, Principal.band.Cabecera_A.yright_a)
                    GL.TexCoord2(0, 0)
                    GL.Vertex2(Principal.band.Cabecera_A.xleft_a, Principal.band.Cabecera_A.yleft_a)

                    GL.TexCoord2(0, 1)
                    GL.Vertex2(Principal.band.Cabecera_B.xleft_b, Principal.band.Cabecera_B.yleft_b)
                    GL.TexCoord2(1, 1)
                    GL.Vertex2(Principal.band.Cabecera_B.xright_b, Principal.band.Cabecera_B.yright_b)
                    GL.TexCoord2(1, 0)
                    GL.Vertex2(Principal.band.Cabecera_B.xright_a, Principal.band.Cabecera_B.yright_a)
                    GL.TexCoord2(0, 0)
                    GL.Vertex2(Principal.band.Cabecera_B.xleft_a, Principal.band.Cabecera_B.yleft_a)

                    GL.End()

                    GL.Disable(EnableCap.AlphaTest)
                    GL.Disable(EnableCap.Texture2D)
                    'hasta aca cabeceras


                Catch ex As Exception
                    Dim EEE As String = ex.Message
                    EEE = Nothing
            End Try
            End If
        End If
        'hasta aca los modelos de curva guia A_B
        GL.Flush()
        Try
            ClearMemory()
        Catch
        End Try
    End Sub
    Public Overridable Sub draw_skybox()


        GL.PushMatrix()

        ' Reset and transform the matrix.
        GL.LoadIdentity()
        If Principal.el_modelo_cinematico = 0 Then
            Dim lookat2 As OpenTK.Matrix4 = OpenTK.Matrix4.LookAt(0, 0, 0, -Principal.ortox, 0, Principal.ortoy, 0, 1, 0)
            GL.MatrixMode(MatrixMode.Modelview)
            GL.LoadMatrix(lookat2)
        Else
            Dim lookat2 As OpenTK.Matrix4 = OpenTK.Matrix4.LookAt(0, 0, 0, -Principal.ortox_cinematico, 0, Principal.ortoy_cinematico, 0, 1, 0)
            GL.MatrixMode(MatrixMode.Modelview)
            GL.LoadMatrix(lookat2)
        End If
        

        ' Enable/Disable features
        GL.PushAttrib(AttribMask.EnableBit)
        GL.Enable(EnableCap.Texture2D)
        GL.Disable(EnableCap.CullFace)
        GL.Disable(EnableCap.DepthTest)
        'GL.Disable(EnableCap.Lighting)
        GL.Disable(EnableCap.Blend)

        ' Just in case we set all vertices to white.
        GL.Color4(Color.White)


        ' Render the front quad
        If Principal.Button76.Text = "Modo de Pantalla : DIA" Then
            GL.BindTexture(TextureTarget.Texture2D, Principal.skybox_front)
        Else
            GL.BindTexture(TextureTarget.Texture2D, Principal.skybox_front_noche)
        End If
        GL.Begin(BeginMode.Quads)
        GL.TexCoord2(1, 1)
        GL.Vertex3(9.0F, -9.0F, -9.0F)
        GL.TexCoord2(0, 1)
        GL.Vertex3(-9.0F, -9.0F, -9.0F)
        GL.TexCoord2(0, 0)
        GL.Vertex3(-9.0F, 9.0F, -9.0F)
        GL.TexCoord2(1, 0)
        GL.Vertex3(9.0F, 9.0F, -9.0F)
        GL.End()

        GL.Color4(Color.White)
        ' Render the left quad
        If Principal.Button76.Text = "Modo de Pantalla : DIA" Then
            GL.BindTexture(TextureTarget.Texture2D, Principal.skybox_right)
        Else
            GL.BindTexture(TextureTarget.Texture2D, Principal.skybox_right_noche)
        End If
        GL.Begin(BeginMode.Quads)
        GL.TexCoord2(1, 1)
        GL.Vertex3(9.0F, -9.0F, 9.0F)
        GL.TexCoord2(0, 1)
        GL.Vertex3(9.0F, -9.0F, -9.0F)
        GL.TexCoord2(0, 0)
        GL.Vertex3(9.0F, 9.0F, -9.0F)
        GL.TexCoord2(1, 0)
        GL.Vertex3(9.0F, 9.0F, 9.0F)
        GL.End()

        ' Render the back quad
        If Principal.Button76.Text = "Modo de Pantalla : DIA" Then
            GL.BindTexture(TextureTarget.Texture2D, Principal.skybox_back)
        Else
            GL.BindTexture(TextureTarget.Texture2D, Principal.skybox_back_noche)
        End If
        GL.Begin(BeginMode.Quads)
        GL.TexCoord2(1, 1)
        GL.Vertex3(-9.0F, -9.0F, 9.0F)
        GL.TexCoord2(0, 1)
        GL.Vertex3(9.0F, -9.0F, 9.0F)
        GL.TexCoord2(0, 0)
        GL.Vertex3(9.0F, 9.0F, 9.0F)
        GL.TexCoord2(1, 0)
        GL.Vertex3(-9.0F, 9.0F, 9.0F)
        GL.End()

        ' Render the right quad
        If Principal.Button76.Text = "Modo de Pantalla : DIA" Then
            GL.BindTexture(TextureTarget.Texture2D, Principal.skybox_left)
        Else
            GL.BindTexture(TextureTarget.Texture2D, Principal.skybox_left_noche)
        End If
        GL.Begin(BeginMode.Quads)
        GL.TexCoord2(1, 1)
        GL.Vertex3(-9.0F, -9.0F, -9.0F)
        GL.TexCoord2(0, 1)
        GL.Vertex3(-9.0F, -9.0F, 9.0F)
        GL.TexCoord2(0, 0)
        GL.Vertex3(-9.0F, 9.0F, 9.0F)
        GL.TexCoord2(1, 0)
        GL.Vertex3(-9.0F, 9.0F, -9.0F)
        GL.End()

        ' Render the top quad
        If Principal.Button76.Text = "Modo de Pantalla : DIA" Then
            GL.BindTexture(TextureTarget.Texture2D, Principal.skybox_top)
        Else
            GL.BindTexture(TextureTarget.Texture2D, Principal.skybox_top_noche)
        End If
        GL.Begin(BeginMode.Quads)
        GL.TexCoord2(0, 1) '01
        GL.Vertex3(-9.0F, 9.0F, -9.0F)
        GL.TexCoord2(0, 0) '00
        GL.Vertex3(-9.0F, 9.0F, 9.0F)
        GL.TexCoord2(1, 0) '10
        GL.Vertex3(9.0F, 9.0F, 9.0F)
        GL.TexCoord2(1, 1) '11
        'GL.TexCoord2(1, 0)
        GL.Vertex3(9.0F, 9.0F, -9.0F)
        GL.End()

        'Render the bottom quad
        If Principal.Button76.Text = "Modo de Pantalla : DIA" Then
            GL.BindTexture(TextureTarget.Texture2D, Principal.skybox_bottom)
        Else
            GL.BindTexture(TextureTarget.Texture2D, Principal.skybox_bottom_noche)
        End If
        GL.Begin(BeginMode.Quads)
        'GL.Color4(Color.White)
        GL.TexCoord2(1, 1)
        GL.Vertex3(-9.0F, -9.0F, -9.0F)
        GL.TexCoord2(0, 1)
        GL.Vertex3(-9.0F, -9.0F, 9.0F)
        GL.TexCoord2(0, 0)
        GL.Vertex3(9.0F, -9.0F, 9.0F)
        GL.TexCoord2(1, 0)
        GL.Vertex3(9.0F, -9.0F, -9.0F)
        GL.End()


        ' Restore enable bits and matrix
        'la_matriz = Nothing
        GL.PopAttrib()
        GL.PopMatrix()
        GL.Enable(EnableCap.CullFace)
        GL.Disable(EnableCap.Texture2D)
        GL.Enable(EnableCap.DepthTest)
        GL.Enable(EnableCap.Blend)

        'hasta aca el skybox

        GL.Flush()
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


    Public Sub New()



    End Sub
End Class

