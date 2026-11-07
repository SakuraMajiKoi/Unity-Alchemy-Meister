"""Publish one whole-catalog Room milestone after exact guarded player proof."""
from pathlib import Path
import datetime, hashlib, json, re, runpy, subprocess, sys, uuid

r = Path.cwd()
tag = sys.argv[1] if len(sys.argv) == 2 else 'I'
assert re.fullmatch('[A-Z]', tag)
a = r/'Tools/Artifacts/Collection704'
b = r/('Tools/Artifacts/Frontend576/CodexCollection704'+tag)
read = lambda p: json.loads(p.read_text(encoding='utf-8'))
sha = lambda p: hashlib.sha256(p.read_bytes()).hexdigest()
def pin(p): return dict(path=p.relative_to(r).as_posix(), sha256=sha(p))
def create(p, d):
    with p.open('x', encoding='utf-8') as f: json.dump(d, f, indent=2)
def write(p, d): p.write_text(json.dumps(d, indent=2)+'\n', encoding='utf-8')

assert not (a/'finalized.json').exists()
identity = read(b/'execution.json')
assert identity['status'] == 'PASS' and not identity['violations']
stages = read(a/('Acceptance'+tag)/'stages.json')
assert len(stages) == 6 and all(s['exit'] == 0 for s in stages)
runs = {k:'Tools/Artifacts/Frontend576/CodexCollection704Player'+label+tag for k, label in [
    ('repeatRun','Catalog'), ('galleryRun','Clothing'), ('musicRun','Music'),
    ('appendixRun','Appendix'), ('titleRun','Title'), ('extraRun','Extra')]}
for key, path in runs.items():
    e, i = read(r/path/'execution.json'), read(r/path/'intent.json')
    assert e['status'] == 'PASS' and e['ownedProcessRetired'] and not e['changedPins']
    assert '--user-room-presentation700' not in i['command']
    assert all(i['buildIdentity'][k] == identity[k] for k in ('assemblySha256','executableSha256'))
    if key != 'extraRun':
        assert e['frames'] and all(Path(f['path']).name == 'title688.png' and f['sha256'] == 'b382f3e1fc0c225782042aceeb5965521f7a4ff656c56ea3d97dcb85431d8dd0' for f in e['frames'])
for p in read(b/'intent.json')['sources']: assert sha(r/p['path']) == p['sha256']
for name, count in [('catalog-policy.json',530), ('prepared-music-policy.json',10), ('user-profile-policy.json',22), ('replay-policy.json',11)]:
    assert read(a/'PolicyI'/name)['checks'] == count
catalog = read(a/'CatalogA/catalog-control.json')['roots']
assert len(catalog) == 52 and not any(x.get('blocked') or x.get('excluded') for x in catalog)
events = (r/runs['repeatRun']/'Reference/replay704-events.txt').read_text(encoding='utf-8')
expected = [format(x['id'],'X') for x in catalog]
assert re.findall(r'registered entry yielded before first opcode PASS root=([0-9A-F]+)', events) == expected+[expected[0]]
assert events.count('first native message ID-only/black publication/voice PASS') == 53
assert 'complete catalog plus first-entry repeat held skip/release/Confirm clean ROOM return PASS' in events
clothing = (r/runs['galleryRun']/'Reference/gallery695-events.txt').read_text(encoding='utf-8')
outfits = re.findall(r'Clothing704 native selected item=([0-9]+)', clothing)
assert len(outfits) == 24 and len(set(outfits)) == 24
assert 'all eligible outfits native selection/obtained restore/16-category cycle PASS outfits=24 categories=16' in clothing
assert 'Gallery695 authored right cancel clean ROOM return PASS' in clothing
assert read(a/'GalleryMetadataH/gallery-catalog.json')['cells'] == 1122
assert read(a/'GalleryMetadataH/gallery-catalog.json')['selectable'] == 1122

old = {x['path']:x['sha256'] for x in read(r/'Tools/Artifacts/Frontend576/CodexReplay703B/intent.json')['sources']}
new = {x['path']:x['sha256'] for x in read(b/'intent.json')['sources']}
changed = [p for p in new if new[p] != old.get(p)]
expected_names = ['Sys4CanonicalRegisteredSources.cs','Sys4CanonicalReplayPlayback698.cs','Sys4CanonicalFieldDevelopment.cs',
    'Sys4NativeAdvText.cs','Sys4Vm.ReplayPresentation698.cs','Sys4CanonicalGallerySources693.cs','Sys4CanonicalGallery693.cs',
    'CanonicalGallery695.cs','Sys4DevelopmentGalleryClothing704.cs','Sys4ReplayAdmission704.cs','CanonicalReplay704.cs','CanonicalGalleryClothing704.cs']
