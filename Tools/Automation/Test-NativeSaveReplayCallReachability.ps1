param()

$ErrorActionPreference = 'Stop'
$workspace = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..\..')).Path
$corpus = Join-Path $workspace 'Tools\Artifacts\OpcodeCensus\Corpus\Decompiled'
$archive = Join-Path $workspace 'Tools\Artifacts\OpcodeCensus\Corpus\Archive'

if ((Get-FileHash -LiteralPath (Join-Path $archive 'INIT2.bin') -Algorithm SHA256).Hash -ne
    '5E4932184F30E6D35D9EE9B259F2987BD62E443479FA2D207FDE2EDFBAC5A65D' -or
    (Get-FileHash -LiteralPath (Join-Path $archive 'SPINIT.BIN') -Algorithm SHA256).Hash -ne
    '042FF09AA6BE95BE08A93D3776DB49DA97B85BACD1A3F47123611C7C55091570') {
    throw 'Effective INIT2 or SPINIT source changed.'
}

$literalCallers = @(& rg -l '^call-script (0|4542|4516)$' $corpus |
    ForEach-Object { [IO.Path]::GetFileName($_).ToUpperInvariant() } | Sort-Object)
if (($literalCallers -join ',') -ne 'INIT2.BIN.TXT,SYSTEM4.BIN.TXT') {
    throw 'Literal SYSTEM4/INIT2/SPINIT caller set changed.'
}
$replayReferences = @(& rg -l 'global-int 136364' $corpus |
    ForEach-Object { [IO.Path]::GetFileName($_).ToUpperInvariant() } | Sort-Object)
if (($replayReferences -join ',') -ne 'SPINIT.BIN.TXT') {
    throw 'Direct Replay first-cell reference set changed.'
}

$init = @(Get-Content -LiteralPath (Join-Path $corpus 'INIT2.bin.txt'))
$spinit = @(Get-Content -LiteralPath (Join-Path $corpus 'SPINIT.BIN.txt'))
$sc0000 = @(Get-Content -LiteralPath (Join-Path $corpus 'SC0000.BIN.txt'))
$callback = @(Get-Content -LiteralPath (Join-Path $corpus 'CALLBACK_LOAD.BIN.txt'))
$system4 = @(Get-Content -LiteralPath (Join-Path $corpus 'SYSTEM4.BIN.txt'))
if (-not ($init -contains 'mov (global-int 3d4220) 4521') -or
    -not ($init -contains 'call-script 4516') -or
    -not ($spinit -contains 'mov (global-int 136364) 432e') -or
    @($callback | Where-Object { $_ -match 'global-int (3d4220|136364)' }).Count -ne 0) {
    throw 'Runtime-only dispatch or Replay cell authoring changed.'
}
$dispatchCalls = 0
$guardedDispatchCalls = 0
for ($index = 0; $index + 3 -lt $sc0000.Count; $index++) {
    if ($sc0000[$index] -eq 'lookup-array (local-ptr 0) (global-int 3d4220) (global-int fd42d)' -and
        $sc0000[$index + 1] -match '^jcc \(local-ptr 0\) ' -and
        $sc0000[$index + 2] -eq $sc0000[$index] -and
        $sc0000[$index + 3] -eq 'call-script (local-ptr 0)') {
        $dispatchCalls++
        if ($index -ge 4 -and
            $sc0000[$index - 4] -eq 'lt (local-int 0) (global-int fd42d) 20' -and
            $sc0000[$index - 3] -match '^eq \(local-int 1\) \(global-int fd41b\) [0-9a-f]+$' -and
            $sc0000[$index - 2] -eq 'and (local-int 2) (local-int 0) (local-int 1)' -and
            $sc0000[$index - 1] -match '^jcc \(local-int 2\) ffffffff label_[0-9a-f]+$') {
            $guardedDispatchCalls++
        }
    }
}
if ($dispatchCalls -ne 39 -or $guardedDispatchCalls -ne $dispatchCalls) {
    throw "SC0000 runtime-only dispatch guard changed: sites=$dispatchCalls guarded=$guardedDispatchCalls"
}
$firstDispatch = [Array]::IndexOf($sc0000, 'lookup-array (local-ptr 0) (global-int 3d4220) (global-int fd42d)')
$firstHighRead = [Array]::IndexOf($sc0000, 'eq (local-int 0) (global-int 1372d9) 1')
$firstHighWrite = [Array]::IndexOf($sc0000, 'mov (global-int 1372d9) 0')
$firstSceneIndexRead = [Array]::IndexOf($sc0000, 'gre (local-int 0) (global-int fec10) 0')
if ($firstHighRead -lt 0 -or $firstHighWrite -le $firstHighRead -or
    $firstSceneIndexRead -le $firstHighRead -or
    $firstDispatch -le $firstSceneIndexRead -or
    -not ($sc0000[0..($firstHighRead - 1)] -contains 'call label_000002d0') -or
    -not ($sc0000[0..($firstHighRead - 1)] -contains 'jmp label_000018b4') -or
    @($callback | Where-Object { $_ -match 'global-int (1372d9|fec10|3d4220)' }).Count -ne 0 -or
    -not ($system4 -contains 'call-script (global-int 4f6)')) {
    throw 'SAVE00 SC0000 entry high-bank read boundary changed.'
}
if ($firstDispatch -lt 0 -or
    -not (@($sc0000[0..($firstDispatch - 1)] | Where-Object { $_ -eq 'wait-for-input 0' }).Count -gt 0) -or
    -not (@($sc0000[0..($firstDispatch - 1)] | Where-Object { $_ -eq 'mov (global-int fd41b) 39' }).Count -gt 0) -or
    -not (@($sc0000[0..($firstDispatch - 1)] | Where-Object { $_ -eq 'mov (global-int fd42d) 0' }).Count -gt 0) -or
    -not (@($sc0000[0..($firstDispatch - 1)] | Where-Object { $_ -eq 'jmp label_0001fa10' }).Count -gt 0) -or
    -not (@($sc0000[0..($firstDispatch - 1)] | Where-Object { $_ -eq 'label_0001f9f4' }).Count -gt 0)) {
    throw 'First SC0000 dispatch local wait and state setup changed.'
}
$prefixCalls = @($sc0000[0..($firstDispatch - 1)] | Where-Object { $_ -match '^call-script ' })
if (($prefixCalls -join ',') -ne 'call-script 34,call-script 35,call-script 36,call-script 34,call-script 37') {
    throw 'SC0000 pre-dispatch external call sequence changed.'
}
$prefixWaits = @($sc0000[0..($firstDispatch - 1)] | Where-Object { $_ -eq 'wait-for-input 0' }).Count
if ($prefixWaits -ne 233) { throw "SC0000 pre-dispatch wait inventory changed: $prefixWaits" }

