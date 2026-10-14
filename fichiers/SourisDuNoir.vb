Option Strict On
Option Explicit On

''' <summary>La souris pendant un « Ecran Noir » (04/12/2026 : « pourquoi la souris reste visible sur l'ecran noir ») : elle etait seulement poussee une
''' fois dans le coin en haut a droite. Elle est maintenant cachee ; elle revient des qu'on la bouge, et disparait de nouveau apres 3 secondes sans
''' mouvement. Elle reste visible tant qu'une fenetre de reglages ou le menu est ouvert.</summary>
Friend Module SourisDuNoir

    Private Const Attente As Integer = 3000          ' ms sans mouvement

    Private _horloge As System.Windows.Forms.Timer
    Private _cachee As Boolean
    Private _place As Point
    Private _depuis As Long

    ''' <summary>Fil de l'ecran : debut de l'ecran noir.</summary>
    Friend Sub Demarrer()
        If _horloge Is Nothing Then
            _horloge = New System.Windows.Forms.Timer With {.Interval = 300}
            AddHandler _horloge.Tick, Sub(s As Object, e As EventArgs) Regarder()
        End If
        _place = Cursor.Position
        _depuis = Environment.TickCount64 - Attente          ' (cachee tout de suite)
        _horloge.Start()
        Regarder()
    End Sub

    ''' <summary>Fin de l'ecran noir (ou autre tache qui prend l'ecran). Sans effet sinon.</summary>
    Friend Sub Arreter()
        If _horloge Is Nothing Then Return
        If Form3.InvokeRequired Then
            Form3.BeginInvoke(New Action(AddressOf Arreter))
            Return
        End If
        _horloge.Stop()
        Montrer()
    End Sub

    Private Sub Regarder()
        Dim maintenant As Long = Environment.TickCount64
        If Cursor.Position <> _place OrElse UneFenetreEstOuverte() Then
            _place = Cursor.Position
            _depuis = maintenant
            Montrer()
        ElseIf Not _cachee AndAlso maintenant - _depuis >= Attente Then
            _cachee = True
            Cursor.Hide()          ' (compte par Windows : un seul Hide pour un seul Show)
        End If
    End Sub

    Private Sub Montrer()
        If Not _cachee Then Return
        _cachee = False
        Cursor.Show()
    End Sub

    Private Function UneFenetreEstOuverte() As Boolean
        If Form3.ContextMenuStrip1.Visible Then Return True
        For Each f As Form In Application.OpenForms
            If f.Visible AndAlso (TypeOf f Is Form2 OrElse TypeOf f Is Form4 OrElse TypeOf f Is Form5 OrElse TypeOf f Is Form6 OrElse TypeOf f Is Form10 OrElse TypeOf f Is FormArretPc) Then Return True
        Next
        Return False
    End Function

End Module
