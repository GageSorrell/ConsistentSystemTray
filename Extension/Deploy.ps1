param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Debug"
)

$ErrorActionPreference = "Stop"

$ProjectDirectory = Join-Path $PSScriptRoot "Extension"
$ProjectFile = Join-Path $ProjectDirectory "Opensky.csproj"

dotnet build $ProjectFile `
    --configuration $Configuration `
    --runtime win-x64 `
    -p:Platform=x64

if ($LASTEXITCODE -ne 0)
{
    throw "Build failed."
}

$Manifest = Get-ChildItem `
    -Path (Join-Path $ProjectDirectory "bin") `
    -Filter "AppxManifest.xml" `
    -Recurse |
    Where-Object {
        $_.FullName -like "*\$Configuration\*" -and
        $_.FullName -like "*\win-x64\*"
    } |
    Sort-Object LastWriteTime -Descending |
    Select-Object -First 1

if (-not $Manifest)
{
    throw "Generated package manifest not found."
}

Add-AppxPackage `
    -Register $Manifest.FullName `
    -ForceApplicationShutdown

Write-Host "Extension deployed." -ForegroundColor Green