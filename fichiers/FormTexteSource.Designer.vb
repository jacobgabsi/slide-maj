<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormTexteSource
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
        LabelAdresse = New Label()
        TextBoxAdresse = New TextBox()
        ButtonFichier = New Button()
        ButtonOK = New Button()
        ButtonAnnuler = New Button()
        LabelPolice = New Label()
        ComboBoxPolice = New ComboBox()
        LabelTaille = New Label()
        ComboBoxTaille = New ComboBox()
        ButtonCouleur = New Button()
        LabelExemple = New Label()
        CheckBoxPleinEcran = New CheckBox()
        LabelDuree = New Label()
        TextBoxDuree = New TextBox()
        LabelDureeFormat = New Label()
        components = New System.ComponentModel.Container()
        TimerAdresse = New Timer(components)
        SuspendLayout()
        '
        ' LabelAdresse
        '
        LabelAdresse.AutoSize = True
        LabelAdresse.Location = New Point(16, 16)
        LabelAdresse.Name = "LabelAdresse"
        LabelAdresse.TabIndex = 0
        LabelAdresse.Text = "Adresse d'une page internet, ou fichier texte :"
        '
        ' TextBoxAdresse
        '
        TextBoxAdresse.Location = New Point(16, 42)
        TextBoxAdresse.Name = "TextBoxAdresse"
        TextBoxAdresse.Size = New Size(528, 23)
        TextBoxAdresse.TabIndex = 1
        '
        ' ButtonFichier
        '
        ButtonFichier.Location = New Point(16, 82)
        ButtonFichier.Name = "ButtonFichier"
        ButtonFichier.Size = New Size(190, 30)
        ButtonFichier.TabIndex = 2
        ButtonFichier.Text = "Choisir un fichier texte..."
        '
        ' ButtonOK
        '
        ButtonOK.Location = New Point(346, 272)
        ButtonOK.Name = "ButtonOK"
        ButtonOK.Size = New Size(95, 30)
        ButtonOK.TabIndex = 3
        ButtonOK.Text = "OK"
        '
        ' ButtonAnnuler
        '
        ButtonAnnuler.DialogResult = DialogResult.Cancel
        ButtonAnnuler.Location = New Point(449, 272)
        ButtonAnnuler.Name = "ButtonAnnuler"
        ButtonAnnuler.Size = New Size(95, 30)
        ButtonAnnuler.TabIndex = 4
        ButtonAnnuler.Text = "Annuler"
        '
        ' LabelPolice
        '
        LabelPolice.AutoSize = True
        LabelPolice.Location = New Point(16, 134)
        LabelPolice.Name = "LabelPolice"
        LabelPolice.TabIndex = 5
        LabelPolice.Text = "Police :"
        '
        ' ComboBoxPolice
        '
        ComboBoxPolice.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxPolice.Location = New Point(80, 130)
        ComboBoxPolice.Name = "ComboBoxPolice"
        ComboBoxPolice.Size = New Size(250, 23)
        ComboBoxPolice.TabIndex = 6
        '
        ' LabelTaille
        '
        LabelTaille.AutoSize = True
        LabelTaille.Location = New Point(346, 134)
        LabelTaille.Name = "LabelTaille"
        LabelTaille.TabIndex = 7
        LabelTaille.Text = "Taille :"
        '
        ' ComboBoxTaille
        '
        ComboBoxTaille.Items.AddRange(New Object() {"Automatique", "30", "40", "50", "60", "70", "80", "90", "100", "120", "150", "180"})
        ComboBoxTaille.Location = New Point(404, 130)
        ComboBoxTaille.Name = "ComboBoxTaille"
        ComboBoxTaille.Size = New Size(140, 23)
        ComboBoxTaille.TabIndex = 8
        '
        ' ButtonCouleur
        '
        ButtonCouleur.Location = New Point(16, 170)
        ButtonCouleur.Name = "ButtonCouleur"
        ButtonCouleur.Size = New Size(190, 30)
        ButtonCouleur.TabIndex = 9
        ButtonCouleur.Text = "Couleur du texte..."
        '
        ' LabelExemple
        '
        LabelExemple.BackColor = Color.Black
        LabelExemple.ForeColor = Color.White
        LabelExemple.Location = New Point(222, 166)
        LabelExemple.Name = "LabelExemple"
        LabelExemple.Size = New Size(322, 48)
        LabelExemple.TabIndex = 10
        LabelExemple.Text = "Exemple de texte"
        LabelExemple.TextAlign = ContentAlignment.MiddleCenter
        '
        ' CheckBoxPleinEcran
        '
        CheckBoxPleinEcran.AutoSize = True
        CheckBoxPleinEcran.Location = New Point(16, 277)
        CheckBoxPleinEcran.Name = "CheckBoxPleinEcran"
        CheckBoxPleinEcran.TabIndex = 11
        CheckBoxPleinEcran.Text = "Plein écran"
        '
        ' LabelDuree
        '
        LabelDuree.AutoSize = True
        LabelDuree.Location = New Point(16, 236)
        LabelDuree.Name = "LabelDuree"
        LabelDuree.TabIndex = 12
        LabelDuree.Text = "Durée :"
        '
        ' TextBoxDuree
        '
        TextBoxDuree.Location = New Point(80, 232)
        TextBoxDuree.Name = "TextBoxDuree"
        TextBoxDuree.Size = New Size(100, 23)
        TextBoxDuree.TabIndex = 13
        '
        ' LabelDureeFormat
        '
        LabelDureeFormat.AutoSize = True
        LabelDureeFormat.Location = New Point(190, 236)
        LabelDureeFormat.Name = "LabelDureeFormat"
        LabelDureeFormat.TabIndex = 14
        LabelDureeFormat.Text = "heures:minutes:secondes"
        '
        ' TimerAdresse
        '
        TimerAdresse.Interval = 1200
        '
        ' FormTexteSource
        '
        AcceptButton = ButtonOK
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        CancelButton = ButtonAnnuler
        ClientSize = New Size(560, 318)
        Controls.Add(LabelAdresse)
        Controls.Add(TextBoxAdresse)
        Controls.Add(ButtonFichier)
        Controls.Add(ButtonOK)
        Controls.Add(ButtonAnnuler)
        Controls.Add(LabelPolice)
        Controls.Add(ComboBoxPolice)
        Controls.Add(LabelTaille)
        Controls.Add(ComboBoxTaille)
        Controls.Add(ButtonCouleur)
        Controls.Add(LabelExemple)
        Controls.Add(CheckBoxPleinEcran)
        Controls.Add(LabelDuree)
        Controls.Add(TextBoxDuree)
        Controls.Add(LabelDureeFormat)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "FormTexteSource"
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterScreen
        Text = "Texte Vocal : que faut-il lire ?"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents LabelAdresse As Label
    Friend WithEvents TextBoxAdresse As TextBox
    Friend WithEvents ButtonFichier As Button
    Friend WithEvents ButtonOK As Button
    Friend WithEvents ButtonAnnuler As Button
    Friend WithEvents LabelPolice As Label
    Friend WithEvents ComboBoxPolice As ComboBox
    Friend WithEvents LabelTaille As Label
    Friend WithEvents ComboBoxTaille As ComboBox
    Friend WithEvents ButtonCouleur As Button
    Friend WithEvents LabelExemple As Label
    Friend WithEvents CheckBoxPleinEcran As CheckBox
    Friend WithEvents LabelDuree As Label
    Friend WithEvents TextBoxDuree As TextBox
    Friend WithEvents LabelDureeFormat As Label
    Friend WithEvents TimerAdresse As Timer
End Class
