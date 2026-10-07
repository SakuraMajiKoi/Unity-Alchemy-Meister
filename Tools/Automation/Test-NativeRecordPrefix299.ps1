param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $output.StartsWith($taskRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Prefix evidence outside workspace'}
if(Test-Path -LiteralPath $output){throw 'Fresh prefix evidence required'}
New-Item -ItemType Directory $output|Out-Null
$protected=@('Original Translated Game/age.exe','Ported Game/Saves/QUICKSAVE.KPS','Ported Game/Saves/QUICKSAVE.KPS.bak','Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')
$before=@($protected|ForEach-Object{(Get-FileHash -LiteralPath $_).Hash})
function Invoke-Owned([string[]]$Arguments,[string]$Stem){
    $info=[Diagnostics.ProcessStartInfo]::new('dotnet');$info.UseShellExecute=$false;$info.CreateNoWindow=$true
    $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
    foreach($arg in $Arguments){$info.ArgumentList.Add($arg)}
    $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
    if(-not $process.WaitForExit(180000)){$process.Kill($true);throw 'Owned prefix deadline'}
    [IO.File]::WriteAllText((Join-Path $output "$Stem.stdout.log"),$stdout.Result);[IO.File]::WriteAllText((Join-Path $output "$Stem.stderr.log"),$stderr.Result)
    if($process.ExitCode -ne 0){throw "Owned prefix failed: $Stem"}
}
$status='FAIL'
try{
    Invoke-Owned @('build','Tools/Probes/CombatBoundaryProbe','--no-restore','-v','quiet') 'build'
    $priorHash=$null
    foreach($repeat in 0..1){
        $destination=Join-Path $output "repeat-$repeat"
        Invoke-Owned @('run','--no-build','--project','Tools/Probes/CombatBoundaryProbe','--',$taskRoot,$destination,'--native-configured-view') "repeat-$repeat"
        $report=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-record-prefix-cold-tests.json')|ConvertFrom-Json
        if($report.status -ne 'PASS' -or $report.commands -ne 10563 -or $report.records -lt 293 -or $report.words -ne ($report.records*185)){throw 'Incomplete witnessed prefix proof'}
        $binaryHash=(Get-FileHash -LiteralPath (Join-Path $destination 'native-record-prefix-cold.bin')).Hash
        if($binaryHash -ne $report.sha256 -or ($null -ne $priorHash -and $priorHash -ne $binaryHash)){throw 'Cold native words differ across fresh processes'}
        $priorHash=$binaryHash
    }
    $status='PASS'
}finally{
    for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $before[$n]){throw 'Protected original/checkpoint/player changed'}}
    [ordered]@{status=$status;protectedPaths=$protected;protectedHashes=$before;scope='Witnessed numeric canonical VM record prefix with unaged native channels; no source/font/clock bootstrap, production/save/video/gameplay acceptance'}|ConvertTo-Json -Depth 4|Set-Content (Join-Path $output 'identity.json')
}
'PASS:10563 witnessed canonical commands; fresh-process cold words identical; protected files unchanged.'
