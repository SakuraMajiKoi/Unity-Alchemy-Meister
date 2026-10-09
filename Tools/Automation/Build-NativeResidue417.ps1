param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
$artifactRoot=[IO.Path]::GetFullPath((Join-Path $root 'Tools/Artifacts'))+[IO.Path]::DirectorySeparatorChar
if(-not $output.StartsWith($artifactRoot,[StringComparison]::OrdinalIgnoreCase)-or(Test-Path -LiteralPath $output)){throw 'Fresh Tools/Artifacts evidence required'}
New-Item -ItemType Directory -Path $output|Out-Null

$combat=Join-Path $root 'Tools/Artifacts/CombatC3Animated'
$prior=Get-Content -LiteralPath (Join-Path $combat 'NativeCodec381Acceptance.json') -Raw|ConvertFrom-Json
foreach($ref in $prior.protected){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw 'Protected identity changed before build'}}

function Invoke-Owned([string]$File,[string[]]$Arguments,[string]$Stem,[int]$Timeout){
    $info=[Diagnostics.ProcessStartInfo]::new($File)
    $info.UseShellExecute=$false;$info.CreateNoWindow=$true;$info.WorkingDirectory=$root
    $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
    if($File -eq 'cmd.exe'){$info.Arguments='/d /s /c "'+$Arguments[0]+'"'}
    else{foreach($arg in $Arguments){$info.ArgumentList.Add($arg)}}
    $process=[Diagnostics.Process]::Start($info)
    $stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
    if(-not $process.WaitForExit($Timeout)){$process.Kill($true);throw 'Owned ABI build timed out'}
    [IO.File]::WriteAllText($Stem+'.stdout.log',$stdout.Result)
    [IO.File]::WriteAllText($Stem+'.stderr.log',$stderr.Result)
    if($process.ExitCode -ne 0){throw "Owned ABI build failed: $Stem"}
    return $stdout.Result
}

$acceptanceFiles=@(
    'Tools/Artifacts/CombatC3Animated/NativeCodec381Acceptance.json',
    'Tools/Artifacts/CombatC3Animated/NativeBook407Acceptance.json',
    'Tools/Artifacts/CombatC3Animated/NativeVectors409Acceptance.json',
    'Tools/Artifacts/CombatC3Animated/NativeStrided411Acceptance.json',
    'Tools/Artifacts/CombatC3Animated/NativeArena413Acceptance.json',
    'Tools/Artifacts/CombatC3Animated/NativeFloor401Acceptance.json',
    'Tools/Artifacts/CombatC3Animated/NativeFloorInverse415Acceptance.json'
)
$expectedStatuses=@{
    'NativeBook407Acceptance.json'='PASS_SCOPED_HUFFMAN_ENTRY_ORACLE'
    'NativeVectors409Acceptance.json'='PASS_SCOPED_CODEBOOK_VECTOR_ORACLE'
    'NativeStrided411Acceptance.json'='PASS_SCOPED_STRIDED_STACK_ORACLE'
    'NativeArena413Acceptance.json'='PASS_SCOPED_BLOCK_ARENA_ORACLE'
    'NativeFloor401Acceptance.json'='PASS_SCOPED_FLOOR_POINT_LINE_ORACLE'
    'NativeFloorInverse415Acceptance.json'='PASS_SCOPED_FLOOR1_INVERSE_ORACLE'
}
$manifestData=@()
foreach($path in $acceptanceFiles){
    $manifest=Get-Content -LiteralPath $path -Raw|ConvertFrom-Json
    $name=[IO.Path]::GetFileName($path)
    if($expectedStatuses.ContainsKey($name)-and$manifest.status -ne $expectedStatuses[$name]){throw "Upstream acceptance status mismatch: $name"}
    foreach($ref in $manifest.sources){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw "Accepted source changed: $($ref.path)"}}
    $manifestData+=,$manifest
}

