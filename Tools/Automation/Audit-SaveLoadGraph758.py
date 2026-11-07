"""Versioned observed restoration graph; static inventory is not semantic closure.

Only accepted pinned numeric exports, fixed native image import metadata and
opcode-handler metadata are consulted. No assets/strings/disassembly C emitted.
"""
from pathlib import Path
import collections,hashlib,json,re,runpy,shutil,struct,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save758'
if sys.argv[1:]==['--resume-metadata-fix']:
    assert (OUT/'metadata-reader-failure.json').is_file() and not (OUT/'restoration-graph-A.json').exists()
else:
    assert not sys.argv[1:];OUT.mkdir(exist_ok=False)
ATT=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts';PIN='977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
checklist=read(ROOT/'Doc/SaveLoadChecklist.json')
if not (OUT/'checklist-before.json').exists():shutil.copyfile(ROOT/'Doc/SaveLoadChecklist.json',OUT/'checklist-before.json')
parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];coverage=runpy.run_path(str(ROOT/'Tools/Automation/NativeFunctionCoverage749.py'))['coverage']
peModule=runpy.run_path(str(ROOT/'Tools/Automation/Inspect-NativeLoad741.py'));image=peModule['IMAGE'];data=image.read_bytes();assert len(data)<=16*1024*1024 and sha(image)==PIN;pe=peModule['Pe'](data);imports={e['iat']:e for e in pe.imports()}
peAt=struct.unpack_from('<I',data,0x3c)[0];count=struct.unpack_from('<H',data,peAt+6)[0];optional=struct.unpack_from('<H',data,peAt+20)[0];sections=[]
for i in range(count):
    at=peAt+24+optional+i*40;va,rawSize,raw=struct.unpack_from('<III',data,at+12);flags=struct.unpack_from('<I',data,at+36)[0]
    if flags&0x20000000:sections.append((pe.base+va,pe.base+va+rawSize))
def native(a):return any(lo<=int(a,16)<hi for lo,hi in sections)
index=collections.defaultdict(list);rejected=[];jobs=[]
# Metadata-only indexing; text is parsed only for selected reachable exports.
for result in sorted(ATT.glob('*/result.json')):
    if result.stat().st_size>1024*1024:continue
    raw=result.read_bytes()
    try:d=json.loads(raw.decode('utf-16' if raw[:2] in (b'\xff\xfe',b'\xfe\xff') else 'utf-8-sig'))
    except (UnicodeError,json.JSONDecodeError):
        rejected.append(dict(job=result.parent.name,reason='Unreadable/malformed retained result metadata',sha256=sha(result)));continue
    if not isinstance(d,dict):continue
    if d.get('status')!='PASS' or d.get('process',{}).get('active_processes_after')!=0:continue
    facts=d.get('acceptance',{}).get('functions',[])
    if not facts:continue
    if d.get('protected_input_sha256_after')!=PIN:
        rejected.append(dict(job=result.parent.name,reason='No matching pinned original image identity in completed result'));continue
    jobs.append(dict(path=result.relative_to(ROOT).as_posix(),sha256=sha(result)))
    for f in facts:
        address=f.get('address');p=result.parent/'exports'/('function-'+str(address)+'.txt')
        if not isinstance(address,str) or not re.fullmatch('[0-9a-f]{8}',address) or not native(address):
            rejected.append(dict(job=result.parent.name,address=address,reason='Not a native executable-section address'));continue
        if not p.is_file() or p.stat().st_size>1024*1024 or sha(p)!=f.get('disassembly_sha256'):
            rejected.append(dict(job=result.parent.name,address=address,reason='Missing/oversized/hash-mismatched export'));continue
        index[address].append(dict(address=address,path=p.relative_to(ROOT).as_posix(),sha256=sha(p),instructions=f['instructions']))
opcodes=read(ROOT/'Doc/Game Systems/OpcodeInventory.json')['rows']
roots=[dict(address='0040faa0',role='Numbered native writer/loader all branches',requirements=['U01','U02','V06','A16','W03','W06']),dict(address='00418360',role='Callback/script return dispatch',requirements=['V06','V07','V08']),dict(address='00416f10',role='Saved-source AE continuation marker',requirements=['V07','V08']),dict(address='0040f0c0',role='Saved-source entry and reader completion',requirements=['R08','V07']),dict(address='00411a40',role='Host manager pump entry',requirements=['A18','R11','U03','U04']),dict(address='00413e50',role='VM constructor/native unsaved owners',requirements=['R02','U03','R11']),dict(address='00435e90',role='Image pixel restoration surface operations',requirements=['X04','X10','A16'])]
for op in opcodes:
    if op['opcode'] in (0x1a0,0x1a1,0x1a2,0x1ab,0x1ac,0x1ad,0x1ae,0x1af):roots.append(dict(address=op['native_handler'][2:].lower(),role=op['opcode_hex']+' persistence-family inventory seed, not semantic acceptance',requirements=['U02','V10','L02','W06']))
