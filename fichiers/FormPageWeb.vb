Option Strict On
Option Explicit On

Imports Microsoft.Web.WebView2.Core
Imports System.Threading.Tasks

''' <summary>Navigateur invisible (hors de l'ecran, sans son) qui ouvre une page internet et en rend le texte a lire (type « Texte Vocal »,
''' 03/12/2026 : « lire le texte d'un site internet »).</summary>
Public Class FormPageWeb

    ' Le texte de l'article : titres, paragraphes et listes de la zone principale de la page, sans les menus, pieds de page et encadres.
    Private Const Extraction As String =
        "(function(){" &
        "function visible(e){return e.getClientRects().length>0;}" &
        "var zones=Array.prototype.slice.call(document.querySelectorAll('article, main, [role=main]')).filter(visible);" &
        "var zone=null,taille=0;zones.forEach(function(z){var n=(z.innerText||'').length;if(n>taille){zone=z;taille=n;}});" &
        "if(!zone||taille<400)zone=document.body;if(!zone)return '';" &
        "var morceaux=[],titre=zone.querySelector('h1')?'':(document.querySelector('h1')||{}).innerText;if(titre)morceaux.push(titre.trim());" &
        "zone.querySelectorAll('h1,h2,h3,h4,p,li,blockquote,pre').forEach(function(e){" &
        "if(!visible(e)||e.closest('nav,footer,aside,form,[aria-hidden=true],[role=navigation],[role=dialog]'))return;" &
        "if(e.parentElement&&e.parentElement.closest('p,li,blockquote,pre,h1,h2,h3,h4'))return;" &
        "var t=(e.innerText||'').trim();if(!t)return;" &
        "var liens=0;e.querySelectorAll('a').forEach(function(a){liens+=(a.innerText||'').length;});" &
        "if(e.tagName==='LI'&&liens>t.length*0.7)return;" &
        "morceaux.push(t);});" &
        "var r=morceaux.join('\n\n');" &
        "if(r.length<200)r=(zone.innerText||'').trim();" &
        "return r.replace(/\[\s*(\d+|note\s*\d+|N\s*\d+|a|b|c)\s*\]/gi,'');})()"          ' (renvois « [12] » : pas a lire)

    Protected Overrides ReadOnly Property ShowWithoutActivation As Boolean
        Get
            Return True
        End Get
    End Property

    Friend Async Function LireLeTexte(adresse As String) As Task(Of String)
        Dim dossier As String = IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Slide", "PageWeb")
        Dim milieu As CoreWebView2Environment = Await CoreWebView2Environment.CreateAsync(Nothing, dossier)
        Await Navigateur.EnsureCoreWebView2Async(milieu)
        Dim page As CoreWebView2 = Navigateur.CoreWebView2
        ProcessusLie.Lier(CInt(page.BrowserProcessId), "Page web")
        page.IsMuted = True
        ' La page est seulement lue : ni nouvelle fenetre, ni telechargement, ni boite de dialogue.
        page.Settings.AreDefaultScriptDialogsEnabled = False
        AddHandler page.NewWindowRequested, Sub(s, e) e.Handled = True
        AddHandler page.DownloadStarting, Sub(s, e) e.Cancel = True

        Dim chargee As New TaskCompletionSource(Of String)
        AddHandler page.NavigationCompleted, Sub(s, e) chargee.TrySetResult(If(e.IsSuccess, "", e.WebErrorStatus.ToString()))
        page.Navigate(adresse)
        Dim premiere As Task = Await Task.WhenAny(chargee.Task, Task.Delay(25000))
        If premiere Is chargee.Task AndAlso chargee.Task.Result <> "" AndAlso chargee.Task.Result <> "OperationCanceled" Then
            Throw New InvalidOperationException("la page ne s'ouvre pas (" & chargee.Task.Result & ")")
        End If

        ' Beaucoup de sites ecrivent leur texte apres le chargement : on attend qu'il ne grandisse plus.
        Dim texte As String = ""
        For essai As Integer = 1 To 6
            Await Task.Delay(1500)
            Dim reponse As String = Await page.ExecuteScriptAsync(Extraction)
            Dim lu As String = If(System.Text.Json.JsonSerializer.Deserialize(Of String)(reponse), "")
            Dim stable As Boolean = lu.Length > 0 AndAlso lu.Length <= texte.Length
            If lu.Length > texte.Length Then texte = lu
            If stable AndAlso texte.Length >= 200 Then Exit For
        Next
        Return texte.Trim()
    End Function

End Class
