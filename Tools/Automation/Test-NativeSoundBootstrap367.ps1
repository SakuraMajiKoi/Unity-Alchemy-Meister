param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $output.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase) -or (Test-Path -LiteralPath $output)){throw 'Fresh workspace Sound evidence required'}
New-Item -ItemType Directory -Path $output|Out-Null
$prior=Get-Content -LiteralPath 'Tools/Artifacts/CombatC3Animated/NativeMusic366Acceptance.json' -Raw|ConvertFrom-Json
foreach($ref in $prior.protected){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw 'Protected identity changed before Sound probe'}}
$vswhere=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
$vs=& $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
if(-not $vs){throw 'Visual C++ tools unavailable'}
$vcvars=Join-Path $vs 'VC/Auxiliary/Build/vcvarsall.bat'
$source=Join-Path $root 'Tools/Native/SoundDeviceBootstrap/sound_device_probe.cpp'
function Invoke-SoundOwned([string]$File,[string[]]$Arguments,[string]$Stem,[int]$Timeout,[int]$ExpectedExit=0){
    $info=[Diagnostics.ProcessStartInfo]::new($File);$info.UseShellExecute=$false;$info.CreateNoWindow=$true
    $info.WorkingDirectory=$root;$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
    # cmd /c parses one command string; ArgumentList escapes its inner quotes
    # for a normal executable, which cmd interprets literally as backslashes.
    if($File -eq 'cmd.exe'){$info.Arguments='/d /s /c "'+$Arguments[3]+'"'}
    else{foreach($arg in $Arguments){$info.ArgumentList.Add($arg)}}
    $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
    if(-not $process.WaitForExit($Timeout)){$process.Kill($true);throw 'Owned Sound process timeout'}
    [IO.File]::WriteAllText($Stem+'.stdout.log',$stdout.Result);[IO.File]::WriteAllText($Stem+'.stderr.log',$stderr.Result)
    if($process.ExitCode -ne $ExpectedExit){throw "Owned Sound process failed: $Stem"}
    if($ExpectedExit -eq 3 -and $stderr.Result -notmatch 'Owned Sound worker retirement timeout; terminating helper.'){throw 'Missing bounded worker retirement fault evidence'}
    return $stdout.Result
}
$binaries=@()
foreach($arch in @('x86','x64')){
    $folder=Join-Path $output $arch;New-Item -ItemType Directory -Path $folder|Out-Null
    $binary=Join-Path $folder 'sound_device_probe.exe'
    $command='call "{0}" {1} 10.0.26100.0 && cl.exe /nologo /std:c++17 /EHsc /MT /O2 /Fo"{2}" /Fe"{3}" "{4}" user32.lib' -f $vcvars,$arch,(Join-Path $folder 'probe.obj'),$binary,$source
    $null=Invoke-SoundOwned 'cmd.exe' @('/d','/s','/c',$command) (Join-Path $folder 'build') 180000
    $hash=(Get-FileHash -LiteralPath $binary).Hash;$written=(Get-Item -LiteralPath $binary).LastWriteTimeUtc.ToString('o')
    for($repeat=0;$repeat -lt 2;$repeat++){
        $text=Invoke-SoundOwned $binary @('1') (Join-Path $folder "repeat-$repeat") 60000
        $report=$text|ConvertFrom-Json
        if($report.status -ne 'PASS_SCOPED_SYSTEM_SOUND_BOOTSTRAP' -or $report.cooperativeLevel -ne 2 -or $report.events -ne 53 -or -not $report.workerRetired -or $report.secondaryBytes -ne 88200 -or $report.secondaryFlags -ne 98696){throw 'Incomplete native Sound device bootstrap proof'}
        if((Get-FileHash -LiteralPath $binary).Hash -ne $hash){throw 'Sound binary changed during proof'}
        [IO.File]::WriteAllText((Join-Path $folder "repeat-$repeat.json"),$text)
    }
    $null=Invoke-SoundOwned $binary @('1','--retirement-timeout') (Join-Path $folder 'retirement-timeout') 60000 3
    $binaries+=@{architecture=$arch;sha256=$hash;writtenUtc=$written;path=$binary.Substring($root.Length+1)}
}
foreach($ref in $prior.protected){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw 'Protected identity changed during Sound probe'}}
[ordered]@{status='PASS_SCOPED_SYSTEM_SOUND_BOOTSTRAP';sourceSha256=(Get-FileHash -LiteralPath $source).Hash;binaries=$binaries;protected=$prior.protected;scope='Two x86/two x64 owned hidden system DirectSound device/buffer/event/retirement samples. No game code/assets, streaming/PCM producer, native cadence, Unity Sound integration or C3 acceptance.'}|ConvertTo-Json -Depth 5|Set-Content -LiteralPath (Join-Path $output 'identity.json')
'PASS: four owned hidden system Sound bootstrap samples; protected files unchanged.'
