param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $output.StartsWith($taskRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase) -or (Test-Path -LiteralPath $output)){throw 'Fresh workspace evidence required'}
New-Item -ItemType Directory -Path $output|Out-Null
$protected=@('Original Translated Game/age.exe','Ported Game/Saves/QUICKSAVE.KPS','Ported Game/Saves/QUICKSAVE.KPS.bak','Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll','Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')
$hashes=@($protected|ForEach-Object{(Get-FileHash -LiteralPath $_).Hash})
$status='FAIL'
try{
    foreach($repeat in 0..1){
        $destination=Join-Path $output "repeat-$repeat"
        $info=[Diagnostics.ProcessStartInfo]::new('dotnet');$info.UseShellExecute=$false;$info.CreateNoWindow=$true
        $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
        foreach($arg in @('Tools/Probes/CombatBoundaryProbe/bin/Debug/net8.0/CombatBoundaryProbe.dll',$taskRoot,$destination,'--native-startup-modal360')){$info.ArgumentList.Add($arg)}
        $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
        if(-not $process.WaitForExit(180000)){$process.Kill($true);throw 'Owned actual LOGO modal probe timeout'}
        [IO.File]::WriteAllText((Join-Path $output "stdout-$repeat.log"),$stdout.Result)
        [IO.File]::WriteAllText((Join-Path $output "stderr-$repeat.log"),$stderr.Result)
        if($process.ExitCode -ne 0){throw 'Actual LOGO modal probe failed; retained stderr'}
        $r=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-opening360-modal.json')|ConvertFrom-Json
        if($r.status -ne 'PASS_SCOPED_AUTHORED_LOGO_MODAL' -or $r.resource -ne 17458 -or $r.slot -ne 42 -or $r.entryOffset -ne 792 -or $r.resumeOffset -ne 820 -or $r.LoadCount -ne 1 -or $r.RunCount -ne 1 -or $r.EofCount -ne 1 -or $r.PublishedFrameCount -lt 1 -or $r.frames -lt 1 -or $r.modalPasses -lt 1 -or $r.frameMaxMs -gt 16.67 -or $r.activeUploadDelta -ne 0 -or -not $r.rngUnchanged){throw 'Incomplete actual LOGO modal ownership/timing proof'}
    }
    $status='PASS'
}finally{
    for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $hashes[$n]){throw 'Protected original/checkpoints/shipping/GPU changed'}}
    [ordered]@{status=$status;protectedPaths=$protected;protectedHashes=$hashes;probeSha256=(Get-FileHash -LiteralPath 'Tools/Probes/CombatBoundaryProbe/bin/Debug/net8.0/CombatBoundaryProbe.dll').Hash;scope='Actual effective LOGO20F, same fresh prepared canonical startup VM with owned muted backend callbacks/EOF/parked caller; explicit synthetic clock/window fixture. No original execution, unknown media presentation, native acceptance save/cadence/audio/factory/video/full gameplay proof.'}|ConvertTo-Json -Depth 4|Set-Content -LiteralPath (Join-Path $output 'identity.json')
}
'PASS: actual effective LOGO modal VM entry/EOF; protected files unchanged.'
