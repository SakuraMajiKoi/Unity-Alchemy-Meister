param([string]$Output='Tools/Artifacts/CombatC3Animated/PcmSound494Compared')
# Native PCM Sound494: authored table→0046DF70→0044EAB0 plain catalog→physical channel11 under
# diagnostic mute; main24 prefill and worker53 refills versus offline decode. Two fresh Unity runs.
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
$bootPath=Join-Path $combat 'SoundBoot492Acceptance.json';$boot=Get-Content -LiteralPath $bootPath -Raw|ConvertFrom-Json;Verify $boot.protected
$exports=@((Pin (Join-Path $combat 'NativeSound365Pcm/function-0046df70.txt')),(Pin (Join-Path $root 'Tools/Artifacts/EushullyRoom/native-44eab0.txt')))
$worker=Join-Path $combat 'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe';$dll=Join-Path $combat 'ManagedOgg384Final/x86/ogg_codec_candidate382.dll';$workerSha=(Get-FileHash -LiteralPath $worker).Hash
$version=Get-Content -LiteralPath 'Ported Game/ProjectSettings/ProjectVersion.txt' -Raw;if($version-notmatch 'm_EditorVersion: 6000.5.8f1'){throw 'Pinned editor version changed'}
$editor='C:/Program Files/Unity/Hub/Editor/6000.5.8f1/Editor/Unity.exe'
New-Item -ItemType Directory -Path $outputPath|Out-Null
$reports=@();$deterministic=@()
for($repeat=0;$repeat-lt2;$repeat++){
 if(Get-Process Unity -ErrorAction SilentlyContinue){throw 'Another Unity editor owns the project'}
 $unity=Join-Path $outputPath "unity-$repeat";$log=Join-Path $outputPath "unity-$repeat.log"
 Owned $editor @('-batchmode','-quit','-projectPath',(Join-Path $root 'Ported Game'),'-executeMethod','Kamidori.Editor.NativePcmSoundProbe.Run','-pcmArtifacts',$unity,'-codecWorker',$worker,'-codecWorkerSha',$workerSha,'-codecDll',$dll,'-logFile',$log) (Join-Path $outputPath "unity-$repeat-process") 600000
 $released=$false;$watch=[Diagnostics.Stopwatch]::StartNew()
 while(-not $released -and $watch.ElapsedMilliseconds -lt 60000){try{$stream=[IO.File]::Open($log,'Open','Read','None');$stream.Dispose();$released=$true}catch [IO.IOException]{Start-Sleep -Milliseconds 100}}
 if(-not $released){throw 'Unity log ownership not released'}
 $report=Join-Path $unity 'unity-pcm494.json';$result=Get-Content -LiteralPath $report -Raw|ConvertFrom-Json
 if($result.status-ne'PASS_SCOPED_UNITY_NATIVE_PCM_SOUND'-or$result.editorVersion-ne'6000.5.8f1'){throw 'Incomplete Unity PCM Sound proof'}
 $deterministic+=,(@($result.ringBytes,$result.prefillDecodeCalls,$result.worker53DiffersFromAll24,$result.resourceSha256,$result.ringSha256,($result.attenuations-join','))-join'|')
 $reports+=@((Pin $report),(Pin $log));Verify $boot.protected
}
if($deterministic[0]-ne$deterministic[1]){throw 'PCM Sound observations differ between Unity runs'}
$sources=@('Sys4NativePcmSoundOwners.cs','Sys4NativeDirectSound.cs','Sys4NativeOggSoundFactory.cs','Sys4NativeOggCodecWorker.cs','Sys4NativeSoundBoot.cs','Sys4NativeSoundGain.cs','Sys4NativeSoundBankProtocol.cs','Sys4NativePcmBgmBackend.cs','Sys4NativePcmInitialMusicTables.cs')|ForEach-Object{Pin (Join-Path $root "Ported Game/Assets/Scripts/$_")}
$sources+=@((Pin (Join-Path $root 'Ported Game/Assets/Editor/NativePcmSoundProbe.cs')),(Pin $PSCommandPath))
Verify $sources
[ordered]@{status='PASS_SCOPED_UNITY_NATIVE_PCM_SOUND';reports=$reports;deterministic=$deterministic[0];binaries=@((Pin $worker),(Pin $dll),(Pin (Join-Path $root 'Ported Game/Library/ScriptAssemblies/Assembly-CSharp.dll')));sources=$sources;nativeExports=$exports;dependencies=@(Pin $bootPath);protected=$boot.protected;scope='Authored SYS4INI PCM word36→0044EAB0 plain catalog→BGM036 via0048AF80/0048AAE0 on physical channel11 with explicit diagnostic mute (attenuation requests recorded);main-thread PC24 prefill and 0048A570 worker CW027F refill full ring equal independently sequenced offline decode,twice in Unity editor Mono. Not audible,no title script,persistence or gameplay.'}|ConvertTo-Json -Depth 10|Set-Content -LiteralPath (Join-Path $outputPath 'identity.json')
'PASS native PCM Sound494 twice in Unity; factory off.'
