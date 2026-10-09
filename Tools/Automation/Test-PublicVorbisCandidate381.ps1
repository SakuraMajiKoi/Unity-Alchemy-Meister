param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $output.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)-or(Test-Path -LiteralPath $output)){throw 'Fresh workspace ABI evidence required'}
New-Item -ItemType Directory -Path $output|Out-Null
$prior=Get-Content -LiteralPath 'Tools/Artifacts/CombatC3Animated/NativeOgg380Acceptance.json' -Raw|ConvertFrom-Json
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
$source=Join-Path $root 'Tools/Native/VorbisCandidateProbe/vorbis_candidate_probe.cpp'
$staging=Join-Path $root 'Tools/Artifacts/CombatC3Animated/NativeCodec381Sources'
$identity=Get-Content -LiteralPath (Join-Path $staging 'identity.json') -Raw|ConvertFrom-Json
foreach($ref in $identity.files){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw 'Public candidate source changed'}}
$folder=Join-Path $output 'x86';New-Item -ItemType Directory -Path $folder|Out-Null
$binary=Join-Path $folder 'vorbis_candidate_probe.exe'
$vorbis=Join-Path $staging 'vorbis';$ogg=Join-Path $staging 'ogg'
$include='/I"'+(Join-Path $vorbis 'include')+'" /I"'+(Join-Path $vorbis 'lib')+'" /I"'+(Join-Path $ogg 'include')+'"'
$names=@('mdct','smallft','block','envelope','window','lsp','lpc','analysis','synthesis','psy','info','floor1','floor0','res0','mapping0','registry','codebook','sharedbook','lookup','bitrate','vorbisenc')
$cSources=@($names|ForEach-Object {'"'+(Join-Path $vorbis "lib/$_.c")+'"'})+@('"'+(Join-Path $ogg 'src/framing.c')+'"','"'+(Join-Path $ogg 'src/bitwise.c')+'"')
[IO.File]::WriteAllText((Join-Path $folder 'c.rsp'),('/nologo /TC /c /MT /O2 /arch:IA32 /fp:strict '+$include+"`n"+($cSources -join "`n")))
[IO.File]::WriteAllText((Join-Path $folder 'probe.rsp'),('/nologo /std:c++17 /EHsc /c /MT /O2 /arch:IA32 /fp:strict '+$include+' "'+$source+'"'))
$command='call "{0}" x86 10.0.26100.0 && cd /d "{1}" && cl.exe @c.rsp && cl.exe @probe.rsp && cl.exe /nologo /MT /Fe"{2}" *.obj user32.lib' -f $vcvars,$folder,$binary
$null=Invoke-Owned 'cmd.exe' @($command) (Join-Path $folder 'build') 180000
$hash=(Get-FileHash -LiteralPath $binary).Hash;$written=(Get-Item -LiteralPath $binary).LastWriteTimeUtc.ToString('o')
$reports=@()
for($repeat=0;$repeat -lt 2;$repeat++){
 $text=Invoke-Owned $binary @() (Join-Path $folder "repeat-$repeat") 60000
 $result=$text|ConvertFrom-Json
 if($result.status -ne 'PASS_SCOPED_PUBLIC_VORBIS_CANDIDATE' -or $result.fixtureFrames -ne 4096 -or $result.profiles.Count -ne 2){throw 'Incomplete genuine candidate codec fixture'}
 foreach($profile in $result.profiles){if($profile.frames -ne $profile.expectedOldFrames -or $profile.firstGranuleAtEof -ne 1 -or $profile.packets -le 0 -or $profile.headers -ne 3 -or $profile.blocks -le 0){throw 'Candidate synthesis frame/header fields differ'}}
 if((Get-FileHash -LiteralPath $binary).Hash -ne $hash){throw 'Binary changed during proof'}
 [IO.File]::WriteAllText((Join-Path $folder "repeat-$repeat.json"),$text);$reports+=@{repeat=$repeat;profiles=2}
}
foreach($ref in $prior.protected){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw 'Protected identity changed'}}
[ordered]@{status='PASS_SCOPED_PUBLIC_CODEC_CANDIDATE';sourceSha256=(Get-FileHash -LiteralPath $source).Hash;publicSources=$identity.files;binary=@{sha256=$hash;writtenUtc=$written;path=$binary.Substring($root.Length+1)};reports=$reports;protected=$prior.protected;scope='Genuine public1.0 Ogg/Vorbis owned silence encode/decode at explicit24/53-bit x87 profiles, two repeats. No original game data/code, all-math/native PCM/FPU-thread/persistence/Unity/production/C3 acceptance.'}|ConvertTo-Json -Depth 6|Set-Content -LiteralPath (Join-Path $output 'identity.json')
'PASS: genuine candidate codec silence frames and precision retention, two repeats.'
