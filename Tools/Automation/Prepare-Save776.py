"""Prepare fixed COM containing-functions and successful audio receivers."""
from pathlib import Path
import json,hashlib,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save776';HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
OUT.mkdir(exist_ok=False)
for name in ('SaveLoadChecklist.json','SaveLoadRestorationGraph.json'):shutil.copyfile(ROOT/'Doc'/name,OUT/('before-'+name))
targets=['00542152','005421c3','00542191','00542206','0048af80','00469be0'];lookup=runpy.run_path(str(ROOT/'Tools/Automation/Find-NativeExports765.py'))['find'](targets)
windows=json.loads((ROOT/'Tools/Artifacts/Save766/native-window-reuse-A.json').read_text());matches={a:[] for a in targets};count=0
for job in windows['jobs']:
    p=ROOT/job['export']['path'];assert sha(p)==job['export']['sha256']
    for w in json.loads(p.read_text())['windows']:
        count+=1;observed={i['address'] for i in w['instructions']}
        for a in targets:
            if int(a,16) in observed:matches[a].append(dict(path=job['export']['path'],start=w['start']))
assert lookup['acceptedJobs']==65 and count==137 and not any(lookup['addresses'].values()) and not any(matches.values())
create(OUT/'accepted-export-admission-A.json',dict(full=lookup,numericWindows=count,windowMatches=matches))
old='0x44c8b0L,0x561c4eL,0x5604acL,0x55e25fL';array=','.join('0x'+a.lstrip('0')+'L' for a in targets)
for name in ('launcher_save772a.py','NativeSave772A.java','test_save772a.py'):
    s=(HERE/name).read_text().replace('772a','776a').replace('772A','776A')
    if not name.startswith('launcher_'):assert old in s;s=s.replace(old,array)
    s=s.replace('fixed Data-array retirement and CRT cleanup allocation error conversion','fixed COM callsite-containing functions and native audio construction/SE reload')
    if name.endswith('.java'):
        s=s.replace('import java.nio.file.*;','import java.nio.file.*;\nimport java.nio.ByteBuffer;\nimport java.nio.ByteOrder;\nimport java.util.HashSet;')
        s=s.replace('StringBuilder facts=new StringBuilder();long workers=0;','StringBuilder facts=new StringBuilder(),siteFacts=new StringBuilder();HashSet<Long> seen=new HashSet<>();long workers=0;')
        before='''    Address entry=toAddr(target);Address windowEnd=entry.add(8191);AddressSet limit=new AddressSet(entry,windowEnd);
    if(!currentProgram.getMemory().contains(windowEnd))throw new IllegalStateException("Unmapped fixed code window");
    if(!new DisassembleCommand(entry,limit,true).applyTo(currentProgram,monitor))throw new IllegalStateException("Disassembly failed");
    Function f=getFunctionAt(entry);if(f==null)f=createFunction(entry,"NativeSave776A_"+Long.toHexString(target));
    if(f==null||f.getBody().getNumAddresses()>8192)throw new IllegalStateException("Missing/oversized function");'''
        after='''    Address requested=toAddr(target);Function f;
    boolean containing=target==0x542152L||target==0x5421c3L||target==0x542191L||target==0x542206L;
    if(containing){
     // These are pinned raw CALL candidates, never guessed function entries.
     f=getFunctionContaining(requested);Instruction site=getInstructionAt(requested);
     if(f==null||site==null||!site.getMnemonicString().equals("CALL"))throw new IllegalStateException("No analyzed containing function/CALL at fixed site");
     byte[] code=getBytes(requested,6);long iat=Integer.toUnsignedLong(ByteBuffer.wrap(code).order(ByteOrder.LITTLE_ENDIAN).getInt(2));
     long expected=(target==0x542152L||target==0x5421c3L)?0x574414L:0x574424L;
     if(Byte.toUnsignedInt(code[0])!=255||Byte.toUnsignedInt(code[1])!=21||iat!=expected)throw new IllegalStateException("Fixed COM CALL encoding/IAT mismatch");
    }else{
     Address end=requested.add(8191);AddressSet limit=new AddressSet(requested,end);
     if(!currentProgram.getMemory().contains(end)||!new DisassembleCommand(requested,limit,true).applyTo(currentProgram,monitor))throw new IllegalStateException("Disassembly failed");
     f=getFunctionAt(requested);if(f==null)f=createFunction(requested,"NativeSave776A_"+Long.toHexString(target));
    }
    if(f==null||f.getBody().getNumAddresses()>8192)throw new IllegalStateException("Missing/oversized function");
    Address entry=f.getEntryPoint();Address windowEnd=entry.add(8191);
    if(!currentProgram.getMemory().contains(windowEnd)||!f.getBody().contains(requested))throw new IllegalStateException("Fixed receiver/body bounds");
    if(siteFacts.length()>0)siteFacts.append(",");
    siteFacts.append("{\\"requested\\":").append(q(requested.toString())).append(",\\"entry\\":").append(q(entry.toString())).append(",\\"containing_only\\":").append(containing).append("}");
    if(!seen.add(entry.getOffset()))continue;'''
        assert before in s;s=s.replace(before,after)
        s=s.replace('String.format("%08x",target)','String.format("%08x",entry.getOffset())')
        mark='\\"functions\\":["+facts+"],';assert mark in s;s=s.replace(mark,'\\"requested_sites\\":["+siteFacts+"],'+mark)
    if name.startswith('test_'):
        mark='\n\ndef main():';assert mark in s
        extra='''
    def test_fixed_containing_sites_do_not_create_guessed_entries(self):
        text=(HERE/l.SCRIPT).read_text()
        self.assertIn('getFunctionContaining(requested)',text)
        self.assertIn('target==0x542152L||target==0x5421c3L||target==0x542191L||target==0x542206L',text)
        self.assertIn('No analyzed containing function/CALL at fixed site',text)
        self.assertIn('Fixed COM CALL encoding/IAT mismatch',text)
        self.assertIn('f.getBody().contains(requested)',text)
        self.assertIn('String.format("%08x",entry.getOffset())',text)
        self.assertIn('requested_sites',text)
'''
        s=s.replace(mark,'\n'+extra+mark)
    with (HERE/name.replace('772a','776a').replace('772A','776A')).open('x',encoding='utf-8') as f:f.write(s)
