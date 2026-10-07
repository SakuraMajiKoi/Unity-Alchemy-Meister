param()

$ErrorActionPreference = 'Stop'
$workspace = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..\..')).Path
$script = @(Get-Content -LiteralPath (Join-Path $workspace 'Tools\Artifacts\OpcodeCensus\Corpus\Decompiled\SC0000.BIN.txt'))
$ledger = Import-Csv -LiteralPath (Join-Path $workspace 'Tools\Artifacts\OpcodeCensus\opcode-ledger.csv')
$audit = @(Get-Content -LiteralPath (Join-Path $workspace 'Tools\Artifacts\EushullyRoom\native-sc0000-entry-handler-bank-audit.txt'))

$start = [Array]::IndexOf($script, 'call label_000002d0')
$return = [Array]::IndexOf($script, 'ret')
$read = [Array]::IndexOf($script, 'eq (local-int 0) (global-int 1372d9) 1')
if ($start -lt 0 -or $return -le $start -or $read -le $return -or
    -not ($script[$start..$read] -contains 'jmp label_000018b4')) {
    throw 'SC0000 initial subroutine or high-bank read order changed.'
}
$labels = @($script[0..$return] | ForEach-Object {
    if ($_ -match '^(u[0-9a-fA-F]{8})\b') { $Matches[1] }
} | Sort-Object -Unique)
$handlers = @($ledger | Where-Object { $_.CatalogLabel -in $labels } |
    ForEach-Object { $_.NativeHandler.ToLowerInvariant() } | Sort-Object -Unique)
$expected = @('00416e50','004172f0','00417c30','00417c80','00417f30','0041ccd0','0041dd90','0041e060','00423090')
if ($labels.Count -ne 9 -or ($handlers -join ',') -ne ($expected -join ',')) {
    throw 'SC0000 initial subroutine handler set changed.'
}
$rootIds = @($audit | Where-Object { $_ -match '^ROOT handler=' } | ForEach-Object {
    if ($_ -notmatch '^ROOT handler=([0-9a-f]{8}) reachable_depth3=\d+ bank_refs=\d+ key_refs=\d+$') {
        throw 'SC0000 entry handler audit format changed.'
    }
    $Matches[1]
} | Sort-Object)
$bank = @($audit | Where-Object { $_ -match '^BANK ' })
if (($rootIds -join ',') -ne ($expected -join ',') -or $bank.Count -ne 8 -or
    @($bank | Where-Object { $_ -notmatch 'function=004198d0 instruction=' }).Count -ne 0) {
    throw 'SC0000 entry handler reaches a direct bank reference outside argument reader.'
}
"PASS sc0000_entry_handlers=9 depth=3 bank_refs=8 all_bank_refs=argument_reader_004198d0 entry_high_read=0x1372D9"
