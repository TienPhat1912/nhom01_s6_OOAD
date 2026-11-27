param()
$ErrorActionPreference='Stop'
Push-Location (Join-Path $PSScriptRoot '..')
try {
    $kit='artifacts/ClinicBooking'
    foreach($target in 'WinForms','DbTool') {
        $sub=if($target -eq 'WinForms') {'app'} else {'dbtool'}
        dotnet publish "src/ClinicBooking.$target" -c Release -r win-x64 --self-contained true -o "$kit/$sub"
        if($LASTEXITCODE -ne 0) {throw "Publish $target failed"}
    }
    foreach($dir in 'scripts','docker','rules','docs') { [void](New-Item -Force -ItemType Directory "$kit/$dir") }
    Copy-Item scripts/Start-Demo.ps1 "$kit/scripts/"
    Copy-Item docker/init.sql,docker/.env.example "$kit/docker/"
    Copy-Item compose.yaml,README.md "$kit/"
    Copy-Item rules/DEMO.md,rules/DEPLOYMENT.md,rules/UI_MAP.md,rules/PROGRESS.md "$kit/rules/"
    $docs=@('ui-design.md','design-to-code.md','design-flows.md','design-symbols.md','release-verification.md')
    foreach($name in $docs) {Copy-Item "docs/$name" "$kit/docs/"}
    $null=New-Item -Force -ItemType Directory "$kit/docs/screens"
    Copy-Item docs/screens/*.png "$kit/docs/screens/"
    # Whitelist inputs so an existing local environment file is never archived.
    $zip=Join-Path $PWD 'artifacts/ClinicBooking-win-x64.zip'
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    Add-Type -AssemblyName System.IO.Compression
    $stage=Join-Path $PWD ('artifacts/'+[guid]::NewGuid().ToString('N')+'.zip')
    $archive=[IO.Compression.ZipFile]::Open($stage,[IO.Compression.ZipArchiveMode]::Create)
    try {
        $root=(Resolve-Path $kit).Path
        $files=@(Get-ChildItem "$kit/app","$kit/dbtool" -Recurse -File)
        $files+=@(Get-Item "$kit/scripts/Start-Demo.ps1","$kit/docker/init.sql","$kit/docker/.env.example","$kit/compose.yaml","$kit/README.md",
            "$kit/rules/DEMO.md","$kit/rules/DEPLOYMENT.md","$kit/rules/UI_MAP.md","$kit/rules/PROGRESS.md")
        $files+=@($docs | ForEach-Object {Get-Item "$kit/docs/$_"})
        $files+=@(Get-ChildItem docs/screens -Filter '*.png' | ForEach-Object {Get-Item "$kit/docs/screens/$($_.Name)"})
        foreach($file in $files) {
            $name=$file.FullName.Substring($root.Length+1).Replace('\','/')
            [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive,$file.FullName,$name,[IO.Compression.CompressionLevel]::Fastest)
        }
    } finally {$archive.Dispose()}
    Move-Item -Force -LiteralPath $stage -Destination $zip
    Get-FileHash $zip
} finally {Pop-Location}
