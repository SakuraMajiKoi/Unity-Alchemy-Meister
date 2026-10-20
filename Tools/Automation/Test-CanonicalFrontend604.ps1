param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $output.StartsWith((Join-Path $taskRoot 'Tools/Artifacts/Frontend576')+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase) -or (Test-Path -LiteralPath $output)){throw 'Fresh dedicated frontend test subtree required'}
New-Item -ItemType Directory -Path $output|Out-Null
$version=(Get-Content 'Ported Game/ProjectSettings/ProjectVersion.txt'|Select-String '^m_EditorVersion: (.+)$').Matches[0].Groups[1].Value
if($version -ne '6000.5.8f1'){throw 'Exact project editor required'}
$sources=@(Get-ChildItem -LiteralPath 'Ported Game/Assets/Scripts','Ported Game/Assets/Scripts/DevelopmentFixtures','Ported Game/Assets/Editor' -Filter '*.cs' -File|ForEach-Object{[IO.Path]::GetRelativePath($taskRoot,$_.FullName).Replace('\','/')})+@('Tools/Automation/Test-CanonicalFrontend604.ps1')
$pins=@($sources|ForEach-Object{[ordered]@{path=$_;sha256=(Get-FileHash -LiteralPath $_).Hash}})
$protected=@('Original Translated Game/age.exe','Ported Game/Saves/QUICKSAVE.KPS','Ported Game/Saves/QUICKSAVE.KPS.bak','Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll','Ported Game/Assets/Scenes/Bootstrap.unity','Ported Game/Packages/manifest.json','Ported Game/Packages/packages-lock.json')+@(Get-ChildItem -LiteralPath 'Ported Game/ProjectSettings' -File|ForEach-Object{[IO.Path]::GetRelativePath($taskRoot,$_.FullName).Replace('\','/')})
$before=@($protected|ForEach-Object{(Get-FileHash -LiteralPath $_).Hash})
$build=Join-Path $output 'Build/KamidoriPort.exe'
$status='FAIL';$sw=[Diagnostics.Stopwatch]::StartNew();$stages=@();$playerIdentity=$null
function Run-Owned([string]$executable,[string[]]$arguments,[int]$timeout,[string]$name,[int]$expectedExit=0){
    $info=[Diagnostics.ProcessStartInfo]::new($executable);$info.UseShellExecute=$false;$info.CreateNoWindow=$true;$info.WindowStyle=[Diagnostics.ProcessWindowStyle]::Hidden
    foreach($argument in $arguments){$info.ArgumentList.Add($argument)}
    $started=[Diagnostics.Stopwatch]::StartNew();$owned=[Diagnostics.Process]::Start($info)
    if(-not $owned.WaitForExit($timeout)){$owned.Kill($true);throw "Owned $name timeout"}
    $script:stages+=@([ordered]@{name=$name;exit=$owned.ExitCode;seconds=$started.Elapsed.TotalSeconds;pid=$owned.Id;expectedExit=$expectedExit})
    if($owned.ExitCode -ne $expectedExit){throw "Owned $name failed: exit$($owned.ExitCode); full log retained"}
}
try{
    Run-Owned "C:/Program Files/Unity/Hub/Editor/$version/Editor/Unity.exe" @('-batchmode','-quit','-releaseCodeOptimization','-projectPath',(Join-Path $taskRoot 'Ported Game'),'-executeMethod','Kamidori.Editor.CanonicalFrontend576Build.Build','-canonicalFrontend576Build',$build,'-logFile',(Join-Path $output 'build.log')) 360000 'build'
    $assembly=Join-Path $output 'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll'
    if(-not (Test-Path -LiteralPath $build) -or -not (Test-Path -LiteralPath $assembly)){throw 'Successful fresh player output missing'}
    $latest=($sources|Where-Object{$_.StartsWith('Ported Game/Assets/Scripts/') -and $_.EndsWith('.cs')}|ForEach-Object{(Get-Item -LiteralPath $_).LastWriteTimeUtc}|Sort-Object -Descending|Select-Object -First 1)
    if((Get-Item -LiteralPath $assembly).LastWriteTimeUtc -lt $latest){throw 'Player output predates runtime source'}
    $playerIdentity=[ordered]@{executableSha256=(Get-FileHash -LiteralPath $build).Hash;assemblySha256=(Get-FileHash -LiteralPath $assembly).Hash;assemblyWriteUtc=(Get-Item -LiteralPath $assembly).LastWriteTimeUtc.ToString('o')}
    foreach($mode in @('normal','factory-failure','missing-provider','update-failure','native-observer-failure','native-firstbattle-bootstrap')){
        $case=Join-Path $output $mode;New-Item -ItemType Directory -Path $case|Out-Null
        Run-Owned $build @('-batchmode','-logFile',(Join-Path $case 'Player.log'),'--canonical-frontend576-probe','--canonical-frontend576-artifacts',$case,'--canonical-frontend576-mode',$mode) $(if($mode -eq 'native-firstbattle-bootstrap'){300000}else{45000}) $mode $(if($mode -in @('update-failure','native-observer-failure')){1}else{0})
        $report=Get-Content -LiteralPath (Join-Path $case 'canonical-frontend576.json') -Raw|ConvertFrom-Json
        if($mode -in @('native-observer-failure','native-firstbattle-bootstrap')){
            foreach($leaf in @('native-scenarios596.json','native-allocation-deltas596.json','native-staged-inputs596.json','native-battle-preparation599.json','native-cold-music604.json')){
                $numeric=Join-Path $case $leaf
                if(-not (Test-Path -LiteralPath $numeric)){throw "Missing numeric diagnostic $leaf"}
                $null=Get-Content -LiteralPath $numeric -Raw|ConvertFrom-Json
            }
        }
        $expectedFactories=if($mode -eq 'missing-provider'){0}else{1}
        if($mode -eq 'update-failure'){
            if($report.status -ne 'FAIL' -or -not $report.failure.Contains('EXPECTED owned in-player update failure581') -or -not $report.stateObserved -or -not $report.countersObserved -or -not $report.failureRetirementAttempted -or -not $report.failureCleanupCompleted -or $report.cleanupFailure -ne '' -or $report.activeGameAfterRetirement -ne $false -or $report.terminalStatus -ne 'failed-before-tick' -or $report.attempts -ne 1 -or $report.inputOrdinal -ne 1 -or $report.lastUpdateFailed -ne $true -or $report.updates -ne 0 -or $report.inputs -ne 1 -or $report.publications -ne 0 -or $report.retirements -ne 1 -or $report.clients -ne 1 -or $report.borrowed -ne 1 -or -not $report.selected -or $report.legacyOwners){throw 'Expected synthetic update failure did not retain actual counters and one-shot cleanup'}
        }elseif($mode -eq 'native-observer-failure'){
            if($report.status -ne 'FAIL' -or $report.routeFailure -ne 'EXPECTED native observer failure589 after completed native Update' -or -not $report.failureJournalAttempted -or -not $report.failureJournalWritten -or $report.failureJournalFailure -ne '' -or -not $report.nativeRetired -or -not $report.failureRetirementAttempted -or -not $report.failureCleanupCompleted -or $report.cleanupFailure -ne '' -or $report.activeGameAfterRetirement -ne $false -or $report.attempts -ne 1 -or $report.observations -ne 1 -or $report.updates -ne 1 -or $report.inputs -ne 1 -or $report.inputOrdinal -ne 1 -or $report.inputCaptures -ne 1 -or $report.publications -ne 1 -or $report.borrowed -ne 1 -or $report.lastUpdateFailed -ne $true){throw 'Focused native observer failure/journal/retirement contract failed'}
            if(-not (Test-Path -LiteralPath (Join-Path $case 'native-clock-failure589.bin')) -or (Get-Item -LiteralPath (Join-Path $case 'native-clock-failure589.bin')).Length -le 0){throw 'Native failure journal missing'}
        }elseif($report.status -ne 'PASS' -or -not $report.selected -or $report.legacyOwners -or $report.factories -ne $expectedFactories){throw "Frontend $mode contract failed"}
        if($mode -eq 'normal' -and ($report.updates -ne 3 -or $report.inputs -ne 1 -or $report.publications -ne 1 -or $report.retirements -ne 1 -or $report.clients -ne 1 -or $report.borrowed -ne 1)){throw 'Normal canonical frontend owner counts differ'}
        if((Get-FileHash -LiteralPath $assembly).Hash -ne $playerIdentity.assemblySha256 -or (Get-FileHash -LiteralPath $build).Hash -ne $playerIdentity.executableSha256){throw 'Built player identity changed during run'}
    }
    $status='PASS'
}finally{
    $violations=@()
    for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $before[$n]){$violations+=@($protected[$n])}}
    foreach($pin in $pins){if((Get-FileHash -LiteralPath $pin.path).Hash -ne $pin.sha256){$violations+=@($pin.path)}}
    if($violations.Count -gt 0){$status='FAIL'}
    [ordered]@{status=$status;seconds=$sw.Elapsed.TotalSeconds;unity=$version;sources=$pins;protectedPaths=$protected;protectedHashes=$before;violations=$violations;player=$playerIdentity;stages=$stages;scope='604bounded FirstBattle cold bootstrap integration of603shared FIELD music candidates and loop task cache, plus compilation of601pure unused input component; stops after firstLOGOpublication and joined retirement, no battle route. Numeric cold aggregate candidates/readiness at ordinal0, no per-ID readiness inference. Existing guarded VFS/pools/concurrency/readiness/retirement; numeric entry/source/prepared-ahead metrics, explicit unmeasured music subcost, no extra VM clock sampling. No full replay proof. Retained firstBUNKI readiness and596scenario/allocation/staged diagnostics, explicit1mhost diagnostic cap; corrected release-callback guard plus focused native failure journal/readback/once-retirement before actual composed587firstbattle frontend through canonical startup/Start/fade/messages/AIM/FIELD/battle/reward/FIELD64 with same VM/session/native input/Creator/Keys. Real muted Sound/owned hidden fixture window. All native/default/save/manual gates open; outer20min owned player bound, old battle2700sactiveadmin deadline, coldsetup separate and explicit1mhost ceiling for fullroute, older200kprofiles unchanged; synthetic failure checked before fullprofile; raw33ms unchanged'}|ConvertTo-Json -Depth 7|Set-Content -LiteralPath (Join-Path $output 'identity.json')
    if($violations.Count -gt 0){throw ('Frozen/protected sources/settings changed: '+($violations -join ', '))}
}
"PASS isolated frontend selection player; $($sw.Elapsed.TotalSeconds) seconds"



