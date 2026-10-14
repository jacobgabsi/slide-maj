Imports System.Windows.Forms
Imports Vlc.DotNet.Core.Interops.Signatures

' Film arrive au bout dans l'apercu (03/12/2026, « le click sur une ligne du cadre publicites ne marche pas si le film est termine ») : VLC ne sait
' plus se placer dans un film termine. Il est donc relance, puis place a l'endroit demande (liste des pubs, curseur, heure tapee, bouton lecture).
Partial Public Class Form6

    Private _relanceEnCours As Boolean

    ''' <summary>Relance le film s'il est termine ; rend la main quand la lecture est partie (6 s au plus). Vrai : il a ete relance.</summary>
    Private Function RelancerSiTermine() As Boolean
        If _relanceEnCours Then Return False
        Dim etat As MediaStates = VlcControl1.State
        If etat <> MediaStates.Ended AndAlso etat <> MediaStates.Stopped Then Return False
        _relanceEnCours = True
        Try
            DiagLog("Apercu : film termine, relance avant de s'y placer")
            Dim muet As Boolean = Button5.Text = "Vo"          ' (son coupe par le bouton)
            GardeTV.ArreterSansBloquer(VlcControl1, 2000, "Apercu : relance apres la fin")
            CouperLeSonAvantDemarrage(VlcControl1)
            VlcControl1.Play()
            Dim chrono = Diagnostics.Stopwatch.StartNew()
            Do Until (VlcControl1.IsPlaying AndAlso VlcControl1.Length > 0) OrElse chrono.ElapsedMilliseconds > 6000 OrElse Not Visible
                Application.DoEvents()
                Threading.Thread.Sleep(20)
            Loop
            SetVolume(TrackBar2.Value, VlcControl1)
            If muet Then VlcControl1.Audio.IsMute = True
            Button6.Text = "II"
            Return True
        Catch ex As Exception
            DiagLog("Apercu : relance apres la fin (" & ex.Message & ")")
            Return False
        Finally
            _relanceEnCours = False
        End Try
    End Function

    ' La ligne deja choisie, recliquee apres la fin du film : la liste ne signale pas de changement, il faut ce clic.
    Private Sub ListeDesPubs_Clic(sender As Object, e As MouseEventArgs) Handles CheckedListBoxPubs.MouseClick
        If _relanceEnCours OrElse e.Button <> MouseButtons.Left OrElse CheckedListBoxPubs.IndexFromPoint(e.Location) <> CheckedListBoxPubs.SelectedIndex Then Exit Sub
        If VlcControl1.State = MediaStates.Ended OrElse VlcControl1.State = MediaStates.Stopped Then AllerALaCoupure()
    End Sub

End Class
