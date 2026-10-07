param(
    [string]$CensusDirectory = "Tools/Artifacts/OpcodeCensus",
    [string]$DecompilerCorpus = "Tools/Artifacts/OpcodeCensus/Corpus/Decompiled",
    [string]$EffectiveSourceManifest = "Tools/Artifacts/OpcodeCensus/Corpus/effective-sys4-scripts.csv",
    [string]$NonScriptManifest = "Tools/Artifacts/OpcodeCensus/Corpus/non-sys4-bin.csv",
    [string]$GameData = "Ported Game/Original Game",
    [string]$OpcodeCatalog = "Tools/Eushully-Decompiler/Decompiler/age-shared.cpp",
    [string]$SupplementalCatalog = "Tools/Automation/sys4-opcode-supplement.csv"
)

$ErrorActionPreference = "Stop"
function Require([bool]$Condition, [string]$Message) { if (-not $Condition) { throw $Message } }

$census = (Resolve-Path -LiteralPath $CensusDirectory).Path
$corpus = (Resolve-Path -LiteralPath $DecompilerCorpus).Path
$catalog = (Resolve-Path -LiteralPath $OpcodeCatalog).Path
$supplement = (Resolve-Path -LiteralPath $SupplementalCatalog).Path
$sourceManifest = @(Import-Csv -LiteralPath (Resolve-Path -LiteralPath $EffectiveSourceManifest).Path)
$nonScripts = @(Import-Csv -LiteralPath (Resolve-Path -LiteralPath $NonScriptManifest).Path)
$gameDataPath = (Resolve-Path -LiteralPath $GameData).Path
$summary = Get-Content -Raw -LiteralPath (Join-Path $census "summary.json") | ConvertFrom-Json
$dispatch = @(Import-Csv -LiteralPath (Join-Path $census "native-dispatch.csv"))
$ledger = @(Import-Csv -LiteralPath (Join-Path $census "opcode-ledger.csv"))
$calls = @(Import-Csv -LiteralPath (Join-Path $census "effective-call-sites.csv"))
$scripts = @(Import-Csv -LiteralPath (Join-Path $census "effective-scripts.csv"))

Require ((Get-FileHash -LiteralPath $catalog -Algorithm SHA256).Hash -eq $summary.opcode_catalog_sha256) "Opcode catalog changed without census regeneration."
Require ((Get-FileHash -LiteralPath $supplement -Algorithm SHA256).Hash -eq $summary.supplemental_catalog_sha256) "Supplemental opcode catalog changed without census regeneration."
Require ((Get-FileHash -LiteralPath (Join-Path $census "native-dispatch.csv") -Algorithm SHA256).Hash -eq $summary.native_dispatch_sha256) "Native dispatch changed without census regeneration."
Require ($scripts.Count -eq [int]$summary.effective_scripts) "Effective script manifest count differs from summary."
Require ($sourceManifest.Count -eq $scripts.Count) "VFS-selected source manifest differs from decompiled corpus."
Require ($dispatch.Count -eq [int]$summary.dispatch_slots) "Native dispatch row count differs from summary."
Require (@($ledger | Group-Object Opcode | Where-Object Count -ne 1).Count -eq 0) "Opcode ledger contains duplicate keys."
Require (@($scripts | Group-Object { $_.Script.ToUpperInvariant() } | Where-Object Count -ne 1).Count -eq 0) "Effective script manifest contains duplicate logical IDs."
Require ([int]$summary.called_without_dispatch -eq 0) "Effective corpus contains opcode without native dispatch."
Require ([int]$summary.unparsed_instruction_lines -eq 0) "Decompiler corpus contains unparsed instruction lines."
Require ((Get-Item -LiteralPath (Join-Path $census "unparsed-lines.txt")).Length -eq 0) "Unparsed-line evidence is not empty."

