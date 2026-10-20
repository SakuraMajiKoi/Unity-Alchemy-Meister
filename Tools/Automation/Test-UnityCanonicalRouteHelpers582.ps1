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
$sources=@('Ported Game/Assets/Scripts/Sys4CanonicalUnityActivation.cs','Ported Game/Assets/Scripts/Sys4CanonicalUnityView.cs','Ported Game/Assets/Scripts/Sys4CanonicalUnityPresenter.cs','Ported Game/Assets/Scripts/GameSession.cs','Ported Game/Assets/Editor/CanonicalRetirement580Probe.cs','Ported Game/Assets/Editor/CanonicalFirstBattleView572Probe.cs','Tools/Automation/Test-UnityCanonicalRouteHelpers582.ps1')
$sources+=@('Ported Game/Assets/Scripts/DevelopmentFixtures/CanonicalRoutePass570.cs','Ported Game/Assets/Scripts/DevelopmentFixtures/CanonicalRouteDrivers.cs','Ported Game/Assets/Scripts/DevelopmentFixtures/CanonicalFieldBattleRoute.cs','Ported Game/Assets/Editor/CanonicalRouteHelpers582Probe.cs','Ported Game/Assets/Editor/CanonicalSessionUnityProbe.cs','Ported Game/Assets/Editor/CanonicalTitleConfigRoute.cs','Ported Game/Assets/Scripts/Sys4EditorTestVisibility.cs')
$pins=@($sources|ForEach-Object{[ordered]@{path=$_;sha256=(Get-FileHash -LiteralPath $_).Hash}})
$runtimeLatest=($sources|Where-Object{$_.StartsWith('Ported Game/Assets/Scripts/') -and $_.EndsWith('.cs')}|ForEach-Object{(Get-Item -LiteralPath $_).LastWriteTimeUtc}|Sort-Object -Descending|Select-Object -First 1)
$editorLatest=($sources|Where-Object{$_.EndsWith('.cs')}|ForEach-Object{(Get-Item -LiteralPath $_).LastWriteTimeUtc}|Sort-Object -Descending|Select-Object -First 1)
$info=[Diagnostics.ProcessStartInfo]::new("C:/Program Files/Unity/Hub/Editor/$version/Editor/Unity.exe")
$info.UseShellExecute=$false;$info.CreateNoWindow=$true;$info.WindowStyle=[Diagnostics.ProcessWindowStyle]::Hidden
foreach($arg in @('-batchmode','-releaseCodeOptimization','-executeMethod','Kamidori.Editor.CanonicalRouteHelpers582Probe.Run','-canonicalRetirement580Artifacts',$output,'-projectPath',(Join-Path $taskRoot 'Ported Game'),'-logFile',(Join-Path $output 'unity.log'))){$info.ArgumentList.Add($arg)}
$status='FAIL';$sw=[Diagnostics.Stopwatch]::StartNew();$exitCode=$null
try{
    $process=[Diagnostics.Process]::Start($info)
    if(-not $process.WaitForExit(180000)){$process.Kill($true);throw 'Owned compile-only Unity timeout'}
    $exitCode=$process.ExitCode
    $log=Get-Content -LiteralPath (Join-Path $output 'unity.log') -Raw
    if($log -match 'error CS[0-9]{4}:|Scripts have compiler errors'){throw 'Unity compile failed; retained full log'}
    $result=Get-Content -Raw -LiteralPath (Join-Path $output 'canonical-retirement580.json')|ConvertFrom-Json
    if($result.status -ne 'PASS'){throw $result.failure}
    $routeAssembly=Get-Content -Raw -LiteralPath (Join-Path $output 'route-helper-assembly582.json')|ConvertFrom-Json
    if($routeAssembly.status -ne 'PASS' -or $routeAssembly.checks -ne 3 -or $routeAssembly.assembly -ne 'Assembly-CSharp'){throw 'Shared route runtime assembly check failed'}
    if($exitCode -ne 0){throw 'Unity fixture exited nonzero; retained full log'}
    if($result.phases -ne 7 -or $result.updates -ne 12 -or $result.inputs -ne 4 -or $result.publications -ne 4 -or $result.nativeFailureRetirementAttempts -ne 1){throw 'Activation/lifetime contract incomplete'}
    foreach($name in @('Assembly-CSharp.dll','Assembly-CSharp-Editor.dll')){
        $assembly=Get-Item -LiteralPath (Join-Path $taskRoot "Ported Game/Library/ScriptAssemblies/$name")
        $required=if($name -eq 'Assembly-CSharp.dll'){$runtimeLatest}else{$editorLatest}
        if($assembly.LastWriteTimeUtc -lt $required){throw "Compiler output predates its source inputs: $name"}
    }
    $status='PASS'
}finally{
    for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $before[$n]){throw 'Protected original/save/player changed'}}
    foreach($s in $pins){if((Get-FileHash -LiteralPath $s.path).Hash -ne $s.sha256){throw 'Compiler source changed during run'}}
    $assemblies=@(foreach($name in @('Assembly-CSharp.dll','Assembly-CSharp-Editor.dll')){
        $path="Ported Game/Library/ScriptAssemblies/$name"
        if(Test-Path -LiteralPath $path){[ordered]@{path=$path;sha256=(Get-FileHash -LiteralPath $path).Hash;lastWriteUtc=(Get-Item -LiteralPath $path).LastWriteTimeUtc.ToString('o')}}
    })
    [ordered]@{status=$status;exit=$exitCode;seconds=$sw.Elapsed.TotalSeconds;unity=$version;sources=$pins;assemblies=$assemblies;protectedPaths=$protected;protectedHashes=$before;scope='Actual engine Update for canonical view on numeric GameSession and real Unity texture; supplied frame owner. No OnGUI/display/native cadence/bootstrap/production acceptance.'}|ConvertTo-Json -Depth 6|Set-Content -LiteralPath (Join-Path $output 'identity.json')
}
"PASS Unity live clock fixture; $($sw.Elapsed.TotalSeconds) seconds"
