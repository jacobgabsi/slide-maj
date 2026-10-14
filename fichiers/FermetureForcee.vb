Option Strict On
Option Explicit On

Imports System.Threading

''' <summary>
''' « Fin » ferme TOUJOURS Slide (11/12/2026, Jacob : « meme l'option fin ne ferme pas le programme »).
'''
''' 1. Fin lance un compte a rebours dans un fil a part : si la fermeture normale n'a pas abouti a temps (lecteur, TV ou Deezer qui ne repond plus), le processus est arrete de force.
''' 2. Ecran fige (plus de menu possible) : maintenir la touche Echap 3 secondes ferme Slide.
''' 3. Si Windows garde quand meme l'ancien processus en memoire (pilote de la cle TNT coince), le Slide suivant a le droit de demarrer (voir InstanceUnique).
''' </summary>
Friend Module FermetureForcee

    Private _echeance As Long                    ' TickCount64 de l'arret force ; 0 = pas de fermeture demandee
    Private _compteARebours As Thread
    Private _veilleEchap As Thread

    <System.Runtime.InteropServices.DllImport("user32.dll")>
    Private Function GetAsyncKeyState(vKey As Integer) As Short
    End Function

    Private Function Marque() As String
        Return IO.Path.Combine(IO.Path.GetTempPath(), "SlideFermeture.txt")
    End Function

    ''' <summary>Arret force dans <paramref name="delaiMs"/> si Slide est encore la. Un nouvel appel remplace le delai.</summary>
    Friend Sub Armer(delaiMs As Integer)
        Interlocked.Exchange(_echeance, Environment.TickCount64 + delaiMs)
        Try
            IO.File.WriteAllText(Marque(), Environment.ProcessId.ToString())
        Catch ex As Exception
        End Try
        If _compteARebours IsNot Nothing Then Exit Sub
        _compteARebours = New Thread(Sub()
                                         Do While Environment.TickCount64 < Interlocked.Read(_echeance)
                                             Thread.Sleep(200)
                                         Loop
                                         Tuer("la fermeture normale n'aboutit pas")
                                     End Sub) With {.IsBackground = True, .Name = "Fermeture forcee"}
        _compteARebours.Start()
    End Sub

    ''' <summary>Echap maintenue 3 s alors que l'ecran est fige depuis plus de 5 s : Slide est arrete.</summary>
    Friend Sub SurveillerEchap()
        If _veilleEchap IsNot Nothing Then Exit Sub
        _veilleEchap = New Thread(Sub()
                                      Dim depuis As Long = 0
                                      Do
                                          Thread.Sleep(250)
                                          If (GetAsyncKeyState(&H1B) And &H8000) = 0 OrElse GardeTV.MsSansBattement() < 5000 Then
                                              depuis = 0
                                          ElseIf depuis = 0 Then
                                              depuis = Environment.TickCount64
                                          ElseIf Environment.TickCount64 - depuis >= 3000 Then
                                              Armer(3000)
                                              Tuer("ecran fige et touche Echap maintenue")
                                          End If
                                      Loop
                                  End Sub) With {.IsBackground = True, .Name = "Echap"}
        _veilleEchap.Start()
    End Sub

    Private Sub Tuer(pourquoi As String)
        ' (Le journal dans une tache a part : s'il est lui-meme retenu, on n'attend pas.)
        Try
            Tasks.Task.Run(Sub() DiagLog("Fermeture FORCEE : " & pourquoi)).Wait(1000)
        Catch ex As Exception
        End Try
        Process.GetCurrentProcess().Kill()
    End Sub

    ''' <summary>Vrai si un ancien Slide a ete prie de se fermer et que Windows le garde encore.</summary>
    Friend Function UnAncienSlideResteCoince() As Boolean
        Try
            If Not IO.File.Exists(Marque()) Then Return False
            If (Date.Now - IO.File.GetLastWriteTime(Marque())).TotalSeconds < 15 Then Thread.Sleep(15000)   ' (fermeture peut-etre encore en cours)
            Dim numero As Integer
            If Not Integer.TryParse(IO.File.ReadAllText(Marque()).Trim(), numero) Then Return False
            Using ancien As Process = Process.GetProcessById(numero)          ' (leve une erreur si le processus n'existe plus)
                Return String.Equals(ancien.ProcessName, "slide", StringComparison.OrdinalIgnoreCase)
            End Using
        Catch ex As Exception
            Return False
        End Try
    End Function

End Module
