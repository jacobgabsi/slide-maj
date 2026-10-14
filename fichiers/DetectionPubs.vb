Option Strict On
Option Explicit On

Imports System.Diagnostics
Imports System.Globalization
Imports System.Text.RegularExpressions

''' <summary>Une coupure de publicite : de Debut a Fin (secondes depuis le debut du film). Sauter = False : trouvee mais « à vérifier » (ou decochee par l'utilisateur).</summary>
Friend Class CoupurePub
    Public Debut As Double
    Public Fin As Double
    Public Sauter As Boolean
    Public Remarque As String = ""

    Public Function Libelle() As String
        Dim duree As Integer = CInt(Fin - Debut)
        Return Heure(Debut) & " → " & Heure(Fin) & "   " & (duree \ 60) & " min " & (duree Mod 60).ToString("00") & If(Remarque <> "", "   à vérifier", "")
    End Function

    Public Shared Function Heure(secondes As Double) As String
        Return TimeSpan.FromSeconds(Math.Floor(Math.Max(0, secondes))).ToString("hh\:mm\:ss", CultureInfo.InvariantCulture)
    End Function
End Class

''' <summary>
''' « Enlever les pubs automatiquement » (case de l'apercu d'un film, 01/12/2026) : les coupures publicitaires d'un enregistrement TV sont CHERCHEES puis SAUTEES
''' a la lecture ; le fichier du film n'est JAMAIS modifie. Valable pour toute chaine :
''' 1) la pub est une suite de spots separes par de tres courts blancs du son, espaces de 10, 15, 20 ou 30 secondes ;
''' 2) le logo de la chaine disparait pendant la pub : il est trouve tout seul, dans les quatre coins de l'image (contours qui restent en place) ;
''' 3) on saute 10 s apres la disparition du logo et on s'arrete 15 s avant son retour : mieux vaut voir un peu de pub que perdre de l'emission ;
'''    puis on AFFINE : les images qui reviennent a plusieurs coupures (ecran « publicite » de la chaine, parrainages) ne sont pas de l'emission, elles
'''    repoussent le debut vers la disparition du logo et la fin vers son retour (jamais au-dela de ces deux reperes) ;
''' Un long passage sans logo (3 min 20 a 10 min) avec quelques blancs mais sans serie reguliere compte aussi (bandes-annonces entre deux emissions, 04/12/2026) ;
''' 4) controle : une coupure de plus de 10 minutes est suspecte ; ses passages de plus de 80 s sans aucun blanc (une emission sans logo, un tirage du loto...)
'''    sont marques « à vérifier » et ne sont pas sautes. Exception : en TETE de coupure, jusqu'a 3 minutes, c'est la fin de l'emission (generique
'''    qui defile, bandes-annonces), comptee comme de la pub (demande du 02/12/2026).
''' EN DIRECT (02/12/2026) : si le .ts est encore en cours d'enregistrement quand la recherche commence, elle le SUIT (ffmpeg -follow) et la liste
''' se remplit au fil de l'emission ; on peut regarder avec du retard (30 minutes) et les pubs sont sautees. Se placer par le TEMPS, la longueur vue par VLC etant perimee.
''' La liste trouvee est gardee a cote du film (« nom.pubs.txt », modifiable) ; essais faits sur TF1, TMC et W9.
''' </summary>
Friend Module DetectionPubs

    Private ReadOnly _verrou As New Object
    Private ReadOnly _unSeulALaFois As New Threading.SemaphoreSlim(1, 1)
    Private ReadOnly _connues As New Dictionary(Of String, List(Of CoupurePub))(StringComparer.OrdinalIgnoreCase)
    Private ReadOnly _enCours As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)          ' pourcentage (-1 : en attente)
    Private ReadOnly _echecs As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
    Private ReadOnly _choix As New Dictionary(Of String, List(Of CoupurePub))(StringComparer.OrdinalIgnoreCase)      ' cases changees PENDANT la recherche

    ' L'arret de chaque recherche (« Effacer » pendant l'analyse, 03/12/2026). Une recherche arretee n'ecrit plus rien : une nouvelle peut demarrer tout de suite.
    Private ReadOnly _arrets As New Dictionary(Of String, Threading.CancellationTokenSource)(StringComparer.OrdinalIgnoreCase)
    Private ReadOnly _direct As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)          ' films suivis pendant leur enregistrement
    Private ReadOnly _jusqua As New Dictionary(Of String, Double)(StringComparer.OrdinalIgnoreCase)   ' en direct : seconde du film analysee

    ''' <summary>Ce .ts grandit-il en ce moment (enregistrement en cours) ? Prend 1,5 seconde.</summary>
    Friend Function EstEnCoursDEnregistrement(video As String) As Boolean
        Try
            If Not Possible(video) OrElse Not video.EndsWith(".ts", StringComparison.OrdinalIgnoreCase) Then Return False
            Dim avant As Long = TailleActuelle(video)
            Threading.Thread.Sleep(1500)
            Dim oui As Boolean = TailleActuelle(video) > avant
            If oui Then
                SyncLock _verrou
                    _direct.Add(video)
                End SyncLock
            End If
            Return oui
        Catch ex As Exception
            Return False
        End Try
    End Function

    ''' <summary>En direct : la seconde du film deja analysee (0 si rien).</summary>
    Friend Function AnalyseJusqua(video As String) As Double
        SyncLock _verrou
            Dim s As Double = 0
            _jusqua.TryGetValue(video, s)
            Return s
        End SyncLock
    End Function

    ''' <summary>Ce film a ete vu en cours d'enregistrement : il faut s'y placer par le temps, et sa duree n'est pas encore connue.</summary>
    Friend Function EnDirect(video As String) As Boolean
        SyncLock _verrou
            Return _direct.Contains(video)
        End SyncLock
    End Function

    ' Taille lue en ouvrant le fichier : celle du repertoire n'est pas tenue a jour pendant qu'un programme ecrit
    Private Function TailleActuelle(video As String) As Long
        Using f As New IO.FileStream(video, IO.FileMode.Open, IO.FileAccess.Read, IO.FileShare.ReadWrite Or IO.FileShare.Delete)
            Return f.Length
        End Using
    End Function

    ''' <summary>La recherche de ce film est en cours (ou attend son tour). La liste connue est alors provisoire : elle se remplit au fil de la recherche.</summary>
    Friend Function EnRecherche(video As String) As Boolean
        SyncLock _verrou
            Return _enCours.ContainsKey(video)
        End SyncLock
    End Function

    ''' <summary>Avancement (0 a 100) de la recherche de ce film ; -1 si elle attend son tour ou ne tourne pas.</summary>
    Friend Function PourcentageRecherche(video As String) As Integer
        SyncLock _verrou
            Dim p As Integer
            Return If(_enCours.TryGetValue(video, p), p, -1)
        End SyncLock
    End Function

    ''' <summary>Seulement pour un film sur un disque (ou un partage reseau), pas pour une adresse Internet.</summary>
    Friend Function Possible(video As String) As Boolean
        If String.IsNullOrWhiteSpace(video) OrElse video.Contains("://") Then Return False
        Return IO.File.Exists(video)
    End Function

    ' Film sans liste : quand le disque a ete regarde (il ne l'est pas a nouveau avant 10 secondes).
    Private ReadOnly _sansListe As New Dictionary(Of String, Date)(StringComparer.OrdinalIgnoreCase)

    ''' <summary>Les coupures connues de ce film (en memoire ou dans son fichier .pubs.txt), ou Nothing s'il n'a pas encore ete examine.</summary>
    Friend Function Coupures(video As String) As List(Of CoupurePub)
        If String.IsNullOrEmpty(video) Then Return Nothing
        ' La memoire d'abord : cette fonction est appelee sans arret pendant la lecture et l'apercu, et regarder le disque a chaque fois
        ' bloquait tout quand le film est sur un reseau lent (03/12/2026).
        Dim liste As List(Of CoupurePub) = Nothing
        SyncLock _verrou
            If _connues.TryGetValue(video, liste) Then Return liste
            If _enCours.ContainsKey(video) Then Return Nothing
            Dim vu As Date
            If _sansListe.TryGetValue(video, vu) AndAlso (Date.UtcNow - vu).TotalSeconds < 10 Then Return Nothing
        End SyncLock
        If Not Possible(video) Then Return Nothing
        SyncLock _verrou
            If _connues.TryGetValue(video, liste) Then Return liste
            If _enCours.ContainsKey(video) Then Return Nothing
            liste = Lire(video)
            If liste IsNot Nothing Then
                _connues(video) = liste
                _sansListe.Remove(video)
            Else
                _sansListe(video) = Date.UtcNow
            End If
            Return liste
        End SyncLock
    End Function

    ''' <summary>Arrete la recherche en cours de ce film sans toucher a sa liste deja gardee (case « Preparer les coupures avant » de l'apercu).</summary>
    Friend Sub Arreter(video As String)
        Dim arret As Threading.CancellationTokenSource = Nothing
        SyncLock _verrou
            If Not _arrets.TryGetValue(video, arret) Then Return
            _arrets.Remove(video)
            arret.Cancel()          ' (sous le verrou : la recherche ne peut pas ecrire sa liste entre-temps)
            _enCours.Remove(video)
            _jusqua.Remove(video)
            _connues.Remove(video)
            _choix.Remove(video)
            _provisoires.Remove(video)
        End SyncLock
        DiagLog("Pubs : recherche arretee, elle sera faite avant l'heure de la ligne (" & video & ")")
    End Sub

    ''' <summary>Marque (pas un texte affiche) : l'ecran montre alors « REC » + logo sans pub (FormPourcentagePubs).</summary>
    Friend Const TexteEnDirect As String = "Pubs en direct"

    ''' <summary>Pour le petit pourcentage en haut a gauche de Slide : la recherche en train de tourner, "" s'il n'y en a pas.</summary>
    Friend Function TextePourLEcran(ByRef pourcent As Integer) As String
        pourcent = -1
        Dim recherches As List(Of KeyValuePair(Of String, Integer))
        Dim suivis As HashSet(Of String)
        Dim vide As Boolean
        SyncLock _verrou
            vide = (_enCours.Count = 0)
            recherches = _enCours.ToList()
            suivis = New HashSet(Of String)(_direct, StringComparer.OrdinalIgnoreCase)
        End SyncLock
        If vide Then Return If(EnregistrementTV.EnregistrementAvecPubsCoupees(), TexteEnDirect, "")          ' (aucune recherche en cours, mais un enregistrement tourne : REC reste affiche)
        ' (hors du verrou : EnregistrementTV a le sien) Un film que Slide est en train d'enregistrer compte tout de suite comme « en direct », sans attendre qu'on voie son fichier grandir.
        For Each paire As KeyValuePair(Of String, Integer) In recherches
            If Not suivis.Contains(paire.Key) AndAlso EnregistrementTV.EstEnregistreEnCeMoment(paire.Key) Then suivis.Add(paire.Key)
        Next
        For Each paire As KeyValuePair(Of String, Integer) In recherches
            If paire.Value >= 0 AndAlso Not suivis.Contains(paire.Key) Then
                pourcent = paire.Value
                Return "Pubs " & paire.Value & " %"
            End If
        Next
        If recherches.Any(Function(r) suivis.Contains(r.Key)) Then Return TexteEnDirect
        pourcent = 0
        Return "Pubs 0 %"
    End Function

    ''' <summary>Texte montre dans l'apercu : avancement de la recherche, resultat ou raison de l'echec.</summary>
    Friend Function Etat(video As String) As String
        SyncLock _verrou
            Dim p As Integer
            If _enCours.TryGetValue(video, p) Then
                If p < 0 Then Return "Recherche en attente…"
                Dim trouvees As List(Of CoupurePub) = Nothing
                If _direct.Contains(video) Then
                    Dim ou As Double = 0
                    _jusqua.TryGetValue(video, ou)
                    Return "En direct : " & CoupurePub.Heure(ou) & If(_connues.TryGetValue(video, trouvees), " (" & trouvees.Count & " trouvée(s))", If(ou < 900, " (liste dès 15 min)", ""))
                End If
                Return "Recherche des pubs : " & p & " %" & If(_connues.TryGetValue(video, trouvees), " (" & trouvees.Count & " trouvée(s))", "")
            End If
            Dim message As String = Nothing
            If _echecs.TryGetValue(video, message) Then Return message
        End SyncLock
        Dim liste As List(Of CoupurePub) = Coupures(video)
        If liste Is Nothing Then Return ""
        If liste.Count = 0 Then Return "Aucune coupure trouvée."
        Dim total As Double = liste.Where(Function(c) c.Sauter).Sum(Function(c) c.Fin - c.Debut)
        Dim nb As Integer = liste.Where(Function(c) c.Sauter).Count()
        Return nb & " coupure(s) sautée(s) : " & CInt(Math.Floor(total / 60)) & " min"
    End Function

    ' Recherches lancees par l'apercu d'une ligne « Replay » (03/12/2026) : l'enregistrement montre n'est pas celui qui sera joue. Rien n'est ecrit a cote
    ' du film, et la fermeture de l'apercu les arrete (Oublier). Si une lecture demande le meme film entre-temps, la recherche redevient ordinaire.
    Private ReadOnly _provisoires As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

    ''' <summary>Cherche les coupures en tache de fond, si ce n'est pas deja fait ou en cours. <paramref name="aNouveau"/> : meme si une liste existe deja.
    ''' <paramref name="garder"/> = False : le temps d'un apercu seulement (voir Oublier).</summary>
    Friend Sub Chercher(video As String, Optional aNouveau As Boolean = False, Optional garder As Boolean = True)
        If Not Possible(video) Then Exit Sub
        If garder Then
            SyncLock _verrou
                _provisoires.Remove(video)
            End SyncLock
        End If
        ' (une liste en memoire d'un film suivi en direct, sans fichier a sa taille actuelle, n'est pas complete : on reprend)
        If Not aNouveau AndAlso Coupures(video) IsNot Nothing AndAlso Not (EnDirect(video) AndAlso Lire(video) Is Nothing AndAlso EstEnCoursDEnregistrement(video)) Then Exit Sub
        SyncLock _verrou
            If _enCours.ContainsKey(video) Then Exit Sub
            If Not aNouveau AndAlso _echecs.ContainsKey(video) Then Exit Sub
            _echecs.Remove(video)
            _connues.Remove(video)
            _choix.Remove(video)
            _enCours(video) = -1
            If Not garder Then _provisoires.Add(video)
            _arrets(video) = New Threading.CancellationTokenSource()
        End SyncLock
        Dim arret As Threading.CancellationTokenSource = _arrets(video)
        Task.Factory.StartNew(Sub() Travailler(video, arret.Token), TaskCreationOptions.LongRunning)
    End Sub

    ''' <summary>Fin d'un apercu « Replay » : la recherche qu'il avait lancee est arretee et son resultat oublie. Aucun fichier n'est touche ;
    ''' une liste ou une recherche venues d'ailleurs restent.</summary>
    Friend Sub Oublier(video As String)
        SyncLock _verrou
            If Not _provisoires.Remove(video) Then Exit Sub
            Dim arret As Threading.CancellationTokenSource = Nothing
            If _arrets.TryGetValue(video, arret) Then
                _arrets.Remove(video)
                arret.Cancel()          ' (sous le verrou : la recherche ne peut pas ecrire sa liste entre-temps)
                DiagLog("Pubs : recherche arretee a la fermeture de l'apercu Replay (" & video & ")")
            End If
            _enCours.Remove(video)
            _jusqua.Remove(video)
            _connues.Remove(video)
            _choix.Remove(video)
            _echecs.Remove(video)
        End SyncLock
    End Sub

    ''' <summary>Supprime la liste de ce film (en memoire et ses fichiers .pubs.txt), en arretant d'abord la recherche si elle tourne.</summary>
    Friend Function Effacer(video As String) As Boolean
        If Not Possible(video) Then Return False
        Dim arret As Threading.CancellationTokenSource = Nothing
        SyncLock _verrou
            If _arrets.TryGetValue(video, arret) Then
                _arrets.Remove(video)
                _enCours.Remove(video)
                _jusqua.Remove(video)
            End If
        End SyncLock
        If arret IsNot Nothing Then
            arret.Cancel()                  ' (hors du verrou : ffmpeg est arrete tout de suite)
            DiagLog("Pubs : recherche arretee par « Effacer » (" & video & ")")
        End If
        SyncLock _verrou
            Try
                For Each fichier As String In {FichierACote(video), FichierDeSecours(video)}
                    If IO.File.Exists(fichier) Then IO.File.Delete(fichier)
                Next
            Catch ex As Exception
                DiagLog("Pubs : liste non effacee (" & video & ") : " & ex.Message)
                Return False
            End Try
            _connues.Remove(video)
            _choix.Remove(video)
            _echecs.Remove(video)
        End SyncLock
        Return True
    End Function

    ''' <summary>L'utilisateur a coche ou decoche une coupure : la liste est enregistree avec son choix.</summary>
    Friend Sub Enregistrer(video As String, liste As List(Of CoupurePub))
        SyncLock _verrou
            _connues(video) = liste
            If _enCours.ContainsKey(video) Then
                ' Recherche en cours : le choix est retenu et sera reporte sur la liste complete ; rien n'est encore ecrit
                _choix(video) = liste.Where(Function(c) c.Sauter = (c.Remarque <> "")).Select(Function(c) New CoupurePub With {.Debut = c.Debut, .Fin = c.Fin, .Sauter = c.Sauter}).ToList()          ' (seulement ce qui differe du choix automatique)
                Return
            End If
        End SyncLock
        Ecrire(video, liste)
    End Sub

    ' Les cases changees par l'utilisateur pendant la recherche (a appeler sous le verrou)
    Private Sub ReporterLesChoix(video As String, liste As List(Of CoupurePub))
        Dim choisies As List(Of CoupurePub) = Nothing
        If Not _choix.TryGetValue(video, choisies) Then Return
        For Each c As CoupurePub In liste
            For Each v As CoupurePub In choisies
                If Math.Min(c.Fin, v.Fin) - Math.Max(c.Debut, v.Debut) > (c.Fin - c.Debut) / 2 Then c.Sauter = v.Sauter
            Next
        Next
    End Sub

    ' Liste provisoire, pendant la recherche : montree tout de suite dans l'apercu (et deja sautee a la lecture)
    Private Sub Publier(video As String, liste As List(Of CoupurePub), arret As Threading.CancellationToken)
        SyncLock _verrou
            If arret.IsCancellationRequested OrElse Not _enCours.ContainsKey(video) OrElse liste.Count = 0 Then Return
            ReporterLesChoix(video, liste)
            Dim avant As List(Of CoupurePub) = Nothing
            If _connues.TryGetValue(video, avant) AndAlso
               String.Join("|", avant.Select(Function(c) c.Libelle() & c.Sauter)) = String.Join("|", liste.Select(Function(c) c.Libelle() & c.Sauter)) Then Return
            _connues(video) = liste
        End SyncLock
    End Sub

    Private Sub Travailler(video As String, arret As Threading.CancellationToken)
        Dim sonTour As Boolean = False
        ' Un enregistrement en cours est suivi pendant des heures : il ne fait pas attendre les autres films
        Dim direct As Boolean = EstEnCoursDEnregistrement(video)
        If Not direct Then
            SyncLock _verrou
                _direct.Remove(video)
            End SyncLock
        End If
        Try
            If Not direct Then
                _unSeulALaFois.Wait(arret)
                sonTour = True
            End If
            Threading.Thread.CurrentThread.Priority = Threading.ThreadPriority.BelowNormal
            Avancement(video, 0, arret)
            Dim ffmpeg As String = MesureSonVideos.InstallerFfmpeg(Sub(pc) Avancement(video, 0, arret), Function() arret.IsCancellationRequested)
            arret.ThrowIfCancellationRequested()
            If ffmpeg = "" Then Throw New InvalidOperationException("ffmpeg n'a pas pu être installé (Internet ?)")
            Dim chrono As Stopwatch = Stopwatch.StartNew()
            Dim liste As List(Of CoupurePub) = Analyser(ffmpeg, video, arret)
            If Not direct Then AvancePubs.Noter(video, chrono.Elapsed.TotalSeconds)          ' (pour le calcul automatique de l'avance)
            SyncLock _verrou
                arret.ThrowIfCancellationRequested()
                ReporterLesChoix(video, liste)
                _choix.Remove(video)
                _connues(video) = liste
                If Not _provisoires.Contains(video) Then Ecrire(video, liste)
            End SyncLock
            DiagLog("Pubs : " & video & " : " & liste.Count & " coupure(s) en " & CInt(chrono.Elapsed.TotalSeconds) & " s : " &
                    String.Join(" ; ", liste.Select(Function(c) c.Libelle() & If(c.Sauter, "", " (non sautee)"))))
        Catch ex As Exception
            If Not arret.IsCancellationRequested Then          ' (arretee : ce n'est pas un echec)
                DiagLog("Pubs : recherche impossible (" & video & ") : " & ex.Message)
                SyncLock _verrou
                    _echecs(video) = "Recherche impossible : " & ex.Message
                End SyncLock
            End If
        Finally
            SyncLock _verrou
                If Not arret.IsCancellationRequested Then          ' (arretee : Effacer a deja fait le menage, et une autre recherche a pu commencer)
                    _enCours.Remove(video)
                    _arrets.Remove(video)
                End If
            End SyncLock
            If sonTour Then _unSeulALaFois.Release()
        End Try
    End Sub

    Private Sub Avancement(video As String, pourcentage As Integer, arret As Threading.CancellationToken)
        SyncLock _verrou
            If Not arret.IsCancellationRequested Then _enCours(video) = pourcentage
        End SyncLock
    End Sub

    ' ------------------------------------------------------------------------------------------
    ' Le fichier garde a cote du film
    ' ------------------------------------------------------------------------------------------

    Private Function FichierACote(video As String) As String
        Return IO.Path.ChangeExtension(video, ".pubs.txt")
    End Function

    ' Dossier du film protege en ecriture (partage en lecture seule, disque verrouille) : la liste est gardee sur ce PC.
    Private Function FichierDeSecours(video As String) As String
        Return IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Slide", "Pubs",
                               IO.Path.GetFileNameWithoutExtension(video) & "_" & New IO.FileInfo(video).Length.ToString(CultureInfo.InvariantCulture) & ".pubs.txt")
    End Function

    Private Function Lire(video As String) As List(Of CoupurePub)
        Try
            Dim taille As Long = New IO.FileInfo(video).Length
            For Each fichier As String In {FichierACote(video), FichierDeSecours(video)}
                If Not IO.File.Exists(fichier) Then Continue For
                Dim liste As New List(Of CoupurePub)
                Dim memeFilm As Boolean = False
                For Each ligne As String In IO.File.ReadAllLines(fichier, Text.Encoding.UTF8)
                    If ligne.StartsWith("# Taille=", StringComparison.Ordinal) Then memeFilm = ligne.Substring(9).Trim() = taille.ToString(CultureInfo.InvariantCulture)
                    Dim mots As String() = ligne.Split({" "c, ControlChars.Tab}, StringSplitOptions.RemoveEmptyEntries)
                    If mots.Length < 3 OrElse (mots(0) <> "oui" AndAlso mots(0) <> "non") Then Continue For
                    Dim d As TimeSpan, f As TimeSpan
                    If Not TimeSpan.TryParse(mots(1), CultureInfo.InvariantCulture, d) OrElse Not TimeSpan.TryParse(mots(2), CultureInfo.InvariantCulture, f) OrElse f <= d Then Continue For
                    liste.Add(New CoupurePub With {.Debut = d.TotalSeconds, .Fin = f.TotalSeconds, .Sauter = mots(0) = "oui",
                                                   .Remarque = If(ligne.Contains("a verifier"), "a verifier", "")})
                Next
                If memeFilm Then Return liste          ' (film remplace par un autre du meme nom : on cherche a nouveau)
            Next
        Catch ex As Exception
            DiagLog("Pubs : liste illisible (" & video & ") : " & ex.Message)
        End Try
        Return Nothing
    End Function

    Private Sub Ecrire(video As String, liste As List(Of CoupurePub))
        Try
            Dim lignes As New List(Of String) From {
                "# Coupures de publicite trouvees par Slide. Le film n'est pas modifie.",
                "# oui = coupure sautee a la lecture, non = montree ; puis debut et fin (heures:minutes:secondes depuis le debut du film).",
                "# Taille=" & New IO.FileInfo(video).Length.ToString(CultureInfo.InvariantCulture)}
            For Each c As CoupurePub In liste
                lignes.Add(If(c.Sauter, "oui", "non") & "  " & TimeSpan.FromSeconds(c.Debut).ToString("hh\:mm\:ss\.f", CultureInfo.InvariantCulture) & "  " &
                           TimeSpan.FromSeconds(c.Fin).ToString("hh\:mm\:ss\.f", CultureInfo.InvariantCulture) & If(c.Remarque <> "", "  # a verifier : " & c.Remarque, ""))
            Next
            Try
                IO.File.WriteAllLines(FichierACote(video), lignes, New Text.UTF8Encoding(False))
            Catch ex As Exception
                IO.Directory.CreateDirectory(IO.Path.GetDirectoryName(FichierDeSecours(video)))
                IO.File.WriteAllLines(FichierDeSecours(video), lignes, New Text.UTF8Encoding(False))
            End Try
        Catch ex As Exception
            DiagLog("Pubs : liste non enregistree (" & video & ") : " & ex.Message)
        End Try
    End Sub

    ' ------------------------------------------------------------------------------------------
    ' La recherche
    ' ------------------------------------------------------------------------------------------

    Private Const L As Integer = 240              ' un coin de l'image ramenee a 960 x 540
    Private Const H As Integer = 110
    Private Const LT As Integer = L * 4           ' les quatre coins mis cote a cote
    Private Const N As Integer = LT * H
    Private Const SeuilContour As Integer = 10

    Private Structure Blanc
        Public Milieu As Double
        Public Duree As Double
    End Structure

    Private Structure PointFixe
        Public Point As Integer
        Public Bit As Integer
    End Structure

    ''' <summary>Examine le film (quelques minutes pour plusieurs heures d'enregistrement). Seules les images cles sont decodees.</summary>
    Private Function Analyser(ffmpeg As String, video As String, arret As Threading.CancellationToken) As List(Of CoupurePub)
        ' Fichiers de travail laisses par une recherche interrompue (Slide ferme pendant qu'elle tournait) : plusieurs centaines de Mo chacun.
        Try
            For Each ancien As String In IO.Directory.GetFiles(IO.Path.GetTempPath(), "slide_pubs_*.bin")
                Try
                    IO.File.Delete(ancien)          ' (celui d'une recherche en cours est ouvert : il reste)
                Catch ex As Exception
                End Try
            Next
        Catch ex As Exception
        End Try
        Dim travail As String = IO.Path.Combine(IO.Path.GetTempPath(), "slide_pubs_" & Guid.NewGuid().ToString("N") & ".bin")
        Dim travailReperes As String = IO.Path.Combine(IO.Path.GetTempPath(), "slide_pubs_r_" & Guid.NewGuid().ToString("N") & ".bin")
        Try
            Dim temps As New List(Of Double)
            Dim silences As New List(Of Blanc)
            Dim compte(N * 4 - 1) As Integer
            Dim nbImages As Integer = 0
            Dim dureeAnnoncee As Double = 0
            Dim derniereErreur As String = ""
            Dim paquet(N \ 2 - 1) As Byte
            Dim memoire As New MemoireAffinage

            Dim p As New ProcessStartInfo(ffmpeg) With {.RedirectStandardOutput = True, .RedirectStandardError = True, .UseShellExecute = False, .CreateNoWindow = True}
            Dim direct As Boolean = EnDirect(video)
            For Each a As String In {"-hide_banner", "-nostats", "-skip_frame", "nokey", "-i", video, "-filter_complex",
                    "[0:v:0]split=2[x][r0];[r0]fps=2:start_time=0,scale=32:18,format=rgb24[r];[x]scale=960:540,format=gray,split=4[a][b][c][d];[a]crop=240:110:0:0[a1];[b]crop=240:110:720:0[b1];[c]crop=240:110:0:430[c1];[d]crop=240:110:720:430[d1];[a1][b1][c1][d1]hstack=4,showinfo[v];[0:a:0]silencedetect=noise=-55dB:d=0.12[s]",
                    "-map", "[v]", "-fps_mode", "passthrough", "-f", "rawvideo", "pipe:1", "-map", "[s]", "-f", "null", "-", "-map", "[r]", "-f", "rawvideo", "-y", travailReperes}
                p.ArgumentList.Add(a)
            Next
            ' En direct : a la fin du fichier, ffmpeg attend la suite ; il s'arrete apres 90 s sans rien de nouveau (enregistrement termine)
            If direct Then
                Dim rang As Integer = p.ArgumentList.IndexOf("-i")
                For Each a As String In {"-follow", "1", "-rw_timeout", "90000000"}
                    p.ArgumentList.Insert(rang, a) : rang += 1
                Next
            End If
            Dim reTemps As New Regex("showinfo.*pts_time:\s*(-?[0-9.]+)")
            Dim reSilence As New Regex("silence_end: ([0-9.]+) \| silence_duration: ([0-9.]+)")
            Dim reDuree As New Regex("^\s*Duration: (\d+):(\d\d):(\d\d)")

            Using proc As New Process() With {.StartInfo = p}
                AddHandler proc.ErrorDataReceived,
                    Sub(s As Object, e As DataReceivedEventArgs)
                        If e.Data Is Nothing Then Return
                        Dim m As Match = reTemps.Match(e.Data)
                        If m.Success Then
                            SyncLock temps
                                temps.Add(Double.Parse(m.Groups(1).Value, CultureInfo.InvariantCulture))
                            End SyncLock
                            Return
                        End If
                        m = reSilence.Match(e.Data)
                        If m.Success Then
                            Dim fin As Double = Double.Parse(m.Groups(1).Value, CultureInfo.InvariantCulture)
                            Dim d As Double = Double.Parse(m.Groups(2).Value, CultureInfo.InvariantCulture)
                            SyncLock temps
                                silences.Add(New Blanc With {.Milieu = fin - d / 2, .Duree = d})
                            End SyncLock
                            Return
                        End If
                        m = reDuree.Match(e.Data)
                        If m.Success Then
                            dureeAnnoncee = Integer.Parse(m.Groups(1).Value) * 3600 + Integer.Parse(m.Groups(2).Value) * 60 + Integer.Parse(m.Groups(3).Value)
                        ElseIf e.Data.Contains("Error") OrElse e.Data.Contains("matches no streams") Then
                            derniereErreur = e.Data.Trim()
                        End If
                    End Sub
                proc.Start()
                Try
                    proc.PriorityClass = ProcessPriorityClass.BelowNormal          ' (la lecture d'un film passe avant la recherche)
                Catch ex As Exception
                End Try
                proc.BeginErrorReadLine()
                ' « Effacer » : ffmpeg est arrete aussitot (en direct, il peut attendre la suite du fichier)
                Dim surArret As Threading.CancellationTokenRegistration = arret.Register(
                    Sub()
                        Try
                            proc.Kill()
                        Catch ex As Exception
                        End Try
                    End Sub)
                ' Securite en direct : si ffmpeg attend encore alors que le fichier n'a plus grandi depuis 3 minutes, on l'arrete
                Dim derniereTaille As Long = 0
                Dim sansCroitre As Stopwatch = Stopwatch.StartNew()
                Dim garde As Threading.Timer = Nothing
                If direct Then garde = New Threading.Timer(
                    Sub(etat As Object)
                        Try
                            Dim taille As Long = TailleActuelle(video)
                            If taille > derniereTaille Then
                                derniereTaille = taille : sansCroitre.Restart()
                            ElseIf sansCroitre.Elapsed.TotalSeconds > 180 AndAlso Not proc.HasExited Then
                                proc.Kill()
                            End If
                        Catch ex As Exception
                        End Try
                    End Sub, Nothing, 0, 10000)
                Try
                    ' Pour chaque image : le sens du contour de chaque point (horizontal puis vertical, + ou -), garde dans un fichier de travail
                    Dim image(N - 1) As Byte
                    Dim flux As IO.Stream = proc.StandardOutput.BaseStream
                    Dim prochainBilan As Double = 900          ' premiere liste provisoire apres 15 minutes de film, puis toutes les 10 a 15 minutes (en direct : chaque minute)
                    Dim depuisLeBilan As New Stopwatch
                    Using sortie As New IO.FileStream(travail, IO.FileMode.Create, IO.FileAccess.Write, IO.FileShare.Read, 1 << 20)
                        Do
                            If arret.IsCancellationRequested OrElse flux.ReadAtLeast(image, image.Length, False) < image.Length Then Exit Do
                            Array.Clear(paquet, 0, paquet.Length)
                            For y As Integer = 0 To H - 2
                                Dim debutLigne As Integer = y * LT
                                For coin As Integer = 0 To 3
                                    For i As Integer = debutLigne + coin * L To debutLigne + coin * L + L - 2
                                        Dim dx As Integer = CInt(image(i + 1)) - image(i)
                                        Dim dy As Integer = CInt(image(i + LT)) - image(i)
                                        Dim bits As Integer = 0
                                        If dx > SeuilContour Then
                                            bits = 1 : compte(i * 4) += 1
                                        ElseIf dx < -SeuilContour Then
                                            bits = 2 : compte(i * 4 + 1) += 1
                                        End If
                                        If dy > SeuilContour Then
                                            bits = bits Or 4 : compte(i * 4 + 2) += 1
                                        ElseIf dy < -SeuilContour Then
                                            bits = bits Or 8 : compte(i * 4 + 3) += 1
                                        End If
                                        If bits <> 0 Then paquet(i >> 1) = CByte(paquet(i >> 1) Or (bits << ((i And 1) * 4)))
                                    Next
                                Next
                            Next
                            sortie.Write(paquet, 0, paquet.Length)
                            nbImages += 1
                            If nbImages Mod If(direct, 10, 50) = 0 AndAlso (direct OrElse dureeAnnoncee > 0) Then          ' (en direct, ffmpeg n'annonce aucune duree)
                                Dim ou As Double = 0
                                SyncLock temps
                                    If temps.Count > 0 Then ou = temps(temps.Count - 1)
                                End SyncLock
                                Avancement(video, If(direct, 0, CInt(Math.Min(99, Math.Max(0, ou * 100 / dureeAnnoncee)))), arret)
                                If direct Then
                                    SyncLock _verrou
                                        _jusqua(video) = ou
                                    End SyncLock
                                End If
                                If ou >= prochainBilan AndAlso If(direct, Not depuisLeBilan.IsRunning OrElse depuisLeBilan.Elapsed.TotalSeconds >= 45, ou < dureeAnnoncee - 120) Then
                                    prochainBilan = ou + If(direct, 60, If(ou < 3600, 600, 900))
                                    depuisLeBilan.Restart()
                                    Try
                                        sortie.Flush()
                                        Dim deja As List(Of Double)
                                        Dim blancs As List(Of Blanc)
                                        SyncLock temps
                                            deja = temps.Take(Math.Min(nbImages, temps.Count)).ToList()
                                            blancs = silences.OrderBy(Function(s) s.Milieu).ToList()
                                        End SyncLock
                                        Publier(video, Bilan(ffmpeg, video, travail, travailReperes, deja, blancs, compte, memoire, arret), arret)
                                    Catch ex As Exception
                                        DiagLog("Pubs : liste provisoire impossible (" & video & ") : " & ex.Message)
                                    End Try
                                End If
                            End If
                        Loop
                    End Using
                    proc.WaitForExit()
                Finally
                    surArret.Dispose()
                    If garde IsNot Nothing Then garde.Dispose()
                    Try
                        If Not proc.HasExited Then proc.Kill()
                    Catch ex As Exception
                    End Try
                End Try
            End Using

            arret.ThrowIfCancellationRequested()
            Dim nb As Integer = Math.Min(nbImages, temps.Count)
            If nb < 60 Then Throw New InvalidOperationException(If(derniereErreur.Contains("matches no streams"), "ce film n'a pas de son", "film illisible ou trop court"))
            silences = silences.OrderBy(Function(s) s.Milieu).ToList()
            Dim bords As New List(Of Bord)
            Dim infos As New InfosLogo
            Dim liste As List(Of CoupurePub) = Decouper(travail, temps, nb, silences, compte, bords, infos)
            Try
                Affiner(ffmpeg, video, liste, bords, memoire)
            Catch ex As Exception
                DiagLog("Pubs : bornes non affinees (" & video & ") : " & ex.Message)
            End Try
            ReperesPubs.Completer(video, travailReperes, liste, infos, Blancs(silences), True, arret)
            arret.ThrowIfCancellationRequested()
            Return liste
        Finally
            Try
                IO.File.Delete(travail)
                IO.File.Delete(travailReperes)
            Catch ex As Exception
            End Try
        End Try
    End Function

    ' La liste provisoire sur la partie deja lue : seules les coupures terminees depuis au moins 2 min 30 sont montrees
    Private Function Bilan(ffmpeg As String, video As String, travail As String, travailReperes As String, temps As List(Of Double), silences As List(Of Blanc), compte As Integer(), memoire As MemoireAffinage, arret As Threading.CancellationToken) As List(Of CoupurePub)
        Dim nb As Integer = temps.Count
        If nb < 60 Then Return New List(Of CoupurePub)
        Dim limite As Double = temps(nb - 1) - 150
        Dim bords As New List(Of Bord)
        Dim infos As New InfosLogo
        Dim liste As List(Of CoupurePub) = Decouper(travail, temps, nb, silences, compte, bords, infos).Where(Function(c) c.Fin < limite AndAlso c.Remarque <> "aucun logo trouve").ToList()
        Try
            Affiner(ffmpeg, video, liste, bords.Where(Function(b) b.Repere < limite).ToList(), memoire)
        Catch ex As Exception
            DiagLog("Pubs : bornes provisoires non affinees (" & video & ") : " & ex.Message)
        End Try
        ReperesPubs.Completer(video, travailReperes, liste, infos, Blancs(silences), False, arret)
        Return liste
    End Function

    Private Const MargeLogoBas As Double = 3          ' secondes avant le retour du logo de l'emission (en bas)
    Private Const MargeApresLeLogo As Double = 3          ' secondes gardees apres la derniere apparition du logo avant de couper

    Private Function Decouper(travail As String, temps As List(Of Double), nb As Integer, silences As List(Of Blanc), compte As Integer(), bords As List(Of Bord), infos As InfosLogo) As List(Of CoupurePub)
        Dim duree As Double = temps(nb - 1)
        Dim series As List(Of Tuple(Of Double, Double)) = Series1(silences)
        Dim resultat As New List(Of CoupurePub)

        ' Le logo : dans chaque coin, les points dont le contour garde le meme sens sur une grande partie de l'enregistrement
        Dim candidats As New List(Of Tuple(Of Integer, List(Of PointFixe)))
        For coin As Integer = 0 To 3
            Dim fixes As New List(Of Tuple(Of Integer, Integer, Integer, Integer))          ' point, bit, x, y
            For y As Integer = 3 To H - 4
                For x As Integer = coin * L + 3 To (coin + 1) * L - 4
                    For b As Integer = 0 To 3
                        If compte((y * LT + x) * 4 + b) >= 0.35 * nb Then fixes.Add(Tuple.Create(y * LT + x, b, x, y))
                    Next
                Next
            Next
            ' Les bords d'une bande noire (presque toute une ligne ou une colonne) ne sont pas un logo
            Dim lignes As New HashSet(Of Integer)(fixes.GroupBy(Function(f) f.Item4 * 4 + f.Item2).Where(Function(grp) grp.Count() > L * 0.5).Select(Function(grp) grp.Key))
            Dim colonnes As New HashSet(Of Integer)(fixes.GroupBy(Function(f) f.Item3 * 4 + f.Item2).Where(Function(grp) grp.Count() > H * 0.6).Select(Function(grp) grp.Key))
            Dim masque As List(Of PointFixe) = fixes.Where(Function(f) Not lignes.Contains(f.Item4 * 4 + f.Item2) AndAlso Not colonnes.Contains(f.Item3 * 4 + f.Item2)).
                                                     Select(Function(f) New PointFixe With {.Point = f.Item1, .Bit = f.Item2}).ToList()
            If masque.Count >= 30 Then candidats.Add(Tuple.Create(coin, masque))
        Next
        Dim retenus As List(Of Tuple(Of Integer, List(Of PointFixe))) = candidats.Where(Function(c) c.Item1 < 2).ToList()          ' les logos sont en haut ; sinon ceux du bas
        If retenus.Count = 0 Then retenus = candidats

        If retenus.Count = 0 Then
            ' Aucun logo : les blancs seuls, coupures montrees « à vérifier » (non sautees)
            For Each s In series
                resultat.Add(New CoupurePub With {.Debut = s.Item1, .Fin = s.Item2, .Sauter = False, .Remarque = "aucun logo trouve"})
            Next
            Return resultat
        End If

        infos.EnHaut = retenus.Any(Function(c) c.Item1 < 2)
        Dim notes As New List(Of Double())
        For Each r In retenus
            notes.Add(New Double(nb - 1) {})
        Next
        Dim paquet(N \ 2 - 1) As Byte
        Using entree As New IO.FileStream(travail, IO.FileMode.Open, IO.FileAccess.Read, IO.FileShare.ReadWrite, 1 << 20)
            For k As Integer = 0 To nb - 1
                entree.ReadExactly(paquet, 0, paquet.Length)
                For r As Integer = 0 To retenus.Count - 1
                    Dim presents As Integer = 0
                    For Each pf As PointFixe In retenus(r).Item2
                        If ((paquet(pf.Point >> 1) >> ((pf.Point And 1) * 4 + pf.Bit)) And 1) <> 0 Then presents += 1
                    Next
                    notes(r)(k) = presents / retenus(r).Item2.Count
                Next
            Next
        End Using
        Dim brut(nb - 1) As Boolean          ' logo vu
        Dim franc(nb - 1) As Boolean         ' logo vu sans aucun doute
        For r As Integer = 0 To retenus.Count - 1
            Dim seuil As Double = Otsu(notes(r))
            For k As Integer = 0 To nb - 1
                If notes(r)(k) >= seuil Then brut(k) = True
                If notes(r)(k) >= 0.75 Then franc(k) = True
            Next
        Next

        ' Un logo du BAS (celui de l'emission) aide a voir la REPRISE quand le logo de la chaine, pale, disparait sur une image claire : Â« Le meilleur
        ' patissier Â» sur M6, 1 min 30 d'emission sautee (31/12/2026). Il ne sert qu'a finir une coupure plus tot, jamais a l'allonger.
        Dim reprise(nb - 1) As Boolean          ' logo du bas vu sans aucun doute
        Dim bas As List(Of Tuple(Of Integer, List(Of PointFixe))) = candidats.Where(Function(c) c.Item1 >= 2 AndAlso Not retenus.Contains(c)).ToList()
        If bas.Count > 0 Then
            Dim notesBas = bas.Select(Function(c) New Double(nb - 1) {}).ToList()
            Using entree As New IO.FileStream(travail, IO.FileMode.Open, IO.FileAccess.Read, IO.FileShare.ReadWrite, 1 << 20)
                For k As Integer = 0 To nb - 1
                    entree.ReadExactly(paquet, 0, paquet.Length)
                    For r As Integer = 0 To bas.Count - 1
                        Dim presents As Integer = 0
                        For Each pf As PointFixe In bas(r).Item2
                            If ((paquet(pf.Point >> 1) >> ((pf.Point And 1) * 4 + pf.Bit)) And 1) <> 0 Then presents += 1
                        Next
                        notesBas(r)(k) = presents / bas(r).Item2.Count
                        If notesBas(r)(k) >= 0.75 Then reprise(k) = True
                    Next
                Next
            End Using
        End If

        ' Le logo du bas sert aussi a ne pas couper : visible presque tout le temps (90 % ou plus), ce serait un bandeau permanent, qui ne dit rien
        Dim basUtile As Boolean = reprise.Count(Function(x) x) < nb * 0.9

        ' Lissage : majorite sur 5 s de part et d'autre
        Dim present(nb - 1) As Boolean
        Dim g As Integer = 0, dr As Integer = 0
        For k As Integer = 0 To nb - 1
            While temps(g) < temps(k) - 5 : g += 1 : End While
            While dr < nb - 1 AndAlso temps(dr + 1) <= temps(k) + 5 : dr += 1 : End While
            Dim oui As Integer = 0
            For j As Integer = g To dr
                If brut(j) Then oui += 1
            Next
            present(k) = oui * 2 > dr - g + 1
        Next
        infos.Temps = temps.Take(nb).ToList()
        infos.Present = present
        ' Plages sans logo ; une reapparition de moins de 20 s ne les coupe pas
        Dim plages As New List(Of Tuple(Of Double, Double))
        Dim q As Integer = 0
        While q < nb
            If present(q) Then q += 1 : Continue While
            Dim j As Integer = q
            While j + 1 < nb AndAlso Not present(j + 1) : j += 1 : End While
            Dim d As Double = temps(q), f As Double = temps(Math.Min(j + 1, nb - 1))
            If plages.Count > 0 AndAlso d - plages(plages.Count - 1).Item2 < 20 Then
                plages(plages.Count - 1) = Tuple.Create(plages(plages.Count - 1).Item1, f)
            Else
                plages.Add(Tuple.Create(d, f))
            End If
            q = j + 1
        End While

        For Each plage In plages
            Dim d As Double = plage.Item1, f As Double = plage.Item2
            If f - d < 60 Then Continue For
            ' Sans logo : il faut aussi les blancs reguliers d'une pub... ou bien un long passage (bandes-annonces et parrainages entre deux emissions,
            ' 04/12/2026 : 5 minutes non trouvees dans 50' inside, trop peu de blancs pour une serie) : 3 min 20 a 10 min sans logo avec au moins 3 blancs.
            Dim enSerie As Boolean = series.Any(Function(s) Math.Min(s.Item2, f) - Math.Max(s.Item1, d) > 30)
            Dim entreEmissions As Boolean = f - d >= 200 AndAlso f - d <= 600 AndAlso silences.Where(Function(x) x.Duree <= 2 AndAlso x.Milieu > d AndAlso x.Milieu < f).Count() >= 3
            If Not enSerie AndAlso Not entreEmissions Then Continue For
            ' Bornes prudentes : on saute a partir de 3 s APRES le dernier passage du logo, et on s'arrete 15 s AVANT son retour franc.
            ' (3 s depuis le 10/12/2026, 10 s avant : Quotidien sur TMC, le generique « Publicite » et le debut de la 1re pub, sans logo, restaient — jusqu'a 8 s.)
            Dim a As Double = d, z As Double = f
            Dim dernier As Integer = -1
            Dim k As Integer = 0
            While k < nb AndAlso temps(k) <= Math.Min(d + 60, f - 60)
                If temps(k) >= d - 30 AndAlso brut(k) AndAlso Compter(brut, temps, nb, k, temps(k) - 8, temps(k)) >= 3 Then dernier = k
                k += 1
            End While
            If dernier >= 0 Then a = If(d <= 2, 0, temps(dernier) + MargeApresLeLogo)
            ' Le logo de l'emission (en bas) encore la sans interruption apres la derniere apparition du logo de chaine : l'emission continue
            ' (plateau tres clair, generique). « Le 12.45 » sur M6, 13 s de journal sautees (31/12/2026). Il ne sert qu'a commencer la coupure plus tard.
            Dim repereDebut As Double = If(dernier >= 0, temps(dernier), 0)
            If basUtile AndAlso dernier >= 0 AndAlso d > 2 Then
                For k = dernier + 1 To nb - 1
                    If temps(k) > repereDebut + 5 OrElse temps(k) > temps(dernier) + 60 Then Exit For
                    If reprise(k) Then repereDebut = temps(k)
                Next
                a = Math.Max(a, repereDebut + MargeApresLeLogo)
            End If
            Dim retourBas As Double = -1
            If f < duree - 3 Then
                For k = 0 To nb - 1
                    If temps(k) >= Math.Max(a + 60, d + 60) AndAlso temps(k) <= f + 5 AndAlso franc(k) AndAlso Compter(franc, temps, nb, k, temps(k), temps(k) + 8) >= 3 Then
                        z = temps(k)
                        Exit For
                    End If
                Next
                z -= 15
                ' le logo de l'emission (en bas) revient avec le programme : une marge courte suffit
                For k = 0 To nb - 1
                    If temps(k) >= Math.Max(a + 60, d + 60) AndAlso temps(k) <= f + 5 AndAlso reprise(k) AndAlso Compter(reprise, temps, nb, k, temps(k), temps(k) + 8) >= 3 Then
                        If temps(k) - MargeLogoBas < z Then z = temps(k) - MargeLogoBas : retourBas = temps(k)
                        Exit For
                    End If
                Next
            End If
            ' Le logo de l'emission (en bas) la la moitie du temps ou plus : ce n'est pas de la pub, c'est le logo de la chaine, pale, qu'on ne voit plus
            ' (reportage sur une tempete, images de mer tres claires : 1 min 14 du journal de M6 sautees en direct, 31/12/2026).
            If basUtile AndAlso z - a >= 60 Then
                Dim vues As Integer = 0, images As Integer = 0
                For k = 0 To nb - 1
                    If temps(k) < a OrElse temps(k) > z Then Continue For
                    images += 1
                    If reprise(k) Then vues += 1
                Next
                If vues * 2 >= images Then Continue For
            End If
            If z - a >= 60 Then
                Controler(resultat, a, z, silences)
                ' Les deux reperes du logo : sa derniere apparition (debut) et son retour (fin). L'affinage ne les depasse jamais.
                If dernier >= 0 AndAlso d > 2 Then bords.Add(New Bord With {.AuDebut = True, .Valeur = a, .Repere = repereDebut})
                If f < duree - 3 Then bords.Add(New Bord With {.AuDebut = False, .Valeur = z, .Repere = If(retourBas >= 0, retourBas, z + 15)})
            End If
        Next

        ' Deux passages « à vérifier » qui se suivent n'en font qu'un
        For i As Integer = resultat.Count - 1 To 1 Step -1
            If Not resultat(i).Sauter AndAlso Not resultat(i - 1).Sauter AndAlso resultat(i).Debut - resultat(i - 1).Fin < 1 Then
                resultat(i - 1).Fin = resultat(i).Fin
                resultat.RemoveAt(i)
            End If
        Next
        Return resultat
    End Function

    ' ------------------------------------------------------------------------------------------
    ' L'affinage des bornes par les images qui reviennent d'une coupure a l'autre
    ' ------------------------------------------------------------------------------------------

    Private Const LV As Integer = 32              ' images reduites, 8 par seconde
    Private Const HV As Integer = 18
    Private Const NV As Integer = LV * HV
    Private Const ParSeconde As Integer = 8

    Private Class Bord
        Public AuDebut As Boolean
        Public Valeur As Double                   ' la borne prudente (debut ou fin de la coupure)
        Public Repere As Double                   ' derniere apparition du logo (debut) ou son retour (fin)
        Public Depart As Double                   ' seconde du film de la premiere image lue
        Public Cle As String                      ' ce qui designe ces images (depart / duree)
        Public Images As Byte()()
        Public Riches As Boolean()                ' image assez variee pour etre reconnue (pas un ecran uni)
    End Class

    ' Images deja lues et comparaisons deja faites : elles resservent d'une liste provisoire a la suivante
    Private Class MemoireAffinage
        Public ReadOnly Images As New Dictionary(Of String, Byte()())
        Public ReadOnly Communs As New Dictionary(Of String, Tuple(Of Integer, Integer))
    End Class

    Private Sub Affiner(ffmpeg As String, video As String, liste As List(Of CoupurePub), bords As List(Of Bord), memoire As MemoireAffinage)
        For Each b As Bord In bords
            b.Depart = Math.Max(0, b.Repere - If(b.AuDebut, 20, 30))
            Dim secondes As Integer = If(b.AuDebut, 55, 42)
            b.Cle = b.Depart.ToString("0.000", CultureInfo.InvariantCulture) & "/" & secondes
            Dim images As Byte()() = Nothing
            If Not memoire.Images.TryGetValue(b.Cle, images) Then
                images = LireImages(ffmpeg, video, b.Depart, secondes)
                memoire.Images(b.Cle) = images
            End If
            b.Images = images
            b.Riches = b.Images.Select(Function(img) Variee(img)).ToArray()
        Next
        For Each b As Bord In bords
            ' La partie utile de cette fenetre, comparee a TOUTE la fenetre des autres coupures (debuts avec debuts, fins avec fins)
            Dim de As Double = If(b.AuDebut, b.Repere, b.Valeur - 12)
            Dim a As Double = If(b.AuDebut, b.Repere + 20, b.Repere + 2)
            Dim premiere As Integer = Math.Max(0, CInt((de - b.Depart) * ParSeconde))
            Dim apres As Integer = Math.Min(b.Images.Length, CInt((a - b.Depart) * ParSeconde))
            Dim meilleur As Double = b.Valeur
            For Each autre As Bord In bords
                If autre Is b OrElse autre.AuDebut <> b.AuDebut Then Continue For
                Dim cle As String = b.Cle & "|" & premiere & "|" & apres & "|" & autre.Cle
                Dim commun As Tuple(Of Integer, Integer) = Nothing
                If Not memoire.Communs.TryGetValue(cle, commun) Then
                    commun = PassageCommun(b, autre, premiere, apres, b.AuDebut, CInt(Math.Ceiling((b.Repere + 2 - b.Depart) * ParSeconde)))
                    memoire.Communs(cle) = commun
                End If
                If commun Is Nothing Then Continue For
                Dim debutCommun As Double = b.Depart + commun.Item1 / CDbl(ParSeconde)
                Dim finCommun As Double = b.Depart + commun.Item2 / CDbl(ParSeconde)
                If b.AuDebut Then
                    If finCommun - Math.Max(debutCommun, b.Repere + 1) >= 1 Then meilleur = Math.Min(meilleur, Math.Max(debutCommun, b.Repere + 1))
                Else
                    ' (1,5 s de reserve : la derniere image commune deborde parfois sur le debut de l'emission)
                    meilleur = Math.Max(meilleur, Math.Min(finCommun - 1.5, b.Repere))
                End If
            Next
            For Each c As CoupurePub In liste
                If b.AuDebut AndAlso c.Sauter AndAlso c.Debut = b.Valeur Then c.Debut = meilleur
                If Not b.AuDebut AndAlso c.Sauter AndAlso c.Fin = b.Valeur Then c.Fin = meilleur
            Next
        Next
    End Sub

    Private Function LireImages(ffmpeg As String, video As String, depart As Double, secondes As Integer) As Byte()()
        Dim p As New ProcessStartInfo(ffmpeg) With {.RedirectStandardOutput = True, .UseShellExecute = False, .CreateNoWindow = True}
        For Each a As String In {"-loglevel", "quiet", "-nostdin", "-ss", depart.ToString("0.000", CultureInfo.InvariantCulture),
                "-t", secondes.ToString(CultureInfo.InvariantCulture), "-i", video, "-an",
                "-vf", "fps=" & ParSeconde & ",scale=" & LV & ":" & HV & ",format=gray", "-f", "rawvideo", "pipe:1"}
            p.ArgumentList.Add(a)
        Next
        Dim images As New List(Of Byte())
        Using proc As Process = Process.Start(p)
            Try
                proc.PriorityClass = ProcessPriorityClass.BelowNormal
            Catch ex As Exception
            End Try
            Do
                Dim image(NV - 1) As Byte
                If proc.StandardOutput.BaseStream.ReadAtLeast(image, NV, False) < NV Then Exit Do
                images.Add(image)
            Loop
            proc.WaitForExit()
        End Using
        Return images.ToArray()
    End Function

    Private Function Variee(image As Byte()) As Boolean
        Dim moyenne As Double = image.Average(Function(x) CDbl(x))
        Return image.Average(Function(x) Math.Abs(x - moyenne)) > 5
    End Function

    ' Ecart moyen entre deux images ; on abandonne des qu'il depasse sûrement la limite
    Private Function Ecart(x As Byte(), y As Byte(), limite As Integer) As Integer
        Dim somme As Integer = 0, maximum As Integer = (limite + 1) * NV
        For ligne As Integer = 0 To HV - 1
            For i As Integer = ligne * LV To ligne * LV + LV - 1
                somme += Math.Abs(CInt(x(i)) - y(i))
            Next
            If somme >= maximum Then Return limite + 1
        Next
        Return somme \ NV
    End Function

    ' Un passage (au moins 1,5 s, qui bouge, presque identique) de b.Images(premiere..apres-1) que l'on retrouve dans l'autre fenetre :
    ' (premiere image, image suivant la derniere) dans b, ou Nothing. Fin de coupure : le plus long. Debut de coupure (lePlusTot) : celui qui commence le plus tot
    ' et depasse finMinimale — 03/12/2026, « normalement c'est 00:14:24 » : la 1re pub, courte, etait ignoree au profit d'un passage commun plus long venant apres.
    Private Function PassageCommun(b As Bord, autre As Bord, premiere As Integer, apres As Integer, lePlusTot As Boolean, finMinimale As Integer) As Tuple(Of Integer, Integer)
        Dim A As Byte()() = b.Images, B2 As Byte()() = autre.Images
        Dim longueur As Integer = 0, ou As Integer = 0
        For decalage As Integer = -(apres - 1) To B2.Length - 1 - premiere
            Dim de As Integer = Math.Max(premiere, -decalage), jusque As Integer = Math.Min(apres, B2.Length - decalage)
            Dim suite As Integer = 0, debut As Integer = 0, total As Integer = 0, mouvements As Integer = 0
            For k As Integer = de To jusque
                Dim d As Integer = 99
                If k < jusque AndAlso b.Riches(k) Then d = Ecart(A(k), B2(k + decalage), 10)
                If d <= 10 Then
                    If suite = 0 Then
                        debut = k : total = 0 : mouvements = 0
                    ElseIf Ecart(A(k), A(k - 1), 3) > 3 Then
                        mouvements += 1
                    End If
                    suite += 1
                    total += d
                Else
                    ' Debut de coupure : on remonte image par image tant que les deux coupures montrent la meme chose, meme un fond presque uni (le debut
                    ' d'une publicite n'est pas reconnaissable seul). Tolere : un quart de seconde de decalage et moins d'une seconde sans ressemblance
                    ' (images tres rapides, qui ne tombent pas au meme instant d'une coupure a l'autre).
                    Dim vrai As Integer = debut
                    If lePlusTot AndAlso suite >= 12 Then
                        Dim recul As Integer = debut - 1, rates As Integer = 0
                        While recul >= premiere AndAlso rates < ParSeconde
                            Dim pareille As Boolean = False
                            For j As Integer = Math.Max(0, recul + decalage - 2) To Math.Min(B2.Length - 1, recul + decalage + 2)
                                If Ecart(A(recul), B2(j), 10) <= 10 Then pareille = True : Exit For
                            Next
                            If pareille Then vrai = recul : rates = 0 Else rates += 1
                            recul -= 1
                        End While
                    End If
                    Dim mieux As Boolean = If(lePlusTot, k >= finMinimale AndAlso (longueur = 0 OrElse vrai < ou), suite > longueur)
                    If suite >= 12 AndAlso mouvements >= 1 AndAlso mieux AndAlso total <= suite * 4 Then longueur = suite + debut - vrai : ou = vrai
                    suite = 0
                End If
            Next
        Next
        Return If(longueur = 0, Nothing, Tuple.Create(ou, ou + longueur))
    End Function

    Private Function Blancs(silences As List(Of Blanc)) As List(Of Double)
        Return silences.Where(Function(x) x.Duree <= 2).Select(Function(x) x.Milieu).ToList()
    End Function

    Private Function Compter(vu As Boolean(), temps As List(Of Double), nb As Integer, autour As Integer, de As Double, a As Double) As Integer
        Dim total As Integer = 0
        Dim k As Integer = autour
        While k >= 0 AndAlso temps(k) >= de : k -= 1 : End While
        k += 1
        While k < nb AndAlso temps(k) <= a
            If vu(k) Then total += 1
            k += 1
        End While
        Return total
    End Function

    ' Controle des coupures de plus de 10 minutes : les passages de plus de 80 s sans aucun blanc (une emission sans logo, par exemple) ne sont pas sautes
    Private Sub Controler(resultat As List(Of CoupurePub), d As Double, f As Double, silences As List(Of Blanc))
        If f - d <= 600 Then
            resultat.Add(New CoupurePub With {.Debut = d, .Fin = f, .Sauter = True})
            Return
        End If
        Dim bornes As New List(Of Double) From {d}
        bornes.AddRange(silences.Select(Function(s) s.Milieu).Where(Function(m) m > d AndAlso m < f))
        bornes.Add(f)
        Dim debut As Double = d
        ' Le generique de fin : un long passage sans blanc TOUT AU DEBUT de la coupure est saute lui aussi
        Dim generique As Boolean = bornes.Count > 2 AndAlso bornes(1) - d > 80 AndAlso bornes(1) - d <= 180
        If generique Then debut = bornes(1)
        Dim premierePartie As Integer = resultat.Count
        For i As Integer = If(generique, 1, 0) To bornes.Count - 2
            If bornes(i + 1) - bornes(i) > 80 Then
                Partie(resultat, debut, bornes(i), silences)
                resultat.Add(New CoupurePub With {.Debut = bornes(i), .Fin = bornes(i + 1), .Sauter = False, .Remarque = "coupure de plus de 10 minutes, passage sans blanc"})
                debut = bornes(i + 1)
            End If
        Next
        Partie(resultat, debut, f, silences)
        If generique Then
            ' Le generique et la pub qui le suit ne font qu'une coupure
            If premierePartie < resultat.Count AndAlso resultat(premierePartie).Sauter AndAlso resultat(premierePartie).Debut - d < bornes(1) - d + 1 Then
                resultat(premierePartie).Debut = d
            Else
                resultat.Insert(premierePartie, New CoupurePub With {.Debut = d, .Fin = bornes(1), .Sauter = True})
            End If
        End If
    End Sub

    Private Sub Partie(resultat As List(Of CoupurePub), d As Double, f As Double, silences As List(Of Blanc))
        If f - d < 20 Then Return
        Dim nbBlancs As Integer = silences.Where(Function(s) s.Milieu >= d - 1 AndAlso s.Milieu <= f + 1).Count()
        Dim sure As Boolean = f - d <= 600 AndAlso nbBlancs >= 3
        resultat.Add(New CoupurePub With {.Debut = d, .Fin = f, .Sauter = sure,
                                          .Remarque = If(sure, "", If(f - d > 600, "plus de 10 minutes", "partie d'une coupure de plus de 10 minutes"))})
    End Sub

    ' Series de blancs espaces comme des spots (de 4 a 65 s), au moins 3 intervalles ronds (10, 15, 20, 30 s) sur plus de 45 s
    Private Function Series1(silences As List(Of Blanc)) As List(Of Tuple(Of Double, Double))
        Dim r As New List(Of Tuple(Of Double, Double))
        Dim s As List(Of Double) = silences.Where(Function(x) x.Duree <= 2).Select(Function(x) x.Milieu).ToList()
        Dim i As Integer = 0
        While i < s.Count
            Dim j As Integer = i, ronds As Integer = 0
            While j + 1 < s.Count AndAlso s(j + 1) - s(j) <= 65
                Dim e As Double = s(j + 1) - s(j)
                If e >= 8 AndAlso Math.Abs(e - 5 * Math.Round(e / 5)) <= 0.7 Then ronds += 1
                j += 1
            End While
            If ronds >= 3 AndAlso s(j) - s(i) > 45 Then r.Add(Tuple.Create(s(i), s(j)))
            i = j + 1
        End While
        Return r
    End Function

    ' Seuil qui separe au mieux les deux familles de notes (logo la / pas la)
    Private Function Otsu(v As Double()) As Double
        Dim histo(100) As Integer
        For Each x As Double In v
            histo(CInt(Math.Round(Math.Min(1.0, Math.Max(0.0, x)) * 100))) += 1
        Next
        Dim total As Double = v.Length, somme As Double = 0
        For i As Integer = 0 To 100
            somme += i * CDbl(histo(i))
        Next
        Dim n0 As Double = 0, s0 As Double = 0, meilleur As Double = -1
        Dim premier As Integer = 50, dernier As Integer = 50
        For t As Integer = 0 To 99
            n0 += histo(t) : s0 += t * CDbl(histo(t))
            Dim n1 As Double = total - n0
            If n0 = 0 OrElse n1 = 0 Then Continue For
            Dim ecart As Double = s0 / n0 - (somme - s0) / n1
            Dim variance As Double = n0 * n1 * ecart * ecart
            If variance > meilleur + 0.000000001 Then
                meilleur = variance : premier = t : dernier = t
            ElseIf Math.Abs(variance - meilleur) <= 0.000000001 Then
                dernier = t
            End If
        Next
        Return ((premier + dernier) / 2.0 + 1) / 100.0
    End Function

End Module

''' <summary>Decide, pendant la lecture d'un film, quand sauter une coupure. Un saut vers l'avant par coupure ; revenir en arriere dans une coupure la
''' franchit aussi (on arrive juste avant elle).</summary>
Friend Class SautDePubs
    Private ReadOnly _video As String
    Private _precedent As Double = -1
    Private _faite As CoupurePub
    Private _depuisLeSaut As New Stopwatch
    Private _repris As Boolean

    Friend Sub New(video As String)
        _video = video
    End Sub

    ''' <summary>Pour la lecture d'une tache : la seconde ou aller, ou -1 s'il n'y a rien a faire.</summary>
    Friend Function Cible(position As Double) As Double
        Dim liste As List(Of CoupurePub) = DetectionPubs.Coupures(_video)
        If liste Is Nothing OrElse position < 0 Then Return -1
        If _depuisLeSaut.IsRunning AndAlso _depuisLeSaut.Elapsed.TotalSeconds < 5 Then Return -1          ' (le lecteur se replace)
        If _faite IsNot Nothing AndAlso position < _faite.Debut - 1 Then _faite = Nothing
        Dim avant As Double = _precedent
        _precedent = position
        For Each c As CoupurePub In liste
            If Not c.Sauter OrElse position < c.Debut OrElse position >= c.Fin - 3 Then Continue For
            If avant >= c.Fin - 1 AndAlso position < avant - 8 Then          ' retour en arriere depuis la suite de l'emission
                _faite = Nothing : _precedent = -1 : _depuisLeSaut.Restart()
                Return Math.Max(0, c.Debut - 8)
            End If
            If c Is _faite Then
                ' VLC peut se replacer quelques secondes avant la cible (on voit alors la fin de la pub). Tres loin du compte : un second essai.
                If Not _repris AndAlso position < c.Fin - 60 Then
                    _repris = True : _depuisLeSaut.Restart()
                    Return c.Fin
                End If
                Return -1
            End If
            _faite = c : _repris = False : _precedent = -1 : _depuisLeSaut.Restart()
            Return c.Fin
        Next
        Return -1
    End Function

    ''' <summary>Pour l'apercu, case cochee : des que la lecture est dans une coupure cochee (au demarrage, en arrivant dessus, apres un clic sur la
    ''' barre ou quand la coupure vient d'etre trouvee), on va a sa fin. Pour voir une coupure, la decocher.</summary>
    Friend Function CibleApercu(position As Double) As Double
        Dim liste As List(Of CoupurePub) = DetectionPubs.Coupures(_video)
        If liste Is Nothing OrElse position < 0 Then Return -1
        If _depuisLeSaut.IsRunning AndAlso _depuisLeSaut.Elapsed.TotalSeconds < 4 Then Return -1          ' (le lecteur se replace)
        For Each c As CoupurePub In liste
            If Not c.Sauter OrElse position < c.Debut OrElse position >= c.Fin - 3 Then Continue For
            ' VLC peut retomber un peu avant la cible : pas de second saut pour ces quelques secondes
            If _faite IsNot Nothing AndAlso Math.Abs(_faite.Fin - c.Fin) < 5 AndAlso position >= c.Fin - 45 Then Return -1
            _faite = c : _depuisLeSaut.Restart()
            Return c.Fin
        Next
        Return -1
    End Function

    ''' <summary>Place le lecteur (les enregistrements .ts se placent par position, comme ailleurs dans Slide).</summary>
    Friend Shared Sub Placer(lecteur As Vlc.DotNet.Forms.VlcControl, video As String, secondes As Double)
        ' Enregistrement en cours : la longueur connue de VLC est perimee, seul le temps convient
        If video.EndsWith(".ts", StringComparison.OrdinalIgnoreCase) AndAlso lecteur.Length > 0 AndAlso Not DetectionPubs.EnDirect(video) Then
            lecteur.Position = CSng(Math.Min(0.9999, secondes * 1000.0 / lecteur.Length))
        Else
            lecteur.Time = CLng(secondes * 1000)
        End If
    End Sub
End Class
