Module resolucion_de_pantalla
    Public Xtwips As Integer, Ytwips As Integer
    Public Xpixels As Integer, Ypixels As Integer

    Structure FRMSIZE
        Public Height As Long
        Public Width As Long
    End Structure

    Public RePosForm As Boolean
    Public DoResize As Boolean

    Sub Resize_For_Resolution(ByVal SFX As Single, _
     ByVal SFY As Single, MyForm As Form)
        Dim I As Integer
        Dim SFFont As Single

        If SFY >= SFX Then
            SFFont = SFX
        Else
            SFFont = SFY
        End If

        'SFFont = (SFX + SFY) / 2  ' average scale
        ' Size the Controls for the new resolution
        'On Error Resume Next  ' for read-only or nonexistent properties
        Try
            For I = 0 To MyForm.Controls.Count - 1
                Try

                    Dim DesignX As Integer = MyForm.Controls(I).Width
                    Dim DesignY As Integer = MyForm.Controls(I).Height

                    If TypeOf MyForm.Controls(I) Is ComboBox Then   ' cannot change Height
                        MyForm.Controls(I).Left = MyForm.Controls(I).Left * SFX
                        MyForm.Controls(I).Top = MyForm.Controls(I).Top * SFY
                        MyForm.Controls(I).Width = MyForm.Controls(I).Width * SFX
                    Else
                        MyForm.Controls(I).Left = MyForm.Controls(I).Left * SFX
                        MyForm.Controls(I).Top = MyForm.Controls(I).Top * SFY
                        MyForm.Controls(I).Width = MyForm.Controls(I).Width * SFX
                        MyForm.Controls(I).Height = MyForm.Controls(I).Height * SFY
                    End If
                    ' Be sure to resize and reposition before changing the FontSize
                    Dim estafuente As New System.Drawing.Font(MyForm.Controls(I).Font.Name, MyForm.Controls(I).Font.Size * SFFont)
                    MyForm.Controls(I).Font = estafuente
                    estafuente = Nothing
                    
                    If (TypeOf MyForm.Controls(I) Is GroupBox) Or (TypeOf MyForm.Controls(I) Is Panel) Then
                        'Si el control es un contenedor

                        For j = 0 To MyForm.Controls(I).Controls.Count - 1
                            Dim ScaleFactorX2 As Double = (MyForm.Controls(I).Controls(j).Width / DesignX)
                            Dim ScaleFactorY2 As Double = (MyForm.Controls(I).Controls(j).Height / DesignY)

                            Dim DesignX2 As Integer = MyForm.Controls(I).Width
                            Dim DesignY2 As Integer = MyForm.Controls(I).Height
                            Try

                                If TypeOf MyForm.Controls(I).Controls(j) Is ComboBox Then   ' cannot change Height
                                    MyForm.Controls(I).Controls(j).Left = CInt(MyForm.Controls(I).Controls(j).Left * ScaleFactorX2)
                                    MyForm.Controls(I).Controls(j).Top = CInt(MyForm.Controls(I).Controls(j).Top * ScaleFactorY2)
                                    MyForm.Controls(I).Controls(j).Width = CInt(MyForm.Controls(I).Controls(j).Width * ScaleFactorX2)
                                Else
                                    MyForm.Controls(I).Controls(j).Left = CInt(MyForm.Controls(I).Controls(j).Left * ScaleFactorX2)
                                    MyForm.Controls(I).Controls(j).Top = CInt(MyForm.Controls(I).Controls(j).Top * ScaleFactorY2)
                                    MyForm.Controls(I).Controls(j).Width = CInt(MyForm.Controls(I).Controls(j).Width * ScaleFactorX2)
                                    MyForm.Controls(I).Controls(j).Height = CInt(MyForm.Controls(I).Controls(j).Height * ScaleFactorY2)
                                End If
                                ' Be sure to resize and reposition before changing the FontSize
                                Dim SFFont2 As Integer = (MyForm.Controls(I).Width + MyForm.Controls(I).Height) / 2  ' average scale
                                Dim estafuente2 As New System.Drawing.Font(MyForm.Controls(I).Controls(j).Font.Name, MyForm.Controls(I).Controls(j).Font.Size * SFFont)
                                MyForm.Controls(I).Controls(j).Font = estafuente2
                                SFFont2 = Nothing
                                estafuente2 = Nothing
                                If (TypeOf MyForm.Controls(I).Controls(j) Is GroupBox) Or (TypeOf MyForm.Controls(I).Controls(j) Is Panel) Then
                                    'Si el control es un contenedor
                                    For k = 0 To MyForm.Controls(I).Controls(j).Controls.Count - 1
                                        Try
                                            Dim ScaleFactorX3 As Double = (MyForm.Controls(I).Controls(j).Width / DesignX2)
                                            Dim ScaleFactorY3 As Double = (MyForm.Controls(I).Controls(j).Height / DesignY2)
                                            If TypeOf MyForm.Controls(I).Controls(j).Controls(k) Is ComboBox Then   ' cannot change Height
                                                MyForm.Controls(I).Controls(j).Controls(k).Left = MyForm.Controls(I).Controls(j).Controls(k).Left * ScaleFactorX3
                                                MyForm.Controls(I).Controls(j).Controls(k).Top = MyForm.Controls(I).Controls(j).Controls(k).Top * ScaleFactorY3
                                                MyForm.Controls(I).Controls(j).Controls(k).Width = MyForm.Controls(I).Controls(j).Controls(k).Width * ScaleFactorX3
                                            Else
                                                MyForm.Controls(I).Controls(j).Controls(k).Left = MyForm.Controls(I).Controls(j).Controls(k).Left * ScaleFactorX3
                                                MyForm.Controls(I).Controls(j).Controls(k).Top = MyForm.Controls(I).Controls(j).Controls(k).Top * ScaleFactorY3
                                                MyForm.Controls(I).Controls(j).Controls(k).Width = MyForm.Controls(I).Controls(j).Controls(k).Width * ScaleFactorX3
                                                MyForm.Controls(I).Controls(j).Controls(k).Height = MyForm.Controls(I).Controls(j).Controls(k).Height * ScaleFactorY3
                                            End If
                                            ' Be sure to resize and reposition before changing the FontSize
                                            Dim SFFont3 As Integer = (MyForm.Controls(I).Controls(j).Controls(k).Width + MyForm.Controls(I).Controls(j).Controls(k).Height) / 2  ' average scale
                                            Dim estafuente3 As New System.Drawing.Font(MyForm.Controls(I).Controls(j).Controls(k).Font.Name, MyForm.Controls(I).Controls(j).Controls(k).Font.Size * SFFont)
                                            MyForm.Controls(I).Controls(j).Controls(k).Font = estafuente3
                                            estafuente3 = Nothing
                                            ScaleFactorX3 = Nothing
                                            ScaleFactorY3 = Nothing
                                        Catch ex2 As Exception
                                            Dim ff As Integer = 0
                                            ff = Nothing
                                        End Try

                                    Next
                                End If
                            Catch ex4 As Exception
                                Dim nmnm As Integer = 0
                                nmnm = Nothing
                            End Try
                            DesignX2 = Nothing
                            DesignY2 = Nothing
                            ScaleFactorX2 = Nothing
                            ScaleFactorY2 = Nothing
                        Next

                        If RePosForm Then
                            ' Now size the Form
                            'MyForm.Left = MyForm.Left * SFX
                            'MyForm.Top = MyForm.Top * SFY
                            'MyForm.Width = MyForm.Width * SFX
                            'MyForm.Height = MyForm.Height * SFY
                        End If
                    End If
                    DesignX = Nothing
                    DesignY = Nothing
                Catch ex3 As Exception
                    Dim fgfgfgf As Integer = 0
                    fgfgfgf = Nothing
                End Try
            Next

            If RePosForm Then
                ' Now size the Form
                'MyForm.Left = MyForm.Left * SFX
                'MyForm.Top = MyForm.Top * SFY
                'MyForm.Width = MyForm.Width * SFX
                'MyForm.Height = MyForm.Height * SFY
            End If
        Catch ex As Exception
            Dim alguito As Integer = 0
            alguito = Nothing
        End Try
        I = Nothing
        SFFont = Nothing
    End Sub

    Sub Resize_For_Resolution2(ByVal SFX As Single, _
    ByVal SFY As Single, MyForm As Form)
        Dim I As Integer
        Dim SFFont As Single

        'SFFont = SFX
        SFFont = ((SFX + SFY) / 2)   ' average scale
        ' Size the Controls for the new resolution
        'On Error Resume Next  ' for read-only or nonexistent properties
        Try
            For I = 0 To MyForm.Controls.Count - 1
                Try


                    If TypeOf MyForm.Controls(I) Is ComboBox Then   ' cannot change Height
                        MyForm.Controls(I).Left = MyForm.Controls(I).Left * SFX
                        MyForm.Controls(I).Top = MyForm.Controls(I).Top * SFY
                        MyForm.Controls(I).Width = MyForm.Controls(I).Width * SFX
                    Else
                        MyForm.Controls(I).Left = MyForm.Controls(I).Left * SFX
                        MyForm.Controls(I).Top = MyForm.Controls(I).Top * SFY
                        MyForm.Controls(I).Width = MyForm.Controls(I).Width * SFX
                        MyForm.Controls(I).Height = MyForm.Controls(I).Height * SFY
                    End If
                    ' Be sure to resize and reposition before changing the FontSize
                    If SFX = 1 And SFY = 1 Then

                    Else
                        Dim estafuente As New System.Drawing.Font(MyForm.Controls(I).Font.Name, (MyForm.Controls(I).Font.Size * SFFont) + 0.7)
                        MyForm.Controls(I).Font = estafuente
                        estafuente = Nothing
                    End If
                    If (TypeOf MyForm.Controls(I) Is GroupBox) Or (TypeOf MyForm.Controls(I) Is Panel) Or (TypeOf MyForm.Controls(I) Is TabPage) Or (TypeOf MyForm.Controls(I) Is TabControl) Then
                        'Si el control es un contenedor

                        For j = 0 To MyForm.Controls(I).Controls.Count - 1

                            Try

                                If TypeOf MyForm.Controls(I).Controls(j) Is ComboBox Then   ' cannot change Height
                                    MyForm.Controls(I).Controls(j).Left = CInt(MyForm.Controls(I).Controls(j).Left * SFX)
                                    MyForm.Controls(I).Controls(j).Top = CInt(MyForm.Controls(I).Controls(j).Top * SFY)
                                    MyForm.Controls(I).Controls(j).Width = CInt(MyForm.Controls(I).Controls(j).Width * SFX)
                                Else
                                    MyForm.Controls(I).Controls(j).Left = CInt(MyForm.Controls(I).Controls(j).Left * SFX)
                                    MyForm.Controls(I).Controls(j).Top = CInt(MyForm.Controls(I).Controls(j).Top * SFY)
                                    MyForm.Controls(I).Controls(j).Width = CInt(MyForm.Controls(I).Controls(j).Width * SFX)
                                    MyForm.Controls(I).Controls(j).Height = CInt(MyForm.Controls(I).Controls(j).Height * SFY)
                                End If
                                ' Be sure to resize and reposition before changing the FontSize
                                If SFX = 1 And SFY = 1 Then
                                Else
                                    Dim estafuente2 As New System.Drawing.Font(MyForm.Controls(I).Controls(j).Font.Name, (MyForm.Controls(I).Controls(j).Font.Size * SFFont) + 0.7)
                                    MyForm.Controls(I).Controls(j).Font = estafuente2
                                    estafuente2 = Nothing
                                End If
                                If (TypeOf MyForm.Controls(I).Controls(j) Is GroupBox) Or (TypeOf MyForm.Controls(I).Controls(j) Is Panel) Or (TypeOf MyForm.Controls(I).Controls(j) Is TabPage) Or (TypeOf MyForm.Controls(I).Controls(j) Is TabControl) Then
                                    'Si el control es un contenedor
                                    For k = 0 To MyForm.Controls(I).Controls(j).Controls.Count - 1
                                        Try
                                            If TypeOf MyForm.Controls(I).Controls(j).Controls(k) Is ComboBox Then   ' cannot change Height
                                                MyForm.Controls(I).Controls(j).Controls(k).Left = MyForm.Controls(I).Controls(j).Controls(k).Left * SFX
                                                MyForm.Controls(I).Controls(j).Controls(k).Top = MyForm.Controls(I).Controls(j).Controls(k).Top * SFY
                                                MyForm.Controls(I).Controls(j).Controls(k).Width = MyForm.Controls(I).Controls(j).Controls(k).Width * SFX
                                            Else
                                                MyForm.Controls(I).Controls(j).Controls(k).Left = MyForm.Controls(I).Controls(j).Controls(k).Left * SFX
                                                MyForm.Controls(I).Controls(j).Controls(k).Top = MyForm.Controls(I).Controls(j).Controls(k).Top * SFY
                                                MyForm.Controls(I).Controls(j).Controls(k).Width = MyForm.Controls(I).Controls(j).Controls(k).Width * SFX
                                                MyForm.Controls(I).Controls(j).Controls(k).Height = MyForm.Controls(I).Controls(j).Controls(k).Height * SFY
                                            End If
                                            ' Be sure to resize and reposition before changing the FontSize
                                            If SFX = 1 And SFY = 1 Then
                                            Else
                                                Dim estafuente3 As New System.Drawing.Font(MyForm.Controls(I).Controls(j).Controls(k).Font.Name, (MyForm.Controls(I).Controls(j).Controls(k).Font.Size * SFFont) + 0.7)
                                                MyForm.Controls(I).Controls(j).Controls(k).Font = estafuente3
                                                estafuente3 = Nothing
                                            End If
                                            If (TypeOf MyForm.Controls(I).Controls(j).Controls(k) Is GroupBox) Or (TypeOf MyForm.Controls(I).Controls(j).Controls(k) Is Panel) Or (TypeOf MyForm.Controls(I).Controls(j).Controls(k) Is TabPage) Or (TypeOf MyForm.Controls(I).Controls(j).Controls(k) Is TabControl) Then
                                                'Si el control es un contenedor
                                                For l = 0 To MyForm.Controls(I).Controls(j).Controls(k).Controls.Count - 1
                                                    Try
                                                        If TypeOf MyForm.Controls(I).Controls(j).Controls(k).Controls(l) Is ComboBox Then   ' cannot change Height
                                                            MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Left = MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Left * SFX
                                                            MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Top = MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Top * SFY
                                                            MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Width = MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Width * SFX
                                                        Else
                                                            MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Left = MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Left * SFX
                                                            MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Top = MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Top * SFY
                                                            MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Width = MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Width * SFX
                                                            MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Height = MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Height * SFY
                                                        End If
                                                        ' Be sure to resize and reposition before changing the FontSize
                                                        If SFX = 1 And SFY = 1 Then
                                                        Else
                                                            Dim estafuente4 As New System.Drawing.Font(MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Font.Name, (MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Font.Size * SFFont) + 0.7)
                                                            MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Font = estafuente4
                                                            estafuente4 = Nothing
                                                        End If
                                                        If (TypeOf MyForm.Controls(I).Controls(j).Controls(k).Controls(l) Is GroupBox) Or (TypeOf MyForm.Controls(I).Controls(j).Controls(k).Controls(l) Is Panel) Or (TypeOf MyForm.Controls(I).Controls(j).Controls(k).Controls(l) Is TabPage) Or (TypeOf MyForm.Controls(I).Controls(j).Controls(k).Controls(l) Is TabControl) Then
                                                            'Si el control es un contenedor
                                                            For m = 0 To MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls.Count - 1
                                                                Try
                                                                    If TypeOf MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m) Is ComboBox Then   ' cannot change Height
                                                                        MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Left = MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Left * SFX
                                                                        MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Top = MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Top * SFY
                                                                        MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Width = MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Width * SFX
                                                                    Else
                                                                        MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Left = MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Left * SFX
                                                                        MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Top = MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Top * SFY
                                                                        MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Width = MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Width * SFX
                                                                        MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Height = MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Height * SFY
                                                                    End If
                                                                    ' Be sure to resize and reposition before changing the FontSize
                                                                    If SFX = 1 And SFY = 1 Then
                                                                    Else
                                                                        Dim estafuente5 As New System.Drawing.Font(MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Font.Name, (MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Font.Size * SFFont) + 0.7)
                                                                        MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Font = estafuente5
                                                                        estafuente5 = Nothing
                                                                    End If
                                                                    If (TypeOf MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m) Is GroupBox) Or (TypeOf MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m) Is Panel) Or (TypeOf MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m) Is TabPage) Or (TypeOf MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m) Is TabControl) Then
                                                                        'Si el control es un contenedor
                                                                        For n = 0 To MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls.Count - 1
                                                                            Try
                                                                                If TypeOf MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n) Is ComboBox Then   ' cannot change Height
                                                                                    MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Left = MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Left * SFX
                                                                                    MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Top = MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Top * SFY
                                                                                    MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Width = MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Width * SFX
                                                                                Else
                                                                                    MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Left = MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Left * SFX
                                                                                    MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Top = MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Top * SFY
                                                                                    MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Width = MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Width * SFX
                                                                                    MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Height = MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Height * SFY
                                                                                End If
                                                                                ' Be sure to resize and reposition before changing the FontSize
                                                                                If SFX = 1 And SFY = 1 Then
                                                                                Else
                                                                                    Dim estafuente6 As New System.Drawing.Font(MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Font.Name, (MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Font.Size * SFFont) + 0.7)
                                                                                    MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Font = estafuente6
                                                                                    estafuente6 = Nothing
                                                                                End If
                                                                                If (TypeOf MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n) Is GroupBox) Or (TypeOf MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n) Is Panel) Or (TypeOf MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n) Is TabPage) Or (TypeOf MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n) Is TabControl) Then
                                                                                    'Si el control es un contenedor
                                                                                    For o = 0 To MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Controls.Count - 1
                                                                                        Try
                                                                                            If TypeOf MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Controls(o) Is ComboBox Then   ' cannot change Height
                                                                                                MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Controls(o).Left = MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Controls(o).Left * SFX
                                                                                                MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Controls(o).Top = MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Controls(o).Top * SFY
                                                                                                MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Controls(o).Width = MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Controls(o).Width * SFX
                                                                                            Else
                                                                                                MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Controls(o).Left = MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Controls(o).Left * SFX
                                                                                                MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Controls(o).Top = MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Controls(o).Top * SFY
                                                                                                MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Controls(o).Width = MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Controls(o).Width * SFX
                                                                                                MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Controls(o).Height = MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Controls(o).Height * SFY
                                                                                            End If
                                                                                            ' Be sure to resize and reposition before changing the FontSize
                                                                                            If SFX = 1 And SFY = 1 Then
                                                                                            Else
                                                                                                Dim estafuente7 As New System.Drawing.Font(MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Controls(o).Font.Name, (MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Controls(o).Font.Size * SFFont) + 0.7)
                                                                                                MyForm.Controls(I).Controls(j).Controls(k).Controls(l).Controls(m).Controls(n).Controls(o).Font = estafuente7
                                                                                                estafuente7 = Nothing
                                                                                            End If


                                                                                        Catch ex6 As Exception
                                                                                            Dim fffff As Integer = 0
                                                                                            fffff = Nothing
                                                                                        End Try

                                                                                    Next
                                                                                End If

                                                                            Catch ex6 As Exception
                                                                                Dim fffff As Integer = 0
                                                                                fffff = Nothing
                                                                            End Try

                                                                        Next
                                                                    End If

                                                                Catch ex3 As Exception
                                                                    Dim fff As Integer = 0
                                                                End Try

                                                            Next
                                                        End If


                                                    Catch ex3 As Exception
                                                        Dim fff As Integer = 0
                                                    End Try

                                                Next
                                            End If

                                        Catch ex2 As Exception
                                            Dim ff As Integer = 0
                                        End Try

                                    Next
                                End If
                            Catch ex4 As Exception
                                Dim nmnm As Integer = 0
                            End Try
                        Next

                    End If

                Catch ex3 As Exception
                    Dim fgfgfgf As Integer = 0
                    fgfgfgf = Nothing
                End Try
            Next

        Catch ex As Exception
            Dim alguito As Integer = 0
            alguito = Nothing
        End Try
    End Sub


End Module
