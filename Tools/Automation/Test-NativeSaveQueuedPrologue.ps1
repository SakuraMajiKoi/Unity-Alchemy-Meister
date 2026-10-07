param()

$ErrorActionPreference = 'Stop'
$workspace = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..\..')).Path
$corpus = Join-Path $workspace 'Tools\Artifacts\OpcodeCensus\Corpus\Decompiled'
$native = Join-Path $workspace 'Tools\Artifacts\EushullyRoom'
$script = @(Get-Content -LiteralPath (Join-Path $corpus 'SC0000.BIN.txt'))
$callback = @(Get-Content -LiteralPath (Join-Path $corpus 'CALLBACK_LOAD.BIN.txt'))
$title = @(Get-Content -LiteralPath (Join-Path $corpus 'TITLE.BIN.txt'))
$saveUi = @(Get-Content -LiteralPath (Join-Path $corpus 'SAVE.BIN.txt'))
$ledger = Import-Csv -LiteralPath (Join-Path $workspace 'Tools\Artifacts\OpcodeCensus\opcode-ledger.csv')

$entryOpcode = [Array]::IndexOf($script, 'u00416120')
$subroutineCall = [Array]::IndexOf($script, 'call label_000002d0')
$exitOpcode = [Array]::IndexOf($script, 'u00416120', $subroutineCall)
$highRead = [Array]::IndexOf($script, 'eq (local-int 0) (global-int 1372d9) 1')
if ($entryOpcode -lt 0 -or $subroutineCall -le $entryOpcode -or
    $exitOpcode -le $subroutineCall -or $highRead -le $exitOpcode -or
    $script[$exitOpcode + 1] -ne 'ret') {
    throw 'SC0000 queued-prologue opcode no longer precedes high-bank read.'
}
$entry = @($ledger | Where-Object { $_.Opcode -eq '0x1F5' })
if ($entry.Count -ne 1 -or $entry[0].CatalogLabel -ne 'u00416120' -or
    $entry[0].NativeHandler -ne '00417c80') {
    throw 'SC0000 queued-prologue native handler mapping changed.'
}
$handler = Get-Content -LiteralPath (Join-Path $workspace 'Tools\Artifacts\OpcodeBatch\native-1F4-1FB\opcode-1F5.txt') -Raw
$queue = Get-Content -LiteralPath (Join-Path $native 'native-sc0000-prologue-40f4d0.txt') -Raw
$init = Get-Content -LiteralPath (Join-Path $native 'native-key-init-413e50.txt') -Raw
$producer = Get-Content -LiteralPath (Join-Path $native 'native-queue-producer-40f600.txt') -Raw
$vector = Get-Content -LiteralPath (Join-Path $native 'native-queue-vector-408d50.txt') -Raw
$nativeExit = Get-Content -LiteralPath (Join-Path $workspace 'Tools\Artifacts\OpcodeBatch\native-title-audit\opcode-002.txt') -Raw
$loadHandler = Get-Content -LiteralPath (Join-Path $workspace 'Tools\Artifacts\SrpgBoundary\native-loader-caller-428a70.txt') -Raw
$queueAudit = @(Get-Content -LiteralPath (Join-Path $native 'native-save-queue-audit.txt'))
$countReferences = @(Get-Content -LiteralPath (Join-Path $native 'native-queue-count-refs.txt'))
$mainLoop = Get-Content -LiteralPath (Join-Path $native 'native-queue-caller-411a40.txt') -Raw
$eventSetter = Get-Content -LiteralPath (Join-Path $native 'native-main-event-flag-setter-41f180.txt') -Raw
$flagReferences = @(Get-Content -LiteralPath (Join-Path $native 'native-main-event-flag-refs.txt'))
$mainTrigger = Get-Content -LiteralPath (Join-Path $native 'native-main-queue-trigger-404c00.txt') -Raw
$queueEventSetter = Get-Content -LiteralPath (Join-Path $native 'native-event-flag-candidate-477890.txt') -Raw
$eventOwner = Get-Content -LiteralPath (Join-Path $native 'native-event-flag-owner-465200.txt') -Raw
$nameWrapper = Get-Content -LiteralPath (Join-Path $native 'native-queue-caller-410e40.txt') -Raw
$nameLookup = Get-Content -LiteralPath (Join-Path $native 'native-callback-lookup-44e1d0.txt') -Raw
$textCaller = Get-Content -LiteralPath (Join-Path $native 'native-queue-wrapper-caller-410e70.txt') -Raw
$settingCaller = Get-Content -LiteralPath (Join-Path $native 'native-queue-wrapper-caller-4110f0.txt') -Raw
$textLoopCaller = Get-Content -LiteralPath (Join-Path $native 'native-queue-wrapper-caller-411390.txt') -Raw
$windowCaller = Get-Content -LiteralPath (Join-Path $native 'native-queue-wrapper-caller-4130e0.txt') -Raw
$textHandlerCaller = Get-Content -LiteralPath (Join-Path $native 'native-queue-wrapper-caller-41cf30.txt') -Raw
$indirectCaller = Get-Content -LiteralPath (Join-Path $native 'native-queue-wrapper-caller-464d90.txt') -Raw
$serviceTable = Get-Content -LiteralPath (Join-Path $native 'native-callback-table-57d300.txt') -Raw
$serviceConstructor = Get-Content -LiteralPath (Join-Path $native 'native-callback-table-provider-464cf0.txt') -Raw
$transferReferences = @(Get-Content -LiteralPath (Join-Path $native 'native-transfer-flag-refs.txt'))
$mountedProducer = Get-Content -LiteralPath (Join-Path $workspace 'Tools\Artifacts\OpcodeBatch\native-init2-143\opcode-143.txt') -Raw
$corpusFiles = @(Get-ChildItem -LiteralPath $corpus -Filter '*.txt' -File)
if ($handler -notmatch '(?s)00417c98  MOV EAX,dword ptr \[ECX \+ 0x635dc\].*?00417caa  CMP dword ptr \[ECX \+ 0x635d8\],0x0.*?00417cb3  CMP dword ptr \[ECX \+ 0x73d60\],0x0.*?00417cba  MOV dword ptr \[ECX \+ 0x635d8\],0x0.*?00417cc6  JMP 0x0040f4d0' -or
    $queue -notmatch '0x73d4c.*0x73d50' -or
    $queue -notmatch 'FUN_0040e6b0' -or
    $init -notmatch '0x73d4c.*,EDI' -or $init -notmatch '0x73d50.*,EDI') {
    throw 'Native queued-script transfer path changed.'
}
$callbackLabels = @($callback | ForEach-Object {
    if ($_ -match '^(u[0-9a-fA-F]{8})\b') { $Matches[1] }
} | Sort-Object -Unique)
if ($callbackLabels -contains 'u00416120') {
    throw 'Callback now directly runs queued-prologue opcode.'
}
if (-not ($title -contains 'call-script 4479') -or
    @($saveUi | Where-Object { $_ -eq 'u0041CB40 (local-int 4) (local-int 13b)' }).Count -ne 1 -or
    @($title + $saveUi | Where-Object { $_ -match '^u0041(AFE0|5FB0)\b' }).Count -ne 0 -or
    $loadHandler -notmatch 'FUN_0040faa0' -or $loadHandler -match 'FUN_0040f600') {
    throw 'Title SAVE.BIN native-load route or direct queue producers changed.'
}
$queueRoots = @($queueAudit | Where-Object { $_ -match '^ROOT ' })
$queueReferences = @($queueAudit | Where-Object { $_ -match '^QUEUE ' })
if ($queueRoots.Count -ne 37 -or $queueReferences.Count -ne 3 -or
    @($queueReferences | Where-Object {
        $_ -notmatch '^QUEUE root=00417c80 depth=1 function=0040f4d0 instruction='
    }).Count -ne 0 -or
    @($countReferences | Where-Object { $_ -match ' MOV dword ptr .*0x73d50' }).Count -ne 2) {
    throw 'Native save-load queue counter reference inventory changed.'
}
if ($producer -notmatch 'LEA ECX,\[ESI \+ 0x73d44\]' -or
    $producer -notmatch 'CALL 0x00408d50' -or
    $vector -notmatch '\*\(int \*\)\(param_1 \+ 0xc\) = \*\(int \*\)\(param_1 \+ 0xc\) \+ 1' -or
    $nativeExit -notmatch '(?s)if \(iVar3 == -0xb\).*?FUN_0040f0c0\(uVar2,pcVar4\);.*?return;.*?if \(iVar3 != -10\).*?0x73d4c.*?0x73d50.*?FUN_0040f4d0\(\)') {
    throw 'Queue append or callback-resume ordering changed.'
}
if ($mainLoop -notmatch '(?s)004120f4  MOV EAX,dword ptr \[ESI \+ 0xa5198\].*?004120fa  TEST EAX,0x1000.*?004121d2  TEST EAX,0x8000000.*?00412206  NEG EAX.*?0041220b  CALL 0x0040f600' -or
    $eventSetter -notmatch '(?s)0041f1b9  OR dword ptr \[ESI \+ 0xa5198\],0x1000.*?0041f1c3  MOV dword ptr \[ESI \+ 0x639ec\],EAX' -or
    @($flagReferences | Where-Object { $_ -match ' OR dword ptr \[.*\+ 0xa5198\],0x1000  ' }).Count -ne 1 -or
    @($ledger | Where-Object { $_.Opcode -eq '0x0D8' -and $_.CatalogLabel -eq 'u0041E150' -and $_.NativeHandler -eq '0041f180' }).Count -ne 1 -or
    @($corpusFiles | Select-String -Pattern '^u0041E150\b').Count -ne 0) {
    throw 'Native main-loop queue flag or authored opcode reachability changed.'
}
$mountCalls = @($corpusFiles | Select-String -Pattern '^u00415FB0\b')
if (@($corpusFiles | Select-String -Pattern '^u0041AFE0\b').Count -ne 0 -or
    $mountCalls.Count -ne 1 -or
    [IO.Path]::GetFileName($mountCalls[0].Path) -ine 'INIT2.bin.txt' -or
    $mountedProducer -notmatch '(?s)00417bbe  MOV dword ptr \[ESI \+ 0x73d60\],EDI.*?00417bda  PUSH EDX.*?00417bdd  CALL 0x0040f600.*?00417bf8  MOV dword ptr \[ESI \+ 0x73d60\],ECX.*?00417c2b  JMP 0x0040f4d0' -or
    $mainLoop -notmatch '(?s)00411f24  LEA ECX,\[ESI \+ 0x4a39c\].*?00411f2a  CALL 0x00404c00.*?00411f31  JZ 0x00411f3f.*?00411f3a  CALL 0x00410e40' -or
    $mainTrigger -notmatch '(?s)00404c00  CMP dword ptr \[ECX \+ 0x46c\],0x0.*?00404c09  MOV dword ptr \[ECX \+ 0x46c\],0x0.*?00404c13  MOV EAX,0x1' -or
    $eventOwner -notmatch '(?s)0046527e  LEA ECX,\[ESI \+ 0x4a39c\].*?0046528e  CALL 0x00477890' -or
    $queueEventSetter -notmatch '(?s)00477972  CMP EDI,0x88760868.*?0047797c  MOV dword ptr \[ESI \+ 0x46c\],0x1') {
    throw 'Native positive-queue producer or main-loop trigger contract changed.'
}
if ($transferReferences.Count -ne 9 -or
    @($transferReferences | Where-Object { $_ -match ' MOV dword ptr .*0x73d60' }).Count -ne 5 -or
    @($transferReferences | Where-Object { $_ -match '0040f533  MOV dword ptr \[ECX \+ 0x73d60\],0x1' }).Count -ne 1 -or
    @($transferReferences | Where-Object { $_ -match '0041840b  MOV dword ptr \[ESI \+ 0x73d60\],EDI' }).Count -ne 1 -or
    $queue -notmatch '(?s)\+ 0x73d4c.*?\+ 0x73d50.*?\+ 0x73d60\) = 1' -or
    $producer -notmatch '(?s)if \(param_2 != -1\).*?FUN_00408d50\(param_2\).*?\+ 0x73d60\) == 0\).*?FUN_0040f4d0\(\)') {
    throw 'Native queue transfer flag lifecycle changed.'
}
$nativeExe = Join-Path $workspace 'Ported Game\Original Game\age.exe'
if ((Get-FileHash -LiteralPath $nativeExe -Algorithm SHA256).Hash -ne
    '977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4') {
    throw 'Native executable changed; fixed callback-name address needs revalidation.'
}
$exeBytes = [IO.File]::ReadAllBytes($nativeExe)
$wrapperCalls = @([regex]::Matches($nameWrapper, '(?m)^([0-9a-f]{8}) type=UNCONDITIONAL_CALL caller=') |
    ForEach-Object { $_.Groups[1].Value })
