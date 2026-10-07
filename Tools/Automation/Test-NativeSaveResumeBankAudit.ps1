param()

$ErrorActionPreference = 'Stop'
$workspace = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..\..')).Path
$artifact = Join-Path $workspace 'Tools\Artifacts\EushullyRoom'
$audit = @(Get-Content -LiteralPath (Join-Path $artifact 'native-resume-bank-audit.txt'))
if (($audit -join ',') -ne
    'ROOT handler=0040f0c0 reachable_depth3=43 bank_refs=0 key_refs=0,ROOT handler=0040e6b0 reachable_depth3=57 bank_refs=0 key_refs=0') {
    throw 'Native resume or script-loader bank audit changed.'
}
foreach ($name in @('native-resume-40e380.txt','native-resume-431090.txt')) {
    $evidence = Get-Content -LiteralPath (Join-Path $artifact $name) -Raw
    if ($evidence -match '0x57f20|0x593ac') {
        throw "Native resume helper directly references integer bank or key: $name"
    }
}
"PASS resume=0x0040F0C0 functions=43 loader=0x0040E6B0 functions=57 depth=3 direct_bank_refs=0 direct_key_refs=0"
