param([Parameter(Mandatory=$true)][string]$ArtifactDirectory,[switch]$VerifyExisting)
$ErrorActionPreference='Stop'
if(-not $VerifyExisting){& Tools/Automation/Test-PreparedType0QueueHost.ps1 -ArtifactDirectory $ArtifactDirectory -FrameQueue}
foreach($repeat in 0..1){
 $r=Get-Content -Raw -LiteralPath (Join-Path $ArtifactDirectory "repeat-$repeat/native-fresh-partial-copy314-tests.json")|ConvertFrom-Json
 if($r.status -ne 'PASS' -or $r.cases -ne 16 -or $r.checks -ne 14195 -or $r.pixels -ne 3536 -or $r.activeUploadDelta -ne 0 -or $r.activeGridDelta -ne 0){throw 'Incomplete native fresh partial-copy proof'}
}
'PASS:actual1F8/207 partial writes preserve unspecified untouched bytes, one publication, no active preparation; full-content read remains gated until full initialization.'
