param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
$artifactRoot=[IO.Path]::GetFullPath((Join-Path $root 'Tools/Artifacts'))+[IO.Path]::DirectorySeparatorChar
if(-not $output.StartsWith($artifactRoot,[StringComparison]::OrdinalIgnoreCase)-or(Test-Path -LiteralPath $output)){throw 'Fresh Tools/Artifacts evidence required'}
New-Item -ItemType Directory -Path $output|Out-Null
$combat=Join-Path $root 'Tools/Artifacts/CombatC3Animated'
function Pin-Refs($refs,[string]$label){foreach($ref in $refs){$p=Join-Path $root $ref.path;if(-not(Test-Path -LiteralPath $p)-or(Get-FileHash -LiteralPath $p).Hash -ne $ref.sha256){throw "$label changed or missing: $($ref.path)"}}}
function Verify-Manifest([string]$name,[string]$status){
    $p=Join-Path $combat $name;$m=Get-Content -LiteralPath $p -Raw|ConvertFrom-Json
    if($m.status -ne $status){throw "Acceptance status mismatch: $name"}
    foreach($s in @('sources','static','reports','regressions','dependencies')){if($m.$s){Pin-Refs $m.$s "$name $s"}}
    return $m
}
function Invoke-Owned([string]$File,[string[]]$Arguments,[string]$Stem,[int]$Timeout){
    $i=[Diagnostics.ProcessStartInfo]::new($File);$i.UseShellExecute=$false;$i.CreateNoWindow=$true;$i.WorkingDirectory=$root
    $i.RedirectStandardOutput=$true;$i.RedirectStandardError=$true
    if($File -eq 'cmd.exe'){$i.Arguments='/d /s /c "'+$Arguments[0]+'"'}else{foreach($a in $Arguments){$i.ArgumentList.Add($a)}}
    $p=[Diagnostics.Process]::Start($i);$o=$p.StandardOutput.ReadToEndAsync();$e=$p.StandardError.ReadToEndAsync()
    if(-not $p.WaitForExit($Timeout)){$p.Kill($true);throw 'Owned integer-stream build timed out'}
    [IO.File]::WriteAllText($Stem+'.stdout.log',$o.Result);[IO.File]::WriteAllText($Stem+'.stderr.log',$e.Result)
    if($p.ExitCode -ne 0){throw "Owned integer-stream build failed: $Stem"};return $o.Result
}

$priorPath=Join-Path $combat 'NativeCodec381Acceptance.json';$prior=Get-Content -LiteralPath $priorPath -Raw|ConvertFrom-Json
foreach($r in $prior.protected){Pin-Refs @($r) 'Protected identity before build'}
$names=@(
 'NativeCodec381Acceptance.json','NativeBook407Acceptance.json','NativeVectors409Acceptance.json','NativeStrided411Acceptance.json',
 'NativeArena413Acceptance.json','NativeFloor401Acceptance.json','NativeFloorInverse415Acceptance.json','NativeResidue417Acceptance.json',
 'NativeWindow389Acceptance.json','NativeMdct391Acceptance.json','NativeWindowCoefficients396Acceptance.json','NativeMdctCoefficients398Acceptance.json',
 'NativeMapping419Acceptance.json','NativeSynthesis421Acceptance.json','NativeStream423Acceptance.json','NativeTruncation425Acceptance.json',
 'NativePcmOwner427Acceptance.json','NativeOverlap386Acceptance.json','NativeOverlap386ClarifiedAcceptance.json'
)
$expected=@{
 'NativeBook407Acceptance.json'='PASS_SCOPED_HUFFMAN_ENTRY_ORACLE';'NativeVectors409Acceptance.json'='PASS_SCOPED_CODEBOOK_VECTOR_ORACLE'
 'NativeStrided411Acceptance.json'='PASS_SCOPED_STRIDED_STACK_ORACLE';'NativeArena413Acceptance.json'='PASS_SCOPED_BLOCK_ARENA_ORACLE'
 'NativeFloor401Acceptance.json'='PASS_SCOPED_FLOOR_POINT_LINE_ORACLE';'NativeFloorInverse415Acceptance.json'='PASS_SCOPED_FLOOR1_INVERSE_ORACLE'
 'NativeResidue417Acceptance.json'='PASS_SCOPED_RESIDUE_INVERSE_ORACLE';'NativeWindow389Acceptance.json'='PASS_SCOPED_ORIGINAL_WINDOW_ORACLE'
 'NativeMdct391Acceptance.json'='PASS_SCOPED_ORIGINAL_MDCT_SNAPSHOT_ORACLE';'NativeWindowCoefficients396Acceptance.json'='PASS_SCOPED_CONTROLLED_WINDOW_COEFFICIENT_ORACLE'
 'NativeMdctCoefficients398Acceptance.json'='PASS_SCOPED_CONTROLLED_MDCT_COEFFICIENT_ORACLE';'NativeMapping419Acceptance.json'='PASS_SCOPED_MAPPING_INVERSE_ORACLE'
 'NativeSynthesis421Acceptance.json'='PASS_SCOPED_PACKET_SYNTHESIS_ORACLE';'NativeStream423Acceptance.json'='PASS_SCOPED_WHOLE_FLOAT_PCM_ORACLE'
 'NativeTruncation425Acceptance.json'='PASS_SCOPED_NATIVE_TRUNCATION_ORACLE';'NativePcmOwner427Acceptance.json'='PASS_SCOPED_NATIVE_PCM_OWNER_ORACLE'
 'NativeOverlap386Acceptance.json'='PASS_SCOPED_ORIGINAL_OVERLAP_ORACLE';'NativeOverlap386ClarifiedAcceptance.json'='PASS_SCOPED_ORIGINAL_OVERLAP_ORACLE'
}
$manifests=@()
foreach($name in $names){$p=Join-Path $combat $name;$m=Get-Content -LiteralPath $p -Raw|ConvertFrom-Json;if($expected.ContainsKey($name)-and$m.status -ne $expected[$name]){throw "Acceptance status mismatch: $name"};foreach($s in @('sources','static','reports','regressions','dependencies')){if($m.$s){Pin-Refs $m.$s "$name $s"}};$manifests+=,$m}

