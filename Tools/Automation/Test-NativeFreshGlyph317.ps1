param([Parameter(Mandatory=$true)][string]$ArtifactDirectory,[switch]$VerifyExisting)
$ErrorActionPreference='Stop'
if(-not $VerifyExisting){& Tools/Automation/Test-PreparedType0QueueHost.ps1 -ArtifactDirectory $ArtifactDirectory -FrameQueue}
foreach($repeat in 0..1){
 $r=Get-Content -Raw -LiteralPath (Join-Path $ArtifactDirectory "repeat-$repeat/native-fresh-glyph317-tests.json")|ConvertFrom-Json
 if($r.status -ne 'PASS' -or $r.cases -ne 48 -or $r.formats -ne 3 -or $r.checks -ne 42722 -or $r.pixels -ne 10608 -or $r.activeUploadDelta -ne 0 -or $r.activeGridDelta -ne 0){throw 'Incomplete native fresh glyph proof'}
}
'PASS:actual1F8/B610 mono/gray4/gray8 glyph writes preserve unspecified allocation bytes; no fabricated initialization or full-content declaration.'
