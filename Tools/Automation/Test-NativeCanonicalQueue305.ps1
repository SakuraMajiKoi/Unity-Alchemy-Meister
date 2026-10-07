param([Parameter(Mandatory=$true)][string]$ArtifactDirectory,[switch]$VerifyExisting)
$ErrorActionPreference='Stop'
if(-not $VerifyExisting){& Tools/Automation/Test-PreparedType0QueueHost.ps1 -ArtifactDirectory $ArtifactDirectory -FrameQueue}
$identity=Get-Content -Raw -LiteralPath (Join-Path $ArtifactDirectory 'identity.json')|ConvertFrom-Json
if($identity.status -ne 'PASS'){throw 'Missing complete queue regression identity'}
foreach($repeat in 0..1){
 $report=Get-Content -Raw -LiteralPath (Join-Path $ArtifactDirectory "repeat-$repeat/prepared-canonical-queue305-tests.json")|ConvertFrom-Json
 if($report.status -ne 'PASS' -or $report.frames -ne 18 -or $report.checks -ne 590017 -or $report.pixels -ne 147456 -or $report.warmFrames -ne 128 -or $report.allocationBytes -ne 0 -or $report.activeUploadDelta -ne 0 -or $report.activeGridDelta -ne 0 -or $report.frameMaxMs -gt 16.67){throw 'Incomplete canonical raw queue/frame proof'}
}
'PASS:canonical raw queue/full range, shared target selector, three shader levels/six clocks,147456 pixels and128 zero-allocation warm frames/process; live bootstrap/window/backbuffer/save/factory/video remain gates.'
