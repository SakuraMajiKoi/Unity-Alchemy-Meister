param([string]$ArtifactDirectory='Tools/Artifacts/CombatC2i/Focused')
$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path
$taskOutput=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $taskOutput.StartsWith($taskRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Output outside workspace'}
[IO.Directory]::CreateDirectory($taskOutput)|Out-Null
$taskInfo=[Diagnostics.ProcessStartInfo]::new('dotnet')
$taskInfo.UseShellExecute=$false;$taskInfo.CreateNoWindow=$true
$taskInfo.RedirectStandardOutput=$true;$taskInfo.RedirectStandardError=$true
foreach($taskArgument in @('run','--no-build','--project','Tools/Probes/MovieDecoderProbe','--',$taskOutput,'--entry-proof')){$taskInfo.ArgumentList.Add($taskArgument)}
$taskProcess=[Diagnostics.Process]::Start($taskInfo)
$taskOut=$taskProcess.StandardOutput.ReadToEndAsync();$taskErr=$taskProcess.StandardError.ReadToEndAsync()
if(-not $taskProcess.WaitForExit(60000)){$taskProcess.Kill($true);throw 'Owned entry proof timeout'}
[IO.File]::WriteAllText((Join-Path $taskOutput 'stdout.log'),$taskOut.Result)
[IO.File]::WriteAllText((Join-Path $taskOutput 'stderr.log'),$taskErr.Result)
if($taskProcess.ExitCode -ne 0){throw "Entry proof failed: $taskOutput/stderr.log"}
Get-Content (Join-Path $taskOutput 'result.txt')
