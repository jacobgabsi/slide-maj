Imports System.ComponentModel
Imports Vlc.DotNet.Forms
Imports System.IO

Public Class Form6
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If Form14.Visible = True Then Form14.Hide()
        ' Film pas encore charge (adresse web : sa duree n'est connue qu'apres quelques secondes) : la fin est encore 00:00:00. On ne touche alors ni a la plage ni a
        ' la duree de la ligne : seuls les autres reglages (PIP, volume, boucle...) sont enregistres (22/10/2026 : "erreur la duree doit etre de 1 mn minimum" en modifiant le PIP).
        Dim dureeInconnue As Boolean = Me.VlcControl1.Length <= 0 AndAlso MaskedTextBox2.Text = "00:00:00"
        ' Duree connue mais fin jamais remplie (il fallait appuyer sur Reset) : le film entier, comme Reset (22/10/2026).
        ' Film entier dont la fin est impossible (« 24:36:34 », 02/12/2026) : elle est relue, comme avec Reset.
        If Not dureeInconnue AndAlso (MaskedTextBox2.Text = "00:00:00" OrElse (MaskedTextBox1.Text = "00:00:00" AndAlso Not IsDate(MaskedTextBox2.Text))) Then Button1.PerformClick()
        ' Un message plutot qu'un simple bip, que l'on n'entend pas toujours : le OK semblait ne rien faire.
        If Not dureeInconnue AndAlso (IsDate(MaskedTextBox1.Text) = False Or IsDate(MaskedTextBox2.Text) = False) Then
            MessageBox.Show(Me, "Le début ou la fin du film n'est pas une heure valable : appuyez sur Reset.", "Aperçu", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If


        If Not dureeInconnue Then TextBox1.Text = CalculDiffHeureAvePub(MaskedTextBox1.Text, MaskedTextBox2.Text)
        If Not dureeInconnue Then OterLesPubsDeLaDuree()

        If Not dureeInconnue Then
            If IsDate(TextBox1.Text) = False Then MsgBox("Erreur de durrée", vbOKOnly) : Exit Sub
            MyDuration = TimeSpan.ParseExact(TextBox1.Text, "c", Nothing).TotalSeconds
            If MyDuration < 5 Then MsgBox("Erreur : la plage du film doit durer 5 secondes au minimum.", vbOKOnly) : Exit Sub          ' (22/10/2026 : etait 1 minute ; les episodes s'enchainent maintenant sans attendre la minute suivante)
        End If

        ' PIP avec du son (16/10/2026) : confirmation avant de valider, pour ne pas laisser un PIP audible par inadvertance.
        If CheckBox4.Checked AndAlso Val(ComboBox1.Text) <> 0 Then
            Dim question As String = "Ce film sera joué en PIP avec un volume de " & Val(ComboBox1.Text) & " % : il sera audible." & vbCrLf & vbCrLf & "Valider quand même ?"
            If MessageBox.Show(Me, question, "PIP avec du son", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Exit Sub
        End If

        idx = -1
        Try
            idx = clickedCell.RowIndex
        Catch ex As Exception

        End Try

        If idx = -1 Then idx = LigneMinuterieEnCours.Index
        Dim ancienPlay As Object = Form4.GrilleCourante.Rows(idx).Cells("Play").Value
        Form4.GrilleCourante.Rows(idx).Cells("Play") = New DataGridViewButtonCell
        Dim cb2 As DataGridViewButtonCell = DirectCast(Form4.GrilleCourante.Rows(idx).Cells("Play"), DataGridViewButtonCell)


        'Try


        mTXT2 = Format(DateAdd("s", Me.VlcControl1.Time / 1000, "00:00:00"), "HH:mm:ss")

        Lancement = "INT"

        AudioLanguage = ""
        If ComboBox2.Text <> "" Then AudioLanguage = ComboBox2.SelectedIndex
        SubTitle = ""
        If ComboBox3.Text <> "" Then SubTitle = ComboBox3.SelectedIndex



        ' Film ENTIER (du debut jusqu'a sa fin) : la case Play ne montre que sa duree ("00:09:04"),
        ' comme au moment ou l'on choisit le film ; une plage "debut - fin" n'est ecrite que si l'on
        ' a vraiment coupe le film. Avant, la fin etait comparee a la POSITION DE LECTURE du moment
        ' (mTXT2) et non a la longueur du film : presque toujours differente, donc le film entier
        ' etait note "00:00:00 - 00:09:04" apres un OK, et "00:09:04" sinon (affichage "bizarre").
        Dim filmEntier As Boolean = False
        Try
            Dim longueur As Double = Me.VlcControl1.Length / 1000.0
            Dim finChoisie As Double = TimeSpan.ParseExact(MaskedTextBox2.Text, "c", Nothing).TotalSeconds
            filmEntier = MaskedTextBox1.Text = "00:00:00" AndAlso longueur > 0 AndAlso finChoisie >= longueur - 1.5
            ' Enregistrement en cours : sa fin n'est pas connue, on ne l'arrete pas a la longueur du moment
            If _filmDesPubs <> "" AndAlso MaskedTextBox1.Text = "00:00:00" AndAlso DetectionPubs.EnDirect(_filmDesPubs) Then filmEntier = True
        Catch ex As Exception
        End Try

        ' Replay lu en entier : « 23:59:59 » (comme a la creation de la ligne), la duree de l'ancien enregistrement ne vaut pas pour le prochain.
        Dim replayEntier As Boolean = _replay AndAlso filmEntier
        If dureeInconnue Then
            cb2.Value = ancienPlay                           ' (duree encore inconnue : la case Play reste telle quelle)
        ElseIf replayEntier Then
            cb2.Value = "23:59:59"
        ElseIf filmEntier OrElse (Not _replay AndAlso MaskedTextBox1.Text = "00:00:00" AndAlso Me.MaskedTextBox2.Text = mTXT2) Then
            cb2.Value = MaskedTextBox2.Text
        Else
            cb2.Value = MaskedTextBox1.Text + " - " + MaskedTextBox2.Text
        End If


        Dim cb As DataGridViewComboBoxCell = DirectCast(Form4.GrilleCourante.Rows(idx).Cells("Volume"), DataGridViewComboBoxCell)
        cb.Value = ComboBox1.Text

        If Not dureeInconnue Then Form4.GrilleCourante.Rows(idx).Cells("Durée").Value = If(replayEntier, "23:59:59", TextBox1.Text)

        PipPosition = "Bdroite"
        For Each Ctrl In GroupBox3.Controls
            If Ctrl.checked Then PipPosition = Ctrl.text : Exit For
        Next

        ' Film IPTV choisi dans Nflix : son adresse ("Url") et sa source sont rangees dans les reglages de la tache.
        ' Les reecrire ici sans les garder faisait perdre l'adresse du film : PLAY bipait et la tache etait ignoree
        ' ("Film introuvable"), vu par Jacob le 14/10/2026.
        Dim reglagesAvant As String = Convert.ToString(Form4.GrilleCourante.Rows(idx).Cells("Argument").Value)
        Dim urlIptv As String = Convert.ToString(Arg("Url", reglagesAvant))
        Dim sourceIptv As String = Convert.ToString(Arg("Source", reglagesAvant))
        ' Reglages de la tache. Le champ de la base ne prend que 255 caracteres (voir CoherenceMinuterie) et un film
        ' IPTV y ajoute son adresse (!/Url:), souvent longue : les reglages vides ou "False" ne sont donc pas ecrits
        ' (Arg rend la meme chose pour une cle absente).
        Dim reglagesTache As New System.Text.StringBuilder()
        reglagesTache.Append("!/Titre:").Append(TextBox2.Text)
        If Convert.ToString(AudioLanguage) <> "" Then reglagesTache.Append("!/AudioLanguage:").Append(Convert.ToString(AudioLanguage))
        If Convert.ToString(SubTitle) <> "" Then reglagesTache.Append("!/SubTitle:").Append(Convert.ToString(SubTitle))
        If TextBox3.Text <> "" Then reglagesTache.Append("!/Pub:").Append(TextBox3.Text)
        If CheckBox2.Checked Then reglagesTache.Append("!/ModeHTTP:True")
        reglagesTache.Append("!/Lancement:").Append(Convert.ToString(Lancement))
        reglagesTache.Append("!/Pip:").Append(CheckBox4.Checked)
        reglagesTache.Append("!/PipSize:").Append(Format(TrackBar3.Value / 100, "0.00"))
        reglagesTache.Append("!/PipPosition:").Append(PipPosition)
        reglagesTache.Append("!/Boucle:").Append(CheckBoxBoucle.Checked)
        If CheckBoxPipPersistant.Checked Then reglagesTache.Append("!/PipPersistant:True")
        If CheckBoxSansHorloge.Checked Then reglagesTache.Append("!/SansHorlogeFilm:True")
        If CheckBoxSansPubs.Checked Then reglagesTache.Append("!/SansPub:True")
        If CheckBoxSansPubs.Checked AndAlso CheckBoxPubsAvant.Checked Then reglagesTache.Append("!/PubsAvant:True!/PubsMinutes:").Append(CInt(NumericPubsMinutes.Value))
        If CheckBoxSansPubs.Checked AndAlso CheckBoxPubsAvant.Checked AndAlso CheckBoxPubsAuto.Checked Then reglagesTache.Append("!/PubsAuto:True")
        Form4.GrilleCourante.Rows(idx).Cells("Argument").Value = reglagesTache.ToString()
        If urlIptv <> "" Then Form4.GrilleCourante.Rows(idx).Cells("Argument").Value = Convert.ToString(Form4.GrilleCourante.Rows(idx).Cells("Argument").Value) & "!/Url:" & urlIptv & If(sourceIptv <> "", "!/Source:" & sourceIptv, "")
        ' Episode d'une serie enchainee : le reglage "Suite" est garde (Module1.JouerLaSuiteDeLaSerie).
        If CheckBoxSuite.Checked Then Form4.GrilleCourante.Rows(idx).Cells("Argument").Value = Convert.ToString(Form4.GrilleCourante.Rows(idx).Cells("Argument").Value) & "!/Suite:True"
        Form4.GrilleCourante.Rows(idx).Cells("Play").ToolTipText = TextBox2.Text
        Form4.GrilleCourante.Rows(idx).Cells(0).ToolTipText = Form4.GrilleCourante.Rows(idx).Cells("Argument").Value
        Nom = Form4.GrilleCourante.Rows(idx).Cells("Action").Value
        'Nom = VlcControl1.GetCurrentMedia.Mrl
        'Nom = Propre(Nom)
        Dim cb3 As DataGridViewTextBoxCell = DirectCast(Form4.GrilleCourante.Rows(idx).Cells("Action"), DataGridViewTextBoxCell)
        cb3.Value = Nom
        Form4.GrilleCourante.CurrentCell = Form4.GrilleCourante.Rows(idx).Cells("Play")
        Me.Close()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        retablieTousLesVolumes()
        Me.Close()
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs)

    End Sub


    Private Sub Timer1_Tick_1(sender As Object, e As EventArgs) Handles Timer1.Tick

        vol = Me.TrackBar2.Value
        Label10.Text = vol.ToString
        pos1 = VlcControl1.Time / 1000
        MontrerLaPosition(pos1)
        SuivreLeCurseur()

        ' Volume 0 demande par la case PIP : applique des que le lecteur joue, et refait tant que la voix n'est pas coupee.
        If PipMuetDemande AndAlso CheckBox4.Checked AndAlso VlcControl1.IsPlaying AndAlso VlcControl1.Audio IsNot Nothing Then
            If TrackBar2.Value <> 0 OrElse Not VlcControl1.Audio.IsMute Then
                TrackBar2.Value = 0
                SetVolume(0, VlcControl1)
                vol = 0
            End If
        End If
        If vol <> Val(Me.ComboBox1.Text) Then Me.ComboBox1.Text = vol.ToString
        ' Film charge : sa fin se remplit toute seule (sinon elle restait a 00:00:00 jusqu'a un clic sur Reset).
        If MaskedTextBox2.Text = "00:00:00" AndAlso MaskedTextBox1.Text = "00:00:00" AndAlso Not MaskedTextBox2.Focused AndAlso VlcControl1.Length > 0 Then Button1.PerformClick()

        ' Pubs : avancement de la recherche, puis la liste ; case cochee, l'apercu saute les coupures quand la lecture arrive dessus.
        If _filmDesPubs = "" Then Exit Sub
        MontrerLesPubs()
        If CheckBoxSansPubs.Checked AndAlso _sautApercu IsNot Nothing AndAlso VlcControl1.IsPlaying Then
            Dim cible As Double = _sautApercu.CibleApercu(VlcControl1.Time / 1000.0)
            If cible >= 0 Then SautDePubs.Placer(VlcControl1, _filmDesPubs, cible)
        End If
    End Sub

    ' Curseur d'avance (03/12/2026, « ne marche plus ») : sa longueur n'etait lue qu'une fois, a l'ouverture ; si VLC ne la connaissait pas encore, elle restait
    ' a 00:00:00 et le curseur bloque. Elle est relue ici, et le curseur suit la lecture (sauf pendant qu'on le tient avec la souris).
    Private Sub SuivreLeCurseur()
        Try
            Dim longueur As Double = VlcControl1.Length / 1000.0
            If longueur <= 0 OrElse TrackBar1.Capture Then Exit Sub
            Dim position As Integer = CInt(Math.Max(0.0, Math.Floor(VlcControl1.Time / 1000.0)))
            Dim maximum As Integer = Math.Max(CInt(Math.Floor(longueur)), position)        ' (enregistrement en cours : la lecture peut depasser la longueur connue)
            If TrackBar1.Maximum <> maximum Then
                TrackBar1.Maximum = maximum
                Label9.Text = TimeSpan.FromSeconds(maximum).ToString("hh\:mm\:ss")
            ElseIf Label9.Text = "00:00:00" Then
                Label9.Text = TimeSpan.FromSeconds(maximum).ToString("hh\:mm\:ss")
            End If
            TrackBar1.Value = position
        Catch ex As Exception
            ' lecteur en cours d'ouverture ou ferme
        End Try
    End Sub

    ' ------------------------------------------------------------------------------------------
    ' « Enlever les pubs automatiquement » (DetectionPubs, 01/12/2026)
    ' ------------------------------------------------------------------------------------------

    Private _filmDesPubs As String = ""
    Private _sautApercu As SautDePubs
    Private _listeMontree As List(Of CoupurePub)
    Private _remplissage As Boolean

    ' Ligne « Replay » (#>) : le film de l'apercu est l'ANCIEN enregistrement, pas celui qui sera joue (03/12/2026). Case cochee, l'apercu saute ses pubs
    ' comme pour un autre film, mais le tableau reste vide (il ne servirait a rien) ; ni son titre ni sa duree ne sont gardes dans la ligne.
    Private _replay As Boolean

    ''' <summary>Appele a l'ouverture de l'apercu : le film, la case telle qu'elle est enregistree dans la tache, et si la ligne est un « Replay ».</summary>
    Friend Sub PreparerLesPubs(film As String, cochee As Boolean, Optional replay As Boolean = False, Optional avantLHeure As Boolean = False,
                                Optional minutes As Integer = PubsAvantLHeure.AvanceParDefaut, Optional automatique As Boolean = False)
        OublierLeReplay()          ' (autre film montre sans que la fenetre ait ete fermee)
        _replay = replay
        _filmDesPubs = If(DetectionPubs.Possible(film), film, "")
        _sautApercu = If(_filmDesPubs = "", Nothing, New SautDePubs(_filmDesPubs))
        _listeMontree = Nothing
        _remplissage = True
        CheckedListBoxPubs.Items.Clear()
        CheckBoxSansPubs.Checked = cochee AndAlso _filmDesPubs <> ""
        CheckBoxPubsAvant.Checked = avantLHeure AndAlso CheckBoxSansPubs.Checked
        NumericPubsMinutes.Value = minutes
        CheckBoxPubsAuto.Checked = automatique AndAlso CheckBoxPubsAvant.Checked
        MontrerLeModeDAvance()
        _remplissage = False
        GroupBoxPubs.Enabled = _filmDesPubs <> ""
        LabelEtatPubs.Text = If(_filmDesPubs = "", "Films sur disque seulement.", "")
        ChercherPourLApercu()
        MontrerLesPubs()
    End Sub

    ' Case cochee et pas encore de liste : l'apercu est une lecture, les pubs y sont cherchees et enlevees EN DIRECT (02/12/2026 : « ca commence
    ' par de la pub, pourtant j'ai coche la case »). La premiere coupure arrive en une dizaine de secondes ; une liste deja connue est gardee telle quelle.
    Private Sub ChercherPourLApercu()
        ' (case « Preparer les coupures avant » : rien n'est lu pendant l'apercu, c'est la minuterie qui cherchera, voir PubsAvantLHeure)
        If _filmDesPubs <> "" AndAlso CheckBoxSansPubs.Checked AndAlso Not CheckBoxPubsAvant.Checked Then DetectionPubs.Chercher(_filmDesPubs, False, Not _replay)
    End Sub

    ' « Preparer les coupures N minutes avant l'heure » : elle suppose « Enlever les pubs » ; une recherche que l'apercu vient de lancer est arretee.
    Private Sub CheckBoxPubsAvant_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxPubsAvant.CheckedChanged
        If _remplissage OrElse _filmDesPubs = "" Then Exit Sub
        If CheckBoxPubsAvant.Checked Then
            _remplissage = True
            CheckBoxSansPubs.Checked = True
            _remplissage = False
            DetectionPubs.Arreter(_filmDesPubs)
            _listeMontree = Nothing
            _remplissage = True
            CheckedListBoxPubs.Items.Clear()
            _remplissage = False
        Else
            CheckBoxPubsAuto.Checked = False
            ChercherPourLApercu()
        End If
        MontrerLesPubs()
    End Sub

    ' « Calcul automatique » (05/12/2026) : Slide calcule les minutes d'apres la vitesse du reseau et du disque (AvancePubs) et les montre ici.
    Private Sub CheckBoxPubsAuto_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxPubsAuto.CheckedChanged
        If _remplissage OrElse _filmDesPubs = "" Then Exit Sub
        If CheckBoxPubsAuto.Checked Then CheckBoxPubsAvant.Checked = True          ' (suppose « Preparer les coupures » et « Enlever les pubs »)
        MontrerLeModeDAvance()
        MontrerLesPubs()
    End Sub

    Private Async Sub MontrerLeModeDAvance()
        NumericPubsMinutes.Enabled = Not CheckBoxPubsAuto.Checked
        If Not CheckBoxPubsAuto.Checked OrElse _filmDesPubs = "" Then
            LabelPubsMinutes.Text = "minutes avant l'heure"
            Exit Sub
        End If
        Dim film As String = _filmDesPubs
        LabelPubsMinutes.Text = "min : calcul en cours…"
        Dim minutes As Integer = Await Threading.Tasks.Task.Run(Function() AvancePubs.Estimer(film))          ' (lit le disque : pas sur le fil de l'ecran)
        If IsDisposed OrElse film <> _filmDesPubs OrElse Not CheckBoxPubsAuto.Checked Then Exit Sub
        If minutes > 0 Then NumericPubsMinutes.Value = minutes
        LabelPubsMinutes.Text = If(minutes > 0, "minutes nécessaires", "calcul impossible")
        MontrerLesPubs()
    End Sub

    Private Function TexteDeLAvance() As String
        If Not CheckBoxPubsAuto.Checked Then Return CInt(NumericPubsMinutes.Value) & " min avant l'heure de la ligne"
        If LabelPubsMinutes.Text <> "minutes nécessaires" Then Return "avant l'heure (calcul automatique)"
        Return CInt(NumericPubsMinutes.Value) & " min avant l'heure (calculé)"
    End Function

    ' « Replay » : la recherche faite pour l'apercu s'arrete avec lui, et rien n'en est garde.
    Private Sub OublierLeReplay()
        If _replay AndAlso _filmDesPubs <> "" Then DetectionPubs.Oublier(_filmDesPubs)
    End Sub

    Private Sub Form6_FinDuReplay(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        OublierLeReplay()
    End Sub

    ' Le principe (02/12/2026) : la case enleve les pubs. « Rechercher » les cherche (ou recherche a nouveau) : liste montree, utilisee par l'apercu et la lecture ;
    ' sans ce bouton, et sans liste deja gardee, elles sont cherchees et enlevees EN DIRECT pendant l'apercu (ChercherPourLApercu) comme pendant la lecture (Module2).
    Private Sub MontrerLesPubs()
        If _filmDesPubs = "" Then Exit Sub
        ' « Replay » : le tableau reste vide, sauf quand les coupures ont ete preparees avant l'heure (04/12/2026 : « quand tu as prepare les coupures
        ' avant, rajoute les dans le cadre du preview ») : elles sont alors celles de l'enregistrement montre, qui sera joue.
        Dim preparees As Boolean = _replay AndAlso CheckBoxPubsAvant.Checked AndAlso DetectionPubs.Coupures(_filmDesPubs) IsNot Nothing
        If _replay AndAlso Not preparees Then          ' (avancement seulement : ni tableau, ni boutons)
            If _listeMontree IsNot Nothing Then
                _listeMontree = Nothing
                _remplissage = True
                CheckedListBoxPubs.Items.Clear()
                _remplissage = False
            End If
            Dim avancement As String = DetectionPubs.Etat(_filmDesPubs)
            If avancement = "" Then avancement = If(CheckBoxPubsAvant.Checked, "préparées " & TexteDeLAvance(), "Enlevées en direct à la lecture")
            Dim explication As String = If(CheckBoxSansPubs.Checked, "Replay : " & avancement, "Replay : cochez la case pour enlever les pubs")
            If LabelEtatPubs.Text <> explication Then LabelEtatPubs.Text = explication
            ButtonPubs.Enabled = False
            ButtonEffacerPubs.Enabled = False
            Exit Sub
        End If
        Dim texte As String = DetectionPubs.Etat(_filmDesPubs)
        If texte = "" AndAlso CheckBoxSansPubs.Checked Then texte = If(CheckBoxPubsAvant.Checked, "Pas encore préparées : " & TexteDeLAvance() & ".", "Enlevées en direct à la lecture")
        If preparees Then texte = "Replay : " & texte
        If LabelEtatPubs.Text <> texte Then LabelEtatPubs.Text = texte
        Dim chercheEncore As Boolean = DetectionPubs.EnRecherche(_filmDesPubs)
        If ButtonPubs.Enabled = chercheEncore Then ButtonPubs.Enabled = Not chercheEncore
        Dim liste As List(Of CoupurePub) = DetectionPubs.Coupures(_filmDesPubs)
        ButtonEffacerPubs.Enabled = liste IsNot Nothing OrElse chercheEncore          ' (pendant l'analyse aussi : il l'arrete)
        If liste Is _listeMontree Then Exit Sub
        _listeMontree = liste
        _remplissage = True
        CheckedListBoxPubs.Items.Clear()
        If liste IsNot Nothing AndAlso liste.Count > 0 Then
            ' Colonnes assez larges pour le texte entier (heures, duree, « à vérifier ») a l'echelle de cet ecran
            Dim largeur As Integer = 0
            For Each c As CoupurePub In liste
                largeur = Math.Max(largeur, TextRenderer.MeasureText(c.Libelle(), CheckedListBoxPubs.Font).Width)
            Next
            CheckedListBoxPubs.ColumnWidth = largeur + CheckedListBoxPubs.ItemHeight + 10
            For Each c As CoupurePub In liste
                CheckedListBoxPubs.Items.Add(c.Libelle(), c.Sauter)
            Next
        End If
        _remplissage = False
    End Sub

    Private Sub CheckBoxSansPubs_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxSansPubs.CheckedChanged
        If _remplissage OrElse _filmDesPubs = "" Then Exit Sub
        If Not CheckBoxSansPubs.Checked Then
            _remplissage = True
            CheckBoxPubsAvant.Checked = False
            CheckBoxPubsAuto.Checked = False
            _remplissage = False
        End If
        ChercherPourLApercu()
        MontrerLesPubs()
    End Sub

    Private Sub ButtonPubs_Click(sender As Object, e As EventArgs) Handles ButtonPubs.Click
        If _filmDesPubs = "" Then Exit Sub
        If DetectionPubs.Coupures(_filmDesPubs) IsNot Nothing Then
            If MessageBox.Show(Me, "Chercher à nouveau les coupures de ce film ?" & vbCrLf & vbCrLf & "La liste actuelle (et vos cases) sera remplacée.", "Publicités",
                               MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Exit Sub
        End If
        DetectionPubs.Chercher(_filmDesPubs, True)
        MontrerLesPubs()
    End Sub

    ' « Effacer » : la liste de ce film est supprimee (cadre et fichier .pubs.txt) et la case decochee, sinon elle serait recherchee a nouveau.
    Private Sub ButtonEffacerPubs_Click(sender As Object, e As EventArgs) Handles ButtonEffacerPubs.Click
        If _filmDesPubs = "" Then Exit Sub
        Dim question As String = If(DetectionPubs.EnRecherche(_filmDesPubs), "Arrêter la recherche et effacer la liste des publicités de ce film ?", "Effacer la liste des publicités de ce film ?")
        If MessageBox.Show(Me, question & vbCrLf & vbCrLf & "Le film n'est pas touché.", "Publicités",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Exit Sub
        EffacerLesPubs()
    End Sub

    Private Sub EffacerLesPubs()
        If Not DetectionPubs.Effacer(_filmDesPubs) Then Exit Sub
        CheckBoxSansPubs.Checked = False
        _sautApercu = New SautDePubs(_filmDesPubs)
        _listeMontree = Nothing
        _remplissage = True
        CheckedListBoxPubs.Items.Clear()
        _remplissage = False
        MontrerLesPubs()
    End Sub

    ' Case d'une coupure : sautee ou non. Le choix est enregistre avec la liste, a cote du film.
    Private Sub CheckedListBoxPubs_ItemCheck(sender As Object, e As ItemCheckEventArgs) Handles CheckedListBoxPubs.ItemCheck
        If _clicSurLesHeures Then e.NewValue = e.CurrentValue : Exit Sub          ' (clic sur les heures : la case reste telle quelle)
        _caseChangee = True
        If _remplissage OrElse _listeMontree Is Nothing OrElse e.Index < 0 OrElse e.Index >= _listeMontree.Count Then Exit Sub
        _listeMontree(e.Index).Sauter = e.NewValue = CheckState.Checked
        DetectionPubs.Enregistrer(_filmDesPubs, _listeMontree)
    End Sub

    ' Clic sur une coupure : l'apercu se place 8 secondes avant, pour la verifier.
    Private Sub CheckedListBoxPubs_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CheckedListBoxPubs.SelectedIndexChanged
        AllerALaCoupure()
    End Sub

    Private Sub AllerALaCoupure()
        Dim i As Integer = CheckedListBoxPubs.SelectedIndex
        If _remplissage OrElse _listeMontree Is Nothing OrElse i < 0 OrElse i >= _listeMontree.Count Then Exit Sub
        RelancerSiTermine()          ' (film arrive au bout : il faut le relancer pour pouvoir s'y placer)
        If _listeMontree Is Nothing OrElse i >= _listeMontree.Count OrElse VlcControl1.Length <= 0 Then Exit Sub
        _sautApercu = New SautDePubs(_filmDesPubs)
        SautDePubs.Placer(VlcControl1, _filmDesPubs, Math.Max(0, _listeMontree(i).Debut - 8))
    End Sub

    ' La duree de la tache : sans les coupures sautees (10 s gardees pour chacune, VLC se replacant parfois un peu avant la cible).
    Private Sub OterLesPubsDeLaDuree()
        If _replay OrElse Not CheckBoxSansPubs.Checked OrElse _filmDesPubs = "" OrElse DetectionPubs.EnDirect(_filmDesPubs) Then Exit Sub
        Dim liste As List(Of CoupurePub) = DetectionPubs.Coupures(_filmDesPubs)
        Dim duree As TimeSpan, debut As TimeSpan, fin As TimeSpan
        If liste Is Nothing OrElse Not TimeSpan.TryParse(TextBox1.Text, duree) OrElse Not TimeSpan.TryParse(MaskedTextBox1.Text, debut) OrElse Not TimeSpan.TryParse(MaskedTextBox2.Text, fin) Then Exit Sub
        Dim oter As Double = 0
        For Each c As CoupurePub In liste
            If c.Sauter Then oter += Math.Max(0, Math.Min(c.Fin, fin.TotalSeconds) - Math.Max(c.Debut, debut.TotalSeconds) - 10)
        Next
        If oter > 0 AndAlso duree.TotalSeconds - oter >= 5 Then TextBox1.Text = TimeSpan.FromSeconds(Math.Ceiling(duree.TotalSeconds - oter)).ToString("hh\:mm\:ss")
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click


        Me.MaskedTextBox1.Text = Format(DateAdd("s", Me.VlcControl1.Time / 1000, "00:00:00"), "HH:mm:ss")


        Try
            TextBox1.Text = CalculDiffHeureAvePub(MaskedTextBox1.Text, MaskedTextBox2.Text)
        Catch ex As Exception

        End Try

    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click


        Me.MaskedTextBox2.Text = Format(DateAdd("s", Me.VlcControl1.Time / 1000, "00:00:00"), "HH:mm:ss")


        Try
            TextBox1.Text = CalculDiffHeureAvePub(MaskedTextBox1.Text, MaskedTextBox2.Text)
        Catch ex As Exception

        End Try

    End Sub

    Private Sub MaskedTextBox1_MaskInputRejected(sender As Object, e As MaskInputRejectedEventArgs) Handles MaskedTextBox1.MaskInputRejected

    End Sub

    Private Sub MaskedTextBox1_KeyDown(sender As Object, e As KeyEventArgs) Handles MaskedTextBox1.KeyDown
        If IsDate(Me.MaskedTextBox1.Text) = False Then Exit Sub

        If e.KeyCode = Keys.Enter Then

            If Me.VlcControl1.Visible = True Then
                Dim Minute = TimeSpan.ParseExact(Me.MaskedTextBox1.Text, "c", Nothing).TotalMinutes
                Me.VlcControl1.Time = Minute * 60 * 1000

            End If

            TextBox1.Text = CalculDiffHeureAvePub(MaskedTextBox1.Text, MaskedTextBox2.Text)
        End If


    End Sub

    Private Sub MaskedTextBox2_MaskInputRejected(sender As Object, e As MaskInputRejectedEventArgs) Handles MaskedTextBox2.MaskInputRejected

    End Sub

    Private Sub MaskedTextBox2_KeyDown(sender As Object, e As KeyEventArgs) Handles MaskedTextBox2.KeyDown

        If IsDate(Me.MaskedTextBox2.Text) = False Then Exit Sub
        If e.KeyCode = Keys.Enter Then


            Dim Minute = TimeSpan.ParseExact(Me.MaskedTextBox2.Text, "c", Nothing).TotalMinutes
                Me.VlcControl1.Time = Minute * 60 * 1000

            TextBox1.Text = CalculDiffHeureAvePub(MaskedTextBox1.Text, MaskedTextBox2.Text)
        End If



    End Sub

    Private Sub MaskedTextBox4_KeyDown(sender As Object, e As KeyEventArgs) Handles MaskedTextBox4.KeyDown

        If IsDate(Me.MaskedTextBox4.Text) = False Then Exit Sub

        If e.KeyCode = Keys.Enter Then
            Dim Minute = TimeSpan.ParseExact(Me.MaskedTextBox4.Text, "c", Nothing).TotalMinutes
            Me.VlcControl1.Time = Minute * 60 * 1000



        End If
    End Sub
    Private Sub MaskedTextBox3_KeyDown(sender As Object, e As KeyEventArgs) Handles MaskedTextBox3.KeyDown

        If IsDate(Me.MaskedTextBox3.Text) = False Then Exit Sub

        If e.KeyCode = Keys.Enter Then
            Dim Minute = TimeSpan.ParseExact(Me.MaskedTextBox3.Text, "c", Nothing).TotalMinutes
            Me.VlcControl1.Time = Minute * 60 * 1000

        End If
    End Sub

    Private Sub MaskedTextBox1_LostFocus(sender As Object, e As EventArgs) Handles MaskedTextBox1.LostFocus
        On Error Resume Next
        TextBox1.Text = CalculDiffHeureAvePub(MaskedTextBox1.Text, MaskedTextBox2.Text)


    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click
        TextBox1.Text = CalculDiffHeureAvePub(MaskedTextBox1.Text, MaskedTextBox2.Text)
    End Sub


    Private Sub TextBox1_TextChanged_1(sender As Object, e As EventArgs) Handles TextBox1.TextChanged

    End Sub

    Private Sub TextBox1_Click(sender As Object, e As EventArgs) Handles TextBox1.Click
        On Error Resume Next
        TextBox1.Text = CalculDiffHeureAvePub(MaskedTextBox1.Text, MaskedTextBox2.Text)
    End Sub

    Private Sub MaskedTextBox2_LostFocus(sender As Object, e As EventArgs) Handles MaskedTextBox2.LostFocus
        On Error Resume Next
        TextBox1.Text = CalculDiffHeureAvePub(MaskedTextBox1.Text, MaskedTextBox2.Text)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        MaskedTextBox1.Text = "00:00:00"
        MaskedTextBox2.Text = TimeSpan.FromSeconds(CDbl(Me.VlcControl1.Length / 1000)).ToString("hh\:mm\:ss")

        If IsDate(MaskedTextBox2.Text) = False Then
            Nom = Form4.GrilleCourante.Rows(LigneMinuterieEnCours.Index).Cells("Action").Value
            'Nom = Me.VlcControl1.GetCurrentMedia.Mrl
            'Nom = Propre(Nom)
            MaskedTextBox2.Text = GetDuration(Nom)
        End If

        If IsDate(MaskedTextBox2.Text) = False Then MaskedTextBox2.Text = "23:59:59"
        TextBox1.Text = CalculDiffHeureAvePub(MaskedTextBox1.Text, MaskedTextBox2.Text)
    End Sub

    Private Sub Form6_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        FlagStop = False

        ' La fenetre disparait et le film se tait tout de suite ; l'arret du lecteur (film lu sur
        ' le reseau) se fait dans un autre fil, 2 s au plus, au lieu de retenir la fermeture.
        Me.Visible = False
        GardeTV.ArreterSansBloquer(VlcControl1, 2000, "Apercu du film")

        ' Reglages (Form4) encore ouverts : le silence tient, le son revient avec leur fermeture.
        If SilenceDesReglages.Actif Then Exit Sub

        If Diffusion.mode = "PHOTO" And Music = True Then
            MusiqueVLC.MusiqueJouer()

        Else
            If VideoWithAudio = False Then
                Form3.VlcControl1.Audio.IsMute = True
                If Music = True Then MusiqueVLC.MusiqueJouer()
            Else
                Form3.VlcControl1.Audio.IsMute = False
                MusiqueVLC.MusiquePause()
            End If

        End If



    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs)



    End Sub

    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs) Handles TextBox3.TextChanged

    End Sub

    Private Sub Button2_Click_1(sender As Object, e As EventArgs) Handles Button2.Click
        Me.TextBox3.Text += "*" & Me.MaskedTextBox4.Text & "-" & Me.MaskedTextBox3.Text
        TextBox1.Text = CalculDiffHeureAvePub(MaskedTextBox1.Text, MaskedTextBox2.Text)
    End Sub

    Private Sub Label7_Click(sender As Object, e As EventArgs) Handles Label7.Click


        Me.MaskedTextBox4.Text = Format(DateAdd("s", Me.VlcControl1.Time / 1000, "00:00:00"), "HH:mm:ss")

    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click


        Me.MaskedTextBox3.Text = Format(DateAdd("s", Me.VlcControl1.Time / 1000, "00:00:00"), "HH:mm:ss")

    End Sub

    Private Sub Form6_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dejaPasséParLa = 1
        Me.Height = Button3.Top + Button3.Height + 10
        rebors = Me.Height - Me.ClientSize.Height
        Me.Height = Me.Height + rebors
    End Sub

    Private Sub CheckBox1_Click(sender As Object, e As EventArgs)



    End Sub

    Private Sub VlcControl1_Click(sender As Object, e As EventArgs) Handles VlcControl1.Click

    End Sub

    Private Sub VlcControl1_VlcLibDirectoryNeeded(sender As Object, e As VlcLibDirectoryNeededEventArgs) Handles VlcControl1.VlcLibDirectoryNeeded
        e.VlcLibDirectory = New DirectoryInfo(VLCpath)
        OptionsDuLecteurVlc(sender)

        'Dim aP As String
        'aP = Path.Combine(Environment.GetEnvironmentVariable("ProgramFiles"), "VideoLAN\VLC")

        'If Not File.Exists(Path.Combine(aP, "libvlc.dll")) Then
        'e.VlcLibDirectory = New DirectoryInfo(AppPath & "\data\VLC")
        'Else
        'e.VlcLibDirectory = New DirectoryInfo(aP)
        'End If

    End Sub

    ''' <summary>Case PIP cochee : le volume doit etre 0 (22/10/2026 : "parfois, cliquer sur PIP ne met pas le volume a 0"). Cliquee pendant le chargement du film, le lecteur n'avait pas encore de son a regler
    ''' (SetVolume ne fait alors rien) et la fin du chargement redonnait l'ancien volume : le voeu est donc retenu ici et refait par le minuteur tant que le curseur n'est pas touche.</summary>
    Friend PipMuetDemande As Boolean

    ''' <summary>Le curseur du volume a ete touche dans cet apercu : cocher PIP ensuite ne le remet plus a 0 (26/10/2026 : "j'ai mis 100 puis le PIP l'a remis a 0").</summary>
    Private _volumeChoisi As Boolean

    Private Sub TrackBar2_Scroll(sender As Object, e As EventArgs) Handles TrackBar2.Scroll
        _volumeChoisi = True
        PipMuetDemande = False
        ComboBox1.Text = TrackBar2.Value
        SetVolume(TrackBar2.Value, VlcControl1)
    End Sub

    Private Sub TrackBar1_Scroll(sender As Object, e As EventArgs) Handles TrackBar1.Scroll


        MaskedTextBoxPosition.Text = TimeSpan.FromSeconds(CDbl(TrackBar1.Value)).ToString("hh\:mm\:ss")
        AllerA(TrackBar1.Value)
    End Sub

    ' Place la lecture a cette seconde (curseur, ou heure tapee au clavier).
    Private Sub AllerA(secondes As Integer)
        RelancerSiTermine()
        ' Film sur disque : place d'apres son vrai nom (le « titre » VLC d'un enregistrement n'est pas forcement un nom de fichier).
        If _filmDesPubs <> "" Then SautDePubs.Placer(VlcControl1, _filmDesPubs, secondes) : Exit Sub
        Nom = VlcControl1.GetCurrentMedia.Title

        Dim extension As String = UCase(Path.GetExtension(Nom))

        If extension = ".TS" AndAlso VlcControl1.Length > 0 Then
            VlcControl1.Position = secondes * 1000 / VlcControl1.Length
        Else
            VlcControl1.Time = secondes * 1000L
        End If
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        If RelancerSiTermine() Then Exit Sub          ' (film termine : le bouton lecture le reprend au debut)
        If VlcControl1.IsPlaying Then
            VlcControl1.Pause()
            Button6.Text = ">"
        Else
            VlcControl1.Play()
            Button6.Text = "II"
        End If
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        If VlcControl1.Audio.IsMute = False Then
            VlcControl1.Audio.IsMute = True
            Button5.Text = "Vo"
        Else
            VlcControl1.Audio.IsMute = False
            Button5.Text = "Vm"
        End If
    End Sub

    Private Sub TrackBar3_Scroll(sender As Object, e As EventArgs) Handles TrackBar3.Scroll
        Label11.Text = TrackBar3.Value
        CheckBox4.Checked = True
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub CheckBox4_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox4.CheckedChanged
        ' "Lire en boucle" suit la case PIP : en standard, un film en PIP boucle, un film en plein
        ' ecran non (la case reste modifiable ensuite).
        CheckBoxBoucle.Checked = CheckBox4.Checked
        ' "Rester affiche" n'a de sens que pour un PIP (demande de Jacob, 06/10) : PIP decoche, la
        ' case est decochee et grisee ; PIP recoche, elle redevient disponible (decochee).
        If Not CheckBox4.Checked Then CheckBoxPipPersistant.Checked = False
        CheckBoxPipPersistant.Enabled = CheckBox4.Checked
        ' Un PIP ne s'enchaine pas (Module1.JouerLaSuiteDeLaSerie) : la case "Enchainer a la suite" est decochee et grisee quand PIP est coche.
        If CheckBox4.Checked Then CheckBoxSuite.Checked = False
        CheckBoxSuite.Enabled = Not CheckBox4.Checked
        PipMuetDemande = CheckBox4.Checked AndAlso Not _volumeChoisi
        If CheckBox4.Checked = True AndAlso Not _volumeChoisi Then
            TrackBar2.Value = 0
            ComboBox1.Text = TrackBar2.Value
            SetVolume(TrackBar2.Value, VlcControl1)
        End If
    End Sub

    ' Changer de piste audio redemarre decodeur et sortie audio : l'horloge de lecture saute et VLC
    ' jette les images "en retard" (saccade). On ne change donc que si la piste est differente.
    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged
        Try
            If ComboBox2.SelectedIndex < 0 Then Exit Sub
            Dim voulue = Me.VlcControl1.Audio.Tracks.All.ElementAt(ComboBox2.SelectedIndex)
            Dim actuelle = Me.VlcControl1.Audio.Tracks.Current
            If actuelle IsNot Nothing AndAlso actuelle.ID = voulue.ID Then Exit Sub
            Me.VlcControl1.Audio.Tracks.Current = voulue
        Catch ex As Exception
        End Try
    End Sub

    Private Sub ComboBox3_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox3.SelectedIndexChanged
        Try
            If ComboBox3.SelectedIndex < 0 Then Exit Sub
            Dim voulu = Me.VlcControl1.SubTitles.All.ElementAt(ComboBox3.SelectedIndex)
            Dim actuel = Me.VlcControl1.SubTitles.Current
            If actuel IsNot Nothing AndAlso actuel.ID = voulu.ID Then Exit Sub
            Me.VlcControl1.SubTitles.Current = voulu
        Catch ex As Exception
        End Try
    End Sub

    ''' <summary>L'allure commune des fenetres de Slide (voir StylePro).</summary>
    Private Sub Form6_StylePro(sender As Object, e As EventArgs) Handles MyBase.Load
        StylePro.Appliquer(Me)
    End Sub

    ''' <summary>Apercu ouvert depuis les reglages : le son reprend (voir SilenceDesReglages.ApercuOuvert).</summary>
    Private Sub Form6_SonDeLApercu(sender As Object, e As EventArgs) Handles Me.VisibleChanged
        If Me.Visible Then SilenceDesReglages.ApercuOuvert(Me, VlcControl1, Function() TrackBar2.Value)
    End Sub


End Class

