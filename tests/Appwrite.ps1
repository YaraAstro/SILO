#requires -Version 7.4
param(
    [Parameter(Mandatory)][ValidateSet('ParentA','ParentB','RecoverA','Device','Reconnect','Logout')]
    [string]$Mode,
    [switch]$CreateFixture,
    [switch]$WaitForRow,
    [switch]$SignInOnly,
    [switch]$RequireWindowsRestart,
    [uri]$Endpoint = 'https://sgp.cloud.appwrite.io/v1',
    [ValidatePattern('^[A-Za-z0-9][A-Za-z0-9._-]{0,35}$')][string]$Project = '6b264f9500003d93cf6d'
)
$ErrorActionPreference = 'Stop'
if (($CreateFixture -or $SignInOnly) -and $Mode -notin 'ParentA','ParentB','Device') { throw 'Choose a fixture identity' }
if ($CreateFixture -and ($Endpoint.AbsoluteUri -cne 'https://sgp.cloud.appwrite.io/v1' -or $Project -cne '6b264f9500003d93cf6d')) { throw 'Test project only' }
if (!$IsWindows -or $Endpoint.Scheme -ne 'https' -or $Endpoint.UserInfo -or
    $Endpoint.PathAndQuery -cne '/v1' -or $Endpoint.Fragment) { throw 'Windows and an HTTPS /v1 endpoint required' }
$store = Join-Path $env:LOCALAPPDATA "SiloPhase0/$Project.session"
if ($RequireWindowsRestart) {
    if ($Mode -ne 'Reconnect') { throw 'Use the restart check with Reconnect only' }
    if (!(Test-Path -LiteralPath $store -PathType Leaf)) { throw 'No device session stored for this Windows profile' }
    $boot = (Get-CimInstance Win32_OperatingSystem).LastBootUpTime
    if (!$boot -or $boot -le (Get-Item -LiteralPath $store).LastWriteTime) {
        Write-Host 'BLOCKED: no Windows restart since the saved device session. No network request made.'
        exit 2
    }
    Write-Host 'Windows boot occurred after the device session was saved.'
}
$handler = [Net.Http.HttpClientHandler]::new()
$handler.AllowAutoRedirect = $false
$client = [Net.Http.HttpClient]::new($handler)
$client.DefaultRequestHeaders.Add('X-Appwrite-Project', $Project)
$client.Timeout = [TimeSpan]::FromSeconds(20)
$rows = '/tablesdb/phase0/tables/checks/rows'
$change = @{data=@{marker='verified'}}
$step = 'setup'

function Read-PrivateValue($prompt) {
    [Net.NetworkCredential]::new('', (Read-Host $prompt -AsSecureString)).Password
}

function Invoke-Probe($method, $route, $body = $null, [int[]]$expected = @(200)) {
    $script:step = "$method $route"
    $request = [Net.Http.HttpRequestMessage]::new([Net.Http.HttpMethod]::new($method), "$Endpoint$route")
    try {
        if ($null -ne $body) {
            $request.Content = [Net.Http.StringContent]::new(
                ($body | ConvertTo-Json -Compress), [Text.Encoding]::UTF8, 'application/json')
        }
        $response = $client.Send($request)
        $code = [int]$response.StatusCode
        Write-Host "$method $route HTTP $code"
        if ($code -notin $expected) { throw 'Unexpected response' }
        if ($code -eq 200) {
            return ($response.Content.ReadAsStringAsync().GetAwaiter().GetResult() | ConvertFrom-Json)
        }
    } finally {
        if ($response) { $response.Dispose() }
        $request.Dispose()
    }
}

function Assert-Identity($id) {
    if ((Invoke-Probe GET /account).'$id' -cne $id) { throw 'Wrong account' }
}

function Assert-RestrictedRow($row) {
    # A hidden read can return 404. A missing row also returns 404 for PATCH.
    # Require an explicit authorization denial on write to distinguish these.
    $null = Invoke-Probe GET "$rows/$row" $null @(401,403,404)
    $null = Invoke-Probe PATCH "$rows/$row" $change @(401,403)
}

