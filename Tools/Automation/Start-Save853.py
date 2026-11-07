"""Correct a global-counter oracle;retain native old-channel retirement and no-rebuild gate."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save853';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
p=ROOT/'Ported Game/Assets/Scripts/Sys4NativeSoundBankProtocol.cs';worker=ROOT/'Ported Game/Assets/Scripts/Sys4NativeOggCodecWorker.cs';reads=ROOT/'Tools/Artifacts/Save852/VerifiedA/map837/restore-map850-reads.json'
with (OUT/'codec-oracle-correction-A.json').open('x',encoding='utf-8') as f:
    json.dump(dict(observation='852ordinaryMap→Town settles with zeroVFSreads and a completed candidate consumed. Testthenrequires every SoundLoadglobalcodecExchangeCountdelta==0;that is not a per-new-decoder reconstruction counter.',
       evidence=[dict(path=x.relative_to(ROOT).as_posix(),sha256=sha(x)) for x in (p,worker,reads)],
       contract='SoundBankProtocol.LoadCore first destroys the previous channel under its gate. Sys4NativeOggCodecWorker.ExchangeCount is process-wide/anythread. Legitimate olddecoder cleanup/notification may contribute;zero is not an admissible native retirement requirement.',
       correction='Keep zeroVFSreads and require actual owned Streams.Adopted increase plus Streams.Rebuilt unchanged,as existing CanonicalLoopMusic571 real multiple-start tests do. Export both before/after counts and complete Outcomes evenonfailure. Do not skip/delay oldretirement or suppress any33msframe.'),f,indent=2);f.write('\n')
p=ROOT/'Tools/Probes/CombatBoundaryProbe/RestoreMap837Tests.cs';q=OUT/'Before'/p.relative_to(ROOT);q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(p.read_bytes())
for old,new in [('Build-Save852.py','Build-Save853.py'),('Verify-Save852.py','Verify-Save853.py'),('Test-TitleRestore852Map.py','Test-TitleRestore853Map.py'),('Preview-Save852.py','Preview-Save853.py'),('Adopt-Save852.py','Adopt-Save853.py'),('Launch-Save852.py','Launch-Save853.py')]:
    s=(ROOT/'Tools/Automation'/old).read_text().replace('Save852','Save853').replace('CodexLoad852','CodexLoad853').replace('BUILT852','BUILT853').replace('PASS852','PASS853').replace('frozen852','frozen853').replace('original-save852','original-save853').replace('ADOPTED_SELECTED852','ADOPTED_SELECTED853')
    with (ROOT/'Tools/Automation'/new).open('x',encoding='utf-8') as f:f.write(s)
s=(ROOT/'Tools/Automation/Ledger-Save852.py').read_text().replace('Save852/BudgetA','Save853/BudgetA').replace("milestone='852'","milestone='853'").replace("['850','851','852']","['850','851','852','853']").replace('CodexLoad852','CodexLoad853')
with (ROOT/'Tools/Automation/Ledger-Save853.py').open('x',encoding='utf-8') as f:f.write(s)
d=json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text());assert d['document_version']==123;d['document_version']=124
for r in d['requirements']:
    if r['id']=='A23':
        r['evidence'].append('Tools/Artifacts/Save853/codec-oracle-correction-A.json');r['stages']['component']+=';852fullaction settles/noVFSreads;globalcodecExchangeszeroassert incorrectly includes nativeoldchannel destruction.853keepszeroIO and directpreparedadoption/no-rebuildcounter gate,exporting completeoutcomes;no nativecleanup bypass.'
d['critical_path']['first_concrete_failure']='852settles/no actionIO;remainingassert used globalcodecExchanges as per-new-decoder counter.853uses actual ownedStreams.Adopted/Rebuilt and preserves nativeoldretirement/33msgate.'
d['session_status']='ACTIVE853:143known47DONE96outstanding14blocked;89start+7new-0closed=96.852no actionIO;correctedcodec oracle pendingfresh853fullchain/Unity33ms. No userprofile adopted;graphincomplete.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n')
print('Retained852noIO/globalcounteroracle failure;prepared853directadoption/no-rebuild verification/checklist124.')
