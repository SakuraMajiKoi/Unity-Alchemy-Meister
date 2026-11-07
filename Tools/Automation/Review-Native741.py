"""Pin complete numeric observations and retain transitive unknowns explicitly."""
from pathlib import Path
import hashlib,json,re
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save741'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def create(p,v):
    with p.open('x',encoding='utf-8') as f:json.dump(v,f,indent=2);f.write('\n')
sets=[('A','4e215b181c5a4c6dab7116b1c7e65f01'),('B','be4c0d5dd784445c84d6f9e3e831a10c')]
rows=[];selected={};instructions={}
for stage,nonce in sets:
    attempt=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'/nonce
    outcome=read(attempt/'result.json');assert outcome['status']=='PASS' and outcome['process']['active_processes_after']==0
    for fact in read(attempt/('exports/save741'+stage.lower()+'.json'))['functions']:
        p=attempt/'exports'/('function-'+fact['address']+'.txt');assert sha(p)==fact['disassembly_sha256']
        parsed=[re.fullmatch(r'([0-9a-f]{8})\s+(\S+)\s*(.*)',s).groups() for s in p.read_text().splitlines() if re.match(r'^[0-9a-f]{8}  ',s)]
        assert len(parsed)==fact['instructions'];starts={at for at,_,_ in parsed}
        row=dict(stage=stage,address=fact['address'],path=p.relative_to(ROOT).as_posix(),sha256=sha(p),instructions=len(parsed),calls=[dict(at=at,operand=operand) for at,op,operand in parsed if op=='CALL'],directBranchesOutsideListing=[dict(at=at,target=operand) for at,op,operand in parsed if op.startswith('J') and operand.startswith('0x') and operand[2:].zfill(8) not in starts],indirectBranches=[dict(at=at,operand=operand) for at,op,operand in parsed if op.startswith('J') and not operand.startswith('0x')])
        rows.append(row);selected[fact['address']]=row;instructions[fact['address']]=starts
assert len(rows)==9 and len(selected)==8 and sum(x['instructions'] for x in rows)==868
assert sum(x['instructions'] for x in selected.values())==754
tables=read(OUT/'native-fixed-pe-C.json')['tables']
assert all(set(x['targets'])<=instructions['004348f0'] for x in tables)
assert selected['004348f0']['instructions']==497 and not selected['004348f0']['directBranchesOutsideListing']
findings={
    '00403680':'Receiver pixel pointer+43C freed through pinned57409C=KERNEL32.LocalFree,then pointer set0. No native clock/voice/BGM call in this helper.',
    '00403a70':'Deleting-destructor wrapper:403A60then optional556960when low flag1set. Distinct from just returning buffer. CRT delete tail remains explicit.',
    '00403a60':'Restores private helper vtable574850 then tailjumps403680. Same receiver;joined destructor route now explicit.',
    '00434760':'Formats numeric surface-type argument to global5C91F0 via pinnedUSER32.wsprintfA;no engine receiver use in listing. No format string bytes read/exported.',
    '004348f0':'497instructions after43explicit case pointers across two bounded tables;all43targets/direct branches listed. Reads renderer+600 result;copies/formats error bytes into global5C9208;only direct import call wsprintfA. Error strings neither decoded nor exported. Wider callback476650 remains distinct and unresolved.',
    '00556960':'Tail wrapper jumps55B5EB;free/heap/error effects not closed by wrapper name.',
    '00556a50':'Ordinary bounded destination fill visible;zero fill>=128may tailjump55CBB8depending global5CE848. CPU-specific path must remain unresolved,not called pure based only on main loop.',
    '00556ef0':'Source/destination/length and overlap-directed forward/backward copy routes visible. Fixed copy-case tables and55DFC2CPU path absent from listing;not a complete primitive contract or proof of all writes.'}
create(OUT/'native-review-A.json',dict(status='REVIEWED_PARTIAL_NATIVE_EFFECT_CLOSURE',exports=rows,finalFunctions=list(selected.values()),listedInstructions=868,finalDistinctFunctionInstructions=754,finalDistinctFunctions=8,findings=findings,
    virtualAbi=read(OUT/'official-abi-observations.json')['abi'],
    resolvedNamedEdges=['574210ReadFile','574320wsprintfA','574208LocalAlloc','57422CGlobalAlloc','574234GlobalFree','5740B8Sleep','57409CLocalFree','574850firstslot403A70→403A60→403680','435F2BIDirectDrawSurface3.Lock','43679FIDirectDrawSurface3.Unlock','4348F0all43casepointers/byteindexbounds'],
    unresolved=[dict(revealed_by=['X10','A16'],dependency='55B5EBCRTfree tail;55CBB8/55DFC2CPU-specific fill/copy tails;556EF0copy-case tables;not reviewed here.'),dict(revealed_by=['X10','X04','R02'],dependency='Full renderer/allocation alias bounds,otherformat/animation paths and resource-error/476650callback effects remain unclosed.'),dict(revealed_by=['A16','A18','R03','X07'],dependency='NativeSleep0can yield and elapsed wall time is not zero;no frozen/translated candidate clock,caller native timestamp or complete host40pump contract follows from snapshotOrigin0.')],
    scope='Read-only numeric/PE/ABI research only. Native collection success,source review,component parser safety and actual resumed gameplay are distinct. No runtime change,newUnity execution,B7/AE/fullcallback/adoption/writing or full graph closure.'))
print('Reviewed8distinctfunctions/754finalinstructions;renderer43casepointerscovered. Native preservation/clock and X10remainopen.')
