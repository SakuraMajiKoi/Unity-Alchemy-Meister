param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
$artifactRoot=[IO.Path]::GetFullPath((Join-Path $root 'Tools/Artifacts'))+[IO.Path]::DirectorySeparatorChar
if(-not $output.StartsWith($artifactRoot,[StringComparison]::OrdinalIgnoreCase)-or(Test-Path -LiteralPath $output)){throw 'Fresh Tools/Artifacts evidence required'}
New-Item -ItemType Directory -Path $output|Out-Null
$combat=Join-Path $root 'Tools/Artifacts/CombatC3Animated'

function Pin-Refs($refs,[string]$label){
    foreach($ref in $refs){$path=Join-Path $root $ref.path;if((Get-FileHash -LiteralPath $path).Hash -ne $ref.sha256){throw "$label changed: $($ref.path)"}}
}
function Invoke-Owned([string]$File,[string[]]$Arguments,[string]$Stem,[int]$Timeout){
    $info=[Diagnostics.ProcessStartInfo]::new($File);$info.UseShellExecute=$false;$info.CreateNoWindow=$true;$info.WorkingDirectory=$root
    $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
    if($File -eq 'cmd.exe'){$info.Arguments='/d /s /c "'+$Arguments[0]+'"'}else{foreach($arg in $Arguments){$info.ArgumentList.Add($arg)}}
    $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
    if(-not $process.WaitForExit($Timeout)){$process.Kill($true);throw 'Owned stream build timed out'}
    [IO.File]::WriteAllText($Stem+'.stdout.log',$stdout.Result);[IO.File]::WriteAllText($Stem+'.stderr.log',$stderr.Result)
    if($process.ExitCode -ne 0){throw "Owned stream build failed: $Stem"};return $stdout.Result
}

$priorPath=Join-Path $combat 'NativeCodec381Acceptance.json';$prior=Get-Content -LiteralPath $priorPath -Raw|ConvertFrom-Json
foreach($ref in $prior.protected){Pin-Refs @($ref) 'Protected identity before build'}
$acceptanceNames=@(
    'NativeCodec381Acceptance.json','NativeBook407Acceptance.json','NativeVectors409Acceptance.json',
    'NativeStrided411Acceptance.json','NativeArena413Acceptance.json','NativeFloor401Acceptance.json',
    'NativeFloorInverse415Acceptance.json','NativeResidue417Acceptance.json','NativeWindow389Acceptance.json',
    'NativeMdct391Acceptance.json','NativeWindowCoefficients396Acceptance.json','NativeMdctCoefficients398Acceptance.json',
    'NativeMapping419Acceptance.json','NativeSynthesis421Acceptance.json',
    'NativeOverlap386Acceptance.json','NativeOverlap386ClarifiedAcceptance.json'
)
$expected=@{
    'NativeBook407Acceptance.json'='PASS_SCOPED_HUFFMAN_ENTRY_ORACLE'
    'NativeVectors409Acceptance.json'='PASS_SCOPED_CODEBOOK_VECTOR_ORACLE'
    'NativeStrided411Acceptance.json'='PASS_SCOPED_STRIDED_STACK_ORACLE'
    'NativeArena413Acceptance.json'='PASS_SCOPED_BLOCK_ARENA_ORACLE'
    'NativeFloor401Acceptance.json'='PASS_SCOPED_FLOOR_POINT_LINE_ORACLE'
    'NativeFloorInverse415Acceptance.json'='PASS_SCOPED_FLOOR1_INVERSE_ORACLE'
    'NativeResidue417Acceptance.json'='PASS_SCOPED_RESIDUE_INVERSE_ORACLE'
    'NativeWindow389Acceptance.json'='PASS_SCOPED_ORIGINAL_WINDOW_ORACLE'
    'NativeMdct391Acceptance.json'='PASS_SCOPED_ORIGINAL_MDCT_SNAPSHOT_ORACLE'
    'NativeWindowCoefficients396Acceptance.json'='PASS_SCOPED_CONTROLLED_WINDOW_COEFFICIENT_ORACLE'
    'NativeMdctCoefficients398Acceptance.json'='PASS_SCOPED_CONTROLLED_MDCT_COEFFICIENT_ORACLE'
    'NativeMapping419Acceptance.json'='PASS_SCOPED_MAPPING_INVERSE_ORACLE'
    'NativeSynthesis421Acceptance.json'='PASS_SCOPED_PACKET_SYNTHESIS_ORACLE'
    'NativeOverlap386Acceptance.json'='PASS_SCOPED_ORIGINAL_OVERLAP_ORACLE'
    'NativeOverlap386ClarifiedAcceptance.json'='PASS_SCOPED_ORIGINAL_OVERLAP_ORACLE'
}
$manifests=@()
foreach($name in $acceptanceNames){
    $path=Join-Path $combat $name;$manifest=Get-Content -LiteralPath $path -Raw|ConvertFrom-Json
    if($expected.ContainsKey($name)-and$manifest.status -ne $expected[$name]){throw "Acceptance status mismatch: $name"}
    Pin-Refs $manifest.sources $name
    if($manifest.static){Pin-Refs $manifest.static "$name static"}
    foreach($section in @('reports','regressions')){foreach($ref in $manifest.$section){Pin-Refs @($ref) "$name $section"}}
    $manifests+=,$manifest
}

