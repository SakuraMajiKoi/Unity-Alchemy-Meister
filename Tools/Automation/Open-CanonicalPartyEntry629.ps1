#629 fixes628 omitted direct report pin; runtime remains exact628H.
#628 accepts verified explicit20C plus successful native publication/readback, not an automatic-gate draw.
# GUI display is the purpose of this manual check; the earlier failed batch GUI assertion remains preserved.
# Player launch is manual-only; VerifyOnly performs read-only evidence admission.
param([ValidateRange(1,900)][int]$PreviewSeconds=60,[switch]$VerifyOnly)
$ErrorActionPreference='Stop'
$taskRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$verified=Join-Path $taskRoot 'Tools/Artifacts/Frontend576/CodexParty628PlayerH'
$manifest=Get-Content -LiteralPath (Join-Path $taskRoot 'Tools/Artifacts/CombatC3Animated/CodexParty629Manifest.json') -Raw -Encoding UTF8|ConvertFrom-Json
if(-not $manifest.initialEntryPreviewReady){throw 'Reviewed Party entry preview is not ready; implementation and required manual entry gate remain open'}
foreach($leaf in @('identity.json','native-party-entry623/canonical-frontend576.json','native-party-entry623/party-entry623-image.json','native-party-entry623/party-frame628-review.json')){
    $proof=Join-Path $verified $leaf
    $relative=[IO.Path]::GetRelativePath($taskRoot,$proof).Replace('\','/')
    $pins=@($manifest.evidence|Where-Object {$_.path -ceq $relative})
    if($pins.Count -ne 1 -or (Get-FileHash -LiteralPath $proof).Hash -ine $pins[0].sha256){throw 'Exact published run proof changed or absent'}
}
$identity=Get-Content -LiteralPath (Join-Path $verified 'identity.json') -Raw -Encoding UTF8|ConvertFrom-Json
$report=Get-Content -LiteralPath (Join-Path $verified 'native-party-entry623/canonical-frontend576.json') -Raw -Encoding UTF8|ConvertFrom-Json
if($identity.violations.Count -or -not $report.partyPresentationComplete -or $report.partyExplicitFrames -lt 1 -or $report.gpuBytes -ne 2359296 -or -not $report.partyEntryComplete -or -not $report.nativeFunctional -or -not $report.nativeRetired -or -not $report.soundRetired -or $report.legacyOwners){throw 'A verified complete Party entry and retirement are required; this is not a functional Party release'}
if($report.status -ne 'PASS' -and (-not $report.failure.StartsWith('Raw native player Update exceeded unchanged33ms hard gate:') -or $report.rawMaxUpdateMilliseconds -lt 33)){throw 'Unresolved functional failure; refuse manual preview'}
$build=Join-Path $verified 'Build/KamidoriPort.exe'
$assembly=Join-Path $verified 'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll'
if((Get-FileHash -LiteralPath $build).Hash -ne $identity.player.executableSha256 -or (Get-FileHash -LiteralPath $assembly).Hash -ne $identity.player.assemblySha256){throw 'Verified player identity changed'}
if($VerifyOnly){Write-Host 'Verified initial Party preview admission only; GUI/manual, interactions and performance gates remain open.';return}
$output=Join-Path $taskRoot ('Tools/Artifacts/Frontend576/Party629Manual-'+[Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $output|Out-Null
Write-Host 'Required initial Party visual entry check only. Startup is automated and may take several minutes. GUI display confirmation remains a manual boundary.'
Write-Host 'When the Party screen appears, compare its roster, item tabs/inventory and right-hand statistics with the original. Input is deliberately frozen. Let the preview finish after one minute for retirement evidence.'
Write-Host 'This does not accept Party interactions, native parity, timing, saving or loading.'
$info=[Diagnostics.ProcessStartInfo]::new($build);$info.UseShellExecute=$false
foreach($argument in @('-screen-fullscreen','0','-logFile',(Join-Path $output 'Player.log'),'--canonical-frontend576-probe','--canonical-frontend576-artifacts',$output,'--canonical-frontend576-mode','native-party-entry623','--canonical-party623-preview-seconds',[string]$PreviewSeconds)){$info.ArgumentList.Add($argument)}
# Visible only because the user explicitly invokes this manual launcher. No
# focus/raise/pointer/input/window manipulation or desktop capture.
$owned=[Diagnostics.Process]::Start($info);$timedOut=$false
# Independent20min diagnostic startup/route ceiling plus requested preview;
# deliberately shorter than the internal45min route guard, never native timing.
if(-not $owned.WaitForExit(1200000+$PreviewSeconds*1000)){$timedOut=$true;$owned.Kill();$owned.WaitForExit()}
[ordered]@{scope='Manual frozen Party entry preview only; no menu input or save/load; raw timing gate remains open';pid=$owned.Id;exit=$owned.ExitCode;timedOut=$timedOut;ready=(Test-Path -LiteralPath (Join-Path $output 'party-preview623-ready.json'));reportPresent=(Test-Path -LiteralPath (Join-Path $output 'canonical-frontend576.json'));player=$identity.player;userConfirmation='Not recorded; user must report visual result';earlyClose='A user window close may omit final probe report; do not infer successful retirement from missing report'}|ConvertTo-Json -Depth 5|Set-Content -LiteralPath (Join-Path $output 'manual-launch.json') -Encoding UTF8
Write-Host "Evidence: $output"
