param([string]$Output='Tools/Artifacts/CombatC3Animated/SoundGain491Compared')
# Native0048ACD0/0048BA50 physical gain491: exact context proof from pinned age.exe constants,
# managed attenuation and real DirectSound SetVolume twice on .NET8, once in Unity editor Mono.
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
$physicalPath=Join-Path $combat 'PhysicalSound490Acceptance.json';$physical=Get-Content -LiteralPath $physicalPath -Raw|ConvertFrom-Json;Verify $physical.regressions;Verify $physical.protected
$exports=@((Pin (Join-Path $combat 'BgmFadeOwnerContract/function-0048acd0.txt')),(Pin (Join-Path $combat 'NativeSound371Bank/function-0048b2f0.txt')),(Pin (Join-Path $combat 'NativeSound373BufferGates/function-0048ba50.txt')),(Pin (Join-Path $combat 'AudioOwnerConstructors/function-0048a620.txt')))
$worker=Join-Path $combat 'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe';$dll=Join-Path $combat 'ManagedOgg384Final/x86/ogg_codec_candidate382.dll';$workerSha=(Get-FileHash -LiteralPath $worker).Hash
$fixture=Join-Path $combat 'NativePhysicalSound485FreshFixtureCompared/owned-long-silence-0.ogg'
$age=@($physical.protected|Where-Object{$_.path -eq 'Original Translated Game/age.exe'})[0]
New-Item -ItemType Directory -Path $outputPath|Out-Null
$proof=Join-Path $outputPath 'attenuation491.json'
Owned 'python.exe' @('-I','Tools/Automation/Analyze-SoundGain491.py','--exe',(Join-Path $root $age.path),'--sha256',$age.sha256,'--output',$proof) (Join-Path $outputPath 'analysis') 900000
$proofReport=Get-Content -LiteralPath $proof -Raw|ConvertFrom-Json
if($proofReport.ambiguous.pc24_sse2.Count-ne0-or$proofReport.ambiguous.pc53_sse2.Count-ne0-or-not$proofReport.managedEmulationExact.pc24_sse2-or-not$proofReport.managedEmulationExact.pc53_sse2-or$proofReport.domain[1]-ne100000){throw 'Exact attenuation proof incomplete'}
$slim=Join-Path $outputPath 'unity-proof491.json'
Owned 'python.exe' @('-I','-c',"import json,sys;d=json.load(open(sys.argv[1]));json.dump(dict(tables=dict(pc24_sse2=d['tables']['pc24_sse2'],pc53_sse2=d['tables']['pc53_sse2'])),open(sys.argv[2],'w'))",$proof,$slim) (Join-Path $outputPath 'slim') 120000
Owned 'python.exe' @('-I','Tools/Automation/Prepare-SoundGain491.py','--output',(Join-Path $outputPath 'prepared')) (Join-Path $outputPath 'prepare') 60000
Owned 'dotnet.exe' @('build',(Join-Path $outputPath 'prepared/Host.csproj'),'--configuration','Release','--output',(Join-Path $outputPath 'host')) (Join-Path $outputPath 'host-build') 300000
$hostAssembly=Join-Path $outputPath 'host/Host.dll';$binaries=@((Pin $hostAssembly),(Pin $worker),(Pin $dll));$reports=@()
for($repeat=0;$repeat-lt2;$repeat++){
 $run=Join-Path $outputPath "repeat-$repeat"
 Owned 'dotnet.exe' @($hostAssembly,$run,$dll,$worker,$workerSha,$fixture,$proof) $run 600000
 $result=Get-Content -LiteralPath (Join-Path $run 'gain491.json') -Raw|ConvertFrom-Json
 if($result.status-ne'PASS_SCOPED_NATIVE_SOUND_GAIN'-or$result.compared-ne200002){throw 'Incomplete gain comparison'}
 $reports+=@(Pin (Join-Path $run 'gain491.json'));Verify ($binaries+$physical.protected)
}
if($reports[0].sha256-ne$reports[1].sha256){throw 'Gain reports differ between repeats'}
$version=Get-Content -LiteralPath 'Ported Game/ProjectSettings/ProjectVersion.txt' -Raw;if($version-notmatch 'm_EditorVersion: 6000.5.8f1'){throw 'Pinned editor version changed'}
$editor='C:/Program Files/Unity/Hub/Editor/6000.5.8f1/Editor/Unity.exe';if(Get-Process Unity -ErrorAction SilentlyContinue){throw 'Another Unity editor owns the project'}
$unity=Join-Path $outputPath 'unity'
Owned $editor @('-batchmode','-quit','-projectPath',(Join-Path $root 'Ported Game'),'-executeMethod','Kamidori.Editor.NativeSoundGainProbe.Run','-gainArtifacts',$unity,'-codecWorker',$worker,'-codecWorkerSha',$workerSha,'-codecDll',$dll,'-gainFixture',$fixture,'-gainProof',$slim,'-logFile',(Join-Path $outputPath 'unity.log')) (Join-Path $outputPath 'unity-process') 600000
$log=Join-Path $outputPath 'unity.log';$released=$false;$watch=[Diagnostics.Stopwatch]::StartNew()
while(-not $released -and $watch.ElapsedMilliseconds -lt 60000){try{$stream=[IO.File]::Open($log,'Open','Read','None');$stream.Dispose();$released=$true}catch [IO.IOException]{Start-Sleep -Milliseconds 100}}
if(-not $released){throw 'Unity log ownership not released'}
$unityReport=Get-Content -LiteralPath (Join-Path $unity 'unity-gain491.json') -Raw|ConvertFrom-Json
if($unityReport.status-ne'PASS_SCOPED_UNITY_NATIVE_SOUND_GAIN'-or$unityReport.compared-ne200002-or$unityReport.editorVersion-ne'6000.5.8f1'-or$unityReport.hostPointerBytes-ne8){throw 'Incomplete Unity gain proof'}
$sources=(Get-Content -LiteralPath (Join-Path $outputPath 'prepared/source-pins.json') -Raw|ConvertFrom-Json)+@((Pin (Join-Path $root 'Ported Game/Assets/Editor/NativeSoundGainProbe.cs')),(Pin (Join-Path $root 'Tools/Automation/Analyze-SoundGain491.py')),(Pin $PSCommandPath))
Verify ($sources+$binaries+$physical.protected)
[ordered]@{status='PASS_SCOPED_NATIVE_SOUND_GAIN';proof=(Pin $proof);reports=$reports;unity=@{report=(Pin (Join-Path $unity 'unity-gain491.json'));log=(Pin $log);checks=$unityReport.checks;assembly=(Pin (Join-Path $root 'Ported Game/Library/ScriptAssemblies/Assembly-CSharp.dll'))};binaries=$binaries;sources=$sources;nativeExports=$exports;dependencies=@((Pin $physicalPath),(Pin $fixture));protected=$physical.protected;scope='Exact0048ACD0 attenuation proof from pinned age.exe constants:unique PC24/PC53 SSE2 tables for v=0..100000 (36 context differences),managed emulation exact under +-1ulp log;200002 values twice on .NET8 and once under Unity Mono;real DirectSound SetVolume/GetVolume including DSERR_INVALIDPARAM below -10000. Live main-thread context is caller-supplied. No audible audio,canonical startup,persistence or gameplay.'}|ConvertTo-Json -Depth 10|Set-Content -LiteralPath (Join-Path $outputPath 'identity.json')
'PASS native Sound gain491 exact proof,managed twice and Unity host; factory off.'
