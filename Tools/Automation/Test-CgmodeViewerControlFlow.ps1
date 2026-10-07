param(
    [string]$GameData = "Ported Game\Original Game"
)

$ErrorActionPreference = "Stop"
$workspace = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot "..\..")).Path
$gameRoot = (Resolve-Path -LiteralPath (Join-Path $workspace $GameData)).Path
$artifactRoot = Join-Path $workspace "Tools\Artifacts\CollectionSafety"
New-Item -ItemType Directory -Force -Path $artifactRoot | Out-Null
$temporaryScript = Join-Path $artifactRoot "CGMODE.controlflow.tmp.bin"
$vfsProbe = Join-Path $workspace "Tools\Probes\VfsEntryProbe\bin\Release\net8.0\VfsEntryProbe.exe"
$scriptProbe = Join-Path $workspace "Tools\Probes\Sys4ScriptProbe\bin\Release\net8.0\Sys4ScriptProbe.exe"

function Require-StructuralPattern {
    param([string]$Text, [string]$Pattern, [string]$Contract)
    if ($Text -notmatch $Pattern) {
        throw "CGMODE structural contract missing: $Contract"
    }
}

try {
    & $vfsProbe $gameRoot "0x4534" $temporaryScript | Out-Null
    $hash = (Get-FileHash -Algorithm SHA256 -LiteralPath $temporaryScript).Hash
    if ($hash -ne "4D56361E16AAF16F9477C318F81DFF104C9728C2266FA445D1F4718FF45B9401") {
        throw "Unexpected CGMODE.BIN SHA-256: $hash"
    }

    $structural = (& $scriptProbe --structural $temporaryScript 0x3FD0 0x5C40) -join "`n"
    Require-StructuralPattern $structural '0x004834\s+0x05A\s+eq\s+t9:0x31065, t9:0x2, t0:0x4' 'viewer state 4 test'
    Require-StructuralPattern $structural '0x004850\s+0x0A0\s+jcc\s+t9:0x31065, t0:0xFFFFFFFF, t0:0x1211' 'Cancel branch to cleanup'
    Require-StructuralPattern $structural '0x00486C\s+0x055\s+mov\s+t9:0x266, t0:0x64' 'Confirm next-entry scan sentinel'
    Require-StructuralPattern $structural '0x004880\s+0x08C\s+jmp\s+t0:0x102B' 'Confirm next-entry scan restart'
    Require-StructuralPattern $structural '0x0048A4\s+0x1F7\s+invalidate-layers\s+t0:0x15F90, t0:0x1' 'full-display cleanup'

    Require-StructuralPattern $structural '0x005958\s+0x050\s+add\s+t9:0x286, t9:0x286, t0:0x4' 'Up pan by four'
    Require-StructuralPattern $structural '0x0059AC\s+0x055\s+mov\s+t9:0x286, t0:0x0' 'Up clamp at zero'
    Require-StructuralPattern $structural '0x0059D8\s+0x051\s+sub\s+t9:0x286, t9:0x286, t0:0x4' 'Down pan by four'
    Require-StructuralPattern $structural '0x0059F4\s+0x051\s+sub\s+t9:0x31065, t0:0x240, t9:0x265' 'Down bound from surface minus height'
    Require-StructuralPattern $structural '0x005A48\s+0x051\s+sub\s+t9:0x286, t0:0x240, t9:0x265' 'Down clamp assignment'

    Require-StructuralPattern $structural '0x005BC0\s+0x055\s+mov\s+t9:0x276, t0:0x1' 'Confirm debounce'
    Require-StructuralPattern $structural '0x005BD4\s+0x055\s+mov\s+t9:0x2, t0:0x3' 'Confirm next-entry state'
    Require-StructuralPattern $structural '0x005C0C\s+0x055\s+mov\s+t9:0x276, t0:0x1' 'Cancel debounce'
    Require-StructuralPattern $structural '0x005C20\s+0x055\s+mov\s+t9:0x2, t0:0x4' 'Cancel close state'

    "PASS CGMODE viewer control flow sha256=$hash"
}
finally {
    if (Test-Path -LiteralPath $temporaryScript) {
        $resolvedTemp = (Resolve-Path -LiteralPath $temporaryScript).Path
        if (-not $resolvedTemp.StartsWith($workspace, [System.StringComparison]::OrdinalIgnoreCase)) {
            throw "Refusing to remove temporary file outside workspace: $resolvedTemp"
        }
        Remove-Item -LiteralPath $resolvedTemp -Force
    }
}
