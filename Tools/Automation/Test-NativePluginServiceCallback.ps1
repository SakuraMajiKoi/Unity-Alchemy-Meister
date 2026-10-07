param()

$ErrorActionPreference = 'Stop'
$workspace = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..\..')).Path
$native = Join-Path $workspace 'Tools\Artifacts\EushullyRoom'
$audit = & python (Join-Path $PSScriptRoot 'Audit-AgercServiceKeys.py')
if ($LASTEXITCODE -ne 0) { throw 'Opaque service-key comparison failed.' }
$keys = $audit -join "`n"
$lookup = Get-Content -LiteralPath (Join-Path $native 'agerc-operate-menu.txt') -Raw
$service = Get-Content -LiteralPath (Join-Path $native 'agerc-native-service-key-map.txt') -Raw
$initializer = Get-Content -LiteralPath (Join-Path $native 'agerc-native-service-constructor.txt') -Raw
$call = Get-Content -LiteralPath (Join-Path $native 'agerc-slot20-6d2f.txt') -Raw
$menu = Get-Content -LiteralPath (Join-Path $native 'agerc-slot20-3634.txt') -Raw
$callback = Get-Content -LiteralPath (Join-Path $native 'agerc-show-dialog-callback-branch.txt') -Raw
$engineTable = Get-Content -LiteralPath (Join-Path $native 'native-callback-table-57d300.txt') -Raw
if ($keys -notmatch "plugin_va=0x10012264 length=15 catalog_matches=\[\] exe_matches=\[\('0x180934', '0x582134'\)\]" -or
    $keys -notmatch "plugin_va=0x1001253C length=20 catalog_matches=\['CALLBACK_SETTING.BIN'\]" -or
    $keys -notmatch "plugin_va=0x10012570 length=20 catalog_matches=\[\] exe_matches=\[\]" -or
    $lookup -notmatch '(?s)10001095  PUSH 0x10012264.*?1000109a  CALL dword ptr \[0x100a2c48\].*?100010a0  MOV \[0x100a2c44\],EAX' -or
    $service -notmatch '(?s)0048a4a8  MOV ECX,0x582134.*?0048a4d4  AND EAX,0x5c9ab8' -or
    $initializer -notmatch '(?s)00573260  MOV ECX,0x5c9ab8.*?00573265  CALL 0x00464cf0' -or
    $engineTable -notmatch 'WORD address=0057d33c value=0x00464D90' -or
    $call -notmatch '(?s)10006d27  MOV ECX,dword ptr \[0x100a2c44\].*?10006d2f  MOV EDX,dword ptr \[EAX \+ 0x20\].*?10006d32  PUSH 0x1001253c.*?10006d37  CALL EDX' -or
    $menu -notmatch '(?s)10003627  PUSH 0x10012570.*?1000362c  MOV ECX,dword ptr \[0x100a2c44\].*?10003634  MOV EDX,dword ptr \[EAX \+ 0x20\].*?10003637  CALL EDX' -or
    $callback -notmatch '100027ba  PUSH 0x10006bf0') {
    throw 'Native/plugin service callback evidence changed.'
}

'PASS plugin_service=GetClassObject_to_IAGEService_method8 plugin_calls=CALLBACK_SETTING_and_unindexed_identifier callback_route=ShowDialog'