assert sorted(Path(p).name for p in changed) == sorted(expected_names) and not set(old)-set(new)
tail = '    internal static Sys4CanonicalRegisteredSources Read('
assert (r/'Ported Game/Assets/Scripts/Sys4CanonicalRegisteredSources.cs').read_text().split(tail,1)[1] == (a/'Sys4CanonicalRegisteredSources.cs.before').read_text().split(tail,1)[1]
guards = []
for name in ['Sys4CanonicalScenarioSourceGuard.cs','Sys4UserRoomPresentation700.cs','Sys4CanonicalReplay696.cs',
             'Sys4NativeImagePreparation701.cs','Sys4Vm.NativeSurfaces.cs','Sys4CanonicalBootstrapClient.cs']:
    p = r/'Ported Game/Assets/Scripts'/name
    assert sha(p) == old[p.relative_to(r).as_posix()]
    guards.append(pin(p))
create(a/'source-audit.json', dict(status='PASS_SCOPED', changed=changed, unchangedGuardOwners=guards,
    generalRegisteredGuardTailUnchanged=True, scope='Full52 exact-hash/author-cell live HMODE capability; general source guards unchanged. Ruby is omitted only by opaque projection; native empty-reading refusal unchanged. Gallery obtained markers are in-memory Room-development-only, derived by exact type/character whitelist; no inventory/enhancement/disk writes.'))

ledger = (r/'Tools/Automation/Ledger-CodexRoom693.py').read_text().replace('693','704').replace('FB-058','FB-069').replace('CodexRoom704Player','CodexCollection704Player').replace('Tools/Artifacts/Room704','Tools/Artifacts/Collection704')
exec(compile(ledger,'LedgerCollection704','exec'), {})
h = runpy.run_path(str(r/'Tools/Automation/Workflow-Hygiene.py'))
reg = h['load'](r,'Doc/WorkflowFailures.json')
setups = []
for p in sorted((r/'Tools/Artifacts/Frontend576').glob('CodexCollection704Player*/Player.log')):
    for ms in re.findall(r'CANONICAL_FIELD_DEVELOPMENT_PREPARED setupMs=([0-9.]+)',p.read_text(encoding='utf-8',errors='replace')):
        setups.append(dict(run=p.parent.relative_to(r).as_posix(),setupMs=float(ms)))
assert setups and max(x['setupMs'] for x in setups) > 2000
create(a/'loading-observations.json', dict(status='FAIL_2S_CEILING',setups=setups,scope='Setup counters only, not full launch/action-to-control latency. Loading prerequisite remains unmet; no playtester.'))
sig = 'Collection704 setup/loading remains above2s; end-to-end loading acceptance open'
h['record_failure'](r,dict(test='Collection704-loading',subsystem='Collection704',build=b.name,classification='observed-failure',normalized_signature=sig,raw_signature=sig,evidence=pin(a/'loading-observations.json')),reg)
h['save'](r,'Doc/WorkflowFailures.json',reg)
fail = {k:v for k,v in reg['entries'].items() if v['subsystem'] in ('Collection704','Room704')}
create(a/'complete-failure-snapshot.json',fail)
entry = next(x for x in read(r/'Doc/FrameBudgetLedger.json')['entries'] if x['id']=='FB-069')
create(a/'performance-summary.json',dict(status='OPEN_HARD_33MS',observations=entry['observations'],scope='Every complete measured >16.67ms row retained, including failures. Hard33ms/native/C3 remain open.'))

