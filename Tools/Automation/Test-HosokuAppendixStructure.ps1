param(
    [string]$GameData = "Ported Game\Original Game"
)

$ErrorActionPreference = "Stop"
$workspace = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot "..\..")).Path
$gameRoot = (Resolve-Path -LiteralPath (Join-Path $workspace $GameData)).Path
$artifactRoot = Join-Path $workspace "Tools\Artifacts\CollectionSafety"
New-Item -ItemType Directory -Force -Path $artifactRoot | Out-Null
$temporaryScript = Join-Path $artifactRoot "HOSOKU.structure.tmp.bin"
$temporaryChoiceScript = Join-Path $artifactRoot "BUNKI.structure.tmp.bin"
$vfsProbe = Join-Path $workspace "Tools\Probes\VfsEntryProbe\bin\Release\net8.0\VfsEntryProbe.exe"
$scriptProbe = Join-Path $workspace "Tools\Probes\Sys4ScriptProbe\bin\Release\net8.0\Sys4ScriptProbe.exe"

function Require-Line {
    param([string[]]$Lines, [string]$Pattern, [string]$Contract)
    if (-not ($Lines | Where-Object { $_ -match $Pattern } | Select-Object -First 1)) {
        throw "HOSOKU structural contract missing: $Contract"
    }
}

