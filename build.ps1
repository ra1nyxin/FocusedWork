$ErrorActionPreference = "Stop"
$projectRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$devModDir = Join-Path $env:USERPROFILE "Documents\Klei\OxygenNotIncluded\mods\Dev\FocusedWork"
& dotnet build (Join-Path $projectRoot "FocusedWork.csproj") -c Release
if ($LASTEXITCODE -ne 0) { throw "Build failed with exit code $LASTEXITCODE" }
New-Item -ItemType Directory -Force $devModDir | Out-Null
foreach ($file in @("mod.yaml", "mod_info.yaml", "preview.png")) {
    Copy-Item -LiteralPath (Join-Path $projectRoot $file) -Destination $devModDir -Force
}
Copy-Item -LiteralPath (Join-Path $projectRoot "bin\Release\FocusedWork.dll") -Destination $devModDir -Force
Write-Host "Installed dev mod to $devModDir"
