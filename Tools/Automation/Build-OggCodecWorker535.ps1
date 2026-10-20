param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
# Build only: owned native x86 protocol-v1 host for the pinned public codec bridge DLL (535: one ReadFile per request header, one WriteFile per response; wire bytes unchanged).
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
$artifactRoot=[IO.Path]::GetFullPath((Join-Path $root 'Tools/Artifacts'))+[IO.Path]::DirectorySeparatorChar
if(-not $output.StartsWith($artifactRoot,[StringComparison]::OrdinalIgnoreCase)-or(Test-Path -LiteralPath $output)){throw 'Fresh Tools/Artifacts evidence required'}
function Pin([string]$Path){@{path=$Path.Substring($root.Length+1).Replace('\','/');sha256=(Get-FileHash -LiteralPath $Path).Hash}}
$source=Join-Path $root 'Tools/Native/OggCodecWorker535/ogg_codec_worker.cpp'
$vswhere=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe';$vs=& $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
if(-not $vs){throw 'Visual C++ unavailable'};$vcvars=Join-Path $vs 'VC/Auxiliary/Build/vcvarsall.bat'
New-Item -ItemType Directory -Path $output|Out-Null
$binary=Join-Path $output 'kamidori_ogg_codec_worker535.exe'
$flags='/nologo /std:c++17 /EHsc /MT /O2 /arch:IA32 /fp:strict /W4 /WX /DUNICODE /D_UNICODE'
$command='call "{0}" x86 10.0.26100.0 && cd /d "{1}" && cl.exe {2} "{3}" /Fe"{4}" /link kernel32.lib' -f $vcvars,$output,$flags,$source,$binary
$i=[Diagnostics.ProcessStartInfo]::new('cmd.exe');$i.UseShellExecute=$false;$i.CreateNoWindow=$true;$i.WorkingDirectory=$root;$i.RedirectStandardOutput=$true;$i.RedirectStandardError=$true;$i.Arguments='/d /s /c "'+$command+'"'
$p=[Diagnostics.Process]::Start($i);$o=$p.StandardOutput.ReadToEndAsync();$e=$p.StandardError.ReadToEndAsync()
if(-not $p.WaitForExit(180000)){$p.Kill($true);throw 'Owned worker build timed out'}
[IO.File]::WriteAllText((Join-Path $output 'build.stdout.log'),$o.Result);[IO.File]::WriteAllText((Join-Path $output 'build.stderr.log'),$e.Result)
@{exitCode=$p.ExitCode}|ConvertTo-Json|Set-Content -LiteralPath (Join-Path $output 'build.process.json')
if($p.ExitCode -ne 0 -or -not(Test-Path -LiteralPath $binary)){throw 'Owned worker build failed'}
[ordered]@{status='BUILD_ONLY_OWNED_X86_CODEC_WORKER';compilerProfile="MSVC x86 WindowsSDK10.0.26100.0 $flags";binary=(Pin $binary);writtenUtc=(Get-Item -LiteralPath $binary).LastWriteTimeUtc.ToString('o');sources=@((Pin $source),(Pin $PSCommandPath));scope='Build only;no codec execution.'}|ConvertTo-Json -Depth 5|Set-Content -LiteralPath (Join-Path $output 'identity.json')
"BUILT $binary"
