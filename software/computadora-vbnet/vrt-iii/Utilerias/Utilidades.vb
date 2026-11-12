Public Class Utilidades


    Public Function grados_a_radianes(ByVal grados As Double) As Double 'Ingresa un ángulo en grados y lo devuelve en radianes
        Return (grados * Math.PI) / 180
    End Function

    Public Function radianes_a_grados(ByVal radianes As Double) As Double 'Ingresa un ángulo en grados y lo devuelve en radianes
        Return (radianes * 180) / Math.PI
    End Function

    '* - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -  */
    '* Vincenty Direct Solution of Geodesics on the Ellipsoid (c) Chris Veness 2005-2011              */
    '*                                                                                                */
    '* from: Vincenty direct formula - T Vincenty, "Direct and Inverse Solutions of Geodesics on the  */
    '*       Ellipsoid with application of nested equations", Survey Review, vol XXII no 176, 1975    */
    '*       http://www.ngs.noaa.gov/PUBS_LIB/inverse.pdf                                             */
    '* - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -  */

    '**
    '* Calculates destination point given start point lat/long, bearing & distance, 
    '* using Vincenty inverse formula for ellipsoids
    '*
    '* @param   {Number} actual: actual position in decimal degrees
    '* @param   {Number} brng: initial bearing in decimal degrees
    '* @param   {Number} dist: distance along bearing in metres
    '* @returns (LatLon} destination point
    '*/
    Function directVincenty(ByVal lat1 As Double, ByVal lon1 As Double, ByVal brng As Double, ByVal dist As Double) As metodo_directo

        Const a As Long = 6378137, b As Double = 6356752.3142451793, f As Double = 1 / 298.257223563 '// WGS-84 ellipsiod params

        Dim s As Double = dist
        Dim alpha1 As Double = grados_a_radianes(brng)
        Dim sinAlpha1 As Double = Math.Sin(alpha1)
        Dim cosAlpha1 As Double = Math.Cos(alpha1)
        Dim tanU1 As Double = (1 - f) * Math.Tan(grados_a_radianes(lat1))
        Dim cosU1 As Double = 1 / Math.Sqrt((1 + tanU1 * tanU1))
        Dim sinU1 As Double = tanU1 * cosU1
        Dim sigma1 As Double = Math.Atan2(tanU1, cosAlpha1)
        Dim sinAlpha As Double = cosU1 * sinAlpha1
        Dim cosSqAlpha As Double = 1 - sinAlpha * sinAlpha
        Dim uSq As Double = cosSqAlpha * (a * a - b * b) / (b * b)
        Dim A1 As Double = 1 + uSq / 16384 * (4096 + uSq * (-768 + uSq * (320 - 175 * uSq)))
        Dim B1 As Double = uSq / 1024 * (256 + uSq * (-128 + uSq * (74 - 47 * uSq)))

        Dim sigma As Double = s / (b * A1)
        Dim sigmaP As Double = 2 * Math.PI
        Dim sinSigma As Double, cosSigma As Double, deltaSigma As Double
        Dim cos2SigmaM As Double

        Do While (Math.Abs(sigma - sigmaP) > 0.0000000000001)
            cos2SigmaM = Math.Cos(2 * sigma1 + sigma)
            sinSigma = Math.Sin(sigma)
            cosSigma = Math.Cos(sigma)
            deltaSigma = B1 * sinSigma * (cos2SigmaM + B1 / 4 * (cosSigma * (-1 + 2 * cos2SigmaM * cos2SigmaM) - B1 / 6 * cos2SigmaM * (-3 + 4 * sinSigma * sinSigma) * (-3 + 4 * cos2SigmaM * cos2SigmaM)))
            sigmaP = sigma
            sigma = s / (b * A1) + deltaSigma
        Loop

        Dim tmp As Double = sinU1 * sinSigma - cosU1 * cosSigma * cosAlpha1
        Dim latf2 As Double = Math.Atan2(sinU1 * cosSigma + cosU1 * sinSigma * cosAlpha1, (1 - f) * Math.Sqrt(sinAlpha * sinAlpha + tmp * tmp))
        Dim lambda As Double = Math.Atan2(sinSigma * sinAlpha1, cosU1 * cosSigma - sinU1 * sinSigma * cosAlpha1)
        Dim C As Double = f / 16 * cosSqAlpha * (4 + f * (4 - 3 * cosSqAlpha))
        Dim L = lambda - (1 - C) * f * sinAlpha * (sigma + C * sinSigma * (cos2SigmaM + C * cosSigma * (-1 + 2 * cos2SigmaM * cos2SigmaM)))
        Dim lonf2 As Double = (grados_a_radianes(lon1) + L + 3 * Math.PI) Mod (2 * Math.PI) - Math.PI
        '  // normalise to -180...+180

        'aca debo corregir los grados
        Dim alpha2 As Double
        Dim losradianes As Double

        '// eq. 21
        losradianes = Math.Atan2(sinAlpha, -tmp)

        losradianes = (losradianes + (2 * Math.PI)) Mod (2 * Math.PI)

        alpha2 = losradianes

        Dim resultado_d As New metodo_directo
        resultado_d.latitud = radianes_a_grados(latf2)
        resultado_d.longitud = radianes_a_grados(lonf2)
        resultado_d.bearing = radianes_a_grados(alpha2)
        Return resultado_d

    End Function

    '* - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -  */
    '* Vincenty Inverse Solution of Geodesics on the Ellipsoid (c) Chris Veness 2002-2011             */
    '*                                                                                                */
    '* from: Vincenty inverse formula - T Vincenty, "Direct and Inverse Solutions of Geodesics on the */
    '*       Ellipsoid with application of nested equations", Survey Review, vol XXII no 176, 1975    */
    '*       http://www.ngs.noaa.gov/PUBS_LIB/inverse.pdf                                             */
    '* - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -  */

    '**
    '* Calculates geodetic distance between two points specified by latitude/longitude using 
    '* Vincenty inverse formula for ellipsoids
    '*
    '* @param   {Number} lat1, lon1: first point in decimal degrees
    '* @param   {Number} lat2, lon2: second point in decimal degrees
    '* @returns (Number} distance in metres between points
    '*/
    Function inverseVincenty(lat1 As Double, lon1 As Double, lat2 As Double, lon2 As Double) As metodo_inverso

        Const a As Double = 6378137, b As Double = 6356752.3142451793, f As Double = 1 / 298.257223563 '// WGS-84 ellipsoid params

        Dim s As Double
        Dim alpha1 As Double
        Dim alpha2 As Double
        Dim sinlambda As Double
        Dim coslambda As Double

        'Asigna valores a las variables de latitud y longitud
        Dim phi1 As Double = grados_a_radianes(lat1)
        Dim lambda1 As Double = grados_a_radianes(lon1)
        Dim phi2 As Double = grados_a_radianes(lat2)
        Dim lambda2 As Double = grados_a_radianes(lon2)

        '// calculations
        Dim a2 As Double = a * a
        Dim b2 As Double = b * b
        Dim a2b2b2 As Double = (a2 - b2) / b2

        Dim omega As Double = lambda2 - lambda1

        'Calcula el seno de U1 y el coseno de U1
        Dim tanphi1 As Double = Math.Tan(phi1)
        Dim tanU1 As Double = (1.0 - f) * tanphi1
        Dim U1 As Double = Math.Atan(tanU1)
        Dim sinU1 As Double = Math.Sin(U1)
        Dim cosU1 As Double = Math.Cos(U1)

        'Calcula el seno de U2 y el coseno de U2
        Dim tanphi2 As Double = Math.Tan(phi2)
        Dim tanU2 As Double = (1.0 - f) * tanphi2
        Dim U2 As Double = Math.Atan(tanU2)
        Dim sinU2 As Double = Math.Sin(U2)
        Dim cosU2 As Double = Math.Cos(U2)

        Dim sinU1sinU2 As Double = sinU1 * sinU2
        Dim cosU1sinU2 As Double = cosU1 * sinU2
        Dim sinU1cosU2 As Double = sinU1 * cosU2
        Dim cosU1cosU2 As Double = cosU1 * cosU2

        '// eq. 13
        Dim lambda As Double = omega

        '// intermediates we'll need to compute 's'
        Dim A1 As Double = 0.0
        Dim B1 As Double = 0.0
        Dim sigma As Double = 0.0
        Dim deltasigma As Double = 0.0
        Dim lambda0 As Double
        Dim converged As Boolean = False
        Dim resultado_i As New metodo_inverso
        Dim alpha As Double
        Dim cosalpha As Double
        Dim cos2alpha As Double
        Dim cos2sigmam As Double
        Dim sin2sigma As Double
        Dim cos2sigmam2 As Double
        Dim sinsigma As Double
        Dim C As Double
        Dim cossigma As Double
        Dim sinalpha As Double
        Dim change As Double
        Dim i As Integer

        For i = 0 To 9

            lambda0 = lambda
            sinlambda = Math.Sin(lambda)
            coslambda = Math.Cos(lambda)

            '// eq. 14
            sin2sigma = (cosU2 * sinlambda * cosU2 * sinlambda) + (cosU1sinU2 - sinU1cosU2 * coslambda) * (cosU1sinU2 - sinU1cosU2 * coslambda)
            sinsigma = Math.Sqrt(sin2sigma)

            '// eq. 15
            cossigma = sinU1sinU2 + (cosU1cosU2 * coslambda)

            '// eq. 16
            sigma = Math.Atan2(sinsigma, cossigma)

            '// eq. 17    Careful!  sin2sigma might be almost 0!

            If sin2sigma = 0.0 Then
                sinalpha = 0
            Else
                sinalpha = cosU1cosU2 * sinlambda / sinsigma
            End If

            alpha = Math.Asin(sinalpha)
            cosalpha = Math.Cos(alpha)
            cos2alpha = cosalpha * cosalpha

            '// eq. 18    Careful!  cos2alpha might be almost 0!

            If cos2alpha = 0.0 Then
                cos2sigmam = 0
            Else
                cos2sigmam = cossigma - 2 * sinU1sinU2 / cos2alpha
            End If

            U2 = cos2alpha * a2b2b2

            cos2sigmam2 = cos2sigmam * cos2sigmam

            '// eq. 3
            A1 = 1.0 + U2 / 16384 * (4096 + U2 * (-768 + U2 * (320 - 175 * U2)))

            '// eq. 4
            B1 = U2 / 1024 * (256 + U2 * (-128 + U2 * (74 - 47 * U2)))

            '// eq. 6
            deltasigma = B1 * sinsigma * (cos2sigmam + B1 / 4 * (cossigma * (-1 + 2 * cos2sigmam2) - B1 / 6 * cos2sigmam * (-3 + 4 * sin2sigma) * (-3 + 4 * cos2sigmam2)))

            '// eq. 10
            C = f / 16 * cos2alpha * (4 + f * (4 - 3 * cos2alpha))

            '// eq. 11 (modified)
            lambda = omega + (1 - C) * f * sinalpha * (sigma + C * sinsigma * (cos2sigmam + C * cossigma * (-1 + 2 * cos2sigmam2)))

            change = (Math.Abs((lambda - lambda0) / lambda))

            If ((i > 1) And (change < 0.0000000000001)) Then
                converged = True
                Exit For
            End If

        Next

        '// eq. 19
        s = b * A1 * (sigma - deltasigma)

        If converged = False Then

            If (phi1 > phi2) Then

                alpha1 = 180
                alpha2 = 0

            ElseIf (phi1 < phi2) Then

                alpha1 = 0
                alpha2 = 180

            Else

                alpha1 = Double.NaN
                alpha2 = Double.NaN

            End If

            '// else, it converged, so do the math
        Else

            Dim losradianes As Double

            '// eq. 20
            losradianes = Math.Atan2(cosU2 * Math.Sin(lambda), (cosU1 * sinU2 - sinU1 * cosU2 * Math.Cos(lambda)))

            losradianes = (losradianes + (2 * Math.PI)) Mod (2 * Math.PI)

            alpha1 = losradianes

            '// eq. 21
            losradianes = Math.Atan2(cosU1 * Math.Sin(lambda), (-sinU1 * cosU2 + cosU1 * sinU2 * Math.Cos(lambda))) + Math.PI


            losradianes = (losradianes + (2 * Math.PI)) Mod (2 * Math.PI)

            alpha2 = losradianes

        End If

        resultado_i.distancia = s
        resultado_i.bearing_inicial = radianes_a_grados(alpha1)
        resultado_i.bearing_final = radianes_a_grados(alpha2)
        Return resultado_i

        '/* - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -  */
    End Function

    Public Function EncontrarPosicion(ByVal latitud_nueva As Double, longitud_nueva As Double, latitud_anterior As Double, longitud_anterior As Double) As metodo_directo

        Dim el_resultado As New metodo_directo

        If latitud_nueva <> 0 And longitud_nueva <> 0 And latitud_anterior <> 0 And longitud_anterior <> 0 Then
            If (latitud_nueva = latitud_anterior And longitud_nueva = longitud_anterior) Or CDbl(Principal.distancia_eje_trasero_GPS) = 0 Then
                el_resultado.bearing = (Principal.gps.curso + 180) Mod 360
                el_resultado.latitud = latitud_nueva
                el_resultado.longitud = longitud_nueva
            Else
                Dim inverso As metodo_inverso
                inverso = inverseVincenty(latitud_nueva, longitud_nueva, latitud_anterior, longitud_anterior)

                If Not inverso.bearing_final = Double.NaN And Not inverso.bearing_inicial = Double.NaN And Not inverso.distancia = Double.NaN Then
                    'El resultado es correcto
                    el_resultado = directVincenty(latitud_nueva, longitud_nueva, inverso.bearing_inicial, CDbl(Principal.distancia_eje_trasero_GPS))
                Else
                    'Resultado incorrecto
                    el_resultado.bearing = Double.NaN
                    el_resultado.latitud = Double.NaN
                    el_resultado.longitud = Double.NaN
                End If
            End If
        Else
            'Resultado incorrecto
            el_resultado.bearing = Double.NaN
            el_resultado.latitud = Double.NaN
            el_resultado.longitud = Double.NaN
        End If

        'Devuelve la posición corregida y el bearing corregido
        Return el_resultado

    End Function

    Public Function EncontrarPosicionCurva(ByVal latitud_nueva As Double, longitud_nueva As Double, latitud_anterior As Double, longitud_anterior As Double, latitud_anterior_GPS As Double, longitud_anterior_GPS As Double) As metodo_directo

        Dim el_resultado As New metodo_directo
        Dim inverso As metodo_inverso
        Dim inverso2 As metodo_inverso
        Dim angulo As Double
        Dim distancia_gpss As Double
        Dim c As Double
        Dim b_total As Double
        Dim a_total As Double
        Dim punto_de_giro As metodo_directo
        Dim distancia_nueva_pto_giro As metodo_inverso
        Dim angulo_de_avance As Double
        Dim bearing_pto_giro_pto_eje_central As Double
        Dim bearing_resultante As Double
        Dim nueva_coord_eje_trasero_central As metodo_directo
        Dim nuevo_bearing As metodo_inverso
        Dim ultimo_bearing As Double
        Dim ultima_latitud As Double
        Dim ultima_longitud As Double

        If latitud_nueva <> 0 And longitud_nueva <> 0 And latitud_anterior <> 0 And longitud_anterior <> 0 Then
            If (latitud_nueva = latitud_anterior And longitud_nueva = longitud_anterior) Or CDbl(Principal.distancia_eje_trasero_GPS) = 0 Then
                el_resultado.bearing = (Principal.gps.curso + 180) Mod 360
                el_resultado.latitud = latitud_nueva
                el_resultado.longitud = longitud_nueva
            Else
                inverso = inverseVincenty(latitud_anterior, longitud_anterior, latitud_nueva, longitud_nueva)

                If Not inverso.bearing_final = Double.NaN And Not inverso.bearing_inicial = Double.NaN And Not inverso.distancia = Double.NaN Then
                    'El resultado es correcto
                    'el_resultado = directVincenty(latitud_nueva, longitud_nueva, inverso.bearing_inicial, CDbl(Principal.distancia_eje_trasero_GPS))

                    inverso2 = inverseVincenty(latitud_anterior_GPS, longitud_anterior_GPS, latitud_nueva, longitud_nueva)
                    If Not inverso2.bearing_final = Double.NaN And Not inverso2.bearing_inicial = Double.NaN And Not inverso2.distancia = Double.NaN And Not (latitud_nueva = latitud_anterior_GPS And longitud_nueva = longitud_anterior_GPS) Then
                        '
                        Dim angulo1 As Double
                        If CInt(inverso.bearing_inicial - inverso2.bearing_inicial) > 90 Then
                            If inverso.bearing_inicial > inverso2.bearing_inicial Then
                                angulo1 = (360 - inverso.bearing_inicial) + inverso2.bearing_inicial
                            Else
                                angulo1 = (360 - inverso2.bearing_inicial) + inverso.bearing_inicial
                            End If
                        Else
                            angulo1 = CInt(inverso.bearing_inicial - inverso2.bearing_inicial)  'angulo tita del triangulo 1
                        End If


                        angulo = 90 - angulo1 'resto 180 - el angulo tita del triangulo 1
                        angulo1 = Nothing
                        'si el angulo es igual a cero, debe usar encontrar posicion
                        If angulo = 0 Or angulo = 90 Or angulo = 180 Or angulo = 270 Or angulo = 360 Then
                            If latitud_nueva <> 0 And longitud_nueva <> 0 And latitud_anterior <> 0 And longitud_anterior <> 0 Then
                                If (latitud_nueva = latitud_anterior And longitud_nueva = longitud_anterior) Or CDbl(Principal.distancia_eje_trasero_GPS) = 0 Then
                                    el_resultado.bearing = (Principal.gps.curso + 180) Mod 360
                                    el_resultado.latitud = latitud_nueva
                                    el_resultado.longitud = longitud_nueva
                                Else
                                    Dim inverso7 As metodo_inverso
                                    inverso7 = inverseVincenty(latitud_nueva, longitud_nueva, latitud_anterior, longitud_anterior)

                                    If Not inverso7.bearing_final = Double.NaN And Not inverso.bearing_inicial = Double.NaN And Not inverso.distancia = Double.NaN Then
                                        'El resultado es correcto
                                        el_resultado = directVincenty(latitud_nueva, longitud_nueva, inverso.bearing_inicial, CDbl(Principal.distancia_eje_trasero_GPS))
                                    Else
                                        'Resultado incorrecto
                                        el_resultado.bearing = Double.NaN
                                        el_resultado.latitud = Double.NaN
                                        el_resultado.longitud = Double.NaN
                                    End If
                                End If
                            Else
                                'Resultado incorrecto
                                el_resultado.bearing = Double.NaN
                                el_resultado.latitud = Double.NaN
                                el_resultado.longitud = Double.NaN
                            End If

                            'Devuelve la posición corregida y el bearing corregido
                            Return el_resultado
                            Exit Function
                        End If
                        'angulo = ((180 - ((((inverso.bearing_final - inverso2.bearing_final) + 360) Mod 360))) + 360) Mod 360
                        'angulo = (inverso.bearing_final - inverso2.bearing_final)
                        distancia_gpss = inverso2.distancia
                        c = CInt((distancia_gpss / 2) * Math.Sin(grados_a_radianes(angulo)))
                        b_total = CInt(c + Principal.distancia_eje_trasero_GPS)
                        a_total = CInt(b_total * Math.Tan(grados_a_radianes(angulo)))
                        punto_de_giro = directVincenty(latitud_anterior, longitud_anterior, inverso.bearing_inicial, a_total)
                        distancia_nueva_pto_giro = inverseVincenty(latitud_nueva, longitud_nueva, punto_de_giro.latitud, punto_de_giro.longitud)
                        angulo_de_avance = 2 * Math.Asin(distancia_gpss / (2 * distancia_nueva_pto_giro.distancia))
                        bearing_pto_giro_pto_eje_central = distancia_nueva_pto_giro.bearing_final
                        'aca tengo que hacer algo como antes=

                        If CInt(bearing_pto_giro_pto_eje_central - angulo_de_avance) > 90 Then
                            If bearing_pto_giro_pto_eje_central > angulo_de_avance Then
                                bearing_resultante = (360 - bearing_pto_giro_pto_eje_central) + angulo_de_avance
                            Else
                                bearing_resultante = (360 - angulo_de_avance) + bearing_pto_giro_pto_eje_central
                            End If
                        Else
                            bearing_resultante = CInt(bearing_pto_giro_pto_eje_central - angulo_de_avance)  'angulo tita del triangulo 1
                        End If
                        'bearing_resultante = (bearing_pto_giro_pto_eje_central + 360 - angulo_de_avance) Mod 360
                        nueva_coord_eje_trasero_central = directVincenty(punto_de_giro.latitud, punto_de_giro.longitud, bearing_resultante, distancia_nueva_pto_giro.distancia)
                        nuevo_bearing = inverseVincenty(nueva_coord_eje_trasero_central.latitud, nueva_coord_eje_trasero_central.longitud, latitud_nueva, longitud_nueva)
                        ultimo_bearing = nuevo_bearing.bearing_inicial
                        ultima_latitud = nueva_coord_eje_trasero_central.latitud
                        ultima_longitud = nueva_coord_eje_trasero_central.longitud
                        If Not ultimo_bearing.ToString = "NuN" Then
                            el_resultado.bearing = ultimo_bearing
                        Else
                            el_resultado.bearing = Double.NaN
                        End If
                        If Not ultima_latitud.ToString = "NuN" Then
                            el_resultado.latitud = ultima_latitud
                        Else
                            el_resultado.latitud = Double.NaN
                        End If
                        If Not ultima_longitud.ToString = "NuN" Then
                            el_resultado.longitud = ultima_longitud
                        Else
                            el_resultado.longitud = Double.NaN
                        End If
                    End If
                    'TENGO COMO DATO EL BEARING DESDE EL CENTRO DEL EJE TRASERO AL GPS (INVERSO.BEARING_FINAL)
                    'ME FALTA EL BEARING DESDE LA POSICION ANTERIOR EL GPS A LA POSICION ACTUAL DEL GPS
                Else
                    'Resultado incorrecto
                    el_resultado.bearing = Double.NaN
                    el_resultado.latitud = Double.NaN
                    el_resultado.longitud = Double.NaN
                End If
            End If
        Else
            'Resultado incorrecto
            el_resultado.bearing = Double.NaN
            el_resultado.latitud = Double.NaN
            el_resultado.longitud = Double.NaN
        End If

        'Devuelve la posición corregida y el bearing corregido
        Return el_resultado

    End Function

End Class
