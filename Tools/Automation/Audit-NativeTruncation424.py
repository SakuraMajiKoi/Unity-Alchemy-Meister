"""Static bounded audit of native synthesis packet entry/read initialization; never executes age.exe."""
from pathlib import Path
import argparse
import hashlib
import json
import re
import struct

import capstone
from capstone import CS_AC_WRITE
from capstone.x86 import X86_OP_IMM, X86_OP_MEM, X86_OP_REG


ROOT = Path.cwd()
ART = ROOT / "Tools/Artifacts/CombatC3Animated"
ORIGINAL_SHA = "977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4"
SPANS=[(0x557C30,0x557C4B),(0x557C66,0x557CDA)]
ALLOWED_OPS=set('CMP JE JNE JNS PUSH MOV SUB AND FSTP CVTTSD2SI LEAVE RET FLD FST FISTP FILD TEST FSUBP XOR ADD ADC SBB JMP'.split())



def sha(blob):
    return hashlib.sha256(blob).hexdigest().upper()


def pin(path):
    blob = path.read_bytes()
    return {"path": path.relative_to(ROOT).as_posix(), "sha256": sha(blob)}


parser = argparse.ArgumentParser()
parser.add_argument("--output", required=True, help="fresh JSON path under Tools/Artifacts")
args = parser.parse_args()
output = (ROOT / args.output).resolve()
assert output.is_relative_to((ROOT / "Tools/Artifacts").resolve()) and not output.exists()

# Read-only byte identity and PE layout; no loader, mapping, or execution.
image = (ROOT / "Original Translated Game/age.exe").read_bytes()
assert sha(image) == ORIGINAL_SHA
pe = struct.unpack_from("<I", image, 60)[0]
assert image[pe:pe + 4] == b"PE\0\0" and struct.unpack_from("<H", image, pe + 4)[0] == 0x14C
base = struct.unpack_from("<I", image, pe + 24 + 28)[0]
assert base == 0x400000
section_table = pe + 24 + struct.unpack_from("<H", image, pe + 20)[0]
sections = []
for i in range(struct.unpack_from("<H", image, pe + 6)[0]):
    _, va, virtual_size, raw = struct.unpack_from("<IIII", image, section_table + i * 40 + 8)
    flags = struct.unpack_from("<I", image, section_table + i * 40 + 36)[0]
    sections.append((base + va, virtual_size, raw, flags))


def locate(address, size):
    found = [(raw + address - start, flags) for start, length, raw, flags in sections
             if start <= address and address + size <= start + length]
    assert len(found) == 1 and found[0][0] + size <= len(image)
    return found[0]




function=ART/'NativeCoefficient392Crt/function-00557C30.txt';identity_path=function.parent/'identity.json'
identity=json.loads(identity_path.read_text(encoding='utf-8-sig'))
assert identity['status']=='PASS_STATIC_EXPORT' and identity['originalSha256']==ORIGINAL_SHA
ref=next(r for r in identity['files'] if Path(r['path']).name.lower()==function.name.lower())
assert pin(function)['sha256']==ref['sha256']
listing=function.read_text(encoding='utf-8-sig');assert 'body=[['+'] ['.join(f'{a:08x}, {b:08x}' for a,b in SPANS)+']]' in listing
rows={}
for line in listing.split('DISASSEMBLY\n',1)[1].split('DECOMPILATION',1)[0].splitlines():
    match=re.fullmatch(r'([0-9a-fA-F]{8})\s+(\S+)\s*(.*)',line)
    if match:rows[int(match[1],16)]=(match[2].upper(),match[3])
    else:assert not line.strip()
