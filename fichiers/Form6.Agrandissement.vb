Imports System.Windows.Forms

' Apercu agrandissable (03/12/2026) : agrandir la fenetre agrandit TOUT son contenu, et un double clic sur l'image la met en plein ecran
' (nouveau double clic, ou Echap : retour). La disposition de reference est celle du Concepteur, relevee a l'affichage de la fenetre.
Partial Public Class Form6

    Private Class PlaceDOrigine
        Public Zone As Rectangle
        Public Police As Font
    End Class

    Private ReadOnly _origine As New Dictionary(Of Control, PlaceDOrigine)
    Private ReadOnly _polices As New Dictionary(Of String, Font)
    Private _tailleDOrigine As Size
    Private _derniereTaille As Size
    Private _pleinEcran As Boolean
    Private _avantPleinEcran As Rectangle
    Private _etatAvant As FormWindowState
    Private _bordureAvant As FormBorderStyle

    Public Sub New()
        InitializeComponent()
        Try
            ' A dire AVANT la premiere lecture (voir Form12) : sinon la fenetre video de VLC garde la souris et le double clic n'arrive pas.
            VlcControl1.Video.IsMouseInputEnabled = False
            VlcControl1.Video.IsKeyInputEnabled = False
        Catch ex As Exception
            DiagLog("Apercu : souris de VLC non desactivee (" & ex.Message & ")")
        End Try
    End Sub

    Private Sub Form6_ReleverLaDisposition(sender As Object, e As EventArgs) Handles MyBase.Shown
        If _origine.Count > 0 Then Exit Sub
        ' La hauteur voulue vient du contenu : sur un petit ecran Windows a pu raccourcir la fenetre.
        _tailleDOrigine = New Size(ClientSize.Width, Math.Max(ClientSize.Height, Button3.Bottom + 8))
        _derniereTaille = ClientSize
        Relever(Me)
        RentrerDansLEcran(Screen.FromControl(Me).WorkingArea)
    End Sub

    ' Echelle la plus grande qui tient dans la zone utile de l'ecran (barre des taches exclue).
    Private Function EchelleMaximale(zone As Rectangle) As Double
        Return Math.Min((zone.Width - (Width - ClientSize.Width)) / CDbl(_tailleDOrigine.Width), (zone.Height - (Height - ClientSize.Height)) / CDbl(_tailleDOrigine.Height))
    End Function

    ' Ecran « normal » plus bas que la fenetre (1080 lignes avec un affichage a 125 ou 150 %, portable...) : tout est reduit pour que OK reste visible.
    Private Sub RentrerDansLEcran(zone As Rectangle)
        Dim echelle As Double = EchelleMaximale(zone)
        If echelle >= 1 Then Exit Sub
        ClientSize = New Size(CInt(Math.Floor(_tailleDOrigine.Width * echelle)), CInt(Math.Floor(_tailleDOrigine.Height * echelle)))
        _derniereTaille = ClientSize
        Redisposer()
        Location = New Point(zone.Left + Math.Max(0, (zone.Width - Width) \ 2), zone.Top + Math.Max(0, (zone.Height - Height) \ 2))
        DiagLog("Apercu reduit a " & CInt(echelle * 100) & " % pour tenir dans l'ecran (" & zone.Width & "x" & zone.Height & ")")
    End Sub

    Private Sub Relever(parent As Control)
        For Each c As Control In parent.Controls
            _origine(c) = New PlaceDOrigine With {.Zone = c.Bounds, .Police = c.Font}
            If c IsNot VlcControl1 Then Relever(c)
        Next
    End Sub

    ' Les controles que Windows compose lui-meme (listes, champs) ne sont pas parcourus : seuls ceux releves sont deplaces.
    Private Sub Poser(c As Control, echelle As Double, decalage As Integer)
        Dim o As PlaceDOrigine = Nothing
        If Not _origine.TryGetValue(c, o) Then Exit Sub
        If c IsNot VlcControl1 Then
            Dim police As Font = PoliceAgrandie(o.Police, echelle)
            If Not c.Font.Equals(police) Then c.Font = police
        End If
        c.SetBounds(decalage + CInt(o.Zone.X * echelle), CInt(o.Zone.Y * echelle), CInt(o.Zone.Width * echelle), CInt(o.Zone.Height * echelle))
    End Sub

    Private Function PoliceAgrandie(origine As Font, echelle As Double) As Font
        Dim taille As Single = CSng(Math.Round(origine.Size * echelle * 4) / 4)
        If Math.Abs(taille - origine.Size) < 0.2 Then Return origine
        Dim cle As String = origine.FontFamily.Name & "|" & taille.ToString() & "|" & CInt(origine.Style) & "|" & CInt(origine.Unit)
        Dim police As Font = Nothing
        If Not _polices.TryGetValue(cle, police) Then
            police = New Font(origine.FontFamily, taille, origine.Style, origine.Unit)
            _polices(cle) = police
        End If
        Return police
    End Function

    Private Sub PoserAvecSonContenu(c As Control, echelle As Double, decalage As Integer)
        Poser(c, echelle, decalage)
        If c Is VlcControl1 Then Exit Sub
        For Each enfant As Control In c.Controls
            PoserAvecSonContenu(enfant, echelle, 0)
        Next
    End Sub

    ''' <summary>Remet chaque element a sa place pour la taille actuelle de la fenetre.</summary>
    Private Sub Redisposer()
        If _origine.Count = 0 OrElse WindowState = FormWindowState.Minimized OrElse ClientSize.Width < 50 OrElse ClientSize.Height < 50 Then Exit Sub
        SuspendLayout()
        Try
            If _pleinEcran Then
                DisposerEnPleinEcran()
            Else
                Dim echelle As Double = Math.Min(ClientSize.Width / CDbl(_tailleDOrigine.Width), ClientSize.Height / CDbl(_tailleDOrigine.Height))
                Dim decalage As Integer = CInt((ClientSize.Width - _tailleDOrigine.Width * echelle) / 2)
                For Each c As Control In Controls
                    PoserAvecSonContenu(c, echelle, decalage)
                Next
            End If
        Finally
            ResumeLayout()
        End Try
        _listeMontree = Nothing          ' (la largeur des colonnes de la liste des pubs depend de la police)
    End Sub

    ' L'image sur tout l'ecran, la barre de lecture (curseur, pause, volume) en bas.
    Private Sub DisposerEnPleinEcran()
        Dim barre As PlaceDOrigine = Nothing
        If Not _origine.TryGetValue(GroupBox2, barre) Then Exit Sub
        Dim echelle As Double = Math.Max(1.0, Math.Min(2.0, ClientSize.Width / CDbl(barre.Zone.Width)))
        Dim hauteur As Integer = CInt(barre.Zone.Height * echelle)
        VlcControl1.SetBounds(0, 0, ClientSize.Width, ClientSize.Height - hauteur)
        GroupBox2.SetBounds(0, ClientSize.Height - hauteur, ClientSize.Width, hauteur)
        Dim marge As Integer = CInt((ClientSize.Width - barre.Zone.Width * echelle) / 2)
        For Each c As Control In GroupBox2.Controls
            Poser(c, echelle, marge)
        Next
        VlcControl1.BringToFront()
        GroupBox2.BringToFront()
    End Sub

    Private Sub Form6_Agrandie(sender As Object, e As EventArgs) Handles MyBase.Resize
        Redisposer()
    End Sub

    ' Bord tire dans un seul sens : l'autre suit, pour que tout grandisse sans bandes vides (dans la limite de l'ecran).
    Private Sub Form6_GarderLesProportions(sender As Object, e As EventArgs) Handles MyBase.ResizeEnd
        If _origine.Count = 0 OrElse _pleinEcran OrElse WindowState <> FormWindowState.Normal Then Exit Sub
        Dim enLargeur As Integer = Math.Abs(ClientSize.Width - _derniereTaille.Width)
        Dim enHauteur As Integer = Math.Abs(ClientSize.Height - _derniereTaille.Height)
        If enLargeur = 0 AndAlso enHauteur = 0 Then Exit Sub          ' (fenetre seulement deplacee)
        Dim echelle As Double = If(enLargeur >= enHauteur, ClientSize.Width / CDbl(_tailleDOrigine.Width), ClientSize.Height / CDbl(_tailleDOrigine.Height))
        Dim zone As Rectangle = Screen.FromControl(Me).WorkingArea
        Dim maximum As Double = EchelleMaximale(zone)
        echelle = Math.Max(Math.Min(0.7, maximum), Math.Min(echelle, maximum))
        ClientSize = New Size(CInt(_tailleDOrigine.Width * echelle), CInt(_tailleDOrigine.Height * echelle))
        _derniereTaille = ClientSize
        Location = New Point(Math.Max(zone.Left, Math.Min(Left, zone.Right - Width)), Math.Max(zone.Top, Math.Min(Top, zone.Bottom - Height)))
    End Sub

    Private Sub VlcControl1_DoubleClic(sender As Object, e As EventArgs) Handles VlcControl1.DoubleClick
        BasculerLePleinEcran()
    End Sub

    Private Sub BasculerLePleinEcran()
        If _origine.Count = 0 Then Exit Sub
        If Not _pleinEcran Then
            _etatAvant = WindowState
            _bordureAvant = FormBorderStyle
            _avantPleinEcran = If(WindowState = FormWindowState.Normal, Bounds, RestoreBounds)
            Dim ecran As Rectangle = Screen.FromControl(Me).Bounds
            _pleinEcran = True
            WindowState = FormWindowState.Normal
            FormBorderStyle = FormBorderStyle.None
            Bounds = ecran
        Else
            _pleinEcran = False
            FormBorderStyle = _bordureAvant
            Bounds = _avantPleinEcran
            WindowState = _etatAvant
        End If
        Redisposer()
    End Sub

    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If keyData = Keys.Escape AndAlso MaskedTextBoxPosition.Focused Then          ' (heure en cours de saisie : abandon)
            Button6.Focus()
            Return True
        End If
        If keyData = Keys.Escape AndAlso _pleinEcran Then
            BasculerLePleinEcran()
            Return True
        End If
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

End Class
