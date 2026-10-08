param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $output.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)-or(Test-Path -LiteralPath $output)){throw 'Fresh workspace oracle required'}
New-Item -ItemType Directory -Path $output|Out-Null
$prior=Get-Content -LiteralPath 'Tools/Artifacts/CombatC3Animated/NativeSound369Acceptance.json' -Raw|ConvertFrom-Json
foreach($ref in $prior.protected){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw 'Protected identity changed'}}
function Invoke-Owned([string]$File,[string[]]$Arguments,[string]$Stem,[int]$Timeout){
 $info=[Diagnostics.ProcessStartInfo]::new($File);$info.UseShellExecute=$false;$info.CreateNoWindow=$true
 $info.WorkingDirectory=$root;$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
 if($File -eq 'cmd.exe'){$info.Arguments='/d /s /c "'+$Arguments[0]+'"'}
 else{foreach($arg in $Arguments){$info.ArgumentList.Add($arg)}}
 $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
 if(-not $process.WaitForExit($Timeout)){$process.Kill($true);throw 'Owned PCM oracle timeout'}
 [IO.File]::WriteAllText($Stem+'.stdout.log',$stdout.Result);[IO.File]::WriteAllText($Stem+'.stderr.log',$stderr.Result)
 if($process.ExitCode -ne 0){throw 'Owned PCM oracle failed; retained logs'}
}
$vswhere=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
$vs=& $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
if(-not $vs){throw 'Visual C++ unavailable'}
$vcvars=Join-Path $vs 'VC/Auxiliary/Build/vcvarsall.bat'
$source=Join-Path $root 'Tools/Native/SoundQuantizationProbe/sound_quantization_probe.cpp'
$binary=Join-Path $output 'sound_quantization_probe.exe'
$command='call "{0}" x86 10.0.26100.0 && cl.exe /nologo /std:c++17 /EHsc /MT /O2 /arch:SSE2 /Fo"{1}" /Fe"{2}" "{3}"' -f $vcvars,(Join-Path $output 'probe.obj'),$binary,$source
Invoke-Owned 'cmd.exe' @($command) (Join-Path $output 'build') 180000
$hash=(Get-FileHash -LiteralPath $binary).Hash;$written=(Get-Item -LiteralPath $binary).LastWriteTimeUtc.ToString('o')
$samples=@()
for($repeat=0;$repeat -lt 2;$repeat++){
 $data=Join-Path $output "repeat-$repeat.bin"
 Invoke-Owned $binary @($data) (Join-Path $output "repeat-$repeat") 60000
 $bytes=[IO.File]::ReadAllBytes($data)
 if($bytes.Length -ne 2523488 -or [BitConverter]::ToUInt32($bytes,0) -ne 0x50513453 -or [BitConverter]::ToUInt32($bytes,4) -ne 90124){throw 'Incomplete PCM oracle'}
 if((Get-FileHash -LiteralPath $binary).Hash -ne $hash){throw 'Binary changed during oracle'}
 $samples+=@{path=$data.Substring($root.Length+1);sha256=(Get-FileHash -LiteralPath $data).Hash;creatorControlWord=[BitConverter]::ToUInt32($bytes,8);workerControlWord=[BitConverter]::ToUInt32($bytes,12)}
}
if($samples[0].sha256 -ne $samples[1].sha256){throw 'Independent PCM oracle repeats differ'}
foreach($ref in $prior.protected){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw 'Protected identity changed'}}
[ordered]@{status='PASS_SCOPED_PCM_MACHINE_ORACLE';samples=90124;conversions=540744;sourceSha256=(Get-FileHash -LiteralPath $source).Hash;binarySha256=$hash;writtenUtc=$written;reports=$samples;protected=$prior.protected;scope='Owned x86 x8724/53/64 multiplication and SSE2/truncating FISTP conversion. Explicit precision fixture and bare CreateThread CW observation only; no native codec or original execution, native audio context or C3 acceptance.'}|ConvertTo-Json -Depth 5|Set-Content -LiteralPath (Join-Path $output 'identity.json')
'PASS: two independent90124-sample PCM machine oracles.'
