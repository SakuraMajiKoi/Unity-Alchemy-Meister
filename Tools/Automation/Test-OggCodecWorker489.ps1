param([string]$Output='Tools/Artifacts/CombatC3Animated/OggCodecWorker489Compared')
# Portable codec transport489: owned native x86 worker + Unity-portable client.
# Accepted474/475/488 hosts rerun unchanged except codec construction and must
# reproduce their accepted reports byte-for-byte; then one scoped Unity host proof.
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
$codecIdentity=Get-Content (Join-Path $combat 'ManagedOgg384Final/identity.json') -Raw|ConvertFrom-Json;Verify @($codecIdentity.binary|ForEach-Object{@{path=$_.path.Replace('\','/');sha256=$_.sha256}})
$manifests=[ordered]@{t474='ManagedOggWorker474Acceptance.json';t475='ManagedOggContexts475Acceptance.json';t488='ManagedSoundChannel488Acceptance.json'};$accepted=@{};$dependencies=@()
foreach($key in $manifests.Keys){$path=Join-Path $combat $manifests[$key];$m=Get-Content -LiteralPath $path -Raw|ConvertFrom-Json;Verify $m.reports;Verify $m.protected;$accepted[$key]=$m;$dependencies+=@(Pin $path)}
$native=Join-Path $combat 'NativeOggContexts473Compared/repeat-0.json';$ring=Join-Path $combat 'NativeSoundLifetime484AddressCompared/repeat-0/native-ring484.json';$dependencies+=@((Pin $native),(Pin $ring))
$dll=Join-Path $root $codecIdentity.binary.path;$fixtures=Join-Path $combat 'ManagedOgg384Final/repeat-0'
$fixtureIdentity=Get-Content (Join-Path $combat 'NativeOggVtable481Compared/identity.json') -Raw|ConvertFrom-Json;Verify $fixtureIdentity.fixtures
New-Item -ItemType Directory -Path $outputPath|Out-Null
Owned 'pwsh' @('-NoProfile','-File','Tools/Automation/Build-OggCodecWorker489.ps1','-ArtifactDirectory',(Join-Path $Output 'Build')) (Join-Path $outputPath 'worker-build') 300000
$worker=Join-Path $outputPath 'Build/kamidori_ogg_codec_worker489.exe';$workerPin=Pin $worker
Owned 'python.exe' @('-I','Tools/Automation/Prepare-OggCodecWorker489.py','--output',(Join-Path $outputPath 'prepared')) (Join-Path $outputPath 'prepare') 180000
$hosts=@{};foreach($key in $manifests.Keys){Owned 'dotnet.exe' @('build',(Join-Path $outputPath "prepared/$key/Host/Host.csproj"),'--configuration','Release','--output',(Join-Path $outputPath "$key-host")) (Join-Path $outputPath "$key-build") 300000;$hosts[$key]=Join-Path $outputPath "$key-host/Host.dll"}
$binaries=@($workerPin,(Pin $dll))+@($manifests.Keys|ForEach-Object{Pin $hosts[$_]})
$expected=@{t474=@('transport474.json','candidate-ogg382-tests.json','candidate-signal384-tests.json');t475=@('contexts475.json');t488=@('managed-channel488.json')};$reports=@()
for($repeat=0;$repeat-lt2;$repeat++){
 foreach($key in $manifests.Keys){
  $run=Join-Path $outputPath "$key-repeat-$repeat"
  $arguments=switch($key){'t474'{@($hosts[$key],$run,$dll,$worker)}'t475'{@($hosts[$key],$run,$dll,$worker,$fixtures,$native)}'t488'{@($hosts[$key],$run,$dll,$worker,$fixtures,$ring)}}
  Owned 'dotnet.exe' $arguments $run 600000
  foreach($name in $expected[$key]){
   $pin=Pin (Join-Path $run $name);$gold=@($accepted[$key].reports|Where-Object{$_.path.EndsWith('/repeat-0/'+$name)})
   if($gold.Count-ne1-or$pin.sha256-ne$gold[0].sha256){throw "Report differs from accepted:$key/$name"};$reports+=@($pin)
  }
  Verify ($binaries+$fixtureIdentity.fixtures)
 }
}
# One scoped Unity editor-host run of the production-mode client and worker.
$version=Get-Content -LiteralPath 'Ported Game/ProjectSettings/ProjectVersion.txt' -Raw;if($version-notmatch 'm_EditorVersion: 6000.5.8f1'){throw 'Pinned editor version changed'}
$editor='C:/Program Files/Unity/Hub/Editor/6000.5.8f1/Editor/Unity.exe';if(Get-Process Unity -ErrorAction SilentlyContinue){throw 'Another Unity editor owns the project'}
$unity=Join-Path $outputPath 'unity'
Owned $editor @('-batchmode','-quit','-projectPath',(Join-Path $root 'Ported Game'),'-executeMethod','Kamidori.Editor.NativeOggCodecWorkerProbe.Run','-codecWorkerArtifacts',$unity,'-codecWorker',$worker,'-codecWorkerSha',$workerPin.sha256,'-codecDll',$dll,'-codecFixtures',$fixtures,'-codecGold',$native,'-logFile',(Join-Path $outputPath 'unity.log')) (Join-Path $outputPath 'unity-process') 600000
# Unity helper processes can briefly retain the log after editor exit (failure dac78d03a84ff1af28cd503b).
$log=Join-Path $outputPath 'unity.log';$released=$false;$watch=[Diagnostics.Stopwatch]::StartNew()
while(-not $released -and $watch.ElapsedMilliseconds -lt 60000){try{$stream=[IO.File]::Open($log,'Open','Read','None');$stream.Dispose();$released=$true}catch [IO.IOException]{Start-Sleep -Milliseconds 100}}
if(-not $released){throw 'Unity log ownership not released'}
$unityReport=Get-Content -LiteralPath (Join-Path $unity 'unity-codec489.json') -Raw|ConvertFrom-Json
if($unityReport.status-ne'PASS_SCOPED_UNITY_PORTABLE_CODEC_TRANSPORT'-or$unityReport.cases-ne16-or$unityReport.streams-ne32-or$unityReport.editorVersion-ne'6000.5.8f1'-or$unityReport.hostPointerBytes-ne8){throw 'Incomplete Unity codec transport proof'}
Verify ($binaries+$fixtureIdentity.fixtures)
$sources=(Get-Content -LiteralPath (Join-Path $outputPath 'prepared/source-pins.json') -Raw|ConvertFrom-Json).pins+@((Pin (Join-Path $root 'Tools/Native/OggCodecWorker489/ogg_codec_worker.cpp')),(Pin (Join-Path $root 'Tools/Automation/Build-OggCodecWorker489.ps1')),(Pin (Join-Path $root 'Ported Game/Assets/Editor/NativeOggCodecWorkerProbe.cs')),(Pin $PSCommandPath))
Verify $sources
[ordered]@{status='PASS_SCOPED_PORTABLE_CODEC_TRANSPORT';reports=$reports;unity=@{report=(Pin (Join-Path $unity 'unity-codec489.json'));log=(Pin (Join-Path $outputPath 'unity.log'));checks=$unityReport.checks;assembly=(Pin (Join-Path $root 'Ported Game/Library/ScriptAssemblies/Assembly-CSharp.dll'))};binaries=$binaries;sources=$sources;dependencies=$dependencies;fixtures=$fixtureIdentity.fixtures;protected=$accepted['t488'].protected;scope='Owned native x86 worker489 serves protocol v1 for pinned public codec;accepted474/475/488 reports reproduced byte-identically twice;Unity editor Mono production-mode client 16 cases/32 S16 streams versus native473. No physical audio,refill scheduling,canonical factory,persistence,gameplay timing or C3 acceptance.'}|ConvertTo-Json -Depth 10|Set-Content -LiteralPath (Join-Path $outputPath 'identity.json')
'PASS portable codec transport489: accepted reports byte-identical twice and Unity host proof; factory off.'
