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
FUNCTIONS = [(0x548B50,0x548C9E,"NativeCodec378Numeric"),(0x56E830,0x56E84D,"NativeSynthesis420ReadInit")]
DIRECT_TARGETS = {0x547560,0x56E830,0x56EA10,0x5474F0}
ALLOWED_OPS = set('PUSH MOV SUB SBB POP CALL LEA ADD TEST JE JNE JLE JL CMP XOR INC NOP RET'.split())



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



decoder = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_32)
decoder.detail = True
instructions=[];spans=[];evidence=[];calls=[];indirect=[];reads=[];writes=[];branches=[];hist={}
for start,end,folder in FUNCTIONS:
    function=ART/folder/f'function-{start:08X}.txt'; identity_path=function.parent/'identity.json'
    identity=json.loads(identity_path.read_text(encoding='utf-8-sig'))
    assert identity['status']=='PASS_STATIC_EXPORT' and identity['originalSha256']==ORIGINAL_SHA
    ref=next(r for r in identity['files'] if Path(r['path']).name.lower()==function.name.lower())
    assert pin(function)['sha256']==ref['sha256']
    listing=function.read_text(encoding='utf-8-sig')
    assert f'body=[[{start:08x}, {end:08x}]]' in listing
    rows={}
    for line in listing.split('DISASSEMBLY\n',1)[1].split('DECOMPILATION',1)[0].splitlines():
        match=re.fullmatch(r'([0-9a-fA-F]{8})\s+(\S+)\s*(.*)',line)
        if match:rows[int(match[1],16)]=(match[2].upper(),match[3])
        else:assert not line.strip()
    raw,flags=locate(start,end-start+1);assert flags&0x20000000
    code=image[raw:raw+end-start+1];decoded=list(decoder.disasm(code,start));cursor=start
    assert len(rows)==len(decoded)
    for ins in decoded:
        assert ins.address==cursor;cursor+=ins.size
        op=ins.mnemonic.upper();gh,args_text=rows[ins.address]
        assert op=={'JZ':'JE','JNZ':'JNE'}.get(gh,gh) and op in ALLOWED_OPS,(hex(ins.address),op,gh)
        hist[op]=hist.get(op,0)+1
        if op=='CALL' or op.startswith('J'):
            assert len(ins.operands)==1;operand=ins.operands[0]
            if operand.type==X86_OP_REG:
                assert op=='CALL' and ins.address==0x548C93 and ins.reg_name(operand.reg)=='ecx'
                indirect.append(dict(instruction=ins.address,register='ecx',bundleSlotOffset=16))
            else:
                assert operand.type==X86_OP_IMM and operand.imm==int(args_text,16)
                if op=='CALL':
                    assert operand.imm in DIRECT_TARGETS and ins.imm_size==4
                    calls.append(dict(instruction=ins.address,target=operand.imm,displacementOffset=ins.imm_offset))
                else:
                    assert operand.imm in rows;branches.append(dict(instruction=ins.address,target=operand.imm))
        for operand in ins.operands:
            if operand.type!=X86_OP_MEM:continue
            mem=operand.mem;assert not mem.segment
            if mem.disp==0x5BFDE4:
                assert ins.address==0x548C87 and op=='MOV' and not operand.access&CS_AC_WRITE
                assert not mem.base and ins.reg_name(mem.index)=='edx' and mem.scale==4 and ins.disp_size==4
                reads.append(dict(instruction=ins.address,address=mem.disp,displacementOffset=ins.disp_offset,kind='indexed-mapping-registry'));continue
            assert mem.base and ins.reg_name(mem.base) in {'ebp','eax','ebx','ecx','edx','esi','edi'}
            assert -8<=mem.disp<=0x220 and (not mem.index or (ins.reg_name(mem.index) in {'eax','edx','edi'} and mem.scale==4))
            if op!='LEA' and operand.access&CS_AC_WRITE:
                assert op=='MOV' and not (mem.index and ins.address!=0x548C60)
                writes.append(dict(instruction=ins.address,base=ins.reg_name(mem.base),index=ins.reg_name(mem.index) if mem.index else None,displacement=mem.disp))
        if op=='RET':assert not ins.operands
    assert cursor==end+1
    spans.append(dict(start=start,end=end,rawOffset=raw,length=len(code),sha256=sha(code),instructions=len(decoded)))
    instructions.extend(decoded);evidence.extend([pin(function),pin(identity_path)])
assert len(calls)==8 and {c['target'] for c in calls}==DIRECT_TARGETS
assert sum(c['target']==0x56EA10 for c in calls)==4
assert sum(c['target']==0x5474F0 for c in calls)==2
assert len(indirect)==1 and len(reads)==1
for name in ['NativePacket404Acceptance.json','NativeArena413Acceptance.json','NativeMapping419Acceptance.json']:
    manifest=ART/name;payload=json.loads(manifest.read_text(encoding='utf-8-sig'))
    assert payload['status'].startswith('PASS_SCOPED_')
    for section in ('sources','static','reports','regressions'):
        for ref in payload.get(section,[]):assert pin(ROOT/ref['path'])['sha256']==ref['sha256'],ref['path']
    evidence.append(pin(manifest))
public=ART/'NativeCodec381Sources/vorbis/lib/synthesis.c'
source_id=json.loads((ART/'NativeCodec381Sources/identity.json').read_text(encoding='utf-8-sig'))
ref=next(r for r in source_id['files'] if r['path']==public.relative_to(ROOT).as_posix())
assert pin(public)['sha256']==ref['sha256'];evidence.append(pin(public))
result=dict(status='PASS_STATIC_SYNTHESIS_ENTRY_AUDIT',originalSha256=ORIGINAL_SHA,spans=spans,instructionCount=len(instructions),directCalls=calls,indirectCalls=indirect,registryReads=reads,memoryWrites=writes,branchTargets=branches,mnemonicCounts=hist,evidence=evidence,
 scope='Static only; complete packet synthesis entry and read initialization. No native code/initializer/process executed.',
 requiredDomain='Owned x86 block112/DSP112/info/setup/backend/mode/map/packet32 graphs. Header type/mode/window preflight before unsafe indexed graph access; supported modes and map0 registry+16. Root invokes arena ripcord, initializes packet reader, reads1/modebits/optional1+1, returns -135 nonaudio/-136 mode EOF or next-window EOF; no invented restoration. It writes mode40/W28/lW24/nW32, granule48/52, packetno-minus3 low/high56/60 with SUB/SBB, eof44, pcmend36 and pcm0. PCM pointer array channels*4 and each block*4 arena allocations;256/2048 blocks require request8..8192 unlike old413 wrapper4096-domain. Actual native allocation/ripcord bytes reuse413, extended request extent needs fresh owned proof. Guarded complete input with known padding; truncated floor mapping excluded. Registry5BFDE4 callback bundle16 fixture-owned; actual native initialization unknown. Native/public full normalized arena comparison must account for PCM pointer arrays inside payloads. Native setup, synthesis overlap/fullstream PCM/audio/persistence/Unity/C3 unproved.')
output.parent.mkdir(parents=True,exist_ok=True);output.write_text(json.dumps(result,indent=2)+'\n')
print(f'PASS_STATIC_SYNTHESIS_ENTRY_AUDIT:{len(instructions)} instructions;8 direct,1 indirect,1 registry; no execution')
