Public Class Form5

    Private _debut As Date = Date.Now

    ''' <summary>Prepare la fenetre pour une ligne « Ecran Noir » : le debut est celui de la ligne (jour et heure), seule la fin se choisit ici.</summary>
    Friend Sub Preparer(jourDeLaLigne As String, debut As Date, action As String, timer As String)
        _debut = debut
        Dim jourLigne As Integer = FinEcranNoir.NumeroDuJour(jourDeLaLigne)
        LabelDebut.Text = If(jourLigne >= 0, FinEcranNoir.NomDuJour(jourLigne), jourDeLaLigne) & " à " & debut.ToString("HH:mm") & "  (heure de la ligne)"

        Dim jour As Integer
        Dim heure As TimeSpan
        If FinEcranNoir.Lire(action, jour, heure) Then
            CheckBox1.Checked = (timer = "Timer ON")
            CheckBoxSpecial.Checked = (timer = TimerSpecial)
            CheckBoxOff.Checked = Not CheckBox1.Checked AndAlso Not CheckBoxSpecial.Checked
        Else
            jour = jourLigne
            heure = New TimeSpan(debut.Hour, debut.Minute, 0).Add(TimeSpan.FromMinutes(1))
            If heure.Days > 0 Then
                heure = TimeSpan.Zero
                If jour >= 0 Then jour = (jour + 1) Mod 7
            End If
        End If
        ComboBoxJour.SelectedIndex = jour + 1          ' (0 : « le jour même ou le lendemain »)
        DateTimePicker2.Value = Date.Today + heure
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim jour As Integer = ComboBoxJour.SelectedIndex - 1
        Dim heure As New TimeSpan(DateTimePicker2.Value.Hour, DateTimePicker2.Value.Minute, 0)
        Dim texte As String = FinEcranNoir.Texte(jour, heure)
        Dim ligne As Integer = Form4.GrilleCourante.CurrentCell.RowIndex

        Form4.GrilleCourante.Rows(ligne).Cells("Action") = New DataGridViewTextBoxCell
        Form4.GrilleCourante.Rows(ligne).Cells("Action").Value = texte

        Form4.GrilleCourante.Rows(ligne).Cells("Play").Value = If(CheckBoxSpecial.Checked, TimerSpecial, If(CheckBox1.Checked, "Timer ON", "Timer OFF"))
        ' Aquarium (video de data\Aquarium en boucle) au lieu de l'ecran noir, montre cachee : voir EcranNoir.
        Form4.GrilleCourante.Rows(ligne).Cells("Argument").Value =
            If(CheckBoxAquarium.Checked, "!/Aquarium:True", "") & If(CheckBoxSansHorloge.Checked, "!/SansHorloge:True", "") & If(CheckBoxAudioOff.Checked, "!/AudioOff:True", "")

        Dim duree As TimeSpan = FinEcranNoir.FinDuNoir(texte, _debut) - _debut
        Form4.GrilleCourante.Rows(ligne).Cells("Durée").Value = duree.Days & "J" & duree.Hours & "h" & duree.Minutes & "m"

        Me.Close()
    End Sub

    ' Les trois « Timer » s'excluent, et l'une des cases reste toujours cochee (aucune : « Timer OFF »).
    Private Sub Timers_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged, CheckBoxSpecial.CheckedChanged, CheckBoxOff.CheckedChanged
        Dim choisie As CheckBox = DirectCast(sender, CheckBox)
        If choisie.Checked Then
            For Each autre As CheckBox In {CheckBox1, CheckBoxSpecial, CheckBoxOff}
                If autre IsNot choisie Then autre.Checked = False
            Next
        ElseIf Not CheckBox1.Checked AndAlso Not CheckBoxSpecial.Checked Then
            CheckBoxOff.Checked = True
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    ''' <summary>L'allure commune des fenetres de Slide (voir StylePro).</summary>
    Private Sub Form5_StylePro(sender As Object, e As EventArgs) Handles MyBase.Load
        StylePro.Appliquer(Me)
    End Sub

End Class