$residueEvidencePath='Tools/Artifacts/CombatC3Animated/NativeResidue416Evidence.json'
$residueEvidence=Get-Content -LiteralPath $residueEvidencePath -Raw|ConvertFrom-Json
if($residueEvidence.status -ne 'PASS_STATIC_RESIDUE_INVERSE_AUDIT'){throw 'Residue static evidence status mismatch'}
foreach($ref in $residueEvidence.sources){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw "Residue evidence source changed: $($ref.path)"}}
foreach($ref in $residueEvidence.static){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw "Residue static evidence changed: $($ref.path)"}}
$auditPath='Tools/Artifacts/CombatC3Animated/NativeResidue416ReviewedAudit/audit.json'
$audit=Get-Content -LiteralPath $auditPath -Raw|ConvertFrom-Json
if($audit.status -ne 'PASS_STATIC_RESIDUE_INVERSE_AUDIT'-or$audit.instructionCount -ne 383-or$audit.calls.Count -ne 9-or$audit.embeddedCallbacks.Count -ne 2-or$audit.indirectCalls.Count -ne 1-or$audit.reads.Count -ne 1){throw 'Incomplete residue inverse static audit'}
foreach($ref in $audit.evidence){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw "Residue audit input changed: $($ref.path)"}}

$publicRoot=Join-Path $combat 'NativeCodec381Sources'
$publicIdentity=Get-Content -LiteralPath (Join-Path $publicRoot 'identity.json') -Raw|ConvertFrom-Json
if($publicIdentity.status -ne 'PASS_PUBLIC_SOURCE_EXTRACTION'){throw 'Pinned public source identity unavailable'}
foreach($ref in $publicIdentity.files){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw "Public candidate source changed: $($ref.path)"}}

$fixtureRoot=Join-Path $root 'Tools/Native/CodecOverlapOracle'
$source=Join-Path $fixtureRoot 'codec_residue_oracle.cpp'
$folder=Join-Path $output 'x86';New-Item -ItemType Directory -Path $folder|Out-Null
$binary=Join-Path $folder 'codec_residue_oracle417.exe'
$relativeOutput=Join-Path $ArtifactDirectory 'x86'
$generators=@(
    'Tools/Automation/Generate-NativeTrig393Header.py',
    'Tools/Automation/Generate-NativePacket404Headers.py',
    'Tools/Automation/Generate-NativeBook407Headers.py',
    'Tools/Automation/Generate-NativeVectors409Headers.py',
    'Tools/Automation/Generate-NativeArena413Headers.py',
    'Tools/Automation/Generate-NativeFloor401Headers.py',
    'Tools/Automation/Generate-NativeFloorInverse415Headers.py',
    'Tools/Automation/Generate-NativeStrided411Headers.py',
    'Tools/Automation/Generate-NativeResidue417Headers.py'
)
& python $generators[0] --output (Join-Path $relativeOutput 'trig_audit393.h')
if($LASTEXITCODE -ne 0){throw 'Trig numeric metadata generation failed'}
& python $generators[1] --output-directory $relativeOutput
if($LASTEXITCODE -ne 0){throw 'Packet metadata generation failed'}
& python $generators[2] --output-directory $relativeOutput
if($LASTEXITCODE -ne 0){throw 'Book metadata generation failed'}
& python $generators[3] --output-directory $relativeOutput
if($LASTEXITCODE -ne 0){throw 'Vector metadata generation failed'}
& python $generators[4] --output-directory $relativeOutput
if($LASTEXITCODE -ne 0){throw 'Arena metadata generation failed'}
& python $generators[5] --output-directory $relativeOutput
if($LASTEXITCODE -ne 0){throw 'Floor metadata generation failed'}
& python $generators[6] --output-directory $relativeOutput
if($LASTEXITCODE -ne 0){throw 'Floor inverse helper generation failed'}
& python $generators[7] --output-directory $relativeOutput
if($LASTEXITCODE -ne 0){throw 'Strided metadata generation failed'}
& python $generators[8] --output-directory $relativeOutput
if($LASTEXITCODE -ne 0){throw 'Residue helper generation failed'}

