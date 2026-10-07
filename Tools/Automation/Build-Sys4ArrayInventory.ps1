param(
    [Parameter(Mandatory = $true)] [string] $OpcodeCatalog,
    [Parameter(Mandatory = $true)] [string[]] $Scripts,
    [Parameter(Mandatory = $true)] [string] $Output
)

$ErrorActionPreference = 'Stop'
$definitions = @{}
Get-Content -LiteralPath $OpcodeCatalog | ForEach-Object {
    if ($_ -match 'opcode:\s*0x([0-9A-Fa-f]+).*argument_count:\s*0x([0-9A-Fa-f]+)') {
        $definitions[[Convert]::ToUInt32($matches[1], 16)] = [Convert]::ToInt32($matches[2], 16)
    }
}
if ($definitions.Count -eq 0) { throw 'No opcode definitions parsed.' }

$rows = [Collections.Generic.List[object]]::new()
foreach ($script in $Scripts) {
    $path = (Resolve-Path -LiteralPath $script).Path
    [byte[]] $bytes = [IO.File]::ReadAllBytes($path)
    $table0 = 0x3C + 4 * [BitConverter]::ToUInt32($bytes, 0x28)
    $table1 = 0x3C + 4 * [BitConverter]::ToUInt32($bytes, 0x30)
    $table2 = 0x3C + 4 * [BitConverter]::ToUInt32($bytes, 0x38)
    $instructionEnd = @($table0, $table1, $table2) |
        Measure-Object -Minimum | Select-Object -ExpandProperty Minimum
    $position = 0x3C
    while ($position -lt $instructionEnd) {
        $instructionOffset = $position
        $opcode = [BitConverter]::ToUInt32($bytes, $position)
        $position += 4
        if (-not $definitions.ContainsKey($opcode)) {
            throw ('Unknown opcode 0x{0:X} at 0x{1:X}' -f $opcode, $instructionOffset)
        }
        $arguments = @()
        for ($index = 0; $index -lt $definitions[$opcode]; $index++) {
            $type = [BitConverter]::ToUInt32($bytes, $position)
            $raw = [BitConverter]::ToUInt32($bytes, $position + 4)
            $arguments += ,@($type, $raw)
            $position += 8
            if ($type -eq 2) {
                $stringOffset = 0x3C + 4 * $raw
                $instructionEnd = [Math]::Min($instructionEnd, $stringOffset)
            }
        }
        if ($opcode -ne 0x64) { continue }

        $wordOffset = $arguments[1][1]
        $arrayOffset = 0x3C + 4 * $wordOffset
        $instructionEnd = [Math]::Min($instructionEnd, $arrayOffset)
        $length = [BitConverter]::ToUInt32($bytes, $arrayOffset)
        $byteLength = 4 * $length
        if ($arrayOffset + 4 + $byteLength -gt $bytes.Length) {
            throw ('Array outside file at 0x{0:X}' -f $arrayOffset)
        }
        [byte[]] $valueBytes = if ($byteLength -eq 0) {
            @()
        } else {
            $bytes[($arrayOffset + 4)..($arrayOffset + 3 + $byteLength)]
        }
        $values = for ($index = 0; $index -lt $length; $index++) {
            [BitConverter]::ToInt32($bytes, $arrayOffset + 4 + 4 * $index)
        }
        $hash = [Security.Cryptography.SHA256]::HashData($valueBytes)
        $rows.Add([pscustomobject]@{
            Script = [IO.Path]::GetFileName($path)
            InstructionOffset = '0x{0:X}' -f $instructionOffset
            DestinationType = '0x{0:X}' -f $arguments[0][0]
            DestinationIndex = '0x{0:X}' -f $arguments[0][1]
            ArrayWordOffset = '0x{0:X}' -f $wordOffset
            ArrayByteOffset = '0x{0:X}' -f $arrayOffset
            Length = $length
            SignedMinimum = if ($values.Count -eq 0) { 0 } else { ($values | Measure-Object -Minimum).Minimum }
            SignedMaximum = if ($values.Count -eq 0) { 0 } else { ($values | Measure-Object -Maximum).Maximum }
            ValuesSha256 = [Convert]::ToHexString($hash)
            FirstValues = ($values | Select-Object -First 12 | ForEach-Object { $_ }) -join ';'
        })
    }
}

$outputPath = [IO.Path]::GetFullPath($Output)
[IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($outputPath)) | Out-Null
$rows | Export-Csv -LiteralPath $outputPath -NoTypeInformation
"SYS4 array inventory: rows=$($rows.Count) output=$outputPath"
