param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$out=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $out.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)-or(Test-Path -LiteralPath $out)){throw 'Fresh workspace occurrence evidence required'}
New-Item -ItemType Directory -Path $out|Out-Null
foreach($repeat in 0..1){
 $info=[Diagnostics.ProcessStartInfo]::new('dotnet');$info.UseShellExecute=$false;$info.CreateNoWindow=$true;$info.WorkingDirectory=$root;$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
 foreach($arg in @('Tools/Probes/CombatBoundaryProbe/bin/Debug/net8.0/CombatBoundaryProbe.dll',$root,(Join-Path $out "repeat-$repeat"),'--native-source-occurrences322')){$info.ArgumentList.Add($arg)}
 $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
 if(-not $process.WaitForExit(180000)){$process.Kill($true);throw 'Owned occurrence replay timeout'}
 [IO.File]::WriteAllText((Join-Path $out "stdout-$repeat.log"),$stdout.Result);[IO.File]::WriteAllText((Join-Path $out "stderr-$repeat.log"),$stderr.Result)
 if($process.ExitCode -ne 0){throw 'Owned occurrence replay failed; retained stderr'}
 $r=Get-Content -Raw -LiteralPath (Join-Path $out "repeat-$repeat/native-reached-occurrences322.json")|ConvertFrom-Json
 if($r.status -ne 'PASS_FRESH_WRITER_HISTORY_METADATA_GAPS' -or $r.prepared -ne 294 -or $r.consumed -ne 294 -or $r.commandCount -ne 7547 -or $r.knownChannels -ne 2880000 -or $r.unknownQueries -ne 10 -or $r.activeUploadDelta -ne 0 -or $r.activeGridDelta -ne 0){throw 'Incomplete exact occurrence writer replay'}
}
if((Get-FileHash (Join-Path $out 'repeat-0/native-reached-occurrences322.json')).Hash -ne (Get-FileHash (Join-Path $out 'repeat-1/native-reached-occurrences322.json')).Hash){throw 'Fresh occurrence replay differs between processes'}
'PASS:all294 exact native cold allocations consumed once in7547-command writer replay; ten initial metadata queries and font/text/clock/save/factory/video/gameplay remain open.'
