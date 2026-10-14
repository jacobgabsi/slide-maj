Option Strict On
Option Explicit On

Imports System.Drawing.Drawing2D
Imports System.Runtime.InteropServices

''' <summary>
''' Petit pourcentage en haut a gauche de l'image de Slide pendant qu'une recherche de publicites tourne (03/12/2026 : « affiche-moi un petit pourcentage
''' en haut a gauche de l'ecran pour me montrer que tu es en train de travailler »). Meme apparence que la pastille de la normalisation reduite
''' (« tu peux t'inspirer »), avec « Pubs » devant le chiffre. Jamais le clavier, les clics la traversent ; elle reste devant l'image mais passe
''' derriere les reglages et les autres programmes.
''' </summary>
Public Class FormPourcentagePubs

    Private Shared _horloge As System.Windows.Forms.Timer
    Private Shared _affichee As FormPourcentagePubs

    Private _texte As String = ""
    Private _pourcent As Integer = -1

    <DllImport("dwmapi.dll")>
    Private Shared Function DwmSetWindowAttribute(hwnd As IntPtr, attribut As Integer, ByRef valeur As Integer, taille As Integer) As Integer
    End Function

    Private Function Px(valeur As Single) As Integer
        Return CInt(Math.Round(valeur * DeviceDpi / 96.0F))
    End Function

    Private Sub FormPourcentagePubs_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        Try
            Dim arrondi As Integer = 2          ' (coins arrondis de Windows 11)
            DwmSetWindowAttribute(Handle, 33, arrondi, 4)
        Catch ex As Exception
        End Try
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit
        g.Clear(BackColor)
        Using police As New Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point),
              pinceau As New SolidBrush(Color.FromArgb(245, 245, 247)),
              centre As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
            g.DrawString(_texte, police, pinceau, New Rectangle(0, 0, ClientSize.Width, ClientSize.Height - Px(3)), centre)
        End Using
        If _pourcent < 0 Then Return          ' (enregistrement en cours : pas de pourcentage)
        Dim piste As New Rectangle(Px(8), ClientSize.Height - Px(6), ClientSize.Width - Px(16), Px(3))
        Using fond As New SolidBrush(Color.FromArgb(52, 52, 56))
            g.FillRectangle(fond, piste)
        End Using
        Using accent As New SolidBrush(Color.FromArgb(10, 132, 255))
            g.FillRectangle(accent, piste.Left, piste.Top, CInt(piste.Width * _pourcent / 100), piste.Height)
        End Using
    End Sub

    ''' <summary>Fil de l'ecran : regarde chaque seconde s'il y a une recherche.</summary>
    Friend Shared Sub Surveiller()
        If _horloge IsNot Nothing Then Return
        _horloge = New System.Windows.Forms.Timer With {.Interval = 1000}
        AddHandler _horloge.Tick, Sub(s As Object, e As EventArgs) Actualiser()
        _horloge.Start()
    End Sub

    Friend Shared Sub Actualiser()
        Try
            Dim pourcent As Integer
            Dim texte As String = DetectionPubs.TextePourLEcran(pourcent)
            Dim slide As Form3 = Application.OpenForms.OfType(Of Form3)().FirstOrDefault()
            If texte = "" OrElse slide Is Nothing OrElse Not slide.Visible OrElse slide.WindowState = FormWindowState.Minimized Then
                If _affichee IsNot Nothing AndAlso Not _affichee.IsDisposed AndAlso _affichee.Visible Then _affichee.Hide()
                Return
            End If
            If _affichee Is Nothing OrElse _affichee.IsDisposed Then _affichee = New FormPourcentagePubs()
            _affichee.Montrer(texte, pourcent, slide)
        Catch ex As Exception
            DiagLog("Pubs : pourcentage non affiche : " & ex.Message)
        End Try
    End Sub

    Private Sub Montrer(texte As String, pourcent As Integer, slide As Form3)
        If _texte <> texte OrElse _pourcent <> pourcent OrElse Not Visible Then
            _texte = texte
            _pourcent = pourcent
            Dim largeur As Integer
            Using police As New Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point)
                largeur = TextRenderer.MeasureText(texte, police).Width + Px(16)
            End Using
            ClientSize = New Size(Math.Max(Px(70), largeur), Px(30))
            Invalidate()
        End If
        Dim zone As Rectangle = slide.RectangleToScreen(slide.ClientRectangle)
        Dim marge As Integer = 12 * DeviceDpi \ 96
        Dim p As New Point(zone.Left + marge, zone.Top + marge)
        ' La pastille de la normalisation est au meme endroit : on se met dessous.
        For Each f As Form In Application.OpenForms
            If TypeOf f Is FormProgression AndAlso f.Visible AndAlso f.Bounds.IntersectsWith(New Rectangle(p, Size)) Then p.Y = f.Bottom + marge \ 2
        Next
        If Location <> p Then Location = p
        If Not Visible Then Show()          ' (sans prendre le clavier : ShowWithoutActivation)
        Ranger()
    End Sub

    Private Sub Ranger()
        Dim reglages As Form = Nothing
        For Each f As Form In Application.OpenForms
            If (TypeOf f Is Form4 OrElse TypeOf f Is Form6) AndAlso f.Visible AndAlso f.WindowState <> FormWindowState.Minimized AndAlso CalqueWin32.EstDevantSlide(f.Handle) Then reglages = f : Exit For
        Next
        If reglages IsNot Nothing Then
            CalqueWin32.PlacerDerriere(Me, reglages.Handle)
        ElseIf Not CalqueWin32.SlideAuPremierPlan() Then
            CalqueWin32.PlacerAuDessusDeSlide(Me)          ' (un autre programme est devant Slide : elle passe derriere lui, avec Slide)
        Else
            CalqueWin32.DefinirPremierPlanSeul(Me, True)
        End If
    End Sub

    Protected Overrides ReadOnly Property ShowWithoutActivation As Boolean
        Get
            Return True
        End Get
    End Property

    Protected Overrides ReadOnly Property CreateParams As CreateParams
        Get
            Dim cp As CreateParams = MyBase.CreateParams
            If Not DesignMode Then cp.ExStyle = cp.ExStyle Or CalqueWin32.WS_EX_LAYERED Or CalqueWin32.WS_EX_TRANSPARENT Or CalqueWin32.WS_EX_NOACTIVATE Or CalqueWin32.WS_EX_TOOLWINDOW
            Return cp
        End Get
    End Property

End Class
