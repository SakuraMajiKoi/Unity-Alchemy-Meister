param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$out=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $out.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)-or(Test-Path -LiteralPath $out)){throw 'Fresh workspace occurrence evidence required'}
New-Item -ItemType Directory -Path $out|Out-Null
foreach($repeat in 0..1){
 $info=[Diagnostics.ProcessStartInfo]::new('dotnet');$info.UseShellExecute=$false;$info.CreateNoWindow=$true;$info.WorkingDirectory=$root;$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
 foreach($arg in @('Tools/Probes/CombatBoundaryProbe/bin/Debug/net8.0/CombatBoundaryProbe.dll',$root,(Join-Path $out "repeat-$repeat"),'--native-presentation-gaps330')){$info.ArgumentList.Add($arg)}
 $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
 if(-not $process.WaitForExit(180000)){$process.Kill($true);throw 'Owned occurrence replay timeout'}
 [IO.File]::WriteAllText((Join-Path $out "stdout-$repeat.log"),$stdout.Result);[IO.File]::WriteAllText((Join-Path $out "stderr-$repeat.log"),$stderr.Result)
 if($process.ExitCode -ne 0){throw 'Owned occurrence replay failed; retained stderr'}
 $r=Get-Content -Raw -LiteralPath (Join-Path $out "repeat-$repeat/native-presentation-gaps330.json")|ConvertFrom-Json
 if($r.status -ne 'PASS_SUPPLEMENTAL_NUMERIC_INVENTORY_ONLY' -or $r.anchors -ne 15897 -or $r.checks -ne 15897 -or $r.inputs -ne 142371 -or $r.rng -ne 2888055511 -or $r.eventCount -lt 1){throw 'Incomplete supplemental numeric inventory'}
}
if((Get-FileHash (Join-Path $out 'repeat-0/native-presentation-gaps330.json')).Hash -ne (Get-FileHash (Join-Path $out 'repeat-1/native-presentation-gaps330.json')).Hash){throw 'Fresh occurrence replay differs between processes'}
'PASS: supplemental numeric presentation/queue/wait inventory; native clock/manager/startup/save/factory/video/gameplay remain open.'
