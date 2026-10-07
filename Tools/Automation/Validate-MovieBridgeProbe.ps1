param([switch]$Controls,[switch]$AudioControls,[switch]$EntryCoordinator,[switch]$Readiness,[string]$NativeDirectory='Tools/Artifacts/CombatC2f4e3/Final/Native',
    [string]$ArtifactDirectory='Tools/Artifacts/CombatC2f4e3/Headless',
    [string]$EntryFixture='Tools/Artifacts/CombatC2d/Final/TraceFinal/engage-boundary.json')
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $output.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Output outside workspace'}
New-Item -ItemType Directory -Force $output|Out-Null
$exe=(Resolve-Path (Join-Path $NativeDirectory 'x86/movie_graph_probe.exe')).Path
$info=[Diagnostics.ProcessStartInfo]::new('dotnet')
$info.UseShellExecute=$false;$info.CreateNoWindow=$true
$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
$mode=if($Readiness){'--bridge-readiness'}elseif($EntryCoordinator){'--bridge-entry'}elseif($AudioControls){'--bridge-audio'}elseif($Controls){'--bridge-controls'}else{'--bridge'}
foreach($arg in @('run','--no-build','--project','Tools/Probes/MovieDecoderProbe','--',$root,(Resolve-Path $EntryFixture).Path,$exe,$output,$mode)){$info.ArgumentList.Add($arg)}
$process=[Diagnostics.Process]::Start($info)
$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
if(-not $process.WaitForExit(60000)){$process.Kill($true);throw 'Owned bridge proof timeout'}
[IO.File]::WriteAllText((Join-Path $output 'stdout.log'),$stdout.Result)
[IO.File]::WriteAllText((Join-Path $output 'stderr.log'),$stderr.Result)
if($process.ExitCode -ne 0){throw 'Bridge headless proof failed'}
Copy-Item -LiteralPath (Join-Path $NativeDirectory 'source-identity.json') -Destination (Join-Path $output 'native-source-identity.json')
Get-Content (Join-Path $output 'result.txt')
