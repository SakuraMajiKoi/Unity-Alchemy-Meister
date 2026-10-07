$fixtureRoot = Join-Path (Get-Location) 'Tools/Artifacts/CombatC3Animated/BudgetGateFixtures'
New-Item -ItemType Directory -Force $fixtureRoot | Out-Null
$fixtureIdentity = @{ assemblySha256='synthetic'; pixelKernelSha256='synthetic'; workerSha256='synthetic'; mode='Animated'; systemClock=$false; gameplayProfile=$true } | ConvertTo-Json
$cases = @(@{name='isolated';first=$true;second=$false;consecutive=1;expected=$true},@{name='repeat';first=$true;second=$true;consecutive=1;expected=$false},@{name='diagnostic';first=$false;second=$false;consecutive=0;expected=$true},@{name='consecutive';first=$true;second=$false;consecutive=2;expected=$false})
foreach ($case in $cases) {
    foreach ($side in @('first','second')) {
        $directory = Join-Path $fixtureRoot ($case.name + '-' + $side)
        New-Item -ItemType Directory -Force $directory | Out-Null
        Set-Content -LiteralPath (Join-Path $directory 'identity.json') -Value $fixtureIdentity
        $lines = @('PASS','compact_save=PASS:synthetic-fixture','setup_work_ms=120','diagnostic_work_ms=80')
        if ($case[$side]) { $lines += 'gameplay_slow_frame=10:fromSELACT.BIN:toBTL.BIN:ms20.0:compose_ms15.0:allocated_bytesunsupported:collections0:includes-VM-composition-upload' }
        $maximum = if ($case[$side]) { 20 } else { 1 }
        $overruns = if ($case[$side]) { 1 } else { 0 }
        $consecutive = if ($case[$side]) { $case.consecutive } else { 0 }
        $lines += "gameplay_budget=16.67:frames100:median_ms1:p95_ms1:max_ms$($maximum):over_budget$($overruns):longest_slow_run$($consecutive):setup-capture-save-replay-excluded"
        Set-Content -LiteralPath (Join-Path $directory 'result.txt') -Value $lines
    }
    $passed = $true
    try { & Tools/Automation/Compare-C3GameplayBudgets.ps1 -FirstDirectory (Join-Path $fixtureRoot ($case.name + '-first')) -SecondDirectory (Join-Path $fixtureRoot ($case.name + '-second')) -OutputPath (Join-Path $fixtureRoot ($case.name + '.json')) | Out-Null }
    catch { if ($_.Exception.Message -notlike 'Repeatable gameplay overruns:*') { throw }; $passed = $false }
    if ($passed -ne $case.expected) { throw "Unexpected classification: $($case.name)" }
}
Set-Content -LiteralPath (Join-Path $fixtureRoot 'result.txt') -Value 'PASS:isolated/repeated/outside-gameplay/consecutive classifications'
Write-Output 'Budget gate: four classification cases PASS'
