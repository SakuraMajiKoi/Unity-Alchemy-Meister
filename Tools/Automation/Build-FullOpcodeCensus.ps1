param(
    [string]$OpcodeCatalog = "Tools/Eushully-Decompiler/Decompiler/age-shared.cpp",
    [string]$SupplementalCatalog = "Tools/Automation/sys4-opcode-supplement.csv",
    [string]$DecompilerCorpus = "Tools/Artifacts/OpcodeCensus/Corpus/Decompiled",
    [string]$EffectiveSourceManifest = "Tools/Artifacts/OpcodeCensus/Corpus/effective-sys4-scripts.csv",
    [string]$NativeDispatch = "Tools/Artifacts/OpcodeCensus/native-dispatch.csv",
    [string]$NativeEvidenceRoot = "Tools/Artifacts/OpcodeBatch",
    [string]$OutputDirectory = "Tools/Artifacts/OpcodeCensus"
)

$ErrorActionPreference = "Stop"

function Hex([uint32]$Value) { "0x{0:X3}" -f $Value }

$catalogPath = (Resolve-Path -LiteralPath $OpcodeCatalog).Path
$supplementPath = (Resolve-Path -LiteralPath $SupplementalCatalog).Path
$corpusPath = (Resolve-Path -LiteralPath $DecompilerCorpus).Path
$sourceManifestPath = (Resolve-Path -LiteralPath $EffectiveSourceManifest).Path
$dispatchPath = (Resolve-Path -LiteralPath $NativeDispatch).Path
$evidencePath = (Resolve-Path -LiteralPath $NativeEvidenceRoot).Path
$outputPath = [IO.Path]::GetFullPath((Join-Path (Get-Location) $OutputDirectory))
[IO.Directory]::CreateDirectory($outputPath) | Out-Null

$definitions = @{}
$labels = @{}
Get-Content -LiteralPath $catalogPath | ForEach-Object {
    if ($_ -match '\{0x([0-9A-Fa-f]+),\s*"([^"]+)",\s*0x([0-9A-Fa-f]+)\}') {
        [uint32]$opcode = [Convert]::ToUInt32($matches[1], 16)
        $label = $matches[2]
        $definitions[$opcode] = [PSCustomObject]@{
            Opcode = $opcode
            Label = $label
            ArgumentCount = [Convert]::ToInt32($matches[3], 16)
        }
        if ($labels.ContainsKey($label)) { throw "Duplicate opcode label in catalog: $label" }
        $labels[$label] = $opcode
    }
}
if ($definitions.Count -eq 0) { throw "No opcode definitions parsed." }
Import-Csv -LiteralPath $supplementPath | ForEach-Object {
    [uint32]$opcode = [Convert]::ToUInt32($_.Opcode.Substring(2), 16)
    if ($definitions.ContainsKey($opcode)) { throw "Supplement duplicates primary opcode: $($_.Opcode)" }
    if ($labels.ContainsKey($_.Label)) { throw "Duplicate opcode label in supplement: $($_.Label)" }
    $definitions[$opcode] = [PSCustomObject]@{
        Opcode = $opcode
        Label = $_.Label
        ArgumentCount = [int]$_.ArgumentCount
    }
    $labels[$_.Label] = $opcode
}

$dispatch = @{}
Import-Csv -LiteralPath $dispatchPath | ForEach-Object {
    [uint32]$opcode = [Convert]::ToUInt32($_.opcode.Substring(2), 16)
    $dispatch[$opcode] = $_
}

$nativeEvidence = [Collections.Generic.HashSet[uint32]]::new()
Get-ChildItem -LiteralPath $evidencePath -Recurse -File -Filter "summary.csv" | ForEach-Object {
    Import-Csv -LiteralPath $_.FullName | ForEach-Object {
        if ($_.opcode -match '^0x([0-9A-Fa-f]+)$' -and $_.handler_address -notin @('<missing>', '')) {
            [void]$nativeEvidence.Add([Convert]::ToUInt32($matches[1], 16))
        }
    }
}

