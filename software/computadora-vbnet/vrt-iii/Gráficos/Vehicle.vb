
Imports OpenTK.Graphics.OpenGL
Public Class Vehicle

    Dim angulo_implemento As Double
    Dim la_a As New Double
    Dim la_b As New Double
    Dim las_x As New Double
    Dim las_y As New Double
    Dim la_b_auxiliar As New Double
    Dim la_a_auxiliar As New Double
    Dim las_x2 As New Double
    Dim las_y2 As New Double
    Dim factor As New Double


    Public Overridable Sub draw()

        GL.Enable(EnableCap.CullFace)
        GL.PopMatrix()






        'vehiculo
        GL.Begin(BeginMode.Triangles)
        GL.Color4(0.0F, 0.0F, 1.0F, 1.0F)
        GL.Vertex3(0.0F, (3.0F), 0.0F)
        GL.Vertex3((-3.0F / 2.0F), 0.0F, 0.0F)
        GL.Vertex3((3.0F / 2.0F), 0.0F, 0.0F)
        GL.End()


        GL.Begin(BeginMode.Quads)
        'Si no hay moelo cinemático, dibuja el ancho de trabajo, sino, se lo da el modelo sinemático, por lo que no seria necesario
        If Principal.el_modelo_cinematico = 0 Then
            GL.Color4(0.0F, 0.0F, 0.0F, 1.0F)
            GL.Vertex2(-(Principal.ancho_de_trabajo / 2), -0.08F)
            GL.Vertex2((Principal.ancho_de_trabajo / 2), -0.08F)
            GL.Vertex2((Principal.ancho_de_trabajo / 2), 0.08F)
            GL.Vertex2(-(Principal.ancho_de_trabajo / 2), 0.08F)
        End If

        If Principal.el_modelo_cinematico <> 0 Then

            'Enganche
            GL.Color4(0.0F, 0.0F, 0.0F, 1.0F)
            GL.Vertex2(-0.1, -Principal.distancia_eje_enganche)
            GL.Vertex2(+0.1, -Principal.distancia_eje_enganche)
            GL.Vertex2(0.1, 0)
            GL.Vertex2(-0.1, 0)

            'Calculos
            'calculos del enganche
            Dim unosss As Double = Principal.cinematico.TB
            Dim dossss As Double = Principal.cinematico.IB
            If Principal.cinematico.TB = 0 And Principal.cinematico.IB = 0 And Principal.cinematico.IRP.latitud = 0 And Principal.cinematico.IRP.longitud = 0 Then
                angulo_implemento = 180
            Else
                angulo_implemento = (Principal.cinematico.TB - Principal.cinematico.IB) Mod 360
            End If
            la_a = Principal.distancia_enganche_implemento * (Math.Sin(Principal.utiles.grados_a_radianes(angulo_implemento)))
            la_b = la_a / (Math.Tan(Principal.utiles.grados_a_radianes(angulo_implemento)))
            If la_a = 0 Then la_b = 0
            las_x = 0.1 * (Math.Cos(Principal.utiles.grados_a_radianes(angulo_implemento)))
            las_y = las_x * (Math.Tan(Principal.utiles.grados_a_radianes(angulo_implemento)))

            la_b_auxiliar = (Principal.ancho_de_trabajo / 2) * (Math.Cos(Principal.utiles.grados_a_radianes(angulo_implemento)))
            la_a_auxiliar = (Principal.ancho_de_trabajo / 2) * (Math.Sin(Principal.utiles.grados_a_radianes(angulo_implemento)))
            las_x2 = 0.5 * (Math.Sin(Principal.utiles.grados_a_radianes(angulo_implemento)))
            las_y2 = 0.5 * (Math.Cos(Principal.utiles.grados_a_radianes(angulo_implemento)))

            GL.Color4(0.0F, 0.0F, 0.0F, 1.0F)
            'Lanza
            If angulo_implemento >= 180 Or angulo_implemento < 360 Then
                GL.Vertex2(-la_a + las_x, la_b - Principal.distancia_eje_enganche + las_y) 'Izquierda abajo
                GL.Vertex2(-la_a - las_x, la_b - Principal.distancia_eje_enganche - las_y) 'Derecha abajo
                GL.Vertex2(-las_x, -Principal.distancia_eje_enganche - las_y)
                GL.Vertex2(las_x, -Principal.distancia_eje_enganche + las_y)
            Else
                GL.Vertex2(la_a - las_x, la_b - Principal.distancia_eje_enganche - las_y) 'Izquierda abajo
                GL.Vertex2(la_a + las_x, la_b - Principal.distancia_eje_enganche - las_y) 'Derecha abajo
                GL.Vertex2(+las_x, -Principal.distancia_eje_enganche + las_y)
                GL.Vertex2(-las_x, -Principal.distancia_eje_enganche + las_y)
            End If

            'Sembradora
            If angulo_implemento > 180 Or angulo_implemento < 360 Then
                GL.Vertex2((-la_a + la_b_auxiliar - las_x2), la_b + la_a_auxiliar - Principal.distancia_eje_enganche + las_y2)
                GL.Vertex2((-la_a - la_b_auxiliar - las_x2), la_b - la_a_auxiliar - Principal.distancia_eje_enganche + las_y2)
                GL.Vertex2((-la_a - la_b_auxiliar + las_x2), la_b - la_a_auxiliar - Principal.distancia_eje_enganche - las_y2)
                GL.Vertex2(-la_a + la_b_auxiliar + las_x2, la_b + la_a_auxiliar - Principal.distancia_eje_enganche - las_y2)

            Else
                GL.Vertex2((-la_a + la_b_auxiliar - las_x2), la_b + la_a_auxiliar - Principal.distancia_eje_enganche + las_y2)
                GL.Vertex2((-la_a - la_b_auxiliar - las_x2), la_b - la_a_auxiliar - Principal.distancia_eje_enganche + las_y2)
                GL.Vertex2((-la_a - la_b_auxiliar + las_x2), la_b - la_a_auxiliar - Principal.distancia_eje_enganche - las_y2)
                GL.Vertex2(-la_a + la_b_auxiliar + las_x2, la_b + la_a_auxiliar - Principal.distancia_eje_enganche - las_y2)
            End If



        End If

        'guia
        factor = ((Principal.Opengl.pers - 10) * 0.0018) + 0.03
        GL.Color3(Color.White)
        If Principal.flagD = 3 Then
            GL.Vertex2(-0.5F * factor, -3.0F)
            GL.Vertex2(0.5F * factor, -3.0F)
            GL.Vertex2(0.5F * factor, 8.0F)
            GL.Vertex2(-0.5F * factor, 8.0F)
        Else
            GL.Vertex2(-0.5F * factor, -2.0F)
            GL.Vertex2(0.5F * factor, -2.0F)
            GL.Vertex2(0.5F * factor, 5.0F)
            GL.Vertex2(-0.5F * factor, 5.0F)
        End If
        GL.End()
        GL.Disable(EnableCap.CullFace)
    End Sub

End Class
