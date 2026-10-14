Option Strict On
Option Explicit On

Imports System.IO
Imports System.Speech.AudioFormat
Imports System.Speech.Synthesis
Imports System.Threading.Tasks

''' <summary>La vraie duree d'un « Texte Vocal » (03/12/2026 : « champs avec la vrai durrée ») : la voix lit le texte sans le faire entendre,
''' et la longueur du son produit est comptee (il n'est garde nulle part).</summary>
Friend Module MesureDeLecture

    Private Const Echantillon As Integer = 4000          ' texte plus long : seul son debut est lu, le reste est calcule en proportion
    Private Const OctetsParSeconde As Integer = 32000          ' 16000 mesures de 2 octets
    Private Const AttenteFinale As Integer = 4          ' le texte reste affiche 4 secondes apres la lecture

    ''' <summary>Secondes d'affichage du texte pour une lecture. Ne bloque pas l'appelant.</summary>
    Friend Function Mesurer(texte As String) As Task(Of Double)
        Return Task.Run(Function() Compter(texte))
    End Function

    Private Function Compter(texte As String) As Double
        Dim lu As String = texte.Replace(vbCrLf, vbLf).Replace(vbCr, vbLf).Replace(vbTab, " ")
        Try
            Dim debut As String = lu
            If lu.Length > Echantillon Then
                Dim coupe As Integer = lu.LastIndexOf(" "c, Echantillon)
                debut = lu.Substring(0, If(coupe > 0, coupe, Echantillon))
            End If
            Using voix As New SpeechSynthesizer()
                ' La meme voix qu'a la lecture (FormTexteVocal)
                Dim francaise As InstalledVoice = voix.GetInstalledVoices().FirstOrDefault(Function(v) v.Enabled AndAlso v.VoiceInfo.Culture.TwoLetterISOLanguageName = "fr")
                If francaise IsNot Nothing Then voix.SelectVoice(francaise.VoiceInfo.Name)
                Using compteur As New FluxCompteur()
                    voix.SetOutputToAudioStream(compteur, New SpeechAudioFormatInfo(16000, AudioBitsPerSample.Sixteen, AudioChannel.Mono))
                    voix.Speak(debut)
                    voix.SetOutputToNull()
                    If compteur.Length = 0 Then Return FormTexteVocal.DureeDeLecture(texte)
                    Return compteur.Length / CDbl(OctetsParSeconde) * lu.Length / Math.Max(1, debut.Length) + AttenteFinale
                End Using
            End Using
        Catch ex As Exception
            DiagLog("Texte Vocal : duree non mesuree (" & ex.Message & "), estimee")
            Return FormTexteVocal.DureeDeLecture(texte)
        End Try
    End Function

    ' Recoit le son et n'en retient que la longueur.
    Private Class FluxCompteur
        Inherits Stream

        Private _longueur As Long
        Private _place As Long

        Public Overrides ReadOnly Property CanRead As Boolean
            Get
                Return False
            End Get
        End Property

        Public Overrides ReadOnly Property CanSeek As Boolean
            Get
                Return True
            End Get
        End Property

        Public Overrides ReadOnly Property CanWrite As Boolean
            Get
                Return True
            End Get
        End Property

        Public Overrides ReadOnly Property Length As Long
            Get
                Return _longueur
            End Get
        End Property

        Public Overrides Property Position As Long
            Get
                Return _place
            End Get
            Set(value As Long)
                _place = value
            End Set
        End Property

        Public Overrides Sub Write(buffer() As Byte, offset As Integer, count As Integer)
            _place += count
            _longueur = Math.Max(_longueur, _place)
        End Sub

        Public Overrides Function Read(buffer() As Byte, offset As Integer, count As Integer) As Integer
            Return 0
        End Function

        Public Overrides Function Seek(offset As Long, origin As SeekOrigin) As Long
            Select Case origin
                Case SeekOrigin.Begin : _place = offset
                Case SeekOrigin.Current : _place += offset
                Case Else : _place = _longueur + offset
            End Select
            Return _place
        End Function

        Public Overrides Sub SetLength(value As Long)
            _longueur = value
        End Sub

        Public Overrides Sub Flush()
        End Sub

    End Class

End Module
