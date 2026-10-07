param([Parameter(Mandatory=$true)][string]$ArtifactDirectory,[switch]$VerifyExisting)
$ErrorActionPreference='Stop'
if(-not $VerifyExisting){& Tools/Automation/Test-NativeScratchBootstrap310.ps1 -ArtifactDirectory $ArtifactDirectory}
foreach($repeat in 0..1){
 $report=Get-Content -Raw -LiteralPath (Join-Path $ArtifactDirectory "repeat-$repeat/native-readonly-loaded-copy311-tests.json")|ConvertFrom-Json
 if($report.status -ne 'PASS' -or $report.checks -ne 891 -or $report.pixels -ne 221 -or $report.renderedComparisons -ne 1 -or $report.warmFrames -ne 128 -or $report.allocationBytes -ne 0 -or $report.activeUploadDelta -ne 0 -or $report.activeGridDelta -ne 0 -or $report.frameMaxMs -gt 16.67){throw 'Incomplete immutable loaded input/native207 proof'}
}
'PASS:actual1F9 cached ordinary source to actual207 private destination, RGB/alpha/full-frame/source-epoch immutability,128 zero-allocation/upload/grid warm frames; bootstrap/save/factory/video/gameplay remain gates.'
