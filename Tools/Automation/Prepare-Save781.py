"""Only missing diagnostic table blocks; historical decoder collection avoided."""
from pathlib import Path
import json,hashlib,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save781';HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
OUT.mkdir(exist_ok=False)
for n in ('SaveLoadChecklist.json','SaveLoadRestorationGraph.json'):shutil.copyfile(ROOT/'Doc'/n,OUT/('before-'+n))
targets=['0048c2b1','0048c2cd','0048c2eb','0048c308','0048c325','0048c344'];lookup=runpy.run_path(str(ROOT/'Tools/Automation/Find-NativeExports780.py'))['find'](targets);assert not any(lookup['addresses'].values())
windows=json.loads((ROOT/'Tools/Artifacts/Save766/native-window-reuse-A.json').read_text());jobs=[j['export'] for j in windows['jobs']]
p=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/337f8c4f77324d898e826b6b986e5cd1/result.json';d=json.loads(p.read_text());jobs.append(dict(path=p.parent.relative_to(ROOT).as_posix()+'/exports/save776b.json',sha256=d['export_sha256']))
matches={a:[] for a in targets};count=0
for pin in jobs:
    p=ROOT/pin['path'];assert sha(p)==pin['sha256']
    for w in json.loads(p.read_text())['windows']:
        count+=1;seen={i['address'] for i in w['instructions']}
        for a in targets:
            if int(a,16) in seen:matches[a].append(dict(path=pin['path'],start=w['start']))
assert count==141 and not any(matches.values());create(OUT/'accepted-export-admission-A.json',dict(full=lookup,numericWindows=count,windowMatches=matches,question='Known48C120indirecttableblockcoverage;not guessed functions. Prefixrepeatedinthisonejobsolelyforjoinedtable/C-hashconsistency;existing779prefixretained. Fivecompletehistoricaldecoder/cleanupbodiesNOTrecollected.'))
fragment=r'''
   // Exact case destinations from pinned121-byte selector/7-cell jump table.
   long[][] cases={{0x48c2b1L,0x48c2ccL},{0x48c2cdL,0x48c2eaL},{0x48c2ebL,0x48c307L},{0x48c308L,0x48c324L},{0x48c325L,0x48c343L},{0x48c344L,0x48c360L}};
   java.util.Set<Long> allowed=java.util.Set.of(0x48c2b1L,0x48c2cdL,0x48c2ebL,0x48c308L,0x48c325L,0x48c344L,0x48c361L);
   for(int n=0;n<121;n++){
    int cell=Byte.toUnsignedInt(getByte(toAddr(0x48c39cL+n)));
    long dest=Integer.toUnsignedLong(getInt(toAddr(0x48c380L+4L*cell)));
    if(!allowed.contains(dest))throw new IllegalStateException("Pinned diagnostic table mismatch");
   }
   for(long[] bounds:cases){
    Address start=toAddr(bounds[0]),end=toAddr(bounds[1]);AddressSet range=new AddressSet(start,end);
    if(!new DisassembleCommand(start,range,true).applyTo(currentProgram,monitor))throw new IllegalStateException("Fixed diagnostic case decode failed");
    InstructionIterator fragment=currentProgram.getListing().getInstructions(range,true);StringBuilder numeric=new StringBuilder();int fragmentCount=0;
    while(fragment.hasNext()){
     Instruction i=fragment.next();if(++fragmentCount>32||i.getMaxAddress().compareTo(end)>0)throw new IllegalStateException("Diagnostic case bound exceeded");
     if(numeric.length()>0)numeric.append(",");StringBuilder operands=new StringBuilder();
     for(int n=0;n<i.getNumOperands();n++){if(n>0)operands.append(",");operands.append(i.getDefaultOperandRepresentation(n));}
     numeric.append("{\"address\":").append(i.getAddress().getOffset()).append(",\"op\":").append(q(i.getMnemonicString())).append(",\"operands\":").append(q(operands.toString())).append("}");
    }
    if(fragmentCount==0||getInstructionAt(start)==null)throw new IllegalStateException("Missing pinned case entry");
    if(windows.length()>0)windows.append(",");
    windows.append("{\"start\":").append(bounds[0]).append(",\"length\":").append(bounds[1]-bounds[0]+1).append(",\"scope\":\"Fixed table-case block;not function entry or caller proof\",\"instructions\":[").append(numeric).append("]}");
   }
'''
for name in ('launcher_save777a.py','NativeSave777A.java','test_save777a.py'):
    s=(HERE/name).read_text().replace('777a','781a').replace('777A','781A')
    if not name.startswith('launcher_'):s=s.replace('0x541ee0L,0x46ac10L,0x48b400L,0x48bb00L,0x48acd0L,0x404100L,0x4663a0L,0x46dd50L','0x48c120L')
    s=s.replace('fixed normal native audio owners and FilterMapper helper','fixed diagnostic formatter and pinned case blocks')
    if name.endswith('.java'):
        s=s.replace('StringBuilder facts=new StringBuilder();','StringBuilder facts=new StringBuilder(),windows=new StringBuilder();')
        marker='   for(long target:targets){';assert marker in s;s=s.replace(marker,fragment+'\n'+marker)
        marker='\\"functions\\":["+facts+"],';assert marker in s;s=s.replace(marker,'\\"windows\\":["+windows+"],'+marker)
    if name.startswith('test_'):
        marker='\n\ndef main():';assert marker in s
        s=s.replace(marker,'\n    def test_fixed_table_case_limits(self):\n        text=(HERE/l.SCRIPT).read_text()\n        self.assertIn("for(int n=0;n<121;n++)",text)\n        self.assertIn("fragmentCount>32",text)\n        self.assertIn("i.getMaxAddress().compareTo(end)>0",text)\n        self.assertIn("not function entry or caller proof",text)\n'+marker)
    with (HERE/name.replace('777a','781a').replace('777A','781A')).open('x',encoding='utf-8') as f:f.write(s)
