Option Strict On
Option Explicit On

Imports System.IO

''' <summary>Les enregistrements TV d'un dossier : regarder (meme pendant qu'il s'enregistre), arreter, supprimer (corbeille).</summary>
Public Class FormMesEnregistrements

    Private _dossier As String = ""
    Private _peutRegarder As Boolean

    ''' <summary>Le fichier a regarder apres la fermeture ("" : aucun).</summary>
    Friend ARegarder As String = ""

    ''' <summary><paramref name="peutRegarder"/> : Faux depuis les options (la lecture se lance depuis l'image de Slide).</summary>
    Friend Sub Preparer(dossier As String, peutRegarder As Boolean)
        _dossier = dossier
        _peutRegarder = peutRegarder
    End Sub

    Private Sub FormMesEnregistrements_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        StylePro.Appliquer(Me)
        MoletteSousLaSouris.Suivre(Me)
        LabelDossier.Text = _dossier & If(_peutRegarder, "", "     (pour regarder : clic droit sur l'image de Slide > Mes enregistrements TV)")
        AjusterLesColonnes()
        Remplir()
        Horloge.Start()
    End Sub

    ''' <summary>Largeur des colonnes en proportion de la liste (elle suit la fenetre, y compris sur un ecran a forte echelle) : nom 32 %, taille 14 %, etat 27 %, publicites le reste.</summary>
    Private Sub AjusterLesColonnes()
        Try
            Dim total As Integer = ListeFichiers.ClientSize.Width - SystemInformation.VerticalScrollBarWidth
            If total < 200 Then Return
            ColonneNom.Width = CInt(total * 0.32)
            ColonneTaille.Width = CInt(total * 0.14)
            ColonneEtat.Width = CInt(total * 0.27)
            ColonnePubs.Width = total - ColonneNom.Width - ColonneTaille.Width - ColonneEtat.Width
        Catch ex As Exception
        End Try
    End Sub

    Private Sub ListeFichiers_SizeChanged(sender As Object, e As EventArgs) Handles ListeFichiers.SizeChanged
        AjusterLesColonnes()
    End Sub

    Private Sub Horloge_Tick(sender As Object, e As EventArgs) Handles Horloge.Tick
        Remplir()
    End Sub

    Private Function Choisi() As String
        If ListeFichiers.SelectedItems.Count = 0 Then Return ""
        Return CStr(ListeFichiers.SelectedItems(0).Tag)
    End Function

    ' Les plus recents en haut ; la ligne choisie reste choisie.
    Private Sub Remplir()
        Dim avant As String = Choisi()
        Try
            Dim fichiers As List(Of FileInfo) = If(Directory.Exists(_dossier), New DirectoryInfo(_dossier).GetFiles("*.ts").OrderByDescending(Function(f) f.CreationTime).ToList(), New List(Of FileInfo))
            ListeFichiers.BeginUpdate()
            ListeFichiers.Items.Clear()
            For Each f As FileInfo In fichiers
                ' Un « brut » (pubs coupees au fil de l'enregistrement) est montre tant que le fichier propre n'existe pas encore (il n'apparait qu'apres ~28 minutes de film), sous le nom propre.
                Dim brut As Boolean = EnregistrementTV.EstUnBrut(f.FullName)
                If brut AndAlso File.Exists(EnregistrementTV.VersLeFinal(f.FullName)) Then Continue For
                Dim fin As Date? = EnregistrementTV.FinPrevue(f.FullName)
                Dim element As New ListViewItem(Path.GetFileNameWithoutExtension(EnregistrementTV.VersLeFinal(f.FullName))) With {.Tag = f.FullName}
                element.SubItems.Add(If(f.Length >= 1073741824L, (f.Length / 1073741824.0).ToString("0.0") & " Go", (f.Length \ 1048576) & " Mo"))
                element.SubItems.Add(If(fin.HasValue, "● en cours jusqu'à " & fin.Value.ToString("HH:mm"), If(brut, "terminé (pubs pas encore retirées)", "terminé")))
                element.SubItems.Add(If(brut AndAlso Not fin.HasValue, "à retirer au prochain lancement de Slide", EtatDesPubs(f.FullName, fin.HasValue)))
                ListeFichiers.Items.Add(element)
                If f.FullName = avant Then element.Selected = True
            Next
            If Choisi() = "" AndAlso ListeFichiers.Items.Count > 0 Then ListeFichiers.Items(0).Selected = True
            ListeFichiers.EndUpdate()
        Catch ex As Exception
            DiagLog("Enregistrement TV : dossier illisible : " & ex.Message)
        End Try
        MettreAJourLesBoutons()
    End Sub

    Private Shared Function EtatDesPubs(fichier As String, enCours As Boolean) As String
        If enCours AndAlso EnregistrementTV.CoupeEnDirect(fichier) Then Return "coupées au fil de l'enregistrement"
        If EnregistrementTV.PubsRetirees(fichier) Then Return "retirées du fichier"
        If Not EnregistrementTV.SansPubs(fichier) Then Return "avec"
        If enCours Then Return "sautées à la lecture"
        Dim etat As String = DetectionPubs.Etat(fichier)
        Return If(etat = "", "sautées à la lecture", etat)
    End Function

    Private Sub ListeFichiers_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListeFichiers.SelectedIndexChanged
        MettreAJourLesBoutons()
    End Sub

    Private Sub MettreAJourLesBoutons()
        Dim f As String = Choisi()
        Dim enCours As Boolean = f <> "" AndAlso EnregistrementTV.FinPrevue(f).HasValue
        ButtonRegarder.Enabled = _peutRegarder AndAlso f <> ""
        ButtonArreter.Enabled = enCours
        ButtonSupprimer.Enabled = f <> ""
    End Sub

    Private Sub ButtonRegarder_Click(sender As Object, e As EventArgs) Handles ButtonRegarder.Click, ListeFichiers.DoubleClick
        If Not _peutRegarder OrElse Choisi() = "" Then Exit Sub
        ARegarder = Choisi()
        DialogResult = DialogResult.OK
        Close()
    End Sub

    Private Sub ButtonArreter_Click(sender As Object, e As EventArgs) Handles ButtonArreter.Click
        Dim f As String = Choisi()
        If f = "" Then Exit Sub
        If MessageBox.Show(Me, "Arrêter l'enregistrement en cours ?" & vbCrLf & Path.GetFileNameWithoutExtension(f), "Enregistrement TV", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Exit Sub
        EnregistrementTV.Arreter(f)
    End Sub

    Private Sub ButtonSupprimer_Click(sender As Object, e As EventArgs) Handles ButtonSupprimer.Click
        Dim f As String = Choisi()
        If f = "" Then Exit Sub
        Dim enCours As Boolean = EnregistrementTV.FinPrevue(f).HasValue
        Dim question As String = If(enCours, "Arrêter l'enregistrement en cours et le mettre à la corbeille ?", "Mettre cet enregistrement à la corbeille ?")
        If MessageBox.Show(Me, question & vbCrLf & Path.GetFileNameWithoutExtension(f), "Enregistrement TV", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Exit Sub
        Dim ancienCurseur As Cursor = Me.Cursor
        Me.Cursor = Cursors.WaitCursor
        Try
            ' Enregistrement en cours : il s'arrete, et le nettoyage des pubs aussi (ffmpeg ferme, rien n'est ecrit) ; le brut, le fichier propre et le fichier de travail partent ensemble.
            If enCours AndAlso Not EnregistrementTV.ArreterEtSupprimer(f) Then
                MessageBox.Show(Me, "L'enregistrement ne s'est pas arrêté dans les 30 secondes : réessayez dans un instant.", "Enregistrement TV", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Try
            End If
            Dim final As String = EnregistrementTV.VersLeFinal(f)
            Dim aSupprimer As New List(Of String)({f})
            If enCours Then
                aSupprimer.Add(final)
                aSupprimer.Add(Path.Combine(Path.GetDirectoryName(final), Path.GetFileNameWithoutExtension(final) & EnregistrementTV.SuffixeBrut & ".ts"))
                aSupprimer.Add(final & ".morceau")
            End If
            ' Apres l'arret, le fichier peut rester pris quelques secondes : nouvelles tentatives (jusqu'a 20 s).
            Dim derniere As Exception = Nothing
            For Each cible As String In aSupprimer.Distinct(StringComparer.OrdinalIgnoreCase)
                If Not File.Exists(cible) Then Continue For
                ' La liste des pubs gardee a cote (« nom.pubs.txt ») part avec la video : a faire avant, la fonction a besoin du fichier.
                If cible.EndsWith(".ts", StringComparison.OrdinalIgnoreCase) Then DetectionPubs.Effacer(cible)
                For essai As Integer = 0 To 39
                    Try
                        Microsoft.VisualBasic.FileIO.FileSystem.DeleteFile(cible, Microsoft.VisualBasic.FileIO.UIOption.OnlyErrorDialogs, Microsoft.VisualBasic.FileIO.RecycleOption.SendToRecycleBin)
                        derniere = Nothing
                        Exit For
                    Catch ex As Exception
                        derniere = ex
                        If Not enCours Then Exit For
                        Threading.Thread.Sleep(500)
                        Application.DoEvents()
                    End Try
                Next
            Next
            ' Les listes de pubs gardees a cote (« nom.pubs.txt », y compris celle du « brut ») partent aussi, meme si la video n'existe deja plus ; une recherche encore en train d'ecrire peut la recreer :
            ' on recommence quelques secondes plus tard (une liste restait seule dans le dossier, signale 3 fois).
            Dim sousLeNom As New List(Of String)({f, EnregistrementTV.VersLeFinal(f)})
            sousLeNom.Add(Path.Combine(Path.GetDirectoryName(sousLeNom(1)), Path.GetFileNameWithoutExtension(sousLeNom(1)) & EnregistrementTV.SuffixeBrut & ".ts"))
            Dim listes As List(Of String) = sousLeNom.Select(Function(c) Path.ChangeExtension(c, ".pubs.txt")).Distinct(StringComparer.OrdinalIgnoreCase).ToList()
            EffacerLesListes(listes)
            Threading.Tasks.Task.Run(Sub()
                                         For Each attente As Integer In {4000, 15000}
                                             Threading.Thread.Sleep(attente)
                                             EffacerLesListes(listes)
                                         Next
                                     End Sub)
            If derniere IsNot Nothing Then MessageBox.Show(Me, "Suppression impossible : " & derniere.Message, "Enregistrement TV", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            Me.Cursor = ancienCurseur
        End Try
        Remplir()
    End Sub

    Private Shared Sub EffacerLesListes(listes As IEnumerable(Of String))
        For Each liste As String In listes
            Try
                If File.Exists(liste) Then File.Delete(liste)
            Catch ex As Exception
            End Try
        Next
    End Sub

    Private Sub ButtonOuvrirDossier_Click(sender As Object, e As EventArgs) Handles ButtonOuvrirDossier.Click
        Try
            Directory.CreateDirectory(_dossier)
            Process.Start(New ProcessStartInfo(_dossier) With {.UseShellExecute = True})
        Catch ex As Exception
            DiagLog("Enregistrement TV : dossier non ouvert : " & ex.Message)
        End Try
    End Sub

End Class
