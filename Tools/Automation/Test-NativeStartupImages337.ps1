param([Parameter(Mandatory=$true)][string]$ArtifactDirectory,[switch]$FontStartup,[switch]$DeviceBindings,[switch]$Background,[switch]$ScriptPreloads,[switch]$SharedCanvas,[switch]$Init2Frontier,[switch]$BootCatalog,[switch]$InitialRootRun,[switch]$Opening,[switch]$OpeningManager,[switch]$OpeningResume)
# 2026-10-14 (gate-3 milestones 529/531): authored-recipe assertions moved from the probe into runtime fail-closed preconditions (Sys4CanonicalColdResources/Fonts/Session).
# They still execute, but no longer count in the probe's 'checks'. Floors lowered by exactly the moved count per path, verified against prior evidence:
# images 38->23 (-15: 9 layout definitions, 3 key recipe, 3 SYSTEM4 image sites); font 34->16 (-18: +2 font profile, +1 fresh catalog);
# bindings 300->282 (-18, observed 305->287); background 1179677->1179658 (-19: +1 background precondition). Status/executed/stop pins unchanged.
$ErrorActionPreference='Stop'
if($OpeningResume){$OpeningManager=$true};if($OpeningManager){$Opening=$true}
$root=(Get-Location).Path
$out=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $out.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)-or(Test-Path -LiteralPath $out)){throw 'Fresh workspace startup image evidence required'}
New-Item -ItemType Directory -Path $out|Out-Null
foreach($repeat in 0..1){
 $info=[Diagnostics.ProcessStartInfo]::new('dotnet');$info.UseShellExecute=$false;$info.CreateNoWindow=$true;$info.WorkingDirectory=$root;$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
 $mode=if($OpeningResume){'--native-startup-opening-resume356'}elseif($OpeningManager){'--native-startup-opening-manager354'}elseif($Opening){'--native-startup-opening353'}elseif($InitialRootRun){'--native-startup-entry352'}elseif($BootCatalog){'--native-startup-catalog351'}elseif($Init2Frontier){'--native-startup-init2-frontier350'}elseif($SharedCanvas){'--native-startup-canvas350'}elseif($ScriptPreloads){'--native-startup-preload349'}elseif($Background){'--native-startup-background348'}elseif($DeviceBindings){'--native-startup-bindings347'}elseif($FontStartup){'--native-startup-font342'}else{'--native-startup-images337'}
 foreach($arg in @('Tools/Probes/CombatBoundaryProbe/bin/Debug/net8.0/CombatBoundaryProbe.dll',$root,(Join-Path $out "repeat-$repeat"),$mode)){$info.ArgumentList.Add($arg)}
 $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
 if(-not $process.WaitForExit(180000)){$process.Kill($true);throw 'Owned startup image timeout'}
 [IO.File]::WriteAllText((Join-Path $out "stdout-$repeat.log"),$stdout.Result);[IO.File]::WriteAllText((Join-Path $out "stderr-$repeat.log"),$stderr.Result)
 if($process.ExitCode -ne 0){throw 'Owned startup image failed; retained stderr'}
 $name=if($Opening -or $InitialRootRun -or $BootCatalog -or $SharedCanvas -or $Init2Frontier){'native-startup-canvas350.json'}elseif($ScriptPreloads){'native-startup-preload349.json'}elseif($Background){'native-startup-background348.json'}elseif($DeviceBindings){'native-startup-bindings347.json'}elseif($FontStartup){'native-startup-font342.json'}else{'native-startup-images337.json'}
 $r=Get-Content -Raw -LiteralPath (Join-Path $out "repeat-$repeat/$name")|ConvertFrom-Json
 if($Opening){
  $expectedCreated=if($OpeningResume){11}else{10};if($r.status -ne 'PASS_SCOPED_NATIVE_OPENING_WAIT' -or $r.executed -ne 89236 -or $r.stopReason -ne 'Waiting' -or $r.stopOpcode -ne 540 -or $r.stopOffset -ne 652 -or $r.resumeOffset -ne 656 -or $r.loaded -ne 4 -or $r.created -ne $expectedCreated -or $r.rebuilds -ne 10 -or -not $r.epochCurrent -or $r.activeGdiCallDelta -ne 0 -or $r.activeUploadDelta -ne 0 -or -not $r.rngUnchanged){throw 'Incomplete authored opening pre-wait proof'}
  $openingState=Get-Content -Raw -LiteralPath (Join-Path $out "repeat-$repeat/native-opening353-state.json")|ConvertFrom-Json
  if($openingState.status -ne 'PASS_SCOPED_NATIVE_OPENING_WAIT' -or $openingState.scriptResource -ne 17731 -or $openingState.pending -ne 1 -or $openingState.managerDraws -ne 0 -or $openingState.records.Count -ne 3 -or $openingState.images.Count -ne 4){throw 'Incomplete canonical opening record ownership'}
  if($OpeningManager){
   $managerState=Get-Content -Raw -LiteralPath (Join-Path $out "repeat-$repeat/native-opening354-manager.json")|ConvertFrom-Json
   if($managerState.status -ne 'PASS_SCOPED_CANONICAL_OPENING_MANAGER' -or $managerState.samples.Count -ne 10 -or $managerState.comparedPixels -ne 5898240 -or $managerState.activeUploadDelta -ne 0 -or -not $managerState.rngUnchanged){throw 'Incomplete canonical opening manager pixel proof'}
   if($repeat -eq 1 -and (Get-FileHash (Join-Path $out 'repeat-0/native-opening354-manager.json')).Hash -ne (Get-FileHash (Join-Path $out 'repeat-1/native-opening354-manager.json')).Hash){throw 'Canonical opening manager replay differs'}
  }
  if($OpeningResume){
   $resumeState=Get-Content -Raw -LiteralPath (Join-Path $out "repeat-$repeat/native-opening356-resume.json")|ConvertFrom-Json
   if($resumeState.status -ne 'PASS_SCOPED_AUTHORED_OPENING_RESUME' -or $resumeState.executed -ne 4 -or $resumeState.stopReason -ne 'UnsupportedOpcode' -or $resumeState.stopOpcode -ne 527 -or $resumeState.stopOffset -ne 792 -or $resumeState.created -ne 11 -or $resumeState.activeUploadDelta -ne 0 -or -not $resumeState.rngUnchanged){throw 'Incomplete canonical opening wait resume proof'}
   if($repeat -eq 1 -and (Get-FileHash (Join-Path $out 'repeat-0/native-opening356-resume.json')).Hash -ne (Get-FileHash (Join-Path $out 'repeat-1/native-opening356-resume.json')).Hash){throw 'Authored opening wait resume differs'}
  }
  continue
 }
 if($InitialRootRun){
  if($r.status -ne 'PASS_SCOPED_NATIVE_INITIAL_ROOT_RUN' -or $r.executed -ne 89217 -or $r.stopReason -ne 'StepLimit' -or $r.stopOpcode -ne 0 -or $r.stopOffset -ne 2568 -or $r.rebuilds -ne 10 -or -not $r.epochCurrent -or $r.activeGdiCallDelta -ne 0 -or $r.activeUploadDelta -ne 0 -or -not $r.rngUnchanged){throw 'Incomplete native initial root flag proof'}
  continue
 }
 if($BootCatalog){
  if($r.status -ne 'PASS_SCOPED_NATIVE_BOOT_CATALOG' -or $r.executed -ne 89216 -or $r.stopReason -ne 'UnsupportedOpcode' -or $r.stopOpcode -ne 304 -or $r.stopOffset -ne 2556 -or $r.rebuilds -ne 10 -or -not $r.epochCurrent -or $r.activeUploadDelta -ne 0 -or -not $r.rngUnchanged){throw 'Incomplete native catalog startup owner or changed display query frontier'}
  continue
 }
 if($Init2Frontier){
  if($r.status -ne 'PASS_SCOPED_NATIVE_INIT2_CANVAS' -or $r.executed -ne 89209 -or $r.stopReason -ne 'InvalidOperand' -or $r.stopOpcode -ne 421 -or $r.stopOffset -ne 2456 -or $r.loaded -ne 3 -or $r.created -ne 10 -or $r.whitePixels -ne 589824 -or -not $r.init2GlobalSha256 -or $r.activeUploadDelta -ne 0 -or -not $r.rngUnchanged){throw 'Incomplete independent INIT2/canvas proof or changed family-selection frontier'}
  continue
 }
 if($SharedCanvas){
  if($r.status -ne 'PASS_SCOPED_NATIVE_SHARED_CANVAS' -or $r.executed -ne 12162 -or $r.stopReason -ne 'StepLimit' -or $r.stopOpcode -ne 0 -or $r.stopOffset -ne 2348 -or $r.resumeOffset -ne 2348 -or $r.loaded -ne 3 -or $r.created -ne 10 -or $r.whitePixels -ne 589824 -or $r.activeUploadDelta -ne 0 -or -not $r.rngUnchanged){throw 'Incomplete authored shared canvas prefix'}
  continue
 }
 if($ScriptPreloads){
  if($r.status -ne 'PASS_SCOPED_NATIVE_SCRIPT_PRELOAD' -or $r.executed -ne 12156 -or $r.stopReason -ne 'StepLimit' -or $r.stopOpcode -ne 0 -or $r.stopOffset -ne 2140 -or $r.loads -ne 3 -or $r.activations -ne 0 -or $r.activeUploadDelta -ne 0 -or -not $r.rngUnchanged){throw 'Incomplete native preload prefix; bounded research stop differs'}
  continue
 }
 if($Background){
  if($r.status -ne 'PASS_SCOPED_NATIVE_PRIVATE_BACKGROUND' -or $r.executed -ne 12153 -or $r.stopReason -ne 'UnsupportedOpcode' -or $r.stopOpcode -ne 6 -or $r.stopOffset -ne 2080 -or $r.pixels -ne 1179648 -or $r.occurrences -ne 2 -or $r.rebuilds -ne 4 -or $r.checks -lt 1179658 -or $r.activeUploadDelta -ne 0 -or -not $r.rngUnchanged){throw 'Incomplete private background proof or changed exact context-load frontier'}
  continue
 }
 if($DeviceBindings){
  if($r.status -ne 'PASS_SCOPED_NATIVE_DEVICE_BINDINGS' -or $r.executed -ne 12151 -or $r.stopReason -ne 'UnsupportedOpcode' -or $r.stopOpcode -ne 602 -or $r.stopOffset -ne 2056 -or $r.rebuilds -ne 4 -or $r.checks -lt 282 -or $r.activeUploadDelta -ne 0 -or -not $r.rngUnchanged){throw 'Incomplete binding owner proof or changed exact background frontier'}
  continue
 }
 if($FontStartup){
  if($r.status -ne 'PASS_SCOPED_STARTUP_FONT_JOIN' -or $r.executed -ne 12136 -or $r.stopReason -ne 'UnsupportedOpcode' -or $r.stopOpcode -ne 268 -or $r.stopOffset -ne 1756 -or $r.rebuilds -ne 4 -or $r.catalogIndex -ne -1 -or $r.knownBytes -ne 157 -or $r.checks -lt 16 -or $r.activeUploadDelta -ne 0 -or -not $r.rngUnchanged){throw 'Incomplete font/startup owner proof or changed exact keyboard frontier'}
  continue
 }
 if($r.status -ne 'PASS_STARTUP_IMAGE_PREPARATION_SCOPE' -or $r.images -ne 3 -or $r.loaded -ne 1 -or $r.executed -ne 28 -or $r.stopReason -ne 'UnsupportedOpcode' -or $r.stopOpcode -ne 120 -or $r.stopOffset -ne 804 -or $r.checks -lt 23 -or $r.activeUploadDelta -ne 0 -or -not $r.rngUnchanged){throw 'Incomplete startup image/indicator proof or changed exact font frontier'}
}
if((Get-FileHash (Join-Path $out "repeat-0/$name")).Hash -ne (Get-FileHash (Join-Path $out "repeat-1/$name")).Hash){throw 'Fresh startup owner replay differs'}
'PASS: native startup image preparation/load scope; frontier retained numerically, production/timing/save/gameplay open.'
