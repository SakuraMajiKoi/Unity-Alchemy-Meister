param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$out=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $out.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)-or(Test-Path -LiteralPath $out)){throw 'Fresh workspace reset evidence required'}
New-Item -ItemType Directory -Path $out|Out-Null
foreach($repeat in 0..1){
 $info=[Diagnostics.ProcessStartInfo]::new('dotnet');$info.UseShellExecute=$false;$info.CreateNoWindow=$true;$info.WorkingDirectory=$root;$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
 foreach($arg in @('Tools/Probes/CombatBoundaryProbe/bin/Debug/net8.0/CombatBoundaryProbe.dll',$root,(Join-Path $out "repeat-$repeat"),'--native-adv-reset336')){$info.ArgumentList.Add($arg)}
 $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
 if(-not $process.WaitForExit(180000)){$process.Kill($true);throw 'Owned native ADV reset timeout'}
 [IO.File]::WriteAllText((Join-Path $out "stdout-$repeat.log"),$stdout.Result);[IO.File]::WriteAllText((Join-Path $out "stderr-$repeat.log"),$stderr.Result)
 if($process.ExitCode -ne 0){throw 'Owned native ADV reset failed; retained stderr'}
 $r=Get-Content -Raw -LiteralPath (Join-Path $out "repeat-$repeat/native-adv-reset336.json")|ConvertFrom-Json
 if($r.status -ne 'PASS_NATIVE_ADV_PRISTINE_RESET_SCOPE' -or $r.layouts -ne 9 -or $r.resets -ne 9 -or $r.history -ne 18 -or $r.executed -ne 24 -or $r.stopOpcode -ne 505 -or $r.stopOffset -ne 644 -or $r.zeroPixels -le 0 -or $r.activeUploadDelta -ne 0 -or -not $r.rngUnchanged){throw 'Incomplete native ADV reset proof'}
}
if((Get-FileHash (Join-Path $out 'repeat-0/native-adv-reset336.json')).Hash -ne (Get-FileHash (Join-Path $out 'repeat-1/native-adv-reset336.json')).Hash){throw 'Fresh reset replay differs between processes'}
'PASS: native pristine startup reset/physical clear/descriptor snapshots; populated glyph/read-history/factory/save/timing/gameplay remain open.'
