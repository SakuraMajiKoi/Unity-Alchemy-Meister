param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $output.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)-or(Test-Path -LiteralPath $output)){throw 'Fresh workspace ABI evidence required'}
New-Item -ItemType Directory -Path $output|Out-Null
$prior=Get-Content -LiteralPath 'Tools/Artifacts/CombatC3Animated/NativeOgg377Acceptance.json' -Raw|ConvertFrom-Json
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
$source=Join-Path $root 'Tools/Native/CodecAbiProbe/codec_abi_probe.cpp'
$ogg=Join-Path $root 'Tools/Artifacts/CombatC3Animated/NativeOgg379References/libogg-1.0/include'
$vorbis=Join-Path $root 'Tools/Artifacts/CombatC3Animated/NativeCodec378Reference100/libvorbis-1.0/include'
$binaries=@();$reports=@()
foreach($arch in @('x86','x64')){
 $folder=Join-Path $output $arch;New-Item -ItemType Directory -Path $folder|Out-Null
 $binary=Join-Path $folder 'codec_abi_probe.exe'
 $command='call "{0}" {1} 10.0.26100.0 && cl.exe /nologo /std:c++17 /EHsc /MT /O2 /Fo"{2}" /Fe"{3}" /I"{5}" /I"{6}" "{4}" user32.lib' -f $vcvars,$arch,(Join-Path $folder 'probe.obj'),$binary,$source,$ogg,$vorbis
 $null=Invoke-Owned 'cmd.exe' @($command) (Join-Path $folder 'build') 180000
 $hash=(Get-FileHash -LiteralPath $binary).Hash;$written=(Get-Item -LiteralPath $binary).LastWriteTimeUtc.ToString('o')
 for($repeat=0;$repeat -lt 2;$repeat++){
  $text=Invoke-Owned $binary @() (Join-Path $folder "repeat-$repeat") 60000
  $report=$text|ConvertFrom-Json
  if($report.status -ne 'PASS_SCOPED_PUBLIC_CODEC_ABI' -or $report.longSize -ne 4 -or $report.pointerSize -ne $(if($arch -eq 'x86'){4}else{8})){throw 'Incomplete public codec ABI observation'}
  if($arch -eq 'x86'){
   $expected=@{'ogg_sync_state.size'=28;'ogg_stream_state.size'=360;'ogg_packet.size'=32;'ogg_page.size'=16;'oggpack_buffer.size'=20;'vorbis_dsp_state.size'=112;'vorbis_block.size'=112;'vorbis_info.channels'=4;'vorbis_info.rate'=8;'vorbis_info.codec_setup'=28;'vorbis_dsp_state.pcm'=8;'vorbis_dsp_state.pcmret'=12;'vorbis_dsp_state.pcm_current'=20;'vorbis_dsp_state.pcm_returned'=24;'vorbis_dsp_state.granulepos'=56;'vorbis_dsp_state.sequence'=64;'vorbis_dsp_state.backend_state'=104;'vorbis_block.vd'=64;'vorbis_block.internal'=104;'vorbis_block.opb'=4;'vorbis_block.eofflag'=44;'vorbis_block.granulepos'=48;'vorbis_block.sequence'=56;'ogg_packet.granulepos'=16;'ogg_packet.packetno'=24}
   foreach($key in $expected.Keys){if($report.$key -ne $expected[$key]){throw "Public header layout differs from scoped native anchor: $key"}}
  }
  if((Get-FileHash -LiteralPath $binary).Hash -ne $hash){throw 'Binary changed during proof'}
  [IO.File]::WriteAllText((Join-Path $folder "repeat-$repeat.json"),$text)
  $reports+=@{architecture=$arch;repeat=$repeat;scope=$(if($arch -eq 'x86'){'25 scoped native32 anchors'}else{'public64 observation only; no native32 equivalence'})}
 }
 $binaries+=@{architecture=$arch;sha256=$hash;writtenUtc=$written;path=$binary.Substring($root.Length+1)}
}
foreach($ref in $prior.protected){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw 'Protected identity changed'}}
$headerPins=@('Tools/Artifacts/CombatC3Animated/NativeOgg379References/libogg-1.0/include/ogg/ogg.h','Tools/Artifacts/CombatC3Animated/NativeOgg379References/libogg-1.0/include/ogg/os_types.h','Tools/Artifacts/CombatC3Animated/NativeCodec378Reference100/libvorbis-1.0/include/vorbis/codec.h')|ForEach-Object {@{path=$_;sha256=(Get-FileHash -LiteralPath $_).Hash}}
[ordered]@{status='PASS_SCOPED_PUBLIC_CODEC_ABI';sourceSha256=(Get-FileHash -LiteralPath $source).Hash;binaries=$binaries;reports=$reports;headers=$headerPins;protected=$prior.protected;scope='Owned x86/x64 header layout observations;25 recovered native32 anchors matched in x86 only. No codec function called, no PCM/audio/FPU/calling convention/production/C3 acceptance.'}|ConvertTo-Json -Depth 6|Set-Content -LiteralPath (Join-Path $output 'identity.json')
'PASS: four owned public codec ABI observations; scoped25 native32 anchors matched.'
