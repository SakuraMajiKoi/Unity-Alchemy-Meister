param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop';$taskRoot=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $output.StartsWith($taskRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Output outside workspace'}
if(Test-Path -LiteralPath $output){throw 'Fresh evidence directory required'}
New-Item -ItemType Directory -Path $output|Out-Null
$version=(Get-Content -LiteralPath 'Ported Game/ProjectSettings/ProjectVersion.txt'|Select-String '^m_EditorVersion: (.+)$').Matches[0].Groups[1].Value
if($version -ne '6000.5.8f1'){throw 'Exact project Unity required'}
$protected=@('Original Translated Game/age.exe','Ported Game/Saves/QUICKSAVE.KPS','Ported Game/Saves/QUICKSAVE.KPS.bak','Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')
$before=@($protected|ForEach-Object{(Get-FileHash -LiteralPath $_).Hash})
$sources=@(Get-ChildItem -LiteralPath 'Ported Game/Assets/Scripts','Ported Game/Assets/Editor' -Filter '*.cs' -File|ForEach-Object{[IO.Path]::GetRelativePath($taskRoot,$_.FullName)})
$sources+='Tools/Automation/Test-UnityCanonicalFirstBattleView572.ps1'
$pins=@($sources|ForEach-Object{[ordered]@{path=$_;sha256=(Get-FileHash -LiteralPath $_).Hash}})
foreach($pin in $pins){$copy=Join-Path (Join-Path $output 'Sources') $pin.path;New-Item -ItemType Directory -Path ([IO.Path]::GetDirectoryName($copy)) -Force|Out-Null;Copy-Item -LiteralPath $pin.path -Destination $copy}
$info=[Diagnostics.ProcessStartInfo]::new("C:/Program Files/Unity/Hub/Editor/$version/Editor/Unity.exe")
$info.UseShellExecute=$false;$info.CreateNoWindow=$true
foreach($arg in @('-batchmode','-releaseCodeOptimization','-executeMethod','Kamidori.Editor.CanonicalFirstBattleView572Probe.Run','-canonicalView572Artifacts',$output,'-projectPath',(Join-Path $taskRoot 'Ported Game'),'-logFile',(Join-Path $output 'unity.log'))){$info.ArgumentList.Add($arg)}
$status='FAIL';$sw=[Diagnostics.Stopwatch]::StartNew();$exitCode=$null
try{
    $process=[Diagnostics.Process]::Start($info)
    if(-not $process.WaitForExit(360000)){$process.Kill($true);throw 'Owned full-profile view fixture deadline'}
    $exitCode=$process.ExitCode;$log=Get-Content -Raw -LiteralPath (Join-Path $output 'unity.log')
    if($log -match 'error CS[0-9]{4}:|Scripts have compiler errors'){throw 'Unity compiler failure; full log retained'}
    $result=Get-Content -Raw -LiteralPath (Join-Path $output 'canonical-first-battle-view572.json')|ConvertFrom-Json
    if($result.status -ne 'PASS' -or $exitCode -ne 0){throw "Full-profile view fixture failed: $($result.failure)"}
    if(-not $result.functional -or -not $result.retired){throw 'View functional or joined retirement proof absent'}
    $status='PASS'
}finally{
    for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $before[$n]){throw 'Protected original/save/player changed'}}
    foreach($pin in $pins){if((Get-FileHash -LiteralPath $pin.path).Hash -ne $pin.sha256){throw 'Run source changed'}}
    $assemblies=@(foreach($name in @('Assembly-CSharp.dll','Assembly-CSharp-Editor.dll')){
        $path="Ported Game/Library/ScriptAssemblies/$name"
        if(Test-Path -LiteralPath $path){[ordered]@{path=$path;sha256=(Get-FileHash -LiteralPath $path).Hash;lastWriteUtc=(Get-Item -LiteralPath $path).LastWriteTimeUtc.ToString('o')}}
    })
    [ordered]@{status=$status;exit=$exitCode;seconds=$sw.Elapsed.TotalSeconds;unity=$version;sources=$pins;assemblies=$assemblies;protectedPaths=$protected;protectedHashes=$before;scope='572 same guarded FirstBattle graph/Sound/native clock/deployed helpers through actual engine Update to TITLE idle/item0hover, exact owned texture and joined retirement; no selected entry or OnGUI/player/default/physical/audible/native/save acceptance. Raw33ms gate remains binding; all over-target updates retained.'}|ConvertTo-Json -Depth 6|Set-Content -LiteralPath (Join-Path $output 'identity.json')
}
"PASS actual full-profile canonical view fixture; $($sw.Elapsed.TotalSeconds) seconds"
