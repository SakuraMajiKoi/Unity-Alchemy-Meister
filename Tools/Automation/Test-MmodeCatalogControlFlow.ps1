param(
    [string]$GameData = "Ported Game\Original Game"
)

$ErrorActionPreference = "Stop"
$workspace = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot "..\..")).Path
$gameRoot = (Resolve-Path -LiteralPath (Join-Path $workspace $GameData)).Path
$artifactRoot = Join-Path $workspace "Tools\Artifacts\CollectionSafety"
New-Item -ItemType Directory -Force -Path $artifactRoot | Out-Null
$temporaryScript = Join-Path $artifactRoot "MMODE.controlflow.tmp.bin"
$vfsProbe = Join-Path $workspace "Tools\Probes\VfsEntryProbe\bin\Release\net8.0\VfsEntryProbe.exe"
$scriptProbe = Join-Path $workspace "Tools\Probes\Sys4ScriptProbe\bin\Release\net8.0\Sys4ScriptProbe.exe"

function Require-StructuralPattern {
    param([string]$Text, [string]$Pattern, [string]$Contract)
    if ($Text -notmatch $Pattern) {
        throw "MMODE structural contract missing: $Contract"
    }
}

try {
    & $vfsProbe $gameRoot "0x4536" $temporaryScript | Out-Null
    $hash = (Get-FileHash -Algorithm SHA256 -LiteralPath $temporaryScript).Hash
    if ($hash -ne "ED374F2AB541CB3D7166F1C64EB71B59CC4FAF57B69E5202A63C7C62B863B7FA") {
        throw "Unexpected MMODE.BIN SHA-256: $hash"
    }

    $structural = (& $scriptProbe --structural $temporaryScript 0x3C 0x2500) -join "`n"
    Require-StructuralPattern $structural '0x00003C\s+0x055\s+mov\s+t3:0x136EEC, t0:0x1' 'first availability resource'
    Require-StructuralPattern $structural '0x000050\s+0x055\s+mov\s+t3:0x136F1E, t0:0x2' 'first paired track ID'
    Require-StructuralPattern $structural '0x000690\s+0x05C\s+lt\s+t9:0x182, t9:0x0, t0:0x28' 'forty-entry source scan'
    Require-StructuralPattern $structural '0x00071C\s+0x19D\s+op_19D\s+t9:0x5, t12:0x0' 'availability-resource existence predicate'
    Require-StructuralPattern $structural '0x000904\s+0x061\s+index-int-pointer\s+t12:0x0, t3:0x136F53, t3:0x136F52' 'compact selectable destination'
    Require-StructuralPattern $structural '0x000920\s+0x061\s+index-int-pointer\s+t12:0x1, t3:0x136F1E, t9:0x0' 'paired track source'
    Require-StructuralPattern $structural '0x001B28\s+0x061\s+index-int-pointer\s+t12:0x1, t3:0x136F53, t9:0x144' 'selected compact track lookup'
    Require-StructuralPattern $structural '0x001BD0\s+0x0BF\s+play-bgm\s+t12:0x0' 'Confirm playback request'
    Require-StructuralPattern $structural '0x0015EC\s+0x054\s+mod\s+t9:0x182, t9:0x144, t0:0xD' 'Up row boundary'
    Require-StructuralPattern $structural '0x001650\s+0x051\s+sub\s+t9:0x144, t9:0x144, t0:0x1' 'Up one row'
    Require-StructuralPattern $structural '0x001700\s+0x054\s+mod\s+t9:0x182, t9:0x144, t0:0xD' 'Down row boundary'
    Require-StructuralPattern $structural '0x0017B8\s+0x050\s+add\s+t9:0x144, t9:0x144, t0:0x1' 'Down one row'
    Require-StructuralPattern $structural '0x001868\s+0x05C\s+lt\s+t9:0x182, t9:0x144, t0:0xD' 'Previous-page lower bound'
    Require-StructuralPattern $structural '0x0018B0\s+0x051\s+sub\s+t9:0x144, t9:0x144, t0:0xD' 'Previous page by thirteen'
    Require-StructuralPattern $structural '0x001960\s+0x051\s+sub\s+t9:0x182, t9:0x137, t0:0xD' 'Next-page upper bound'
    Require-StructuralPattern $structural '0x0019B4\s+0x050\s+add\s+t9:0x144, t9:0x144, t0:0xD' 'Next page by thirteen'
    Require-StructuralPattern $structural '0x002248\s+0x1F7\s+invalidate-layers\s+t0:0x834, t0:0x1' 'playing-marker replacement'
    Require-StructuralPattern $structural '0x00233C\s+0x1FB\s+draw-texture-layer\s+t0:0x834, t0:0x3E, t0:0x0, t0:0x30D, t0:0x133, t0:0x28, t9:0x184, t9:0x187' 'playing-marker authored layer'
    Require-StructuralPattern $structural '0x001A7C\s+0x0B4\s+play-sound-effect\s+t0:0x3444, t0:0x1' 'Confirm SFX'
    Require-StructuralPattern $structural '0x001B7C\s+0x0B4\s+play-sound-effect\s+t0:0x3446, t0:0x1' 'invalid-selection SFX'
    Require-StructuralPattern $structural '0x0024C8\s+0x025\s+transition-between-images\s+t0:0x1, t0:0x2, t0:0xA' 'authored return transition'
    Require-StructuralPattern $structural '0x0024FC\s+0x002\s+exit' 'return to ROOM'

    "PASS MMODE catalog/control flow sha256=$hash"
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
