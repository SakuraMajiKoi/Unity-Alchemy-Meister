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
$null=Verify-Manifest 'NativeFloatUnpack434Acceptance.json' 'PASS_SCOPED_NATIVE_FLOAT_UNPACK_ORACLE'
$null=Verify-Manifest 'NativeBookPower438Acceptance.json' 'PASS_SCOPED_NATIVE_BOOK_POWER_ORACLE'
$null=Verify-Manifest 'NativeLargeBook440Acceptance.json' 'PASS_SCOPED_NATIVE_LARGE_BOOK_ORACLE'
$null=Verify-Manifest 'NativePacket404Acceptance.json' 'PASS_SCOPED_PACKET_INTEGER_ORACLE'
$null=Verify-Manifest 'NativeResidueLook448Acceptance.json' 'PASS_SCOPED_NATIVE_RESIDUE_LOOK_ORACLE'
$null=Verify-Manifest 'NativeSetupParse452Acceptance.json' 'PASS_SCOPED_NATIVE_SETUP_PARSE_ORACLE'
$null=Verify-Manifest 'NativeFloorLook446Acceptance.json' 'PASS_SCOPED_NATIVE_FLOOR_LOOK_ORACLE'
$auditPath=Join-Path $combat 'NativeResidueLook447Audit/audit.json';$audit=Get-Content -LiteralPath $auditPath -Raw|ConvertFrom-Json
if($audit.status -ne 'PASS_STATIC_NATIVE_RESIDUE_LOOK_AUDIT'-or$audit.directCalls.Count -ne 15){throw 'Complete floor lookup audit required'}
Pin-Refs $audit.evidence 'Power audit evidence'
$publicRoot=Join-Path $combat 'NativeCodec381Sources';$publicIdentity=Get-Content -LiteralPath (Join-Path $publicRoot 'identity.json') -Raw|ConvertFrom-Json
if($publicIdentity.status -ne 'PASS_PUBLIC_SOURCE_EXTRACTION'){throw 'Public source identity unavailable'};Pin-Refs $publicIdentity.files 'Public codec source'
$folder=Join-Path $output 'x86';New-Item -ItemType Directory -Path $folder|Out-Null
$generator='Tools/Automation/Generate-NativeParsedFloorLook456Headers.py';$relativeOutput=Join-Path $ArtifactDirectory 'x86'
& python $generator --output-directory $relativeOutput;if($LASTEXITCODE -ne 0){throw 'Power metadata generation failed'}
$fixture=Join-Path $root 'Tools/Native/CodecOverlapOracle';$driver=Join-Path $fixture 'codec_parsed_floor_look_oracle.cpp'
$vswhere=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe';$vs=& $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
if(-not $vs){throw 'Visual C++ unavailable'};$vcvars=Join-Path $vs 'VC/Auxiliary/Build/vcvarsall.bat'
$vorbis=Join-Path $publicRoot 'vorbis';$ogg=Join-Path $publicRoot 'ogg'
$include='/I"'+$folder+'" /I"'+(Join-Path $vorbis 'include')+'" /I"'+(Join-Path $vorbis 'lib')+'" /I"'+(Join-Path $ogg 'include')+'"'
$namesC=@('mdct','smallft','block','envelope','window','lsp','lpc','analysis','synthesis','psy','info','floor0','registry','sharedbook','lookup','bitrate','vorbisenc','codebook','floor1','res0','mapping0')
$cSources=@($namesC|ForEach-Object {'"'+(Join-Path $vorbis "lib/$_.c")+'"'})+@('"'+(Join-Path $ogg 'src/framing.c')+'"','"'+(Join-Path $ogg 'src/bitwise.c')+'"')
$cSources+=@('"'+(Join-Path $fixture 'public_floor_lookup_fixture.c')+'"','"'+(Join-Path $fixture 'public_residue_lookup_fixture.c')+'"','"'+(Join-Path $fixture 'public_setup_parse_fixture.c')+'"')
$binary=Join-Path $folder 'codec_parsedfloor_oracle456.exe'
[IO.File]::WriteAllText((Join-Path $folder 'c.rsp'),('/nologo /TC /c /MT /O2 /arch:IA32 /fp:strict '+$include+"`n"+($cSources -join "`n")))
[IO.File]::WriteAllText((Join-Path $folder 'probe.rsp'),('/nologo /std:c++17 /EHsc /c /MT /O2 /arch:IA32 /fp:strict '+$include+' "'+$driver+'"'))
$command='call "{0}" x86 10.0.26100.0 && cd /d "{1}" && cl.exe @c.rsp && cl.exe @probe.rsp && cl.exe /nologo /MT /Fe"{2}" *.obj bcrypt.lib' -f $vcvars,$folder,$binary
$null=Invoke-Owned 'cmd.exe' @($command) (Join-Path $folder 'build') 180000
Pin-Refs $prior.protected 'Protected after build'
$files=@('Tools/Automation/Generate-NativeFloorLook446Headers.py','Tools/Native/CodecOverlapOracle/public_floor_lookup_fixture.c','Tools/Native/CodecOverlapOracle/codec_floor_lookup_oracle.cpp','Tools/Native/CodecOverlapOracle/codec_parsed_floor_look_oracle.cpp','Tools/Native/CodecOverlapOracle/codec_setup_parse_oracle.cpp','Tools/Native/CodecOverlapOracle/public_setup_parse_fixture.c','Tools/Automation/Generate-NativeResidueLook448Headers.py','Tools/Automation/Build-NativeParsedFloorLook456.ps1',$generator,'Tools/Automation/Audit-NativeResidueLook447.py','Tools/Native/CodecOverlapOracle/codec_residue_lookup_oracle.cpp','Tools/Native/CodecOverlapOracle/codec_truncation_oracle.cpp','Tools/Native/CodecOverlapOracle/codec_float_unpack_oracle.cpp','Tools/Native/CodecOverlapOracle/public_residue_lookup_fixture.c','Tools/Native/CodecOverlapOracle/codec_book_power_oracle.cpp','Tools/Native/CodecOverlapOracle/codec_book_setup_oracle.cpp','Tools/Native/CodecOverlapOracle/codec_packet_oracle.cpp','Tools/Native/CodecOverlapOracle/owned_book_buffer440.h','Tools/Automation/Generate-NativeLargeBook440Headers.py','Tools/Automation/Generate-NativeMap1Book439Headers.py','Tools/Automation/Generate-NativeDecodedBook436Headers.py','Tools/Automation/Generate-NativeBookPower438Headers.py')
$sourcePins=$files|ForEach-Object{@{path=$_;sha256=(Get-FileHash -LiteralPath (Join-Path $root $_)).Hash}}
$generated=Get-ChildItem -LiteralPath $folder -Filter '*.h'|ForEach-Object{$p=$_.FullName;@{path=$p.Substring($root.Length+1).Replace([char]92,[char]47);sha256=(Get-FileHash -LiteralPath $p).Hash}}
$response=@('c.rsp','probe.rsp')|ForEach-Object{$p=Join-Path $folder $_;@{path=$p.Substring($root.Length+1).Replace([char]92,[char]47);sha256=(Get-FileHash -LiteralPath $p).Hash}}
$auditPins=@(@{path='Tools/Artifacts/CombatC3Animated/NativeResidueLook447Audit/audit.json';sha256=(Get-FileHash -LiteralPath $auditPath).Hash})+@($audit.evidence)
$acceptancePins=@('NativeFloorLook446Acceptance.json','NativeResidueLook448Acceptance.json','NativeSetupParse452Acceptance.json','NativeCodec381Acceptance.json','NativeTruncation425Acceptance.json','NativeFloatUnpack434Acceptance.json','NativeBookPower438Acceptance.json','NativeLargeBook440Acceptance.json','NativePacket404Acceptance.json')|ForEach-Object{$p=Join-Path $combat $_;@{path='Tools/Artifacts/CombatC3Animated/'+$_;sha256=(Get-FileHash -LiteralPath $p).Hash}}
$identity=[ordered]@{status='BUILD_ONLY_NO_ORIGINAL_EXECUTION';compilerProfile='MSVC x86 WindowsSDK10.0.26100.0 /MT /O2 /arch:IA32 /fp:strict bcrypt.lib';binary=@{path=$binary.Substring($root.Length+1).Replace([char]92,[char]47);sha256=(Get-FileHash -LiteralPath $binary).Hash;writtenUtc=(Get-Item -LiteralPath $binary).LastWriteTimeUtc.ToString('o')};publicSources=$publicIdentity.files;sourcePins=$sourcePins;generatedIncludes=$generated;responseFiles=$response;audits=$auditPins;acceptances=$acceptancePins;protected=$prior.protected;scope='Build only; actual native parsed residue graph into native lookup/math/ilog/both ownership retirements with owned fixtures; no original process/live registry/parsed setup/shared DSP/audio/Unity/production/C3.'}
$identity|ConvertTo-Json -Depth 8|Set-Content -LiteralPath (Join-Path $output 'identity.json')
'PASS: power x86 oracle built only; original instructions not executed.'
