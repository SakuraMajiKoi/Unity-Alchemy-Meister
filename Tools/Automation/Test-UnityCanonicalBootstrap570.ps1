param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $output.StartsWith($taskRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Output outside workspace'}
if(Test-Path -LiteralPath $output){throw 'Fresh evidence directory required'}
New-Item -ItemType Directory -Path $output | Out-Null
$version=(Get-Content -LiteralPath 'Ported Game/ProjectSettings/ProjectVersion.txt'|Select-String '^m_EditorVersion: (.+)$').Matches[0].Groups[1].Value
if($version -ne '6000.5.8f1'){throw 'Exact project editor required'}
$protected=@('Original Translated Game/age.exe','Ported Game/Saves/QUICKSAVE.KPS','Ported Game/Saves/QUICKSAVE.KPS.bak','Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')
$before=@($protected|ForEach-Object{(Get-FileHash -LiteralPath $_).Hash})
$sources=@(Get-ChildItem -LiteralPath 'Ported Game/Assets/Scripts','Ported Game/Assets/Editor' -Filter '*.cs' -File|ForEach-Object{[IO.Path]::GetRelativePath($taskRoot,$_.FullName)})
$sources+=@('Tools/Automation/Test-UnityCanonicalBootstrap570.ps1','Ported Game/Assets/StreamingAssets/CanonicalRuntime/Win32/movie_graph_probe.exe','Ported Game/Assets/StreamingAssets/CanonicalRuntime/Win32/kamidori_ogg_codec_worker489.exe','Ported Game/Assets/StreamingAssets/CanonicalRuntime/Win32/ogg_codec_candidate382.dll')
$pins=@($sources|ForEach-Object{[ordered]@{path=$_;sha256=(Get-FileHash -LiteralPath $_).Hash}})
foreach($pin in $pins){$copy=Join-Path (Join-Path $output 'Sources') $pin.path;New-Item -ItemType Directory -Path ([IO.Path]::GetDirectoryName($copy)) -Force|Out-Null;Copy-Item -LiteralPath $pin.path -Destination $copy}
$info=[Diagnostics.ProcessStartInfo]::new("C:/Program Files/Unity/Hub/Editor/$version/Editor/Unity.exe")
$info.UseShellExecute=$false;$info.CreateNoWindow=$true
foreach($arg in @('-batchmode','-releaseCodeOptimization','-projectPath',(Join-Path $taskRoot 'Ported Game'),'-executeMethod','Kamidori.Editor.CanonicalSessionUnityProbe.Run','-canonicalSessionArtifacts',$output,'-canonicalSessionProfile','battle','-canonicalSessionBootstrap570','-logFile',(Join-Path $output 'unity.log'))){$info.ArgumentList.Add($arg)}
$status='FAIL';$exitCode=$null;$sw=[Diagnostics.Stopwatch]::StartNew()
try{
    $process=[Diagnostics.Process]::Start($info)
    # Administrative owned-process deadline, not authored game timing.
    if(-not $process.WaitForExit(1200000)){$process.Kill($true);throw 'Owned shared-bootstrap route exceeded 20-minute administrative deadline'}
    $exitCode=$process.ExitCode
    $log=Get-Content -Raw -LiteralPath (Join-Path $output 'unity.log')
    if($log -match 'error CS[0-9]{4}:|Scripts have compiler errors'){throw 'Unity compilation failed; retained full diagnostic log'}
    $report=Get-Content -Raw -LiteralPath (Join-Path $output 'canonical-session533.json')|ConvertFrom-Json
    if($exitCode -ne 0 -or $report.status -ne 'PASS'){throw "Shared-bootstrap route failed (exit $exitCode): $($report.failure)"}
    if(-not $report.sharedBootstrap570 -or -not $report.gameSessionSameVm -or $report.fieldReturnPass -le $report.battlePass -or $report.battlePass -lt 0){throw 'Functional shared first-battle route not proved'}
    if(-not (Test-Path -LiteralPath (Join-Path $output 'shared-bootstrap-retirement570.json'))){throw 'Shared retirement proof absent'}
    $status='PASS'
}finally{
    for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $before[$n]){throw 'Protected original/save/player changed'}}
    foreach($pin in $pins){if((Get-FileHash -LiteralPath $pin.path).Hash -ne $pin.sha256){throw 'Run source changed'}}
    $assemblies=@(foreach($name in @('Assembly-CSharp.dll','Assembly-CSharp-Editor.dll')){
        $path="Ported Game/Library/ScriptAssemblies/$name"
        if(Test-Path -LiteralPath $path){[ordered]@{path=$path;sha256=(Get-FileHash -LiteralPath $path).Hash;lastWriteUtc=(Get-Item -LiteralPath $path).LastWriteTimeUtc.ToString('o')}}
    })
    [ordered]@{status=$status;exit=$exitCode;seconds=$sw.Elapsed.TotalSeconds;unity=$version;sources=$pins;assemblies=$assemblies;protectedPaths=$protected;protectedHashes=$before;scope='570 one meaningful shared guarded bootstrap/GameSession first-battle Editor route integration; actual constructor/native clock/catalog and deployed helpers, deterministic input and muted hidden Sound. Existing exact native/timing/frame gates remain; no player/default/OnGUI/physical/audio/save/native acceptance.'}|ConvertTo-Json -Depth 6|Set-Content -LiteralPath (Join-Path $output 'identity.json')
}
"PASS shared first-battle GameSession integration; $($sw.Elapsed.TotalSeconds) seconds"
