param()

$ErrorActionPreference = 'Stop'
$workspace = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..\..')).Path
$probe = Join-Path $workspace 'Tools\Probes\NativeSaveProbe\bin\Release\net8.0\NativeSaveProbe.exe'
$loaderPath = Join-Path $workspace 'Tools\Artifacts\EushullyRoom\native-save-loader-40faa0.txt'
$exitPath = Join-Path $workspace 'Tools\Artifacts\OpcodeBatch\native-title-audit\opcode-002.txt'
$loadScriptPath = Join-Path $workspace 'Tools\Artifacts\OpcodeBatch\native-call-script\helper-0040e6b0.txt'
$callbackPath = Join-Path $workspace 'Tools\Artifacts\OpcodeCensus\Corpus\Archive\CALLBACK_LOAD.BIN'
$callbackControlPath = Join-Path $workspace 'Tools\Artifacts\OpcodeCensus\Corpus\Decompiled\CALLBACK_LOAD.BIN.txt'
$initControlPath = Join-Path $workspace 'Tools\Artifacts\OpcodeCensus\Corpus\Decompiled\INIT2.bin.txt'
$spinitControlPath = Join-Path $workspace 'Tools\Artifacts\OpcodeCensus\Corpus\Decompiled\SPINIT.BIN.txt'
$system4Path = Join-Path $workspace 'Tools\Artifacts\OpcodeCensus\Corpus\Archive\SYSTEM4.BIN'
$ledgerPath = Join-Path $workspace 'Tools\Artifacts\OpcodeCensus\opcode-ledger.csv'
$resumeInspector = Join-Path $workspace 'Tools\Automation\Inspect-Sys4ResumeOffsets.py'
$nativeScriptLoadCallers = Join-Path $workspace 'Tools\Artifacts\EushullyRoom\native-script-load-callers.txt'

if ((Get-FileHash -LiteralPath $callbackPath -Algorithm SHA256).Hash -ne
    '1AE75A93EF537CB4BFCE2E24FF44C53A77F1C45FB88479B2469D0D58D224A49C') {
    throw 'Effective CALLBACK_LOAD.BIN hash changed.'
}
if ((Get-FileHash -LiteralPath $system4Path -Algorithm SHA256).Hash -ne
    '5849E286AFEA8DEFE5A8D7612330277433B4636B14F888290E437BDE638BA7BF') {
    throw 'Effective SYSTEM4.BIN hash changed.'
}

$loader = Get-Content -LiteralPath $loaderPath -Raw
if ($loader -notmatch '(?s)if \(param_3 != 3\) goto LAB_00410e08;.*?_memset\(\*\(void \*\*\)\(param_1 \+ 0x57f20\),0,\*\(int \*\)\(param_1 \+ 0x57f08\) \* 4 \+ 4\);.*?FID_conflict__memcpy\(\*\(void \*\*\)\(param_1 \+ 0x57f20\),local_424,\*puVar4 \* 4\);' -or
    $loader -notmatch 'FUN_0044e1d0\(s_CALLBACK_LOAD_BIN_00575e6c\)' -or
    $loader -notmatch 'FUN_0040f0c0\(3,param_4\)' -or
    $loader -notmatch 'FUN_0040e6b0\(uVar5,iVar12\)') {
    throw 'Native type-3 clear/copy/callback boundary changed.'
}

$callback = Get-Content -LiteralPath $callbackControlPath -Raw
$init = Get-Content -LiteralPath $initControlPath -Raw
$spinit = Get-Content -LiteralPath $spinitControlPath -Raw
$exit = Get-Content -LiteralPath $exitPath -Raw
$loadScript = Get-Content -LiteralPath $loadScriptPath -Raw
if ($callback -match '(?m)^call-script\b' -or
    $callback -match '(?m)^mov \(global-int 136364\)' -or
    $callback -notmatch '(?m)^exit$' -or
    $init -notmatch '(?m)^call-script 4516$' -or
    $spinit -notmatch '(?m)^mov \(global-int 136364\) 432e$' -or
    $loadScript -notmatch '\*\(undefined4 \*\)\(param_1 \+ 0x57fec \+ \*\(int \*\)\(param_1 \+ 0x57fa0\) \* 0x78\) =' -or
    $loadScript -notmatch '\*\(undefined4 \*\)\(param_1 \+ 0x57fa4\)' -or
    $exit -notmatch 'if \(iVar3 == -0xb\)' -or
    $exit -notmatch 'FUN_0040f0c0\(uVar2,pcVar4\)') {
    throw 'Post-load callback or initializer control flow changed.'
}
$callbackLabels = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)
foreach ($line in ($callback -split "`r?`n")) {
    if ($line -match '^([a-z][a-z0-9_-]*)\b') { [void]$callbackLabels.Add($Matches[1]) }
}
$callbackHandlers = @(Import-Csv -LiteralPath $ledgerPath |
    Where-Object { $callbackLabels.Contains($_.CatalogLabel) } |
    ForEach-Object { $_.NativeHandler.ToLowerInvariant() })
