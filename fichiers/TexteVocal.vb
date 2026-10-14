Imports System.IO
Imports System.Text
Imports System.Windows.Forms

''' <summary>Type « Texte Vocal » de la minuterie (03/12/2026) : un fichier texte defile a la place de Form3 (sa taille) et est lu a haute voix (FormTexteVocal).
''' La case Action contient le chemin du fichier ou l'adresse de la page, Play et Durée la duree approximative de la lecture.</summary>
Friend Module TexteVocal

    Friend Const TypeMinuterie As String = "Texte Vocal"
    Private Const TailleMaximale As Long = 500000          ' (500 Ko : environ 8 heures de lecture)

    ''' <summary>Le contenu du fichier. UTF-8 ou UTF-16 ; sinon l'ancien format de Windows (accents francais).</summary>
    Friend Function LireLeFichier(chemin As String) As String
        Dim octets() As Byte = File.ReadAllBytes(chemin)
        If octets.Length >= 2 AndAlso octets(0) = &HFF AndAlso octets(1) = &HFE Then Return Encoding.Unicode.GetString(octets, 2, octets.Length - 2)
        If octets.Length >= 2 AndAlso octets(0) = &HFE AndAlso octets(1) = &HFF Then Return Encoding.BigEndianUnicode.GetString(octets, 2, octets.Length - 2)
        If Array.IndexOf(octets, CByte(0)) >= 0 Then Throw New InvalidDataException("Ce n'est pas un fichier texte.")
        Try
            Return New UTF8Encoding(False, True).GetString(octets).TrimStart(ChrW(&HFEFF))
        Catch ex As DecoderFallbackException
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance)
            Return Encoding.GetEncoding(1252).GetString(octets)
        End Try
    End Function

    ' Texte pret a lire, ou "" avec la raison.
    Friend Function Charger(chemin As String, ByRef probleme As String) As String
        probleme = ""
        If PageWeb.EstUneAdresse(chemin) Then Return PageWeb.Lire(chemin, probleme).Trim()          ' (page internet : son texte du moment)
        Try
            If Not FichierDisponible(chemin) Then probleme = "Texte introuvable" : Return ""
            If New FileInfo(chemin).Length > TailleMaximale Then probleme = "Texte trop long (500 Ko au maximum)" : Return ""
            Dim texte As String = LireLeFichier(chemin).Trim()
            If texte = "" Then probleme = "Le fichier texte est vide"
            Return texte
        Catch ex As Exception
            probleme = "Texte illisible : " & ex.Message
            Return ""
        End Try
    End Function

    ''' <summary>Le type « Texte Vocal » vient d'etre choisi (ou « Modifier les options ») : choix du fichier texte ou de la page internet.</summary>
    Friend Sub Choisir(r As Integer)
        Dim grille As DataGridView = Form4.GrilleCourante
        Dim ancien As String = Convert.ToString(grille.Rows(r).Cells("Action").Value)
        Dim ancienEstUnTexte As Boolean = PageWeb.EstUneAdresse(ancien) OrElse ancien.EndsWith(".txt", StringComparison.OrdinalIgnoreCase)
        Dim choisi As String = ""
        Dim lettres As ReglagesDuTexte = Nothing
        Using demande As New FormTexteSource()
            demande.Proposer(If(ancienEstUnTexte, ancien, ""), ReglagesDuTexte.Lire(If(ancienEstUnTexte, Convert.ToString(grille.Rows(r).Cells("Argument").Value), "")))
            If demande.ShowDialog(Form4) = DialogResult.OK Then choisi = demande.Choix : lettres = demande.Lettres
        End Using
        If choisi = "" Then
            If Not ancienEstUnTexte Then          ' (contenu de l'ancien type : plus de sens)
                grille.Rows(r).Cells("Action") = New DataGridViewTextBoxCell          ' (la liste de l'ancien type refuserait une case vide)
                For Each colonne As String In {"Action", "Play", "Durée", "Argument"}
                    grille.Rows(r).Cells(colonne).Value = ""
                Next
            End If
            Exit Sub
        End If
        Remplir(r, choisi, lettres, If(ancienEstUnTexte, Convert.ToString(grille.Rows(r).Cells("Argument").Value), ""))
    End Sub

    Private Sub Remplir(r As Integer, chemin As String, lettres As ReglagesDuTexte, anciensReglages As String)
        Dim grille As DataGridView = Form4.GrilleCourante
        Dim probleme As String = ""
        Dim texte As String = Charger(chemin, probleme)
        If probleme <> "" Then
            MessageBox.Show(Form4, probleme & vbCrLf & vbCrLf & chemin, "Texte Vocal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Dim mesure = MesureDeLecture.Mesurer(texte)          ' (moins de quelques secondes : la voix lit sans son, a toute vitesse)
        Do Until mesure.IsCompleted
            Application.DoEvents()
            Threading.Thread.Sleep(20)
        Loop
        Dim lecture As String = ReglagesDuTexte.EnHeures(mesure.Result)
        grille.Rows(r).Cells("Action") = New DataGridViewTextBoxCell
        grille.Rows(r).Cells("Action").Value = chemin
        grille.Rows(r).Cells("Play").Value = lecture
        grille.Rows(r).Cells("Play").ToolTipText = "Cliquer pour écouter le texte"
        grille.Rows(r).Cells("Durée").Value = If(lettres.Duree > 0, ReglagesDuTexte.EnHeures(lettres.Duree), lecture)          ' (duree choisie, sinon une lecture)
        grille.Rows(r).Cells("Argument").Value = lettres.Ecrire(anciensReglages)
        If Convert.ToString(grille.Rows(r).Cells("Volume").Value).Trim() = "" Then grille.Rows(r).Cells("Volume").Value = "100"
    End Sub

    ''' <summary>La place de l'image de Slide (03/12/2026 : « texte vocal garde la taille de la form3 ») : l'interieur de Form3, ou sa taille normale si elle est reduite.</summary>
    Private Function ZoneDeForm3() As Rectangle
        If Form3.WindowState = FormWindowState.Minimized Then Return Form3.RestoreBounds
        Return Form3.RectangleToScreen(Form3.ClientRectangle)
    End Function

    ' Ou montrer le texte : case « Plein écran » = tout l'ecran ou se trouve l'image de Slide ; sinon la taille de cette image.
    Private Function ZoneDuTexte(lettres As ReglagesDuTexte) As Rectangle
        If lettres.PleinEcran Then Return Screen.FromRectangle(ZoneDeForm3()).Bounds
        Return ZoneDeForm3()
    End Function

    ''' <summary>Case Play de la ligne : ecoute du texte, depuis les reglages.</summary>
    Friend Sub Apercu(chemin As String, volume As Integer, reglages As String)
        Dim probleme As String = ""
        Dim texte As String = Charger(chemin, probleme)
        If probleme <> "" Then
            MessageBox.Show(Form4, probleme & vbCrLf & vbCrLf & chemin, "Texte Vocal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Using f As New FormTexteVocal
            Dim lettres As ReglagesDuTexte = ReglagesDuTexte.Lire(reglages)
            f.Preparer(texte, volume, lettres)
            AddHandler f.Shown, Sub() f.Bounds = ZoneDuTexte(lettres)
            f.TopMost = True
            f.ShowDialog(Form4)
        End Using
    End Sub

    ''' <summary>A l'heure de la ligne : prompteur a la place de Form3 jusqu'a la fin de la lecture (ou Echap, ou la tache suivante).</summary>
    Friend Sub Lire(chemin As String, volume As Integer, reglages As String)
        Dim probleme As String = ""
        Dim texte As String = Charger(chemin, probleme)
        If probleme <> "" Then
            DiagLog("Texte Vocal : " & probleme & " : " & chemin)
            MessageEcran(probleme & vbCrLf & If(PageWeb.EstUneAdresse(chemin), chemin, Path.GetFileName(chemin)) & vbCrLf & "La tâche est ignorée.", 6, "Minuterie")
            Exit Sub
        End If
        CouperLeSonPourLaTache("TEXTE VOCAL " & chemin)
        EndAndContinue()          ' (le texte prend l'ecran : film, chaine ou texte precedent arretes)
        CouperLeSonPourLaTache("TEXTE VOCAL " & chemin)
        FlagExit = False
        Dim depart As Long = Environment.TickCount64
        Dim demandee As Integer = ReglagesDuTexte.Lire(reglages).Duree
        Dim f As New FormTexteVocal
        Try
            Dim lettres As ReglagesDuTexte = ReglagesDuTexte.Lire(reglages)
            f.Preparer(texte, volume, lettres)
            f.Bounds = ZoneDuTexte(lettres)
            f.TopMost = lettres.PleinEcran OrElse FullScreen OrElse Form3.TopMost          ' (en fenetre, le texte ne passe pas devant les autres programmes)
            f.Show(Form3)
            f.Bounds = ZoneDuTexte(lettres)
            Do While f.Visible AndAlso Not f.IsDisposed
                Dim zone As Rectangle = ZoneDuTexte(lettres)          ' (Form3 deplacee ou redimensionnee pendant la lecture)
                If f.Bounds <> zone Then f.Bounds = zone
                If FlagExit OrElse DernierArretVouluLe > depart Then
                    f.Raison = If(DernierArretVouluLe > depart, "arret demande (autre tache ou touche de Slide)", "signal de passage au suivant")
                    Exit Do
                End If
                GarderLeSonRetenu()          ' (la musique ne reprend pas pendant la lecture, meme longue)
                waitExclusifEnDixiemeDeSeconde(2)
            Loop
        Catch ex As Exception
            DiagLog("Texte Vocal : " & ex.ToString())
        Finally
            If Not f.IsDisposed Then f.Close() : f.Dispose()
            LibererLeSonDeLaTache()
        End Try
        DiagLog("Texte Vocal : fin apres " & CInt((Environment.TickCount64 - depart) / 1000) & " s (duree demandee : " &
                If(demandee > 0, demandee & " s", "automatique") & " ; " & f.Raison & ")")
    End Sub

End Module