$postLoadHelper = Get-Content -LiteralPath (Join-Path $workspace 'Tools\Artifacts\EushullyRoom\native-postload-48a200.txt') -Raw
$resetHelper = Get-Content -LiteralPath (Join-Path $workspace 'Tools\Artifacts\EushullyRoom\native-postload-403ea0.txt') -Raw
if ($postLoadHelper -notmatch 'CALL 0x0044eab0' -or
    $postLoadHelper -notmatch 'CALL 0x0048af80' -or
    $postLoadHelper -match '57f20|57f08|3d4220' -or
    $resetHelper -match 'CALL 0x|57f20|57f08|3d4220') {
    throw 'Post-copy native helper boundary changed.'
}

$names = 'SC0000.BIN','SC0560.BIN','SC1010.BIN','SC1150.BIN','SC1160.BIN',
    'SC1170.BIN','SC1190.BIN','SC6350.BIN','$3$SC2810.bin','$3$SC2850.bin'
$dynamicCounts = @()
foreach ($name in $names) {
    $path = Join-Path $corpus ($name + '.txt')
    $calls = @(Select-String -LiteralPath $path -Pattern '^call-script \(')
    if (@($calls | Where-Object { $_.Line -ne 'call-script (local-ptr 0)' }).Count -ne 0) {
        throw "New dynamic call operand shape: $name"
    }
    $dynamicCounts += $calls.Count
}
if (($dynamicCounts -join ',') -ne '78,62,2,16,18,12,0,2,0,0') {
    throw "Immediate target dynamic call inventory changed: $($dynamicCounts -join ',')"
}

"PASS literal_init_callers=SYSTEM4,INIT2 replay_first_cell_ref=SPINIT init2_dispatch_cell=0x3D4220 sc0000_entry_high_read=0x1372D9 sc0000_dispatch_sites=$dispatchCalls guarded=$guardedDispatchCalls prefix_calls=5 prefix_waits=$prefixWaits post_copy_helpers=bounded immediate_dynamic_calls=190"
