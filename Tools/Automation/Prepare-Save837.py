"""Prepare fresh headless and guarded Unity tests for the selected Map Mode path."""
from pathlib import Path
import ast,hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save837'
p=ROOT/'Ported Game/Assets/Scripts/Sys4CanonicalRestoreModes837.cs'
with p.with_suffix(p.suffix+'.meta').open('x') as f:f.write('fileFormatVersion: 2\nguid: '+hashlib.sha256(p.name.encode()).hexdigest()[:32]+'\n')
def write(name,s):
    ast.parse(s)
    with (ROOT/'Tools/Automation'/name).open('x',encoding='utf-8') as f:f.write(s)
s=(ROOT/'Tools/Automation/Build-Save834.py').read_text().replace('Save834','Save837').replace('BUILT834','BUILT837')
s=s.replace('scope=\'Build only:',"scope='837 Map Mode/core and slot guard changes; build only:")
write('Build-Save837.py',s)
s=(ROOT/'Tools/Automation/Verify-Save834.py').read_text().replace('Save834','Save837').replace('frozen834','frozen837').replace('frozen834','frozen837')
old="[('retirement832','--restore-retirement832'),('owned832','--restore-owned832'),('townGame831','--restore-town-game831'),('normalHost','--canonical-budget562-regression'),('publication','--canonical-publication575'),('guard','--canonical-guard567')]"
new="[('map837','--restore-map837'),('townRegression','--restore-owned832'),('caller','--native-caller736'),('boundary','--native-boundary737'),('normalHost','--canonical-budget562-regression'),('guard','--canonical-guard567')]"
assert old in s;s=s.replace(old,new).replace('PASS_PARTIAL_CANONICAL_RESTORE','PASS_SELECTED_MAP_CORE_AND_AFFECTED_REGRESSIONS')
write('Verify-Save837.py',s)
s=(ROOT/'Tools/Automation/Test-TitleRestore836Startup.py').read_text()
s=s.replace('assert mode in ("manual","legacy")','assert mode in ("map","town")')
s=s.replace("'--canonical-title-restore836-startup-test' if mode=='manual' else '--canonical-title-restore836-legacy-repro'","'--canonical-title-restore836-startup-test'")
s=s.replace("assert '--canonical-user-room-presentation700' not in cmd","if mode=='map':cmd+=['--canonical-original-map837']\nassert '--canonical-user-room-presentation700' not in cmd")
start=s.index("            if mode=='legacy' and stageSeenAt")
end=s.index("            if 'CANONICAL_RESTORE834_COMPLETE",start)
s=s[:start]+s[end:]
s=s.replace("assert 'CANONICAL_RESTORE834_VERIFIED savedMode=3 savedDay=0 receiptReady=True firstUnityFrameReady=True callerUnchanged=True guarded=True shippingLoad=False' in log",
    "assert re.search(r'CANONICAL_RESTORE834_VERIFIED savedMode='+('2' if mode=='map' else '3')+r' savedDay=\\d+ receiptReady=True firstUnityFrameReady=True callerUnchanged=True guarded=True shippingLoad=False',log)")
s=s.replace("assert int(outcome['before'])==0 and int(outcome['after'])==1 and int(outcome['updates'])>1", "assert int(outcome['before'])>=0 and int(outcome['after'])==int(outcome['before'])+(0 if mode=='map' else 1) and int(outcome['updates'])>1")
s=s.replace("assert mode=='manual' and 'CANONICAL_MANUAL836_TITLE_READY", "assert 'CANONICAL_MANUAL836_TITLE_READY")
s=s.replace("status='PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY';break", "if mode=='map':\n                    assert 'CANONICAL_RESTORE837_MAP_ACTION beforeMode=2 afterMode=3 daysUnchanged=True ordinaryInput=True guarded=True shippingLoad=False' in log\n                    first=re.search(r'CANONICAL_RESTORE837_FIRST_MAP savedMode=2 day=(\\d+) sha256=([0-9a-f]{64}) guarded=True beforeReplacement=True',log);assert first\n                    firstPath=OUT/'Reference/restore837-first-map.rgba';assert firstPath.stat().st_size==1024*576*4 and sha(firstPath)==first[2]\n                    outcome['firstMapSha256']=first[2]\n                status='PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY';break")
s=s.replace("'Actual verified original-save836manualstartup'","'Actual original-save837 '+mode")
s=s.replace('Selected real originalTown05','Selected pinned original Map02 or Town05').replace('Selected guarded originalTown05','Selected guarded original Map02 or Town05')
write('Test-TitleRestore837Map.py',s)
with (OUT/'test-intent-A.json').open('x') as f:json.dump(dict(changed='Core mode/source readiness, explicit Map02 slot/caller/input admission, normal restored Unity action driver; default Town05 regression retained.',
    headless='Exact fresh837 binary: private Map construction/raw receipt/first frame/guards/retirement, Town owned/action regression, source/slot/input caller and boundary guards, normal frame budget/production guard regressions.',
    unity='After headless passes, build once and exact guarded manual startup→Title→Map02→verified first Map frame before replacement→same window/input→authored region/selector→Town/day unchanged/settledframe/retirement. Town05 same binary manual-startup regression once.',
    reuse='Native formats/AE/callback/source initialization/physical owner/receipt/retirement contracts reused within unchanged scope. No new native collection or shipping writer;all strict native/corpus/persistence/performance/manual gates remain.'),f,indent=2);f.write('\n')
print('Prepared837 fresh headless and exact guarded Map/Town tests; runtime source now frozen for verification.')
