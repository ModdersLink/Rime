# build-release.ps1 — build a complete RimeREPL release into dist/.
#
# RimeREPL references neither the engine assemblies (RimeLib.<Area>.Frostbite*) nor the game
# types assemblies (RimeLib.Serialization.<Game>): it loads both from its own folder at run time.
# So a release is RimeREPL plus every one of them, published into one folder:
#
#   1. Build RimeREPL. This also builds every engine project into bin/<Configuration>.
#   2. Generate the game types from schemas/ with the REPL's generate_types. The game projects
#      are gitignored, so they don't exist until this runs; without them no partition can be read.
#   3. Publish RimeREPL (self-contained), every engine project and every game project into dist/.
#
# CI runs this script too (.github/workflows/build.yml).
#
# Usage:  pwsh ./build-release.ps1 [-Runtime win-x64] [-Configuration Release]

param(
    [string]$Runtime = "win-x64",
    [string]$Configuration = "Release"
)

$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot
$dist = Join-Path $PSScriptRoot "dist"
$bin = Join-Path $PSScriptRoot "bin/$Configuration"
if (Test-Path $dist) { Remove-Item -Recurse -Force $dist }

function Invoke-Dotnet {
    dotnet @args
    if ($LASTEXITCODE -ne 0) { throw "dotnet $($args -join ' ') failed" }
}

# 1. The REPL, with every engine project.
Write-Host "==> building RimeREPL ($Configuration)" -ForegroundColor Cyan
Invoke-Dotnet build Utils/RimeREPL/RimeREPL.csproj -c $Configuration --nologo

# 2. The game types.
$games = Get-ChildItem schemas -Filter *.json | Where-Object { $_.Name -ne "overrides.json" } | ForEach-Object { $_.BaseName }
Write-Host "==> generating game types: $($games -join ', ')" -ForegroundColor Cyan
"generate_types schemas" | dotnet (Join-Path $bin "RimeREPL.dll") | Write-Host

# Piped mode keeps going after a failed command and exits with 0, so check the result.
foreach ($game in $games) {
    if (-not (Test-Path (Join-Path $bin "RimeLib.Serialization.$game.dll"))) {
        throw "generate_types did not build RimeLib.Serialization.$game (see its output above)"
    }
}

# 3. Publish everything into dist/.
Write-Host "==> publishing RimeREPL ($Runtime)" -ForegroundColor Cyan
Invoke-Dotnet publish Utils/RimeREPL/RimeREPL.csproj -c $Configuration -r $Runtime --self-contained true -p:UseAppHost=true -o $dist --nologo

$libraries = @(Get-ChildItem -Directory -Filter "RimeLib.*.Frostbite*" | ForEach-Object { "$($_.Name)/$($_.Name).csproj" })
$libraries += $games | ForEach-Object { "RimeLib.Serialization.$_/RimeLib.Serialization.$_.csproj" }

foreach ($project in $libraries) {
    Write-Host "==> publishing $project" -ForegroundColor Cyan
    Invoke-Dotnet publish $project -c $Configuration -r $Runtime --self-contained false -o $dist --nologo
}

Write-Host ""
Write-Host "Release ready in: $dist" -ForegroundColor Green
Write-Host "RimeREPL, $($libraries.Count - $games.Count) engine assemblies and the types of $($games -join ', ')."