$auditPath=Join-Path $combat 'NativeMapping418ReviewedAudit/audit.json';$audit=Get-Content -LiteralPath $auditPath -Raw|ConvertFrom-Json
if($audit.status -ne 'PASS_STATIC_MAPPING_AUDIT'-or$audit.originalSha256 -ne '977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4'-or$audit.instructionCount -ne 461-or$audit.directCalls.Count -ne 8-or$audit.indirectCalls.Count -ne 3-or$audit.registryReads.Count -ne 3-or$audit.cookieReads.Count -ne 1){throw 'Mapping static audit incomplete or unexpected'}
Pin-Refs $audit.evidence 'Mapping audit evidence'

$synthesisAuditPath=Join-Path $combat 'NativeSynthesis420Audit/audit.json';$synthesisAudit=Get-Content -LiteralPath $synthesisAuditPath -Raw|ConvertFrom-Json
if($synthesisAudit.status -ne 'PASS_STATIC_SYNTHESIS_ENTRY_AUDIT'-or$synthesisAudit.originalSha256 -ne '977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4'-or$synthesisAudit.instructionCount -ne 146-or$synthesisAudit.directCalls.Count -ne 8-or$synthesisAudit.indirectCalls.Count -ne 1-or$synthesisAudit.registryReads.Count -ne 1){throw 'Synthesis static audit incomplete or unexpected'}
Pin-Refs $synthesisAudit.evidence 'Synthesis audit evidence'

$pcmAuditPath=Join-Path $combat 'NativePcm422CompleteAudit/audit.json';$pcmAudit=Get-Content -LiteralPath $pcmAuditPath -Raw|ConvertFrom-Json
if($pcmAudit.status -ne 'PASS_STATIC_NATIVE_PCM_ACCESS_AUDIT'-or$pcmAudit.originalSha256 -ne '977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4'-or$pcmAudit.instructionCount -ne 56-or$pcmAudit.spans.Count -ne 2-or$pcmAudit.directCalls.Count -ne 0-or$pcmAudit.indirectCalls.Count -ne 0){throw 'Native PCM access audit incomplete or unexpected'}
Pin-Refs $pcmAudit.evidence 'Native PCM access audit evidence'
$pcmAuditor='Tools/Automation/Audit-NativePcm422.py';if(-not(Test-Path -LiteralPath (Join-Path $root $pcmAuditor))){throw 'Native PCM audit source unavailable'}

