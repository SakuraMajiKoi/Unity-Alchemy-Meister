param(
    [string]$LedgerFile = "Tools/Artifacts/OpcodeCensus/opcode-ledger.csv",
    [string]$RegistryFile = "Tools/Artifacts/OpcodeCensus/managed-opcode-registry.csv",
    [string]$SummaryFile = "Tools/Artifacts/OpcodeCensus/managed-opcode-registry.summary.json"
)

$ErrorActionPreference = 'Stop'
function Require([bool]$Condition, [string]$Message) { if (-not $Condition) { throw $Message } }

$ledgerRows = @(Import-Csv -LiteralPath (Resolve-Path -LiteralPath $LedgerFile).Path | Where-Object { [int]$_.EffectiveCalls -gt 0 })
$registryPath = (Resolve-Path -LiteralPath $RegistryFile).Path
$registryRows = @(Import-Csv -LiteralPath $registryPath)
$summaryData = Get-Content -Raw -LiteralPath (Resolve-Path -LiteralPath $SummaryFile).Path | ConvertFrom-Json
Require ($registryRows.Count -eq 269) "Managed registry must contain 269 active opcodes, got $($registryRows.Count)."
Require ($ledgerRows.Count -eq $registryRows.Count) "Ledger/registry active counts differ."
Require (@($registryRows | Group-Object Opcode | Where-Object Count -ne 1).Count -eq 0) "Registry contains duplicate opcode rows."
Require ((Get-FileHash -LiteralPath $registryPath -Algorithm SHA256).Hash -eq $summaryData.registry_sha256) "Registry hash differs from summary."

$ledgerByOpcode = @{}
foreach ($row in $ledgerRows) { $ledgerByOpcode[$row.Opcode] = $row }
$evidenceOpcodesByFile = @{}
foreach ($row in $registryRows) {
    Require ($ledgerByOpcode.ContainsKey($row.Opcode)) "Registry opcode absent from active ledger: $($row.Opcode)"
    Require ([int]$row.EffectiveCalls -eq [int]$ledgerByOpcode[$row.Opcode].EffectiveCalls) "Call count differs: $($row.Opcode)"
    Require ([int]$row.ArgumentCount -eq [int]$ledgerByOpcode[$row.Opcode].ArgumentCount) "Arity differs: $($row.Opcode)"
    Require ($row.NativeEvidence -eq 'handler-exported') "Active opcode lacks native handler export: $($row.Opcode)"
    Require (Test-Path -LiteralPath $row.NativeEvidenceFile) "Missing native evidence file: $($row.Opcode) $($row.NativeEvidenceFile)"
    if (-not $evidenceOpcodesByFile.ContainsKey($row.NativeEvidenceFile)) {
        $set = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
        Import-Csv -LiteralPath $row.NativeEvidenceFile | ForEach-Object {
            if ($_.opcode -match '^0x([0-9A-Fa-f]+)$') {
                [void]$set.Add(("0x{0:X3}" -f [Convert]::ToUInt32($matches[1], 16)))
            }
        }
        $evidenceOpcodesByFile[$row.NativeEvidenceFile] = $set
    }
    Require ($evidenceOpcodesByFile[$row.NativeEvidenceFile].Contains($row.Opcode)) "Native evidence file lacks row: $($row.Opcode)"
    Require (Test-Path -LiteralPath $row.AuthenticEvidenceFile) "Missing call-site inventory: $($row.Opcode)"
}

"PASS"
"active_opcodes=$($registryRows.Count)"
"native_handlers_exported=$(@($registryRows | Where-Object NativeEvidence -eq 'handler-exported').Count)"
"parser_direct_literals=$(@($registryRows | Where-Object ParserDefinition -eq 'direct-literal-found').Count)"
"managed_direct_references=$(@($registryRows | Where-Object ManagedContract -eq 'direct-reference-unassessed').Count)"
"synthetic_direct_references=$(@($registryRows | Where-Object SyntheticTest -eq 'direct-reference-unassessed').Count)"
"registry_sha256=$($summaryData.registry_sha256)"
