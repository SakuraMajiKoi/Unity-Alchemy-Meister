"""Publish manual-startup regression/correction evidence; preserve Claude records."""
from pathlib import Path
from datetime import datetime,timezone
import hashlib,json,subprocess,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save836'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
pins=[dict(path=rel,sha256=sha(ROOT/rel),scope='836guarded same-manual-startup reproduction and correction; visible Title/verified originalTown05/day/retirement. Physical manual retest, native/corpus/persistence/writer/performance acceptance remain open.') for rel in (
    'Doc/CanonicalRestoreStartup836.md','Tools/Artifacts/Save836/component-result-A.json','Tools/Artifacts/Save836/manual-startup-verification-A.json','Tools/Artifacts/Save836/user-launcher-check-A.json')]
published=[]
for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
    ident='codex-response-'+uuid.uuid4().hex
    data=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.now(timezone.utc).isoformat(),evidence=pins,request_id=request,
        answer='User835manual launcher black/loadingLabel reproduced. Manual branch returned before existing initialization controller serviced LOGO/OP. Same frozen836A legacy branch remains LOGO@0x318/modal/hostflag0x2000/nohandoff/noTitle; corrected manual branch reaches visible Title, clears initialization, hands input off, then originalSAVE05 verified replacement/real owned-window bind/ordinary normalUnity day0→1/settledTownframe/newgraph retirement pass. Prior835transaction proofs retained within scope; manual-ready claim superseded. Same user command now pins corrected836binary; only --check-only run by agent.',
        verification_scope='Pinned Unity6000.5.8f1 fresh build836A, controlled legacy repro once and corrected guarded same-manual-startup test. Snapshot input traverses production capture/filter; no physical/global input. Safe Title inspected once; finalTown1hash matches prior observation. Unchanged834headlesscore reused by pins/Unity-only scope, no836headlessrerun. FB128–131ledger every complete slow row;1826restoredrows/2slow/0>=33/max19.017ms;startupjournal36.96s/load14.77s/private72.96ms remain unaccepted. One legacy terminationpartial retainedunknown. No protected content/userlog/desktop/originalsavewrite.',
        unknowns='Mandatory physical/persistent manual user retest on corrected launcher remains: Title(~40s),LoadData/firstpageSAVE05(sixthrow)/confirm(~15s),Town0Days→1Day. Checklist112retains136known47scopedDONE89outstanding14blocked5P0;session89start+1newL08-1closedL08integration=89. All other originalprofiles/repeatednativeLoadUI/L3–L6/native/wholecorpus/persistence/writers/2s/C3remainopen;graph22incomplete. Next afterentryconfirmation:representative Map Mode originalsave and ordinaryaction. Whole handoff stays partial.',
        disposition='partial')
    draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+ident+'.json')
    with draft.open('x',encoding='utf-8') as f:json.dump(data,f,indent=2);f.write('\n')
    result=subprocess.run(['C:/Python314/python.exe','-I','-S','-B',str(ROOT/'Doc/AgentCoordination/exchange.py'),'publish','--owner','codex','--record',str(draft)],cwd=ROOT,capture_output=True,timeout=60)
    (OUT/(ident+'.stdout.log')).write_bytes(result.stdout);(OUT/(ident+'.stderr.log')).write_bytes(result.stderr)
    assert result.returncode==0,result.stdout.decode(errors='replace')+result.stderr.decode(errors='replace')
    published.append(ident)
with (OUT/'exchange-publication-A.json').open('x') as f:json.dump(dict(status='PUBLISHED_SCOPED_PARTIAL',responses=published),f,indent=2);f.write('\n')
print('Published836manualstartup correction/mandatoryretest partialresponses; Claude records unchanged.')