pins = [pin(p) for p in [b/'execution.json',b/'intent.json',a/'source-audit.json',a/'PolicyI/catalog-policy.json',a/'CatalogA/catalog-control.json',a/('acceptance-plan'+tag+'.json'),a/('Acceptance'+tag)/'stages.json'] + [r/path/n for path in runs.values() for n in ('execution.json','intent.json')]]
create(a/'adopted-room.json',dict(build=b.relative_to(r).as_posix(),**runs,pins=pins))
launcher = r/'Tools/Automation/Launch-Collection704.py'
assert not launcher.exists()
ls = (r/'Tools/Automation/Launch-CodexRoom703.py').read_text().replace('Room703','Collection704').replace('exact703','exact704')
ls = ls.replace('Only reviewed first-category Replay slots1..3; other registered roots and shipping persistence remain refused.','All52 reviewed Replay roots and all24 live Gallery clothing choices; shipping persistence remains refused.')
ls = ls.replace('Test the first category Replay previews1,2,3; other Replay entries remain unsupported.','Test later-page/category Replay entries and the Gallery clothing choices.')
launcher.write_text(ls,encoding='utf-8')
wrapper = r/'Play Eushully Room Development.cmd'
with (a/'prior-room-wrapper.cmd').open('xb') as f: f.write(wrapper.read_bytes())
assert b'Launch-CodexRoom703.py' in wrapper.read_bytes()
wrapper.write_bytes(wrapper.read_bytes().replace(b'Launch-CodexRoom703.py',b'Launch-Collection704.py'))
checks = []
for cmd in [['C:/Python314/python.exe','-I','-S','-B','-X','utf8',str(launcher),'--check-only'], 'C:\\Windows\\System32\\cmd.exe /d /s /c ""Play Eushully Room Development.cmd" --check-only"']:
    x = subprocess.run(cmd,cwd=r,capture_output=True,timeout=60)
    checks.append(dict(command=cmd,exit=x.returncode,stdout=x.stdout.decode('utf-8',errors='replace'),stderr=x.stderr.decode('utf-8',errors='replace')))
    assert x.returncode == 0, checks[-1]
create(a/'launcher-check.json',dict(status='PASS',checks=checks,scope='Python and familiar CMD check-only, no unguarded process launched.'))

scope = 'All52 reviewed Replay roots plus repeat and all24 live Gallery clothing choices across16categories verified with native input, skip/release/Confirm, clean returns and quarantine.1122 ordinary CG cells are metadata-available.573 focused checks and six exact-binary guarded routes PASS. Shipping saves/native/C3/hard33ms/loading2s remain open.'
user = 'User test MUST: close old player, run Play Eushully Room Development.cmd. Try a later Replay page and another category, finish/re-enter/return, then switch the Gallery clothing choices for the three supported characters. One combined presentation check; no need to replay all52 manually. No protected screenshots, dialogue or audio requested.'
next_step = 'Next actionable step: after combined presentation confirmation, audit and implement Enhance/Clothing in Workshop Mode as one bounded interaction batch; then Save/Load, completeness, loading2s and efficient agent interface.'
with (r/'Doc/EushullyRoom704.md').open('a',encoding='utf-8') as f:
    f.write('\n## Verified'+b.name+'\n\n'+scope+'\n\nAssembly '+identity['assemblySha256']+'. '+', '.join(k+' '+format(read(r/path/'execution.json')['seconds'],'.2f')+'s PASS' for k,path in runs.items())+'. All owned acceptance players retired, pins unchanged, protected exports absent. Source guard tail unchanged. All failures/slow rows FB-069 retained, including restricted context/build/fixture errors. Static21 compatible items did not establish full live mounted state;24 is the actual verified live wardrobe denominator. Native empty-ruby behavior stays unrecovered/refused; opaque projection intentionally omits ruby.\n\n'+user+'\n\n'+next_step+'\n')
