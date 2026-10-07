param(
    [Parameter(Mandatory = $true)] [string] $UnityEditor,
    [Parameter(Mandatory = $true)] [string] $Project,
    [Parameter(Mandatory = $true)] [string] $GameData
)

$ErrorActionPreference = 'Stop'
$editorPath = (Resolve-Path -LiteralPath $UnityEditor).Path
$projectPath = (Resolve-Path -LiteralPath $Project).Path
$gameDataPath = (Resolve-Path -LiteralPath $GameData).Path
$artifactsPath = [System.IO.Path]::Combine($projectPath, 'TestArtifacts')
[System.IO.Directory]::CreateDirectory($artifactsPath) | Out-Null
$buildLog = [System.IO.Path]::Combine($artifactsPath, 'build.log')

$startInfo = [System.Diagnostics.ProcessStartInfo]::new()
$startInfo.FileName = $editorPath
$startInfo.UseShellExecute = $false
$startInfo.CreateNoWindow = $true
foreach ($argument in @(
    '-batchmode',
    '-quit',
    '-accept-apiupdate',
    '-projectPath', $projectPath,
    '-executeMethod', 'Kamidori.Editor.BuildAutomation.BuildWindowsTitleSlice',
    '-logFile', $buildLog
)) {
    $startInfo.ArgumentList.Add($argument)
}

$build = [System.Diagnostics.Process]::Start($startInfo)
$build.WaitForExit()
if ($build.ExitCode -ne 0) {
    throw "Unity build failed with exit code $($build.ExitCode). See $buildLog"
}

$playerPath = [System.IO.Path]::Combine($projectPath, 'Build', 'KamidoriPort.exe')
& ([System.IO.Path]::Combine($PSScriptRoot, 'Run-TitleTest.ps1')) `
    -Player $playerPath `
    -GameData $gameDataPath `
    -Artifacts $artifactsPath
