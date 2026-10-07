param([switch] $Headless)

$ErrorActionPreference = 'Stop'
$env:JAVA_HOME = 'C:\Program Files\Eclipse Adoptium\jdk-21.0.12.8-hotspot'
$ghidraRoot = [System.IO.Path]::GetFullPath(
    [System.IO.Path]::Combine($PSScriptRoot, '..', 'Ghidra', 'ghidra_12.1_PUBLIC'))

if ($Headless) {
    & ([System.IO.Path]::Combine($ghidraRoot, 'support', 'analyzeHeadless.bat')) @args
} else {
    & ([System.IO.Path]::Combine($ghidraRoot, 'ghidraRun.bat'))
}
