param([string]$SaveDirectory)

$ErrorActionPreference = 'Stop'
$workspace = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..\..')).Path
$probe = Join-Path $workspace 'Tools\Probes\NativeSaveProbe\bin\Release\net8.0\NativeSaveProbe.exe'
if (-not (Test-Path -LiteralPath $probe)) { throw 'Build NativeSaveProbe Release first.' }

# FUN_00409D50 reads the 300-byte SYS4INI header at engine +0xA506C.
# Writer count fields +0xA515C and runtime allocation fields +0xA5180
# therefore occupy header offsets 0xF0 and 0x114 respectively.
$iniPath = Join-Path $workspace 'Ported Game\Original Game\SYS4INI.BIN'
$ini = [System.IO.File]::ReadAllBytes($iniPath)
if ($ini.Length -lt 300 -or -not [System.BitConverter]::IsLittleEndian -or
    [System.Text.Encoding]::ASCII.GetString($ini, 0, 4) -ne 'S4IC') {
    throw 'Effective SYS4INI header contract failed.'
}
$savedCounts = @(0..5 | ForEach-Object { [System.BitConverter]::ToUInt32($ini, 0xF0 + $_ * 4) })
$runtimeCounts = @(0..5 | ForEach-Object { [System.BitConverter]::ToUInt32($ini, 0x114 + $_ * 4) })
if (($savedCounts -join ',') -ne '1037327,1,802,1,1,1' -or
    ($runtimeCounts -join ',') -ne '4014849,2,55284,2,2,2') {
    throw 'Effective SYS4INI saved/runtime count vectors differ from pinned fixture.'
}

if (-not $SaveDirectory) {
    $roots = @(Get-ChildItem -LiteralPath (Join-Path $workspace 'Original Save Games') -Directory)
    if ($roots.Count -ne 1) { throw 'Pass -SaveDirectory to select one native fixture set.' }
    $SaveDirectory = Join-Path $roots[0].FullName 'SAVE'
}
$save = (Resolve-Path -LiteralPath $SaveDirectory).Path
$slots = @(Get-ChildItem -LiteralPath $save -File |
    Where-Object { $_.Name -match '^SAVE\d{2,3}\.DAT$' } |
    Sort-Object Name)
if ($slots.Count -ne 152) { throw "Expected 152 immutable slot files; found $($slots.Count)." }