$publicRoot=Join-Path $combat 'NativeCodec381Sources';$publicIdentity=Get-Content -LiteralPath (Join-Path $publicRoot 'identity.json') -Raw|ConvertFrom-Json
if($publicIdentity.status -ne 'PASS_PUBLIC_SOURCE_EXTRACTION'){throw 'Pinned public source identity unavailable'}
Pin-Refs $publicIdentity.files 'Public codec source'
$fixtureRoot=Join-Path $root 'Tools/Native/CodecOverlapOracle';$folder=Join-Path $output 'x86';New-Item -ItemType Directory -Path $folder|Out-Null
$relativeOutput=Join-Path $ArtifactDirectory 'x86';$binary=Join-Path $folder 'codec_stream_oracle423.exe'
$generators=@(
    'Tools/Automation/Generate-NativeTrig393Header.py','Tools/Automation/Generate-NativePacket404Headers.py',
    'Tools/Automation/Generate-NativeBook407Headers.py','Tools/Automation/Generate-NativeVectors409Headers.py',
    'Tools/Automation/Generate-NativeArena413Headers.py','Tools/Automation/Generate-NativeFloor401Headers.py',
    'Tools/Automation/Generate-NativeFloorInverse415Headers.py','Tools/Automation/Generate-NativeStrided411Headers.py',
    'Tools/Automation/Generate-NativeResidue417Headers.py','Tools/Automation/Generate-NativeMdct391Header.py',
    'Tools/Automation/Generate-NativeMapping419Headers.py','Tools/Automation/Generate-NativeSynthesis421Headers.py',
    'Tools/Automation/Generate-NativeStream423Headers.py'
)
& python $generators[0] --output (Join-Path $relativeOutput 'trig_audit393.h');if($LASTEXITCODE -ne 0){throw 'Trig metadata generation failed'}
& python $generators[1] --output-directory $relativeOutput;if($LASTEXITCODE -ne 0){throw 'Packet metadata generation failed'}
& python $generators[2] --output-directory $relativeOutput;if($LASTEXITCODE -ne 0){throw 'Book metadata generation failed'}
& python $generators[3] --output-directory $relativeOutput;if($LASTEXITCODE -ne 0){throw 'Vector metadata generation failed'}
& python $generators[4] --output-directory $relativeOutput;if($LASTEXITCODE -ne 0){throw 'Arena metadata generation failed'}
& python $generators[5] --output-directory $relativeOutput;if($LASTEXITCODE -ne 0){throw 'Floor metadata generation failed'}
& python $generators[6] --output-directory $relativeOutput;if($LASTEXITCODE -ne 0){throw 'Floor inverse helper generation failed'}
& python $generators[7] --output-directory $relativeOutput;if($LASTEXITCODE -ne 0){throw 'Strided metadata generation failed'}
& python $generators[8] --output-directory $relativeOutput;if($LASTEXITCODE -ne 0){throw 'Residue helper generation failed'}
& python $generators[9] --output (Join-Path $relativeOutput 'mdct_audit391.h');if($LASTEXITCODE -ne 0){throw 'MDCT metadata generation failed'}
& python $generators[10] --output-directory $relativeOutput;if($LASTEXITCODE -ne 0){throw 'Mapping helper generation failed'}
& python $generators[11] --output-directory $relativeOutput;if($LASTEXITCODE -ne 0){throw 'Synthesis helper generation failed'}
& python $generators[12] --output-directory $relativeOutput;if($LASTEXITCODE -ne 0){throw 'Stream helper generation failed'}

