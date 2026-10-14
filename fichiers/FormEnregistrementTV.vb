Option Strict On
Option Explicit On

Imports System.IO
Imports System.Text.RegularExpressions

''' <summary>Reglages d'une ligne « Enregistrement TV » : la chaine (dans la liste des chaines d'une IPTV), la duree, les marges et le dossier.</summary>
Public Class FormEnregistrementTV

    Private Const MaximumAffiche As Integer = 400

    Private Class ChaineIptv
        Friend Nom As String = ""
        Friend Adresse As String = ""
        Friend Multiplex As Long          ' tuner TNT : frequence du multiplex (Hz), 0 = autre source
        Friend NbDansMultiplex As Integer
        Friend Couleur As Color = Color.Empty          ' couleur du multiplex qui permet 2 enregistrements a la fois
        Public Overrides Function ToString() As String
            Return Nom
        End Function
    End Class

    Private _toutes As New List(Of ChaineIptv)
    Private ReadOnly _sources As New List(Of Integer)
    Private _chaine As String = ""
    Private _adresse As String = ""

    Friend ReadOnly Property Chaine As String
        Get
            Return _chaine
        End Get
    End Property

    Friend ReadOnly Property Adresse As String
        Get
            Return _adresse
        End Get
    End Property

    Friend ReadOnly Property DureeMinutes As Integer
        Get
            Return CInt(NumericDuree.Value)
        End Get
    End Property

    Friend ReadOnly Property Avant As Integer
        Get
            Return CInt(NumericAvant.Value)
        End Get
    End Property

    Friend ReadOnly Property Apres As Integer
        Get
            Return CInt(NumericApres.Value)
        End Get
    End Property

    Friend ReadOnly Property SansPub As Boolean
        Get
            Return CheckBoxSansPub.Checked
        End Get
    End Property

    Friend ReadOnly Property GarderCopie As Boolean
        Get
            Return CheckBoxCopie.Checked
        End Get
    End Property

    ''' <summary>Coche : Slide fait lui-meme la copie du flux (elle s'arrete si Slide est ferme). Decoche : un programme a part (SlideEnregistreur) la fait et continue meme si Slide est ferme.</summary>
    Friend ReadOnly Property DansSlide As Boolean
        Get
            Return CheckBoxDansSlide.Checked
        End Get
    End Property

    Friend ReadOnly Property Dossier As String
        Get
            Return TextBoxDossier.Text.Trim()
        End Get
    End Property

    ''' <summary>Jour de la semaine de l'enregistrement (lundi = 0). Ligne « Enregistrer &amp; Diffuser » seulement ; la colonne Heure de la ligne est l'heure de diffusion.</summary>
    Friend ReadOnly Property JourEnregistrement As Integer
        Get
            Return Math.Max(0, ComboBoxJour.SelectedIndex)
        End Get
    End Property

    ''' <summary>Heure de depart de l'enregistrement, « HHmm ».</summary>
    Friend ReadOnly Property HeureEnregistrement As String
        Get
            Return DateTimeDebut.Value.ToString("HHmm", Globalization.CultureInfo.InvariantCulture)
        End Get
    End Property

    ''' <summary>Le depart (date exacte) de l'enregistrement hebdomadaire choisi, en cours ou le prochain : sert au controle du OK.</summary>
    Friend ReadOnly Property DebutEnregistrement As Date
        Get
            Return EnregistrementTV.DepartHebdoProche(JourEnregistrement, HeureEnregistrement, DureeMinutes, Apres, Date.Now)
        End Get
    End Property

    ''' <summary>Coche : la date de depart est ajoutee au nom du fichier. Decoche : le nom reste tel quel et le nouvel enregistrement remplace l'ancien.</summary>
    Friend ReadOnly Property AvecDate As Boolean
        Get
            Return CheckBoxDate.Checked
        End Get
    End Property

    ''' <summary>Nom voulu pour le fichier (vide : le nom de la chaine). « Enregistrer &amp; Diffuser » seulement ; la date de debut est ajoutee apres ce nom.</summary>
    Friend ReadOnly Property NomEnregistrement As String
        Get
            Return TextBoxNom.Text.Replace("!/", " ").Trim()
        End Get
    End Property

    Private _diffusion As Boolean
    Private _synchroFin As Boolean

    ''' <summary>La fin (heure) = debut + duree ; elle se modifie aussi : la duree suit (au plus 12 h, minuit passe).</summary>
    Private Sub MettreLaFinAJour()
        If _synchroFin Then Exit Sub
        _synchroFin = True
        Try
            Dim d As Date = DateTimeDebut.Value
            DateTimeFin.Value = Date.Today.AddHours(d.Hour).AddMinutes(d.Minute + CInt(NumericDuree.Value))
        Finally
            _synchroFin = False
        End Try
    End Sub

    Private Sub ChangerLaDuree(sender As Object, e As EventArgs) Handles NumericDuree.ValueChanged, DateTimeDebut.ValueChanged
        MettreLaFinAJour()
    End Sub

    Private Sub DateTimeFin_ValueChanged(sender As Object, e As EventArgs) Handles DateTimeFin.ValueChanged
        If _synchroFin Then Exit Sub
        _synchroFin = True
        Try
            Dim minutes As Integer = (DateTimeFin.Value.Hour * 60 + DateTimeFin.Value.Minute) - (DateTimeDebut.Value.Hour * 60 + DateTimeDebut.Value.Minute)
            If minutes <= 0 Then minutes += 1440
            NumericDuree.Value = Math.Max(1, Math.Min(720, minutes))
        Finally
            _synchroFin = False
        End Try
        ' (la case n'est pas reecrite pendant la frappe : sinon certains chiffres sont refuses ; elle se remet d'accord a la sortie de la case)
    End Sub
    Private Sub DateTimeFin_Leave(sender As Object, e As EventArgs) Handles DateTimeFin.Leave
        MettreLaFinAJour()
    End Sub

    ''' <summary>Controle fait au OK d'une ligne « Enregistrer &amp; Diffuser » : (debut, duree, marge apres) -> texte du probleme, ou vide.</summary>
    Friend Controle As Func(Of Date, Integer, Integer, String)

    ''' <summary>Meme fenetre que « Enregistrement TV », rien de retire. Seul le champ « Debut de l'enregistrement » est en plus pour « Enregistrer &amp; Diffuser » ; sinon il est range.</summary>
    Friend Sub Preparer(diffusion As Boolean, jour As Integer, heure As String, nom As String, avecDate As Boolean, Optional jourLibre As Boolean = False)
        _diffusion = diffusion
        If diffusion Then
            Me.Text = "Enregistrer & Diffuser"
            ComboBoxJour.SelectedIndex = Math.Max(0, Math.Min(6, jour))
            Dim h As Integer = CInt(Val(Microsoft.VisualBasic.Left(heure, 2))), m As Integer = CInt(Val(Microsoft.VisualBasic.Right(heure, 2)))
            DateTimeDebut.Value = Date.Today.AddHours(h).AddMinutes(m)
            ComboBoxJour.Visible = True
            TextBoxNom.Text = nom
            CheckBoxDate.Checked = avecDate
        Else
            ' « Enregistrement TV » : meme Debut (jour + heure) et meme Fin que « Enregistrer & Diffuser » ; ils sont ceux de la ligne de la minuterie. Seul le nom est range.
            Dim h As Integer = CInt(Val(Microsoft.VisualBasic.Left(heure, 2))), m As Integer = CInt(Val(Microsoft.VisualBasic.Right(heure, 2)))
            DateTimeDebut.Value = Date.Today.AddHours(h).AddMinutes(m)
            If jourLibre Then
                ComboBoxJour.Visible = False          ' (jour de la ligne = plusieurs jours, « TLJ »... : il n'est pas touche)
            Else
                ComboBoxJour.SelectedIndex = Math.Max(0, Math.Min(6, jour))
            End If
            LabelNom.Visible = False
            TextBoxNom.Visible = False
            CheckBoxDate.Location = New Point(CheckBoxDansSlide.Left, LabelFin.Bottom + 14)
            CheckBoxDate.Checked = avecDate
            Dim haut As Integer = ButtonOk.Top - (CheckBoxDate.Bottom + 12)
            ButtonOk.Top -= haut
            ButtonAnnuler.Top -= haut
            Me.ClientSize = New Size(Me.ClientSize.Width, Me.ClientSize.Height - haut)
        End If
    End Sub

    ''' <summary>Valeurs montrees a l'ouverture.</summary>
    Friend Sub Proposer(nomChaine As String, adresseChaine As String, minutes As Integer, minutesAvant As Integer, minutesApres As Integer, sansPubs As Boolean, copie As Boolean, dansSlide As Boolean, ou As String)
        _chaine = nomChaine
        _adresse = adresseChaine
        NumericDuree.Value = Math.Max(1, Math.Min(720, minutes))
        NumericAvant.Value = Math.Max(0, Math.Min(180, minutesAvant))
        NumericApres.Value = Math.Max(0, Math.Min(180, minutesApres))
        CheckBoxSansPub.Checked = sansPubs
        CheckBoxCopie.Checked = copie
        CheckBoxDansSlide.Checked = dansSlide
        TextBoxDossier.Text = ou
        MontrerLeChoix()
    End Sub

    Private Sub FormEnregistrementTV_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        StylePro.Appliquer(Me)
        MoletteSousLaSouris.Suivre(Me)
        ListeChaines.ItemHeight = ListeChaines.Font.Height + 8          ' (les lignes ne sont plus coupees en bas, quelle que soit la taille de la police)
        ComboSource.Items.Add("Tuner TNT")          ' (en premiere position)
        _sources.Add(-3)
        ' Les IPTV dont la liste est vide ne sont pas proposees.
        For i As Integer = 0 To 2
            If LireLaListe(IptvSources.FichierIptv(i)).Count > 0 Then
                ComboSource.Items.Add("IPTV " & (i + 1) & " - " & IptvSources.NomIptv(i))
                _sources.Add(i)
            End If
        Next
        ComboSource.Items.Add("Freebox")
        _sources.Add(-1)
        ComboSource.Items.Add("Récepteur satellite")
        _sources.Add(-2)
        Dim voulu As Integer = 0          ' (Tuner TNT en premier choix ; une ligne deja enregistree reprend sa propre source, voir plus bas)
        ' Ligne deja enregistree : la source qui contient sa chaine est reselectionnee (Tuner TNT, Freebox, IPTV...), sinon la derniere source utilisee.
        If _adresse <> "" Then
            Try
                Dim trouvee As Integer = Integer.MinValue
                If EnregistrementTV.EstTnt(_adresse) Then
                    trouvee = -3
                ElseIf _adresse.StartsWith("rtsp://", StringComparison.OrdinalIgnoreCase) Then
                    trouvee = -1
                Else
                    For Each s As Integer In _sources.Where(Function(x) x >= 0)
                        If LireLaListe(IptvSources.FichierIptv(s)).Any(Function(c) String.Equals(c.Adresse, _adresse, StringComparison.OrdinalIgnoreCase)) Then
                            trouvee = s
                            Exit For
                        End If
                    Next
                    If trouvee = Integer.MinValue AndAlso LireLaListeSatellite().Any(Function(c) String.Equals(c.Adresse, _adresse, StringComparison.OrdinalIgnoreCase)) Then trouvee = -2
                End If
                If trouvee <> Integer.MinValue AndAlso _sources.IndexOf(trouvee) >= 0 Then voulu = _sources.IndexOf(trouvee)
            Catch ex As Exception
                DiagLog("Enregistrement TV : source de la ligne non retrouvee (" & ex.Message & ")")
            End Try
        End If
        ComboSource.SelectedIndex = If(voulu >= 0, voulu, If(_sources.Count > 1, 1, 0))          ' (sans choix connu : la 1re IPTV si elle existe, comme avant)
    End Sub

    Private Sub ComboSource_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboSource.SelectedIndexChanged
        Dim source As Integer = If(ComboSource.SelectedIndex >= 0 AndAlso ComboSource.SelectedIndex < _sources.Count, _sources(ComboSource.SelectedIndex), 0)
        LabelLegendeTnt.Visible = (source = -3)
        LabelLegendeTnt.Text = "Même couleur = même multiplex : ces chaînes peuvent s'enregistrer à deux en même temps. Gris = une seule à la fois."
        If source = -3 Then
            _toutes = LireLaListeTnt()
            If _toutes.Count = 0 Then MessageBox.Show(Me, "Aucune liste de chaînes TNT : faites d'abord un scan de la clé TNT dans les options de Slide.", "Enregistrement TV", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ElseIf source = -2 Then
            _toutes = LireLaListeSatellite()
            If _toutes.Count = 0 Then MessageBox.Show(Me, "La liste des chaînes du récepteur satellite est vide. Vérifiez son adresse dans les options de Slide.", "Enregistrement TV", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ElseIf source = -1 Then
            _toutes = LireLaListeFreebox()
            If _toutes.Count = 0 Then MessageBox.Show(Me, "La Freebox ne répond pas (mafreebox.freebox.fr). Ce PC doit être sur le réseau de la Freebox.", "Enregistrement TV", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            _toutes = LireLaListe(IptvSources.FichierIptv(source))
        End If
        Filtrer()
    End Sub

    Private Shared ReadOnly CouleursMultiplex As Color() = {Color.FromArgb(10, 132, 255), Color.FromArgb(52, 199, 89), Color.FromArgb(255, 149, 0), Color.FromArgb(175, 82, 222),
                                                           Color.FromArgb(255, 69, 108), Color.FromArgb(90, 200, 250), Color.FromArgb(255, 204, 0), Color.FromArgb(172, 142, 104)}

    ''' <summary>Les chaines de la liste TNT en cours (scan de la cle). Une meme frequence = un meme multiplex : la cle n'a qu'un tuner, mais elle recoit tout le multiplex, donc
    ''' 2 emissions du meme multiplex peuvent s'enregistrer ensemble. Ces multiplex (2 chaines ou plus) ont chacun une couleur ; les autres sont gris.</summary>
    ''' <summary>Nom de la source d'une adresse de chaine, pour le message « Enregistrement de... » : Tuner TNT, Freebox, Récepteur satellite ou « IPTV n - nom ». "" si inconnue.</summary>
    Friend Shared Function NomDeLaSource(adresse As String) As String
        Try
            If String.IsNullOrWhiteSpace(adresse) Then Return ""
            If EnregistrementTV.EstTnt(adresse) Then Return "Tuner TNT"
            If adresse.StartsWith("rtsp://", StringComparison.OrdinalIgnoreCase) Then Return "Freebox"
            If Dreambox_IP <> "" AndAlso adresse.Contains(Dreambox_IP & ":8001") Then Return "Récepteur satellite"
            For i As Integer = 0 To 2
                If LireLaListe(IptvSources.FichierIptv(i)).Any(Function(c) String.Equals(c.Adresse, adresse, StringComparison.OrdinalIgnoreCase)) Then Return "IPTV " & (i + 1) & " - " & IptvSources.NomIptv(i)
            Next
        Catch ex As Exception
        End Try
        Return ""
    End Function

    ''' <summary>« IPTV n » si l'adresse se trouve dans la liste de la source IPTV n, sinon "".</summary>
    Friend Shared Function NomIptvCourt(adresse As String) As String
        For i As Integer = 0 To 2
            If LireLaListe(IptvSources.FichierIptv(i)).Any(Function(c) String.Equals(c.Adresse, adresse, StringComparison.OrdinalIgnoreCase)) Then Return "IPTV " & (i + 1)
        Next
        Return ""
    End Function

    Private Shared Function LireLaListeTnt() As List(Of ChaineIptv)
        Dim liste As New List(Of ChaineIptv)
        Try
            Dim chaines As List(Of ChaineTnt) = TntScan.Lire(TntScan.ListeUtilisee()).Where(Function(c) c.Frequence > 0 AndAlso c.Programme > 0).ToList()
            Dim parMultiplex As Dictionary(Of Long, Integer) = chaines.GroupBy(Function(c) c.Frequence).ToDictionary(Function(g) g.Key, Function(g) g.Count())
            Dim couleurs As New Dictionary(Of Long, Color)
            For Each frequence As Long In parMultiplex.Where(Function(p) p.Value >= 2).Select(Function(p) p.Key).OrderBy(Function(x) x)
                couleurs(frequence) = CouleursMultiplex(couleurs.Count Mod CouleursMultiplex.Length)
            Next
            For Each c As ChaineTnt In chaines.OrderBy(Function(x) If(x.Lcn > 0, x.Lcn, 1000 + x.Numero)).ThenBy(Function(x) x.Nom)
                Dim couleur As Color = Color.Empty
                couleurs.TryGetValue(c.Frequence, couleur)
                liste.Add(New ChaineIptv With {.Nom = c.Nom.Replace("!/", " "), .Adresse = EnregistrementTV.AdresseTnt(c.Frequence, c.Programme), .Multiplex = c.Frequence, .NbDansMultiplex = parMultiplex(c.Frequence), .Couleur = couleur})
            Next
        Catch ex As Exception
            DiagLog("Enregistrement TV : liste TNT illisible (" & ex.GetType().Name & " : " & ex.Message & ")")
        End Try
        Return liste
    End Function

    ''' <summary>Liste des chaines : pour le tuner TNT, une bande de la couleur du multiplex a gauche et sa frequence a droite (gris = ce multiplex n'a qu'une chaine : un seul enregistrement a la fois).</summary>
    Private Sub ListeChaines_DrawItem(sender As Object, e As DrawItemEventArgs) Handles ListeChaines.DrawItem
        If e.Index < 0 OrElse e.Index >= ListeChaines.Items.Count Then Return
        e.DrawBackground()
        Dim c As ChaineIptv = DirectCast(ListeChaines.Items(e.Index), ChaineIptv)
        Dim x As Integer = e.Bounds.Left + 4
        If c.Multiplex > 0 Then
            Dim paire As Boolean = Not c.Couleur.IsEmpty
            Using pinceau As New SolidBrush(If(paire, c.Couleur, Color.FromArgb(110, 110, 114)))
                e.Graphics.FillRectangle(pinceau, e.Bounds.Left + 3, e.Bounds.Top + 2, 7, e.Bounds.Height - 4)
            End Using
            x = e.Bounds.Left + 16
            Dim mhz As String = (c.Multiplex / 1000000.0).ToString("0.###", Globalization.CultureInfo.InvariantCulture) & " MHz" & If(paire, "  ·  " & c.NbDansMultiplex & " chaînes", "")
            Dim largeur As Integer = TextRenderer.MeasureText(mhz, e.Font).Width
            TextRenderer.DrawText(e.Graphics, mhz, e.Font, New Point(e.Bounds.Right - largeur - 6, e.Bounds.Top + 2), If(paire, c.Couleur, Color.FromArgb(150, 150, 154)))
        End If
        TextRenderer.DrawText(e.Graphics, c.Nom, e.Font, New Point(x, e.Bounds.Top + 2), e.ForeColor)
        e.DrawFocusRectangle()
    End Sub

    ''' <summary>Les chaines du recepteur satellite (Vu+ / Dreambox, deja utilise par Slide) : flux http://adresse:8001/reference, sans compte ni mot de passe.</summary>
    Private Shared Function LireLaListeSatellite() As List(Of ChaineIptv)
        Dim liste As New List(Of ChaineIptv)
        Try
            If ChannelIDsatTotal < 3 Then ListChaineSAT()
            For i As Integer = 2 To ChannelIDsatTotal - 1
                Dim reference As String = Convert.ToString(ChannelIDsat(i, 0))
                Dim nom As String = Convert.ToString(ChannelIDsat(i, 1))
                If reference <> "" AndAlso nom <> "" Then liste.Add(New ChaineIptv With {.Nom = nom.Replace("!/", " "), .Adresse = "http://" & Dreambox_IP & ":8001/" & reference})
            Next
        Catch ex As Exception
            DiagLog("Enregistrement TV : liste du récepteur illisible (" & ex.GetType().Name & ")")
        End Try
        Return liste
    End Function

    ''' <summary>Les chaines que la Freebox elle-meme donne (liste .m3u sans compte ni mot de passe : adresses rtsp://).</summary>
    Private Shared Function LireLaListeFreebox() As List(Of ChaineIptv)
        Try
            Using client As New System.Net.Http.HttpClient With {.Timeout = TimeSpan.FromSeconds(6)}
                Dim texte As String = client.GetStringAsync("http://mafreebox.freebox.fr/freeboxtv/playlist.m3u").GetAwaiter().GetResult()
                Return LireLesLignes(texte.Split({vbLf}, StringSplitOptions.None).Select(Function(l) l.TrimEnd(ChrW(13))))
            End Using
        Catch ex As Exception
            DiagLog("Enregistrement TV : liste Freebox non lue (" & ex.GetType().Name & ")")
            Return New List(Of ChaineIptv)
        End Try
    End Function

    ''' <summary>Les chaines d'une liste .m3u : le nom de la ligne #EXTINF puis l'adresse qui suit.</summary>
    Private Shared Function LireLaListe(fichier As String) As List(Of ChaineIptv)
        Try
            If Not File.Exists(fichier) Then Return New List(Of ChaineIptv)
            Return LireLesLignes(File.ReadLines(fichier))
        Catch ex As Exception
            DiagLog("Enregistrement TV : liste des chaines illisible : " & ex.Message)
            Return New List(Of ChaineIptv)
        End Try
    End Function

    Private Shared Function LireLesLignes(lignes As IEnumerable(Of String)) As List(Of ChaineIptv)
        Dim liste As New List(Of ChaineIptv)
        Try
            Dim nom As String = ""
            For Each brute As String In lignes
                Dim ligne As String = brute.Trim()
                If ligne.StartsWith("#EXTINF", StringComparison.OrdinalIgnoreCase) Then
                    Dim m As Match = Regex.Match(ligne, "tvg-name=""([^""]+)""")
                    nom = If(m.Success, m.Groups(1).Value, ligne.Substring(ligne.LastIndexOf(","c) + 1)).Trim()
                ElseIf (ligne.StartsWith("http", StringComparison.OrdinalIgnoreCase) OrElse ligne.StartsWith("rtsp://", StringComparison.OrdinalIgnoreCase)) AndAlso nom <> "" Then
                    liste.Add(New ChaineIptv With {.Nom = nom.Replace("!/", " "), .Adresse = ligne})
                    nom = ""
                End If
            Next
        Catch ex As Exception
            DiagLog("Enregistrement TV : liste des chaines illisible : " & ex.Message)
        End Try
        Return liste
    End Function

    Private Sub TextBoxRecherche_TextChanged(sender As Object, e As EventArgs) Handles TextBoxRecherche.TextChanged
        Filtrer()
    End Sub

    ' Tous les mots tapes doivent etre dans le nom. Les listes comptent des milliers de chaines : les premieres seulement sont montrees.
    Private Sub Filtrer()
        Dim mots As String() = TextBoxRecherche.Text.Split({" "c}, StringSplitOptions.RemoveEmptyEntries)
        ListeChaines.BeginUpdate()
        ListeChaines.Items.Clear()
        For Each c As ChaineIptv In _toutes
            If mots.All(Function(x) c.Nom.Contains(x, StringComparison.CurrentCultureIgnoreCase)) Then
                ListeChaines.Items.Add(c)
                If ListeChaines.Items.Count >= MaximumAffiche Then Exit For
            End If
        Next
        ListeChaines.EndUpdate()
        ' La chaine deja choisie (ligne modifiee, ou recherche qui la garde) reste selectionnee dans la liste.
        If _adresse <> "" Then
            For i As Integer = 0 To ListeChaines.Items.Count - 1
                Dim c As ChaineIptv = TryCast(ListeChaines.Items(i), ChaineIptv)
                If c IsNot Nothing AndAlso String.Equals(c.Adresse, _adresse, StringComparison.OrdinalIgnoreCase) Then
                    ListeChaines.SelectedIndex = i
                    Exit For
                End If
            Next
        End If
    End Sub

    Private Sub ListeChaines_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListeChaines.SelectedIndexChanged
        Dim c As ChaineIptv = TryCast(ListeChaines.SelectedItem, ChaineIptv)
        If c Is Nothing Then Exit Sub
        _chaine = c.Nom
        _adresse = c.Adresse
        MontrerLeChoix()
    End Sub

    Private Sub MontrerLeChoix()
        LabelChoisie.Text = If(_chaine = "", "Aucune chaîne choisie", "Chaîne choisie : " & _chaine)
    End Sub

    Private Sub ButtonParcourir_Click(sender As Object, e As EventArgs) Handles ButtonParcourir.Click
        Using choix As New FolderBrowserDialog With {.Description = "Dossier des enregistrements", .UseDescriptionForTitle = True}
            If Directory.Exists(Dossier) Then choix.SelectedPath = Dossier
            If choix.ShowDialog(Me) = DialogResult.OK Then TextBoxDossier.Text = choix.SelectedPath
        End Using
    End Sub

    Private Sub ButtonOk_Click(sender As Object, e As EventArgs) Handles ButtonOk.Click
        If _adresse = "" Then
            MessageBox.Show(Me, "Choisissez d'abord une chaîne dans la liste.", "Enregistrement TV", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        Try
            If Not Path.IsPathFullyQualified(Dossier) OrElse Dossier.Contains("!/") Then Throw New IOException("indiquez un dossier complet (par exemple D:\Enregistrements)")
            Directory.CreateDirectory(Dossier)
        Catch ex As Exception
            MessageBox.Show(Me, "Ce dossier n'est pas utilisable : " & ex.Message, "Enregistrement TV", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End Try
        DialogResult = DialogResult.OK
        Close()
    End Sub

End Class
