Option Strict On
Option Explicit On

Imports System.Diagnostics
Imports System.Globalization

''' <summary>« Calcul automatique » de l'avance pour préparer les coupures (05/12/2026 : « calcule par rapport à la lenteur du réseau et du disque le temps nécessaire avant la
''' diffusion »). Deux mesures : la vitesse de lecture du film maintenant (trois petits morceaux), et la vitesse des recherches deja faites sur ce meme disque ou partage
''' (taille / duree, elle comprend le calcul de ce PC). La plus lente des deux decide, avec une marge.</summary>
Friend Module AvancePubs

    Private Const VitesseDuCalcul As Double = 60.0          ' Mo/s : ce qu'un PC examine au plus, tant qu'aucune recherche n'a ete mesuree (65 a 80 mesures sur un disque local)
    Friend Const Maximum As Integer = 60          ' minutes : l'avance n'est calculee que dans l'heure qui precede (05/12/2026)
    Private ReadOnly _verrou As New Object

    ' (hors de data\ : propre a ce PC, jamais publie)
    Private Function Fichier() As String
        Return IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Slide", "Pubs", "vitesses.txt")
    End Function

    ' Le disque ou le partage reseau du film : « C:\ » ou « \\serveur\partage ».
    Private Function Racine(video As String) As String
        Return If(IO.Path.GetPathRoot(video), "").ToUpperInvariant()
    End Function

    ''' <summary>A appeler a la fin d'une recherche : sa vitesse est gardee (les 3 dernieres de chaque disque).</summary>
    Friend Sub Noter(video As String, secondes As Double)
        Try
            Dim mo As Double = New IO.FileInfo(video).Length / 1048576.0
            If mo < 200 OrElse secondes < 5 Then Return          ' (trop petit pour etre une mesure)
            SyncLock _verrou
                Dim lignes As List(Of String) = If(IO.File.Exists(Fichier()), IO.File.ReadAllLines(Fichier()).ToList(), New List(Of String))
                Dim debut As String = Racine(video) & "|"
                lignes.Add(debut & (mo / secondes).ToString("0.00", CultureInfo.InvariantCulture))
                While lignes.Where(Function(x) x.StartsWith(debut, StringComparison.Ordinal)).Count() > 3
                    lignes.Remove(lignes.First(Function(x) x.StartsWith(debut, StringComparison.Ordinal)))
                End While
                IO.Directory.CreateDirectory(IO.Path.GetDirectoryName(Fichier()))
                IO.File.WriteAllLines(Fichier(), lignes)
            End SyncLock
        Catch ex As Exception
            DiagLog("Pubs : vitesse non gardee : " & ex.Message)
        End Try
    End Sub

    ' La plus lente des dernieres recherches sur ce disque (0 : aucune).
    Private Function VitesseConnue(video As String) As Double
        Try
            SyncLock _verrou
                If Not IO.File.Exists(Fichier()) Then Return 0
                Dim debut As String = Racine(video) & "|"
                Dim valeurs As New List(Of Double)
                For Each ligne As String In IO.File.ReadAllLines(Fichier())
                    Dim v As Double
                    If ligne.StartsWith(debut, StringComparison.Ordinal) AndAlso Double.TryParse(ligne.Substring(debut.Length), NumberStyles.Float, CultureInfo.InvariantCulture, v) AndAlso v > 0 Then valeurs.Add(v)
                Next
                Return If(valeurs.Count = 0, 0, valeurs.Min())
            End SyncLock
        Catch ex As Exception
            Return 0
        End Try
    End Function

    ' Vitesse de lecture maintenant (Mo/s) : trois morceaux de 4 Mo, au quart, au milieu et aux trois quarts (8 secondes au plus).
    Private Function VitesseDeLecture(video As String) As Double
        Using f As New IO.FileStream(video, IO.FileMode.Open, IO.FileAccess.Read, IO.FileShare.ReadWrite Or IO.FileShare.Delete, 1)
            Dim bloc(262143) As Byte
            f.Position = f.Length \ 8
            f.ReadAtLeast(bloc, bloc.Length, False)          ' (disque endormi : son reveil n'est pas compte)
            Dim lus As Long = 0
            Dim chrono As Stopwatch = Stopwatch.StartNew()
            For quart As Integer = 1 To 3
                f.Position = f.Length * quart \ 4
                For morceau As Integer = 1 To 16
                    Dim n As Integer = f.ReadAtLeast(bloc, bloc.Length, False)
                    lus += n
                    If n < bloc.Length OrElse chrono.Elapsed.TotalSeconds > 8 Then Exit For
                Next
                If chrono.Elapsed.TotalSeconds > 8 Then Exit For
            Next
            Return lus / 1048576.0 / Math.Max(0.001, chrono.Elapsed.TotalSeconds)
        End Using
    End Function

    ''' <summary>Minutes a prevoir avant l'heure pour ce film (0 : film absent). Lit le disque : jamais sur le fil de l'ecran.</summary>
    Friend Function Estimer(video As String) As Integer
        Try
            If Not DetectionPubs.Possible(video) Then Return 0
            Dim mo As Double = New IO.FileInfo(video).Length / 1048576.0
            Dim lecture As Double = VitesseDeLecture(video)
            Dim connue As Double = VitesseConnue(video)
            Dim vitesse As Double = Math.Max(0.1, If(connue > 0, Math.Min(connue, lecture), Math.Min(VitesseDuCalcul, lecture * 0.9)))
            Dim minutes As Integer = MinutesPour(mo, vitesse)
            DiagLog("Pubs : avance calculee " & minutes & " min (" & CInt(mo) & " Mo, lecture " & lecture.ToString("0.0", CultureInfo.InvariantCulture) & " Mo/s, recherches deja faites " &
                    If(connue > 0, connue.ToString("0.0", CultureInfo.InvariantCulture) & " Mo/s", "aucune") & ") : " & video)
            Return minutes
        Catch ex As Exception
            DiagLog("Pubs : avance non calculee (" & video & ") : " & ex.Message)
            Return 0
        End Try
    End Function

    ' Marge : un dixieme en plus, et 1 minute de precaution (2 au debut, 1 a la demande du 05/12/2026 ; la premiere formule donnait plus du double du temps reel). De 2 minutes a 1 heure.
    Private Function MinutesPour(mo As Double, vitesse As Double) As Integer
        Return CInt(Math.Max(2, Math.Min(Maximum, Math.Ceiling(mo / vitesse * 1.1 / 60) + 1)))
    End Function

End Module
