Public Class Dimensiones
    Private INRP_X As Double 'Internal Navigation Reference Point X
    Private INRP_Y As Double 'Internal Navigation Reference Point Y
    Private INRP_Z As Double 'Internal Navigation Reference Point Z
    Private ITRP_X As Double 'Internal Tractor Reference Point X
    Private ITRP_Y As Double 'Internal Tractor Reference Point Y
    Private ITRP_Z As Double 'Internal Tractor Reference Point Z
    Private ICRP_X As Double 'Internal Conector Reference Point X
    Private ICRP_Y As Double 'Internal Conector Reference Point Y
    Private ICRP_Z As Double 'Internal Conector Reference Point Z
    Private IDRP_X As Double 'Internal Device Reference Point X
    Private IDRP_Y As Double 'Internal Device Reference Point Y
    Private IDRP_Z As Double 'Internal Device Reference Point Z
    Private IDERP_X As New List(Of List(Of Double)) 'Internal Device Element Reference Point X
    Private IDERP_Y As New List(Of List(Of Double)) 'Internal Device Element Reference Point Y
    Private IDERP_Z As New List(Of List(Of Double)) 'Internal Device Element Reference Point Z

    Public Sub New()
        'crea las noventa listas
        For numero_de_lista = 1 To 6
            Dim lista_device_element As New List(Of Double)
            For numero_elemento = 1 To 91
                Dim device_element As New Double
                lista_device_element.Add(device_element)
                device_element = Nothing
            Next
            IDERP_X.Add(lista_device_element)
            lista_device_element = Nothing
        Next
    End Sub
    'NAVIGATION Reference Point (GPS)
    'Navigation Reference Point X
    Public Property NRP_X() As Double

        Get
            Return INRP_X
        End Get

        Set(ByVal valor_INRP_X As Double)
            INRP_X = valor_INRP_X
        End Set

    End Property
    'Navigation Reference Point Y
    Public Property NRP_Y() As Double

        Get
            Return INRP_Y
        End Get

        Set(ByVal valor_INRP_Y As Double)
            INRP_Y = valor_INRP_Y
        End Set

    End Property

    'Navigation Reference Point Z
    Public Property NRP_Z() As Double

        Get
            Return INRP_Z
        End Get

        Set(ByVal valor_INRP_Z As Double)
            INRP_Z = valor_INRP_Z
        End Set

    End Property
    'TRACTOR (Centro del eje trasero del Tractor)
    'Tractor Reference Point X
    Public Property TRP_X() As Double

        Get
            Return ITRP_X
        End Get

        Set(ByVal valor_ITRP_X As Double)
            ITRP_X = valor_ITRP_X
        End Set

    End Property
    'Tractor Reference Point Y
    Public Property TRP_Y() As Double

        Get
            Return ITRP_Y
        End Get

        Set(ByVal valor_ITRP_Y As Double)
            ITRP_Y = valor_ITRP_Y
        End Set

    End Property

    'Tractor Reference Point Z
    Public Property TRP_Z() As Double

        Get
            Return ITRP_Z
        End Get

        Set(ByVal valor_ITRP_Z As Double)
            ITRP_Z = valor_ITRP_Z
        End Set

    End Property

    'CONNECTOR Reference Point (Enganche del tractor)
    'Connector Reference Point X
    Public Property CRP_X() As Double

        Get
            Return ICRP_X
        End Get

        Set(ByVal valor_ICRP_X As Double)
            ICRP_X = valor_ICRP_X
        End Set

    End Property
    'Connector Reference Point Y
    Public Property CRP_Y() As Double

        Get
            Return ICRP_Y
        End Get

        Set(ByVal valor_ICRP_Y As Double)
            ICRP_Y = valor_ICRP_Y
        End Set

    End Property

    'Connector Reference Point Z
    Public Property CRP_Z() As Double

        Get
            Return ICRP_Z
        End Get

        Set(ByVal valor_ICRP_Z As Double)
            ICRP_Z = valor_ICRP_Z
        End Set

    End Property


    'DEVICE Reference Pont (Centro del eje de la sembradora)
    'Device Reference Point X
    Public Property DRP_X() As Double

        Get
            Return IDRP_X
        End Get

        Set(ByVal valor_IDRP_X As Double)
            IDRP_X = valor_IDRP_X
        End Set

    End Property
    'Device Reference Point Y
    Public Property DRP_Y() As Double

        Get
            Return IDRP_Y
        End Get

        Set(ByVal valor_IDRP_Y As Double)
            IDRP_Y = valor_IDRP_Y
        End Set

    End Property

    'Device Reference Point Z
    Public Property DRP_Z() As Double

        Get
            Return IDRP_Z
        End Get

        Set(ByVal valor_IDRP_Z As Double)
            IDRP_Z = valor_IDRP_Z
        End Set

    End Property

    'DEVICE Element Reference Point (Coordenadas de los elementos del implemento [cuerpos de siembra, fertilizacion, picos dosificadores, etc])
    'Device Element Reference Point Siembra X
    Public Property DERP_X() As List(Of List(Of Double))

        Get
            Return IDERP_X
        End Get

        Set(ByVal valor_IDERP_X As List(Of List(Of Double)))
            IDERP_X = valor_IDERP_X
        End Set

    End Property
    'Device Reference Point Y
    Public Property DERP_Y() As List(Of List(Of Double))

        Get
            Return IDERP_Y
        End Get

        Set(ByVal valor_IDERP_Y As List(Of List(Of Double)))
            IDERP_Y = valor_IDERP_Y
        End Set

    End Property

    'Device Reference Point Z
    Public Property DERP_Z() As List(Of List(Of Double))

        Get
            Return IDERP_Z
        End Get

        Set(ByVal valor_IDERP_Z As List(Of List(Of Double)))
            IDERP_Z = valor_IDERP_Z
        End Set

    End Property


End Class
