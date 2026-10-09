param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
$artifactRoot=[IO.Path]::GetFullPath((Join-Path $root 'Tools/Artifacts'))+[IO.Path]::DirectorySeparatorChar
if(-not $output.StartsWith($artifactRoot,[StringComparison]::OrdinalIgnoreCase)-or(Test-Path -LiteralPath $output)){throw 'Fresh Tools/Artifacts evidence required'}
New-Item -ItemType Directory -Path $output|Out-Null
$combat=Join-Path $root 'Tools/Artifacts/CombatC3Animated'

function Pin-Refs($refs,[string]$label){
    foreach($ref in $refs){$path=Join-Path $root $ref.path;if(-not(Test-Path -LiteralPath $path)-or(Get-FileHash -LiteralPath $path).Hash -ne $ref.sha256){throw "$label changed or missing: $($ref.path)"}}
}
function Invoke-Owned([string]$File,[string[]]$Arguments,[string]$Stem,[int]$Timeout){
    $info=[Diagnostics.ProcessStartInfo]::new($File);$info.UseShellExecute=$false;$info.CreateNoWindow=$true;$info.WorkingDirectory=$root
    $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
    if($File -eq 'cmd.exe'){$info.Arguments='/d /s /c "'+$Arguments[0]+'"'}else{foreach($arg in $Arguments){$info.ArgumentList.Add($arg)}}
    $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
    if(-not $process.WaitForExit($Timeout)){$process.Kill($true);throw 'Owned truncation build timed out'}
    [IO.File]::WriteAllText($Stem+'.stdout.log',$stdout.Result);[IO.File]::WriteAllText($Stem+'.stderr.log',$stderr.Result)
    if($process.ExitCode -ne 0){throw "Owned truncation build failed: $Stem"};return $stdout.Result
}

$priorPath=Join-Path $combat 'NativeCodec381Acceptance.json';$prior=Get-Content -LiteralPath $priorPath -Raw|ConvertFrom-Json
foreach($ref in $prior.protected){Pin-Refs @($ref) 'Protected identity before build'}
$streamPath=Join-Path $combat 'NativeStream423Acceptance.json';$stream=Get-Content -LiteralPath $streamPath -Raw|ConvertFrom-Json
if($stream.status -ne 'PASS_SCOPED_WHOLE_FLOAT_PCM_ORACLE'){throw 'Whole-stream 423 acceptance unavailable'}
Pin-Refs $stream.sources 'Native stream 423 sources'
foreach($section in @('static','reports','regressions')){if($stream.$section){Pin-Refs $stream.$section "Native stream 423 $section"}}
$pcm370Path=Join-Path $combat 'NativePcm370Acceptance.json';$pcm370=Get-Content -LiteralPath $pcm370Path -Raw|ConvertFrom-Json
if($pcm370.status -ne 'PASS_SCOPED_PCM_NUMERIC_PROFILES'){throw 'PCM numeric 370 acceptance unavailable'}
$pcm370Numeric=@($pcm370.sources|Where-Object { $_.path.Replace([char]92,[char]47) -eq 'Tools/Native/SoundQuantizationProbe/sound_quantization_probe.cpp' })
$pcm370Factor=@($pcm370.static|Where-Object { $_.path.Replace([char]92,[char]47) -eq 'Tools/Artifacts/CombatC3Animated/NativeSound370CodecNumeric/factor.json' })
if($pcm370Numeric.Count -ne 1-or$pcm370Factor.Count -ne 1){throw 'Scoped historical370 numeric pins unavailable'}
Pin-Refs $pcm370Numeric 'Historical370 numeric source only'
Pin-Refs $pcm370Factor 'Historical370 numeric factor only'

