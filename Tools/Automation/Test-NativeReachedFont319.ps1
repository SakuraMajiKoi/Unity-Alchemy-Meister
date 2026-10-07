param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$out=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $out.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)-or(Test-Path -LiteralPath $out)){throw 'Fresh workspace font evidence required'}
New-Item -ItemType Directory -Path $out|Out-Null
foreach($repeat in 0..1){
 $info=[Diagnostics.ProcessStartInfo]::new('dotnet');$info.UseShellExecute=$false;$info.CreateNoWindow=$true;$info.WorkingDirectory=$root;$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
 foreach($arg in @('Tools/Probes/CombatBoundaryProbe/bin/Debug/net8.0/CombatBoundaryProbe.dll',$root,(Join-Path $out "repeat-$repeat"),'--native-font-history319')){$info.ArgumentList.Add($arg)}
 $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
 if(-not $process.WaitForExit(180000)){$process.Kill($true);throw 'Owned font preparation timeout'}
 [IO.File]::WriteAllText((Join-Path $out "stdout-$repeat.log"),$stdout.Result);[IO.File]::WriteAllText((Join-Path $out "stderr-$repeat.log"),$stderr.Result)
 if($process.ExitCode -ne 0){throw 'Owned font preparation failed; retained stderr'}
 $r=Get-Content -Raw -LiteralPath (Join-Path $out "repeat-$repeat/native-reached-font319.json")|ConvertFrom-Json
 if($r.status -ne 'PASS_EXPLICIT_ROOT_FONT_REPLAY_ONLY' -or $r.profiles.Count -ne 2){throw 'Incomplete reached font evidence'}
 foreach($p in $r.profiles){if($p.commands -ne 1049 -or $p.rebuilds -ne 1049 -or $p.activeGdiCalls -ne 0){throw 'Incomplete reached font callback proof'}}
}
if((Get-FileHash (Join-Path $out 'repeat-0/native-reached-font319.json')).Hash -ne (Get-FileHash (Join-Path $out 'repeat-1/native-reached-font319.json')).Hash){throw 'Reached font replay differs between fresh processes'}
'PASS:four explicit-root profiles consume all1049 reached font callbacks; native startup/text/clock/save/factory/video/gameplay remain open.'
