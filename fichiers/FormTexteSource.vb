Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Choix d'une ligne « Texte Vocal » : l'adresse d'une page internet ou un fichier texte, la police, la taille et la couleur des lettres,
''' la durée (celle de la lecture, modifiable) et la case « Plein écran ».</summary>
Public Class FormTexteSource

    Private _couleur As Color = Color.White
    Private _exemple As Font

    ' Duree : la case montre celle de la lecture, mesuree ; ce que l'utilisateur y tape la remplace (case videe : retour a la mesure).
    Private _dureeChoisie As Boolean
    Private _parLeProgramme As Boolean
    Private _dureeReelle As Double          ' secondes ; 0 = pas encore connue
    Private _adresseMesuree As String = ""
    Private _lecturePage As Boolean
    Private _longueurAvant As Integer

    Friend ReadOnly Property Choix As String
        Get
            Return TextBoxAdresse.Text.Trim().Trim(""""c)
        End Get
    End Property

    Friend ReadOnly Property Lettres As ReglagesDuTexte
        Get
            Dim r As New ReglagesDuTexte With {.Police = Convert.ToString(ComboBoxPolice.SelectedItem), .Couleur = _couleur, .PleinEcran = CheckBoxPleinEcran.Checked}
            Dim taille As Integer
            If Integer.TryParse(ComboBoxTaille.Text.Trim(), taille) Then r.Taille = Math.Max(20, Math.Min(300, taille))          ' (autre chose : automatique)
            If _dureeChoisie Then r.Duree = Math.Max(0, ReglagesDuTexte.DureeTapee(TextBoxDuree.Text))
            Return r
        End Get
    End Property

    Friend Sub Proposer(actuel As String, lettres As ReglagesDuTexte)
        TextBoxAdresse.Text = actuel
        If actuel = "" Then
            ' Adresse deja copiee depuis le navigateur : proposee.
            Try
                Dim copie As String = Clipboard.GetText().Trim()
                If PageWeb.EstUneAdresse(copie) AndAlso Not copie.Contains(" ") AndAlso copie.Length <= 255 Then TextBoxAdresse.Text = copie
            Catch ex As Exception
            End Try
        End If
        Using installees As New Drawing.Text.InstalledFontCollection()
            For Each famille As FontFamily In installees.Families
                If famille.Name <> "" Then ComboBoxPolice.Items.Add(famille.Name)
            Next
        End Using
        ComboBoxPolice.SelectedItem = lettres.Police
        If ComboBoxPolice.SelectedIndex < 0 Then ComboBoxPolice.SelectedItem = ReglagesDuTexte.PoliceParDefaut
        ComboBoxTaille.Text = If(lettres.Taille > 0, lettres.Taille.ToString(), "Automatique")
        _couleur = lettres.Couleur
        CheckBoxPleinEcran.Checked = lettres.PleinEcran
        _dureeChoisie = lettres.Duree > 0
        EcrireLaDuree(If(_dureeChoisie, ReglagesDuTexte.EnHeures(lettres.Duree), ""))
    End Sub

    Private Sub FormTexteSource_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        StylePro.Appliquer(Me)
        MontrerLExemple()          ' (apres le style : il ne doit pas reprendre la couleur choisie)
    End Sub

    Private Sub FormTexteSource_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        TextBoxAdresse.Focus()
        TextBoxAdresse.SelectAll()
        TimerAdresse.Stop()
        MesurerLaDuree()
    End Sub

    ' Adresse ou fichier changes : la duree est mesuree peu apres. Une page internet seulement si l'adresse vient d'etre collee
    ' (pas a chaque lettre tapee) ; sinon en quittant la case.
    Private Sub TextBoxAdresse_TextChanged(sender As Object, e As EventArgs) Handles TextBoxAdresse.TextChanged
        Dim collee As Boolean = Math.Abs(TextBoxAdresse.TextLength - _longueurAvant) > 5
        _longueurAvant = TextBoxAdresse.TextLength
        TimerAdresse.Stop()
        If Choix <> _adresseMesuree Then
            _dureeReelle = 0
            _adresseMesuree = ""
            MontrerLaDuree()
        End If
        If Visible AndAlso (collee OrElse Not PageWeb.EstUneAdresse(Choix)) Then TimerAdresse.Start()
    End Sub

    Private Sub TextBoxAdresse_Leave(sender As Object, e As EventArgs) Handles TextBoxAdresse.Leave
        If Visible Then TimerAdresse.Start()
    End Sub

    Private Sub TimerAdresse_Tick(sender As Object, e As EventArgs) Handles TimerAdresse.Tick
        TimerAdresse.Stop()
        MesurerLaDuree()
    End Sub

    Private Async Sub MesurerLaDuree()
        Dim adresse As String = Choix
        If adresse = "" OrElse adresse = _adresseMesuree Then Exit Sub
        If _lecturePage Then          ' (une page est en cours de lecture : la nouvelle ensuite)
            TimerAdresse.Start()
            Exit Sub
        End If
        Try
            If Not PageWeb.EstUneAdresse(adresse) AndAlso Not IO.File.Exists(adresse) Then Exit Sub
            _adresseMesuree = adresse
            LabelDureeFormat.Text = "heures:minutes:secondes — calcul en cours..."
            Dim probleme As String = ""
            Dim texte As String
            _lecturePage = True
            Try
                texte = TexteVocal.Charger(adresse, probleme)
            Finally
                _lecturePage = False
            End Try
            Dim secondes As Double = 0
            If probleme = "" Then secondes = Await MesureDeLecture.Mesurer(texte)
            If IsDisposed OrElse adresse <> _adresseMesuree Then Exit Sub
            _dureeReelle = secondes
            MontrerLaDuree()
        Catch ex As Exception
            DiagLog("Texte Vocal : duree (" & ex.Message & ")")
        End Try
    End Sub

    Private Sub MontrerLaDuree()
        Dim reelle As String = If(_dureeReelle > 0, ReglagesDuTexte.EnHeures(_dureeReelle), "")
        If Not _dureeChoisie AndAlso Not (TextBoxDuree.Focused AndAlso TextBoxDuree.TextLength = 0) Then EcrireLaDuree(reelle)
        DireLaDuree()
    End Sub

    ' Sous la case : la duree tapee est redite en clair (« 10 » = 10 minutes, pas 10 secondes) ; sinon la duree de la lecture.
    Private Sub DireLaDuree()
        Dim suite As String = If(_dureeReelle > 0, " — lecture du texte : " & ReglagesDuTexte.EnHeures(_dureeReelle), "")
        If _dureeChoisie Then
            Dim secondes As Integer = ReglagesDuTexte.DureeTapee(TextBoxDuree.Text)
            If secondes > 0 Then suite = " — arrêt après " & ReglagesDuTexte.EnClair(secondes)
            If secondes < 0 Then suite = " — durée incomprise"
        End If
        LabelDureeFormat.Text = "heures:minutes:secondes" & suite
    End Sub

    Private Sub EcrireLaDuree(texte As String)
        _parLeProgramme = True
        TextBoxDuree.Text = texte
        _parLeProgramme = False
    End Sub

    Private Sub TextBoxDuree_TextChanged(sender As Object, e As EventArgs) Handles TextBoxDuree.TextChanged
        If _parLeProgramme Then Exit Sub
        _dureeChoisie = TextBoxDuree.Text.Trim() <> ""
        DireLaDuree()
    End Sub

    Private Sub TextBoxDuree_Leave(sender As Object, e As EventArgs) Handles TextBoxDuree.Leave
        If Not _dureeChoisie Then EcrireLaDuree(If(_dureeReelle > 0, ReglagesDuTexte.EnHeures(_dureeReelle), ""))
    End Sub

    Private Sub MontrerLExemple() Handles ComboBoxPolice.SelectedIndexChanged
        LabelExemple.BackColor = Color.Black
        LabelExemple.ForeColor = _couleur
        Dim nouvelle As Font = ReglagesDuTexte.CreerPolice(Convert.ToString(ComboBoxPolice.SelectedItem), 28.0F)
        ' Meme police qu'a l'ecran : Windows Forms garderait l'ancienne, qu'il ne faut alors surtout pas liberer
        ' (« Parameter is not valid » au dessin suivant).
        If nouvelle.Equals(_exemple) Then
            nouvelle.Dispose()
            Exit Sub
        End If
        Dim ancienne As Font = _exemple
        _exemple = nouvelle
        LabelExemple.Font = nouvelle
        ancienne?.Dispose()
    End Sub

    Private Sub ButtonCouleur_Click(sender As Object, e As EventArgs) Handles ButtonCouleur.Click
        Using palette As New ColorDialog With {.Color = _couleur, .FullOpen = True}
            If palette.ShowDialog(Me) <> DialogResult.OK Then Exit Sub
            ' Le fond est noir : une couleur trop sombre ne se verrait pas.
            If Math.Max(palette.Color.R, Math.Max(palette.Color.G, palette.Color.B)) < 80 Then
                MessageBox.Show(Me, "Cette couleur est trop sombre pour le fond noir.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If
            _couleur = Color.FromArgb(255, palette.Color.R, palette.Color.G, palette.Color.B)
        End Using
        MontrerLExemple()
    End Sub

    Private Sub ButtonFichier_Click(sender As Object, e As EventArgs) Handles ButtonFichier.Click
        Using ouvrir As New OpenFileDialog With {.Title = "Texte à lire à haute voix", .Filter = "Fichiers texte (*.txt)|*.txt", .RestoreDirectory = True}
            If ouvrir.ShowDialog(Me) = DialogResult.OK Then
                TextBoxAdresse.Text = ouvrir.FileName
                TimerAdresse.Stop()
                MesurerLaDuree()
            End If
        End Using
    End Sub

    Private Sub ButtonOK_Click(sender As Object, e As EventArgs) Handles ButtonOK.Click
        If Choix = "" Then
            System.Media.SystemSounds.Beep.Play()
            Exit Sub
        End If
        If _dureeChoisie AndAlso ReglagesDuTexte.DureeTapee(TextBoxDuree.Text) < 0 Then
            MessageBox.Show(Me, "Durée incomprise : tapez heures:minutes:secondes (exemple 00:05:00) ou un nombre de secondes (exemple 10)." & vbCrLf &
                            "Case vide : la durée de la lecture.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            TextBoxDuree.Focus()
            Exit Sub
        End If
        TimerAdresse.Stop()
        DiagLog("Texte Vocal : durée validée : " & If(_dureeChoisie, ReglagesDuTexte.EnClair(Lettres.Duree) & " (tapé « " & TextBoxDuree.Text & " »)", "celle de la lecture"))
        DialogResult = DialogResult.OK
    End Sub

End Class
