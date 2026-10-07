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
$info=[Diagnostics.ProcessStartInfo]::new($editor)
$info.UseShellExecute=$false;$info.CreateNoWindow=$true
foreach($arg in @('-batchmode','-quit','-projectPath',(Join-Path $taskRoot 'Ported Game'),'-executeMethod','Kamidori.Editor.NativeTargetSnapshotProbe.Run','-targetSnapshotArtifacts',$output,'-logFile',(Join-Path $output 'unity.log'))){$info.ArgumentList.Add($arg)}
$status='FAIL'
try{
    $process=[Diagnostics.Process]::Start($info)
    if(-not $process.WaitForExit(300000)){$process.Kill($true);throw 'Owned Unity snapshot probe timeout'}
    if($process.ExitCode -ne 0){throw 'Unity snapshot probe failed; inspect retained log'}
    $report=Get-Content -Raw -LiteralPath (Join-Path $output 'unity-target-snapshot.json') | ConvertFrom-Json
    if($report.status -ne 'PASS' -or $report.frames -ne 97 -or $report.compositions -ne 104 -or $report.checks -ne 7){throw 'Incomplete snapshot composition evidence'}
    for($i=0;$i -lt 97;$i++){
        $input=Join-Path $taskRoot "Tools/Artifacts/CombatC3Animated/NativeIncrementalTargets183Physical/x86/repeat-0/range-native-$i.rgba"
        if((Get-FileHash -LiteralPath $input).Hash -ne $report.sourceOutputHashes[$i]){throw 'Unity source output identity differs'}
    }
    $status='PASS'
    "PASS: $($report.compositions) Unity compositions/$($report.pixelComparisons) pixels; immutable target/crop/cache/commit ownership."
}finally{
    for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $before[$n]){throw 'Protected original/checkpoint/player changed'}}
    [ordered]@{status=$status;unityVersion='6000.5.8f1';protectedPaths=$protected;protectedHashes=$before;
        sources=@('Ported Game/Assets/Scripts/Sys4RenderState.cs','Ported Game/Assets/Scripts/Sys4NativeTargetPixelBank.cs','Ported Game/Assets/Scripts/Sys4RenderPreview.cs','Ported Game/Assets/Editor/NativeTargetSnapshotProbe.cs' | ForEach-Object{[ordered]@{path=$_;sha256=(Get-FileHash -LiteralPath $_).Hash}});
        scope='Actual Unity Editor composition/Texture2D upload, approved static gauge output and controlled ownership payloads; no production manager, video animation timing or gameplay FPS acceptance'} |
        ConvertTo-Json -Depth 5 | Set-Content (Join-Path $output 'identity.json')
}