paths = [r/'Doc/EushullyRoom704.md',a/'adopted-room.json',a/'source-audit.json',a/'launcher-check.json',a/'CatalogA/catalog-control.json',a/'GalleryMetadataH/gallery-catalog.json',a/'PolicyI/catalog-policy.json',a/'complete-failure-snapshot.json',a/'performance-summary.json',a/'loading-observations.json',a/'delegation-final.json',a/'clothing-review.json']
create(a/'finalized.json',dict(status='PASS_SCOPED',scope=scope,build=b.relative_to(r).as_posix(),pins=[pin(p) for p in paths]))
summary = 'Codex704 (2026-10-24): user confirms703B and requests whole-catalog work. '+scope+' Room launcher adopts'+b.name+' after Python/CMD check-only. Gallery wardrobe uses source-derived session-local obtained markers only; no inventory/enhancement/disk changes. User combined presentation test MUST; agents always guarded. '+next_step+' See Doc/EushullyRoom704.md. One fresh-context explicitly requested/observed Luna Medium read-only audit; first recommendation rejected/withdrawn, primary recovered actual clothing owner; model/cached-input metrics retained without cost/savings claim. Dirty work/Claude records preserved.'
for path, text in [('Doc/Plan.md',summary),('Doc/Game Systems/ResearchIndex.md','[Collection704 whole catalog and Gallery wardrobe](../EushullyRoom704.md): '+scope+' Combined normal presentation user check MUST; Enhance/Clothing follows.')]:
    p=r/path;s=p.read_text(encoding='utf-8');p.write_text(s.split('\n',1)[0]+'\n\n'+text+'\n\n'+s.split('\n',1)[1].lstrip(),encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';d=read(p)
for row in d['boundaries']:
    if row['id']=='Replay703 three reviewed exact-hash roots':
        row['stages']['acceptance']='User confirms703B three roots;704 verifies entire guarded catalog, pending normal whole-catalog presentation check.'
        row['blockers']='Superseded by full704 capability; normal new-root/wardrobe check and native/performance/loading acceptance separate.'
d['boundaries'].append(dict(id='Collection704 full Replay catalog and Gallery wardrobe',manifest='Tools/Artifacts/Collection704/finalized.json',sha256=sha(a/'finalized.json'),scope=scope,stages=dict(native='Existing source/CGMODE/HMODE evidence reused; no native promotion',oracle='Numeric metadata/source/guard contracts; protected presentation not inspected',managed='573 scoped checks PASS',unity='Six exact-binary routes PASS;53 Replay visits and24 clothing selections',production='Manual Room launcher command-only validation PASS',acceptance='Combined normal presentation User test MUST; native/loading2s/hard33ms/C3 open'),blockers='Normal presentation, Enhance/Clothing, Save/Load/completeness/loading2s/interface before background playtester.'))
proofs=[(a/'PolicyI'/n,n) for n in ('catalog-policy.json','prepared-music-policy.json','user-profile-policy.json','replay-policy.json')]+[(a/'source-audit.json','Guard/source audit'),(a/'launcher-check.json','Manual command-only admission')]+[(r/path/'execution.json',key) for key,path in runs.items()]
for p,category in proofs: d['test_evidence'].append(dict(**pin(p),category=category,scope=scope))
d['decisions']+=' User2026-10-24 requests full52 Replay/1122CG/wardrobe batch, no piecemeal entry unlocks.704 verifies all reviewed roots and24 live outfits; no new shipping save or performance acceptance.'
write(r/'Doc/ProjectProgress.metadata.json',d)
sources=[r/p for p in changed]+[launcher,wrapper,Path(__file__).resolve(),r/'Tools/Automation/Test-Collection704.py',r/'Tools/Automation/Test-GalleryClothing704.py',r/'Tools/Probes/CombatBoundaryProbe/Collection704Audit.cs',r/'Tools/Probes/CombatBoundaryProbe/Collection704Tests.cs',r/'Tools/Probes/CombatBoundaryProbe/Program.cs']
create(a/'source-snapshot.json',[pin(p) for p in sources])
session=dict(session_id='codex-collection704-20261024',working_seconds=None,coordination_seconds=None,usage_allowance_consumed=None,usage_units=None,automation_seconds=sum(read(q)['seconds'] for q in (r/'Tools/Artifacts/Frontend576').glob('CodexCollection704*/execution.json')),automation_scope='Completed704 Unity builds/guarded players only, excludes full working/headless time.',provenance=dict(automation_seconds='Retained completed build/player execution.json counters',working_seconds='No full timer',coordination_seconds='No isolated timer',usage_allowance_consumed='No allowance counter'),verified_results=[dict(id=str(i),category=cat,scope=scope,evidence=pin(p)) for i,(p,cat) in enumerate(proofs)],accepted_integrations=[],failure_ids=list(fail),subagents=[read(a/'delegation-final.json')],delegation_reason='Fresh verified Luna numeric clothing audit; limited result rejected where unsupported, primary recovered owner and integrated/reviewed all changes. No cost/savings claim.')
print(h['record_metrics'](r,session))
ids=[]
for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
    ident='codex-response-'+uuid.uuid4().hex
    record=dict(schema=1,id=ident,kind='response',author='codex',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat(),request_id=request,disposition='partial',answer=summary,verification_scope=scope,unknowns='Combined normal presentation check, Enhance/Clothing, Save/Load/completeness/loading2s/native/performance/C3 remain; no Claude return or playtester.',evidence=[dict(**pin(a/'finalized.json'),scope=scope),dict(**pin(a/'source-snapshot.json'),scope='Historical704 source snapshot only.')])
    draft=r/'Doc/AgentCoordination'/('codex-draft-'+ident.removeprefix('codex-response-')+'.json');create(draft,record)
    x=subprocess.run(['C:/Python314/python.exe','-I','-S','-B','-X','utf8','Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',str(draft)],capture_output=True,timeout=60)
    (a/(ident+'.stdout.log')).write_bytes(x.stdout);(a/(ident+'.stderr.log')).write_bytes(x.stderr)
    assert x.returncode==0,x.stderr.decode('utf-8',errors='replace');ids.append(ident)
create(a/'published-responses.json',ids)
print('PASS704 complete catalog/wardrobe adopted; combined normal presentation confirmation remains mandatory')