p=json.loads((HERE/'profile_save772a.json').read_text());p['operation']='native-save776a';p['source_sha256']={n:sha(HERE/n) for n in ('launcher_save776a.py','owned_job.py','NativeSave776A.java')};create(HERE/'profile_save776a.json',p)
scope='Exactly4rawCOMcandidates542152/5421C3/542191/542206:requirealready-analyzedcontainingfunctionandactualFF15CALLto574414/574424;nevercreatefunctionatthecandidate. Exportactualentry/fullbodyonceperentrywithrequested-site->entrymapping. PlusfixednativeaudioSEreload48AF80(caller48A200)andconstructor469BE0(caller413E50@414110). All65acceptedjobs292listings/137numericwindowscheckedfirst;MCP20outside. Reviewed772Adeltaonly:fixedarray/containingquery/actualentrymapping/dedup;8192bytes4096instructions/two30sC-hashonly/25percentCPU/2GiBjob/1GiBheap/600s/freshpins/quarantine/ownedprocessgatesunchanged.21safetychecksrequiredbeforelive. NoGameSystemsmetadatawriterwhilelive. No originalexecution/APIinvocation/content/semanticgrant;othercallers/COMsuccesscount/apartment/audio/privatecandidate/B7/nativegraphacceptanceremainopen.'
create(OUT/'native-operation-review-A.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,scope=scope,pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save776a.py','NativeSave776A.java','test_save776a.py','profile_save776a.json','owned_job.py')]))
with (HERE/'Save776.md').open('x',encoding='utf-8') as f:f.write('# COM containing-function and audio receiver batch776\n\n'+scope+'\n')
p=HERE/'OperatingMode.md';s=p.read_text();mark='Safe static/synthetic checks:\n';assert mark in s;p.write_text(s.replace(mark,mark+'\nFixed **`native-save776a`** under [Save776](Save776.md):4fixedCOMCALLcandidates→analyzedcontainingfunctions(no guessed entries),48AF80/469BE0;revieweddelta/21safetychecks/alllimitsretained. No arbitrarytarget/nativeexecution/semanticgrant.\n',1),encoding='utf-8')
print('776fixed6sites prepared;65acceptedjobs292listings/137windows reused;21safetychecks required.')
