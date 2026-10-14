<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormEnregistrementTV
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.LabelSource = New System.Windows.Forms.Label()
        Me.ComboSource = New System.Windows.Forms.ComboBox()
        Me.LabelRecherche = New System.Windows.Forms.Label()
        Me.TextBoxRecherche = New System.Windows.Forms.TextBox()
        Me.ListeChaines = New System.Windows.Forms.ListBox()
        Me.LabelChoisie = New System.Windows.Forms.Label()
        Me.LabelLegendeTnt = New System.Windows.Forms.Label()
        Me.LabelDuree = New System.Windows.Forms.Label()
        Me.NumericDuree = New System.Windows.Forms.NumericUpDown()
        Me.LabelAvant = New System.Windows.Forms.Label()
        Me.NumericAvant = New System.Windows.Forms.NumericUpDown()
        Me.LabelApres = New System.Windows.Forms.Label()
        Me.NumericApres = New System.Windows.Forms.NumericUpDown()
        Me.LabelDossier = New System.Windows.Forms.Label()
        Me.TextBoxDossier = New System.Windows.Forms.TextBox()
        Me.ButtonParcourir = New System.Windows.Forms.Button()
        Me.CheckBoxSansPub = New System.Windows.Forms.CheckBox()
        Me.CheckBoxCopie = New System.Windows.Forms.CheckBox()
        Me.CheckBoxDansSlide = New System.Windows.Forms.CheckBox()
        Me.LabelDebut = New System.Windows.Forms.Label()
        Me.DateTimeDebut = New System.Windows.Forms.DateTimePicker()
        Me.LabelFin = New System.Windows.Forms.Label()
        Me.DateTimeFin = New System.Windows.Forms.DateTimePicker()
        Me.ComboBoxJour = New System.Windows.Forms.ComboBox()
        Me.LabelNom = New System.Windows.Forms.Label()
        Me.TextBoxNom = New System.Windows.Forms.TextBox()
        Me.CheckBoxDate = New System.Windows.Forms.CheckBox()
        Me.ButtonOk = New System.Windows.Forms.Button()
        Me.ButtonAnnuler = New System.Windows.Forms.Button()
        CType(Me.NumericDuree, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NumericAvant, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NumericApres, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LabelSource
        '
        Me.LabelSource.AutoSize = True
        Me.LabelSource.Location = New System.Drawing.Point(14, 17)
        Me.LabelSource.Name = "LabelSource"
        Me.LabelSource.Text = "Source"
        '
        'ComboSource
        '
        Me.ComboSource.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboSource.Location = New System.Drawing.Point(110, 14)
        Me.ComboSource.Name = "ComboSource"
        Me.ComboSource.Size = New System.Drawing.Size(416, 23)
        Me.ComboSource.TabIndex = 0
        '
        'LabelRecherche
        '
        Me.LabelRecherche.AutoSize = True
        Me.LabelRecherche.Location = New System.Drawing.Point(14, 50)
        Me.LabelRecherche.Name = "LabelRecherche"
        Me.LabelRecherche.Text = "Chercher"
        '
        'TextBoxRecherche
        '
        Me.TextBoxRecherche.Location = New System.Drawing.Point(110, 47)
        Me.TextBoxRecherche.Name = "TextBoxRecherche"
        Me.TextBoxRecherche.Size = New System.Drawing.Size(416, 23)
        Me.TextBoxRecherche.TabIndex = 1
        '
        'ListeChaines
        '
        Me.ListeChaines.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.ListeChaines.ItemHeight = 20
        Me.ListeChaines.IntegralHeight = False
        Me.ListeChaines.Location = New System.Drawing.Point(14, 78)
        Me.ListeChaines.Name = "ListeChaines"
        Me.ListeChaines.Size = New System.Drawing.Size(512, 190)
        Me.ListeChaines.TabIndex = 2
        '
        'LabelLegendeTnt
        '
        Me.LabelLegendeTnt.AutoEllipsis = True
        Me.LabelLegendeTnt.Location = New System.Drawing.Point(14, 270)
        Me.LabelLegendeTnt.Name = "LabelLegendeTnt"
        Me.LabelLegendeTnt.Size = New System.Drawing.Size(512, 20)
        Me.LabelLegendeTnt.Text = ""
        Me.LabelLegendeTnt.Visible = False
        '
        'LabelChoisie
        '
        Me.LabelChoisie.AutoEllipsis = True
        Me.LabelChoisie.Location = New System.Drawing.Point(14, 294)
        Me.LabelChoisie.Name = "LabelChoisie"
        Me.LabelChoisie.Size = New System.Drawing.Size(512, 20)
        Me.LabelChoisie.Text = "Aucune chaîne choisie"
        '
        'LabelDuree
        '
        Me.LabelDuree.AutoSize = True
        Me.LabelDuree.Location = New System.Drawing.Point(14, 325)
        Me.LabelDuree.Name = "LabelDuree"
        Me.LabelDuree.Text = "Durée de l'émission (minutes)"
        '
        'NumericDuree
        '
        Me.NumericDuree.Location = New System.Drawing.Point(300, 323)
        Me.NumericDuree.Maximum = New Decimal(New Integer() {720, 0, 0, 0})
        Me.NumericDuree.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.NumericDuree.Name = "NumericDuree"
        Me.NumericDuree.Size = New System.Drawing.Size(80, 23)
        Me.NumericDuree.TabIndex = 3
        Me.NumericDuree.Value = New Decimal(New Integer() {60, 0, 0, 0})
        '
        'LabelAvant
        '
        Me.LabelAvant.AutoSize = True
        Me.LabelAvant.Location = New System.Drawing.Point(14, 356)
        Me.LabelAvant.Name = "LabelAvant"
        Me.LabelAvant.Text = "Commencer avant l'heure (minutes)"
        '
        'NumericAvant
        '
        Me.NumericAvant.Location = New System.Drawing.Point(300, 354)
        Me.NumericAvant.Maximum = New Decimal(New Integer() {180, 0, 0, 0})
        Me.NumericAvant.Name = "NumericAvant"
        Me.NumericAvant.Size = New System.Drawing.Size(80, 23)
        Me.NumericAvant.TabIndex = 4
        '
        'LabelApres
        '
        Me.LabelApres.AutoSize = True
        Me.LabelApres.Location = New System.Drawing.Point(14, 387)
        Me.LabelApres.Name = "LabelApres"
        Me.LabelApres.Text = "Continuer après la fin (minutes)"
        '
        'NumericApres
        '
        Me.NumericApres.Location = New System.Drawing.Point(300, 385)
        Me.NumericApres.Maximum = New Decimal(New Integer() {180, 0, 0, 0})
        Me.NumericApres.Name = "NumericApres"
        Me.NumericApres.Size = New System.Drawing.Size(80, 23)
        Me.NumericApres.TabIndex = 5
        '
        'LabelDossier
        '
        Me.LabelDossier.AutoSize = True
        Me.LabelDossier.Location = New System.Drawing.Point(14, 420)
        Me.LabelDossier.Name = "LabelDossier"
        Me.LabelDossier.Text = "Dossier"
        '
        'TextBoxDossier
        '
        Me.TextBoxDossier.Location = New System.Drawing.Point(110, 417)
        Me.TextBoxDossier.Name = "TextBoxDossier"
        Me.TextBoxDossier.Size = New System.Drawing.Size(310, 23)
        Me.TextBoxDossier.TabIndex = 6
        '
        'ButtonParcourir
        '
        Me.ButtonParcourir.Location = New System.Drawing.Point(426, 415)
        Me.ButtonParcourir.Name = "ButtonParcourir"
        Me.ButtonParcourir.Size = New System.Drawing.Size(100, 27)
        Me.ButtonParcourir.TabIndex = 7
        Me.ButtonParcourir.Text = "Parcourir..."
        '
        'CheckBoxSansPub
        '
        Me.CheckBoxSansPub.AutoSize = True
        Me.CheckBoxSansPub.Location = New System.Drawing.Point(110, 450)
        Me.CheckBoxSansPub.Name = "CheckBoxSansPub"
        Me.CheckBoxSansPub.TabIndex = 8
        Me.CheckBoxSansPub.Text = "Sans les publicités (coupées au fil de l'enregistrement)"
        '
        'CheckBoxCopie
        '
        Me.CheckBoxCopie.AutoSize = True
        Me.CheckBoxCopie.Location = New System.Drawing.Point(110, 476)
        Me.CheckBoxCopie.Name = "CheckBoxCopie"
        Me.CheckBoxCopie.TabIndex = 11
        Me.CheckBoxCopie.Text = "Garder aussi la copie complète (avec les publicités)"
        '
        'CheckBoxDansSlide
        '
        Me.CheckBoxDansSlide.AutoSize = True
        Me.CheckBoxDansSlide.Location = New System.Drawing.Point(110, 502)
        Me.CheckBoxDansSlide.Name = "CheckBoxDansSlide"
        Me.CheckBoxDansSlide.TabIndex = 12
        Me.CheckBoxDansSlide.Text = "Géré par Slide lui-même (s'arrête si Slide est fermé)"
        '
        'LabelDebut
        '
        Me.LabelDebut.AutoSize = True
        Me.LabelDebut.Location = New System.Drawing.Point(14, 539)
        Me.LabelDebut.Name = "LabelDebut"
        Me.LabelDebut.Text = "Début de l'enregistrement"
        '
        'ComboBoxJour
        '
        Me.ComboBoxJour.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBoxJour.Items.AddRange(New Object() {"Lundi", "Mardi", "Mercredi", "Jeudi", "Vendredi", "Samedi", "Dimanche"})
        Me.ComboBoxJour.Location = New System.Drawing.Point(230, 535)
        Me.ComboBoxJour.Name = "ComboBoxJour"
        Me.ComboBoxJour.Size = New System.Drawing.Size(180, 23)
        Me.ComboBoxJour.TabIndex = 13
        '
        'DateTimeDebut
        '
        Me.DateTimeDebut.CustomFormat = "HH:mm"
        Me.DateTimeDebut.ShowUpDown = True
        Me.DateTimeDebut.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.DateTimeDebut.Location = New System.Drawing.Point(420, 535)
        Me.DateTimeDebut.Name = "DateTimeDebut"
        Me.DateTimeDebut.Size = New System.Drawing.Size(106, 23)
        Me.DateTimeDebut.TabIndex = 14
        '
        'LabelFin
        '
        Me.LabelFin.AutoSize = True
        Me.LabelFin.Location = New System.Drawing.Point(14, 569)
        Me.LabelFin.Name = "LabelFin"
        Me.LabelFin.Text = "Fin de l'enregistrement"
        '
        'DateTimeFin
        '
        Me.DateTimeFin.CustomFormat = "HH:mm"
        Me.DateTimeFin.ShowUpDown = True
        Me.DateTimeFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.DateTimeFin.Location = New System.Drawing.Point(420, 565)
        Me.DateTimeFin.Name = "DateTimeFin"
        Me.DateTimeFin.Size = New System.Drawing.Size(106, 23)
        Me.DateTimeFin.TabIndex = 14
        '
        'LabelNom
        '
        Me.LabelNom.AutoSize = True
        Me.LabelNom.Location = New System.Drawing.Point(14, 599)
        Me.LabelNom.Name = "LabelNom"
        Me.LabelNom.Text = "Nom de l'enregistrement"
        '
        'TextBoxNom
        '
        Me.TextBoxNom.Location = New System.Drawing.Point(230, 595)
        Me.TextBoxNom.Name = "TextBoxNom"
        Me.TextBoxNom.Size = New System.Drawing.Size(296, 23)
        Me.TextBoxNom.TabIndex = 15
        '
        'CheckBoxDate
        '
        Me.CheckBoxDate.AutoSize = True
        Me.CheckBoxDate.Location = New System.Drawing.Point(230, 624)
        Me.CheckBoxDate.Name = "CheckBoxDate"
        Me.CheckBoxDate.TabIndex = 16
        Me.CheckBoxDate.Text = "Ajouter la date au nom du fichier"
        '
        'ButtonOk
        '
        Me.ButtonOk.Location = New System.Drawing.Point(320, 652)
        Me.ButtonOk.Name = "ButtonOk"
        Me.ButtonOk.Size = New System.Drawing.Size(100, 30)
        Me.ButtonOk.TabIndex = 9
        Me.ButtonOk.Text = "OK"
        '
        'ButtonAnnuler
        '
        Me.ButtonAnnuler.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonAnnuler.Location = New System.Drawing.Point(426, 652)
        Me.ButtonAnnuler.Name = "ButtonAnnuler"
        Me.ButtonAnnuler.Size = New System.Drawing.Size(100, 30)
        Me.ButtonAnnuler.TabIndex = 10
        Me.ButtonAnnuler.Text = "Annuler"
        '
        'FormEnregistrementTV
        '
        Me.AcceptButton = Me.ButtonOk
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.ButtonAnnuler
        Me.ClientSize = New System.Drawing.Size(540, 694)
        Me.Controls.Add(Me.LabelSource)
        Me.Controls.Add(Me.ComboSource)
        Me.Controls.Add(Me.LabelRecherche)
        Me.Controls.Add(Me.TextBoxRecherche)
        Me.Controls.Add(Me.ListeChaines)
        Me.Controls.Add(Me.LabelChoisie)
        Me.Controls.Add(Me.LabelLegendeTnt)
        Me.Controls.Add(Me.LabelDuree)
        Me.Controls.Add(Me.NumericDuree)
        Me.Controls.Add(Me.LabelAvant)
        Me.Controls.Add(Me.NumericAvant)
        Me.Controls.Add(Me.LabelApres)
        Me.Controls.Add(Me.NumericApres)
        Me.Controls.Add(Me.LabelDossier)
        Me.Controls.Add(Me.TextBoxDossier)
        Me.Controls.Add(Me.ButtonParcourir)
        Me.Controls.Add(Me.CheckBoxSansPub)
        Me.Controls.Add(Me.CheckBoxCopie)
        Me.Controls.Add(Me.CheckBoxDansSlide)
        Me.Controls.Add(Me.LabelDebut)
        Me.Controls.Add(Me.ComboBoxJour)
        Me.Controls.Add(Me.DateTimeDebut)
        Me.Controls.Add(Me.LabelFin)
        Me.Controls.Add(Me.DateTimeFin)
        Me.Controls.Add(Me.LabelNom)
        Me.Controls.Add(Me.TextBoxNom)
        Me.Controls.Add(Me.CheckBoxDate)
        Me.Controls.Add(Me.ButtonOk)
        Me.Controls.Add(Me.ButtonAnnuler)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FormEnregistrementTV"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Enregistrement TV"
        CType(Me.NumericDuree, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NumericAvant, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NumericApres, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents LabelSource As System.Windows.Forms.Label
    Friend WithEvents ComboSource As System.Windows.Forms.ComboBox
    Friend WithEvents LabelRecherche As System.Windows.Forms.Label
    Friend WithEvents TextBoxRecherche As System.Windows.Forms.TextBox
    Friend WithEvents ListeChaines As System.Windows.Forms.ListBox
    Friend WithEvents LabelLegendeTnt As System.Windows.Forms.Label
    Friend WithEvents LabelChoisie As System.Windows.Forms.Label
    Friend WithEvents LabelDuree As System.Windows.Forms.Label
    Friend WithEvents NumericDuree As System.Windows.Forms.NumericUpDown
    Friend WithEvents LabelAvant As System.Windows.Forms.Label
    Friend WithEvents NumericAvant As System.Windows.Forms.NumericUpDown
    Friend WithEvents LabelApres As System.Windows.Forms.Label
    Friend WithEvents NumericApres As System.Windows.Forms.NumericUpDown
    Friend WithEvents LabelDossier As System.Windows.Forms.Label
    Friend WithEvents TextBoxDossier As System.Windows.Forms.TextBox
    Friend WithEvents ButtonParcourir As System.Windows.Forms.Button
    Friend WithEvents CheckBoxSansPub As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBoxCopie As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBoxDansSlide As System.Windows.Forms.CheckBox
    Friend WithEvents LabelDebut As System.Windows.Forms.Label
    Friend WithEvents DateTimeDebut As System.Windows.Forms.DateTimePicker
    Friend WithEvents LabelFin As System.Windows.Forms.Label
    Friend WithEvents DateTimeFin As System.Windows.Forms.DateTimePicker
    Friend WithEvents ComboBoxJour As System.Windows.Forms.ComboBox
    Friend WithEvents LabelNom As System.Windows.Forms.Label
    Friend WithEvents TextBoxNom As System.Windows.Forms.TextBox
    Friend WithEvents CheckBoxDate As System.Windows.Forms.CheckBox
    Friend WithEvents ButtonOk As System.Windows.Forms.Button
    Friend WithEvents ButtonAnnuler As System.Windows.Forms.Button
End Class