$expectedWrapperCalls = @('00411f3a', '00410fd8', '00411012', '0041103c', '00411065',
    '004111cc', '0041166d', '00413b52', '0041d0c8', '0041d194', '00464d9a')
if ($wrapperCalls.Count -ne $expectedWrapperCalls.Count -or
    @($wrapperCalls | Where-Object { $_ -notin $expectedWrapperCalls }).Count -ne 0) {
    throw 'Native name-wrapper caller inventory changed.'
}
$fixedNames = @{
    0x575e90 = 'CALLBACK_TEXT.BIN'
    0x575ea4 = 'CALLBACK_SETTING.BIN'
    0x5761f0 = 'CALLBACK_WINDOW.BIN'
    0x57617c = 'CALLBACK_LOST.BIN'
}
foreach ($fixedName in $fixedNames.GetEnumerator()) {
    $fileOffset = 0x17497c + [int]$fixedName.Key - 0x57617c
    if ([Text.Encoding]::ASCII.GetString($exeBytes, $fileOffset, $fixedName.Value.Length + 1) -ne "$($fixedName.Value)`0") {
        throw "Native callback name changed at 0x$('{0:X}' -f $fixedName.Key)."
    }
}
if ($textCaller -notmatch '(?s)00410fc1  PUSH 0x575e90.*?00410fd8  CALL 0x00410e40.*?00410ffb  PUSH 0x575e90.*?00411012  CALL 0x00410e40.*?00411025  PUSH 0x575e90.*?0041103c  CALL 0x00410e40.*?0041104e  PUSH 0x575e90.*?00411065  CALL 0x00410e40' -or
    $textLoopCaller -notmatch '(?s)00411666  PUSH 0x575e90.*?0041166d  CALL 0x00410e40' -or
    $textHandlerCaller -notmatch '(?s)0041d0c1  PUSH 0x575e90.*?0041d0c8  CALL 0x00410e40.*?0041d18d  PUSH 0x575e90.*?0041d194  CALL 0x00410e40' -or
    $settingCaller -notmatch '(?s)004111c0  CMP EAX,0x2.*?004111c5  PUSH 0x575ea4.*?004111cc  CALL 0x00410e40' -or
    $windowCaller -notmatch 'FUN_00410e40\(s_CALLBACK_WINDOW_BIN_005761f0\)' -or
    $indirectCaller -notmatch '(?s)00464d93  MOV ECX,dword ptr \[0x005c9bc8\].*?00464d9a  JMP 0x00410e40' -or
    $serviceTable -notmatch '(?s)WORD address=0057d31c value=0x004653C0.*?WORD address=0057d33c value=0x00464D90' -or
    $serviceConstructor -notmatch '(?s)00464cf2  MOV dword ptr \[EAX\],0x57d31c.*?IAGEService::vftable' -or
    $mainLoop -notmatch '(?s)00411f33  PUSH 0x57617c.*?00411f3a  CALL 0x00410e40' -or
    $nameWrapper -notmatch '(?s)00410e4a  LEA ECX,\[ESI \+ 0xa0700\].*?00410e50  CALL 0x0044e1d0.*?00410e58  CALL 0x0040f600' -or
    $nameLookup -notmatch '(?s)0044e1f1  CALL 0x0055ba8b.*?0044e209  POP EDI.*?0044e20b  OR EAX,0xffffffff' -or
    $producer -notmatch 'if \(param_2 != -1\)') {
    throw 'Native device-loss callback-name resolution changed.'
}
$vfsProbe = Join-Path $workspace 'Tools\Probes\VfsEntryProbe\bin\Release\net8.0\VfsEntryProbe.dll'
$callbackEntries = @(& dotnet $vfsProbe (Join-Path $workspace 'Ported Game\Original Game') --find CALLBACK_)
if ($LASTEXITCODE -ne 0 -or $callbackEntries.Count -ne 3 -or
    @($callbackEntries | Where-Object { $_ -match 'CALLBACK_(LOST|TEXT)\.BIN' }).Count -ne 0 -or
    @($callbackEntries | Where-Object { $_ -match 'CALLBACK_(LOAD|SETTING|WINDOW)\.BIN' }).Count -ne 3) {
    throw 'Pinned SYS4INI callback entry inventory changed.'
}
"PASS title_load=TITLE_to_SAVE_opcode_0x1A1 sc0000_prologue=0x1F5_twice queue_append=0x0040F600/0x00408D50 main_loop_item=negative_context_resume explicit_positive_opcode=INIT2_only fixed_name_callers=8_absent_2_present indirect_name_caller=IAGEService_method8 transfer_flag=consumer_sets/ordinary_return_clears callback_minus0b=resumes_before_queue_drain"
