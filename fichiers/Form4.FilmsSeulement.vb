Imports System.Windows.Forms

' Une ligne « Film » n'accepte qu'un fichier video (03/12/2026). Le choix par la fenetre est filtre (Module2.Choix_Film) ; ici, un texte tape ou
' colle dans la case Action : s'il ne designe pas une video, l'ancien contenu revient. Les adresses web et les « #> » (Replay) restent permis.
Partial Public Class Form4

    Private _actionAvant As String = ""

    Private Function EstUneCaseActionDeFilm(grille As DataGridView, ligne As Integer, colonne As Integer) As Boolean
        Return ligne >= 0 AndAlso colonne >= 0 AndAlso grille.Columns(colonne).Name = "Action" AndAlso
               Convert.ToString(grille.Rows(ligne).Cells("Type").Value) = "Film"
    End Function

    Private Sub ActionFilm_Debut(sender As Object, e As DataGridViewCellCancelEventArgs) Handles DataGridView1.CellBeginEdit, DataGridViewTuya.CellBeginEdit
        Dim grille As DataGridView = DirectCast(sender, DataGridView)
        If EstUneCaseActionDeFilm(grille, e.RowIndex, e.ColumnIndex) Then _actionAvant = Convert.ToString(grille.Rows(e.RowIndex).Cells(e.ColumnIndex).Value)
    End Sub

    Private Sub ActionFilm_Fin(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellEndEdit, DataGridViewTuya.CellEndEdit
        Dim grille As DataGridView = DirectCast(sender, DataGridView)
        If Not EstUneCaseActionDeFilm(grille, e.RowIndex, e.ColumnIndex) Then Exit Sub
        Dim saisie As String = Convert.ToString(grille.Rows(e.RowIndex).Cells(e.ColumnIndex).Value)
        If saisie = _actionAvant Then Exit Sub
        ' Film IPTV (Nflix) : l'Action n'est que le titre, l'adresse est dans les reglages.
        If Convert.ToString(Arg("Url", Convert.ToString(grille.Rows(e.RowIndex).Cells("Argument").Value))) <> "" Then Exit Sub
        If ActionDeFilmAcceptee(saisie) Then Exit Sub
        grille.Rows(e.RowIndex).Cells(e.ColumnIndex).Value = _actionAvant
        DiagLog("Minuterie : ligne Film, « " & saisie & " » refuse (pas un fichier video)")
        MessageBox.Show(Me, "Une ligne « Film » ne peut contenir qu'un fichier vidéo." & vbCrLf & vbCrLf & saisie & vbCrLf & vbCrLf &
                        "Pour lire un fichier texte, choisissez le type « " & TexteVocal.TypeMinuterie & " ».", "Film", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

End Class
