"""Raw PE/Ghidra numeric audit of buffer setup/unload/destruction family."""
from pathlib import Path
import argparse,hashlib,json,re,struct
import capstone
from capstone.x86 import X86_OP_IMM,X86_OP_MEM,X86_OP_REG
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';p=argparse.ArgumentParser();p.add_argument('--output',required=True);out=Path(p.parse_args().output).resolve();assert out.is_relative_to((r/'Tools/Artifacts').resolve()) and not out.exists()
def sha(b):return hashlib.sha256(b).hexdigest().upper()
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=sha(p.read_bytes()))
s=(r/'Tools/Automation/Audit-NativeOggOwner470.py').read_text()
exec(s[s.index('original=r/'):s.index('families=')])
families={'NativeStartup340FontStringCopy':[0x4034C0],'NativeOgg470BaseOwner':[0x4034D0],'NativeSoundRing479Base':[0x48C070],'NativeSound373BufferGates':[0x48B400,0x48B500,0x48BD20],'NativeSound373RefillGates':[0x48B5D0],'NativeSound368Streaming':[0x48BAB0],'NativeSound371Bank':[0x48BFC0],'NativeBufferRetirement483Functions':[0x48BB00,0x48C040,0x48C0D0],'NativeSound375DecoderLifetime':[0x46DD20]}
algorithm=s[s.index('cs=capstone.'):s.index('global_addresses=')].replace("'JNC':'JAE'","'JNC':'JAE','SETE':'SETZ','SETNE':'SETNZ'");exec(algorithm)
arithmetic=[q for q in globals_ if by[q['instruction']].mnemonic=='lea'];assert len(arithmetic)==1 and arithmetic[0]['instruction']==0x48BE1F and arithmetic[0]['address']==4
globals_=[q for q in globals_ if q not in arithmetic]
assert {q['address'] for q in globals_}=={0x5C6750,0x574320,0x574078,0x57407C,0x5740B0,0x5740B4}
expected={0x48C070,0x4034C0,0x4034D0,0x48B500,0x48B5D0,0x48BAB0,0x48BFC0,0x48C0D0,0x46D970,0x556960,0x556EAE,0x556A50,0x556EF0,0x557260,0x48C120,0x4034E0,0x47D3D0}
assert {q['target'] for q in calls}==expected
assert all(q['target'] in addresses for q in branches)
cookie_raw,_=locate(0x5C6750,4);guid_raw,_=locate(0x59DF70,16)
constants=[dict(address=0x5C6750,rawOffset=cookie_raw,length=4,sha256=sha(image[cookie_raw:cookie_raw+4]),meaning='native security cookie'),dict(address=0x59DF70,rawOffset=guid_raw,length=16,sha256=sha(image[guid_raw:guid_raw+16]),hex=image[guid_raw:guid_raw+16].hex().upper(),meaning='native QueryInterface IID used for notification owner')]
q=dict(status='PASS_STATIC_NATIVE_SOUND_OWNERSHIP_AUDIT',functionCount=13,instructionCount=len(addresses),spans=spans,directCalls=calls,indirectCalls=indirect,branches=branches,memoryOperands=memory,globalOperands=globals_,arithmeticAddressOperands=arithmetic,literalPointers=literals,sehOperands=seh,constants=constants,evidence=evidence+[pin(Path(__file__)),pin(r/'Tools/Automation/Audit-NativeOggOwner470.py')],scope='Complete raw/Ghidra native buffer base/constructor/stop/start/refill/setup/unload/destructor/deleting-destructor and genuine Ogg deleting-destructor audit. Physical COM,notification GUID,root free and actual full lifetime execution remain separate;static only,no managed/Unity/production/C3 acceptance.')
out.write_text(json.dumps(q,indent=2)+'\n',encoding='utf-8');print('PASS static complete buffer/codec destruction:',len(addresses),'instructions,',len(calls),'direct,',len(indirect),'indirect,',len(branches),'branches,',len(seh),'FS operations')
