param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$out=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $out.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)-or(Test-Path -LiteralPath $out)){throw 'Fresh workspace text evidence required'}
New-Item -ItemType Directory -Path $out|Out-Null
foreach($repeat in 0..1){
 $info=[Diagnostics.ProcessStartInfo]::new('dotnet');$info.UseShellExecute=$false;$info.CreateNoWindow=$true;$info.WorkingDirectory=$root;$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
 foreach($arg in @('Tools/Probes/CombatBoundaryProbe/bin/Debug/net8.0/CombatBoundaryProbe.dll',$root,(Join-Path $out "repeat-$repeat"),'--native-text-recipes321')){$info.ArgumentList.Add($arg)}
 $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
 if(-not $process.WaitForExit(180000)){$process.Kill($true);throw 'Owned text preparation timeout'}
 [IO.File]::WriteAllText((Join-Path $out "stdout-$repeat.log"),$stdout.Result);[IO.File]::WriteAllText((Join-Path $out "stderr-$repeat.log"),$stderr.Result)
 if($process.ExitCode -ne 0){throw 'Owned text preparation failed; retained stderr'}
 $r=Get-Content -Raw -LiteralPath (Join-Path $out "repeat-$repeat/native-reached-text-recipes321.json")|ConvertFrom-Json
 if($r.status -ne 'PASS_REACHED_COLD_TEXT_RECIPES_ONLY' -or $r.ordinary -ne 289 -or $r.numeric -ne 56 -or $r.digitEventsExcluded -ne 1021 -or $r.inputs -ne 142371 -or $r.rng -ne 2888055511){throw 'Incomplete reached direct text evidence'}
}
if((Get-FileHash (Join-Path $out 'repeat-0/native-reached-text-recipes321.json')).Hash -ne (Get-FileHash (Join-Path $out 'repeat-1/native-reached-text-recipes321.json')).Hash){throw 'Reached text recipes differ between fresh processes'}
'PASS:two fresh captures/packed glyph recipes for345 direct draws; active source/cache/font replay and native startup remain open.'
