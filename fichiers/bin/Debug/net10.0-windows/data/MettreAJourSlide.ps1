# Mise a jour de secours de Slide (20/12/2026) : met Slide a jour SANS passer par Slide lui-meme.
# Utile quand « Rechercher une mise a jour » ne marche pas. Meme source et memes controles que Slide :
#   1. le dossier de publication du reseau (V:\VBstudio.Net10\Slide\Publication) s'il est joignable ;
#   2. sinon le depot GitHub public (manifeste signe : une mise a jour sans signature valide est refusee) ;
#   - chaque fichier est controle (taille et SHA-256) avant d'etre installe ;
#   - l'ancien fichier est renomme « nom.old_xxxxxxxx » (jamais efface) : une erreur defait tout ;
#   - le dossier data (photos, videos, reglages du poste) n'est JAMAIS touche, sauf avec -AvecLesDonnees (medias publies seulement).
# Utilisation : double-clic sur MettreAJourSlide.cmd (ou : powershell -File MettreAJourSlide.ps1 [-Dossier "C:\...\net10.0-windows"] [-VerifierSeulement]).
param(
    [string]$VersionMenu = "",          # numero de la version en place (donne par le menu de Slide)
    [string]$Dossier = "",                 # le dossier du programme (celui qui contient slide.exe) ; sinon trouve tout seul
    [string]$Publication = "V:\VBstudio.Net10\Slide\Publication",
    [string]$Adresse = "https://raw.githubusercontent.com/Jacobgabsi/slide-maj/main/",
    [switch]$VerifierSeulement,            # ne change rien : dit seulement ce qui serait mis a jour
    [switch]$AvecLesDonnees,               # met aussi a jour les medias publies de data (long)
    [switch]$SansPause,
    [switch]$SansIcone                     # pour les essais
)

$ErrorActionPreference = 'Stop'
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
$ClePublique = 'RUNTMSAAAABmlc0UuBd6zjvtIkQKZ5oO1xysKeArlXVJ9jgVq97xuaSwtdkxJtSir/03NVDGMspBPhDta4z9U74E2XbtQIrd'
$Prefixe = 'bin/Debug/net10.0-windows/'

function Dire($texte, $couleur = 'Gray') { Write-Host $texte -ForegroundColor $couleur }
function Fin($code) {
    if (-not $SansPause) { Write-Host ''; Read-Host 'Appuyez sur Entree pour fermer' | Out-Null }
    exit $code
}

