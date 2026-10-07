param([Parameter(Mandatory=$true)][string]$ArtifactDirectory,[switch]$VerifyExisting)
$ErrorActionPreference='Stop'
if(-not $VerifyExisting){& Tools/Automation/Test-NativeBackbuffer307.ps1 -ArtifactDirectory $ArtifactDirectory}
foreach($repeat in 0..1){
 $report=Get-Content -Raw -LiteralPath (Join-Path $ArtifactDirectory "repeat-$repeat/prepared-window-publication308-tests.json")|ConvertFrom-Json
 if($report.status -ne 'PASS' -or $report.checks -ne 16400 -or $report.pixels -ne 4096 -or $report.comparisons -ne 4 -or $report.warmFrames -ne 128 -or $report.allocationBytes -ne 0 -or $report.activeUploadDelta -ne 0 -or $report.activeGridDelta -ne 0 -or $report.frameMaxMs -gt 16.67){throw 'Incomplete native window publication proof'}
}
'PASS: recovered window38 publication/copy blend/matrix/crop;128 complete warm frames zero allocation/upload/grid. Synthetic geometry; startup/save/factory/video/gameplay remain gates.'