$ownerAuditPath=Join-Path $combat 'NativePcmOwner426Audit/audit.json';$owner=Get-Content -LiteralPath $ownerAuditPath -Raw|ConvertFrom-Json
if($owner.status -ne 'PASS_STATIC_NATIVE_PCM_OWNER_AUDIT'-or$owner.originalSha256 -ne '977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4'-or$owner.instructionCount -ne 209-or$owner.spans.Count -ne 1-or$owner.directCalls.Count -ne 17-or$owner.indirectCalls.Count -ne 4-or$owner.globalReads.Count -ne 2-or$owner.constants.Count -ne 2){throw 'Native PCM owner audit incomplete'}
$pcmAuditPath=Join-Path $combat 'NativePcm422CompleteAudit/audit.json';$pcm=Get-Content -LiteralPath $pcmAuditPath -Raw|ConvertFrom-Json
if($pcm.status -ne 'PASS_STATIC_NATIVE_PCM_ACCESS_AUDIT'-or$pcm.originalSha256 -ne $owner.originalSha256-or$pcm.instructionCount -ne 56-or$pcm.spans.Count -ne 2-or$pcm.directCalls.Count -ne 0-or$pcm.indirectCalls.Count -ne 0){throw 'Native PCM422 audit incomplete'}
$stackAuditPath=Join-Path $combat 'NativeStrided410CompleteAudit/audit.json';$stack=Get-Content -LiteralPath $stackAuditPath -Raw|ConvertFrom-Json
if($stack.status -ne 'PASS_STATIC_STRIDED_STACK_AUDIT'-or$stack.originalSha256 -ne $owner.originalSha256-or$stack.instructionCount -ne 267-or$stack.spans.Count -ne 5-or$stack.cookie.length -ne 4){throw 'NativeStrided410 audit incomplete'}
$cookieStart=0x00556EAE;$cookieCode=@($stack.spans|Where-Object start -eq $cookieStart);$cookieReads=@($stack.reads|Where-Object instruction -eq $cookieStart);$cookieBranches=@($stack.externalBranches|Where-Object{$_.instruction -ge $cookieStart-and$_.instruction -lt ($cookieStart+15)})
if($cookieCode.Count -ne 1-or$cookieCode[0].length -ne 15-or$cookieReads.Count -ne 1-or$cookieBranches.Count -ne 1-or-not $cookieBranches[0].trapOnly){throw 'Native cookie subset incomplete'}
$pcmProbePath='Tools/Native/SoundQuantizationProbe/sound_quantization_probe.cpp';$factorPath='Tools/Artifacts/CombatC3Animated/NativeSound370CodecNumeric/factor.json'
$fixture=Join-Path $root 'Tools/Native/CodecOverlapOracle';$folder=Join-Path $output 'x86';New-Item -ItemType Directory -Path $folder|Out-Null
$relativeOutput=Join-Path $ArtifactDirectory 'x86'
$generator='Tools/Automation/Generate-NativeIntegerStream428Headers.py'
& python $generator --output-directory $relativeOutput;if($LASTEXITCODE -ne 0){throw 'Integer-stream header generation failed'}
$generated=@('trig_audit393.h','packet404_helpers.h','packet_audit404.h','book407_packet_helpers.h','book_audit407.h','vector409_book_helpers.h','vector_audit409.h','arena_audit413.h','floor401_helpers.h','floor_audit401.h','floor_inverse415_helpers.h','floor_inverse_audit415.h','floor_inverse415_arena_selected.h','strided411_book_helpers.h','strided_audit411.h','residue417_helpers.h','residue_audit417.h','mdct_audit391.h','mapping419_helpers.h','mapping_audit419.h','synthesis421_helpers.h','synthesis_audit421.h','synthesis421_selected.h','stream423_helpers.h','pcm_audit423.h','trunc_audit425.h','trunc425_helpers.h','owner_audit427.h','integer_stream428_helpers.h')
foreach($n in $generated){if(-not(Test-Path -LiteralPath (Join-Path $folder $n))){throw "Missing generated include: $n"}}
$driver=Join-Path $fixture 'codec_integer_stream_oracle.cpp';if(-not(Test-Path -LiteralPath $driver)){throw 'Required integer-stream driver source missing'}
$vswhere=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe';$vs=& $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
if(-not $vs){throw 'Visual C++ unavailable'};$vcvars=Join-Path $vs 'VC/Auxiliary/Build/vcvarsall.bat'
$publicRoot=Join-Path $combat 'NativeCodec381Sources';$publicIdentity=Get-Content -LiteralPath (Join-Path $publicRoot 'identity.json') -Raw|ConvertFrom-Json
if($publicIdentity.status -ne 'PASS_PUBLIC_SOURCE_EXTRACTION'){throw 'Pinned public source identity unavailable'};Pin-Refs $publicIdentity.files 'Public codec source'
$vorbis=Join-Path $publicRoot 'vorbis';$ogg=Join-Path $publicRoot 'ogg';$include='/I"'+$fixture+'" /I"'+$folder+'" /I"'+(Join-Path $vorbis 'include')+'" /I"'+(Join-Path $vorbis 'lib')+'" /I"'+(Join-Path $ogg 'include')+'"'
$namesC=@('mdct','smallft','block','envelope','window','lsp','lpc','analysis','synthesis','psy','info','floor0','registry','sharedbook','lookup','bitrate','vorbisenc')
$cSources=@($namesC|ForEach-Object {'"'+(Join-Path $vorbis "lib/$_.c")+'"'})+@('"'+(Join-Path $ogg 'src/framing.c')+'"','"'+(Join-Path $ogg 'src/bitwise.c')+'"')
$cSources+=@('"'+(Join-Path $fixture 'public_book_fixture.c')+'"','"'+(Join-Path $fixture 'public_floor_inverse_fixture.c')+'"','"'+(Join-Path $fixture 'public_floor_arena_fixture.c')+'"','"'+(Join-Path $fixture 'public_residue_inverse_fixture.c')+'"','"'+(Join-Path $fixture 'public_mapping_inverse_fixture.c')+'"','"'+(Join-Path $fixture 'public_synthesis_fixture.c')+'"')
$binary=Join-Path $folder 'codec_integer_stream_oracle428.exe'
[IO.File]::WriteAllText((Join-Path $folder 'c.rsp'),('/nologo /TC /c /MT /O2 /arch:IA32 /fp:strict '+$include+"`n"+($cSources -join "`n")))
[IO.File]::WriteAllText((Join-Path $folder 'probe.rsp'),('/nologo /std:c++17 /EHsc /c /MT /O2 /arch:IA32 /fp:strict '+$include+' "'+$driver+'"'))
$command='call "{0}" x86 10.0.26100.0 && cd /d "{1}" && cl.exe @c.rsp && cl.exe @probe.rsp && cl.exe /nologo /MT /Fe"{2}" *.obj bcrypt.lib' -f $vcvars,$folder,$binary
$null=Invoke-Owned 'cmd.exe' @($command) (Join-Path $folder 'build') 180000
foreach($r in $prior.protected){Pin-Refs @($r) 'Protected identity during build'}

