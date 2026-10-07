param([string]$ArtifactDirectory = 'Tools/Artifacts/CombatC2e/Decoder',
      [string]$EntryFixture = 'Tools/Artifacts/CombatC2d/Final/TraceFinal/engage-boundary.json',
      [string]$NativeDirectory = 'Tools/Artifacts/CombatC2e/Native')
$ErrorActionPreference = 'Stop'
$root = (Get-Location).Path
$output = [IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if (-not $output.StartsWith($root + [IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)) { throw 'Output must stay in workspace' }
New-Item -ItemType Directory -Force $output | Out-Null
$info = [Diagnostics.ProcessStartInfo]::new('dotnet')
$info.UseShellExecute = $false; $info.CreateNoWindow = $true
$info.RedirectStandardOutput = $true; $info.RedirectStandardError = $true
foreach ($argument in @('run','--no-build','--project','Tools/Probes/MovieDecoderProbe','--',$root,
    (Resolve-Path $EntryFixture).Path,(Resolve-Path $NativeDirectory).Path,$output)) { $info.ArgumentList.Add($argument) }
$process = [Diagnostics.Process]::Start($info)
$stdout = $process.StandardOutput.ReadToEndAsync(); $stderr = $process.StandardError.ReadToEndAsync()
if (-not $process.WaitForExit(60000)) { $process.Kill($true); throw 'Owned decoder probe timeout' }
[IO.File]::WriteAllText((Join-Path $output 'probe.stdout.log'),$stdout.Result)
[IO.File]::WriteAllText((Join-Path $output 'probe.stderr.log'),$stderr.Result)
if ($process.ExitCode -ne 0) { throw "Decoder probe exit $($process.ExitCode)" }
Get-Content (Join-Path $output 'result.txt')
