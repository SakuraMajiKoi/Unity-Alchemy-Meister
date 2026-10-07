param()

$ErrorActionPreference = 'Stop'
$workspace = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..\..')).Path
$ledger = Import-Csv -LiteralPath (Join-Path $workspace 'Tools\Artifacts\OpcodeCensus\opcode-ledger.csv')
$audit = @(Get-Content -LiteralPath (Join-Path $workspace 'Tools\Artifacts\EushullyRoom\native-callback-preamble-bank-audit.txt'))
$callback = @(Get-Content -LiteralPath (Join-Path $workspace 'Tools\Artifacts\OpcodeCensus\Corpus\Decompiled\CALLBACK_LOAD.BIN.txt'))
$branch = [array]::FindIndex($callback, [Predicate[string]] { param($line) $line -eq 'eq (local-int 1) (global-int 0) 1' })
if ($branch -lt 0) { throw 'Callback global-zero branch missing.' }

$labels = @($callback[0..($branch - 1)] | ForEach-Object {
    if ($_ -match '^(u[0-9a-fA-F]{8})\b') { $Matches[1] }
} | Sort-Object -Unique)
$handlers = @($ledger | Where-Object { $_.CatalogLabel -in $labels } |
    ForEach-Object { $_.NativeHandler.ToLowerInvariant() } | Sort-Object -Unique)
$expected = @('00416ce0','004173a0','00417d90','0041ce30','0041d250','0041d750',
    '0041d990','0041e2d0','0041e310','0041e350','0041e550','0041eaa0',
    '004202a0','00420e40')
if ($labels.Count -ne 14 -or ($handlers -join ',') -ne ($expected -join ',')) {
    throw 'Callback prebranch native handler inventory changed.'
}
$roots = @($audit | Where-Object { $_ -match '^ROOT handler=' })
$rootIds = @($roots | ForEach-Object {
    if ($_ -notmatch '^ROOT handler=([0-9a-f]{8}) reachable_depth3=\d+ bank_refs=\d+ key_refs=\d+$') {
        throw 'Native handler audit format changed.'
    }
    $Matches[1]
} | Sort-Object)
if ($roots.Count -ne 14 -or ($rootIds -join ',') -ne ($expected -join ',')) {
    throw 'Native callback prebranch handler audit is incomplete.'
}
$bank = @($audit | Where-Object { $_ -match '^BANK ' })
$key = @($audit | Where-Object { $_ -match '^KEY ' })
if (@($bank | Where-Object { $_ -notmatch 'function=004198d0 instruction=' }).Count -ne 0 -or
    @($key | Where-Object { $_ -notmatch 'function=004198d0 instruction=' }).Count -ne 0) {
    throw 'A prebranch handler reaches another direct bank or key reference within three calls.'
}

"PASS prebranch_unknown_handlers=14 depth=3 bank_refs=$($bank.Count) all_bank_refs=argument_reader_004198d0 direct_global0_writer=absent_within_audit"
