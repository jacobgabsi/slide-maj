<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormArretPc
    Inherits System.Windows.Forms.Form

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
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
        Me.LabelTitre = New System.Windows.Forms.Label()
        Me.LabelReste = New System.Windows.Forms.Label()
        Me.ButtonAnnuler = New System.Windows.Forms.Button()
        Me.TimerDecompte = New System.Windows.Forms.Timer(Me.components)
        Me.SuspendLayout()
        '
        'LabelTitre
        '
        Me.LabelTitre.Font = New System.Drawing.Font("Segoe UI Semibold", 16.0!)
        Me.LabelTitre.Location = New System.Drawing.Point(12, 24)
        Me.LabelTitre.Name = "LabelTitre"
        Me.LabelTitre.Size = New System.Drawing.Size(476, 36)
        Me.LabelTitre.TabIndex = 0
        Me.LabelTitre.Text = "Le PC va s'éteindre"
        Me.LabelTitre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LabelReste
        '
        Me.LabelReste.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.LabelReste.Location = New System.Drawing.Point(12, 68)
        Me.LabelReste.Name = "LabelReste"
        Me.LabelReste.Size = New System.Drawing.Size(476, 30)
        Me.LabelReste.TabIndex = 1
        Me.LabelReste.Text = "dans 30 secondes"
        Me.LabelReste.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'ButtonAnnuler
        '
        Me.ButtonAnnuler.Font = New System.Drawing.Font("Segoe UI Semibold", 14.0!)
        Me.ButtonAnnuler.Location = New System.Drawing.Point(130, 118)
        Me.ButtonAnnuler.Name = "ButtonAnnuler"
        Me.ButtonAnnuler.Size = New System.Drawing.Size(240, 56)
        Me.ButtonAnnuler.TabIndex = 2
        Me.ButtonAnnuler.Text = "Annuler l'arrêt"
        Me.ButtonAnnuler.UseVisualStyleBackColor = True
        '
        'TimerDecompte
        '
        Me.TimerDecompte.Interval = 250
        '
        'FormArretPc
        '
        Me.AcceptButton = Me.ButtonAnnuler
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.ButtonAnnuler
        Me.ClientSize = New System.Drawing.Size(500, 198)
        Me.Controls.Add(Me.ButtonAnnuler)
        Me.Controls.Add(Me.LabelReste)
        Me.Controls.Add(Me.LabelTitre)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FormArretPc"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Arrêt du PC"
        Me.TopMost = True
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents LabelTitre As System.Windows.Forms.Label
    Friend WithEvents LabelReste As System.Windows.Forms.Label
    Friend WithEvents ButtonAnnuler As System.Windows.Forms.Button
    Friend WithEvents TimerDecompte As System.Windows.Forms.Timer
End Class
