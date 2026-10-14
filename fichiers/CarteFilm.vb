Option Strict On
Option Explicit On

Imports System.Drawing.Drawing2D
Imports System.Drawing.Text
Imports System.Globalization
Imports System.Text.RegularExpressions

''' <summary>La carte montree avant un film (04/12/2026 : « peut-tu arranger l'affichage plus pro ») : chaine dans une pastille, titre, sous-titre, puis
''' la date de l'enregistrement et la duree en petit. Le nom d'un enregistrement TV (« 20261031 1749 - TF1 - 50' inside_ _L'actu_ (19_96) ») est
''' decoupe ; les autres titres sont ecrits tels quels. Une duree inconnue (23:59:59) n'est plus affichee.</summary>
Friend Module CarteFilm

    Friend Class Infos
        Public Chaine As String = ""
        Public Titre As String = ""
        Public SousTitre As String = ""
        Public Quand As String = ""
        Public Episode As String = ""
    End Class

    Private ReadOnly _francais As CultureInfo = CultureInfo.GetCultureInfo("fr-FR")
    Private ReadOnly _bleu As Color = Color.FromArgb(0, 122, 224)

    ''' <summary>Decoupe le nom d'un enregistrement TV ; un autre nom reste entier.</summary>
    Friend Function Decouper(nom As String) As Infos
        Dim infos As New Infos
        Dim texte As String = Regex.Replace(If(nom, "").Trim(), "\.(ts|mp4|mkv|avi|mov|m4v|mpg|mpeg|wmv|m2ts)$", "", RegexOptions.IgnoreCase)
        infos.Titre = texte
        Dim m As Match = Regex.Match(texte, "^(\d{8}) (\d{4}) - (.+?) - (.+)$")
        If Not m.Success Then Return infos
        Dim debut As Date
        If Not Date.TryParseExact(m.Groups(1).Value & m.Groups(2).Value, "yyyyMMddHHmm", CultureInfo.InvariantCulture, DateTimeStyles.None, debut) Then Return infos

        infos.Chaine = m.Groups(3).Value.Trim()
        infos.Quand = debut.ToString(If(debut.Year = Date.Now.Year, "dddd d MMMM", "dddd d MMMM yyyy"), _francais) & " à " & debut.ToString("HH:mm")
        infos.Quand = Char.ToUpper(infos.Quand(0), _francais) & infos.Quand.Substring(1)

        Dim reste As String = m.Groups(4).Value.Trim()
        Dim episode As Match = Regex.Match(reste, "\((\d+)[_/](\d+)\)")
        If episode.Success Then
            infos.Episode = "Épisode " & episode.Groups(1).Value & " / " & episode.Groups(2).Value
            reste = reste.Remove(episode.Index, episode.Length)
        End If
        ' « _ » : un signe interdit dans un nom de fichier (: " /). Le premier, suivi d'un espace, separe le titre du sous-titre.
        reste = reste.Trim(" "c, "_"c, "-"c)
        Dim coupe As Match = Regex.Match(reste, "_ +_?|_{2,}")
        If coupe.Success Then
            infos.Titre = Nettoyer(reste.Substring(0, coupe.Index))
            infos.SousTitre = Nettoyer(reste.Substring(coupe.Index + coupe.Length))
        Else
            infos.Titre = Nettoyer(reste)
        End If
        If infos.Titre = "" Then infos.Titre = texte
        Return infos
    End Function

    Private Function Nettoyer(t As String) As String
        Return Regex.Replace(t.Replace("_"c, " "c), "\s{2,}", " ").Trim(" "c, "-"c)
    End Function

    ''' <summary>« 1 h 32 », « 52 min », « 40 s » ; "" quand la duree est inconnue (vide, zero ou 23:59:59).</summary>
    Friend Function DureeLisible(duree As String) As String
        Dim t As TimeSpan
        If Not TimeSpan.TryParseExact(If(duree, "").Trim(), "hh\:mm\:ss", CultureInfo.InvariantCulture, t) Then Return ""
        If Not Connue(duree) Then Return ""
        If t.TotalMinutes < 1 Then Return t.Seconds & " s"
        Dim minutes As Integer = CInt(Math.Floor(t.TotalMinutes + 0.5))
        If minutes < 60 Then Return minutes & " min"
        Return (minutes \ 60) & " h " & (minutes Mod 60).ToString("00")
    End Function

    Friend Function Connue(duree As String) As Boolean
        Dim t As TimeSpan
        Return TimeSpan.TryParse(If(duree, "").Trim(), CultureInfo.InvariantCulture, t) AndAlso t.TotalSeconds >= 1 AndAlso t < New TimeSpan(23, 59, 59)
    End Function

    ''' <summary>La duree a montrer pour une ligne : celle de la ligne si elle est connue, sinon celle du fichier (« modifier la duree si tu la
    ''' connais »), pubs enlevees quand leur liste est prete (<paramref name="precision"/> le dit). Inchangee si rien n'est connu.</summary>
    Friend Function DureePourLaCarte(film As String, duree As String, reglages As String, ByRef precision As String) As String
        precision = ""
        Try
            Dim sansPubs As Boolean = If(reglages, "").IndexOf("!/SansPub:True", StringComparison.OrdinalIgnoreCase) >= 0
            If (Connue(duree) AndAlso Not sansPubs) OrElse Not DetectionPubs.Possible(film) OrElse DetectionPubs.EnDirect(film) Then Return duree
            Dim reelle As TimeSpan
            If Not TimeSpan.TryParse(If(Module2.GetDurationOK(film), ""), CultureInfo.InvariantCulture, reelle) OrElse reelle.TotalSeconds < 1 OrElse reelle.TotalHours >= 23 Then Return duree
            Dim total As String = reelle.ToString("hh\:mm\:ss", CultureInfo.InvariantCulture)
            Dim liste As List(Of CoupurePub) = If(sansPubs AndAlso Not DetectionPubs.EnRecherche(film), DetectionPubs.Coupures(film), Nothing)
            ' Pubs pas encore trouvees (recherche pas finie ou pas commencee) : le dire, au lieu de ne montrer qu'une duree (05/12/2026).
            If sansPubs AndAlso liste Is Nothing AndAlso (Not Connue(duree) OrElse Math.Abs(TimeSpan.Parse(duree.Trim(), CultureInfo.InvariantCulture).TotalSeconds - reelle.TotalSeconds) <= 60) Then
                precision = "     •     sans les pubs : pas encore calculé"
                Return total
            End If
            Dim otees As Double = If(liste Is Nothing, 0, liste.Where(Function(c) c.Sauter).Sum(Function(c) Math.Max(0, Math.Min(c.Fin, reelle.TotalSeconds) - c.Debut)))
            If otees < 1 OrElse otees >= reelle.TotalSeconds Then Return If(Connue(duree), duree, total)
            Dim sans As TimeSpan = reelle - TimeSpan.FromSeconds(otees)
            ' Duree de la ligne connue : les deux durees seulement si la ligne joue le film entier (avec ou sans ses pubs), pas un morceau choisi.
            If Connue(duree) Then
                Dim ligne As Double = TimeSpan.Parse(duree.Trim(), CultureInfo.InvariantCulture).TotalSeconds
                Dim marge As Double = 60 + 10 * liste.Count
                If Math.Abs(ligne - reelle.TotalSeconds) > marge AndAlso Math.Abs(ligne - sans.TotalSeconds) > marge Then Return duree
            End If
            ' (04/12/2026 : indiquer les deux, avec et sans les pubs)
            precision = "     •     " & DureeLisible(sans.ToString("hh\:mm\:ss", CultureInfo.InvariantCulture)) & " sans les pubs"
            Return total
        Catch ex As Exception
            DiagLog("Carte du film : duree inconnue (" & ex.Message & ")")
            Return duree
        End Try
    End Function

    ''' <summary>La carte a la taille de l'image. <paramref name="duree"/> : texte deja lisible, "" pour ne rien ecrire.</summary>
    Friend Function Dessiner(largeur As Integer, hauteur As Integer, nom As String, duree As String, genre As String) As Bitmap
        Dim infos As Infos = Decouper(nom)
        Dim image As New Bitmap(largeur, hauteur, Imaging.PixelFormat.Format32bppArgb)
        Using g As Graphics = Graphics.FromImage(image),
              format As New StringFormat(StringFormat.GenericTypographic) With {.Alignment = StringAlignment.Center, .Trimming = StringTrimming.EllipsisWord},
              gras As New FontFamily("Segoe UI"),
              grasTitre As New FontFamily("Segoe UI Semibold"),
              fin As New FontFamily("Segoe UI Semilight")
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit

            Using fond As New LinearGradientBrush(New Rectangle(0, 0, largeur, hauteur), Color.FromArgb(28, 30, 38), Color.FromArgb(4, 4, 6), LinearGradientMode.Vertical)
                g.FillRectangle(fond, 0, 0, largeur, hauteur)
            End Using

            Dim large As Single = 0.8F * largeur
            Dim unite As Single = Math.Min(hauteur, largeur * 0.5625F)          ' (image haute et etroite : le texte suit la largeur)

            ' La pastille : la chaine de l'enregistrement, sinon le genre (FILM, IPTV).
            Dim pastille As String = If(infos.Chaine <> "", infos.Chaine, If(genre, "").Trim()).ToUpper(_francais)
            Using policePastille As New Font(gras, 0.036F * unite, FontStyle.Bold, GraphicsUnit.Pixel),
                  policeTitre As Font = Ajuster(g, infos.Titre, grasTitre, 0.14F * unite, large, 2, format),
                  policeSousTitre As Font = Ajuster(g, infos.SousTitre, fin, 0.072F * unite, large, 2, format),
                  policeInfos As New Font(fin, 0.043F * unite, FontStyle.Regular, GraphicsUnit.Pixel)

                Dim ligne As String = String.Join(vbLf, {String.Join("     •     ", {infos.Quand, infos.Episode}.Where(Function(s) s <> "")), If(duree, "")}.Where(Function(s) s <> ""))
                Dim hPastille As Single = If(pastille = "", 0, policePastille.GetHeight(g) * 1.55F)
                Dim hTitre As Single = Hauteur_(g, infos.Titre, policeTitre, large, 2, format)
                Dim hSous As Single = If(infos.SousTitre = "", 0, Hauteur_(g, infos.SousTitre, policeSousTitre, large, 2, format))
                Dim hInfos As Single = If(ligne = "", 0, policeInfos.GetHeight(g) * 1.15F * ligne.Split(CChar(vbLf)).Length)
                Dim espace As Single = 0.035F * unite
                Dim total As Single = hTitre + If(hPastille > 0, hPastille + espace, 0) + If(hSous > 0, hSous + espace * 0.3F, 0) +
                                      If(hInfos > 0, hInfos + espace * 2.6F, 0)
                Dim y As Single = (hauteur - total) / 2.0F
                Dim x As Single = (largeur - large) / 2.0F

                If hPastille > 0 Then
                    Dim w As Single = g.MeasureString(pastille, policePastille, New PointF(0, 0), format).Width + hPastille * 1.1F
                    Dim cadre As New RectangleF((largeur - w) / 2.0F, y, w, hPastille)
                    Using chemin As GraphicsPath = Arrondi(cadre, hPastille / 4.0F), bleu As New SolidBrush(_bleu), blanc As New SolidBrush(Color.White),
                          centre As New StringFormat(format) With {.LineAlignment = StringAlignment.Center}
                        g.FillPath(bleu, chemin)
                        g.DrawString(pastille, policePastille, blanc, cadre, centre)
                    End Using
                    y += hPastille + espace
                End If

                Using blanc As New SolidBrush(Color.FromArgb(246, 246, 248))
                    g.DrawString(infos.Titre, policeTitre, blanc, New RectangleF(x, y, large, hTitre + 1), format)
                End Using
                y += hTitre

                If hSous > 0 Then
                    y += espace * 0.3F
                    Using clair As New SolidBrush(Color.FromArgb(188, 192, 204))
                        g.DrawString(infos.SousTitre, policeSousTitre, clair, New RectangleF(x, y, large, hSous + 1), format)
                    End Using
                    y += hSous
                End If

                If hInfos > 0 Then
                    y += espace * 1.3F
                    Dim trait As Single = 0.07F * largeur
                    Using bleu As New SolidBrush(_bleu)
                        g.FillRectangle(bleu, (largeur - trait) / 2.0F, y, trait, Math.Max(2.0F, 0.004F * unite))
                    End Using
                    y += espace * 1.3F
                    Using gris As New SolidBrush(Color.FromArgb(150, 154, 168))
                        g.DrawString(ligne, policeInfos, gris, New RectangleF(0, y, largeur, hInfos * 1.2F), format)
                    End Using
                End If
            End Using
        End Using
        Return image
    End Function

    ' La plus grande taille (a partir de « depart ») ou le texte tient en « lignes » lignes sans couper un mot.
    Private Function Ajuster(g As Graphics, texte As String, famille As FontFamily, depart As Single, large As Single, lignes As Integer, format As StringFormat) As Font
        Dim taille As Single = Math.Max(12.0F, depart)
        Do
            Dim police As New Font(famille, taille, FontStyle.Regular, GraphicsUnit.Pixel)
            Dim motsEntiers As Boolean = If(texte, "").Split(" "c).All(Function(mot) g.MeasureString(mot, police, New PointF(0, 0), format).Width <= large)
            Dim haut As Single = g.MeasureString(If(texte, ""), police, CInt(large), format).Height
            If (motsEntiers AndAlso haut <= police.GetHeight(g) * (lignes + 0.4F)) OrElse taille <= 14.0F Then Return police
            police.Dispose()
            taille *= 0.92F
        Loop
    End Function

    Private Function Hauteur_(g As Graphics, texte As String, police As Font, large As Single, lignes As Integer, format As StringFormat) As Single
        Return Math.Min(g.MeasureString(texte, police, CInt(large), format).Height, police.GetHeight(g) * lignes)
    End Function

    Private Function Arrondi(r As RectangleF, rayon As Single) As GraphicsPath
        Dim chemin As New GraphicsPath
        Dim d As Single = rayon * 2.0F
        chemin.AddArc(r.X, r.Y, d, d, 180, 90)
        chemin.AddArc(r.Right - d, r.Y, d, d, 270, 90)
        chemin.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
        chemin.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
        chemin.CloseFigure()
        Return chemin
    End Function

End Module
