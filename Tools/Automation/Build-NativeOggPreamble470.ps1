param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$root=(Get-Location).Path;$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory));$allowed=[IO.Path]::GetFullPath((Join-Path $root 'Tools/Artifacts'))+[IO.Path]::DirectorySeparatorChar
if(-not$output.StartsWith($allowed,[StringComparison]::OrdinalIgnoreCase)-or(Test-Path -LiteralPath $output)){throw 'Fresh owned artifact directory required'}
New-Item -ItemType Directory -Path $output|Out-Null
function Pin($refs){foreach($q in $refs){if((Get-FileHash -LiteralPath (Join-Path $root $q.path)).Hash -ne $q.sha256){throw "Changed dependency $($q.path)"}}}
$combat=Join-Path $root 'Tools/Artifacts/CombatC3Animated';$public=Join-Path $combat 'NativeCodec381Sources';$sourceIdentity=Get-Content -LiteralPath (Join-Path $public 'identity.json') -Raw|ConvertFrom-Json;Pin $sourceIdentity.files
$prior=Get-Content -LiteralPath (Join-Path $combat 'NativeCodec381Acceptance.json') -Raw|ConvertFrom-Json;Pin $prior.protected
$auditPath=Join-Path $combat 'NativeOgg469FamilyAudit/audit.json';$audit=Get-Content -LiteralPath $auditPath -Raw|ConvertFrom-Json
if($audit.status -ne 'PASS_STATIC_NATIVE_OGG_FAMILY_AUDIT'-or$audit.instructionCount -ne 861){throw 'Native Ogg complete audit required'};Pin $audit.evidence
$folder=Join-Path $output 'x86'
& python Tools/Automation/Prepare-NativeOggPreamble470.py --output-directory (Join-Path $ArtifactDirectory 'x86');if($LASTEXITCODE -ne 0){throw 'Numeric metadata generation failed'}
$vswhere=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe';$vs=& $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
if(-not$vs){throw 'Visual C++ unavailable'};$vcvars=Join-Path $vs 'VC/Auxiliary/Build/vcvarsall.bat'
$include='/I"'+$folder+'" /I"'+(Join-Path $public 'ogg/include')+'"'
$driver=Join-Path $root 'Tools/Native/CodecOverlapOracle/codec_ogg_preamble_oracle470.cpp';$binary=Join-Path $folder 'codec_ogg_preamble470.exe'
[IO.File]::WriteAllText((Join-Path $folder 'c.rsp'),'/nologo /TC /c /MT /O2 /arch:IA32 /fp:strict '+$include+' "'+(Join-Path $public 'ogg/src/framing.c')+'" "'+(Join-Path $public 'ogg/src/bitwise.c')+'"')
[IO.File]::WriteAllText((Join-Path $folder 'probe.rsp'),'/nologo /std:c++17 /EHsc /c /MT /O2 /arch:IA32 /fp:strict '+$include+' "'+$driver+'"')
$command='call "{0}" x86 10.0.26100.0 && cd /d "{1}" && cl.exe @c.rsp && cl.exe @probe.rsp && cl.exe /nologo /MT /Fe"{2}" *.obj bcrypt.lib' -f $vcvars,$folder,$binary
$info=[Diagnostics.ProcessStartInfo]::new('cmd.exe');$info.UseShellExecute=$false;$info.CreateNoWindow=$true;$info.WorkingDirectory=$root;$info.Arguments='/d /s /c "'+$command+'"';$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
$process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync();if(-not$process.WaitForExit(180000)){$process.Kill($true);throw 'Owned Ogg build timeout'}
[IO.File]::WriteAllText((Join-Path $folder 'build.stdout.log'),$stdout.Result);[IO.File]::WriteAllText((Join-Path $folder 'build.stderr.log'),$stderr.Result);if($process.ExitCode -ne 0){throw 'Owned Ogg build failed; logs retained'}
function Ref([string]$path){$p=Join-Path $root $path;return @{path=$path.Replace([char]92,[char]47);sha256=(Get-FileHash -LiteralPath $p).Hash}}
$sources=@('Tools/Automation/Build-NativeOggPreamble470.ps1','Tools/Automation/Generate-NativeOgg469Headers.py','Tools/Automation/Audit-NativeOgg469.py','Tools/Automation/Prepare-NativeOggPreamble470.py','Tools/Automation/Prepare-NativeOggPreamble470Runner.py','Tools/Automation/Audit-NativeOggOwner470.py','Tools/Native/CodecOverlapOracle/codec_ogg_family_oracle469.cpp','Tools/Native/CodecOverlapOracle/codec_ogg_preamble_oracle470.cpp')|ForEach-Object{Ref $_}
$generated=@(@('ogg_audit469.h','ogg469_helpers.h','owner_audit470.h','audit.json','audit_preamble470.py')|ForEach-Object{Ref (Join-Path $ArtifactDirectory ('x86/'+$_))});$response=@('c.rsp','probe.rsp')|ForEach-Object{Ref (Join-Path $ArtifactDirectory ('x86/'+$_))}
Pin $prior.protected
[ordered]@{status='BUILD_ONLY_NO_ORIGINAL_EXECUTION';compilerProfile='MSVC x86 WindowsSDK10.0.26100.0 /MT /O2 /arch:IA32 /fp:strict bcrypt.lib';binary=@{path=$binary.Substring($root.Length+1).Replace([char]92,[char]47);sha256=(Get-FileHash -LiteralPath $binary).Hash;writtenUtc=(Get-Item -LiteralPath $binary).LastWriteTimeUtc.ToString('o')};publicSources=$sourceIdentity.files;sourcePins=$sources;generatedIncludes=$generated;responseFiles=$response;audits=@(Ref 'Tools/Artifacts/CombatC3Animated/NativeOgg469FamilyAudit/audit.json')+@($audit.evidence)+@((Get-Content -LiteralPath (Join-Path $folder 'audit.json') -Raw|ConvertFrom-Json).evidence);acceptances=@(Ref 'Tools/Artifacts/CombatC3Animated/NativeCodec381Acceptance.json');protected=$prior.protected}|ConvertTo-Json -Depth 10|Set-Content -LiteralPath (Join-Path $output 'identity.json')
'PASS native Ogg family oracle built only; no original execution'
