<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormLogDirect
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
        Me.PanelBarre = New System.Windows.Forms.FlowLayoutPanel()
        Me.LabelFiltre = New System.Windows.Forms.Label()
        Me.TextBoxFiltre = New System.Windows.Forms.TextBox()
        Me.CheckBoxSuivre = New System.Windows.Forms.CheckBox()
        Me.ButtonVider = New System.Windows.Forms.Button()
        Me.LabelEtat = New System.Windows.Forms.Label()
        Me.TextBoxLog = New System.Windows.Forms.TextBox()
        Me.TimerLecture = New System.Windows.Forms.Timer(Me.components)
        Me.PanelBarre.SuspendLayout()
        Me.SuspendLayout()
        '
        'PanelBarre
        '
        Me.PanelBarre.AutoSize = True
        Me.PanelBarre.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.PanelBarre.Controls.Add(Me.LabelFiltre)
        Me.PanelBarre.Controls.Add(Me.TextBoxFiltre)
        Me.PanelBarre.Controls.Add(Me.CheckBoxSuivre)
        Me.PanelBarre.Controls.Add(Me.ButtonVider)
        Me.PanelBarre.Controls.Add(Me.LabelEtat)
        Me.PanelBarre.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelBarre.Name = "PanelBarre"
        Me.PanelBarre.Padding = New System.Windows.Forms.Padding(8, 6, 8, 6)
        Me.PanelBarre.TabIndex = 0
        '
        'LabelFiltre
        '
        Me.LabelFiltre.AutoSize = True
        Me.LabelFiltre.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LabelFiltre.Margin = New System.Windows.Forms.Padding(3, 3, 12, 3)
        Me.LabelFiltre.Name = "LabelFiltre"
        Me.LabelFiltre.Size = New System.Drawing.Size(40, 15)
        Me.LabelFiltre.TabIndex = 0
        Me.LabelFiltre.Text = "Filtre :"
        '
        'TextBoxFiltre
        '
        Me.TextBoxFiltre.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.TextBoxFiltre.Margin = New System.Windows.Forms.Padding(3, 3, 16, 3)
        Me.TextBoxFiltre.Name = "TextBoxFiltre"
        Me.TextBoxFiltre.Size = New System.Drawing.Size(220, 23)
        Me.TextBoxFiltre.TabIndex = 1
        '
        'CheckBoxSuivre
        '
        Me.CheckBoxSuivre.AutoSize = True
        Me.CheckBoxSuivre.Checked = True
        Me.CheckBoxSuivre.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckBoxSuivre.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.CheckBoxSuivre.Margin = New System.Windows.Forms.Padding(3, 3, 12, 3)
        Me.CheckBoxSuivre.Name = "CheckBoxSuivre"
        Me.CheckBoxSuivre.Size = New System.Drawing.Size(156, 19)
        Me.CheckBoxSuivre.TabIndex = 2
        Me.CheckBoxSuivre.Text = "Défilement automatique"
        Me.CheckBoxSuivre.UseVisualStyleBackColor = True
        '
        'ButtonVider
        '
        Me.ButtonVider.AutoSize = True
        Me.ButtonVider.Margin = New System.Windows.Forms.Padding(3, 3, 16, 3)
        Me.ButtonVider.Name = "ButtonVider"
        Me.ButtonVider.Size = New System.Drawing.Size(130, 27)
        Me.ButtonVider.TabIndex = 3
        Me.ButtonVider.Text = "Vider l'affichage"
        Me.ButtonVider.UseVisualStyleBackColor = True
        '
        'LabelEtat
        '
        Me.LabelEtat.AutoSize = True
        Me.LabelEtat.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LabelEtat.Margin = New System.Windows.Forms.Padding(3, 3, 12, 3)
        Me.LabelEtat.Name = "LabelEtat"
        Me.LabelEtat.Size = New System.Drawing.Size(0, 15)
        Me.LabelEtat.TabIndex = 4
        '
        'TextBoxLog
        '
        Me.TextBoxLog.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TextBoxLog.Font = New System.Drawing.Font("Consolas", 9.0!)
        Me.TextBoxLog.HideSelection = False
        Me.TextBoxLog.Multiline = True
        Me.TextBoxLog.Name = "TextBoxLog"
        Me.TextBoxLog.ReadOnly = True
        Me.TextBoxLog.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.TextBoxLog.TabIndex = 5
        Me.TextBoxLog.WordWrap = False
        '
        'TimerLecture
        '
        Me.TimerLecture.Interval = 500
        '
        'FormLogDirect
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.ClientSize = New System.Drawing.Size(1000, 560)
        Me.Controls.Add(Me.TextBoxLog)
        Me.Controls.Add(Me.PanelBarre)
        Me.MinimumSize = New System.Drawing.Size(640, 300)
        Me.Name = "FormLogDirect"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Slide : journal en direct"
        Me.PanelBarre.ResumeLayout(False)
        Me.PanelBarre.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents PanelBarre As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents LabelFiltre As System.Windows.Forms.Label
    Friend WithEvents TextBoxFiltre As System.Windows.Forms.TextBox
    Friend WithEvents CheckBoxSuivre As System.Windows.Forms.CheckBox
    Friend WithEvents ButtonVider As System.Windows.Forms.Button
    Friend WithEvents LabelEtat As System.Windows.Forms.Label
    Friend WithEvents TextBoxLog As System.Windows.Forms.TextBox
    Friend WithEvents TimerLecture As System.Windows.Forms.Timer

End Class