try {
    # --- Le dossier du programme -------------------------------------------------------------
    if ($Dossier -eq '') {
        $candidats = @()
        if ($PSScriptRoot) { $candidats += $PSScriptRoot; $candidats += (Split-Path $PSScriptRoot -Parent) }
        $p = Get-Process slide -ErrorAction SilentlyContinue | Select-Object -First 1
        if ($p -and $p.Path) { $candidats += (Split-Path $p.Path -Parent) }
        foreach ($c in $candidats) { if ($c -and (Test-Path (Join-Path $c 'slide.dll'))) { $Dossier = $c; break } }
    }
    if ($Dossier -eq '' -or -not (Test-Path (Join-Path $Dossier 'slide.dll'))) {
        Add-Type -AssemblyName System.Windows.Forms
        $d = New-Object System.Windows.Forms.FolderBrowserDialog
        $d.Description = 'Choisissez le dossier du programme Slide (celui qui contient slide.exe)'
        if ($d.ShowDialog() -ne 'OK') { throw 'Aucun dossier choisi.' }
        $Dossier = $d.SelectedPath
    }
    $Dossier = (Resolve-Path $Dossier).Path.TrimEnd('\')
    if (-not (Test-Path (Join-Path $Dossier 'slide.dll'))) { throw "Ce dossier ne contient pas slide.dll : $Dossier" }
    $fin = '\bin\Debug\net10.0-windows'
    $plat = -not $Dossier.EndsWith($fin, [StringComparison]::OrdinalIgnoreCase)       # programme sans dossier de projet (copie plate)
    $racine = if ($plat) { $Dossier } else { $Dossier.Substring(0, $Dossier.Length - $fin.Length) }
    Dire "Programme : $Dossier"
    try { if ((Get-Content (Join-Path $racine 'poste_source.txt') -ErrorAction Stop).Trim() -ieq $env:COMPUTERNAME) { throw 'Ce PC est celui qui publie Slide : il ne se met jamais a jour (rien a faire).' } } catch [System.Management.Automation.ItemNotFoundException] {} catch [System.Management.Automation.ActionPreferenceStopException] {}

    # --- Version actuelle ----------------------------------------------------------------------
    $versionActuelle = ''
    $fv = (Get-Item (Join-Path $Dossier 'slide.dll')).VersionInfo
    $versionActuelle = "$($fv.FileVersion)"
    $fichierVersion = Join-Path $Dossier 'data\settings\Log.log'
    if (Test-Path $fichierVersion) {
        $m = Select-String -Path $fichierVersion -Pattern 'Slide (\d+\.\d+)' -AllMatches | Select-Object -Last 1
        if ($m) { $versionActuelle = $m.Matches[$m.Matches.Count - 1].Groups[1].Value }
    }
    Dire "Version installee ici (d'apres le journal) : $versionActuelle"

    # --- Le manifeste : dossier reseau d'abord, GitHub ensuite -------------------------------------
    $origine = ''; $octets = $null; $baseWeb = ''
    if ($Publication -ne '' -and (Test-Path -LiteralPath ($Publication.TrimEnd('\') + '\manifeste.json') -ErrorAction SilentlyContinue)) {
        $octets = [IO.File]::ReadAllBytes($Publication.TrimEnd('\') + '\manifeste.json')
        $origine = 'dossier'
        Dire "Source : dossier du reseau ($Publication)" 'Cyan'
    } else {
        $client = New-Object Net.WebClient
        $client.Headers['User-Agent'] = 'Slide-secours'
        $base = $Adresse
        try {   # adresse figee sur le dernier commit (jamais en cache)
            $m = [regex]::Match($Adresse, '^https://raw\.githubusercontent\.com/([^/]+)/([^/]+)/([^/]+)/$')
            if ($m.Success) {
                $client.Headers['Accept'] = 'application/vnd.github.sha'
                $sha = $client.DownloadString("https://api.github.com/repos/$($m.Groups[1].Value)/$($m.Groups[2].Value)/commits/$($m.Groups[3].Value)").Trim()
                if ($sha -match '^[0-9a-fA-F]{40}$') { $base = "https://raw.githubusercontent.com/$($m.Groups[1].Value)/$($m.Groups[2].Value)/$sha/" }
                $client.Headers.Remove('Accept')
            }
        } catch { $client.Headers.Remove('Accept') }
        $octets = $client.DownloadData($base + 'manifeste.json')
        $signature = $client.DownloadString($base + 'manifeste.sig').Trim()
        $cle = [Security.Cryptography.CngKey]::Import([Convert]::FromBase64String($ClePublique), [Security.Cryptography.CngKeyBlobFormat]::EccPublicBlob)
        $ecdsa = New-Object Security.Cryptography.ECDsaCng($cle)
        if (-not $ecdsa.VerifyData($octets, [Convert]::FromBase64String($signature), [Security.Cryptography.HashAlgorithmName]::SHA256)) {
            throw 'Signature du manifeste invalide : mise a jour refusee.'
        }
        $origine = 'web'; $baseWeb = $base
        Dire 'Source : GitHub (manifeste signe, signature valide)' 'Cyan'
    }
    $manifeste = [Text.Encoding]::UTF8.GetString($octets).TrimStart([char]0xFEFF) | ConvertFrom-Json
    $versionPubliee = "$($manifeste.version)"
    Dire "Version publiee : $versionPubliee" 'Cyan'

    # --- Ce qui differe --------------------------------------------------------------------------
    function Exclu($relatif) {
        $s = $relatif.ToLowerInvariant()
        if ($s -like '*.old_*' -or $s.EndsWith('.pdb') -or $s.EndsWith('.log') -or $s.EndsWith('.tmp') -or $s.EndsWith('.accdb') -or $s.Contains('.accdb')) { return $true }
        $nom = $s.Split('/')[-1]
        if ($nom -eq 'gmail.txt' -or $nom -eq 'tailscale_cle.txt' -or $nom -eq 'slide.accdb' -or $nom.StartsWith('iptv')) { return $true }
        if ($s.Contains('/data/settings/')) { return $true }
        return $false
    }
    $aFaire = @()
    $nbVus = 0
    foreach ($f in $manifeste.fichiers) {
        $chemin = ("$($f.chemin)").Replace('\', '/').Trim('/')
        if ($chemin -eq '') { continue }
        $dansProgramme = $chemin.StartsWith($Prefixe, [StringComparison]::OrdinalIgnoreCase)
        if (-not $dansProgramme) { continue }                      # (les sources du projet : pas necessaires pour faire tourner Slide)
        if (Exclu $chemin) { continue }
        $dansData = $chemin.ToLowerInvariant().Contains('/data/')
        if ($dansData -and -not $AvecLesDonnees) { continue }
        $rel = $chemin.Substring($Prefixe.Length).Replace('/', '\')
        $local = if ($plat) { Join-Path $Dossier $rel } else { Join-Path $racine ($chemin.Replace('/', '\')) }
        $nbVus++
        $meme = $false
        if (Test-Path -LiteralPath $local) {
            $info = Get-Item -LiteralPath $local
            if ($info.Length -eq [int64]$f.taille) {
                $h = (Get-FileHash -LiteralPath $local -Algorithm SHA256).Hash.ToLowerInvariant()
                $meme = ($h -eq ("$($f.sha256)").ToLowerInvariant())
            }
        }
        if (-not $meme) { $aFaire += [pscustomobject]@{ Chemin = $chemin; Local = $local; Taille = [int64]$f.taille; Sha = ("$($f.sha256)").ToLowerInvariant() } }
    }
    $mo = [math]::Round((($aFaire | Measure-Object Taille -Sum).Sum) / 1MB, 1)
    Dire "$nbVus fichier(s) du programme controles : $($aFaire.Count) a mettre a jour ($mo Mo)."
    if ($aFaire.Count -eq 0) { Dire 'Slide est deja a jour : rien a faire.' 'Green'; Fin 0 }
    foreach ($a in $aFaire | Select-Object -First 15) { Dire "   - $($a.Chemin)" }
    if ($VerifierSeulement) { Dire 'Verification seulement : rien n a ete change.' 'Yellow'; Fin 0 }

    # --- Telechargement dans un dossier de travail (rien n'est installe avant que tout soit pret) ------
    $travail = Join-Path $racine 'maj\secours'
    if (Test-Path $travail) { Remove-Item $travail -Recurse -Force }
    New-Item -ItemType Directory -Path $travail -Force | Out-Null
    $client2 = New-Object Net.WebClient
    $client2.Headers['User-Agent'] = 'Slide-secours'
    $i = 0
    foreach ($a in $aFaire) {
        $i++
        $dest = Join-Path $travail ($a.Chemin.Replace('/', '\'))
        New-Item -ItemType Directory -Path (Split-Path $dest -Parent) -Force | Out-Null
        $ok = $false
        $sources = @()
        if ($origine -eq 'dossier') { $sources += ,@('copie', (Join-Path (Join-Path $Publication 'fichiers') ($a.Chemin.Replace('/', '\')))) }
        else {
            $url = $baseWeb + 'fichiers/' + (($a.Chemin.Split('/') | ForEach-Object { [Uri]::EscapeDataString($_) }) -join '/')
            $sources += ,@('web', $url)
            $sansCommit = [regex]::Replace($url, '(raw\.githubusercontent\.com/[^/]+/[^/]+/)[0-9a-fA-F]{40}/', '${1}main/')
            if ($sansCommit -ne $url) { $sources += ,@('web', $sansCommit) }
        }
        foreach ($s in $sources) {
            for ($essai = 1; $essai -le 5 -and -not $ok; $essai++) {
                try {
                    if (Test-Path $dest) { Remove-Item $dest -Force }
                    if ($s[0] -eq 'copie') { Copy-Item -LiteralPath $s[1] -Destination $dest -Force } else { $client2.DownloadFile($s[1], $dest) }
                    $h = (Get-FileHash -LiteralPath $dest -Algorithm SHA256).Hash.ToLowerInvariant()
                    if ((Get-Item -LiteralPath $dest).Length -eq $a.Taille -and $h -eq $a.Sha) { $ok = $true }
                    else { Dire "   essai $essai : fichier recu different de celui annonce ($($a.Chemin))" 'Yellow'; Start-Sleep -Seconds (2 * $essai) }
                } catch {
                    Dire "   essai $essai : $($_.Exception.Message) ($($a.Chemin))" 'Yellow'
                    Start-Sleep -Seconds (2 * $essai)
                }
            }
            if ($ok) { break }
        }
        if (-not $ok) { throw "Impossible de recuperer $($a.Chemin) : rien n'a ete installe." }
        Write-Progress -Activity 'Telechargement de la mise a jour de Slide' -Status "$i / $($aFaire.Count)" -PercentComplete (100 * $i / $aFaire.Count)
    }
    Write-Progress -Activity 'Telechargement de la mise a jour de Slide' -Completed
    Dire 'Tous les fichiers sont recus et controles.' 'Green'

    # --- L'ancienne version est gardee (maj\precedente), comme le fait Slide : icone du Bureau et retour automatique ---
    $maj = Join-Path $racine 'maj'
    $essai = Join-Path $maj 'essai.txt'
    $copie = Join-Path $maj 'precedente'
    if ($VersionMenu -ne '') { $versionActuelle = $VersionMenu }
    if ((Test-Path -LiteralPath $essai) -and (Test-Path -LiteralPath (Join-Path $copie 'slide.dll'))) {
        Dire 'La version en place n a pas encore fait ses preuves : la copie precedente, sure, est gardee.'
    } else {
        $nouvelle = $copie + '.nouvelle'
        if (Test-Path -LiteralPath $nouvelle) { Remove-Item -LiteralPath $nouvelle -Recurse -Force }
        New-Item -ItemType Directory -Path $nouvelle -Force | Out-Null
        foreach ($fichier in Get-ChildItem -LiteralPath $Dossier -Recurse -File -Force) {
            $rel = $fichier.FullName.Substring($Dossier.Length + 1)
            if ($rel.StartsWith('data\', [StringComparison]::OrdinalIgnoreCase) -or $rel.StartsWith('maj\', [StringComparison]::OrdinalIgnoreCase) -or $rel.Contains('.old_') -or $rel.EndsWith('.pdb')) { continue }
            $dest = Join-Path $nouvelle $rel
            New-Item -ItemType Directory -Path (Split-Path $dest -Parent) -Force | Out-Null
            Copy-Item -LiteralPath $fichier.FullName -Destination $dest -Force
        }
        if (Test-Path -LiteralPath $copie) { Remove-Item -LiteralPath $copie -Recurse -Force }
        Move-Item -LiteralPath $nouvelle -Destination $copie
        Set-Content -LiteralPath (Join-Path $maj 'precedente_version.txt') -Value $versionActuelle -Encoding Ascii
        Dire "Ancienne version gardee dans $copie" 'Green'
    }
    # Les deux scripts de retour (memes textes que ceux ecrits par Slide) et l'icone du Bureau.
    $programme = if ($plat) { '%~dp0..\' } else { '%~dp0..\bin\Debug\net10.0-windows\' }
    $retour = @(
        '@echo off',
        'rem Remet la version precedente de Slide (cree par la mise a jour de secours)',
        'if not exist "%~dp0precedente\slide.dll" exit /b 1',
        'taskkill /f /im slide.exe >nul 2>&1',
        'ping -n 4 127.0.0.1 >nul',
        ('robocopy "%~dp0precedente" "' + $programme + '." /e /r:5 /w:2 /njh /njs /nfl /ndl /np >nul'),
        'if errorlevel 8 exit /b 1',
        ('>"%~dp0version_refusee.txt" echo ' + $versionPubliee),
        'del "%~dp0essai.txt" >nul 2>&1',
        'del "%~dp0installe_le.txt" >nul 2>&1',
        ('start "" /D "' + $programme + '." "' + $programme + 'slide.exe"'),
        'exit /b 0')
    $surveillance = @(
        '@echo off', 'ping -n 61 127.0.0.1 >nul', 'set n=0', 'set m=0', ':boucle',
        'if not exist "%~dp0essai.txt" exit /b 0', 'set /a n+=1', 'if %n% GEQ 36 exit /b 0',
        'tasklist /FI "IMAGENAME eq slide.exe" /NH 2>nul | %SystemRoot%\System32\find.exe /i "slide.exe" >nul',
        'if errorlevel 1 (set /a m+=1) else (set m=0)', 'if %m% GEQ 6 goto restaurer',
        'ping -n 11 127.0.0.1 >nul', 'goto boucle', ':restaurer',
        '>>"%~dp0retour.log" echo %date% %time% la nouvelle version ne demarrait pas : version precedente remise',
        'call "%~dp0RevenirVersionPrecedente.cmd"')
    Set-Content -LiteralPath (Join-Path $maj 'RevenirVersionPrecedente.cmd') -Value $retour -Encoding Ascii
    Set-Content -LiteralPath (Join-Path $maj 'SurveillerVersion.cmd') -Value $surveillance -Encoding Ascii
    if (-not $SansIcone) {
        try {
            $icone = Join-Path ([Environment]::GetFolderPath('DesktopDirectory')) 'Slide - version precedente.cmd'
            [IO.File]::WriteAllText($icone, "@echo off`r`nchcp 65001 >nul`r`ncall `"$(Join-Path $maj 'RevenirVersionPrecedente.cmd')`"`r`n", (New-Object Text.UTF8Encoding($false)))
        } catch { Dire "Icone du Bureau non creee : $($_.Exception.Message)" 'Yellow' }
    }

    # --- Slide doit etre ferme pour etre remplace ----------------------------------------------------
    $etaitLance = $false
    $enCours = Get-Process slide -ErrorAction SilentlyContinue
    if ($enCours) {
        $etaitLance = $true
        Dire 'Slide est ouvert : il est ferme pour installer la mise a jour.' 'Yellow'
        $enCours | ForEach-Object { try { $_.CloseMainWindow() | Out-Null } catch {} }
        Start-Sleep -Seconds 5
        Get-Process slide -ErrorAction SilentlyContinue | ForEach-Object { try { $_.Kill() } catch {} }
        Start-Sleep -Seconds 2
    }

    # --- Installation : ancien renomme, nouveau en place ; une erreur defait tout ---------------------------
    $faits = @()
    try {
        foreach ($a in $aFaire) {
            $source = Join-Path $travail ($a.Chemin.Replace('/', '\'))
            New-Item -ItemType Directory -Path (Split-Path $a.Local -Parent) -Force | Out-Null
            $ancien = ''
            if (Test-Path -LiteralPath $a.Local) {
                $ancien = $a.Local + '.old_' + [guid]::NewGuid().ToString('N').Substring(0, 8)
                Move-Item -LiteralPath $a.Local -Destination $ancien -Force
            }
            $faits += [pscustomobject]@{ Local = $a.Local; Ancien = $ancien }
            Move-Item -LiteralPath $source -Destination $a.Local -Force
        }
    } catch {
        Dire "Erreur pendant l'installation ($($_.Exception.Message)) : retour a l'ancienne version." 'Red'
        foreach ($f in $faits) {
            try {
                if (Test-Path -LiteralPath $f.Local) { Remove-Item -LiteralPath $f.Local -Force }
                if ($f.Ancien -ne '' -and (Test-Path -LiteralPath $f.Ancien)) { Move-Item -LiteralPath $f.Ancien -Destination $f.Local -Force }
            } catch {}
        }
        throw
    }
    foreach ($f in $faits) { if ($f.Ancien -ne '') { try { Remove-Item -LiteralPath $f.Ancien -Force } catch {} } }
    try { Remove-Item $travail -Recurse -Force } catch {}
    Dire "Slide est a jour : version $versionPubliee ($($aFaire.Count) fichier(s) remplace(s))." 'Green'
    if ($etaitLance -and (Test-Path (Join-Path $Dossier 'slide.exe'))) {
        Dire 'Slide est relance.'
        # Surveillance : si la nouvelle version ne tient pas, l'ancienne est remise (Slide efface essai.txt au bout de 20 s).
        Set-Content -LiteralPath $essai -Value $versionPubliee -Encoding Ascii
        Start-Process (Join-Path $Dossier 'slide.exe') -WorkingDirectory $Dossier
        Start-Process cmd.exe -ArgumentList '/c', '.\SurveillerVersion.cmd' -WorkingDirectory $maj -WindowStyle Hidden
    }
    Fin 0
} catch {
    Write-Host ''
    Dire "La mise a jour de secours a echoue : $($_.Exception.Message)" 'Red'
    Dire 'Rien n a ete casse : Slide est reste comme avant.' 'Red'
    Fin 1
}
