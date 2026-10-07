param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
& Tools/Automation/Test-NativeRecordPrefix299.ps1 -ArtifactDirectory $ArtifactDirectory
foreach($repeat in 0..1){
    $report=Get-Content -Raw -LiteralPath (Join-Path $ArtifactDirectory "repeat-$repeat/native-presentation-commands301-tests.json")|ConvertFrom-Json
    if($report.status -ne 'PASS' -or $report.checks -ne 37){throw 'Incomplete native presentation command proof'}
    $guard=Get-Content -Raw -LiteralPath (Join-Path $ArtifactDirectory "repeat-$repeat/native-configured-view-vm-tests.json")|ConvertFrom-Json
    if($guard.status -ne 'PASS'){throw 'Native owner/clear guard regression failed'}
}
'PASS:37 native command checks per fresh process plus coupled view/raw/prefix regressions; synthetic host only.'