$truncAuditPath=Join-Path $combat 'NativeTruncation424Audit/audit.json';$trunc=Get-Content -LiteralPath $truncAuditPath -Raw|ConvertFrom-Json
if($trunc.status -ne 'PASS_STATIC_NATIVE_TRUNCATION_AUDIT'-or$trunc.originalSha256 -ne '977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4'-or$trunc.instructionCount -ne 47-or$trunc.spans.Count -ne 2-or$trunc.globalReads.Count -ne 1-or$trunc.mnemonicCounts.CALL){throw 'Native truncation static audit incomplete or unexpected'}
Pin-Refs $trunc.evidence 'Native truncation audit evidence'
$initAuditPath=Join-Path $combat 'NativeInteger424InitializerAudit/audit.json';$init=Get-Content -LiteralPath $initAuditPath -Raw|ConvertFrom-Json
if($init.status -ne 'PASS_STATIC_CRT_SSE_INITIALIZATION'-or$init.originalSha256 -ne $trunc.originalSha256-or$init.initializer.start -ne 5622898-or$init.initializer.rawOffset -ne 1425522-or$init.initializer.length -ne 16-or$init.initializer.instructions -ne 5-or$init.importIdentity.iatAddress -ne 5718372-or$init.initializer.storedRawBoolAddress -ne 6088776){throw 'CRT initializer static audit incomplete or unexpected'}
Pin-Refs $init.evidence 'CRT initializer audit evidence'

$factorPath=Join-Path $combat 'NativeSound370CodecNumeric/factor.json';if(-not(Test-Path -LiteralPath $factorPath)){throw 'Native PCM factor evidence unavailable'}
$factor=Get-Content -LiteralPath $factorPath -Raw|ConvertFrom-Json
if($factor.originalSha256 -ne $trunc.originalSha256-or$factor.scale -ne 32767.0){throw 'Native PCM factor identity mismatch'}
$factorHash=(Get-FileHash -LiteralPath $factorPath).Hash
$factorProbe='Tools/Native/SoundQuantizationProbe/sound_quantization_probe.cpp'
if(-not(Test-Path -LiteralPath (Join-Path $root $factorProbe))){throw 'Native PCM quantization probe source unavailable'}

$fixture=Join-Path $root 'Tools/Native/CodecOverlapOracle';$source=Join-Path $fixture 'codec_truncation_oracle.cpp'
if(-not(Test-Path -LiteralPath $source)){throw 'Required truncation oracle source missing'}
$folder=Join-Path $output 'x86';New-Item -ItemType Directory -Path $folder|Out-Null
$relativeOutput=Join-Path $ArtifactDirectory 'x86'
$generator='Tools/Automation/Generate-NativeTruncation425Header.py'
& python $generator --output-directory $relativeOutput;if($LASTEXITCODE -ne 0){throw 'Truncation metadata generation failed'}
$header=Join-Path $folder 'trunc_audit425.h';if(-not(Test-Path -LiteralPath $header)){throw 'Truncation metadata header missing'}

$vswhere=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
$vs=& $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
if(-not $vs){throw 'Visual C++ unavailable'};$vcvars=Join-Path $vs 'VC/Auxiliary/Build/vcvarsall.bat'
$binary=Join-Path $folder 'codec_truncation_oracle425.exe'
[IO.File]::WriteAllText((Join-Path $folder 'probe.rsp'),('/nologo /std:c++17 /EHsc /c /MT /O2 /arch:IA32 /fp:strict /I"'+$folder+'" "'+$source+'"'))
$command='call "{0}" x86 10.0.26100.0 && cd /d "{1}" && cl.exe @probe.rsp && cl.exe /nologo /MT /Fe"{2}" codec_truncation_oracle.obj bcrypt.lib' -f $vcvars,$folder,$binary
$null=Invoke-Owned 'cmd.exe' @($command) (Join-Path $folder 'build') 180000

