"""Retain no-analysis refusal; use fixed COM fragments, not invented entries."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save776';HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
failed=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/9d1ac682b0f14a88b7a50cdfe590332a';result=json.loads((failed/'result.json').read_text());assert result['status']=='FAIL' and result['process']['active_processes_after']==0
stdout=(failed/'logs/stdout.log').read_text();mark='ERROR REPORT SCRIPT ERROR:';assert mark in stdout;diagnostic=stdout[stdout.index(mark):].split('INFO  /age.exe:',1)[0]
raw=result['error']+'\n'+diagnostic+'\nPrimary correction: launcher explicitly imports with -noanalysis. getFunctionContaining is unavailable for these uncreated raw candidates;no guessed entry or auto-analysis widening. Fresh776B retains fixed256-byte/128instruction forward CALL fragments, plus two independently pinned direct audio targets.'
p=OUT/'native-containing-function-refusal-A.json';create(p,dict(status='RETAINED_NATIVE_COLLECTION_FAILURE',raw=raw,evidence=[dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q)) for q in (failed/'result.json',failed/'logs/stdout.log',failed/'logs/stderr.log',failed/'logs/script.log')]))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');h['record_failure'](ROOT,dict(test='Save776A native containing-function availability',build='trustedGhidra12.1',subsystem='native-save-load/tooling',classification='No-analysis import has no containing function',normalized_signature='776A containing function unavailable under pinned noanalysis workflow',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
old='0x44c8b0L,0x561c4eL,0x5604acL,0x55e25fL';array='0x48af80L,0x469be0L'
for name in ('launcher_save772a.py','NativeSave772A.java','test_save772a.py'):
    s=(HERE/name).read_text().replace('772a','776b').replace('772A','776B')
    if not name.startswith('launcher_'):assert old in s;s=s.replace(old,array)
    s=s.replace('fixed Data-array retirement and CRT cleanup allocation error conversion','fixed audio constructor/SE reload and bounded COM CALL fragments')
    if name.endswith('.java'):
        s=s.replace('import java.nio.file.*;','import java.nio.file.*;\nimport java.nio.ByteBuffer;\nimport java.nio.ByteOrder;')
        s=s.replace('StringBuilder facts=new StringBuilder();long workers=0;','StringBuilder facts=new StringBuilder(),windows=new StringBuilder();long workers=0;')
        mark='   for(long target:targets){';assert mark in s
        fragment='''   for(long target:new long[]{0x542152L,0x5421c3L,0x542191L,0x542206L}){
    Address start=toAddr(target),end=start.add(255);AddressSet range=new AddressSet(start,end);
    byte[] first=getBytes(start,6);long iat=Integer.toUnsignedLong(ByteBuffer.wrap(first).order(ByteOrder.LITTLE_ENDIAN).getInt(2));
    long expected=(target==0x542152L||target==0x5421c3L)?0x574414L:0x574424L;
    if(Byte.toUnsignedInt(first[0])!=255||Byte.toUnsignedInt(first[1])!=21||iat!=expected)throw new IllegalStateException("Fixed COM FF15/IAT mismatch");
    if(!currentProgram.getMemory().contains(end)||!new DisassembleCommand(start,range,true).applyTo(currentProgram,monitor))throw new IllegalStateException("Fixed COM fragment failed");
    InstructionIterator fragment=currentProgram.getListing().getInstructions(range,true);StringBuilder numeric=new StringBuilder();int fragmentCount=0;
    while(fragment.hasNext()){
     Instruction i=fragment.next();if(++fragmentCount>128)throw new IllegalStateException("COM fragment instruction bound");
     if(numeric.length()>0)numeric.append(",");StringBuilder operands=new StringBuilder();
     for(int n=0;n<i.getNumOperands();n++){if(n>0)operands.append(",");operands.append(i.getDefaultOperandRepresentation(n));}
     numeric.append("{\\"address\\":").append(i.getAddress().getOffset()).append(",\\"op\\":").append(q(i.getMnemonicString())).append(",\\"operands\\":").append(q(operands.toString())).append("}");
    }
    if(fragmentCount==0||getInstructionAt(start)==null)throw new IllegalStateException("Missing fixed COM CALL instruction");
    if(windows.length()>0)windows.append(",");
    windows.append("{\\"start\\":").append(target).append(",\\"length\\":256,\\"scope\\":\\"Forward fragment from verified CALL;not function entry/body/caller ownership proof\\",\\"instructions\\":[").append(numeric).append("]}");
   }
'''
        s=s.replace(mark,fragment+mark)
        mark='\\"functions\\":["+facts+"],';assert mark in s;s=s.replace(mark,'\\"windows\\":["+windows+"],'+mark)
    if name.startswith('test_'):
        mark='\n\ndef main():';assert mark in s
        extra='''
    def test_com_sites_are_fragments_not_guessed_functions(self):
        text=(HERE/l.SCRIPT).read_text()
        self.assertIn('target:new long[]{0x542152L,0x5421c3L,0x542191L,0x542206L}',text)
        self.assertIn('end=start.add(255)',text)
        self.assertIn('if(++fragmentCount>128)',text)
        self.assertIn('Fixed COM FF15/IAT mismatch',text)
        self.assertIn('not function entry/body/caller ownership proof',text)
        self.assertNotIn('getFunctionContaining',text)
        self.assertIn('long[] targets={0x48af80L,0x469be0L}',text)
'''
        s=s.replace(mark,'\n'+extra+mark)
    with (HERE/name.replace('772a','776b').replace('772A','776B')).open('x',encoding='utf-8') as f:f.write(s)
p=json.loads((HERE/'profile_save772a.json').read_text());p['operation']='native-save776b';p['source_sha256']={n:sha(HERE/n) for n in ('launcher_save776b.py','owned_job.py','NativeSave776B.java')};create(HERE/'profile_save776b.json',p)
scope='Fresh776B after retained776A noanalysis-containing-function refusal. Two fixed fullfunctions48AF80/469BE0 with original8192byte4096instruction/twice30sdecompilerhash limits;four fixed rawCALLsites542152/5421C3/542191/542206 require FF15/IAT574414or574424 and export only forward256byte/128instruction fragments. Never claim/createfunctionentriesforthese sites;prefix/caller/wholefunction/COMsuccess/apartmentownershipremainunknown. No auto-analysis widening;numericwindowsnotfullfunctionpromotion. All65acceptedjobs292listings/137windowscheckedby776Aadmission;MCP20outside. Same25percentCPU/2GiBjob/1GiBheap/600s/freshsource/input/install/quarantine/ownedprocessgates;21safetychecksfirst. No GameSystemsmetadatawriterswhilelive. Nooriginalexecution/APIinvocation/content/adoption/B7/semanticgrant.'
create(OUT/'native-operation-review-B.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',scope=scope,pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save776b.py','NativeSave776B.java','test_save776b.py','profile_save776b.json','owned_job.py')]))
p=HERE/'Save776.md';p.write_text(p.read_text()+'\n## Corrected bounded B operation\n\n'+scope+'\n',encoding='utf-8')
p=HERE/'OperatingMode.md';s=p.read_text();mark='Safe static/synthetic checks:\n';assert mark in s;p.write_text(s.replace(mark,mark+'\nFixed **`native-save776b`** under [Save776](Save776.md):48AF80/469BE0fullfunctions+4verifiedCOMCALLforwardfragments(256bytes/128instructions),neverguessedentries;retainedArefusal/noanalysisunchanged/21safetychecks/alllimits. Noarbitrarytarget/nativeexecution/semanticgrant.\n',1),encoding='utf-8')
print('776B prepared;A refusal retained;two full audio functions/four bounded COM fragments;21 safety checks required.')
