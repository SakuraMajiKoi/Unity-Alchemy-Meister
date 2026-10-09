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
function Verify-Manifest([string]$name,[string]$status){
    $path=Join-Path $combat $name;$manifest=Get-Content -LiteralPath $path -Raw|ConvertFrom-Json
    if($manifest.status -ne $status){throw "Acceptance status mismatch: $name"}
    foreach($section in @('sources','static','reports','regressions','dependencies')){
        if($manifest.$section){Pin-Refs $manifest.$section "$name $section"}
    }
    return $manifest
}
function Invoke-Owned([string]$File,[string[]]$Arguments,[string]$Stem,[int]$Timeout){
    $info=[Diagnostics.ProcessStartInfo]::new($File);$info.UseShellExecute=$false;$info.CreateNoWindow=$true;$info.WorkingDirectory=$root
    $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
    if($File -eq 'cmd.exe'){$info.Arguments='/d /s /c "'+$Arguments[0]+'"'}else{foreach($arg in $Arguments){$info.ArgumentList.Add($arg)}}
    $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
    if(-not $process.WaitForExit($Timeout)){$process.Kill($true);throw 'Owned PCM owner build timed out'}
    [IO.File]::WriteAllText($Stem+'.stdout.log',$stdout.Result);[IO.File]::WriteAllText($Stem+'.stderr.log',$stderr.Result)
    if($process.ExitCode -ne 0){throw "Owned PCM owner build failed: $Stem"};return $stdout.Result
}

$priorPath=Join-Path $combat 'NativeCodec381Acceptance.json';$prior=Get-Content -LiteralPath $priorPath -Raw|ConvertFrom-Json
foreach($ref in $prior.protected){Pin-Refs @($ref) 'Protected identity before build'}
$trunc=Verify-Manifest 'NativeTruncation425Acceptance.json' 'PASS_SCOPED_NATIVE_TRUNCATION_ORACLE'
$stream=Verify-Manifest 'NativeStream423Acceptance.json' 'PASS_SCOPED_WHOLE_FLOAT_PCM_ORACLE'
$strided=Verify-Manifest 'NativeStrided411Acceptance.json' 'PASS_SCOPED_STRIDED_STACK_ORACLE'

# 425 intentionally reuses only the two immutable numeric dependencies from
# the historical PCM370 acceptance; do not pin its evolved runtime sources.
$pcm370Path=Join-Path $combat 'NativePcm370Acceptance.json';$pcm370=Get-Content -LiteralPath $pcm370Path -Raw|ConvertFrom-Json
if($pcm370.status -ne 'PASS_SCOPED_PCM_NUMERIC_PROFILES'){throw 'Pinned PCM numeric dependency unavailable'}
$pcmProbe=@($pcm370.sources|Where-Object{$_.path.Replace([char]92,[char]47) -eq 'Tools/Native/SoundQuantizationProbe/sound_quantization_probe.cpp'})
$pcmFactor=@($pcm370.static|Where-Object{$_.path.Replace([char]92,[char]47) -eq 'Tools/Artifacts/CombatC3Animated/NativeSound370CodecNumeric/factor.json'})
if($pcmProbe.Count -ne 1-or$pcmFactor.Count -ne 1){throw 'Expected selected historical PCM numeric pins absent'}
Pin-Refs $pcmProbe 'Selected immutable PCM numeric probe'
Pin-Refs $pcmFactor 'Selected immutable PCM factor snapshot'

