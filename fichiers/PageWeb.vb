Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Texte d'une page internet, pour le type « Texte Vocal ».</summary>
Friend Module PageWeb

    Private Const LongueurMaximale As Integer = 200000

    Friend Function EstUneAdresse(texte As String) As Boolean
        Dim a As String = If(texte, "").Trim().ToLowerInvariant()
        Return a.StartsWith("http://") OrElse a.StartsWith("https://") OrElse a.StartsWith("www.")
    End Function

    Friend Function AdresseComplete(texte As String) As String
        Dim a As String = If(texte, "").Trim()
        Return If(a.ToLowerInvariant().StartsWith("www."), "https://" & a, a)
    End Function

    ''' <summary>Le texte de la page, ou "" avec la raison. Attend la reponse (40 secondes au plus) en laissant Slide vivre.</summary>
    Friend Function Lire(adresse As String, ByRef probleme As String) As String
        probleme = ""
        Dim f As FormPageWeb = Nothing
        Try
            f = New FormPageWeb()
            f.Location = New Point(-32000, -32000)
            f.Show()
            Cursor.Current = Cursors.WaitCursor
            Dim lecture As System.Threading.Tasks.Task(Of String) = f.LireLeTexte(AdresseComplete(adresse))
            Dim depart As Long = Environment.TickCount64
            Do While Not lecture.IsCompleted AndAlso Environment.TickCount64 - depart < 40000
                Application.DoEvents()
                Threading.Thread.Sleep(30)
            Loop
            If Not lecture.IsCompleted Then probleme = "La page ne répond pas" : Return ""
            Dim texte As String = lecture.GetAwaiter().GetResult()
            If texte = "" Then probleme = "Aucun texte trouvé sur cette page" : Return ""
            If texte.Length > LongueurMaximale Then texte = texte.Substring(0, LongueurMaximale)
            DiagLog("Texte Vocal : page " & AdresseComplete(adresse) & " : " & texte.Length & " caracteres en " & (Environment.TickCount64 - depart) & " ms")
            Return texte
        Catch ex As Exception
            DiagLog("Texte Vocal : page " & adresse & " : " & ex.Message)
            probleme = "Page illisible : " & ex.Message
            Return ""
        Finally
            Cursor.Current = Cursors.Default
            If f IsNot Nothing Then f.Dispose()
        End Try
    End Function

End Module
