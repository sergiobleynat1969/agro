Imports OpenTK.Graphics.OpenGL
Imports OpenTK

Public Class PathCreated

    Private Declare Auto Function SetProcessWorkingSetSize Lib "kernel32.dll" (ByVal procHandle As IntPtr, ByVal min As Int32, ByVal max As Int32) As Boolean
    Private localmR As OGL
    Dim colores As New List(Of Color)
    Public la_distancia As New Double
   


    Public Sub New()

        colores.Add(Color.FromArgb(0, Color.Transparent))
        colores.Add(Color.FromArgb(125, Color.Yellow))
        colores.Add(Color.FromArgb(125, Color.Red))
        colores.Add(Color.FromArgb(125, Color.Blue))
        colores.Add(Color.FromArgb(125, Color.Black))
        colores.Add(Color.FromArgb(50, Color.LimeGreen))
        colores.Add(Color.FromArgb(50, Color.Orange))
        colores.Add(Color.FromArgb(50, Color.Khaki))
        colores.Add(Color.FromArgb(50, Color.Cyan))
        colores.Add(Color.FromArgb(50, Color.Magenta))
        colores.Add(Color.FromArgb(50, Color.DarkGreen))
        colores.Add(Color.FromArgb(50, Color.Gainsboro))
        colores.Add(Color.FromArgb(50, Color.Gold))
        colores.Add(Color.FromArgb(50, Color.Fuchsia))
        colores.Add(Color.FromArgb(50, Color.Honeydew))
        colores.Add(Color.FromArgb(50, Color.Salmon))
        colores.Add(Color.FromArgb(50, Color.Tan))
        colores.Add(Color.FromArgb(50, Color.Indigo))
        colores.Add(Color.FromArgb(50, Color.LightSkyBlue))
        colores.Add(Color.FromArgb(50, Color.Firebrick))
        colores.Add(Color.FromArgb(50, Color.DimGray))
        colores.Add(Color.FromArgb(50, Color.PaleVioletRed))
        colores.Add(Color.FromArgb(50, Color.Orchid))
        colores.Add(Color.FromArgb(50, Color.Navy))
        colores.Add(Color.FromArgb(50, Color.Olive))
        colores.Add(Color.FromArgb(50, Color.BurlyWood))
        colores.Add(Color.FromArgb(50, Color.Turquoise))
    End Sub

  
 
    Public Overridable Sub drawcomplete()

        Try
            Dim rutas_corte As New List(Of Computadora.Puntos)
            Dim rutas2 As New List(Of Puntos)
            Dim rutas2_A As New List(Of Puntos)

            
                rutas2.AddRange(Principal.matriz_visualizable_puntos_grandes_1)
           
                rutas2_A.AddRange(Principal.matriz_visualizable_puntos_grandes_1_A)


            For Each puntos_grandes_corte As Puntos In rutas2
                If CDbl(puntos_grandes_corte.x_right_ant) >= CDbl(Principal.xgps - (Principal.ancho_de_trabajo * 2)) And CDbl(puntos_grandes_corte.x_right_ant) <= CDbl(Principal.xgps + (Principal.ancho_de_trabajo * 2)) And CDbl(puntos_grandes_corte.y_right_ant) >= CDbl(Principal.ygps - (Principal.ancho_de_trabajo * 2)) And CDbl(puntos_grandes_corte.y_right_ant) <= CDbl(Principal.ygps + (Principal.ancho_de_trabajo * 2)) Then
                    rutas_corte.Add(puntos_grandes_corte)
                End If
            Next
            'Principal.variableR.buffer_de_corte = rutas2
            Principal.variableR.buffer_de_corte.Clear()
            Principal.variableR.buffer_de_corte.AddRange(rutas_corte)
            'Principal.variableR.buffer_de_corte = rutas_corte
            rutas_corte = Nothing



            GL.Begin(BeginMode.Triangles)


            'dibija los triangulos del mapa de prescripción
            If Principal.matriz_visualizable_prescripcion_1.Count > 0 And Principal.mostrar_mapa(1) Then

                For los_triangulos = 0 To Principal.matriz_visualizable_prescripcion_1.Count - 1
                    GL.Color4(colores(Principal.matriz_visualizable_prescripcion_1(los_triangulos).color))
                    'GL.Color4(System.Drawing.Color.Red)
                    GL.Vertex2(Principal.matriz_visualizable_prescripcion_1(los_triangulos).x_1, Principal.matriz_visualizable_prescripcion_1(los_triangulos).y_1)

                    GL.Vertex2(Principal.matriz_visualizable_prescripcion_1(los_triangulos).x_2, Principal.matriz_visualizable_prescripcion_1(los_triangulos).y_2)

                    GL.Vertex2(Principal.matriz_visualizable_prescripcion_1(los_triangulos).x_3, Principal.matriz_visualizable_prescripcion_1(los_triangulos).y_3)
                Next

            End If

            If Principal.matriz_visualizable_prescripcion_2.Count > 0 And Principal.mostrar_mapa(2) Then

                For los_triangulos = 0 To Principal.matriz_visualizable_prescripcion_2.Count - 1
                    GL.Color4(colores(Principal.matriz_visualizable_prescripcion_2(los_triangulos).color))
                    'GL.Color4(System.Drawing.Color.Red)
                    GL.Vertex2(Principal.matriz_visualizable_prescripcion_2(los_triangulos).x_2, Principal.matriz_visualizable_prescripcion_2(los_triangulos).y_2)
                    GL.Vertex2(Principal.matriz_visualizable_prescripcion_2(los_triangulos).x_1, Principal.matriz_visualizable_prescripcion_2(los_triangulos).y_1)
                    GL.Vertex2(Principal.matriz_visualizable_prescripcion_2(los_triangulos).x_3, Principal.matriz_visualizable_prescripcion_2(los_triangulos).y_3)
                Next

            End If


            If Principal.matriz_visualizable_prescripcion_3.Count > 0 And Principal.mostrar_mapa(3) Then

                For los_triangulos = 0 To Principal.matriz_visualizable_prescripcion_3.Count - 1
                    GL.Color4(colores(Principal.matriz_visualizable_prescripcion_3(los_triangulos).color))
                    'GL.Color4(System.Drawing.Color.Red)
                    GL.Vertex2(Principal.matriz_visualizable_prescripcion_3(los_triangulos).x_2, Principal.matriz_visualizable_prescripcion_3(los_triangulos).y_2)
                    GL.Vertex2(Principal.matriz_visualizable_prescripcion_3(los_triangulos).x_1, Principal.matriz_visualizable_prescripcion_3(los_triangulos).y_1)
                    GL.Vertex2(Principal.matriz_visualizable_prescripcion_3(los_triangulos).x_3, Principal.matriz_visualizable_prescripcion_3(los_triangulos).y_3)
                Next

            End If


            If Principal.matriz_visualizable_prescripcion_4.Count > 0 And Principal.mostrar_mapa(4) Then

                For los_triangulos = 0 To Principal.matriz_visualizable_prescripcion_4.Count - 1
                    GL.Color4(colores(Principal.matriz_visualizable_prescripcion_4(los_triangulos).color))
                    'GL.Color4(System.Drawing.Color.Red)
                    GL.Vertex2(Principal.matriz_visualizable_prescripcion_4(los_triangulos).x_2, Principal.matriz_visualizable_prescripcion_4(los_triangulos).y_2)
                    GL.Vertex2(Principal.matriz_visualizable_prescripcion_4(los_triangulos).x_1, Principal.matriz_visualizable_prescripcion_4(los_triangulos).y_1)
                    GL.Vertex2(Principal.matriz_visualizable_prescripcion_4(los_triangulos).x_3, Principal.matriz_visualizable_prescripcion_4(los_triangulos).y_3)
                Next

            End If


            If Principal.matriz_visualizable_prescripcion_5.Count > 0 And Principal.mostrar_mapa(5) Then

                For los_triangulos = 0 To Principal.matriz_visualizable_prescripcion_5.Count - 1
                    GL.Color4(colores(Principal.matriz_visualizable_prescripcion_5(los_triangulos).color))
                    'GL.Color4(System.Drawing.Color.Red)
                    GL.Vertex2(Principal.matriz_visualizable_prescripcion_5(los_triangulos).x_2, Principal.matriz_visualizable_prescripcion_5(los_triangulos).y_2)
                    GL.Vertex2(Principal.matriz_visualizable_prescripcion_5(los_triangulos).x_1, Principal.matriz_visualizable_prescripcion_5(los_triangulos).y_1)
                    GL.Vertex2(Principal.matriz_visualizable_prescripcion_5(los_triangulos).x_3, Principal.matriz_visualizable_prescripcion_5(los_triangulos).y_3)
                Next

            End If
            'hasta aca
            If Not rutas2.Count = 0 Then
                If Principal.autorizacion_variable = Principal.dosificacion_variable Then
                    For Each puntos_grandes_A As Puntos In rutas2_A
                        'If (CDbl(puntos_grandes_A.cuadrante_x) >= CDbl(Principal.cuadrante2_puntos_grandes.Substring(0, 8)) - 1 And CDbl(puntos_grandes_A.cuadrante_x) <= CDbl(Principal.cuadrante2_puntos_grandes.Substring(0, 8)) + 1 And CDbl(puntos_grandes_A.cuadrante_y) >= CDbl(Principal.cuadrante2_puntos_grandes.Substring(8, 8)) - 1 And CDbl(puntos_grandes_A.cuadrante_y) <= CDbl(Principal.cuadrante2_puntos_grandes.Substring(8, 8)) + 1) Then
                        'If (puntos_grandes_A.cuadrante_x = Principal.cuadrante2_puntos_grandes.Substring(0, 8) And puntos_grandes_A.cuadrante_y = Principal.cuadrante2_puntos_grandes.Substring(8, 8)) Then
                        If Principal.Button76.Text = "Modo de Pantalla : DIA" Then
                            GL.Color4(colores(puntos_grandes_A.color1))
                        Else
                            If puntos_grandes_A.color1 = 1 Then
                                GL.Color4(colores(26))
                            Else
                                GL.Color4(colores(puntos_grandes_A.color1))
                            End If

                        End If
                        GL.Vertex2(puntos_grandes_A.x_left_ant, puntos_grandes_A.y_left_ant)
                        GL.Vertex2(puntos_grandes_A.x_right_ant, puntos_grandes_A.y_right_ant)
                        GL.Vertex2(puntos_grandes_A.x_left, puntos_grandes_A.y_left)

                        GL.Vertex2(puntos_grandes_A.x_left, puntos_grandes_A.y_left)
                        GL.Vertex2(puntos_grandes_A.x_right_ant, puntos_grandes_A.y_right_ant)
                        GL.Vertex2(puntos_grandes_A.x_right, puntos_grandes_A.y_right)
                        'End If
                    Next
                Else
                    For Each puntos_grandes As Puntos In rutas2
                        'If (CDbl(puntos_grandes_A.cuadrante_x) >= CDbl(Principal.cuadrante2_puntos_grandes.Substring(0, 8)) - 1 And CDbl(puntos_grandes_A.cuadrante_x) <= CDbl(Principal.cuadrante2_puntos_grandes.Substring(0, 8)) + 1 And CDbl(puntos_grandes_A.cuadrante_y) >= CDbl(Principal.cuadrante2_puntos_grandes.Substring(8, 8)) - 1 And CDbl(puntos_grandes_A.cuadrante_y) <= CDbl(Principal.cuadrante2_puntos_grandes.Substring(8, 8)) + 1) Then
                        'If (puntos_grandes_A.cuadrante_x = Principal.cuadrante2_puntos_grandes.Substring(0, 8) And puntos_grandes_A.cuadrante_y = Principal.cuadrante2_puntos_grandes.Substring(8, 8)) Then
                        If Principal.Button76.Text = "Modo de Pantalla : DIA" Then
                            GL.Color4(colores(puntos_grandes.color1))
                        Else
                            If puntos_grandes.color1 = 1 Then
                                GL.Color4(colores(26))
                            Else
                                GL.Color4(colores(puntos_grandes.color1))
                            End If

                        End If
                        GL.Vertex2(puntos_grandes.x_left_ant, puntos_grandes.y_left_ant)
                        GL.Vertex2(puntos_grandes.x_right_ant, puntos_grandes.y_right_ant)
                        GL.Vertex2(puntos_grandes.x_left, puntos_grandes.y_left)

                        GL.Vertex2(puntos_grandes.x_left, puntos_grandes.y_left)
                        GL.Vertex2(puntos_grandes.x_right_ant, puntos_grandes.y_right_ant)
                        GL.Vertex2(puntos_grandes.x_right, puntos_grandes.y_right)
                        'End If
                    Next
                End If
