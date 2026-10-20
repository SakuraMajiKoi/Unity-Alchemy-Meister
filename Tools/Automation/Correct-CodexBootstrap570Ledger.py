"""Retain the missed ledger mapping and correct the immutable publication."""
from pathlib import Path
import datetime,hashlib,json,subprocess,sys,uuid
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';run=a/'CodexBootstrap570UnityC';out=a/'CodexBootstrap570LedgerCorrection';out.mkdir()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def save(p,x):
    with p.open('x',encoding='utf-8') as f:json.dump(x,f,indent=2);f.write('\n')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def pin(p,scope):return dict(path=p.relative_to(r).as_posix(),sha256=sha(p),scope=scope)
def cmd(args,name,expected=0):
    p=subprocess.run([sys.executable,*map(str,args)],stdout=subprocess.PIPE,stderr=subprocess.PIPE);(out/name).write_bytes(p.stdout+p.stderr)
    if p.returncode!=expected:raise RuntimeError((p.stdout+p.stderr).decode('utf-8',errors='replace'))
    return p.stdout.decode('utf-8')
for name in ['FrameBudgetLedger.json','FrameBudgetLedger.md','Plan.md','ProjectProgress.metadata.json']:(out/(name+'.before')).write_bytes((r/'Doc'/name).read_bytes())
ledger=read(r/'Doc/FrameBudgetLedger.json');assert not any(x['id']=='FB-020' for x in ledger['entries'])
ledger['entries'].append(dict(id='FB-020',status='open',title='Shared bootstrap GAMESTART cross-fade interval above target',where='570C pass937/phase11 GAMESTART0x25cross-fade;18.164ms pass,17.989ms longest displayed interval.',match=dict(driver='unity-canonical-session',phase=11),likelyCause='Unknown. One observed above-target cross-fade interval; source/trace and VM/frame split retained. No inferred relation to BGM start or1.37secondoutlier.',likelySolution='Keep the above-target sample and cross-fade/native timing gate open. Focused shared-clock attribution and production publication work, no full battle interval-tuning loop.',failureIds=[],observations=[]))
(r/'Doc/FrameBudgetLedger.json').write_text(json.dumps(ledger,indent=2)+'\n',encoding='utf-8')
cmd([r/'Tools/Automation/Frame-Budget-Ledger.py','record',run],'ledger-record.txt')
checked=cmd([r/'Tools/Automation/Frame-Budget-Ledger.py','check',run],'ledger-check.txt',1)
assert 'UNLEDGERED' not in checked and 'FAIL 7 issue(s)' in checked
ledger=read(r/'Doc/FrameBudgetLedger.json');rel=run.relative_to(r).as_posix();observed=[o for e in ledger['entries'] for o in e['observations'] if o['run']==rel];assert len(observed)==75
old=a/'CodexBootstrap570Manifest.json';m=read(old);m['status']='FUNCTIONAL_FIRST_BATTLE_OBSERVED_ACCEPTANCE_FAILED_LEDGER_CORRECTED';m['ledgerCorrection']='Original570publication said all75over-target observations ledgered, but its retained ledger-record/check actually mapped74and reported one unledgered phase11cross-fade18.164ms. FB020now records that sample. Original evidence/publication preserved; old response withdrawn through own correction. All75now mapped; seven hard-frame failures remain failed. No runtime/test rerun.'
m['evidence'] += [pin(out/'ledger-record.txt','One missing cross-fade mapping added; original74record preserved.'),pin(out/'ledger-check.txt','Zero unledgered observations, seven unchanged hard-frame failures.'),pin(old,'Historical original570publication, includes corrected all75claim; never rewritten.')]
mp=a/'CodexBootstrap570ManifestR2.json';save(mp,m)
meta=r/'Doc/ProjectProgress.metadata.json';d=read(meta);b=next(x for x in d['boundaries'] if x['id']=='Shared guarded GameSession first-battle570 (Codex cover)');b['manifest']=mp.relative_to(r).as_posix();b['sha256']=sha(mp);b['stages']['acceptance']+='; initial74/75ledger omission corrected with FB020, seven hard failures unchanged';meta.write_text(json.dumps(d,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_bytes().decode();s=s.replace('Manifest:Tools/Artifacts/CombatC3Animated/CodexBootstrap570Manifest.json.','Manifest:Tools/Artifacts/CombatC3Animated/CodexBootstrap570ManifestR2.json. Initial ledger mapping74/75omission corrected withFB020; original publication/failure evidence preserved, all75now mapped and seven hard failures unchanged.');p.write_bytes(s.encode())
request='claude-request-a14fc76794724d6683426940be255cfb'
base=dict(schema=1,author='codex',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id=request,evidence=[pin(mp,m['ledgerCorrection'])])
correction=dict(base,id='codex-resolution-'+uuid.uuid4().hex,kind='resolution',action='correct',targets=['codex-response-16ee1b5f8c6542e1bcd4f3903e3e3765'],supersedes=[],note=m['ledgerCorrection'])
draft=r/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json');save(draft,correction);cmd([r/'Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft],'correction.txt')
replacement=dict(base,id='codex-response-'+uuid.uuid4().hex,kind='response',disposition='partial',answer=m['scope']+' Ledger correction: initial74of75mapped; all75now recorded including FB020cross-fade. Original response withdrawn; all seven hard failures stay failed.',verification_scope='Original frozen570Cfunctional first-battle route and16focused managed/21admission/24save-preflight/selected562regressions. Ledger-only correction, no runtime replay. All75observations mapped; seven33msfailures retained.',unknowns='Same original native/player/Update/OnGUI/window/cursor/audio/persistence/full quarantine/manual gates; recurring SC0000starts and BTLload need focused investigation; native sleep attribution absent, never silently subtract requests to accept failed runs.')
draft=r/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json');save(draft,replacement);cmd([r/'Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft],'replacement.txt')
cmd([r/'Tools/Automation/Update-ProjectProgress.py'],'progress-generate.txt');cmd([r/'Tools/Automation/Update-ProjectProgress.py','--check'],'progress-check.txt')
print('Corrected ledger75/75; all7hard failures retained. Original response withdrawn and replacement published.')
