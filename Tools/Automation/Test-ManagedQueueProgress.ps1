param([string]$ArtifactDirectory='Tools/Artifacts/CombatC3Animated/NativeQueueProgress191Managed',
[string]$OracleDirectory='Tools/Artifacts/CombatC3Animated/NativeQueueProgress190FinalVerified/x86')
$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $output.StartsWith($taskRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Exchange output outside workspace'}
if(Test-Path -LiteralPath $output){throw 'Fresh arithmetic evidence required'}
New-Item -ItemType Directory -Force $output|Out-Null
function Invoke-ExchangeOwned([string[]]$Arguments,[string]$Stem) {
    $info=[Diagnostics.ProcessStartInfo]::new('dotnet');$info.UseShellExecute=$false;$info.CreateNoWindow=$true
    $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
    foreach($arg in $Arguments){$info.ArgumentList.Add($arg)}
    $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
    if(-not $process.WaitForExit(180000)){$process.Kill($true);throw 'Owned exchange probe timeout'}
    [IO.File]::WriteAllText((Join-Path $output "$Stem.stdout.log"),$stdout.Result)
    [IO.File]::WriteAllText((Join-Path $output "$Stem.stderr.log"),$stderr.Result)
    if($process.ExitCode -ne 0){throw "Exchange probe failed: $Stem"}
}
$protectedPaths=@('Ported Game/Saves/QUICKSAVE.KPS','Ported Game/Saves/QUICKSAVE.KPS.bak','Original Translated Game/age.exe','Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')
$protectedHashes=@($protectedPaths|ForEach-Object {(Get-FileHash -LiteralPath $_).Hash})
$oracle=[IO.Path]::GetFullPath((Join-Path $taskRoot $OracleDirectory))
$manifest=Get-Content -Raw (Join-Path $oracle 'comparison.json')|ConvertFrom-Json
if($manifest.status -ne 'PASS' -or $manifest.clockCases -ne 23008 -or $manifest.alphaCases -ne 3083){throw 'Incomplete physical oracle'}
foreach($entry in $manifest.files){if((Get-FileHash -LiteralPath (Join-Path $oracle $entry.path)).Hash -ne $entry.sha256){throw 'Physical oracle identity changed'}}
Invoke-ExchangeOwned @('build','Tools/Probes/CombatBoundaryProbe','--no-restore','-v','quiet') 'build'
foreach($repeat in 0..1) {
    $destination=Join-Path $output "repeat-$repeat"
    Invoke-ExchangeOwned @('run','--no-build','--project','Tools/Probes/CombatBoundaryProbe','--',$taskRoot,$destination,'--native-queue-progress',$oracle) "repeat-$repeat"
    $report=Get-Content -Raw (Join-Path $destination 'native-queue-progress-tests.json')|ConvertFrom-Json
    if($report.status -ne 'PASS' -or $report.checks -ne 72108 -or $report.allocationBytes -ne 0){throw 'Incomplete managed arithmetic proof'}
}
for($n=0;$n -lt $protectedPaths.Count;$n++){if((Get-FileHash -LiteralPath $protectedPaths[$n]).Hash -ne $protectedHashes[$n]){throw 'Protected exchange input/save changed'}}
[ordered]@{status='PASS';protectedHashes=$protectedHashes;sourceSha256=(Get-FileHash -LiteralPath 'Ported Game/Assets/Scripts/Sys4NativeQueueProgress.cs').Hash;queueSha256=(Get-FileHash -LiteralPath 'Ported Game/Assets/Scripts/Sys4NativeSurfaceTransitionQueue.cs').Hash;oracleManifestSha256=(Get-FileHash -LiteralPath (Join-Path $oracle 'comparison.json')).Hash;probeSha256=(Get-FileHash -LiteralPath 'Tools/Probes/CombatBoundaryProbe/bin/Debug/net8.0/CombatBoundaryProbe.dll').Hash}|ConvertTo-Json|Set-Content (Join-Path $output 'identity.json')
'PASS: repeated managed24 arithmetic against physical oracle; zero prewarmed allocation; protected files unchanged.'
