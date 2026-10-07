param([Parameter(Mandatory=$true)][string]$ArtifactDirectory,[switch]$VerifyExisting)
$ErrorActionPreference='Stop'
if(-not $VerifyExisting){& Tools/Automation/Test-NativeCanonicalQueue305.ps1 -ArtifactDirectory $ArtifactDirectory}
foreach($repeat in 0..1){
 $report=Get-Content -Raw -LiteralPath (Join-Path $ArtifactDirectory "repeat-$repeat/prepared-native-target-bootstrap306-tests.json")|ConvertFrom-Json
 if($report.status -ne 'PASS' -or $report.checks -ne 87762 -or $report.pixels -ne 21888 -or $report.profiles -ne 9){throw 'Incomplete native target bootstrap proof'}
 if($report.adapterFormat41C -le 0 -or $report.deviceType454 -le 0){throw 'Missing actual device profile facts'}
}
'PASS:native shader/scratch/window policy, actual owned device capability query and21888 clear pixels/process; native startup/window/backbuffer/save/factory/video remain gates.'
