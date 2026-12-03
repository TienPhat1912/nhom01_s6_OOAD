[CmdletBinding()]
param([switch]$PrepareOnly, [switch]$ShowDemoPassword)
$ErrorActionPreference = 'Stop'
$tool = Join-Path $PSScriptRoot 'Tools/bin/Release/net9.0/AnTam.Tools.dll'
$desktop = Join-Path $PSScriptRoot 'Desktop/bin/Release/net9.0-windows/AnTam.Desktop.exe'
$privateFolder = Join-Path $PSScriptRoot '../artifacts/an-tam'
$credentialFile = Join-Path $privateFolder 'demo-login.xml'

if ($ShowDemoPassword) {
    if (!(Test-Path -LiteralPath $credentialFile)) {
        throw 'No local demo credential saved. Run Start-AnTam.ps1 first or use the password chosen during manual initialization.'
    }
    (Import-Clixml -LiteralPath $credentialFile).GetNetworkCredential().Password
    return
}
if (!(Test-Path -LiteralPath $desktop) -or !(Test-Path -LiteralPath $tool)) {
    dotnet build (Join-Path $PSScriptRoot 'AnTam.sln') -c Release -m:1
    if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }
}
$outputLines = @(& dotnet $tool init)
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
if (Test-Path -LiteralPath $credentialFile) { Write-Host 'View the initial demo password with .\an-tam\Start-AnTam.ps1 -ShowDemoPassword' }
if (!$PrepareOnly) { & $desktop }
