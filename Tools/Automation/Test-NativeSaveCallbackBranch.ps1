param()

$ErrorActionPreference = 'Stop'
$workspace = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..\..')).Path
$probe = Join-Path $workspace 'Tools\Probes\NativeSaveProbe\bin\Release\net8.0\NativeSaveProbe.exe'
$callbackPath = Join-Path $workspace 'Tools\Artifacts\OpcodeCensus\Corpus\Archive\CALLBACK_LOAD.BIN'
$controlPath = Join-Path $workspace 'Tools\Artifacts\OpcodeCensus\Corpus\Decompiled\CALLBACK_LOAD.BIN.txt'
$branchPath = Join-Path $workspace 'Tools\Artifacts\OpcodeBatch\native-08B-0A0\opcode-0A0.txt'

if ((Get-FileHash -LiteralPath $callbackPath -Algorithm SHA256).Hash -ne
    '1AE75A93EF537CB4BFCE2E24FF44C53A77F1C45FB88479B2469D0D58D224A49C') {
    throw 'Effective CALLBACK_LOAD.BIN changed.'
}
$control = Get-Content -LiteralPath $controlPath -Raw
$branch = Get-Content -LiteralPath $branchPath -Raw
if ($control -notmatch '(?s)eq \(local-int 1\) \(global-int 0\) 1\s+jcc \(local-int 1\) ffffffff label_00000714.*?call label_0000071c\s+call label_00001308\s+u00417070\s+mov \(global-int fd435\) 0' -or
    $control -notmatch '(?s)label_00000714\s+exit\s+exit\s+label_0000071c' -or
    $branch -notmatch '(?s)if \(iVar1 == 0\).*?iVar1 = FUN_004198d0\(3\);.*?else \{\s+iVar1 = FUN_004198d0\(2\);') {
    throw 'CALLBACK_LOAD branch or native jcc contract changed.'
}
$high = @([regex]::Matches($control, '\(global-int ([0-9a-f]+)\)') |
    ForEach-Object { [Convert]::ToInt32($_.Groups[1].Value, 16) } |
    Where-Object { $_ -ge 0xFD40F } | Sort-Object -Unique)
if (($high | ForEach-Object { '{0:X}' -f $_ }) -join ',' -ne 'FD418,FD419,FD42D,FD435') {
    throw 'CALLBACK_LOAD runtime-only operand set changed.'
}

$roots = @(Get-ChildItem -LiteralPath (Join-Path $workspace 'Original Save Games') -Directory)
if ($roots.Count -ne 1) { throw 'Expected one immutable native fixture set.' }
$slots = @(Get-ChildItem -LiteralPath (Join-Path $roots[0].FullName 'SAVE') -File |
    Where-Object { $_.Name -match '^SAVE\d{2,3}\.DAT$' })
if ($slots.Count -ne 152) { throw "Expected 152 slots; found $($slots.Count)." }
$distribution = @{}
foreach ($slot in $slots) {
    $lines = @(& $probe --callback-branch $slot.FullName)
    if ($LASTEXITCODE -ne 0 -or $lines.Count -ne 2 -or
        $lines[1] -notmatch '^CALLBACK_BRANCH global0=(\d+) code_index=(\d+)$') {
        throw "CALLBACK_LOAD saved branch parse failed: $($slot.Name)"
    }
    $key = "{0}:{1}" -f $Matches[1],$Matches[2]
    $distribution[$key] = 1 + ($distribution[$key] ?? 0)
}
$actual = @($distribution.GetEnumerator() | Sort-Object Name |
    ForEach-Object { "{0}={1}" -f $_.Name,$_.Value }) -join ','
if ($actual -ne '1:8=27,2:12=37,3:13=68,4:14=19,6:15=1') {
    throw "CALLBACK_LOAD saved branch distribution changed: $actual"
}

"PASS slots=$($slots.Count) branch_distribution=$actual high_operands=0xFD418,0xFD419,0xFD42D,0xFD435 global0_eq_1=fallthrough otherwise=exit"