queue=collections.deque(r['address'] for r in roots);seen=set();nodes=[];edges=[];frontiers=[];visitedExports=[]
while queue:
    address=queue.popleft()
    if address in seen:continue
    seen.add(address)
    if address not in index:
        nodes.append(dict(address=address,state='missing-native-export',semanticState='unassessed'));frontiers.append(dict(function=address,kind='missing-native-export'));continue
    candidates=[]
    for f in index[address]:
        text=(ROOT/f['path']).read_text();rows=parse(text);assert len(rows)==f['instructions'];c=coverage(text)
        # Favor direct listing closure, then fuller retained evidence. Preserve all alternatives.
        score=(not c['fallOff'] and not c['outsideConditionalBranches'],len(rows),f['path']);candidates.append((score,f,rows,c))
    _,f,rows,c=max(candidates,key=lambda x:x[0]);visitedExports.append(f);starts={a for a,op,v in rows};node=dict(address=address,state='pinned-numeric-export',semanticState='requires-contract-review',source=f,coverage=c,alternatives=[e for e in index[address] if e['path']!=f['path']]);nodes.append(node)
    if c['fallOff'] or c['outsideConditionalBranches']:frontiers.append(dict(function=address,kind='incomplete-direct-listing',detail=c))
    for at,op,v in rows:
        if op!='CALL' and not(op=='JMP' and (not v.startswith('0x') or v[2:].zfill(8) not in starts)):continue
        match=re.fullmatch('0x([0-9a-f]+)',v);iat=re.fullmatch(r'dword ptr \[0x([0-9a-f]+)\]',v)
        if match:
            target=match[1].zfill(8);edge=dict(function=address,at=at,kind='direct-call' if op=='CALL' else 'tail-call',target=target);edges.append(edge)
            if native(target):queue.append(target)
            else:frontiers.append(dict(function=address,at=at,kind='direct-target-outside-native-code',target=target))
        elif iat and iat[1].zfill(8) in imports:
            target=iat[1].zfill(8);edges.append(dict(function=address,at=at,kind='import-contract-boundary',iat=target,imported=imports[target]));frontiers.append(dict(function=address,at=at,kind='import-contract-not-automatically-closed',iat=target))
        else:
            edges.append(dict(function=address,at=at,kind='unresolved-indirect',operand=v));frontiers.append(dict(function=address,at=at,kind='unresolved-indirect',operand=v))
    if c['indirectBranches']:frontiers.append(dict(function=address,kind='indirect-branch-table-needs-pinned-targets',branches=c['indirectBranches']))
    if len(seen)>4096 or len(edges)>32768:raise ValueError('Bounded graph budget exhausted')
facts=dict(schema=1,version=1,session='20261027-758',status='OBSERVED_LOWER_BOUND_NOT_COMPLETE',nativeImageSha256=PIN,roots=roots,nodes=nodes,edges=edges,frontiers=frontiers,requirements=[dict(id=e['id'],group=e['group'],state=e['state'],target_level=e['target_level'],revealed_by=e['revealed_by'],blocking_dependencies=e['blocking_dependencies']) for e in checklist['requirements']],indexStats=dict(acceptedJobs=len(jobs),nativeFunctionAddresses=len(index),reachableNodes=len(nodes),pinnedReachableExports=len(visitedExports),edges=len(edges),frontiers=len(frontiers)),sourceJobs=jobs,rejectedMetadata=rejected,scope='Observed directCALL/tail graph only. All-branch overapproximation,not path/alias/ABI/exception/type/effect proof. Roots are initial scope seeds,not exhaustive persistence callers. Imports/virtual dispatch/exception/async/device/constructor and semantic completeness stayopen. Existingexport selection is numericcoverageheuristic,neversemanticacceptance. Protectedcontent is notresolved. No nativeexecution or runtimechange;757A currentverifiedbinary.')
create(OUT/'restoration-graph-A.json',facts)
create(OUT/'input-pins-A.json',dict(exports=visitedExports,tools=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in (Path(__file__),ROOT/'Tools/Automation/NativeLoadEffectInventory747.py',ROOT/'Tools/Automation/NativeFunctionCoverage749.py',ROOT/'Tools/Automation/Inspect-NativeLoad741.py',ROOT/'Doc/Game Systems/OpcodeInventory.json')]))
# Record the refused MCP parameter query; smaller corrected pages succeeded.
p=OUT/'mcp-limit-refusal.json';create(p,dict(raw='MCP list_functions(limit32,offset0) refused without operation. Corrected to two bounded10-entry pages after identifying endpoint guard. No unchanged retry;identity verified first;20function catalog remains limited.'))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json');h['record_failure'](ROOT,dict(test='Save758 MCP argument limit',build='758tooling',subsystem='research-MCP',classification='Refused over-limit bounded query',normalized_signature='list_functions limit32 refused',raw_signature=read(p)['raw'],evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),registry);h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
print(json.dumps(dict(status=facts['status'],stats=facts['indexStats'],missing=sum(n['state']=='missing-native-export' for n in nodes),indirect=sum(e['kind']=='unresolved-indirect' for e in edges))))
