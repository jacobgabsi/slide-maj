Option Strict On
Option Explicit On

Imports System.Globalization
Imports System.IO
Imports System.Security.Cryptography
Imports System.Text
Imports System.Threading.Tasks

''' <summary>Taches planifiees Windows des lignes « Enregistrement TV » / « Enregistrer &amp; Diffuser » (07/12/2026, Jacob : « meme si Slide est ferme l'enregistrement se fait quand meme »,
''' « Slide doit pouvoir arreter, supprimer ou modifier une tache planifiee »). Pour chaque ligne active, une tache « Slide Enregistrement &lt;id&gt; » lance SlideEnregistreur.exe (mode --tache)
''' chaque semaine aux jours et heures de la ligne (moins la marge « avant »), meme si Slide est ferme. La minuterie reste la seule source : tout changement de ligne (modifiee,
''' desactivee, supprimee) met les taches en accord, et toute tache « Slide Enregistrement » sans ligne est supprimee.
'''
''' L'adresse du flux (elle porte le compte IPTV) est dans un fichier CHIFFRE par Windows (DPAPI, session de l'utilisateur) dans %LocalAppData%\Slide\Enregistrements\taches : jamais en clair,
''' jamais dans la tache elle-meme, jamais dans le programme ni dans le journal. Les lignes « Géré par Slide lui-même » n'ont pas de tache. Pubs coupees en direct et copie complete :
''' faites par Slide seulement ; sans Slide, le fichier « brut » est enregistre.</summary>
Friend Module TachesEnregistrement

    Private Const Prefixe As String = "Slide Enregistrement "
    Private _derniere As String = Nothing          ' ce qui a ete mis en accord la derniere fois
    Private _vue As String = Nothing               ' ce qui a ete vu au tour precedent (2 tours identiques avant d'agir : pas de saisie a moitie faite)
    Private _enCours As Boolean

    Private Class Voulue
        Friend Id As String = ""
        Friend Chaine As String = ""
        Friend Adresse As String = ""
        Friend Dossier As String = ""
        Friend AvecDate As Boolean
        Friend SansPub As Boolean
        Friend Duree As Integer
        Friend Avant As Integer
        Friend Apres As Integer
        Friend Departs As New List(Of String)          ' « jour:HHmm » (lundi = 0)

        Friend Function Signature() As String
            Return Id & "|" & Chaine & "|" & Adresse & "|" & Dossier & "|" & AvecDate & "|" & SansPub & "|" & Duree & "|" & Avant & "|" & Apres & "|" & String.Join(";", Departs)
        End Function
    End Class

    Private Function DossierDesTaches() As String
        Return Path.Combine(EnregistrementTV.DossierPoste(), "taches")
    End Function

    ''' <summary>Appele toutes les 20 s par la minuterie : si les lignes ont change depuis la derniere mise en accord (et sont stables), les taches Windows sont refaites en tache de fond.</summary>
    Friend Sub Verifier()
        Try
            Dim voulues As List(Of Voulue) = Lister()
            Dim signature As String = String.Join("#", voulues.Select(Function(v) v.Signature()))
            If signature = _derniere Then
                _vue = signature
                Exit Sub
            End If
            If signature <> _vue Then
                _vue = signature
                Exit Sub
            End If
            If _enCours Then Exit Sub
            _enCours = True
            Task.Run(Sub()
                         Try
                             If Synchroniser(voulues) Then _derniere = signature
                         Catch ex As Exception
                             DiagLog("Taches enregistrement : " & ex.GetType().Name & " : " & ex.Message)
                         Finally
                             _enCours = False
                         End Try
                     End Sub)
        Catch ex As Exception
            DiagLog("Taches enregistrement : lignes non lues : " & ex.Message)
        End Try
    End Sub

    Private Function Lister() As List(Of Voulue)
        Dim liste As New Dictionary(Of String, Voulue)(StringComparer.OrdinalIgnoreCase)
        For Each ligne As Minuterie In LigneMinuterie.Cast(Of Minuterie)().ToList()
            If Not ligne.Actif OrElse Not EnregistrementTV.EstUnTypeDEnregistrement(Convert.ToString(ligne.Type)) Then Continue For
            If TableauTuya.Ignoree(ligne) Then Continue For
            Dim argument As String = Convert.ToString(ligne.Argument)
            If String.Equals(EnregistrementTV.Reglage(argument, "DansSlide"), "True", StringComparison.OrdinalIgnoreCase) Then Continue For
            Dim v As New Voulue With {
                .Adresse = EnregistrementTV.Reglage(argument, "Url"),
                .Chaine = EnregistrementTV.NomPourLeFichier(argument, Convert.ToString(ligne.Action)),
                .Dossier = EnregistrementTV.Reglage(argument, "Dossier"),
                .AvecDate = EnregistrementTV.AvecDateLigne(argument),
                .SansPub = String.Equals(EnregistrementTV.Reglage(argument, "SansPub"), "True", StringComparison.OrdinalIgnoreCase),
                .Duree = EnregistrementTV.DureeEnMinutes(Convert.ToString(ligne.Durée)),
                .Avant = EnregistrementTV.Minutes(argument, "Avant", EnregistrementTV.AvantParDefaut),
                .Apres = EnregistrementTV.Minutes(argument, "Apres", EnregistrementTV.ApresParDefaut)}
            If v.Adresse = "" OrElse v.Duree <= 0 Then Continue For
            If v.Dossier = "" Then v.Dossier = EnregistrementTV.DossierParDefaut()
            If EnregistrementTV.EstDiffusion(Convert.ToString(ligne.Type)) Then
                Dim hhmm As String = EnregistrementTV.Reglage(argument, "HeureEnr")
                Dim jour As Integer
                If hhmm.Length = 4 AndAlso Integer.TryParse(EnregistrementTV.Reglage(argument, "JourEnr"), jour) AndAlso jour >= 0 AndAlso jour <= 6 Then v.Departs.Add(jour & ":" & hhmm)
            Else
                Dim tri As String = Convert.ToString(ligne.Tri)
                If tri.Length >= 6 Then
                    For jour As Integer = 0 To 6
                        Dim code As String = Convert.ToString(RTConvert(tri, jour))
                        If code.Length >= 6 AndAlso code.StartsWith(jour.ToString("00")) Then v.Departs.Add(jour & ":" & code.Substring(2, 4))
                    Next
                End If
            End If
            If v.Departs.Count = 0 Then Continue For
            v.Id = EnregistrementTV.IdentifiantDe(Convert.ToString(ligne.Type) & "|" & v.Chaine & "|" & String.Join(";", v.Departs) & "|" & v.Dossier & "|" & v.Duree & "|" & v.Avant & "|" & v.Apres)
            liste(v.Id) = v
        Next
        Return liste.Values.OrderBy(Function(v) v.Id).ToList()
    End Function

    ''' <summary>Cree ou met a jour la tache de chaque ligne voulue, supprime les « Slide Enregistrement » qui n'ont plus de ligne. Vrai si tout est en accord.</summary>
    Private Function Synchroniser(voulues As List(Of Voulue)) As Boolean
        Dim exe As String = ""
        If voulues.Count > 0 Then
            exe = EnregistrementTV.CopieDeLEnregistreur()
            If exe = "" Then
                DiagLog("Taches enregistrement : SlideEnregistreur.exe introuvable, aucune tache")
                Return False
            End If
        End If
        Directory.CreateDirectory(DossierDesTaches())
        Dim ok As Boolean = True
        For Each v As Voulue In voulues
            Try
                Dim fichierTache As String = Path.Combine(DossierDesTaches(), v.Id & ".tache")
                Dim xml As String = Path.Combine(DossierDesTaches(), v.Id & ".xml")
                File.WriteAllBytes(fichierTache, ProtectedData.Protect(Encoding.UTF8.GetBytes(Contenu(v)), Encoding.UTF8.GetBytes("SlideEnregistreur"), DataProtectionScope.CurrentUser))
                File.WriteAllText(xml, DefinitionXml(v, exe, fichierTache), Encoding.Unicode)
                Dim sortie As String = ""
                If Executer({"/Create", "/TN", Prefixe & v.Id, "/XML", xml, "/F"}, sortie) <> 0 Then
                    ok = False
                    DiagLog("Taches enregistrement : tache non creee pour " & v.Chaine & " (" & sortie.Trim() & ")")
                Else
                    DiagLog("Taches enregistrement : tache planifiee pour " & v.Chaine & " (" & String.Join(", ", v.Departs) & ")")
                End If
            Catch ex As Exception
                ok = False
                DiagLog("Taches enregistrement : " & v.Chaine & " : " & ex.GetType().Name)
            End Try
        Next
        ' Les taches « Slide Enregistrement » qui n'ont plus de ligne.
        Dim liste As String = ""
        If Executer({"/Query", "/FO", "CSV", "/NH"}, liste) = 0 Then
            Dim voulus As New HashSet(Of String)(voulues.Select(Function(v) v.Id), StringComparer.OrdinalIgnoreCase)
            Dim dejaVus As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            For Each ligne As String In liste.Split({vbLf}, StringSplitOptions.RemoveEmptyEntries)
                Dim nom As String = ligne.Split(","c)(0).Trim().Trim(""""c).TrimStart("\"c)
                If Not nom.StartsWith(Prefixe, StringComparison.OrdinalIgnoreCase) Then Continue For
                Dim id As String = nom.Substring(Prefixe.Length).Trim()
                If voulus.Contains(id) OrElse Not dejaVus.Add(nom) Then Continue For          ' (une ligne par declencheur dans la liste : un seul essai par tache)
                Dim s As String = ""
                If Executer({"/Delete", "/TN", nom, "/F"}, s) = 0 Then
                    DiagLog("Taches enregistrement : tache supprimee (plus de ligne) : " & id)
                    For Each ext As String In {".tache", ".xml"}
                        Try
                            File.Delete(Path.Combine(DossierDesTaches(), id & ext))
                        Catch ex As Exception
                        End Try
                    Next
                Else
                    ok = False
                End If
            Next
        Else
            ok = False
        End If
        Return ok
    End Function

    Private Function Contenu(v As Voulue) As String
        Return "adresse=" & v.Adresse & vbLf & "chaine=" & v.Chaine & vbLf & "dossier=" & v.Dossier & vbLf & "avecDate=" & If(v.AvecDate, 1, 0) & vbLf & "sansPub=" & If(v.SansPub, 1, 0) & vbLf &
               "duree=" & v.Duree & vbLf & "avant=" & v.Avant & vbLf & "apres=" & v.Apres & vbLf & "departs=" & String.Join(";", v.Departs) & vbLf
    End Function

    Private Function Echapper(texte As String) As String
        Return System.Security.SecurityElement.Escape(texte)
    End Function

    ''' <summary>Definition de la tache : un declencheur hebdomadaire par jour de depart (heure - marge « avant »), reveil du PC, sur batterie aussi, rattrapage si le PC etait eteint, sans fenetre.</summary>
    Private Function DefinitionXml(v As Voulue, exe As String, fichierTache As String) As String
        Dim lundi As Date = Date.Today.AddDays(-((CInt(Date.Today.DayOfWeek) + 6) Mod 7))
        Dim declencheurs As New StringBuilder()
        For Each d As String In v.Departs
            Dim p As String() = d.Split(":"c)
            Dim debut As Date = lundi.AddDays(CInt(p(0))).AddHours(CInt(p(1).Substring(0, 2))).AddMinutes(CInt(p(1).Substring(2, 2)) - v.Avant)
            declencheurs.Append("<CalendarTrigger><StartBoundary>").Append(debut.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture)).Append("</StartBoundary><Enabled>true</Enabled>")
            declencheurs.Append("<ScheduleByWeek><DaysOfWeek><").Append(debut.DayOfWeek.ToString()).Append("/></DaysOfWeek><WeeksInterval>1</WeeksInterval></ScheduleByWeek></CalendarTrigger>")
        Next
        Dim arguments As String = "--tache """ & fichierTache & """ --etat """ & EnregistrementTV.DossierEtatEnregistreur() & """ --vlc """ & Path.Combine(AppPath, "data", "VLC", "vlc.exe") & """ --ua """ & Header & """"
        Return "<?xml version=""1.0"" encoding=""UTF-16""?>" & vbCrLf &
               "<Task version=""1.4"" xmlns=""http://schemas.microsoft.com/windows/2004/02/mit/task"">" &
               "<RegistrationInfo><Description>Slide : enregistrement TV de la ligne « " & Echapper(v.Chaine) & " » (cree et gere par Slide : ne pas modifier a la main)</Description></RegistrationInfo>" &
               "<Triggers>" & declencheurs.ToString() & "</Triggers>" &
               "<Principals><Principal id=""Author""><LogonType>InteractiveToken</LogonType><RunLevel>LeastPrivilege</RunLevel></Principal></Principals>" &
               "<Settings><MultipleInstancesPolicy>IgnoreNew</MultipleInstancesPolicy><DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries><StopIfGoingOnBatteries>false</StopIfGoingOnBatteries>" &
               "<AllowHardTerminate>true</AllowHardTerminate><StartWhenAvailable>true</StartWhenAvailable><RunOnlyIfNetworkAvailable>false</RunOnlyIfNetworkAvailable><AllowStartOnDemand>true</AllowStartOnDemand>" &
               "<Enabled>true</Enabled><Hidden>true</Hidden><WakeToRun>true</WakeToRun><ExecutionTimeLimit>PT14H</ExecutionTimeLimit><Priority>7</Priority></Settings>" &
               "<Actions Context=""Author""><Exec><Command>" & Echapper(exe) & "</Command><Arguments>" & Echapper(arguments) & "</Arguments></Exec></Actions></Task>"
    End Function

    Private Function Executer(arguments As String(), ByRef sortie As String) As Integer
        Dim info As New ProcessStartInfo("schtasks.exe") With {.UseShellExecute = False, .CreateNoWindow = True, .RedirectStandardOutput = True, .RedirectStandardError = True}
        For Each a As String In arguments
            info.ArgumentList.Add(a)
        Next
        Using p As Process = Process.Start(info)
            Dim texte As String = p.StandardOutput.ReadToEnd() & p.StandardError.ReadToEnd()
            If Not p.WaitForExit(30000) Then
                Try
                    p.Kill()
                Catch ex As Exception
                End Try
                sortie = "delai depasse"
                Return -1
            End If
            sortie = texte
            Return p.ExitCode
        End Using
    End Function

End Module
