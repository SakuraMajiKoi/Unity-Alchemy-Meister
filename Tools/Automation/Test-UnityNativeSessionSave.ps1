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
$method='Kamidori.Editor.NativeSessionSaveProbe.Run'
$info=[Diagnostics.ProcessStartInfo]::new($editor)
$info.UseShellExecute=$false;$info.CreateNoWindow=$true
foreach($arg in @('-batchmode','-quit','-projectPath',(Join-Path $taskRoot 'Ported Game'),'-executeMethod',$method,'-nativeSessionArtifacts',$output,'-logFile',(Join-Path $output 'unity.log'))){$info.ArgumentList.Add($arg)}
$status='FAIL'
try{
    $process=[Diagnostics.Process]::Start($info)
    if(-not $process.WaitForExit(300000)){$process.Kill($true);throw 'Owned Unity snapshot probe timeout'}
    if($process.ExitCode -ne 0){throw 'Unity snapshot probe failed; inspect retained log'}
    $report=Get-Content -Raw -LiteralPath (Join-Path $output 'native-session-save-tests.json') | ConvertFrom-Json
    if($report.status -ne 'PASS' -or $report.checks -lt 203 -or $report.clockObservations -lt 8 -or $report.savePaths.Count -ne 2){throw 'Incomplete native session replay proof'}
    $status='PASS'
    "PASS: $($report.checks) Unity64 native activation/save/replay checks; protected files unchanged."
}finally{
    for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $before[$n]){throw 'Protected original/checkpoint/player changed'}}
    [ordered]@{status=$status;unityVersion='6000.5.8f1';protectedPaths=$protected;protectedHashes=$before;
        sources=@('Ported Game/Assets/Scripts/Sys4NativeConfiguredViewPrefix.cs','Ported Game/Assets/Editor/NativeConfiguredViewPrefixTests.cs','Ported Game/Assets/Editor/NativeSessionSaveTests.cs','Ported Game/Assets/Scripts/Sys4Vm.cs','Ported Game/Assets/Scripts/Sys4TimerState.cs','Ported Game/Assets/Scripts/GameSession.cs','Ported Game/Assets/Scripts/WorkspaceSaveService.cs','Ported Game/Assets/Scripts/WorkspaceNativePresentationPolicy.cs','Ported Game/Assets/Scripts/WorkspaceHostClockJournal.cs','Ported Game/Assets/Editor/NativeSessionSaveTests.cs','Ported Game/Assets/Editor/NativeSessionSaveProbe.cs' | ForEach-Object{[ordered]@{path=$_;sha256=(Get-FileHash -LiteralPath $_).Hash}});
        scope='Actual Unity64-bit Mono version5 session activation/fresh replay with strict non-rendering synthetic host; no production presentation/native-video/gameplay FPS acceptance'} |
        ConvertTo-Json -Depth 5 | Set-Content (Join-Path $output 'identity.json')
}
