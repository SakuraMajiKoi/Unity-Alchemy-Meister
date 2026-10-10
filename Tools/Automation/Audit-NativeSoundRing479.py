"""Complete numeric native buffer constructor/stop/start/refill family audit."""
from pathlib import Path
import argparse,hashlib,json,re,struct
import capstone
from capstone.x86 import X86_OP_IMM,X86_OP_MEM,X86_OP_REG
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';p=argparse.ArgumentParser();p.add_argument('--output',required=True);out=Path(p.parse_args().output).resolve();assert out.is_relative_to((r/'Tools/Artifacts').resolve()) and not out.exists()
def sha(b):return hashlib.sha256(b).hexdigest().upper()
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=sha(p.read_bytes()))
# Same independently checked raw PE/Ghidra algorithm; new family assertions.
s=(r/'Tools/Automation/Audit-NativeOggOwner470.py').read_text(encoding='utf-8')
start=s.index('original=r/');end=s.index('families=');exec(s[start:end])
families={'NativeStartup340FontStringCopy':[0x4034C0],'NativeSoundRing479Base':[0x48C070],'NativeSound373BufferGates':[0x48B400,0x48B500,0x48BD20],'NativeSound373RefillGates':[0x48B5D0]}
start=s.index('cs=capstone.');end=s.index("global_addresses=");algorithm=s[start:end].replace("'JNC':'JAE'", "'JNC':'JAE','SETE':'SETZ','SETNE':'SETNZ'");exec(algorithm)
arithmetic=[q for q in globals_ if by[q['instruction']].mnemonic=='lea'];assert len(arithmetic)==1 and arithmetic[0]['instruction']==0x48BE1F and arithmetic[0]['index']=='eax' and arithmetic[0]['scale']==4 and arithmetic[0]['address']==4
globals_=[q for q in globals_ if q not in arithmetic]
global_addresses={q['address'] for q in globals_};assert global_addresses=={0x5C6750,0x574320,0x574078,0x57407C,0x5740B0,0x5740B4}, sorted(hex(q) for q in global_addresses);assert len(seh)==6, len(seh)
expected={0x48C070,0x4034C0,0x48B500,0x48B5D0,0x556EAE,0x556A50,0x556EF0,0x557260,0x48C120,0x4034E0,0x47D3D0};assert {q['target'] for q in calls}==expected
assert all(q['target'] in addresses for q in branches)
import_map={addr:imports[addr] for addr in sorted(global_addresses&set(imports))};assert {q['name'] for q in import_map.values()}=={'wsprintfA','EnterCriticalSection','LeaveCriticalSection','InterlockedIncrement','InterlockedDecrement'}
handler_literals=[q for q in literals if q['value'] in {0x5728A8,0x572AF8}];assert len(handler_literals)==2
vt_literals=[q for q in literals if q['value'] in {0x574848,0x582824,0x582574}];assert len(vt_literals)==3
for q in vt_literals:
 i=by[q['instruction']];assert i.mnemonic=='mov' and i.operands[0].type==X86_OP_MEM and i.operands[0].mem.disp==0 and i.operands[1].type==X86_OP_IMM
cookie_raw,_=locate(0x5C6750,4);constants=[dict(address=0x5C6750,rawOffset=cookie_raw,length=4,sha256=sha(image[cookie_raw:cookie_raw+4]))]
q=dict(status='PASS_STATIC_NATIVE_SOUND_RING_FAMILY_AUDIT',functionCount=6,instructionCount=len(addresses),spans=spans,directCalls=calls,indirectCalls=indirect,branches=branches,memoryOperands=memory,globalOperands=globals_,arithmeticAddressOperands=arithmetic,literalPointers=literals,sehOperands=seh,importNames=import_map,constants=constants,evidence=evidence+[pin(Path(__file__)),pin(r/'Tools/Automation/Audit-NativeOggOwner470.py')],scope='Complete raw/Ghidra six-function Sound buffer base/constructor/stop/start/ring-refill audit. External CRT copy/set/cookie,diagnostic and virtual buffer/decoder contracts still require owned execution;no native/managed/Unity/production acceptance.')
out.write_text(json.dumps(q,indent=2)+'\n',encoding='utf-8')
print('PASS static native ring family:',len(addresses),'instructions,',len(calls),'direct,',len(indirect),'indirect,',len(branches),'branches; execution unassessed')
