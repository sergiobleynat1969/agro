

Imports System.Drawing
Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows.Forms
Imports System.Text.RegularExpressions
Imports System.Runtime.InteropServices

Namespace xDialog
    Class MsgBox
        Inherits Form
        Private Const CS_DROPSHADOW As Integer = &H20000
        Private Shared _msgBox As MsgBox
        Private _plHeader As New Panel()
        Private _plFooter As New Panel()
        Private _plIcon As New Panel()
        Private _picIcon As New PictureBox()
        Private _flpButtons As New FlowLayoutPanel()
        Private _lblTitle As Label
        Private _lblMessage As Label
        Private _buttonCollection As New List(Of Button)()
        Private Shared _buttonResult As New DialogResult()
        Private Shared _timer As Timer

        <DllImport("user32.dll", CharSet:=CharSet.Auto)> _
        Private Shared Function MessageBeep(type As UInteger) As Boolean
        End Function

        Public Sub New()
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
            Me.BackColor = Color.FromArgb(45, 45, 48)
            Me.StartPosition = FormStartPosition.CenterScreen
            Me.Padding = New System.Windows.Forms.Padding(3)
            Me.Width = 400

            _lblTitle = New Label()
            _lblTitle.ForeColor = Color.White
            _lblTitle.Font = New System.Drawing.Font("Segoe UI", 18)
            _lblTitle.Dock = DockStyle.Top
            _lblTitle.Height = 50

            _lblMessage = New Label()
            _lblMessage.ForeColor = Color.White
            _lblMessage.Font = New System.Drawing.Font("Segoe UI", 10)
            _lblMessage.Dock = DockStyle.Fill

            _flpButtons.FlowDirection = FlowDirection.RightToLeft
            _flpButtons.Dock = DockStyle.Fill

            _plHeader.Dock = DockStyle.Fill
            _plHeader.Padding = New Padding(20)
            _plHeader.Controls.Add(_lblMessage)
            _plHeader.Controls.Add(_lblTitle)

            _plFooter.Dock = DockStyle.Bottom
            _plFooter.Padding = New Padding(20)
            _plFooter.BackColor = Color.FromArgb(37, 37, 38)
            _plFooter.Height = 80
            _plFooter.Controls.Add(_flpButtons)

            _picIcon.Width = 32
            _picIcon.Height = 32
            _picIcon.Location = New Point(30, 50)

            _plIcon.Dock = DockStyle.Left
            _plIcon.Padding = New Padding(20)
            _plIcon.Width = 70
            _plIcon.Controls.Add(_picIcon)

            Me.Controls.Add(_plHeader)
            Me.Controls.Add(_plIcon)
            Me.Controls.Add(_plFooter)
        End Sub

        Public Overloads Shared Sub Show(message As String)
            _msgBox = New MsgBox()
            _msgBox._lblMessage.Text = message
            _msgBox.ShowDialog()
            MessageBeep(0)
        End Sub

        Public Overloads Shared Sub Show(message As String, title As String)
            _msgBox = New MsgBox()
            _msgBox._lblMessage.Text = message
            _msgBox._lblTitle.Text = title
            _msgBox.Size = MsgBox.MessageSize(message)
            _msgBox.ShowDialog()
            MessageBeep(0)
        End Sub

        Public Overloads Shared Function Show(message As String, title As String, buttons As Buttons) As DialogResult
            _msgBox = New MsgBox()
            _msgBox._lblMessage.Text = message
            _msgBox._lblTitle.Text = title
            _msgBox._plIcon.Hide()

            MsgBox.InitButtons(buttons)

            _msgBox.Size = MsgBox.MessageSize(message)
            _msgBox.ShowDialog()
            MessageBeep(0)
            Return _buttonResult
        End Function

        Public Overloads Shared Function Show(message As String, title As String, buttons As Buttons, icon As Icon) As DialogResult
            _msgBox = New MsgBox()
            _msgBox._lblMessage.Text = message
            _msgBox._lblTitle.Text = title

            MsgBox.InitButtons(buttons)
            MsgBox.InitIcon(icon)

            _msgBox.Size = MsgBox.MessageSize(message)
            _msgBox.ShowDialog()
            MessageBeep(0)
            Return _buttonResult
        End Function

        Public Overloads Shared Function Show(message As String, title As String, buttons As Buttons, icon As Icon, style As AnimateStyle) As DialogResult
            _msgBox = New MsgBox()
            _msgBox._lblMessage.Text = message
            _msgBox._lblTitle.Text = title
            _msgBox.Height = 0

            MsgBox.InitButtons(buttons)
            MsgBox.InitIcon(icon)

            _timer = New Timer()
            Dim formSize As Size = MsgBox.MessageSize(message)

            Select Case style
                Case MsgBox.AnimateStyle.SlideDown
                    _msgBox.Size = New Size(formSize.Width, 0)
                    _timer.Interval = 1
                    _timer.Tag = New AnimateMsgBox(formSize, style)
                    Exit Select

                Case MsgBox.AnimateStyle.FadeIn
                    _msgBox.Size = formSize
                    _msgBox.Opacity = 0
                    _timer.Interval = 20
                    _timer.Tag = New AnimateMsgBox(formSize, style)
                    Exit Select

                Case MsgBox.AnimateStyle.ZoomIn
                    _msgBox.Size = New Size(formSize.Width + 100, formSize.Height + 100)
                    _timer.Tag = New AnimateMsgBox(formSize, style)
                    _timer.Interval = 1
                    Exit Select
            End Select

            AddHandler _timer.Tick, AddressOf timer_Tick
            _timer.Start()

            _msgBox.ShowDialog()
            MessageBeep(0)
            Return _buttonResult
        End Function

        Private Shared Sub timer_Tick(sender As Object, e As EventArgs)
            Dim timer As Timer = DirectCast(sender, Timer)
            Dim animate As AnimateMsgBox = DirectCast(timer.Tag, AnimateMsgBox)

            Select Case animate.Style
                Case MsgBox.AnimateStyle.SlideDown
                    If _msgBox.Height < animate.FormSize.Height Then
                        _msgBox.Height += 17
                        _msgBox.Invalidate()
                    Else
                        _timer.[Stop]()
                        _timer.Dispose()
                    End If
                    Exit Select

                Case MsgBox.AnimateStyle.FadeIn
                    If _msgBox.Opacity < 1 Then
                        _msgBox.Opacity += 0.1
                        _msgBox.Invalidate()
                    Else
                        _timer.[Stop]()
                        _timer.Dispose()
                    End If
                    Exit Select

                Case MsgBox.AnimateStyle.ZoomIn
                    If _msgBox.Width > animate.FormSize.Width Then
                        _msgBox.Width -= 17
                        _msgBox.Invalidate()
                    End If
                    If _msgBox.Height > animate.FormSize.Height Then
                        _msgBox.Height -= 17
                        _msgBox.Invalidate()
                    End If
                    Exit Select
            End Select
        End Sub

        Private Shared Sub InitButtons(buttons As Buttons)
            Select Case buttons
                Case MsgBox.Buttons.AbortRetryIgnore
                    _msgBox.InitAbortRetryIgnoreButtons()
                    Exit Select

                Case MsgBox.Buttons.OK
                    _msgBox.InitOKButton()
                    Exit Select

                Case MsgBox.Buttons.OKCancel
                    _msgBox.InitOKCancelButtons()
                    Exit Select

                Case MsgBox.Buttons.RetryCancel
                    _msgBox.InitRetryCancelButtons()
                    Exit Select

                Case MsgBox.Buttons.YesNo
                    _msgBox.InitYesNoButtons()
                    Exit Select

                Case MsgBox.Buttons.YesNoCancel
                    _msgBox.InitYesNoCancelButtons()
                    Exit Select
            End Select

            For Each btn As Button In _msgBox._buttonCollection
                btn.ForeColor = Color.FromArgb(170, 170, 170)
                btn.Font = New System.Drawing.Font("Segoe UI", 8)
                btn.Padding = New Padding(3)
                btn.FlatStyle = FlatStyle.Flat
                btn.Height = 30
                btn.FlatAppearance.BorderColor = Color.FromArgb(99, 99, 98)

                _msgBox._flpButtons.Controls.Add(btn)
            Next
        End Sub

        Private Shared Sub InitIcon(icon As Icon)
            Select Case icon
                Case MsgBox.Icon.Application
                    _msgBox._picIcon.Image = SystemIcons.Application.ToBitmap()
                    Exit Select

                Case MsgBox.Icon.Exclamation
                    _msgBox._picIcon.Image = SystemIcons.Exclamation.ToBitmap()
                    Exit Select

                Case MsgBox.Icon.[Error]
                    _msgBox._picIcon.Image = SystemIcons.[Error].ToBitmap()
                    Exit Select

                Case MsgBox.Icon.Info
                    _msgBox._picIcon.Image = SystemIcons.Information.ToBitmap()
                    Exit Select

                Case MsgBox.Icon.Question
                    _msgBox._picIcon.Image = SystemIcons.Question.ToBitmap()
                    Exit Select

                Case MsgBox.Icon.Shield
                    _msgBox._picIcon.Image = SystemIcons.Shield.ToBitmap()
                    Exit Select

                Case MsgBox.Icon.Warning
                    _msgBox._picIcon.Image = SystemIcons.Warning.ToBitmap()
                    Exit Select
            End Select
        End Sub

        Private Sub InitAbortRetryIgnoreButtons()
            Dim btnAbort As New Button()
            btnAbort.Text = "Abortar"
            AddHandler btnAbort.Click, AddressOf ButtonClick

            Dim btnRetry As New Button()
            btnRetry.Text = "Reintentar"
            AddHandler btnRetry.Click, AddressOf ButtonClick

            Dim btnIgnore As New Button()
            btnIgnore.Text = "Ignorar"
            AddHandler btnIgnore.Click, AddressOf ButtonClick

            Me._buttonCollection.Add(btnAbort)
            Me._buttonCollection.Add(btnRetry)
            Me._buttonCollection.Add(btnIgnore)
        End Sub

        Private Sub InitOKButton()
            Dim btnOK As New Button()
            btnOK.Text = "OK"
            AddHandler btnOK.Click, AddressOf ButtonClick

            Me._buttonCollection.Add(btnOK)
        End Sub

        Private Sub InitOKCancelButtons()
            Dim btnOK As New Button()
            btnOK.Text = "OK"
            AddHandler btnOK.Click, AddressOf ButtonClick

            Dim btnCancel As New Button()
            btnCancel.Text = "Cancelar"
            AddHandler btnCancel.Click, AddressOf ButtonClick


            Me._buttonCollection.Add(btnOK)
            Me._buttonCollection.Add(btnCancel)
        End Sub

        Private Sub InitRetryCancelButtons()
            Dim btnRetry As New Button()
            btnRetry.Text = "OK"
            AddHandler btnRetry.Click, AddressOf ButtonClick

            Dim btnCancel As New Button()
            btnCancel.Text = "Cancelar"
            AddHandler btnCancel.Click, AddressOf ButtonClick


            Me._buttonCollection.Add(btnRetry)
            Me._buttonCollection.Add(btnCancel)
        End Sub

        Private Sub InitYesNoButtons()
            Dim btnYes As New Button()
            btnYes.Text = "Si"
            AddHandler btnYes.Click, AddressOf ButtonClick

            Dim btnNo As New Button()
            btnNo.Text = "No"
            AddHandler btnNo.Click, AddressOf ButtonClick


            Me._buttonCollection.Add(btnYes)
            Me._buttonCollection.Add(btnNo)
        End Sub

        Private Sub InitYesNoCancelButtons()
            Dim btnYes As New Button()
            btnYes.Text = "Abortar"
            AddHandler btnYes.Click, AddressOf ButtonClick

            Dim btnNo As New Button()
            btnNo.Text = "Reintentar"
            AddHandler btnNo.Click, AddressOf ButtonClick

            Dim btnCancel As New Button()
            btnCancel.Text = "Cancelar"
            AddHandler btnCancel.Click, AddressOf ButtonClick

            Me._buttonCollection.Add(btnYes)
            Me._buttonCollection.Add(btnNo)
            Me._buttonCollection.Add(btnCancel)
        End Sub

        Private Shared Sub ButtonClick(sender As Object, e As EventArgs)
            Dim btn As Button = DirectCast(sender, Button)

            Select Case btn.Text
                Case "Abortar"
                    _buttonResult = DialogResult.Abort
                    Exit Select

                Case "Reintentar"
                    _buttonResult = DialogResult.Retry
                    Exit Select

                Case "Ignorar"
                    _buttonResult = DialogResult.Ignore
                    Exit Select

                Case "OK"
                    _buttonResult = DialogResult.OK
                    Exit Select

                Case "Cancelar"
                    _buttonResult = DialogResult.Cancel
                    Exit Select

                Case "Si"
                    _buttonResult = DialogResult.Yes
                    Exit Select

                Case "No"
                    _buttonResult = DialogResult.No
                    Exit Select
            End Select

            _msgBox.Dispose()
        End Sub

        Private Shared Function MessageSize(message As String) As Size
            Dim g As Graphics = _msgBox.CreateGraphics()
            Dim width As Integer = 350
            Dim height As Integer = 230

            Dim size As SizeF = g.MeasureString(message, New System.Drawing.Font("Segoe UI", 10))

            If message.Length < 150 Then
                If CInt(size.Width) > 350 Then
                    width = CInt(size.Width)
                End If
            Else
                Dim groups As String() = (From m In Regex.Matches(message, ".{1,180}") Select m.Value).ToArray()
                Dim lines As Integer = groups.Length + 1
                width = 700
                height += CInt(size.Height + 10) * lines
            End If
            Return New Size(width, height)
        End Function

        Protected Overrides ReadOnly Property CreateParams() As CreateParams
            Get
                Dim cp As CreateParams = MyBase.CreateParams
                cp.ClassStyle = cp.ClassStyle Or CS_DROPSHADOW
                Return cp
            End Get
        End Property

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)

            Dim g As Graphics = e.Graphics
            Dim rect As New Rectangle(New Point(0, 0), New Size(Me.Width - 1, Me.Height - 1))
            Dim pen As New Pen(Color.FromArgb(0, 151, 251))

            g.DrawRectangle(pen, rect)
        End Sub

        Public Enum Buttons
            AbortRetryIgnore = 1
            OK = 2
            OKCancel = 3
            RetryCancel = 4
            YesNo = 5
            YesNoCancel = 6
        End Enum

        Public Shadows Enum Icon
            Application = 1
            Exclamation = 2
            [Error] = 3
            Warning = 4
            Info = 5
            Question = 6
            Shield = 7
            Search = 8
        End Enum

        Public Enum AnimateStyle
            SlideDown = 1
            FadeIn = 2
            ZoomIn = 3
        End Enum

        Private Sub MsgBox_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        End Sub
        Private Sub InitializeComponent()
            Me.SuspendLayout()
            '
            'MsgBox
            '
            Me.ClientSize = New System.Drawing.Size(284, 261)
            Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Name = "MsgBox"
            Me.ResumeLayout(False)

        End Sub
    End Class

    Class AnimateMsgBox
        Public FormSize As Size
        Public Style As MsgBox.AnimateStyle

        Public Sub New(formSize As Size, style As MsgBox.AnimateStyle)
            Me.FormSize = formSize
            Me.Style = style
        End Sub
    End Class
End Namespace

