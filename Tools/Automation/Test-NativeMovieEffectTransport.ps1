param([string]$ArtifactDirectory='Tools/Artifacts/CombatC3Animated/NativeMovieControls170/ManagedTransport',
    [string]$Worker='Tools/Artifacts/CombatC3Animated/NativeMovieControls170/NativeTopologyDiagnostic/x86/movie_graph_probe.exe')
$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $output.StartsWith($taskRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Output outside workspace'}
New-Item -ItemType Directory -Force $output|Out-Null
$workerPath=(Resolve-Path $Worker).Path
$protected=@('Ported Game/Saves/QUICKSAVE.KPS','Ported Game/Saves/QUICKSAVE.KPS.bak')
$before=@($protected|ForEach-Object{(Get-FileHash -LiteralPath $_).Hash})
$info=[Diagnostics.ProcessStartInfo]::new('dotnet');$info.UseShellExecute=$false;$info.CreateNoWindow=$true
$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
foreach($arg in @('run','--no-build','--project','Tools/Probes/CombatBoundaryProbe','--',$taskRoot,$output,'--native-movie-controls',$workerPath)){$info.ArgumentList.Add($arg)}
$process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
if(-not $process.WaitForExit(60000)){$process.Kill($true);throw 'Owned managed/native transport deadline'}
[IO.File]::WriteAllText((Join-Path $output 'stdout.log'),$stdout.Result)
[IO.File]::WriteAllText((Join-Path $output 'stderr.log'),$stderr.Result)
for($index=0;$index -lt $protected.Count;$index++){if((Get-FileHash -LiteralPath $protected[$index]).Hash -ne $before[$index]){throw 'Protected save changed'}}
if($process.ExitCode -ne 0){throw 'Managed/native transport failed; inspect retained stderr.log'}
[ordered]@{probeAssemblySha256=(Get-FileHash -LiteralPath 'Tools/Probes/CombatBoundaryProbe/bin/Debug/net8.0/CombatBoundaryProbe.dll').Hash;
    workerSha256=(Get-FileHash -LiteralPath $workerPath).Hash;protectedHashes=$before;
    currentShippingAssemblySha256=(Get-FileHash -LiteralPath 'Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll').Hash;
    productionActivated=$false}|ConvertTo-Json|Set-Content (Join-Path $output 'identity.json')
Get-Content -LiteralPath (Join-Path $output 'result.txt')
