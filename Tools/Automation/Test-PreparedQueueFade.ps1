param([string]$ArtifactDirectory='Tools/Artifacts/CombatC3Animated/PreparedQueueFade194',
[string]$OracleDirectory='Tools/Artifacts/CombatC3Animated/NativeQueueClockFade194Oracle')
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
$manifest=Get-Content -Raw (Join-Path $oracle 'selection.json')|ConvertFrom-Json
if($manifest.status -ne 'PASS' -or $manifest.rows -ne 1258){throw 'Incomplete fallback oracle'}
if((Get-FileHash -LiteralPath (Join-Path $oracle 'selected-clocks.bin')).Hash -ne $manifest.sha256){throw 'Selected clocks changed'}
$identity=Get-Content -Raw (Join-Path $oracle 'identity.json')|ConvertFrom-Json
foreach($file in $identity.files){if((Get-FileHash -LiteralPath $file.path).Hash -ne $file.sha256){throw 'Physical fallback oracle changed'}}
$rasterLibrary=Join-Path $taskRoot 'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll'
$rasterHash=(Get-FileHash -LiteralPath $rasterLibrary).Hash
Invoke-ExchangeOwned @('build','Tools/Probes/CombatBoundaryProbe','--no-restore','-v','quiet') 'build'
if((Get-FileHash -LiteralPath 'Tools/Probes/CombatBoundaryProbe/bin/Debug/net8.0/sys4_target_raster.dll').Hash -ne $rasterHash){throw 'Prepared DLL stale'}
foreach($repeat in 0..1) {
    $destination=Join-Path $output "repeat-$repeat"
    Invoke-ExchangeOwned @('run','--no-build','--project','Tools/Probes/CombatBoundaryProbe','--',$taskRoot,$destination,'--prepared-queue-fade',$oracle) "repeat-$repeat"
    $report=Get-Content -Raw (Join-Path $destination 'prepared-queue-fade.json')|ConvertFrom-Json
    if($report.status -ne 'PASS' -or $report.checks -lt 10000 -or $report.levels -ne 2 -or $report.rows -ne 1258 -or $report.repeats -ne 2 -or $report.pixels -ne 1288192 -or $report.allocationBytes -ne 0){throw 'Incomplete fallback comparison'}
}
for($n=0;$n -lt $protectedPaths.Count;$n++){if((Get-FileHash -LiteralPath $protectedPaths[$n]).Hash -ne $protectedHashes[$n]){throw 'Protected exchange input/save changed'}}
if((Get-FileHash -LiteralPath $rasterLibrary).Hash -ne $rasterHash){throw 'Prepared backend changed during proof'}
[ordered]@{status='PASS';librarySha256=$rasterHash;protectedHashes=$protectedHashes;sourceSha256=(Get-FileHash -LiteralPath 'Ported Game/Assets/Scripts/Sys4PreparedQueueFade.cs').Hash;queueSha256=(Get-FileHash -LiteralPath 'Ported Game/Assets/Scripts/Sys4PreparedTargetRaster.cs').Hash;oracleManifestSha256=(Get-FileHash -LiteralPath (Join-Path $oracle 'identity.json')).Hash;probeSha256=(Get-FileHash -LiteralPath 'Tools/Probes/CombatBoundaryProbe/bin/Debug/net8.0/CombatBoundaryProbe.dll').Hash}|ConvertTo-Json|Set-Content (Join-Path $output 'identity.json')
'PASS: prepared clock-derived GPU Fade levels1/2 against physical oracle; zero prewarmed allocation; protected files unchanged.'
