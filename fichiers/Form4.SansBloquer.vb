''' <summary>
''' La fenetre Option impossible a fermer (04/12/2026 : « une fois la minuterie lance sur le film ») : ouverte par ShowDialog, elle ne peut
''' disparaitre que quand Windows revient a elle. Or un film lance par la minuterie pendant qu'elle etait ouverte tourne « par-dessus » (sa
''' boucle ne rend la main qu'a la fin) : OK et Annuler travaillaient, mais la fenetre restait a l'ecran. Depuis le menu et la carte meteo,
''' elle est donc maintenant ouverte par Show, et « fermer » la cache tout de suite, avec le meme nettoyage qu'avant (Form4_FormClosed).
''' La fenetre cachee n'est detruite qu'a l'ouverture suivante, qui repart d'une fenetre neuve.
''' </summary>
Partial Class Form4

    ''' <summary>Ouvre les options (ou les ramene devant) sur l'onglet voulu, sans bloquer la minuterie.</summary>
    Friend Shared Sub Ouvrir(Optional onglet As Func(Of Form4, TabPage) = Nothing)
        Dim options As Form4 = My.Forms.Form4
        If Not options.Visible AndAlso options.IsHandleCreated Then
            options.Dispose()
            options = My.Forms.Form4
        End If
        If onglet IsNot Nothing Then options.TabControl1.SelectedTab = onglet(options)
        If options.Visible Then
            options.Activate()
            Return
        End If
        options.StartPosition = FormStartPosition.CenterScreen
        ' (liee a la fenetre de Slide quand elle est a l'ecran : les options restent devant elle)
        Dim principale As Form = My.Forms.Form3
        If principale.Visible AndAlso principale.WindowState <> FormWindowState.Minimized Then
            options.Show(principale)
        Else
            options.Show()
        End If
        options.Activate()
    End Sub

    ''' <summary>Vrai pour la fenetre des options : le reste de Slide la traite comme une fenetre « modale » (calques qui ne passent pas devant...).</summary>
    Friend Shared Function EstModaleOuOptions(f As Form) As Boolean
        Return f.Modal OrElse TypeOf f Is Form4
    End Function

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        MyBase.OnFormClosing(e)
        ' (fermeture de Slide, de Windows... : rien de change)
        If e.Cancel OrElse Me.Modal OrElse e.CloseReason <> CloseReason.UserClosing Then Return
        e.Cancel = True
        Me.Hide()
        OnFormClosed(New FormClosedEventArgs(CloseReason.UserClosing))
    End Sub

End Class
' 10.064 (04/12/2026) : nouveau numero pour que les autres PC remplacent la 10.063 publiee sans ses ressources.