nop:

                'GoTo ddd
                'Matriz temporal
                If Principal.matriz_visualizable_temporal.Count > 0 Then
                    If Principal.pausa = False And Principal.no_dibuja = False Then

                        If Principal.Button76.Text = "Modo de Pantalla : DIA" Then
                            GL.Color4(colores(Principal.matriz_visualizable_temporal(0).color1))
                        Else
                            If Principal.matriz_visualizable_temporal(0).color1 = 1 Then
                                GL.Color4(colores(26))
                            Else
                                GL.Color4(colores(Principal.matriz_visualizable_temporal(0).color1))
                            End If

                        End If

                        GL.Vertex2(Principal.matriz_visualizable_temporal(0).x_left_ant, Principal.matriz_visualizable_temporal(0).y_left_ant)
                        GL.Vertex2(Principal.matriz_visualizable_temporal(0).x_right_ant, Principal.matriz_visualizable_temporal(0).y_right_ant)
                        GL.Vertex2(Principal.matriz_visualizable_temporal(0).x_left, Principal.matriz_visualizable_temporal(0).y_left)

                        GL.Vertex2(Principal.matriz_visualizable_temporal(0).x_left, Principal.matriz_visualizable_temporal(0).y_left)
                        GL.Vertex2(Principal.matriz_visualizable_temporal(0).x_right_ant, Principal.matriz_visualizable_temporal(0).y_right_ant)
                        GL.Vertex2(Principal.matriz_visualizable_temporal(0).x_right, Principal.matriz_visualizable_temporal(0).y_right)

                    End If
                    Principal.matriz_visualizable_temporal.Clear()
                End If
                GoTo ddd

                For Each puntos_grandes As Puntos In rutas2
                    'If (puntos_grandes.cuadrante_x >= CInt(Principal.cuadrante2_puntos_grandes.Substring(0, 8)) - 2 And puntos_grandes.cuadrante_x <= CInt(Principal.cuadrante2_puntos_grandes.Substring(0, 8)) + 2) Or (puntos_grandes.cuadrante_y >= CInt(Principal.cuadrante2_puntos_grandes.Substring(8, 8)) - 2 And puntos_grandes.cuadrante_y <= CInt(Principal.cuadrante2_puntos_grandes.Substring(8, 8)) + 2) Then Continue For
                    'If Not (puntos_grandes.cuadrante_x = Principal.cuadrante2_puntos_grandes.Substring(0, 8) And puntos_grandes.cuadrante_y = Principal.cuadrante2_puntos_grandes.Substring(8, 8)) Then
                    If CDbl(puntos_grandes.cuadrante_x) <= CDbl(Principal.cuadrante2_puntos_grandes.Substring(0, 8)) - 2 Or CDbl(puntos_grandes.cuadrante_x) >= CDbl(Principal.cuadrante2_puntos_grandes.Substring(0, 8)) + 2 Or CDbl(puntos_grandes.cuadrante_y) <= CDbl(Principal.cuadrante2_puntos_grandes.Substring(8, 8)) - 2 Or CDbl(puntos_grandes.cuadrante_y) >= CDbl(Principal.cuadrante2_puntos_grandes.Substring(8, 8)) + 2 Then

                        GL.Color4(colores(puntos_grandes.color1))
                        GL.Vertex2(puntos_grandes.x_left_ant, puntos_grandes.y_left_ant)
                        GL.Vertex2(puntos_grandes.x_right_ant, puntos_grandes.y_right_ant)
                        GL.Vertex2(puntos_grandes.x_left, puntos_grandes.y_left)

                        GL.Vertex2(puntos_grandes.x_left, puntos_grandes.y_left)
                        GL.Vertex2(puntos_grandes.x_right_ant, puntos_grandes.y_right_ant)
                        GL.Vertex2(puntos_grandes.x_right, puntos_grandes.y_right)

                    End If
                Next
