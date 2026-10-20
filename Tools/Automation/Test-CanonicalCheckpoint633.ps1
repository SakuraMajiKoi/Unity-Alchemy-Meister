param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $output.StartsWith((Join-Path $taskRoot 'Tools/Artifacts/Frontend576')+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase) -or (Test-Path -LiteralPath $output)){throw 'Fresh dedicated frontend subtree required'}
New-Item -ItemType Directory -Path $output|Out-Null
$version=(Get-Content -LiteralPath 'Ported Game/ProjectSettings/ProjectVersion.txt'|Select-String '^m_EditorVersion: (.+)$').Matches[0].Groups[1].Value
if($version -ne '6000.5.8f1'){throw 'Exact project editor required'}
$sources=@(Get-ChildItem -LiteralPath 'Ported Game/Assets/Scripts','Ported Game/Assets/Scripts/DevelopmentFixtures','Ported Game/Assets/Editor' -Filter '*.cs' -File|ForEach-Object{[IO.Path]::GetRelativePath($taskRoot,$_.FullName).Replace('\','/')})+@('Tools/Automation/Test-CanonicalCheckpoint633.ps1')
$pins=@($sources|ForEach-Object{[ordered]@{path=$_;sha256=(Get-FileHash -LiteralPath $_).Hash}})
$protected=@('Original Translated Game/age.exe','Ported Game/Saves/QUICKSAVE.KPS','Ported Game/Saves/QUICKSAVE.KPS.bak','Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll','Ported Game/Assets/Scenes/Bootstrap.unity','Ported Game/Packages/manifest.json','Ported Game/Packages/packages-lock.json')+@(Get-ChildItem -LiteralPath 'Ported Game/ProjectSettings' -File|ForEach-Object{[IO.Path]::GetRelativePath($taskRoot,$_.FullName).Replace('\','/')})
$before=@($protected|ForEach-Object{(Get-FileHash -LiteralPath $_).Hash});$stages=@();$status='FAIL';$playerIdentity=$null;$sw=[Diagnostics.Stopwatch]::StartNew()
function Run-Owned([string]$exe,[string[]]$arguments,[int]$timeout,[string]$stage,[int]$expected=0){
 $info=[Diagnostics.ProcessStartInfo]::new($exe);$info.UseShellExecute=$false;$info.CreateNoWindow=$true;$info.WindowStyle=[Diagnostics.ProcessWindowStyle]::Hidden
 foreach($argument in $arguments){$info.ArgumentList.Add($argument)}
 $timer=[Diagnostics.Stopwatch]::StartNew();$owned=[Diagnostics.Process]::Start($info)
 if(-not $owned.WaitForExit($timeout)){$owned.Kill($true);throw "Owned $stage timeout"}
 $script:stages+=@([ordered]@{stage=$stage;pid=$owned.Id;exit=$owned.ExitCode;expected=$expected;seconds=$timer.Elapsed.TotalSeconds})
 if($owned.ExitCode -ne $expected){throw "Owned $stage failed exit$($owned.ExitCode); full diagnostics retained"}
}
try{
 $build=Join-Path $output 'Build/KamidoriPort.exe'
 Run-Owned "C:/Program Files/Unity/Hub/Editor/$version/Editor/Unity.exe" @('-batchmode','-quit','-releaseCodeOptimization','-projectPath',(Join-Path $taskRoot 'Ported Game'),'-executeMethod','Kamidori.Editor.CanonicalFrontend576Build.Build','-canonicalFrontend576Build',$build,'-logFile',(Join-Path $output 'build.log')) 360000 'build'
 $assembly=Join-Path $output 'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll'
 if(-not (Test-Path -LiteralPath $build) -or -not (Test-Path -LiteralPath $assembly)){throw 'Successful fresh output missing'}
 $latest=($sources|Where-Object{$_.StartsWith('Ported Game/Assets/Scripts/')}|ForEach-Object{(Get-Item -LiteralPath $_).LastWriteTimeUtc}|Sort-Object -Descending|Select-Object -First 1)
 if((Get-Item -LiteralPath $assembly).LastWriteTimeUtc -lt $latest){throw 'Player output predates runtime source'}
 $playerIdentity=[ordered]@{executableSha256=(Get-FileHash -LiteralPath $build).Hash;assemblySha256=(Get-FileHash -LiteralPath $assembly).Hash}
 foreach($mode in @('normal','interactive632','checkpoint633','factory-failure','missing-provider','update-failure')){
  $case=Join-Path $output $mode;New-Item -ItemType Directory -Path $case|Out-Null
  $actual=if($mode -in @('interactive632','checkpoint633')){'normal'}else{$mode}
  $playerArgs=@('-batchmode','-logFile',(Join-Path $case 'Player.log'),'--canonical-frontend576-probe','--canonical-frontend576-artifacts',$case,'--canonical-frontend576-mode',$actual)
  if($mode -eq 'interactive632'){$playerArgs+='--canonical-interactive632'}
  if($mode -eq 'checkpoint633'){$playerArgs+='--canonical-checkpoint633'}
  Run-Owned $build $playerArgs 45000 $mode $(if($mode -eq 'update-failure'){1}else{0})
  $report=Get-Content -LiteralPath (Join-Path $case 'canonical-frontend576.json') -Raw|ConvertFrom-Json
  if($mode -eq 'update-failure'){
   if($report.status -ne 'FAIL' -or -not $report.failure.Contains('EXPECTED owned in-player update failure581') -or -not $report.failureCleanupCompleted -or $report.cleanupFailure -ne '' -or $report.attempts -ne 1 -or $report.lastUpdateFailed -ne $true){throw 'Expected update failure/retirement diagnostic differs'}
  }elseif($report.status -ne 'PASS' -or -not $report.selected -or $report.legacyOwners){throw "Frontend $mode failed"}
  if($mode -in @('normal','interactive632','checkpoint633')){
   if($report.updates -ne 3 -or $report.inputs -ne 1 -or $report.publications -ne 1 -or $report.retirements -ne 1 -or $report.clients -ne 1 -or $report.borrowed -ne 1 -or $report.interactive632 -ne ($mode -eq 'interactive632')){throw 'Numeric continuation/input/lifetime/retirement contract differs'}
  }
  if($mode -eq 'checkpoint633' -and (-not $report.savedStateValidated633 -or -not $report.checkpoint633 -or $report.savedStateRestoreMs633 -le 0)){throw 'Selected-state Unity restoration/admission contract failed'}
  if((Get-FileHash -LiteralPath $build).Hash -ne $playerIdentity.executableSha256 -or (Get-FileHash -LiteralPath $assembly).Hash -ne $playerIdentity.assemblySha256){throw 'Built identity changed'}
 }
 $status='PASS'
}finally{
 $violations=@();for($index=0;$index -lt $protected.Count;$index++){if((Get-FileHash -LiteralPath $protected[$index]).Hash -ne $before[$index]){$violations+=@($protected[$index])}}
 foreach($pin in $pins){if((Get-FileHash -LiteralPath $pin.path).Hash -ne $pin.sha256){$violations+=@($pin.path)}}
 if($violations.Count){$status='FAIL'}
 [ordered]@{status=$status;seconds=$sw.Elapsed.TotalSeconds;unity=$version;sources=$pins;protectedPaths=$protected;protectedHashes=$before;violations=$violations;player=$playerIdentity;stages=$stages;scope='633 actual selected workspace state read/restore and content-root resolution, then632 actual Unity numeric frontend owner, prerun interactive lifetime beyond diagnostic cap1, per-Update input sampling through two budget continuations, existing failure/cleanup guards. No original assets, map/new-game replay, physical input hook, restored canonical state, user build or gameplay/native/performance acceptance. Automated fixture alone exits; production PrepareLive has no diagnostic pass deadline.'}|ConvertTo-Json -Depth 7|Set-Content -LiteralPath (Join-Path $output 'identity.json') -Encoding utf8
 if($violations.Count){throw ('Frozen/protected identities changed: '+($violations -join ', '))}
}
'PASS focused Unity interactive632 infrastructure and frontend guards'
