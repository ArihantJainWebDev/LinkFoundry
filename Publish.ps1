$ErrorActionPreference = 'Stop'
$releaseDir = Join-Path $PSScriptRoot 'release'
$bundle = Join-Path $releaseDir 'LinkFoundry'
if (Test-Path -LiteralPath $bundle) { Remove-Item -LiteralPath $bundle -Recurse -Force }
dotnet publish (Join-Path $PSScriptRoot 'Desktop\PersonalDownloader.Desktop.csproj') -c Release -r win-x64 --self-contained true `
    -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=None -p:DebugSymbols=false `
    -p:NuGetAudit=false -o $bundle
if ($LASTEXITCODE -ne 0) { throw 'Publish failed.' }
foreach ($name in 'Install.ps1','README.md','LICENSE','Browser') {
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot $name) -Destination $bundle -Recurse -Force
}
$exe = Join-Path $releaseDir 'LinkFoundry.exe'
Copy-Item -LiteralPath (Join-Path $bundle 'LinkFoundry.exe') -Destination $exe -Force
$archive = Join-Path $releaseDir 'LinkFoundry-Windows-x64.zip'
Compress-Archive -LiteralPath $bundle -DestinationPath $archive -Force
Write-Output $exe
Write-Output $archive
