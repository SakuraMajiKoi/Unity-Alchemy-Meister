param([string]$SdkRoot = 'Tools/Artifacts/CombatC2e/Dependencies/SDK/ffmpeg-n8.1-latest-win64-lgpl-shared-8.1',
      [string]$OutputDirectory = 'Tools/Artifacts/CombatC2e/Native')
$ErrorActionPreference = 'Stop'
$taskRoot = (Get-Location).Path
$manifest = Get-Content 'Tools/Native/MovieDecoder/dependency-win64.json' -Raw | ConvertFrom-Json
$archive = Get-Item 'Tools/Artifacts/CombatC2e/Dependencies/ffmpeg-sdk.zip'
if ($archive.Length -ne $manifest.size -or (Get-FileHash $archive.FullName).Hash -ne $manifest.sha256) { throw 'Pinned SDK archive identity mismatch' }
if ((Get-FileHash 'Tools/Native/MovieDecoder/age_movie.c').Hash -ne $manifest.reference_c_sha256 -or
    (Get-FileHash 'Tools/Native/MovieDecoder/age_movie.h').Hash -ne $manifest.reference_h_sha256) { throw 'Reference adapter changed; audit and update provenance first' }
$sdk = (Resolve-Path -LiteralPath $SdkRoot).Path
$output = [IO.Path]::GetFullPath((Join-Path $taskRoot $OutputDirectory))
if (-not $output.StartsWith($taskRoot + [IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)) { throw 'Output must stay in workspace' }
New-Item -ItemType Directory -Force $output | Out-Null
$source = Join-Path $taskRoot 'Tools/Native/MovieDecoder/age_movie.c'
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
$vs = & $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
if (-not $vs) { throw 'Visual C++ x64 tools unavailable' }
$vcvars = Join-Path $vs 'VC/Auxiliary/Build/vcvars64.bat'
$command = 'call "{0}" && cl.exe /nologo /std:c11 /utf-8 /O2 /MD /W4 /external:I"{1}" /external:W0 /LD /Fo"{2}" "{3}" /link /OUT:"{4}" /IMPLIB:"{5}" /LIBPATH:"{6}" avformat.lib avcodec.lib avutil.lib swscale.lib swresample.lib' -f $vcvars,(Join-Path $sdk 'include'),(Join-Path $output 'age_movie.obj'),$source,(Join-Path $output 'age_movie_ffmpeg.dll'),(Join-Path $output 'age_movie_ffmpeg.lib'),(Join-Path $sdk 'lib')
$info = [Diagnostics.ProcessStartInfo]::new('cmd.exe')
$info.UseShellExecute = $false
$info.CreateNoWindow = $true
$info.RedirectStandardOutput = $true
$info.RedirectStandardError = $true
# cmd uses its own quoting grammar; ArgumentList would backslash-escape the
# inner quotes. Inputs here are resolved workspace/installed compiler paths.
$info.Arguments = '/d /s /c "' + $command + '"'
$process = [Diagnostics.Process]::Start($info)
$stdout = $process.StandardOutput.ReadToEndAsync()
$stderr = $process.StandardError.ReadToEndAsync()
if (-not $process.WaitForExit(180000)) { $process.Kill($true); throw 'Owned compiler timeout' }
[IO.File]::WriteAllText((Join-Path $output 'build.stdout.log'),$stdout.Result)
[IO.File]::WriteAllText((Join-Path $output 'build.stderr.log'),$stderr.Result)
if ($process.ExitCode -ne 0) { throw "Native compilation failed: $($process.ExitCode)" }
foreach ($dll in 'avformat-62.dll','avcodec-62.dll','avutil-60.dll','swscale-9.dll','swresample-6.dll') {
    Copy-Item -LiteralPath (Join-Path $sdk "bin/$dll") -Destination $output -Force
}
Copy-Item -LiteralPath (Join-Path $sdk 'LICENSE.txt') -Destination (Join-Path $output 'FFmpeg-LICENSE.txt') -Force
Copy-Item -LiteralPath 'Tools/Native/MovieDecoder/OpenMaidEngine-LICENSE.txt' -Destination $output -Force
Get-ChildItem -LiteralPath $output -Filter '*.dll' | Get-FileHash | Select-Object Path,Hash | ConvertTo-Json | Set-Content (Join-Path $output 'identity.json')
'PASS: native decoder compiled; identities retained.'
