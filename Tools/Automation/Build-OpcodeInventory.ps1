param(
    [Parameter(Mandatory = $true)] [string] $OpcodeCatalog,
    [Parameter(Mandatory = $true)] [string[]] $Scripts,
    [Parameter(Mandatory = $true)] [string] $Output,
    [uint32[]] $ImplementedOpcodes = @()
)

$ErrorActionPreference = 'Stop'
$definitions = @{}
Get-Content -LiteralPath $OpcodeCatalog | ForEach-Object {
    if ($_ -match 'opcode:\s*0x([0-9A-Fa-f]+),\s*label:\s*"([^"]+)",\s*argument_count:\s*0x([0-9A-Fa-f]+)') {
        $opcode = [Convert]::ToUInt32($matches[1], 16)
        $definitions[$opcode] = [PSCustomObject]@{
            Label = $matches[2]
            ArgumentCount = [Convert]::ToInt32($matches[3], 16)
        }
    }
}
if ($definitions.Count -eq 0) { throw 'No opcode definitions parsed.' }

$implemented = [Collections.Generic.HashSet[uint32]]::new()
foreach ($opcode in $ImplementedOpcodes) { [void]$implemented.Add($opcode) }
$rows = [Collections.Generic.List[object]]::new()

foreach ($scriptPath in $Scripts) {
    $resolved = (Resolve-Path -LiteralPath $scriptPath).Path
    [byte[]]$bytes = [IO.File]::ReadAllBytes($resolved)
    if ($bytes.Length -lt 0x3C -or [Text.Encoding]::ASCII.GetString($bytes, 0, 4) -ne 'SYS4') {
        throw "Not SYS4: $resolved"
    }
    $table0 = 0x3C + 4 * [BitConverter]::ToUInt32($bytes, 0x28)
    $table1 = 0x3C + 4 * [BitConverter]::ToUInt32($bytes, 0x30)
    $table2 = 0x3C + 4 * [BitConverter]::ToUInt32($bytes, 0x38)
    $tableOffsets = @($table0, $table1, $table2)
    $instructionEnd = ($tableOffsets | Measure-Object -Minimum).Minimum
    $position = 0x3C
    $stats = @{}
    while ($position -lt $instructionEnd) {
        $offset = $position
        $opcode = [BitConverter]::ToUInt32($bytes, $position)
        $position += 4
        if (-not $definitions.ContainsKey($opcode)) {
            throw ('Unknown opcode 0x{0:X} at 0x{1:X} in {2}' -f $opcode, $offset, $resolved)
        }
        $definition = $definitions[$opcode]
        $types = [Collections.Generic.List[string]]::new()
        for ($argument = 0; $argument -lt $definition.ArgumentCount; $argument++) {
            $type = [BitConverter]::ToUInt32($bytes, $position)
            $raw = [BitConverter]::ToUInt32($bytes, $position + 4)
            $position += 8
            $types.Add(('0x{0:X}' -f $type))
            if ($type -eq 2) {
                $dataOffset = 0x3C + 4 * $raw
                if ($dataOffset -lt $instructionEnd) { $instructionEnd = $dataOffset }
            } elseif ($opcode -eq 0x64 -and $argument -eq 1) {
                $dataOffset = 0x3C + 4 * $raw
                if ($dataOffset -lt $instructionEnd) { $instructionEnd = $dataOffset }
            }
        }
        if (-not $stats.ContainsKey($opcode)) {
            $stats[$opcode] = [PSCustomObject]@{
                Count = 0
                Patterns = @{}
                Offsets = [Collections.Generic.List[string]]::new()
            }
        }
        $stat = $stats[$opcode]
        $stat.Count++
        $pattern = $types -join ','
        $stat.Patterns[$pattern] = 1 + ($stat.Patterns[$pattern] ?? 0)
        if ($stat.Offsets.Count -lt 8) { $stat.Offsets.Add(('0x{0:X}' -f $offset)) }
    }

    $hash = (Get-FileHash -Algorithm SHA256 -LiteralPath $resolved).Hash
    foreach ($opcode in ($stats.Keys | Sort-Object)) {
        $definition = $definitions[$opcode]
        $stat = $stats[$opcode]
        $patterns = $stat.Patterns.GetEnumerator() |
            Sort-Object Name |
            ForEach-Object { "$($_.Name)=$($_.Value)" }
        $rows.Add([PSCustomObject]@{
            Script = [IO.Path]::GetFileName($resolved)
            Sha256 = $hash
            Opcode = ('0x{0:X}' -f $opcode)
            Label = $definition.Label
            ArgumentCount = $definition.ArgumentCount
            Calls = $stat.Count
            Implemented = $implemented.Contains($opcode)
            ArgumentTypePatterns = $patterns -join ';'
            FirstOffsets = $stat.Offsets -join ';'
        })
    }
}

$outputPath = [IO.Path]::GetFullPath($Output)
[IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($outputPath)) | Out-Null
$rows | Sort-Object Script, @{ Expression = { [Convert]::ToUInt32($_.Opcode.Substring(2), 16) } } |
    Export-Csv -NoTypeInformation -Encoding UTF8 -LiteralPath $outputPath
Write-Output "opcode_inventory=$outputPath rows=$($rows.Count)"