$ledgerByOpcode = @{}
foreach ($row in $ledger) { $ledgerByOpcode[$row.Opcode] = $row }
foreach ($row in $dispatch) {
    $key = "0x{0:X3}" -f [Convert]::ToUInt32($row.opcode.Substring(2), 16)
    Require ($ledgerByOpcode.ContainsKey($key)) "Dispatched opcode missing ledger row: $key"
}
foreach ($row in $calls) {
    Require ($ledgerByOpcode.ContainsKey($row.Opcode)) "Called opcode missing ledger row: $($row.Opcode)"
    Require ($ledgerByOpcode[$row.Opcode].DispatchPresent -eq 'True') "Called opcode lacks native dispatch: $($row.Opcode)"
}

$sourceByScript = @{}
foreach ($row in $sourceManifest) { $sourceByScript[$row.Script.ToUpperInvariant()] = $row }
$nonScriptNames = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
foreach ($row in $nonScripts) { [void]$nonScriptNames.Add($row.Script) }
$archiveNames = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
$mounts = @(Get-ChildItem -LiteralPath $gameDataPath -File -Filter '*.AAI' | Sort-Object Name)
Require ($mounts.Count -eq 3) "Mounted archive count changed; refresh native namespace audit."
foreach ($indexName in @('SYS4INI.BIN') + @($mounts | ForEach-Object Name)) {
    $records = @(dotnet run --project 'Tools/LegacyProbe/LegacyProbe.csproj' -- $gameDataPath '.BIN' '-' $indexName 2>$null)
    Require ($LASTEXITCODE -eq 0) "Archive index listing failed: $indexName"
    foreach ($record in $records) {
        Require ($record -match '^0x[0-9A-Fa-f]+\t([^\t]+)\t') "Unexpected archive index record: $indexName"
        $name = $matches[1]
        [void]$archiveNames.Add($name)
        Require ($sourceByScript.ContainsKey($name.ToUpperInvariant()) -or $nonScriptNames.Contains($name)) "Archive BIN omitted from effective corpus: $indexName $name"
    }
}
foreach ($row in $sourceManifest | Where-Object SourceKind -eq 'Archive') {
    Require ($archiveNames.Contains($row.Script)) "Selected archive script absent from current indexes: $($row.Script)"
}
foreach ($row in $scripts) {
    $logical = $row.Script.Substring(0, $row.Script.Length - 4).ToUpperInvariant()
    Require ($sourceByScript.ContainsKey($logical)) "Decompiler output lacks VFS source record: $($row.Script)"
    Require ($row.SelectedSource -eq $sourceByScript[$logical].SelectedSource) "Selected VFS source drifted: $($row.Script)"
    $selectedPath = Join-Path (Get-Location).Path $sourceByScript[$logical].SelectedSource
    Require ($sourceByScript[$logical].Sha256 -eq (Get-FileHash -LiteralPath $selectedPath -Algorithm SHA256).Hash) "Selected source hash drifted: $($row.Script)"
    $expectedPatched = $sourceByScript[$logical].SourceKind.StartsWith('Patch', [StringComparison]::OrdinalIgnoreCase)
    Require (($row.Patched -eq 'True') -eq $expectedPatched) "Patch provenance differs: $($row.Script)"
    Require ($row.Sha256 -eq (Get-FileHash -LiteralPath (Join-Path $corpus $row.Script) -Algorithm SHA256).Hash) "Decompiler output hash drifted: $($row.Script)"
}

$missingCatalog = @($ledger | Where-Object { $_.DispatchPresent -eq 'True' -and $_.CatalogPresent -eq 'False' } | ForEach-Object Opcode)
$expectedMissingCatalog = @()
Require (($missingCatalog -join ',') -eq ($expectedMissingCatalog -join ',')) "Native/catalog gap set changed: $($missingCatalog -join ',')"

"PASS"
"dispatch_slots=$($summary.dispatch_slots)"
"effective_scripts=$($summary.effective_scripts)"
"effective_calls=$($summary.corpus_calls)"
"effective_opcodes=$($summary.corpus_opcodes)"
"native_missing_catalog=$($missingCatalog -join '|')"
"ledger_sha256=$($summary.ledger_sha256)"
