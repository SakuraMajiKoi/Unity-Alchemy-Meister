param()

$ErrorActionPreference = 'Stop'
$workspace = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..\..')).Path
$probe = Join-Path $workspace 'Tools\Probes\NativeSaveProbe\bin\Release\net8.0\NativeSaveProbe.exe'
$writer = Get-Content -LiteralPath (Join-Path $workspace 'Tools\Artifacts\EushullyRoom\native-save-writer-40d1e0.txt') -Raw
$loader = Get-Content -LiteralPath (Join-Path $workspace 'Tools\Artifacts\EushullyRoom\native-save-loader-40faa0.txt') -Raw
$reader = Get-Content -LiteralPath (Join-Path $workspace 'Tools\Artifacts\EushullyRoom\native-int-read-4198d0.txt') -Raw
$keyInit = Get-Content -LiteralPath (Join-Path $workspace 'Tools\Artifacts\EushullyRoom\native-key-init-413e50.txt') -Raw
$resolver = Get-Content -LiteralPath (Join-Path $workspace 'Tools\Artifacts\EushullyRoom\native-script-id-resolve-44eab0.txt') -Raw

if ($writer -notmatch '(?s)if \(0 < \*\(int \*\)\(param_1 \+ 0xa515c\)\).*?uVar4 = \*\(uint \*\)\(\*\(int \*\)\(param_1 \+ 0x57f20\) \+ iVar10 \* 4\);.*?uVar4 = \(uVar4 << 0xb \| uVar4 >> 0x15\) \^ \(uint\)local_48;.*?local_3c = \(int \*\)\(uVar4 >> 0x19 \| uVar4 << 7\);.*?\*puVar5 = local_3c' -or
    $loader -notmatch '(?s)0040ff1b  ROR EAX,0x7.*?0040ff1e  XOR EAX.*?0040ff24  ROL EAX,0x15.*?0040ff39  MOV dword ptr \[EDX \+ ECX\*0x4\],EAX' -or
    $reader -notmatch '(?s)case 3:.*?\+ \*_DAT_005c8c30 \* 4\);.*?\(uVar2 << 0xb \| uVar2 >> 0x15\) \^ \*\(uint \*\)\(param_1 \+ 0x593ac\);.*?return uVar2 >> 0x19 \| uVar2 << 7;' -or
    $keyInit -notmatch 'param_1\[0x164eb\] = local_18;' -or
    $resolver -notmatch 'if \(\(param_3 & 0xff000000\) == 0\)' -or
    $resolver -notmatch 'local_110 = \(int\)param_3 >> 0x18;' -or
    $resolver -notmatch 'uVar2 = param_3 & 0xffffff;') {
    throw 'Native saved-word or namespaced script-ID contract changed.'
}

$roots = @(Get-ChildItem -LiteralPath (Join-Path $workspace 'Original Save Games') -Directory)
if ($roots.Count -ne 1) { throw 'Expected one immutable native fixture set.' }
$slots = @(Get-ChildItem -LiteralPath (Join-Path $roots[0].FullName 'SAVE') -File |
    Where-Object { $_.Name -match '^SAVE\d{2,3}\.DAT$' })
if ($slots.Count -ne 152) { throw "Expected 152 slots; found $($slots.Count)." }

$dynamicCount = 0
$plainCount = 0
$namespace1Count = 0
$namespace3Count = 0
$distinctTargets = [System.Collections.Generic.HashSet[uint]]::new()
foreach ($slot in $slots) {
    $lines = @(& $probe --system4-target $slot.FullName)
    if ($LASTEXITCODE -ne 0 -or $lines.Count -ne 2 -or
        $lines[1] -notmatch '^SYSTEM4_TARGET code_index=(\d+) index=0x4F6 value=0x([0-9A-F]+)$') {
        throw "SYSTEM4 target parse failed: $($slot.Name)"
    }
    $codeIndex = [int]$Matches[1]
    $value = [Convert]::ToUInt32($Matches[2], 16)
    if ($slot.Name -eq 'SAVE00.DAT' -and ($codeIndex -ne 8 -or $value -ne 0x6d)) {
        throw 'SAVE00 target changed.'
    }
    if ($slot.Name -eq 'SAVE39.DAT' -and ($codeIndex -ne 8 -or $value -ne 0x302d)) {
        throw 'SAVE39 target changed.'
    }
    if ($codeIndex -ne 8) { continue }
    $dynamicCount++
    if ($value -eq 0) { throw "Dynamic script target is zero: $($slot.Name)" }
    [void]$distinctTargets.Add($value)
    switch ($value -shr 24) {
        0 { $plainCount++ }
        1 { $namespace1Count++ }
        3 { $namespace3Count++ }
        default { throw "Unknown dynamic target namespace in $($slot.Name)" }
    }
}

"PASS slots=$($slots.Count) dynamic=$dynamicCount distinct=$($distinctTargets.Count) plain=$plainCount namespace1=$namespace1Count namespace3=$namespace3Count save_words=decoded key=runtime_only"
