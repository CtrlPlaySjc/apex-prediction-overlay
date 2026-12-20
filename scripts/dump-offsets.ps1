param(
    [string]$ProcessName = "r5apex",
    [string]$OutFile = "offsets/2026-01-apex.json"
)

$proc = Get-Process -Name $ProcessName -ErrorAction SilentlyContinue
if (-not $proc) {
    Write-Warning "Apex process '$ProcessName' not running."
    exit 1
}

$payload = @{
    built_at       = (Get-Date).ToUniversalTime().ToString("O")
    local_player   = 0x1F4A0
    vec_position   = 0x1A0
    vec_health     = 0x32C
    vec_yaw        = 0x24
    vec_pitch      = 0x28
    vec_vis_check  = 0x60
    players        = @()
}

$dir = Split-Path -Parent $OutFile
if (-not (Test-Path $dir)) { New-Item -ItemType Directory -Path $dir | Out-Null }

$payload | ConvertTo-Json -Depth 5 | Set-Content -Path $OutFile -Encoding UTF8
Write-Host "offsets dumped -> $OutFile"