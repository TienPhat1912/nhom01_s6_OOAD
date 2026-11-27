[CmdletBinding()]
param([switch]$InitializeOnly, [switch]$IntegrationTest)
$ErrorActionPreference = 'Stop'
Push-Location (Join-Path $PSScriptRoot '..')
try {
    function Invoke-Checked([scriptblock]$Action) {
        & $Action
        if ($LASTEXITCODE -ne 0) { throw "Lệnh kết thúc với mã $LASTEXITCODE." }
    }
    $localFile = Join-Path $PWD 'docker/.env'
    if (!(Test-Path $localFile)) {
        $newPassword = 'Aa9!' + [guid]::NewGuid().ToString('N')
        [IO.File]::WriteAllLines($localFile,@("MSSQL_SA_PASSWORD='$newPassword'",'MSSQL_HOST_PORT=14331'))
    }
    $values = @{}
    foreach ($line in Get-Content -LiteralPath $localFile) {
        if ($line -match "^([A-Z_]+)=(.*)$") { $values[$matches[1]] = $matches[2].Trim().Trim("'") }
    }
    foreach ($key in 'CLINICBOOKING_APP_PASSWORD','CLINICBOOKING_DEMO_PASSWORD') {
        if (!$values[$key]) {
            $values[$key] = 'Aa9!' + [guid]::NewGuid().ToString('N')
            Add-Content -LiteralPath $localFile -Value ("{0}='{1}'" -f $key,$values[$key])
        }
    }
    $env:CLINICBOOKING_APP_PASSWORD = $values.CLINICBOOKING_APP_PASSWORD
    $env:CLINICBOOKING_DEMO_PASSWORD = $values.CLINICBOOKING_DEMO_PASSWORD
    $compose = @('compose','-p','clinicbooking-ooad','--env-file',$localFile)
    Invoke-Checked { docker @compose up -d --wait }
    $dbName = if ($IntegrationTest) { 'ClinicBookingTest' + [guid]::NewGuid().ToString('N') } else { 'ClinicBookingDemo' }
    $create = "if db_id(N'$dbName') is null execute(N'create database [$dbName]');"
    $create | docker @compose exec -T sqlserver sh -ec 'SQLCMDPASSWORD=$MSSQL_SA_PASSWORD exec /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -b'
    if ($LASTEXITCODE -ne 0) { throw 'Không thể tạo database.' }
    function Connection([string]$Account,[string]$Password) {
        $builder = New-Object System.Data.SqlClient.SqlConnectionStringBuilder
        $builder['Data Source'] = 'tcp:127.0.0.1,' + $values.MSSQL_HOST_PORT
        $builder['Initial Catalog'] = $dbName
        $builder['User ID'] = $Account
        $builder['Password'] = $Password
        $builder['Encrypt'] = $true
        $builder['TrustServerCertificate'] = $true
        $builder.ConnectionString
    }
    $env:CLINICBOOKING_SQLSERVER_ADMIN = Connection 'sa' $values.MSSQL_SA_PASSWORD
    $env:CLINICBOOKING_SQLSERVER = Connection 'ClinicBookingApp' $values.CLINICBOOKING_APP_PASSWORD
    foreach ($operation in 'migrate','provision','seed') {
        Invoke-Checked { dotnet run --no-build --project src/ClinicBooking.DbTool -- $operation }
    }
    if ($IntegrationTest) {
        foreach ($operation in 'migrate','seed') {
            Invoke-Checked { dotnet run --no-build --project src/ClinicBooking.DbTool -- $operation }
        }
        $env:CLINICBOOKING_TEST_SQL = $env:CLINICBOOKING_SQLSERVER
        Invoke-Checked { dotnet test --no-build -m:1 }
    } elseif (!$InitializeOnly) {
        Remove-Item Env:CLINICBOOKING_SQLSERVER_ADMIN,Env:CLINICBOOKING_APP_PASSWORD,Env:CLINICBOOKING_DEMO_PASSWORD -ErrorAction SilentlyContinue
        Invoke-Checked { dotnet run --no-build --project src/ClinicBooking.WinForms }
    }
} finally { Pop-Location }