$ownerAuditPath=Join-Path $combat 'NativePcmOwner426Audit/audit.json';$owner=Get-Content -LiteralPath $ownerAuditPath -Raw|ConvertFrom-Json
if($owner.status -ne 'PASS_STATIC_NATIVE_PCM_OWNER_AUDIT'-or$owner.originalSha256 -ne '977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4'-or$owner.instructionCount -ne 209-or$owner.spans.Count -ne 1-or$owner.directCalls.Count -ne 17-or$owner.indirectCalls.Count -ne 4-or$owner.globalReads.Count -ne 2-or$owner.constants.Count -ne 2){throw 'Native PCM owner audit incomplete or unexpected'}
Pin-Refs $owner.evidence 'PCM owner426 audit evidence'
$pcmAuditPath=Join-Path $combat 'NativePcm422CompleteAudit/audit.json';$pcm=Get-Content -LiteralPath $pcmAuditPath -Raw|ConvertFrom-Json
if($pcm.status -ne 'PASS_STATIC_NATIVE_PCM_ACCESS_AUDIT'-or$pcm.originalSha256 -ne $owner.originalSha256-or$pcm.instructionCount -ne 56-or$pcm.spans.Count -ne 2-or$pcm.directCalls.Count -ne 0-or$pcm.indirectCalls.Count -ne 0){throw 'Native PCM422 access audit incomplete or unexpected'}
Pin-Refs $pcm.evidence 'PCM422 audit evidence'
$stackAuditPath=Join-Path $combat 'NativeStrided410CompleteAudit/audit.json';$stack=Get-Content -LiteralPath $stackAuditPath -Raw|ConvertFrom-Json
if($stack.status -ne 'PASS_STATIC_STRIDED_STACK_AUDIT'-or$stack.originalSha256 -ne $owner.originalSha256-or$stack.instructionCount -ne 267-or$stack.spans.Count -ne 5-or$stack.cookie.length -ne 4){throw 'Strided410 audit incomplete or unexpected'}
$cookieStart=0x00556EAE;$cookieCode=@($stack.spans|Where-Object start -eq $cookieStart)
$cookieReads=@($stack.reads|Where-Object instruction -eq $cookieStart)
$cookieBranches=@($stack.externalBranches|Where-Object{$_.instruction -ge $cookieStart-and$_.instruction -lt ($cookieStart+15)})
if($cookieCode.Count -ne 1-or$cookieCode[0].length -ne 15-or$cookieReads.Count -ne 1-or$cookieBranches.Count -ne 1-or-not $cookieBranches[0].trapOnly){throw 'Cookie-check subset is incomplete or unexpected'}
Pin-Refs $stack.evidence 'Strided410 audit evidence'

$fixture=Join-Path $root 'Tools/Native/CodecOverlapOracle'
$source=Join-Path $fixture 'codec_pcm_owner_oracle.cpp'
if(-not(Test-Path -LiteralPath $source)){throw 'Required PCM owner oracle source missing'}
$relativeOutput=Join-Path $ArtifactDirectory 'x86';$folder=Join-Path $output 'x86';New-Item -ItemType Directory -Path $folder|Out-Null
$generator='Tools/Automation/Generate-NativePcmOwner427Headers.py'
& python $generator --output-directory $relativeOutput;if($LASTEXITCODE -ne 0){throw 'PCM owner metadata/helper generation failed'}
$generated=@('trunc_audit425.h','trunc425_helpers.h','owner_audit427.h')
foreach($name in $generated){if(-not(Test-Path -LiteralPath (Join-Path $folder $name))){throw "Missing generated include: $name"}}

$vswhere=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
$vs=& $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
if(-not $vs){throw 'Visual C++ unavailable'};$vcvars=Join-Path $vs 'VC/Auxiliary/Build/vcvarsall.bat'
$binary=Join-Path $folder 'codec_pcm_owner_oracle427.exe'
[IO.File]::WriteAllText((Join-Path $folder 'probe.rsp'),('/nologo /std:c++17 /EHsc /c /MT /O2 /arch:IA32 /fp:strict /I"'+$folder+'" "'+$source+'"'))
$command='call "{0}" x86 10.0.26100.0 && cd /d "{1}" && cl.exe @probe.rsp && cl.exe /nologo /MT /Fe"{2}" codec_pcm_owner_oracle.obj bcrypt.lib' -f $vcvars,$folder,$binary
$null=Invoke-Owned 'cmd.exe' @($command) (Join-Path $folder 'build') 180000

