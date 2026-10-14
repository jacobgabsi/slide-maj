<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormMesEnregistrements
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
        Me.components = New System.ComponentModel.Container()
        Me.LabelDossier = New System.Windows.Forms.Label()
        Me.ListeFichiers = New System.Windows.Forms.ListView()
        Me.ColonneNom = New System.Windows.Forms.ColumnHeader()
        Me.ColonneTaille = New System.Windows.Forms.ColumnHeader()
        Me.ColonneEtat = New System.Windows.Forms.ColumnHeader()
        Me.ColonnePubs = New System.Windows.Forms.ColumnHeader()
        Me.ButtonRegarder = New System.Windows.Forms.Button()
        Me.ButtonArreter = New System.Windows.Forms.Button()
        Me.ButtonSupprimer = New System.Windows.Forms.Button()
        Me.ButtonOuvrirDossier = New System.Windows.Forms.Button()
        Me.ButtonFermer = New System.Windows.Forms.Button()
        Me.Horloge = New System.Windows.Forms.Timer(Me.components)
        Me.SuspendLayout()
        '
        'LabelDossier
        '
        Me.LabelDossier.AutoEllipsis = True
        Me.LabelDossier.Location = New System.Drawing.Point(12, 10)
        Me.LabelDossier.Name = "LabelDossier"
        Me.LabelDossier.Size = New System.Drawing.Size(836, 20)
        '
        'ListeFichiers
        '
        Me.ListeFichiers.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColonneNom, Me.ColonneTaille, Me.ColonneEtat, Me.ColonnePubs})
        Me.ListeFichiers.FullRowSelect = True
        Me.ListeFichiers.Location = New System.Drawing.Point(12, 34)
        Me.ListeFichiers.MultiSelect = False
        Me.ListeFichiers.Name = "ListeFichiers"
        Me.ListeFichiers.Size = New System.Drawing.Size(836, 300)
        Me.ListeFichiers.TabIndex = 0
        Me.ListeFichiers.UseCompatibleStateImageBehavior = False
        Me.ListeFichiers.View = System.Windows.Forms.View.Details
        '
        'ColonneNom
        '
        Me.ColonneNom.Text = "Enregistrement"
        Me.ColonneNom.Width = 270
        '
        'ColonneTaille
        '
        Me.ColonneTaille.Text = "Taille"
        Me.ColonneTaille.Width = 80
        '
        'ColonneEtat
        '
        Me.ColonneEtat.Text = "État"
        Me.ColonneEtat.Width = 240
        '
        'ColonnePubs
        '
        Me.ColonnePubs.Text = "Publicités"
        Me.ColonnePubs.Width = 240
        '
        'ButtonRegarder
        '
        Me.ButtonRegarder.Location = New System.Drawing.Point(12, 344)
        Me.ButtonRegarder.Name = "ButtonRegarder"
        Me.ButtonRegarder.Size = New System.Drawing.Size(120, 30)
        Me.ButtonRegarder.TabIndex = 1
        Me.ButtonRegarder.Text = "Regarder"
        '
        'ButtonArreter
        '
        Me.ButtonArreter.Location = New System.Drawing.Point(138, 344)
        Me.ButtonArreter.Name = "ButtonArreter"
        Me.ButtonArreter.Size = New System.Drawing.Size(160, 30)
        Me.ButtonArreter.TabIndex = 2
        Me.ButtonArreter.Text = "Arrêter l'enregistrement"
        '
        'ButtonSupprimer
        '
        Me.ButtonSupprimer.Location = New System.Drawing.Point(304, 344)
        Me.ButtonSupprimer.Name = "ButtonSupprimer"
        Me.ButtonSupprimer.Size = New System.Drawing.Size(120, 30)
        Me.ButtonSupprimer.TabIndex = 3
        Me.ButtonSupprimer.Text = "Supprimer"
        '
        'ButtonOuvrirDossier
        '
        Me.ButtonOuvrirDossier.Location = New System.Drawing.Point(430, 344)
        Me.ButtonOuvrirDossier.Name = "ButtonOuvrirDossier"
        Me.ButtonOuvrirDossier.Size = New System.Drawing.Size(140, 30)
        Me.ButtonOuvrirDossier.TabIndex = 4
        Me.ButtonOuvrirDossier.Text = "Ouvrir le dossier"
        '
        'ButtonFermer
        '
        Me.ButtonFermer.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonFermer.Location = New System.Drawing.Point(728, 344)
        Me.ButtonFermer.Name = "ButtonFermer"
        Me.ButtonFermer.Size = New System.Drawing.Size(120, 30)
        Me.ButtonFermer.TabIndex = 5
        Me.ButtonFermer.Text = "Fermer"
        '
        'Horloge
        '
        Me.Horloge.Interval = 3000
        '
        'FormMesEnregistrements
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.ButtonFermer
        Me.ClientSize = New System.Drawing.Size(860, 386)
        Me.Controls.Add(Me.LabelDossier)
        Me.Controls.Add(Me.ListeFichiers)
        Me.Controls.Add(Me.ButtonRegarder)
        Me.Controls.Add(Me.ButtonArreter)
        Me.Controls.Add(Me.ButtonSupprimer)
        Me.Controls.Add(Me.ButtonOuvrirDossier)
        Me.Controls.Add(Me.ButtonFermer)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FormMesEnregistrements"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Mes enregistrements TV"
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents LabelDossier As System.Windows.Forms.Label
    Friend WithEvents ListeFichiers As System.Windows.Forms.ListView
    Friend WithEvents ColonneNom As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColonneTaille As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColonneEtat As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColonnePubs As System.Windows.Forms.ColumnHeader
    Friend WithEvents ButtonRegarder As System.Windows.Forms.Button
    Friend WithEvents ButtonArreter As System.Windows.Forms.Button
    Friend WithEvents ButtonSupprimer As System.Windows.Forms.Button
    Friend WithEvents ButtonOuvrirDossier As System.Windows.Forms.Button
    Friend WithEvents ButtonFermer As System.Windows.Forms.Button
    Friend WithEvents Horloge As System.Windows.Forms.Timer
End Class
