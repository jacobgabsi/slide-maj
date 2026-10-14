Option Strict On
Option Explicit On

''' <summary>« Préparer les coupures N minutes avant l'heure » (case de l'aperçu, 03/12/2026 : « quand le fichier est sur un réseau lent ça bug
''' complètement et ça n'avance pas ») : les pubs d'une ligne Film ainsi cochée ne sont pas cherchées pendant l'aperçu, mais dans les N minutes
''' qui précèdent son heure (N choisi dans l'aperçu, 10 par défaut) ; la liste est alors prête quand le film commence. Regardé toutes les 20 secondes, même pendant qu'un autre film joue.</summary>
Friend Module PubsAvantLHeure

    Friend Const AvanceParDefaut As Integer = 10          ' minutes

    Private _horloge As System.Windows.Forms.Timer
    Private ReadOnly _faites As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)          ' passages deja prepares (ligne + jour + heure)
    Private ReadOnly _derniers As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)          ' ligne « Replay » : dernier film prepare

    ''' <summary>Les reglages de la ligne demandent-ils la preparation avant l'heure ?</summary>
    Friend Function Demandee(reglages As String) As Boolean
        Return reglages IsNot Nothing AndAlso reglages.IndexOf("!/PubsAvant:True", StringComparison.OrdinalIgnoreCase) >= 0 AndAlso
               reglages.IndexOf("!/SansPub:True", StringComparison.OrdinalIgnoreCase) >= 0
    End Function

    ''' <summary>Combien de minutes avant l'heure (reglage « !/PubsMinutes:N » de la ligne, de 1 a 720).</summary>
    Friend Function Minutes(reglages As String) As Integer
        Dim trouve As Text.RegularExpressions.Match = Text.RegularExpressions.Regex.Match(If(reglages, ""), "!/PubsMinutes:(\d{1,4})", Text.RegularExpressions.RegexOptions.IgnoreCase)
        If Not trouve.Success Then Return AvanceParDefaut
        Return Math.Max(1, Math.Min(720, Integer.Parse(trouve.Groups(1).Value, Globalization.CultureInfo.InvariantCulture)))
    End Function

    ''' <summary>Case « Calcul automatique » : l'avance est calculee par Slide (AvancePubs) au lieu du nombre de minutes choisi.</summary>
    Friend Function Automatique(reglages As String) As Boolean
        Return reglages IsNot Nothing AndAlso reglages.IndexOf("!/PubsAuto:True", StringComparison.OrdinalIgnoreCase) >= 0
    End Function

    Private ReadOnly _calculs As New Dictionary(Of String, (Le As Date, Minutes As Integer))(StringComparer.OrdinalIgnoreCase)          ' avance calculee par passage
    Private ReadOnly _enCalcul As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

    ' Avance automatique : le temps de ce passage est-il venu ? L'avance est calculee en tache de fond et refaite toutes les 15 minutes (le reseau change).
    Private Function EstLHeure(action As String, passage As Date, cle As String) As Boolean
        SyncLock _faites
            Dim calcul As (Le As Date, Minutes As Integer) = Nothing
            Dim connu As Boolean = _calculs.TryGetValue(cle, calcul)
            If (Not connu OrElse (Date.Now - calcul.Le).TotalMinutes >= 15) AndAlso _enCalcul.Add(cle) Then Task.Run(Sub() Calculer(action, cle))
            Return connu AndAlso Date.Now >= passage.AddMinutes(-calcul.Minutes)
        End SyncLock
    End Function

    Private Sub Calculer(action As String, cle As String)
        Dim minutes As Integer = 0
        Try
            ' « Replay » : l'enregistrement le plus recent (celui d'une fois d'avant a a peu pres la meme taille).
            Dim film As String = If(action.Contains("#"c) AndAlso action.Contains("*"c), DernierEnregistrement(action), action)
            minutes = AvancePubs.Estimer(film)
        Catch ex As Exception
            DiagLog("Pubs avant l'heure (calcul, " & action & ") : " & ex.Message)
        End Try
        SyncLock _faites
            _enCalcul.Remove(cle)
            If minutes > 0 Then _calculs(cle) = (Date.Now, minutes)          ' (film absent : recalcule 20 secondes plus tard)
        End SyncLock
    End Sub

    ''' <summary>Appele par la minuterie (fil de l'ecran) : met en route sa propre horloge, une seule fois.</summary>
    Friend Sub Demarrer()
        If _horloge IsNot Nothing Then Return
        _horloge = New System.Windows.Forms.Timer With {.Interval = 20000}
        AddHandler _horloge.Tick, Sub(s As Object, e As EventArgs) Verifier()
        _horloge.Start()
        FormPourcentagePubs.Surveiller()          ' (petit pourcentage pendant les recherches)
        Verifier()
    End Sub

    ' Les lignes dont l'heure arrive dans leurs N minutes ; le disque (peut-etre un reseau lent) n'est touche qu'en tache de fond.
    Friend Sub Verifier()
        Try
            For Each l As Minuterie In LigneMinuterie.Cast(Of Minuterie)().ToList()
                If Not l.Actif OrElse Not String.Equals(l.Type, "Film", StringComparison.OrdinalIgnoreCase) OrElse Not Demandee(l.Argument) Then Continue For
                If TableauTuya.Ignoree(l) OrElse SautDuJour.EstSautee(l) Then Continue For
                Dim auto As Boolean = Automatique(l.Argument)
                Dim passage As Date = ProchainPassage(l.Tri, Date.Now, If(auto, AvancePubs.Maximum, Minutes(l.Argument)))
                If passage = Date.MinValue Then Continue For
                Dim cle As String = l.Action & "|" & passage.ToString("yyyyMMddHHmm")
                If auto Then
                    SyncLock _faites
                        If _faites.Contains(cle) Then Continue For
                    End SyncLock
                    If Not EstLHeure(l.Action, passage, cle) Then Continue For
                End If
                SyncLock _faites
                    If Not _faites.Add(cle) Then Continue For
                End SyncLock
                Dim action As String = l.Action
                Dim heure As String = passage.ToString("HH:mm")
                Task.Run(Sub() Preparer(action, heure, cle))
            Next
        Catch ex As Exception
            DiagLog("Pubs avant l'heure : " & ex.Message)
        End Try
    End Sub

    ' La minute ou la ligne sera jouee, si c'est dans les « avance » minutes qui viennent (sinon Date.MinValue).
    Private Function ProchainPassage(tri As String, maintenant As Date, avance As Integer) As Date
        For m As Integer = 0 To avance
            Dim t As Date = maintenant.AddMinutes(m)
            Dim jour As Integer = (CInt(t.DayOfWeek) + 6) Mod 7          ' lundi = 0 ... dimanche = 6
            If CStr(RTConvert(tri, jour)) = jour.ToString("00") & t.ToString("HHmm") Then Return t
        Next
        Return Date.MinValue
    End Function

    Private Sub Preparer(action As String, heure As String, cle As String)
        Dim replay As Boolean = action.Contains("#"c) AndAlso action.Contains("*"c)
        Try
            Dim film As String = If(replay, DernierEnregistrement(action), action)
            If Not DetectionPubs.Possible(film) Then          ' (reseau absent, enregistrement pas encore la : on reessaie dans 20 secondes)
                SyncLock _faites
                    _faites.Remove(cle)
                End SyncLock
                Return
            End If
            Dim nouveau As Boolean
            SyncLock _faites
                Dim avant As String = Nothing
                nouveau = Not _derniers.TryGetValue(cle, avant) OrElse Not String.Equals(avant, film, StringComparison.OrdinalIgnoreCase)
                _derniers(cle) = film
            End SyncLock
            If nouveau Then
                Dim prete As Boolean = DetectionPubs.Coupures(film) IsNot Nothing
                DiagLog("Pubs avant l'heure (" & heure & ") : " & If(prete, "liste deja prete", "recherche lancee") & " : " & film)
                DetectionPubs.Chercher(film)
            End If
            ' « Replay » : l'enregistrement du jour peut apparaitre apres le premier regard ; le dossier est relu 2 minutes plus tard.
            If replay Then
                Threading.Thread.Sleep(120000)
                SyncLock _faites
                    _faites.Remove(cle)
                End SyncLock
            End If
        Catch ex As Exception
            DiagLog("Pubs avant l'heure (" & action & ") : " & ex.Message)
        End Try
    End Sub

    ' Ligne « Replay » (dossier\#>MOT*.ext) : l'enregistrement le plus recent dont le nom contient MOT, comme a la lecture (ReplayCherche).
    Friend Function DernierEnregistrement(action As String) As String
        Dim barre As Integer = action.LastIndexOf("\"c)
        Dim etoile As Integer = action.IndexOf("*"c)
        If barre < 0 OrElse etoile < barre + 3 Then Return ""
        Dim dossier As String = action.Substring(0, barre)
        Dim mot As String = action.Substring(barre + 3, etoile - barre - 3)
        Dim extension As String = action.Substring(etoile)
        Dim trouve As String = ""
        Dim plusRecent As Date = New Date(1950, 1, 1)
        For Each chemin As String In FileHelper.GetFilesRecursive(dossier, extension)
            If chemin.Length > 258 Then Continue For
            If extension.EndsWith(".*", StringComparison.Ordinal) AndAlso Not EstUnFichierVideo(chemin) Then Continue For
            If IO.Path.GetFileNameWithoutExtension(chemin).IndexOf(mot, StringComparison.OrdinalIgnoreCase) < 0 Then Continue For
            Dim cree As Date = IO.File.GetCreationTime(chemin)
            If cree > plusRecent Then
                plusRecent = cree
                trouve = chemin
            End If
        Next
        Return trouve
    End Function

End Module