foreach($ref in $prior.protected){Pin-Refs @($ref) 'Protected identity during build'}
$sourceFiles=@(
    'Tools/Automation/Generate-NativePcmOwner427Headers.py','Tools/Automation/Build-NativePcmOwner427.ps1',
    'Tools/Automation/Generate-NativeTruncation425Header.py','Tools/Automation/Build-NativeTruncation425.ps1',
    'Tools/Native/CodecOverlapOracle/codec_pcm_owner_oracle.cpp',
    'Tools/Native/CodecOverlapOracle/codec_truncation_oracle.cpp',
    'Tools/Native/SoundQuantizationProbe/sound_quantization_probe.cpp',
    'Tools/Artifacts/CombatC3Animated/NativeSound370CodecNumeric/factor.json'
)
foreach($manifest in @($trunc,$stream,$strided)){
    foreach($section in @('sources','static','reports','regressions')){
        foreach($ref in $manifest.$section){$sourceFiles+=$ref.path.Replace([char]92,[char]47)}
    }
}
$sourceFiles=@($sourceFiles|Sort-Object -Unique|ForEach-Object{@{path=$_;sha256=(Get-FileHash -LiteralPath (Join-Path $root $_)).Hash}})
$generatedPins=$generated|ForEach-Object{$path=Join-Path $folder $_;@{path=$path.Substring($root.Length+1).Replace([char]92,[char]47);sha256=(Get-FileHash -LiteralPath $path).Hash}}
$responsePath=Join-Path $folder 'probe.rsp';$responsePins=@(@{path=$responsePath.Substring($root.Length+1).Replace([char]92,[char]47);sha256=(Get-FileHash -LiteralPath $responsePath).Hash})
$auditPins=@(
    @{path='Tools/Artifacts/CombatC3Animated/NativePcmOwner426Audit/audit.json';sha256=(Get-FileHash -LiteralPath $ownerAuditPath).Hash},
    @{path='Tools/Artifacts/CombatC3Animated/NativePcm422CompleteAudit/audit.json';sha256=(Get-FileHash -LiteralPath $pcmAuditPath).Hash},
    @{path='Tools/Artifacts/CombatC3Animated/NativeStrided410CompleteAudit/audit.json';sha256=(Get-FileHash -LiteralPath $stackAuditPath).Hash}
)
$auditPins+=@($owner.evidence|ForEach-Object{@{path=$_.path;sha256=$_.sha256}})
$auditPins+=@($pcm.evidence|ForEach-Object{@{path=$_.path;sha256=$_.sha256}})
$auditPins+=@($stack.evidence|ForEach-Object{@{path=$_.path;sha256=$_.sha256}})
$acceptancePins=@(
    @{path='Tools/Artifacts/CombatC3Animated/NativeTruncation425Acceptance.json';sha256=(Get-FileHash -LiteralPath (Join-Path $combat 'NativeTruncation425Acceptance.json')).Hash},
    @{path='Tools/Artifacts/CombatC3Animated/NativeStream423Acceptance.json';sha256=(Get-FileHash -LiteralPath (Join-Path $combat 'NativeStream423Acceptance.json')).Hash},
    @{path='Tools/Artifacts/CombatC3Animated/NativeStrided411Acceptance.json';sha256=(Get-FileHash -LiteralPath (Join-Path $combat 'NativeStrided411Acceptance.json')).Hash},
    @{path='Tools/Artifacts/CombatC3Animated/NativePcm370Acceptance.json';sha256=(Get-FileHash -LiteralPath $pcm370Path).Hash},
    @{path='Tools/Artifacts/CombatC3Animated/NativeCodec381Acceptance.json';sha256=(Get-FileHash -LiteralPath $priorPath).Hash}
)
$acceptancePins+=@($trunc.dependencies|ForEach-Object{@{path=$_.path.Replace([char]92,[char]47);sha256=$_.sha256}})
$acceptancePins+=@($stream.dependencies|ForEach-Object{@{path=$_.path.Replace([char]92,[char]47);sha256=$_.sha256}})
$acceptancePins+=@($strided.dependencies|ForEach-Object{@{path=$_.path.Replace([char]92,[char]47);sha256=$_.sha256}})
$binaryInfo=@{path=$binary.Substring($root.Length+1).Replace([char]92,[char]47);sha256=(Get-FileHash -LiteralPath $binary).Hash;writtenUtc=(Get-Item -LiteralPath $binary).LastWriteTimeUtc.ToString('o')}
$identity=[ordered]@{
    status='BUILD_ONLY_NO_ORIGINAL_EXECUTION'
    compilerProfile='MSVC x86, Windows SDK 10.0.26100.0, /MT /O2 /arch:IA32 /fp:strict; bcrypt.lib'
    binary=$binaryInfo
    protected=$prior.protected
    sourcePins=$sourceFiles
    generatedIncludes=$generatedPins
    responseFiles=$responsePins
    audits=$auditPins
    acceptances=$acceptancePins
    ownerAudit=@{instructionCount=$owner.instructionCount;spans=$owner.spans.Count;directCalls=$owner.directCalls.Count;imports=$owner.indirectCalls.Count;globalReads=$owner.globalReads.Count;constants=$owner.constants.Count}
    pcmAudit=@{instructionCount=$pcm.instructionCount;spans=$pcm.spans.Count;directCalls=$pcm.directCalls.Count;indirectCalls=$pcm.indirectCalls.Count}
    cookieSubset=@{start=$cookieCode[0].start;rawOffset=$cookieCode[0].rawOffset;length=$cookieCode[0].length;branchCount=$cookieBranches.Count;readOffset=$cookieReads[0].displacementOffset}
    scope='Build only. Prepared PCM owner driver combines pinned owner and PCM leaves with frozen truncation helpers. No native process or helper instructions were executed.'
}
$identity|ConvertTo-Json -Depth 8|Set-Content -LiteralPath (Join-Path $output 'identity.json')
'PASS: scoped PCM owner x86 oracle built only; original instructions were not executed.'
