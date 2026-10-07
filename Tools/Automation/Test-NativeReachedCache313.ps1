param([Parameter(Mandatory=$true)][string]$ArtifactDirectory,[switch]$VerifyExisting)
$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $output.StartsWith($taskRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Evidence outside workspace'}
if(-not $VerifyExisting){
 if(Test-Path -LiteralPath $output){throw 'Fresh physical evidence required'}
 New-Item -ItemType Directory -Path $output|Out-Null
 function Invoke-SourceOwned([string[]]$Arguments,[string]$Stem){
  $info=[Diagnostics.ProcessStartInfo]::new('dotnet');$info.UseShellExecute=$false;$info.CreateNoWindow=$true;$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
  foreach($arg in $Arguments){$info.ArgumentList.Add($arg)}
  $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
  if(-not $process.WaitForExit(180000)){$process.Kill($true);throw 'Owned physical source timeout'}
  [IO.File]::WriteAllText((Join-Path $output "$Stem.stdout.log"),$stdout.Result);[IO.File]::WriteAllText((Join-Path $output "$Stem.stderr.log"),$stderr.Result)
  if($process.ExitCode -ne 0){throw "Physical source probe failed: $Stem"}
 }
 Invoke-SourceOwned @('build','Tools/Probes/CombatBoundaryProbe','-v','quiet','-clp:ErrorsOnly') 'build'
 foreach($repeat in 0..1){Invoke-SourceOwned @('run','--no-build','--project','Tools/Probes/CombatBoundaryProbe','--',$taskRoot,(Join-Path $output "repeat-$repeat"),'--native-source-physical313') "repeat-$repeat"}
}
foreach($repeat in 0..1){
 $report=Get-Content -Raw -LiteralPath (Join-Path $output "repeat-$repeat/native-reached-source-physical313.json")|ConvertFrom-Json
 if($report.status -ne 'PASS_SCOPED_PHYSICAL_RECIPES' -or $report.checks -ne 72805758 -or $report.pixels -ne 18201324 -or $report.variants -ne 51 -or $report.children -ne 171 -or $report.loads -ne 51 -or $report.activeUploadDelta -ne 0 -or $report.activeGridDelta -ne 0){throw 'Incomplete reached physical recipe/binding proof'}
}
'PASS:51 physical logical source variants/171 children/18,201,324 pixels, canonical load/retirement and no load upload/grid work. Full private/font/clock prefix/save/factory/video/gameplay remain gates.'
