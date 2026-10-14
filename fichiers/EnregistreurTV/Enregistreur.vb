Option Strict On
Option Explicit On

Imports System.Diagnostics
Imports System.IO
Imports System.Net
Imports System.Net.Sockets
Imports System.Threading.Tasks
Imports System.Runtime.InteropServices
Imports System.Text
Imports System.Threading

''' <summary>SlideEnregistreur : l'enregistreur de Slide, un programme A PART (Jacob, 06/12/2026 : « un moyen pour que l'enregistrement continue meme si Slide
''' est ferme, quel que soit le mode »). Slide le lance (une copie dans %LocalAppData%\Slide\Enregistreur), le surveille et peut l'arreter ; lui-meme copie le
''' flux dans le fichier et s'arrete TOUT SEUL a l'heure de fin, meme si Slide a disparu.
'''
''' Tous les modes : adresse http(s):// (IPTV, recepteur satellite : flux copie tel quel) ou rtsp:// (Freebox : VLC, sans fenetre, copie le flux).
''' L'adresse (elle porte le compte IPTV) arrive par l'entree standard : jamais dans un fichier ni dans le journal.
'''
''' Mode tache (planificateur Windows, sans Slide) : --tache fichier.tache  --etat dossier  --vlc chemin  --ua agent (code 7 : rien a enregistrer maintenant).
''' Arguments : --id X  --fichier chemin  --fin aaaaMMjjHHmmss (heure locale)  --etat dossier  --vlc chemin  --ua agent
''' Dans le dossier d'etat : X.etat (pid, octets bien ecrits, mise a jour toutes les 3 s), X.log (lignes sans adresse), X.stop (demande d'arret : Slide la cree).
''' Codes de sortie : 0 fin a l'heure, 2 arret demande, 3 flux HLS (liste de morceaux), 4 disque presque plein, 5 VLC ou nom de fichier inutilisable, 6 pas d'adresse.</summary>
Module Enregistreur

    Private Const PlaceMiniMo As Long = 1000
    Private _id As String = ""
    Private _fichier As String = ""
    Private _fin As Date
    Private _dossierEtat As String = ""
    Private _vlc As String = ""
    Private _ua As String = "Mozilla/5.0"
    Private _adresse As String = ""
    Private _octets As Long
    Private _code As Integer = -1
    Private _termine As Boolean
    Private _requete As HttpWebRequest
    Private _vlcEnCours As Process
    Private _job As IntPtr = IntPtr.Zero
    Private _verrouProcessus As Mutex

    <DllImport("kernel32.dll")>
    Private Function SetThreadExecutionState(etat As UInteger) As UInteger
    End Function

    <DllImport("kernel32.dll", CharSet:=CharSet.Unicode)>
    Private Function CreateJobObject(attributs As IntPtr, nom As String) As IntPtr
    End Function

    <DllImport("kernel32.dll")>
    Private Function SetInformationJobObject(job As IntPtr, classe As Integer, info As IntPtr, taille As Integer) As Boolean
    End Function

    <DllImport("kernel32.dll")>
    Private Function AssignProcessToJobObject(job As IntPtr, processus As IntPtr) As Boolean
    End Function

    <StructLayout(LayoutKind.Sequential)>
    Private Structure BasicLimit
        Friend PerProcessUserTimeLimit As Long
        Friend PerJobUserTimeLimit As Long
        Friend LimitFlags As UInteger
        Friend MinimumWorkingSetSize As UIntPtr
        Friend MaximumWorkingSetSize As UIntPtr
        Friend ActiveProcessLimit As UInteger
        Friend Affinity As UIntPtr
        Friend PriorityClass As UInteger
        Friend SchedulingClass As UInteger
    End Structure

    <StructLayout(LayoutKind.Sequential)>
    Private Structure ExtendedLimit
        Friend Basic As BasicLimit
        Friend Io1 As ULong
        Friend Io2 As ULong
        Friend Io3 As ULong
        Friend Io4 As ULong
        Friend Io5 As ULong
        Friend Io6 As ULong
        Friend ProcessMemoryLimit As UIntPtr
        Friend JobMemoryLimit As UIntPtr
        Friend PeakProcessMemoryUsed As UIntPtr
        Friend PeakJobMemoryUsed As UIntPtr
    End Structure

    Private Function Valeur(args As String(), nom As String) As String
        For i As Integer = 0 To args.Length - 2
            If String.Equals(args(i), nom, StringComparison.OrdinalIgnoreCase) Then Return args(i + 1)
        Next
        Return ""
    End Function

    Private Function FichierEtat(extension As String) As String
        Return Path.Combine(_dossierEtat, _id & extension)
    End Function

    Private Sub Noter(texte As String)
        Try
            File.AppendAllText(FichierEtat(".log"), Date.Now.ToString("HH:mm:ss") & " " & texte & Environment.NewLine, Encoding.UTF8)
        Catch ex As Exception
        End Try
    End Sub

    Private Function ArretDemande() As Boolean
        Try
            Return File.Exists(FichierEtat(".stop"))
        Catch ex As Exception
            Return False
        End Try
    End Function

    ''' <summary>Slide peut changer l'heure de fin pendant l'enregistrement : fichier « X.fin » (ticks de la nouvelle fin).</summary>
    Private Sub LireLaNouvelleFin()
        Try
            Dim chemin As String = FichierEtat(".fin")
            If Not File.Exists(chemin) Then Return
            Dim ticks As Long
            If Long.TryParse(File.ReadAllText(chemin).Trim(), ticks) AndAlso ticks > 0 AndAlso ticks <> _fin.Ticks Then
                _fin = New Date(ticks)
                Noter("nouvelle fin prevue " & _fin.ToString("HH:mm:ss"))
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Function Fini() As Boolean
        LireLaNouvelleFin()
        Return Date.Now >= _fin OrElse ArretDemande()
    End Function

    Private Function TailleDuFichier(chemin As String) As Long
        Try
            If Not File.Exists(chemin) Then Return 0
            Using f As New FileStream(chemin, FileMode.Open, FileAccess.Read, FileShare.ReadWrite Or FileShare.Delete)
                Return f.Length
            End Using
        Catch ex As Exception
            Return 0
        End Try
    End Function

    Private Function PlaceLibreMo(chemin As String) As Long
        Try
            Dim racine As String = Path.GetPathRoot(Path.GetFullPath(chemin))
            If racine.StartsWith("\\") Then Return Long.MaxValue
            Return New DriveInfo(racine).AvailableFreeSpace \ 1048576
        Catch ex As Exception
            Return Long.MaxValue
        End Try
    End Function

    ''' <summary>Attend jusqu'a <paramref name="secondes"/> s, par tranches d'une seconde, en s'arretant des que c'est fini.</summary>
    Private Sub Attendre(secondes As Integer)
        For i As Integer = 1 To secondes
            If Fini() Then Exit For
            Thread.Sleep(1000)
        Next
    End Sub

    ''' <summary>Fil de surveillance : ecrit l'etat toutes les 3 s, coupe la connexion a l'heure de fin ou a la demande d'arret.</summary>
    Private Sub Surveiller()
        Dim tour As Integer = 0
        Do While Not _termine
            Try
                If Fini() Then
                    Try
                        If _requete IsNot Nothing Then _requete.Abort()
                    Catch ex As Exception
                    End Try
                End If
                If tour Mod 3 = 0 Then
                    Dim texte As String = "pid=" & Process.GetCurrentProcess().Id & Environment.NewLine &
                                          "octets=" & Interlocked.Read(_octets) & Environment.NewLine &
                                          "fin=" & _fin.Ticks & Environment.NewLine &
                                          "maj=" & Date.Now.Ticks & Environment.NewLine
                    Dim tmp As String = FichierEtat(".etat.tmp")
                    File.WriteAllText(tmp, texte)
                    File.Copy(tmp, FichierEtat(".etat"), True)
                End If
            Catch ex As Exception
            End Try
            tour += 1
            Thread.Sleep(1000)
        Loop
    End Sub

    ' ------------------------------------------------------------------------------------------
    ' Mode « --tache » : lance par une tache planifiee Windows, sans Slide (07/12/2026). Tout est dans un fichier chiffre par Windows (DPAPI, session de l'utilisateur) :
    ' adresse du flux (elle porte le compte IPTV : jamais en clair sur le disque), chaine, dossier, duree, marges, jours + heures de depart. Le nom du fichier est
    ' calcule ici comme Slide le fait (EnregistrementTV.NomDeFichier) : Slide le retrouve ensuite pour le diffuser, et reprend l'enregistreur s'il tourne deja.
    ' ------------------------------------------------------------------------------------------

    <DllImport("kernel32.dll")>
    Private Function GetConsoleWindow() As IntPtr
    End Function

    <DllImport("user32.dll")>
    Private Function ShowWindow(fenetre As IntPtr, commande As Integer) As Boolean
    End Function

    Private Function NomPropre(chaine As String) As String
        Dim propre As String = String.Join(" ", If(chaine, "").Replace("'", "").Split(Path.GetInvalidFileNameChars(), StringSplitOptions.RemoveEmptyEntries)).Trim()
        If propre.Length > 60 Then propre = propre.Substring(0, 60).Trim()
        If propre = "" Then propre = "Chaine"
        Return propre
    End Function

    Private Function IdentifiantDe(fichier As String) As String
        Using sha As System.Security.Cryptography.SHA1 = System.Security.Cryptography.SHA1.Create()
            Dim h As Byte() = sha.ComputeHash(Encoding.UTF8.GetBytes(fichier.ToLowerInvariant()))
            Return BitConverter.ToString(h, 0, 6).Replace("-", "")
        End Using
    End Function

    Private Function Entier(d As Dictionary(Of String, String), cle As String) As Integer
        Dim v As Integer
        Integer.TryParse(If(d.ContainsKey(cle), d(cle), ""), v)
        Return v
    End Function

    ''' <summary>Lit le fichier de la tache, cherche le depart dont la plage « depart - avant ... depart + duree + apres » contient maintenant, et prepare fichier, fin, adresse, id. Faux : rien a enregistrer maintenant.</summary>
    Private Function PreparerDepuisTache(chemin As String) As Boolean
        Dim valeurs As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
        Dim clair As String = Encoding.UTF8.GetString(System.Security.Cryptography.ProtectedData.Unprotect(File.ReadAllBytes(chemin), Encoding.UTF8.GetBytes("SlideEnregistreur"), System.Security.Cryptography.DataProtectionScope.CurrentUser))
        For Each ligne As String In clair.Split(New String() {vbLf}, StringSplitOptions.RemoveEmptyEntries)
            Dim i As Integer = ligne.IndexOf("="c)
            If i > 0 Then valeurs(ligne.Substring(0, i).Trim()) = ligne.Substring(i + 1).TrimEnd(ControlChars.Cr)
        Next
        Dim duree As Integer = Entier(valeurs, "duree"), avant As Integer = Entier(valeurs, "avant"), apres As Integer = Entier(valeurs, "apres")
        Dim maintenant As Date = Date.Now
        Dim depart As Date? = Nothing
        For Each d As String In If(valeurs.ContainsKey("departs"), valeurs("departs"), "").Split(New Char() {";"c}, StringSplitOptions.RemoveEmptyEntries)
            Dim p As String() = d.Split(":"c)
            Dim jour As Integer, h As Integer, m As Integer
            If p.Length <> 2 OrElse p(1).Length <> 4 OrElse Not Integer.TryParse(p(0), jour) OrElse Not Integer.TryParse(p(1).Substring(0, 2), h) OrElse Not Integer.TryParse(p(1).Substring(2, 2), m) Then Continue For
            Dim baseDate As Date = maintenant.Date.AddHours(h).AddMinutes(m)
            baseDate = baseDate.AddDays(jour - ((CInt(baseDate.DayOfWeek) + 6) Mod 7))
            For Each k As Integer In New Integer() {-7, 0, 7}
                Dim c As Date = baseDate.AddDays(k)
                If maintenant >= c.AddMinutes(-avant) AndAlso maintenant < c.AddMinutes(duree + apres) Then depart = c
            Next
        Next
        If Not depart.HasValue OrElse duree <= 0 Then Return False
        Dim dossier As String = If(valeurs.ContainsKey("dossier"), valeurs("dossier"), "")
        Dim nom As String = NomPropre(If(valeurs.ContainsKey("chaine"), valeurs("chaine"), "")) & If(Entier(valeurs, "avecDate") = 1, " " & depart.Value.ToString("yyyy-MM-dd HH'h'mm", Globalization.CultureInfo.InvariantCulture), "")
        Dim final As String = Path.Combine(dossier, nom & ".ts")
        _id = IdentifiantDe(final)
        _fichier = If(Entier(valeurs, "sansPub") = 1, Path.Combine(dossier, nom & " (brut).ts"), final)
        _fin = depart.Value.AddMinutes(duree + apres)
        _adresse = If(valeurs.ContainsKey("adresse"), valeurs("adresse"), "").Trim()
        Return dossier <> ""
    End Function

    Function Main(args As String()) As Integer
        Try
            _dossierEtat = Valeur(args, "--etat")
            _vlc = Valeur(args, "--vlc")
            Dim ua As String = Valeur(args, "--ua")
            If ua <> "" Then _ua = ua
            Dim tache As String = Valeur(args, "--tache")
            If tache <> "" Then
                Try
                    ShowWindow(GetConsoleWindow(), 0)          ' (lance par le planificateur : pas de fenetre)
                Catch ex As Exception
                End Try
                If _dossierEtat = "" Then Return 6
                Directory.CreateDirectory(_dossierEtat)
                If Not PreparerDepuisTache(tache) Then Return 7          ' (rien a enregistrer a cette heure-ci)
            Else
                _id = Valeur(args, "--id")
                _fichier = Valeur(args, "--fichier")
                If Not Date.TryParseExact(Valeur(args, "--fin"), "yyyyMMddHHmmss", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, _fin) Then Return 6
            End If
            If _id = "" OrElse _fichier = "" OrElse _dossierEtat = "" Then Return 6
            Directory.CreateDirectory(_dossierEtat)
            ' Un seul enregistreur par fichier : si Slide (ou la tache) en a deja lance un, celui-ci s'en va sans rien ecrire.
            Try
                _verrouProcessus = New Mutex(False, "Global\SlideEnregistreur_" & _id)
                If Not _verrouProcessus.WaitOne(0) Then Return 0
            Catch ex As AbandonedMutexException
            Catch ex As Exception
            End Try
            If tache <> "" Then
                ' (un arret ou un etat d'une fois d'avant : sinon un meme nom sans date s'arreterait tout de suite)
                For Each ext As String In New String() {".stop", ".etat", ".log", ".fin"}
                    Try
                        File.Delete(FichierEtat(ext))
                    Catch ex As Exception
                    End Try
                Next
            End If
            If _adresse = "" Then _adresse = If(Console.In.ReadLine(), "").Trim()
            If _adresse = "" Then
                Noter("pas d'adresse recue")
                Return 6
            End If
            SetThreadExecutionState(&H80000001UI)          ' (pas de mise en veille pendant l'enregistrement ; cesse avec ce programme)
            Directory.CreateDirectory(Path.GetDirectoryName(_fichier))
            Dim veille As New Thread(AddressOf Surveiller) With {.IsBackground = True}
            veille.Start()
            Noter("debut, fin prevue " & _fin.ToString("HH:mm:ss"))
            If _adresse.StartsWith("tnt://", StringComparison.OrdinalIgnoreCase) Then
                _code = CopierTnt()
            ElseIf _adresse.StartsWith("rtsp://", StringComparison.OrdinalIgnoreCase) Then
                _code = CopierParVlc()
            Else
                _code = CopierLeFlux()
            End If
            If _code < 0 Then _code = If(ArretDemande(), 2, 0)
            Noter("fin, " & (Interlocked.Read(_octets) \ 1048576) & " Mo ecrits, code " & _code)
        Catch ex As Exception
            Noter("arret (" & ex.GetType().Name & ")")
            _code = 1
        Finally
            _termine = True
            Try
                File.WriteAllText(FichierEtat(".etat"), "pid=" & Process.GetCurrentProcess().Id & Environment.NewLine & "octets=" & Interlocked.Read(_octets) & Environment.NewLine &
                                  "fin=" & _fin.Ticks & Environment.NewLine & "maj=" & Date.Now.Ticks & Environment.NewLine & "fini=" & _code & Environment.NewLine)
            Catch ex As Exception
            End Try
        End Try
        Return If(_code < 0, 0, _code)
    End Function

    ' ------------------------------------------------------------------------------------------
    ' http(s) : IPTV, recepteur satellite
    ' ------------------------------------------------------------------------------------------

    Private Function CopierLeFlux() As Integer
        Dim echecs As Integer = 0
        Dim tampon(131071) As Byte
        While Not Fini()
            If PlaceLibreMo(_fichier) < PlaceMiniMo Then
                Noter("disque presque plein, arret")
                Return 4
            End If
            Try
                Dim req As HttpWebRequest = CType(WebRequest.Create(_adresse), HttpWebRequest)
                req.UserAgent = _ua
                req.Timeout = 20000
                req.ReadWriteTimeout = 20000          ' (20 s sans rien recevoir : la connexion est refaite)
                _requete = req
                Using reponse As WebResponse = req.GetResponse()
                    Using flux As Stream = reponse.GetResponseStream()
                        ' (les autres programmes peuvent lire le fichier pendant qu'il grandit)
                        Using sortie As New FileStream(_fichier, FileMode.Append, FileAccess.Write, FileShare.Read Or FileShare.Delete)
                            Dim premier As Boolean = True
                            While Not Fini()
                                Dim n As Integer = flux.Read(tampon, 0, tampon.Length)
                                If n <= 0 Then Throw New IOException("flux interrompu")
                                If premier AndAlso n >= 7 AndAlso Encoding.ASCII.GetString(tampon, 0, 7) = "#EXTM3U" Then
                                    Noter("cette chaine envoie une liste de morceaux (HLS), non enregistrable")
                                    Return 3
                                End If
                                premier = False
                                sortie.Write(tampon, 0, n)
                                sortie.Flush()
                                Interlocked.Add(_octets, n)
                                echecs = 0
                            End While
                        End Using
                    End Using
                End Using
            Catch ex As Exception
                If Fini() Then Exit While
                echecs += 1
                ' (le message peut contenir l'adresse, donc le compte : seul le genre de l'erreur est note)
                Dim genre As String = ex.GetType().Name
                Dim we As WebException = TryCast(ex, WebException)
                If we IsNot Nothing Then genre &= " " & we.Status.ToString()
                If echecs <= 3 OrElse echecs Mod 20 = 0 Then Noter("coupure n° " & echecs & " (" & genre & "), nouvel essai")
                Attendre(If(echecs < 5, 3, 15))
            End Try
        End While
        Return -1
    End Function

    ' ------------------------------------------------------------------------------------------
    ' rtsp:// (Freebox) : VLC, sans fenetre
    ' ------------------------------------------------------------------------------------------

    Private Sub LierAuJob(p As Process)
        Try
            If _job = IntPtr.Zero Then
                _job = CreateJobObject(IntPtr.Zero, Nothing)
                Dim l As New ExtendedLimit()
                l.Basic.LimitFlags = &H2000UI          ' JOB_OBJECT_LIMIT_KILL_ON_JOB_CLOSE : VLC s'arrete avec ce programme, quelle qu'en soit la cause
                Dim taille As Integer = Marshal.SizeOf(GetType(ExtendedLimit))
                Dim ptr As IntPtr = Marshal.AllocHGlobal(taille)
                Try
                    Marshal.StructureToPtr(l, ptr, False)
                    SetInformationJobObject(_job, 9, ptr, taille)
                Finally
                    Marshal.FreeHGlobal(ptr)
                End Try
            End If
            AssignProcessToJobObject(_job, p.Handle)
        Catch ex As Exception
        End Try
    End Sub

    ''' <summary>Ce que VLC recoit : l'adresse, ou pour le tuner TNT (tnt://frequence/programme) « dvb-t:// » et ses options.</summary>
    Private Function ArgumentsVlc() As String
        If _adresse.StartsWith("tnt://", StringComparison.OrdinalIgnoreCase) Then
            Dim p As String() = _adresse.Substring(6).Split("/"c)
            If p.Length >= 2 Then Return """dvbt://"" "":dvb-frequency=" & p(0) & """ "":programs=" & p(1) & """ "":program=" & p(1) & """ "":dvb-caching=5000"""
        End If
        Return """" & _adresse & """"
    End Function

    ''' <summary>Sortie VLC : le flux tel quel ; pour le tuner TNT, seulement le programme choisi (sinon VLC peut garder le son d'une autre chaine du multiplex : constate le 08/12/2026).</summary>
    Private Function SortieVlc() As String
        If _adresse.StartsWith("tnt://", StringComparison.OrdinalIgnoreCase) Then
            Dim p As String() = _adresse.Substring(6).Split("/"c)
            If p.Length >= 2 Then Return ":sout=#duplicate{dst=std{access=file{append},mux=ts,dst='" & _fichier & "'},select=\""program=" & p(1) & "\""}"
        End If
        Return ":sout=#std{access=file{append},mux=ts,dst='" & _fichier & "'}"
    End Function

    Private Function CopierParVlc() As Integer
        If _vlc = "" OrElse Not File.Exists(_vlc) Then
            Noter("VLC introuvable")
            Return 5
        End If
        If _fichier.Contains("'"c) OrElse _fichier.Contains(""""c) Then
            Noter("le nom du dossier ne doit pas contenir d'apostrophe")
            Return 5
        End If
        Dim echecs As Integer = 0
        While Not Fini()
            If PlaceLibreMo(_fichier) < PlaceMiniMo Then
                Noter("disque presque plein, arret")
                Return 4
            End If
            ' Un VLC d'avant ecrit peut-etre encore dans ce fichier : on attend qu'il ait fini.
            Dim avantAttente As Long = TailleDuFichier(_fichier)
            Attendre(3)
            If TailleDuFichier(_fichier) > avantAttente Then
                Attendre(5)
                Continue While
            End If
            Dim reste As Integer = CInt(Math.Ceiling((_fin - Date.Now).TotalSeconds))
            If reste <= 0 Then Exit While
            Dim info As New ProcessStartInfo(_vlc) With {.UseShellExecute = False, .CreateNoWindow = True, .WindowStyle = ProcessWindowStyle.Hidden}
            info.Arguments = "-I dummy --dummy-quiet " & If(_adresse.StartsWith("tnt://", StringComparison.OrdinalIgnoreCase), "", "--no-video --no-audio ") & "--run-time=" & reste & " " & ArgumentsVlc() & " """ & SortieVlc() & """ vlc://quit"
            Try
                Using p As Process = Process.Start(info)
                    LierAuJob(p)
                    _vlcEnCours = p
                    Dim depart As Long = TailleDuFichier(_fichier)
                    Dim derniere As Long = depart
                    Dim vuLe As Date = Date.Now
                    While Not p.HasExited AndAlso Not Fini()
                        Thread.Sleep(1000)
                        Dim t As Long = TailleDuFichier(_fichier)
                        If t > derniere Then
                            Interlocked.Add(_octets, t - derniere)
                            derniere = t
                            vuLe = Date.Now
                            echecs = 0
                        ElseIf (Date.Now - vuLe).TotalSeconds > 20 Then
                            Exit While          ' rien pendant 20 s : arrete puis relance
                        End If
                    End While
                    Dim fin As Long = TailleDuFichier(_fichier)
                    If fin > derniere Then Interlocked.Add(_octets, fin - derniere)
                    If Not p.HasExited Then
                        Try
                            p.Kill()
                        Catch ex As Exception
                        End Try
                    End If
                    p.WaitForExit(3000)
                    _vlcEnCours = Nothing
                End Using
            Catch ex As Exception
                Noter("VLC non lance (" & ex.GetType().Name & ")")
            End Try
            If Fini() Then Exit While
            echecs += 1
            If echecs <= 3 OrElse echecs Mod 20 = 0 Then Noter("coupure n° " & echecs & " (plus rien reçu pendant 20 s), nouvel essai")
            Attendre(If(echecs < 5, 3, 15))
        End While
        Return -1
    End Function


    ''' <summary>Tuner TNT : les sorties normales de VLC restent vides avec cette cle (essais du 09/12/2026). VLC envoie donc le multiplex brut (demux dump) ;
    ''' ffmpeg ne garde que le programme choisi (image, tous ses sons, sous-titres) et l'ecrit a la suite du fichier.
    ''' Plusieurs enregistrements de chaines du meme multiplex en meme temps : le premier lance VLC et RELAIE le multiplex sur un port local (40000 + MHz) ;
    ''' les suivants s'y connectent. Si le premier s'arrete, un autre reprend la place (les clients se reconnectent).</summary>
    Private Function CopierTnt() As Integer
        Dim ffmpeg As String = ""
        If _vlc <> "" Then ffmpeg = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(_vlc), "..", "ffmpeg.exe"))
        If _vlc = "" OrElse Not File.Exists(_vlc) OrElse Not File.Exists(ffmpeg) Then
            Noter("VLC ou ffmpeg introuvable")
            Return 5
        End If
        Dim p As String() = _adresse.Substring(6).Split("/"c)
        Dim hz As Long = 0
        If p.Length < 2 OrElse Not Long.TryParse(p(0), hz) Then
            Noter("adresse TNT incomprehensible")
            Return 6
        End If
        Dim port As Integer = 40000 + CInt(hz \ 1000000L)
        Dim echecs As Integer = 0
        While Not Fini()
            If PlaceLibreMo(_fichier) < PlaceMiniMo Then
                Noter("disque presque plein, arret")
                Return 4
            End If
            Dim avantAttente As Long = TailleDuFichier(_fichier)
            Attendre(3)
            If TailleDuFichier(_fichier) > avantAttente Then
                Attendre(5)
                Continue While
            End If
            If _fin <= Date.Now Then Exit While
            Dim infoF As New ProcessStartInfo(ffmpeg) With {.UseShellExecute = False, .CreateNoWindow = True, .RedirectStandardInput = True, .RedirectStandardOutput = True, .RedirectStandardError = True}
            infoF.Arguments = "-hide_banner -loglevel error -fflags +discardcorrupt -f mpegts -i pipe:0 -map 0:p:" & p(1) & " -c copy -f mpegts pipe:1"
            Dim ecoute As TcpListener = Nothing
            Try
                ecoute = New TcpListener(IPAddress.Loopback, port)
                ecoute.ExclusiveAddressUse = True
                ecoute.Start()
            Catch ex As Exception
                ecoute = Nothing
            End Try
            Dim client As TcpClient = Nothing
            If ecoute Is Nothing Then
                Try
                    client = New TcpClient()
                    client.Connect(IPAddress.Loopback, port)
                Catch ex As Exception
                    If client IsNot Nothing Then client.Close()
                    client = Nothing
                    Attendre(2)
                    Continue While          ' (le relais a disparu entre-temps : on essaie de prendre sa place)
                End Try
            End If
            Dim pf As Process = Nothing
            Dim pv As Process = Nothing
            Dim abonnes As New List(Of AbonneTnt)
            Try
                pf = Process.Start(infoF)
                LierAuJob(pf)
                pf.BeginErrorReadLine()
                Dim ecrit As Boolean = True          ' (cet enregistrement-ci est encore en cours : sinon le relais continue pour les autres)
                Dim source As Stream = Nothing
                If ecoute IsNot Nothing Then
                    Noter("tuner TNT : ce programme lance VLC et relaie le multiplex (port " & port & ")")
                    Dim infoV As New ProcessStartInfo(_vlc) With {.UseShellExecute = False, .CreateNoWindow = True, .RedirectStandardOutput = True}
                    infoV.Arguments = "-I dummy --dummy-quiet ""dvbt://"" "":dvb-frequency=" & p(0) & """ "":demux=dump"" "":demuxdump-file=-"" "":dvb-caching=5000"""
                    pv = Process.Start(infoV)
                    LierAuJob(pv)
                    _vlcEnCours = pv
                    source = pv.StandardOutput.BaseStream
                    Dim ecouteLocale As TcpListener = ecoute
                    Task.Run(Sub()
                                 Try
                                     Do
                                         Dim c As TcpClient = ecouteLocale.AcceptTcpClient()
                                         SyncLock abonnes
                                             abonnes.Add(New AbonneTnt With {.Flux = c.GetStream()})
                                         End SyncLock
                                         Noter("un autre enregistrement du meme multiplex se connecte")
                                     Loop
                                 Catch ex As Exception
                                 End Try
                             End Sub)
                Else
                    Noter("tuner TNT : connecte au multiplex deja capte par un autre enregistrement")
                    source = client.GetStream()
                End If
                Dim pf2 As Process = pf
                Dim pompeEntree As Task = Task.Run(Sub()
                                                       Try
                                                           Dim tampon(65535) As Byte
                                                           Dim total As Long = 0
                                                           Dim n As Integer = source.Read(tampon, 0, tampon.Length)
                                                           Do While n > 0
                                                               If Volatile.Read(ecrit) Then pf2.StandardInput.BaseStream.Write(tampon, 0, n)
                                                               SyncLock abonnes
                                                                   For i As Integer = abonnes.Count - 1 To 0 Step -1
                                                                       Try
                                                                           Dim ab As AbonneTnt = abonnes(i)
                                                                           If ab.Saut < 0 Then ab.Saut = CInt((188 - (total Mod 188)) Mod 188)          ' (un nouvel abonne commence sur un paquet TS entier : sinon ffmpeg lit des horloges absurdes au debut, la duree du fichier est fausse)
                                                                           Dim sauter As Integer = Math.Min(ab.Saut, n)
                                                                           ab.Saut -= sauter
                                                                           If n > sauter Then ab.Flux.Write(tampon, sauter, n - sauter)
                                                                       Catch ex As Exception
                                                                           abonnes.RemoveAt(i)
                                                                       End Try
                                                                   Next
                                                               End SyncLock
                                                               total += n
                                                               n = source.Read(tampon, 0, tampon.Length)
                                                           Loop
                                                       Catch ex As Exception
                                                       End Try
                                                   End Sub)
                Dim pompeSortie As Task = Task.Run(Sub()
                                                       Try
                                                           Using f As New FileStream(_fichier, FileMode.Append, FileAccess.Write, FileShare.ReadWrite)
                                                               Dim tampon(65535) As Byte
                                                               Dim n As Integer = pf2.StandardOutput.BaseStream.Read(tampon, 0, tampon.Length)
                                                               Do While n > 0
                                                                   f.Write(tampon, 0, n)
                                                                   f.Flush()
                                                                   n = pf2.StandardOutput.BaseStream.Read(tampon, 0, tampon.Length)
                                                               Loop
                                                           End Using
                                                       Catch ex As Exception
                                                       End Try
                                                   End Sub)
                Dim depart As Long = TailleDuFichier(_fichier)
                Dim derniere As Long = depart
                Dim vuLe As Date = Date.Now
                While Not pompeEntree.IsCompleted AndAlso Not pf.HasExited AndAlso Not Fini()
                    Thread.Sleep(1000)
                    Dim t As Long = TailleDuFichier(_fichier)
                    If t > derniere Then
                        Interlocked.Add(_octets, t - derniere)
                        derniere = t
                        vuLe = Date.Now
                        echecs = 0
                    ElseIf (Date.Now - vuLe).TotalSeconds > If(derniere = depart, 40, 20) Then
                        Exit While          ' rien pendant 20 s (40 au demarrage) : tout est arrete puis relance
                    End If
                End While
                ' Cet enregistrement est fini : son ffmpeg s'arrete et le fichier est complete.
                Volatile.Write(ecrit, False)
                Try
                    pf.StandardInput.Close()
                Catch ex As Exception
                End Try
                If Not pf.WaitForExit(8000) Then
                    Try
                        pf.Kill()
                    Catch ex As Exception
                    End Try
                End If
                pompeSortie.Wait(5000)
                Dim fin As Long = TailleDuFichier(_fichier)
                If fin > derniere Then Interlocked.Add(_octets, fin - derniere)
                If Fini() Then RemuxerTnt(ffmpeg, _fichier)          ' (les horloges du flux TNT sautent parfois : la duree lue dans le fichier etait fausse, TF1 « 34 s » pour 5 min, 09/12/2026)
                ' Le relais reste actif tant qu'un autre enregistrement du meme multiplex s'y alimente (et que VLC tourne).
                If ecoute IsNot Nothing Then
                    If Fini() Then
                        Dim attenteMax As Date = Date.Now.AddSeconds(5)
                        While Not pv.HasExited AndAlso (Date.Now < attenteMax OrElse NbAbonnes(abonnes) > 0) AndAlso Not pompeEntree.IsCompleted
                            Thread.Sleep(1000)
                        End While
                    End If
                    Try
                        If Not pv.HasExited Then pv.Kill()
                    Catch ex As Exception
                    End Try
                    _vlcEnCours = Nothing
                End If
            Catch ex As Exception
                Noter("TNT : " & ex.GetType().Name & " " & ex.Message)
            Finally
                Try
                    If ecoute IsNot Nothing Then ecoute.Stop()
                Catch ex As Exception
                End Try
                Try
                    If client IsNot Nothing Then client.Close()
                Catch ex As Exception
                End Try
                SyncLock abonnes
                    For Each ab As AbonneTnt In abonnes
                        Try
                            ab.Flux.Close()
                        Catch ex As Exception
                        End Try
                    Next
                End SyncLock
            End Try
            If Fini() Then Exit While
            echecs += 1
            If echecs <= 3 OrElse echecs Mod 20 = 0 Then Noter("coupure n° " & echecs & " (plus rien reçu), nouvel essai")
            Attendre(If(echecs < 5, 3, 15))
        End While
        Return -1
    End Function

    ''' <summary>Fichier TNT fini : recopie sans recompression (quelques secondes) pour remettre des horloges propres, donc la vraie duree. Le fichier d'origine n'est remplace que si la copie est complete.</summary>
    Private Sub RemuxerTnt(ffmpeg As String, fichier As String)
        Dim temporaire As String = fichier & ".remux.ts"
        Try
            Dim avant As Long = TailleDuFichier(fichier)
            If avant <= 0 Then Return
            If File.Exists(temporaire) Then File.Delete(temporaire)
            Dim info As New ProcessStartInfo(ffmpeg) With {.UseShellExecute = False, .CreateNoWindow = True, .RedirectStandardError = True}
            info.Arguments = "-hide_banner -loglevel error -y -i """ & fichier & """ -map 0 -c copy -f mpegts """ & temporaire & """"
            Using p As Process = Process.Start(info)
                LierAuJob(p)
                p.BeginErrorReadLine()
                If Not p.WaitForExit(600000) Then
                    Try
                        p.Kill()
                    Catch ex As Exception
                    End Try
                End If
            End Using
            Dim apres As Long = TailleDuFichier(temporaire)
            If apres > avant * 0.9 AndAlso apres < avant * 1.1 Then
                File.Delete(fichier)
                File.Move(temporaire, fichier)
                Noter("fichier TNT recopie avec des horloges propres")
            Else
                Noter("recopie TNT non gardee (" & apres & " octets pour " & avant & ")")
            End If
        Catch ex As Exception
            Noter("recopie TNT impossible : " & ex.GetType().Name)
        Finally
            Try
                If File.Exists(temporaire) Then File.Delete(temporaire)
            Catch ex As Exception
            End Try
        End Try
    End Sub

    Private Class AbonneTnt
        Public Flux As NetworkStream
        Public Saut As Integer = -1          ' octets a ne pas envoyer pour commencer sur un paquet TS de 188 octets (-1 : pas encore calcule)
    End Class

    Private Function NbAbonnes(abonnes As List(Of AbonneTnt)) As Integer
        SyncLock abonnes
            Return abonnes.Count
        End SyncLock
    End Function
End Module
