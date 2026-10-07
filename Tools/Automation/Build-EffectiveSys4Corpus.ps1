param(
    [string]$GameData = "Ported Game/Original Game",
    [string]$Mods = "Ported Game/Mods",
    [string]$Remaster = "Ported Game/Remaster",
    [string]$OutputDirectory = "Tools/Artifacts/OpcodeCensus/Corpus"
)

$ErrorActionPreference = "Stop"
$gameDataPath = (Resolve-Path -LiteralPath $GameData).Path
$outputPath = [IO.Path]::GetFullPath((Join-Path (Get-Location) $OutputDirectory))
$archivePath = Join-Path $outputPath "Archive"
$decompiledPath = Join-Path $outputPath "Decompiled"
[IO.Directory]::CreateDirectory($archivePath) | Out-Null
[IO.Directory]::CreateDirectory($decompiledPath) | Out-Null

$archiveNames = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
function Export-ArchiveIndex([string]$IndexName) {
    $exports = @(dotnet run --project "Tools/LegacyProbe/LegacyProbe.csproj" -- $gameDataPath ".BIN" $archivePath $IndexName)
    if ($LASTEXITCODE -ne 0) { throw "Legacy archive BIN export failed for ${IndexName}: $LASTEXITCODE" }
    foreach ($line in $exports) {
        if ($line -notmatch '^0x[0-9A-Fa-f]+\t([^\t]+)\t') {
            throw "Unexpected archive export record for ${IndexName}: $line"
        }
        [void]$archiveNames.Add($matches[1])
    }
}
Export-ArchiveIndex 'SYS4INI.BIN'
foreach ($mount in Get-ChildItem -LiteralPath $gameDataPath -File -Filter '*.AAI' | Sort-Object Name) {
    Export-ArchiveIndex $mount.Name
}

$selected = @{}
function Add-Candidates([string]$Root, [string]$Kind, [bool]$AroducOnly = $false,
    [Collections.Generic.HashSet[string]]$AllowedNames = $null) {
    if (-not (Test-Path -LiteralPath $Root)) { return }
    foreach ($file in Get-ChildItem -LiteralPath $Root -File) {
        if ($null -ne $AllowedNames -and -not $AllowedNames.Contains($file.Name)) { continue }
        $logical = $file.Name
        $isAroduc = $logical.EndsWith('.aroduc', [StringComparison]::OrdinalIgnoreCase)
        if ($AroducOnly -ne $isAroduc) { continue }
        if ($isAroduc) { $logical = $logical.Substring(0, $logical.Length - 7) }
        if (-not $logical.EndsWith('.BIN', [StringComparison]::OrdinalIgnoreCase)) { continue }
        $selected[$logical.ToUpperInvariant()] = [PSCustomObject]@{
            Logical = $logical
            Path = $file.FullName
            Kind = $Kind
            Relative = [IO.Path]::GetRelativePath((Get-Location).Path, $file.FullName).Replace('\', '/')
        }
    }
}

Add-Candidates $archivePath "Archive" $false $archiveNames
Add-Candidates $gameDataPath "RootLoose"
Add-Candidates $gameDataPath "RootAroduc" $true
Add-Candidates (Join-Path $gameDataPath "patch") "PatchLoose"
Add-Candidates (Join-Path $gameDataPath "patch") "PatchAroduc" $true
Add-Candidates ([IO.Path]::GetFullPath((Join-Path (Get-Location) $Remaster))) "Remaster"
Add-Candidates ([IO.Path]::GetFullPath((Join-Path (Get-Location) $Mods))) "Mod"

$decompiler = (Resolve-Path -LiteralPath "Tools/Eushully-Decompiler/x64/Release/Decompiler.exe").Path
$manifest = [Collections.Generic.List[object]]::new()
$nonSys4 = [Collections.Generic.List[object]]::new()
foreach ($entry in $selected.Values | Sort-Object Logical) {
    $stream = [IO.File]::Open($entry.Path, 'Open', 'Read', 'ReadWrite')
    try {
        $header = [byte[]]::new(4)
        $read = $stream.Read($header, 0, 4)
    }
    finally { $stream.Dispose() }
    $signature = if ($read -eq 4) { [Text.Encoding]::ASCII.GetString($header) } else { '' }
    if ($signature -ne 'SYS4') {
        $nonSys4.Add([PSCustomObject]@{ Script=$entry.Logical; SelectedSource=$entry.Relative; SourceKind=$entry.Kind; Signature=$signature })
        continue
    }
    $output = Join-Path $decompiledPath ($entry.Logical + '.txt')
    & $decompiler -d $entry.Path $output | Out-Null
    if ($LASTEXITCODE -ne 0 -or -not (Test-Path -LiteralPath $output)) {
        throw "Decompiler failed for $($entry.Logical): $LASTEXITCODE"
    }
    $manifest.Add([PSCustomObject]@{
        Script = $entry.Logical
        SelectedSource = $entry.Relative
        SourceKind = $entry.Kind
        Sha256 = (Get-FileHash -LiteralPath $entry.Path -Algorithm SHA256).Hash
        Decompiled = [IO.Path]::GetRelativePath((Get-Location).Path, $output).Replace('\', '/')
    })
}

$manifest | Export-Csv -NoTypeInformation -Encoding UTF8 -LiteralPath (Join-Path $outputPath "effective-sys4-scripts.csv")
$nonSys4 | Export-Csv -NoTypeInformation -Encoding UTF8 -LiteralPath (Join-Path $outputPath "non-sys4-bin.csv")
"effective_bin_ids=$($selected.Count)"
"effective_sys4_scripts=$($manifest.Count)"
"non_sys4_bin=$($nonSys4.Count)"
"patch_selected=$(@($manifest | Where-Object SourceKind -Like 'Patch*').Count)"
"manifest=$(Join-Path $outputPath 'effective-sys4-scripts.csv')"
