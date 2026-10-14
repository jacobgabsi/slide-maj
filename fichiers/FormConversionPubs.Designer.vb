<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormConversionPubs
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
        Me.LabelFichier = New System.Windows.Forms.Label()
        Me.LabelEtape = New System.Windows.Forms.Label()
        Me.BarreAvance = New System.Windows.Forms.ProgressBar()
        Me.ButtonAnnuler = New System.Windows.Forms.Button()
        Me.ButtonMasquer = New System.Windows.Forms.Button()
        Me.Horloge = New System.Windows.Forms.Timer(Me.components)
        Me.SuspendLayout()
        '
        'LabelFichier
        '
        Me.LabelFichier.AutoEllipsis = True
        Me.LabelFichier.Location = New System.Drawing.Point(20, 18)
        Me.LabelFichier.Name = "LabelFichier"
        Me.LabelFichier.Size = New System.Drawing.Size(520, 24)
        Me.LabelFichier.TabIndex = 0
        Me.LabelFichier.Text = "Fichier"
        '
        'LabelEtape
        '
        Me.LabelEtape.Location = New System.Drawing.Point(20, 52)
        Me.LabelEtape.Name = "LabelEtape"
        Me.LabelEtape.Size = New System.Drawing.Size(520, 66)
        Me.LabelEtape.TabIndex = 1
        Me.LabelEtape.Text = "Préparation..."
        '
        'BarreAvance
        '
        Me.BarreAvance.Location = New System.Drawing.Point(20, 126)
        Me.BarreAvance.Name = "BarreAvance"
        Me.BarreAvance.Size = New System.Drawing.Size(520, 24)
        Me.BarreAvance.TabIndex = 2
        '
        'ButtonAnnuler
        '
        Me.ButtonAnnuler.Location = New System.Drawing.Point(260, 168)
        Me.ButtonAnnuler.Name = "ButtonAnnuler"
        Me.ButtonAnnuler.Size = New System.Drawing.Size(130, 34)
        Me.ButtonAnnuler.TabIndex = 3
        Me.ButtonAnnuler.Text = "Annuler"
        Me.ButtonAnnuler.UseVisualStyleBackColor = True
        '
        'ButtonMasquer
        '
        Me.ButtonMasquer.Location = New System.Drawing.Point(410, 168)
        Me.ButtonMasquer.Name = "ButtonMasquer"
        Me.ButtonMasquer.Size = New System.Drawing.Size(130, 34)
        Me.ButtonMasquer.TabIndex = 4
        Me.ButtonMasquer.Text = "Masquer"
        Me.ButtonMasquer.UseVisualStyleBackColor = True
        '
        'Horloge
        '
        Me.Horloge.Interval = 500
        '
        'FormConversionPubs
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(560, 220)
        Me.Controls.Add(Me.LabelFichier)
        Me.Controls.Add(Me.LabelEtape)
        Me.Controls.Add(Me.BarreAvance)
        Me.Controls.Add(Me.ButtonAnnuler)
        Me.Controls.Add(Me.ButtonMasquer)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FormConversionPubs"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Conversion sans publicité"
        Me.TopMost = True
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents LabelFichier As System.Windows.Forms.Label
    Friend WithEvents LabelEtape As System.Windows.Forms.Label
    Friend WithEvents BarreAvance As System.Windows.Forms.ProgressBar
    Friend WithEvents ButtonAnnuler As System.Windows.Forms.Button
    Friend WithEvents ButtonMasquer As System.Windows.Forms.Button
    Friend WithEvents Horloge As System.Windows.Forms.Timer

End Class
