param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
& Tools/Automation/Test-PreparedRecordRaster.ps1 -ArtifactDirectory $ArtifactDirectory
foreach($repeat in 0..1){
 $report=Get-Content -Raw -LiteralPath (Join-Path $ArtifactDirectory "managed-$repeat/prepared-created-render-target302-tests.json")|ConvertFrom-Json
 if($report.status -ne 'PASS' -or $report.cases -ne 9 -or $report.checks -ne 23003221 -or $report.pixels -ne 5750784 -or $report.warmFrames -ne 4096 -or $report.allocationBytes -ne 0 -or $report.activeUploadDelta -ne 0 -or $report.frameMaxMs -gt 16.67){throw 'Incomplete created native target/source/depth proof'}
}
'PASS:nine explicit32-bit source/target profiles,5750784 pixels and4096 warm publications per process; physical primitive only.'
