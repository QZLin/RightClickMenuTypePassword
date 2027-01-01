$ErrorActionPreference = "Stop"

$inkscape = Get-Command "inkscape" -ErrorAction SilentlyContinue
if ($null -eq $inkscape) {
    throw "Inkscape is required to convert icon.svg to PNG."
}

$source = Join-Path $PSScriptRoot "icon.svg"
$destination = Join-Path $PSScriptRoot "Resources\icon.png"
New-Item -ItemType Directory -Force (Split-Path $destination) | Out-Null

& $inkscape.Source $source "--export-filename=$destination" "--export-width=16" "--export-height=16"
if ($LASTEXITCODE -ne 0) {
    throw "Inkscape failed to convert icon.svg (exit code $LASTEXITCODE)."
}
