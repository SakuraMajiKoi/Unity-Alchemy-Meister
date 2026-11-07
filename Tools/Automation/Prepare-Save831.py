"""Freeze the next private GameSession join boundary and its focused regression scope."""
from pathlib import Path
import ast,json,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save831';OUT.mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save830.py').read_text().replace('Save830','Save831').replace('BUILT830','BUILT831').replace('frozen830','frozen831')
    if name=='Verify':
        old="[('townAction829','--restore-town-action829'),('plainTown','--restore-town-frame824')]"
        assert old in s;s=s.replace(old,"[('townGame831','--restore-town-game831'),('townAction829','--restore-town-action829'),('normalHost','--canonical-budget562-regression'),('publication','--canonical-publication575'),('guard','--canonical-guard567')]")
    ast.parse(s)
    with (ROOT/f'Tools/Automation/{name}-Save831.py').open('x',encoding='utf-8') as f:f.write(s)
p=ROOT/'Ported Game/Assets/Scripts/Sys4CanonicalRestoreGame831.cs.meta'
with p.open('x') as f:f.write('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
s=(ROOT/'Tools/Automation/Test-TitleRestore830Action.py').read_text()
s=s.replace("cmd.append('--canonical-title-restore829-test')","cmd.append('--canonical-title-restore829-test')\ncmd.append('--canonical-title-restore831-test')")
needle="                    if 'callerUnchanged=True privateOwnersRetired=True guarded=True shippingLoad=False' not in log:"
assert needle in s
s=s.replace(needle,r'''                    game=re.search(r'CANONICAL_RESTORE831_GAME inputOrdinals=(\d+) continuations=(\d+) sameVm=True gameBacked=True interactive=True callerUnchanged=True guarded=True adoption=False shippingLoad=False',log)
                    if game is None or int(game[1])<=0 or 'CANONICAL_RESTORE831_RETIRED gameEnded=True guarded=True adoption=False shippingLoad=False' not in log:
                        status='FAIL_RESTORED_GAMESESSION_JOIN';break
                    boundary['game831']=dict(inputOrdinals=int(game[1]),continuations=int(game[2]),sameVm=True,gameBacked=True,interactive=True,retired=True)
'''+needle)
ast.parse(s)
with (ROOT/'Tools/Automation/Test-TitleRestore831Game.py').open('x',encoding='utf-8') as f:f.write(s)
(OUT/'intent-A.json').write_text(json.dumps(dict(changed='Private optional fresh GameSession created before restore clock/input/audio closures;join same verified owner at first Town C8,then ordinary Tick/Present/input epoch/day action/retirement. Default public candidate guard and all writers unchanged.',
    affected='Private restore action input/cadence/ordinal/lifetime;GameSession body unchanged. New synthetic-caller genuineTown forced one-instruction budget check and normal canonical host/publication/guard regression chain. Existing private default Town action rechecked on same binary.',
    exactRoute='New--restore-town-game831 prepares GameSession before factory,joins first.Owner then Tick/Present/day action;actualUnity831flag traverses same path from real Title caller.',
    reused='830source/callback/first-frame/settled-witness proof and independent numeric mode/day expectation. Recheck interaction/rendered output because Tick now consumes input each new host pass and increments journal ordinals.',
    limits='Private diagnostic only;no activeTitle replacement/normalUnityUpdate/native/persistence/2s/33ms acceptance. No newnativecollection. All provenance/safety/quarantine retained.'),indent=2)+'\n')
print('Prepared831privateGameSessionjoin/forcedbudget+defaultaction+ordinaryhost/publication/guard stages;build once then exactbinary.')
