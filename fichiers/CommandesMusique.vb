''' <summary>
''' Les commandes « Musique.* » de la telecommande (04/11/2026, demande de Jacob : « renommer tous mes Deezer en Musique pour que ca marche avec toutes les sources »).
''' Lecture, pause, morceau suivant et precedent agissent sur la source de musique EN COURS : Deezer integre a Slide, fichiers MP3, radio. Les commandes propres a Deezer
''' (Favo, Favo_Non, Loved, Flow, SongNameByMail, Lance, Kill) gardent leur effet : « Musique.X » est traitee comme « Deezer.X ». Les anciens noms « Deezer.* » restent compris
''' (raccourcis, autres postes, telecommandes pas encore mises a jour).
''' </summary>
Friend Module CommandesMusique

    ''' <summary>Pause demandee expres (telecommande, tache « Deezer Pause » ou « Play/Pause »). Elle tient jusqu'a une demande de lecture, quelle que soit la
    ''' source : ni la photo suivante, ni l'alternance, ni la surveillance des pannes ne relancent la musique (29/12/2026, « Slide.Pause ne marche pas » :
    ''' la pause des MP3 faisait passer l'alternance sur Deezer, et la pause de Deezer etait prise pour une panne au bout de 50 s).</summary>
    Friend PauseVoulue As Boolean

    ''' <summary>La musique est de nouveau demandee expres (lecture, suivant, precedent, changement de source, Music ON...).</summary>
    Friend Sub LeverLaPause()
        If Not PauseVoulue Then Exit Sub
        PauseVoulue = False
        DiagLog("Musique : fin de la pause demandee")
    End Sub

    ''' <summary>Execute <paramref name="instruction"/> (en majuscules, commence par « MUSIQUE. »).</summary>
    Friend Sub Traiter(instruction As String)
        Dim commande As String = instruction.Substring("MUSIQUE.".Length)
        Select Case True
            Case commande.StartsWith("PRECEDENT") OrElse commande.StartsWith("PREV")
                If MusiqueActive("Precedent") Then LeverLaPause() : MusiqueVLC.MusiquePrecedent()
            Case commande.StartsWith("NEXT") OrElse commande.StartsWith("SUIVANT")
                If MusiqueActive("Suivant") Then LeverLaPause() : Suivante()
            Case commande.StartsWith("PLAY")
                If MusiqueActive("Play") Then
                    LeverLaPause()
                    If MusiqueDeezer.Actif Then MusiqueDeezer.LectureSurDemande() Else MusiqueVLC.MusiqueJouer()
                End If
            Case commande.StartsWith("STOP")
                If MusiqueActive("Stop") Then
                    PauseVoulue = True
                    If MusiqueDeezer.Actif Then MusiqueDeezer.PauseSurDemande() Else MusiqueVLC.MusiquePause()
                End If
            Case commande.StartsWith("PAUSE")                 ' (PausePlay et Pause : la bascule, comme pour Deezer)
                If MusiqueActive("Pause") Then
                    If MusiqueDeezer.Actif Then
                        MusiqueDeezer.Basculer()                  ' (le Deezer integre pose ou leve lui-meme PauseVoulue)
                    ElseIf Not PauseVoulue AndAlso MusiqueVLC.MusiqueEnCours() Then
                        PauseVoulue = True
                        MusiqueVLC.MusiquePause()
                    Else
                        LeverLaPause()
                        MusiqueVLC.MusiqueJouer()
                    End If
                End If
            Case Else
                ' Favo, Favo_Non, Loved, Flow, SongNameByMail, Lance, Kill : propres a Deezer.
                GestionControlAdistanceSub2(Nothing, Nothing, "Deezer." & commande)
        End Select
    End Sub

    Private Function MusiqueActive(quoi As String) As Boolean
        If Music Then Return True
        DiagLog("Musique." & quoi & " sans effet (la musique est coupee)")
        Return False
    End Function

    ''' <summary>Morceau (ou station) suivant de la source en cours, sans toucher au diaporama (comme la touche N pour la musique).</summary>
    Private Sub Suivante()
        If MusiqueDeezer.Actif Then
            DiagLog("Musique.Next : morceau suivant de Deezer")
            MusiqueDeezer.Suivant()
        ElseIf Music_Deezer Then
            DiagLog("Musique.Next : morceau suivant de l'application Deezer")
            GestionControlAdistanceSub2(Nothing, Nothing, "Deezer.Next")
        ElseIf Music_Radio Then
            Dim station As String = MusiqueVLC.MusiqueRadioSuivante()
            If station <> "" Then DiagLog("Musique.Next : radio suivante (" & station & ")")
        Else
            DiagLog("Musique.Next : fichier de musique suivant")
            MusiqueVLC.MusiqueSuivant()
        End If
    End Sub

End Module
