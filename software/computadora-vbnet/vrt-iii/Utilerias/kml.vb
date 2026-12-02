Imports DotSpatial.Topology
Imports DotSpatial.Data
Imports DotSpatial.Projections
Imports System.IO


Module kml

    Public Sub ConvertShapeFileToKML(ByVal ShapeFileName As String, _
                                     ByVal KMLFileName As String)

        Dim sf = DotSpatial.Data.PolygonShapefile.Open(ShapeFileName & ".shp")

        'Open the KML Output File
        Dim KMLFile As System.IO.StreamWriter
        KMLFile = OpenKMLFile(KMLFileName & ".kml")

        'Loop through the shape file, shape by shape
        Dim ShapeIndex As Integer, ConvertedShapeCount As Integer
        For ShapeIndex = 0 To sf.Features.Count - 1

            'Process each shape depending on ShapeType
            Select Case sf.Features(ShapeIndex).ShapeType

                Case ShapeType.Polygon
                    Call AddPolygonKML(sf.Features(ShapeIndex), KMLFile, CStr(ShapeIndex))
                    ConvertedShapeCount = ConvertedShapeCount + 1

                Case Else
            End Select

        Next ShapeIndex

        'Close the KML Output File
        Call CloseKMLFile(KMLFile)


    End Sub




    Private Function OpenKMLFile(ByVal KMLFileName As String) As System.IO.StreamWriter

        'To prevent appending from multiple runs, we delete the existing file, if any.
        If File.Exists(KMLFileName) Then
            File.Delete(KMLFileName)
        End If

        'Create a new text file, to write the KML to
        Dim oWrite As System.IO.StreamWriter
        oWrite = IO.File.CreateText(KMLFileName)

        'Write the basic KML Header required so Google Earth can recognise the file as being KML
        oWrite.WriteLine("<?xml version=""1.0"" encoding=""UTF-8""?>")
        oWrite.WriteLine("<kml xmlns=""http://earth.google.com/kml/2.2"">")

        'Start the Document
        oWrite.WriteLine("<Document>")

        'Choose a name, in this case we just use the filename.
        'Note this will cause errors in GE, if the Filename contains punctuation characters which aren't allowed in GE comments
        oWrite.WriteLine("   <name>" & KMLFileName & "</name>")

        'Add an optional description
        oWrite.WriteLine("   <description> Google Earth KML file generated from an ERSI ShapeFile using MapWinGIS")
        oWrite.WriteLine("   convrtido por MASE </description>")

        'Define a style for the shapes 
        oWrite.WriteLine("   <Style id=" & Chr(34) & "Shape Style" & Chr(34) & ">")
        oWrite.WriteLine("      <LineStyle>")
        oWrite.WriteLine("         <color>ffff66c6</color>")
        oWrite.WriteLine("         <width>2</width>")
        oWrite.WriteLine("      </LineStyle>")
        oWrite.WriteLine("      <PolyStyle>")
        oWrite.WriteLine("         <color>5fff66c6</color>")
        oWrite.WriteLine("      </PolyStyle>")
        oWrite.WriteLine("   </Style>")

        'Open a folder for all the Shapes
        oWrite.WriteLine("   <Folder>")
        oWrite.WriteLine("      <name>Shapes</name>")

        'Return the file handle
        Return oWrite

    End Function



    Private Sub CloseKMLFile(ByRef oWrite As System.IO.StreamWriter)

        'Close kml document contents
        oWrite.WriteLine("   </Folder>")
        oWrite.WriteLine("</Document>")
        oWrite.WriteLine("</kml>")

        'Close the file
        oWrite.Close()

    End Sub



    Private Sub AddPolygonKML(ByRef Shape As Feature, _
                              ByRef oWrite As System.IO.StreamWriter, _
                              ByVal ShapeID As String)

        'The key parameters for defining the KML Polygon's points are:
        Dim LatDeg As Double
        Dim LonDeg As Double
        'Dim Height As Double    'Note: depending on whether this is AGL or ASL, change the KML setting below accordingly

        'Create a Placemark with no label to wrap the Polygon in
        oWrite.WriteLine("   <Placemark>")

        'Use the Shapes ID as a Name (optional)
        oWrite.WriteLine("      <name>Shape " & ShapeID & "</name>")

        'Pick up the Style we wish to use (otional, but allows for nice colours etc)
        oWrite.WriteLine("      <styleUrl>Shape Style</styleUrl>")

        'Start the Polygon KML object
        oWrite.WriteLine("      <Polygon>")

        'The <extrude> tag extends the line down to the ground
        oWrite.WriteLine("         <extrude>1</extrude>")

        'Note there are two common options for Altitude:
        ' "relativeToGround"  for Above Ground Level
        ' "absolute" for Above Sea Level
        ' See https://developers.google.com/kml/documentation/altitudemode
        oWrite.WriteLine("         <altitudeMode>relativeToGround</altitudeMode>")

        'A Polygon is defined by a ring of coordinates
        oWrite.WriteLine("         <outerBoundaryIs>")
        oWrite.WriteLine("            <LinearRing>")
        oWrite.WriteLine("               <coordinates>")

        'Loop through the points one by one
        Dim PointIndex As Integer
        For PointIndex = 0 To Shape.numPoints - 1

            'Extract the 3D coordinates for the Point 
            LonDeg = Shape.Coordinates(PointIndex).X
            LatDeg = Shape.Coordinates(PointIndex).Y
            'Height = Shape.Coordinates(PointIndex).Z

            'create KML coordinate string is <lon,lat,height> {space} <lon,lat,height>
            'Note: Any space next to a ',' will create a new coordinate!
            oWrite.Write("                  ")
            oWrite.Write(FormatNumber(LonDeg, 13) & ",")
            oWrite.Write(FormatNumber(LatDeg, 13) & ",")
            oWrite.Write(FormatNumber(0, 13) & " ")
            oWrite.WriteLine()

        Next PointIndex  'Note to save space we limit the Latitude to 6 decimal places
        PointIndex = Nothing
        'Close the relevant folders in reverse order
        oWrite.WriteLine("               </coordinates>")
        oWrite.WriteLine("            </LinearRing>")
        oWrite.WriteLine("         </outerBoundaryIs>")
        oWrite.WriteLine("      </Polygon>")
        oWrite.WriteLine("   </Placemark>")
        'Return the file handle

    End Sub



End Module
