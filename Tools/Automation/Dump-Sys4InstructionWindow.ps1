param(
    [Parameter(Mandatory = $true)] [string] $OpcodeCatalog,
    [Parameter(Mandatory = $true)] [string] $Script,
    [Parameter(Mandatory = $true)] [uint32] $StartOffset,
    [Parameter(Mandatory = $true)] [uint32] $EndOffset
)

$ErrorActionPreference = 'Stop'
$definitions = @{}
Get-Content -LiteralPath $OpcodeCatalog | ForEach-Object {
    if ($_ -match 'opcode:\s*0x([0-9A-Fa-f]+),\s*label:\s*"([^"]+)",\s*argument_count:\s*0x([0-9A-Fa-f]+)') {
        $definitions[[Convert]::ToUInt32($matches[1], 16)] = [PSCustomObject]@{
            Label = $matches[2]
            ArgumentCount = [Convert]::ToInt32($matches[3], 16)
        }
    }
}
if ($definitions.Count -eq 0) { throw 'No opcode definitions parsed.' }

[byte[]]$bytes = [IO.File]::ReadAllBytes((Resolve-Path -LiteralPath $Script).Path)
$tableOffsets = @(0x28, 0x30, 0x38) | ForEach-Object { 0x3C + 4 * [BitConverter]::ToUInt32($bytes, $_) }
$instructionEnd = ($tableOffsets | Measure-Object -Minimum).Minimum
$position = 0x3C
while ($position -lt $instructionEnd) {
    $offset = $position
    $opcode = [BitConverter]::ToUInt32($bytes, $position)
    $position += 4
    if (-not $definitions.ContainsKey($opcode)) { throw ('Unknown opcode 0x{0:X} at 0x{1:X}' -f $opcode, $offset) }
    $definition = $definitions[$opcode]
    $arguments = @()
    for ($index = 0; $index -lt $definition.ArgumentCount; $index++) {
        $type = [BitConverter]::ToUInt32($bytes, $position)
        $raw = [BitConverter]::ToUInt32($bytes, $position + 4)
        $signed = [BitConverter]::ToInt32($bytes, $position + 4)
        $position += 8
        $arguments += ('t{0:X}:0x{1:X8}({2})' -f $type, $raw, $signed)
        if ($type -eq 2 -or ($opcode -eq 0x64 -and $index -eq 1)) {
            $dataOffset = 0x3C + 4 * $raw
            if ($dataOffset -lt $instructionEnd) { $instructionEnd = $dataOffset }
        }
    }
    if ($offset -ge $StartOffset -and $offset -lt $EndOffset) {
        '{0:X4}  op={1:X3}  {2,-32} {3}' -f $offset, $opcode, $definition.Label, ($arguments -join ' ')
    }
}
