Option Strict On
Option Explicit On

Imports System.IO
Imports System.Threading

''' <summary>« Convertir un fichier sans publicité » (clic droit d'une ligne Film des options, 06/12/2026) : une COPIE du film sans ses coupures publicitaires est ecrite a cote
''' (« nom (sans pub).ext »). Le film d'origine n'est jamais modifie. Les pubs sont cherchees comme pour « Enlever les pubs » (DetectionPubs) puis ffmpeg recopie les
''' morceaux a garder, sans recompresser. Travail en tache de fond ; un message dit a la fin ce qui a ete fait.</summary>
Friend Module ConvertirSansPub

    Private ReadOnly _verrou As New Object
    Private ReadOnly _enCours As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

    Friend Function NomDeLaCopie(fichier As String) As String
        Return Path.Combine(Path.GetDirectoryName(fichier), Path.GetFileNameWithoutExtension(fichier) & " (sans pub)" & Path.GetExtension(fichier))
    End Function

    Friend Const TypeMinuterie As String = "Sans Pub"
    Private _horloge As System.Windows.Forms.Timer
    Private ReadOnly _dejaFait As New HashSet(Of String)

    ''' <summary>Fenetre « Ouvrir » pour choisir le film (depart : le fichier ou dossier donne). "" si annule.</summary>
    Friend Function ChoisirUnFichier(parent As System.Windows.Forms.IWin32Window, depart As String) As String
        Using f As New System.Windows.Forms.OpenFileDialog With {.Title = "Film à convertir sans publicité", .Filter = "Vidéos|*.ts;*.mp4;*.mkv;*.avi;*.mov;*.mpg;*.mpeg;*.m4v;*.wmv|Tous les fichiers|*.*"}
            Try
                Dim dossier As String = If(String.IsNullOrWhiteSpace(depart), "", If(Directory.Exists(depart), depart, Path.GetDirectoryName(depart)))
                If Directory.Exists(dossier) Then f.InitialDirectory = dossier
            Catch ex As Exception
            End Try
            Return If(f.ShowDialog(parent) = System.Windows.Forms.DialogResult.OK, f.FileName, "")
        End Using
    End Function

    ''' <summary>La ligne « Sans Pub » de la minuterie : le film a convertir (Action). A l'heure de la ligne, la copie sans pub est faite en tache de fond, sans rien afficher.</summary>
    Friend Sub Choisir(r As Integer)
        Dim grille As System.Windows.Forms.DataGridView = Form4.GrilleCourante
        Dim ligne As System.Windows.Forms.DataGridViewRow = grille.Rows(r)
        Dim ancien As String = Convert.ToString(ligne.Cells("Action").Value)
        Dim fichier As String = ChoisirUnFichier(Form4, If(File.Exists(ancien), ancien, ""))
        If fichier = "" Then
            If Not File.Exists(ancien) Then
                ligne.Cells("Action") = New System.Windows.Forms.DataGridViewTextBoxCell          ' (la liste de l'ancien type refuserait une case vide)
                For Each colonne As String In {"Action", "Play", "Durée", "Argument"}
                    ligne.Cells(colonne).Value = ""
                Next
            End If
            Exit Sub
        End If
        ligne.Cells("Action") = New System.Windows.Forms.DataGridViewTextBoxCell
        ligne.Cells("Action").Value = fichier
        ligne.Cells("Play").Value = ""
        ligne.Cells("Durée").Value = "00:01:00"
        ligne.Cells("Argument").Value = ""
    End Sub

    ''' <summary>Au lancement de Slide : la minuterie est regardee toutes les 20 secondes.</summary>
    Friend Sub Demarrer()
        If _horloge IsNot Nothing Then Exit Sub
        _horloge = New System.Windows.Forms.Timer With {.Interval = 20000}
        AddHandler _horloge.Tick, Sub() VerifierLaMinuterie(Date.Now)
        _horloge.Start()
    End Sub

    Friend Sub VerifierLaMinuterie(maintenant As Date)
        Try
            For Each ligne As Minuterie In LigneMinuterie.Cast(Of Minuterie)().ToList()
                If Not ligne.Actif OrElse Not String.Equals(Convert.ToString(ligne.Type), TypeMinuterie, StringComparison.OrdinalIgnoreCase) Then Continue For
                If TableauTuya.Ignoree(ligne) Then Continue For
                Dim fichier As String = Convert.ToString(ligne.Action).Trim()
                If fichier = "" Then Continue For
                Dim depart As Date? = EnregistrementTV.DepartEnCours(Convert.ToString(ligne.Tri), 1, 0, 0, maintenant)          ' (la minute de la ligne seulement)
                If Not depart.HasValue OrElse SautDuJour.EstSautee(ligne) Then Continue For
                Dim cle As String = depart.Value.ToString("yyyyMMddHHmm") & "|" & fichier
                SyncLock _verrou
                    If _dejaFait.Contains(cle) Then Continue For
                    If _dejaFait.Count > 200 Then _dejaFait.Clear()
                    _dejaFait.Add(cle)
                    If Not _enCours.Add(fichier) Then Continue For
                End SyncLock
                If File.Exists(fichier) Then
                    Dim cible As String = NomDeLaCopie(fichier)
                    Dim fil As New Thread(Sub() Travailler(fichier, cible, False)) With {.IsBackground = True, .Name = "Sans pub (minuterie)"}
                    fil.Start()
                Else
                    DiagLog("Sans pub : fichier introuvable : " & fichier)
                    SyncLock _verrou
                        _enCours.Remove(fichier)
                    End SyncLock
                End If
            Next
        Catch ex As Exception
            DiagLog("Sans pub : minuterie non lue : " & ex.Message)
        End Try
    End Sub

    ''' <summary>Ouvre la fenetre de conversion : elle pose la question, puis montre la progression (une seule fenetre, 10/12/2026).</summary>
    Friend Sub Proposer(fichier As String, parent As System.Windows.Forms.IWin32Window)
        If String.IsNullOrWhiteSpace(fichier) OrElse Not File.Exists(fichier) Then
            System.Windows.Forms.MessageBox.Show(parent, "Ce fichier est introuvable : " & fichier, "Sans publicité", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information)
            Exit Sub
        End If
        Dim cible As String = NomDeLaCopie(fichier)
        Dim suivi As New SuiviConversion With {.Fichier = fichier, .Cible = cible}
        Dim fenetre As New FormConversionPubs()
        fenetre.Preparer(suivi, Function() Lancer(suivi))
        fenetre.Show()          ' (elle reste meme si les options sont fermees)
    End Sub

    ''' <summary>Bouton « Convertir » de la fenetre : le travail part en tache de fond. Faux si ce fichier est deja en cours.</summary>
    Private Function Lancer(suivi As SuiviConversion) As Boolean
        SyncLock _verrou
            If Not _enCours.Add(suivi.Fichier) Then Return False
            _suivis.Add(suivi)
        End SyncLock
        Dim fil As New Thread(Sub() Travailler(suivi.Fichier, suivi.Cible, True, suivi)) With {.IsBackground = True, .Name = "Sans pub"}
        fil.Start()
        Return True
    End Function

    Private ReadOnly _suivis As New List(Of SuiviConversion)          ' les conversions lancees a la main, pas encore finies

    ''' <summary>La conversion en cours dont la fenetre a ete masquee (Nothing : aucune). La pastille « Pubs % » la montre.</summary>
    Friend Function ConversionMasquee() As SuiviConversion
        SyncLock _verrou
            Return _suivis.FirstOrDefault(Function(s) Not s.FenetreOuverte AndAlso Not s.Fini AndAlso Not s.Annule)
        End SyncLock
    End Function

    ''' <summary>Clic sur la pastille : la fenetre de la conversion masquee revient.</summary>
    Friend Sub Rouvrir()
        Dim suivi As SuiviConversion = ConversionMasquee()
        If suivi Is Nothing Then Exit Sub
        Dim fenetre As New FormConversionPubs()
        fenetre.Reprendre(suivi)
        fenetre.Show()
        fenetre.Activate()
    End Sub

    ''' <summary><paramref name="annoncer"/> : un message dit la fin sur l'ecran (conversion demandee a la main) ; la minuterie, elle, ne montre rien.</summary>
    Private Sub Travailler(fichier As String, cible As String, annoncer As Boolean, Optional suivi As SuiviConversion = Nothing)
        Dim message As String
        Try
            DiagLog("Sans pub : recherche des publicités de " & fichier)
            DetectionPubs.Chercher(fichier)
            Threading.Thread.Sleep(1500)
            EnregistrementTV.AttendreLaRecherche(fichier)
            Dim liste As List(Of CoupurePub) = DetectionPubs.Coupures(fichier)
            If suivi IsNot Nothing AndAlso suivi.Annule Then
                message = "Conversion annulée."
            ElseIf liste Is Nothing Then
                message = "La recherche des publicités n'a pas abouti pour ce fichier (" & DetectionPubs.Etat(fichier) & ")."
            Else
                Dim coupes As List(Of CoupurePub) = liste.Where(Function(c) c.Sauter AndAlso c.Fin > c.Debut).OrderBy(Function(c) c.Debut).ToList()
                If coupes.Count = 0 Then
                    message = "Aucune publicité n'a été trouvée : pas de copie."
                ElseIf CopierEnSuivant(fichier, cible, coupes, suivi) Then
                    Dim minutes As Integer = CInt(coupes.Sum(Function(c) c.Fin - c.Debut) / 60)
                    message = coupes.Count & " coupure(s), " & minutes & " min retirées." & vbCrLf & "Copie : " & cible
                ElseIf suivi IsNot Nothing AndAlso suivi.Annule Then
                    message = "Conversion annulée."
                Else
                    message = "La copie sans publicité n'a pas pu être écrite (voir le journal)."
                End If
            End If
        Catch ex As Exception
            DiagLog("Sans pub : erreur " & ex.GetType().Name & " : " & ex.Message)
            message = "La conversion a échoué (voir le journal)."
        Finally
            SyncLock _verrou
                _enCours.Remove(fichier)
                If suivi IsNot Nothing Then _suivis.Remove(suivi)
            End SyncLock
        End Try
        DiagLog("Sans pub : " & Path.GetFileName(fichier) & " : " & message.Replace(vbCrLf, " "))
        If suivi IsNot Nothing Then
            suivi.Message = message
            suivi.Fini = True
            If suivi.FenetreOuverte OrElse suivi.Annule Then annoncer = False          ' (la fenetre de progression le dit deja)
        End If
        If annoncer Then
            Try
                MessageEcran("Sans publicité : " & Path.GetFileName(fichier) & vbCrLf & message, 12, "Slide")
            Catch ex As Exception
            End Try
        End If
    End Sub
    ''' <summary>La copie sans les coupures, avec ce qu'il faut a la fenetre de progression (taille attendue, bouton Annuler).</summary>
    Private Function CopierEnSuivant(fichier As String, cible As String, coupes As List(Of CoupurePub), suivi As SuiviConversion) As Boolean
        If suivi Is Nothing Then Return EnregistrementTV.CopierSansLesCoupures(fichier, cible, coupes)
        Dim retire As Double = coupes.Sum(Function(c) c.Fin - c.Debut)
        Dim duree As Double = DetectionPubs.AnalyseJusqua(fichier)
        Dim garde As Double = If(duree > retire, 1 - retire / duree, 0.8)
        suivi.TailleAttendue = CLng(New FileInfo(fichier).Length * garde)
        suivi.Copie = True
        Return EnregistrementTV.CopierSansLesCoupures(fichier, cible, coupes, Function() suivi.Annule)
    End Function

End Module
