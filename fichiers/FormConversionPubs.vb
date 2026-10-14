Option Strict On
Option Explicit On

Imports System.IO

''' <summary>Ou en est une conversion « sans pub » lancee a la main : ecrit par le fil de travail, lu par la fenetre de progression.</summary>
Friend Class SuiviConversion
    Friend Fichier As String = ""
    Friend Cible As String = ""
    Friend Copie As Boolean          ' Faux : recherche des pubs ; Vrai : ecriture de la copie
    Friend TailleAttendue As Long
    Friend Annule As Boolean
    Friend Fini As Boolean
    Friend Message As String = ""
    Friend FenetreOuverte As Boolean          ' le resultat s'affiche dans la fenetre ; sinon, message a l'ecran

    ''' <summary>Avancement de l'etape en cours (0 a 100) ; -1 si la recherche attend son tour.</summary>
    Friend Function Pourcent() As Integer
        If Not Copie Then
            Dim p As Integer = DetectionPubs.PourcentageRecherche(Fichier)
            Return If(p < 0, -1, Math.Min(100, p))
        End If
        ' La copie : sa taille par rapport a la taille attendue (une estimation, donc jamais plus de 99 % avant la fin).
        Try
            Dim enCours As String = Path.Combine(Path.GetDirectoryName(Cible), Path.GetFileNameWithoutExtension(Cible) & " (en cours)" & Path.GetExtension(Cible))
            Dim info As New FileInfo(enCours)
            Dim morceau As New FileInfo(enCours & ".morceau")          ' (un .ts est ecrit morceau par morceau)
            Dim ecrit As Long = If(info.Exists, info.Length, 0L) + If(morceau.Exists, morceau.Length, 0L)
            If TailleAttendue > 0 Then Return CInt(Math.Min(99, ecrit * 100 \ TailleAttendue))
        Catch ex As Exception
        End Try
        Return 0
    End Function
End Class

''' <summary>La fenetre de « Convertir un fichier sans publicité » (10/12/2026) : d'abord la question (Convertir / Annuler), puis la progression et le resultat.
''' « Masquer » : la conversion continue sans elle.</summary>
Public Class FormConversionPubs

    Private _suivi As SuiviConversion
    Private _lancer As Func(Of Boolean)
    Private _commence As Boolean

    ''' <summary><paramref name="lancer"/> : demarre la conversion (bouton « Convertir ») ; Faux si ce fichier est deja en cours.</summary>
    Friend Sub Preparer(suivi As SuiviConversion, lancer As Func(Of Boolean))
        _suivi = suivi
        _lancer = lancer
        _suivi.FenetreOuverte = True
    End Sub

    ''' <summary>Rouvre la fenetre d'une conversion masquee, directement sur sa progression.</summary>
    Friend Sub Reprendre(suivi As SuiviConversion)
        _suivi = suivi
        _commence = True
        _suivi.FenetreOuverte = True
    End Sub

    Private Sub FormConversionPubs_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        StylePro.Appliquer(Me)
        LabelFichier.Text = Path.GetFileName(_suivi.Fichier)
        If _commence Then
            ButtonMasquer.Text = "Masquer"
            Actualiser()
            Horloge.Start()
            Return
        End If
        LabelEtape.Text = "Écrire une copie sans les publicités ? Le film d'origine ne sera pas modifié." & vbCrLf & "La copie « (sans pub) » sera dans le même dossier."
        BarreAvance.Visible = False
        ButtonMasquer.Text = "Convertir"
        AcceptButton = ButtonMasquer
    End Sub

    Private Sub Horloge_Tick(sender As Object, e As EventArgs) Handles Horloge.Tick
        Actualiser()
    End Sub

    Private Sub Actualiser()
        If _suivi Is Nothing Then Return
        If _suivi.Fini Then
            Horloge.Stop()
            If _suivi.Annule Then
                Close()
                Return
            End If
            LabelEtape.Text = _suivi.Message
            BarreAvance.Value = 100
            ButtonAnnuler.Visible = False
            ButtonMasquer.Text = "Fermer"
        ElseIf _suivi.Annule Then
            LabelEtape.Text = "Annulation..."
        Else
            Dim p As Integer = _suivi.Pourcent()
            If p < 0 Then
                LabelEtape.Text = "Étape 1 sur 2 : recherche des publicités en attente (une autre recherche est en cours)..."
            ElseIf Not _suivi.Copie Then
                LabelEtape.Text = "Étape 1 sur 2 : recherche des publicités... " & p & " %"
            Else
                LabelEtape.Text = "Étape 2 sur 2 : écriture de la copie sans publicité... " & p & " %"
            End If
            BarreAvance.Value = Math.Max(0, p)
        End If
    End Sub

    Private Sub ButtonAnnuler_Click(sender As Object, e As EventArgs) Handles ButtonAnnuler.Click
        If Not _commence Then
            Close()
            Return
        End If
        _suivi.Annule = True
        ButtonAnnuler.Enabled = False
        If Not _suivi.Copie Then DetectionPubs.Arreter(_suivi.Fichier)
        Actualiser()
    End Sub

    ''' <summary>Le bouton de droite : « Convertir » avant le depart, puis « Masquer », puis « Fermer ».</summary>
    Private Sub ButtonMasquer_Click(sender As Object, e As EventArgs) Handles ButtonMasquer.Click
        If _commence Then
            Close()
            Return
        End If
        _commence = True
        AcceptButton = Nothing
        If Not _lancer() Then
            LabelEtape.Text = "Ce fichier est déjà en cours de conversion."
            ButtonAnnuler.Visible = False
            ButtonMasquer.Text = "Fermer"
            Return
        End If
        ButtonMasquer.Text = "Masquer"
        BarreAvance.Visible = True
        Actualiser()
        Horloge.Start()
    End Sub

    Private Sub FormConversionPubs_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
        Horloge.Stop()
        If _suivi IsNot Nothing Then _suivi.FenetreOuverte = False
    End Sub

End Class
