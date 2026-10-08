param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$out=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $out.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)-or(Test-Path -LiteralPath $out)){throw 'Fresh workspace occurrence evidence required'}
New-Item -ItemType Directory -Path $out|Out-Null
foreach($repeat in 0..1){
 $info=[Diagnostics.ProcessStartInfo]::new('dotnet');$info.UseShellExecute=$false;$info.CreateNoWindow=$true;$info.WorkingDirectory=$root;$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
 foreach($arg in @('Tools/Probes/CombatBoundaryProbe/bin/Debug/net8.0/CombatBoundaryProbe.dll',$root,(Join-Path $out "repeat-$repeat"),'--native-adv-startup334')){$info.ArgumentList.Add($arg)}
 $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
 if(-not $process.WaitForExit(180000)){$process.Kill($true);throw 'Owned occurrence replay timeout'}
 [IO.File]::WriteAllText((Join-Path $out "stdout-$repeat.log"),$stdout.Result);[IO.File]::WriteAllText((Join-Path $out "stderr-$repeat.log"),$stderr.Result)
 if($process.ExitCode -ne 0){throw 'Owned occurrence replay failed; retained stderr'}
 $r=Get-Content -Raw -LiteralPath (Join-Path $out "repeat-$repeat/native-adv-startup334.json")|ConvertFrom-Json
 if($r.status -ne 'PASS_NATIVE_ADV_STARTUP_LAYOUT_SCOPE' -or $r.layouts -ne 9 -or $r.history -ne 9 -or $r.occurrences -ne 9 -or $r.executed -ne 14 -or $r.stopOpcode -ne 113 -or $r.stopOffset -ne 508 -or $r.activeUploadDelta -ne 0 -or -not $r.rngUnchanged){throw 'Incomplete native ADV startup layout proof'}
}
if((Get-FileHash (Join-Path $out 'repeat-0/native-adv-startup334.json')).Hash -ne (Get-FileHash (Join-Path $out 'repeat-1/native-adv-startup334.json')).Hash){throw 'Fresh occurrence replay differs between processes'}
'PASS: nine native ADV layout/history definitions and canonical ordinary source allocations; native reset/glyph/history/factory/timing/save/gameplay remain open.'