$vswhere=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
$vs=& $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
if(-not $vs){throw 'Visual C++ unavailable'};$vcvars=Join-Path $vs 'VC/Auxiliary/Build/vcvarsall.bat'
$vorbis=Join-Path $publicRoot 'vorbis';$ogg=Join-Path $publicRoot 'ogg'
$include='/I"'+$fixtureRoot+'" /I"'+$folder+'" /I"'+(Join-Path $vorbis 'include')+'" /I"'+(Join-Path $vorbis 'lib')+'" /I"'+(Join-Path $ogg 'include')+'"'
# mapping0.c, codebook.c, floor1.c, res0.c and the selected synthesis entry are supplied by owned fixtures.
$names=@('mdct','smallft','block','envelope','window','lsp','lpc','analysis','synthesis','psy','info','floor0','registry','sharedbook','lookup','bitrate','vorbisenc')
$cSources=@($names|ForEach-Object {'"'+(Join-Path $vorbis "lib/$_.c")+'"'})+@('"'+(Join-Path $ogg 'src/framing.c')+'"','"'+(Join-Path $ogg 'src/bitwise.c')+'"')
$cSources+=@(
    '"'+(Join-Path $fixtureRoot 'public_book_fixture.c')+'"',
    '"'+(Join-Path $fixtureRoot 'public_floor_inverse_fixture.c')+'"',
    '"'+(Join-Path $fixtureRoot 'public_floor_arena_fixture.c')+'"',
    '"'+(Join-Path $fixtureRoot 'public_residue_inverse_fixture.c')+'"',
    '"'+(Join-Path $fixtureRoot 'public_mapping_inverse_fixture.c')+'"',
    '"'+(Join-Path $fixtureRoot 'public_synthesis_fixture.c')+'"'
)
$source=Join-Path $fixtureRoot 'codec_stream_oracle.cpp'
[IO.File]::WriteAllText((Join-Path $folder 'c.rsp'),('/nologo /TC /c /MT /O2 /arch:IA32 /fp:strict '+$include+"`n"+($cSources -join "`n")))
[IO.File]::WriteAllText((Join-Path $folder 'probe.rsp'),('/nologo /std:c++17 /EHsc /c /MT /O2 /arch:IA32 /fp:strict '+$include+' "'+$source+'"'))
$command='call "{0}" x86 10.0.26100.0 && cd /d "{1}" && cl.exe @c.rsp && cl.exe @probe.rsp && cl.exe /nologo /MT /Fe"{2}" *.obj bcrypt.lib' -f $vcvars,$folder,$binary
$null=Invoke-Owned 'cmd.exe' @($command) (Join-Path $folder 'build') 180000

$generated=@('trig_audit393.h','packet404_helpers.h','packet_audit404.h','book407_packet_helpers.h','book_audit407.h',
    'vector409_book_helpers.h','vector_audit409.h','arena_audit413.h','floor401_helpers.h','floor_audit401.h',
    'floor_inverse415_helpers.h','floor_inverse_audit415.h','floor_inverse415_arena_selected.h','strided411_book_helpers.h',
    'strided_audit411.h','residue417_helpers.h','residue_audit417.h','mdct_audit391.h','mapping419_helpers.h','mapping_audit419.h',
    'synthesis421_helpers.h','synthesis_audit421.h','synthesis421_selected.h','stream423_helpers.h','pcm_audit423.h')
foreach($name in $generated){if(-not(Test-Path -LiteralPath (Join-Path $folder $name))){throw "Missing generated include: $name"}}
foreach($ref in $prior.protected){Pin-Refs @($ref) 'Protected identity during build'}

$sourceFiles=@('Tools/Automation/Build-NativeMapping419.ps1','Tools/Automation/Generate-NativeMapping419Headers.py',
    'Tools/Automation/Build-NativeSynthesis421.ps1','Tools/Automation/Generate-NativeSynthesis421Headers.py',
    'Tools/Automation/Audit-NativeSynthesis420.py','Tools/Automation/Build-NativeStream423.ps1',
    'Tools/Automation/Generate-NativeStream423Headers.py','Tools/Automation/Audit-NativePcm422.py',
    'Tools/Native/CodecOverlapOracle/codec_mapping_oracle.cpp','Tools/Native/CodecOverlapOracle/mapping_inverse_fixture.h',
    'Tools/Native/CodecOverlapOracle/public_mapping_inverse_fixture.c','Tools/Native/CodecOverlapOracle/codec_synthesis_oracle.cpp',
    'Tools/Native/CodecOverlapOracle/public_synthesis_fixture.c','Tools/Native/CodecOverlapOracle/codec_stream_oracle.cpp',
    'Tools/Artifacts/CombatC3Animated/NativeCodec381Sources/identity.json')
