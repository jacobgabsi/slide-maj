Imports System.Windows.Forms

' Liste des publicites (03/12/2026 : « ne decoche les cases que si je clique sur la case pas sur le timing des pubs »). La liste de Windows coche
' ou decoche au second clic n'importe ou sur la ligne. Ses clics sont donc ecoutes avant elle : sur les heures, la case ne change pas (le clic
' place toujours l'apercu) ; sur la case, elle change des le premier clic.
Partial Public Class Form6

    Private _ecouteDesClics As EcouteDesCases
    Private _clicSurLesHeures As Boolean
    Private _caseChangee As Boolean

    Private Sub ListeDesPubs_Creee(sender As Object, e As EventArgs) Handles CheckedListBoxPubs.HandleCreated
        _ecouteDesClics?.ReleaseHandle()
        _ecouteDesClics = New EcouteDesCases(Me)
        _ecouteDesClics.AssignHandle(CheckedListBoxPubs.Handle)
    End Sub

    Private Sub ListeDesPubs_Detruite(sender As Object, e As EventArgs) Handles CheckedListBoxPubs.HandleDestroyed
        _ecouteDesClics?.ReleaseHandle()
        _ecouteDesClics = Nothing
    End Sub

    Private Class EcouteDesCases
        Inherits NativeWindow

        Private Const BoutonEnfonce As Integer = &H201
        Private Const BoutonRelache As Integer = &H202
        Private Const DoubleClic As Integer = &H203

        Private ReadOnly _fenetre As Form6
        Private _ligne As Integer = -1          ' ligne dont la case est cliquee

        Friend Sub New(fenetre As Form6)
            _fenetre = fenetre
        End Sub

        Protected Overrides Sub WndProc(ByRef m As Message)
            Dim message As Integer = m.Msg
            If message <> BoutonEnfonce AndAlso message <> BoutonRelache AndAlso message <> DoubleClic Then
                MyBase.WndProc(m)
                Return
            End If
            Dim liste As CheckedListBox = _fenetre.CheckedListBoxPubs
            Dim position As Long = m.LParam.ToInt64()
            Dim point As New Drawing.Point(CShort(position And &HFFFF), CShort((position >> 16) And &HFFFF))
            Dim i As Integer = liste.IndexFromPoint(point)
            ' La case est le carre au debut de la ligne.
            Dim surLaCase As Boolean = i >= 0 AndAlso i < liste.Items.Count AndAlso point.X < liste.GetItemRectangle(i).X + liste.ItemHeight
            If message <> BoutonRelache Then
                _ligne = If(surLaCase, i, -1)
                _fenetre._caseChangee = False
            End If
            _fenetre._clicSurLesHeures = Not surLaCase
            Try
                MyBase.WndProc(m)
            Finally
                _fenetre._clicSurLesHeures = False
            End Try
            ' Premier clic sur la case d'une ligne pas encore choisie : Windows ne fait que la choisir.
            If message = BoutonRelache Then
                If surLaCase AndAlso i = _ligne AndAlso Not _fenetre._caseChangee Then liste.SetItemChecked(i, Not liste.GetItemChecked(i))
                _ligne = -1
            End If
        End Sub

    End Class

End Class
