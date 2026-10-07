param([Parameter(Mandatory=$true)][string]$ArtifactDirectory,[switch]$VerifyExisting)
$ErrorActionPreference='Stop'
if(-not $VerifyExisting){& Tools/Automation/Test-NativeCreatedTargetOwners303.ps1 -ArtifactDirectory $ArtifactDirectory}
foreach($repeat in 0..1){
 $directory=Join-Path $ArtifactDirectory "managed-$repeat"
 $sprite=Get-Content -Raw -LiteralPath (Join-Path $directory 'prepared-selected-target-sprite304-tests.json')|ConvertFrom-Json
 $vm=Get-Content -Raw -LiteralPath (Join-Path $directory 'prepared-selected-target-vm304-tests.json')|ConvertFrom-Json
 if($sprite.status -ne 'PASS' -or $sprite.targets -ne 3 -or $sprite.checks -ne 2555967 -or $sprite.pixels -ne 638976 -or $sprite.warmFrames -ne 4096 -or $sprite.allocationBytes -ne 0 -or $sprite.activeUploadDelta -ne 0 -or $sprite.frameMaxMs -gt 16.67){throw 'Incomplete selected-target sprite proof'}
 if($vm.status -ne 'PASS' -or $vm.targets -ne 3 -or $vm.frames -ne 6 -or $vm.checks -ne 3194919 -or $vm.pixels -ne 1277952 -or $vm.activeUploadDelta -ne 0 -or $vm.activeGridDelta -ne 0){throw 'Incomplete actual VM selected-target proof'}
 $owner=Get-Content -Raw -LiteralPath (Join-Path $directory 'prepared-created-target-owner303-tests.json')|ConvertFrom-Json
 if($owner.status -ne 'PASS' -or $owner.checks -ne 393280){throw 'Missing preceding canonical target epoch regression'}
}
'PASS:actual20D/20E/full20C selected-target source pixels, captured viewport/projection and atomic clock; production queue/window/backbuffer/save/factory/video remain gates.'
