Option Strict On
Option Explicit On

Imports System.Text.RegularExpressions

''' <summary>La fin d'un « Ecran Noir » : un jour de la semaine et une heure, sans date (04/12/2026 : « enleve le mois et l'année. slide est seulement
''' hebdomadaire »). Colonne Action : « Jusquau - vendredi 10:44 », ou « Jusquau - 07:00 » (la prochaine fois qu'il est cette heure : lignes « TLJ »,
''' « Lun-Ven »...). Les anciennes lignes avec la date complete sont relues : on en garde le jour de la semaine et l'heure.</summary>
Friend Module FinEcranNoir

    Private ReadOnly Jours As String() = {"lundi", "mardi", "mercredi", "jeudi", "vendredi", "samedi", "dimanche"}

    ''' <summary>0 = lundi ... 6 = dimanche ; -1 si le texte n'est pas un jour de la semaine (« TLJ », « Lun-Ven »...).</summary>
    Friend Function NumeroDuJour(texte As String) As Integer
        Return Array.IndexOf(Jours, If(texte, "").Trim().ToLowerInvariant())
    End Function

    Friend Function NomDuJour(numero As Integer) As String
        Return If(numero >= 0 AndAlso numero < 7, Jours(numero), "")
    End Function

    ''' <summary>Lit le jour (-1 : aucun) et l'heure de fin. Faux si la cellule ne contient pas d'heure.</summary>
    Friend Function Lire(action As String, ByRef jour As Integer, ByRef heure As TimeSpan) As Boolean
        jour = -1
        heure = TimeSpan.Zero
        If action Is Nothing Then Return False
        Dim texte As String = action.Substring(action.IndexOf("-"c) + 1).ToLowerInvariant()
        Dim heures As MatchCollection = Regex.Matches(texte, "(?<!\d)([01]?\d|2[0-3])\s*[:h]\s*([0-5]\d)")
        If heures.Count = 0 Then Return False
        Dim derniere As Match = heures(heures.Count - 1)
        heure = New TimeSpan(Integer.Parse(derniere.Groups(1).Value), Integer.Parse(derniere.Groups(2).Value), 0)
        For i As Integer = 0 To 6
            If texte.Contains(Jours(i)) Then jour = i : Return True
        Next
        Dim complete As Date          ' (date ecrite sans le nom du jour, ou dans une autre langue)
        If Date.TryParse(texte.Trim(), complete) AndAlso texte.Trim().Length > 8 Then jour = (CInt(complete.DayOfWeek) + 6) Mod 7
        Return True
    End Function

    ''' <summary>Le moment ou l'ecran noir qui commence a <paramref name="debut"/> se termine ; <paramref name="debut"/> si la cellule est illisible.</summary>
    Friend Function FinDuNoir(action As String, debut As Date) As Date
        Dim jour As Integer
        Dim heure As TimeSpan
        If Not Lire(action, jour, heure) Then Return debut
        Dim moment As Date = debut.Date + heure
        If jour >= 0 Then moment = moment.AddDays((jour - ((CInt(debut.DayOfWeek) + 6) Mod 7) + 7) Mod 7)
        If moment <= debut Then moment = moment.AddDays(If(jour >= 0, 7, 1))
        Return moment
    End Function

    Friend Function Texte(jour As Integer, heure As TimeSpan) As String
        Return "Jusquau - " & If(jour >= 0, NomDuJour(jour) & " ", "") & heure.ToString("hh\:mm")
    End Function

End Module
