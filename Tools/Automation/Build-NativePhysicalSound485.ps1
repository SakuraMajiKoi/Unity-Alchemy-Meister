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
Pin-Refs $prior.protected 'Protected before build'
$trunc=Verify-Manifest 'NativeTruncation425Acceptance.json' 'PASS_SCOPED_NATIVE_TRUNCATION_ORACLE'
$null=Verify-Manifest 'NativeBookSetup432Acceptance.json' 'PASS_SCOPED_NATIVE_BOOK_SETUP_ORACLE'
$null=Verify-Manifest 'NativeFloatUnpack434Acceptance.json' 'PASS_SCOPED_NATIVE_FLOAT_UNPACK_ORACLE'
$null=Verify-Manifest 'NativeDecodedBook436Acceptance.json' 'PASS_SCOPED_NATIVE_DECODED_BOOK_ORACLE'
$null=Verify-Manifest 'NativeBookPower438Acceptance.json' 'PASS_SCOPED_NATIVE_BOOK_POWER_ORACLE'
$null=Verify-Manifest 'NativeMap1Book439Acceptance.json' 'PASS_SCOPED_NATIVE_MAP1_BOOK_ORACLE'
$null=Verify-Manifest 'NativeLargeBook440Acceptance.json' 'PASS_SCOPED_NATIVE_LARGE_BOOK_ORACLE'
$null=Verify-Manifest 'NativePacket404Acceptance.json' 'PASS_SCOPED_PACKET_INTEGER_ORACLE'
$auditPath=Join-Path $combat 'NativeMappingParse455CorrectedAudit/audit.json';$audit=Get-Content -LiteralPath $auditPath -Raw|ConvertFrom-Json
if($audit.status -ne 'PASS_STATIC_NATIVE_MAPPING_PARSE_AUDIT'-or$audit.spans.Count -ne 3-or$audit.directCalls.Count -ne 18){throw 'Complete static-book parser audit required'}
Pin-Refs $audit.evidence 'Constructor audit evidence'
$residueAuditPath=Join-Path $combat 'NativeResidueParse449ClosedAudit/audit.json';$residueAudit=Get-Content -LiteralPath $residueAuditPath -Raw|ConvertFrom-Json
if($residueAudit.status -ne 'PASS_STATIC_NATIVE_RESIDUE_PARSE_AUDIT'-or$residueAudit.instructionCount -ne 146){throw 'Complete residue parser/popcount required'};Pin-Refs $residueAudit.evidence 'Residue parser audit'
$publicRoot=Join-Path $combat 'NativeCodec381Sources';$publicIdentity=Get-Content -LiteralPath (Join-Path $publicRoot 'identity.json') -Raw|ConvertFrom-Json
if($publicIdentity.status -ne 'PASS_PUBLIC_SOURCE_EXTRACTION'){throw 'Public source identity unavailable'};Pin-Refs $publicIdentity.files 'Public codec source'
$folder=Join-Path $output 'x86'
$generator='Tools/Automation/Prepare-NativeOggDecode472.py';$relativeOutput=Join-Path $ArtifactDirectory 'x86'
& python $generator --output-directory $relativeOutput;if($LASTEXITCODE -ne 0){throw 'Constructor metadata generation failed'}
$fixture=Join-Path $root 'Tools/Native/CodecOverlapOracle';Copy-Item -LiteralPath (Join-Path $combat 'NativeAudioContexts476HresultCompared/x86/audit476.h') -Destination (Join-Path $folder 'worker_audit478.h')
& python Tools/Automation/Prepare-NativeOggVtable481Metadata.py --directory $folder
if($LASTEXITCODE -ne 0){throw 'Native getter/vtable metadata failed'}
Copy-Item -LiteralPath (Join-Path $combat 'NativeSoundRing480FiniteCompared/prepared/audit480.h') -Destination (Join-Path $folder 'audit480.h')
& python Tools/Automation/Prepare-NativeSoundLifetime484Metadata.py --directory $folder
if($LASTEXITCODE -ne 0){throw "Full buffer/codec deleting ownership metadata failed"}
$driver=Join-Path $fixture 'codec_physical_sound485.cpp'
$vswhere=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe';$vs=& $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
if(-not $vs){throw 'Visual C++ unavailable'};$vcvars=Join-Path $vs 'VC/Auxiliary/Build/vcvarsall.bat'
$vorbis=Join-Path $publicRoot 'vorbis';$ogg=Join-Path $publicRoot 'ogg'
$workerInclude='/I"'+(Join-Path $root 'Tools/Native/CodecOverlapOracle')+'" '
$include=$workerInclude+'/I"'+$fixture+'" /I"'+(Join-Path $folder 'inverse')+'" /I"'+$folder+'" /I"'+(Join-Path $vorbis 'include')+'" /I"'+(Join-Path $vorbis 'lib')+'" /I"'+(Join-Path $ogg 'include')+'"'
$namesC=@('mdct','smallft','block','envelope','window','lsp','lpc','analysis','synthesis','psy','floor0','registry','sharedbook','lookup','bitrate','vorbisenc')
$cSources=@($namesC|ForEach-Object {'"'+(Join-Path $vorbis "lib/$_.c")+'"'})+@('"'+(Join-Path $ogg 'src/framing.c')+'"','"'+(Join-Path $ogg 'src/bitwise.c')+'"')
$cSources+=@('"'+(Join-Path $fixture 'public_setup_header_fixture460.c')+'"')
foreach($name in @('public_book_fixture.c','public_floor_inverse_fixture.c','public_floor_arena_fixture.c','public_residue_inverse_fixture.c','public_mapping_inverse_fixture.c','public_synthesis_fixture.c')){$cSources+=@('"'+(Join-Path $fixture $name)+'"')}
$cSources+=@('"'+(Join-Path $folder 'inverse/public_block_clear467.c')+'"')
$binary=Join-Path $folder 'codec_physical_sound485.exe'
[IO.File]::WriteAllText((Join-Path $folder 'c.rsp'),('/nologo /TC /c /MT /O2 /arch:IA32 /fp:strict '+$include+"`n"+($cSources -join "`n")))
[IO.File]::WriteAllText((Join-Path $folder 'probe.rsp'),('/nologo /std:c++17 /EHsc /c /MT /O2 /arch:IA32 /fp:strict '+$include+' "'+$driver+'" "'+(Join-Path $folder 'decode472_bridge.cpp')+'"'))
$command='call "{0}" x86 10.0.26100.0 && cd /d "{1}" && cl.exe @c.rsp && cl.exe @probe.rsp && cl.exe /nologo /MT /Fe"{2}" *.obj bcrypt.lib user32.lib' -f $vcvars,$folder,$binary
$null=Invoke-Owned 'cmd.exe' @($command) (Join-Path $folder 'build') 180000
Pin-Refs $prior.protected 'Protected after build'
$files=@('Tools/Automation/Build-NativePhysicalSound485.ps1',$generator,'Tools/Automation/Audit-NativeStaticBook441.py','Tools/Automation/Audit-NativeMappingParse455.py','Tools/Automation/Generate-NativeSetupParse452Headers.py','Tools/Automation/Audit-NativeFloorParse451.py','Tools/Automation/Audit-NativeResidueParse449.py','Tools/Native/CodecOverlapOracle/public_setup_header_fixture460.c','Tools/Automation/Generate-NativeStaticBook442Headers.py','Tools/Native/CodecOverlapOracle/codec_mapping_parse_oracle.cpp','Tools/Native/CodecOverlapOracle/codec_truncation_oracle.cpp','Tools/Native/CodecOverlapOracle/codec_book_setup_oracle.cpp','Tools/Native/CodecOverlapOracle/codec_float_unpack_oracle.cpp','Tools/Native/CodecOverlapOracle/codec_book_power_oracle.cpp','Tools/Automation/Generate-NativeBookPower438Headers.py','Tools/Automation/Generate-NativeDecodedBook436Headers.py','Tools/Automation/Generate-NativeMap1Book439Headers.py','Tools/Native/CodecOverlapOracle/owned_book_buffer440.h','Tools/Native/CodecOverlapOracle/codec_large_book_oracle.cpp','Tools/Native/CodecOverlapOracle/codec_packet_oracle.cpp','Tools/Automation/Generate-NativeLargeBook440Headers.py')
$files+=@('Tools/Automation/Generate-NativeMappingParse458Headers.py','Tools/Automation/Audit-NativeSetupHeader459.py','Tools/Automation/Audit-NativeFloor0Free460.py','Tools/Native/CodecOverlapOracle/codec_setup_header_oracle460.cpp')
$files+=@('Tools/Automation/Generate-NativeSetupHeader460Headers.py','Tools/Automation/Generate-NativeGenuineStream467Headers.py','Tools/Automation/Audit-NativeDecoderClear462.py','Tools/Native/CodecOverlapOracle/codec_physical_sound485.cpp')
$files+=@('Tools/Native/CodecOverlapOracle/codec_stream_setup_oracle466.cpp','Tools/Native/CodecOverlapOracle/codec_genuine_stream_inverse_bridge467.cpp','Tools/Native/CodecOverlapOracle/genuine_stream467_bridge.h','Tools/Automation/Audit-NativeBlockLifecycle467.py','Tools/Automation/Generate-NativeStreamSetup466Headers.py')
foreach($name in @('public_book_fixture.c','public_floor_inverse_fixture.c','public_floor_arena_fixture.c','public_residue_inverse_fixture.c','public_mapping_inverse_fixture.c','public_synthesis_fixture.c')){$files+=@('Tools/Native/CodecOverlapOracle/'+$name)}
$files+=@('Tools/Automation/Prepare-NativeOggInitialization471Runner.py','Tools/Automation/Prepare-NativeOggInitialization471Sources.py','Tools/Automation/Prepare-NativeOggPreamble470.py','Tools/Automation/Audit-NativeOggOwner470.py','Tools/Automation/Generate-NativeOgg469Headers.py','Tools/Native/CodecOverlapOracle/codec_ogg_family_oracle469.cpp','Tools/Native/CodecOverlapOracle/codec_ogg_preamble_oracle470.cpp')
$files+=@('Tools/Automation/Prepare-NativeOggDecode472Runner.py','Tools/Automation/Prepare-NativeOggDecode472Sources.py','Tools/Automation/Generate-NativeOwnerDecode472Bridge.py','Tools/Automation/Prepare-NativeOggDecode472.py','Tools/Automation/Prepare-NativeOggInitialization471.py','Tools/Native/CodecOverlapOracle/codec_ogg_initialization_oracle471.cpp','Tools/Native/CodecOverlapOracle/native_owner_decode472_bridge.h')
$files+=@('Tools/Automation/Prepare-NativeOggContexts473.py','Tools/Native/CodecOverlapOracle/codec_ogg_decode_oracle472.cpp')
$files+=@('Tools/Automation/Prepare-NativeOggCpu477.py','Tools/Native/CodecOverlapOracle/codec_ogg_contexts_oracle473.cpp','Tools/Artifacts/CombatC3Animated/NativeMathPolicy477Audit.json','Tools/Artifacts/CombatC3Animated/NativeMathPolicy477References/data-005cc960.txt','Tools/Artifacts/CombatC3Animated/NativeMathPolicy477References/identity.json')
$files+=@('Tools/Automation/Prepare-NativeOggWorker478.py','Tools/Native/CodecOverlapOracle/native_worker478.h','Tools/Native/CodecOverlapOracle/codec_ogg_cpu_oracle477.cpp','Tools/Artifacts/CombatC3Animated/NativeAudioContexts476Acceptance.json','Tools/Artifacts/CombatC3Animated/NativeOggCpu477Acceptance.json','Tools/Artifacts/CombatC3Animated/NativeAudioContexts476HresultCompared/x86/audit476.h')
$files+=@('Tools/Automation/Prepare-NativeOggVtable481.py','Tools/Automation/Prepare-NativeOggVtable481Metadata.py','Tools/Native/CodecOverlapOracle/codec_ogg_worker_oracle478.cpp')
$files+=@('Tools/Automation/Prepare-NativeJoinedRing482.py','Tools/Native/CodecOverlapOracle/physical_sound485_driver.h','Tools/Native/CodecOverlapOracle/physical_sound485_body.h','Tools/Automation/Prepare-NativePhysicalSound485.py','Tools/Artifacts/CombatC3Animated/NativeSoundLifetime484Acceptance.json','Tools/Native/VorbisCandidateProbe/vorbis_candidate_probe.cpp','Tools/Automation/Prepare-NativeSoundLifetime484.py','Tools/Automation/Prepare-NativeSoundLifetime484Metadata.py','Tools/Artifacts/CombatC3Animated/NativeSoundOwnership483Audit.json','Tools/Artifacts/CombatC3Animated/NativeJoinedRing482Acceptance.json','Tools/Native/CodecOverlapOracle/codec_ogg_vtable_oracle481.cpp','Tools/Native/CodecOverlapOracle/native_sound_ring480.cpp','Tools/Artifacts/CombatC3Animated/NativeSoundRing480Acceptance.json','Tools/Artifacts/CombatC3Animated/NativeOggVtable481Acceptance.json')
$sourcePins=$files|ForEach-Object{@{path=$_;sha256=(Get-FileHash -LiteralPath (Join-Path $root $_)).Hash}}
$generated=@('trunc425_helpers.h','float_audit434.h','book_audit432.h','book432_helpers.h','float434_helpers.h','root_audit436.h','trunc_audit425.h','float434_math_helpers.h','trunc425_math_helpers.h','math_audit438.h','power438_helpers.h','large440_root_helpers.h','packet404_numeric.h','packet404_code.h','staticbook_audit442.h','setup_parse_audit452.h','mapping_parse_audit458.h','setup_header_audit460.h','decoder_clear_audit462.h')|ForEach-Object{$p=Join-Path $folder $_;@{path=$p.Substring($root.Length+1).Replace([char]92,[char]47);sha256=(Get-FileHash -LiteralPath $p).Hash}}
$generated=Get-ChildItem -LiteralPath $folder -File -Recurse|Where-Object {$_.Extension -in @('.h','.c')}|ForEach-Object {@{path=$_.FullName.Substring($root.Length+1).Replace([char]92,[char]47);sha256=(Get-FileHash -LiteralPath $_.FullName).Hash}}
$response=@('c.rsp','probe.rsp')|ForEach-Object{$p=Join-Path $folder $_;@{path=$p.Substring($root.Length+1).Replace([char]92,[char]47);sha256=(Get-FileHash -LiteralPath $p).Hash}}
$auditPins=@(@{path='Tools/Artifacts/CombatC3Animated/NativeMappingParse455CorrectedAudit/audit.json';sha256=(Get-FileHash -LiteralPath $auditPath).Hash})+@($audit.evidence)
$auditPins+=@(@{path='Tools/Artifacts/CombatC3Animated/NativeResidueParse449ClosedAudit/audit.json';sha256=(Get-FileHash -LiteralPath $residueAuditPath).Hash})+@($residueAudit.evidence)
foreach($item in @(@('NativeSetupHeader459Audit/audit.json','PASS_STATIC_RAW_PE_CAPSTONE_GHIDRA_CENSUS'),@('NativeFloor0Free460Audit/audit.json','PASS_STATIC_NATIVE_FLOOR0_FREE_AUDIT'),@('NativeCodecInit429Audit/audit.json','PASS_STATIC_NATIVE_CODEC_INIT_AUDIT'))){
    $p=Join-Path $combat $item[0];$m=Get-Content -LiteralPath $p -Raw|ConvertFrom-Json
    if($m.status -ne $item[1]){throw 'Joined header audit status mismatch'}
    $refs=if($m.identity){$m.identity.evidence}else{$m.evidence};Pin-Refs $refs 'Joined header audit'
    $auditPins+=@(@{path='Tools/Artifacts/CombatC3Animated/'+$item[0];sha256=(Get-FileHash -LiteralPath $p).Hash})+@($refs)
}
$null=Verify-Manifest 'NativeCodecInit430Acceptance.json' 'PASS_SCOPED_NATIVE_CODEC_INIT_ORACLE'
$null=Verify-Manifest 'NativeStaticBook442Acceptance.json' 'PASS_SCOPED_NATIVE_STATIC_BOOK_ORACLE'
$null=Verify-Manifest 'NativeSetupParse452Acceptance.json' 'PASS_SCOPED_NATIVE_SETUP_PARSE_ORACLE'
$null=Verify-Manifest 'NativeMappingParse458ReviewedAcceptance.json' 'PASS_SCOPED_NATIVE_MAPPING_PARSE_ORACLE'
$registryPath='Tools/Artifacts/CombatC3Animated/NativeSetupHeader460Registry/callbacks.json'
$auditPins+=@(@{path=$registryPath;sha256=(Get-FileHash -LiteralPath (Join-Path $root $registryPath)).Hash})
$acceptancePins=@('NativeCodec381Acceptance.json','NativeTruncation425Acceptance.json','NativeBookSetup432Acceptance.json','NativeFloatUnpack434Acceptance.json','NativeDecodedBook436Acceptance.json','NativeBookPower438Acceptance.json','NativeMap1Book439Acceptance.json','NativeLargeBook440Acceptance.json','NativePacket404Acceptance.json')|ForEach-Object{$p=Join-Path $combat $_;@{path='Tools/Artifacts/CombatC3Animated/'+$_;sha256=(Get-FileHash -LiteralPath $p).Hash}}
$acceptancePins+=@('NativeCodecInit430Acceptance.json','NativeStaticBook442Acceptance.json','NativeSetupParse452Acceptance.json','NativeMappingParse458ReviewedAcceptance.json')|ForEach-Object{$p=Join-Path $combat $_;@{path='Tools/Artifacts/CombatC3Animated/'+$_;sha256=(Get-FileHash -LiteralPath $p).Hash}}
$clearAuditPath=Join-Path $combat 'NativeDecoderClear462Audit/audit.json';$clearAudit=Get-Content -LiteralPath $clearAuditPath -Raw|ConvertFrom-Json
if($clearAudit.status -ne 'PASS_STATIC_NATIVE_DECODER_CLEAR_AUDIT'-or$clearAudit.instructionCount -ne 366){throw 'Complete decoder retirement audit required'};Pin-Refs $clearAudit.evidence 'Decoder retirement audit'
$auditPins+=@(@{path='Tools/Artifacts/CombatC3Animated/NativeDecoderClear462Audit/audit.json';sha256=(Get-FileHash -LiteralPath $clearAuditPath).Hash})+@($clearAudit.evidence)
$null=Verify-Manifest 'NativeSetupHeader460Acceptance.json' 'PASS_SCOPED_NATIVE_SETUP_HEADER_ORACLE'
$acceptancePins+=@(@{path='Tools/Artifacts/CombatC3Animated/NativeSetupHeader460Acceptance.json';sha256=(Get-FileHash -LiteralPath (Join-Path $combat 'NativeSetupHeader460Acceptance.json')).Hash})
foreach($name in @('NativeDecoderClear462Acceptance.json','NativeMdctCoefficients398Acceptance.json','NativeWindowCoefficients396Acceptance.json','NativeAllocatedTransforms463Acceptance.json','NativeSharedInit461StaticAcceptance.json','NativeSharedDecoder464Acceptance.json','NativeOuterHeader465ReviewedAcceptance.json','NativeStream423Acceptance.json','NativeFloorLook446Acceptance.json','NativeResidueLook448Acceptance.json')){
    $p=Join-Path $combat $name;$m=Get-Content -LiteralPath $p -Raw|ConvertFrom-Json
    foreach($section in @('sources','static','reports','regressions','dependencies')){if($m.$section){Pin-Refs $m.$section $name}}
    $acceptancePins+=@(@{path='Tools/Artifacts/CombatC3Animated/'+$name;sha256=(Get-FileHash -LiteralPath $p).Hash})
}
$outerAuditPath=Join-Path $combat 'NativeOuterHeader465TypedAudit/audit.json';$outerAudit=Get-Content -LiteralPath $outerAuditPath -Raw|ConvertFrom-Json
if($outerAudit.status -ne 'PASS_STATIC_NATIVE_OUTER_HEADER_AUDIT'-or$outerAudit.instructionCount -ne 382){throw 'Complete outer audit required'};Pin-Refs $outerAudit.evidence 'Outer465 audit'
$auditPins+=@(@{path='Tools/Artifacts/CombatC3Animated/NativeOuterHeader465TypedAudit/audit.json';sha256=(Get-FileHash -LiteralPath $outerAuditPath).Hash})+@($outerAudit.evidence)
$blockAudit=Get-Content -LiteralPath (Join-Path $combat 'NativeBlockLifecycle467Audit/audit.json') -Raw|ConvertFrom-Json
if($blockAudit.status -ne 'PASS_STATIC_NATIVE_BLOCK_LIFECYCLE_AUDIT'-or$blockAudit.instructionCount -ne 70){throw 'Complete native block audit required'};Pin-Refs $blockAudit.evidence 'Block lifecycle467'
$auditPins+=@(@{path='Tools/Artifacts/CombatC3Animated/NativeBlockLifecycle467Audit/audit.json';sha256=(Get-FileHash -LiteralPath (Join-Path $combat 'NativeBlockLifecycle467Audit/audit.json')).Hash})+@($blockAudit.evidence)
$null=Verify-Manifest 'NativeStreamSetup466Acceptance.json' 'PASS_SCOPED_NATIVE_STREAM_SETUP_ORACLE'
$acceptancePins+=@(@{path='Tools/Artifacts/CombatC3Animated/NativeStreamSetup466Acceptance.json';sha256=(Get-FileHash -LiteralPath (Join-Path $combat 'NativeStreamSetup466Acceptance.json')).Hash})
$ownerAudit=Get-Content -LiteralPath (Join-Path $folder 'decode_audit.json') -Raw|ConvertFrom-Json;Pin-Refs $ownerAudit.evidence 'Actual owner initialization471 audit';$auditPins+=@(@{path=(Join-Path $relativeOutput 'decode_audit.json').Replace([char]92,[char]47);sha256=(Get-FileHash -LiteralPath (Join-Path $folder 'decode_audit.json')).Hash})+@($ownerAudit.evidence)
$oggAudit=Get-Content -LiteralPath (Join-Path $combat 'NativeOgg469FamilyAudit/audit.json') -Raw|ConvertFrom-Json;Pin-Refs $oggAudit.evidence 'Ogg469 audit';$auditPins+=@(@{path='Tools/Artifacts/CombatC3Animated/NativeOgg469FamilyAudit/audit.json';sha256=(Get-FileHash -LiteralPath (Join-Path $combat 'NativeOgg469FamilyAudit/audit.json')).Hash})+@($oggAudit.evidence)
$getterAuditPath=Join-Path $folder 'vtable_audit481.json';$getterAudit=Get-Content -LiteralPath $getterAuditPath -Raw|ConvertFrom-Json
Pin-Refs $getterAudit.evidence 'Native getter evidence'
$auditPins+=@(@{path=$getterAuditPath.Substring($root.Length+1);sha256=(Get-FileHash -LiteralPath $getterAuditPath).Hash})+@($getterAudit.evidence)
$identity=[ordered]@{status='BUILD_ONLY_NO_ORIGINAL_EXECUTION';compilerProfile='MSVC x86 WindowsSDK10.0.26100.0 /MT /O2 /arch:IA32 /fp:strict bcrypt.lib';binary=@{path=$binary.Substring($root.Length+1).Replace([char]92,[char]47);sha256=(Get-FileHash -LiteralPath $binary).Hash;writtenUtc=(Get-Item -LiteralPath $binary).LastWriteTimeUtc.ToString('o')};publicSources=$publicIdentity.files;sourcePins=$sourcePins;generatedIncludes=$generated;responseFiles=$response;audits=$auditPins;acceptances=$acceptancePins;protected=$prior.protected;scope='Build only; pinned synthetic Ogg variable setup headers construct native shared graph and populated retirement. Complete genuine packet decode oracle only; live resource/audio/persistence/Unity/production/C3 excluded.'}
$identity|ConvertTo-Json -Depth 8|Set-Content -LiteralPath (Join-Path $output 'identity.json')
'PASS: constructor x86 oracle built only; original instructions not executed.'
