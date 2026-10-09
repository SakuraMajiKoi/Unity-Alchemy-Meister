param([Parameter(Mandatory=$true)][string]$ArtifactDirectory,[switch]$RangeQueue,[switch]$FrameQueue)
$ErrorActionPreference='Stop'
if($FrameQueue){$RangeQueue=$true}
$taskRoot=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $output.StartsWith($taskRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Snapshot evidence outside workspace'}
if(Test-Path -LiteralPath $output){throw 'Snapshot probe requires fresh evidence directory'}
New-Item -ItemType Directory -Path $output | Out-Null
$protected=@('Original Translated Game/age.exe','Ported Game/Saves/QUICKSAVE.KPS','Ported Game/Saves/QUICKSAVE.KPS.bak','Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')
$before=@($protected | ForEach-Object {(Get-FileHash -LiteralPath $_).Hash})
$editor='C:/Program Files/Unity/Hub/Editor/6000.5.8f1/Editor/Unity.exe'
if(-not (Test-Path -LiteralPath $editor)){throw 'Pinned Unity editor unavailable'}
$method=if($FrameQueue){'Kamidori.Editor.PreparedType0QueueProbe.RunFrame'}elseif($RangeQueue){'Kamidori.Editor.PreparedType0QueueProbe.RunRange'}else{'Kamidori.Editor.PreparedType0QueueProbe.Run'}
$info=[Diagnostics.ProcessStartInfo]::new($editor)
$info.UseShellExecute=$false;$info.CreateNoWindow=$true
foreach($arg in @('-batchmode','-quit','-projectPath',(Join-Path $taskRoot 'Ported Game'),'-executeMethod',$method,'-queueHostArtifacts',$output,'-logFile',(Join-Path $output 'unity.log'))){$info.ArgumentList.Add($arg)}
$status='FAIL'
try{
    & python Tools/Automation/Prepare-NativeFontSession.py (Join-Path $output 'native-gdi-session')
    if($LASTEXITCODE -ne 0){throw 'Current owned native font oracle preparation failed'}
    & python Tools/Automation/Prepare-NativeFontRebuildSession.py (Join-Path $output 'native-gdi-session/font-rebuild')
    if($LASTEXITCODE -ne 0){throw 'Current owned native font rebuild oracle preparation failed'}
    & python Tools/Automation/Prepare-NativeFontCatalogSession.py (Join-Path $output 'native-gdi-session/font-catalog')
    if($LASTEXITCODE -ne 0){throw 'Current owned native font catalog oracle preparation failed'}
    & python Tools/Automation/Prepare-NativeFontAspectSession.py (Join-Path $output 'native-gdi-session/font-aspect')
    if($LASTEXITCODE -ne 0){throw 'Current owned native aspect oracle preparation failed'}
    & python Tools/Automation/Prepare-NativeFontGlobalSession.py (Join-Path $output 'native-gdi-session/font-global')
    if($LASTEXITCODE -ne 0){throw 'Current owned native global font oracle preparation failed'}
    & python Tools/Automation/Prepare-NativeFontCompleteLayoutSession.py (Join-Path $output 'native-gdi-session/font-complete-layout')
    if($LASTEXITCODE -ne 0){throw 'Current owned complete native font oracle preparation failed'}
    & python Tools/Automation/Prepare-NativeDirectGlyphSession.py (Join-Path $output 'native-gdi-session/direct-glyph')
    if($LASTEXITCODE -ne 0){throw 'Current owned direct glyph oracle preparation failed'}
    & python Tools/Automation/Prepare-NativeDirectTextSession.py (Join-Path $output 'native-gdi-session/direct-text')
    if($LASTEXITCODE -ne 0){throw 'Current owned direct text oracle preparation failed'}
    & python Tools/Automation/Prepare-NativeFontSessionGraphSession.py (Join-Path $output 'native-gdi-session/font-session')
    if($LASTEXITCODE -ne 0){throw 'Current owned native font callback oracle preparation failed'}
    & python Tools/Automation/Prepare-NativeFontSessionTextSession.py (Join-Path $output 'native-gdi-session/font-session-text')
    if($LASTEXITCODE -ne 0){throw 'Current owned native font/text oracle preparation failed'}
    $process=[Diagnostics.Process]::Start($info)
    if(-not $process.WaitForExit(300000)){$process.Kill($true);throw 'Owned Unity snapshot probe timeout'}
    if($process.ExitCode -ne 0){throw 'Unity snapshot probe failed; inspect retained log'}
    $prefix=Get-Content -Raw -LiteralPath (Join-Path $output 'native-record-prefix-cold-tests.json')|ConvertFrom-Json
    if($prefix.status -ne 'PASS' -or $prefix.commands -ne 10563 -or $prefix.records -ne 390 -or $prefix.words -ne 72150 -or $prefix.unagedFinite -ne 7 -or $prefix.ambient -ne 14 -or $prefix.sha256 -ne '212CE3126504CE2B24A5C2E83215C8722A453FCF273277494EAE13EBD14625F3'){throw 'Incomplete witnessed native cold prefix/word parity'}
    $report=Get-Content -Raw -LiteralPath (Join-Path $output 'unity-type0-queue-host.json') | ConvertFrom-Json
    if($report.status -ne 'PASS' -or $report.compositions -ne 3 -or $report.pixelComparisons -ne 768){throw 'Incomplete Unity target publication'}
    $sourceLifetime=Get-Content -Raw (Join-Path $output 'prepared-source-lifetime-tests.json')|ConvertFrom-Json
    if($sourceLifetime.status -ne 'PASS' -or $sourceLifetime.checks -ne 7 -or $sourceLifetime.allocationBytes -ne 0){throw 'Incomplete prepared source lifetime proof'}
    $worker=Get-Content -Raw (Join-Path $output 'prepared-type0-queue-host.json')|ConvertFrom-Json
    if($worker.framePass -ne [bool]$FrameQueue -or $worker.vmPixels -ne $(if($RangeQueue){768}else{0}) -or $worker.rangePass -ne [bool]$RangeQueue -or $worker.status -ne 'PASS' -or $worker.levels -ne 3 -or $worker.rows -ne 1258 -or $worker.pixels -ne 1932288 -or $worker.allocationBytes -ne 0){throw 'Incomplete Unity64 worker proof'}
    foreach($level in 0..2){
        $live=Get-Content -Raw (Join-Path $output "prepared-queue-view-level-$level.json")|ConvertFrom-Json
        if($live.status -ne 'PASS' -or $live.checks -ne 13 -or $live.level -ne $level){throw 'Incomplete Unity live configured queue view proof'}
    }
    if($FrameQueue){
        foreach($name in @('native-sprite-position-tests','native-record-lifecycle-vm-tests','native-matrix-blend-tests','native-matrix-math-tests','native-configured-view-tests','prepared-configured-view-tests','native-configured-view-vm-tests','native-window-pivot-tests','prepared-window-pivot-host-tests','native-configured-view-prefix-tests','native-session-save-tests','native-window-geometry-tests','native-window-geometry-53-tests','native-window-initialization-tests','native-window-initialization-53-tests','prepared-first-view-pass-tests','native-record-matrix-tests','native-rotation-math-tests','native-record-color-atlas-tests','native-record-ambient-tests','native-ambient-window-pivot-tests')){
            $shared=Get-Content -Raw (Join-Path $output "$name.json")|ConvertFrom-Json
            if($shared.status -ne 'PASS' -or ($null -ne $shared.allocationBytes -and $shared.allocationBytes -ne 0)){throw "Incomplete shared Unity proof: $name"}
        }
        $window=Get-Content -Raw (Join-Path $output 'prepared-window-pivot-host-tests.json')|ConvertFrom-Json
        if($window.checks -ne 15){throw 'Incomplete window-pivot owner proof'}
    }
    if($FrameQueue){$glyph=Get-Content -Raw -LiteralPath (Join-Path $output 'native-glyph-raster-tests.json')|ConvertFrom-Json;if($glyph.status -ne 'PASS' -or $glyph.cases -ne 512 -or $glyph.pixels -ne 98304 -or $glyph.allocationBytes -ne 0){throw 'Incomplete native glyph byte kernel proof'}}
    if($FrameQueue){foreach($name in @('native-font-preparation-tests','native-font-gpu-tests')){
        $font=Get-Content -Raw -LiteralPath (Join-Path $output "$name.json")|ConvertFrom-Json
        if($font.status -ne 'PASS' -or $font.fonts -ne 12 -or $font.cases -ne 576 -or $font.pixels -ne 2359296 -or $font.allocationBytes -ne 0 -or $font.p95Ms -gt 16.67 -or ($name -eq 'native-font-gpu-tests' -and $font.renderedComparisons -ne 576)){throw 'Incomplete current Unity selected ANSI font proof'}
    }}
    if($FrameQueue){$numeric=Get-Content -Raw -LiteralPath (Join-Path $output 'native-numeric-text-tests.json')|ConvertFrom-Json
        if($numeric.status -ne 'PASS' -or $numeric.cases -ne 8192 -or $numeric.bytes -ne 262144 -or $numeric.allocationBytes -ne 0 -or $numeric.p95Ms -gt 16.67){throw 'Incomplete current Unity numeric text proof'}
    }
    if($FrameQueue){$raw=Get-Content -Raw -LiteralPath (Join-Path $output 'native-raw-record-vm-tests.json')|ConvertFrom-Json
        $copy=Get-Content -Raw -LiteralPath (Join-Path $output 'native-surface-copy-tests.json')|ConvertFrom-Json
        if($copy.status -ne 'PASS' -or $copy.cases -ne 4096 -or $copy.checks -lt 49719 -or $copy.allocationBytes -ne 0){throw 'Incomplete canonical surface copy ownership/clip proof'}
        $copyPhysical=Get-Content -Raw -LiteralPath (Join-Path $output 'native-surface-copy-physical-tests.json')|ConvertFrom-Json
        if($copyPhysical.status -ne 'PASS' -or $copyPhysical.cases -ne 512 -or $copyPhysical.aliasCases -ne 256 -or $copyPhysical.renderedComparisons -ne 512 -or $copyPhysical.samples -ne 4096 -or $copyPhysical.allocationBytes -ne 0 -or $copyPhysical.frameMaxMs -gt 16.67 -or $copyPhysical.activeUploadDelta -ne 0 -or $copyPhysical.activeGridDelta -ne 0){throw 'Incomplete Unity native physical source copy proof'}
        $picture=Get-Content -Raw -LiteralPath (Join-Path $output 'native-movie-picture-physical-tests.json')|ConvertFrom-Json
        if($picture.status -ne 'PASS' -or $picture.cases -ne 128 -or $picture.sourcePixels -ne 765848 -or $picture.renderedComparisons -ne 128 -or $picture.samples -ne 4096 -or $picture.allocationBytes -ne 0 -or $picture.frameMaxMs -gt 16.67 -or $picture.activeUploadDelta -ne 0 -or $picture.activeGridDelta -ne 0){throw 'Incomplete Unity native movie picture producer proof'}
        $callback=Get-Content -Raw -LiteralPath (Join-Path $output 'native-movie-callback-physical-tests.json')|ConvertFrom-Json
        if($callback.status -ne 'PASS' -or $callback.modes -ne 2 -or $callback.renderedComparisons -ne 10 -or $callback.sourcePixels -ne 924160 -or $callback.changingFrames -ne 6 -or $callback.samples -ne 8192 -or $callback.allocationBytes -ne 0 -or $callback.activeUploadDelta -ne 0 -or $callback.activeGridDelta -ne 0 -or $callback.frameMaxMs -gt 16.67){throw 'Incomplete Unity real native callback canonical source/frame proof'}
        $movieState=Get-Content -Raw -LiteralPath (Join-Path $output 'native-movie-picture-state-tests.json')|ConvertFrom-Json
        if($movieState.status -ne 'PASS' -or $movieState.cases -ne 4096 -or $movieState.checks -lt 12296 -or $movieState.samples -ne 4096 -or $movieState.allocationBytes -ne 0 -or $movieState.maxMs -gt 16.67){throw 'Incomplete native renderer ready/interlock proof'}
        $movieLifecycle=Get-Content -Raw -LiteralPath (Join-Path $output 'native-movie-lifecycle-physical-tests.json')|ConvertFrom-Json
        if($movieLifecycle.status -ne 'PASS' -or $movieLifecycle.cases -ne 4 -or $movieLifecycle.presenceChecks -ne 17 -or $movieLifecycle.sourcePixels -ne 884 -or $movieLifecycle.renderedComparisons -ne 4 -or $movieLifecycle.samples -ne 4096 -or $movieLifecycle.allocationBytes -ne 0 -or $movieLifecycle.activeUploadDelta -ne 0 -or $movieLifecycle.activeGridDelta -ne 0 -or $movieLifecycle.frameMaxMs -gt 16.67){throw 'Incomplete canonical movie lifecycle/manager/frame proof'}
        $movieRuntime=Get-Content -Raw -LiteralPath (Join-Path $output 'native-movie-runtime-physical-tests.json')|ConvertFrom-Json
        if($movieRuntime.status -ne 'PASS' -or $movieRuntime.cases -ne 2 -or $movieRuntime.RunCount -ne 2 -or $movieRuntime.EofCount -ne 2 -or $movieRuntime.PublishedFrameCount -lt 4 -or $movieRuntime.renderedFrames -lt 4 -or $movieRuntime.activeUploadDelta -ne 0 -or $movieRuntime.activeGridDelta -ne 0 -or $movieRuntime.frameMaxMs -gt 16.67){throw 'Incomplete actual canonical native movie runtime proof'}
        $directMovie=Get-Content -Raw -LiteralPath (Join-Path $output 'native-movie-direct358-physical-tests.json')|ConvertFrom-Json
        if($directMovie.status -ne 'PASS' -or $directMovie.cases -ne 2 -or $directMovie.RunCount -ne 2 -or $directMovie.EofCount -ne 2 -or $directMovie.PublishedFrameCount -lt 4 -or $directMovie.renderedFrames -lt 4 -or $directMovie.activeUploadDelta -ne 0 -or $directMovie.activeGridDelta -ne 0 -or $directMovie.frameMaxMs -gt 16.67){throw 'Incomplete direct native Run/backend/callback/EOF proof'}
        $modalMovie=Get-Content -Raw -LiteralPath (Join-Path $output 'native-movie-modal359-physical-tests.json')|ConvertFrom-Json
        if($modalMovie.status -ne 'PASS' -or $modalMovie.cases -ne 2 -or $modalMovie.RunCount -ne 2 -or $modalMovie.EofCount -ne 2 -or $modalMovie.modalCancellationCases -ne 2 -or $modalMovie.PublishedFrameCount -lt 2 -or $modalMovie.renderedFrames -lt 2 -or $modalMovie.activeUploadDelta -ne 0 -or $modalMovie.activeGridDelta -ne 0 -or $modalMovie.frameMaxMs -gt 16.67){throw 'Incomplete native modal cancellation/backend/EOF proof'}
        $modalState=Get-Content -Raw -LiteralPath (Join-Path $output 'native-modal-movie-pass359-tests.json')|ConvertFrom-Json
        if($modalState.status -ne 'PASS' -or $modalState.checks -ne 41){throw 'Incomplete native modal input/bank state proof'}
        $modalClock=Get-Content -Raw -LiteralPath (Join-Path $output 'native-modal-clock360-tests.json')|ConvertFrom-Json
        $soundQuery=Get-Content -Raw -LiteralPath (Join-Path $output 'native-sound-playing363-tests.json')|ConvertFrom-Json
        if($soundQuery.status -ne 'PASS' -or $soundQuery.checks -ne 1218){throw 'Incomplete native Sound shared-owner/query/replay proof'}
        $forcedBgm=Get-Content -Raw -LiteralPath (Join-Path $output 'native-bgm-forced364-tests.json')|ConvertFrom-Json
        if($forcedBgm.status -ne 'PASS' -or $forcedBgm.checks -ne 79){throw 'Incomplete native B9 force/reuse/operand-order proof'}
        $pcmOwner=Get-Content -LiteralPath (Join-Path $output 'native-pcm-owner365-tests.json') -Raw|ConvertFrom-Json
        if($pcmOwner.status -ne 'PASS' -or $pcmOwner.checks -ne 44){throw 'Incomplete native PCM owner/selection/order proof'}
        $musicIndex=Get-Content -LiteralPath (Join-Path $output 'native-music-index366-tests.json') -Raw|ConvertFrom-Json
        if($musicIndex.status -ne 'PASS' -or $musicIndex.checks -ne 28){throw 'Incomplete native authored music vector proof'}
        $soundBuffer=Get-Content -LiteralPath (Join-Path $output 'native-sound-buffer368-tests.json') -Raw|ConvertFrom-Json
        if($soundBuffer.status -ne 'PASS' -or $soundBuffer.checks -ne 32){throw 'Incomplete native Sound buffer start/stop/resume proof'}
        $soundRefill=Get-Content -LiteralPath (Join-Path $output 'native-sound-refill369-tests.json') -Raw|ConvertFrom-Json
        if($soundRefill.status -ne 'PASS' -or $soundRefill.checks -ne 39){throw 'Incomplete native Sound streaming refill proof'}
        $soundBank=Get-Content -LiteralPath (Join-Path $output 'native-sound-bank372-tests.json') -Raw|ConvertFrom-Json
        if($soundBank.status -ne 'PASS' -or $soundBank.checks -ne 51){throw 'Incomplete native Sound bank wrapper/worker proof'}
        $soundGates=Get-Content -LiteralPath (Join-Path $output 'native-sound-gates373-tests.json') -Raw|ConvertFrom-Json
        if($soundGates.status -ne 'PASS' -or $soundGates.checks -ne 31){throw 'Incomplete native Sound same-bank buffer gate/unload proof'}
        $resourceCursor=Get-Content -LiteralPath (Join-Path $output 'native-resource-cursor374-tests.json') -Raw|ConvertFrom-Json
        if($resourceCursor.status -ne 'PASS' -or $resourceCursor.checks -ne 23){throw 'Incomplete native resource cursor acquire/release/close proof'}
        $soundLoad=Get-Content -LiteralPath (Join-Path $output 'native-sound-load375-tests.json') -Raw|ConvertFrom-Json
        if($soundLoad.status -ne 'PASS' -or $soundLoad.checks -ne 27){throw 'Incomplete native Sound resource replacement/load protocol proof'}
        $oggInit=Get-Content -LiteralPath (Join-Path $output 'native-ogg-init376-tests.json') -Raw|ConvertFrom-Json
        if($oggInit.status -ne 'PASS' -or $oggInit.checks -ne 36){throw 'Incomplete native Ogg initialization/resource/reset proof'}
        $oggDecode=Get-Content -LiteralPath (Join-Path $output 'native-ogg-decode377-tests.json') -Raw|ConvertFrom-Json
        if($oggDecode.status -ne 'PASS' -or $oggDecode.checks -ne 30){throw 'Incomplete native Ogg decode/EOF/PCM protocol proof'}
        $pcmQuantization=Get-Content -LiteralPath (Join-Path $output 'native-pcm-quantization370-tests.json') -Raw|ConvertFrom-Json
        if($pcmQuantization.status -ne 'PASS' -or $pcmQuantization.checks -ne 27 -or $pcmQuantization.machineConversions -ne 540744){throw 'Incomplete native PCM precision/interleave proof'}
        if($modalClock.status -ne 'PASS' -or $modalClock.checks -ne 12){throw 'Incomplete typed native modal Sleep0/journal/replay proof'}
        $movieVm=Get-Content -Raw -LiteralPath (Join-Path $output 'native-movie-vm-physical-tests.json')|ConvertFrom-Json
        if($movieVm.status -ne 'PASS' -or $movieVm.checks -lt 92416 -or $movieVm.sourceDestructors -ne 1){throw 'Incomplete actual canonical movie/source VM owner proof'}
        $movieRecreate=Get-Content -Raw -LiteralPath (Join-Path $output 'native-movie-recreate-physical-tests.json')|ConvertFrom-Json
        if($movieRecreate.status -ne 'PASS' -or $movieRecreate.cases -ne 2 -or $movieRecreate.opaquePixels -ne 184832 -or $movieRecreate.LoadCount -ne 2 -or $movieRecreate.RunCount -ne 2 -or $movieRecreate.EofCount -ne 0){throw 'Incomplete actual native source recreate/movie replacement proof'}
        if($raw.status -ne 'PASS' -or $raw.checks -lt 12421){throw 'Incomplete current native text/record VM proof'}
        $selection=Get-Content -Raw -LiteralPath (Join-Path $output 'native-font-selection-vm-tests.json')|ConvertFrom-Json
        if($selection.status -ne 'PASS' -or $selection.opcodes -ne 1 -or $selection.checks -ne 55){throw 'Incomplete current native font selection sequencing proof'}
        $catalogCommands=Get-Content -Raw -LiteralPath (Join-Path $output 'native-font-catalog-command-vm-tests.json')|ConvertFrom-Json
        if($catalogCommands.status -ne 'PASS' -or $catalogCommands.opcodes -ne 3 -or $catalogCommands.checks -ne 74){throw 'Incomplete canonical native font catalog command proof'}
        $fontCommands=Get-Content -Raw -LiteralPath (Join-Path $output 'native-font-command-vm-tests.json')|ConvertFrom-Json
        if($fontCommands.status -ne 'PASS' -or $fontCommands.opcodes -ne 6 -or $fontCommands.checks -lt 100){throw 'Incomplete current native font command proof'}
        $fontLayout=Get-Content -Raw -LiteralPath (Join-Path $output 'native-font-layout-tests.json')|ConvertFrom-Json
        if($fontLayout.status -ne 'PASS' -or $fontLayout.cases -ne 512 -or $fontLayout.bytes -ne 133124 -or $fontLayout.allocationBytes -ne 0 -or $fontLayout.p95Ms -gt 16.67){throw 'Incomplete current native mode0 font layout proof'}
        $fontRebuild=Get-Content -Raw -LiteralPath (Join-Path $output 'native-font-rebuild-tests.json')|ConvertFrom-Json
        if($fontRebuild.status -ne 'PASS' -or $fontRebuild.cases -ne 96 -or $fontRebuild.bytes -ne 42628 -or $fontRebuild.activeGdiCalls -ne 0 -or $fontRebuild.allocationBytes -ne 0 -or $fontRebuild.p95Ms -gt 16.67){throw 'Incomplete current native selected-font GDI rebuild proof'}
        $glyphCache=Get-Content -Raw -LiteralPath (Join-Path $output 'native-decorated-glyph-cache-tests.json')|ConvertFrom-Json
        if($glyphCache.status -ne 'PASS' -or $glyphCache.cases -ne 8192 -or $glyphCache.bytes -ne 401428 -or $glyphCache.growths -ne 2 -or $glyphCache.resets -ne 1 -or $glyphCache.activeGdiCalls -ne 0 -or $glyphCache.allocationBytes -ne 0 -or $glyphCache.hitAllocationBytes -ne 0 -or $glyphCache.maxMs -gt 16.67 -or $glyphCache.hitMaxMs -gt 16.67){throw 'Incomplete current native decorated glyph cache proof'}
        $directGlyph=Get-Content -Raw -LiteralPath (Join-Path $output 'native-direct-glyph-tests.json')|ConvertFrom-Json
        if($directGlyph.status -ne 'PASS' -or $directGlyph.cases -ne 128 -or $directGlyph.bytes -ne 82724 -or $directGlyph.calibratedCases -ne 42 -or $directGlyph.activeGdiCalls -ne 0 -or $directGlyph.allocationBytes -ne 0 -or $directGlyph.p95Ms -gt 16.67){throw 'Incomplete current native direct glyph proof'}
        $directAdvance=Get-Content -Raw -LiteralPath (Join-Path $output 'native-direct-text-advance-tests.json')|ConvertFrom-Json
        if($directAdvance.status -ne 'PASS' -or $directAdvance.cases -ne 4096 -or $directAdvance.bytes -ne 16388 -or $directAdvance.splitCases -le 0 -or $directAdvance.activeGdiCalls -ne 0 -or $directAdvance.allocationBytes -ne 0 -or $directAdvance.p95Ms -gt 16.67){throw 'Incomplete current native direct text advance proof'}
        $history=Get-Content -Raw -LiteralPath (Join-Path $output 'native-font-history-tests.json')|ConvertFrom-Json
        if($history.status -ne 'PASS' -or $history.cases -ne 32 -or $history.snapshots -ne 288 -or $history.activeGdiCalls -ne 0 -or $history.allocationBytes -ne 0 -or $history.p95Ms -gt 16.67){throw 'Incomplete current native font-family history proof'}
        $completeFont=Get-Content -Raw -LiteralPath (Join-Path $output 'native-font-complete-layout-tests.json')|ConvertFrom-Json
        if($completeFont.status -ne 'PASS' -or $completeFont.cases -ne 128 -or $completeFont.bytes -ne 45572 -or $completeFont.activeGdiCalls -ne 0 -or $completeFont.allocationBytes -ne 0 -or $completeFont.p95Ms -gt 16.67){throw 'Incomplete current complete native font layout proof'}
        $globalFont=Get-Content -Raw -LiteralPath (Join-Path $output 'native-font-global-tests.json')|ConvertFrom-Json
        if($globalFont.status -ne 'PASS' -or $globalFont.cases -ne 128 -or $globalFont.bytes -ne 43012 -or $globalFont.activeGdiCalls -ne 0 -or $globalFont.allocationBytes -ne 0 -or $globalFont.p95Ms -gt 16.67){throw 'Incomplete current native global calibration proof'}
        $aspect=Get-Content -Raw -LiteralPath (Join-Path $output 'native-font-aspect-tests.json')|ConvertFrom-Json
        if($aspect.status -ne 'PASS' -or $aspect.cases -ne 128 -or $aspect.bytes -ne 43012 -or $aspect.activeGdiCalls -ne 0 -or $aspect.allocationBytes -ne 0 -or $aspect.p95Ms -gt 16.67){throw 'Incomplete current native aspect helper proof'}
        $bootstrap=Get-Content -Raw -LiteralPath (Join-Path $output 'native-font-bootstrap-tests.json')|ConvertFrom-Json
        if($bootstrap.status -ne 'PASS' -or $bootstrap.cases -ne 64 -or $bootstrap.bytes -ne 17412 -or $bootstrap.allocationBytes -ne 0 -or $bootstrap.p95Ms -gt 16.67){throw 'Incomplete current native bootstrap proof'}
        $fontCatalog=Get-Content -Raw -LiteralPath (Join-Path $output 'native-font-catalog-tests.json')|ConvertFrom-Json
        if($fontCatalog.status -ne 'PASS' -or $fontCatalog.cases -ne 32 -or $fontCatalog.families -ne 928 -or $fontCatalog.bytes -ne 33668 -or $fontCatalog.activeGdiCalls -ne 0 -or $fontCatalog.allocationBytes -ne 0 -or $fontCatalog.p95Ms -gt 16.67){throw 'Incomplete current native font catalog proof'}
    }
    $fontText=Get-Content -Raw -LiteralPath (Join-Path $output 'native-font-session-text-tests.json')|ConvertFrom-Json
    if($fontText.status -ne 'PASS' -or $fontText.draws -ne 1088 -or $fontText.pixels -ne 4456448 -or $fontText.renderedComparisons -ne 1088 -or $fontText.allocationBytes -ne 0 -or $fontText.activeGdiCalls -ne 0 -or $fontText.activeUploadDelta -ne 0 -or $fontText.activeGridDelta -ne 0 -or $fontText.frameMaxMs -gt 16.67){throw 'Incomplete same native font/text/frame owner proof'}
    $fontSession=Get-Content -Raw -LiteralPath (Join-Path $output 'native-font-session-tests.json')|ConvertFrom-Json
    if($fontSession.status -ne 'PASS' -or $fontSession.sequences -ne 32 -or $fontSession.operations -ne 512 -or $fontSession.states -ne 544 -or $fontSession.bytes -ne 193668 -or $fontSession.allocationBytes -ne 0 -or $fontSession.activeGdiCalls -ne 0 -or $fontSession.maxMs -gt 16.67){throw 'Incomplete native prepared font callback proof'}
    $directText=Get-Content -Raw -LiteralPath (Join-Path $output 'native-direct-text-tests.json')|ConvertFrom-Json
    if($directText.status -ne 'PASS' -or $directText.cases -ne 2048 -or $directText.pixels -ne 8388608 -or $directText.renderedComparisons -ne 2048 -or $directText.allocationBytes -ne 0 -or $directText.frameMaxMs -gt 16.67 -or $directText.activeGdiCalls -ne 0 -or $directText.activeUploadDelta -ne 0 -or $directText.activeGridDelta -ne 0){throw 'Incomplete native shared direct text/GPU proof'}
    $plain=Get-Content -Raw -LiteralPath (Join-Path $output 'native-plain-text-tests.json')|ConvertFrom-Json
    if($plain.status -ne 'PASS' -or $plain.cases -ne 48 -or $plain.pixels -ne 196608 -or $plain.renderedComparisons -ne 48 -or $plain.allocationBytes -ne 0 -or $plain.frameP95Ms -gt 16.67 -or $plain.activeGdiCalls -ne 0){throw 'Incomplete actualVM plain text/font/GPU proof'}
    $blank=Get-Content -Raw -LiteralPath (Join-Path $output 'native-blank-extent-tests.json')|ConvertFrom-Json
    if($blank.status -ne 'PASS' -or $blank.cases -ne 48 -or $blank.pixels -ne 196608 -or $blank.renderedComparisons -ne 48 -or $blank.allocationBytes -ne 0 -or $blank.frameP95Ms -gt 16.67 -or $blank.activeGdiCalls -ne 0){throw 'Incomplete native configured blank-extent proof'}
        foreach($shadowName in @('native-text-shadow-default-tests','native-text-shadow-configured-tests')){
            $shadow=Get-Content -Raw -LiteralPath (Join-Path $output "$shadowName.json")|ConvertFrom-Json
            if($shadow.status -ne 'PASS' -or $shadow.cases -ne 384 -or $shadow.effect -ne 1 -or $shadow.pixels -ne 1572864 -or $shadow.renderedComparisons -ne 384 -or $shadow.allocationBytes -ne 0 -or $shadow.frameP95Ms -gt 16.67 -or $shadow.activeGdiCalls -ne 0 -or $shadow.activeUploadDelta -ne 0 -or $shadow.activeGridDelta -ne 0){throw 'Incomplete native displaced glyph effect proof'}
        }
        foreach($repeatName in @('native-text-repeat-default-tests','native-text-repeat-configured-tests')){
            $repeated=Get-Content -Raw -LiteralPath (Join-Path $output "$repeatName.json")|ConvertFrom-Json
            if($repeated.status -ne 'PASS' -or $repeated.cases -ne 48 -or $repeated.effect -ne 2 -or $repeated.pixels -ne 196608 -or $repeated.renderedComparisons -ne 48 -or $repeated.allocationBytes -ne 0 -or $repeated.frameP95Ms -gt 16.67 -or $repeated.activeGdiCalls -ne 0 -or $repeated.activeUploadDelta -ne 0 -or $repeated.activeGridDelta -ne 0){throw 'Incomplete native repeated SAR glyph effect proof'}
        }
        foreach($angularName in @('native-text-ellipse-default-tests','native-text-ellipse-configured-tests')){
            $angular=Get-Content -Raw -LiteralPath (Join-Path $output "$angularName.json")|ConvertFrom-Json
            if($angular.status -ne 'PASS' -or $angular.cases -ne 384 -or $angular.effect -ne 3 -or $angular.pixels -ne 1572864 -or $angular.renderedComparisons -ne 384 -or $angular.allocationBytes -ne 0 -or $angular.frameP95Ms -gt 16.67 -or $angular.activeGdiCalls -ne 0 -or $angular.activeUploadDelta -ne 0 -or $angular.activeGridDelta -ne 0){throw 'Incomplete native ordered angular glyph effect proof'}
        }
    if($FrameQueue){$fontMetric=Get-Content -Raw -LiteralPath (Join-Path $output 'native-font-metrics-tests.json')|ConvertFrom-Json
        $advClear=Get-Content -Raw -LiteralPath (Join-Path $output 'native-adv-texture-clear336.json')|ConvertFrom-Json
        if($advClear.status -ne 'PASS' -or $advClear.pixels -ne 378185 -or $advClear.renderedComparisons -ne 3 -or $advClear.samples -ne 384 -or $advClear.allocationBytes -ne 0 -or $advClear.frameMaxMs -gt 16.67){throw 'Incomplete Unity native ADV locked clear/render proof'}
        if($fontMetric.status -ne 'PASS' -or $fontMetric.fonts -ne 12 -or $fontMetric.cases -ne 216 -or $fontMetric.metricBytes -ne 6720 -or $fontMetric.allocationBytes -ne 0 -or $fontMetric.activeGdiCalls -ne 0){throw 'Incomplete selected native reference/extent metrics proof'}
    }
    if($FrameQueue){$ellipse=Get-Content -Raw -LiteralPath (Join-Path $output 'native-text-ellipse-tests.json')|ConvertFrom-Json
        if($ellipse.status -ne 'PASS' -or $ellipse.cases -ne 512 -or $ellipse.offsets -ne 20213 -or $ellipse.bytes -ne 657060 -or $ellipse.allocationBytes -ne 0 -or $ellipse.p95Ms -gt 16.67){throw 'Incomplete native angular offset/SSE2 preparation proof'}
    }
    $recordRaster=Get-Content -Raw (Join-Path $output 'prepared-record-raster-tests.json')|ConvertFrom-Json
    if($recordRaster.status -ne 'PASS' -or $recordRaster.pixelChecks -ne 196608 -or $recordRaster.allocationBytes -ne 0){throw 'Incomplete copied record physical proof'}
    $cached=Get-Content -Raw -LiteralPath (Join-Path $output 'prepared-cached-image-tests.json')|ConvertFrom-Json
    if($cached.status -ne 'PASS' -or $cached.samples -ne 128 -or $cached.cachedLoadP95Ms -gt 16.67 -or $cached.gridPreparationDelta -ne 0 -or $cached.uploadDelta -ne 0){throw 'Incomplete cached physical image loader proof'}
    $originalImage=Get-Content -Raw -LiteralPath (Join-Path $output 'prepared-original-image-tests.json')|ConvertFrom-Json
    if($originalImage.status -ne 'PASS' -or $originalImage.sources -ne 2 -or $originalImage.originalPixels -ne 1275400){throw 'Incomplete original image physical preparation proof'}
    if($FrameQueue){$logicalImage=Get-Content -Raw -LiteralPath (Join-Path $output 'native-image-rgba-tests.json')|ConvertFrom-Json;if($logicalImage.status -ne 'PASS' -or $logicalImage.originalPixels -ne 1275400){throw 'Incomplete original image logical pixel proof'}}
    $spriteVertices=Get-Content -Raw (Join-Path $output 'native-sprite-vertices-tests.json')|ConvertFrom-Json
    if($spriteVertices.status -ne 'PASS' -or $spriteVertices.pixelChecks -ne 393216 -or $spriteVertices.allocationBytes -ne 0){throw 'Incomplete native XYZ/UV physical proof'}
    $connection=Get-Content -Raw (Join-Path $output 'prepared-sprite-connection-tests.json')|ConvertFrom-Json
    if($connection.status -ne 'PASS' -or $connection.pixelChecks -ne 196608 -or $connection.allocationBytes -ne 0){throw 'Incomplete prepared sprite connection proof'}
    $registry=Get-Content -Raw (Join-Path $output 'native-record-registry-tests.json')|ConvertFrom-Json
    if($registry.status -ne 'PASS' -or $registry.cases -ne 1024 -or $registry.allocationBytes -ne 0){throw 'Incomplete native copied registry proof'}
    $textureGlyph=Get-Content -Raw -LiteralPath (Join-Path $output 'native-texture-glyph-tests.json')|ConvertFrom-Json
        if($textureGlyph.status -ne 'PASS' -or $textureGlyph.cases -ne 512 -or $textureGlyph.pixels -ne 98304 -or $textureGlyph.renderedComparisons -ne 512 -or $textureGlyph.allocationBytes -ne 0 -or $textureGlyph.activeUploadDelta -ne 0 -or $textureGlyph.activeGridDelta -ne 0 -or $textureGlyph.frameP95Ms -gt 16.67){throw 'Incomplete nativeB610/GPU glyph proof'}
    $created=Get-Content -Raw -LiteralPath (Join-Path $output 'native-created-source-tests.json')|ConvertFrom-Json
        if($created.status -ne 'PASS' -or $created.cycles -ne 4 -or $created.pixels -ne 884 -or $created.renderedComparisons -ne 4 -or $created.activeUploadDelta -ne 0 -or $created.activeGridDelta -ne 0 -or $created.frameP95Ms -gt 16.67){throw 'Incomplete native created source ownership proof'}
    $privateImage=Get-Content -Raw -LiteralPath (Join-Path $output 'native-private-image-tests.json')|ConvertFrom-Json
        if($privateImage.status -ne 'PASS' -or $privateImage.cycles -ne 8 -or $privateImage.pixels -ne 7072 -or $privateImage.renderedComparisons -ne 8 -or $privateImage.copyAllocationBytes -ne 0 -or $privateImage.activeUploadDelta -ne 0 -or $privateImage.activeGridDelta -ne 0 -or $privateImage.loadP95Ms -gt 16.67 -or $privateImage.copyP95Ms -gt 16.67 -or $privateImage.originalSources -ne 2 -or $privateImage.originalPixels -ne 1275400 -or $privateImage.originalFrameP95Ms -gt 16.67){throw 'Incomplete private native image ownership proof'}
    $fill=Get-Content -Raw -LiteralPath (Join-Path $output 'native-surface-fill-physical-tests.json')|ConvertFrom-Json
        if($fill.status -ne 'PASS' -or $fill.cases -ne 8 -or $fill.sourcePixels -ne 1768 -or $fill.renderedComparisons -ne 8 -or $fill.activeUploadDelta -ne 0 -or $fill.activeGridDelta -ne 0 -or $fill.allocationBytes -ne 0 -or $fill.samples -ne 128 -or $fill.frameP95Ms -gt 16.67){throw 'Incomplete actual VM native fill proof'}
    $mutable=Get-Content -Raw -LiteralPath (Join-Path $output 'prepared-mutable-source-tests.json')|ConvertFrom-Json
        if($mutable.status -ne 'PASS' -or $mutable.cases -ne 64 -or $mutable.pixels -ne 28288 -or $mutable.allocationBytes -ne 0 -or $mutable.sourcePreparationDelta -ne 0 -or $mutable.writeP95Ms -gt 16.67){throw 'Incomplete private mutable source proof'}
    $status='PASS'
    "PASS: $($worker.pixels) Unity64 worker pixels plus$($report.pixelComparisons) composition pixels; captured coordinator ownership."
}finally{
    for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $before[$n]){throw 'Protected original/checkpoint/player changed'}}
    [ordered]@{status=$status;unityVersion='6000.5.8f1';protectedPaths=$protected;protectedHashes=$before;
        sources=@('Ported Game/Assets/Editor/NativeFontMetricsTests.cs','Ported Game/Assets/Scripts/Sys4PreparedNativePlainText.cs','Ported Game/Assets/Scripts/Sys4Vm.NativeText.cs','Ported Game/Assets/Scripts/Sys4Vm.NativeText.cs','Ported Game/Assets/Scripts/Sys4NativeNumericText.cs','Ported Game/Assets/Editor/NativeNumericTextTests.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeFont.cs','Ported Game/Assets/Editor/NativeFontPreparationTests.cs','Ported Game/Assets/Scripts/Sys4NativeGlyphRaster.cs','Ported Game/Assets/Scripts/Sys4NativeGlyphRaster.cs','Ported Game/Assets/Editor/NativeGlyphRasterTests.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeSurfaceCreation.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeSurfaceWriter.cs','Ported Game/Assets/Editor/PreparedMutableSourceTests.cs','Tools/Native/TargetRaster/sys4_target_raster.cpp','Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll','Ported Game/Assets/Scripts/Sys4NativeImageRgba.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeImagePreparation.cs','Ported Game/Assets/Editor/NativeImageRgbaTests.cs','Ported Game/Assets/Scripts/Sys4PreparedCachedImageLoader.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeSurfaceLoader.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeSurfaceCreator.cs','Ported Game/Assets/Scripts/Sys4NativeSurfaceGeometry.cs','Ported Game/Assets/Scripts/Sys4Vm.NativeSurfaces.cs','Ported Game/Assets/Scripts/Sys4NativeRangeRenderPass.cs','Ported Game/Assets/Scripts/Sys4PreparedRangeRenderHost.cs','Ported Game/Assets/Scripts/Sys4PreparedRecordRasterHost.cs','Ported Game/Assets/Editor/PreparedRecordRasterTests.cs','Ported Game/Assets/Scripts/Sys4NativeSpritePosition.cs','Ported Game/Assets/Editor/NativeSpritePositionTests.cs','Ported Game/Assets/Editor/NativeConfiguredViewProbe.cs','Ported Game/Assets/Scripts/Sys4NativeFiniteRotation.cs','Ported Game/Assets/Editor/NativeFiniteRotationTests.cs','Ported Game/Assets/Editor/NativeRecordMatrixTests.cs','Ported Game/Assets/Scripts/Sys4Vm.cs','Ported Game/Assets/Scripts/Sys4Vm.NativeRecords.cs','Ported Game/Assets/Scripts/Sys4Vm.NativeDigits.cs','Ported Game/Assets/Scripts/Sys4NativeDigitConfigurations.cs','Ported Game/Assets/Editor/NativeConfiguredViewVmTests.RawRecords.cs','Ported Game/Assets/Scripts/Sys4SceneEntityState.cs','Ported Game/Assets/Editor/NativeConfiguredViewVmTests.cs','Ported Game/Assets/Scripts/Sys4NativeGraphicsWaitState.cs','Ported Game/Assets/Scripts/Sys4NativeRecordInitializer.cs','Ported Game/Assets/Scripts/Sys4NativeRecordRegistry.cs','Ported Game/Assets/Scripts/Sys4NativeRecordMatrices.cs','Ported Game/Assets/Scripts/Sys4NativeConfiguredViewState.cs','Ported Game/Assets/Editor/NativeRecordRegistryTests.cs','Ported Game/Assets/Scripts/Sys4PreparedSpriteRasterHost.cs','Ported Game/Assets/Editor/PreparedSpriteConnectionTests.cs','Ported Game/Assets/Scripts/Sys4PreparedDividedSource.cs','Ported Game/Assets/Scripts/Sys4NativeSpriteBatchState.cs','Ported Game/Assets/Scripts/Sys4NativeSpriteGeometry.cs','Ported Game/Assets/Scripts/Sys4NativeSpriteTransformMath.cs','Ported Game/Assets/Plugins/x86_64/sys4_sprite_math.dll','Ported Game/Assets/Editor/NativeSpriteVerticesTests.cs','Tools/Native/TargetRaster/sys4_target_raster.cpp','Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll','Ported Game/Assets/Scripts/Sys4PreparedTargetRaster.cs','Ported Game/Assets/Editor/PreparedSourceLifetimeTests.cs','Ported Game/Assets/Scripts/Sys4NativeRecordAmbient.cs','Ported Game/Assets/Scripts/Sys4PreparedAmbientWindowPivotHost.cs','Ported Game/Assets/Scripts/Sys4PreparedRecordMatrixHost.cs','Ported Game/Assets/Scripts/Sys4NativeRecordMatrices.cs','Ported Game/Assets/Scripts/Sys4NativeMatrixBlend.cs','Ported Game/Assets/Editor/NativeRecordAmbientTests.cs','Ported Game/Assets/Editor/NativeAmbientWindowPivotTests.cs','Ported Game/Assets/Editor/PreparedQueueViewTests.cs','Ported Game/Assets/Scripts/Sys4PreparedRangeRenderHost.cs','Ported Game/Assets/Scripts/Sys4NativeWindowState.cs','Ported Game/Assets/Scripts/Sys4NativeWindowInitialization.cs','Ported Game/Assets/Editor/NativeWindowGeometryTests.cs','Ported Game/Assets/Editor/NativeWindowInitializationTests.cs','Ported Game/Assets/Editor/PreparedFirstViewPassTests.cs','Ported Game/Assets/Scripts/Sys4PreparedConfiguredViewHost.cs','Ported Game/Assets/Scripts/Sys4NativeConfiguredViewPrefix.cs','Ported Game/Assets/Editor/NativeConfiguredViewPrefixTests.cs','Ported Game/Assets/Editor/NativeSessionSaveTests.cs','Ported Game/Assets/Scripts/Sys4PreparedWindowPivotHost.cs','Ported Game/Assets/Editor/PreparedWindowPivotHostTests.cs','Ported Game/Assets/Scripts/Sys4NativeWindowPivot.cs','Ported Game/Assets/Editor/NativeWindowPivotTests.cs','Ported Game/Assets/Scripts/Sys4RenderState.cs','Ported Game/Assets/Scripts/Sys4NativeTargetPixelBank.cs','Ported Game/Assets/Scripts/Sys4RenderPreview.cs','Ported Game/Assets/Editor/PreparedType0QueueHostTests.cs','Ported Game/Assets/Editor/PreparedType0QueueProbe.cs','Ported Game/Assets/Scripts/Sys4PreparedType0QueueHost.cs','Ported Game/Assets/Scripts/Sys4NativeType0QueueWorker.cs' | ForEach-Object{[ordered]@{path=$_;sha256=(Get-FileHash -LiteralPath $_).Hash}});
        scope='Actual Unity64-bit Mono prepared type0 worker/D3D9 pixels plus renderer composition; synthetic clock/source inputs; no full manager/production/native-video/gameplay FPS acceptance'} |
        ConvertTo-Json -Depth 5 | Set-Content (Join-Path $output 'identity.json')
}
