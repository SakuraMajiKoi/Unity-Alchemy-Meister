"""Freeze the selected restored graph/Sound/Timing ownership join and focused failure guards."""
from pathlib import Path
import ast,json,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save832';OUT.mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save831.py').read_text().replace('Save831','Save832').replace('BUILT831','BUILT832').replace('frozen831','frozen832')
    if name=='Verify':
        old="[('townGame831','--restore-town-game831'),('townAction829','--restore-town-action829'),('normalHost','--canonical-budget562-regression'),('publication','--canonical-publication575'),('guard','--canonical-guard567')]"
        assert old in s;s=s.replace(old,"[('retirement832','--restore-retirement832'),('owned832','--restore-owned832'),('townGame831','--restore-town-game831'),('normalHost','--canonical-budget562-regression'),('publication','--canonical-publication575'),('guard','--canonical-guard567')]")
    ast.parse(s)
    with (ROOT/f'Tools/Automation/{name}-Save832.py').open('x',encoding='utf-8') as f:f.write(s)
for stem in ('Sys4CanonicalRestoreClient832','Sys4CanonicalFieldDevelopment.Restore832'):
    with (ROOT/f'Ported Game/Assets/Scripts/{stem}.cs.meta').open('x') as f:f.write('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
s=(ROOT/'Tools/Automation/Test-TitleRestore831Game.py').read_text()
s=s.replace("cmd.append('--canonical-title-restore831-test')","cmd.append('--canonical-title-restore831-test')\ncmd.append('--canonical-title-restore832-test')")
start=s.index('                    joined=re.search(');end=s.index('                    first=re.search(',start)
s=s[:start]+r'''                    joined=re.search(r'CANONICAL_RESTORE832_READY executed=(\d+) savedDay=(-?\d+) sameVm=True allHostsOwned=True guarded=True adoption=False shippingLoad=False',log)
                    if joined is None or int(joined[1])!=304123 or int(joined[2])!=0:
                        status='FAIL_OWNED_RESTORE_BOUNDARY';break
                    boundary['restore832']=dict(executed=int(joined[1]),savedDay=int(joined[2]),sameVm=True,allHostsOwned=True)
'''+s[end:]
s=s.replace('CANONICAL_RESTORE831_RETIRED gameEnded=True guarded=True adoption=False shippingLoad=False','CANONICAL_RESTORE832_RETIRED gameEnded=True soundRetired=True timingRetired=True stages=session,sound,timing guarded=True adoption=False shippingLoad=False')
ast.parse(s)
with (ROOT/'Tools/Automation/Test-TitleRestore832Owned.py').open('x',encoding='utf-8') as f:f.write(s)
(OUT/'intent-A.json').write_text(json.dumps(dict(changed='Selected private restore client owns fresh GameSession before clock/input/audio construction,prepared graph,physical Sound and raw Timing. First private owner receives composite retirement delegate;normal GameSession End retires session→Sound→Timing. Constructor cleanup failures retain owner/dependencies without retry;all publiccandidate/write/Titleadoption guards retained.',
    risk='Shared probe/owner optional retirement delegate;new lifetime failure/reentry/partial-construction retention;new actualTitle factory branch. Existing default owner delegate path still tested on frozenbinary.',
    tests='Pure retirement success/everymemberfailure/reentry/priorfailure+noretry;genuineTown owned graph+forcedbudget/clockordinal/day/settledframe/physicalretirement;defaultGameSession path;existing ordinary host/publication/sourceguards. ActualUnity832Title→ownedfactory→GameSessionday→settledframe→orderedallhostretirement.',
    extra='Fix831unmeasuredforced-budgetpreflight instrumentation in changedtest;retain completepasscount/max/first64/every>16.67/final. No repeatedunchanged831run. No newnativecollection.',
    limits='No normalUnityUpdate/activeTitleadoption/fullruntimevalidator/wholecorpus/native/persistence/2s/33ms acceptance. Read-only originalfixtures and quarantine/no focus/globalinput/desktop.'),indent=2)+'\n')
print('Prepared832compositeownership/failureguards and actualTitlefactory verification;build once then exactbinary.')
