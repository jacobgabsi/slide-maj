<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form5
    Inherits System.Windows.Forms.Form

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requise par le Concepteur Windows Form
    Private components As System.ComponentModel.IContainer

    'REMARQUE : la procédure suivante est requise par le Concepteur Windows Form
    'Elle peut être modifiée à l'aide du Concepteur Windows Form.  
    'Ne la modifiez pas à l'aide de l'éditeur de code.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.LabelDebut = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.ComboBoxJour = New System.Windows.Forms.ComboBox()
        Me.DateTimePicker2 = New System.Windows.Forms.DateTimePicker()
        Me.CheckBoxAquarium = New System.Windows.Forms.CheckBox()
        Me.CheckBoxSansHorloge = New System.Windows.Forms.CheckBox()
        Me.CheckBoxAudioOff = New System.Windows.Forms.CheckBox()
        Me.CheckBox1 = New System.Windows.Forms.CheckBox()
        Me.CheckBoxOff = New System.Windows.Forms.CheckBox()
        Me.CheckBoxSpecial = New System.Windows.Forms.CheckBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(24, 24)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(50, 20)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Début"
        '
        'LabelDebut
        '
        Me.LabelDebut.AutoSize = True
        Me.LabelDebut.Location = New System.Drawing.Point(110, 24)
        Me.LabelDebut.Name = "LabelDebut"
        Me.LabelDebut.Size = New System.Drawing.Size(265, 20)
        Me.LabelDebut.TabIndex = 1
        Me.LabelDebut.Text = "lundi à 22:00  (heure de la ligne)"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(24, 66)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(31, 20)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Fin"
        '
        'ComboBoxJour
        '
        Me.ComboBoxJour.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBoxJour.FormattingEnabled = True
        Me.ComboBoxJour.Items.AddRange(New Object() {"le jour même ou le lendemain", "lundi", "mardi", "mercredi", "jeudi", "vendredi", "samedi", "dimanche"})
        Me.ComboBoxJour.Location = New System.Drawing.Point(110, 62)
        Me.ComboBoxJour.Name = "ComboBoxJour"
        Me.ComboBoxJour.Size = New System.Drawing.Size(270, 28)
        Me.ComboBoxJour.TabIndex = 3
        '
        'DateTimePicker2
        '
        Me.DateTimePicker2.CustomFormat = "HH:mm"
        Me.DateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.DateTimePicker2.Location = New System.Drawing.Point(394, 63)
        Me.DateTimePicker2.Name = "DateTimePicker2"
        Me.DateTimePicker2.ShowUpDown = True
        Me.DateTimePicker2.Size = New System.Drawing.Size(96, 26)
        Me.DateTimePicker2.TabIndex = 4
        '
        'CheckBoxAquarium
        '
        Me.CheckBoxAquarium.AutoSize = True
        Me.CheckBoxAquarium.Location = New System.Drawing.Point(110, 112)
        Me.CheckBoxAquarium.Name = "CheckBoxAquarium"
        Me.CheckBoxAquarium.Size = New System.Drawing.Size(207, 24)
        Me.CheckBoxAquarium.TabIndex = 5
        Me.CheckBoxAquarium.Text = "Aquarium au lieu du noir"
        Me.CheckBoxAquarium.UseVisualStyleBackColor = True
        '
        'CheckBoxSansHorloge
        '
        Me.CheckBoxSansHorloge.AutoSize = True
        Me.CheckBoxSansHorloge.Location = New System.Drawing.Point(110, 142)
        Me.CheckBoxSansHorloge.Name = "CheckBoxSansHorloge"
        Me.CheckBoxSansHorloge.Size = New System.Drawing.Size(128, 24)
        Me.CheckBoxSansHorloge.TabIndex = 6
        Me.CheckBoxSansHorloge.Text = "Sans horloge"
        Me.CheckBoxSansHorloge.UseVisualStyleBackColor = True
        '
        'CheckBoxAudioOff
        '
        Me.CheckBoxAudioOff.AutoSize = True
        Me.CheckBoxAudioOff.Location = New System.Drawing.Point(110, 172)
        Me.CheckBoxAudioOff.Name = "CheckBoxAudioOff"
        Me.CheckBoxAudioOff.Size = New System.Drawing.Size(104, 24)
        Me.CheckBoxAudioOff.TabIndex = 7
        Me.CheckBoxAudioOff.Text = "Audio OFF"
        Me.CheckBoxAudioOff.UseVisualStyleBackColor = True
        '
        'CheckBox1
        '
        Me.CheckBox1.AutoSize = True
        Me.CheckBox1.Checked = True
        Me.CheckBox1.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckBox1.Location = New System.Drawing.Point(110, 202)
        Me.CheckBox1.Name = "CheckBox1"
        Me.CheckBox1.Size = New System.Drawing.Size(101, 24)
        Me.CheckBox1.TabIndex = 8
        Me.CheckBox1.Text = "Timer ON : les tâches prévues passent"
        Me.CheckBox1.UseVisualStyleBackColor = True
        '
        'CheckBoxSpecial
        '
        Me.CheckBoxSpecial.AutoSize = True
        Me.CheckBoxSpecial.Location = New System.Drawing.Point(110, 232)
        Me.CheckBoxSpecial.Name = "CheckBoxSpecial"
        Me.CheckBoxSpecial.Size = New System.Drawing.Size(300, 24)
        Me.CheckBoxSpecial.TabIndex = 9
        Me.CheckBoxSpecial.Text = "Timer ON spécial : l'écran reste noir mais tout le reste passe"
        Me.CheckBoxSpecial.UseVisualStyleBackColor = True
        '
        'CheckBoxOff
        '
        Me.CheckBoxOff.AutoSize = True
        Me.CheckBoxOff.Location = New System.Drawing.Point(110, 262)
        Me.CheckBoxOff.Name = "CheckBoxOff"
        Me.CheckBoxOff.Size = New System.Drawing.Size(240, 24)
        Me.CheckBoxOff.TabIndex = 10
        Me.CheckBoxOff.Text = "Timer OFF : rien ne passe"
        Me.CheckBoxOff.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(443, 308)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(113, 38)
        Me.Button1.TabIndex = 11
        Me.Button1.Text = "OK"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(318, 308)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(113, 38)
        Me.Button2.TabIndex = 12
        Me.Button2.Text = "Annuler"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Form5
        '
        Me.AcceptButton = Me.Button1
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.Button2
        Me.ClientSize = New System.Drawing.Size(580, 366)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.LabelDebut)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.ComboBoxJour)
        Me.Controls.Add(Me.DateTimePicker2)
        Me.Controls.Add(Me.CheckBoxAquarium)
        Me.Controls.Add(Me.CheckBoxSansHorloge)
        Me.Controls.Add(Me.CheckBoxAudioOff)
        Me.Controls.Add(Me.CheckBoxOff)
        Me.Controls.Add(Me.CheckBox1)
        Me.Controls.Add(Me.CheckBoxSpecial)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button1)
        Me.Name = "Form5"
        Me.Text = "Ecran noir"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents LabelDebut As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents ComboBoxJour As System.Windows.Forms.ComboBox
    Friend WithEvents DateTimePicker2 As System.Windows.Forms.DateTimePicker
    Friend WithEvents CheckBoxAquarium As CheckBox
    Friend WithEvents CheckBoxSansHorloge As CheckBox
    Friend WithEvents CheckBoxAudioOff As CheckBox
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents CheckBoxOff As CheckBox
    Friend WithEvents CheckBoxSpecial As CheckBox
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
End Class
