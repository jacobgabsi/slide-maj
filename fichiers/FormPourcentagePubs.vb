Option Strict On
Option Explicit On

Imports System.Drawing.Drawing2D
Imports System.Runtime.InteropServices

''' <summary>
''' Petit pourcentage en haut a gauche de l'image de Slide pendant qu'une recherche de publicites tourne (03/12/2026 : « affiche-moi un petit pourcentage
''' en haut a gauche de l'ecran pour me montrer que tu es en train de travailler »). Meme apparence que la pastille de la normalisation reduite
''' (« tu peux t'inspirer »), avec « Pubs » devant le chiffre. Jamais le clavier, les clics la traversent ; elle reste devant l'image mais passe
''' derriere les reglages et les autres programmes.
''' </summary>
Public Class FormPourcentagePubs

    Private Shared _horloge As System.Windows.Forms.Timer
    Private Shared _affichee As FormPourcentagePubs

    Private _texte As String = ""
    Private _pourcent As Integer = -1

    <DllImport("dwmapi.dll")>
    Private Shared Function DwmSetWindowAttribute(hwnd As IntPtr, attribut As Integer, ByRef valeur As Integer, taille As Integer) As Integer
    End Function

    <DllImport("user32.dll")>
    Private Shared Function GetWindowLong(hwnd As IntPtr, index As Integer) As Integer
    End Function

    <DllImport("user32.dll")>
    Private Shared Function SetWindowLong(hwnd As IntPtr, index As Integer, valeur As Integer) As Integer
    End Function

    ''' <summary>Les clics traversent la pastille (comme avant), sauf pour « REC » : un clic dessus montre les infos de l'enregistrement pendant 10 secondes (08/12/2026).</summary>
    Private Sub ClicsTraversent(traversent As Boolean)
        Try
            If Not IsHandleCreated Then Exit Sub
            Const GWL_EXSTYLE As Integer = -20
            Const WS_EX_TRANSPARENT As Integer = &H20
            Dim actuel As Integer = GetWindowLong(Handle, GWL_EXSTYLE)
            Dim voulu As Integer = If(traversent, actuel Or WS_EX_TRANSPARENT, actuel And Not WS_EX_TRANSPARENT)
            If voulu <> actuel Then SetWindowLong(Handle, GWL_EXSTYLE, voulu)
            Cursor = If(traversent, Cursors.Default, Cursors.Hand)
        Catch ex As Exception
        End Try
    End Sub

    Protected Overrides Sub OnMouseClick(e As MouseEventArgs)
        MyBase.OnMouseClick(e)
        If e.Button <> MouseButtons.Left Then Return
        If _conversionMasquee Then
            ConvertirSansPub.Rouvrir()          ' (10/12/2026 : un clic sur « Pubs % » fait revenir la fenetre de conversion masquee)
        ElseIf _texte = DetectionPubs.TexteEnDirect Then
            EnregistrementTV.MontrerLesInfos()
        End If
    End Sub

    Private _conversionMasquee As Boolean

    ''' <summary>Badge « REC » : ni contour ni ombre de Windows (08/12/2026).</summary>
    Private Sub SansContourNiOmbre(actif As Boolean)
        Try
            If Not IsHandleCreated Then Exit Sub
            Dim couleurAucune As Integer = If(actif, &HFFFFFFFE, &HFFFFFFFF)          ' (DWMWA_COLOR_NONE ; DWMWA_COLOR_DEFAULT)
            DwmSetWindowAttribute(Handle, 34, couleurAucune, 4)          ' DWMWA_BORDER_COLOR
            Dim rendu As Integer = If(actif, 1, 0)                       ' DWMNCRP_DISABLED : plus d'ombre ; 0 = comme Windows veut
            DwmSetWindowAttribute(Handle, 2, rendu, 4)                   ' DWMWA_NCRENDERING_POLICY
        Catch ex As Exception
        End Try
    End Sub

    Private Function Px(valeur As Single) As Integer
        Return CInt(Math.Round(valeur * DeviceDpi / 96.0F))
    End Function

    Private Sub FormPourcentagePubs_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        Try
            Dim arrondi As Integer = 1          ' (pas de coins arrondis de Windows : la pastille est dessinee par Slide)
            DwmSetWindowAttribute(Handle, 33, arrondi, 4)
        Catch ex As Exception
        End Try
    End Sub

    ' ---- Dessin en transparence par pixel (UpdateLayeredWindow, 08/12/2026) : le badge REC n'a rien derriere, bords lisses a la resolution de l'ecran. ----
    <StructLayout(LayoutKind.Sequential)>
    Private Structure MelangeAlpha
        Friend Operation As Byte
        Friend Drapeaux As Byte
        Friend AlphaConstant As Byte
        Friend Format As Byte
    End Structure

    <DllImport("user32.dll", SetLastError:=True)>
    Private Shared Function UpdateLayeredWindow(hwnd As IntPtr, hdcDst As IntPtr, ByRef ptDst As Point, ByRef taille As Size, hdcSrc As IntPtr, ByRef ptSrc As Point, cle As Integer, ByRef melange As MelangeAlpha, drapeaux As Integer) As Boolean
    End Function

    <DllImport("user32.dll")>
    Private Shared Function GetDC(hwnd As IntPtr) As IntPtr
    End Function

    <DllImport("user32.dll")>
    Private Shared Function ReleaseDC(hwnd As IntPtr, hdc As IntPtr) As Integer
    End Function

    <DllImport("gdi32.dll")>
    Private Shared Function CreateCompatibleDC(hdc As IntPtr) As IntPtr
    End Function

    <DllImport("gdi32.dll")>
    Private Shared Function SelectObject(hdc As IntPtr, objet As IntPtr) As IntPtr
    End Function

    <DllImport("gdi32.dll")>
    Private Shared Function DeleteObject(objet As IntPtr) As Boolean
    End Function

    <DllImport("gdi32.dll")>
    Private Shared Function DeleteDC(hdc As IntPtr) As Boolean
    End Function

    ''' <summary>Dessine le badge dans une image avec transparence et l'envoie a la fenetre.</summary>
    Private Sub Redessiner()
        Try
            If Not IsHandleCreated OrElse IsDisposed OrElse Width <= 0 OrElse Height <= 0 Then Return
            Dim rec As Boolean = (_texte = DetectionPubs.TexteEnDirect)
            Using image As New Bitmap(Width, Height, Imaging.PixelFormat.Format32bppPArgb)
                Using g As Graphics = Graphics.FromImage(image)
                    g.SmoothingMode = SmoothingMode.AntiAlias
                    g.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAliasGridFit
                    g.Clear(Color.Transparent)
                    If rec Then PeindreRec(g) Else PeindrePastille(g)
                End Using
                Dim ecran As IntPtr = GetDC(IntPtr.Zero)
                Dim memoire As IntPtr = CreateCompatibleDC(ecran)
                Dim bitmapGdi As IntPtr = image.GetHbitmap(Color.FromArgb(0))
                Dim ancien As IntPtr = SelectObject(memoire, bitmapGdi)
                Try
                    Dim position As Point = Location
                    Dim taille As Size = Size
                    Dim origine As New Point(0, 0)
                    Dim melange As New MelangeAlpha With {.Operation = 0, .Drapeaux = 0, .AlphaConstant = If(rec, CByte(255), CByte(242)), .Format = 1}          ' AC_SRC_OVER, AC_SRC_ALPHA
                    UpdateLayeredWindow(Handle, ecran, position, taille, memoire, origine, 0, melange, 2)          ' ULW_ALPHA
                Finally
                    SelectObject(memoire, ancien)
                    DeleteObject(bitmapGdi)
                    DeleteDC(memoire)
                    ReleaseDC(IntPtr.Zero, ecran)
                End Try
            End Using
        Catch ex As Exception
            DiagLog("Pubs : badge non dessine : " & ex.Message)
        End Try
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Redessiner()
    End Sub

    Protected Overrides Sub OnPaintBackground(e As PaintEventArgs)
    End Sub

    Private Sub PeindrePastille(g As Graphics)
        Dim r As Single = Px(8)
        Using chemin As New GraphicsPath(), fond As New SolidBrush(Color.FromArgb(28, 28, 30))
            Dim w As Single = Width - 1, h As Single = Height - 1
            chemin.AddArc(0, 0, 2 * r, 2 * r, 180, 90)
            chemin.AddArc(w - 2 * r, 0, 2 * r, 2 * r, 270, 90)
            chemin.AddArc(w - 2 * r, h - 2 * r, 2 * r, 2 * r, 0, 90)
            chemin.AddArc(0, h - 2 * r, 2 * r, 2 * r, 90, 90)
            chemin.CloseFigure()
            g.FillPath(fond, chemin)
        End Using
        Using police As New Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point),
              pinceau As New SolidBrush(Color.FromArgb(245, 245, 247)),
              centre As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
            Dim decal As Integer = If(_avecPoint, Px(18), 0)
            g.DrawString(_texte, police, pinceau, New Rectangle(decal, 0, ClientSize.Width - decal, ClientSize.Height - Px(3)), centre)
            If _avecPoint AndAlso _pointAllume Then
                Using rouge As New SolidBrush(Color.FromArgb(255, 59, 48))
                    g.FillEllipse(rouge, Px(9), (ClientSize.Height - Px(3) - Px(9)) / 2.0F, Px(9), Px(9))
                End Using
            End If
        End Using
        If _pourcent < 0 Then Return          ' (enregistrement en cours : pas de pourcentage)
        Dim piste As New Rectangle(Px(8), ClientSize.Height - Px(6), ClientSize.Width - Px(16), Px(3))
        Using fond As New SolidBrush(Color.FromArgb(52, 52, 56))
            g.FillRectangle(fond, piste)
        End Using
        Using accent As New SolidBrush(Color.FromArgb(10, 132, 255))
            g.FillRectangle(accent, piste.Left, piste.Top, CInt(piste.Width * _pourcent / 100), piste.Height)
        End Using
    End Sub

    ' Enregistrement en cours dont les pubs sont coupees en direct (08/12/2026) : plus de texte « Pubs en direct », un « REC » avec un point rouge qui clignote
    ' et un petit logo « PUB » barre (sans pub).
    Private Shared _clignotant As System.Windows.Forms.Timer
    Private Shared _pointAllume As Boolean = True
    Private Shared _dernierEtat As String = ""
    Private _avecPoint As Boolean          ' (un enregistrement tourne pendant qu'une recherche de pubs s'affiche : seul le point rouge est ajoute a la pastille)

    ' Taille de l'affichage « REC » : proportionnelle a la hauteur de la fenetre de Slide (4 % : divisee par 3 le 08/12/2026), tout le dessin en depend (une unite = 1/30 de la hauteur).
    Private _hauteurRec As Integer = 30

    Private Shared Function HauteurRecPour(slide As Form3, dpi As Integer) As Integer
        Return Math.Max(8 * dpi \ 96, CInt(slide.ClientSize.Height * 0.04))
    End Function

    Private Sub PeindreRec(g As Graphics)

        Dim haut As Integer = ClientSize.Height
        Dim u As Single = haut / 30.0F
        Dim d As Single = 12 * u
        Dim ecart As Single = 6 * u
        Using police As New Font("Segoe UI", 14.0F * u, FontStyle.Regular, GraphicsUnit.Pixel),
              pinceau As New SolidBrush(Color.Black),
              format As New StringFormat(StringFormat.GenericTypographic) With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center}
            ' Point + « REC » forment un groupe, centre dans la pastille (le texte mesure sans les marges de Windows).
            Dim largeurTexte As Single = LargeurTexteRec(g, police)
            Dim x0 As Single = (ClientSize.Width - (d + ecart + largeurTexte)) / 2.0F
            If _pointAllume Then
                Using rouge As New SolidBrush(Color.FromArgb(255, 59, 48))
                    g.FillEllipse(rouge, x0, (haut - d) / 2.0F, d, d)
                End Using
            End If
            g.DrawString("REC", police, pinceau, New RectangleF(x0 + d + ecart, 0, largeurTexte + 2 * u, haut), format)
        End Using
    End Sub

    Private Shared Function LargeurTexteRec(g As Graphics, police As Font) As Single
        Using f As New StringFormat(StringFormat.GenericTypographic)
            Return g.MeasureString("REC", police, PointF.Empty, f).Width
        End Using
    End Function

    ''' <summary>Fil de l'ecran : regarde chaque seconde s'il y a une recherche.</summary>
    Friend Shared Sub Surveiller()
        If _horloge IsNot Nothing Then Return
        _horloge = New System.Windows.Forms.Timer With {.Interval = 1000}
        AddHandler _horloge.Tick, Sub(s As Object, e As EventArgs) Actualiser()
        _horloge.Start()
        _clignotant = New System.Windows.Forms.Timer With {.Interval = 1000}          ' (point allume 1 s, eteint 1 s : 08/12/2026)
        AddHandler _clignotant.Tick, Sub(s As Object, e As EventArgs)
                                         _pointAllume = Not _pointAllume
                                         If _affichee IsNot Nothing AndAlso Not _affichee.IsDisposed AndAlso _affichee.Visible AndAlso (_affichee._texte = DetectionPubs.TexteEnDirect OrElse _affichee._avecPoint) Then _affichee.Redessiner()
                                     End Sub
        _clignotant.Start()
    End Sub

    Friend Shared Sub Actualiser()
        Try
            Dim pourcent As Integer
            Dim texte As String = DetectionPubs.TextePourLEcran(pourcent)
            ' Une conversion masquee passe en premier, aussi pendant l'ecriture de la copie (aucune recherche ne tourne alors).
            Dim masquee As SuiviConversion = ConvertirSansPub.ConversionMasquee()
            If masquee IsNot Nothing Then
                pourcent = Math.Max(0, masquee.Pourcent())
                texte = "Pubs " & pourcent & " %"
            End If
            Dim slide As Form3 = Application.OpenForms.OfType(Of Form3)().FirstOrDefault()
            Dim etat As String = "texte=" & texte & " ; enregistrements=" & EnregistrementTV.NombreEnCours() & " ; Slide " & If(slide Is Nothing, "absent", If(slide.Visible, If(slide.WindowState = FormWindowState.Minimized, "reduit", "visible"), "cache"))
            If etat <> _dernierEtat Then
                _dernierEtat = etat
                DiagLog("Pastille REC : " & etat)          ' (journal : pourquoi le point rouge est montre ou non)
            End If
            If texte = "" OrElse slide Is Nothing OrElse Not slide.Visible OrElse slide.WindowState = FormWindowState.Minimized Then
                If _affichee IsNot Nothing AndAlso Not _affichee.IsDisposed AndAlso _affichee.Visible Then _affichee.Hide()
                Return
            End If
            If _affichee Is Nothing OrElse _affichee.IsDisposed Then _affichee = New FormPourcentagePubs()
            _affichee._conversionMasquee = (masquee IsNot Nothing)
            _affichee.Montrer(texte, pourcent, slide)
        Catch ex As Exception
            DiagLog("Pubs : pourcentage non affiche : " & ex.Message)
        End Try
    End Sub

    Private Sub Montrer(texte As String, pourcent As Integer, slide As Form3)
        Dim hauteurRec As Integer = HauteurRecPour(slide, DeviceDpi)
        Dim avecPoint As Boolean = (texte <> DetectionPubs.TexteEnDirect) AndAlso EnregistrementTV.EnregistrementAvecPubsCoupees()
        If _texte <> texte OrElse _pourcent <> pourcent OrElse _avecPoint <> avecPoint OrElse Not Visible OrElse (texte = DetectionPubs.TexteEnDirect AndAlso _hauteurRec <> hauteurRec) Then
            _texte = texte
            _pourcent = pourcent
            _avecPoint = avecPoint
            _hauteurRec = hauteurRec
            If texte = DetectionPubs.TexteEnDirect Then
                Dim u As Single = hauteurRec / 30.0F
                Dim largeur As Integer
                Using police As New Font("Segoe UI", 14.0F * u, FontStyle.Regular, GraphicsUnit.Pixel),
                      g As Graphics = Graphics.FromHwnd(IntPtr.Zero)
                    largeur = CInt(Math.Ceiling(2 * 10 * u + 12 * u + 6 * u + LargeurTexteRec(g, police)))
                End Using
                ClientSize = New Size(largeur, hauteurRec)
            Else
                Dim largeur As Integer
                Using police As New Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point)
                    largeur = TextRenderer.MeasureText(texte, police).Width + Px(16) + If(avecPoint, Px(18), 0)
                End Using
                ClientSize = New Size(Math.Max(Px(70), largeur), Px(30))
            End If
            Redessiner()
        End If
        Dim zone As Rectangle = slide.RectangleToScreen(slide.ClientRectangle)
        Dim marge As Integer = 12 * DeviceDpi \ 96
        Dim p As New Point(zone.Left + marge, zone.Top + marge)
        ' La pastille de la normalisation est au meme endroit : on se met dessous.
        For Each f As Form In Application.OpenForms
            If TypeOf f Is FormProgression AndAlso f.Visible AndAlso f.Bounds.IntersectsWith(New Rectangle(p, Size)) Then p.Y = f.Bottom + marge \ 2
        Next
        If Location <> p Then Location = p
        If Not Visible Then Show()          ' (sans prendre le clavier : ShowWithoutActivation)
        ClicsTraversent(texte <> DetectionPubs.TexteEnDirect AndAlso Not _conversionMasquee)
        SansContourNiOmbre(texte = DetectionPubs.TexteEnDirect)
        Ranger()
    End Sub

    Private Sub Ranger()
        Dim reglages As Form = Nothing
        For Each f As Form In Application.OpenForms
            If (TypeOf f Is Form4 OrElse TypeOf f Is Form6) AndAlso f.Visible AndAlso f.WindowState <> FormWindowState.Minimized AndAlso CalqueWin32.EstDevantSlide(f.Handle) Then reglages = f : Exit For
        Next
        If reglages IsNot Nothing Then
            CalqueWin32.PlacerDerriere(Me, reglages.Handle)
        ElseIf Not CalqueWin32.SlideAuPremierPlan() Then
            CalqueWin32.PlacerAuDessusDeSlide(Me)          ' (un autre programme est devant Slide : elle passe derriere lui, avec Slide)
        Else
            CalqueWin32.DefinirPremierPlanSeul(Me, True)
        End If
    End Sub

    Protected Overrides ReadOnly Property ShowWithoutActivation As Boolean
        Get
            Return True
        End Get
    End Property

    Protected Overrides ReadOnly Property CreateParams As CreateParams
        Get
            Dim cp As CreateParams = MyBase.CreateParams
            If Not DesignMode Then cp.ExStyle = cp.ExStyle Or CalqueWin32.WS_EX_LAYERED Or CalqueWin32.WS_EX_TRANSPARENT Or CalqueWin32.WS_EX_NOACTIVATE Or CalqueWin32.WS_EX_TOOLWINDOW
            Return cp
        End Get
    End Property

End Class
