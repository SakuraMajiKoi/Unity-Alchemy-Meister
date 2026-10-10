param([string]$Output='Tools/Artifacts/CombatC3Animated/SoundBoot492Compared')
# Canonical Sound boot492: 00471270/00472530 preferences and 00406980 branches on real DirectSound, twice.
$ErrorActionPreference='Stop';$root=(Get-Location).Path;$outputPath=[IO.Path]::GetFullPath((Join-Path $root $Output));$allowed=[IO.Path]::GetFullPath((Join-Path $root 'Tools/Artifacts'))+[IO.Path]::DirectorySeparatorChar
if(-not $outputPath.StartsWith($allowed,[StringComparison]::OrdinalIgnoreCase)-or(Test-Path -LiteralPath $outputPath)){throw 'Fresh owned evidence required'}
function Pin([string]$Path){@{path=[IO.Path]::GetFullPath($Path).Substring($root.Length+1).Replace('\','/');sha256=(Get-FileHash -LiteralPath $Path).Hash}}
function Verify($Refs){foreach($ref in $Refs){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw "Changed identity:$($ref.path)"}}}
function Owned([string]$Executable,[string[]]$Arguments,[string]$Log,[int]$Timeout){
 $info=[Diagnostics.ProcessStartInfo]::new($Executable);$info.UseShellExecute=$false;$info.CreateNoWindow=$true;$info.WindowStyle='Hidden';$info.WorkingDirectory=$root;$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true;foreach($argument in $Arguments){$info.ArgumentList.Add($argument)}
 $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync();$watch=[Diagnostics.Stopwatch]::StartNew();$timeout=-not $process.WaitForExit($Timeout);if($timeout){$process.Kill($true);$process.WaitForExit()};$watch.Stop()
 [IO.File]::WriteAllText($Log+'.stdout.log',$stdout.GetAwaiter().GetResult());[IO.File]::WriteAllText($Log+'.stderr.log',$stderr.GetAwaiter().GetResult());@{exitCode=$process.ExitCode;timedOut=$timeout;seconds=$watch.Elapsed.TotalSeconds}|ConvertTo-Json|Set-Content -LiteralPath ($Log+'.process.json');if($timeout-or$process.ExitCode-ne0){throw "Owned process failed:$Log"};$process.Dispose()
}
$combat=Join-Path $root 'Tools/Artifacts/CombatC3Animated'
$gainPath=Join-Path $combat 'SoundGain491Acceptance.json';$gain=Get-Content -LiteralPath $gainPath -Raw|ConvertFrom-Json;Verify $gain.protected
$exports=@((Pin (Join-Path $combat 'NativeSound365Bootstrap/function-00406980.txt')),(Pin (Join-Path $combat 'NativeFont288ConfigurationEvidence/function-00415A20.txt')))
New-Item -ItemType Directory -Path $outputPath|Out-Null
Owned 'python.exe' @('-I','Tools/Automation/Prepare-SoundBoot492.py','--output',(Join-Path $outputPath 'prepared')) (Join-Path $outputPath 'prepare') 60000
Owned 'dotnet.exe' @('build',(Join-Path $outputPath 'prepared/Host.csproj'),'--configuration','Release','--output',(Join-Path $outputPath 'host')) (Join-Path $outputPath 'host-build') 300000
$hostAssembly=Join-Path $outputPath 'host/Host.dll';$binaries=@(Pin $hostAssembly);$reports=@()
for($repeat=0;$repeat-lt2;$repeat++){
 $run=Join-Path $outputPath "repeat-$repeat";Owned 'dotnet.exe' @($hostAssembly,$run) $run 300000
 $result=Get-Content -LiteralPath (Join-Path $run 'boot492.json') -Raw|ConvertFrom-Json
 if($result.status-ne'PASS_SCOPED_NATIVE_SOUND_BOOT'-or$result.checks-ne18){throw 'Incomplete Sound boot proof'}
 $reports+=@(Pin (Join-Path $run 'boot492.json'));Verify ($binaries+$gain.protected)
}
if($reports[0].sha256-ne$reports[1].sha256){throw 'Sound boot reports differ between repeats'}
$sources=(Get-Content -LiteralPath (Join-Path $outputPath 'prepared/source-pins.json') -Raw|ConvertFrom-Json)+@(Pin $PSCommandPath)
Verify ($sources+$gain.protected)
[ordered]@{status='PASS_SCOPED_NATIVE_SOUND_BOOT';reports=$reports;binaries=$binaries;sources=$sources;nativeExports=$exports;dependencies=@(Pin $gainPath);protected=$gain.protected;scope='00471270 Sound defaults(all1),00472530 present-stored overrides and 00406980 branches on real System32 DirectSound twice:sound0 suppression,UseDirectSound!=1 no device,cooperative1/0/2 bootstrap with field420=UseDirectSoundEmuration,NULL-window bootstrap failure order prompt/flag24/optional sound:Sound=0 then suppression. Destroyed HWND is accepted by DirectSound on this host. Library-load failure not reproducible. No canonical engine boot/GameSession,Unity,persistence or audible content.'}|ConvertTo-Json -Depth 10|Set-Content -LiteralPath (Join-Path $outputPath 'identity.json')
'PASS canonical Sound boot492 twice; factory off.'