foreach($ref in $prior.protected){Pin-Refs @($ref) 'Protected identity during build'}
$generatorPath=Join-Path $root $generator;$buildPath=Join-Path $root 'Tools/Automation/Build-NativeTruncation425.ps1'
$sourcePins=@($generator,'Tools/Automation/Build-NativeTruncation425.ps1','Tools/Native/CodecOverlapOracle/codec_truncation_oracle.cpp',$factorProbe)
foreach($ref in $stream.sources+$pcm370Numeric){$sourcePins+=$ref.path.Replace([char]92,[char]47)}
$sourcePins=@($sourcePins|Sort-Object -Unique|ForEach-Object{@{path=$_;sha256=(Get-FileHash -LiteralPath (Join-Path $root $_)).Hash}})
$generatedPins=@(@{path=($header.Substring($root.Length+1).Replace([char]92,[char]47));sha256=(Get-FileHash -LiteralPath $header).Hash})
$responsePath=Join-Path $folder 'probe.rsp'
$responsePins=@(@{path=$responsePath.Substring($root.Length+1).Replace([char]92,[char]47);sha256=(Get-FileHash -LiteralPath $responsePath).Hash})
$auditPins=@(
    @{path='Tools/Artifacts/CombatC3Animated/NativeTruncation424Audit/audit.json';sha256=(Get-FileHash -LiteralPath $truncAuditPath).Hash},
    @{path='Tools/Artifacts/CombatC3Animated/NativeInteger424InitializerAudit/audit.json';sha256=(Get-FileHash -LiteralPath $initAuditPath).Hash},
    @{path='Tools/Artifacts/CombatC3Animated/NativeSound370CodecNumeric/factor.json';sha256=$factorHash}
)
$auditPins+=@($trunc.evidence|ForEach-Object{@{path=$_.path;sha256=$_.sha256}})
$auditPins+=@($init.evidence|ForEach-Object{@{path=$_.path;sha256=$_.sha256}})
$acceptancePins=@(
    @{path='Tools/Artifacts/CombatC3Animated/NativeStream423Acceptance.json';sha256=(Get-FileHash -LiteralPath $streamPath).Hash},
    @{path='Tools/Artifacts/CombatC3Animated/NativePcm370Acceptance.json';sha256=(Get-FileHash -LiteralPath $pcm370Path).Hash},
    @{path='Tools/Artifacts/CombatC3Animated/NativeCodec381Acceptance.json';sha256=(Get-FileHash -LiteralPath $priorPath).Hash}
)
$binaryInfo=@{path=$binary.Substring($root.Length+1).Replace([char]92,[char]47);sha256=(Get-FileHash -LiteralPath $binary).Hash;writtenUtc=(Get-Item -LiteralPath $binary).LastWriteTimeUtc.ToString('o')}
$identity=[ordered]@{
    status='BUILD_ONLY_NO_ORIGINAL_EXECUTION'
    compilerProfile='MSVC x86, Windows SDK 10.0.26100.0, /MT /O2 /arch:IA32 /fp:strict; bcrypt.lib'
    binary=$binaryInfo
    protected=$prior.protected
    sourcePins=$sourcePins
    generatedIncludes=$generatedPins
    responseFiles=$responsePins
    audits=$auditPins
    acceptances=$acceptancePins
    truncationAudit=@{instructionCount=$trunc.instructionCount;spans=$trunc.spans.Count;globalReads=$trunc.globalReads.Count;callInstructions=0}
    initializerAudit=@{start=$init.initializer.start;rawOffset=$init.initializer.rawOffset;length=$init.initializer.length;instructions=$init.initializer.instructions;iatAddress=$init.importIdentity.iatAddress;flagAddress=$init.initializer.storedRawBoolAddress}
    scope='Build only. The owned probe may compare the audited truncation helper with numeric profiles; no original code or initializer was executed.'
}
$identity|ConvertTo-Json -Depth 8|Set-Content -LiteralPath (Join-Path $output 'identity.json')
'PASS: scoped truncation x86 oracle built only; original instructions were not executed.'
