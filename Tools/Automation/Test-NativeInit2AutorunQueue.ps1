param()

$ErrorActionPreference = 'Stop'
$workspace = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..\..')).Path
$game = Join-Path $workspace 'Ported Game\Original Game'
$artifact = Join-Path $workspace 'Tools\Artifacts\EushullyRoom'
$probe = Join-Path $workspace 'Tools\Probes\VfsEntryProbe\bin\Release\net8.0\VfsEntryProbe.dll'
$handler = Get-Content -LiteralPath (Join-Path $workspace 'Tools\Artifacts\OpcodeBatch\native-init2-143\opcode-143.txt') -Raw
$init2 = Get-Content -LiteralPath (Join-Path $workspace 'Tools\Artifacts\OpcodeCensus\Corpus\Decompiled\INIT2.BIN.txt')

if (@($init2 | Where-Object { $_ -eq 'u00415FB0' }).Count -ne 1 -or
    $handler -notmatch '(?s)00417bbe  MOV dword ptr \[ESI \+ 0x73d60\],EDI.*?00417bd7  SHL EDX,0x18.*?00417bdd  CALL 0x0040f600.*?00417bf8  MOV dword ptr \[ESI \+ 0x73d60\],ECX.*?00417c2b  JMP 0x0040f4d0') {
    throw 'INIT2 mounted-autorun queue contract changed.'
}

$expectedCounts = @(19, 21, 23)
$expectedFirst = @('0x100020D', '0x20000F1', '0x300022B')
$expectedLast = @('0x1000228', '0x200010C', '0x3000246')
$sourcePaths = @()
foreach ($namespace in 1..3) {
    $mount = Join-Path $game "APPEND0$namespace.AAI"
    $stream = [IO.File]::OpenRead($mount)
    try {
        [void]$stream.Seek(0x108, [IO.SeekOrigin]::Begin)
        $bytes = [byte[]]::new(4)
        $stream.ReadExactly($bytes)
    } finally { $stream.Dispose() }
    if ([BitConverter]::ToUInt32($bytes, 0) -ne $namespace) {
        throw "Mounted archive namespace header changed: $namespace"
    }
    $entry = @(& dotnet $probe $game --aai-entry "${namespace}:0")
    if ($LASTEXITCODE -ne 0 -or $entry.Count -ne 1 -or
        $entry[0] -notmatch ('^namespace=' + $namespace + ' mount=APPEND0' + $namespace + '\.AAI local_index=0 entries=\d+ logical_id=\$' + $namespace + '\$AUTORUN\.BIN archive=APPEND0' + $namespace + '\.ALF offset=0 length=\d+$')) {
        throw "Mounted autorun local-zero entry changed: $namespace"
    }
    $sourcePaths += Join-Path $artifact "autorun-ns$namespace.decompiled.txt"
}

$summary = @(python (Join-Path $workspace 'Tools\Automation\Audit-MountedAutoruns.py') @sourcePaths | ConvertFrom-Json)
if ($LASTEXITCODE -ne 0 -or $summary.Count -ne 3) {
    throw 'Mounted autorun numeric audit failed.'
}
foreach ($index in 0..2) {
    $case = $summary[$index]
    if ($case.call_count -ne 28 -or $case.first_call -ne $expectedFirst[$index] -or
        $case.last_call -ne $expectedLast[$index] -or
        $case.direct_high_write_count -ne $expectedCounts[$index] -or
        $case.direct_replay_cell_refs.'0x1372D9' -ne 0 -or
        $case.direct_replay_cell_refs.'0xFEC10' -ne 0 -or
        $case.opcodes.exit -ne 1) {
        throw "Mounted autorun numeric control flow changed: $($index + 1)"
    }
}
$currentNs3Path = Join-Path $workspace 'Tools\Artifacts\OpcodeCensus\Corpus\Decompiled\$3$AUTORUN.bin.txt'
$currentNs3 = @(python (Join-Path $workspace 'Tools\Automation\Audit-MountedAutoruns.py') $currentNs3Path | ConvertFrom-Json)[0]
if ($LASTEXITCODE -ne 0 -or $currentNs3.call_count -ne 28 -or
    $currentNs3.first_call -ne $expectedFirst[2] -or
    $currentNs3.last_call -ne $expectedLast[2] -or
    $currentNs3.direct_high_write_count -ne $expectedCounts[2]) {
    throw 'Namespace-3 loose override numeric autorun contract changed.'
}
$manifest = @(Import-Csv -LiteralPath (Join-Path $workspace 'Tools\Artifacts\OpcodeCensus\Corpus\effective-sys4-scripts.csv'))
foreach ($namespace in 1..3) {
    $entry = @($manifest | Where-Object { $_.Script -ieq "`$$namespace`$AUTORUN.BIN" })
    $expectedKind = if ($namespace -eq 3) { 'RootLoose' } else { 'Archive' }
    if ($entry.Count -ne 1 -or $entry[0].SourceKind -ne $expectedKind) {
        throw "Mounted autorun missing from effective corpus: $namespace"
    }
}
$children = @(python (Join-Path $workspace 'Tools\Automation\Audit-MountedAutorunChildren.py') | ConvertFrom-Json)
$expectedChildWrites = @(3317, 1290, 10669)
if ($LASTEXITCODE -ne 0 -or $children.Count -ne 3) {
    throw 'Mounted autorun child numeric audit failed.'
}
foreach ($index in 0..2) {
    $case = $children[$index]
    if ($case.namespace -ne ($index + 1) -or $case.children -ne 28 -or
        $case.unique_children -ne 28 -or $case.nested_direct_calls -ne 0 -or
        $case.opcodes.exit -ne 28 -or
        $case.direct_high_write_sites -ne $expectedChildWrites[$index] -or
        $case.first_operand_kinds.'global-int' -ne $expectedChildWrites[$index] -or
        @($case.replay_cell_references.'0x1372D9').Count -ne 0 -or
        @($case.replay_cell_references.'0xFEC10').Count -ne 0) {
        throw "Mounted autorun child control flow changed: $($index + 1)"
    }
}
"PASS init2_mount_queue=three_namespaces autorun_children=84 high_child_integer_destinations=15276 child_replay_cells=unreferenced mounted_autoruns=in_effective_corpus"
