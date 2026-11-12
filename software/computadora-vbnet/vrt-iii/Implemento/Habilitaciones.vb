Public Class Habilitaciones
    Private ielementos As New List(Of List(Of Boolean)) 'Habilitación de los elementos
    Private ielementos_de_modulo As New List(Of List(Of List(Of Boolean))) 'Habilitación de los elementos de módulo
    Public Sub New()
        'crea los 5 niveles de noventa listas
        For numero_de_lista = 1 To 6
            Dim lista_device_element As New List(Of Boolean)
            For numero_elemento = 1 To 91
                Dim device_element As New Boolean
                lista_device_element.Add(device_element)
                device_element = Nothing
            Next
            ielementos.Add(lista_device_element)
            lista_device_element = Nothing
        Next

        'crea los modulos y sus elementos
        For numero_de_modulo = 1 To 9
            Dim lista_tipo_de_elemento As New List(Of List(Of Boolean))
            For tipo_de_elemento = 1 To 5
                If tipo_de_elemento = 2 Then
                    Dim lista_de_elemento As New List(Of Boolean)
                    For numero_elemento = 1 To 5
                        Dim device_element As New Boolean
                        lista_de_elemento.Add(device_element)
                        device_element = Nothing
                    Next
                    lista_tipo_de_elemento.Add(lista_de_elemento)
                    lista_de_elemento = Nothing
                End If

                If tipo_de_elemento = 3 Then
                    Dim lista_de_elemento As New List(Of Boolean)
                    For numero_elemento = 1 To 4
                        Dim device_element As New Boolean
                        lista_de_elemento.Add(device_element)
                        device_element = Nothing
                    Next
                    lista_tipo_de_elemento.Add(lista_de_elemento)
                    lista_de_elemento = Nothing
                End If

                If tipo_de_elemento = 4 Then
                    Dim lista_de_elemento As New List(Of Boolean)
                    For numero_elemento = 1 To 2
                        Dim device_element As New Boolean
                        lista_de_elemento.Add(device_element)
                        device_element = Nothing
                    Next
                    lista_tipo_de_elemento.Add(lista_de_elemento)
                    lista_de_elemento = Nothing
                End If

                If tipo_de_elemento = 5 Then
                    Dim lista_de_elemento As New List(Of Boolean)
                    For numero_elemento = 1 To 5
                        Dim device_element As New Boolean
                        lista_de_elemento.Add(device_element)
                        device_element = Nothing
                    Next
                    lista_tipo_de_elemento.Add(lista_de_elemento)
                    lista_de_elemento = Nothing
                End If

            Next
            ielementos_de_modulo.Add(lista_tipo_de_elemento)
            lista_tipo_de_elemento = Nothing
        Next

        'Acá tiene que levantar los valores de habilitación de la base de datos
        'Falta armar las habilitaciones de las alarmas
    End Sub

    'Elementos
    Public Property elementos() As List(Of List(Of Boolean))

        Get
            Return Ielementos
        End Get

        Set(ByVal valor_Ielementos As List(Of List(Of Boolean)))
            Ielementos = valor_Ielementos
        End Set

    End Property

    'Elementos de módulo
    Public Property elementos_de_modulo() As List(Of List(Of List(Of Boolean)))

        Get
            Return ielementos_de_modulo
        End Get

        Set(ByVal valor_Ielementos_de_modulo As List(Of List(Of List(Of Boolean))))
            ielementos_de_modulo = valor_Ielementos_de_modulo
        End Set

    End Property

End Class