ddd:




                GoTo afu
                For vuelta_de_prueba = 0 To rutas_corte.Count - 1
                    GL.Color4(Color.Blue)


                    GL.Vertex2(rutas_corte(vuelta_de_prueba).x_left_ant, rutas_corte(vuelta_de_prueba).y_left_ant)
                    GL.Vertex2(rutas_corte(vuelta_de_prueba).x_right_ant, rutas_corte(vuelta_de_prueba).y_right_ant)
                    GL.Vertex2(rutas_corte(vuelta_de_prueba).x_left, rutas_corte(vuelta_de_prueba).y_left)

                    GL.Vertex2(rutas_corte(vuelta_de_prueba).x_left, rutas_corte(vuelta_de_prueba).y_left)
                    GL.Vertex2(rutas_corte(vuelta_de_prueba).x_right_ant, rutas_corte(vuelta_de_prueba).y_right_ant)
                    GL.Vertex2(rutas_corte(vuelta_de_prueba).x_right, rutas_corte(vuelta_de_prueba).y_right)
                Next
afu:
            End If

            'Acá dibuja cada uno de los 5 mapas de prescripcion si es que esta habiliado a hacerlo

            'Hasta acá
            rutas_corte = Nothing
            rutas2 = Nothing
            rutas2_A = Nothing
            GL.End()
            GL.Flush()
            rutas2.Clear()
            rutas2_A.Clear()
            rutas_corte.Clear()
            Try
                'GC.Collect()
                ClearMemory()
            Catch
            End Try
        Catch ex As Exception
            Dim sdsds As String = ex.Message
            sdsds = Nothing
        End Try
    End Sub

    Private Sub ClearMemory()

        Try

            Dim Mem As Process
            Mem = Process.GetCurrentProcess()
            SetProcessWorkingSetSize(Mem.Handle, -1, -1)

        Catch ex As Exception
            'Control de errores
        End Try

    End Sub


End Class
