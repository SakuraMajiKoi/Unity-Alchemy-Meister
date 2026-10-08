param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $output.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)-or(Test-Path -LiteralPath $output)){throw 'Fresh workspace bank evidence required'}
New-Item -ItemType Directory -Path $output|Out-Null
$prior=Get-Content -LiteralPath 'Tools/Artifacts/CombatC3Animated/NativePcm370Acceptance.json' -Raw|ConvertFrom-Json
foreach($ref in $prior.protected){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw 'Protected identity changed'}}
function Invoke-Owned([string]$File,[string[]]$Arguments,[string]$Stem,[int]$Timeout){
 $info=[Diagnostics.ProcessStartInfo]::new($File);$info.UseShellExecute=$false;$info.CreateNoWindow=$true
 $info.WorkingDirectory=$root;$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
 if($File -eq 'cmd.exe'){$info.Arguments='/d /s /c "'+$Arguments[0]+'"'}
 else{foreach($arg in $Arguments){$info.ArgumentList.Add($arg)}}
 $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
 if(-not $process.WaitForExit($Timeout)){$process.Kill($true);throw 'Owned bank process timeout'}
 [IO.File]::WriteAllText($Stem+'.stdout.log',$stdout.Result);[IO.File]::WriteAllText($Stem+'.stderr.log',$stderr.Result)
 if($process.ExitCode -ne 0){throw "Owned bank process failed: $Stem"}
 return $stdout.Result
}
$vswhere=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
$vs=& $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
if(-not $vs){throw 'Visual C++ unavailable'}
$vcvars=Join-Path $vs 'VC/Auxiliary/Build/vcvarsall.bat'
$source=Join-Path $root 'Tools/Native/SoundBankProbe/sound_bank_probe.cpp'
$bootstrap=Join-Path $root 'Tools/Native/SoundDeviceBootstrap/sound_device_probe.cpp'
$binaries=@();$reports=@()
foreach($arch in @('x86','x64')){
 $folder=Join-Path $output $arch;New-Item -ItemType Directory -Path $folder|Out-Null
 $binary=Join-Path $folder 'sound_bank_probe.exe'
 $command='call "{0}" {1} 10.0.26100.0 && cl.exe /nologo /std:c++17 /EHsc /MT /O2 /Fo"{2}" /Fe"{3}" "{4}" user32.lib' -f $vcvars,$arch,(Join-Path $folder 'probe.obj'),$binary,$source
 $null=Invoke-Owned 'cmd.exe' @($command) (Join-Path $folder 'build') 180000
 $hash=(Get-FileHash -LiteralPath $binary).Hash;$written=(Get-Item -LiteralPath $binary).LastWriteTimeUtc.ToString('o')
 for($repeat=0;$repeat -lt 2;$repeat++){
  $text=Invoke-Owned $binary @() (Join-Path $folder "repeat-$repeat") 60000
  $report=$text|ConvertFrom-Json
  if($report.status -ne 'PASS_SCOPED_SYSTEM_SOUND_BANK' -or $report.channels -ne 13 -or $report.notifications -ne 52 -or $report.ringBytes -ne 176400 -or $report.callbacks -lt 52 -or -not $report.workerRetired){throw 'Incomplete physical bank proof'}
  if((Get-FileHash -LiteralPath $binary).Hash -ne $hash){throw 'Binary changed during proof'}
  [IO.File]::WriteAllText((Join-Path $folder "repeat-$repeat.json"),$text)
  $reports+=@{architecture=$arch;repeat=$repeat;callbacks=$report.callbacks}
 }
 $binaries+=@{architecture=$arch;sha256=$hash;writtenUtc=$written;path=$binary.Substring($root.Length+1)}
}
foreach($ref in $prior.protected){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw 'Protected identity changed'}}
[ordered]@{status='PASS_SCOPED_SYSTEM_SOUND_BANK';sourceSha256=(Get-FileHash -LiteralPath $source).Hash;bootstrapSha256=(Get-FileHash -LiteralPath $bootstrap).Hash;binaries=$binaries;reports=$reports;protected=$prior.protected;scope='Four owned hidden System32 13-channel/52-notification silent ring/stop/retirement fixtures. Diagnostic bootstrap worker replacement/extra zero segment disclosed; no decoder/native bank-policy/adoption/Unity/audio timing/save/C3 acceptance.'}|ConvertTo-Json -Depth 5|Set-Content -LiteralPath (Join-Path $output 'identity.json')
'PASS: four owned13-channel physical bank samples; protected files unchanged.'