$vswhere=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
$vs=& $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
if(-not $vs){throw 'Visual C++ unavailable'}
$vcvars=Join-Path $vs 'VC/Auxiliary/Build/vcvarsall.bat'
$vorbis=Join-Path $publicRoot 'vorbis';$ogg=Join-Path $publicRoot 'ogg'
$include='/I"'+$fixtureRoot+'" /I"'+$folder+'" /I"'+(Join-Path $vorbis 'include')+'" /I"'+(Join-Path $vorbis 'lib')+'" /I"'+(Join-Path $ogg 'include')+'"'

# codebook.c, floor1.c and res0.c are supplied by their owned fixtures.
# block.c remains the ordinary public implementation used by the arena fixture.
$names=@('mdct','smallft','block','envelope','window','lsp','lpc','analysis','synthesis','psy','info','floor0','mapping0','registry','sharedbook','lookup','bitrate','vorbisenc')
$cSources=@($names|ForEach-Object {'"'+(Join-Path $vorbis "lib/$_.c")+'"'})+@('"'+(Join-Path $ogg 'src/framing.c')+'"','"'+(Join-Path $ogg 'src/bitwise.c')+'"')
$cSources+=@(
    '"'+(Join-Path $fixtureRoot 'public_book_fixture.c')+'"',
    '"'+(Join-Path $fixtureRoot 'public_floor_inverse_fixture.c')+'"',
    '"'+(Join-Path $fixtureRoot 'public_floor_arena_fixture.c')+'"',
    '"'+(Join-Path $fixtureRoot 'public_residue_inverse_fixture.c')+'"'
)
[IO.File]::WriteAllText((Join-Path $folder 'c.rsp'),('/nologo /TC /c /MT /O2 /arch:IA32 /fp:strict '+$include+"`n"+($cSources -join "`n")))
[IO.File]::WriteAllText((Join-Path $folder 'probe.rsp'),('/nologo /std:c++17 /EHsc /c /MT /O2 /arch:IA32 /fp:strict '+$include+' "'+$source+'"'))
$command='call "{0}" x86 10.0.26100.0 && cd /d "{1}" && cl.exe @c.rsp && cl.exe @probe.rsp && cl.exe /nologo /MT /Fe"{2}" *.obj bcrypt.lib' -f $vcvars,$folder,$binary
$null=Invoke-Owned 'cmd.exe' @($command) (Join-Path $folder 'build') 180000

$generated=@(
    'trig_audit393.h','packet404_helpers.h','packet_audit404.h',
    'book407_packet_helpers.h','book_audit407.h','vector409_book_helpers.h','vector_audit409.h',
    'arena_audit413.h','floor401_helpers.h','floor_audit401.h',
    'floor_inverse415_helpers.h','floor_inverse_audit415.h','floor_inverse415_arena_selected.h',
    'strided411_book_helpers.h','strided_audit411.h','residue417_helpers.h','residue_audit417.h'
)
foreach($name in $generated){if(-not(Test-Path -LiteralPath (Join-Path $folder $name))){throw "Missing generated include: $name"}}
$written=(Get-Item -LiteralPath $binary).LastWriteTimeUtc.ToString('o')
$binaryHash=(Get-FileHash -LiteralPath $binary).Hash
foreach($ref in $prior.protected){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw 'Protected identity changed during build'}}

