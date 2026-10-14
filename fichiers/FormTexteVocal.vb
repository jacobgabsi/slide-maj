Option Strict On
Option Explicit On

Imports System.Drawing
Imports System.Speech.Synthesis
Imports System.Windows.Forms

''' <summary>Prompteur plein ecran du type « Texte Vocal » (03/12/2026) : le texte defile en grand, comme a la television, pendant que la voix de Windows
''' le lit. La ligne en cours de lecture est en jaune. Sans voix disponible, le texte defile seul, a la vitesse d'une lecture normale.</summary>
Public Class FormTexteVocal

    Private Class LigneAffichee
        Public Texte As String = ""
        Public Debut As Integer          ' place du premier caractere de la ligne dans le texte lu
    End Class

    Friend Const MotsParMinute As Integer = 150

    Private _texte As String = ""
    Private _volume As Integer = 100
    Private _lettres As New ReglagesDuTexte
    Private _couleurTexte As Brush
    Private _couleurLue As Brush
    Private ReadOnly _lignes As New List(Of LigneAffichee)
    Private _voix As SpeechSynthesizer
    Private _police As Font
    Private _hauteurLigne As Integer = 60
    Private _caractere As Integer          ' dernier mot annonce par la voix
    Private _position As Double          ' ligne montree au milieu (avec decimales : defilement doux)
    Private _enPause As Boolean
    Private _voixFinie As Boolean
    Private _finiDepuis As Long
    Private ReadOnly _chrono As New Diagnostics.Stopwatch          ' temps de lecture, pauses non comptees
    Private _debutDuPassage As Double          ' (duree choisie : le texte est relu autant de fois qu'il faut)
    Friend Raison As String = "fermeture demandee a la fenetre"          ' (pour le journal : pourquoi le texte s'est arrete)

    Friend Sub Preparer(texte As String, volume As Integer, lettres As ReglagesDuTexte)
        _texte = texte.Replace(vbCrLf, vbLf).Replace(vbCr, vbLf).Replace(vbTab, " ")
        _volume = Math.Max(0, Math.Min(100, volume))
        _lettres = lettres
        _couleurTexte = New SolidBrush(lettres.Couleur)
        ' La ligne lue est en jaune ; texte deja jaune : en blanc.
        Dim jaune As Boolean = lettres.Couleur.R > 180 AndAlso lettres.Couleur.G > 180 AndAlso lettres.Couleur.B < 140
        _couleurLue = New SolidBrush(If(jaune, Color.White, Color.Yellow))
        PanelTexte.GetType().GetProperty("DoubleBuffered", Reflection.BindingFlags.NonPublic Or Reflection.BindingFlags.Instance).SetValue(PanelTexte, True)
    End Sub

    Private Sub FormTexteVocal_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        Composer()
        Activate()
        CommencerLaVoix()
        _chrono.Start()
        TimerDefilement.Start()
    End Sub

    ' La fenetre a change de taille (Form3 agrandie, reduite...) : les lignes sont refaites, la lecture reste a sa place.
    Private Sub PanelTexte_Redimensionne(sender As Object, e As EventArgs) Handles PanelTexte.Resize
        If _lignes.Count = 0 OrElse _police Is Nothing OrElse PanelTexte.ClientSize.Width < 50 OrElse PanelTexte.ClientSize.Height < 50 Then Exit Sub
        Composer()
        _position = LigneDe(_caractere)
        PanelTexte.Invalidate()
    End Sub

    ' Le texte est decoupe en lignes a la largeur de la fenetre (un paragraphe = au moins une ligne, une ligne vide reste vide).
    Private Sub Composer()
        _police?.Dispose()
        ' La taille des lettres suit la hauteur de la fenetre, sans depasser ce que sa largeur permet (fenetre etroite).
        Dim points As Single = CSng(Math.Min(PanelTexte.ClientSize.Height / 14.0, PanelTexte.ClientSize.Width / 22.0))
        If _lettres.Taille > 0 Then points = CSng(_lettres.Taille * PanelTexte.ClientSize.Height / 1080.0)          ' (taille choisie)
        _police = ReglagesDuTexte.CreerPolice(_lettres.Police, Math.Max(14.0F, points))
        _hauteurLigne = CInt(Math.Ceiling(_police.GetHeight() * 1.15F))
        _lignes.Clear()
        Dim largeur As Integer = Math.Max(200, CInt(PanelTexte.ClientSize.Width * 0.86))
        Using g As Graphics = PanelTexte.CreateGraphics()
            Dim depart As Integer = 0
            For Each paragraphe As String In _texte.Split(ChrW(10))
                Dim debut As Integer = 0
                Do
                    Dim fin As Integer = paragraphe.Length
                    ' La plus longue suite de mots qui tient dans la largeur
                    If g.MeasureString(paragraphe.Substring(debut, fin - debut), _police).Width > largeur Then
                        fin = debut
                        Do
                            Dim espace As Integer = paragraphe.IndexOf(" "c, fin + 1)
                            If espace < 0 Then espace = paragraphe.Length
                            If g.MeasureString(paragraphe.Substring(debut, espace - debut), _police).Width > largeur Then Exit Do
                            fin = espace
                        Loop While fin < paragraphe.Length
                        If fin = debut Then          ' (mot plus large que l'ecran : coupe)
                            fin = debut + 1
                            Do While fin < paragraphe.Length AndAlso g.MeasureString(paragraphe.Substring(debut, fin - debut + 1), _police).Width <= largeur
                                fin += 1
                            Loop
                        End If
                    End If
                    _lignes.Add(New LigneAffichee With {.Texte = paragraphe.Substring(debut, fin - debut), .Debut = depart + debut})
                    debut = fin
                    Do While debut < paragraphe.Length AndAlso paragraphe(debut) = " "c
                        debut += 1
                    Loop
                Loop While debut < paragraphe.Length
                depart += paragraphe.Length + 1
            Next
        End Using
    End Sub

    Private Sub CommencerLaVoix()
        Try
            _voix = New SpeechSynthesizer()
            Dim francaise As InstalledVoice = _voix.GetInstalledVoices().FirstOrDefault(Function(v) v.Enabled AndAlso v.VoiceInfo.Culture.TwoLetterISOLanguageName = "fr")
            If francaise IsNot Nothing Then _voix.SelectVoice(francaise.VoiceInfo.Name)
            _voix.Volume = _volume
            _voix.SetOutputToDefaultAudioDevice()
            AddHandler _voix.SpeakProgress, AddressOf Voix_Avance
            AddHandler _voix.SpeakCompleted, AddressOf Voix_Finie
            _voix.SpeakAsync(_texte)
            DiagLog("Texte Vocal : lecture par « " & _voix.Voice.Name & " », volume " & _volume & ", " & _texte.Length & " caracteres")
        Catch ex As Exception
            DiagLog("Texte Vocal : pas de voix (" & ex.Message & "), defilement seul")
            _voix = Nothing
        End Try
    End Sub

    Private Sub Voix_Avance(sender As Object, e As SpeakProgressEventArgs)
        _caractere = Math.Max(_caractere, e.CharacterPosition)
    End Sub

    Private Sub Voix_Finie(sender As Object, e As SpeakCompletedEventArgs)
        If e.Error IsNot Nothing Then
            DiagLog("Texte Vocal : la voix s'est arretee (" & e.Error.Message & "), defilement seul")
            _voix = Nothing
            Exit Sub
        End If
        _voixFinie = True
    End Sub

    ' Ligne qui contient ce caractere
    Private Function LigneDe(caractere As Integer) As Integer
        For i As Integer = _lignes.Count - 1 To 0 Step -1
            If _lignes(i).Debut <= caractere Then Return i
        Next
        Return 0
    End Function

    Private Sub TimerDefilement_Tick(sender As Object, e As EventArgs) Handles TimerDefilement.Tick
        If _enPause OrElse _lignes.Count = 0 Then Exit Sub
        ' Duree choisie ecoulee : fin, meme au milieu d'une phrase.
        If _lettres.Duree > 0 AndAlso _chrono.Elapsed.TotalSeconds >= _lettres.Duree Then
            Raison = "duree ecoulee"
            Close()
            Exit Sub
        End If
        If _voix IsNot Nothing Then
            ' Avance douce vers la ligne lue (et, dans la ligne, au fil des mots)
            Dim i As Integer = LigneDe(_caractere)
            Dim cible As Double = i + Math.Min(0.9, (_caractere - _lignes(i).Debut) / CDbl(Math.Max(1, _lignes(i).Texte.Length)))
            If _voixFinie Then cible = _lignes.Count - 1
            _position += (Math.Max(0.0, cible - 0.45) - _position) * 0.06
        Else
            Dim duree As Double = DureeDeLecture(_texte)
            Dim part As Double = Math.Min(1.0, (_chrono.Elapsed.TotalSeconds - _debutDuPassage) / duree)
            _position = part * (_lignes.Count - 1)
            _caractere = _lignes(CInt(Math.Floor(_position))).Debut
            If part >= 1 Then _voixFinie = True
        End If
        PanelTexte.Invalidate()
        ' Lecture finie : le texte reste 4 secondes, puis la fenetre se ferme — ou la lecture recommence s'il reste du temps (duree choisie).
        If _voixFinie Then
            If _finiDepuis = 0 Then _finiDepuis = Environment.TickCount64
            If Environment.TickCount64 - _finiDepuis > 4000 Then
                If _lettres.Duree > 0 Then
                    Recommencer()
                Else
                    Raison = "texte lu en entier"
                    Close()
                End If
            End If
        End If
    End Sub

    Private Sub Recommencer()
        _caractere = 0
        _position = 0
        _voixFinie = False
        _finiDepuis = 0
        _debutDuPassage = _chrono.Elapsed.TotalSeconds
        Try
            _voix?.SpeakAsync(_texte)
        Catch ex As Exception
            DiagLog("Texte Vocal : reprise de la voix (" & ex.Message & "), defilement seul")
            _voix = Nothing
        End Try
        DiagLog("Texte Vocal : le texte recommence")
        PanelTexte.Invalidate()
    End Sub

    Private Sub PanelTexte_Paint(sender As Object, e As PaintEventArgs) Handles PanelTexte.Paint
        If _police Is Nothing OrElse _lignes.Count = 0 Then Exit Sub
        e.Graphics.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAliasGridFit
        Dim courante As Integer = LigneDe(_caractere)
        Dim repere As Double = PanelTexte.ClientSize.Height * 0.4          ' (la ligne lue est un peu au-dessus du milieu)
        Using centre As New StringFormat With {.Alignment = StringAlignment.Center}
            For i As Integer = 0 To _lignes.Count - 1
                Dim haut As Double = repere + (i - _position) * _hauteurLigne
                If haut < -_hauteurLigne OrElse haut > PanelTexte.ClientSize.Height Then Continue For
                If _lignes(i).Texte.Any(Function(c) c >= ChrW(&H590) AndAlso c <= ChrW(&H6FF)) Then
                    centre.FormatFlags = StringFormatFlags.DirectionRightToLeft          ' (hebreu, arabe)
                Else
                    centre.FormatFlags = CType(0, StringFormatFlags)
                End If
                e.Graphics.DrawString(_lignes(i).Texte, _police, If(i = courante, _couleurLue, _couleurTexte),
                                      New RectangleF(0, CSng(haut), PanelTexte.ClientSize.Width, _hauteurLigne * 1.2F), centre)
            Next
        End Using
    End Sub

    ''' <summary>Duree approximative de la lecture, en secondes.</summary>
    Friend Shared Function DureeDeLecture(texte As String) As Double
        Dim mots As Integer = texte.Split({" "c, ChrW(10), ChrW(13), ChrW(9)}, StringSplitOptions.RemoveEmptyEntries).Length
        Return Math.Max(5.0, mots * 60.0 / MotsParMinute + 4)
    End Function

    Private Sub BasculerLaPause()
        _enPause = Not _enPause
        Try
            If _enPause Then
                _voix?.Pause()
                _chrono.Stop()
            Else
                _voix?.Resume()
                _chrono.Start()
            End If
        Catch ex As Exception
            DiagLog("Texte Vocal : pause (" & ex.Message & ")")
        End Try
    End Sub

    Private Sub FormTexteVocal_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Escape, Keys.N
                Raison = If(e.KeyCode = Keys.N, "touche N", "touche Echap")
                e.SuppressKeyPress = True
                Close()
            Case Keys.Space
                e.SuppressKeyPress = True
                BasculerLaPause()
        End Select
    End Sub

    Private Sub PanelTexte_DoubleClic(sender As Object, e As EventArgs) Handles PanelTexte.DoubleClick
        Raison = "double clic"
        Close()
    End Sub

    Private Sub FormTexteVocal_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        TimerDefilement.Stop()
        Try
            If _voix IsNot Nothing Then
                RemoveHandler _voix.SpeakProgress, AddressOf Voix_Avance
                RemoveHandler _voix.SpeakCompleted, AddressOf Voix_Finie
                If _enPause Then _voix.Resume()          ' (une voix en pause ne s'arrete pas)
                _voix.SpeakAsyncCancelAll()
                _voix.Dispose()
                _voix = Nothing
            End If
        Catch ex As Exception
            DiagLog("Texte Vocal : arret de la voix (" & ex.Message & ")")
        End Try
        _police?.Dispose()
        _police = Nothing
        _couleurTexte?.Dispose()
        _couleurLue?.Dispose()
    End Sub

End Class
