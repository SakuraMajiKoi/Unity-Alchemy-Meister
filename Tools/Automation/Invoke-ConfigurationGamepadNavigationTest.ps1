param(
    [string] $Player = (Join-Path $PSScriptRoot '..\..\Ported Game\Build\KamidoriPort.exe'),
    [string] $GameData = (Join-Path $PSScriptRoot '..\..\Ported Game\Original Game'),
    [string] $Artifacts = (Join-Path $PSScriptRoot '..\..\Ported Game\TestArtifacts\configuration-gamepad-background')
)

$ErrorActionPreference = 'Stop'

# Safe replacement. Unity owns input simulation and framebuffer capture through
# --title-test. Physical-controller behavior remains a required manual check.
$runner = Join-Path $PSScriptRoot 'Run-TitleTest.ps1'
$output = & $runner -Player $Player -GameData $GameData -Artifacts $Artifacts -TimeoutSeconds 120
$pass = $output | Where-Object { $_ -eq 'PASS' } | Select-Object -First 1
if ($pass -ne 'PASS') { throw 'Background title/configuration test did not report PASS.' }
$gamepadSnapshot = Join-Path $Artifacts 'configuration-gamepad-controls.png'
if (-not (Test-Path -LiteralPath $gamepadSnapshot)) {
    throw "CONFIG5 game framebuffer was not produced: $gamepadSnapshot"
}
$hash = (Get-FileHash -Algorithm SHA256 -LiteralPath $gamepadSnapshot).Hash
$acceptedCleanHash = 'F5FDFA9287A179D02112448FA0DD942D445740C59914BA7B69D285EF430F45F0'
if ($hash -ne $acceptedCleanHash) {
    throw "CONFIG5 game framebuffer changed: $hash (accepted $acceptedCleanHash). Inspect this new hash once."
}
$crossPageSnapshot = Join-Path $Artifacts 'configuration-gamepad-cross-page.png'
if (-not (Test-Path -LiteralPath $crossPageSnapshot)) {
    throw "CONFIG5 cross-page framebuffer was not produced: $crossPageSnapshot"
}
$crossPageHash = (Get-FileHash -Algorithm SHA256 -LiteralPath $crossPageSnapshot).Hash
$acceptedCrossPageHash = '9E6FB9F8DD7860D6C54B54D8FBE77BD44F786C2E7D85A686B6C6D9B2125956C6'
if ($crossPageHash -ne $acceptedCrossPageHash) {
    throw "CONFIG5 cross-page framebuffer changed: $crossPageHash (accepted $acceptedCrossPageHash). Inspect this new hash once."
}
'PASS: background in-player test; no desktop input or capture'
"configuration_gamepad_sha256=$hash"
'configuration_gamepad_matches_accepted=True'
"configuration_gamepad_cross_page_sha256=$crossPageHash"
'configuration_gamepad_cross_page_matches_accepted=True'
