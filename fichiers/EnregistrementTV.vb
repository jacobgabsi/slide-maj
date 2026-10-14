Option Strict On
Option Explicit On

Imports System.Globalization
Imports System.IO
Imports System.Net.Http
Imports System.Threading

''' <summary>Type « Enregistrement TV » de la minuterie (05/12/2026 : « enregistrer des emissions de tv en direct grace a mon iptv » et les revoir avant la fin).
''' La chaine IPTV de la ligne est recopiee telle quelle dans un fichier .ts, en tache de fond, sans image ni son et sans rien arreter. Le fichier se lit comme un
''' film pendant qu'il grandit. La minuterie elle-meme est la memoire : tant que l'heure est dans la plage d'une ligne, son enregistrement doit tourner ; apres une
''' relance de Slide il reprend dans le meme fichier. L'adresse de la chaine (elle porte le compte) n'est jamais ecrite dans le journal ni dans un fichier de plus.</summary>
Friend Module EnregistrementTV

    Friend Const TypeMinuterie As String = "Enregistrement TV"
    ''' <summary>Meme enregistrement, et en plus la chaine est diffusee a l'ecran a l'heure de la ligne, pendant qu'elle s'enregistre (07/12/2026 : « enregistre et diffuse a l'heure indiquee »).</summary>
    Friend Const TypeDiffusion As String = "Enregistrer & Diffuser"

    Friend Function EstDiffusion(type As String) As Boolean
        Return String.Equals(If(type, "").Trim(), TypeDiffusion, StringComparison.OrdinalIgnoreCase)
    End Function

    Friend Function EstUnTypeDEnregistrement(type As String) As Boolean
        Return String.Equals(If(type, "").Trim(), TypeMinuterie, StringComparison.OrdinalIgnoreCase) OrElse EstDiffusion(type)
    End Function
    Friend Const AvantParDefaut As Integer = 0
    Friend Const ApresParDefaut As Integer = 0
    Private Const PlaceMiniMo As Long = 1000          ' (disque presque plein : l'enregistrement s'arrete)

    Private Class Travail
        Friend Chaine As String = ""
        Friend Fichier As String = ""
        Friend Adresse As String = ""
        Friend FinLe As Date
        Friend SansPub As Boolean
        Friend GarderCopie As Boolean
        Friend DansSlide As Boolean                         ' la copie du flux est faite par Slide lui-meme (sinon : par SlideEnregistreur, programme a part)
        Friend Final As String = ""                         ' le fichier que l'on regarde ; Fichier = ou la chaine est ecrite (le « brut » si les pubs sont coupees en direct)
        Friend Nettoyage As Thread
        Friend DeLaMinuterie As Boolean
        Friend Signature As String = ""
        Friend Divergences As Integer
        Friend DerniereDivergence As Date
        Friend FinAttendue As Long                          ' nouvelle fin envoyee a l'enregistreur (ticks), 0 = rien a verifier
        Friend FinVerifieeA As Date
        Friend Fini As Boolean
        Friend Reussi As Boolean
        Friend TriDiffusion As String = ""                  ' ligne « Enregistrer & Diffuser » : son jour + heure de diffusion (code tri), pour les infos du « REC »
        Friend Abandon As Boolean                           ' « Supprimer » : le nettoyage des pubs s'arrete sans rien ecrire (le fichier va a la corbeille)
        Friend SeekSurLaSortie As Boolean                   ' le brut a des sauts d'horodatage : « -ss » apres l'entree
        Friend Ffmpeg As Process                            ' le ffmpeg du morceau en cours de recopie (arrete par ArreterEtSupprimer)
        Friend ReadOnly Annulation As New CancellationTokenSource()
    End Class

    Private ReadOnly _verrou As New Object
    Private ReadOnly _enCours As New Dictionary(Of String, Travail)(StringComparer.OrdinalIgnoreCase)
    Private _horloge As System.Windows.Forms.Timer

    Friend Function DossierParDefaut() As String
        Return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos), "Enregistrements TV")
    End Function

    ' Propre a ce PC (hors de data\, jamais publie) : le dernier dossier choisi et les enregistrements arretes a la main.
    Friend Function DossierPoste() As String
        Return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Slide", "Enregistrements")
    End Function

    Friend Property DernierDossier As String
        Get
            Try
                Dim f As String = Path.Combine(DossierPoste(), "dossier.txt")
                If File.Exists(f) Then
                    Dim d As String = File.ReadAllText(f).Trim()
                    If d <> "" Then Return d
                End If
            Catch ex As Exception
            End Try
            Return DossierParDefaut()
        End Get
        Set(value As String)
            Try
                Directory.CreateDirectory(DossierPoste())
                File.WriteAllText(Path.Combine(DossierPoste(), "dossier.txt"), value)
            Catch ex As Exception
                DiagLog("Enregistrement TV : dossier non retenu : " & ex.Message)
            End Try
        End Set
    End Property

    Private Function FichierDesArretes() As String
        Return Path.Combine(DossierPoste(), "arretes.txt")
    End Function

    ' Les enregistrements a regarder sans les publicites (case de la ligne).
    Private Function FichierSansPub() As String
        Return Path.Combine(DossierPoste(), "sanspub.txt")
    End Function

    Friend Function SansPubs(fichier As String) As Boolean
        Return EstNote(FichierSansPub(), fichier)
    End Function

    Private Sub Noter(liste As String, fichier As String)
        Try
            If EstNote(liste, fichier) Then Exit Sub
            Directory.CreateDirectory(DossierPoste())
            Dim gardes As List(Of String) = If(File.Exists(liste), File.ReadAllLines(liste).TakeLast(200).ToList(), New List(Of String))
            gardes.Add(fichier)
            File.WriteAllLines(liste, gardes)
        Catch ex As Exception
            DiagLog("Enregistrement TV : choix non retenu : " & ex.Message)
        End Try
    End Sub

    Private Function EstNote(liste As String, fichier As String) As Boolean
        Try
            Return File.Exists(liste) AndAlso File.ReadAllLines(liste).Contains(fichier, StringComparer.OrdinalIgnoreCase)
        Catch ex As Exception
            Return False
        End Try
    End Function

    Private Function ArreteALaMain(fichier As String) As Boolean
        Try
            Return EstNote(FichierDesArretes(), fichier)
        Catch ex As Exception
            Return False
        End Try
    End Function

    ''' <summary>Au lancement de Slide : la minuterie est regardee toutes les 20 secondes.</summary>
    Friend Sub Demarrer()
        If _horloge IsNot Nothing Then Exit Sub
        _horloge = New System.Windows.Forms.Timer With {.Interval = 20000}
        AddHandler _horloge.Tick, Sub() VerifierLaMinuterie(Date.Now)
        _horloge.Start()
        ' Une verification de plus a chaque changement de minute : un enregistrement part a la minute pile (tache planifiee) et son message « Enregistrement de... » doit
        ' s'afficher tout de suite, pas jusqu'a 20 secondes plus tard (signale le 09/12/2026).
        _minuteVue = Date.Now.Minute
        _horlogeMinute = New System.Windows.Forms.Timer With {.Interval = 1000}
        AddHandler _horlogeMinute.Tick, Sub()
                                            If Date.Now.Minute <> _minuteVue Then
                                                _minuteVue = Date.Now.Minute
                                                VerifierLaMinuterie(Date.Now)
                                            End If
                                        End Sub
        _horlogeMinute.Start()
        _prochaineReprise = Date.Now.AddSeconds(60)
    End Sub

    Private _prochaineReprise As Date = Date.MaxValue
    Private _horlogeMinute As System.Windows.Forms.Timer
    Private _minuteVue As Integer

    ''' <summary>Nettoyage des pubs interrompu (Slide ferme ou arrete avant la fin du fichier sans pub, 08/12/2026) : un fichier « (brut) » reste seul, sans enregistreur ni travail en cours.
    ''' Slide le retrouve (une seule fois, 1 minute apres son lancement) et refait le fichier sans pub depuis le brut, qui n'est jamais modifie. Marche aussi pour un enregistrement fait
    ''' par la tache planifiee Windows pendant que Slide etait ferme. La copie complete est gardee si la ligne le demande, et aussi quand aucune ligne ne correspond (prudence).</summary>
    Private Sub ReprendreLesNettoyages(maintenant As Date)
        Try
            Dim dossiers As New Dictionary(Of String, List(Of Tuple(Of String, Boolean)))(StringComparer.OrdinalIgnoreCase)
            dossiers(DossierParDefaut()) = New List(Of Tuple(Of String, Boolean))
            If Not dossiers.ContainsKey(DernierDossier) Then dossiers(DernierDossier) = New List(Of Tuple(Of String, Boolean))
            For Each ligne As Minuterie In LigneMinuterie.Cast(Of Minuterie)().ToList()
                If Not EstUnTypeDEnregistrement(Convert.ToString(ligne.Type)) Then Continue For
                Dim argument As String = Convert.ToString(ligne.Argument)
                If Not String.Equals(Reglage(argument, "SansPub"), "True", StringComparison.OrdinalIgnoreCase) Then Continue For
                Dim dossier As String = Reglage(argument, "Dossier")
                If dossier = "" Then dossier = DossierParDefaut()
                If Not dossiers.ContainsKey(dossier) Then dossiers(dossier) = New List(Of Tuple(Of String, Boolean))
                Dim base As String = Path.GetFileNameWithoutExtension(NomDeFichier(NomPourLeFichier(argument, Convert.ToString(ligne.Action)), maintenant, False))
                dossiers(dossier).Add(Tuple.Create(base, String.Equals(Reglage(argument, "Copie"), "True", StringComparison.OrdinalIgnoreCase)))
            Next
            For Each paire In dossiers
                If Not Directory.Exists(paire.Key) Then Continue For
                For Each brut As String In Directory.GetFiles(paire.Key, "*" & SuffixeBrut & ".ts")
                    Dim nomBrut As String = Path.GetFileNameWithoutExtension(brut)
                    Dim nom As String = nomBrut.Substring(0, nomBrut.Length - SuffixeBrut.Length)
                    Dim final As String = Path.Combine(paire.Key, nom & ".ts")
                    If TailleDuFichier(brut) < 1000000L Then Continue For
                    If PubsRetirees(final) Then Continue For
                    ' Une ligne de la minuterie connait ce fichier : son heure de fin est connue, et si l'enregistrement etait encore dans sa plage, la minuterie l'aurait deja repris (_enCours) :
                    ' le nettoyage se fait donc tout de suite. Sans ligne, un brut ecrit depuis moins de 3 minutes est peut-etre encore en cours : on n'y touche pas.
                    Dim connu As Boolean = paire.Value.Any(Function(x) String.Equals(nom, x.Item1, StringComparison.OrdinalIgnoreCase) OrElse nom.StartsWith(x.Item1 & " ", StringComparison.OrdinalIgnoreCase))
                    If Not connu AndAlso File.GetLastWriteTime(brut) > maintenant.AddMinutes(-3) Then Continue For
                    SyncLock _verrou
                        If _enCours.ContainsKey(final) Then Continue For
                    End SyncLock
                    Dim enregistreur As Process = RetrouverEnregistreur(IdentifiantDe(final))
                    If enregistreur IsNot Nothing Then
                        enregistreur.Dispose()
                        Continue For
                    End If
                    Dim garder As Boolean = True
                    For Each l In paire.Value
                        If String.Equals(nom, l.Item1, StringComparison.OrdinalIgnoreCase) OrElse nom.StartsWith(l.Item1 & " ", StringComparison.OrdinalIgnoreCase) Then
                            garder = l.Item2
                            Exit For
                        End If
                    Next
                    Dim travail As Travail
                    SyncLock _verrou
                        If _enCours.ContainsKey(final) Then Continue For
                        travail = New Travail With {.Chaine = nom, .Fichier = brut, .Final = final, .FinLe = maintenant, .SansPub = True, .GarderCopie = garder, .Fini = True}
                        _enCours(final) = travail
                    End SyncLock
                    DiagLog("Enregistrement TV : nettoyage des pubs interrompu, repris : " & brut & " -> " & final)
                    travail.Nettoyage = New Thread(Sub() NettoyerEnDirect(travail)) With {.IsBackground = True, .Name = "EnregistrementTV pubs (reprise)"}
                    travail.Nettoyage.Start()
                    Dim suite As New Thread(Sub()
                                                Try
                                                    travail.Nettoyage.Join()
                                                    ApresLeNettoyage(travail)
                                                Catch ex As Exception
                                                    DiagLog("Enregistrement TV : reprise du nettoyage impossible : " & ex.Message)
                                                Finally
                                                    SyncLock _verrou
                                                        _enCours.Remove(final)
                                                    End SyncLock
                                                End Try
                                            End Sub) With {.IsBackground = True, .Name = "EnregistrementTV pubs (reprise, fin)"}
                    suite.Start()
                Next
            Next
        Catch ex As Exception
            DiagLog("Enregistrement TV : reprise des nettoyages impossible : " & ex.Message)
        End Try
    End Sub

    Friend Function Reglage(argument As String, nom As String) As String
        Return Convert.ToString(Arg(nom, argument)).Trim()
    End Function

    Friend Function Minutes(argument As String, nom As String, defaut As Integer) As Integer
        Dim v As Integer
        If Integer.TryParse(Reglage(argument, nom), v) AndAlso v >= 0 AndAlso v <= 180 Then Return v
        Return defaut
    End Function

    ''' <summary>Duree « HH:mm:ss » de la ligne, en minutes (0 : illisible).</summary>
    Friend Function DureeEnMinutes(texte As String) As Integer
        Dim t As TimeSpan
        If TimeSpan.TryParseExact(If(texte, "").Trim(), New String() {"hh\:mm\:ss", "h\:mm\:ss", "hh\:mm", "h\:mm"}, CultureInfo.InvariantCulture, t) Then Return CInt(Math.Ceiling(t.TotalMinutes))
        Return 0
    End Function

    Friend Function NomDeFichier(chaine As String, debut As Date, Optional avecDate As Boolean = True) As String
        Dim propre As String = String.Join(" ", If(chaine, "").Replace("'", "").Split(Path.GetInvalidFileNameChars(), StringSplitOptions.RemoveEmptyEntries)).Trim()
        If propre.Length > 60 Then propre = propre.Substring(0, 60).Trim()
        If propre = "" Then propre = "Chaine"
        Return propre & If(avecDate, " " & debut.ToString("yyyy-MM-dd HH'h'mm", CultureInfo.InvariantCulture), "") & ".ts"
    End Function

    ''' <summary>L'heure de depart de la ligne (jour + heure : <paramref name="tri"/>) dont la plage « depart - avant ... depart + duree + apres » contient maintenant.</summary>
    Friend Function DepartEnCours(tri As String, duree As Integer, avant As Integer, apres As Integer, maintenant As Date) As Date?
        Dim minuteRonde As Date = maintenant.Date.AddHours(maintenant.Hour).AddMinutes(maintenant.Minute)
        For k As Integer = avant To -(duree + apres - 1) Step -1
            Dim depart As Date = minuteRonde.AddMinutes(k)
            Dim jour As Integer = (CInt(depart.DayOfWeek) + 6) Mod 7          ' lundi = 0
            If Convert.ToString(RTConvert(tri, jour)) = jour.ToString("00") & depart.ToString("HHmm") Then Return depart
        Next
        Return Nothing
    End Function

    Private ReadOnly _annonces As New List(Of String)

    ''' <summary>Plusieurs enregistrements qui partent a la meme heure : un seul message les regroupe tous (au lieu d'un message apres l'autre).</summary>
    Private Sub AfficherLesAnnonces()
        Dim textes As String()
        SyncLock _annonces
            If _annonces.Count = 0 Then Return
            textes = _annonces.ToArray()
            _annonces.Clear()
        End SyncLock
        Try
            MessageEcran(String.Join(vbCrLf & vbCrLf, textes), 2 * (5 + textes.Length), "Minuterie")
        Catch ex As Exception
        End Try
    End Sub

    ''' <summary>Pour chaque ligne active : une de ses heures de depart tombe-t-elle entre « maintenant - duree - marge de fin » et « maintenant + marge de debut » ?
    ''' (Slide lance en retard ou relance : l'enregistrement part ou reprend quand meme.) Ligne « Enregistrer &amp; Diffuser » : le depart est la date et l'heure choisies dans la fenetre
    ''' (une seule fois) ; la colonne Heure de cette ligne est l'heure de la diffusion (voir Diffuser).</summary>
    Friend Sub VerifierLaMinuterie(maintenant As Date, Optional apresValidation As Boolean = False)
        Try
            Dim attendus As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
            For Each ligne As Minuterie In LigneMinuterie.Cast(Of Minuterie)().ToList()
                If Not ligne.Actif OrElse Not EstUnTypeDEnregistrement(Convert.ToString(ligne.Type)) Then Continue For
                If TableauTuya.Ignoree(ligne) Then Continue For
                Dim diffusion As Boolean = EstDiffusion(Convert.ToString(ligne.Type))
                Dim argument As String = Convert.ToString(ligne.Argument)
                Dim adresse As String = Reglage(argument, "Url")
                Dim duree As Integer = DureeEnMinutes(Convert.ToString(ligne.Durée))
                If adresse = "" OrElse duree <= 0 Then Continue For
                Dim avant As Integer = Minutes(argument, "Avant", AvantParDefaut)
                Dim apres As Integer = Minutes(argument, "Apres", ApresParDefaut)
                Dim trouve As Date?
                If diffusion Then
                    Dim debutLigne As Date? = DebutPourLaLigne(argument, maintenant, False, duree, apres)
                    If Not debutLigne.HasValue OrElse maintenant < debutLigne.Value.AddMinutes(-avant) Then Continue For
                    trouve = debutLigne
                Else
                    trouve = DepartEnCours(Convert.ToString(ligne.Tri), duree, avant, apres, maintenant)
                    If Not trouve.HasValue OrElse SautDuJour.EstSautee(ligne) Then Continue For
                End If
                Dim dossier As String = Reglage(argument, "Dossier")
                If dossier = "" Then dossier = DossierParDefaut()
                Dim fin As Date = trouve.Value.AddMinutes(duree + apres)
                If maintenant < fin Then
                    Dim fichierLigne As String = Path.Combine(dossier, NomDeFichier(NomPourLeFichier(argument, Convert.ToString(ligne.Action)), trouve.Value, AvecDateLigne(argument)))
                    Dim sansPubLigne As Boolean = String.Equals(Reglage(argument, "SansPub"), "True", StringComparison.OrdinalIgnoreCase)
                    Dim copieLigne As Boolean = String.Equals(Reglage(argument, "Copie"), "True", StringComparison.OrdinalIgnoreCase)
                    Dim dansSlideLigne As Boolean = String.Equals(Reglage(argument, "DansSlide"), "True", StringComparison.OrdinalIgnoreCase)
                    Dim signature As String = Convert.ToString(ligne.Action) & "|" & adresse & "|" & fin.Ticks & "|" & sansPubLigne & "|" & copieLigne & "|" & dansSlideLigne
                    attendus(fichierLigne) = signature
                    If Not AvecDateLigne(argument) Then RemplacerAncienFichier(fichierLigne, trouve.Value, avant)
                    Lancer(Convert.ToString(ligne.Action), adresse, fichierLigne, fin, sansPub:=sansPubLigne, garderCopie:=copieLigne, dansSlide:=dansSlideLigne, signature:=signature, diffusionLe:=If(diffusion, ProchaineDiffusion(Convert.ToString(ligne.Tri), maintenant), CType(Nothing, Date?)), triDiffusion:=If(diffusion, Convert.ToString(ligne.Tri), ""))
                End If
            Next
            ArreterCeQuiNEstPlusVoulu(attendus, apresValidation)
            AfficherLesAnnonces()
            If maintenant >= _prochaineReprise Then
                _prochaineReprise = Date.MaxValue          ' (une seule fois, au lancement de Slide)
                ReprendreLesNettoyages(maintenant)
            End If
            TachesEnregistrement.Verifier()
        Catch ex As Exception
            DiagLog("Enregistrement TV : minuterie non lue : " & ex.Message)
        End Try
    End Sub

    ''' <summary>Une ligne modifiee (ou desactivee, supprimee) pendant qu'elle enregistre : l'enregistrement lance par la minuterie qui ne correspond plus a aucune ligne est arrete (apres 2 controles de suite,
    ''' 40 s, pour ne pas couper sur une saisie a moitie faite) ; la minuterie relance alors tout de suite avec les nouveaux reglages (meme fichier : il est repris, sinon un autre fichier).</summary>
    Private Sub ArreterCeQuiNEstPlusVoulu(attendus As Dictionary(Of String, String), apresValidation As Boolean)
        SyncLock _verrou
            For Each t As Travail In _enCours.Values
                If Not t.DeLaMinuterie Then Continue For
                ' Une nouvelle fin envoyee a l'enregistreur : on verifie qu'il l'a prise (un ancien enregistreur ne lit pas le fichier « .fin » : retour a l'arret + reprise).
                If t.FinAttendue <> 0 AndAlso Date.Now >= t.FinVerifieeA Then
                    Dim prise As Boolean = (LireFinDeLEtat(IdentifiantDe(t.Final)) = t.FinAttendue)
                    t.FinAttendue = 0
                    If Not prise AndAlso Not t.Annulation.IsCancellationRequested Then
                        DiagLog("Enregistrement TV : l'enregistreur ne prend pas la nouvelle fin, arret et reprise de " & t.Chaine)
                        t.Annulation.Cancel()
                    End If
                End If
                Dim voulu As String = Nothing
                If attendus.TryGetValue(t.Final, voulu) AndAlso voulu = t.Signature Then
                    t.Divergences = 0
                ElseIf voulu IsNot Nothing AndAlso SignatureSansFin(voulu) = SignatureSansFin(t.Signature) AndAlso Not t.Annulation.IsCancellationRequested Then
                    ' Seule la fin a change (heure de fin ou duree) : l'enregistrement continue, il s'arrete a la nouvelle heure.
                    Dim nouvelleFin As Long = FinDeLaSignature(voulu)
                    If nouvelleFin > 0 Then
                        t.Divergences = 0
                        t.FinLe = New Date(nouvelleFin)
                        t.Signature = voulu
                        If Not t.DansSlide Then
                            Try
                                File.WriteAllText(FichierEtatEnregistreur(IdentifiantDe(t.Final), ".fin"), nouvelleFin.ToString(CultureInfo.InvariantCulture))
                                t.FinAttendue = nouvelleFin
                                t.FinVerifieeA = Date.Now.AddSeconds(15)
                            Catch ex As Exception
                                DiagLog("Enregistrement TV : nouvelle fin non transmise a l'enregistreur (" & ex.Message & ")")
                            End Try
                        End If
                        DiagLog("Enregistrement TV : nouvelle heure de fin " & t.FinLe.ToString("HH:mm") & " pour " & t.Chaine & " (l'enregistrement continue)")
                    End If
                Else
                    ' Fenetre Option ouverte (ou en cours de fermeture) : la liste des lignes est relue / reecrite, elle peut etre incomplete un instant : on ne coupe rien
                    ' (09/12/2026 : TF1 coupe puis relance toutes les 20 s pendant que Jacob ouvrait les Options). Seul le OK des Options (apresValidation) tranche tout de suite.
                    If Not apresValidation AndAlso Application.OpenForms.OfType(Of Form4)().Any() Then Continue For
                    ' (10.207) Heure de fin passee : la ligne n'est plus « attendue », c'est normal. L'enregistreur finit tout seul ; l'arreter ici le tuait en pleine recopie
                    ' du fichier TNT (restes « .remux.ts », 09/12/2026 a 21:20). Au-dela de 15 minutes, il est considere bloque et arrete.
                    If voulu Is Nothing AndAlso Date.Now >= t.FinLe AndAlso Date.Now < t.FinLe.AddMinutes(15) Then Continue For
                    ' Deux controles espaces d'au moins 15 s, jamais deux de suite dans la meme seconde.
                    If Not apresValidation AndAlso (Date.Now - t.DerniereDivergence).TotalSeconds < 15 Then Continue For
                    t.DerniereDivergence = Date.Now
                    t.Divergences += 1
                    DiagnostiquerLesLignes(Date.Now, attendus, voulu, t)
                    If voulu Is Nothing AndAlso apresValidation Then t.Divergences = 2          ' (ligne supprimee ou desactivee dans les Options : arret immediat)
                    If t.Divergences = 2 AndAlso Not t.Annulation.IsCancellationRequested Then
                        DiagLog("Enregistrement TV : la ligne a change, arret de " & t.Chaine & " (" & t.Final & ")")
                        t.Annulation.Cancel()
                    End If
                End If
            Next
        End SyncLock
    End Sub

    ''' <summary>Trace de diagnostic : pourquoi une ligne d'enregistrement n'est plus « attendue » (une ligne par ligne de la minuterie de type enregistrement).</summary>
    Private Sub DiagnostiquerLesLignes(maintenant As Date, attendus As Dictionary(Of String, String), voulu As String, t As Travail)
        Try
            DiagLog("Enregistrement TV : controle " & t.Divergences & " de " & t.Chaine & " : attendu=" & If(voulu, "aucune ligne") & " | en cours=" & t.Signature & " | cles attendues=" & String.Join(" ; ", attendus.Keys))
            For Each ligne As Minuterie In LigneMinuterie.Cast(Of Minuterie)().ToList()
                If Not EstUnTypeDEnregistrement(Convert.ToString(ligne.Type)) Then Continue For
                Dim argument As String = Convert.ToString(ligne.Argument)
                Dim depart As Date? = DepartEnCours(Convert.ToString(ligne.Tri), DureeEnMinutes(Convert.ToString(ligne.Durée)), Minutes(argument, "Avant", AvantParDefaut), Minutes(argument, "Apres", ApresParDefaut), maintenant)
                DiagLog("Enregistrement TV :   ligne " & Convert.ToString(ligne.Action) & " actif=" & ligne.Actif & " tri=" & Convert.ToString(ligne.Tri) & " ignoree=" & TableauTuya.Ignoree(ligne) & " sautee=" & SautDuJour.EstSautee(ligne) &
                        " adresse=" & (Reglage(argument, "Url") <> "") & " duree=" & DureeEnMinutes(Convert.ToString(ligne.Durée)) & " depart=" & If(depart.HasValue, depart.Value.ToString("HH:mm"), "aucun"))
            Next
        Catch ex As Exception
            DiagLog("Enregistrement TV : diagnostic impossible : " & ex.Message)
        End Try
    End Sub

    ''' <summary>La signature d'un enregistrement sans son heure de fin (3e element) : deux signatures egales hors fin = seule la fin a change.</summary>
    Private Function SignatureSansFin(signature As String) As String
        Dim p As String() = If(signature, "").Split("|"c)
        If p.Length > 2 Then p(2) = ""
        Return String.Join("|", p)
    End Function

    Private Function FinDeLaSignature(signature As String) As Long
        Dim p As String() = If(signature, "").Split("|"c)
        Dim ticks As Long
        If p.Length > 2 AndAlso Long.TryParse(p(2), NumberStyles.Integer, CultureInfo.InvariantCulture, ticks) Then Return ticks
        Return 0
    End Function

    ''' <summary>La fin (ticks) que l'enregistreur annonce dans son fichier d'etat (0 : illisible).</summary>
    Private Function LireFinDeLEtat(id As String) As Long
        Try
            For Each ligne As String In File.ReadAllLines(FichierEtatEnregistreur(id, ".etat"))
                If ligne.StartsWith("fin=", StringComparison.OrdinalIgnoreCase) Then
                    Dim ticks As Long
                    If Long.TryParse(ligne.Substring(4).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, ticks) Then Return ticks
                End If
            Next
        Catch ex As Exception
        End Try
        Return 0
    End Function

    Private Const FormatDebut As String = "yyyyMMddHHmm"

    ''' <summary>Le nom du fichier porte-t-il la date de depart ? Reglage « Date » de la ligne (absent = oui, comme avant la case « Ajouter la date au nom »).</summary>
    Friend Function AvecDateLigne(argument As String) As Boolean
        Return Not String.Equals(Reglage(argument, "Date"), "False", StringComparison.OrdinalIgnoreCase)
    End Function

    ''' <summary>Nom sans date : le nouvel enregistrement remplace l'ancien. L'ancien fichier (et son « brut ») part a la corbeille s'il date d'avant ce depart ;
    ''' un fichier ecrit depuis le depart (relance de Slide en cours d'enregistrement) est garde et repris.</summary>
    Private Sub RemplacerAncienFichier(fichier As String, depart As Date, avant As Integer)
        Try
            SyncLock _verrou
                If _enCours.ContainsKey(fichier) Then Exit Sub
            End SyncLock
            ' Un arret a la main d'une SEMAINE PRECEDENTE ne doit pas bloquer la nouvelle : le nouvel enregistrement remplace toujours l'ancien (nom sans date).
            If ArreteALaMain(fichier) Then
                Dim stamp As Long = LireLHeureDeLArret(fichier)
                Dim limite As Date = depart.AddMinutes(-avant - 1)
                Dim perime As Boolean = If(stamp > 0, New Date(stamp) < limite, File.Exists(fichier) AndAlso File.GetLastWriteTime(fichier) < limite)
                If perime Then
                    RetirerDesArretes(fichier)
                    DiagLog("Enregistrement TV : arret a la main d'une occurrence precedente oublie : " & fichier)
                End If
            End If
            For Each f As String In {fichier, Path.Combine(Path.GetDirectoryName(fichier), Path.GetFileNameWithoutExtension(fichier) & SuffixeBrut & ".ts")}
                If File.Exists(f) AndAlso File.GetLastWriteTime(f) < depart.AddMinutes(-avant - 1) AndAlso Not ArreteALaMain(f) Then
                    Dim fait As Boolean = False
                    For essai As Integer = 1 To 3
                        Try
                            File.Delete(f)          ' (ecrase l'ancien fichier : pas de corbeille)
                            fait = True
                            Exit For
                        Catch ex As Exception
                            Threading.Thread.Sleep(1000)          ' (lecteur qui le lache, antivirus...)
                        End Try
                    Next
                    If Not fait Then
                        ' Fichier verrouille (lu dans un lecteur) : il est vide sur place, pour que le nouvel enregistrement ne s'ajoute JAMAIS a l'ancien.
                        Try
                            Using vide As New FileStream(f, FileMode.Truncate, FileAccess.Write, FileShare.ReadWrite Or FileShare.Delete)
                            End Using
                            fait = True
                        Catch ex As Exception
                            DiagLog("Enregistrement TV : ANCIEN FICHIER NI SUPPRIME NI VIDE (" & ex.Message & ") : " & f)
                        End Try
                    End If
                    If fait Then DiagLog("Enregistrement TV : nom sans date, ancien fichier remplace : " & f)
                End If
            Next
        Catch ex As Exception
            DiagLog("Enregistrement TV : ancien fichier non remplace : " & ex.Message)
        End Try
    End Sub

    Private Function LireLHeureDeLArret(fichier As String) As Long
        Try
            Dim v As Long
            If Long.TryParse(File.ReadAllText(FichierEtatEnregistreur(IdentifiantDe(fichier), ".arret")).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, v) Then Return v
        Catch ex As Exception
        End Try
        Return 0
    End Function

    Private Sub RetirerDesArretes(fichier As String)
        Try
            If File.Exists(FichierDesArretes()) Then File.WriteAllLines(FichierDesArretes(), File.ReadAllLines(FichierDesArretes()).Where(Function(l) Not String.Equals(l, fichier, StringComparison.OrdinalIgnoreCase)).ToList())
            File.Delete(FichierEtatEnregistreur(IdentifiantDe(fichier), ".arret"))
        Catch ex As Exception
        End Try
    End Sub

    ''' <summary>Le nom du fichier d'une ligne « Enregistrer &amp; Diffuser » : le nom donne dans la fenetre (reglage « Nom »), sinon la chaine. La date de debut est ajoutee ensuite (NomDeFichier).</summary>
    Friend Function NomPourLeFichier(argument As String, chaine As String) As String
        Dim nom As String = Reglage(argument, "Nom")
        If nom <> "" Then chaine = nom          ' (nom saisi : la source y est ajoutee aussi, sinon deux sources avec le meme nom se partageraient le meme fichier)
        ' Le nom de la source entre parentheses, toujours : « TF1 (TNT) », « TF1 (Satellite) », « TF1 (Freebox) », « TF1 (IPTV 1) ». Deux enregistrements de la meme chaine a la meme minute
        ' sur deux sources n'ont ainsi jamais le meme fichier (09/12/2026 : le 2e etait ignore).
        Dim source As String = NomCourtDeLaSource(Reglage(argument, "Url"))
        If source = "" OrElse chaine.EndsWith("(" & source & ")", StringComparison.OrdinalIgnoreCase) Then Return chaine
        Return chaine & " (" & source & ")"
    End Function

    Private ReadOnly _nomsDeSources As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)

    ''' <summary>TNT, Freebox, Satellite ou « IPTV n » (retrouve dans les listes, une seule fois par adresse) ; "" si la source est inconnue.</summary>
    Friend Function NomCourtDeLaSource(adresse As String) As String
        If String.IsNullOrWhiteSpace(adresse) Then Return ""
        SyncLock _nomsDeSources
            Dim nom As String = Nothing
            If _nomsDeSources.TryGetValue(adresse, nom) Then Return nom
        End SyncLock
        Dim trouve As String = ""
        Try
            If EstTnt(adresse) Then
                trouve = "TNT"
            ElseIf adresse.StartsWith("rtsp://", StringComparison.OrdinalIgnoreCase) Then
                trouve = "Freebox"
            ElseIf Dreambox_IP <> "" AndAlso adresse.Contains(Dreambox_IP & ":8001") Then
                trouve = "Satellite"
            Else
                trouve = FormEnregistrementTV.NomIptvCourt(adresse)
            End If
        Catch ex As Exception
        End Try
        SyncLock _nomsDeSources
            If _nomsDeSources.Count > 2000 Then _nomsDeSources.Clear()
            _nomsDeSources(adresse) = trouve
        End SyncLock
        Return trouve
    End Function

    ''' <summary>Controles d'une ligne « Enregistrer &amp; Diffuser » (au OK de la fenetre) : texte du probleme trouve, ou "" si tout va bien.
    ''' 1) l'enregistrement est deja fini a cette date ; 2) la prochaine diffusion de la ligne tombe avant le debut de l'enregistrement : le fichier n'existera pas encore.</summary>
    Private Function ControlerDiffusion(tri As String, debut As Date, duree As Integer, apres As Integer) As String
        Try
            Dim maintenant As Date = Date.Now
            If debut.AddMinutes(duree + apres) <= maintenant Then
                Return "L'enregistrement serait déjà terminé (il finit le " & debut.AddMinutes(duree + apres).ToString("dd/MM à HH:mm") & ") : rien ne sera enregistré."
            End If
            If tri = "" OrElse tri.Length < 6 Then Return ""
            ' La diffusion lit l'enregistrement de SA semaine (lundi a dimanche) : une diffusion de la ligne avant le depart de l'enregistrement, dans cette semaine-la, n'aura pas de fichier.
            Dim lundi As Date = debut.Date.AddDays(-((CInt(debut.DayOfWeek) + 6) Mod 7))
            For jour As Integer = 0 To 6
                Dim code As String = Convert.ToString(RTConvert(tri, jour))
                If code.Length < 6 OrElse Not code.StartsWith(jour.ToString("00")) Then Continue For
                Dim h As Integer, m As Integer
                If Not Integer.TryParse(code.Substring(2, 2), h) OrElse Not Integer.TryParse(code.Substring(4, 2), m) Then Continue For
                Dim diffusion As Date = lundi.AddDays(jour).AddHours(h).AddMinutes(m)
                If diffusion < debut Then Return "La diffusion de la ligne (" & diffusion.ToString("dddd HH:mm") & ") est avant le début de l'enregistrement de la même semaine (" & debut.ToString("dddd HH:mm") & ") : à ce moment-là, il n'y aura pas de fichier de cette semaine à diffuser."
            Next
        Catch ex As Exception
            DiagLog("Enregistrer & Diffuser : controle impossible : " & ex.Message)
        End Try
        Return ""
    End Function

    ''' <summary>Au OK general des options : controle de chaque ligne « Enregistrer &amp; Diffuser » (meme avertissement qu'a la fenetre de la ligne, car jour/heure/duree se changent aussi dans le tableau).
    ''' Faux : l'utilisateur a refuse de garder les reglages (la ligne est selectionnee, les options restent ouvertes).</summary>
    Friend Function ControlerLesDiffusions(grilles As IEnumerable(Of DataGridView), fenetre As IWin32Window) As Boolean
        Try
            For Each grille As DataGridView In grilles
                For Each ligne As DataGridViewRow In grille.Rows
                    If ligne.IsNewRow Then Continue For
                    If Not EstDiffusion(Convert.ToString(ligne.Cells("Type").Value)) Then Continue For
                    If ligne.Cells("Actif").Value IsNot Nothing AndAlso Not Convert.ToBoolean(ligne.Cells("Actif").Value) Then Continue For
                    Dim argument As String = Convert.ToString(ligne.Cells("Argument").Value)
                    Dim duree As Integer = DureeEnMinutes(Convert.ToString(ligne.Cells("Durée").FormattedValue))
                    Dim apres As Integer = Minutes(argument, "Apres", ApresParDefaut)
                    If duree <= 0 Then Continue For
                    Dim debut As Date? = DebutPourLaLigne(argument, Date.Now, False, duree, apres)
                    If Not debut.HasValue Then Continue For
                    Dim tri As String = JoursPerso.CodeTri(Convert.ToString(ligne.Cells("Jour").FormattedValue), Microsoft.VisualBasic.Left(Convert.ToString(ligne.Cells("Heure").FormattedValue), 5))
                    Dim probleme As String = ControlerDiffusion(tri, debut.Value, duree, apres)
                    If probleme = "" Then Continue For
                    If MessageBox.Show(fenetre, probleme & vbCrLf & vbCrLf & "Garder quand même ces réglages ?", "Enregistrer & Diffuser", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then
                        grille.ClearSelection()
                        ligne.Selected = True
                        grille.FirstDisplayedScrollingRowIndex = ligne.Index
                        Return False
                    End If
                Next
            Next
        Catch ex As Exception
            DiagLog("Enregistrer & Diffuser : controle general impossible : " & ex.Message)
        End Try
        Return True
    End Function

    Private Class OccurrenceEnregistrement
        Public Grille As DataGridView
        Public Ligne As DataGridViewRow
        Public Adresse As String
        Public Chaine As String
        Public Debut As Integer          ' minutes depuis lundi 00:00 (marge « avant » comprise)
        Public Fin As Integer            ' (marge « apres » comprise ; peut depasser une semaine)
        Public Fichier As String         ' nom de fichier de la ligne (source comprise, sans la date)
        Public AvecDate As Boolean
        Public Depart As Integer         ' minutes depuis lundi 00:00, heure de la ligne (sans marge)
    End Class

    ''' <summary>Au OK general des options : deux enregistrements qui se chevauchent dans la semaine doivent pouvoir marcher ensemble.
    ''' Tuner TNT : un seul multiplex (une frequence) a la fois, mais plusieurs chaines du meme multiplex sont possibles. Meme serveur IPTV (http) : un seul flux a la fois (un compte = une connexion).
    ''' Faux : l'utilisateur a refuse de garder les reglages (la 2e ligne est selectionnee, les options restent ouvertes).</summary>
    Friend Function ControlerLesChevauchements(grilles As IEnumerable(Of DataGridView), fenetre As IWin32Window) As Boolean
        Try
            Dim occs As New List(Of OccurrenceEnregistrement)
            For Each grille As DataGridView In grilles
                For Each ligne As DataGridViewRow In grille.Rows
                    If ligne.IsNewRow Then Continue For
                    Dim type As String = Convert.ToString(ligne.Cells("Type").Value)
                    If Not EstUnTypeDEnregistrement(type) Then Continue For
                    If ligne.Cells("Actif").Value IsNot Nothing AndAlso Not Convert.ToBoolean(ligne.Cells("Actif").Value) Then Continue For
                    Dim argument As String = Convert.ToString(ligne.Cells("Argument").Value)
                    Dim adresse As String = Reglage(argument, "Url")
                    Dim duree As Integer = DureeEnMinutes(Convert.ToString(ligne.Cells("Durée").FormattedValue))
                    If adresse = "" OrElse duree <= 0 Then Continue For
                    Dim avant As Integer = Minutes(argument, "Avant", AvantParDefaut)
                    Dim apres As Integer = Minutes(argument, "Apres", ApresParDefaut)
                    Dim masque As Integer = 0, hh As Integer = 0, mm As Integer = 0
                    If EstDiffusion(type) Then
                        Dim j As Integer
                        Dim hhmm As String = Reglage(argument, "HeureEnr")
                        If hhmm.Length < 4 OrElse Not Integer.TryParse(Reglage(argument, "JourEnr"), j) OrElse j < 0 OrElse j > 6 Then Continue For
                        masque = 1 << j
                        hh = CInt(Val(hhmm.Substring(0, 2))) : mm = CInt(Val(hhmm.Substring(2, 2)))
                    Else
                        masque = JoursPerso.MasqueDuJour(Convert.ToString(ligne.Cells("Jour").FormattedValue))
                        Dim h As DateTime? = CalendarCell.LireHeure(ligne.Cells("Heure").Value)
                        If Not h.HasValue Then Continue For
                        hh = h.Value.Hour : mm = h.Value.Minute
                    End If
                    For d As Integer = 0 To 6
                        If (masque And (1 << d)) = 0 Then Continue For
                        Dim debut As Integer = d * 1440 + hh * 60 + mm - avant
                        occs.Add(New OccurrenceEnregistrement With {.Grille = grille, .Ligne = ligne, .Adresse = adresse, .Chaine = Convert.ToString(ligne.Cells("Action").FormattedValue),
                                                                    .Debut = debut, .Fin = debut + avant + duree + apres, .Fichier = NomPourLeFichier(argument, Convert.ToString(ligne.Cells("Action").FormattedValue)), .AvecDate = AvecDateLigne(argument), .Depart = d * 1440 + hh * 60 + mm})
                    Next
                Next
            Next
            Dim dejaVu As New HashSet(Of String)
            For i As Integer = 0 To occs.Count - 1
                For j As Integer = i + 1 To occs.Count - 1
                    Dim a As OccurrenceEnregistrement = occs(i), b As OccurrenceEnregistrement = occs(j)
                    If a.Ligne Is b.Ligne Then Continue For
                    Dim cle As String = a.Ligne.GetHashCode() & "-" & b.Ligne.GetHashCode()
                    If dejaVu.Contains(cle) Then Continue For
                    Dim chevauche As Boolean = False
                    For Each decalage As Integer In New Integer() {-10080, 0, 10080}
                        If a.Debut < b.Fin + decalage AndAlso b.Debut + decalage < a.Fin Then chevauche = True
                    Next
                    ' Deux lignes qui ecriraient le MEME fichier : meme nom (source comprise) sans date, ou avec date et meme heure de depart. Le 2e serait ignore ou ecraserait le 1er.
                    Dim memeFichier As Boolean = String.Equals(a.Fichier, b.Fichier, StringComparison.OrdinalIgnoreCase) AndAlso ((Not a.AvecDate AndAlso Not b.AvecDate AndAlso chevauche) OrElse (a.AvecDate AndAlso b.AvecDate AndAlso a.Depart = b.Depart))
                    If Not chevauche AndAlso Not memeFichier Then Continue For
                    Dim probleme As String = ""
                    If memeFichier Then probleme = "« " & a.Chaine & " » et « " & b.Chaine & " » enregistreraient dans le même fichier (« " & a.Fichier & " »)" & If(a.AvecDate, " à la même heure", "") & " : le deuxième serait ignoré ou écraserait le premier. Donnez-leur des noms différents (case « Nom » de la ligne)."
                    If probleme <> "" Then
                    ElseIf EstTnt(a.Adresse) AndAlso EstTnt(b.Adresse) Then
                        If a.Adresse.Substring(6).Split("/"c)(0) <> b.Adresse.Substring(6).Split("/"c)(0) Then
                            probleme = "Le tuner TNT ne capte qu'un seul multiplex à la fois : « " & a.Chaine & " » et « " & b.Chaine & " » ne sont pas sur le même multiplex : elles ne marcheront pas à la même heure ni si leurs horaires se chevauchent."
                        End If
                    ElseIf Dreambox_IP <> "" AndAlso a.Adresse.Contains(Dreambox_IP & ":8001") AndAlso b.Adresse.Contains(Dreambox_IP & ":8001") Then
                        ' (10.206) Le recepteur satellite accepte 2 chaines en meme temps (teste par Jacob) : l'avertissement ne vient qu'avec une 3e a la meme heure.
                        Dim troisieme As OccurrenceEnregistrement = Nothing
                        For Each c As OccurrenceEnregistrement In occs
                            If c Is a OrElse c Is b OrElse c.Ligne Is a.Ligne OrElse c.Ligne Is b.Ligne Then Continue For
                            If Not c.Adresse.Contains(Dreambox_IP & ":8001") Then Continue For
                            For Each decalage As Integer In New Integer() {-10080, 0, 10080}
                                For Each decalage2 As Integer In New Integer() {-10080, 0, 10080}
                                    If c.Debut < a.Fin + decalage AndAlso a.Debut + decalage < c.Fin AndAlso c.Debut < b.Fin + decalage2 AndAlso b.Debut + decalage2 < c.Fin Then troisieme = c
                                Next
                            Next
                        Next
                        If troisieme IsNot Nothing Then probleme = "Le récepteur satellite accepte 2 chaînes en même temps, pas 3 : « " & a.Chaine & " », « " & b.Chaine & " » et « " & troisieme.Chaine & " » se chevauchent : la troisième ne marchera pas."
                    ElseIf a.Adresse.StartsWith("http", StringComparison.OrdinalIgnoreCase) AndAlso b.Adresse.StartsWith("http", StringComparison.OrdinalIgnoreCase) Then
                        Dim sa As String = "", sb As String = ""
                        Try
                            sa = New Uri(a.Adresse).Authority
                            sb = New Uri(b.Adresse).Authority
                        Catch ex As Exception
                        End Try
                        If sa <> "" AndAlso String.Equals(sa, sb, StringComparison.OrdinalIgnoreCase) Then
                            probleme = "« " & a.Chaine & " » et « " & b.Chaine & " » viennent du même serveur IPTV (" & sa & ") : un abonnement n'autorise en général qu'un seul flux à la fois, les deux ne marcheront pas à la même heure ni si leurs horaires se chevauchent."
                        End If
                    End If
                    If probleme = "" Then Continue For
                    dejaVu.Add(cle)
                    probleme &= vbCrLf & vbCrLf & "Ils se chevauchent le " & JoursPerso.ValeurDuJour(1 << ((Math.Max(0, a.Debut) \ 1440) Mod 7)) & " vers " & TimeSpan.FromMinutes(Math.Max(a.Debut, b.Debut Mod 10080) Mod 1440).ToString("hh\:mm") & "."
                    If MessageBox.Show(fenetre, probleme & vbCrLf & vbCrLf & "Garder quand même ces réglages ?", "Enregistrements qui se chevauchent", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then
                        b.Grille.ClearSelection()
                        b.Ligne.Selected = True
                        b.Grille.FirstDisplayedScrollingRowIndex = b.Ligne.Index
                        Return False
                    End If
                Next
            Next
        Catch ex As Exception
            DiagLog("Enregistrements : controle des chevauchements impossible : " & ex.Message)
        End Try
        Return True
    End Function

    ''' <summary>Depart (date exacte) de l'enregistrement hebdomadaire « jour (lundi = 0) + heure HHmm » : celui en cours (pas fini, marge de fin comprise), sinon le prochain.</summary>
    Friend Function DepartHebdoProche(jour As Integer, hhmm As String, duree As Integer, apres As Integer, maintenant As Date) As Date
        Dim d As Date = DepartDeLaSemaine(jour, hhmm, maintenant)
        For Each c As Date In New Date() {d.AddDays(-7), d, d.AddDays(7)}
            If c.AddMinutes(duree + apres) > maintenant Then Return c
        Next
        Return d.AddDays(7)
    End Function

    ''' <summary>Le dernier depart (<= maintenant) de l enregistrement hebdomadaire (non utilise : la diffusion lit celui de SA semaine, lundi a dimanche).</summary>
    Friend Function DepartHebdoRecent(jour As Integer, hhmm As String, maintenant As Date) As Date
        Dim d As Date = DepartDeLaSemaine(jour, hhmm, maintenant)
        For Each c As Date In New Date() {d.AddDays(7), d, d.AddDays(-7)}
            If c <= maintenant Then Return c
        Next
        Return d.AddDays(-7)
    End Function

    Private Function DepartDeLaSemaine(jour As Integer, hhmm As String, maintenant As Date) As Date
        Dim h As Integer, m As Integer
        Integer.TryParse(If(hhmm, "").PadLeft(4, "0"c).Substring(0, 2), h)
        Integer.TryParse(If(hhmm, "").PadLeft(4, "0"c).Substring(2, 2), m)
        Dim base As Date = maintenant.Date.AddHours(h).AddMinutes(m)
        Return base.AddDays(jour - ((CInt(base.DayOfWeek) + 6) Mod 7))
    End Function

    ''' <summary>Le depart a prendre en compte pour la diffusion d'une ligne : hebdomadaire (jour + heure) si elle en a un, sinon l'ancienne date unique.</summary>
    Private Function DebutPourLaLigne(argument As String, maintenant As Date, pourDiffuser As Boolean, duree As Integer, apres As Integer) As Date?
        Dim hhmm As String = Reglage(argument, "HeureEnr")
        Dim jour As Integer
        If hhmm <> "" AndAlso Integer.TryParse(Reglage(argument, "JourEnr"), jour) Then
            Return If(pourDiffuser, DepartDeLaSemaine(jour, hhmm, maintenant), DepartHebdoProche(jour, hhmm, duree, apres, maintenant))
        End If
        Return DebutChoisi(argument)
    End Function

    ''' <summary>La date et l'heure de depart de l'enregistrement d'une ligne « Enregistrer &amp; Diffuser » (reglage « Debut » de l'argument).</summary>
    Private Function DebutChoisi(argument As String) As Date?
        Dim d As Date
        If Date.TryParseExact(Reglage(argument, "Debut"), FormatDebut, CultureInfo.InvariantCulture, DateTimeStyles.None, d) Then Return d
        Return Nothing
    End Function

    ''' <summary>Ligne « Enregistrer &amp; Diffuser » a l'heure de la ligne (= heure de DIFFUSION) : le fichier enregistre est lu a l'ecran comme une ligne « Film » (meme lecture, meme volume
    ''' de la ligne). S'il s'enregistre encore, il est lu pendant qu'il grandit. Rien n'est enregistre ici : l'enregistrement a sa propre date (voir VerifierLaMinuterie).</summary>
    Friend Sub Diffuser(ligne As Minuterie)
        Try
            Dim argument As String = Convert.ToString(ligne.Argument)
            Dim action As String = Convert.ToString(ligne.Action)
            Dim debut As Date? = DebutPourLaLigne(argument, Date.Now, True, 0, 0)
            Dim dossier As String = Reglage(argument, "Dossier")
            If dossier = "" Then dossier = DossierParDefaut()
            Dim fichier As String = If(debut.HasValue, Path.Combine(dossier, NomDeFichier(NomPourLeFichier(argument, action), debut.Value, AvecDateLigne(argument))), "")
            ' Pubs coupees en direct : le fichier propre n'existe qu'apres le premier morceau ; sinon on lit le « brut ».
            If fichier <> "" AndAlso Not File.Exists(fichier) Then
                Dim brut As String = Path.Combine(dossier, Path.GetFileNameWithoutExtension(fichier) & SuffixeBrut & ".ts")
                If File.Exists(brut) Then fichier = brut
            End If
            If fichier = "" OrElse Not File.Exists(fichier) Then
                DiagLog("Enregistrer & Diffuser : pas de fichier a diffuser pour " & action & If(debut.HasValue, " (enregistrement prevu le " & debut.Value.ToString("dd/MM HH:mm") & ")", " (pas de date d'enregistrement)"))
                Try
                    MessageEcran("Enregistrer & Diffuser" & vbCrLf & "L'enregistrement de " & action & " est introuvable.", 8, "Minuterie")
                Catch ex As Exception
                End Try
                Exit Sub
            End If
            DiagLog("Enregistrer & Diffuser : diffusion de " & action)
            JouerUnEnregistrement(fichier, CInt(Val(CStr(ligne.Volume))))
        Catch ex As Exception
            DiagLog("Enregistrer & Diffuser : impossible (" & ex.GetType().Name & " : " & ex.Message & ")")
        End Try
    End Sub

    ''' <summary>Commence (ou reprend) l'enregistrement dans ce fichier, jusqu'a l'heure dite. Rien s'il tourne deja ou s'il a ete arrete a la main.</summary>
    ''' <summary>La prochaine diffusion de la ligne « Enregistrer &amp; Diffuser » (jour + heure de la ligne), a partir de maintenant ; Nothing s'il n'y en a pas.</summary>
    Private Function ProchaineDiffusion(tri As String, maintenant As Date) As Date?
        If tri = "" OrElse tri.Length < 6 Then Return Nothing
        For k As Integer = 0 To 7
            Dim jourDate As Date = maintenant.Date.AddDays(k)
            Dim jour As Integer = (CInt(jourDate.DayOfWeek) + 6) Mod 7
            Dim code As String = Convert.ToString(RTConvert(tri, jour))
            If code.Length < 6 OrElse Not code.StartsWith(jour.ToString("00")) Then Continue For
            Dim h As Integer, m As Integer
            If Not Integer.TryParse(code.Substring(2, 2), h) OrElse Not Integer.TryParse(code.Substring(4, 2), m) Then Continue For
            Dim d As Date = jourDate.AddHours(h).AddMinutes(m)
            If d >= maintenant.AddMinutes(-1) Then Return d
        Next
        Return Nothing
    End Function

    ''' <summary>Clic sur le « REC » de l'ecran : les infos des enregistrements en cours, affichees 10 secondes.</summary>
    Friend Sub MontrerLesInfos()
        Try
            Dim blocs As New List(Of String)
            SyncLock _verrou
                For Each t As Travail In _enCours.Values
                    If t.Fini Then Continue For
                    Dim texte As String = "Enregistrement de " & t.Chaine & vbCrLf & "jusqu'à " & t.FinLe.ToString("HH:mm") & " — " & (TailleDuFichier(t.Fichier) \ 1048576) & " Mo reçus"
                    If t.SansPub Then texte &= vbCrLf & "pubs coupées au fil de l'enregistrement"
                    If t.TriDiffusion <> "" Then
                        Dim d As Date? = ProchaineDiffusion(t.TriDiffusion, Date.Now)
                        If d.HasValue Then texte &= vbCrLf & "diffusion prévue " & If(d.Value.Date = Date.Now.Date, "", d.Value.ToString("dddd ", New CultureInfo("fr-FR"))) & "à " & d.Value.ToString("HH:mm")
                    End If
                    blocs.Add(texte)
                Next
            End SyncLock
            If blocs.Count > 0 Then MessageEcran(String.Join(vbCrLf & vbCrLf, blocs), 10, "Minuterie")
        Catch ex As Exception
            DiagLog("Enregistrement TV : infos non affichees : " & ex.Message)
        End Try
    End Sub

    Friend Sub Lancer(chaine As String, adresse As String, fichier As String, finLe As Date, Optional annoncer As Boolean = True, Optional sansPub As Boolean = False, Optional garderCopie As Boolean = False, Optional dansSlide As Boolean = False, Optional signature As String = Nothing, Optional diffusionLe As Date? = Nothing, Optional triDiffusion As String = "")
        Dim travail As Travail
        SyncLock _verrou
            If _enCours.ContainsKey(fichier) OrElse ArreteALaMain(fichier) Then Exit Sub
            Dim cible As String = If(sansPub, Path.Combine(Path.GetDirectoryName(fichier), Path.GetFileNameWithoutExtension(fichier) & SuffixeBrut & ".ts"), fichier)
            travail = New Travail With {.Chaine = chaine, .Adresse = adresse, .Fichier = cible, .Final = fichier, .FinLe = finLe, .SansPub = sansPub, .GarderCopie = garderCopie, .DansSlide = dansSlide, .DeLaMinuterie = (signature IsNot Nothing), .Signature = If(signature, ""), .TriDiffusion = If(triDiffusion, "")}
            _enCours(fichier) = travail
        End SyncLock
        DiagLog("Enregistrement TV : " & chaine & " jusqu'a " & finLe.ToString("HH:mm") & " -> " & fichier & If(sansPub, " (pubs coupees en direct)", ""))
        ' Le message « Enregistrement de... » n'est donne qu'UNE fois par enregistrement : Slide ecrit un marqueur (a cote de l'etat de l'enregistreur) quand il l'affiche.
        ' Marqueur deja la = Slide l'a deja annonce (relance, mise a jour...) : il reprend l'enregistrement en silence. Rien de relatif a l'age du processus.
        Dim marqueur As String = ""
        If annoncer AndAlso Not dansSlide Then
            Try
                marqueur = FichierEtatEnregistreur(IdentifiantDe(fichier), ".annonce")
                If File.Exists(marqueur) Then
                    annoncer = False
                    DiagLog("Enregistrement TV : deja annonce, repris en silence : " & chaine)
                End If
            Catch ex As Exception
            End Try
        End If
        If sansPub Then
            travail.Nettoyage = New Thread(Sub() NettoyerEnDirect(travail)) With {.IsBackground = True, .Name = "EnregistrementTV pubs"}
            travail.Nettoyage.Start()
        End If
        If annoncer AndAlso marqueur <> "" Then
            Try
                File.WriteAllText(marqueur, Date.Now.ToString("o"))          ' (ecrit avant le depart : annonce faite une fois pour toutes)
            Catch ex As Exception
            End Try
        End If
        Dim fil As New Thread(Sub() Enregistrer(travail)) With {.IsBackground = True, .Name = "EnregistrementTV"}
        fil.Start()
        If annoncer Then
            Try
                Dim source As String = FormEnregistrementTV.NomDeLaSource(adresse)
                Dim texte As String = "Enregistrement de " & chaine & If(source <> "" AndAlso Not chaine.EndsWith("(" & NomCourtDeLaSource(adresse) & ")", StringComparison.OrdinalIgnoreCase), " (" & source & ")", "") & vbCrLf & "jusqu'à " & finLe.ToString("HH:mm")
                If diffusionLe.HasValue Then texte &= vbCrLf & "diffusion prévue " & If(diffusionLe.Value.Date = Date.Now.Date, "", diffusionLe.Value.ToString("dddd ", New CultureInfo("fr-FR"))) & "à " & diffusionLe.Value.ToString("HH:mm")
                DiagLog("Enregistrement TV : message a l'ecran : " & texte.Replace(vbCrLf, " "))
                SyncLock _annonces
                    _annonces.Add(texte)          ' (affichee d'un seul bloc a la fin du passage de la minuterie : voir AfficherLesAnnonces)
                End SyncLock
            Catch ex As Exception
            End Try
        End If
    End Sub

    <System.Runtime.InteropServices.DllImport("kernel32.dll")>
    Private Function SetThreadExecutionState(etat As UInteger) As UInteger
    End Function

    ''' <summary>L'enregistrement est confie a SlideEnregistreur.exe, un programme A PART (data\Enregistreur) : il copie le flux (IPTV, recepteur : http ; Freebox : rtsp par VLC) et
    ''' s'arrete tout seul a l'heure de fin, meme si Slide est ferme. Ici, Slide le lance s'il ne tourne pas deja (ou le retrouve apres une relance de Slide), le surveille et peut l'arreter.</summary>
    Private Sub Enregistrer(travail As Travail)
        Dim octets As Long = 0
        Dim id As String = IdentifiantDe(travail.Final)
        Try
            SetThreadExecutionState(&H80000001UI)          ' (ES_CONTINUOUS + ES_SYSTEM_REQUIRED : pas de mise en veille pendant l'enregistrement ; cesse avec ce fil)
            Directory.CreateDirectory(Path.GetDirectoryName(travail.Fichier))
            If travail.DansSlide Then
                octets = If(EstTnt(travail.Adresse), CopierTnt(travail), If(EstRtsp(travail.Adresse), CopierParVlc(travail), CopierLeFlux(travail)))          ' (case « Géré par Slide lui-même » : s'arrete si Slide est ferme)
                Exit Try
            End If
            Dim depart As Long = TailleDuFichier(travail.Fichier)
            Dim p As Process = RetrouverEnregistreur(id)
            If p Is Nothing Then
                p = LancerEnregistreur(travail, id)
            Else
                DiagLog("Enregistrement TV : l'enregistreur tournait deja, repris : " & travail.Chaine)
            End If
            If p Is Nothing Then Exit Try
            While Not p.HasExited
                If travail.Annulation.IsCancellationRequested Then
                    Try
                        File.WriteAllText(FichierEtatEnregistreur(id, ".stop"), "1")
                    Catch ex As Exception
                    End Try
                    If Not p.WaitForExit(8000) Then
                        Try
                            p.Kill()
                        Catch ex As Exception
                        End Try
                    End If
                    Exit While
                End If
                travail.Annulation.Token.WaitHandle.WaitOne(2000)
            End While
            octets = Math.Max(0, TailleDuFichier(travail.Fichier) - depart)
            Dim code As String = ""
            Try
                code = " (code " & p.ExitCode & ")"
            Catch ex As Exception
            End Try
            DiagLog("Enregistrement TV : l'enregistreur est termine" & code & " : " & travail.Chaine)
            If EstTnt(travail.Adresse) Then VerifierLaDureeTnt(travail)
            Try
                For Each ligne As String In File.ReadAllLines(FichierEtatEnregistreur(id, ".log")).TakeLast(12)
                    DiagLog("Enregistrement TV : enregistreur : " & ligne)
                Next
            Catch ex As Exception
            End Try
        Catch ex As Exception
            DiagLog("Enregistrement TV : arret (" & SansAdresse(ex) & ") : " & travail.Chaine)
        Finally
            DiagLog("Enregistrement TV : fin, " & (octets \ 1048576) & " Mo recus : " & travail.Fichier)
            ' Le marqueur d'annonce n'est efface que si l'enregistreur est VRAIMENT fini (ou arrete) : Slide ferme pour une mise a jour laisse l'enregistreur tourner, et a la relance
            ' le message « Enregistrement de... » ne doit pas revenir.
            Try
                Dim reste As Process = RetrouverEnregistreur(IdentifiantDe(travail.Fichier))
                If reste Is Nothing OrElse Date.Now >= travail.FinLe Then File.Delete(FichierEtatEnregistreur(IdentifiantDe(travail.Fichier), ".annonce"))
                If reste IsNot Nothing Then reste.Dispose()
            Catch ex As Exception
            End Try
            ' Sans les publicites : le fichier propre se termine (le reste du brut), puis le brut est efface ou garde. L'enregistrement reste « en cours » jusque-la.
            If travail.SansPub Then
                Try
                    travail.Fini = True
                    If travail.Nettoyage IsNot Nothing Then travail.Nettoyage.Join()
                    ApresLeNettoyage(travail)
                Catch ex As Exception
                    DiagLog("Enregistrement TV : fin du fichier sans pub impossible : " & ex.Message)
                End Try
            End If
            SyncLock _verrou
                _enCours.Remove(travail.Final)
            End SyncLock
        End Try
    End Sub

    Private Function EstRtsp(adresse As String) As Boolean
        Return adresse.StartsWith("rtsp://", StringComparison.OrdinalIgnoreCase) OrElse EstTnt(adresse)          ' (VLC copie le flux : Freebox et tuner TNT)
    End Function

    ''' <summary>Adresse d'une chaine du tuner TNT (cle USB) : tnt://frequence en Hz/numero de programme. Aucun compte, aucun secret.</summary>
    Friend Function EstTnt(adresse As String) As Boolean
        Return adresse.StartsWith("tnt://", StringComparison.OrdinalIgnoreCase)
    End Function

    Friend Function AdresseTnt(frequence As Long, programme As Integer) As String
        Return "tnt://" & frequence.ToString(CultureInfo.InvariantCulture) & "/" & programme.ToString(CultureInfo.InvariantCulture)
    End Function

    ''' <summary>Ce que VLC recoit pour lire l'adresse : l'adresse elle-meme, ou pour le tuner TNT « dvb-t:// » et ses options (comme les listes tnt-NOM.m3u de Slide).</summary>
    Private Function ArgumentsVlcDe(adresse As String) As String()
        If EstTnt(adresse) Then
            Dim p As String() = adresse.Substring(6).Split("/"c)
            If p.Length >= 2 Then Return {"dvbt://", ":dvb-frequency=" & p(0), ":programs=" & p(1), ":program=" & p(1), ":dvb-caching=5000"}          ' (comme la lecture TNT de Slide)
        End If
        Return {adresse}
    End Function

    ''' <summary>Sortie VLC : le flux tel quel ; pour le tuner TNT, seulement le programme choisi (sinon VLC peut garder le son d'une autre chaine du multiplex : constate le 08/12/2026).</summary>
    Private Function SortieVlcDe(adresse As String, fichier As String) As String
        If EstTnt(adresse) Then
            Dim p As String() = adresse.Substring(6).Split("/"c)
            If p.Length >= 2 Then Return ":sout=#duplicate{dst=std{access=file{append},mux=ts,dst='" & fichier & "'},select=""program=" & p(1) & """}"
        End If
        Return ":sout=#std{access=file{append},mux=ts,dst='" & fichier & "'}"
    End Function

    ''' <summary>Mode « Géré par Slide lui-même » : IPTV et récepteur (http), le flux est copié par Slide. Retourne les octets écrits.</summary>
    Private Function CopierLeFlux(travail As Travail) As Long
        Dim octets As Long = 0
        Dim echecs As Integer = 0
        Using client As New HttpClient With {.Timeout = Timeout.InfiniteTimeSpan}
            client.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", Header)
            Dim tampon(131071) As Byte
            While Date.Now < travail.FinLe AndAlso Not travail.Annulation.IsCancellationRequested
                Try
                    If PlaceLibreMo(travail.Fichier) < PlaceMiniMo Then
                        DiagLog("Enregistrement TV : disque presque plein, arret : " & travail.Fichier)
                        Exit While
                    End If
                    ' 20 secondes sans rien recevoir : la connexion est refaite.
                    Using silence As CancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(travail.Annulation.Token)
                        silence.CancelAfter(20000)
                        Using reponse As HttpResponseMessage = client.GetAsync(travail.Adresse, HttpCompletionOption.ResponseHeadersRead, silence.Token).GetAwaiter().GetResult()
                            If Not reponse.IsSuccessStatusCode Then Throw New IOException("le serveur répond " & CInt(reponse.StatusCode))
                            Using flux As Stream = reponse.Content.ReadAsStreamAsync(silence.Token).GetAwaiter().GetResult()
                                ' (les autres programmes peuvent lire le fichier pendant qu'il grandit)
                                Using sortie As New FileStream(travail.Fichier, FileMode.Append, FileAccess.Write, FileShare.Read Or FileShare.Delete)
                                    Dim premier As Boolean = True
                                    While Date.Now < travail.FinLe
                                        silence.CancelAfter(20000)
                                        Dim n As Integer = flux.ReadAsync(tampon.AsMemory(), silence.Token).AsTask().GetAwaiter().GetResult()
                                        If n <= 0 Then Throw New IOException("flux interrompu")
                                        If premier AndAlso n >= 7 AndAlso System.Text.Encoding.ASCII.GetString(tampon, 0, 7) = "#EXTM3U" Then
                                            DiagLog("Enregistrement TV : cette chaine envoie une liste de morceaux (HLS), non enregistrable : " & travail.Chaine)
                                            travail.Annulation.Cancel()
                                            Exit While
                                        End If
                                        premier = False
                                        sortie.Write(tampon, 0, n)
                                        sortie.Flush()
                                        octets += n
                                        echecs = 0
                                    End While
                                End Using
                            End Using
                        End Using
                    End Using
                Catch ex As Exception
                    If travail.Annulation.IsCancellationRequested OrElse Date.Now >= travail.FinLe Then Exit While
                    echecs += 1
                    ' (le message peut contenir l'adresse, donc le compte : seul le genre de l'erreur est note)
                    If echecs <= 3 OrElse echecs Mod 20 = 0 Then DiagLog("Enregistrement TV : coupure n° " & echecs & " (" & SansAdresse(ex) & "), nouvel essai : " & travail.Chaine)
                    travail.Annulation.Token.WaitHandle.WaitOne(If(echecs < 5, 3000, 15000))
                End Try
            End While
        End Using
        Return octets
    End Function

    ''' <summary>Mode « Géré par Slide lui-même » pour la Freebox (rtsp://) : VLC, sans fenêtre, recopie le flux. C'est Slide qui l'arrête à l'heure de fin
    ''' (--run-time ne l'arrête pas). Rien pendant 20 secondes : il est arrêté et relancé, la suite s'ajoute au même fichier. Retourne les octets ajoutés.</summary>
    Private Function CopierParVlc(travail As Travail) As Long
        Dim vlc As String = Path.Combine(AppPath, "data", "VLC", "vlc.exe")
        Dim depart As Long = TailleDuFichier(travail.Fichier)
        If Not File.Exists(vlc) Then
            DiagLog("Enregistrement TV : VLC introuvable, la Freebox ne peut pas etre enregistree")
            Return 0
        End If
        If travail.Fichier.Contains("'"c) Then
            DiagLog("Enregistrement TV : le nom du dossier ne doit pas contenir d'apostrophe : " & travail.Fichier)
            Return 0
        End If
        Dim echecs As Integer = 0
        While Date.Now < travail.FinLe AndAlso Not travail.Annulation.IsCancellationRequested
            If PlaceLibreMo(travail.Fichier) < PlaceMiniMo Then
                DiagLog("Enregistrement TV : disque presque plein, arret : " & travail.Fichier)
                Exit While
            End If
            ' Un VLC d'avant une relance de Slide ecrit peut-etre encore dans ce fichier : on attend qu'il ait fini.
            Dim avantAttente As Long = TailleDuFichier(travail.Fichier)
            travail.Annulation.Token.WaitHandle.WaitOne(3000)
            If TailleDuFichier(travail.Fichier) > avantAttente Then
                travail.Annulation.Token.WaitHandle.WaitOne(5000)
                Continue While
            End If
            Dim reste As Integer = CInt(Math.Ceiling((travail.FinLe - Date.Now).TotalSeconds))
            If reste <= 0 Then Exit While
            Dim info As New ProcessStartInfo(vlc) With {.UseShellExecute = False, .CreateNoWindow = True, .WindowStyle = ProcessWindowStyle.Hidden}
            Dim arguments As New List(Of String)({"-I", "dummy", "--dummy-quiet"})
            If Not EstTnt(travail.Adresse) Then arguments.AddRange({"--no-video", "--no-audio"})          ' (TNT : tous les flux du programme sont gardes)
            arguments.Add("--run-time=" & reste)
            arguments.AddRange(ArgumentsVlcDe(travail.Adresse))
            arguments.Add(SortieVlcDe(travail.Adresse, travail.Fichier))
            arguments.Add("vlc://quit")
            For Each a As String In arguments
                info.ArgumentList.Add(a)
            Next
            Try
                Using p As Process = Process.Start(info)
                    Dim derniere As Long = TailleDuFichier(travail.Fichier)
                    Dim vuLe As Date = Date.Now
                    While Not p.HasExited AndAlso Date.Now < travail.FinLe AndAlso Not travail.Annulation.IsCancellationRequested
                        travail.Annulation.Token.WaitHandle.WaitOne(3000)
                        Dim t As Long = TailleDuFichier(travail.Fichier)
                        If t > derniere Then
                            derniere = t
                            vuLe = Date.Now
                            echecs = 0
                        ElseIf (Date.Now - vuLe).TotalSeconds > 20 Then
                            Exit While
                        End If
                    End While
                    If Not p.HasExited Then
                        Try
                            p.Kill(True)
                        Catch ex As Exception
                        End Try
                    End If
                    p.WaitForExit(3000)
                End Using
            Catch ex As Exception
                DiagLog("Enregistrement TV : VLC non lance (" & ex.GetType().Name & ")")
            End Try
            If travail.Annulation.IsCancellationRequested OrElse Date.Now >= travail.FinLe Then Exit While
            echecs += 1
            If echecs <= 3 OrElse echecs Mod 20 = 0 Then DiagLog("Enregistrement TV : coupure n° " & echecs & " (plus rien reçu pendant 20 s), nouvel essai : " & travail.Chaine)
            travail.Annulation.Token.WaitHandle.WaitOne(If(echecs < 5, 3000, 15000))
        End While
        Return Math.Max(0, TailleDuFichier(travail.Fichier) - depart)
    End Function

    ''' <summary>Tuner TNT : les sorties normales de VLC restent vides avec cette cle (essais du 09/12/2026). VLC envoie donc le multiplex brut (demux dump) ;
    ''' ffmpeg ne garde que le programme choisi (image, tous ses sons, sous-titres) et l'ecrit a la suite du fichier.
    ''' Plusieurs enregistrements de chaines du meme multiplex en meme temps : le premier lance VLC et RELAIE le multiplex sur un port local (40000 + MHz) ;
    ''' les suivants s'y connectent. Si le premier s'arrete, un autre reprend la place (les clients se reconnectent).</summary>
    Private Function CopierTnt(travail As Travail) As Long
        Dim vlc As String = Path.Combine(AppPath, "data", "VLC", "vlc.exe")
        Dim ffmpeg As String = MesureSonVideos.CheminFfmpeg()
        Dim fichier As String = travail.Fichier
        Dim departTotal As Long = TailleDuFichier(fichier)
        Dim Fini As Func(Of Boolean) = Function() Date.Now >= travail.FinLe OrElse travail.Annulation.IsCancellationRequested
        Dim Noter As Action(Of String) = Sub(s) DiagLog("Enregistrement TV : " & s & " : " & travail.Chaine)
        Dim Attendre As Action(Of Integer) = Sub(sec) travail.Annulation.Token.WaitHandle.WaitOne(sec * 1000)
        If vlc = "" OrElse Not File.Exists(vlc) OrElse Not File.Exists(ffmpeg) Then
            Noter("VLC ou ffmpeg introuvable")
            Return 0
        End If
        Dim p As String() = travail.Adresse.Substring(6).Split("/"c)
        Dim hz As Long = 0
        If p.Length < 2 OrElse Not Long.TryParse(p(0), hz) Then
            Noter("adresse TNT incomprehensible")
            Return 0
        End If
        Dim port As Integer = 40000 + CInt(hz \ 1000000L)
        Dim echecs As Integer = 0
        While Not Fini()
            If PlaceLibreMo(fichier) < PlaceMiniMo Then
                Noter("disque presque plein, arret")
                Return 0
            End If
            Dim avantAttente As Long = TailleDuFichier(fichier)
            Attendre(3)
            If TailleDuFichier(fichier) > avantAttente Then
                Attendre(5)
                Continue While
            End If
            If travail.FinLe <= Date.Now Then Exit While
            Dim infoF As New ProcessStartInfo(ffmpeg) With {.UseShellExecute = False, .CreateNoWindow = True, .RedirectStandardInput = True, .RedirectStandardOutput = True, .RedirectStandardError = True}
            infoF.Arguments = "-hide_banner -loglevel error -fflags +discardcorrupt -f mpegts -i pipe:0 -map 0:p:" & p(1) & " -c copy -f mpegts pipe:1"
            Dim ecoute As Net.Sockets.TcpListener = Nothing
            Try
                ecoute = New Net.Sockets.TcpListener(Net.IPAddress.Loopback, port)
                ecoute.ExclusiveAddressUse = True
                ecoute.Start()
            Catch ex As Exception
                ecoute = Nothing
            End Try
            Dim client As Net.Sockets.TcpClient = Nothing
            If ecoute Is Nothing Then
                Try
                    client = New Net.Sockets.TcpClient()
                    client.Connect(Net.IPAddress.Loopback, port)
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
                pf.BeginErrorReadLine()
                Dim ecrit As Boolean = True          ' (cet enregistrement-ci est encore en cours : sinon le relais continue pour les autres)
                Dim source As Stream = Nothing
                If ecoute IsNot Nothing Then
                    Noter("tuner TNT : ce programme lance VLC et relaie le multiplex (port " & port & ")")
                    Dim infoV As New ProcessStartInfo(vlc) With {.UseShellExecute = False, .CreateNoWindow = True, .RedirectStandardOutput = True}
                    infoV.Arguments = "-I dummy --dummy-quiet ""dvbt://"" "":dvb-frequency=" & p(0) & """ "":demux=dump"" "":demuxdump-file=-"" "":dvb-caching=5000"""
                    pv = Process.Start(infoV)
                    source = pv.StandardOutput.BaseStream
                    Dim ecouteLocale As Net.Sockets.TcpListener = ecoute
                    Threading.Tasks.Task.Run(Sub()
                                 Try
                                     Do
                                         Dim c As Net.Sockets.TcpClient = ecouteLocale.AcceptTcpClient()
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
                Dim pompeEntree As Threading.Tasks.Task = Threading.Tasks.Task.Run(Sub()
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
                Dim pompeSortie As Threading.Tasks.Task = Threading.Tasks.Task.Run(Sub()
                                                       Try
                                                           Using f As New FileStream(fichier, FileMode.Append, FileAccess.Write, FileShare.ReadWrite)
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
                Dim depart As Long = TailleDuFichier(fichier)
                Dim derniere As Long = depart
                Dim vuLe As Date = Date.Now
                While Not pompeEntree.IsCompleted AndAlso Not pf.HasExited AndAlso Not Fini()
                    Thread.Sleep(1000)
                    Dim t As Long = TailleDuFichier(fichier)
                    If t > derniere Then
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
                        pf.Kill(True)
                    Catch ex As Exception
                    End Try
                End If
                pompeSortie.Wait(5000)
                If Fini() Then RemuxerTnt(ffmpeg, fichier, travail)          ' (les horloges du flux TNT sautent parfois : la duree lue etait fausse, TF1 « 34 s » pour 5 min, 09/12/2026)
                Dim fin As Long = TailleDuFichier(fichier)
                ' Le relais reste actif tant qu'un autre enregistrement du meme multiplex s'y alimente (et que VLC tourne).
                If ecoute IsNot Nothing Then
                    If Fini() Then
                        Dim attenteMax As Date = Date.Now.AddSeconds(5)
                        While Not pv.HasExited AndAlso (Date.Now < attenteMax OrElse NbAbonnesTnt(abonnes) > 0) AndAlso Not pompeEntree.IsCompleted
                            Thread.Sleep(1000)
                        End While
                    End If
                    Try
                        If Not pv.HasExited Then pv.Kill(True)
                    Catch ex As Exception
                    End Try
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
        Return Math.Max(0, TailleDuFichier(fichier) - departTotal)
    End Function

    ''' <summary>Fichier TNT : la duree lue dans le fichier colle-t-elle a la duree reellement enregistree ? Sinon (horloges du flux qui sautent : « 33 s » pour 5 min, 09/12/2026) le fichier est recopie sans recompression.
    ''' Filet de securite cote Slide, au cas ou l'enregistreur ne l'aurait pas fait lui-meme.</summary>
    Private Sub VerifierLaDureeTnt(travail As Travail)
        Try
            If Not File.Exists(travail.Fichier) Then Return
            Dim ffmpeg As String = MesureSonVideos.CheminFfmpeg()
            If Not File.Exists(ffmpeg) Then Return
            Dim info As New FileInfo(travail.Fichier)
            Dim reel As Double = (info.LastWriteTime - info.CreationTime).TotalSeconds
            If reel < 60 Then Return
            Dim psi As New ProcessStartInfo(ffmpeg) With {.UseShellExecute = False, .CreateNoWindow = True, .RedirectStandardError = True}
            psi.ArgumentList.Add("-hide_banner")
            psi.ArgumentList.Add("-i")
            psi.ArgumentList.Add(travail.Fichier)
            Dim sortie As String
            Using p As Process = Process.Start(psi)
                sortie = p.StandardError.ReadToEnd()
                p.WaitForExit(60000)
            End Using
            Dim m As System.Text.RegularExpressions.Match = System.Text.RegularExpressions.Regex.Match(sortie, "Duration: (\d+):(\d+):(\d+\.?\d*)")
            If Not m.Success Then Return
            Dim lue As Double = Integer.Parse(m.Groups(1).Value) * 3600 + Integer.Parse(m.Groups(2).Value) * 60 + Double.Parse(m.Groups(3).Value, CultureInfo.InvariantCulture)
            If lue >= reel * 0.8 Then Return
            DiagLog("Enregistrement TV : duree lue " & CInt(lue) & " s pour " & CInt(reel) & " s enregistrees, recopie du fichier : " & travail.Chaine)
            RemuxerTnt(ffmpeg, travail.Fichier, travail)
        Catch ex As Exception
            DiagLog("Enregistrement TV : controle de la duree TNT impossible : " & ex.Message)
        End Try
    End Sub

    ''' <summary>Fichier TNT fini : recopie sans recompression (quelques secondes) pour remettre des horloges propres, donc la vraie duree. Le fichier d'origine n'est remplace que si la copie est complete.</summary>
    Private Sub RemuxerTnt(ffmpeg As String, fichier As String, travail As Travail)
        Dim temporaire As String = fichier & ".remux.ts"
        Try
            Dim avant As Long = TailleDuFichier(fichier)
            If avant <= 0 Then Return
            If File.Exists(temporaire) Then File.Delete(temporaire)
            Dim info As New ProcessStartInfo(ffmpeg) With {.UseShellExecute = False, .CreateNoWindow = True, .RedirectStandardError = True}
            info.Arguments = "-hide_banner -loglevel error -y -i """ & fichier & """ -map 0 -c copy -f mpegts """ & temporaire & """"
            Using p As Process = Process.Start(info)
                p.BeginErrorReadLine()
                If Not p.WaitForExit(600000) Then
                    Try
                        p.Kill(True)
                    Catch ex As Exception
                    End Try
                End If
            End Using
            Dim apres As Long = TailleDuFichier(temporaire)
            If apres > avant * 0.9 AndAlso apres < avant * 1.1 Then
                File.Delete(fichier)
                File.Move(temporaire, fichier)
                DiagLog("Enregistrement TV : fichier TNT recopie avec des horloges propres : " & travail.Chaine)
            Else
                DiagLog("Enregistrement TV : recopie TNT non gardee (" & apres & " octets pour " & avant & ") : " & travail.Chaine)
            End If
        Catch ex As Exception
            DiagLog("Enregistrement TV : recopie TNT impossible : " & ex.GetType().Name)
        Finally
            Try
                If File.Exists(temporaire) Then File.Delete(temporaire)
            Catch ex As Exception
            End Try
        End Try
    End Sub

    Private Class AbonneTnt
        Public Flux As Net.Sockets.NetworkStream
        Public Saut As Integer = -1          ' octets a ne pas envoyer pour commencer sur un paquet TS de 188 octets (-1 : pas encore calcule)
    End Class

    Private Function NbAbonnesTnt(abonnes As List(Of AbonneTnt)) As Integer
        SyncLock abonnes
            Return abonnes.Count
        End SyncLock
    End Function

    Friend Function DossierEtatEnregistreur() As String
        Return Path.Combine(DossierPoste(), "en_cours")
    End Function

    Private Function FichierEtatEnregistreur(id As String, extension As String) As String
        Return Path.Combine(DossierEtatEnregistreur(), id & extension)
    End Function

    ''' <summary>Nom court, stable pour un fichier donne (le meme avant et apres une relance de Slide).</summary>
    Friend Function IdentifiantDe(fichier As String) As String
        Using sha As System.Security.Cryptography.SHA1 = System.Security.Cryptography.SHA1.Create()
            Dim h As Byte() = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(fichier.ToLowerInvariant()))
            Return BitConverter.ToString(h, 0, 6).Replace("-", "")
        End Using
    End Function

    ''' <summary>L'enregistreur de ce fichier tourne-t-il deja (Slide relance en plein enregistrement) ? Son etat est relu : numero de processus, mise a jour recente.</summary>
    Private Function RetrouverEnregistreur(id As String) As Process
        Try
            Dim f As String = FichierEtatEnregistreur(id, ".etat")
            If Not File.Exists(f) Then Return Nothing
            Dim pid As Integer = 0
            Dim maj As Long = 0
            Dim fini As Boolean = False
            For Each ligne As String In File.ReadAllLines(f)
                If ligne.StartsWith("pid=") Then Integer.TryParse(ligne.Substring(4), pid)
                If ligne.StartsWith("maj=") Then Long.TryParse(ligne.Substring(4), maj)
                If ligne.StartsWith("fini=") Then fini = True
            Next
            If fini OrElse pid <= 0 OrElse (Date.Now - New Date(maj)).TotalSeconds > 30 Then Return Nothing
            Dim p As Process = Process.GetProcessById(pid)
            If p.HasExited OrElse Not p.ProcessName.StartsWith("SlideEnregistreur", StringComparison.OrdinalIgnoreCase) Then Return Nothing
            Return p
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    ''' <summary>Une copie de l'enregistreur est faite hors du dossier de Slide : une mise a jour de Slide ne se heurte pas a un enregistreur qui tourne encore.</summary>
    Friend Function CopieDeLEnregistreur() As String
        Dim source As String = Path.Combine(AppPath, "data", "Enregistreur", "SlideEnregistreur.exe")
        If Not File.Exists(source) Then Return ""
        Dim dossier As String = Path.Combine(DossierPoste(), "Enregistreur")
        Directory.CreateDirectory(dossier)
        Dim cible As String = Path.Combine(dossier, "SlideEnregistreur_" & File.GetLastWriteTimeUtc(source).Ticks.ToString("x") & ".exe")
        If Not File.Exists(cible) Then
            File.Copy(source, cible, True)
            If File.Exists(source & ".config") Then File.Copy(source & ".config", cible & ".config", True)
            For Each ancien As String In Directory.GetFiles(dossier, "SlideEnregistreur_*")
                If Not ancien.StartsWith(cible, StringComparison.OrdinalIgnoreCase) Then
                    Try
                        File.Delete(ancien)
                    Catch ex As Exception
                    End Try          ' (un ancien enregistreur encore en train de tourner reste verrouille : effacé plus tard)
                End If
            Next
        End If
        Return cible
    End Function

    Private Function LancerEnregistreur(travail As Travail, id As String) As Process
        Dim exe As String = ""
        Try
            exe = CopieDeLEnregistreur()
        Catch ex As Exception
            DiagLog("Enregistrement TV : enregistreur non copie (" & ex.GetType().Name & ")")
        End Try
        If exe = "" Then
            DiagLog("Enregistrement TV : SlideEnregistreur.exe introuvable (data\Enregistreur), rien n'est enregistre")
            Return Nothing
        End If
        Directory.CreateDirectory(DossierEtatEnregistreur())
        For Each ext As String In {".stop", ".etat", ".log", ".fin"}          ' (le marqueur .annonce est gere par Lancer et la fin de Enregistrer)
            Try
                File.Delete(FichierEtatEnregistreur(id, ext))
            Catch ex As Exception
            End Try
        Next
        Dim info As New ProcessStartInfo(exe) With {.UseShellExecute = False, .CreateNoWindow = True, .WindowStyle = ProcessWindowStyle.Hidden,
                                                    .RedirectStandardInput = True, .WorkingDirectory = Path.GetDirectoryName(exe)}
        For Each a As String In {"--id", id, "--fichier", travail.Fichier, "--fin", travail.FinLe.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture),
                                 "--etat", DossierEtatEnregistreur(), "--vlc", Path.Combine(AppPath, "data", "VLC", "vlc.exe"), "--ua", Header}
            info.ArgumentList.Add(a)
        Next
        Dim p As Process = Process.Start(info)
        ' L'adresse (elle porte le compte) passe par l'entree standard : jamais en argument, jamais dans un fichier.
        p.StandardInput.WriteLine(travail.Adresse)
        p.StandardInput.Close()
        DiagLog("Enregistrement TV : enregistreur lance (independant de Slide) : " & travail.Chaine)
        Return p
    End Function

    Private Function TailleDuFichier(fichier As String) As Long
        Try
            If Not File.Exists(fichier) Then Return 0
            Using f As New FileStream(fichier, FileMode.Open, FileAccess.Read, FileShare.ReadWrite Or FileShare.Delete)
                Return f.Length
            End Using
        Catch ex As Exception
            Return 0
        End Try
    End Function


    ' ------------------------------------------------------------------------------------------
    ' Sans les publicites : retirees du fichier a la fin de l'enregistrement
    ' ------------------------------------------------------------------------------------------

    Private Function FichierRetirees() As String
        Return Path.Combine(DossierPoste(), "retirees.txt")
    End Function

    ''' <summary>Les publicites de ce fichier ont ete retirees du fichier lui-meme.</summary>
    Friend Function PubsRetirees(fichier As String) As Boolean
        Return EstNote(FichierRetirees(), fichier)
    End Function

    Friend Const SuffixeBrut As String = " (brut)"
    Private Const TailleMaxSansPub As Double = 1.6          ' (la recopie d'un flux satellite grossit jusqu'a 35 % : fichier sans pub de 5178 Mo pour un brut de 5002 Mo, verifie correct par Jacob le 10/12/2026)
    Private Const MargeEnDirectSecondes As Double = 780          ' 13 min : une pub dure 10 min au plus ; elle n'est connue qu'a son retour a l'emission
    Private Const PasMiniSecondes As Double = 45

    ''' <summary>Le fichier que l'on regarde est ecrit AU FIL de l'enregistrement : la recherche des pubs suit le brut en direct (DetectionPubs), et tout ce qui est assez
    ''' loin derriere la fin du brut, donc deja decide, est recopie sans les coupures. Les morceaux se suivent avec des temps continus (-output_ts_offset).
    ''' Si Slide est relance, le fichier propre est refait depuis le brut, qui n'est jamais modifie.</summary>
    Private Sub NettoyerEnDirect(t As Travail)
        Dim ffmpeg As String = MesureSonVideos.CheminFfmpeg()
        Try
            If File.Exists(t.Final) Then File.Delete(t.Final)
            Dim limiteAttente As Date = Date.Now.AddMinutes(5)
            While TailleDuFichier(t.Fichier) < 5000000L AndAlso Not t.Fini AndAlso Date.Now < limiteAttente
                Threading.Thread.Sleep(3000)
            End While
            If Not t.Fini Then DetectionPubs.Chercher(t.Fichier)
            Dim position As Double = 0
            Dim gardee As Double = 0
            Dim ecrit As Boolean = False
            Dim essaisPubs As Integer = 0
            Dim dernierEssaiPubs As Date = Date.Now
            Do
                If t.Abandon Then Return
                Dim finale As Boolean = t.Fini
                If finale Then
                    ' L'enregistrement est fini : la recherche en direct s'acheve, puis elle est refaite sur le fichier entier pour la fin (seul le reste du fichier s'en sert).
                    AttendreLaRecherche(t.Fichier)
                    If t.Abandon Then Return
                    If TailleDuFichier(t.Fichier) > 0 Then
                        DetectionPubs.Chercher(t.Fichier, aNouveau:=True)
                        Threading.Thread.Sleep(1000)
                        AttendreLaRecherche(t.Fichier)
                    End If
                End If
                Dim liste As List(Of CoupurePub) = DetectionPubs.Coupures(t.Fichier)
                Dim jusqua As Double = DetectionPubs.AnalyseJusqua(t.Fichier)
                Dim limite As Double = If(finale, Double.MaxValue, jusqua - MargeEnDirectSecondes)
                If Not finale AndAlso liste Is Nothing AndAlso jusqua < 960 Then limite = 0          ' (la premiere liste vient apres 15 minutes de film)
                If finale OrElse limite - position >= PasMiniSecondes Then
                    Dim coupes As List(Of CoupurePub) = If(liste Is Nothing, New List(Of CoupurePub), liste.Where(Function(c) c.Sauter AndAlso c.Fin > c.Debut).OrderBy(Function(c) c.Debut).ToList())
                    If t.Abandon Then Return
                    If finale AndAlso position = 0 AndAlso coupes.Count = 0 AndAlso Not ecrit Then
                        ' rien a couper : le brut devient le fichier
                        If File.Exists(t.Fichier) Then File.Move(t.Fichier, t.Final, True)
                        t.Reussi = False
                        DiagLog("Enregistrement TV : aucune pub trouvée, fichier gardé entier : " & t.Final)
                        Return
                    End If
                    For Each b As Double() In Intervalles(position, limite, coupes)
                        gardee += Extraire(ffmpeg, t.Fichier, t.Final, b(0), b(1), gardee, t)
                        If t.Abandon Then Return
                        ecrit = True
                    Next
                    If Not finale Then position = limite
                End If
                If finale Then Exit Do
                ' Recherche des pubs echouee au demarrage (fichier encore trop court, flux TNT lent a venir : « film illisible ou trop court ») : elle est relancee toutes les 90 s, jamais plus de 20 fois.
                If liste Is Nothing AndAlso jusqua <= 0 AndAlso essaisPubs < 20 AndAlso (Date.Now - dernierEssaiPubs).TotalSeconds >= 90 AndAlso TailleDuFichier(t.Fichier) > 20000000L Then
                    essaisPubs += 1
                    dernierEssaiPubs = Date.Now
                    DetectionPubs.Chercher(t.Fichier, aNouveau:=True)
                End If
                For i As Integer = 1 To 10
                    If t.Fini Then Exit For
                    Threading.Thread.Sleep(3000)
                Next
            Loop
            t.Reussi = ecrit
            If ecrit Then DiagLog("Enregistrement TV : fichier sans pub écrit (" & CInt(gardee / 60) & " min) : " & t.Final)
        Catch ex As Exception
            t.Reussi = False
            DiagLog("Enregistrement TV : coupure des pubs en direct impossible (" & ex.GetType().Name & " : " & ex.Message & ") : " & t.Final)
        End Try
    End Sub

    ''' <summary>Les morceaux a garder entre <paramref name="de"/> et <paramref name="a"/> (a = MaxValue : jusqu'a la fin ; second = -1), sans les coupures.</summary>
    Private Function Intervalles(de As Double, a As Double, coupes As List(Of CoupurePub)) As List(Of Double())
        Dim liste As New List(Of Double())
        Dim cur As Double = de
        For Each c As CoupurePub In coupes
            If c.Fin <= cur Then Continue For
            If c.Debut >= a Then Exit For
            If c.Debut - cur > 1 Then liste.Add({cur, c.Debut})
            cur = Math.Max(cur, c.Fin)
            If cur >= a Then Exit For
        Next
        If a = Double.MaxValue Then
            liste.Add({cur, -1})
        ElseIf a - cur > 1 Then
            liste.Add({cur, a})
        End If
        Return liste
    End Function

    ''' <summary>Recopie [<paramref name="a"/>, <paramref name="b"/>] du brut a la suite du fichier propre ; les temps reprennent la ou le fichier propre s'arrete. Retourne la duree ecrite.</summary>
    Private Function Extraire(ffmpeg As String, brut As String, propre As String, a As Double, b As Double, decalage As Double, Optional t As Travail = Nothing) As Double
        Dim morceau As String = propre & ".morceau"
        ' Un brut dont les horodatages sautent (la chaine change de base de temps a chaque pub : « timestamp discontinuity ») : chercher « -ss » AVANT l'entree tombe au mauvais endroit
        ' et le morceau se remplit de n'importe quoi (08/12/2026 : fichier sans pub de 62 min pour 33 min de film). Cherche apres l'entree, ffmpeg suit alors les sauts et le temps est celui de la recherche des pubs.
        Dim attendu As Double = If(b > 0, b - a, DetectionPubs.AnalyseJusqua(brut) - a)
        Dim duree As Double = 0
        For essai As Integer = 0 To 1
            Dim sortieSeek As Boolean = (t IsNot Nothing AndAlso t.SeekSurLaSortie) OrElse essai = 1
            If File.Exists(morceau) Then File.Delete(morceau)
            Dim info As New ProcessStartInfo(ffmpeg) With {.UseShellExecute = False, .CreateNoWindow = True, .RedirectStandardError = True}
            For Each x As String In {"-hide_banner", "-loglevel", "error", "-y"}
                info.ArgumentList.Add(x)
            Next
            If Not sortieSeek Then
                info.ArgumentList.Add("-ss")
                info.ArgumentList.Add(a.ToString("0.###", CultureInfo.InvariantCulture))
            End If
            info.ArgumentList.Add("-i")
            info.ArgumentList.Add(brut)
            If sortieSeek Then
                info.ArgumentList.Add("-ss")
                info.ArgumentList.Add(a.ToString("0.###", CultureInfo.InvariantCulture))
            End If
            If b > 0 Then
                info.ArgumentList.Add("-t")
                info.ArgumentList.Add((b - a).ToString("0.###", CultureInfo.InvariantCulture))
            End If
            For Each x As String In {"-map", "0", "-c", "copy", "-output_ts_offset", decalage.ToString("0.###", CultureInfo.InvariantCulture), "-f", "mpegts", morceau}
                info.ArgumentList.Add(x)
            Next
            Using p As Process = Process.Start(info)
                If t IsNot Nothing Then t.Ffmpeg = p
                Try
                    If t IsNot Nothing AndAlso t.Abandon Then
                        Try
                            p.Kill()
                        Catch ex As Exception
                        End Try
                    End If
                    p.StandardError.ReadToEnd()
                    p.WaitForExit()
                Finally
                    If t IsNot Nothing Then t.Ffmpeg = Nothing
                End Try
                If t IsNot Nothing AndAlso t.Abandon Then
                    If File.Exists(morceau) Then File.Delete(morceau)
                    Return 0
                End If
                If p.ExitCode <> 0 Then Throw New IOException("ffmpeg a refusé un morceau (code " & p.ExitCode & ")")
            End Using
            If Not File.Exists(morceau) OrElse New FileInfo(morceau).Length = 0 Then
                If File.Exists(morceau) Then File.Delete(morceau)          ' (un morceau vide, comme apres la derniere pub du fichier : ne pas laisser « .morceau » dans le dossier)
                Return 0
            End If
            duree = DureeDuMorceau(ffmpeg, morceau)
            ' (10.207) Morceau bien plus GROS que prevu (satellite, 09/12/2026 : sans pub de 5178 Mo pour un brut de 5002 Mo, duree lue pourtant normale) : refait de la meme facon.
            Dim analyse As Double = DetectionPubs.AnalyseJusqua(brut)
            If attendu > 0 AndAlso analyse > 60 Then
                Dim tailleAttendue As Double = TailleDuFichier(brut) / analyse * attendu
                Dim tailleMorceau As Long = TailleDuFichier(morceau)
                If tailleMorceau > tailleAttendue * 1.7 + 30000000 Then
                    DiagLog("Enregistrement TV : morceau trop gros (de " & CInt(a) & " s, " & CInt(attendu) & " s prevues, " & CInt(duree) & " s lues, " & (tailleMorceau \ 1048576) & " Mo au lieu d'environ " & CLng(tailleAttendue / 1048576) & " Mo" & If(sortieSeek, ", en suivant les sauts", "") & ") : " & brut)
                    If essai = 0 AndAlso Not sortieSeek Then
                        If t IsNot Nothing Then t.SeekSurLaSortie = True
                        Continue For
                    End If
                End If
            End If
            ' Un morceau bien plus long que prevu = la recherche est tombee au mauvais endroit : on le refait en cherchant apres l'entree, et les suivants aussi.
            If essai = 0 AndAlso Not sortieSeek AndAlso attendu > 0 AndAlso duree > attendu * 1.15 + 30 Then
                DiagLog("Enregistrement TV : morceau trop long (" & CInt(duree) & " s au lieu de " & CInt(attendu) & " s), refait en suivant les sauts d'horodatage : " & brut)
                If t IsNot Nothing Then t.SeekSurLaSortie = True
                Continue For
            End If
            Exit For
        Next
        Using entree As New FileStream(morceau, FileMode.Open, FileAccess.Read, FileShare.Read)
            Using sortie As New FileStream(propre, FileMode.Append, FileAccess.Write, FileShare.Read Or FileShare.Delete)
                entree.CopyTo(sortie)
            End Using
        End Using
        File.Delete(morceau)
        Return duree
    End Function

    Private Function DureeDuMorceau(ffmpeg As String, fichier As String) As Double
        Try
            Dim info As New ProcessStartInfo(ffmpeg) With {.UseShellExecute = False, .CreateNoWindow = True, .RedirectStandardError = True}
            For Each x As String In {"-hide_banner", "-i", fichier}
                info.ArgumentList.Add(x)
            Next
            Using p As Process = Process.Start(info)
                Dim texte As String = p.StandardError.ReadToEnd()
                p.WaitForExit()
                Dim m As System.Text.RegularExpressions.Match = System.Text.RegularExpressions.Regex.Match(texte, "Duration:\s*(\d+):(\d+):(\d+(?:\.\d+)?)")
                If m.Success Then Return Integer.Parse(m.Groups(1).Value) * 3600.0 + Integer.Parse(m.Groups(2).Value) * 60.0 + Double.Parse(m.Groups(3).Value, CultureInfo.InvariantCulture)
            End Using
        Catch ex As Exception
        End Try
        Return 0
    End Function

    ''' <summary>Apres le dernier morceau : le brut est efface (ou garde si la case « copie complete » est cochee). S'il y a eu un souci, le brut devient le fichier : rien n'est perdu.</summary>
    Private Sub ApresLeNettoyage(t As Travail)
        If t.Abandon Then Exit Sub          ' (« Supprimer » : les fichiers vont a la corbeille, rien n'est termine ni deplace)
        Dim brut As String = t.Fichier
        Dim propre As String = t.Final
        If Not File.Exists(brut) Then Exit Sub          ' (rien recu, ou deja devenu le fichier)
        Dim ok As Boolean = t.Reussi AndAlso File.Exists(propre) AndAlso TailleDuFichier(propre) > TailleDuFichier(brut) * 0.3 AndAlso TailleDuFichier(propre) <= TailleDuFichier(brut) * TailleMaxSansPub
        If Not ok AndAlso t.Reussi AndAlso File.Exists(propre) Then ok = RefaireLeFichierSansPub(t)
        If Not ok Then
            ' (10.204) La raison est notee (tailles, reussite), et le fichier sans pub refuse n'est plus efface : il est garde a cote « (sans pub a verifier) ».
            Dim taillePropre As Long = TailleDuFichier(propre)
            Dim tailleBrut As Long = TailleDuFichier(brut)
            Dim aVerifier As String = Path.Combine(Path.GetDirectoryName(propre), Path.GetFileNameWithoutExtension(propre) & " (sans pub à vérifier).ts")
            If File.Exists(propre) Then
                If taillePropre > 0 Then
                    File.Move(propre, aVerifier, True)
                Else
                    File.Delete(propre)
                End If
            End If
            File.Move(brut, propre, True)
            DiagLog("Enregistrement TV : le fichier sans pub n'a pas pu être fait (reussi=" & t.Reussi & " ; sans pub " & (taillePropre \ 1048576) & " Mo ; brut " & (tailleBrut \ 1048576) & " Mo), l'enregistrement complet est gardé : " & propre & If(taillePropre > 0, " ; le fichier refusé est gardé : " & aVerifier, ""))
            Exit Sub
        End If
        Noter(FichierRetirees(), propre)
        DetectionPubs.Effacer(brut)
        If t.GarderCopie Then
            File.Move(brut, Path.Combine(Path.GetDirectoryName(propre), Path.GetFileNameWithoutExtension(propre) & " (complet avec pubs).ts"), True)
        Else
            File.Delete(brut)
        End If
    End Sub

    ''' <summary>(10.207) Le fichier sans pub ecrit au fil de l'eau a une taille impossible : il est refait en une fois depuis le brut, en suivant les sauts d'horodatage.
    ''' Retourne Vrai si le nouveau fichier a une taille normale et a pris sa place.</summary>
    Private Function RefaireLeFichierSansPub(t As Travail) As Boolean
        Dim refait As String = t.Final & ".refait"
        Try
            Dim liste As List(Of CoupurePub) = DetectionPubs.Coupures(t.Fichier)
            If liste Is Nothing Then Return False
            Dim coupes As List(Of CoupurePub) = liste.Where(Function(c) c.Sauter AndAlso c.Fin > c.Debut).OrderBy(Function(c) c.Debut).ToList()
            If coupes.Count = 0 Then Return False
            DiagLog("Enregistrement TV : taille du fichier sans pub anormale, il est refait depuis le brut : " & t.Final)
            Dim ffmpeg As String = MesureSonVideos.CheminFfmpeg()
            If File.Exists(refait) Then File.Delete(refait)
            t.SeekSurLaSortie = True
            Dim gardee As Double = 0
            For Each b As Double() In Intervalles(0, Double.MaxValue, coupes)
                gardee += Extraire(ffmpeg, t.Fichier, refait, b(0), b(1), gardee, t)
                If t.Abandon Then Return False
            Next
            Dim taille As Long = TailleDuFichier(refait)
            Dim tailleBrut As Long = TailleDuFichier(t.Fichier)
            If taille <= tailleBrut * 0.3 OrElse taille > tailleBrut * TailleMaxSansPub Then
                DiagLog("Enregistrement TV : fichier refait refusé aussi (" & (taille \ 1048576) & " Mo pour un brut de " & (tailleBrut \ 1048576) & " Mo)")
                Return False
            End If
            File.Move(refait, t.Final, True)
            DiagLog("Enregistrement TV : fichier sans pub refait (" & CInt(gardee / 60) & " min, " & (taille \ 1048576) & " Mo) : " & t.Final)
            Return True
        Catch ex As Exception
            DiagLog("Enregistrement TV : fichier sans pub non refait (" & ex.Message & ") : " & t.Final)
            Return False
        Finally
            Try
                If File.Exists(refait) Then File.Delete(refait)
                If File.Exists(refait & ".morceau") Then File.Delete(refait & ".morceau")
            Catch ex As Exception
            End Try
        End Try
    End Function

    ''' <summary>Ecrit dans <paramref name="cible"/> une copie de <paramref name="fichier"/> sans les coupures (le fichier d'origine n'est jamais touche), verifie sa taille
    ''' et la met a sa place. Le format est celui de l'extension de la cible. Retourne Vrai si c'est fait.</summary>
    Friend Function CopierSansLesCoupures(fichier As String, cible As String, coupes As List(Of CoupurePub), Optional annule As Func(Of Boolean) = Nothing) As Boolean
        Dim ffmpeg As String = MesureSonVideos.CheminFfmpeg()
        If Not File.Exists(ffmpeg) Then Return False
        Dim dossier As String = Path.GetDirectoryName(cible)
        Dim travail As String = Path.Combine(dossier, Path.GetFileNameWithoutExtension(cible) & " (en cours)" & Path.GetExtension(cible))
        Dim morceau As String = travail & ".morceau"
        Try
            If File.Exists(travail) Then File.Delete(travail)
            Dim position As Double = 0
            Dim bornes As New List(Of Double())
            For Each c As CoupurePub In coupes
                If c.Debut - position > 1 Then bornes.Add({position, c.Debut})
                position = Math.Max(position, c.Fin)
            Next
            bornes.Add({position, -1})          ' (jusqu'a la fin)
            ' (10.211) Fichier .ts : un morceau a la fois, comme pendant un enregistrement. La liste « inpoint / outpoint » n'enlevait RIEN sur un flux satellite dont les horodatages
            ' ne partent pas de zero (copie de 2 h 11 pour un original de 2 h 11, refusee pour sa taille, 10/12/2026).
            If String.Equals(Path.GetExtension(cible), ".ts", StringComparison.OrdinalIgnoreCase) Then
                Dim gardee As Double = 0
                For Each b As Double() In bornes
                    If annule IsNot Nothing AndAlso annule() Then Throw New OperationCanceledException("annulée")
                    gardee += Extraire(ffmpeg, fichier, travail, b(0), b(1), gardee)
                Next
                If annule IsNot Nothing AndAlso annule() Then Throw New OperationCanceledException("annulée")
            Else
            ' Une seule passe de ffmpeg : la liste « fichier / inpoint / outpoint » garde des temps qui se suivent (sans recopie de l'image).
            Dim lignes As New List(Of String)
            For Each b As Double() In bornes
                lignes.Add("file '" & fichier.Replace("\", "/").Replace("'", "'\''") & "'")
                lignes.Add("inpoint " & b(0).ToString("0.###", CultureInfo.InvariantCulture))
                If b(1) > 0 Then lignes.Add("outpoint " & b(1).ToString("0.###", CultureInfo.InvariantCulture))
            Next
            File.WriteAllLines(morceau, lignes, New System.Text.UTF8Encoding(False))
            Dim info As New ProcessStartInfo(ffmpeg) With {.UseShellExecute = False, .CreateNoWindow = True}
            For Each a As String In {"-hide_banner", "-loglevel", "error", "-y", "-f", "concat", "-safe", "0", "-i", morceau, "-map", "0", "-c", "copy", travail}
                info.ArgumentList.Add(a)
            Next
            Using p As Process = Process.Start(info)
                While Not p.WaitForExit(500)
                    If annule IsNot Nothing AndAlso annule() Then
                        p.Kill()
                        p.WaitForExit()
                    End If
                End While
                If annule IsNot Nothing AndAlso annule() Then Throw New OperationCanceledException("annulée")
                If p.ExitCode <> 0 Then Throw New IOException("ffmpeg a refusé la coupure (code " & p.ExitCode & ")")
            End Using
            End If
            If File.Exists(morceau) Then File.Delete(morceau)
            Dim avant As Long = TailleDuFichier(fichier)
            Dim apres As Long = TailleDuFichier(travail)
            Dim retire As Double = coupes.Sum(Function(c) c.Fin - c.Debut)
            If apres < avant * 0.3 OrElse apres >= avant Then Throw New IOException("le fichier sans pub paraît faux (" & (apres \ 1048576) & " Mo au lieu de " & (avant \ 1048576) & " Mo)")
            File.Move(travail, cible, True)
            DiagLog("Sans pub : " & coupes.Count & " pub(s) retirée(s), " & CInt(retire / 60) & " min : " & cible)
            Return True
        Catch ex As Exception
            DiagLog("Sans pub : copie non faite (" & ex.Message & ") : " & fichier)
            Try
                If File.Exists(travail) Then File.Delete(travail)
                If File.Exists(morceau) Then File.Delete(morceau)
            Catch ex2 As Exception
            End Try
            Return False
        End Try
    End Function

    Friend Sub AttendreLaRecherche(fichier As String)
        Dim limite As Date = Date.Now.AddHours(12)
        While DetectionPubs.EnRecherche(fichier) AndAlso Date.Now < limite
            Threading.Thread.Sleep(5000)
        End While
    End Sub

    Private Function SansAdresse(ex As Exception) As String
        If TypeOf ex Is OperationCanceledException Then Return "plus rien reçu pendant 20 s"
        If TypeOf ex Is HttpRequestException Then Return "serveur injoignable"
        Return If(ex.Message.Contains("://"), ex.GetType().Name, ex.Message)
    End Function

    Private Function PlaceLibreMo(fichier As String) As Long
        Try
            Dim racine As String = Path.GetPathRoot(Path.GetFullPath(fichier))
            If racine.StartsWith("\\") Then Return Long.MaxValue          ' (partage reseau : place inconnue)
            Return New DriveInfo(racine).AvailableFreeSpace \ 1048576
        Catch ex As Exception
            Return Long.MaxValue
        End Try
    End Function

    ''' <summary>Au moins un enregistrement tourne (Slide ne se relance pas tout seul pendant ce temps).</summary>
    Friend Function EnCours() As Boolean
        SyncLock _verrou
            Return _enCours.Count > 0
        End SyncLock
    End Function

    ''' <summary>Heure de fin prevue de ce fichier s'il s'enregistre maintenant (Nothing sinon).</summary>
    ''' <summary>Le fichier propre qui correspond a un « brut » (« Nom (brut).ts » -> « Nom.ts »), sinon le fichier lui-meme. Les enregistrements en cours sont suivis sous le nom propre.</summary>
    Friend Function VersLeFinal(fichier As String) As String
        If Not EstUnBrut(fichier) Then Return fichier
        Dim nom As String = Path.GetFileNameWithoutExtension(fichier)
        Return Path.Combine(Path.GetDirectoryName(fichier), nom.Substring(0, nom.Length - SuffixeBrut.Length) & ".ts")
    End Function

    Friend Function FinPrevue(fichier As String) As Date?
        fichier = VersLeFinal(fichier)
        SyncLock _verrou
            Dim t As Travail = Nothing
            If _enCours.TryGetValue(fichier, t) Then Return t.FinLe
            Return Nothing
        End SyncLock
    End Function

    ''' <summary>Les pubs de cet enregistrement en cours sont-elles coupees au fil de l'enregistrement ?</summary>
    Friend Function CoupeEnDirect(fichier As String) As Boolean
        fichier = VersLeFinal(fichier)
        SyncLock _verrou
            Dim t As Travail = Nothing
            Return _enCours.TryGetValue(fichier, t) AndAlso t.SansPub
        End SyncLock
    End Function

    ''' <summary>Ce fichier (le « brut » d'un enregistrement dont les pubs sont coupees en direct) est-il ecrit en ce moment par un enregistrement que Slide suit (pas fini) ?</summary>
    ''' <summary>Nombre d'enregistrements suivis par Slide en ce moment (pour le journal du « REC »).</summary>
    Friend Function NombreEnCours() As Integer
        SyncLock _verrou
            Return _enCours.Values.Where(Function(t) Not t.Fini).Count()
        End SyncLock
    End Function

    ''' <summary>Un enregistrement (avec ou sans coupure des pubs) est en cours : le « REC » reste a l ecran meme quand aucune recherche de pubs ne tourne.</summary>
    Friend Function EnregistrementAvecPubsCoupees() As Boolean
        SyncLock _verrou
            For Each t As Travail In _enCours.Values
                If Not t.Fini Then Return True
            Next
        End SyncLock
        Return False
    End Function

    Friend Function EstEnregistreEnCeMoment(fichier As String) As Boolean
        SyncLock _verrou
            For Each t As Travail In _enCours.Values
                If Not t.Fini AndAlso String.Equals(t.Fichier, fichier, StringComparison.OrdinalIgnoreCase) Then Return True
            Next
        End SyncLock
        Return False
    End Function

    ''' <summary>Le fichier « brut » d'un enregistrement dont les pubs sont coupees en direct (il n'est pas montre dans la liste).</summary>
    Friend Function EstUnBrut(fichier As String) As Boolean
        Return Path.GetFileNameWithoutExtension(fichier).EndsWith(SuffixeBrut, StringComparison.OrdinalIgnoreCase)
    End Function

    ''' <summary>Arret demande a la main : il ne repartira pas, meme si l'heure de la ligne n'est pas finie.</summary>
    ''' <summary>« Supprimer » sur un enregistrement en cours : l'enregistrement s'arrete, le nettoyage des pubs aussi (ffmpeg est ferme), sans rien ecrire. Rend Vrai quand plus rien ne tourne
    ''' sur ce fichier (jusqu'a 30 secondes d'attente) : les fichiers peuvent alors etre mis a la corbeille.</summary>
    Friend Function ArreterEtSupprimer(fichier As String) As Boolean
        Dim final As String = VersLeFinal(fichier)
        Dim brut As String = Path.Combine(Path.GetDirectoryName(final), Path.GetFileNameWithoutExtension(final) & SuffixeBrut & ".ts")
        Arreter(final)
        Dim t As Travail = Nothing
        SyncLock _verrou
            If _enCours.TryGetValue(final, t) Then t.Abandon = True
        End SyncLock
        If t Is Nothing Then Return True
        DetectionPubs.Arreter(brut)
        Try
            Dim p As Process = t.Ffmpeg
            If p IsNot Nothing AndAlso Not p.HasExited Then p.Kill()
        Catch ex As Exception
        End Try
        Dim limite As Date = Date.Now.AddSeconds(30)
        While Date.Now < limite
            SyncLock _verrou
                If Not _enCours.ContainsKey(final) Then Return True
            End SyncLock
            Threading.Thread.Sleep(300)
        End While
        Return False
    End Function

    Friend Sub Arreter(fichier As String)
        fichier = VersLeFinal(fichier)
        Try
            Directory.CreateDirectory(DossierPoste())
            Dim gardes As List(Of String) = If(File.Exists(FichierDesArretes()), File.ReadAllLines(FichierDesArretes()).TakeLast(50).ToList(), New List(Of String))
            gardes.Add(fichier)
            File.WriteAllLines(FichierDesArretes(), gardes)
            Directory.CreateDirectory(DossierEtatEnregistreur())
            File.WriteAllText(FichierEtatEnregistreur(IdentifiantDe(fichier), ".arret"), Date.Now.Ticks.ToString(CultureInfo.InvariantCulture))
        Catch ex As Exception
            DiagLog("Enregistrement TV : arret non retenu : " & ex.Message)
        End Try
        SyncLock _verrou
            Dim t As Travail = Nothing
            If _enCours.TryGetValue(fichier, t) Then t.Annulation.Cancel()
        End SyncLock
    End Sub

    ' ------------------------------------------------------------------------------------------
    ' La ligne de la minuterie
    ' ------------------------------------------------------------------------------------------

    ''' <summary>Le type vient d'etre choisi (ou « Modifier les options ») : chaine, duree, marges, dossier.</summary>
    Friend Sub Choisir(r As Integer)
        Dim grille As DataGridView = Form4.GrilleCourante
        Dim ligne As DataGridViewRow = grille.Rows(r)
        Dim ancien As String = Convert.ToString(ligne.Cells("Argument").Value)
        Dim dejaUnEnregistrement As Boolean = Reglage(ancien, "Url") <> "" AndAlso Reglage(ancien, "Dossier") <> ""
        Dim diffuser As Boolean = EstDiffusion(Convert.ToString(ligne.Cells("Type").Value))
        ' Sablier jusqu'a ce que la fenetre soit affichee (lecture des listes de chaines).
        Form4.UseWaitCursor = True
        Cursor.Current = Cursors.WaitCursor
        Using f As New FormEnregistrementTV()
            Dim jourPropose As Integer = (CInt(Date.Now.DayOfWeek) + 6) Mod 7
            Dim heurePropose As String = Date.Now.Date.AddHours(Date.Now.Hour).AddMinutes(Math.Ceiling(Date.Now.Minute / 5.0) * 5).ToString("HHmm", CultureInfo.InvariantCulture)
            If Reglage(ancien, "HeureEnr") <> "" AndAlso Integer.TryParse(Reglage(ancien, "JourEnr"), jourPropose) Then heurePropose = Reglage(ancien, "HeureEnr")
            Dim jourLibre As Boolean = False
            If Not diffuser Then
                ' « Enregistrement TV » : le debut montre le jour et l'heure de la ligne de la minuterie (ils y sont aussi ecrits au OK).
                Dim masqueLigne As Integer = JoursPerso.MasqueDuJour(Convert.ToString(ligne.Cells("Jour").FormattedValue))
                If masqueLigne > 0 AndAlso (masqueLigne And (masqueLigne - 1)) = 0 Then
                    jourPropose = CInt(Math.Log2(masqueLigne))
                ElseIf masqueLigne <> 0 Then
                    jourLibre = True
                End If
                Dim hLigne As DateTime? = CalendarCell.LireHeure(ligne.Cells("Heure").Value)
                If hLigne.HasValue Then heurePropose = hLigne.Value.ToString("HHmm", CultureInfo.InvariantCulture)
            End If
            f.Preparer(diffuser, jourPropose, heurePropose, Reglage(ancien, "Nom"), If(dejaUnEnregistrement, AvecDateLigne(ancien), Not diffuser), jourLibre)
            If diffuser Then f.Controle = Function(debut As Date, duree As Integer, apres As Integer) ControlerDiffusion(JoursPerso.CodeTri(Convert.ToString(ligne.Cells("Jour").FormattedValue), Microsoft.VisualBasic.Left(Convert.ToString(ligne.Cells("Heure").FormattedValue), 5)), debut, duree, apres)          ' (le code « tri » n'est recalcule qu'a l'enregistrement des reglages : jour et heure affiches)
            AddHandler f.Shown, Sub() Form4.UseWaitCursor = False
            Dim nomAction As String = If(dejaUnEnregistrement, Convert.ToString(ligne.Cells("Action").Value), "")
            Dim sourceDeLaLigne As String = If(dejaUnEnregistrement, NomCourtDeLaSource(Reglage(ancien, "Url")), "")
            If sourceDeLaLigne <> "" AndAlso nomAction.EndsWith(" (" & sourceDeLaLigne & ")", StringComparison.OrdinalIgnoreCase) Then nomAction = nomAction.Substring(0, nomAction.Length - sourceDeLaLigne.Length - 3)          ' (la liste des chaines ne connait que le nom seul)
            f.Proposer(nomAction,
                       If(dejaUnEnregistrement, Reglage(ancien, "Url"), ""),
                       If(dejaUnEnregistrement, DureeEnMinutes(Convert.ToString(ligne.Cells("Durée").Value)), 60),
                       Minutes(ancien, "Avant", AvantParDefaut), Minutes(ancien, "Apres", ApresParDefaut),
                       String.Equals(Reglage(ancien, "SansPub"), "True", StringComparison.OrdinalIgnoreCase),
                       String.Equals(Reglage(ancien, "Copie"), "True", StringComparison.OrdinalIgnoreCase),
                       String.Equals(Reglage(ancien, "DansSlide"), "True", StringComparison.OrdinalIgnoreCase),
                       If(dejaUnEnregistrement, Reglage(ancien, "Dossier"), DernierDossier))
            Dim reponse As DialogResult
            Try
                reponse = f.ShowDialog(Form4)
            Finally
                Form4.UseWaitCursor = False
            End Try
            If reponse <> DialogResult.OK Then
                If Not dejaUnEnregistrement Then
                    ligne.Cells("Action") = New DataGridViewTextBoxCell          ' (la liste de l'ancien type refuserait une case vide)
                    For Each colonne As String In {"Action", "Play", "Durée", "Argument"}
                        ligne.Cells(colonne).Value = ""
                    Next
                End If
                Exit Sub
            End If
            ligne.Cells("Action") = New DataGridViewTextBoxCell
            ' (10.205) La case Action montre aussi la source : « TF1 (Satellite) ». NomPourLeFichier ne la rajoute pas deux fois.
            Dim sourceAction As String = NomCourtDeLaSource(f.Adresse)
            ligne.Cells("Action").Value = If(sourceAction <> "" AndAlso Not f.Chaine.EndsWith("(" & sourceAction & ")", StringComparison.OrdinalIgnoreCase), f.Chaine & " (" & sourceAction & ")", f.Chaine)
            If Not diffuser Then
                Dim hh As Integer = CInt(Val(Microsoft.VisualBasic.Left(f.HeureEnregistrement, 2))), mm As Integer = CInt(Val(Microsoft.VisualBasic.Right(f.HeureEnregistrement, 2)))
                ligne.Cells("Heure").Value = DateTime.Today.AddHours(hh).AddMinutes(mm)
                If Not jourLibre Then ligne.Cells("Jour").Value = JoursPerso.ValeurDuJour(1 << f.JourEnregistrement)
            End If
            ligne.Cells("Play").Value = "Voir"
            ligne.Cells("Play").ToolTipText = "Voir les enregistrements"
            ligne.Cells("Durée").Value = TimeSpan.FromMinutes(f.DureeMinutes).ToString("hh\:mm\:ss")
            ligne.Cells("Argument").Value = "!/Url:" & f.Adresse & "!/Avant:" & f.Avant & "!/Apres:" & f.Apres & "!/Dossier:" & f.Dossier & "!/Date:" & f.AvecDate & If(f.SansPub, "!/SansPub:True", "") & If(f.SansPub AndAlso f.GarderCopie, "!/Copie:True", "") & If(f.DansSlide, "!/DansSlide:True", "") &
                If(diffuser, "!/JourEnr:" & f.JourEnregistrement & "!/HeureEnr:" & f.HeureEnregistrement & If(f.NomEnregistrement <> "", "!/Nom:" & f.NomEnregistrement, ""), "")          ' (Enregistrer & Diffuser : quand l'enregistrement commence ; l'heure de la ligne est la diffusion)
            ' Enregistrer & Diffuser : la case Volume montre le volume utilise a la diffusion (volume TV par defaut) au lieu de rester vide ; un volume deja choisi n'est pas touche.
            Dim volumeActuel As String = Convert.ToString(ligne.Cells("Volume").Value).Trim()
            If (volumeActuel = "" OrElse (Not dejaUnEnregistrement AndAlso volumeActuel = "100")) Then ligne.Cells("Volume").Value = VolumeTVParDefault.ToString()          ' (une ligne neuve porte « 100 » d'office : ce n'est pas un choix)
            DernierDossier = f.Dossier
        End Using
    End Sub

    ''' <summary>Le dossier des enregistrements de cette ligne.</summary>
    Friend Function DossierDeLaLigne(argument As String) As String
        Dim d As String = Reglage(argument, "Dossier")
        Return If(d = "", DernierDossier, d)
    End Function

End Module
