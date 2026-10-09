param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $output.StartsWith((Join-Path $root 'Tools/Artifacts')+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)-or(Test-Path -LiteralPath $output)){throw 'Fresh Tools/Artifacts evidence required'}
New-Item -ItemType Directory -Path $output|Out-Null
$prior=Get-Content -LiteralPath 'Tools/Artifacts/CombatC3Animated/NativeCodec381Acceptance.json' -Raw|ConvertFrom-Json
foreach($ref in $prior.protected){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw 'Protected identity changed'}}
function Invoke-Owned([string]$File,[string[]]$Arguments,[string]$Stem,[int]$Timeout){
 $info=[Diagnostics.ProcessStartInfo]::new($File);$info.UseShellExecute=$false;$info.CreateNoWindow=$true
 $info.WorkingDirectory=$root;$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
 if($File -eq 'cmd.exe'){$info.Arguments='/d /s /c "'+$Arguments[0]+'"'}
 else{foreach($arg in $Arguments){$info.ArgumentList.Add($arg)}}
 $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
 if(-not $process.WaitForExit($Timeout)){$process.Kill($true);throw 'Owned ABI process timeout'}
 [IO.File]::WriteAllText($Stem+'.stdout.log',$stdout.Result);[IO.File]::WriteAllText($Stem+'.stderr.log',$stderr.Result)
 if($process.ExitCode -ne 0){throw "Owned ABI process failed: $Stem"}
 return $stdout.Result
}
$vswhere=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
$vs=& $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
if(-not $vs){throw 'Visual C++ unavailable'}
$vcvars=Join-Path $vs 'VC/Auxiliary/Build/vcvarsall.bat'
$source=Join-Path $root 'Tools/Native/CodecOverlapOracle/codec_arena_oracle.cpp'
$staging=Join-Path $root 'Tools/Artifacts/CombatC3Animated/NativeCodec381Sources'
$identity=Get-Content -LiteralPath (Join-Path $staging 'identity.json') -Raw|ConvertFrom-Json
foreach($ref in $identity.files){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw 'Public candidate source changed'}}
$folder=Join-Path $output 'x86';New-Item -ItemType Directory -Path $folder|Out-Null
$binary=Join-Path $folder 'codec_arena_oracle413.exe'
& python Tools/Automation/Generate-NativeTrig393Header.py --output (Join-Path $ArtifactDirectory 'x86/trig_audit393.h')
if($LASTEXITCODE -ne 0){throw 'Numeric metadata generation failed'}
& python Tools/Automation/Generate-NativePacket404Headers.py --output-directory (Join-Path $ArtifactDirectory 'x86')
if($LASTEXITCODE -ne 0){throw 'Owned constructor metadata generation failed'}
& python Tools/Automation/Generate-NativeBook407Headers.py --output-directory (Join-Path $ArtifactDirectory 'x86')
if($LASTEXITCODE -ne 0){throw 'Owned Huffman metadata generation failed'}
& python Tools/Automation/Generate-NativeArena413Headers.py --output-directory (Join-Path $ArtifactDirectory 'x86')
if($LASTEXITCODE -ne 0){throw 'Owned vector metadata generation failed'}
$vorbis=Join-Path $staging 'vorbis';$ogg=Join-Path $staging 'ogg'
$include='/I"'+(Join-Path $root 'Tools/Native/CodecOverlapOracle')+'" /I"'+$folder+'" /I"'+(Join-Path $vorbis 'include')+'" /I"'+(Join-Path $vorbis 'lib')+'" /I"'+(Join-Path $ogg 'include')+'"'
$names=@('mdct','smallft','envelope','window','lsp','lpc','analysis','synthesis','psy','info','floor1','floor0','res0','mapping0','registry','sharedbook','lookup','bitrate','vorbisenc')
$cSources=@($names|ForEach-Object {'"'+(Join-Path $vorbis "lib/$_.c")+'"'})+@('"'+(Join-Path $ogg 'src/framing.c')+'"','"'+(Join-Path $ogg 'src/bitwise.c')+'"')
$cSources+=@('"'+(Join-Path $root 'Tools/Native/CodecOverlapOracle/public_book_fixture.c')+'"')
$cSources+=@('"'+(Join-Path $root 'Tools/Native/CodecOverlapOracle/public_arena_fixture.c')+'"')
[IO.File]::WriteAllText((Join-Path $folder 'c.rsp'),('/nologo /TC /c /MT /O2 /arch:IA32 /fp:strict '+$include+"`n"+($cSources -join "`n")))
[IO.File]::WriteAllText((Join-Path $folder 'probe.rsp'),('/nologo /std:c++17 /EHsc /c /MT /O2 /arch:IA32 /fp:strict '+$include+' "'+$source+'"'))
$command='call "{0}" x86 10.0.26100.0 && cd /d "{1}" && cl.exe @c.rsp && cl.exe @probe.rsp && cl.exe /nologo /MT /Fe"{2}" *.obj bcrypt.lib' -f $vcvars,$folder,$binary
$null=Invoke-Owned 'cmd.exe' @($command) (Join-Path $folder 'build') 180000
foreach($name in @('packet404_helpers.h','packet_audit404.h','book407_packet_helpers.h','book_audit407.h','arena_audit413.h')){if(-not(Test-Path -LiteralPath (Join-Path $folder $name))){throw 'Missing generated owned metadata'}}
$hash=(Get-FileHash -LiteralPath $binary).Hash;$written=(Get-Item -LiteralPath $binary).LastWriteTimeUtc.ToString('o')
$audit=Get-Content -LiteralPath 'Tools/Artifacts/CombatC3Animated/NativeArena412ReviewedAudit/audit.json' -Raw|ConvertFrom-Json
if($audit.status -ne 'PASS_STATIC_BLOCK_ARENA_AUDIT' -or $audit.instructionCount -ne 84){throw 'Incomplete raw original leaf audit'}
$extraIncludes=@('Tools/Native/CodecOverlapOracle/codec_packet_oracle.cpp','Tools/Automation/Generate-NativeBook407Headers.py','Tools/Automation/Generate-NativeArena413Headers.py','Tools/Native/CodecOverlapOracle/public_arena_fixture.c','Tools/Native/CodecOverlapOracle/codec_book_oracle.cpp','Tools/Native/CodecOverlapOracle/public_book_fixture.c','Tools/Native/CodecOverlapOracle/codec_trig_oracle.cpp','Tools/Automation/Generate-NativePacket404Headers.py','Tools/Automation/Generate-NativeTrig393Header.py')|ForEach-Object{@{path=$_;sha256=(Get-FileHash -LiteralPath $_).Hash}}
foreach($name in @('packet404_helpers.h','packet_audit404.h','book407_packet_helpers.h','book_audit407.h','arena_audit413.h')){$p=Join-Path $folder $name;$extraIncludes+=@{path=$p.Substring($root.Length+1);sha256=(Get-FileHash -LiteralPath $p).Hash}}
[ordered]@{status='BUILD_ONLY_NO_ORIGINAL_EXECUTION';sourceSha256=(Get-FileHash -LiteralPath $source).Hash;publicSources=$identity.files;ownedIncludes=@(@{path='Tools/Native/CodecOverlapOracle/codec_overlap_oracle.cpp';sha256=(Get-FileHash -LiteralPath 'Tools/Native/CodecOverlapOracle/codec_overlap_oracle.cpp').Hash},@{path=(Join-Path $folder 'trig_audit393.h').Substring($root.Length+1);sha256=(Get-FileHash -LiteralPath (Join-Path $folder 'trig_audit393.h')).Hash})+$extraIncludes;auxiliaryAudits=@(@{path='Tools/Artifacts/CombatC3Animated/NativeBook406Audit/audit.json';sha256=(Get-FileHash -LiteralPath 'Tools/Artifacts/CombatC3Animated/NativeBook406Audit/audit.json').Hash},@{path='Tools/Artifacts/CombatC3Animated/NativePacket403Audit/audit.json';sha256=(Get-FileHash -LiteralPath 'Tools/Artifacts/CombatC3Animated/NativePacket403Audit/audit.json').Hash},@{path='Tools/Artifacts/CombatC3Animated/NativeSseTrig392FloatPiAudit/audit.json';sha256=(Get-FileHash -LiteralPath 'Tools/Artifacts/CombatC3Animated/NativeSseTrig392FloatPiAudit/audit.json').Hash});binary=@{sha256=$hash;writtenUtc=$written;path=$binary.Substring($root.Length+1)};protected=$prior.protected;audit=@{path='Tools/Artifacts/CombatC3Animated/NativeArena412ReviewedAudit/audit.json';sha256=(Get-FileHash -LiteralPath 'Tools/Artifacts/CombatC3Animated/NativeArena412ReviewedAudit/audit.json').Hash};scope='Build only. No original or candidate oracle executable launched.'}|ConvertTo-Json -Depth 7|Set-Content -LiteralPath (Join-Path $output 'identity.json')
'PASS: bounded original arena helper built once; no original instructions executed.'



