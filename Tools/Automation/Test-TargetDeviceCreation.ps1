param([string]$ArtifactDirectory='Tools/Artifacts/CombatC3Animated/PreparedQueueFallback192NativeDevice')
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $output.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Target output outside workspace'}
New-Item -ItemType Directory -Force $output|Out-Null
$vswhere=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
$vs=& $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
if(-not $vs){throw 'Visual C++ tools unavailable'}
$vcvars=Join-Path $vs 'VC/Auxiliary/Build/vcvars64.bat'
$source=Join-Path $root 'Tools/Native/TargetRaster/target_create_probe.cpp'
$library=Join-Path $output 'target_create_probe.exe'
$command='call "{0}" 10.0.26100.0 && cl.exe /nologo /std:c++17 /EHsc /MT /O2 /Fo"{1}" "{2}" user32.lib /link /OUT:"{3}" /IMPLIB:"{4}"' -f $vcvars,(Join-Path $output 'target.obj'),$source,$library,(Join-Path $output 'target.lib')
$info=[Diagnostics.ProcessStartInfo]::new('cmd.exe');$info.UseShellExecute=$false;$info.CreateNoWindow=$true
$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
$info.Arguments='/d /s /c "'+$command+'"'
$process=[Diagnostics.Process]::Start($info)
$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
if(-not $process.WaitForExit(180000)){$process.Kill($true);throw 'Owned target compiler timeout'}
[IO.File]::WriteAllText((Join-Path $output 'build.stdout.log'),$stdout.Result)
[IO.File]::WriteAllText((Join-Path $output 'build.stderr.log'),$stderr.Result)
if($process.ExitCode -ne 0){throw "Target compiler exit $($process.ExitCode)"}
$info=[Diagnostics.ProcessStartInfo]::new($library);$info.UseShellExecute=$false;$info.CreateNoWindow=$true;$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
$info.ArgumentList.Add((Join-Path $root 'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll'))
$process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
if(-not $process.WaitForExit(60000)){$process.Kill($true);throw 'Owned device check timed out'}
[IO.File]::WriteAllText((Join-Path $output 'probe.stdout.log'),$stdout.Result);[IO.File]::WriteAllText((Join-Path $output 'probe.stderr.log'),$stderr.Result)
[ordered]@{exitCode=$process.ExitCode;result=$stdout.Result;librarySha256=(Get-FileHash -LiteralPath (Join-Path $root 'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')).Hash;sourceSha256=(Get-FileHash -LiteralPath $source).Hash}|ConvertTo-Json|Set-Content (Join-Path $output 'result.json')
Get-Content (Join-Path $output 'result.json')
