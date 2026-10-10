"""Correct fixture tuple mapping only; preserve rejected runner and exact binary."""
from pathlib import Path
r=Path.cwd();s=(r/'Tools/Automation/Test-NativeOggDecode472.ps1').read_text(encoding='utf-8-sig')
s=s.replace("path='Tools/Automation/Test-NativeOggDecode472.ps1'", "path='Tools/Automation/Test-NativeOggDecode472Qualified.ps1'").replace("-LiteralPath 'Tools/Automation/Test-NativeOggDecode472.ps1'", "-LiteralPath 'Tools/Automation/Test-NativeOggDecode472Qualified.ps1'")
old='for($i=0;$i -lt 32;$i++){if($result.integerHashes[$i] -ne $priorInteger.integerHashes[[int][Math]::Floor($i/2)]-or$result.pcmHashes[$i] -ne $priorFloat.pcmHashes[[int][Math]::Floor($i/4)])'
new='''#472 order fixture/precision/flag/pass;468 fixture/flag/precision;
    #467 fixture/precision. These are pinned producer loop orders, not goldens.
    for($i=0;$i -lt 32;$i++){$fixtureIndex=[int][Math]::Floor($i/8);$local=$i%8;$precisionIndex=[int][Math]::Floor($local/4);$flagIndex=([int][Math]::Floor($local/2))%2;$integerIndex=$fixtureIndex*4+$flagIndex*2+$precisionIndex;if($result.integerHashes[$i] -ne $priorInteger.integerHashes[$integerIndex]-or$result.pcmHashes[$i] -ne $priorFloat.pcmHashes[[int][Math]::Floor($i/4)])'''
assert old in s;s=s.replace(old,new)
needle='$fixtureRoot='
at=s.index(needle)
pins='''$baselinePins=@()
foreach($name in @('NativeGenuineInteger468Acceptance.json','NativeGenuineStream467Acceptance.json')){
    $path='Tools/Artifacts/CombatC3Animated/'+$name;$manifest=Get-Content -LiteralPath $path -Raw|ConvertFrom-Json
    if(-not$manifest.status.StartsWith('PASS_SCOPED_')){throw 'Accepted baseline unavailable'}
    $baselinePins+=@{path=$path;sha256=(Get-FileHash -LiteralPath $path).Hash}
    $baselinePins+=@($manifest.reports)
}
foreach($ref in $baselinePins){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw 'Accepted float/integer baseline changed'}}
$pins+=@($baselinePins)
'''
s=s[:at]+pins+s[at:]
s=s.replace('fixtures=$fixtures;provenance=$provenance;', 'fixtures=$fixtures;provenance=$provenance;baselines=$baselinePins;')
p=r/'Tools/Automation/Test-NativeOggDecode472Qualified.ps1';assert not p.exists();p.write_text(s,encoding='utf-8')
print('PASS tuple-qualified same-binary runner prepared; no native changes')
