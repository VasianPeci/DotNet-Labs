Imports System
Imports System.Drawing
Imports System.Windows.Forms

Public Class Form1

    Private rnd As New Random()
    Private ready As Boolean = False

    Private Function Pozicioni(pozicion As Integer, hapi As Integer, max As Integer) As Integer

        Dim p As Integer = pozicion + hapi

        If p > max Then
            p = 0
        End If

        Return p

    End Function

    Private Sub NdryshoNgjyren()

        Dim r As Integer = rnd.Next(256)
        Dim g As Integer = rnd.Next(256)
        Dim b As Integer = rnd.Next(256)

        labelFTI.ForeColor = Color.FromArgb(r, g, b)

    End Sub

    Private Sub Statusi()

        Dim c As Color = labelFTI.ForeColor

        Dim hex As String = "#" & c.R.ToString("X2") & c.G.ToString("X2") & c.B.ToString("X2")

        labelStatusi.Text = "X: " & labelFTI.Left & ", Y: " & labelFTI.Top & " , Ngjyra: " & hex

    End Sub

    Private Sub buttonX_Click(sender As Object, e As EventArgs) Handles buttonX.Click

        Dim hapi As Integer = CInt(numericHapi.Value)
        Dim max As Integer = Me.ClientSize.Width - labelFTI.Width

        labelFTI.Left = Pozicioni(labelFTI.Left, hapi, max)

        NdryshoNgjyren()
        Statusi()

    End Sub

    Private Sub buttonY_Click(sender As Object, e As EventArgs) Handles buttonY.Click

        Dim hapi As Integer = CInt(numericHapi.Value)
        Dim max As Integer = Me.ClientSize.Height - labelFTI.Height

        labelFTI.Top = Pozicioni(labelFTI.Top, hapi, max)

        NdryshoNgjyren()
        Statusi()

    End Sub

    Private Sub Center()

        Dim x As Integer = (Me.ClientSize.Width - labelFTI.Width) \ 2
        Dim y As Integer = (Me.ClientSize.Height - labelFTI.Height) \ 2

        labelFTI.Location = New Point(x, y)

        Statusi()

    End Sub

    Private Sub buttonRivendos_Click(sender As Object, e As EventArgs) Handles buttonRivendos.Click

        Center()

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles Me.Load

        ready = True
        Center()

    End Sub

    Private Sub Form1_Resize(sender As Object, e As EventArgs) Handles Me.Resize

        If ready AndAlso Me.WindowState <> FormWindowState.Minimized Then
            Center()
        End If

    End Sub
End Class