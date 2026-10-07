param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
& Tools/Automation/Test-NativeCreatedRenderTargets302.ps1 -ArtifactDirectory $ArtifactDirectory
foreach($repeat in 0..1){
 $report=Get-Content -Raw -LiteralPath (Join-Path $ArtifactDirectory "managed-$repeat/prepared-created-target-owner303-tests.json")|ConvertFrom-Json
 if($report.status -ne 'PASS' -or $report.profiles -ne 3 -or $report.cycles -ne 6 -or $report.checks -ne 393280 -or $report.pixels -ne 98304 -or $report.activeUploadDelta -ne 0 -or $report.activeGridDelta -ne 0){throw 'Incomplete canonical created target epoch proof'}
}
'PASS:actual1F8/1FA canonical target/source epochs, retained device target and strict current selection; direct target methods only.'
