param()

$ErrorActionPreference = 'Stop'
$workspace = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..\..')).Path
$game = Join-Path $workspace 'Ported Game\Original Game'
$mount = Join-Path $game 'APPEND03.AAI'
$vfsProbe = Join-Path $workspace 'Tools\Probes\VfsEntryProbe\bin\Release\net8.0\VfsEntryProbe.exe'
$saveProbe = Join-Path $workspace 'Tools\Probes\NativeSaveProbe\bin\Release\net8.0\NativeSaveProbe.exe'
$corpus = Join-Path $workspace 'Tools\Artifacts\OpcodeCensus\Corpus\Decompiled'
$nativeMount = Get-Content -LiteralPath (Join-Path $workspace 'Tools\Artifacts\EushullyRoom\native-namespace-mount-44e840.txt') -Raw
$nativeResolver = Get-Content -LiteralPath (Join-Path $workspace 'Tools\Artifacts\EushullyRoom\native-script-id-resolve-44eab0.txt') -Raw
$nativeEntry = Get-Content -LiteralPath (Join-Path $workspace 'Tools\Artifacts\EushullyRoom\native-namespace-lookup-401410.txt') -Raw

if ((Get-FileHash -LiteralPath $mount -Algorithm SHA256).Hash -ne
    '85598367083FAEE30BAB67E64C1F5AE3B5AF57E712D4AA01837B82CEB762774E' -or
    $nativeMount -notmatch 'puVar5\[0x45\] \* 4' -or
    $nativeResolver -notmatch 'local_110 = \(int\)param_3 >> 0x18;' -or
    $nativeResolver -notmatch 'uVar2 = param_3 & 0xffffff;' -or
    $nativeEntry -notmatch 'param_3 = param_3 \* 0x50;' -or
    $nativeEntry -notmatch '0x48 \+ param_3' -or
    $nativeEntry -notmatch '0x4c \+ param_3') {
    throw 'Native namespace mount or entry layout changed.'
}

$expected = @(
    @{ Local = 2; Slot = 'SAVE61.DAT'; Target = '0x3000002'; Script = '$3$SC2810.BIN'; Hash = 'EC3853E24B75DD25876DAC87AA97D7345F223966AC659B88B1A55FBC33D7AF48'; Writes = 608 },
    @{ Local = 299; Slot = 'SAVE62.DAT'; Target = '0x300012B'; Script = '$3$SC2850.BIN'; Hash = '830EC970604C84D9E96B5676DAF3584EE9A40A43BDFF0074072ECF5EDEC70C4E'; Writes = 308 }
)
$roots = @(Get-ChildItem -LiteralPath (Join-Path $workspace 'Original Save Games') -Directory)
if ($roots.Count -ne 1) { throw 'Expected one immutable native fixture set.' }
foreach ($case in $expected) {
    $entry = @(& $vfsProbe $game --aai-entry ("3:{0}" -f $case.Local))
    $entryPattern = '^namespace=3 mount=APPEND03\.AAI local_index=' + $case.Local +
        ' entries=1239 logical_id=' + [regex]::Escape($case.Script) + ' archive=APPEND03\.ALF '
    if ($LASTEXITCODE -ne 0 -or $entry.Count -ne 1 -or
        $entry[0] -notmatch $entryPattern) {
        throw "Namespace-3 AAI entry changed: $($case.Local)"
    }
    $slot = Join-Path $roots[0].FullName (Join-Path 'SAVE' $case.Slot)
    $target = @(& $saveProbe --system4-target $slot)
    if ($LASTEXITCODE -ne 0 -or $target.Count -ne 2 -or
        $target[1] -ne "SYSTEM4_TARGET code_index=8 index=0x4F6 value=$($case.Target)") {
        throw "Saved namespace-3 target changed: $($case.Slot)"
    }
    if ((Get-FileHash -LiteralPath (Join-Path $game $case.Script) -Algorithm SHA256).Hash -ne $case.Hash) {
        throw "Effective namespaced script changed: $($case.Script)"
    }
    $decompiled = Join-Path $corpus ($case.Script + '.txt')
    $lines = @(Get-Content -LiteralPath $decompiled)
    $runtimeOnlyWrites = @($lines | Where-Object {
        $_ -match '^mov \(global-int ([0-9a-f]+)\)' -and
        [Convert]::ToInt32($Matches[1], 16) -ge 0xFD40F
    })
    if ($runtimeOnlyWrites.Count -ne $case.Writes -or
        @($lines | Where-Object { $_ -match '^mov \(global-int fec10\)' }).Count -ne 1 -or
        @($lines | Where-Object { $_ -match '^mov \(global-int 136364\)' }).Count -ne 0 -or
        @($lines | Where-Object { $_ -match '^call-script (4542|4516)$' }).Count -ne 0 -or
        @($lines | Where-Object { $_ -match '^call-script \(' }).Count -ne 0) {
        throw "Direct runtime-only writes or call boundary changed: $($case.Script)"
    }
}

$allTargets = 'SC0000.BIN','SC0560.BIN','SC1010.BIN','SC1150.BIN','SC1160.BIN',
    'SC1170.BIN','SC1190.BIN','SC6350.BIN','$3$SC2810.bin','$3$SC2850.bin'
foreach ($name in $allTargets) {
    $path = Join-Path $corpus ($name + '.txt')
    if (@(Select-String -LiteralPath $path -Pattern '^call-script (4542|4516)$','^mov \(global-int 136364\)').Count -ne 0) {
        throw "Immediate resume script directly initializes Replay cell: $name"
    }
}

"PASS namespace3_mount=APPEND03.AAI targets=0x3000002:`$3`$SC2810.BIN,0x300012B:`$3`$SC2850.BIN runtime_only_direct_writes=608,308 direct_replay_cell=absent"
