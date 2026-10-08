param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $output.StartsWith($taskRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Matrix evidence outside workspace'}
if(Test-Path -LiteralPath $output){throw 'Fresh matrix evidence required'}
New-Item -ItemType Directory $output|Out-Null
$protected=@('Original Translated Game/age.exe','Ported Game/Saves/QUICKSAVE.KPS','Ported Game/Saves/QUICKSAVE.KPS.bak','Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')
$before=@($protected|ForEach-Object{(Get-FileHash -LiteralPath $_).Hash})
function Invoke-Owned([string]$Exe,[string[]]$Arguments,[string]$Stem,[int]$Deadline){
    $info=[Diagnostics.ProcessStartInfo]::new($Exe);$info.UseShellExecute=$false;$info.CreateNoWindow=$true
    $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
    if($Exe -eq 'cmd.exe'){$info.Arguments='/d /s /c "'+$Arguments[0]+'"'}else{foreach($arg in $Arguments){$info.ArgumentList.Add($arg)}}
    $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
    if(-not $process.WaitForExit($Deadline)){$process.Kill($true);throw "Owned matrix timeout: $Stem"}
    [IO.File]::WriteAllText((Join-Path $output "$Stem.stdout.log"),$stdout.Result);[IO.File]::WriteAllText((Join-Path $output "$Stem.stderr.log"),$stderr.Result)
    if($process.ExitCode -ne 0){throw "Owned matrix failed: $Stem"}
}
$status='FAIL'
try{
    $fixture=Join-Path $taskRoot 'Tools/Artifacts/CombatC3Animated/NativeWindowGeometry218Verified/x86'
    Invoke-Owned 'dotnet' @('build','Tools/Probes/CombatBoundaryProbe','--no-restore','-v','quiet') 'managed-build' 180000
    foreach($repeat in 0..1){
        $destination=Join-Path $output "managed-$repeat"
        Invoke-Owned 'dotnet' @('run','--no-build','--project','Tools/Probes/CombatBoundaryProbe','--',$taskRoot,$destination,'--prepared-record-raster',(Join-Path $taskRoot 'Tools/Artifacts/CombatC3Animated/PreparedSpriteConnection234Physical/x64')) "managed-$repeat" 180000
        $fontText=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-font-session-text-tests.json')|ConvertFrom-Json
        if($fontText.status -ne 'PASS' -or $fontText.draws -ne 1088 -or $fontText.pixels -ne 4456448 -or $fontText.renderedComparisons -ne 1088 -or $fontText.allocationBytes -ne 0 -or $fontText.activeGdiCalls -ne 0 -or $fontText.activeUploadDelta -ne 0 -or $fontText.activeGridDelta -ne 0 -or $fontText.frameMaxMs -gt 16.67){throw 'Incomplete same native font/text/frame owner proof'}
        $fontSession=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-font-session-tests.json')|ConvertFrom-Json
        if($fontSession.status -ne 'PASS' -or $fontSession.sequences -ne 32 -or $fontSession.operations -ne 512 -or $fontSession.states -ne 544 -or $fontSession.bytes -ne 193668 -or $fontSession.allocationBytes -ne 0 -or $fontSession.activeGdiCalls -ne 0 -or $fontSession.maxMs -gt 16.67){throw 'Incomplete native prepared font callback proof'}
        $directText=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-direct-text-tests.json')|ConvertFrom-Json
        if($directText.status -ne 'PASS' -or $directText.cases -ne 2048 -or $directText.pixels -ne 8388608 -or $directText.renderedComparisons -ne 2048 -or $directText.allocationBytes -ne 0 -or $directText.frameMaxMs -gt 16.67 -or $directText.activeGdiCalls -ne 0 -or $directText.activeUploadDelta -ne 0 -or $directText.activeGridDelta -ne 0){throw 'Incomplete native shared direct text/GPU proof'}
        $plain=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-plain-text-tests.json')|ConvertFrom-Json
        if($plain.status -ne 'PASS' -or $plain.cases -ne 48 -or $plain.pixels -ne 196608 -or $plain.renderedComparisons -ne 48 -or $plain.allocationBytes -ne 0 -or $plain.frameP95Ms -gt 16.67 -or $plain.activeGdiCalls -ne 0){throw 'Incomplete actualVM plain text/font/GPU proof'}
        $blank=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-blank-extent-tests.json')|ConvertFrom-Json
        if($blank.status -ne 'PASS' -or $blank.cases -ne 48 -or $blank.pixels -ne 196608 -or $blank.renderedComparisons -ne 48 -or $blank.allocationBytes -ne 0 -or $blank.frameP95Ms -gt 16.67 -or $blank.activeGdiCalls -ne 0){throw 'Incomplete native configured blank-extent proof'}
        foreach($shadowName in @('native-text-shadow-default-tests','native-text-shadow-configured-tests')){
            $shadow=Get-Content -Raw -LiteralPath (Join-Path $destination "$shadowName.json")|ConvertFrom-Json
            if($shadow.status -ne 'PASS' -or $shadow.cases -ne 384 -or $shadow.effect -ne 1 -or $shadow.pixels -ne 1572864 -or $shadow.renderedComparisons -ne 384 -or $shadow.allocationBytes -ne 0 -or $shadow.frameP95Ms -gt 16.67 -or $shadow.activeGdiCalls -ne 0 -or $shadow.activeUploadDelta -ne 0 -or $shadow.activeGridDelta -ne 0){throw 'Incomplete native displaced glyph effect proof'}
        }
        foreach($repeatName in @('native-text-repeat-default-tests','native-text-repeat-configured-tests')){
            $repeated=Get-Content -Raw -LiteralPath (Join-Path $destination "$repeatName.json")|ConvertFrom-Json
            if($repeated.status -ne 'PASS' -or $repeated.cases -ne 48 -or $repeated.effect -ne 2 -or $repeated.pixels -ne 196608 -or $repeated.renderedComparisons -ne 48 -or $repeated.allocationBytes -ne 0 -or $repeated.frameP95Ms -gt 16.67 -or $repeated.activeGdiCalls -ne 0 -or $repeated.activeUploadDelta -ne 0 -or $repeated.activeGridDelta -ne 0){throw 'Incomplete native repeated SAR glyph effect proof'}
        }
        foreach($angularName in @('native-text-ellipse-default-tests','native-text-ellipse-configured-tests')){
            $angular=Get-Content -Raw -LiteralPath (Join-Path $destination "$angularName.json")|ConvertFrom-Json
            if($angular.status -ne 'PASS' -or $angular.cases -ne 384 -or $angular.effect -ne 3 -or $angular.pixels -ne 1572864 -or $angular.renderedComparisons -ne 384 -or $angular.allocationBytes -ne 0 -or $angular.frameP95Ms -gt 16.67 -or $angular.activeGdiCalls -ne 0 -or $angular.activeUploadDelta -ne 0 -or $angular.activeGridDelta -ne 0){throw 'Incomplete native ordered angular glyph effect proof'}
        }
        $report=Get-Content -Raw -LiteralPath (Join-Path $destination 'prepared-record-raster-tests.json')|ConvertFrom-Json
        if($report.status -ne 'PASS' -or $report.pixelChecks -ne 196608 -or $report.allocationBytes -ne 0){throw 'Incomplete rotation arithmetic proof'}
        $cached=Get-Content -Raw -LiteralPath (Join-Path $destination 'prepared-cached-image-tests.json')|ConvertFrom-Json
        if($cached.status -ne 'PASS' -or $cached.samples -ne 128 -or $cached.cachedLoadP95Ms -gt 16.67 -or $cached.gridPreparationDelta -ne 0 -or $cached.uploadDelta -ne 0){throw 'Incomplete cached physical image loader proof'}
        $originalImage=Get-Content -Raw -LiteralPath (Join-Path $destination 'prepared-original-image-tests.json')|ConvertFrom-Json
        if($originalImage.status -ne 'PASS' -or $originalImage.sources -ne 2 -or $originalImage.originalPixels -ne 1275400){throw 'Incomplete original image physical preparation proof'}
        $textureGlyph=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-texture-glyph-tests.json')|ConvertFrom-Json
        if($textureGlyph.status -ne 'PASS' -or $textureGlyph.cases -ne 512 -or $textureGlyph.pixels -ne 98304 -or $textureGlyph.renderedComparisons -ne 512 -or $textureGlyph.allocationBytes -ne 0 -or $textureGlyph.activeUploadDelta -ne 0 -or $textureGlyph.activeGridDelta -ne 0 -or $textureGlyph.frameP95Ms -gt 16.67){throw 'Incomplete nativeB610/GPU glyph proof'}
        $created=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-created-source-tests.json')|ConvertFrom-Json
        if($created.status -ne 'PASS' -or $created.cycles -ne 4 -or $created.pixels -ne 884 -or $created.renderedComparisons -ne 4 -or $created.activeUploadDelta -ne 0 -or $created.activeGridDelta -ne 0 -or $created.frameP95Ms -gt 16.67){throw 'Incomplete native created source ownership proof'}
        $privateImage=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-private-image-tests.json')|ConvertFrom-Json
        if($privateImage.status -ne 'PASS' -or $privateImage.cycles -ne 8 -or $privateImage.pixels -ne 7072 -or $privateImage.renderedComparisons -ne 8 -or $privateImage.copyAllocationBytes -ne 0 -or $privateImage.activeUploadDelta -ne 0 -or $privateImage.activeGridDelta -ne 0 -or $privateImage.loadP95Ms -gt 16.67 -or $privateImage.copyP95Ms -gt 16.67 -or $privateImage.originalSources -ne 2 -or $privateImage.originalPixels -ne 1275400 -or $privateImage.originalFrameP95Ms -gt 16.67){throw 'Incomplete private native image ownership proof'}
        $fill=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-surface-fill-physical-tests.json')|ConvertFrom-Json
        $copy=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-surface-copy-physical-tests.json')|ConvertFrom-Json
        if($copy.status -ne 'PASS' -or $copy.cases -ne 512 -or $copy.aliasCases -ne 256 -or $copy.renderedComparisons -ne 512 -or $copy.samples -ne 4096 -or $copy.allocationBytes -ne 0 -or $copy.frameMaxMs -gt 16.67 -or $copy.activeUploadDelta -ne 0 -or $copy.activeGridDelta -ne 0){throw 'Incomplete physical native source copy proof'}
        $picture=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-movie-picture-physical-tests.json')|ConvertFrom-Json
        if($picture.status -ne 'PASS' -or $picture.cases -ne 128 -or $picture.sourcePixels -ne 765848 -or $picture.renderedComparisons -ne 128 -or $picture.samples -ne 4096 -or $picture.allocationBytes -ne 0 -or $picture.frameMaxMs -gt 16.67 -or $picture.activeUploadDelta -ne 0 -or $picture.activeGridDelta -ne 0){throw 'Incomplete native movie picture producer proof'}
        $callback=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-movie-callback-physical-tests.json')|ConvertFrom-Json
        if($callback.status -ne 'PASS' -or $callback.modes -ne 2 -or $callback.renderedComparisons -ne 10 -or $callback.sourcePixels -ne 924160 -or $callback.changingFrames -ne 6 -or $callback.samples -ne 8192 -or $callback.allocationBytes -ne 0 -or $callback.activeUploadDelta -ne 0 -or $callback.activeGridDelta -ne 0 -or $callback.frameMaxMs -gt 16.67){throw 'Incomplete real native callback canonical source/frame proof'}
        $movieState=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-movie-picture-state-tests.json')|ConvertFrom-Json
        if($movieState.status -ne 'PASS' -or $movieState.cases -ne 4096 -or $movieState.checks -lt 12296 -or $movieState.samples -ne 4096 -or $movieState.allocationBytes -ne 0 -or $movieState.maxMs -gt 16.67){throw 'Incomplete native renderer ready/interlock proof'}
        $movieLifecycle=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-movie-lifecycle-physical-tests.json')|ConvertFrom-Json
        if($movieLifecycle.status -ne 'PASS' -or $movieLifecycle.cases -ne 4 -or $movieLifecycle.presenceChecks -ne 17 -or $movieLifecycle.sourcePixels -ne 884 -or $movieLifecycle.renderedComparisons -ne 4 -or $movieLifecycle.samples -ne 4096 -or $movieLifecycle.allocationBytes -ne 0 -or $movieLifecycle.activeUploadDelta -ne 0 -or $movieLifecycle.activeGridDelta -ne 0 -or $movieLifecycle.frameMaxMs -gt 16.67){throw 'Incomplete canonical movie lifecycle/manager/frame proof'}
        $movieRuntime=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-movie-runtime-physical-tests.json')|ConvertFrom-Json
        if($movieRuntime.status -ne 'PASS' -or $movieRuntime.cases -ne 2 -or $movieRuntime.RunCount -ne 2 -or $movieRuntime.EofCount -ne 2 -or $movieRuntime.PublishedFrameCount -lt 4 -or $movieRuntime.renderedFrames -lt 4 -or $movieRuntime.activeUploadDelta -ne 0 -or $movieRuntime.activeGridDelta -ne 0 -or $movieRuntime.frameMaxMs -gt 16.67){throw 'Incomplete actual canonical native movie runtime proof'}
        $directMovie=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-movie-direct358-physical-tests.json')|ConvertFrom-Json
        if($directMovie.status -ne 'PASS' -or $directMovie.cases -ne 2 -or $directMovie.RunCount -ne 2 -or $directMovie.EofCount -ne 2 -or $directMovie.PublishedFrameCount -lt 4 -or $directMovie.renderedFrames -lt 4 -or $directMovie.activeUploadDelta -ne 0 -or $directMovie.activeGridDelta -ne 0 -or $directMovie.frameMaxMs -gt 16.67){throw 'Incomplete direct native Run/backend/callback/EOF proof'}
        $modalMovie=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-movie-modal359-physical-tests.json')|ConvertFrom-Json
        if($modalMovie.status -ne 'PASS' -or $modalMovie.cases -ne 2 -or $modalMovie.RunCount -ne 2 -or $modalMovie.EofCount -ne 2 -or $modalMovie.modalCancellationCases -ne 2 -or $modalMovie.PublishedFrameCount -lt 2 -or $modalMovie.renderedFrames -lt 2 -or $modalMovie.activeUploadDelta -ne 0 -or $modalMovie.activeGridDelta -ne 0 -or $modalMovie.frameMaxMs -gt 16.67){throw 'Incomplete native modal cancellation/backend/EOF proof'}
        $modalState=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-modal-movie-pass359-tests.json')|ConvertFrom-Json
        if($modalState.status -ne 'PASS' -or $modalState.checks -ne 41){throw 'Incomplete native modal input/bank state proof'}
        $modalClock=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-modal-clock360-tests.json')|ConvertFrom-Json
        $soundQuery=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-sound-playing363-tests.json')|ConvertFrom-Json
        if($soundQuery.status -ne 'PASS' -or $soundQuery.checks -ne 1218){throw 'Incomplete native Sound shared-owner/query/replay proof'}
        $forcedBgm=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-bgm-forced364-tests.json')|ConvertFrom-Json
        if($forcedBgm.status -ne 'PASS' -or $forcedBgm.checks -ne 79){throw 'Incomplete native B9 force/reuse/operand-order proof'}
        $pcmOwner=Get-Content -LiteralPath (Join-Path $destination 'native-pcm-owner365-tests.json') -Raw|ConvertFrom-Json
        if($pcmOwner.status -ne 'PASS' -or $pcmOwner.checks -ne 44){throw 'Incomplete native PCM owner/selection/order proof'}
        $musicIndex=Get-Content -LiteralPath (Join-Path $destination 'native-music-index366-tests.json') -Raw|ConvertFrom-Json
        if($musicIndex.status -ne 'PASS' -or $musicIndex.checks -ne 28){throw 'Incomplete native authored music vector proof'}
        if($modalClock.status -ne 'PASS' -or $modalClock.checks -ne 12){throw 'Incomplete typed native modal Sleep0/journal/replay proof'}
        $movieVm=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-movie-vm-physical-tests.json')|ConvertFrom-Json
        if($movieVm.status -ne 'PASS' -or $movieVm.checks -lt 92416 -or $movieVm.sourceDestructors -ne 1){throw 'Incomplete actual canonical movie/source VM owner proof'}
        $movieRecreate=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-movie-recreate-physical-tests.json')|ConvertFrom-Json
        if($movieRecreate.status -ne 'PASS' -or $movieRecreate.cases -ne 2 -or $movieRecreate.opaquePixels -ne 184832 -or $movieRecreate.LoadCount -ne 2 -or $movieRecreate.RunCount -ne 2 -or $movieRecreate.EofCount -ne 0){throw 'Incomplete actual native source recreate/movie replacement proof'}
        if($fill.status -ne 'PASS' -or $fill.cases -ne 8 -or $fill.sourcePixels -ne 1768 -or $fill.renderedComparisons -ne 8 -or $fill.activeUploadDelta -ne 0 -or $fill.activeGridDelta -ne 0 -or $fill.allocationBytes -ne 0 -or $fill.samples -ne 128 -or $fill.frameP95Ms -gt 16.67){throw 'Incomplete actual VM native fill proof'}
        $mutable=Get-Content -Raw -LiteralPath (Join-Path $destination 'prepared-mutable-source-tests.json')|ConvertFrom-Json
        if($mutable.status -ne 'PASS' -or $mutable.cases -ne 64 -or $mutable.pixels -ne 28288 -or $mutable.allocationBytes -ne 0 -or $mutable.sourcePreparationDelta -ne 0 -or $mutable.writeP95Ms -gt 16.67){throw 'Incomplete private mutable source proof'}
    }
    $status='PASS'
}finally{
    for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $before[$n]){throw 'Protected original/checkpoint/player changed'}}
    [ordered]@{status=$status;protectedPaths=$protected;protectedHashes=$before;sources=@('Ported Game/Assets/Scripts/Sys4PreparedNativePlainText.cs','Ported Game/Assets/Scripts/Sys4Vm.NativeText.cs','Ported Game/Assets/Scripts/Sys4NativeGlyphRaster.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeSurfaceCreation.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeSurfaceWriter.cs','Ported Game/Assets/Editor/PreparedMutableSourceTests.cs','Tools/Native/TargetRaster/sys4_target_raster.cpp','Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll','Ported Game/Assets/Scripts/Sys4NativeImageRgba.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeImagePreparation.cs','Ported Game/Assets/Editor/NativeImageRgbaTests.cs','Ported Game/Assets/Scripts/Sys4PreparedTargetRaster.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeSurfaceCreator.cs','Ported Game/Assets/Scripts/Sys4PreparedCachedImageLoader.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeSurfaceLoader.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeSurfaceCreator.cs','Ported Game/Assets/Scripts/Sys4NativeSurfaceGeometry.cs','Ported Game/Assets/Scripts/Sys4Vm.NativeSurfaces.cs','Ported Game/Assets/Scripts/Sys4NativeRecordRegistry.cs','Ported Game/Assets/Scripts/Sys4NativeRecordMatrices.cs','Ported Game/Assets/Scripts/Sys4NativeRangeRenderPass.cs','Ported Game/Assets/Scripts/Sys4PreparedRangeRenderHost.cs','Ported Game/Assets/Scripts/Sys4PreparedRecordRasterHost.cs','Ported Game/Assets/Scripts/Sys4PreparedSpriteRasterHost.cs','Ported Game/Assets/Editor/PreparedRecordRasterTests.cs'|ForEach-Object{[ordered]@{path=$_;sha256=(Get-FileHash -LiteralPath $_).Hash}});scope='Supplied copied physical record against independent234 GPU packet oracle; no native raw record/clock reconstruction, resource decode, production/native-video/FPS acceptance'}|ConvertTo-Json -Depth 5|Set-Content -LiteralPath (Join-Path $output 'identity.json')
}
'PASS: scoped copied physical record; protected files unchanged.'

