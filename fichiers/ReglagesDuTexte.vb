Imports System.Drawing

''' <summary>Les reglages d'une ligne « Texte Vocal » (police, taille, couleur, plein ecran, duree), gardes dans sa case Argument :
''' « !/Police:Arial!/Taille:80!/Couleur:FFFF00 » (rien d'ecrit : valeurs par defaut).</summary>
Friend Class ReglagesDuTexte

    Friend Const PoliceParDefaut As String = "Segoe UI"

    Friend Police As String = PoliceParDefaut
    Friend Taille As Integer          ' pour une image de 1080 points de haut (reduite ou agrandie avec elle) ; 0 = automatique
    Friend Couleur As Color = Color.White
    Friend PleinEcran As Boolean          ' tout l'ecran ; sinon la taille de l'image de Slide (Form3)

    Friend Duree As Integer          ' secondes choisies a l'ecran (le texte recommence s'il finit avant) ; 0 = le temps d'une lecture

    Friend Const DureeMaximale As Integer = 86340          ' (23 h 59 ; « 23:59:59 » veut dire « duree inconnue » dans la minuterie)

    ''' <summary>La duree tapee : « heures:minutes:secondes », « minutes:secondes » ou un nombre de secondes (03/12/2026 : « quelques secondes » voulues, « 10 » donnait 10 minutes). 0 = automatique ; -1 = illisible.</summary>
    Friend Shared Function DureeTapee(texte As String) As Integer
        Dim t As String = If(texte, "").Trim()
        If t = "" OrElse t.StartsWith("Auto", StringComparison.OrdinalIgnoreCase) Then Return 0
        Dim parties As String() = t.Split(":"c)
        If parties.Length > 3 Then Return -1
        Dim secondes As Long = 0
        For Each partie As String In parties
            Dim n As Integer
            If Not Integer.TryParse(partie.Trim(), Globalization.NumberStyles.None, Nothing, n) OrElse n > 100000 Then Return -1
            secondes = secondes * 60 + n
        Next
        Return CInt(Math.Min(secondes, DureeMaximale))
    End Function

    ''' <summary>« 5 min », « 30 secondes », « 1 h 05 min 30 s » : la duree dite en clair.</summary>
    Friend Shared Function EnClair(secondes As Integer) As String
        If secondes < 60 Then Return secondes & If(secondes > 1, " secondes", " seconde")
        Dim h As Integer = secondes \ 3600, m As Integer = (secondes \ 60) Mod 60, s As Integer = secondes Mod 60
        Dim r As String = If(h > 0, h & " h ", "")
        If m > 0 Then r &= m & If(h = 0 AndAlso s = 0, If(m > 1, " minutes", " minute"), " min ")
        If s > 0 Then r &= s & " s"
        Return r.Trim()
    End Function

    ''' <summary>« 00:05:00 »</summary>
    Friend Shared Function EnHeures(secondes As Double) As String
        Return TimeSpan.FromSeconds(Math.Ceiling(secondes)).ToString("hh\:mm\:ss")
    End Function

    Friend Shared Function Lire(reglages As String) As ReglagesDuTexte
        Dim r As New ReglagesDuTexte
        Dim police As String = Convert.ToString(Arg("Police", If(reglages, ""))).Trim()
        If police <> "" Then r.Police = police
        r.Taille = CInt(Val(Convert.ToString(Arg("Taille", If(reglages, "")))))
        Dim couleur As String = Convert.ToString(Arg("Couleur", If(reglages, ""))).Trim()
        Dim valeur As Integer
        If couleur.Length = 6 AndAlso Integer.TryParse(couleur, Globalization.NumberStyles.HexNumber, Nothing, valeur) Then
            r.Couleur = Color.FromArgb(255, (valeur >> 16) And 255, (valeur >> 8) And 255, valeur And 255)
        End If
        r.PleinEcran = Convert.ToString(Arg("PleinEcran", If(reglages, ""))).Trim() = "1"
        r.Duree = Math.Max(0, Math.Min(DureeMaximale, CInt(Val(Convert.ToString(Arg("Duree", If(reglages, "")))))))
        Return r
    End Function

    ''' <summary>Les reglages de la ligne avec ces lettres ; le reste (enchainement...) est garde.</summary>
    Friend Function Ecrire(reglages As String) As String
        Dim r As String = System.Text.RegularExpressions.Regex.Replace(If(reglages, ""), "!/(Police|Taille|Couleur|PleinEcran|Duree):[^!]*", "")
        If Police <> PoliceParDefaut Then r &= "!/Police:" & Police
        If Taille > 0 Then r &= "!/Taille:" & Taille
        If Couleur.ToArgb() <> Color.White.ToArgb() Then r &= "!/Couleur:" & Couleur.R.ToString("X2") & Couleur.G.ToString("X2") & Couleur.B.ToString("X2")
        If PleinEcran Then r &= "!/PleinEcran:1"
        If Duree > 0 Then r &= "!/Duree:" & Duree
        Return r
    End Function

    ''' <summary>La police voulue, en gras si elle le permet ; Segoe UI si elle n'est pas sur ce PC (autre ordinateur).</summary>
    Friend Shared Function CreerPolice(nom As String, points As Single) As Font
        Try
            Using famille As New FontFamily(nom)
                For Each style As FontStyle In {FontStyle.Bold, FontStyle.Regular, FontStyle.Italic}
                    If famille.IsStyleAvailable(style) Then Return New Font(famille, points, style, GraphicsUnit.Pixel)
                Next
            End Using
        Catch ex As ArgumentException
        End Try
        Return New Font(PoliceParDefaut, points, FontStyle.Bold, GraphicsUnit.Pixel)
    End Function

End Class
