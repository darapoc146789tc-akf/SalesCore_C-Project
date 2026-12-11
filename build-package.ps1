# Builds the shareable package: publish\SalesManager-v<version>.zip
#
#   .\build-package.ps1
#
# The version is read from <Version> in SalesManager.UI\SalesManager.UI.csproj.
# Needs the .NET 8 SDK and Visual Studio (with the Data storage and processing workload) to build the database.
# Also needs the SAP Crystal Reports runtime (64-bit) installed to build the Crystal viewer companion.

$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot

$project = 'SalesManager.UI\SalesManager.UI.csproj'
$version = ([xml](Get-Content $project)).Project.PropertyGroup.Version | Where-Object { $_ } | Select-Object -First 1
if (-not $version) { throw "No <Version> found in $project." }

$name = "SalesManager-v$version"
$folder = "publish\$name"
$zip = "publish\$name.zip"

function Invoke-Step([string]$Description, [scriptblock]$Command) {
    Write-Host "`n== $Description" -ForegroundColor Cyan
    & $Command
    if ($LASTEXITCODE -ne 0) { throw "$Description failed (exit code $LASTEXITCODE)." }
}

Write-Host "Building $name"

# Start clean so the package never contains files from an older build.
if (Test-Path publish) { Remove-Item publish -Recurse -Force }
New-Item -ItemType Directory -Force "$folder\Database" | Out-Null

Invoke-Step 'Publish the app as a single exe' {
    dotnet publish SalesManager.UI -c Release -r win-x64 --self-contained true `
        -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish\_build
}

# SalesManager.DB is an SSDT project, so it needs Visual Studio's MSBuild instead of dotnet.
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$msbuild = & $vswhere -latest -requires Microsoft.Component.MSBuild -find 'MSBuild\**\Bin\MSBuild.exe' | Select-Object -First 1
if (-not $msbuild) { throw 'Visual Studio MSBuild was not found. Install Visual Studio with the Data storage and processing workload.' }

Invoke-Step 'Build the database package (.dacpac)' {
    & $msbuild SalesManager.DB\SalesManager.DB.sqlproj /p:Configuration=Release /v:minimal /nologo
}

Invoke-Step 'Build the Crystal Reports companion viewer' {
    dotnet build SalesManager.CrystalViewer\SalesManager.CrystalViewer.csproj -c Release --verbosity minimal
}

Copy-Item publish\_build\SalesManager.UI.exe, publish\_build\SalesManager.UI.dll.config $folder
Copy-Item SalesManager.DB\bin\Release\SalesManager.DB.dacpac "$folder\Database"
Copy-Item packaging\SETUP.txt $folder

# Crystal Reports companion viewer. It needs the SAP Crystal Reports runtime
# (64-bit, SP25) installed on the target PC - see SETUP.txt. Without it the
# Crystal Report button in SalesCore just shows a warning.
$crystalOut = 'SalesManager.CrystalViewer\bin\Release\net48'
Copy-Item "$crystalOut\SalesManager.CrystalViewer.exe" $folder
if (Test-Path "$crystalOut\SalesManager.CrystalViewer.exe.config") { Copy-Item "$crystalOut\SalesManager.CrystalViewer.exe.config" $folder }
Copy-Item "$crystalOut\CrystalDecisions*.dll", "$crystalOut\log4net.dll" $folder
Copy-Item "$crystalOut\Reports" "$folder\Reports" -Recurse
Remove-Item publish\_build -Recurse -Force

Compress-Archive -Path "$folder\*" -DestinationPath $zip -Force

Write-Host "`nDone: $zip" -ForegroundColor Green
