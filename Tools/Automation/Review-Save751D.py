"""Seal the normal compiler-array result separately from open unwind behavior."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save751';ATT=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8'))
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
folder=ATT/'89b633be5cf24b83afb9993120d0d12c';d=read(folder/'result.json');assert d['status']=='PASS' and d['process']['active_processes_after']==0
assert read(ATT/'713444a867944e7cb76761de572cb774/result.json')['tests']==20
m=runpy.run_path(str(ROOT/'Tools/Automation/NativeFunctionCoverage749.py'));facts=[]
for f in d['acceptance']['functions']:
    p=folder/'exports'/('function-'+f['address']+'.txt');assert sha(p)==f['disassembly_sha256'];text=p.read_text(encoding='utf-8');rows=m['parse'](text);cov=m['coverage'](text)
    assert not cov['fallOff'] and not cov['outsideConditionalBranches'] and not cov['indirectBranches']
    facts.append(dict(address=f['address'],path=p.relative_to(ROOT).as_posix(),sha256=sha(p),instructions=len(rows),coverage=cov,calls=[dict(at=a,operand=v) for a,op,v in rows if op=='CALL']))
assert len(facts)==4 and sum(x['instructions'] for x in facts)==48
normal=read(OUT/'ArrayNormalA/result.json');assert normal['status']=='PASS_SCOPED_NORMAL' and normal['checks']==3360 and normal['cases']==560 and normal['visitedInstructions']==80 and len(normal['unvisitedInstructions'])==10
assert all(sha(ROOT/r['path'])==r['sha256'] for r in read(OUT/'ArrayNormalA/intent.json')['sources'])
create(OUT/'native-review-B.json',dict(status='SCOPED_NORMAL_COMPILER_ARRAY_REVIEW',functions=facts,instructions=48,ownedProcessesRetired=4,nativeSafetyChecks=20,normalChecks=3360,normalCases=560,
    findings={'5605C0/560605':'Prologue saves caller registers/frame,reads5C6750cookie,XORencodesframewords andtemporarily publishesFS0stackchain;epilogue restoresoldFS0/registers/frame/returnstack. No gameVM/audio/clockowner read/write identified in these listings;temp compilerstack isnot newpersisted game state. Numeric560620handler is registered but its implementation/OSdispatch unreviewed.',
    '5582D9/55833E':'Normal completion flag1makeshelperreturn without558230call. On incomplete destruction/construction they forward destructor/currentbase/stride/remainingorcompletedcount to558230. Unwindimplementation remains unknown;not a no-op or equivalent to normal return.',
    'normalVerification':'90listed numeric instructions from two arrayhelpers and four newhelpers interpreted using syntheticFS/cookie/stack and constructor/destructorstubs that clobbervolatile registers.560cases/3360checks match independentforward/reversecallbacksequences andrestore FS/stack/nonvolatile registers;no game-datawrites.80normalinstructions visited;10unwind-forwardinginstructions deliberatelyunvisited.'},
    remaining={'R09':['558230unwindwalker','registeredhandler560620andOSexceptiondispatch','actual409850/409870constructor/destructor allocation/alias/failureeffects','partial-construction/destruction/failing-destructor focusedverification'],'A16':['twelveotherdirectbuffercallsiteextent/aliaspreconditions','otherloadercallee/resource/error/clock/backendpreservation','B7/AE/fullcallback/adoption/gameplay/writes remain guarded']},
    scope='Normalcompiler-stack/helperprojection only;not nativeCPU/OSexceptiondelivery/unwind/actualconstructor-destructor/allocator/alias/fullcallerpreservation/gameplay. R09remainsunfinished. Prior751Amanifest/snapshots unchanged.'))
print('Reviewed751D:4helpers48instructions;3360normalchecks/560cases;R09unwind558230/handler560620remainopen.')
