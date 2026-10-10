param([string]$Output='Tools/Artifacts/CombatC3Animated/PhysicalSound490Compared')
# Managed physical Sound owner490 (0048A710/0048A7B0/0048A570/0048BB00) with codec489,
# compared with actual native485 physical observations; twice on .NET8, once in Unity.
$ErrorActionPreference='Stop';$root=(Get-Location).Path;$outputPath=[IO.Path]::GetFullPath((Join-Path $root $Output));$allowed=[IO.Path]::GetFullPath((Join-Path $root 'Tools/Artifacts'))+[IO.Path]::DirectorySeparatorChar
if(-not $outputPath.StartsWith($allowed,[StringComparison]::OrdinalIgnoreCase)-or(Test-Path -LiteralPath $outputPath)){throw 'Fresh owned evidence required'}
function Pin([string]$Path){@{path=[IO.Path]::GetFullPath($Path).Substring($root.Length+1).Replace('\','/');sha256=(Get-FileHash -LiteralPath $Path).Hash}}
function Verify($Refs){foreach($ref in $Refs){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw "Changed identity:$($ref.path)"}}}
function Owned([string]$Executable,[string[]]$Arguments,[string]$Log,[int]$Timeout){
 $info=[Diagnostics.ProcessStartInfo]::new($Executable);$info.UseShellExecute=$false;$info.CreateNoWindow=$true;$info.WindowStyle='Hidden';$info.WorkingDirectory=$root;$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true;foreach($argument in $Arguments){$info.ArgumentList.Add($argument)}
 $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync();$watch=[Diagnostics.Stopwatch]::StartNew();$timeout=-not $process.WaitForExit($Timeout);if($timeout){$process.Kill($true);$process.WaitForExit()};$watch.Stop()
 [IO.File]::WriteAllText($Log+'.stdout.log',$stdout.GetAwaiter().GetResult());[IO.File]::WriteAllText($Log+'.stderr.log',$stderr.GetAwaiter().GetResult());@{exitCode=$process.ExitCode;timedOut=$timeout;seconds=$watch.Elapsed.TotalSeconds}|ConvertTo-Json|Set-Content -LiteralPath ($Log+'.process.json');if($timeout-or$process.ExitCode-ne0){throw "Owned process failed:$Log"};$process.Dispose()
}
$combat=Join-Path $root 'Tools/Artifacts/CombatC3Animated'
$codecPath=Join-Path $combat 'OggCodecWorker489Acceptance.json';$codecManifest=Get-Content -LiteralPath $codecPath -Raw|ConvertFrom-Json;Verify $codecManifest.regressions;Verify $codecManifest.protected
$physicalPath=Join-Path $combat 'NativePhysicalSound485Acceptance.json';$physical=Get-Content -LiteralPath $physicalPath -Raw|ConvertFrom-Json;Verify $physical.reports;Verify $physical.protected
$bindingsPath=Join-Path $combat 'NativeSound365Bindings/identity.json';$bootstrapPath=Join-Path $combat 'NativeSound365Bootstrap/identity.json';$setupPath=Join-Path $combat 'NativeBufferRetirement483Functions/function-0048bb00.txt'
$exports=@((Pin (Join-Path $combat 'NativeSound365Bindings/function-0048a710.txt')),(Pin (Join-Path $combat 'NativeSound365Bindings/function-0048a7b0.txt')),(Pin (Join-Path $combat 'NativeSound365Bootstrap/function-0048a570.txt')),(Pin $setupPath),(Pin (Join-Path $combat 'NativeSound372BankPolicy/function-0048af80.txt')))
$worker=Join-Path $combat 'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe';$dll=Join-Path $combat 'ManagedOgg384Final/x86/ogg_codec_candidate382.dll'
if(@($codecManifest.regressions|Where-Object{$_.path.EndsWith('kamidori_ogg_codec_worker489.exe')}).Count-ne1){throw 'Codec worker not pinned by489'}
$workerSha=(Get-FileHash -LiteralPath $worker).Hash
$fixture=Join-Path $combat 'NativePhysicalSound485FreshFixtureCompared/owned-long-silence-0.ogg';$native=Join-Path $combat 'NativePhysicalSound485FreshFixtureCompared/repeat-0.json'
$age=@($physical.protected|Where-Object{$_.path -eq 'Original Translated Game/age.exe'})[0]
New-Item -ItemType Directory -Path $outputPath|Out-Null
Owned 'python.exe' @('-I','Tools/Automation/Check-NativeNotifyIid490.py',(Join-Path $root $age.path),$age.sha256) (Join-Path $outputPath 'native-iid') 60000
Owned 'python.exe' @('-I','Tools/Automation/Prepare-PhysicalSound490.py','--output',(Join-Path $outputPath 'prepared')) (Join-Path $outputPath 'prepare') 60000
Owned 'dotnet.exe' @('build',(Join-Path $outputPath 'prepared/Host.csproj'),'--configuration','Release','--output',(Join-Path $outputPath 'host')) (Join-Path $outputPath 'host-build') 300000
$hostAssembly=Join-Path $outputPath 'host/Host.dll';$binaries=@((Pin $hostAssembly),(Pin $worker),(Pin $dll));$reports=@();$deterministic=@()
for($repeat=0;$repeat-lt2;$repeat++){
 $run=Join-Path $outputPath "repeat-$repeat"
 Owned 'dotnet.exe' @($hostAssembly,$run,$dll,$worker,$workerSha,$fixture,$native) $run 300000
 $report=Join-Path $run 'physical490.json';$result=Get-Content -LiteralPath $report -Raw|ConvertFrom-Json
 if($result.status-ne'PASS_SCOPED_MANAGED_PHYSICAL_SOUND'-or$result.cases-ne4-or$result.notifications-ne20){throw 'Incomplete managed physical comparison'}
 $deterministic+=,(@($result.rows|ForEach-Object{[ordered]@{initial=$_.initial;loop=$_.loop;sequence=$_.sequence;counters=$_.counters;mask=$_.mask;ring=$_.ringSha256;control=$_.control;codec=$_.codecDiagnostics}})|ConvertTo-Json -Depth 6 -Compress)
 $reports+=@(Pin $report);Verify ($binaries+$physical.protected)
}
if($deterministic[0]-ne$deterministic[1]){throw 'Managed physical observations differ between repeats'}
$version=Get-Content -LiteralPath 'Ported Game/ProjectSettings/ProjectVersion.txt' -Raw;if($version-notmatch 'm_EditorVersion: 6000.5.8f1'){throw 'Pinned editor version changed'}
$editor='C:/Program Files/Unity/Hub/Editor/6000.5.8f1/Editor/Unity.exe';if(Get-Process Unity -ErrorAction SilentlyContinue){throw 'Another Unity editor owns the project'}
$unity=Join-Path $outputPath 'unity'
Owned $editor @('-batchmode','-quit','-projectPath',(Join-Path $root 'Ported Game'),'-executeMethod','Kamidori.Editor.NativeDirectSoundProbe.Run','-physicalArtifacts',$unity,'-codecWorker',$worker,'-codecWorkerSha',$workerSha,'-codecDll',$dll,'-physicalFixture',$fixture,'-physicalNative',$native,'-logFile',(Join-Path $outputPath 'unity.log')) (Join-Path $outputPath 'unity-process') 600000
$log=Join-Path $outputPath 'unity.log';$released=$false;$watch=[Diagnostics.Stopwatch]::StartNew()
while(-not $released -and $watch.ElapsedMilliseconds -lt 60000){try{$stream=[IO.File]::Open($log,'Open','Read','None');$stream.Dispose();$released=$true}catch [IO.IOException]{Start-Sleep -Milliseconds 100}}
if(-not $released){throw 'Unity log ownership not released'}
$unityReport=Get-Content -LiteralPath (Join-Path $unity 'unity-physical490.json') -Raw|ConvertFrom-Json
if($unityReport.status-ne'PASS_SCOPED_UNITY_MANAGED_PHYSICAL_SOUND'-or$unityReport.cases-ne4-or$unityReport.notifications-ne20-or$unityReport.editorVersion-ne'6000.5.8f1'-or$unityReport.hostPointerBytes-ne8){throw 'Incomplete Unity physical proof'}
$sources=(Get-Content -LiteralPath (Join-Path $outputPath 'prepared/source-pins.json') -Raw|ConvertFrom-Json)+@((Pin (Join-Path $root 'Ported Game/Assets/Editor/NativeDirectSoundProbe.cs')),(Pin (Join-Path $root 'Tools/Automation/Check-NativeNotifyIid490.py')),(Pin $PSCommandPath))
Verify ($sources+$binaries+$physical.protected)
[ordered]@{status='PASS_SCOPED_MANAGED_PHYSICAL_SOUND';reports=$reports;nativeIid=(Pin (Join-Path $outputPath 'native-iid.stdout.log'));unity=@{report=(Pin (Join-Path $unity 'unity-physical490.json'));log=(Pin $log);checks=$unityReport.checks;assembly=(Pin (Join-Path $root 'Ported Game/Library/ScriptAssemblies/Assembly-CSharp.dll'))};binaries=$binaries;sources=$sources;nativeExports=$exports;dependencies=@((Pin $codecPath),(Pin $physicalPath),(Pin $native),(Pin $fixture));protected=$physical.protected;scope='Managed0048A710/0048A7B0 bootstrap,0048A570 worker and0048BB00 physical channel with codec489 on owned silence:4 cases/20 actual DirectSound notifications twice on .NET8 and once in Unity editor Mono;every sequence,gate counter(including retained drain-stop -1),settled ring hash and mask equal native485. Explicit diagnostic prezero,gain fixture,owned hidden window and owned bank retirement order. No audible audio,canonical startup/window,persistence,gameplay timing,production or C3.'}|ConvertTo-Json -Depth 10|Set-Content -LiteralPath (Join-Path $outputPath 'identity.json')
'PASS managed physical Sound490 versus native485 twice and Unity host proof; factory off.'
