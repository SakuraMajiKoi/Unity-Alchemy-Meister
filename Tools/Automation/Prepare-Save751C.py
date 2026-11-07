"""Fixed copy-table and allocation tails derived from completed751A."""
from pathlib import Path
import hashlib,json,struct
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save751';HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra'
ATT=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/d9a3f02054554c62b046ea790ea40103'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
d=json.loads((ATT/'result.json').read_text(encoding='utf-8'));assert d['status']=='PASS' and d['process']['active_processes_after']==0
sources=[ATT/'exports'/('function-'+a+'.txt') for a in ('00556a50','00556ef0','00557260','00556960')]
for target in ('0055cbb8','0055dfc2','0055b5eb'):assert any('JMP 0x'+target in p.read_text(encoding='utf-8') for p in sources)
targets=['00556ef0','00557260','0055cbb8','0055dfc2','0055b5eb']
old='0x42fe20L,0x42f560L,0x5585e6L,0x55bad2L,0x55e2a1L,0x55e24fL,0x40e380L,0x431090L';new=','.join('0x'+x.lstrip('0')+'L' for x in targets)
for name in ('launcher_save749a.py','NativeSave749A.java','test_save749a.py'):
    s=(HERE/name).read_text(encoding='utf-8').replace('749a','751c').replace('749A','751C').replace(old,new).replace('fixed eight cleanup/locale/callback dependencies','fixed copy tables and buffer/free tails')
    if name.endswith('.java'):
        start='    if(!new DisassembleCommand(entry,limit,true).applyTo(currentProgram,monitor))throw new IllegalStateException("Disassembly failed");'
        block='''    StringBuilder tableFacts=new StringBuilder();
    if(target==0x556ef0L||target==0x557260L){
     // Alignment-zero entry is unreachable after TEST/JNZ; the three
     // nonzero alignment entries start four bytes after the jump base.
     // Six effective fixed tables. Wrapped negative indices in the small
     // unaligned cases refer back to these same cells, never arbitrary data.
     long delta=target-0x556ef0L;
     long[] tables={0x556f78L,0x556ff4L,0x557060L,0x557104L,0x557190L,0x5571fcL};
     int[] lengths={3,8,4,3,8,4};
     limit=new AddressSet(entry,entry.add(0x360));
     for(int t=0;t<tables.length;t++)for(int n=0;n<lengths[t];n++){
      Address cell=toAddr(tables[t]+delta+n*4L);
      limit.deleteRange(cell,cell.add(3));
     }
     for(int t=0;t<tables.length;t++)for(int n=0;n<lengths[t];n++){
      Address cell=toAddr(tables[t]+delta+n*4L);
      long dest=Integer.toUnsignedLong(currentProgram.getMemory().getInt(cell));
      Address code=toAddr(dest);
      if(!limit.contains(code))throw new IllegalStateException("Fixed copy target outside code-only window");
      if(tableFacts.length()>0)tableFacts.append(",");
      tableFacts.append("{\\"cell\\":").append(q(cell.toString())).append(",\\"target\\":").append(q(code.toString())).append("}");
      if(!new DisassembleCommand(code,limit,true).applyTo(currentProgram,monitor))throw new IllegalStateException("Copy case decode failed");
     }
    }
'''+start
        assert start in s;s=s.replace(start,block)
        marker='    if(f==null||f.getBody().getNumAddresses()>8192)'
        body='''    if(f!=null&&(target==0x556ef0L||target==0x557260L)){
     AddressSet complete=new AddressSet();InstructionIterator decoded=currentProgram.getListing().getInstructions(limit,true);
     while(decoded.hasNext()){Instruction i=decoded.next();complete.addRange(i.getMinAddress(),i.getMaxAddress());}
     f.setBody(complete);
    }
'''
        assert marker in s;s=s.replace(marker,body+marker)
        ending='.append(q(hash(asm.toString()))).append("}");'
        replacement='.append(q(hash(asm.toString()))).append(",\\"fixed_cases\\":[").append(tableFacts).append("]}");'
        assert ending in s;s=s.replace(ending,replacement)
    with (HERE/name.replace('749a','751c').replace('749A','751C')).open('x',encoding='utf-8') as f:f.write(s)
