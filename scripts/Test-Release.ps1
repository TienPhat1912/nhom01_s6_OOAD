param([int]$Port=14332)
$ErrorActionPreference='Stop'
Push-Location (Join-Path $PSScriptRoot '..')
try {
    $id=[guid]::NewGuid().ToString('N').Substring(0,10)
    $project="clinicbooking-release-$id"
    $db="ClinicBookingTestRelease$id"
    $dir=(New-Item -ItemType Directory "artifacts/rehearsal-$id").FullName
    $config=Join-Path $dir '.env'
    $kit=(Resolve-Path 'artifacts/ClinicBooking').Path
    & "$kit/scripts/Start-Demo.ps1" -InitializeOnly -ComposeProject $project -DatabaseName $db -EnvironmentFile $config -NewHostPort $Port
    $compose=@('compose','-p',$project,'-f',"$kit/compose.yaml",'--env-file',$config)
    function Sql([string]$statement) {
        $statement | docker @compose exec -T sqlserver sh -ec 'SQLCMDPASSWORD=$MSSQL_SA_PASSWORD exec /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -b -h -1 -W'
        if($LASTEXITCODE -ne 0){throw 'SQL verification failed'}
    }
    function Start-Scenario([string]$scenario) {
        $env:CLINICBOOKING_SCENARIO=$scenario
        $child=Start-Process "$kit/app/ClinicBooking.WinForms.exe" -WindowStyle Hidden -PassThru -RedirectStandardOutput "$dir/$scenario.out" -RedirectStandardError "$dir/$scenario.err"
        $null=$child.Handle
        return $child
    }
    function Complete-Scenario($process,[string]$scenario) {
        if(!$process.WaitForExit(150000)) { $process.Kill();throw "Timeout $scenario" }
        Get-Content -Encoding UTF8 -LiteralPath "$dir/$scenario.out","$dir/$scenario.err"
        if($process.ExitCode -ne 0){throw "Failed scenario $scenario ($($process.ExitCode))"}
    }
    dotnet build tests/ClinicBooking.WindowsChecks -c Release -m:1
    if($LASTEXITCODE -ne 0){throw 'Driver build failed'}
    $env:DOTNET_STARTUP_HOOKS=(Resolve-Path 'tests/ClinicBooking.WindowsChecks/bin/Release/net9.0-windows/ClinicBooking.WindowsChecks.dll').Path
    $env:CLINICBOOKING_UI_EVIDENCE=(New-Item -ItemType Directory "$dir/screens").FullName
    Remove-Item Env:CLINICBOOKING_SQLSERVER_ADMIN,Env:CLINICBOOKING_APP_PASSWORD -ErrorAction SilentlyContinue
    try {
        $peer=Start-Scenario 'Peer'
        foreach($scenario in 'M1','T07','T08','T09','T10','T11') {
            Complete-Scenario (Start-Scenario $scenario) $scenario
            if($scenario -eq 'M1'){Complete-Scenario $peer 'Peer'}
        }
    } finally {Remove-Item Env:DOTNET_STARTUP_HOOKS,Env:CLINICBOOKING_SCENARIO,Env:CLINICBOOKING_UI_EVIDENCE -ErrorAction SilentlyContinue}
    $counts='select concat((select count(*) from LICHHEN),''/'',(select count(*) from SUKIENLICHHEN),''/'',(select count(*) from THONGBAO),''/'',(select count(*) from NHATKYTHAOTAC))'
    function Get-Counts([string]$name) {
        $result=@(Sql "set nocount on;use [$name];$counts" | ForEach-Object {$_.Trim()} | Where-Object {$_ -match '^\d+/\d+/\d+/\d+$'})
        if($result.Count -ne 1){throw "Missing count for $name"}
        $result[0]
    }
    $before=Get-Counts $db
    $bak="/var/opt/mssql/data/$db.bak"
    Sql "backup database [$db] to disk=N'$bak' with copy_only,checksum;restore verifyonly from disk=N'$bak' with checksum;"
    docker @compose cp "sqlserver:$bak" "$dir/$db.bak"
    if($LASTEXITCODE -ne 0){throw 'Backup export failed'}
    docker @compose down
    if($LASTEXITCODE -ne 0){throw 'Compose down failed'}
    docker @compose up -d --wait
    if($LASTEXITCODE -ne 0){throw 'Compose up failed'}
    $after=Get-Counts $db
    if("$before" -ne "$after"){throw "Persistence mismatch"}
    $restored=$db+'Restore'
    Sql "restore database [$restored] from disk=N'$bak' with checksum,move N'$db' to N'/var/opt/mssql/data/$restored.mdf',move N'${db}_log' to N'/var/opt/mssql/data/$restored.ldf';dbcc checkdb([$restored]) with no_infomsgs;"
    $snapshot=Get-Counts $restored
    if("$before" -ne "$snapshot"){throw 'Restored data mismatch'}
    Write-Output "Project $project, database $db; visits/events/notices/audit $before after restart $after restored $snapshot"
    Get-FileHash "$dir/$db.bak"
    docker @compose down
    if($LASTEXITCODE -ne 0){throw 'Rehearsal compose shutdown failed'}
} finally {Pop-Location}
