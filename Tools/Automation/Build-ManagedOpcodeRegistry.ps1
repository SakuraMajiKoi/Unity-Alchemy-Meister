param(
    [string]$Ledger = "Tools/Artifacts/OpcodeCensus/opcode-ledger.csv",
    [string]$NativeEvidenceRoot = "Tools/Artifacts/OpcodeBatch",
    [string]$ParserSource = "Ported Game/Assets/Scripts/Sys4ScriptParser.cs",
    [string]$VmSource = "Ported Game/Assets/Scripts/Sys4Vm.cs",
    [string]$SyntheticSource = "Ported Game/Assets/Scripts/TitleScreen.cs",
    [string]$Output = "Tools/Artifacts/OpcodeCensus/managed-opcode-registry.csv",
    [string]$Summary = "Tools/Artifacts/OpcodeCensus/managed-opcode-registry.summary.json"
)

$ErrorActionPreference = 'Stop'
function Hex([uint32]$Value) { "0x{0:X3}" -f $Value }
function OpcodeLiterals([string]$Path) {
    $set = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
    $text = Get-Content -Raw -LiteralPath (Resolve-Path -LiteralPath $Path).Path
    foreach ($match in [regex]::Matches($text, '(?i)\b0x([0-9a-f]{1,3})\b')) {
        [void]$set.Add((Hex ([Convert]::ToUInt32($match.Groups[1].Value, 16))))
    }
    $set
}
function Relative([string]$Path) {
    [IO.Path]::GetRelativePath((Get-Location).Path, $Path).Replace('\', '/')
}

$ledgerPath = (Resolve-Path -LiteralPath $Ledger).Path
$parserPath = (Resolve-Path -LiteralPath $ParserSource).Path
$vmPath = (Resolve-Path -LiteralPath $VmSource).Path
$syntheticPath = (Resolve-Path -LiteralPath $SyntheticSource).Path
$nativeRoot = (Resolve-Path -LiteralPath $NativeEvidenceRoot).Path
$parserOpcodes = OpcodeLiterals $parserPath
$vmOpcodes = OpcodeLiterals $vmPath
$syntheticOpcodes = OpcodeLiterals $syntheticPath

$nativeEvidence = @{}
Get-ChildItem -LiteralPath $nativeRoot -Recurse -File -Filter 'summary.csv' | Sort-Object FullName | ForEach-Object {
    $evidenceFile = $_
    Import-Csv -LiteralPath $evidenceFile.FullName | ForEach-Object {
        if ($_.opcode -match '^0x([0-9A-Fa-f]+)$' -and $_.handler_address -notin @('', '<missing>')) {
            $nativeEvidence[(Hex ([Convert]::ToUInt32($matches[1], 16)))] = Relative $evidenceFile.FullName
        }
    }
}

$active = @(Import-Csv -LiteralPath $ledgerPath | Where-Object { [int]$_.EffectiveCalls -gt 0 })
$rows = foreach ($entry in $active | Sort-Object { [Convert]::ToUInt32($_.Opcode.Substring(2), 16) }) {
    $opcode = $entry.Opcode
    $parserPresent = $parserOpcodes.Contains($opcode)
    $vmPresent = $vmOpcodes.Contains($opcode)
    $syntheticPresent = $syntheticOpcodes.Contains($opcode)
    $nativePath = $nativeEvidence[$opcode]
    [PSCustomObject]@{
        Opcode = $opcode
        Label = $entry.CatalogLabel
        ArgumentCount = [int]$entry.ArgumentCount
        EffectiveCalls = [int]$entry.EffectiveCalls
        EffectiveScripts = [int]$entry.EffectiveScripts
        ParserDefinition = if ($parserPresent) { 'direct-literal-found' } else { 'unassessed-no-direct-literal' }
        ManagedContract = if ($vmPresent) { 'direct-reference-unassessed' } else { 'unassessed-no-direct-reference' }
        SyntheticTest = if ($syntheticPresent) { 'direct-reference-unassessed' } else { 'unassessed-no-direct-reference' }
        AuthenticTest = 'call-sites-inventoried-unreplayed'
        NativeEvidence = if ($nativePath) { 'handler-exported' } else { 'missing' }
        NativeEvidenceFile = $nativePath ?? ''
        ManagedEvidenceFile = if ($vmPresent) { Relative $vmPath } else { '' }
        SyntheticEvidenceFile = if ($syntheticPresent) { Relative $syntheticPath } else { '' }
        AuthenticEvidenceFile = 'Tools/Artifacts/OpcodeCensus/effective-call-sites.csv'
        NextAudit = if (-not $nativePath) { 'export-native-handler' }
            elseif (-not $parserPresent) { 'recover-managed-parser-signature' }
            elseif (-not $vmPresent) { 'recover-managed-contract' }
            elseif (-not $syntheticPresent) { 'add-synthetic-contract-test' }
            else { 'audit-direct-references-and-authentic-route' }
    }
}

$outputPath = [IO.Path]::GetFullPath((Join-Path (Get-Location) $Output))
$summaryPath = [IO.Path]::GetFullPath((Join-Path (Get-Location) $Summary))
[IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($outputPath)) | Out-Null
$rows | Export-Csv -NoTypeInformation -Encoding UTF8 -LiteralPath $outputPath
$result = [ordered]@{
    generated_utc = [DateTime]::UtcNow.ToString('O')
    active_opcodes = $rows.Count
    parser_direct_literals = @($rows | Where-Object ParserDefinition -eq 'direct-literal-found').Count
    managed_direct_references = @($rows | Where-Object ManagedContract -eq 'direct-reference-unassessed').Count
    synthetic_direct_references = @($rows | Where-Object SyntheticTest -eq 'direct-reference-unassessed').Count
    native_handlers_exported = @($rows | Where-Object NativeEvidence -eq 'handler-exported').Count
    authentic_call_sites_inventoried = @($rows | Where-Object AuthenticTest -eq 'call-sites-inventoried-unreplayed').Count
    registry_sha256 = (Get-FileHash -LiteralPath $outputPath -Algorithm SHA256).Hash
}
$result | ConvertTo-Json | Set-Content -Encoding UTF8 -LiteralPath $summaryPath
$result.GetEnumerator() | ForEach-Object { "$($_.Key)=$($_.Value)" }
