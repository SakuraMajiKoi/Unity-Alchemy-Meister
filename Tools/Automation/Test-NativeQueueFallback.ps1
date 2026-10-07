param([string]$ArtifactDirectory='Tools/Artifacts/CombatC3Animated/NativeQueueFallback192Oracle',
[string]$OracleDirectory='Tools/Artifacts/CombatC3Animated/NativeQueueProgress190FinalVerified/x86')
$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $output.StartsWith($taskRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Target probe output outside workspace'}
if(Test-Path -LiteralPath $output){throw 'Target probe requires fresh evidence directory'}
New-Item -ItemType Directory -Force $output|Out-Null
$protected=@('Original Translated Game/age.exe','Ported Game/Saves/QUICKSAVE.KPS','Ported Game/Saves/QUICKSAVE.KPS.bak','Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')
$before=@($protected|ForEach-Object{(Get-FileHash -LiteralPath $_).Hash})
$vswhere=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
$vs=& $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
if(-not $vs){throw 'Visual C++ tools unavailable'}
$source=Join-Path $taskRoot 'Tools/Native/QueueFallbackProbe/queue_fallback_probe.cpp'
function Invoke-Owned([string]$Exe,[string[]]$Arguments,[string]$Stem,[int]$Deadline){
    $info=[Diagnostics.ProcessStartInfo]::new($Exe);$info.UseShellExecute=$false;$info.CreateNoWindow=$true
    $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
    if($Exe -eq 'cmd.exe'){$info.Arguments='/d /s /c "'+$Arguments[3]+'"'}
    else{foreach($arg in $Arguments){$info.ArgumentList.Add($arg)}}
    $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
    if(-not $process.WaitForExit($Deadline)){$process.Kill($true);throw 'Owned queue progress probe timeout'}
    [IO.File]::WriteAllText("$Stem.stdout.log",$stdout.Result);[IO.File]::WriteAllText("$Stem.stderr.log",$stderr.Result)
    if($process.ExitCode -ne 0){throw "Queue progress process failed: $Stem"}
}
try{
    $oracle=Join-Path $taskRoot 'Tools/Automation/Prepare-QueueFallback.py'
    Invoke-Owned 'python' @($oracle,[IO.Path]::GetFullPath((Join-Path $taskRoot $OracleDirectory)),$output) (Join-Path $output 'prepare') 60000
    foreach($architecture in @('x86')){
        $directory=Join-Path $output $architecture;New-Item -ItemType Directory -Force $directory|Out-Null
        $vcvars=Join-Path $vs $(if($architecture -eq 'x86'){'VC/Auxiliary/Build/vcvars32.bat'}else{'VC/Auxiliary/Build/vcvars64.bat'})
        $exe=Join-Path $directory 'queue_fallback_probe.exe'
        $command='call "{0}" 10.0.26100.0 && cl.exe /nologo /std:c++17 /EHsc /MD /O2 /fp:strict /DUNICODE /D_UNICODE /Fo"{1}/probe.obj" "{2}" /link /OUT:"{3}" d3d9.lib user32.lib' -f $vcvars,$directory,$source,$exe
        Invoke-Owned 'cmd.exe' @('/d','/s','/c',$command) (Join-Path $directory 'build') 180000
        foreach($repeat in 0..1){
            $destination=Join-Path $directory "repeat-$repeat";New-Item -ItemType Directory $destination|Out-Null
            $probeArguments=@((Join-Path $output 'selected-clocks.bin'),(Join-Path $destination 'native.rgba'))
            Invoke-Owned $exe $probeArguments (Join-Path $destination 'probe') 60000
        }
    }
    if((Get-FileHash -LiteralPath (Join-Path $output 'x86/repeat-0/native.rgba')).Hash -ne (Get-FileHash -LiteralPath (Join-Path $output 'x86/repeat-1/native.rgba')).Hash){throw 'Repeated native-shaped fallback pixels differ'}
}finally{
    for($i=0;$i -lt $protected.Count;$i++){if((Get-FileHash -LiteralPath $protected[$i]).Hash -ne $before[$i]){throw 'Protected original/checkpoint changed'}}
}
[ordered]@{status='PASS';scope='Owned x86 native-shaped VB fallback/24-bit clock arithmetic; not original execution or full queue/video/FPS acceptance';sourceSha256=(Get-FileHash -LiteralPath $source).Hash;oracleSha256=(Get-FileHash -LiteralPath $oracle).Hash;automationSha256=(Get-FileHash -LiteralPath $PSCommandPath).Hash;protectedHashes=$before;deviceCreationEvidenceSha256=(Get-FileHash -LiteralPath 'Tools/Artifacts/CombatC3Animated/NativeQueuePrecision190Create/function-00476e80.txt').Hash;d3d9x86Sha256=(Get-FileHash -LiteralPath 'C:/Windows/SysWOW64/d3d9.dll').Hash;files=@(Get-ChildItem $output -Recurse -File|Where-Object Extension -in '.exe','.json','.bin','.rgba'|ForEach-Object{[ordered]@{path=$_.FullName;sha256=(Get-FileHash -LiteralPath $_.FullName).Hash}})}|ConvertTo-Json -Depth 5|Set-Content (Join-Path $output 'identity.json')
'PASS: owned clock/progress/alpha arithmetic; originals and checkpoints unchanged.'
