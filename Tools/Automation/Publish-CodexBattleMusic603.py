"""Publish one configured, scoped managed controller boundary to the exchange.
Fresh output only. Do not rerun after partial completion; recover the exact stage.
"""
from pathlib import Path
import datetime,hashlib,json,subprocess,sys,uuid
r=Path.cwd();config=r/sys.argv[1]
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(p,x):
    with p.open('x',encoding='utf-8') as f:json.dump(x,f,indent=2,ensure_ascii=False);f.write('\n')
c=read(config);a=r/'Tools/Artifacts/CombatC3Animated';run=a/c['run'];out=a/c['publication'];scope=c['scope'];assert not out.exists()
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=sha(p),scope=scope)
def cmd(args,name):
    p=subprocess.run([sys.executable,*map(str,args)],capture_output=True)
    with (out/name).open('xb') as f:f.write(p.stdout+p.stderr)
    if p.returncode:raise RuntimeError((p.stdout+p.stderr).decode(errors='replace'))
assert read(run/'execution.json')['status']=='FAIL'
assert [x['exit'] for x in read(run/'execution.json')['stages']]==[0,0,0,0,1]
assert read(run/'remaining-regression.json')['status']=='PASS' and read(run/'remaining-regression.json')['sourcePinsStable']
assert sha(run/'Build/CombatBoundaryProbe.dll')==read(run/'remaining-regression.json')['assemblySha256']
for name,count in c['checks'].items():
    x=read(run/'Result'/name);assert x['status']=='PASS' and x['checks']==count
assert all((r/p).is_file() for p in c['evidence'])
assert (r/'Doc/Plan.md').read_text(encoding='utf-8').count('Remaining gates, in dependency order:')==1
read(r/'Doc/ProjectProgress.metadata.json')
assert all(sha(r/x['path'])==x['sha256'] for x in read(run/'intent.json')['sources'])
out.mkdir()
snap=[]
for x in read(run/'intent.json')['sources']:
    p=r/x['path']
    if sha(p)!=x['sha256']:
        # Explicit immutable fallback only: preserve the exact test source if a
        # later independent source edit preceded publication. Never reattribute.
        p=r/c.get('sourceFallbacks',{})[x['path']]
    assert sha(p)==x['sha256'];q=out/'Sources'/x['path'];q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(p.read_bytes());snap.append(pin(q))
evidence=[config,Path(__file__).resolve(),run/'intent.json',run/'execution.json',run/'regression.stdout.log',*[run/'Result'/name for name in c['checks']],*[r/p for p in c['evidence']]]
mp=a/c['manifest'];save(mp,dict(schema=1,status='SCOPED_SHARED_MUSIC_COMPOSITION_PASS',scope=scope,c3='OPEN',c4='GATED',sourceSnapshots=snap,evidence=[pin(p) for p in evidence],nativeOpcodePromotion=False,actualNewPlayerRoute=False,unknowns=c['unknowns'],retainedFailures=[pin(run/'execution.json'),pin(run/'runner-failure-event.json')]))
for name in ['Plan.md','ProjectProgress.metadata.json']:(out/(name+'.before')).write_bytes((r/'Doc'/name).read_bytes())
p=r/'Doc/Plan.md';s=p.read_bytes().decode();nl='\r\n' if '\r\n' in s else '\n';marker='Remaining gates, in dependency order:';assert s.count(marker)==1;s=s.replace(marker,'Progress'+c['number']+': '+scope+' Manifest:'+mp.relative_to(r).as_posix()+'.'+nl*2+marker);start=s.index('Next actionable step:');end=s.index(nl,start);s=s[:start]+'Next actionable step: '+c['next']+s[end:];p.write_bytes(s.encode())
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);m['boundaries'].append(dict(id=c['title'],manifest=mp.relative_to(r).as_posix(),sha256=sha(mp),scope=scope,stages=c['stages'],blockers='; '.join(c['unknowns'])));p.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
record=dict(schema=1,id='codex-response-'+uuid.uuid4().hex,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id='claude-request-a14fc76794724d6683426940be255cfb',disposition='partial',answer=scope,verification_scope=c['verification'],unknowns='; '.join(c['unknowns']),evidence=[pin(mp)])
draft=r/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json');save(draft,record);cmd([r/'Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',draft],'exchange.txt');cmd([r/'Tools/Automation/Update-ProjectProgress.py'],'progress-generate.txt');cmd([r/'Tools/Automation/Update-ProjectProgress.py','--check'],'progress-check.txt');print(json.dumps(dict(status='PASS_SCOPED',manifest=mp.relative_to(r).as_posix())))
