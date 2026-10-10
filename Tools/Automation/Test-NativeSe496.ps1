param([string]$Output='Tools/Artifacts/CombatC3Animated/NativeSe496Compared')
# Native WavePCM496 + SE495 + corrected PCM494: native SE manager behind Sys4AudioState forwarding and PCM
# channel11 route on physical DirectSound under diagnostic mute. Each probe twice in fresh Unity runs.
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
$exports=@((Pin (Join-Path $combat 'NativeSound365Pcm/function-0046df70.txt')),(Pin (Join-Path $root 'Tools/Artifacts/EushullyRoom/native-44eab0.txt')),(Pin (Join-Path $combat 'NativeSound365Bindings/function-0048a0b0.txt')),(Pin (Join-Path $combat 'NativeSound365Initialization/function-00489fb0.txt')))+@('opcode-0B4.txt','opcode-0B5.txt','opcode-0B6.txt','callee-48a0e0.txt','callee-48a1a0.txt','callee-48a1d0.txt'|ForEach-Object{Pin (Join-Path $root "Tools/Artifacts/OpcodeBatch/native-0B4-0B6/$_")})+@(Pin (Join-Path $root 'Tools/Artifacts/OpcodeBatch/native-sc0000-next-0ba/opcode-0BA.txt'))+@(Get-ChildItem (Join-Path $combat 'NativeRiffDecoder496Ctor'),(Join-Path $combat 'NativeRiffDecoder496Methods'),(Join-Path $combat 'NativeRiffDecoder496Lifetime') -Filter 'function-*.txt'|ForEach-Object{Pin $_.FullName})+@(Pin (Join-Path $combat 'NativeSound374Resources/function-0044ed50.txt'))
$worker=Join-Path $combat 'OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe';$dll=Join-Path $combat 'ManagedOgg384Final/x86/ogg_codec_candidate382.dll';$workerSha=(Get-FileHash -LiteralPath $worker).Hash
$version=Get-Content -LiteralPath 'Ported Game/ProjectSettings/ProjectVersion.txt' -Raw;if($version-notmatch 'm_EditorVersion: 6000.5.8f1'){throw 'Pinned editor version changed'}
$editor='C:/Program Files/Unity/Hub/Editor/6000.5.8f1/Editor/Unity.exe'
New-Item -ItemType Directory -Path $outputPath|Out-Null
$reports=@();$deterministic=@()
foreach($probe in @(@('NativeWavePcmProbe','-waveArtifacts','unity-wavepcm496.json','PASS_SCOPED_UNITY_NATIVE_WAVEPCM'),@('NativePcmSoundProbe','-pcmArtifacts','unity-pcm494.json','PASS_SCOPED_UNITY_NATIVE_PCM_SOUND'),@('NativeSeProbe','-seArtifacts','unity-se495.json','PASS_SCOPED_UNITY_NATIVE_SE'))){
 $runs=@()
 for($repeat=0;$repeat-lt2;$repeat++){
  if(Get-Process Unity -ErrorAction SilentlyContinue){throw 'Another Unity editor owns the project'}
  $unity=Join-Path $outputPath ($probe[0]+"-$repeat");$log=$unity+'.log'
  Owned $editor @('-batchmode','-quit','-projectPath',(Join-Path $root 'Ported Game'),'-executeMethod',('Kamidori.Editor.'+$probe[0]+'.Run'),$probe[1],$unity,'-codecWorker',$worker,'-codecWorkerSha',$workerSha,'-codecDll',$dll,'-logFile',$log) ($unity+'-process') 600000
  $released=$false;$watch=[Diagnostics.Stopwatch]::StartNew()
  while(-not $released -and $watch.ElapsedMilliseconds -lt 60000){try{$stream=[IO.File]::Open($log,'Open','Read','None');$stream.Dispose();$released=$true}catch [IO.IOException]{Start-Sleep -Milliseconds 100}}
  if(-not $released){throw 'Unity log ownership not released'}
  $report=Join-Path $unity $probe[2];$result=Get-Content -LiteralPath $report -Raw|ConvertFrom-Json
  if($result.status-ne$probe[3]-or$result.editorVersion-ne'6000.5.8f1'){throw ('Incomplete Unity proof '+$probe[0])}
  $copy=$result|Select-Object -Property * -ExcludeProperty editorVersion;$runs+=,($copy|ConvertTo-Json -Depth 6 -Compress)
  $reports+=@((Pin $report),(Pin $log));Verify $boot.protected
 }
 if($runs[0]-ne$runs[1]){throw ('Observations differ between Unity runs '+$probe[0])}
 $deterministic+=$runs[0]
}
$sources=@('Sys4NativePcmSoundOwners.cs','Sys4NativeDirectSound.cs','Sys4NativeOggSoundFactory.cs','Sys4NativeOggCodecWorker.cs','Sys4NativeSoundBoot.cs','Sys4NativeSoundGain.cs','Sys4NativeSoundBankProtocol.cs','Sys4NativePcmBgmBackend.cs','Sys4NativePcmInitialMusicTables.cs','Sys4NativeSeManager.cs','Sys4AudioState.cs','Sys4NativeWavePcm.cs','Sys4NativeSoundOwnedChannel.cs')|ForEach-Object{Pin (Join-Path $root "Ported Game/Assets/Scripts/$_")}
$sources+=@((Pin (Join-Path $root 'Ported Game/Assets/Editor/NativePcmSoundProbe.cs')),(Pin (Join-Path $root 'Ported Game/Assets/Editor/NativeSeProbe.cs')),(Pin (Join-Path $root 'Ported Game/Assets/Editor/NativeWavePcmProbe.cs')),(Pin $PSCommandPath))
Verify $sources
[ordered]@{status='PASS_SCOPED_UNITY_NATIVE_WAVEPCM_SE_PCM';reports=$reports;deterministic=$deterministic;binaries=@((Pin $worker),(Pin $dll),(Pin (Join-Path $root 'Ported Game/Library/ScriptAssemblies/Assembly-CSharp.dll')));sources=$sources;nativeExports=$exports;dependencies=@(Pin $bootPath);protected=$boot.protected;scope='Native WavePCM 004901F0 family (real winmm via custom I/O procedure) on every SE*.WAV equals winmm memory-file oracle and independent chunk walk,0x2000 chunking/final status0/rewind/close. Native SE manager 00489FB0/0048A0B0/0048A0E0/0048A1A0/0048A1D0 behind Sys4AudioState 0xB4/B5/BA/B6 forwarding:authentic startup sound0x3443 channel2 load/start/query/unload,unbound/enable414 returns,unknown-header close/reject. Corrected PCM494 (0044EAB0 ECX=resource manager): authored SYS4INI PCM word36→0044EAB0 plain catalog→BGM036 via0048AF80/0048AAE0 on physical channel11 with explicit diagnostic mute (attenuation requests recorded);main-thread PC24 prefill and 0048A570 worker CW027F refill full ring equal independently sequenced offline decode,twice in Unity editor Mono. Not audible,no title script,persistence or gameplay.'}|ConvertTo-Json -Depth 10|Set-Content -LiteralPath (Join-Path $outputPath 'identity.json')
'PASS native WavePCM496,SE495 and PCM494 twice each in Unity; factory off.'
