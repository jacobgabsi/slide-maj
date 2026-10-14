<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormTexteVocal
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
        components = New System.ComponentModel.Container()
        PanelTexte = New Panel()
        TimerDefilement = New Timer(components)
        SuspendLayout()
        '
        ' PanelTexte
        '
        PanelTexte.BackColor = Color.Black
        PanelTexte.Dock = DockStyle.Fill
        PanelTexte.Location = New Point(0, 0)
        PanelTexte.Name = "PanelTexte"
        PanelTexte.Size = New Size(960, 540)
        PanelTexte.TabIndex = 0
        '
        ' TimerDefilement
        '
        TimerDefilement.Interval = 30
        '
        ' FormTexteVocal
        '
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.Black
        ClientSize = New Size(960, 540)
        Controls.Add(PanelTexte)
        FormBorderStyle = FormBorderStyle.None
        KeyPreview = True
        Name = "FormTexteVocal"
        ShowInTaskbar = False
        StartPosition = FormStartPosition.Manual
        Text = "Texte Vocal"
        ResumeLayout(False)
    End Sub

    Friend WithEvents PanelTexte As Panel
    Friend WithEvents TimerDefilement As Timer
End Class
