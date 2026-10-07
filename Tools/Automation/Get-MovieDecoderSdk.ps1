$ErrorActionPreference = 'Stop'
$manifest = Get-Content 'Tools/Native/MovieDecoder/dependency-win64.json' -Raw | ConvertFrom-Json
$directory = 'Tools/Artifacts/CombatC2e/Dependencies'
New-Item -ItemType Directory -Force $directory | Out-Null
$archive = Join-Path $directory 'ffmpeg-sdk.zip'
if (-not (Test-Path -LiteralPath $archive)) {
    Invoke-WebRequest -Uri $manifest.url -OutFile $archive -TimeoutSec 60
}
if ((Get-Item $archive).Length -ne $manifest.size -or (Get-FileHash $archive).Hash -ne $manifest.sha256) {
    throw 'Archive differs from pinned identity. Do not silently upgrade to a new latest release.'
}
$sdk = Join-Path $directory 'SDK'
if (-not (Test-Path (Join-Path $sdk ([IO.Path]::GetFileNameWithoutExtension($manifest.archive))))) {
    Expand-Archive -LiteralPath $archive -DestinationPath $sdk
}
'PASS: exact SDK archive verified.'
