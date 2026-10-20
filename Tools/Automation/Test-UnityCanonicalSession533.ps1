param([Parameter(Mandatory=$true)][string]$ArtifactDirectory,[ValidateSet('logo','op','title','gamestart','field','battle','battlecancel','config','battleoff')][string]$Profile='logo',[switch]$WarmJit,[switch]$VerifyCache,[switch]$Attribution,[switch]$ReleaseCode,[switch]$BattleCapture,[switch]$AttributionTap,[switch]$SoundLoadTrace,[switch]$GameSessionClient,[switch]$InputFixture556,[switch]$Frontend557,[switch]$LiveCatalog560)
# Milestone 533 first step: Unity editor batchmode builds the canonical session and drives it from EditorApplication.update to LOGO modal EOF
# (Ported Game/Assets/Editor/CanonicalSessionUnityProbe.cs). No -quit: the driver exits the editor itself when the loop ends.
$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $output.StartsWith($taskRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Evidence outside workspace'}
if(Test-Path -LiteralPath $output){throw 'Requires a fresh evidence directory'}
New-Item -ItemType Directory -Path $output | Out-Null
$protected=@('Original Translated Game/age.exe','Ported Game/Saves/QUICKSAVE.KPS','Ported Game/Saves/QUICKSAVE.KPS.bak','Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')
$before=@($protected | ForEach-Object {(Get-FileHash -LiteralPath $_).Hash})
$version=(Get-Content -LiteralPath 'Ported Game/ProjectSettings/ProjectVersion.txt' | Select-String '^m_EditorVersion: (.+)$').Matches[0].Groups[1].Value
if($version -ne '6000.5.8f1'){throw "Unexpected project editor version $version"}
$editor="C:/Program Files/Unity/Hub/Editor/$version/Editor/Unity.exe"
if(-not (Test-Path -LiteralPath $editor)){throw 'Pinned Unity editor unavailable'}
$info=[Diagnostics.ProcessStartInfo]::new($editor)
$info.UseShellExecute=$false;$info.CreateNoWindow=$true
foreach($arg in @('-batchmode','-projectPath',(Join-Path $taskRoot 'Ported Game'),'-executeMethod','Kamidori.Editor.CanonicalSessionUnityProbe.Run','-canonicalSessionArtifacts',$output,'-canonicalSessionProfile',$Profile,'-logFile',(Join-Path $output 'unity.log'))){$info.ArgumentList.Add($arg)}
if($WarmJit){$info.ArgumentList.Add('-canonicalSessionWarmJit')}
if($VerifyCache){$info.ArgumentList.Add('-canonicalSessionVerifyCache')}
if($Attribution){$info.ArgumentList.Add('-canonicalSessionAttribution')}
if($AttributionTap){$info.ArgumentList.Add('-canonicalSessionAttributionTap')}
if($SoundLoadTrace){$info.ArgumentList.Add('-canonicalSessionSoundLoadTrace')}
if($GameSessionClient){if($Profile -ne 'logo'){throw 'Initial GameSession client fixture is LOGO only'};$info.ArgumentList.Add('-canonicalSessionGameSessionClient')}
if($InputFixture556){if(-not $GameSessionClient){throw 'Input fixture requires GameSession client'};$info.ArgumentList.Add('-canonicalSessionInputFixture556')}
if($Frontend557){if(-not $GameSessionClient){throw 'Frontend fixture requires GameSession client'};$info.ArgumentList.Add('-canonicalSessionFrontend557')}
if($LiveCatalog560){$info.ArgumentList.Add('-canonicalSessionLiveCatalog560')}
if($ReleaseCode){$info.ArgumentList.Add('-releaseCodeOptimization')}
if($BattleCapture){if($Profile -notin 'battle','battleoff'){throw 'BattleCapture requires the battle or battleoff profile'};$info.ArgumentList.Add('-canonicalSessionBattleCapture')}
$status='FAIL';$sw=[Diagnostics.Stopwatch]::StartNew()
try{
    $process=[Diagnostics.Process]::Start($info)
    $limit=if($Profile -in 'battle','battlecancel','battleoff'){3000000}elseif($Profile -eq 'field'){900000}else{300000};if(-not $process.WaitForExit($limit)){$process.Kill($true);throw 'Owned Unity canonical session driver timeout'}
    $reportPath=Join-Path $output 'canonical-session533.json'
    if(-not (Test-Path -LiteralPath $reportPath)){throw "No driver report (exit $($process.ExitCode)); inspect retained log"}
    $report=Get-Content -Raw -LiteralPath $reportPath|ConvertFrom-Json
    if($process.ExitCode -ne 0 -or $report.status -ne 'PASS'){throw "Canonical session driver failed (exit $($process.ExitCode)): $($report.failure)"}
    $status='PASS'
    "PASS: $($report.passes) passes, $($report.drawnFrames) drawn frames, $($report.publishedFrames) movie pictures; frame max $($report.frameMaxMs) ms"
}finally{
    for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $before[$n]){throw 'Protected original/checkpoint/player changed'}}
    $pins=@(@('Ported Game/Assets/Editor/CanonicalSessionUnityProbe.cs','Ported Game/Assets/Editor/CanonicalCaptureBandDifferences.cs','Ported Game/Assets/Editor/CanonicalCaptureFrameHash.cs','Ported Game/Assets/Editor/CanonicalProbeFramePacer.cs','Ported Game/Assets/Scripts/Sys4CanonicalSession.cs','Ported Game/Assets/Scripts/Sys4CanonicalFrameHost.cs', 'Ported Game/Assets/Scripts/Sys4CanonicalMovieStack.cs','Ported Game/Assets/Scripts/Sys4PreparedBattleMovieRuntime.cs','Ported Game/Assets/Scripts/Sys4NativeMovieBridgeProbe.cs','Ported Game/Assets/Scripts/Sys4MovieControlTiming.cs','Ported Game/Assets/Scripts/Sys4NativePcmSoundOwners.cs','Ported Game/Assets/Scripts/Sys4NativeOggPreparedStreams.cs','Ported Game/Assets/Editor/CanonicalSessionSound.cs','Ported Game/Assets/Scripts/Sys4Vm.cs', 'Tools/Artifacts/CombatC3Animated/NativeMovieTiming547C/Native/x86/movie_graph_probe.exe','Tools/Automation/Test-UnityCanonicalSession533.ps1','Ported Game/Assets/Editor/CanonicalRouteDrivers.cs','Ported Game/Assets/Editor/CanonicalFieldBattleRoute.cs') | ForEach-Object{[ordered]@{path=$_;sha256=(Get-FileHash -LiteralPath $_).Hash}})
    [ordered]@{status=$status;profile=$Profile;warmJit=[bool]$WarmJit;releaseCodeOptimization=[bool]$ReleaseCode;presentationProbe=[bool]$BattleCapture;soundLoadTrace=[bool]$SoundLoadTrace;gameSessionClient=[bool]$GameSessionClient;unityVersion=$version;seconds=$sw.Elapsed.TotalSeconds;protectedPaths=$protected;protectedHashes=$before;sources=$pins;
        scope='533 first step: Unity editor batchmode canonical session driven from EditorApplication.update to LOGO modal EOF; fixture seams; not a player build or production'} |
        ConvertTo-Json -Depth 5 | Set-Content (Join-Path $output 'identity.json')
}