foreach($manifest in $manifests){foreach($section in @('sources','static','reports','regressions')){foreach($ref in $manifest.$section){$sourceFiles+=$ref.path.Replace([char]92,[char]47)}}}
$sourceFiles+=@($generators)
$sourceFiles=@($sourceFiles|Sort-Object -Unique)
$sourcePins=$sourceFiles|ForEach-Object{@{path=$_;sha256=(Get-FileHash -LiteralPath (Join-Path $root $_)).Hash}}
$generatedPins=$generated|ForEach-Object{$p=Join-Path $folder $_;@{path=$p.Substring($root.Length+1);sha256=(Get-FileHash -LiteralPath $p).Hash}}
$responsePins=@('c.rsp','probe.rsp')|ForEach-Object{$p=Join-Path $folder $_;@{path=$p.Substring($root.Length+1);sha256=(Get-FileHash -LiteralPath $p).Hash}}
$auditPins=@(@{path='Tools/Artifacts/CombatC3Animated/NativeMapping418ReviewedAudit/audit.json';sha256=(Get-FileHash -LiteralPath $auditPath).Hash})
$auditPins+=@($audit.evidence|ForEach-Object{@{path=$_.path;sha256=$_.sha256}})
$auditPins+=@(@{path='Tools/Artifacts/CombatC3Animated/NativeSynthesis420Audit/audit.json';sha256=(Get-FileHash -LiteralPath $synthesisAuditPath).Hash})
$auditPins+=@($synthesisAudit.evidence|ForEach-Object{@{path=$_.path;sha256=$_.sha256}})
$auditPins+=@(@{path='Tools/Artifacts/CombatC3Animated/NativePcm422CompleteAudit/audit.json';sha256=(Get-FileHash -LiteralPath $pcmAuditPath).Hash})
$auditPins+=@($pcmAudit.evidence|ForEach-Object{@{path=$_.path;sha256=$_.sha256}})
$auditPins+=@(@{path=$pcmAuditor;sha256=(Get-FileHash -LiteralPath (Join-Path $root $pcmAuditor)).Hash})
$acceptancePins=$acceptanceNames|ForEach-Object{$p=Join-Path $combat $_;@{path=$p.Substring($root.Length+1);sha256=(Get-FileHash -LiteralPath $p).Hash}}
$binaryInfo=@{path=$binary.Substring($root.Length+1);sha256=(Get-FileHash -LiteralPath $binary).Hash;writtenUtc=(Get-Item -LiteralPath $binary).LastWriteTimeUtc.ToString('o')}
$buildIdentity=[ordered]@{status='BUILD_ONLY_NO_ORIGINAL_EXECUTION';compilerProfile='MSVC x86, Windows SDK 10.0.26100.0, /MT /O2 /arch:IA32 /fp:strict';binary=$binaryInfo;publicSources=$publicIdentity.files;protected=$prior.protected;sourcePins=$sourcePins;generatedIncludes=$generatedPins;responseFiles=$responsePins;audits=$auditPins;acceptances=$acceptancePins;mappingAudit=@{instructionCount=$audit.instructionCount;directCalls=$audit.directCalls.Count;indirectCalls=$audit.indirectCalls.Count;registryReads=$audit.registryReads.Count;cookieReads=$audit.cookieReads.Count};synthesisAudit=@{instructionCount=$synthesisAudit.instructionCount;directCalls=$synthesisAudit.directCalls.Count;indirectCalls=$synthesisAudit.indirectCalls.Count;registryReads=$synthesisAudit.registryReads.Count};pcmAudit=@{instructionCount=$pcmAudit.instructionCount;spans=$pcmAudit.spans.Count;directCalls=$pcmAudit.directCalls.Count;indirectCalls=$pcmAudit.indirectCalls.Count};scope='Build only. Frozen packet-synthesis helpers and native PCM leaves compile into the owned stream probe; native stream code was not executed.'}
$buildIdentity|ConvertTo-Json -Depth 8|Set-Content -LiteralPath (Join-Path $output 'identity.json')
'PASS: scoped stream x86 oracle built only; original stream instructions were not executed.'
