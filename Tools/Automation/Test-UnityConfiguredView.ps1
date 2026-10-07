param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $output.StartsWith($taskRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Snapshot evidence outside workspace'}
if(Test-Path -LiteralPath $output){throw 'Snapshot probe requires fresh evidence directory'}
New-Item -ItemType Directory -Path $output | Out-Null
$protected=@('Original Translated Game/age.exe','Ported Game/Saves/QUICKSAVE.KPS','Ported Game/Saves/QUICKSAVE.KPS.bak','Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')
$before=@($protected | ForEach-Object {(Get-FileHash -LiteralPath $_).Hash})
$editor='C:/Program Files/Unity/Hub/Editor/6000.5.8f1/Editor/Unity.exe'
if(-not (Test-Path -LiteralPath $editor)){throw 'Pinned Unity editor unavailable'}
$method='Kamidori.Editor.NativeConfiguredViewProbe.Run'
$info=[Diagnostics.ProcessStartInfo]::new($editor)
$info.UseShellExecute=$false;$info.CreateNoWindow=$true
foreach($arg in @('-batchmode','-quit','-projectPath',(Join-Path $taskRoot 'Ported Game'),'-executeMethod',$method,'-nativeViewArtifacts',$output,'-logFile',(Join-Path $output 'unity.log'))){$info.ArgumentList.Add($arg)}
$status='FAIL'
try{
    $process=[Diagnostics.Process]::Start($info)
    if(-not $process.WaitForExit(300000)){$process.Kill($true);throw 'Owned Unity snapshot probe timeout'}
    if($process.ExitCode -ne 0){throw 'Unity snapshot probe failed; inspect retained log'}
    $report=Get-Content -Raw -LiteralPath (Join-Path $output 'native-configured-view-tests.json') | ConvertFrom-Json
    if($report.status -ne 'PASS' -or $report.checks -ne 165 -or $report.allocationBytes -ne 0){throw 'Incomplete native session replay proof'}
    $math=Get-Content -Raw -LiteralPath (Join-Path $output 'native-matrix-blend-tests.json') | ConvertFrom-Json
    if($math.status -ne 'PASS' -or $math.cases -ne 24180 -or $math.allocationBytes -ne 0 -or $math.legacyDifferences -lt 1){throw 'Incomplete Unity matrix arithmetic proof'}
    $matrix=Get-Content -Raw -LiteralPath (Join-Path $output 'native-matrix-math-tests.json') | ConvertFrom-Json
    if($matrix.status -ne 'PASS' -or $matrix.cases -ne 2050 -or $matrix.allocationBytes -ne 0){throw 'Incomplete Unity SSE matrix proof'}
    $prepared=Get-Content -Raw -LiteralPath (Join-Path $output 'prepared-configured-view-tests.json') | ConvertFrom-Json
    if($prepared.status -ne 'PASS' -or $prepared.allocationBytes -ne 0){throw 'Incomplete prepared configured view proof'}
    $window=Get-Content -Raw -LiteralPath (Join-Path $output 'prepared-window-pivot-host-tests.json') | ConvertFrom-Json
    if($window.status -ne 'PASS' -or $window.checks -ne 15 -or $window.allocationBytes -ne 0){throw 'Incomplete prepared window-pivot ownership proof'}
    $vm=Get-Content -Raw -LiteralPath (Join-Path $output 'native-configured-view-vm-tests.json') | ConvertFrom-Json
    if($vm.status -ne 'PASS' -or $vm.checks -ne 14){throw 'Incomplete Unity native view VM proof'}
    $pivot=Get-Content -Raw -LiteralPath (Join-Path $output 'native-window-pivot-tests.json') | ConvertFrom-Json
    if($pivot.status -ne 'PASS' -or $pivot.cases -ne 9452 -or $pivot.allocationBytes -ne 0){throw 'Incomplete Unity native window pivot proof'}
    $initialization=Get-Content -Raw -LiteralPath (Join-Path $output 'native-window-initialization-tests.json') | ConvertFrom-Json
    if($initialization.status -ne 'PASS' -or $initialization.checks -ne 15){throw 'Incomplete Unity numeric initialization proof'}
    $double=Get-Content -Raw -LiteralPath (Join-Path $output 'native-window-geometry-53-tests.json') | ConvertFrom-Json
    if($double.status -ne 'PASS' -or $double.cases -ne 4410 -or $double.allocationBytes -ne 0){throw 'Incomplete Unity53-bit geometry proof'}
    $doubleInit=Get-Content -Raw -LiteralPath (Join-Path $output 'native-window-initialization-53-tests.json') | ConvertFrom-Json
    if($doubleInit.status -ne 'PASS' -or $doubleInit.checks -ne 15){throw 'Incomplete Unity53-bit numeric initialization proof'}
    $geometry=Get-Content -Raw -LiteralPath (Join-Path $output 'native-window-geometry-tests.json') | ConvertFrom-Json
    if($geometry.status -ne 'PASS' -or $geometry.cases -ne 4410 -or $geometry.allocationBytes -ne 0){throw 'Incomplete Unity retained window geometry proof'}
    $prefix=Get-Content -Raw -LiteralPath (Join-Path $output 'native-configured-view-prefix-tests.json') | ConvertFrom-Json
    if($prefix.status -ne 'PASS' -or $prefix.checks -ne 198){throw 'Incomplete Unity static view prefix proof'}
    $session=Get-Content -Raw -LiteralPath (Join-Path $output 'native-session-save-tests.json') | ConvertFrom-Json
    if($session.status -ne 'PASS' -or $session.checks -ne 203){throw 'Incomplete Unity fresh native replay proof'}
    $first=Get-Content -Raw -LiteralPath (Join-Path $output 'prepared-first-view-pass-tests.json') | ConvertFrom-Json
    if($first.status -ne 'PASS' -or $first.checks -ne 195 -or $first.wordChecks -ne 185){throw 'Incomplete Unity first-pass readiness proof'}
    $record=Get-Content -Raw -LiteralPath (Join-Path $output 'native-record-matrix-tests.json') | ConvertFrom-Json
    if($record.status -ne 'PASS' -or $record.checks -lt 210 -or $record.allocationBytes -ne 0){throw 'Incomplete Unity copied-record matrix proof'}
    $rotation=Get-Content -Raw -LiteralPath (Join-Path $output 'native-rotation-math-tests.json') | ConvertFrom-Json
    if($rotation.status -ne 'PASS' -or $rotation.cases -ne 6283 -or $rotation.allocationBytes -ne 0){throw 'Incomplete Unity rotation math proof'}
    $local=Get-Content -Raw -LiteralPath (Join-Path $output 'native-record-color-atlas-tests.json') | ConvertFrom-Json
    if($local.status -ne 'PASS' -or $local.cases -ne 2048 -or $local.allocationBytes -ne 0){throw 'Incomplete Unity finite local output proof'}
    $ambient=Get-Content -Raw -LiteralPath (Join-Path $output 'native-record-ambient-tests.json') | ConvertFrom-Json
    if($ambient.status -ne 'PASS' -or $ambient.cases -ne 2048 -or $ambient.allocationBytes -ne 0){throw 'Incomplete Unity ambient output proof'}
    $ambientPivot=Get-Content -Raw -LiteralPath (Join-Path $output 'native-ambient-window-pivot-tests.json') | ConvertFrom-Json
    if($ambientPivot.status -ne 'PASS' -or $ambientPivot.cases -ne 10000 -or $ambientPivot.allocationBytes -ne 0){throw 'Incomplete Unity ambient pivot proof'}
    $clip=Get-Content -Raw (Join-Path $output 'native-sprite-clip-tests.json')|ConvertFrom-Json
    if($clip.status -ne 'PASS' -or $clip.cases -ne 8320 -or $clip.allocationBytes -ne 0){throw 'Incomplete native sprite clipping proof'}
    $sprite=Get-Content -Raw (Join-Path $output 'native-sprite-transform-tests.json')|ConvertFrom-Json
    if($sprite.status -ne 'PASS' -or $sprite.cases -ne 4096 -or $sprite.allocationBytes -ne 0){throw 'Incomplete native sprite transform proof'}
    $quad=Get-Content -Raw (Join-Path $output 'native-sprite-geometry-tests.json')|ConvertFrom-Json
    if($quad.status -ne 'PASS' -or $quad.cases -ne 4096 -or $quad.allocationBytes -ne 0){throw 'Incomplete native sprite geometry proof'}
    $batch=Get-Content -Raw (Join-Path $output 'native-sprite-batch-tests.json')|ConvertFrom-Json
    if($batch.status -ne 'PASS' -or $batch.cases -lt 1000 -or $batch.allocationBytes -ne 0){throw 'Incomplete native sprite batch proof'}
    $divided=Get-Content -Raw (Join-Path $output 'native-divided-source-tests.json')|ConvertFrom-Json
    if($divided.status -ne 'PASS' -or $divided.cases -ne 2048 -or $divided.allocationBytes -ne 0){throw 'Incomplete native divided source proof'}
    $registry=Get-Content -Raw (Join-Path $output 'native-record-registry-tests.json')|ConvertFrom-Json
    if($registry.status -ne 'PASS' -or $registry.cases -ne 1024 -or $registry.allocationBytes -ne 0){throw 'Incomplete native copied registry proof'}
    $status='PASS' 
    "PASS: $($report.checks) Unity64 embedded configured view checks; protected files unchanged."
}finally{
    for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $before[$n]){throw 'Protected original/checkpoint/player changed'}}
    [ordered]@{status=$status;unityVersion='6000.5.8f1';protectedPaths=$protected;protectedHashes=$before;
        sources=@('Ported Game/Assets/Scripts/Sys4NativeRecordInitializer.cs','Ported Game/Assets/Scripts/Sys4NativeRecordRegistry.cs','Ported Game/Assets/Editor/NativeRecordRegistryTests.cs','Ported Game/Assets/Scripts/Sys4PreparedDividedSource.cs','Ported Game/Assets/Editor/NativeDividedSourceTests.cs','Ported Game/Assets/Scripts/Sys4NativeSpriteBatchState.cs','Ported Game/Assets/Editor/NativeSpriteBatchTests.cs','Ported Game/Assets/Scripts/Sys4NativeSpriteGeometry.cs','Ported Game/Assets/Editor/NativeSpriteGeometryTests.cs','Ported Game/Assets/Scripts/Sys4NativeSpriteTransformMath.cs','Ported Game/Assets/Editor/NativeSpriteTransformTests.cs','Ported Game/Assets/Plugins/x86_64/sys4_sprite_math.dll','Ported Game/Assets/Scripts/Sys4NativeSpriteClip.cs','Ported Game/Assets/Editor/NativeSpriteClipTests.cs','Ported Game/Assets/Editor/NativeRecordAmbientTests.cs','Ported Game/Assets/Scripts/Sys4NativeRecordAmbient.cs','Ported Game/Assets/Editor/NativeAmbientWindowPivotTests.cs','Ported Game/Assets/Scripts/Sys4PreparedAmbientWindowPivotHost.cs','Ported Game/Assets/Editor/NativeRecordColorAtlasTests.cs','Ported Game/Assets/Scripts/Sys4NativeRotationMath.cs','Ported Game/Assets/Editor/NativeRotationMathTests.cs','Ported Game/Assets/Plugins/x86_64/sys4_rotation_math.dll','Ported Game/Assets/Scripts/Sys4PreparedRecordMatrixHost.cs','Ported Game/Assets/Scripts/Sys4NativeRecordMatrices.cs','Ported Game/Assets/Editor/NativeRecordMatrixTests.cs','Ported Game/Assets/Editor/PreparedFirstViewPassTests.cs','Ported Game/Assets/Scripts/Sys4NativeWindowInitialization.cs','Ported Game/Assets/Editor/NativeWindowInitializationTests.cs','Ported Game/Assets/Scripts/Sys4NativeWindowState.cs','Ported Game/Assets/Editor/NativeWindowGeometryTests.cs','Ported Game/Assets/Scripts/Sys4NativeConfiguredViewPrefix.cs','Ported Game/Assets/Editor/NativeConfiguredViewPrefixTests.cs','Ported Game/Assets/Editor/NativeSessionSaveTests.cs','Ported Game/Assets/Scripts/Sys4PreparedWindowPivotHost.cs','Ported Game/Assets/Editor/PreparedWindowPivotHostTests.cs','Ported Game/Assets/Scripts/Sys4NativeWindowPivot.cs','Ported Game/Assets/Editor/NativeWindowPivotTests.cs','Ported Game/Assets/Scripts/Sys4NativeWindowPivot.cs','Ported Game/Assets/Editor/NativeWindowPivotTests.cs','Ported Game/Assets/Scripts/Sys4NativeMatrixMath.cs','Ported Game/Assets/Scripts/Sys4PreparedConfiguredViewHost.cs','Ported Game/Assets/Editor/NativeMatrixMathTests.cs','Ported Game/Assets/Scripts/Sys4NativeConfiguredViewState.cs','Ported Game/Assets/Scripts/Sys4NativeMatrixBlend.cs','Ported Game/Assets/Scripts/Sys4NativeQueueProgress.cs','Ported Game/Assets/Editor/NativeMatrixBlendTests.cs','Ported Game/Assets/Scripts/Sys4Vm.cs','Ported Game/Assets/Scripts/Sys4TimerState.cs','Ported Game/Assets/Scripts/GameSession.cs','Ported Game/Assets/Scripts/WorkspaceSaveService.cs','Ported Game/Assets/Scripts/WorkspaceNativePresentationPolicy.cs','Ported Game/Assets/Scripts/WorkspaceHostClockJournal.cs','Ported Game/Assets/Editor/NativeConfiguredViewVmTests.cs','Ported Game/Assets/Scripts/Sys4NativeRangeRenderPass.cs','Ported Game/Assets/Scripts/Sys4PreparedRangeRenderHost.cs','Ported Game/Assets/Scripts/Sys4NativeGraphicsWaitState.cs','Ported Game/Assets/Editor/PreparedConfiguredViewTests.cs','Ported Game/Assets/Editor/NativeConfiguredViewTests.cs','Ported Game/Assets/Editor/NativeConfiguredViewProbe.cs' | ForEach-Object{[ordered]@{path=$_;sha256=(Get-FileHash -LiteralPath $_).Hash}});
        scope='Actual Unity64-bit Mono shared finite normal-result weighted arithmetic and embedded reached scale/translation ownership; prepared synthetic view/VM and numeric window proof; no live window/native-video/FPS acceptance'} |
        ConvertTo-Json -Depth 5 | Set-Content (Join-Path $output 'identity.json')
}