try {
    $resolved = & $vfsProbe $gameRoot "0x4537" $temporaryScript
    Require-Line $resolved '^logical_id=HOSOKU\.BIN$' 'ROOM Appendix ordinal'
    $hash = (Get-FileHash -Algorithm SHA256 -LiteralPath $temporaryScript).Hash
    if ($hash -ne "7A02EA3FCD1C54346FAD23ABCB985979F091757576CDA37EEC7F5173A686459B") {
        throw "Unexpected HOSOKU.BIN SHA-256: $hash"
    }

    # Structural mode emits opcode labels and opaque numeric operands only.
    $lines = @(& $scriptProbe --structural $temporaryScript)
    if ($LASTEXITCODE -ne 0 -or $lines.Count -ne 1276) {
        throw "HOSOKU instruction parse differs: exit=$LASTEXITCODE count=$($lines.Count)"
    }
    Require-Line $lines '^0x00003C\s+0x1F4\s+begin-atomic-update' 'entry boundary'
    Require-Line $lines '^0x0013E4\s+0x0A0\s+jcc\s+t3:0xFD41D' 'Replay-mode branch before choice setup'
    Require-Line $lines '^0x001534\s+0x003\s+call-script\s+t0:0x35' 'first choice call'
    Require-Line $lines '^0x001540\s+0x05A\s+eq\s+t9:0x0, t3:0x136F86, t0:0x0' 'first choice Cancel result'
    Require-Line $lines '^0x001578\s+0x002\s+exit' 'first choice Cancel return'
    Require-Line $lines '^0x001F8C\s+0x003\s+call-script\s+t0:0x35' 'second choice call'
    Require-Line $lines '^0x0027EC\s+0x05A\s+eq\s+t9:0x0, t3:0x136F86, t0:0x1' 'first choice result'
    Require-Line $lines '^0x002808\s+0x0A0\s+jcc\s+t9:0x0, t0:0xB3A, t0:0xFFFFFFFF' 'result one branch'
    Require-Line $lines '^0x002824\s+0x05A\s+eq\s+t9:0x0, t3:0x136F86, t0:0x2' 'second choice result'
    Require-Line $lines '^0x002840\s+0x0A0\s+jcc\s+t9:0x0, t0:0xC37, t0:0xFFFFFFFF' 'result two branch'
    Require-Line $lines '^0x00310C\s+0x08C\s+jmp\s+t0:0x61F' 'result one choice-loop return'
    Require-Line $lines '^0x003784\s+0x08C\s+jmp\s+t0:0x61F' 'result two choice-loop return'
    Require-Line $lines '^0x00285C\s+0x1F4\s+begin-atomic-update' 'nested cancel cleanup'
    Require-Line $lines '^0x002D20\s+0x002\s+exit' 'authored exit'

    $calls = @($lines | Where-Object { $_ -match '\s+0x003\s+call-script\s+' })
    $callIds = @($calls | ForEach-Object {
        if ($_ -match 't0:0x([0-9A-F]+)$') { [Convert]::ToInt32($matches[1], 16) }
    } | Sort-Object -Unique)
    if (($callIds -join ',') -ne '52,53,54,55') {
        throw "HOSOKU call-target IDs differ: $($callIds -join ',')"
    }
    $textCalls = @($lines | Where-Object { $_ -match '\s+0x06E\s+show-text\s+' })
    $inputWaits = @($lines | Where-Object { $_ -match '\s+0x072\s+wait-for-input\s+' })
    $draws = @($lines | Where-Object { $_ -match '\s+0x1FB\s+draw-texture-layer\s+' })
    $resourceChecks = @($lines | Where-Object { $_ -match '\s+0x19D\s+' })
    if ($textCalls.Count -ne 17 -or $inputWaits.Count -ne 11 -or
        $draws.Count -ne 22 -or $resourceChecks.Count -ne 0) {
        throw "HOSOKU media/control counts differ: text=$($textCalls.Count) waits=$($inputWaits.Count) draws=$($draws.Count) checks=$($resourceChecks.Count)"
    }
    $choiceResolved = & $vfsProbe $gameRoot "0x35" $temporaryChoiceScript
    Require-Line $choiceResolved '^logical_id=BUNKI\.BIN$' 'Appendix choice script ID'
    $choiceHash = (Get-FileHash -Algorithm SHA256 -LiteralPath $temporaryChoiceScript).Hash
    if ($choiceHash -ne "CF81CB0CEABD3E79DECDBAD3428A7B0E5855BED4E85A1739DF5F27E212A8537C") {
        throw "Unexpected BUNKI.BIN SHA-256: $choiceHash"
    }
    $choiceLines = @(& $scriptProbe --structural $temporaryChoiceScript)
    if ($LASTEXITCODE -ne 0 -or $choiceLines.Count -ne 685) {
        throw "BUNKI instruction parse differs: exit=$LASTEXITCODE count=$($choiceLines.Count)"
    }
    Require-Line $choiceLines '^0x00033C\s+0x051\s+sub\s+t3:0x136F86' 'choice result reset'
    Require-Line $choiceLines '^0x000C8C\s+0x0CD\s+dispatch-timer-callback' 'choice input manager'
    Require-Line $choiceLines '^0x001428\s+0x0FB\s+register-input-callback\s+t0:0x0' 'Up callback'
    Require-Line $choiceLines '^0x00143C\s+0x0FB\s+register-input-callback\s+t0:0x1' 'Right callback'
    Require-Line $choiceLines '^0x001450\s+0x0FB\s+register-input-callback\s+t0:0x2' 'Down callback'
    Require-Line $choiceLines '^0x001464\s+0x0FB\s+register-input-callback\s+t0:0x3' 'Left callback'
    Require-Line $choiceLines '^0x001478\s+0x0FB\s+register-input-callback\s+t0:0x4' 'Confirm callback'
    Require-Line $choiceLines '^0x0015F4\s+0x0FB\s+register-input-callback\s+t0:0xA' 'mouse callback'
    Require-Line $choiceLines '^0x0016E8\s+0x051\s+sub\s+t9:0x9, t9:0x9, t0:0x1' 'Up selection clamp'
    Require-Line $choiceLines '^0x001804\s+0x050\s+add\s+t9:0x9, t9:0x9, t0:0x1' 'Down selection clamp'
    Require-Line $choiceLines '^0x0019F0\s+0x061\s+index-int-pointer\s+t12:0x1, t3:0x136F87, t9:0x9' 'Confirm result lookup'
    Require-Line $choiceLines '^0x001A0C\s+0x055\s+mov\s+t3:0x136F86, t12:0x1' 'Confirm result write'
    Require-Line $choiceLines '^0x001A90\s+0x055\s+mov\s+t3:0x136F86, t12:0x0' 'Cancel result write'
    "PASS HOSOKU/BUNKI structural entry/navigation/exit hosoku_sha256=$hash bunki_sha256=$choiceHash instructions=$($lines.Count)/$($choiceLines.Count) text=$($textCalls.Count) waits=$($inputWaits.Count) draws=$($draws.Count) resource_checks=$($resourceChecks.Count)"
}
finally {
    foreach ($temp in @($temporaryScript, $temporaryChoiceScript)) {
        if (-not (Test-Path -LiteralPath $temp)) { continue }
        $resolvedTemp = (Resolve-Path -LiteralPath $temp).Path
        if (-not $resolvedTemp.StartsWith($workspace, [System.StringComparison]::OrdinalIgnoreCase)) {
            throw "Refusing to remove temporary file outside workspace: $resolvedTemp"
        }
        Remove-Item -LiteralPath $resolvedTemp -Force
    }
}
