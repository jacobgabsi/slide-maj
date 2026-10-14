Option Strict On
Option Explicit On

''' <summary>Ce que la recherche du logo a vu, pour savoir comment utiliser les reperes.</summary>
Friend Class InfosLogo
    Public Temps As List(Of Double)
    Public Present As Boolean()          ' logo vu (lisse), meme rang que Temps
    Public EnHaut As Boolean             ' un vrai logo de chaine (coin du haut) ; sinon on regarde un film
End Class

''' <summary>
''' Le REPERE de la chaine (30/12/2026) : un film n'a pas de logo, mais la chaine montre la meme image animee au debut et a la fin de chaque coupure
''' (ecran « PUB » de TF1, ecran rose de W9...). Il est appris TOUT SEUL : deux secondes d'images qui reviennent a l'identique et qui encadrent au moins
''' deux passages ressemblant a de la pub. La chaine le repasse parfois AU MILIEU des pubs : les passages proches forment une seule coupure, du premier
''' au dernier. Un repere appris est garde par chaine, sur ce PC, pour les enregistrements qui n'ont qu'une coupure.
''' </summary>
Friend Module ReperesPubs

    Private Const Largeur As Integer = 32
    Private Const Hauteur As Integer = 18
    Private Const Taille As Integer = Largeur * Hauteur * 3          ' une image en couleurs, 2 par seconde
    Private Const ParSeconde As Integer = 2
    Private Const Longueur As Integer = 4                           ' images d'un repere (2 secondes)
    Private Const Ressemble As Integer = 5                          ' ecart moyen admis par point
    Private Const DansLaMemeCoupure As Double = 540                 ' deux passages plus proches que cela (secondes) sont de la meme coupure
    Private Const DureeAjoutee As Double = 3.5                      ' le repere lui-meme, a sauter apres son dernier passage

    Private Class Candidat
        Public Debut As Integer
        Public Coupures As List(Of Tuple(Of Double, Double))
        Public Seuls As List(Of Double)
        Public Score As Integer
    End Class

    ''' <summary>Ajoute a <paramref name="liste"/> (trouvee par le logo et les blancs) les coupures donnees par les reperes.
    ''' <paramref name="apprendre"/> = False (liste provisoire) : seuls les reperes deja connus de la chaine sont cherches.</summary>
    Friend Sub Completer(video As String, fichierImages As String, liste As List(Of CoupurePub), infos As InfosLogo,
                         silences As List(Of Double), apprendre As Boolean, arret As Threading.CancellationToken)
        Try
            Dim images As List(Of Byte()) = Lire(fichierImages)
            If images.Count < 1200 Then Return          ' (moins de 10 minutes : rien a apprendre)
            Dim chaine As String = NomDeChaine(video)
            Dim coupures As New List(Of Tuple(Of Double, Double))
            Dim seuls As New List(Of Double)

            ' 1) les reperes deja appris sur cette chaine
            For Each modele As Byte()() In Gardes(chaine)
                Dim occ As List(Of Integer) = Passages(images, modele)
                Dim c As Candidat = Grouper(occ)
                If c Is Nothing Then Continue For
                If c.Coupures.Count = 0 OrElse Not c.Coupures.All(Function(x) RessembleAUnePub(x, silences, infos)) Then Continue For
                Reunir(coupures, c.Coupures)
                seuls.AddRange(c.Seuls)
            Next

            ' 2) et celui de cet enregistrement : un repere appris n'est pas toujours reconnu a tous les bords (Hunger games, 30/12/2026)
            If apprendre Then
                Dim meilleur As Candidat = Decouvrir(images, silences, infos, arret)
                If meilleur IsNot Nothing Then
                    ' (garde seulement s'il apporte quelque chose que les reperes connus n'ont pas trouve)
                    If Not meilleur.Coupures.All(Function(n) coupures.Any(Function(x) Math.Abs(x.Item1 - n.Item1) < 5 AndAlso Math.Abs(x.Item2 - n.Item2) < 5)) Then
                        Garder(chaine, images.Skip(meilleur.Debut).Take(Longueur).ToArray())
                    End If
                    Reunir(coupures, meilleur.Coupures)
                    seuls.AddRange(meilleur.Seuls)
                End If
            End If
            ' (un passage Â« seul Â» pour un repere peut etre le bord d'une coupure pour un autre)
            seuls.RemoveAll(Function(s) coupures.Any(Function(x) s >= x.Item1 - 5 AndAlso s <= x.Item2 + 5))
            If coupures.Count = 0 Then Return

            Dim film As Boolean = infos Is Nothing OrElse Not infos.EnHaut
            For Each b As Tuple(Of Double, Double) In coupures
                Fondre(liste, b.Item1, b.Item2, film)
            Next
            ' Film : ce qui precede le premier repere (s'il est seul, dans les 8 premieres minutes) est la pub d'avant le film
            If film AndAlso seuls.Count > 0 AndAlso seuls.Min() < 480 Then Fondre(liste, 0, FinDAvantLeFilm(seuls.Min(), infos), False)
            liste.Sort(Function(x, y) x.Debut.CompareTo(y.Debut))
            DiagLog("Pubs : repere de chaine : " & String.Join(" ; ", coupures.Select(Function(b) CoupurePub.Heure(b.Item1) & "-" & CoupurePub.Heure(b.Item2))) &
                    If(film, " (film)", " (emission)") & " (" & video & ")")
        Catch ex As Exception
            If Not arret.IsCancellationRequested Then DiagLog("Pubs : repere non cherche (" & video & ") : " & ex.Message)
        End Try
    End Sub

    ' Apres le premier repere viennent encore parrainages, habillage et avertissement (Avatar : coupure a 0:47, film a 1:30, 31/12/2026). La mention
    ' qui reste en bas de l'image pendant le film (« -10 »...) apparait une vingtaine de secondes apres son debut : la pub finit 25 s avant elle.
    ' Sans cette mention, on s'arrete au repere comme avant.
    Private Function FinDAvantLeFilm(repere As Double, infos As InfosLogo) As Double
        Dim fin As Double = repere + DureeAjoutee
        If infos Is Nothing OrElse infos.Present Is Nothing Then Return fin
        Dim nb As Integer = Math.Min(infos.Present.Length, infos.Temps.Count)
        Dim depuis As Integer = -1
        For k As Integer = 0 To nb - 1
            If infos.Temps(k) <= repere OrElse Not infos.Present(k) Then depuis = -1 : Continue For
            If depuis < 0 Then depuis = k
            If infos.Temps(depuis) - repere > 180 Then Exit For          ' (trop loin : ce n'est pas le debut du film)
            If infos.Temps(k) - infos.Temps(depuis) >= 60 Then Return Math.Max(fin, infos.Temps(depuis) - AvanceDeLaMention)          ' (presente 60 s d'affilee)
        Next
        Return fin
    End Function

    Private Const AvanceDeLaMention As Double = 25

    ' Une coupure de repere remplace celles qu'elle recouvre.
    ' Film (pas de logo de chaine) : le repere donne les bords exacts (avec le seul pictogramme d'age, la reprise venait 7 a 10 s trop tard) ;
    ' une coupure qui deborde de plus de 2 minutes (generique compris...) garde sa longueur. Emission : on garde la plus large des deux (logo ou repere).
    Private Sub Fondre(liste As List(Of CoupurePub), a As Double, z As Double, film As Boolean)
        Dim debut As Double = a, fin As Double = z
        Dim dessus As List(Of CoupurePub) = liste.Where(Function(c) Math.Min(c.Fin, z) > Math.Max(c.Debut, a)).ToList()
        For Each c As CoupurePub In dessus.Where(Function(x) x.Sauter)
            If c.Debut < debut AndAlso (Not film OrElse a - c.Debut > 120) Then debut = c.Debut
            If c.Fin > fin AndAlso (Not film OrElse c.Fin - z > 120) Then fin = c.Fin
        Next
        For Each c As CoupurePub In liste.Where(Function(x) Math.Min(x.Fin, fin) > Math.Max(x.Debut, debut)).ToList()
            liste.Remove(c)
            If Not c.Sauter Then          ' (ce qui depasse d'un passage « a verifier » reste)
                If debut - c.Debut >= 20 Then liste.Add(New CoupurePub With {.Debut = c.Debut, .Fin = debut, .Sauter = False, .Remarque = c.Remarque})
                If c.Fin - fin >= 20 Then liste.Add(New CoupurePub With {.Debut = fin, .Fin = c.Fin, .Sauter = False, .Remarque = c.Remarque})
            End If
        Next
        liste.Add(New CoupurePub With {.Debut = debut, .Fin = fin, .Sauter = True})
    End Sub

    Private Sub Reunir(total As List(Of Tuple(Of Double, Double)), nouvelles As List(Of Tuple(Of Double, Double)))
        For Each n As Tuple(Of Double, Double) In nouvelles
            Dim a As Double = n.Item1, z As Double = n.Item2
            For Each t As Tuple(Of Double, Double) In total.Where(Function(x) Math.Min(x.Item2, z) > Math.Max(x.Item1, a)).ToList()
                a = Math.Min(a, t.Item1) : z = Math.Max(z, t.Item2)
                total.Remove(t)
            Next
            total.Add(Tuple.Create(a, z))
        Next
    End Sub

    ' Des blancs du son assez nombreux (spots) et, s'il y a un logo, un logo le plus souvent absent
    Private Function RessembleAUnePub(coupure As Tuple(Of Double, Double), silences As List(Of Double), infos As InfosLogo) As Boolean
        Dim a As Double = coupure.Item1, z As Double = coupure.Item2
        If silences.Where(Function(s) s > a AndAlso s < z).Count() < Math.Max(3, CInt((z - a) / 60)) Then Return False
        If infos Is Nothing OrElse infos.Present Is Nothing Then Return True
        Dim total As Integer = 0, absent As Integer = 0
        For k As Integer = 0 To Math.Min(infos.Present.Length, infos.Temps.Count) - 1
            If infos.Temps(k) < a OrElse infos.Temps(k) > z Then Continue For
            total += 1
            If Not infos.Present(k) Then absent += 1
        Next
        Return total = 0 OrElse absent >= total * 0.6
    End Function

    ' Les passages d'un repere, groupes : une coupure va du premier au dernier passage proches ; un passage isole est « seul »
    Private Function Grouper(occ As List(Of Integer)) As Candidat
        If occ.Count = 0 OrElse occ.Count > 14 Then Return Nothing
        Dim c As New Candidat With {.Coupures = New List(Of Tuple(Of Double, Double)), .Seuls = New List(Of Double)}
        Dim i As Integer = 0
        While i < occ.Count
            Dim j As Integer = i
            While j + 1 < occ.Count AndAlso (occ(j + 1) - occ(j)) / ParSeconde <= DansLaMemeCoupure : j += 1 : End While
            Dim a As Double = occ(i) / CDbl(ParSeconde), z As Double = occ(j) / CDbl(ParSeconde)
            If j = i Then
                c.Seuls.Add(a)
            ElseIf z - a >= 90 AndAlso z - a <= 840 Then
                c.Coupures.Add(Tuple.Create(a, z + DureeAjoutee))
            Else
                Return Nothing          ' (revient trop souvent : ce n'est pas un repere de publicite)
            End If
            i = j + 1
        End While
        c.Score = c.Coupures.Count * 10 - c.Seuls.Count * 3
        Return c
    End Function

    Private Function Passages(images As List(Of Byte()), modele As Byte()()) As List(Of Integer)
        Dim occ As New List(Of Integer)
        Dim j As Integer = 0
        While j <= images.Count - Longueur
            If Pareil(images, j, modele) Then
                occ.Add(j)
                j += 60
                If occ.Count > 14 Then Exit While
            Else
                j += 1
            End If
        End While
        Return occ
    End Function

    Private Function Pareil(images As List(Of Byte()), j As Integer, modele As Byte()()) As Boolean
        For d As Integer = 0 To Longueur - 1
            Dim x As Byte() = images(j + d), y As Byte() = modele(d)
            Dim somme As Integer = 0
            For k As Integer = 0 To Taille - 1
                somme += Math.Abs(CInt(x(k)) - y(k))
                If somme > Ressemble * Taille Then Return False
            Next
        Next
        Return True
    End Function

    ' Toutes les suites de 2 secondes variees et animees : celle dont les passages encadrent le mieux au moins deux coupures
    Private Function Decouvrir(images As List(Of Byte()), silences As List(Of Double), infos As InfosLogo, arret As Threading.CancellationToken) As Candidat
        Dim nb As Integer = images.Count
        Dim riche(nb - 1) As Boolean
        For k As Integer = 0 To nb - 1
            Dim moyenne As Double = images(k).Average(Function(v) CDbl(v))
            riche(k) = images(k).Average(Function(v) Math.Abs(v - moyenne)) > 12
        Next
        Dim trouves As New Collections.Concurrent.ConcurrentBag(Of Candidat)
        Dim options As New ParallelOptions With {.MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount \ 2), .CancellationToken = arret}
        Parallel.For(0, Math.Max(0, nb - Longueur), options,
            Sub(i)
                For d As Integer = 0 To Longueur - 1
                    If Not riche(i + d) Then Return
                Next
                Dim bouge As Integer = 0
                For k As Integer = 0 To Taille - 1
                    bouge += Math.Abs(CInt(images(i)(k)) - images(i + Longueur - 1)(k))
                Next
                If bouge < 3 * Taille Then Return          ' (image fixe)
                Dim modele As Byte()() = {images(i), images(i + 1), images(i + 2), images(i + 3)}
                Dim occ As List(Of Integer) = Passages(images, modele)
                If occ.Count < 4 Then Return
                Dim c As Candidat = Grouper(occ)
                If c Is Nothing OrElse c.Coupures.Count < 2 OrElse c.Seuls.Count > 2 Then Return
                If Not c.Coupures.All(Function(x) RessembleAUnePub(x, silences, infos)) Then Return
                c.Debut = i
                trouves.Add(c)
            End Sub)
        Return trouves.OrderByDescending(Function(c) c.Score).ThenBy(Function(c) c.Debut).FirstOrDefault()
    End Function

    Private Function Lire(fichier As String) As List(Of Byte())
        Dim images As New List(Of Byte())
        If Not IO.File.Exists(fichier) Then Return images
        Using f As New IO.FileStream(fichier, IO.FileMode.Open, IO.FileAccess.Read, IO.FileShare.ReadWrite, 1 << 20)
            Do
                Dim image(Taille - 1) As Byte
                If f.ReadAtLeast(image, Taille, False) < Taille Then Exit Do
                images.Add(image)
            Loop
        End Using
        Return images
    End Function

    ' « 20261101 2110 - TF1 - Titre.ts » -> « TF1 » ; « » si le nom ne dit pas la chaine
    Private Function NomDeChaine(video As String) As String
        Dim nom As String = IO.Path.GetFileNameWithoutExtension(video)
        Dim m As Text.RegularExpressions.Match = Text.RegularExpressions.Regex.Match(nom, "^\d{8} \d{4} - (.+?) - ")
        Return If(m.Success, m.Groups(1).Value.Trim().ToUpperInvariant(), "")
    End Function

    Private Function Dossier() As String
        Return IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Slide", "Pubs", "reperes")
    End Function

    Private Function Gardes(chaine As String) As List(Of Byte()())
        Dim liste As New List(Of Byte()())
        If chaine = "" OrElse Not IO.Directory.Exists(Dossier()) Then Return liste
        For Each fichier As String In IO.Directory.GetFiles(Dossier(), chaine & "_*.repere")
            Dim images As List(Of Byte()) = Lire(fichier)
            If images.Count = Longueur Then liste.Add(images.ToArray())
        Next
        Return liste
    End Function

    ' (une chaine change d'habillage : les 6 derniers reperes appris sont gardes)
    Private Sub Garder(chaine As String, modele As Byte()())
        If chaine = "" OrElse modele.Length <> Longueur OrElse chaine.IndexOfAny(IO.Path.GetInvalidFileNameChars()) >= 0 Then Return
        Try
            IO.Directory.CreateDirectory(Dossier())
            Using f As New IO.FileStream(IO.Path.Combine(Dossier(), chaine & "_" & Date.Now.ToString("yyyyMMddHHmmss") & ".repere"), IO.FileMode.Create)
                For Each image As Byte() In modele
                    f.Write(image, 0, image.Length)
                Next
            End Using
            For Each ancien As String In IO.Directory.GetFiles(Dossier(), chaine & "_*.repere").OrderByDescending(Function(x) x).Skip(6)
                IO.File.Delete(ancien)
            Next
        Catch ex As Exception
            DiagLog("Pubs : repere non garde (" & chaine & ") : " & ex.Message)
        End Try
    End Sub

End Module
