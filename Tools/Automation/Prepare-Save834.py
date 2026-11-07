"""Freeze verified candidate receipt,pre-1A1pause and normal Unity view replacement as one integration batch."""
from pathlib import Path
import ast,json,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save834';OUT.mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save833.py').read_text().replace('Save833','Save834').replace('BUILT833','BUILT834').replace('frozen833','frozen834');ast.parse(s)
    with (ROOT/f'Tools/Automation/{name}-Save834.py').open('x') as f:f.write(s)
for stem in ('Sys4CanonicalRestoreOutcome834','Sys4Vm.NativeLoadHandoff834','Sys4CanonicalRestoreUnity834','Sys4CanonicalRestoreViewDriver834','Sys4CanonicalFieldDevelopment.Restore834'):
    with (ROOT/f'Ported Game/Assets/Scripts/{stem}.cs.meta').open('x') as f:f.write('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
(OUT/'intent-A.json').write_text(json.dumps(dict(changes='Independent raw saved mode/day witnesses;one-shot thread/epoch/liveness/outcome receipt;explicit verified pre1A1 host pause;default VM/publiccandidate/writeguards unchanged;candidate native framebuffer bound to shared Unity presenter before firstPresent;disabled newview prepared before oldgraphretires;normalUnityUpdate pointer/day/settledframe/retirement driver.',
    risk='Shared VM loop early-hold/additive predispatchpause and blocked-host classification;Unityview stops old input at handoff;activation replaces only matching verified ready candidate;inputbridge uses existing entering-confirm release latch;blank workspace Save/Load listing/commit guard retained. No live physical-window hook in agent test.',
    proof='Frozen834owned receipt/nonmutation/rawalias/thread/changedstate/duplicateclaim/publicsaveguards plus existing genuineTown GameSession action/retirement/defaultpath and ordinary shared host/publication/sourceguard chain. Then actualUnityTitle→verifiedcandidate→oldpause→oldretirement→ordinarynewUnityUpdate/day→settledframe/newretirement.',
    reused='833callback/source/canonical graph/Sound/Timing ownership and independent829DAT mode/day;unchanged830first/settledframe hashes reused if equal. No newnative collection/opcode no-op. Explicit development service replaces entire VM after validation;default1A1 still refused.',
    limits='No shippingactivation/writer/native/wholecorpus/effectiveconfiguration/fullpersistence/2s/33ms/C3 acceptance. R04/R05/L05remain unclosed pending actual integration proof;source edits not yet tested.'),indent=2)+'\n')
print('Prepared834batchedreceipt/pause/Unityhandover tests;build once then exactbinary. No acceptance yet.')
