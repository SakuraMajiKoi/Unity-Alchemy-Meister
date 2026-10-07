param([string]$ArtifactDirectory='Tools/Artifacts/CombatC3Animated/NativeQueueFade189Physical',
    [string]$RuntimeName='d3dx9_24.dll',
    [string]$EffectDirectory='Tools/Artifacts/CombatC3Animated/NativeQueueEffectPayload188Final')
$ErrorActionPreference='Stop'
if($RuntimeName -notmatch '^d3dx9_(2[4-9]|3[0-9]|4[0-3])\.dll$'){throw 'Expected installed system D3DX runtime leaf name'}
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
$source=Join-Path $taskRoot 'Tools/Native/QueueFadeProbe/queue_fade_probe.cpp'
function Invoke-Owned([string]$Exe,[string[]]$Arguments,[string]$Stem,[int]$Deadline){
    $info=[Diagnostics.ProcessStartInfo]::new($Exe);$info.UseShellExecute=$false;$info.CreateNoWindow=$true
    $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
    if($Exe -eq 'cmd.exe'){$info.Arguments='/d /s /c "'+$Arguments[3]+'"'}
    else{foreach($arg in $Arguments){$info.ArgumentList.Add($arg)}}
    $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
    if(-not $process.WaitForExit($Deadline)){$process.Kill($true);throw 'Owned queue fade probe timeout'}
    [IO.File]::WriteAllText("$Stem.stdout.log",$stdout.Result);[IO.File]::WriteAllText("$Stem.stderr.log",$stderr.Result)
    if($process.ExitCode -ne 0){throw "Queue fade process failed: $Stem"}
}
try{
    $effects=[IO.Path]::GetFullPath((Join-Path $taskRoot $EffectDirectory))
    $expected=@('678DD662F4D7BC98EB4042261DD20571F11EA70045E66F38C8548D17197F8518','FB76F089C287E69A0928EF640ED15E1044F87FF19E3E739BE2192EE2A46D419B')
    for($i=0;$i -lt 2;$i++){if((Get-FileHash -LiteralPath (Join-Path $effects ('rcdata-'+(200+$i)+'-1041.bin'))).Hash -ne $expected[$i]){throw 'Retained native effect identity mismatch'}}
    foreach($architecture in @('x86','x64')){
        $directory=Join-Path $output $architecture;New-Item -ItemType Directory $directory|Out-Null
        $vcvars=Join-Path $vs $(if($architecture -eq 'x86'){'VC/Auxiliary/Build/vcvars32.bat'}else{'VC/Auxiliary/Build/vcvars64.bat'})
        $exe=Join-Path $directory 'queue_fade_probe.exe'
        $command='call "{0}" 10.0.26100.0 && cl.exe /nologo /std:c++17 /EHsc /MD /O2 /fp:strict /DUNICODE /D_UNICODE /Fo"{1}/probe.obj" "{2}" /link /OUT:"{3}" d3d9.lib user32.lib' -f $vcvars,$directory,$source,$exe
        Invoke-Owned 'cmd.exe' @('/d','/s','/c',$command) (Join-Path $directory 'build') 180000
        foreach($repeat in 0..1){
            $destination=Join-Path $directory "repeat-$repeat";New-Item -ItemType Directory $destination|Out-Null
            $probeArguments=@($destination,$effects,$RuntimeName)
            Invoke-Owned $exe $probeArguments (Join-Path $destination 'probe') 60000
        }
    }
    $baseline=Join-Path $output 'x86/repeat-0'
    foreach($architecture in @('x86','x64')){foreach($repeat in 0..1){
        $directory=Join-Path $output "$architecture/repeat-$repeat"
        $report=Get-Content -Raw (Join-Path $directory 'queue-fade.json')|ConvertFrom-Json
        if($report.status -ne 'PASS' -or $report.pixels -ne 20480 -or $report.results.Count -ne 40){throw 'Incomplete fade comparison'}
        foreach($file in Get-ChildItem -LiteralPath $baseline -Filter '*.rgba'){
            if((Get-FileHash -LiteralPath $file.FullName).Hash -ne (Get-FileHash -LiteralPath (Join-Path $directory $file.Name)).Hash){throw 'Architecture/repeat fade pixels differ'}
        }
    }}
}finally{
    for($i=0;$i -lt $protected.Count;$i++){if((Get-FileHash -LiteralPath $protected[$i]).Hash -ne $before[$i]){throw 'Protected original/checkpoint changed'}}
}
[ordered]@{status='PASS';scope='Owned native-shaped VB versus prepared UP: exact retained Fade source compiled by installed D3DX runtime plus two-scratch fallback and isolated blend-disabled shader diagnostics; not original embedded compiler or gameplay acceptance';comparisonPixels=81920;sourceSha256=(Get-FileHash -LiteralPath $source).Hash;effectHashes=$expected;quadSourceSha256=(Get-FileHash -LiteralPath (Join-Path $taskRoot 'Tools/Native/TargetBlendProbe/target_quad.h')).Hash;automationSourceSha256=(Get-FileHash -LiteralPath $PSCommandPath).Hash;protectedHashes=$before;runtimeHashes=@((Join-Path 'C:/Windows/System32' $RuntimeName),(Join-Path 'C:/Windows/SysWOW64' $RuntimeName)|ForEach-Object{[ordered]@{path=$_;sha256=(Get-FileHash -LiteralPath $_).Hash;version=(Get-Item -LiteralPath $_).VersionInfo.FileVersion}});files=@(Get-ChildItem $output -Recurse -File|Where-Object Extension -in '.exe','.rgba','.json'|ForEach-Object{[ordered]@{path=$_.FullName;sha256=(Get-FileHash -LiteralPath $_.FullName).Hash}})}|ConvertTo-Json -Depth 5|Set-Content (Join-Path $output 'identity.json')
'PASS: repeated owned Fade/fallback samples; originals and checkpoints unchanged.'

