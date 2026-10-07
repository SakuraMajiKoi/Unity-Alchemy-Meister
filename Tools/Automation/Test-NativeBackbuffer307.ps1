param([Parameter(Mandatory=$true)][string]$ArtifactDirectory,[switch]$VerifyExisting)
$ErrorActionPreference='Stop'
if(-not $VerifyExisting){& Tools/Automation/Test-NativeTargetBootstrap306.ps1 -ArtifactDirectory $ArtifactDirectory}
foreach($repeat in 0..1){
 $report=Get-Content -Raw -LiteralPath (Join-Path $ArtifactDirectory "repeat-$repeat/prepared-native-backbuffer307-tests.json")|ConvertFrom-Json
 if($report.status -ne 'PASS' -or $report.checks -ne 10267 -or $report.pixels -ne 4096 -or $report.presents -ne 2){throw 'Incomplete actual native backbuffer/present proof'}
}
'PASS:actual native20D/20E/full20C backbuffer/clear/Present,4096 before-discard and window-clear pixels/process; window draw/reset/bootstrap/save/factory/video remain gates.'
