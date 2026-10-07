param([string]$Oracle='Tools/Artifacts/CombatC2h/Verified/ConversionChecked/oracle.tsv',[string]$ArtifactDirectory='Tools/Artifacts/CombatC2h/Verified/QueriesFinal')
$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path;$taskOutput=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $taskOutput.StartsWith($taskRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Output outside workspace'}
New-Item -ItemType Directory -Force $taskOutput|Out-Null
$taskInfo=[Diagnostics.ProcessStartInfo]::new('dotnet');$taskInfo.UseShellExecute=$false;$taskInfo.CreateNoWindow=$true;$taskInfo.RedirectStandardOutput=$true;$taskInfo.RedirectStandardError=$true
foreach($taskArg in @('run','--no-build','--project','Tools/Probes/MovieDecoderProbe','--',$taskRoot,(Resolve-Path $Oracle).Path,$taskOutput,'--query-proof')){$taskInfo.ArgumentList.Add($taskArg)}
$taskProcess=[Diagnostics.Process]::Start($taskInfo);$taskOut=$taskProcess.StandardOutput.ReadToEndAsync();$taskErr=$taskProcess.StandardError.ReadToEndAsync()
if(-not $taskProcess.WaitForExit(180000)){$taskProcess.Kill($true);throw 'Owned movie query test timeout'}
[IO.File]::WriteAllText((Join-Path $taskOutput 'stdout.log'),$taskOut.Result);[IO.File]::WriteAllText((Join-Path $taskOutput 'stderr.log'),$taskErr.Result)
if($taskProcess.ExitCode -ne 0){throw 'Movie query proof failed'}
Get-Content (Join-Path $taskOutput 'movie-queries.json')
