param()

$ErrorActionPreference = 'Stop'
$workspace = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..\..')).Path
$callback = @(Get-Content -LiteralPath (Join-Path $workspace 'Tools\Artifacts\OpcodeCensus\Corpus\Decompiled\CALLBACK_LOAD.BIN.txt'))
$ledger = Import-Csv -LiteralPath (Join-Path $workspace 'Tools\Artifacts\OpcodeCensus\opcode-ledger.csv')
$audit = @(Get-Content -LiteralPath (Join-Path $workspace 'Tools\Artifacts\EushullyRoom\native-callback-all-bank-audit.txt'))

$labels = @($callback | ForEach-Object {
    if ($_ -match '^(u[0-9a-fA-F]{8})\b') { $Matches[1] }
} | Sort-Object -Unique)
$handlers = @($ledger | Where-Object { $_.CatalogLabel -in $labels } |
    ForEach-Object { $_.NativeHandler.ToLowerInvariant() } | Sort-Object -Unique)
$roots = @($audit | Where-Object { $_ -match '^ROOT handler=' })
$rootIds = @($roots | ForEach-Object {
    if ($_ -notmatch '^ROOT handler=([0-9a-f]{8}) reachable_depth3=\d+ bank_refs=\d+ key_refs=\d+$') {
        throw 'Full callback handler audit format changed.'
    }
    $Matches[1]
} | Sort-Object -Unique)
if ($labels.Count -ne 25 -or $handlers.Count -ne 25 -or
    $roots.Count -ne 25 -or ($handlers -join ',') -ne ($rootIds -join ',')) {
    throw 'Full callback native handler audit does not cover exact effective opcode set.'
}

$bank = @($audit | Where-Object { $_ -match '^BANK ' })
$otherBank = @($bank | Where-Object { $_ -notmatch 'function=004198d0 instruction=' })
$writerRoots = @($otherBank | ForEach-Object {
    if ($_ -notmatch '^BANK root=([0-9a-f]{8}) depth=1 function=00426750 instruction=') {
        throw 'Callback handler reaches an unclassified direct bank reference.'
    }
    $Matches[1]
} | Sort-Object -Unique)
$expectedWriters = @('00427f20','00427f50','00428060','0042a480')
if ($bank.Count -ne 42 -or $otherBank.Count -ne 12 -or
    ($writerRoots -join ',') -ne ($expectedWriters -join ',')) {
    throw 'Full callback bank-writer inventory changed.'
}

$writerLabels = @($ledger | Where-Object { $_.NativeHandler.ToLowerInvariant() -in $expectedWriters } |
    ForEach-Object { $_.CatalogLabel })
$writerCalls = @($callback | Where-Object {
    $line = $_
    @($writerLabels | Where-Object { $line.StartsWith($_ + ' ') }).Count -gt 0
})
if ($writerCalls.Count -ne 8 -or
    @($writerCalls | Where-Object { $_ -notmatch '^u[0-9a-fA-F]{8} \(global-int (4f8|4fd)\)$' }).Count -ne 0) {
    throw 'Callback generic-writer destination operands changed.'
}

"PASS callback_handlers=25 depth=3 bank_refs=42 generic_writer_refs=12 writer_handlers=4 writer_calls=8 destinations=0x4F8,0x4FD"
