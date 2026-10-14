Option Strict On
Option Explicit On

Imports System.IO
Imports System.Text

''' <summary>
''' Menu principal, Admin, Log (21/12/2026) : le journal (data\settings\Log.log) affiche en direct, ligne par ligne, a mesure qu'il s'ecrit.
''' La fenetre ne fait que LIRE le fichier (partage en lecture et ecriture) : elle ne gene pas l'ecriture du journal.
''' Au depart : la fin du journal ; ensuite, deux fois par seconde, seulement ce qui a ete ajoute.
''' </summary>
Public Class FormLogDirect

    Private Const OctetsAuDepart As Long = 200L * 1024L
    Private Const CaracteresMax As Integer = 600000

    Private Shared _ouverte As FormLogDirect
    Private _position As Long = -1          ' (octet du fichier jusqu'ou on a lu ; -1 : rien encore)

    ''' <summary>Ouvre la fenetre (une seule a la fois ; si elle est deja ouverte, elle revient devant).</summary>
    Friend Shared Sub Ouvrir(proprietaire As Form)
        If _ouverte Is Nothing OrElse _ouverte.IsDisposed Then
            _ouverte = New FormLogDirect()
            _ouverte.Show(proprietaire)
        Else
            If _ouverte.WindowState = FormWindowState.Minimized Then _ouverte.WindowState = FormWindowState.Normal
            _ouverte.Activate()
        End If
    End Sub

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Function CheminDuJournal() As String
        Return Path.Combine(DossierReglages, "Log.log")
    End Function

    Private Sub FormLogDirect_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        StylePro.Appliquer(Me)
        Recharger()
        TimerLecture.Start()
    End Sub

    Private Sub FormLogDirect_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        TimerLecture.Stop()
    End Sub

    ''' <summary>Relit la fin du journal (au depart, et quand le filtre change).</summary>
    Private Sub Recharger()
        _position = -1
        TextBoxLog.Clear()
        LireLaSuite()
    End Sub

    Private Sub LireLaSuite()
        Try
            Using f As New FileStream(CheminDuJournal(), FileMode.Open, FileAccess.Read, FileShare.ReadWrite Or FileShare.Delete)
                Dim debutCoupe As Boolean = False
                ' Premiere lecture, ou journal allege entre-temps (plus court qu'avant) : on repart de sa fin.
                If _position < 0 OrElse f.Length < _position Then
                    _position = Math.Max(0L, f.Length - OctetsAuDepart)
                    debutCoupe = _position > 0
                End If
                Dim aLire As Integer = CInt(Math.Min(f.Length - _position, OctetsAuDepart))
                If aLire <= 0 Then Exit Sub
                Dim tampon(aLire - 1) As Byte
                f.Position = _position
                Dim lus As Integer = f.Read(tampon, 0, aLire)
                ' Seulement des lignes entieres : une ligne en cours d'ecriture sera lue au tour suivant.
                Dim fin As Integer = -1
                If lus > 0 Then fin = Array.LastIndexOf(tampon, CByte(10), lus - 1)
                If fin < 0 Then Exit Sub
                _position += fin + 1
                Dim lignes As IEnumerable(Of String) = Encoding.UTF8.GetString(tampon, 0, fin + 1).Split(New String() {vbCrLf, vbLf}, StringSplitOptions.RemoveEmptyEntries)
                If debutCoupe Then lignes = lignes.Skip(1)          ' (la premiere est probablement coupee)
                Ajouter(lignes)
            End Using
        Catch ex As FileNotFoundException
            LabelEtat.Text = "Pas encore de journal."
        Catch ex As Exception
            LabelEtat.Text = "Lecture impossible : " & ex.Message
        End Try
    End Sub

    Private Sub Ajouter(lignes As IEnumerable(Of String))
        Dim filtre As String = TextBoxFiltre.Text.Trim()
        Dim texte As New StringBuilder()
        For Each ligne As String In lignes
            If filtre = "" OrElse ligne.IndexOf(filtre, StringComparison.CurrentCultureIgnoreCase) >= 0 Then texte.Append(ligne).Append(vbCrLf)
        Next
        If texte.Length = 0 Then Exit Sub
        If TextBoxLog.TextLength + texte.Length > CaracteresMax Then
            ' Trop long : on garde la seconde moitie de ce qui est affiche.
            Dim ancien As String = TextBoxLog.Text
            Dim coupe As Integer = ancien.IndexOf(vbLf, ancien.Length \ 2, StringComparison.Ordinal)
            TextBoxLog.Text = If(coupe < 0, "", ancien.Substring(coupe + 1))
        End If
        If CheckBoxSuivre.Checked Then
            TextBoxLog.AppendText(texte.ToString())
        Else
            ' Sans defilement automatique : la ligne qu'on est en train de lire reste en place.
            Dim haut As Integer = TextBoxLog.GetCharIndexFromPosition(New Point(2, 2))
            Dim selection As Integer = TextBoxLog.SelectionStart
            Dim longueur As Integer = TextBoxLog.SelectionLength
            TextBoxLog.AppendText(texte.ToString())
            TextBoxLog.Select(haut, 0)
            TextBoxLog.ScrollToCaret()
            If longueur > 0 Then TextBoxLog.Select(selection, longueur)
        End If
        LabelEtat.Text = "Derniere ligne recue a " & Date.Now.ToString("HH:mm:ss")
    End Sub

    Private Sub TimerLecture_Tick(sender As Object, e As EventArgs) Handles TimerLecture.Tick
        LireLaSuite()
    End Sub

    Private Sub TextBoxFiltre_TextChanged(sender As Object, e As EventArgs) Handles TextBoxFiltre.TextChanged
        Recharger()
    End Sub

    Private Sub CheckBoxSuivre_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxSuivre.CheckedChanged
        If CheckBoxSuivre.Checked Then
            TextBoxLog.Select(TextBoxLog.TextLength, 0)
            TextBoxLog.ScrollToCaret()
        End If
    End Sub

    Private Sub ButtonVider_Click(sender As Object, e As EventArgs) Handles ButtonVider.Click
        TextBoxLog.Clear()          ' (l'affichage seulement : le journal n'est pas touche)
    End Sub

End Class
