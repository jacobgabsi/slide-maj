''' <summary>Minuterie, Divers &gt; « Eteindre le PC » : le decompte a l'ecran, avec un bouton pour annuler (04/12/2026 : « ajoute un bouton Annuler à
''' l'écran avant d'éteindre »). Slide compte lui-meme et ne demande l'arret a Windows qu'a la fin : annuler (bouton, Echap, Entree ou la croix) ne
''' laisse donc rien en attente.</summary>
Public Class FormArretPc

    Private Const Delai As Integer = 30          ' secondes

    Private Shared _ouverte As FormArretPc

    Private _finA As Long

    Friend Shared ReadOnly Property EnCours As Boolean
        Get
            Return _ouverte IsNot Nothing AndAlso Not _ouverte.IsDisposed
        End Get
    End Property

    ''' <summary>Fil de l'ecran : ouvre le decompte (une seule fenetre a la fois).</summary>
    Friend Shared Sub Lancer()
        If EnCours Then _ouverte.Activate() : Return
        _ouverte = New FormArretPc()
        _ouverte.Show()
        _ouverte.Activate()
    End Sub

    Private Sub FormArretPc_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        StylePro.Appliquer(Me)
        _finA = Environment.TickCount64 + Delai * 1000L
        AfficherLeReste(Delai)
        TimerDecompte.Start()
    End Sub

    Private Sub AfficherLeReste(secondes As Integer)
        LabelReste.Text = "dans " & secondes & If(secondes > 1, " secondes", " seconde")
    End Sub

    Private Sub TimerDecompte_Tick(sender As Object, e As EventArgs) Handles TimerDecompte.Tick
        Dim reste As Long = _finA - Environment.TickCount64
        If reste > 0 Then
            AfficherLeReste(CInt(Math.Ceiling(reste / 1000.0)))
            Return
        End If
        TimerDecompte.Stop()
        Try
            DiagLog("Eteindre le PC : fin du decompte, arret de Windows")
            ' /f : les programmes sont fermes, comme avec l'ancien delai de 30 secondes de Windows.
            Process.Start(New ProcessStartInfo("shutdown.exe", "/s /f /t 0") With {.UseShellExecute = False, .CreateNoWindow = True})
        Catch ex As Exception
            DiagLog("Eteindre le PC impossible : " & ex.Message)
        End Try
        Close()
    End Sub

    Private Sub ButtonAnnuler_Click(sender As Object, e As EventArgs) Handles ButtonAnnuler.Click
        Close()
    End Sub

    Private Sub FormArretPc_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        If TimerDecompte.Enabled Then DiagLog("Eteindre le PC : annule a l'ecran")
        TimerDecompte.Stop()
    End Sub

End Class
