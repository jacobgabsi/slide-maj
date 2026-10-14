Option Strict On
Option Explicit On

Imports System.IO

''' <summary>
''' La musique du diaporama, jouee par VLC (Form3.VlcMusique) au lieu du lecteur Windows Media.
'''
''' Pourquoi : le controle ActiveX de Windows Media Player n'est plus developpe (sa documentation
''' est archivee chez Microsoft) et il fait partie des "fonctionnalites multimedias" de Windows,
''' absentes des editions N ou desactivables : sur un PC neuf, Slide ne demarrait pas. VLC, lui,
''' est livre avec le programme (dossier data\VLC).
'''
''' Le comportement d'origine est conserve : liste de morceaux, lecture aleatoire, en boucle,
''' avec pause/reprise, plus la radio sur Internet.
''' </summary>
Module MusiqueVLC

    ' Liste des morceaux (chemins complets) et ordre de lecture tire au hasard.
    Private ReadOnly _morceaux As New List(Of String)
    Private ReadOnly _ordre As New List(Of Integer)
    Private _position As Integer = -1

    ' Les fichiers reellement joues, dans l'ordre : c'est la que « precedent » recule (26/11/2026). L'ordre tire au hasard ne
    ' suffit pas, il est refait a chaque rechargement de la liste (a chaque retour de l'alternance sur les MP3, par exemple).
    Private ReadOnly _entendus As New List(Of String)
    Private _rang As Integer = -1                  ' place, dans _entendus, du morceau en cours
    Private Const EntendusGardes As Integer = 200

    Private _radio As Boolean = False
    Private _url As String = ""
    Private _enLecture As Boolean = False          ' l'utilisateur veut que la musique joue
    Private _volume As Integer = 100
    Private _octetsLus As Long = -1                ' pour voir si la radio recoit quelque chose
    Private _battements As Integer = 0             ' pour la trace d'etat periodique

    ' Surveille la fin d'un morceau : on enchaine ici, et non dans l'evenement de VLC, qui arrive
    ' depuis un autre fil d'execution et ou il est interdit de relancer la lecture.
    Private WithEvents TimerSuivant As New Timer With {.Interval = 500}

    ' Passage de VLC (mp3, radio) a Deezer : Deezer met de 15 s a plus d'une minute a jouer (chargement de la page, du
    ' Flow). L'ancienne source CONTINUE jusqu'a ce que Deezer joue vraiment, puis elle se tait (15/10/2026 : "pas de
    ' musique, le son est revenu beaucoup plus tard" : 68 s de silence apres N).
    Private WithEvents TimerBasculeDeezer As New Timer With {.Interval = 1000}
    Private _basculeDeezerDepuis As Long

    Private Sub TimerBasculeDeezer_Tick(sender As Object, e As EventArgs) Handles TimerBasculeDeezer.Tick
        Try
            Dim abandon As Boolean = Not MusiqueDeezer.Actif                                 ' la source a encore change
            Dim joue As Boolean = MusiqueDeezer.EnLecture
            Dim trop_long As Boolean = Environment.TickCount64 - _basculeDeezerDepuis > 180000L
            If abandon Then
                TimerBasculeDeezer.Stop()
            ElseIf joue OrElse trop_long Then
                TimerBasculeDeezer.Stop()
                TimerSuivant.Stop()
                If Lecteur.IsPlaying Then Lecteur.Pause()
                DiagLog("Musique : Deezer joue, l'ancienne source se tait" & If(joue, "", " (delai de 3 mn depasse)"))
            End If
        Catch ex As Exception
            TimerBasculeDeezer.Stop()
        End Try
    End Sub

    ''' <summary>Le lecteur VLC reserve a la musique (invisible, sur Form3).</summary>
    Private ReadOnly Property Lecteur As Vlc.DotNet.Forms.VlcControl
        Get
            Return Form3.VlcMusique
        End Get
    End Property

    ' ------------------------------------------------------------------------------------------
    ' La liste de lecture
    ' ------------------------------------------------------------------------------------------

    Public Sub MusiqueVider()
        _morceaux.Clear()
        _ordre.Clear()
        _position = -1
    End Sub

    Public Sub MusiqueAjouter(fichier As String)
        If fichier Is Nothing OrElse fichier.Trim() = "" Then Exit Sub
        _morceaux.Add(fichier)
    End Sub

    ' Relance de Slide (26/11/2026, « reprendre le morceau depuis le debut ») : le MP3 coupe est le premier joue ensuite.
    Private _aReprendre As String = ""

    ''' <summary>Le fichier de musique a reprendre apres une relance : celui qui joue (ou qui est en pause), "" si la source n'est pas les MP3.</summary>
    Public Function MusiqueARetenir() As String
        Return If(Music_Mp3 AndAlso Not _radio, If(_url, ""), "")
    End Function

    ''' <summary>Le prochain morceau lance sera celui-ci, depuis son debut (sans effet s'il n'est pas dans la liste).</summary>
    Public Sub MusiqueCommencerPar(fichier As String)
        _aReprendre = If(fichier, "")
    End Sub

    Public Function MusiqueNombre() As Integer
        Return _morceaux.Count
    End Function

    ''' <summary>Le morceau nÂ° i de la liste (pour l'enregistrement de la liste).</summary>
    Public Function MusiqueFichier(i As Integer) As String
        If i < 0 OrElse i >= _morceaux.Count Then Return ""
        Return _morceaux(i)
    End Function

    ''' <summary>A appeler quand la liste est complete : tire l'ordre de lecture au hasard.</summary>
    Public Sub MusiqueMelanger()
        _ordre.Clear()
        _ordre.AddRange(Enumerable.Range(0, _morceaux.Count))
        For i As Integer = _ordre.Count - 1 To 1 Step -1
            Dim j As Integer = Generator.Next(0, i + 1)
            Dim t As Integer = _ordre(i) : _ordre(i) = _ordre(j) : _ordre(j) = t
        Next
        _position = -1
        DiagLog("Musique : liste de " & _morceaux.Count & " morceau(x), ordre tire au hasard")
    End Sub

    ' ------------------------------------------------------------------------------------------
    ' Lecture
    ' ------------------------------------------------------------------------------------------

    ''' <summary>Joue la musique : reprend le morceau en cours, ou passe au suivant s'il n'y en a
    ''' pas. Sans effet s'il n'y a ni morceau ni radio.</summary>
    Public Sub MusiqueJouer()
        If ConfierAuFilPrincipal(Sub() MusiqueJouer(), "MusiqueJouer") Then Exit Sub
        If RetenuePourUneTache("lecture") Then Exit Sub
        If CommandesMusique.PauseVoulue Then Exit Sub                        ' (pause demandee : ni la photo suivante ni une fin de tache ne la relancent)
        ' Source Deezer, joue dans Slide (MusiqueDeezer) : c'est lui qui joue, pas VLC.
        If MusiqueDeezer.Actif Then
            _enLecture = True
            Try
                If Lecteur.IsPlaying AndAlso Not MusiqueDeezer.EnLecture Then
                    ' Deezer n'est pas encore a l'ecoute : la radio ou le morceau d'avant continue le temps qu'il demarre.
                    _basculeDeezerDepuis = Environment.TickCount64
                    TimerBasculeDeezer.Start()
                Else
                    TimerSuivant.Stop()
                    If Lecteur.IsPlaying Then Lecteur.Pause()       ' (radio ou morceau d'avant le changement de source)
                End If
            Catch ex As Exception
            End Try
            MusiqueDeezer.Jouer()
            Exit Sub
        End If
        _enLecture = True
        DiagLog("Musique : demande de lecture (radio=" & _radio & ", " & _morceaux.Count & " morceaux)")
        TimerCarte.Start()
        Try
            If _radio Then
                ' (En cours de demarrage : ne pas la relancer, elle repartirait de zero.)
                If Lecteur.IsPlaying OrElse TimerRadio.Enabled Then Exit Sub
                MusiqueJouerRadio(_url)
                Exit Sub
            End If
            If _morceaux.Count = 0 Then DiagLog("Musique : rien a jouer, la liste est vide") : Exit Sub
            If Lecteur.GetCurrentMedia() Is Nothing Then
                MusiqueSuivant()
            ElseIf Not Lecteur.IsPlaying Then
                Dim rouvrir As Boolean = (_positionARendre >= 0)          ' (morceau lache pendant sa pause : voir MusiqueLibererEnPause)
                If rouvrir AndAlso NormalisationMusique.EnTraitement(_url) Then
                    TimerRepriseApresNormalisation.Start()                ' le fichier est en train d'etre ecrit : quelques secondes
                    Exit Sub
                End If
                ' Reprise apres une pause (fermeture des reglages...) : VLC rouvre sa sortie audio un instant APRES Play et repart a SON volume (100) ; le volume demande
                ' tout de suite etait ignore et la musique passait « a fond » une seconde (20/11/2026). On tient le silence jusqu'a ce que la sortie existe, puis on met le volume.
                Try
                    If rouvrir Then
                        PreparerLeVolumeAvantChangement(Lecteur, VolumePourVlc())
                        Lecteur.SetMedia(New Uri("file:///" & _url.Replace("\", "/")),
                                         ":start-time=" & (_positionARendre / 1000.0).ToString("0.###", Globalization.CultureInfo.InvariantCulture))
                        CouperLeSonAvantDemarrage(Lecteur)
                        DiagLog("Musique : reprise de " & IO.Path.GetFileName(_url) & " a " & (_positionARendre \ 1000) & " s (fichier rouvert apres la normalisation)")
                        _positionARendre = -1
                    End If
                    If Lecteur.Audio IsNot Nothing Then Lecteur.Audio.IsMute = True
                Catch ex As Exception
                    DiagLog("Musique (reprise) : " & ex.Message)
                End Try
                Lecteur.Play()
                AttendreLeDemarrage(If(rouvrir, 5000, 2000))
                VolumeApresDemarrage()
            End If
            TimerSuivant.Start()
        Catch ex As Exception
            DiagLog("Musique : " & ex.Message)
        End Try
    End Sub

    ' ------------------------------------------------------------------------------------------
    ' Normalisation et morceau en pause (29/11/2026, « bloque a 99 % ») : VLC garde ouvert le fichier d'un morceau en pause ; la normalisation, qui
    ' attendait sa fin, ne finissait jamais tant que les reglages (qui mettent la musique en pause) restaient ouverts.
    ' ------------------------------------------------------------------------------------------

    Private _positionARendre As Long = -1          ' ms ; -1 : aucun morceau lache pendant sa pause

    Private WithEvents TimerRepriseApresNormalisation As New Timer With {.Interval = 500}

    Private Sub TimerRepriseApresNormalisation_Tick(sender As Object, e As EventArgs) Handles TimerRepriseApresNormalisation.Tick
        If _enLecture AndAlso NormalisationMusique.EnTraitement(_url) Then Exit Sub
        TimerRepriseApresNormalisation.Stop()
        If _enLecture Then MusiqueJouer()
    End Sub

    ''' <summary>La normalisation n'attend plus que <paramref name="chemin"/>, mais ce morceau est EN PAUSE (reglages ouverts, telecommande, Deezer qui joue) :
    ''' le lecteur le lache et retient sa place ; MusiqueJouer le rouvrira au meme endroit. Vrai si le fichier vient d'etre lache. Fil de l'interface.</summary>
    Friend Function MusiqueLibererEnPause(chemin As String) As Boolean
        Try
            If _radio OrElse _positionARendre >= 0 OrElse Not String.Equals(_url, chemin, StringComparison.OrdinalIgnoreCase) Then Return False
            If _enLecture AndAlso Not MusiqueDeezer.Actif Then Return False          ' il joue (ou va jouer) : on attend sa fin
            If Lecteur.IsPlaying OrElse Lecteur.GetCurrentMedia() Is Nothing Then Return False
            If Lecteur.State <> Vlc.DotNet.Core.Interops.Signatures.MediaStates.Paused Then Return False
            Dim position As Long = Math.Max(0L, Lecteur.Time)
            TimerSuivant.Stop()
            Lecteur.Stop()
            _positionARendre = position
            DiagLog("Musique : " & IO.Path.GetFileName(chemin) & " en pause a " & (position \ 1000) & " s, fichier lache pour la normalisation")
            Return True
        Catch ex As Exception
            DiagLog("Musique (liberation pour la normalisation) : " & ex.Message)
            Return False
        End Try
    End Function

    ''' <summary>Une tache de la minuterie est en cours de lancement et a coupe le son (voir
    ''' CouperLeSonPourLaTache, Module2) : la musique ne repart pas avant que le lecteur de la
    ''' tache ait son volume. Elle est redemandee ensuite comme d'habitude (photo suivante, fin
    ''' de la tache).</summary>
    Private Function RetenuePourUneTache(quoi As String) As Boolean
        If Not SonRetenuPourUneTache() Then Return False
        DiagLog("Musique : " & quoi & " retenue (tache de la minuterie en cours de lancement)")
        Return True
    End Function

    Public Sub MusiquePause()
        ' Lecteur sur Form3 : appele depuis le thread d'un PIP, on le confie a l'interface.
        If ConfierAuFilPrincipal(Sub() MusiquePause(), "MusiquePause") Then Exit Sub
        MusiqueDeezer.Pause()                   ' (sans effet si le Deezer integre n'est pas ouvert)
        _enLecture = False
        CarteDeezer.Retirer()                   ' la pochette quitte l'image tout de suite
        Try
            TimerSuivant.Stop()
            If Lecteur.IsPlaying Then Lecteur.Pause()
        Catch ex As Exception
            DiagLog("Musique (pause) : " & ex.Message)
        End Try
    End Sub

    Public Sub MusiqueArreter()
        If ConfierAuFilPrincipal(Sub() MusiqueArreter(), "MusiqueArreter") Then Exit Sub
        MusiqueDeezer.Pause()
        _enLecture = False
        _positionARendre = -1
        CarteDeezer.Retirer()
        Try
            TimerSuivant.Stop()
            TimerRadio.Stop()
            Lecteur.Stop()
        Catch ex As Exception
            DiagLog("Musique (arret) : " & ex.Message)
        End Try
    End Sub

    ''' <summary>Morceau suivant : apres un « precedent », les morceaux deja entendus d'abord ; sinon le suivant de l'ordre tire au hasard, et on reboucle a la fin de la liste.</summary>
    Public Sub MusiqueSuivant()
        If ConfierAuFilPrincipal(Sub() MusiqueSuivant(), "MusiqueSuivant") Then Exit Sub
        If RetenuePourUneTache("morceau suivant") Then Exit Sub
        If CommandesMusique.PauseVoulue Then Exit Sub
        ' Deezer : la musique REPREND ou elle en etait (appele a la fin de chaque tache : passer au
        ' morceau suivant a chaque fois userait les sauts limites d'un compte gratuit). Le morceau
        ' suivant se demande par la commande "Deezer.Next" ou la tache "Deezer Next Song".
        If MusiqueDeezer.Actif Then
            MusiqueJouer()
            Exit Sub
        End If
        If _morceaux.Count = 0 Then Exit Sub
        If _rang >= 0 AndAlso _rang < _entendus.Count - 1 Then
            _rang += 1
        Else
            If _ordre.Count <> _morceaux.Count Then MusiqueMelanger()
            _position += 1
            If _position >= _ordre.Count Then MusiqueMelanger() : _position = 0     ' boucle, nouvel ordre
            Dim choisi As String = _morceaux(_ordre(_position))
            If _aReprendre <> "" Then
                If _morceaux.Contains(_aReprendre) Then
                    choisi = _aReprendre
                    DiagLog("Musique : reprise depuis le debut du morceau coupe par la relance (" & IO.Path.GetFileName(choisi) & ")")
                End If
                _aReprendre = ""
            End If
            _entendus.Add(choisi)
            If _entendus.Count > EntendusGardes Then _entendus.RemoveAt(0)
            _rang = _entendus.Count - 1
        End If
        JouerLeFichier(_entendus(_rang))
    End Sub

    Private Sub JouerLeFichier(fichier As String)
        _radio = False
        _url = fichier
        _positionARendre = -1
        _enLecture = True
        TimerCarte.Start()
        Try
            PreparerLeVolumeAvantChangement(Lecteur, VolumePourVlc())
            Lecteur.SetMedia(New Uri("file:///" & fichier.Replace("\", "/")))
            CouperLeSonAvantDemarrage(Lecteur)
            Lecteur.Play()
            AttendreLeDemarrage()
            ' Morceau qui ne demarre pas (fichier injoignable, pas de sortie son) : apres 3 echecs de suite, on laisse passer 2 minutes avant
            ' de reessayer - chaque essai fige l'interface 5 s (22/10/2026, autre PC : le diaporama avancait toutes les 5 s au lieu de 5 s/photo).
            If Lecteur.IsPlaying Then
                _echecsDeSuite = 0
            Else
                _echecsDeSuite += 1
                DiagLog("Musique : ne demarre pas : " & fichier & " | existe=" & IO.File.Exists(fichier) & " | uri=" & Lecteur.GetCurrentMedia()?.Mrl & " | etat=" & Lecteur.State.ToString())
                If _echecsDeSuite >= 3 Then
                    _echecsDeSuite = 0
                    _pasAvant = Environment.TickCount64 + 120000
                    DiagLog("Musique : 3 morceaux de suite ne demarrent pas -> nouvel essai dans 2 minutes")
                End If
            End If
            VolumeApresDemarrage()
            TimerSuivant.Start()
            DiagLog("Musique : lecture de " & IO.Path.GetFileName(fichier) & " (joue=" & Lecteur.IsPlaying &
                    ", etat=" & Lecteur.State.ToString() & ")")
        Catch ex As Exception
            DiagLog("Musique (" & fichier & ") : " & ex.Message)
        End Try
    End Sub

    ''' <summary>Le morceau entendu juste avant (commande « Musique.Precedent » de la telecommande, 04/11/2026), meme s'il vient d'une autre source
    ''' (voir HistoriqueMusique, 26/11/2026). Rien d'entendu avant : Deezer revient dans sa file d'attente, sinon la musique continue.</summary>
    Public Sub MusiquePrecedent()
        If ConfierAuFilPrincipal(Sub() MusiquePrecedent(), "MusiquePrecedent") Then Exit Sub
        If RetenuePourUneTache("morceau precedent") Then Exit Sub
        CommandesMusique.LeverLaPause()
        Dim source As String = AlternanceMusique.SourceEnCours()
        Dim enCours As String = If(MusiqueDeezer.Actif, MusiqueDeezer.MorceauEnCours(), If(_radio, "", _url))
        Dim avant As (Source As String, Cle As String) = HistoriqueMusique.Reculer(source, enCours)
        Select Case avant.Source
            Case "mp3"
                DiagLog("Musique : morceau precedent (" & IO.Path.GetFileName(avant.Cle) & ")")
                ' « Suivant » remontera ensuite les memes morceaux.
                Dim rang As Integer = _entendus.LastIndexOf(avant.Cle)
                If rang >= 0 Then _rang = rang
                ' Le bon morceau d'abord : le retour sur la source MP3 le trouve deja en lecture, au lieu de reprendre celui qui y etait en pause.
                JouerLeFichier(avant.Cle)
                If source <> "mp3" Then AlternanceMusique.RevenirA("mp3")
            Case "deezer"
                DiagLog("Musique : morceau precedent (Deezer, " & avant.Cle & ")")
                If source = "deezer" Then
                    MusiqueDeezer.Precedent()
                Else
                    AlternanceMusique.RevenirA("deezer")
                    MusiqueDeezer.RejouerLeMorceau(avant.Cle)
                End If
            Case Else
                If MusiqueDeezer.Actif Then
                    MusiqueDeezer.Precedent()
                Else
                    DiagLog("Musique : precedent sans effet (aucun morceau entendu avant celui-ci)")
                End If
        End Select
    End Sub

    ''' <summary>Passe au morceau suivant quand le precedent est fini (remplace le mode "boucle"
    ''' du lecteur Windows Media).</summary>
    Private Sub TimerSuivant_Tick(sender As Object, e As EventArgs) Handles TimerSuivant.Tick
        ' Trace de diagnostic toutes les 10 s : la musique joue-t-elle encore, et a quel volume ?
        _battements += 1
        If _battements Mod 20 = 0 Then
            Try
                DiagLog("Musique (etat) : joue=" & Lecteur.IsPlaying & " etat=" & Lecteur.State.ToString() &
                        " volume=" & Lecteur.Audio.Volume & " muet=" & Lecteur.Audio.IsMute &
                        " position=" & CInt(Lecteur.Time / 1000) & "s enLecture=" & _enLecture)
            Catch ex As Exception
                DiagLog("Musique (etat) : " & ex.Message)
            End Try
        End If

        If Not _enLecture OrElse _radio Then Exit Sub
        ' Pas de passage imbrique (22/10/2026, autre PC : un morceau qui ne demarre pas relancait ce minuteur PENDANT l'attente de
        ' son demarrage (DoEvents) : des dizaines d'appels empiles, et le diaporama restait fige sur la premiere photo).
        If _suivantEnCours OrElse Environment.TickCount64 < _pasAvant Then Exit Sub
        _suivantEnCours = True
        Try
            If Lecteur.GetCurrentMedia() IsNot Nothing AndAlso Not Lecteur.IsPlaying AndAlso
               Lecteur.State = Vlc.DotNet.Core.Interops.Signatures.MediaStates.Ended Then
                ' L'alternance des sources attendait la fin de ce morceau : la source suivante prend le relais.
                If AlternanceMusique.ChangerALaFinDuMorceau() Then Exit Sub
                MusiqueSuivant()
            End If
        Catch ex As Exception
        Finally
            _suivantEnCours = False
        End Try
    End Sub

    Private _suivantEnCours As Boolean
    Private _echecsDeSuite As Integer
    Private _pasAvant As Long

    ' ------------------------------------------------------------------------------------------
    ' Pochette et titre sur l'image de Slide, comme pour Deezer (CarteDeezer ; demande de Jacob,
    ' 08/10/2026 : "fais le meme PIP affichage album pour les autres types de musique").
    '   - fichier : titre, artiste et pochette de son etiquette (MP3), sinon ce que VLC en sait,
    '     sinon le nom du fichier ; pochette du dossier a defaut (voir PochetteFichier) ;
    '   - radio : le morceau annonce par la station ("Artiste - Titre"), sinon son nom.
    ' Deezer, lui, nourrit la carte de son cote (MusiqueDeezer).
    ' ------------------------------------------------------------------------------------------

    Private WithEvents TimerCarte As New Timer With {.Interval = 1000}
    Private _carteFichier As String = ""           ' fichier dont le titre et l'artiste sont deja connus
    Private _carteTitre As String = ""
    Private _carteArtiste As String = ""

    Private Sub TimerCarte_Tick(sender As Object, e As EventArgs) Handles TimerCarte.Tick
        RendreLeSonSiBloque()
        Try
            ' Deezer ne prend la carte que quand il JOUE vraiment : pendant son chargement (touche S, alternance) l'ancienne
            ' source continue de jouer et garde sa pochette (15/10/2026 : "avec S l'affichage de l'album ne marche plus").
            If MusiqueDeezer.Actif AndAlso MusiqueDeezer.EnLecture Then Exit Sub
            If Not (_enLecture AndAlso Lecteur.IsPlaying) Then
                CarteDeezer.SuivreMorceau(False, "", "", "", Nothing)
                Exit Sub
            End If
            If _radio Then
                Dim titre As String = "", artiste As String = "", annonce As String = "", nomDonne As String = ""
                Dim media As Vlc.DotNet.Core.VlcMedia = Lecteur.GetCurrentMedia()
                If media IsNot Nothing Then
                    annonce = If(media.NowPlaying, "")
                    nomDonne = If(media.Title, "")
                End If
                ' VLC ne donne pas les annonces d'une station en https : Slide les lit lui-meme (AnnonceRadio).
                If CarteDeezer.EstActive Then AnnonceRadio.SuivreLaStation(_url)
                If annonce.Trim() = "" Then annonce = AnnonceRadio.TitreAnnonce(_url)
                If AnnonceRadio.NomDeLaStation(_url) <> "" Then nomDonne = AnnonceRadio.NomDeLaStation(_url)
                DecrireLaRadio(annonce, nomDonne, _url, titre, artiste)
                CarteDeezer.DefinirProgression(-1)                      ' (une radio n'a pas de fin)
                ' Nom de la station : celui de la liste des radios de Jacob, sinon celui que la station annonce.
                Dim nomStation As String = NomDansLaListeDesRadios(_url)
                If nomStation = "" AndAlso nomDonne.Trim() <> "" AndAlso Not nomDonne.Contains("://") AndAlso Not _url.EndsWith(nomDonne.Trim(), StringComparison.OrdinalIgnoreCase) Then nomStation = nomDonne.Trim()
                ' Logo de la station (cherche en tache de fond) : il prend la place de la note de musique des qu'il est la.
                Dim urlRadio As String = _url
                Dim logo As Image = LogosRadio.Logo(urlRadio, nomStation)
                Dim aLogo As Boolean = logo IsNot Nothing
                If logo IsNot Nothing Then logo.Dispose()
                CarteDeezer.SuivreMorceau(True, "radio" & vbLf & _url & vbLf & titre & vbLf & artiste & vbLf & nomStation & vbLf & If(aLogo, "logo", "-"), titre, artiste,
                                          If(aLogo, Function() Threading.Tasks.Task.FromResult(LogosRadio.Logo(urlRadio, nomStation)), Nothing), "radio", nomStation)
            Else
                Dim fichier As String = _url
                ' Note comme entendu apres 3 s, qu'il vienne de demarrer ou qu'il REPRENNE apres une autre source (26/11/2026 : un MP3 repris
                ' par la touche S n'etait pas note, et « precedent » le sautait). Pas pendant le passage a une autre source.
                If Music_Mp3 AndAlso Lecteur.Time >= 3000 Then HistoriqueMusique.Entendu("mp3", fichier)
                If fichier <> _carteFichier Then
                    _carteFichier = fichier
                    MorceauDuFichier(fichier, _carteTitre, _carteArtiste)
                End If
                Try
                    Dim longueur As Long = Lecteur.Length
                    CarteDeezer.DefinirProgression(If(longueur > 5000, Lecteur.Time / CDbl(longueur), -1), Lecteur.Time / 1000.0, longueur / 1000.0)
                Catch ex As Exception
                    CarteDeezer.DefinirProgression(-1)
                End Try
                CarteDeezer.SuivreMorceau(True, "fichier" & vbLf & fichier, _carteTitre, _carteArtiste,
                                          Function() Threading.Tasks.Task.Run(Function() PochetteFichier.LirePochette(fichier)), "mp3")
            End If
        Catch ex As Exception
            ' la carte ne doit jamais gener la musique
        End Try
    End Sub

    ''' <summary>Nom que la liste des radios (Radio(i,0)/Radio(i,1)) donne a cette adresse, "" si elle n'y est pas.</summary>
    Private Function NomDansLaListeDesRadios(adresse As String) As String
        Try
            For i As Integer = 0 To UBound(Radio, 1)
                If Radio(i, 1) IsNot Nothing AndAlso Radio(i, 1).Trim() <> "" AndAlso Radio(i, 1).Trim().Equals(adresse.Trim(), StringComparison.OrdinalIgnoreCase) Then
                    Return If(Radio(i, 0), "").Trim()
                End If
            Next
        Catch ex As Exception
        End Try
        Return ""
    End Function

    ''' <summary>Titre et artiste d'un fichier : son etiquette, sinon ce que VLC en a lu, sinon son nom.</summary>
    Private Sub MorceauDuFichier(fichier As String, ByRef titre As String, ByRef artiste As String)
        titre = "" : artiste = ""
        Try
            If IO.Path.GetExtension(fichier).Equals(".mp3", StringComparison.OrdinalIgnoreCase) Then
                Dim etiquette As PochetteFichier.Etiquette = PochetteFichier.LireEtiquette(fichier)
                titre = etiquette.Titre : artiste = etiquette.Artiste
            End If
            If titre = "" Then
                Dim media As Vlc.DotNet.Core.VlcMedia = Lecteur.GetCurrentMedia()
                If media IsNot Nothing Then
                    Dim t As String = If(media.Title, "").Trim()
                    ' (Sans etiquette, VLC donne le nom du fichier pour titre : ce n'en est pas un.)
                    If t <> "" AndAlso Not t.Equals(IO.Path.GetFileName(fichier), StringComparison.OrdinalIgnoreCase) Then
                        titre = t
                        artiste = If(media.Artist, "").Trim()
                    End If
                End If
            End If
        Catch ex As Exception
        End Try
        If titre = "" Then PochetteFichier.DepuisLeNom(fichier, titre, artiste)
    End Sub

    ''' <summary>Titre et artiste a afficher pour la radio, d'apres ce que la station annonce
    ''' (<paramref name="annonce"/> : "Artiste - Titre") et le nom qu'elle se donne
    ''' (<paramref name="nomDonne"/>). Sans annonce : le nom de la station pour titre.</summary>
    Friend Sub DecrireLaRadio(annonce As String, nomDonne As String, adresse As String, ByRef titre As String, ByRef artiste As String)
        titre = "" : artiste = ""
        annonce = If(annonce, "").Trim()
        Dim station As String = If(nomDonne, "").Trim()
        ' (Sans nom donne par la station, VLC met l'adresse ou sa fin : ce n'est pas un nom.)
        If station = "" OrElse station.Contains("://") OrElse If(adresse, "").EndsWith(station, StringComparison.OrdinalIgnoreCase) Then station = "Radio"
        If annonce = "" Then
            titre = station
            artiste = If(station = "Radio", "", "Radio")
            Exit Sub
        End If
        Dim coupe As Integer = annonce.IndexOf(" - ", StringComparison.Ordinal)
        If coupe > 0 AndAlso coupe < annonce.Length - 3 Then
            artiste = annonce.Substring(0, coupe).Trim()
            titre = annonce.Substring(coupe + 3).Trim()
        Else
            titre = annonce
            artiste = station
        End If
    End Sub

    ' ------------------------------------------------------------------------------------------
    ' Radio
    ' ------------------------------------------------------------------------------------------

    Public Sub MusiqueJouerRadio(url As String)
        If ConfierAuFilPrincipal(Sub() MusiqueJouerRadio(url), "MusiqueJouerRadio") Then Exit Sub
        If url Is Nothing OrElse url.Trim() = "" Then Exit Sub
        If RetenuePourUneTache("radio") Then Exit Sub
        ' Cette station est deja en train de demarrer : on la laisse faire.
        If TimerRadio.Enabled AndAlso _radio AndAlso _url = url Then _enLecture = True : Exit Sub
        _radio = True
        _url = url
        _enLecture = True
        _octetsLus = -1
        TimerCarte.Start()
        Try
            PreparerLeVolumeAvantChangement(Lecteur, VolumePourVlc())
            Lecteur.SetMedia(New Uri(url), ":network-caching=3000")
            CouperLeSonAvantDemarrage(Lecteur)
            Lecteur.Play()
            _chronoRadio = Stopwatch.StartNew()
            TimerRadio.Start()
        Catch ex As Exception
            DiagLog("Radio (" & url & ") : " & ex.Message)
        End Try
    End Sub

    ' Demarrage de la radio suivi par un minuteur, sans bloquer l'interface.
    '
    ' Avant : on attendait ici, sur place, que la radio joue (5 s au plus), et elle ne joue jamais
    ' en moins de 5 s (liste .m3u a lire, connexion, puis 3 s de tampon) : journal du 09/10/2026,
    ' 24 demarrages sur 28 a 5,0 s pile. Pire, la demande suivante, ne la voyant pas encore jouer,
    ' la relancait de zero : 5 s de plus. Fermer l'apercu d'un film (Annuler) demandait la musique
    ' deux fois : la fenetre mettait 10 s a se fermer ; meme attente au lancement de Slide et a
    ' la touche N. Le volume est maintenant applique par ce minuteur, des que la radio joue.
    Private WithEvents TimerRadio As New Timer With {.Interval = 50}
    Private _chronoRadio As Stopwatch = Stopwatch.StartNew()
    Private Const DemarrageRadioMaxMs As Integer = 15000

    Private Sub TimerRadio_Tick(sender As Object, e As EventArgs) Handles TimerRadio.Tick
        Dim joue As Boolean = False
        Try
            joue = Lecteur.IsPlaying
        Catch ex As Exception
        End Try
        If Not joue AndAlso _chronoRadio.ElapsedMilliseconds < DemarrageRadioMaxMs Then Exit Sub
        TimerRadio.Stop()
        If Not _radio Then Exit Sub                             ' passee aux morceaux entre-temps
        Try
            If joue AndAlso Not _enLecture Then
                ' Pause demandee pendant le demarrage (video avec son, TV...) : elle est faite maintenant.
                Lecteur.Pause()
                DiagLog("Radio : demarree en " & _chronoRadio.ElapsedMilliseconds & " ms, mise en pause (demandee entre-temps)")
                Exit Sub
            End If
            DiagLog("Radio : " & If(joue, "demarree en ", "toujours pas demarree apres ") & _chronoRadio.ElapsedMilliseconds & " ms")
            VolumeApresDemarrage()
        Catch ex As Exception
            DiagLog("Radio (demarrage) : " & ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' Station suivante de la liste des radios (data\radio.txt, la liste de l'onglet Audio) : pour
    ''' la radio, c'est la "musique suivante" de la touche N (demande de Jacob, 08/10/2026 : "touche N,
    ''' musique suivante pour tout type de musique"). Apres la derniere, on revient a la premiere.
    ''' La station des reglages n'est pas changee : elle revient au prochain lancement de Slide.
    ''' Renvoie le nom de la station lancee, "" s'il n'y en a pas d'autre.
    ''' </summary>
    Public Function MusiqueRadioSuivante() As String
        Try
            Dim stations As New List(Of Integer)
            For i As Integer = 0 To Radio.GetUpperBound(0)
                If Not String.IsNullOrWhiteSpace(Radio(i, 1)) Then stations.Add(i)
            Next
            If stations.Count < 2 Then Return ""
            CommandesMusique.LeverLaPause()
            Dim actuelle As String = If(_radio AndAlso _url <> "", _url, RadioUrl).Trim()
            Dim rang As Integer = stations.FindIndex(Function(i) Radio(i, 1).Trim().Equals(actuelle, StringComparison.OrdinalIgnoreCase))
            Dim suivante As Integer = stations((rang + 1) Mod stations.Count)       ' (station inconnue de la liste : la premiere)
            RadioUrl = Radio(suivante, 1).Trim()            ' pour que la reprise de la musique garde cette station
            DiagLog("Radio : station suivante -> " & Radio(suivante, 0) & " (" & RadioUrl & ")")
            MusiqueJouerRadio(RadioUrl)
            Return If(Radio(suivante, 0), "").Trim()
        Catch ex As Exception
            DiagLog("Radio (station suivante) : " & ex.Message)
            Return ""
        End Try
    End Function

    ''' <summary>La radio <paramref name="url"/> est demandee ET en lecture (ou en train de demarrer : le tampon prend quelques secondes).
    ''' Sert au bouton Play / Pause du cadre Radio des reglages.</summary>
    Friend Function RadioDemandeeSur(url As String) As Boolean
        Return _radio AndAlso _enLecture AndAlso String.Equals(If(_url, ""), If(url, ""), StringComparison.OrdinalIgnoreCase)
    End Function

    ''' <summary>Ce que joue la musique en ce moment (fichier ou adresse de la radio).</summary>
    Public Function MusiqueUrlActuelle() As String
        Return _url
    End Function

    ''' <summary>Vrai si la radio ne recoit plus rien (equivalent de receivedPackets = 0 du lecteur
    ''' Windows Media) : l'appelant peut alors relancer la connexion.</summary>
    Public Function MusiqueRadioSansDonnees() As Boolean
        If Not _radio Then Return False
        Try
            Dim media = Lecteur.GetCurrentMedia()
            If media Is Nothing Then Return True
            Dim octets As Long = media.Statistics.ReadBytes
            Dim immobile As Boolean = (octets <= 0) OrElse (octets = _octetsLus)
            _octetsLus = octets
            Return immobile
        Catch ex As Exception
            Return True
        End Try
    End Function

    ' ------------------------------------------------------------------------------------------
    ' Volume
    ' ------------------------------------------------------------------------------------------

    ''' <summary>Retient le volume des MP3 et de la radio SANS toucher aux lecteurs : il sera pose au demarrage du morceau. Sert quand la source change (29/12/2026,
    ''' « la musique repart au volume 100 » : lance avec Deezer, ce lecteur gardait 100 et le jouait tel quel quand les MP3 prenaient le relais).</summary>
    Public Sub MusiqueMemoriserVolume(valeur As Integer)
        If ConfierAuFilPrincipal(Sub() MusiqueMemoriserVolume(valeur), "MusiqueMemoriserVolume") Then Exit Sub
        _volume = Math.Max(0, Math.Min(100, valeur))
    End Sub

    ''' <summary>Volume de la musique, 0 a 100 comme avant (reglage de Form4).</summary>
    Public Sub MusiqueDefinirVolume(valeur As Integer)
        If ConfierAuFilPrincipal(Sub() MusiqueDefinirVolume(valeur), "MusiqueDefinirVolume") Then Exit Sub
        _volume = Math.Max(0, Math.Min(100, valeur))
        ' Deezer dans Slide : le meme reglage, envoye au lecteur de Deezer (0 a 100 %).
        If MusiqueDeezer.Actif Then
            MusiqueDeezer.DefinirVolume(_volume)
            Exit Sub
        End If
        AppliquerVolume()
    End Sub

    ''' <summary>Le meme volume, converti pour VLC. VLC n'applique PAS le pourcentage tel quel :
    ''' il l'eleve au cube. Mesure au banc sur un morceau : volume 100 = 38,9 % de niveau sonore,
    ''' 53 = 5,9 %, et 15 = 0,11 %, c'est-a-dire inaudible. Le reglage du programme (15 chez
    ''' Jacob), qui convenait au lecteur Windows Media, donnait donc le silence.
    ''' On prend la racine cubique pour retrouver le niveau d'avant : 15 devient 53.</summary>
    Private Function VolumePourVlc() As Integer
        If _volume <= 0 Then Return 0
        ' Correction du lissage (NiveauSonore), en decibels, sur l'amplitude.
        Dim amplitude As Double = _volume / 100.0 * Math.Pow(10, _correctionDb / 20)
        Dim v As Integer = CInt(Math.Round(100.0 * Math.Pow(amplitude, 1.0 / 3.0)))
        ' Au-dela de 100, VLC amplifie : permis seulement pour REMONTER un morceau enregistre trop
        ' faiblement (sinon, avec un volume deja haut, le lissage ne pourrait que baisser).
        ' 150 = +10,6 dB, le plafond du lissage.
        Return Math.Max(1, Math.Min(If(_correctionDb > 0, 150, 100), v))
    End Function

    ' ------------------------------------------------------------------------------------------
    ' Lissage du son (voir NiveauSonore) : correction propre au morceau en cours.
    ' ------------------------------------------------------------------------------------------

    Private _correctionDb As Double = 0

    ''' <summary>Corrige le volume du morceau en cours de <paramref name="db"/> decibels, en plus du
    ''' reglage de Form4. Applique tout de suite, sans attente (appele 20 fois par seconde pendant
    ''' une rampe).</summary>
    Public Sub MusiqueDefinirCorrection(db As Double)
        _correctionDb = db
        Try
            If Lecteur.Audio IsNot Nothing AndAlso Lecteur.IsPlaying AndAlso _volume > 0 Then Lecteur.Audio.Volume = VolumePourVlc()
        Catch ex As Exception
        End Try
    End Sub

    ''' <summary>Volume reglé dans Form4 (0 a 100, echelle lineaire), sans la correction.</summary>
    Public Function MusiqueVolumeDeBase() As Integer
        Return _volume
    End Function

    ''' <summary>Adresse du morceau (ou de la radio) qui joue, "" si rien ne joue.</summary>
    Public Function MusiqueMrlEnCours() As String
        Try
            If Not Lecteur.IsPlaying OrElse _volume <= 0 Then Return ""
            Dim media As Vlc.DotNet.Core.VlcMedia = Lecteur.GetCurrentMedia()
            Return If(media Is Nothing, "", If(media.Mrl, ""))
        Catch ex As Exception
            Return ""
        End Try
    End Function

    ''' <summary>VLC demarre la lecture de facon differee : on lui laisse le temps, comme le fait
    ''' deja l'affichage des videos. Sans cette attente, le volume etait applique alors que rien ne
    ''' jouait encore, et il ne prenait pas.</summary>
    Private Sub AttendreLeDemarrage(Optional attenteMaxMs As Integer = 5000)
        Dim chrono As Stopwatch = Stopwatch.StartNew()
        Do
            Try
                If Lecteur.IsPlaying Then Exit Do
            Catch ex As Exception
            End Try
            Application.DoEvents()
            Threading.Thread.Sleep(20)
        Loop While chrono.ElapsedMilliseconds < attenteMaxMs
    End Sub

    ''' <summary>Comme pour les videos : VLC n'ouvre sa sortie audio qu'un instant apres Play et
    ''' repart a SON volume. On tient donc le silence jusqu'a ce qu'elle existe, puis on met le
    ''' volume de la musique. On n'appelle PAS SetVolume ici : cette fonction-la coupe les autres
    ''' lecteurs et met la musique en pause.</summary>
    Private Sub VolumeApresDemarrage()
        _reglageEnCours += 1
        Try
            ReglerLeVolumeDeDepart()
        Finally
            _reglageEnCours -= 1
        End Try
    End Sub

    ' ------------------------------------------------------------------------------------------
    ' Son reste coupe (03/12/2026, « la musique est restee muette quelque temps sur mp3 ») : au demarrage VLC n'a pas pris le volume demande
    ' dans le delai, le lecteur est donc reste en sourdine - et rien ne reessayait : tout le morceau a defile en silence (3 min 40).
    ' Appele chaque seconde : apres 3 s de sourdine non voulue, on redonne le volume, et le son revient des que VLC l'a pris.
    ' ------------------------------------------------------------------------------------------

    Private _reglageEnCours As Integer
    Private _secondesMuet As Integer

    Private Sub RendreLeSonSiBloque()
        Try
            If _reglageEnCours > 0 OrElse Not _enLecture OrElse _volume <= 0 OrElse TimerRadio.Enabled OrElse
               (MusiqueDeezer.Actif AndAlso MusiqueDeezer.EnLecture) OrElse SonRetenuPourUneTache() OrElse
               Not Lecteur.IsPlaying OrElse Lecteur.Audio Is Nothing OrElse Not Lecteur.Audio.IsMute Then
                _secondesMuet = 0
                Exit Sub
            End If
            _secondesMuet += 1
            If _secondesMuet < 3 Then Exit Sub
            Dim voulu As Integer = VolumePourVlc()
            Lecteur.Audio.Volume = voulu
            Dim lu As Integer = Lecteur.Audio.Volume
            ' Jamais de son tant que le volume n'est pas le bon : au plus 3 points au-dessus (inaudible).
            If lu >= 0 AndAlso lu <= voulu + 3 Then
                Lecteur.Audio.IsMute = False
                DiagLog("Musique : son reste coupe, retabli apres " & _secondesMuet & " s (volume " & lu & ", voulu " & voulu & ")")
                _secondesMuet = 0
            ElseIf _secondesMuet Mod 10 = 0 Then
                DiagLog("Musique : son toujours coupe apres " & _secondesMuet & " s (volume lu " & lu & ", voulu " & voulu & ")")
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub ReglerLeVolumeDeDepart()
        ' VLC met encore un instant a ouvrir sa sortie audio APRES le debut de la lecture : le
        ' volume demande trop tot est simplement ignore (mesure au banc : accepte au bout de
        ' ~110 ms). On insiste donc jusqu'a ce qu'il nous renvoie bien la valeur demandee.
        Dim chrono As Stopwatch = Stopwatch.StartNew()
        Dim accepte As Boolean = False
        Do
            Try
                If Lecteur.Audio IsNot Nothing Then
                    Lecteur.Audio.IsMute = True
                    Lecteur.Audio.Volume = VolumePourVlc()
                    If Lecteur.Audio.Volume = VolumePourVlc() Then accepte = True : Exit Do
                End If
            Catch ex As Exception
            End Try
            Application.DoEvents()
            Threading.Thread.Sleep(20)
        Loop While chrono.ElapsedMilliseconds < 3000

        AppliquerVolume()       ' retablit le son (ou le coupe si le volume vaut 0)
        Try
            DiagLog("Musique : volume " & _volume & " (VLC " & VolumePourVlc() & ") accepte=" & accepte & " apres " & chrono.ElapsedMilliseconds &
                    " ms (lu " & Lecteur.Audio.Volume & ", muet=" & Lecteur.Audio.IsMute & ")")
        Catch ex As Exception
            DiagLog("Musique : pas de sortie audio (" & ex.Message & ")")
        End Try
    End Sub

    ''' <summary>Met le volume voulu et retablit le son (ou le coupe si le volume vaut 0). VLC
    ''' n'accepte pas toujours du premier coup : on verifie et on insiste jusqu'a une seconde.</summary>
    Private Sub AppliquerVolume()
        Dim muetVoulu As Boolean = (_volume = 0)
        Dim chrono As Stopwatch = Stopwatch.StartNew()
        Dim derniereErreur As String = ""
        Do
            Try
                If Lecteur.Audio IsNot Nothing Then
                    Lecteur.Audio.Volume = VolumePourVlc()
                    ' 21/11/2026 (Jacob : « surtout ne pas lancer le son tant que le volume n'est pas au bon numero ») : le son n'est rendu que lorsque VLC
                    ' a CONFIRME le bon volume ; sinon on reste en sourdine et on reessaie.
                    Lecteur.Audio.IsMute = If(Lecteur.Audio.Volume = VolumePourVlc(), muetVoulu, True)
                    If Lecteur.Audio.IsMute = muetVoulu AndAlso Lecteur.Audio.Volume = VolumePourVlc() Then Exit Do
                End If
            Catch ex As Exception
                derniereErreur = ex.Message
            End Try
            Application.DoEvents()
            Threading.Thread.Sleep(20)
        Loop While chrono.ElapsedMilliseconds < 1000

        If derniereErreur <> "" Then DiagLog("Musique (volume) : " & derniereErreur)
    End Sub

    ''' <summary>Fichier de musique ouvert par le lecteur ("" pour la radio ou a l'arret). Lisible
    ''' depuis un autre thread (la normalisation du volume en tache de fond).</summary>
    Public Function MusiqueFichierEnCours() As String
        If _radio OrElse Not _enLecture OrElse _positionARendre >= 0 Then Return ""
        Return If(_url, "")
    End Function

    ''' <summary>Vrai si la musique joue vraiment en ce moment.</summary>
    ''' <summary>VLC joue VRAIMENT (sans tenir compte de la source choisie) : sert au garde-fou "une seule source a la fois".</summary>
    Friend Function VlcJoue() As Boolean
        Try
            Return _enLecture AndAlso Lecteur.IsPlaying
        Catch ex As Exception
            Return False
        End Try
    End Function

    ''' <summary>Met VLC en pause parce que Deezer joue (mp3 et Deezer ne doivent jamais jouer ensemble).</summary>
    Friend Sub PauserCarDeezerJoue()
        If ConfierAuFilPrincipal(Sub() PauserCarDeezerJoue(), "MusiqueVLC") Then Exit Sub
        Try
            TimerSuivant.Stop()
            If Lecteur.IsPlaying Then Lecteur.Pause()
        Catch ex As Exception
        End Try
    End Sub

    Public Function MusiqueEnCours() As Boolean
        If MusiqueDeezer.Actif Then Return MusiqueDeezer.EnLecture
        Try
            Return Lecteur.IsPlaying
        Catch ex As Exception
            Return False
        End Try
    End Function

End Module




