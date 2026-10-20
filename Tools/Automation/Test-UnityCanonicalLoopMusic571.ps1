param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $output.StartsWith($taskRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Output outside workspace'}
if(Test-Path -LiteralPath $output){throw 'Fresh compiler evidence directory required'}
New-Item -ItemType Directory -Path $output|Out-Null
$version=(Get-Content -LiteralPath 'Ported Game/ProjectSettings/ProjectVersion.txt'|Select-String '^m_EditorVersion: (.+)$').Matches[0].Groups[1].Value
if($version -ne '6000.5.8f1'){throw 'Exact project Unity required'}
$protected=@('Original Translated Game/age.exe','Ported Game/Saves/QUICKSAVE.KPS','Ported Game/Saves/QUICKSAVE.KPS.bak','Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')
$before=@($protected|ForEach-Object{(Get-FileHash -LiteralPath $_).Hash})
$sources=@('Ported Game/Assets/Scripts/Sys4CanonicalBootstrapClient.cs','Ported Game/Assets/Scripts/Sys4CanonicalLoopMusicPreparation.cs','Ported Game/Assets/Scripts/Sys4CanonicalSoundHost.cs','Ported Game/Assets/Scripts/GameSession.cs','Ported Game/Assets/Editor/CanonicalBootstrapPrepare566Probe.cs','Tools/Automation/Test-UnityCanonicalLoopMusic571.ps1')
$pins=@($sources|ForEach-Object{[ordered]@{path=$_;sha256=(Get-FileHash -LiteralPath $_).Hash}})
$latest=($sources|Where-Object{$_.EndsWith('.cs')}|ForEach-Object{(Get-Item -LiteralPath $_).LastWriteTimeUtc}|Sort-Object -Descending|Select-Object -First 1)
$info=[Diagnostics.ProcessStartInfo]::new("C:/Program Files/Unity/Hub/Editor/$version/Editor/Unity.exe")
$info.UseShellExecute=$false;$info.CreateNoWindow=$true
foreach($arg in @('-batchmode','-releaseCodeOptimization','-executeMethod','Kamidori.Editor.CanonicalBootstrapPrepare566Probe.Run','-canonicalPrepare566Artifacts',$output,'-projectPath',(Join-Path $taskRoot 'Ported Game'),'-logFile',(Join-Path $output 'unity.log'))){$info.ArgumentList.Add($arg)}
$status='FAIL';$sw=[Diagnostics.Stopwatch]::StartNew();$exitCode=$null
try{
    $process=[Diagnostics.Process]::Start($info)
    if(-not $process.WaitForExit(300000)){$process.Kill($true);throw 'Owned first-battle loading Unity timeout'}
    $exitCode=$process.ExitCode
    $log=Get-Content -LiteralPath (Join-Path $output 'unity.log') -Raw
    if($exitCode -ne 0 -or $log -match 'error CS[0-9]{4}:|Scripts have compiler errors'){throw 'Unity compile failed; retained full log'}
    $result=Get-Content -Raw -LiteralPath (Join-Path $output 'canonical-prepare-unity566.json')|ConvertFrom-Json
    if($result.status -ne 'PASS'){throw $result.failure}
    if($result.checks -ne 17 -or $result.loopMusicPrepared571 -lt 3){throw 'Shared literal music loading contract not verified'}
    foreach($name in @('Assembly-CSharp.dll','Assembly-CSharp-Editor.dll')){
        $assembly=Get-Item -LiteralPath (Join-Path $taskRoot "Ported Game/Library/ScriptAssemblies/$name")
        if($assembly.LastWriteTimeUtc -lt $latest){throw "Compiler output predates changed source: $name"}
    }
    $status='PASS'
}finally{
    for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $before[$n]){throw 'Protected original/save/player changed'}}
    foreach($s in $pins){if((Get-FileHash -LiteralPath $s.path).Hash -ne $s.sha256){throw 'Compiler source changed during run'}}
    $assemblies=@(foreach($name in @('Assembly-CSharp.dll','Assembly-CSharp-Editor.dll')){
        $path="Ported Game/Library/ScriptAssemblies/$name"
        if(Test-Path -LiteralPath $path){[ordered]@{path=$path;sha256=(Get-FileHash -LiteralPath $path).Hash;lastWriteUtc=(Get-Item -LiteralPath $path).LastWriteTimeUtc.ToString('o')}}
    })
    [ordered]@{status=$status;exit=$exitCode;seconds=$sw.Elapsed.TotalSeconds;unity=$version;sources=$pins;assemblies=$assemblies;protectedPaths=$protected;protectedHashes=$before;scope='Actual Unity guarded first-battle bootstrap: metadata-derived numeric/logical admission before VFS, explicit deferred cold registered sources, same facade in GameSession/native graph, deployed Sound/font/movie/input/window loading and retirement. No Tick, protected scene payload, physical polling or gameplay/performance/native/default acceptance.'}|ConvertTo-Json -Depth 6|Set-Content -LiteralPath (Join-Path $output 'identity.json')
}
"PASS Unity shared bootstrap fixture; $($sw.Elapsed.TotalSeconds) seconds"