$generatorFiles=@('Generate-NativeTrig393Header.py','Generate-NativePacket404Headers.py','Generate-NativeBook407Headers.py','Generate-NativeVectors409Headers.py','Generate-NativeArena413Headers.py','Generate-NativeFloor401Headers.py','Generate-NativeFloorInverse415Headers.py','Generate-NativeStrided411Headers.py','Generate-NativeResidue417Headers.py','Generate-NativeMdct391Header.py','Generate-NativeMapping419Headers.py','Generate-NativeSynthesis421Headers.py','Generate-NativeStream423Headers.py')|ForEach-Object{'Tools/Automation/'+$_}
$sourceFiles=@('Tools/Automation/Build-NativeIntegerStream428.ps1',$generator,'Tools/Automation/Build-NativeStream423.ps1','Tools/Automation/Generate-NativeStream423Headers.py','Tools/Automation/Build-NativePcmOwner427.ps1','Tools/Automation/Generate-NativePcmOwner427Headers.py','Tools/Native/CodecOverlapOracle/codec_integer_stream_oracle.cpp','Tools/Native/CodecOverlapOracle/codec_stream_oracle.cpp','Tools/Native/CodecOverlapOracle/codec_pcm_owner_oracle.cpp','Tools/Native/CodecOverlapOracle/codec_truncation_oracle.cpp',$pcmProbePath,$factorPath,'Tools/Artifacts/CombatC3Animated/NativeCodec381Sources/identity.json')+$generatorFiles
foreach($m in $manifests){foreach($s in @('sources','static','reports','regressions','dependencies')){foreach($r in $m.$s){$sourceFiles+=$r.path.Replace([char]92,[char]47)}}}
$sourceFiles=@($sourceFiles|Sort-Object -Unique|ForEach-Object{$p=Join-Path $root $_;if(-not(Test-Path -LiteralPath $p)){throw "Missing source pin: $_"};@{path=$_.Replace([char]92,[char]47);sha256=(Get-FileHash -LiteralPath $p).Hash}})
$generatedPins=$generated|ForEach-Object{$p=Join-Path $folder $_;@{path=$p.Substring($root.Length+1).Replace([char]92,[char]47);sha256=(Get-FileHash -LiteralPath $p).Hash}}
$responsePins=@('c.rsp','probe.rsp')|ForEach-Object{$p=Join-Path $folder $_;@{path=$p.Substring($root.Length+1).Replace([char]92,[char]47);sha256=(Get-FileHash -LiteralPath $p).Hash}}
$auditPins=@();foreach($entry in @(@{path='Tools/Artifacts/CombatC3Animated/NativePcmOwner426Audit/audit.json';data=$owner},@{path='Tools/Artifacts/CombatC3Animated/NativePcm422CompleteAudit/audit.json';data=$pcm},@{path='Tools/Artifacts/CombatC3Animated/NativeStrided410CompleteAudit/audit.json';data=$stack})){$p=Join-Path $root $entry.path;$auditPins+=@{path=$entry.path;sha256=(Get-FileHash -LiteralPath $p).Hash};$auditPins+=@($entry.data.evidence|ForEach-Object{@{path=$_.path;sha256=$_.sha256}})}
$acceptancePins=@($names|ForEach-Object{$p=Join-Path $combat $_;@{path='Tools/Artifacts/CombatC3Animated/'+$_;sha256=(Get-FileHash -LiteralPath $p).Hash}})
$binaryInfo=@{path=$binary.Substring($root.Length+1).Replace([char]92,[char]47);sha256=(Get-FileHash -LiteralPath $binary).Hash;writtenUtc=(Get-Item -LiteralPath $binary).LastWriteTimeUtc.ToString('o')}
$identity=[ordered]@{status='BUILD_ONLY_NO_ORIGINAL_EXECUTION';compilerProfile='MSVC x86, Windows SDK 10.0.26100.0, /MT /O2 /arch:IA32 /fp:strict; bcrypt.lib';binary=$binaryInfo;publicSources=$publicIdentity.files;protected=$prior.protected;sourcePins=$sourceFiles;generatedIncludes=$generatedPins;responseFiles=$responsePins;audits=$auditPins;acceptances=$acceptancePins;ownerAudit=@{instructionCount=$owner.instructionCount;spans=$owner.spans.Count;directCalls=$owner.directCalls.Count;imports=$owner.indirectCalls.Count};pcmAudit=@{instructionCount=$pcm.instructionCount;spans=$pcm.spans.Count};cookieSubset=@{start=$cookieCode[0].start;length=$cookieCode[0].length;readOffset=$cookieReads[0].displacementOffset};scope='Build only. Integer stream probe combines frozen stream, truncation and PCM-owner helpers. No original instructions were executed.'}
$identity|ConvertTo-Json -Depth 9|Set-Content -LiteralPath (Join-Path $output 'identity.json')
'PASS: integer-stream x86 oracle built only; original instructions were not executed.'