profile=json.loads((HERE/'profile_save749a.json').read_text(encoding='utf-8'));profile['operation']='native-save751c'
profile['source_sha256']={name:sha(HERE/name) for name in ('launcher_save751c.py','owned_job.py','NativeSave751C.java')};create(HERE/'profile_save751c.json',profile)
# Read only60 fixed DWORD code pointers, with PE section mapping and code-only
# target bounds. No strings/assets, executable launch or arbitrary address API.
image=ROOT/'Original Translated Game/age.exe';raw=image.read_bytes();assert sha(image)=='977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4'
pe=struct.unpack_from('<I',raw,0x3c)[0];assert raw[pe:pe+4]==b'PE\0\0'
count=struct.unpack_from('<H',raw,pe+6)[0];size=struct.unpack_from('<H',raw,pe+20)[0];optional=pe+24
assert struct.unpack_from('<H',raw,optional)[0]==0x10b;base=struct.unpack_from('<I',raw,optional+28)[0];sections=optional+size
def dword(va):
    rva=va-base
    for n in range(count):
        at=sections+n*40;virtual,address,length,offset=struct.unpack_from('<IIII',raw,at+8)
        if address<=rva and rva+4<=address+length:return struct.unpack_from('<I',raw,offset+rva-address)[0]
    raise ValueError('Unmapped fixed table cell')
facts=[]
for entry in (0x556ef0,0x557260):
    delta=entry-0x556ef0;tables=[(a+delta,n) for a,n in [(0x556f78,3),(0x556ff4,8),(0x557060,4),(0x557104,3),(0x557190,8),(0x5571fc,4)]]
    for table,n in tables:
        for k in range(n):
            cell=table+k*4;target=dword(cell)
            assert entry<=target<=entry+0x360 and not any(a<=target<a+length*4 for a,length in tables)
            facts.append(dict(cell=f'{cell:08x}',target=f'{target:08x}'))
assert len(facts)==60
create(OUT/'copy-table-provenance-B.json',dict(status='PASS_FIXED_METADATA',imageSha256=sha(image),cells=facts,scope='Exactly60DWORD code pointers at12fixed effective tables derived from eight jump sites per copy; targets constrained to two code-only windows. No code execution/semantics/fullcoverage acceptance.'))
create(OUT/'native-operation-review-C.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,sources=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in sources],delta='Retains751A gates;fixed60DWORD code-pointer reads and two explicit code-only windows following715C/741B precedent. No arbitrarymemory/table/target/script/output. Disassembles code targets only, excludes all table cells, fresh function-body union in fresh project. Two30sC-hash-only decompiles/resource/ownership/source/input/install gates unchanged.',pins=[dict(path=(HERE/name).relative_to(ROOT).as_posix(),sha256=sha(HERE/name)) for name in ('launcher_save751c.py','NativeSave751C.java','test_save751c.py','profile_save751c.json','owned_job.py')]))
with (HERE/'Save751.md').open('a',encoding='utf-8') as f:f.write('\n751C exactly556EF0/557260with12fixed effective tables/60code pointers,plus55CBB8/55DFC2/55B5EBtails from completed751A. Code-only windows exclude tablecells;targetscheckedbeforedecode;new source/profile/test/launcher retain751Acompletegates and715C/741Bfixedtableprecedent. Review Tools/Artifacts/Save751/native-operation-review-C.json;20safetychecks required beforejob. No arbitrarytables/code/content or semanticacceptance.\n')
p=HERE/'OperatingMode.md';s=p.read_text(encoding='utf-8');mark='Safe static/synthetic checks:\n';assert mark in s
s=s.replace(mark,mark+'\nThe separately reviewed fixed **`native-save751c`** copy-table/tail operation is allowlisted under [Save751](Save751.md). Exactly five fixedfunctions/two code-only windows/12fixed tables60codepointers derive from751A. Own reviewed source/profile/test/launcher retain751Acomplete gates and715C/741Bfixedtableprecedent;20safetychecks precede freshjob. No arbitrarytarget/table/script or native preservation acceptance.\n',1);p.write_text(s,encoding='utf-8')
print('Prepared751C fixed fivefunctions/60codepointers;no Ghidra execution.')