$directScriptLoaders = @(Get-Content -LiteralPath $nativeScriptLoadCallers |
    ForEach-Object { if ($_ -match 'function=FUN_([0-9a-fA-F]{8})@') { $Matches[1].ToLowerInvariant() } })
if (@($callbackHandlers | Where-Object { $directScriptLoaders -contains $_ }).Count -ne 0) {
    throw 'A CALLBACK_LOAD native handler directly loads another script.'
}

$roots = @(Get-ChildItem -LiteralPath (Join-Path $workspace 'Original Save Games') -Directory)
if ($roots.Count -ne 1) { throw 'Expected one immutable native fixture set.' }
$save = Join-Path $roots[0].FullName 'SAVE'
$slots = @(Get-ChildItem -LiteralPath $save -File |
    Where-Object { $_.Name -match '^SAVE\d{2,3}\.DAT$' })
if ($slots.Count -ne 152) { throw "Expected 152 slots; found $($slots.Count)." }
$resumeIndices = [System.Collections.Generic.HashSet[int]]::new()
foreach ($slot in $slots) {
    $lines = @(& $probe --type3-context $slot.FullName)
    $probeExit = $LASTEXITCODE
    $contextMatch = if ($lines.Count -eq 2) {
        [regex]::Match($lines[1],
            '^TYPE3_CONTEXT context0_script_id=(\d+) context0_return_index=(-?\d+) context0_code_index=(-?\d+)$')
    }
    if ($probeExit -ne 0 -or -not $contextMatch.Success -or
        [int]$contextMatch.Groups[1].Value -ne 0 -or
        [int]$contextMatch.Groups[2].Value -ne 8) {
        throw "Native saved context-zero contract failed: $($slot.Name)"
    }
    $index = [int]$contextMatch.Groups[3].Value
    if ($index -lt 8 -or $index -gt 16) {
        throw "Native SYSTEM4 resume index outside post-INIT range: $($slot.Name) index=$index"
    }
    [void]$resumeIndices.Add($index)
}
$mapped = @(& python $resumeInspector $system4Path $ledgerPath 8 9 10 11 12 13 14 15 16)
if ($LASTEXITCODE -ne 0 -or $mapped.Count -ne 11 -or
    ((@($resumeIndices) | Sort-Object) -join ',') -ne '8,12,13,14,15' -or
    ($mapped | Where-Object { $_ -match '^RESUME index=\d+ word=0x[0-9A-F]+ byte=0x([0-9A-F]+) ' -and
        [Convert]::ToInt32($Matches[1], 16) -le 0xA3C }).Count -ne 0 -or
    -not ($mapped -contains 'RESUME index=8 word=0x4E9 byte=0x13E0 opcode=0x3 label=call-script args=t3:0x4F6') -or
    -not ($mapped -contains 'RESUME index=12 word=0x6CB byte=0x1B68 opcode=0x3 label=call-script args=t0:0x449F') -or
    -not ($mapped -contains 'RESUME index=13 word=0x6DF byte=0x1BB8 opcode=0x3 label=call-script args=t0:0x4546') -or
    -not ($mapped -contains 'RESUME index=14 word=0x6F3 byte=0x1C08 opcode=0x3 label=call-script args=t0:0x4547') -or
    -not ($mapped -contains 'RESUME index=15 word=0x707 byte=0x1C58 opcode=0x3 label=call-script args=t0:0x4548') -or
    -not ($mapped -contains 'INIT_CALL byte=0x92C script_id=0x4542') -or
    -not ($mapped -contains 'INIT_CALL byte=0xA3C script_id=0x4544')) {
    throw 'SYSTEM4 resume targets must follow INIT2 and INIT calls.'
}

"PASS slots=$($slots.Count) context0=SYSTEM4 return_index=8 resume_indices=$((@($resumeIndices) | Sort-Object) -join ',') type3_load=clear_runtime_then_copy_saved callback_direct_init2=absent callback_handler_script_load=absent callback_exit=resume_saved_context replay_cell_initializer=SPINIT"
