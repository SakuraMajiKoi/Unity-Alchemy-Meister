param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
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
$backend=Join-Path $taskRoot 'Tools/Artifacts/CombatC3Animated/NativeMovieControls172/Native/x86/movie_graph_probe.exe'
$backendHash=(Get-FileHash -LiteralPath $backend).Hash
$rasterLibrary=Join-Path $taskRoot 'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll'
$rasterHash=(Get-FileHash -LiteralPath $rasterLibrary).Hash
Invoke-ExchangeOwned @('build','Tools/Probes/CombatBoundaryProbe','--no-restore','-v','quiet') 'build'
if((Get-FileHash -LiteralPath 'Tools/Probes/CombatBoundaryProbe/bin/Debug/net8.0/sys4_target_raster.dll').Hash -ne $rasterHash){throw 'Prepared DLL stale'}
$mode='--native-movie-wait-runtime'
foreach($repeat in 0..1) {
    $destination=Join-Path $output "repeat-$repeat"
    Invoke-ExchangeOwned @('run','--no-build','--project','Tools/Probes/CombatBoundaryProbe','--',$taskRoot,$destination,$mode,$backend) "repeat-$repeat"
    $report=Get-Content -Raw (Join-Path $destination 'native-movie-wait-runtime-tests.json')|ConvertFrom-Json
    if($report.status -ne 'PASS' -or $report.RunCount -ne 3 -or $report.EofCount -ne 3 -or $report.PublishedFrameCount -lt 1 -or $report.executableSha256 -ne $backendHash){throw 'Incomplete physical movie pending comparison'}

}
for($n=0;$n -lt $protectedPaths.Count;$n++){if((Get-FileHash -LiteralPath $protectedPaths[$n]).Hash -ne $protectedHashes[$n]){throw 'Protected exchange input/save changed'}}
if((Get-FileHash -LiteralPath $rasterLibrary).Hash -ne $rasterHash){throw 'Prepared backend changed during proof'}
[ordered]@{status='PASS';backendSha256=$backendHash;protectedHashes=$protectedHashes;sourceSha256=(Get-FileHash -LiteralPath 'Ported Game/Assets/Scripts/Sys4PreparedBattleMovieRuntime.cs').Hash;probeSha256=(Get-FileHash -LiteralPath 'Tools/Probes/CombatBoundaryProbe/bin/Debug/net8.0/CombatBoundaryProbe.dll').Hash}|ConvertTo-Json|Set-Content (Join-Path $output 'identity.json')
'PASS: actual muted movie native pending/Run barrier/pre-EOF/next-pass cache; protected files unchanged.'
