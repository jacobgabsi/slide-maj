Imports System.Windows.Forms

' Heure de lecture saisissable (03/12/2026, « possibilite de rentrer manuellement l'heure ») : cliquer dans la case a gauche du curseur, taper
' l'heure (013626 donne 01:36:26) puis Entree. Echap, ou un clic ailleurs : rien ne change.
Partial Public Class Form6

    ''' <summary>Affiche l'heure de lecture, sauf pendant qu'on est en train de la taper.</summary>
    Friend Sub MontrerLaPosition(secondes As Double)
        If MaskedTextBoxPosition.Focused Then Exit Sub
        Dim texte As String = TimeSpan.FromSeconds(Math.Max(0.0, secondes)).ToString("hh\:mm\:ss")
        If MaskedTextBoxPosition.Text <> texte Then MaskedTextBoxPosition.Text = texte
    End Sub

    ' Tout est selectionne a l'entree dans la case : on tape directement la nouvelle heure.
    Private Sub PositionSaisie_Entree(sender As Object, e As EventArgs) Handles MaskedTextBoxPosition.Enter
        BeginInvoke(Sub() MaskedTextBoxPosition.SelectAll())
    End Sub

    Private Sub PositionSaisie_Touche(sender As Object, e As KeyEventArgs) Handles MaskedTextBoxPosition.KeyDown
        If e.KeyCode <> Keys.Enter Then Exit Sub
        e.SuppressKeyPress = True
        Dim secondes As Integer = LireLHeure(MaskedTextBoxPosition.Text)
        If secondes < 0 Then
            System.Media.SystemSounds.Beep.Play()
            MaskedTextBoxPosition.SelectAll()
            Exit Sub
        End If
        Try
            RelancerSiTermine()          ' (avant de lire la longueur)
            Dim longueur As Integer = CInt(Math.Floor(VlcControl1.Length / 1000.0))
            ' Au-dela de la fin : juste avant la fin (enregistrement en cours : la longueur connue est perimee, l'heure est gardee).
            If longueur > 2 AndAlso secondes > longueur - 2 AndAlso Not (_filmDesPubs <> "" AndAlso DetectionPubs.EnDirect(_filmDesPubs)) Then secondes = longueur - 2
            If _sautApercu IsNot Nothing Then _sautApercu = New SautDePubs(_filmDesPubs)
            AllerA(secondes)
            Button6.Focus()          ' (la case reprend le suivi de la lecture)
            MontrerLaPosition(secondes)
        Catch ex As Exception
            DiagLog("Apercu : heure saisie (" & ex.Message & ")")
        End Try
    End Sub

    ' Les chiffres non tapes valent zero (« 01:36 » = 01:36:00). -1 : rien de lisible, ou minutes/secondes au-dela de 59.
    Private Shared Function LireLHeure(texte As String) As Integer
        Dim parties() As String = texte.Split(":"c)
        Dim valeurs(2) As Integer
        Dim rempli As Boolean = False
        For i As Integer = 0 To Math.Min(2, parties.Length - 1)
            Dim partie As String = parties(i).Replace("_", "").Replace(" ", "")
            If partie = "" Then Continue For
            If Not Integer.TryParse(partie, valeurs(i)) Then Return -1
            rempli = True
        Next
        If Not rempli OrElse valeurs(1) > 59 OrElse valeurs(2) > 59 Then Return -1
        Return valeurs(0) * 3600 + valeurs(1) * 60 + valeurs(2)
    End Function

    Private Sub PositionSaisie_Sortie(sender As Object, e As EventArgs) Handles MaskedTextBoxPosition.Leave
        MontrerLaPosition(VlcControl1.Time / 1000.0)
    End Sub

End Class
