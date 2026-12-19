# Builds the mod and packs dist\HideDryTimeMod-v<version>.zip (Mods\HideDryTimeMod.dll inside).
$ErrorActionPreference = "Stop"
$Version = [regex]::Match((Get-Content "$PSScriptRoot\Core.cs" -Raw), 'Version = "([^"]+)"').Groups[1].Value
$Stage = "$PSScriptRoot\dist\stage"
$Zip = "$PSScriptRoot\dist\HideDryTimeMod-v$Version.zip"

dotnet build "$PSScriptRoot\HideDryTimeMod.csproj" -c Release --nologo
if ($LASTEXITCODE) { throw "Build failed" }

Remove-Item -Recurse -Force $Stage -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force "$Stage\Mods" | Out-Null
Copy-Item "$PSScriptRoot\bin\Release\net6.0\HideDryTimeMod.dll" "$Stage\Mods"
Compress-Archive -Path "$Stage\Mods" -DestinationPath $Zip -Force
Remove-Item -Recurse -Force $Stage
Write-Host "Release package: $Zip" -ForegroundColor Green
