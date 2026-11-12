Imports OpenTK
Imports OpenTK.Graphics.OpenGL

Imports System.IO


Public Class Suelo

    'Private localmR As OGL
    Dim rows As Integer = 1100
    Dim columns As Integer = 1100
    Dim gril As Double = 7.333333333
    Public tamaño_imagen As Single
    Dim desplazamiento_x As Integer
    Dim desplazamiento_y As Integer


    Public Sub New()


    End Sub

    Public Overridable Sub draw()


        GL.Enable(EnableCap.Texture2D)
        If Principal.Button76.Text = "Modo de Pantalla : DIA" Then
            GL.BindTexture(TextureTarget.Texture2D, Principal.textureID)
        Else
            GL.BindTexture(TextureTarget.Texture2D, Principal.textureID_noche)
        End If

        GL.Begin(BeginMode.Polygon)
        GL.Color3(Color.White)

        GL.TexCoord2(0.0F, 0.0F)
        GL.Vertex3((-11000 + +desplazamiento_x), (11000.0F + desplazamiento_y), -1.0F)


        GL.TexCoord2(0.0F, 3000.0F)
        GL.Vertex3((-11000.0F + desplazamiento_x), (-11000.0F + +desplazamiento_y), -1.0F)


        GL.TexCoord2(3000.0F, 3000.0F)
        GL.Vertex3((11000.0F + +desplazamiento_x), (-11000.0F + +desplazamiento_y), -1.0F)


        GL.TexCoord2(3000.0F, 0.0F)
        GL.Vertex3((11000.0F + desplazamiento_x), (11000.0F + desplazamiento_y), -1.0F)

        GL.End()
        GL.PopMatrix()
        GL.Disable(EnableCap.Texture2D)

    End Sub


    Public Overridable Sub posicion(ByVal x As Double, ByVal y As Double, ByVal vista_x As Single, ByVal vista_y As Single, ByVal vista_z As Single)


        desplazamiento_x = CInt(x / gril)
        desplazamiento_x = desplazamiento_x * gril
        desplazamiento_y = CInt(y / gril)
        desplazamiento_y = desplazamiento_y * gril
    End Sub
  
End Class