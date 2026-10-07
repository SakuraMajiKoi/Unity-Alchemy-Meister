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
$method='Kamidori.Editor.NativeMovieWaitRuntimeProbe.Run'
$info=[Diagnostics.ProcessStartInfo]::new($editor)
$info.UseShellExecute=$false;$info.CreateNoWindow=$true
foreach($arg in @('-batchmode','-quit','-projectPath',(Join-Path $taskRoot 'Ported Game'),'-executeMethod',$method,'-nativeMovieArtifacts',$output,'-logFile',(Join-Path $output 'unity.log'))){$info.ArgumentList.Add($arg)}
$status='FAIL'
try{
    $process=[Diagnostics.Process]::Start($info)
    if(-not $process.WaitForExit(300000)){$process.Kill($true);throw 'Owned Unity snapshot probe timeout'}
    if($process.ExitCode -ne 0){throw 'Unity snapshot probe failed; inspect retained log'}
    $report=Get-Content -Raw -LiteralPath (Join-Path $output 'native-movie-wait-runtime-tests.json') | ConvertFrom-Json
    if($report.status -ne 'PASS' -or $report.RunCount -ne 3 -or $report.EofCount -ne 3 -or $report.PublishedFrameCount -lt 1){throw 'Incomplete native session replay proof'}
    $status='PASS'
    "PASS: $($report.checks) Unity64 native movie wait/effect checks; protected files unchanged."
}finally{
    for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $before[$n]){throw 'Protected original/checkpoint/player changed'}}
    [ordered]@{status=$status;unityVersion='6000.5.8f1';protectedPaths=$protected;protectedHashes=$before;
        sources=@('Ported Game/Assets/Scripts/Sys4Vm.cs','Ported Game/Assets/Scripts/Sys4TimerState.cs','Ported Game/Assets/Scripts/GameSession.cs','Ported Game/Assets/Scripts/WorkspaceSaveService.cs','Ported Game/Assets/Scripts/WorkspaceNativePresentationPolicy.cs','Ported Game/Assets/Scripts/WorkspaceHostClockJournal.cs','Ported Game/Assets/Editor/NativeMovieWaitRuntimeTests.cs','Ported Game/Assets/Editor/NativeMovieWaitRuntimeProbe.cs' | ForEach-Object{[ordered]@{path=$_;sha256=(Get-FileHash -LiteralPath $_).Hash}});
        scope='Actual Unity64-bit Mono owned x86 KMB4 muted movie wait and ascending forced effect completion; no production presentation/native-video/gameplay FPS acceptance'} |
        ConvertTo-Json -Depth 5 | Set-Content (Join-Path $output 'identity.json')
}
