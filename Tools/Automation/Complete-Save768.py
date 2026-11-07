"""Close only X11 at its unchanged integration target; retain the incomplete graph."""
from pathlib import Path
import json,hashlib,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save768';read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
review=read(OUT/'component-review-A.json');assert review['checks']==873317 and review['status']=='PASS_SCOPED_SHARED_TEXT_INTEGRATION'
intent=read(OUT/'HeadlessB/intent.json')
for pin in intent['sources']+intent['fixtures']:assert sha(ROOT/pin['path'])==pin['sha256']
p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);before=read(OUT/'Before/Doc/SaveLoadChecklist.json');assert d==before and d['document_version']==81
d['document_version']=82;d['session']='20261027-768'
for r in d['requirements']:
    if r['id'] in ('X11','M09','X06','L02','R02','R04'):
        r['stages']['component']+=';768frozenB873317checks incl1763new/allfoursharedstring sets/exactbytes/private-use literal/budget/thread/copy and12Workshopplannerregressions. Afixturecompiletypingfailurepreserved;freshBcorrectsnullarraytypeonly.'
        r['stages']['integration']+=';exact768AguardedUnity460sharedtextinputs/24newvocabentriesbeforeframes;priorSAVE204650Cpasses,actualTitleslot5/privatecandidate125251ints460strings/read-textindependent/zeroresources/12callbackinstructions/B7@228andouter1A1@2D28refusal;observedcallerunchanged/privateownersretired. No fullnative/sharedlifecycle/resumedgameplay/adoption grant.'
        if 'Doc/NativeSharedText768.md' not in r['evidence']:r['evidence'].append('Doc/NativeSharedText768.md')
    if r['id']=='X11':
        assert r['target_level']=='integration' and r['state']=='unfinished';r['state']='done'
        r['stages']['implementation']='Implemented:idle/thread-owned immutable actualcanonical shared-string capture feeds existing direct planner before glyph/profile sealing;actual private-use marker stays literal;no map/global mutation or alternate renderer.'
        r['stages']['integration']+=';DONE at originalintegrationtarget:shared-labelpreparedvocabulary/glyph-owner dependency only. Fullnativefont/204fidelity,restoredframe/pixels/gameplay remain X06/X09/V10/E requirements;notclosedbythisrow.'
    if r['id'] in ('E02','E03','E05'):
        r['stages']['integration']+=';768FB0971461complete/7slow/3>=33/max94.133ms/0partial;35797.0132mssetup/347.4198msprivateintervalnotfullreadiness;no2s/33msacceptance.'
d['session_status']='GoalACTIVE;768closesonlyX11originalintegrationtarget afterfourauthenticstring sets/873317componentchecks/freshUnity/exactguardedTitle-slot5privateprefix.129known/40scopedDONE/89outstanding/15blocked;90start+0new-1closed=89. Fullgraphstillnotaudited. M09/sharedlifecycle/otherowners/adoption/writing/gameplay/performance retained. Internal768A/user709C;shippingload/write/adoptiondisabled. Continuebatchedinvestigation,notroutinefinalstop.'
p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
binding=OUT/'managed-owner-binding-A.json';create(binding,dict(scope=review['acceptance'],limits=review['limits'],headlessAssemblySha256=review['headlessAssemblySha256'],unityAssemblySha256=review['unityAssemblySha256'],markers=review['markers'],sourcePins=[pin for pin in intent['sources'] if pin['path'] in ('Ported Game/Assets/Scripts/Sys4CanonicalDirectText.cs','Ported Game/Assets/Scripts/Sys4Vm.NativeSharedStartup767.cs','Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.cs')]))
print('Prepared82:129known40scopedDONE89outstanding/15blocked;X11integrationonly closed,0new. GoalACTIVE;fullgraphaudit continues. Render/check then seal.')
