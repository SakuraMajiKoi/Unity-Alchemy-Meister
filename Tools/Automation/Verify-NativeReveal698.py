"""Pin existing native exports and independently verify decisive bytes in PE."""
from pathlib import Path
import json,hashlib,struct
r=Path.cwd();a=r/'Tools/Artifacts/Room698';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
p=r/'Original Translated Game/age.exe';data=p.read_bytes();assert sha(p)=='977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4'
pe=struct.unpack_from('<I',data,0x3c)[0];count=struct.unpack_from('<H',data,pe+6)[0];opt=struct.unpack_from('<H',data,pe+20)[0];base=struct.unpack_from('<I',data,pe+24+28)[0];sections=pe+24+opt
def raw(va,length):
 rv=va-base
 for i in range(count):
  at=sections+40*i;size,rva,rawsize,offset=struct.unpack_from('<IIII',data,at+8)
  if rva<=rv and rv+length<=rva+rawsize:return data[offset+rv-rva:offset+rv-rva+length]
 raise ValueError('outside section-backed bytes')
#Context progress5 at41AA84; setup argument mode0 at41AB37; frame decrement.
expected={0x41AA84:'c784ce1480050005000000',0x41AB37:'6a006aff6a01',0x43B269:'298eb81f0000',0x43B39B:'8b8e28200000298eb81f0000'}
facts=[]
for va,value in expected.items():
 found=raw(va,len(bytes.fromhex(value))).hex();assert found==value,(hex(va),found,value);facts.append(dict(address=hex(va),bytes=found))
paths=['Tools/Artifacts/OpcodeBatch/native-active-census-gap/opcode-021.txt','Tools/Artifacts/OpcodeBatch/Transition025Handler/function-0043a780.txt','Tools/Artifacts/OpcodeBatch/Transition025Frame/function-0043b180.txt','Tools/Artifacts/OpcodeBatch/Transition025Handler/identity.json','Tools/Artifacts/OpcodeBatch/Transition025Frame/identity.json']
out=dict(status='PASS_NATIVE_BYTES_SCOPED',nativeSha256=sha(p),facts=facts,pins=[dict(path=p,sha256=sha(r/p)) for p in paths],correction='Prior context-mode5 claim conflated per-context progress5 with transition renderer mode0. Native0x21 draws black-to-source fade, not renderer case5 shake. Legacy mapping retained historically; canonical mode0 now recovered from handler/setup/pump export plus decisive original PE instruction bytes.',contract='Handler41AA70: progress5; skip reads source then43A3D0; otherwise flag8, duration reads threshold/value, timer63634, input flush, duration read for step16/1 then source,43A780 mode0. Setup creates/fills/draws black32 then Present, alpha255 and step. Advance subtracts ticks*step, clamps at0, source+black-alpha draws, subtracts step before Present; negative completion full source then release32.',limits='D3D device1/outer-composite/current-backbuffer successful path only; software/window-offset/error logging and full opcode-native acceptance not promoted.')
outpath=a/'native21-correction.json';assert not outpath.exists();outpath.write_text(json.dumps(out,indent=2),encoding='utf-8');print('PASS independent native21 bytes',len(facts),'sites; renderer mode0')
