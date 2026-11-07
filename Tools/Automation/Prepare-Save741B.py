"""Fixed teardown/memory leaves plus explicit renderer-error case tables."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';OUT=ROOT/'Tools/Artifacts/Save741'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
old='0x403680L,0x403a70L,0x4348f0L,0x434760L';new='0x403a60L,0x556960L,0x556a50L,0x556ef0L,0x4348f0L'
for name in ('launcher_save741a.py','NativeSave741A.java','test_save741a.py'):
    s=(HERE/name).read_text().replace('741a','741b').replace('741A','741B').replace(old,new).replace('fixed four native image teardown/error dependencies','fixed five native image teardown/memory/error-case dependencies')
    if name.endswith('.java'):
        anchor='    Function f=getFunctionAt(entry);'
        assert s.count(anchor)==1
        extra='''    if(target==0x4348f0L){
     // Two fixed direct-jump tables named by434A53/434C87. The
     // adjacent fixed byte-index maps are not code and are never decoded.
     AddressSet code=new AddressSet(entry,toAddr(0x434f27L));
     for(long table:new long[]{0x434f28L,0x435064L}){
      int entries=table==0x434f28L?18:25;
      for(int n=0;n<entries;n++){
       long dest=Integer.toUnsignedLong(currentProgram.getMemory().getInt(toAddr(table+n*4L)));
       if(dest<target||dest>=0x434f28L)throw new IllegalStateException("Fixed renderer case outside code window");
       if(!new DisassembleCommand(toAddr(dest),code,true).applyTo(currentProgram,monitor))throw new IllegalStateException("Renderer case disassembly failed");
      }
     }
     limit=code;
    }
'''
        s=s.replace(anchor,extra+anchor)
        anchor='    if(f==null||f.getBody().getNumAddresses()>8192)'
        assert s.count(anchor)==1
        s=s.replace(anchor,'''    if(target==0x4348f0L&&f!=null){
     AddressSet complete=new AddressSet();InstructionIterator decoded=currentProgram.getListing().getInstructions(limit,true);
     while(decoded.hasNext()){Instruction i=decoded.next();complete.addRange(i.getMinAddress(),i.getMaxAddress());}
     f.setBody(complete);
    }
'''+anchor)
    if name.startswith('test'):
        anchor="        self.assertIn('finally{dc.dispose();}', text)"
        s=s.replace(anchor,anchor+"\n        self.assertIn('new long[]{0x434f28L,0x435064L}', text)\n        self.assertIn('dest<target||dest>=0x434f28L', text)\n        self.assertIn('entries=table==0x434f28L?18:25', text)")
    with (HERE/name.replace('741a','741b').replace('741A','741B')).open('x',encoding='utf-8') as f:f.write(s)
profile=json.loads((HERE/'profile_save741a.json').read_text());profile['operation']='native-save741b'
profile['source_sha256']={n:sha(HERE/n) for n in ('launcher_save741b.py','owned_job.py','NativeSave741B.java')}
with (HERE/'profile_save741b.json').open('x',encoding='utf-8') as f:json.dump(profile,f,indent=2);f.write('\n')
paths=['Doc/Game Systems/ToolingIsolation/Attempts/4e215b181c5a4c6dab7116b1c7e65f01/exports/function-00403a70.txt','Doc/Game Systems/ToolingIsolation/Attempts/4e215b181c5a4c6dab7116b1c7e65f01/exports/function-004348f0.txt','Doc/Game Systems/ToolingIsolation/Attempts/3597d4dc74634d4a902d6637eacf294b/exports/function-00403650.txt','Doc/Game Systems/ToolingIsolation/Attempts/3597d4dc74634d4a902d6637eacf294b/exports/function-00435e90.txt']
with (OUT/'native-operation-review-B.json').open('x',encoding='utf-8') as f:
    json.dump(dict(status='PRIMARY_FIXED_DELTA_REVIEWED_BEFORE_EXECUTION',targets=['00403a60','00556960','00556a50','00556ef0','004348f0'],provenance='403A70calls403A60and556960;403650calls556A50;435E90calls556EF0;4348F0explicit indexed branches434A53/434C87name two code-pointer tables434F28/435064. Fixed first table18cells ends at byte-map434F70;second25cells ends at byte-map4350C8. Every destination must remain4348F0..434F27.',delta='741Atemplate fixed names/targets;4348F0only adds bounded explicit table disassembly/function body union using reviewed715Cpattern. No byte-map/data export,arbitrary address/script,original execution,projectreuse or body/instruction/resource/pin/quarantine gate change. All sourceprofile inventories retained;20synthetic checks required.',inputs=[dict(path=p,sha256=sha(ROOT/p)) for p in paths],sources=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save741b.py','NativeSave741B.java','test_save741b.py','profile_save741b.json','owned_job.py')]),f,indent=2);f.write('\n')
print('Prepared exclusive741Bfixed leaves/errorcase operation;no native execution.')
