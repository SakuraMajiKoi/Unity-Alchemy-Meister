param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $output.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)-or(Test-Path -LiteralPath $output)){throw 'Fresh workspace ABI evidence required'}
New-Item -ItemType Directory -Path $output|Out-Null
$prior=Get-Content -LiteralPath 'Tools/Artifacts/CombatC3Animated/NativeCodec381Acceptance.json' -Raw|ConvertFrom-Json
foreach($ref in $prior.protected){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw 'Protected identity changed'}}
function Invoke-Owned([string]$File,[string[]]$Arguments,[string]$Stem,[int]$Timeout){
 $info=[Diagnostics.ProcessStartInfo]::new($File);$info.UseShellExecute=$false;$info.CreateNoWindow=$true
 $info.WorkingDirectory=$root;$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
 if($File -eq 'cmd.exe'){$info.Arguments='/d /s /c "'+$Arguments[0]+'"'}
 else{foreach($arg in $Arguments){$info.ArgumentList.Add($arg)}}
 $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
 if(-not $process.WaitForExit($Timeout)){$process.Kill($true);throw 'Owned ABI process timeout'}
 [IO.File]::WriteAllText($Stem+'.stdout.log',$stdout.Result);[IO.File]::WriteAllText($Stem+'.stderr.log',$stderr.Result)
 if($process.ExitCode -ne 0){throw "Owned ABI process failed: $Stem"}
 return $stdout.Result
}
$vswhere=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
$vs=& $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
if(-not $vs){throw 'Visual C++ unavailable'}
$vcvars=Join-Path $vs 'VC/Auxiliary/Build/vcvarsall.bat'
$source=Join-Path $root 'Tools/Native/OggCodecBridge/ogg_codec_bridge.cpp'
$staging=Join-Path $root 'Tools/Artifacts/CombatC3Animated/NativeCodec381Sources'
$identity=Get-Content -LiteralPath (Join-Path $staging 'identity.json') -Raw|ConvertFrom-Json
foreach($ref in $identity.files){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw 'Public candidate source changed'}}
$folder=Join-Path $output 'x86';New-Item -ItemType Directory -Path $folder|Out-Null
$binary=Join-Path $folder 'ogg_codec_candidate382.dll'
$vorbis=Join-Path $staging 'vorbis';$ogg=Join-Path $staging 'ogg'
$include='/I"'+(Join-Path $vorbis 'include')+'" /I"'+(Join-Path $vorbis 'lib')+'" /I"'+(Join-Path $ogg 'include')+'"'
$names=@('mdct','smallft','block','envelope','window','lsp','lpc','analysis','synthesis','psy','info','floor1','floor0','res0','mapping0','registry','codebook','sharedbook','lookup','bitrate','vorbisenc')
$cSources=@($names|ForEach-Object {'"'+(Join-Path $vorbis "lib/$_.c")+'"'})+@('"'+(Join-Path $ogg 'src/framing.c')+'"','"'+(Join-Path $ogg 'src/bitwise.c')+'"')
[IO.File]::WriteAllText((Join-Path $folder 'c.rsp'),('/nologo /TC /c /MT /O2 /arch:IA32 /fp:strict '+$include+"`n"+($cSources -join "`n")))
[IO.File]::WriteAllText((Join-Path $folder 'probe.rsp'),('/nologo /std:c++17 /EHsc /c /MT /O2 /arch:IA32 /fp:strict '+$include+' "'+$source+'"'))
$exports=Join-Path $root 'Tools/Native/OggCodecBridge/ogg_codec_bridge.def'
$command='call "{0}" x86 10.0.26100.0 && cd /d "{1}" && cl.exe @c.rsp && cl.exe @probe.rsp && cl.exe /nologo /LD /MT /Fe"{2}" *.obj user32.lib /link /DEF:"{3}"' -f $vcvars,$folder,$binary,$exports
$null=Invoke-Owned 'cmd.exe' @($command) (Join-Path $folder 'build') 180000
$hash=(Get-FileHash -LiteralPath $binary).Hash;$written=(Get-Item -LiteralPath $binary).LastWriteTimeUtc.ToString('o')
$probeProject=Join-Path $root 'Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj'
$null=Invoke-Owned 'dotnet.exe' @('build',$probeProject,'--no-restore') (Join-Path $output 'managed-build') 180000
$assembly=Join-Path $root 'Tools/Probes/CombatBoundaryProbe/bin/Debug/net8.0/CombatBoundaryProbe.dll'
$assemblyHash=(Get-FileHash -LiteralPath $assembly).Hash;$assemblyUtc=(Get-Item -LiteralPath $assembly).LastWriteTimeUtc.ToString('o')
$x86Host='C:/Program Files (x86)/dotnet/dotnet.exe'
if(-not(Test-Path -LiteralPath $x86Host)){throw 'Required current x86 runtime absent'}
$reports=@()
for($repeat=0;$repeat -lt 2;$repeat++){
 $run=Join-Path $output "repeat-$repeat"
 $null=Invoke-Owned $x86Host @($assembly,$root,$run,$binary,'--candidate-signal384') (Join-Path $output "repeat-$repeat") 180000
 $report=Get-Content -LiteralPath (Join-Path $run 'candidate-ogg382-tests.json') -Raw|ConvertFrom-Json
 if($report.status -ne 'PASS_SCOPED_MANAGED_REAL_CODEC_CANDIDATE' -or $report.checks -ne 90){throw 'Incomplete real shared codec candidate proof'}
 if((Get-FileHash -LiteralPath $binary).Hash -ne $hash -or (Get-FileHash -LiteralPath $assembly).Hash -ne $assemblyHash){throw 'Candidate binary changed during proof'}
 $signal=Get-Content -LiteralPath (Join-Path $run 'candidate-signal384-tests.json') -Raw|ConvertFrom-Json
 if($signal.status -ne 'PASS_SCOPED_NON_SILENT_CODEC_BINDING' -or $signal.checks -ne 34){throw 'Incomplete non-silent stereo binding proof'}
 $reports+=@{repeat=$repeat;checks=$report.checks;signalChecks=$signal.checks}
}
foreach($ref in $prior.protected){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw 'Protected identity changed'}}
[ordered]@{status='PASS_SCOPED_MANAGED_REAL_CODEC_CANDIDATE';sourceSha256=(Get-FileHash -LiteralPath $source).Hash;exportsSha256=(Get-FileHash -LiteralPath $exports).Hash;publicSources=$identity.files;binary=@{sha256=$hash;writtenUtc=$written;path=$binary.Substring($root.Length+1)};assembly=@{sha256=$assemblyHash;writtenUtc=$assemblyUtc;path=$assembly.Substring($root.Length+1)};host=@{path=$x86Host;sha256=(Get-FileHash -LiteralPath $x86Host).Hash};reports=$reports;protected=$prior.protected;scope='Actual public1.0 candidate x86 codec state bound to shared managed native init/decode/resource lifecycle.90 safety/lifecycle and34 non-silent stereo binding checks twice. Direct public C hardware conversion reference; explicit24/53 round-to-nearest contexts switch on same owner after rewind. No original entire codec/game PCM/FPU-thread/physical audio/persistence/Unity/production/C3 acceptance.'}|ConvertTo-Json -Depth 7|Set-Content -LiteralPath (Join-Path $output 'identity.json')
'PASS: real codec90 safety and34 non-silent stereo checks twice; protected files unchanged.'