$sourceByScript = @{}
Import-Csv -LiteralPath $sourceManifestPath | ForEach-Object {
    $key = $_.Script.ToUpperInvariant()
    if ($sourceByScript.ContainsKey($key)) { throw "Duplicate VFS source record: $($_.Script)" }
    $sourceByScript[$key] = $_
}
$physical = @($sourceByScript.Values | ForEach-Object {
    Get-Item -LiteralPath $_.Decompiled -ErrorAction Stop
})
$effectiveByName = @{}
foreach ($file in $physical | Sort-Object FullName) {
    $relative = [IO.Path]::GetRelativePath($corpusPath, $file.FullName).Replace('\', '/')
    $logical = $relative
    $scriptName = if ($logical.EndsWith('.txt', [StringComparison]::OrdinalIgnoreCase)) {
        $logical.Substring(0, $logical.Length - 4)
    } else { $logical }
    $source = $sourceByScript[$scriptName.ToUpperInvariant()]
    if ($null -eq $source) { throw "Decompiler output lacks VFS source record: $logical" }
    $isPatch = $source.SourceKind.StartsWith('Patch', [StringComparison]::OrdinalIgnoreCase)
    $key = $logical.ToUpperInvariant()
    if (-not $effectiveByName.ContainsKey($key) -or $isPatch) {
        $effectiveByName[$key] = [PSCustomObject]@{
            File = $file
            Logical = $logical
            Relative = $relative
            SelectedSource = $source.SelectedSource
            IsPatch = $isPatch
        }
    }
}

$callRows = [Collections.Generic.List[object]]::new()
$scriptRows = [Collections.Generic.List[object]]::new()
$unparsed = [Collections.Generic.List[string]]::new()
$aggregate = @{}
foreach ($script in $effectiveByName.Values | Sort-Object Logical) {
    $counts = @{}
    $scriptHash = (Get-FileHash -LiteralPath $script.File.FullName -Algorithm SHA256).Hash
    $lineNumber = 0
    foreach ($line in [IO.File]::ReadLines($script.File.FullName)) {
        $lineNumber++
        $trimmed = $line.Trim()
        if ($trimmed.Length -eq 0 -or $trimmed.StartsWith('==') -or
            $trimmed.StartsWith('signature ') -or $trimmed.StartsWith('local_vars ') -or
            $trimmed.StartsWith('label_')) { continue }
        $token = ($trimmed -split '\s+', 2)[0]
        if (-not $labels.ContainsKey($token)) {
            $unparsed.Add("$($script.Relative):${lineNumber}:$trimmed")
            continue
        }
        [uint32]$opcode = $labels[$token]
        $counts[$opcode] = 1 + ($counts[$opcode] ?? 0)
    }
    foreach ($opcode in $counts.Keys | Sort-Object) {
        $definition = $definitions[$opcode]
        $callRows.Add([PSCustomObject]@{
            Script = $script.Logical
            SelectedSource = $script.SelectedSource
            Patched = $script.IsPatch
            Sha256 = $scriptHash
            Opcode = Hex $opcode
            Label = $definition.Label
            Calls = $counts[$opcode]
        })
        if (-not $aggregate.ContainsKey($opcode)) {
            $aggregate[$opcode] = [PSCustomObject]@{
                Calls = 0
                Scripts = [Collections.Generic.List[string]]::new()
            }
        }
        $aggregate[$opcode].Calls += $counts[$opcode]
        $aggregate[$opcode].Scripts.Add($script.Logical)
    }
    $scriptRows.Add([PSCustomObject]@{
        Script = $script.Logical
        SelectedSource = $script.SelectedSource
        Patched = $script.IsPatch
        Sha256 = $scriptHash
        Instructions = ($counts.Values | Measure-Object -Sum).Sum
        DistinctOpcodes = $counts.Count
    })
}

$allOpcodes = @($definitions.Keys) + @($dispatch.Keys) | Sort-Object -Unique
$ledger = foreach ($opcode in $allOpcodes) {
    $definition = $definitions[$opcode]
    $calls = $aggregate[$opcode]
    $native = $dispatch[$opcode]
    [PSCustomObject]@{
        Opcode = Hex $opcode
        CatalogPresent = $null -ne $definition
        CatalogLabel = if ($definition) { $definition.Label } else { '<missing-catalog>' }
        ArgumentCount = if ($definition) { $definition.ArgumentCount } else { '' }
        DispatchPresent = $null -ne $native
        NativeHandler = if ($native) { $native.handler_address } else { '' }
        NativeFunction = if ($native) { $native.function } else { '' }
        EffectiveCalls = if ($calls) { $calls.Calls } else { 0 }
        EffectiveScripts = if ($calls) { $calls.Scripts.Count } else { 0 }
        ExampleScripts = if ($calls) { ($calls.Scripts | Select-Object -First 8) -join ';' } else { '' }
        NativeEvidenceExported = $nativeEvidence.Contains($opcode)
        ManagedContract = 'unassessed'
        SyntheticTest = 'unassessed'
        AuthenticTest = 'unassessed'
        Confidence = 'unassessed'
    }
}

$callRows | Sort-Object Script, Opcode | Export-Csv -NoTypeInformation -Encoding UTF8 -LiteralPath (Join-Path $outputPath "effective-call-sites.csv")
$scriptRows | Sort-Object Script | Export-Csv -NoTypeInformation -Encoding UTF8 -LiteralPath (Join-Path $outputPath "effective-scripts.csv")
$ledger | Export-Csv -NoTypeInformation -Encoding UTF8 -LiteralPath (Join-Path $outputPath "opcode-ledger.csv")
$ledger | Where-Object {
    $_.CatalogPresent -eq $false -or $_.DispatchPresent -eq $false -or
    [int]$_.EffectiveCalls -eq 0 -or $_.NativeEvidenceExported -eq $false
} | Export-Csv -NoTypeInformation -Encoding UTF8 -LiteralPath (Join-Path $outputPath "coverage-gaps.csv")
[IO.File]::WriteAllLines((Join-Path $outputPath "unparsed-lines.txt"), [string[]]$unparsed)

$summary = [ordered]@{
    generated_utc = [DateTime]::UtcNow.ToString('O')
    opcode_catalog_sha256 = (Get-FileHash -LiteralPath $catalogPath -Algorithm SHA256).Hash
    supplemental_catalog_sha256 = (Get-FileHash -LiteralPath $supplementPath -Algorithm SHA256).Hash
    native_dispatch_sha256 = (Get-FileHash -LiteralPath $dispatchPath -Algorithm SHA256).Hash
    physical_decompiler_outputs = $physical.Count
    effective_scripts = $effectiveByName.Count
    patched_effective_scripts = @($effectiveByName.Values | Where-Object IsPatch).Count
    catalog_opcodes = $definitions.Count
    dispatch_slots = $dispatch.Count
    corpus_opcodes = $aggregate.Count
    corpus_calls = ($aggregate.Values | Measure-Object Calls -Sum).Sum
    dispatched_not_in_catalog = @($dispatch.Keys | Where-Object { -not $definitions.ContainsKey($_) }).Count
    catalog_not_dispatched = @($definitions.Keys | Where-Object { -not $dispatch.ContainsKey($_) }).Count
    dispatched_not_called = @($definitions.Keys | Where-Object { $dispatch.ContainsKey($_) -and -not $aggregate.ContainsKey($_) }).Count
    called_without_dispatch = @($aggregate.Keys | Where-Object { -not $dispatch.ContainsKey($_) }).Count
    unparsed_instruction_lines = $unparsed.Count
    ledger_sha256 = (Get-FileHash -LiteralPath (Join-Path $outputPath "opcode-ledger.csv") -Algorithm SHA256).Hash
    call_sites_sha256 = (Get-FileHash -LiteralPath (Join-Path $outputPath "effective-call-sites.csv") -Algorithm SHA256).Hash
    effective_scripts_sha256 = (Get-FileHash -LiteralPath (Join-Path $outputPath "effective-scripts.csv") -Algorithm SHA256).Hash
    coverage_gaps_sha256 = (Get-FileHash -LiteralPath (Join-Path $outputPath "coverage-gaps.csv") -Algorithm SHA256).Hash
}
$summary | ConvertTo-Json | Set-Content -Encoding UTF8 -LiteralPath (Join-Path $outputPath "summary.json")
$summary.GetEnumerator() | ForEach-Object { "$($_.Key)=$($_.Value)" }
