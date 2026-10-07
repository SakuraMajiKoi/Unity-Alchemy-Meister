param([Parameter(Mandatory=$true)][string]$ArtifactDirectory,[switch]$VerifyExisting)
$ErrorActionPreference='Stop'
if(-not $VerifyExisting){& Tools/Automation/Test-NativeWindowPublication308.ps1 -ArtifactDirectory $ArtifactDirectory}
foreach($repeat in 0..1){
 $report=Get-Content -Raw -LiteralPath (Join-Path $ArtifactDirectory "repeat-$repeat/prepared-native-device-parameters309-tests.json")|ConvertFrom-Json
 if($report.status -ne 'PASS' -or $report.checks -ne 9437473 -or $report.pixels -ne 2359296 -or $report.numericProfiles -ne 90 -or $report.physicalProfiles -ne 2 -or $report.width -ne 1024 -or $report.height -ne 576){throw 'Incomplete native device parameter proof'}
 $full=Get-Content -Raw -LiteralPath (Join-Path $ArtifactDirectory "repeat-$repeat/prepared-window-publication309-fullsize-tests.json")|ConvertFrom-Json
 if($full.status -ne 'PASS' -or $full.checks -ne 9437200 -or $full.pixels -ne 2359296 -or $full.comparisons -ne 4 -or $full.warmFrames -ne 128 -or $full.allocationBytes -ne 0 -or $full.activeUploadDelta -ne 0 -or $full.activeGridDelta -ne 0 -or $full.frameMaxMs -gt 16.67){throw 'Incomplete full-size native window publication proof'}
}
'PASS:native parameter policy90 profiles/owned contexts2, automatic D16/COPY and2359296 publication pixels/process,128 complete warm frames zero allocation/upload/grid; live bootstrap/save/factory/video/gameplay remain gates.'
