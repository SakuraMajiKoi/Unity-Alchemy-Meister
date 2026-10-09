param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $output.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)-or(Test-Path -LiteralPath $output)){throw 'Fresh workspace ABI evidence required'}
New-Item -ItemType Directory -Path $output|Out-Null
$prior=Get-Content -LiteralPath 'Tools/Artifacts/CombatC3Animated/NativeCodec379Acceptance.json' -Raw|ConvertFrom-Json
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
$source=Join-Path $root 'Tools/Native/OggContractProbe/ogg_contract_probe.cpp'
$binaries=@();$reports=@()
foreach($version in @('1.0','1.1.2')){
 $library=Join-Path $root ("Tools/Artifacts/CombatC3Animated/NativeOgg379References/libogg-$version")
 $include=Join-Path $library 'include';$framing=Join-Path $library 'src/framing.c'
 foreach($arch in @('x86','x64')){
  $folder=Join-Path $output "$version-$arch";New-Item -ItemType Directory -Path $folder|Out-Null
  $binary=Join-Path $folder 'ogg_contract_probe.exe'
  $command='call "{0}" {1} 10.0.26100.0 && cl.exe /nologo /TC /MT /O2 /I"{2}" /c /Fo"{3}" "{4}" && cl.exe /nologo /std:c++17 /EHsc /MT /O2 /I"{2}" /Fo"{5}" /Fe"{6}" "{7}" "{3}" user32.lib' -f $vcvars,$arch,$include,(Join-Path $folder 'framing.obj'),$framing,(Join-Path $folder 'probe.obj'),$binary,$source
  $null=Invoke-Owned 'cmd.exe' @($command) (Join-Path $folder 'build') 180000
  $hash=(Get-FileHash -LiteralPath $binary).Hash;$written=(Get-Item -LiteralPath $binary).LastWriteTimeUtc.ToString('o')
  for($repeat=0;$repeat -lt 2;$repeat++){
   $text=Invoke-Owned $binary @() (Join-Path $folder "repeat-$repeat") 60000
   $result=$text|ConvertFrom-Json
   if($result.status -ne 'PASS_SCOPED_PUBLIC_OGG_OBSERVATION' -or $result.cases.Count -ne 4){throw 'Missing owned Ogg observation'}
   $a=$result.cases[0];$b=$result.cases[1];$c=$result.cases[2];$d=$result.cases[3]
   if($a.firstIn -ne 0 -or $a.firstOut -ne 1 -or -not $a.bytesMatch -or $a.bos -ne 256 -or $a.eos -ne 512 -or $a.packetNo -ne 0){throw 'Normal packet raw flags differ'}
   if($c.out -ne -1 -or $c.next -ne 0 -or $c.bytes -ne 0 -or $c.bodyFill -ne 0 -or $c.pageno -ne 3){throw 'Gap continuation hole semantics differ'}
   if($d.firstOut -ne 0 -or $d.out -ne 1 -or $d.bytes -ne 258 -or -not $d.bytesMatch -or $d.next -ne 0){throw 'Real continuation bytes differ'}
   if($version -eq '1.0'){
    if($b.out -ne 1 -or $b.bytes -ne 3 -or -not $b.bytesMatch -or $b.bodyFill -ne 3 -or $b.pageno -ne 2 -or $b.packetNo -ne 1){throw 'Scoped native continuation oracle differs'}
   }else{
    if($b.out -ne 0 -or $b.bytes -ne 0 -or $b.bodyFill -ne 0 -or $b.pageno -ne 2 -or $b.packetNo -ne 0){throw 'Later source distinguishing behavior differs'}
   }
   if((Get-FileHash -LiteralPath $binary).Hash -ne $hash){throw 'Binary changed during proof'}
   [IO.File]::WriteAllText((Join-Path $folder "repeat-$repeat.json"),$text)
   $reports+=@{version=$version;architecture=$arch;repeat=$repeat;scope='Four synthetic public-code packet cases; native branch oracle comparison only'}
  }
  $binaries+=@{version=$version;architecture=$arch;sha256=$hash;writtenUtc=$written;path=$binary.Substring($root.Length+1);framingSha256=(Get-FileHash -LiteralPath $framing).Hash}
 }
}
foreach($ref in $prior.protected){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw 'Protected identity changed'}}
[ordered]@{status='PASS_SCOPED_OGG_CONTRACT_COMPARISON';sourceSha256=(Get-FileHash -LiteralPath $source).Hash;binaries=$binaries;reports=$reports;protected=$prior.protected;scope='Eight owned public Ogg source observations, four packet cases each.1.0 matches scoped native branch/raw-flag oracle;1.1.2 differs on sequential orphan continuation. No original code/assets executed, no full library/PCM/audio/FPU/persistence/production/C3 acceptance.'}|ConvertTo-Json -Depth 6|Set-Content -LiteralPath (Join-Path $output 'identity.json')
'PASS: eight owned Ogg contract observations; native continuation discriminator confirmed.'
