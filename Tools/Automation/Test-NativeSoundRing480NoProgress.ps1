param([string]$Output='Tools/Artifacts/CombatC3Animated/NativeSoundRing480NoProgress')
$ErrorActionPreference='Stop';$root=(Get-Location).Path;$outputPath=[IO.Path]::GetFullPath((Join-Path $root $Output));if(Test-Path -LiteralPath $outputPath){throw 'Fresh rejection evidence directory required'}
function Pin([string]$Path){@{path=$Path.Substring($root.Length+1).Replace('\','/');sha256=(Get-FileHash -LiteralPath $Path).Hash}}
$identityPath=Join-Path $root 'Tools/Artifacts/CombatC3Animated/NativeSoundRing480FiniteCompared/identity.json';$identity=Get-Content -LiteralPath $identityPath -Raw|ConvertFrom-Json
foreach($pin in $identity.binaries+$identity.sourcePins+$identity.protected){if((Get-FileHash -LiteralPath (Join-Path $root $pin.path)).Hash -ne $pin.sha256){throw 'Changed accepted finite proof identity'}}
$binary=Join-Path $root 'Tools/Artifacts/CombatC3Animated/NativeSoundRing480FiniteCompared/prepared/native_sound_ring480.exe';$input=Join-Path $root 'Tools/Artifacts/CombatC3Animated/NativeSoundRing480BoundedCompared/repeat-0/owned-ring-input480.bin';$pins=@((Pin $binary),(Pin $input),(Pin $identityPath),(Pin $PSCommandPath))
New-Item -ItemType Directory -Path $outputPath|Out-Null;$reports=@()
for($repeat=0;$repeat -lt 2;$repeat++){
 $start=[Diagnostics.ProcessStartInfo]::new($binary);$start.UseShellExecute=$false;$start.CreateNoWindow=$true;$start.WindowStyle='Hidden';$start.RedirectStandardOutput=$true;$start.RedirectStandardError=$true;foreach($arg in @((Join-Path $root 'Original Translated Game/age.exe'),$input)){$start.ArgumentList.Add($arg)}
 $watch=[Diagnostics.Stopwatch]::StartNew();$process=[Diagnostics.Process]::Start($start);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync();$timedOut=-not $process.WaitForExit(60000);if($timedOut){$process.Kill();$process.WaitForExit()};$watch.Stop();$errorText=$stderr.GetAwaiter().GetResult();$log=Join-Path $outputPath "repeat-$repeat"
 [IO.File]::WriteAllText($log+'.stdout.txt',$stdout.GetAwaiter().GetResult());[IO.File]::WriteAllText($log+'.stderr.txt',$errorText)
 @{exitCode=$process.ExitCode;timedOut=$timedOut;seconds=$watch.Elapsed.TotalSeconds;binary=$pins[0];fixture=$pins[1]}|ConvertTo-Json -Depth 6|Set-Content -LiteralPath ($log+'.process.json')
 if($timedOut -or $process.ExitCode -ne 4 -or $errorText.Trim() -ne 'FAIL:bounded scripted decoder progress'){throw 'Expected native no-progress fixture rejection not established'}
 $process.Dispose();$reports+=@((Pin ($log+'.process.json')),(Pin ($log+'.stderr.txt')))
}
foreach($pin in $pins+$identity.protected){if((Get-FileHash -LiteralPath (Join-Path $root $pin.path)).Hash -ne $pin.sha256){throw 'Identity changed during native no-progress proof'}}
@{status='PASS_EXPECTED_BOUNDED_NATIVE_SCRIPTED_NOPROGRESS';reports=$reports;pins=$pins;scope='Same native480 family binary consumes retained bad scripted fixture through case3/action2 and reaches10000-call guard twice. Native matches managed no-progress condition;fixture callback exits safely. Does not establish native logical retirement,real Ogg/malformed-stream handling or a runtime fix.'}|ConvertTo-Json -Depth 8|Set-Content -LiteralPath (Join-Path $outputPath 'identity.json')
'PASS: native and managed share retained scripted EOF no-progress condition; no runtime behavior changed.'
