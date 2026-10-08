param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$out=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $out.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)-or(Test-Path -LiteralPath $out)){throw 'Fresh workspace occurrence evidence required'}
New-Item -ItemType Directory -Path $out|Out-Null
foreach($repeat in 0..1){
 $info=[Diagnostics.ProcessStartInfo]::new('dotnet');$info.UseShellExecute=$false;$info.CreateNoWindow=$true;$info.WorkingDirectory=$root;$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
 foreach($arg in @('Tools/Probes/CombatBoundaryProbe/bin/Debug/net8.0/CombatBoundaryProbe.dll',$root,(Join-Path $out "repeat-$repeat"),'--native-joined-control331')){$info.ArgumentList.Add($arg)}
 $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
 if(-not $process.WaitForExit(180000)){$process.Kill($true);throw 'Owned occurrence replay timeout'}
 [IO.File]::WriteAllText((Join-Path $out "stdout-$repeat.log"),$stdout.Result);[IO.File]::WriteAllText((Join-Path $out "stderr-$repeat.log"),$stderr.Result)
 if($process.ExitCode -ne 0){throw 'Owned occurrence replay failed; retained stderr'}
 $r=Get-Content -Raw -LiteralPath (Join-Path $out "repeat-$repeat/native-joined-control331.json")|ConvertFrom-Json
 if($r.status -ne 'PASS_JOINED_COLD_CONTROL_ONLY' -or $r.commands -ne 18637 -or $r.controlCommands -ne 53 -or $r.viewCommands -ne 81 -or $r.records -ne 295 -or $r.unknownQueries -ne 0 -or $r.sourceCommands -ne 7547 -or $r.draws -ne 345 -or $r.occurrences -ne 294 -or $r.activeUploadDelta -ne 0 -or $r.activeGridDelta -ne 0 -or -not $r.rngUnchanged){throw 'Incomplete joined record-control/view replay'}
}
if((Get-FileHash (Join-Path $out 'repeat-0/native-joined-control331.json')).Hash -ne (Get-FileHash (Join-Path $out 'repeat-1/native-joined-control331.json')).Hash){throw 'Fresh occurrence replay differs between processes'}
'PASS: joined cold control words/view/range and complete producer setters; manager clock/aging/startup/save/factory/video/gameplay remain open.'
