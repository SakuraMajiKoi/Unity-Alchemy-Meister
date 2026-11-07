"""Join bounded diagnostic switch blocks with the existing prefix, retaining scope."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save781';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def create(n,d):
    with (OUT/n).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
base=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/6a76cd2ada484378a65d4575ce8c8e62';p=base/'result.json';d=read(p);g=read(OUT/'before-SaveLoadRestorationGraph.json');safety=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/5de10760b83841bf938a256b8cfbf6d8/result.json';s=read(safety)
assert s['status']=='PASS' and s['tests']==21 and s['errors']==s['failures']==0
assert d['status']=='PASS' and d['process']['active_processes_after']==0 and d['process']['total_owned_processes']==4 and d['protected_input_sha256_after']==g['nativeImageSha256'] and d['acceptance']['repeat_equal']
parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];f=d['acceptance']['functions'][0];q=base/'exports/function-0048c120.txt';assert sha(q)==f['disassembly_sha256'];rows=parse(q.read_text());assert len(rows)==115
by={a:(op,v) for a,op,v in rows};export=base/'exports/save781a.json';assert sha(export)==d['export_sha256'];windows=read(export)['windows'];assert len(windows)==6
count=0
for w in windows:
    assert w['length']<=31 and len(w['instructions'])<=32
    for i in w['instructions']:
        a=f'{i["address"]:08x}';value=(i['op'],i['operands']);assert a not in by or by[a]==value;by[a]=value;count+=1
    g['supportingNativeWindows'][f'{w["start"]:08x}']=[dict(path=export.relative_to(ROOT).as_posix(),sha256=sha(export),start=w['start'],length=w['length'],entryMatch=False,scope='781pinnedcaseblockonly;notfunctionentryorsemanticpromotion')]
assert count==60 and len(by)==175
metadata=read(ROOT/'Tools/Artifacts/Save780/fixed-metadata-A.json');assert all(t['target'] in by for t in metadata['formatterTable']['targets'])
with (OUT/'diagnostic-joined-numeric-A.txt').open('x') as out:
    out.write('entry=0048c120\n')
    for a,(op,v) in sorted(by.items()):out.write(a+'  '+op+' '+v+'\n')
g['sourceJobs'].append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)));g=runpy.run_path(str(ROOT/'Tools/Automation/Audit-SaveLoadDomains780.py'))['build'](g)
g.setdefault('fixedIndirectTargetSets',[]).append(dict(function='0048c120',at='0048c2aa',metadata=dict(path='Tools/Artifacts/Save780/fixed-metadata-A.json',sha256=sha(ROOT/'Tools/Artifacts/Save780/fixed-metadata-A.json')),targets=[t['target'] for t in metadata['formatterTable']['targets']],instructions=dict(path='Tools/Artifacts/Save781/diagnostic-joined-numeric-A.txt',sha256=sha(OUT/'diagnostic-joined-numeric-A.txt')),scope='All121fixedtableindicesjoin175numericrows;genericgraphfrontierretained,notglobalABI/caller/lifetime/APIclosure.'))
create('restoration-graph-AB.json',g)
create('native-review-A.json',dict(status='PASS_SCOPED_DIAGNOSTIC_BLOCKS781',prefixInstructions=115,newBlockInstructions=60,joinedInstructions=175,safetyChecks=21,ownedProcessesRetired=4,stats=g['indexStats'],safety=dict(path=safety.relative_to(ROOT).as_posix(),sha256=sha(safety)),source=dict(path=export.relative_to(ROOT).as_posix(),sha256=sha(export)),scope='Sixpinnedtableblocksplusunchangednumericprefix;all7selectorchoicespresent. No originalcode/API/stringviewing/consumer-thread/global-lifetime/failure-isolationclosure. Existing5decoderbodiesreused,no redundantnewdecodercollection.'))
# Derive a small, versioned numeric interpreter from frozen756; no executable.
source=(ROOT/'Tools/Automation/NativeStringRecordMachine756.py').read_text()
source=source.replace("x=='BX'","re.fullmatch('[ABCD]X|[SD]I|BP',x)")
source=source.replace("if x=='BX':return self.r['EBX']&65535","if re.fullmatch('[ABCD]X|[SD]I|BP',x):return self.r['E'+x]&65535")
source=source.replace("elif x=='BX':self.r['EBX']=(self.r['EBX']&0xffff0000)|(v&65535)","elif re.fullmatch('[ABCD]X|[SD]I|BP',x):self.r['E'+x]=(self.r['E'+x]&0xffff0000)|(v&65535)")
# Previous replacement changes BX condition too; normalize its exact derived line.
source=source.replace("if re.fullmatch('[ABCD]X|[SD]I|BP',x):return self.r['EBX']&65535","if re.fullmatch('[ABCD]X|[SD]I|BP',x):return self.r['E'+x]&65535")
source=source.replace("elif re.fullmatch('[ABCD]X|[SD]I|BP',x):self.r['EBX']=(self.r['EBX']&0xffff0000)|(v&65535)","elif re.fullmatch('[ABCD]X|[SD]I|BP',x):self.r['E'+x]=(self.r['E'+x]&0xffff0000)|(v&65535)")
source=source.replace("'JBE','JGE')","'JBE','JGE','JA','JG')").replace("'JGE':self.sf==self.of}","'JGE':self.sf==self.of,'JA':not self.cf and not self.zf,'JG':not self.zf and self.sf==self.of}")
source=source.replace("if op=='MOV':self.put(a[0],self.get(a[1]))","if op in ('MOV','MOVZX'):self.put(a[0],self.get(a[1]))")
source=source.replace("            elif op=='RET':", "            elif op in ('MOVSB','MOVSW'):\n                width=1 if op=='MOVSB' else 2\n                self.write(self.r['EDI'],width,self.read(self.r['ESI'],width));self.r['EDI']+=width;self.r['ESI']+=width\n            elif op=='RET':")
with (OUT/'diagnostic-machine-A.py').open('x',encoding='utf-8') as out:out.write(source)
print(json.dumps(dict(status='REVIEWED781',joinedInstructions=175,newBlockInstructions=60,stats=g['indexStats'])))
