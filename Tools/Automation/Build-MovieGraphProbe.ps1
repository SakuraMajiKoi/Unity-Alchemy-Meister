param([string]$DependencyDirectory = 'Tools/Artifacts/CombatC2f2/Dependencies/Microsoft',
    [string]$OutputDirectory = 'Tools/Artifacts/CombatC2f2/Native')
$ErrorActionPreference = 'Stop'
$root = (Get-Location).Path
$dependency = (Resolve-Path $DependencyDirectory).Path
$identity = Get-Content (Join-Path $dependency 'identity.json') -Raw | ConvertFrom-Json
foreach ($file in $identity.files) {
    if ((Get-FileHash -LiteralPath (Join-Path $dependency $file.path)).Hash -ne $file.sha256) { throw "Dependency changed: $($file.path)" }
}
$output = [IO.Path]::GetFullPath((Join-Path $root $OutputDirectory))
if (-not $output.StartsWith($root + [IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)) { throw 'Output outside workspace' }
New-Item -ItemType Directory -Force $output | Out-Null
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
$vs = & $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
if (-not $vs) { throw 'Visual C++ tools unavailable' }
$vcvars = Join-Path $vs 'VC/Auxiliary/Build/vcvars32.bat'
$sampleRoot = Join-Path $dependency 'Samples/Win7Samples/multimedia/directshow'
$source = Join-Path $root 'Tools/Native/MovieGraphProbe/movie_graph_probe.cpp'
foreach ($architecture in @('x86','x64')) {
    $vcvars = Join-Path $vs $(if ($architecture -eq 'x86') {'VC/Auxiliary/Build/vcvars32.bat'} else {'VC/Auxiliary/Build/vcvars64.bat'})
    $directory = Join-Path $output $architecture
    New-Item -ItemType Directory -Force $directory | Out-Null
    $command = 'call "{0}" 10.0.26100.0 && cl.exe /nologo /std:c++17 /EHsc /MD /O2 /Zc:wchar_t- /DUNICODE /D_UNICODE /DWIN32 /DNDEBUG /I"{1}" /I"{2}" /I"{8}" /Fo"{3}\\" "{4}" "{5}" "{6}" /link /OUT:"{7}" strmbase.lib strmiids.lib ole32.lib oleaut32.lib winmm.lib uuid.lib user32.lib legacy_stdio_definitions.lib' -f $vcvars,
        (Join-Path $sampleRoot 'baseclasses'),(Join-Path $sampleRoot 'filters/async/include'),$directory,$source,
        (Join-Path $sampleRoot 'filters/async/base/asyncio.cpp'),(Join-Path $sampleRoot 'filters/async/base/asyncrdr.cpp'),
        (Join-Path $directory 'movie_graph_probe.exe'),(Join-Path $sampleRoot 'filters/async/filter')
    $info = [Diagnostics.ProcessStartInfo]::new('cmd.exe')
    $info.UseShellExecute=$false; $info.CreateNoWindow=$true
    $info.RedirectStandardOutput=$true; $info.RedirectStandardError=$true
    $info.Arguments='/d /s /c "'+$command+'"'
    $process=[Diagnostics.Process]::Start($info)
    $stdout=$process.StandardOutput.ReadToEndAsync(); $stderr=$process.StandardError.ReadToEndAsync()
    if(-not $process.WaitForExit(180000)) { $process.Kill($true); throw 'Owned compiler timeout' }
    [IO.File]::WriteAllText((Join-Path $directory 'build.stdout.log'),$stdout.Result)
    [IO.File]::WriteAllText((Join-Path $directory 'build.stderr.log'),$stderr.Result)
    if($process.ExitCode -ne 0) { throw "Graph probe compiler exit $($process.ExitCode): $architecture" }
}
Get-ChildItem $output -Recurse -Filter '*.exe' | Get-FileHash | Select-Object Path,Hash | ConvertTo-Json | Set-Content (Join-Path $output 'identity.json')
[ordered]@{sourceSha256=(Get-FileHash -LiteralPath $source).Hash;sampleHeaderSha256=(Get-FileHash -LiteralPath (Join-Path (Split-Path $source) 'movie_sample_probe.h')).Hash;lifecycleHeaderSha256=(Get-FileHash -LiteralPath (Join-Path (Split-Path $source) 'movie_lifecycle_probe.h')).Hash;activationHeaderSha256=(Get-FileHash -LiteralPath (Join-Path (Split-Path $source) 'movie_activation_probe.h')).Hash;workerHeaderSha256=(Get-FileHash -LiteralPath (Join-Path (Split-Path $source) 'movie_worker_probe.h')).Hash;compilerInstallation=$vs;sdk='10.0.26100.0'
    microsoftCommit=$identity.commit;libraries=@(foreach($architecture in @('x86','x64')) {
        $path=Join-Path ${env:ProgramFiles(x86)} "Windows Kits/10/Lib/10.0.26100.0/um/$architecture/strmbase.lib"
        [ordered]@{architecture=$architecture;sha256=(Get-FileHash -LiteralPath $path).Hash}
    })} | ConvertTo-Json -Depth 5 | Set-Content (Join-Path $output 'source-identity.json')
Copy-Item -LiteralPath (Join-Path $dependency 'LICENSE') -Destination (Join-Path $output 'Microsoft-LICENSE.txt') -Force
$sourceIdentityPath=Join-Path $output 'source-identity.json'
$sourceIdentity=Get-Content $sourceIdentityPath -Raw|ConvertFrom-Json
$sourceIdentity|Add-Member frameCaptureHeaderSha256 (Get-FileHash -LiteralPath (Join-Path (Split-Path $source) 'movie_frame_capture.h')).Hash
$sourceIdentity|Add-Member bridgeHeaderSha256 (Get-FileHash -LiteralPath (Join-Path (Split-Path $source) 'movie_bridge_probe.h')).Hash
$sourceIdentity|Add-Member reloadHeaderSha256 (Get-FileHash -LiteralPath (Join-Path (Split-Path $source) 'movie_reload_probe.h')).Hash
$sourceIdentity|Add-Member controlQueueHeaderSha256 (Get-FileHash -LiteralPath (Join-Path (Split-Path $source) 'movie_control_queue.h')).Hash
$sourceIdentity|Add-Member controlsHeaderSha256 (Get-FileHash -LiteralPath (Join-Path (Split-Path $source) 'movie_controls_probe.h')).Hash
$sourceIdentity|Add-Member controlBridgeHeaderSha256 (Get-FileHash -LiteralPath (Join-Path (Split-Path $source) 'movie_control_bridge.h')).Hash
$sourceIdentity|Add-Member runtimeControlBridgeHeaderSha256 (Get-FileHash -LiteralPath (Join-Path (Split-Path $source) 'movie_runtime_control_bridge.h')).Hash
$sourceIdentity|Add-Member audioProbeHeaderSha256 (Get-FileHash -LiteralPath (Join-Path (Split-Path $source) 'movie_audio_probe.h')).Hash
$sourceIdentity|Add-Member audioControlsHeaderSha256 (Get-FileHash -LiteralPath (Join-Path (Split-Path $source) 'movie_audio_controls_probe.h')).Hash
$sourceIdentity|Add-Member phaseHeaderSha256 (Get-FileHash -LiteralPath (Join-Path (Split-Path $source) 'movie_phase_probe.h')).Hash
$sourceIdentity|Add-Member sinkHeaderSha256 (Get-FileHash -LiteralPath (Join-Path (Split-Path $source) 'movie_sink_probe.h')).Hash
$sourceIdentity|ConvertTo-Json -Depth 5|Set-Content $sourceIdentityPath
'PASS: x86/x64 metadata probes compiled.'
