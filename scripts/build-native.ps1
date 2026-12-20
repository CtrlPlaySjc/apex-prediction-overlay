param(
    [string]$Configuration = "Release"
)

$root = Split-Path -Parent $PSScriptRoot
$src  = Join-Path $root "src-native/aim_input.cpp"
$out  = Join-Path $root "src-native/aim_input.dll"

$cl = Get-Command cl.exe -ErrorAction SilentlyContinue
if (-not $cl) {
    Write-Warning "cl.exe not on PATH - open a Developer Command Prompt."
    exit 1
}

& cl.exe /nologo /LD /O2 /Fe:$out $src user32.lib
Write-Host "built $out"