p=json.loads((HERE/'profile_save777a.json').read_text());p['operation']='native-save781a';p['source_sha256']={n:sha(HERE/n) for n in ('launcher_save781a.py','owned_job.py','NativeSave781A.java')};create(HERE/'profile_save781a.json',p)
scope='Fixed48C120prefixplus6knownswitchcaseblocks28/30/29/29/31/29bytesfrom780pinnedtable;notnewfunctionentries. Validateall121selectorsagainst7fixeddestinations;32instructions/block,8192bytes4096instructions/function,two30sC-hashonly. Same25percentCPU/2GiBjob/1GiBheap/600s/freshattempts/input/source/ownedprocessgates.21safetychecksfirst. All68recentjobs/421historicalfull-listings/141windowsreusedfirst;fiveolddecoderbodiesnotrecollected. Numericdiagnosticinstructionsno stringdata. No originalcode/API/COM/registry/device/contentexecution,no semantic/adoption/B7grant;R19errorbranchnotautomaticnormalpathprerequisite. No metadatawriterwhileGhidralive.'
create(OUT/'native-operation-review-A.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,scope=scope,pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save781a.py','NativeSave781A.java','test_save781a.py','profile_save781a.json','owned_job.py')]))
with (HERE/'Save781.md').open('x',encoding='utf-8') as f:f.write('# Diagnostic table blocks781\n\n'+scope+'\n')
p=HERE/'OperatingMode.md';s=p.read_text();mark='Safe static/synthetic checks:\n';assert mark in s;p.write_text(s.replace(mark,mark+'\nFixed **`native-save781a`** under [Save781](Save781.md):48C120plus6pinnedtableblocks;21safetychecks/alllimits;no arbitrarytargets/nativeexecution/semanticgrant.\n',1),encoding='utf-8')
print('PREPARED781:only6missingtableblocks+prefix,21safetychecksrequired')