$sourceFiles=@(
    'Tools/Automation/Build-NativeResidue417.ps1',
    'Tools/Automation/Generate-NativeResidue417Headers.py',
    'Tools/Native/CodecOverlapOracle/codec_residue_oracle.cpp',
    'Tools/Native/CodecOverlapOracle/residue_inverse_fixture.h',
    'Tools/Native/CodecOverlapOracle/public_residue_inverse_fixture.c',
    'Tools/Artifacts/CombatC3Animated/NativeCodec381Sources/identity.json'
)
foreach($manifest in $manifestData){foreach($ref in $manifest.sources){$sourceFiles+=($ref.path -replace '\\','/')}}
$sourceFiles+=@(
    'Tools/Automation/Generate-NativeTrig393Header.py',
    'Tools/Automation/Generate-NativePacket404Headers.py',
    'Tools/Automation/Generate-NativeBook407Headers.py',
    'Tools/Automation/Generate-NativeVectors409Headers.py',
    'Tools/Automation/Generate-NativeArena413Headers.py',
    'Tools/Automation/Generate-NativeFloor401Headers.py',
    'Tools/Automation/Generate-NativeFloorInverse415Headers.py',
    'Tools/Automation/Generate-NativeStrided411Headers.py'
)
$sourceFiles=@($sourceFiles|Sort-Object -Unique)
$sourcePins=$sourceFiles|ForEach-Object{@{path=$_;sha256=(Get-FileHash -LiteralPath $_).Hash}}
$generatedPins=$generated|ForEach-Object{$p=Join-Path $folder $_;@{path=$p.Substring($root.Length+1);sha256=(Get-FileHash -LiteralPath $p).Hash}}
$responsePins=@('c.rsp','probe.rsp')|ForEach-Object{$p=Join-Path $folder $_;@{path=$p.Substring($root.Length+1);sha256=(Get-FileHash -LiteralPath $p).Hash}}
$auditFiles=@(
    'Tools/Artifacts/CombatC3Animated/NativeResidue416ReviewedAudit/audit.json',
    'Tools/Artifacts/CombatC3Animated/NativeResidue416Evidence.json',
    'Tools/Artifacts/CombatC3Animated/NativeVectors408BoundedAudit/audit.json',
    'Tools/Artifacts/CombatC3Animated/NativeStrided410CompleteAudit/audit.json',
    'Tools/Artifacts/CombatC3Animated/NativeFloorInverse414FragmentAudit/audit.json'
)
$auditFiles+=@($residueEvidence.static|ForEach-Object{$_.path})
$auditFiles+=@($residueEvidence.sources|ForEach-Object{$_.path})
$auditFiles+=@($audit.evidence|ForEach-Object{$_.path})
$auditFiles=@($auditFiles|Sort-Object -Unique)
$auditPins=$auditFiles|ForEach-Object{@{path=$_;sha256=(Get-FileHash -LiteralPath $_).Hash}}
$acceptancePins=$acceptanceFiles|ForEach-Object{@{path=$_;sha256=(Get-FileHash -LiteralPath $_).Hash}}
$acceptancePins+=@{path=$residueEvidencePath;sha256=(Get-FileHash -LiteralPath $residueEvidencePath).Hash}
$binaryInfo=@{sha256=$binaryHash;writtenUtc=$written;path=$binary.Substring($root.Length+1)}
$auditInfo=@{path=$auditPath;sha256=(Get-FileHash -LiteralPath $auditPath).Hash;instructionCount=$audit.instructionCount;calls=$audit.calls.Count;callbacks=$audit.embeddedCallbacks.Count;indirectCalls=$audit.indirectCalls.Count;reads=$audit.reads.Count}
$buildIdentity=[ordered]@{
    status='BUILD_ONLY_NO_ORIGINAL_EXECUTION'
    compilerProfile='MSVC x86, Windows SDK 10.0.26100.0, /MT /O2 /arch:IA32 /fp:strict'
    binary=$binaryInfo
    publicSources=$publicIdentity.files
    protected=$prior.protected
    sourcePins=$sourcePins
    generatedIncludes=$generatedPins
    responseFiles=$responsePins
    audits=$auditPins
    acceptances=$acceptancePins
    residueAudit=$auditInfo
    scope='Build only. Selected native residue inverse fragments and public residue/book/floor/arena fixtures compile into the owned probe. No original or candidate oracle executable launched.'
}
$buildIdentity|ConvertTo-Json -Depth 8|Set-Content -LiteralPath (Join-Path $output 'identity.json')
'PASS: scoped residue inverse x86 oracle built only; original instructions were not executed.'
