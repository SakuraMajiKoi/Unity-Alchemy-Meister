param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $output.StartsWith((Join-Path $root 'Tools/Artifacts')+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)-or(Test-Path -LiteralPath $output)){throw 'Fresh Tools/Artifacts output required'}
$prior=Get-Content -LiteralPath 'Tools/Artifacts/CombatC3Animated/NativeTrig393Acceptance.json' -Raw|ConvertFrom-Json
foreach($ref in $prior.protected){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw 'Protected identity changed'}}
$vswhere=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
$vs=& $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
if(-not $vs){throw 'Visual C++ unavailable'}
$vcvars=Join-Path $vs 'VC/Auxiliary/Build/vcvarsall.bat'
$source=Join-Path $root 'Tools/Native/CodecOverlapOracle/owned_sse_feature_probe.cpp'
$sourceHash=(Get-FileHash -LiteralPath $source).Hash
New-Item -ItemType Directory -Path $output|Out-Null
function Invoke-Owned([Diagnostics.ProcessStartInfo]$Info,[string]$Stem,[int]$Timeout){
 $Info.UseShellExecute=$false;$Info.CreateNoWindow=$true;$Info.WorkingDirectory=$root
 $Info.RedirectStandardOutput=$true;$Info.RedirectStandardError=$true
 $process=[Diagnostics.Process]::Start($Info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
 if(-not $process.WaitForExit($Timeout)){$process.Kill($true);throw 'Owned feature helper/build timeout'}
 [IO.File]::WriteAllText($Stem+'.stdout.log',$stdout.Result);[IO.File]::WriteAllText($Stem+'.stderr.log',$stderr.Result)
 if($process.ExitCode -ne 0){throw "Owned feature helper/build failed: $Stem"}
 return $stdout.Result
}
$builds=@();$reports=@()
foreach($architecture in @('x86','x64')){
 $folder=Join-Path $output $architecture;New-Item -ItemType Directory -Path $folder|Out-Null
 $binary=Join-Path $folder 'owned_sse_feature394.exe'
 $command='call "{0}" {1} 10.0.26100.0 && cd /d "{2}" && cl.exe /nologo /std:c++17 /EHsc /MT /O2 /Fe"{3}" "{4}"' -f $vcvars,$architecture,$folder,$binary,$source
 $info=[Diagnostics.ProcessStartInfo]::new('cmd.exe');$info.Arguments='/d /s /c "'+$command+'"'
 $null=Invoke-Owned $info (Join-Path $folder 'build') 60000
 $hash=(Get-FileHash -LiteralPath $binary).Hash;$ticks=(Get-Item -LiteralPath $binary).LastWriteTimeUtc.Ticks
 $builds+=@{path=$binary.Substring($root.Length+1);sha256=$hash;writtenUtc=(Get-Item -LiteralPath $binary).LastWriteTimeUtc.ToString('o');architecture=$architecture}
 for($repeat=0;$repeat -lt 2;$repeat++){
  if((Get-FileHash -LiteralPath $binary).Hash -ne $hash -or (Get-Item -LiteralPath $binary).LastWriteTimeUtc.Ticks -ne $ticks -or (Get-FileHash -LiteralPath $source).Hash -ne $sourceHash){throw 'Exact build/source identity changed'}
  $info=[Diagnostics.ProcessStartInfo]::new($binary)
  $raw=Invoke-Owned $info (Join-Path $folder "repeat-$repeat") 60000
  $result=$raw|ConvertFrom-Json
  $bits=if($architecture -eq 'x86'){32}else{64}
  if($result.status -ne 'PASS_OWNED_WINDOWS_FEATURE_OBSERVATION' -or $result.featureIndex -ne 10 -or $result.processBits -ne $bits){throw 'Wrong owned API/ABI observation'}
  [IO.File]::WriteAllText((Join-Path $folder "repeat-$repeat.json"),$raw)
  $reports+=@{architecture=$architecture;repeat=$repeat;rawBool=$result.rawBool;featureIndex=$result.featureIndex}
 }
}
foreach($ref in $prior.protected){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw 'Protected identity changed during owned query'}}
[ordered]@{status='PASS_OWNED_WINDOWS_FEATURE_OBSERVATION';source=@{path=$source.Substring($root.Length+1);sha256=$sourceHash};builds=$builds;reports=$reports;protected=$prior.protected;scope='Fresh x86/x64 owned API query twice each. Raw BOOL observations, not original process/global/CRT/startup/physical audio/Unity/C3 acceptance.'}|ConvertTo-Json -Depth 7|Set-Content -LiteralPath (Join-Path $output 'identity.json')
'PASS: four owned Windows feature observations; no original execution, protected files unchanged.'
