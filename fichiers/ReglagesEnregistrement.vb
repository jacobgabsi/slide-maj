Imports System.IO

''' <summary>Reglages de VLC propres aux enregistrements TV (.ts).
''' 03/12/2026 : « ca s'arrete bien a 00:14:30 mais ca reprend a 00:22:21 a la place de 00:21:50 ». Avec ses reglages habituels VLC se repere sur l'horloge
''' ecrite dans l'enregistrement et arrivait jusqu'a 40 secondes trop loin ou trop tot. Sans elle (:no-ts-trust-pcr), mesure sur 4 enregistrements
''' (TF1, TMC, W9) : chaque saut arrive a moins d'une demi-seconde, lecture reguliere, memes pistes son et sous-titres.</summary>
Friend Module ReglagesEnregistrement

    ''' <summary>Les options a ajouter a l'ouverture de ce film : seulement un fichier .ts du disque, termine (un enregistrement en cours garde
    ''' les reglages habituels, ils n'ont pas ete essayes sur un fichier qui grandit).</summary>
    Friend Function OptionsDuFilm(chemin As String) As String()
        Dim aucune As String() = Array.Empty(Of String)()
        Try
            If String.IsNullOrEmpty(chemin) OrElse chemin.StartsWith("http", StringComparison.OrdinalIgnoreCase) Then Return aucune
            If Not chemin.EndsWith(".ts", StringComparison.OrdinalIgnoreCase) OrElse DetectionPubs.EnDirect(chemin) Then Return aucune
            ' Un programme qui ecrit encore dans le fichier empeche de l'ouvrir en refusant les autres ecrivains.
            Using essai As New FileStream(chemin, FileMode.Open, FileAccess.Read, FileShare.Read)
            End Using
            Return New String() {":no-ts-trust-pcr"}
        Catch ex As Exception
            Return aucune
        End Try
    End Function

End Module
