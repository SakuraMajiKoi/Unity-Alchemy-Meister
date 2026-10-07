param([string]$OutputDirectory = 'Tools/Artifacts/CombatC2f2/Dependencies/Microsoft')
$ErrorActionPreference = 'Stop'
$commit = '434f6002bdf9cf9829406c3ff2b33387982d6168'
$root = (Get-Location).Path
$output = [IO.Path]::GetFullPath((Join-Path $root $OutputDirectory))
if (-not $output.StartsWith($root + [IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)) { throw 'Output outside workspace' }
New-Item -ItemType Directory -Force $output | Out-Null
$tree = Invoke-RestMethod "https://api.github.com/repos/microsoft/Windows-classic-samples/git/trees/${commit}?recursive=1" -TimeoutSec 30
if ($tree.truncated) { throw 'Incomplete dependency tree' }
$entries = @($tree.tree | Where-Object { $_.type -eq 'blob' -and ($_.path -eq 'LICENSE' -or $_.path -match '^Samples/Win7Samples/multimedia/directshow/(baseclasses/.*\.h|filters/async/(base/.*\.cpp|include/.*\.h|filter/asyncflt\.h))$') })
$manifest = $entries | ForEach-Object -Parallel {
    $entry = $_
    $output = $using:output; $commit = $using:commit
    $destination = Join-Path $output $entry.path
    [IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($destination)) | Out-Null
    Invoke-WebRequest "https://raw.githubusercontent.com/microsoft/Windows-classic-samples/$commit/$($entry.path)" -OutFile $destination -TimeoutSec 30
    $bytes = [IO.File]::ReadAllBytes($destination)
    $prefix = [Text.Encoding]::UTF8.GetBytes("blob $($bytes.Length)`0")
    $blob = [byte[]]::new($prefix.Length+$bytes.Length)
    [Array]::Copy($prefix,$blob,$prefix.Length); [Array]::Copy($bytes,0,$blob,$prefix.Length,$bytes.Length)
    $sha1 = [Convert]::ToHexString([Security.Cryptography.SHA1]::HashData($blob)).ToLowerInvariant()
    if ($sha1 -ne $entry.sha) { throw "Pinned Git blob differs: $($entry.path)" }
    [pscustomobject]@{path=$entry.path;gitBlob=$sha1;sha256=(Get-FileHash -LiteralPath $destination).Hash}
} -ThrottleLimit 8
[ordered]@{repository='https://github.com/microsoft/Windows-classic-samples';commit=$commit;files=@($manifest | Sort-Object path)} |
    ConvertTo-Json -Depth 5 | Set-Content (Join-Path $output 'identity.json')
'PASS: pinned Microsoft headers/async sources and license fetched; Git blobs checked.'
