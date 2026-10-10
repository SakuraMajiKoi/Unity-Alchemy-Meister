"""One-shot scoped header ownership/static shared-init publication; no C3 promotion."""
from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p): return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
def verify(p): assert pin(r/p['path'])['sha256']==p['sha256'].upper(),p['path']
i_path=a/'NativeSetupHeader460CountersCompared/identity.json';i=read(i_path);b=read(r/i['build']['path'])
assert i['status']=='PASS_SCOPED_NATIVE_SETUP_HEADER_ORACLE'
for p in i['protected']+[i['binary'],i['build'],i['runner']]+b['publicSources']+b['sourcePins']+b['generatedIncludes']+b['audits']+b['acceptances']+b['responseFiles']: verify(p)
reports=[]
for n in range(2):
 p=i_path.parent/f'repeat-{n}.json';q=read(p)
 assert q==i['reports'][n]['result'] and q['cases']==24 and q['completeValid']==12 and q['controlledInvalid']==10 and q['floor0NullLeafChecks']==2 and q['comparedBytes']==314736
 assert q['outputSha256']=='611D34F07BB77408F8CCF9FDC024CE57ADED72EB6DBB5204BE2E208A58A3CB86'
 reports.append(pin(p))
m_path=a/'NativeSetupHeader460Acceptance.json';assert not m_path.exists()
failures=[pin(a/p) for p in ['NativeSetupHeader460Build/x86/build.stdout.log','NativeSetupHeader460CppBuild/x86/build.stdout.log','NativeSetupHeader460Compared/repeat-0.stderr.log']]
m=dict(status=i['status'],scope=i['scope'],reports=reports,regressions=[pin(i_path),i['build'],i['binary']],sources=b['sourcePins']+[pin(r/'Doc/NativeCodecSetupHeader.md'),pin(Path(__file__))],static=b['audits'],dependencies=b['acceptances'],protected=i['protected'],retainedFailures=failures,productionFactoryInstalled=False,limitations=['Bounded complete native floor1 graphs and five controlled failures only; injected NULL callback protocol checks distinct from native floor0 parsing','Outer identification/comment headers, full shared DSP/floor0/live context/audio/persistence/Unity/production/C3 remain unproved'])
m_path.write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
s_path=a/'NativeSharedInit461StaticAcceptance.json';assert not s_path.exists()
audit_path=a/'NativeSharedInit461TypedAudit/audit.json';audit=read(audit_path)
assert audit['status']=='PASS_STATIC_NATIVE_SHARED_INIT_AUDIT' and audit['instructionCount']==328
for p in audit['evidence']:verify(p)
s=dict(status=audit['status'],scope='Native547630/wrapper547C10 raw-PE/Ghidra/public declaration census only; no runtime, independent output oracle or shared construction/retirement acceptance',sources=[pin(r/'Tools/Automation/Audit-NativeSharedInit461.py'),pin(r/'Doc/NativeCodecSharedInitialization.md')],static=[pin(audit_path)]+audit['evidence'],reports=[],regressions=[],dependencies=[pin(m_path)],protected=i['protected'],retainedFailures=[pin(a/p) for p in ['NativeSharedInit461DeclarationRejected/result.json','NativeSharedInit461TypeRejected/result.json']],productionFactoryInstalled=False)
s_path.write_text(json.dumps(s,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/ProjectProgress.metadata.json';meta=read(p)
for path,ident,scope,native,oracle in [(m_path,'Native whole setup-header construction and cleanup',i['scope'],'459 setup/cleanup373 instructions; actual430/442/452/458 leaves and460 floor0 nullable destructor','24cases/12valid/10invalid/2injectedNULL/314736bytes twice; full public and independent packed/allocation/retirement models'),(s_path,'Native shared decoder construction static census',s['scope'],'328 instructions/26 direct+2 indirect calls/18 branches; raw PE versus frozen378/429 and pinned public declarations','not exercised')]:
 assert not any(x['id']==ident for x in meta['boundaries'])
 meta['boundaries'].append(dict(id=ident,manifest=path.relative_to(r).as_posix(),sha256=pin(path)['sha256'].lower(),scope=scope,stages=dict(native=native,oracle=oracle,managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),blockers='Native outer headers/shared DSP/teardown/live context/audio/persistence/Unity/C3 open.'))
p.write_text(json.dumps(meta,indent=2)+'\n',encoding='utf-8')
p=r/'Doc/Plan.md';text=p.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:';assert text.count(marker)==1 and 'Progress459/460/461:' not in text
note='Progress459/460/461: actual native initializer/setup payload/nested parsers/cleanup joined; PASS24cases(12valid/10controlledinvalid/2separateinjectedNULL)/314736bytes twice with full normalized public graph/cursor and independent packed/allocation-index/zero/free models nearest24/53. Header373instructions and nullable floor0 free16 audited; shared decoder547630/wrapper547C10 static328instructions/26direct+2indirect/18branches audited, not executed. Uninitialized pcmret entries remain unknown until writer. Two public-header include build failures, one harness-counter failure and two shared-auditor declaration failures retained. Evidence:NativeSetupHeader460Acceptance.json/NativeSharedInit461StaticAcceptance.json; Doc/NativeCodecSetupHeader.md/NativeCodecSharedInitialization.md. Next genuine shared DSP construction/teardown plus outer identification/comment dispatch, then live owner integration. No original process/audio/Unity/shipping/checkpoint changes; factory off/C3 open/C4 gated.\n\n'
p.write_text(text.replace(marker,note+marker,1),encoding='utf-8')
print('PASS scoped header ownership/static shared-init published; C3 remains open')
