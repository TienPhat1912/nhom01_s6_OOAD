[CmdletBinding(DefaultParameterSetName='Prepare')]
param(
    [Parameter(ParameterSetName='Prepare')][switch]$PrepareOnly,
    [Parameter(ParameterSetName='Password')][switch]$ShowDemoPassword,
    [Parameter(ParameterSetName='Tests')][switch]$Test,
    # Accepted for compatibility with the original Docker launch command.
    [switch]$Docker
)
$ErrorActionPreference = 'Stop'
$tool = Join-Path $PSScriptRoot 'tools/AnTam.Tools/bin/Release/net9.0/AnTam.Tools.dll'
$desktop = Join-Path $PSScriptRoot 'src/AnTam.Desktop/bin/Release/net9.0-windows/AnTam.Desktop.exe'
$privateFolder = Join-Path $PSScriptRoot 'artifacts/an-tam/docker'
$credentialFile = Join-Path $privateFolder 'demo-login.xml'

if ($ShowDemoPassword) {
    if (!(Test-Path -LiteralPath $credentialFile)) {
        throw 'No local demo credential saved. Run Start-AnTam.ps1 first or use the password chosen during manual initialization.'
    }
    (Import-Clixml -LiteralPath $credentialFile).GetNetworkCredential().Password
    return
}
dotnet build (Join-Path $PSScriptRoot 'AnTam.sln') -c Release -m:1
if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }

function New-SqlPassword {
    $bytes = New-Object byte[] 24
    $rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
    try { $rng.GetBytes($bytes) } finally { $rng.Dispose() }
    return 'Aa1-' + [BitConverter]::ToString($bytes).Replace('-', '')
}

$originalSql = $env:ANTAM_SQL
$originalRuntime = $env:ANTAM_RUNTIME_PASSWORD
$originalSa = $env:ANTAM_SA_PASSWORD
try {
    $composeFile = Join-Path $PSScriptRoot 'compose.yaml'
    $envFile = Join-Path $PSScriptRoot '.env'
    # Existing checkouts can still have the credentials for their Docker volume here.
    $previousEnvFile = Join-Path $PSScriptRoot 'an-tam/.env'
    if (!(Test-Path -LiteralPath $envFile) -and (Test-Path -LiteralPath $previousEnvFile -PathType Leaf)) {
        Copy-Item -LiteralPath $previousEnvFile -Destination $envFile -ErrorAction Stop
    }
    if (!(Test-Path -LiteralPath $envFile)) {
        $stream = [System.IO.File]::Open($envFile, 'CreateNew', 'Write', 'None')
        try {
            $data = [Text.Encoding]::ASCII.GetBytes("ANTAM_SA_PASSWORD=$(New-SqlPassword)`nANTAM_RUNTIME_PASSWORD=$(New-SqlPassword)`n")
            $stream.Write($data, 0, $data.Length)
        } finally { $stream.Dispose() }
    }
    $values = ConvertFrom-StringData (Get-Content -LiteralPath $envFile -Raw)
    foreach ($key in 'ANTAM_SA_PASSWORD', 'ANTAM_RUNTIME_PASSWORD') {
        if ($values[$key] -notmatch '^[A-Za-z0-9_!+=/-]{8,128}$') {
            throw "Check $key in .env."
        }
    }
    $env:ANTAM_SA_PASSWORD = $values.ANTAM_SA_PASSWORD
    & docker compose --env-file $envFile -f $composeFile up -d --wait --wait-timeout 180
    if ($LASTEXITCODE -ne 0) { throw 'SQL Server did not become healthy. Check Docker Desktop and the SQL container logs.' }
    $env:ANTAM_SA_PASSWORD = $null
    $server = 'Server=127.0.0.1,14332;Encrypt=true;TrustServerCertificate=true'
    $env:ANTAM_SQL = "$server;User ID=sa;Password=$($values.ANTAM_SA_PASSWORD)"
    $env:ANTAM_RUNTIME_PASSWORD = $values.ANTAM_RUNTIME_PASSWORD
    $outputLines = @(& dotnet $tool init-docker)
    if ($LASTEXITCODE -ne 0) { throw 'Database initialization failed.' }
    # The initializer emits credentials only when it actually creates the demo accounts.
    $firstRun = $outputLines | Where-Object { $_ -match 'demo: (.+)$' } | Select-Object -First 1
    if ($firstRun -and $firstRun -match 'demo: (.+)$') {
        $secure = ConvertTo-SecureString $Matches[1] -AsPlainText -Force
        $credential = [pscredential]::new('AnTam_Demo', $secure)
        New-Item -ItemType Directory -Path $privateFolder -Force | Out-Null
        $credential | Export-Clixml -LiteralPath $credentialFile
    }
    Write-Host 'AnTam_Demo is ready. Accounts: quantri / benhnhan / nhanvien / bacsi.'
    if (Test-Path -LiteralPath $credentialFile) { Write-Host 'View the initial demo password with .\Start-AnTam.ps1 -ShowDemoPassword' }
    $env:ANTAM_RUNTIME_PASSWORD = $null
    if ($Test) {
        foreach ($project in 'AnTam.IntegrationTests', 'AnTam.UiChecks') {
            dotnet run -c Release --no-build --project (Join-Path $PSScriptRoot "tests/$project")
            if ($LASTEXITCODE -ne 0) { throw "$project failed." }
        }
        return
    }
    $env:ANTAM_SQL = "$server;User ID=antam_app;Password=$($values.ANTAM_RUNTIME_PASSWORD)"
    if (!$PrepareOnly) { & $desktop }
} finally {
    $env:ANTAM_SQL = $originalSql
    $env:ANTAM_RUNTIME_PASSWORD = $originalRuntime
    $env:ANTAM_SA_PASSWORD = $originalSa
}
