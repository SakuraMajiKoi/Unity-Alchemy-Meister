param([string]$ArtifactDirectory='Tools/Artifacts/CombatC3Animated/NativeTargetBlend176',
    [string]$ReplayDirectory)
$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $output.StartsWith($taskRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Target probe output outside workspace'}
if(Test-Path -LiteralPath $output){throw 'Target probe requires fresh evidence directory'}
New-Item -ItemType Directory -Force $output|Out-Null
$protected=@('Original Translated Game/age.exe','Ported Game/Saves/QUICKSAVE.KPS','Ported Game/Saves/QUICKSAVE.KPS.bak')
$before=@($protected|ForEach-Object{(Get-FileHash -LiteralPath $_).Hash})
$vswhere=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
$vs=& $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
if(-not $vs){throw 'Visual C++ tools unavailable'}
$source=Join-Path $taskRoot 'Tools/Native/TargetBlendProbe/target_blend_probe.cpp'
function Invoke-Owned([string]$Exe,[string[]]$Arguments,[string]$Stem,[int]$Deadline){
    $info=[Diagnostics.ProcessStartInfo]::new($Exe);$info.UseShellExecute=$false;$info.CreateNoWindow=$true
    $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
    if($Exe -eq 'cmd.exe'){$info.Arguments='/d /s /c "'+$Arguments[3]+'"'}
    else{foreach($arg in $Arguments){$info.ArgumentList.Add($arg)}}
    $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
    if(-not $process.WaitForExit($Deadline)){$process.Kill($true);throw 'Owned target blend probe timeout'}
    [IO.File]::WriteAllText("$Stem.stdout.log",$stdout.Result);[IO.File]::WriteAllText("$Stem.stderr.log",$stderr.Result)
    if($process.ExitCode -ne 0){throw "Target blend process failed: $Stem"}
}
try{
    $packet=$null
    if($ReplayDirectory){
        $packet=Join-Path $output 'range-replay.bin'
        Invoke-Owned 'python' @((Join-Path $taskRoot 'Tools/Automation/Prepare-NativeRangeReplay.py'),
            [IO.Path]::GetFullPath((Join-Path $taskRoot $ReplayDirectory)),$packet) (Join-Path $output 'range-preparation') 60000
    }
    foreach($architecture in @('x86','x64')){
        $directory=Join-Path $output $architecture;New-Item -ItemType Directory $directory|Out-Null
        $vcvars=Join-Path $vs $(if($architecture -eq 'x86'){'VC/Auxiliary/Build/vcvars32.bat'}else{'VC/Auxiliary/Build/vcvars64.bat'})
        $exe=Join-Path $directory 'target_blend_probe.exe'
        $command='call "{0}" 10.0.26100.0 && cl.exe /nologo /std:c++17 /EHsc /MD /O2 /fp:strict /DUNICODE /D_UNICODE /Fo"{1}/probe.obj" "{2}" /link /OUT:"{3}" d3d9.lib user32.lib' -f $vcvars,$directory,$source,$exe
        Invoke-Owned 'cmd.exe' @('/d','/s','/c',$command) (Join-Path $directory 'build') 180000
        foreach($repeat in 0..1){
            $destination=Join-Path $directory "repeat-$repeat";New-Item -ItemType Directory $destination|Out-Null
            $probeArguments=@($destination)
            if($packet){$probeArguments+=$packet}
            Invoke-Owned $exe $probeArguments (Join-Path $destination 'probe') 60000
        }
        foreach($mode in 0..1){
            $first=(Get-FileHash -LiteralPath (Join-Path $directory "repeat-0/blend-mode$mode.rgba")).Hash
            if($first -ne (Get-FileHash -LiteralPath (Join-Path $directory "repeat-1/blend-mode$mode.rgba")).Hash){throw 'Repeated D3D9 target bytes differ'}
        }
    }
    Invoke-Owned 'python' @((Join-Path $taskRoot 'Tools/Automation/Compare-NativeTargetQuads.py'),$output) (Join-Path $output 'quad-comparison') 60000
}finally{
    for($i=0;$i -lt $protected.Count;$i++){if((Get-FileHash -LiteralPath $protected[$i]).Hash -ne $before[$i]){throw 'Protected original/checkpoint changed'}}
}
[ordered]@{scope='Owned D3D9 static target samples and optional retained actual range inputs; not original game execution or native visual acceptance';sourceSha256=(Get-FileHash -LiteralPath $source).Hash;quadSourceSha256=(Get-FileHash -LiteralPath (Join-Path $taskRoot 'Tools/Native/TargetBlendProbe/target_quad.h')).Hash;allocationSourceSha256=(Get-FileHash -LiteralPath (Join-Path $taskRoot 'Tools/Native/TargetBlendProbe/target_texture_dimensions.h')).Hash;deviceSceneSourceSha256=(Get-FileHash -LiteralPath (Join-Path $taskRoot 'Tools/Native/TargetBlendProbe/target_device_scene.h')).Hash;rangeSourceSha256=(Get-FileHash -LiteralPath (Join-Path $taskRoot 'Tools/Native/TargetBlendProbe/target_range_replay.h')).Hash;preparationSourceSha256=(Get-FileHash -LiteralPath (Join-Path $taskRoot 'Tools/Automation/Prepare-NativeRangeReplay.py')).Hash;oracleSourceSha256=(Get-FileHash -LiteralPath (Join-Path $taskRoot 'Tools/Automation/Compare-NativeTargetQuads.py')).Hash;protectedHashes=$before;files=@(Get-ChildItem $output -Recurse -File|Where-Object Extension -in '.exe','.rgba','.json','.bin'|ForEach-Object{[ordered]@{path=$_.FullName;sha256=(Get-FileHash -LiteralPath $_.FullName).Hash}})}|ConvertTo-Json -Depth 5|Set-Content (Join-Path $output 'identity.json')
'PASS: repeated owned synthetic target samples; originals and checkpoints unchanged.'
