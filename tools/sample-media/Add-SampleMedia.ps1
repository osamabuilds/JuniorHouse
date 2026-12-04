<#
.SYNOPSIS
  Puts the sample test photos on matching products in a LOCAL Romp stack, by collection, audience and category.

.DESCRIPTION
  For each photo in photos/<collection>/<girls|boys>/<category>/ (see photos/manifest.tsv) the script finds products
  whose audience (Girls/Boys) and category match, preferring products in the same collection (Winter/Summer), and
  uploads the photo through the admin API (POST /api/catalog/products/{id}/images) with its alt text.
  Products that already have a picture are skipped unless -Force is given. Nothing is published or deleted.

  Development only: a Development host signs every request in as a dev staff user. Never run this against a server.
  The photos are Pexels stock photos for TESTING ONLY (see README.md); they are not Romp products.

.EXAMPLE
  powershell -ExecutionPolicy Bypass -File tools\sample-media\Add-SampleMedia.ps1
.EXAMPLE
  powershell -ExecutionPolicy Bypass -File tools\sample-media\Add-SampleMedia.ps1 -DryRun
#>
[CmdletBinding()]
param(
    [string]$Api = 'http://localhost:5051',
    [switch]$Force,
    [switch]$DryRun,
    # Only for a stack with real sign-in (the secure compose files). Not needed against a Development stand-in user.
    [string]$UserName,
    [string]$Password = $env:ROMP_ADMIN_PASSWORD,
    [string]$MfaSecret = $env:ROMP_ADMIN_MFA_SECRET,
    # The Origin the API accepts for sign-in (the admin app's address).
    [string]$Origin = 'http://localhost:4201'
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Net.Http

if ($Api -notmatch '^https?://(localhost|127\.0\.0\.1)(:\d+)?$') {
    throw "Refusing to run against '$Api'. This script is for a local development stack only."
}

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$manifest = Join-Path $root 'photos\manifest.tsv'
$handler = New-Object System.Net.Http.HttpClientHandler
$handler.CookieContainer = New-Object System.Net.CookieContainer
$client = New-Object System.Net.Http.HttpClient $handler
$client.Timeout = [TimeSpan]::FromSeconds(60)
$client.DefaultRequestHeaders.Add('Origin', $Origin)

function Get-Totp([string]$base32) {
    $alphabet = 'ABCDEFGHIJKLMNOPQRSTUVWXYZ234567'
    $bits = ''
    foreach ($ch in ($base32.ToUpper() -replace '[^A-Z2-7]', '').ToCharArray()) { $bits += [Convert]::ToString($alphabet.IndexOf($ch), 2).PadLeft(5, '0') }
    $key = [byte[]]@(for ($i = 0; $i + 8 -le $bits.Length; $i += 8) { [Convert]::ToByte($bits.Substring($i, 8), 2) })
    $msg = [BitConverter]::GetBytes([long][Math]::Floor([DateTimeOffset]::UtcNow.ToUnixTimeSeconds() / 30))
    [Array]::Reverse($msg)
    $hash = [System.Security.Cryptography.HMACSHA1]::new($key).ComputeHash($msg)
    $o = $hash[-1] -band 0xF
    $n = (([int]$hash[$o] -band 0x7F) -shl 24) -bor ([int]$hash[$o + 1] -shl 16) -bor ([int]$hash[$o + 2] -shl 8) -bor [int]$hash[$o + 3]
    return ($n % 1000000).ToString('000000')
}

function Send-Json([string]$path, $body) {
    $content = New-Object System.Net.Http.StringContent (($body | ConvertTo-Json -Compress)), ([Text.Encoding]::UTF8), 'application/json'
    $resp = $client.PostAsync("$Api$path", $content).Result
    if (-not $resp.IsSuccessStatusCode) { throw "POST $path failed: $([int]$resp.StatusCode) $($resp.Content.ReadAsStringAsync().Result)" }
    # Windows PowerShell's cookie jar drops a cookie whose path is not a prefix of the request path (the two-step cookie is
    # set on /api/auth/mfa by a request to /api/auth/sign-in), so add every Set-Cookie by hand.
    $headers = $null
    if ($resp.Headers.TryGetValues('Set-Cookie', [ref]$headers)) {
        foreach ($line in $headers) {
            $parts = $line -split ';' | ForEach-Object { $_.Trim() }
            $pair = $parts[0] -split '=', 2
            $cookiePath = '/'
            foreach ($p in ($parts | Select-Object -Skip 1)) { if ($p -match '^path=(.+)$') { $cookiePath = $Matches[1] } }
            $handler.CookieContainer.Add((New-Object System.Net.Cookie $pair[0], $pair[1], $cookiePath, ([Uri]$Api).Host))
        }
    }
    return $resp.Content.ReadAsStringAsync().Result
}

if ($UserName) {
    if (-not $Password) { throw 'Give the password with -Password or the ROMP_ADMIN_PASSWORD environment variable.' }
    Write-Host "Signing in as $UserName ..."
    $status = (Send-Json '/api/auth/sign-in' @{ userName = $UserName; password = $Password }) | ConvertFrom-Json
    if ($status.status -eq 'mfa_required') {
        if (-not $MfaSecret) { throw 'Sign-in needs a two-step code: give -MfaSecret or ROMP_ADMIN_MFA_SECRET (the key shown when you set up the authenticator).' }
        Send-Json '/api/auth/mfa/verify' @{ code = (Get-Totp $MfaSecret) } | Out-Null
    }
    $me = $client.GetAsync("$Api/api/auth/me").Result.Content.ReadAsStringAsync().Result | ConvertFrom-Json
    if ($me.scope -ne 'Full') { throw "Signed in, but the session is limited ($($me.scope)): finish the password change and two-step setup in the admin first." }
    $client.DefaultRequestHeaders.Add('X-Romp-Csrf', $me.csrfToken)
}

function Get-Json([string]$path) {
    $response = $client.GetAsync("$Api$path").Result
    if (-not $response.IsSuccessStatusCode) {
        throw "GET $path failed: $([int]$response.StatusCode) $($response.ReasonPhrase). Is the API running in Development on $Api?"
    }
    return $response.Content.ReadAsStringAsync().Result | ConvertFrom-Json
}

# Words that identify each category, whatever the lookup is called in your database.
$categoryWords = @{
    'jackets'  = 'jacket|outerwear|coat|puffer'
    'sweaters' = 'sweater|sweatshirt|knit|jumper|hoodie'
    'trousers' = 'trouser|jean|pant|jogger|bottom'
    'shorts'   = 'short'
    't-shirts' = 't-shirt|tshirt|tee|top'
    'dresses'  = 'dress'
}

Write-Host "Reading lookups and products from $Api ..."
$genders = Get-Json '/api/ref/genders'
$categories = Get-Json '/api/ref/categories'
$collections = Get-Json '/api/ref/collections'

$products = @()
$page = 1
do {
    $result = Get-Json "/api/catalog/products/?page=$page&pageSize=100"
    $products += $result.items
    $page++
} while ($products.Count -lt $result.totalCount -and $result.items.Count -gt 0)
Write-Host "$($products.Count) products found."
if ($products.Count -eq 0) { Write-Warning 'No products yet: create some in the admin (Catalog > Products) first.'; return }

# Full details (collections) and current pictures, once per product.
$details = @{}
foreach ($p in $products) {
    $full = Get-Json "/api/catalog/products/$($p.id)"
    $images = Get-Json "/api/catalog/products/$($p.id)/images"
    $details[$p.id] = [pscustomobject]@{
        Row         = $p
        Collections = @($full.collectionIds | Where-Object { $null -ne $_ })
        HasImage    = (@($images | Where-Object { $null -ne $_ }).Count -gt 0)
    }
}

function Find-Products([string]$collection, [string]$audience, [string]$category) {
    $genderIds = @($genders | Where-Object { $_.name -match "^$($audience.TrimEnd('s'))" -or $_.code -match "^$($audience.TrimEnd('s'))" } | ForEach-Object { $_.id })
    $words = $categoryWords[$category]
    $categoryIds = @($categories | Where-Object { $_.name -match $words -or $_.code -match $words } | ForEach-Object { $_.id })
    $collectionIds = @($collections | Where-Object { $_.name -match $collection -or $_.code -match $collection } | ForEach-Object { $_.id })

    $candidates = @($details.Values | Where-Object {
        ($genderIds -contains $_.Row.genderId) -and ($categoryIds -contains $_.Row.categoryId) -and ($Force -or -not $_.HasImage)
    })
    $inCollection = @($candidates | Where-Object { $c = $_.Collections; @($collectionIds | Where-Object { $c -contains $_ }).Count -gt 0 })
    if ($inCollection.Count -gt 0) { return $inCollection }
    return $candidates
}

function Send-Photo([long]$productId, [string]$file, [string]$alt) {
    for ($attempt = 1; $attempt -le 5; $attempt++) {
        $form = New-Object System.Net.Http.MultipartFormDataContent
        $form.Add((New-Object System.Net.Http.StringContent('sample-media script')), 'actingPerson')
        $form.Add((New-Object System.Net.Http.StringContent($alt)), 'altText')
        $data = [System.IO.File]::ReadAllBytes($file)
        $bytes = New-Object System.Net.Http.ByteArrayContent -ArgumentList (,$data)
        $bytes.Headers.ContentType = [System.Net.Http.Headers.MediaTypeHeaderValue]::Parse('image/jpeg')
        $form.Add($bytes, 'file', [System.IO.Path]::GetFileName($file))
        $response = $client.PostAsync("$Api/api/catalog/products/$productId/images", $form).Result
        if ($response.IsSuccessStatusCode) { return $true }
        if ([int]$response.StatusCode -eq 429) {
            $wait = 15
            if ($response.Headers.RetryAfter -and $response.Headers.RetryAfter.Delta) { $wait = [int]$response.Headers.RetryAfter.Delta.TotalSeconds + 1 }
            Write-Host "   rate limited, waiting $wait s ..."
            Start-Sleep -Seconds $wait
            continue
        }
        Write-Warning "   upload failed: $([int]$response.StatusCode) $($response.Content.ReadAsStringAsync().Result)"
        return $false
    }
    return $false
}

$rows = Get-Content $manifest | Select-Object -Skip 1 | Where-Object { $_.Trim() } | ForEach-Object {
    $f = $_ -split "`t"
    [pscustomobject]@{ Folder = $f[0]; File = $f[1]; Alt = $f[3] }
}

$used = @{}
$done = 0
foreach ($group in ($rows | Group-Object Folder)) {
    $parts = $group.Name -split '/'
    $targets = @(Find-Products $parts[0] $parts[1] $parts[2] | Where-Object { -not $used.ContainsKey($_.Row.id) })
    if ($targets.Count -eq 0) {
        Write-Host "[$($group.Name)] no matching product without a picture: skipped."
        continue
    }
    $i = 0
    foreach ($photo in $group.Group) {
        if ($i -ge $targets.Count) { break }
        $target = $targets[$i].Row
        $path = Join-Path $root ("photos\" + $group.Name.Replace('/', '\') + "\" + $photo.File)
        Write-Host "[$($group.Name)] $($photo.File) -> $($target.name) (#$($target.id))"
        if (-not $DryRun) {
            if (Send-Photo $target.id $path $photo.Alt) { $done++ }
            Start-Sleep -Milliseconds 600
        }
        $used[$target.id] = $true
        $i++
    }
}

if ($DryRun) { Write-Host "`nDry run: nothing was uploaded." } else { Write-Host "`n$done photo(s) uploaded. Pictures are processed in the background: refresh the shop after a few seconds." }
Write-Host 'Only published products appear on the shop. Collections and the mega menu use the newest product picture in each collection.'
