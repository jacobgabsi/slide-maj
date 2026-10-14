Option Strict On
Option Explicit On

Imports System.Diagnostics
Imports System.IO

''' <summary>La version de secours (05/12/2026 : « il y a toujours une solution pour pouvoir lancer Slide avec une version anterieure ») :
''' 1) avant d'installer une mise a jour, le programme en place est copie dans maj\precedente ;
''' 2) un petit script surveille la nouvelle version : si elle s'arrete sans avoir tenu 20 secondes, l'ancienne est remise et relancee ;
''' 3) une icone sur le Bureau permet de revenir a l'ancienne a la main.
''' La version ainsi refusee n'est plus reinstallee ; la suivante, plus recente, le sera. maj\ n'est jamais publie.</summary>
Friend Module VersionDeSecours

    Private Const NomDuRetour As String = "RevenirVersionPrecedente.cmd"
    Private Const IconeDuBureau As String = "Slide - version precedente.cmd"
    Private _horloge As System.Windows.Forms.Timer

    Private Function Dossier(racine As String) As String
        Return Path.Combine(racine, "maj")
    End Function

    Private Function FichierEssai(racine As String) As String
        Return Path.Combine(Dossier(racine), "essai.txt")
    End Function

    ''' <summary>Cette version publiee a deja ete refusee ici (elle ne demarrait pas).</summary>
    Friend Function EstRefusee(racine As String, version As String) As Boolean
        Try
            Dim f As String = Path.Combine(Dossier(racine), "version_refusee.txt")
            If Not File.Exists(f) Then Return False
            Dim refusee As String = File.ReadAllText(f).Trim()
            Return refusee <> "" AndAlso Not MiseAJour.EstPlusRecente(version, refusee)
        Catch ex As Exception
            Return False
        End Try
    End Function

    ''' <summary>Juste avant d'installer : le programme en place (sans data\) est copie dans maj\precedente.</summary>
    Friend Sub Garder(racine As String, version As String)
        Try
            ' La version en place n'a pas encore fait ses preuves : la copie precedente, sure, est gardee.
            If File.Exists(FichierEssai(racine)) Then Return
            Dim programme As String = Path.GetFullPath(AppPath).TrimEnd("\"c)
            Dim copie As String = Path.Combine(Dossier(racine), "precedente")
            Dim nouvelle As String = copie & ".nouvelle"
            If Directory.Exists(nouvelle) Then Directory.Delete(nouvelle, True)
            For Each f As String In Directory.EnumerateFiles(programme, "*", SearchOption.AllDirectories)
                Dim rel As String = Path.GetRelativePath(programme, f)
                If rel.StartsWith("data\", StringComparison.OrdinalIgnoreCase) OrElse rel.Contains(".old_") OrElse rel.EndsWith(".pdb", StringComparison.OrdinalIgnoreCase) Then Continue For
                Dim dest As String = Path.Combine(nouvelle, rel)
                Directory.CreateDirectory(Path.GetDirectoryName(dest))
                File.Copy(f, dest, True)
            Next
            If Directory.Exists(copie) Then Directory.Delete(copie, True)
            Directory.Move(nouvelle, copie)
            File.WriteAllText(Path.Combine(Dossier(racine), "precedente_version.txt"), version)
            DiagLog("Version de secours : Slide " & version & " garde dans " & copie)
        Catch ex As Exception
            DiagLog("Version de secours : copie impossible : " & ex.Message)          ' (la mise a jour continue)
        End Try
    End Sub

    ''' <summary>Juste apres l'installation : scripts de retour, icone du Bureau et surveillance de la nouvelle version.</summary>
    Friend Sub Surveiller(racine As String, version As String)
        Try
            If Not Directory.Exists(Path.Combine(Dossier(racine), "precedente")) Then Return
            File.WriteAllText(FichierEssai(racine), version)
            EcrireLesScripts(racine, Path.GetRelativePath(racine, Path.GetFullPath(AppPath).TrimEnd("\"c)), version)
            Dim p As New ProcessStartInfo("cmd.exe") With {.UseShellExecute = False, .CreateNoWindow = True, .WindowStyle = ProcessWindowStyle.Hidden, .WorkingDirectory = Dossier(racine)}
            p.Arguments = "/c .\SurveillerVersion.cmd"          ' (« .\ » : certains PC ne cherchent pas dans le dossier courant)
            Using Process.Start(p)
            End Using
        Catch ex As Exception
            DiagLog("Version de secours : surveillance impossible : " & ex.Message)
        End Try
    End Sub

    ''' <summary>Les deux scripts (chemins relatifs au dossier maj : sans accents) et l'icone du Bureau.</summary>
    Friend Sub EcrireLesScripts(racine As String, relatif As String, version As String, Optional bureau As Boolean = True)
        Dim programme As String = "%~dp0..\" & If(relatif = "." OrElse relatif = "", "", relatif & "\")
        Dim retour As String() = {
            "@echo off",
            "rem Remet la version precedente de Slide (cree par Slide a chaque mise a jour)",
            "if not exist ""%~dp0precedente\slide.dll"" exit /b 1",
            "taskkill /f /im slide.exe >nul 2>&1",
            "ping -n 4 127.0.0.1 >nul",
            "robocopy ""%~dp0precedente"" """ & programme & "."" /e /r:5 /w:2 /njh /njs /nfl /ndl /np >nul",
            "if errorlevel 8 exit /b 1",
            ">""%~dp0version_refusee.txt"" echo " & version,
            "del ""%~dp0essai.txt"" >nul 2>&1",
            "del ""%~dp0installe_le.txt"" >nul 2>&1",
            "start """" /D """ & programme & "."" """ & programme & "slide.exe""",
            "exit /b 0"}
        ' Surveillance : 1 minute d'attente, puis toutes les 10 s pendant 6 minutes. essai.txt disparu = la nouvelle version marche.
        ' Slide absent 6 fois DE SUITE (environ 1 minute : la relance apres mise a jour prend 15 s) = elle ne demarre pas.
        Dim surveillance As String() = {
            "@echo off",
            "ping -n 61 127.0.0.1 >nul",
            "set n=0",
            "set m=0",
            ":boucle",
            "if not exist ""%~dp0essai.txt"" exit /b 0",
            "set /a n+=1",
            "if %n% GEQ 36 exit /b 0",
            "tasklist /FI ""IMAGENAME eq slide.exe"" /NH 2>nul | %SystemRoot%\System32\find.exe /i ""slide.exe"" >nul",
            "if errorlevel 1 (set /a m+=1) else (set m=0)",
            "if %m% GEQ 6 goto restaurer",
            "ping -n 11 127.0.0.1 >nul",
            "goto boucle",
            ":restaurer",
            ">>""%~dp0retour.log"" echo %date% %time% la nouvelle version ne demarrait pas : version precedente remise",
            "call ""%~dp0" & NomDuRetour & """"}
        File.WriteAllLines(Path.Combine(Dossier(racine), NomDuRetour), retour, System.Text.Encoding.ASCII)
        File.WriteAllLines(Path.Combine(Dossier(racine), "SurveillerVersion.cmd"), surveillance, System.Text.Encoding.ASCII)
        If Not bureau Then Return
        Try
            File.WriteAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), IconeDuBureau),
                              "@echo off" & vbCrLf & "chcp 65001 >nul" & vbCrLf & "call """ & Path.Combine(Dossier(racine), NomDuRetour) & """" & vbCrLf, New System.Text.UTF8Encoding(False))
        Catch ex As Exception
            DiagLog("Version de secours : icone du Bureau non creee : " & ex.Message)
        End Try
    End Sub

    ''' <summary>Au lancement : si la nouvelle version tient 20 secondes, elle est bonne (la surveillance s'arrete).</summary>
    Friend Sub Confirmer()
        Try
            Dim racine As String = MiseAJour.RacineDuProjet(AppPath)
            If _horloge IsNot Nothing OrElse Not File.Exists(FichierEssai(racine)) Then Return
            _horloge = New System.Windows.Forms.Timer With {.Interval = 20000}
            AddHandler _horloge.Tick,
                Sub(s As Object, e As EventArgs)
                    _horloge.Stop()
                    Try
                        File.Delete(FichierEssai(racine))
                        DiagLog("Version de secours : Slide " & SlideVersion & " demarre bien")
                    Catch ex As Exception
                        DiagLog("Version de secours : " & ex.Message)
                    End Try
                End Sub
            _horloge.Start()
        Catch ex As Exception
            DiagLog("Version de secours : " & ex.Message)
        End Try
    End Sub

End Module
