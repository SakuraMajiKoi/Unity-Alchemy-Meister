"""Exercise one ordinary authored input/state/frame transition after private original-save restoration."""
from pathlib import Path
import json,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save829';OUT.mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save828.py').read_text().replace('Save828','Save829').replace('BUILT828','BUILT829').replace('frozen828','frozen829')
    if name=='Verify':
        old="[('frame824','--restore-frame824'),('townFrame824','--restore-town-frame824'),('normalHost','--canonical-budget562-regression'),('publication','--canonical-publication575'),('refusal798','--restore-preload-refusal798'),('guard','--canonical-guard567')]"
        assert old in s;s=s.replace(old,"[('townAction829','--restore-town-action829'),('plainTown','--restore-town-frame824')]")
    with (ROOT/f'Tools/Automation/{name}-Save829.py').open('x',encoding='utf-8') as f:f.write(s)
with (ROOT/'Ported Game/Assets/Scripts/Sys4CanonicalRestoreAction829.cs.meta').open('x') as f:f.write('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
(OUT/'intent-A.json').write_text(json.dumps(dict(changes=['Input-only private Town one-day action using exact existing Workshop674hit-table/RouteTableClick contract;expect+1elapsedday and newTownnativeframe after release',
    'Explicit next native framebuffer witness after previous successful publication; no native/gameplay state injection',
    'Actual Unity action opt-in829 flag; initialization-reset count logged before ordinary frames instead of guessing post-action totals'],
    provenance='Doc/WorkshopMode674.md plus effectiveTOWNhasha1e9acb0fdb07b5bc9bd1b1b3fdfed967eb6cf2e1b42f3253cc528fde6412c0e; Point uses actual initialized local geometry/native108read+12Ehit before press/release',
    tests='Affected genuineTownaction and unchanged no-action profile on one frozen DLL; reuse828ordinary shared-host/publication/refusal/guard chain because no ordinary interpreter/owner change. ActualUnityaction after components pass.',
    limits='Private isolated opt-in;publiccandidate/adoption/allwritersdisabled. L2notclaimed beforeactualsame-ownerinput/state/frame proof. All original/quarantine/focus/input/failure/performance gates retained.'),indent=2)+'\n')
print('Prepared829 ordinary one-day input/outcome; no save writes or active-session replacement.')
