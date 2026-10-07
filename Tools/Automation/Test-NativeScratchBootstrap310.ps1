param([Parameter(Mandatory=$true)][string]$ArtifactDirectory,[switch]$VerifyExisting)
$ErrorActionPreference='Stop'
if(-not $VerifyExisting){& Tools/Automation/Test-NativeDeviceParameters309.ps1 -ArtifactDirectory $ArtifactDirectory}
foreach($repeat in 0..1){foreach($level in 0..2){
 $report=Get-Content -Raw -LiteralPath (Join-Path $ArtifactDirectory "repeat-$repeat/prepared-native-scratch-bootstrap310-level$level-tests.json")|ConvertFrom-Json
 if($report.status -ne 'PASS' -or $report.checks -ne 9437210 -or $report.pixels -ne 2359296 -or $report.comparisons -ne 4 -or $report.warmFrames -ne 128 -or $report.allocationBytes -ne 0 -or $report.activeUploadDelta -ne 0 -or $report.activeGridDelta -ne 0 -or $report.frameMaxMs -gt 16.67){throw 'Incomplete shared native scratch/window bootstrap proof'}
}}
'PASS:shared canonical scratch36/37/window38 bootstrap all shader levels, created metadata/undefined-versus-cleared pixels/flags, full-size publication; source-font-clock/save/factory/video/gameplay remain gates.'
