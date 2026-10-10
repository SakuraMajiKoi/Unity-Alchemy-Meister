"""Publish genuine managed load integration with scoped historical dependencies."""
from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(q):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
ip=a/'ManagedSoundLoad487ScopedCompared/identity.json';i=read(ip);assert i['status']=='PASS_SCOPED_GENUINE_MANAGED_SOUND_LOAD'
for key in ['sources','dependencies','fixtures','protected','reports','binaries']:
 for q in i[key]:verify(q)
verify(i['runner'])
reports=[read(r/q['path']) for q in i['reports']];assert len(reports)==2 and reports[0]==reports[1]
expected=dict(cases=32,actions=96,notifications=48,decodeCalls=7544,positive=7344,totalBytes=4845568,rewinds=200,checks=16033)
assert all(reports[0][k]==v for k,v in expected.items())
load=read(a/'NativeSound375Acceptance.json');names={'Sys4NativeSoundBankProtocol.cs','Sys4NativeSoundBankGate.cs','Sys4NativeResourceCursor.cs','Sys4NativeSoundBufferPlayback.cs','Sys4NativeSoundStreamRefill.cs'}
selected=[q for q in load['sources'] if Path(q['path']).name in names];assert len(selected)==5
static=load['static'];old_reports=[q for q in load['reports'] if q['path'].endswith('/native-sound-load375-tests.json')]
for q in selected+static+old_reports:verify(q)
mp=a/'ManagedSoundLoad487Acceptance.json';assert not mp.exists()
mp.write_text(json.dumps(dict(status=i['status'],scope=i['scope'],reports=i['reports'],regressions=[pin(ip)]+i['binaries']+old_reports,sources=i['sources']+[i['runner'],pin(r/'Doc/ManagedSoundLoad.md'),pin(Path(__file__))],static=static,dependencies=i['dependencies'],fixtures=i['fixtures'],protected=i['protected'],retainedFailures=[pin(a/'ManagedSoundLoad487Compared/failure-event.json')],productionFactoryInstalled=False,limitations=['375 reused only unchanged scoped sources/static/load reports;old broad Editor/Unity claim not refreshed','No actual native load execution;484 actual ring trace and375 recovered load protocol remain distinct','Owned memory buffer/format/gain/synthetic notifications;not physical or canonical Sound','Tools public worker reuse is not portable Unity codec transport,persistence,production or C3']),indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';m=read(p);ident='Genuine managed Sound load replacement format gain and retirement';assert not any(q['id']==ident for q in m['boundaries'])
m['boundaries'].append(dict(id=ident,manifest=mp.relative_to(r).as_posix(),sha256=pin(mp)['sha256'].lower(),scope=i['scope'],stages=dict(native='Pinned375 load/unload assembly;actual484 refill observations',oracle='32 actual484 ring traces plus scoped375 load contract;not actual native load execution',managed='Genuine codec/resource/channel load,replacement,first-primary format,gain order and close-once retirement;16033checks twice',unity='not exercised',production='not integrated',acceptance='open'),blockers='Fixture primary/gain/memory buffer/synthetic events;portable physical channel/codec owners,13-channel factory,RIFF/AOGG,persistence,canonical Unity and active gameplay gates remain open.'))
p.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert s.count(marker)==1 and 'Progress487:' not in s
note='Progress487: genuine managed Ogg/ring enters unchanged native375 load protocol,then replaces live channel and unloads fresh owner PASS twice32cases/96actions/7544decode calls/4845568S16bytes/16033checks;all actual484 ring/PCM/state/callback traces still exact. First primary format once,retained base gain outside load gate,old/replacement resources close once,public codec state retires. Native load execution not claimed;explicit format/gain/memory/event fixtures and reusable public tools codec worker. Retained preflight failure:stale unrelated Editor movie pin in historical full375;corrected dependency selection verifies only unchanged five scoped sources/static/load reports,does not refresh historical Unity proof. Evidence:Tools/Artifacts/CombatC3Animated/ManagedSoundLoad487Acceptance.json;Doc/ManagedSoundLoad.md. Next portable C# channel ownership and physical/codec capabilities,then device/notification/persistence/Unity integration. Factory off/Shipping/protected saves/originals unchanged/C3 open/C4 gated.\n\n'
p.write_text(s.replace(marker,note+marker,1),encoding='utf-8');print('PASS published genuine managed load/replacement;C3 remains open')