decoder=capstone.Cs(capstone.CS_ARCH_X86,capstone.CS_MODE_32);decoder.detail=True
spans=[];hist={};reads=[];writes=[];branches=[];count=0
for start,end in SPANS:
    raw,flags=locate(start,end-start+1);assert flags&0x20000000
    code=image[raw:raw+end-start+1];decoded=list(decoder.disasm(code,start));cursor=start
    for ins in decoded:
        assert ins.address==cursor;cursor+=ins.size;count+=1
        op=ins.mnemonic.upper();gh,args_text=rows[ins.address]
        assert op=={'JZ':'JE','JNZ':'JNE'}.get(gh,gh) and op in ALLOWED_OPS,(hex(ins.address),op,gh)
        hist[op]=hist.get(op,0)+1
        if op.startswith('J'):
            assert len(ins.operands)==1 and ins.operands[0].type==X86_OP_IMM
            target=ins.operands[0].imm;assert target==int(args_text,16) and target in rows
            branches.append(dict(instruction=ins.address,target=target))
        for operand in ins.operands:
            if operand.type!=X86_OP_MEM:continue
            mem=operand.mem;assert not mem.segment and not mem.index
            if not mem.base:
                assert ins.address==0x557C30 and op=='CMP' and mem.disp==0x5CE848 and not operand.access&CS_AC_WRITE
                reads.append(dict(instruction=ins.address,address=mem.disp,displacementOffset=ins.disp_offset,kind='raw-SSE-conversion-flag'));continue
            assert ins.reg_name(mem.base)=='esp' and mem.disp in {0,16,20,24},(hex(ins.address),mem.disp)
            if operand.access&CS_AC_WRITE:
                assert op in {'FST','FSTP','FISTP'};writes.append(dict(instruction=ins.address,base='esp',displacement=mem.disp,size=operand.size))
        if op=='RET':assert not ins.operands
    assert cursor==end+1
    spans.append(dict(start=start,end=end,rawOffset=raw,length=len(code),sha256=sha(code),instructions=len(decoded)))
assert count==len(rows) and len(reads)==1 and hist.get('CALL',0)==0
init_path=ART/'NativeInteger424InitializerAudit/audit.json';init=json.loads(init_path.read_text(encoding='utf-8-sig'))
assert init['status']=='PASS_STATIC_CRT_SSE_INITIALIZATION' and init['initializer']['start']==0x55CC72 and init['initializer']['storedRawBoolAddress']==0x5CE848
assert next(r['target'] for r in init['initializationTable']['entries'] if r['address']==0x574450)==0x55CC72
assert next(r['target'] for r in init['initializationTable']['entries'] if r['address']==0x574454)==0x55E2EA
for ref in init['evidence']:assert pin(ROOT/ref['path'])['sha256']==ref['sha256']
result=dict(status='PASS_STATIC_NATIVE_TRUNCATION_AUDIT',originalSha256=ORIGINAL_SHA,spans=spans,instructionCount=count,globalReads=reads,memoryWrites=writes,branchTargets=branches,mnemonicCounts=hist,evidence=[pin(function),pin(identity_path),pin(init_path)]+init['evidence'],
 scope='Static complete truncation helper and separately pinned initializer/import/order; no original code/process executed.',
 requiredDomain='ST0 finite bounded product for signed32 truncation; preserve lower x87 stack entries and restore complete caller FPU/SSE environment. Raw conversion flag5CE848 nonzero chooses FSTP double/CVTTSD2SI; zero uses ambient nearest x87 FISTP64 plus fractional sign correction. Native helper never changes CW; both raw flag profiles must be explicit. Stack frame aligns ESP down8 or16 after reserving8 or32; committed writable owned stack needs bounded extra alignment plus return frame. Only relative branches inside complete fragments; gap trapped. Sole global operand redirects to guarded owned raw flag initialized by the separately audited55CC72 feature10 callback, or labelled0/1 fixture. This flag differs from trig5CE844. Initializer is CRT574450 before trig574454, returns0; static startup order does not prove live original execution. No native PCM converter/source/Unity/production acceptance.')
output.parent.mkdir(parents=True,exist_ok=True);output.write_text(json.dumps(result,indent=2)+'\n')
print(f'PASS_STATIC_NATIVE_TRUNCATION_AUDIT:{count}instructions;2fragments;1rawflag;no execution')