$trailing = [System.Collections.Generic.List[int]]::new()
$stringWords = [System.Collections.Generic.List[int]]::new()
$recordCounts = [System.Collections.Generic.List[int]]::new()
# FUN_004198D0/FUN_004166B0 use type-3 operands as direct bank-0 word indices.
# F35A3 + 432E is the proven first Replay scene-seen flag index.
$sceneSeenBase = 0xF35A3
$firstReplaySeen = $sceneSeenBase + 0x432E
$activeSceneIndex = 0xFEC10
$firstReplayCell = 0x136364
foreach ($slot in $slots) {
    $bankLines = @(& $probe --type3-banks $slot.FullName)
    $probeExit = $LASTEXITCODE
    $line = if ($bankLines.Count -ge 1) { $bankLines[0] } else { '' }
    $slotMatch = [regex]::Match($line,
        '^PASS type=3 subtype=20 encoded_words=\d+ trailing_bytes=(\d+) .* encoded_crc=PASS payload_crc=PASS schema=TYPE3 object_count=(\d+) prefix_bytes=(\d+) bounds=PASS$')
    if ($probeExit -ne 0 -or -not $slotMatch.Success) {
        throw "Native slot transport/prefix contract failed: $($slot.Name)"
    }
    $trailing.Add([int]$slotMatch.Groups[1].Value)
    $objectCount = [int]$slotMatch.Groups[2].Value
    $prefixBytes = [int]$slotMatch.Groups[3].Value
    if ($prefixBytes -ne $objectCount * 0x414 + 0x5718) {
        throw "Native type-3 prefix arithmetic failed: $($slot.Name)"
    }
    $bankMatch = if ($bankLines.Count -eq 2) {
        [regex]::Match($bankLines[1],
            '^TYPE3_BANKS counts=1037327,1,802,1,1,1 offsets=(\d+),(\d+),(\d+),(\d+),(\d+),(\d+) string_words=(\d+) record_offset=(\d+) record_width_words=740 record_count=(\d+) writer_payload_bytes=(\d+) payload_bytes=\10 writer_exact=PASS$')
    }
    if ($probeExit -ne 0 -or -not $bankMatch.Success) {
        throw "Native type-3 bank/writer contract failed: $($slot.Name)"
    }
    $bankOffsets = @([int64]$bankMatch.Groups[1].Value, [int64]$bankMatch.Groups[2].Value,
        [int64]$bankMatch.Groups[3].Value, [int64]$bankMatch.Groups[4].Value,
        [int64]$bankMatch.Groups[5].Value, [int64]$bankMatch.Groups[6].Value)
    $words = [int64]$bankMatch.Groups[7].Value
    $recordOffset = [int64]$bankMatch.Groups[8].Value
    $recordCount = [int]$bankMatch.Groups[9].Value
    if ($bankOffsets[0] -ne $prefixBytes + 24 -or
        $bankOffsets[1] -ne $bankOffsets[0] + 1037327 * 4 -or
        $bankOffsets[2] -ne $bankOffsets[1] + 4 + 4 -or
        $bankOffsets[3] -ne $bankOffsets[2] + $words * 4 -or
        $bankOffsets[4] -ne $bankOffsets[3] + 4 -or
        $bankOffsets[5] -ne $bankOffsets[4] + 4 -or
        $recordOffset -ne $bankOffsets[5] + 4) {
        throw "Native type-3 bank offset arithmetic failed: $($slot.Name)"
    }
    if ($firstReplaySeen -ge $savedCounts[0] -or
        $activeSceneIndex -lt $savedCounts[0] -or
        $firstReplayCell -lt $savedCounts[0] -or
        $activeSceneIndex -ge $runtimeCounts[0] -or
        $firstReplayCell -ge $runtimeCounts[0]) {
        throw "Native type-3 script-index coverage failed: $($slot.Name)"
    }
    if ($slot.Name -eq 'SAVE00.DAT' -and
        ($bankOffsets[0] + $sceneSeenBase * 4 -ne 4010448 -or
         $bankOffsets[0] + $firstReplaySeen * 4 -ne 4079240)) {
        throw 'SAVE00.DAT script-index offset mismatch.'
    }
    if ($slot.Name -eq 'SAVE39.DAT' -and
        ($bankOffsets[0] + $sceneSeenBase * 4 -ne 4011492 -or
         $bankOffsets[0] + $firstReplaySeen * 4 -ne 4080284)) {
        throw 'SAVE39.DAT script-index offset mismatch.'
    }
    $stringWords.Add([int]$words)
    $recordCounts.Add($recordCount)
}

foreach ($name in @('SAVE.DAT', 'SAVE.BAK')) {
    $path = Join-Path $save $name
    $line = (& $probe $path) -join ''
    if ($LASTEXITCODE -ne 0 -or $line -notmatch
        '^PASS type=3 subtype=20 encoded_words=\d+ trailing_bytes=0 .* encoded_crc=PASS payload_crc=PASS schema=TYPE3 object_count=18407 prefix_bytes=19239204 bounds=FAIL$') {
        throw "Shared save must retain its documented schema mismatch: $name"
    }
}

$minimum = ($trailing | Measure-Object -Minimum).Minimum
$maximum = ($trailing | Measure-Object -Maximum).Maximum
$stringMinimum = ($stringWords | Measure-Object -Minimum).Minimum
$stringMaximum = ($stringWords | Measure-Object -Maximum).Maximum
$recordMinimum = ($recordCounts | Measure-Object -Minimum).Minimum
$recordMaximum = ($recordCounts | Measure-Object -Maximum).Maximum
"PASS native slots=$($slots.Count) crc=PASS type3_bounds=PASS writer_exact=PASS save_counts=$($savedCounts -join ',') runtime_counts=$($runtimeCounts -join ',') script_direct_index=PASS saved_subset=PASS string_words=$stringMinimum..$stringMaximum record_count=$recordMinimum..$recordMaximum trailer_bytes=$minimum..$maximum shared_type3_bounds=FAIL"