try {
    if ($Mode -in 'Reconnect','Logout') {
        $saved = ConvertTo-SecureString (Get-Content -LiteralPath $store -Raw).Trim()
        $record = [Net.NetworkCredential]::new('', $saved).Password | ConvertFrom-Json
        if ($record.endpoint -cne $Endpoint.AbsoluteUri -or $record.project -cne $Project) { throw 'Wrong project' }
        $handler.CookieContainer.SetCookies($Endpoint, $record.cookie)
        if ($Mode -eq 'Logout') {
            Assert-Identity 'deviceA'
            $null = Invoke-Probe DELETE /account/sessions/current $null 204
            Remove-Item -LiteralPath $store
            Write-Host 'Device signed out'
            return
        }
    } else {
        if ($CreateFixture) {
            $id = switch ($Mode) { ParentA {'parentA'} ParentB {'parentB'} Device {'deviceA'} }
            $email = "silo-phase0-$id@example.com"
            $password = [Convert]::ToHexString([Security.Cryptography.RandomNumberGenerator]::GetBytes(20)) + 'a!1'
            $null = Invoke-Probe POST /account @{userId=$id;email=$email;password=$password} 201
        } else {
            $email = Read-PrivateValue 'Fictional test email'
        }
        if ($Mode -eq 'RecoverA') {
            $null = Invoke-Probe POST /account/recovery @{email=$email;url='http://localhost:8765/reset'} 201
            $link = [uri](Read-PrivateValue 'Paste reset link privately from test inbox')
            if ($link.GetLeftPart([UriPartial]::Path) -cne 'http://localhost:8765/reset') { throw 'Wrong callback' }
            $query = [Web.HttpUtility]::ParseQueryString($link.Query)
            if ($query['userId'] -cne 'parentA' -or !$query['secret']) { throw 'Wrong recovery' }
            $password = Read-PrivateValue 'New test password'
            $null = Invoke-Probe PUT /account/recovery @{userId='parentA';secret=$query['secret'];password=$password}
        } elseif (!$CreateFixture) {
            $password = Read-PrivateValue 'Test password'
        }
        $null = Invoke-Probe POST /account/sessions/email @{email=$email;password=$password} 201
    }

    if ($Mode -in 'Device','Reconnect') {
        Assert-Identity 'deviceA'
        if (!$SignInOnly) {
            if ((Invoke-Probe GET "$rows/deviceA").'$id' -cne 'deviceA') { throw 'Wrong device row' }
            Assert-RestrictedRow 'ownerA'
            Assert-RestrictedRow 'ownerB'
            $null = Invoke-Probe PATCH "$rows/deviceA" $change @(401,403)
        }
        if ($Mode -eq 'Device') {
            $cookie = $handler.CookieContainer.GetCookies($Endpoint)["a_session_$Project"]
            if (!$cookie -or !$cookie.Secure) { throw 'Secure cookie missing' }
            $json = @{endpoint=$Endpoint.AbsoluteUri;project=$Project;cookie="$($cookie.Name)=$($cookie.Value); Path=/; Secure"} | ConvertTo-Json
            $protected = ConvertFrom-SecureString (ConvertTo-SecureString $json -AsPlainText -Force)
            $null = [IO.Directory]::CreateDirectory((Split-Path $store))
            Set-Content -LiteralPath $store -Value $protected -NoNewline
        }
    } else {
        $own, $other = if ($Mode -eq 'ParentB') { 'B','A' } else { 'A','B' }
        try {
            Assert-Identity "parent$own"
            if (!$SignInOnly) {
                if ($WaitForRow) {
                    for ($attempt = 0; $attempt -lt 40; $attempt++) {
                        if (Invoke-Probe GET "$rows/owner$own" $null @(200,401,403,404)) { break }
                        Start-Sleep -Seconds 15
                    }
                }
                if ((Invoke-Probe GET "$rows/owner$own").'$id' -cne "owner$own") { throw 'Wrong owner row' }
                $updated = Invoke-Probe PATCH "$rows/owner$own" $change
                if ($updated.'$id' -cne "owner$own" -or $updated.marker -cne 'verified') { throw 'Update failed' }
                Assert-RestrictedRow "owner$other"
            }
        } finally {
            $lastCheck = $step
            $null = Invoke-Probe DELETE /account/sessions/current $null 204
            $null = Invoke-Probe GET /account $null @(401,403)
            $step = $lastCheck
        }
    }
    if ($SignInOnly) { Write-Host "$Mode sign-in only" }
    else { Write-Host "$Mode checks completed" }
} catch {
    Write-Host "FAILED during $step. Check configuration, user ID and HTTP status privately."
    exit 1
} finally {
    $client.Dispose()
}
