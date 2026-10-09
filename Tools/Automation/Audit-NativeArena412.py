"""Complete block arena allocation/retirement audit; no execution."""
from pathlib import Path
import argparse
import hashlib
import json
import re
import struct
import capstone
from capstone import CS_AC_WRITE
from capstone.x86 import X86_OP_IMM, X86_OP_MEM

root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'
parser = argparse.ArgumentParser()
parser.add_argument('--output', required=True)
output = (root / parser.parse_args().output).resolve()
assert output.is_relative_to((root / 'Tools/Artifacts').resolve()) and not output.exists()
sha = lambda b: hashlib.sha256(b).hexdigest().upper()
data = (root / 'Original Translated Game/age.exe').read_bytes()
original = '977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4'
assert sha(data) == original
pe = struct.unpack_from('<I', data, 60)[0]
assert data[pe:pe+4] == b'PE\0\0' and struct.unpack_from('<H', data, pe+4)[0] == 0x14c
optional = pe+24
base = struct.unpack_from('<I', data, optional+28)[0]
assert base == 0x400000
table = optional+struct.unpack_from('<H', data, pe+20)[0]
sections = []
for i in range(struct.unpack_from('<H', data, pe+6)[0]):
    _, virtual, size, raw = struct.unpack_from('<IIII', data, table+i*40+8)
    sections.append((base+virtual, size, raw, struct.unpack_from('<I', data, table+i*40+36)[0]))


def locate(address, length):
    matches = [(raw+address-start, flags) for start, size, raw, flags in sections
               if start <= address and address+length <= start+size]
    assert len(matches) == 1 and matches[0][0]+length <= len(data)
    return matches[0]


def pin(path):
    return dict(path=path.relative_to(root).as_posix(), sha256=sha(path.read_bytes()))


allowed=set('PUSH POP MOV AND SUB ADD XOR TEST CALL RET LEA CMP JLE JE JNE'.split())
decoder=capstone.Cs(capstone.CS_ARCH_X86,capstone.CS_MODE_32);decoder.detail=True
instructions,spans,evidence,calls={ },[],[],[]
for start,end,folder in [(0x5474F0,0x547555,'NativePacket402Functions'),(0x547560,0x5475C2,'NativeArena412Functions')]:
    path=art/folder/f'function-{start:08X}.txt';identity_path=path.parent/'identity.json'
    identity=json.loads(identity_path.read_text(encoding='utf-8-sig'))
    assert identity['status']=='PASS_STATIC_EXPORT' and identity['originalSha256']==original
    ref=next(r for r in identity['files'] if Path(r['path']).name==path.name)
    assert pin(path)['sha256']==ref['sha256']
    text=path.read_text(encoding='utf-8-sig');assert f'body=[[{start:08x}, {end:08x}]]' in text
    rows={}
    for line in text.split('DISASSEMBLY\n',1)[1].split('DECOMPILATION',1)[0].splitlines():
        match=re.fullmatch(r'([0-9a-fA-F]{8})\s+(\S+)\s*(.*)',line)
        if match:rows[int(match[1],16)]=(match[2],match[3])
        else:assert not line.strip()
    raw,flags=locate(start,end-start+1);assert flags&0x20000000
    code=data[raw:raw+end-start+1];decoded=list(decoder.disasm(code,start));assert len(decoded)==len(rows)
    cursor=start
    for ins in decoded:
        assert ins.address==cursor;cursor+=ins.size
        op=ins.mnemonic.upper();gh,args=rows[ins.address]
        assert op=={'JZ':'JE','JNZ':'JNE'}.get(gh,gh) and op in allowed,(hex(ins.address),op,gh)
        if op=='CALL' or op.startswith('J'):
            assert len(ins.operands)==1 and ins.operands[0].type==X86_OP_IMM
            target=ins.operands[0].imm;assert target==int(args,16)
            if op=='CALL':
                assert target in {0x55C713,0x55B5EB,0x55C998} and ins.imm_size==4
                calls.append(dict(instruction=ins.address,target=target,displacementOffset=ins.imm_offset))
            else:assert target in rows
        if op=='RET':assert not ins.operands
        for operand in ins.operands:
            if operand.type!=X86_OP_MEM:continue
            mem=operand.mem;assert not mem.segment and mem.base
            if op=='LEA':
                assert ins.address==0x547505 and ins.reg_name(mem.base)=='ebx' and ins.reg_name(mem.index)=='edi' and mem.scale==1 and mem.disp==0
                continue
            assert not mem.index
            assert ins.reg_name(mem.base) in {'ebp','eax','esi','edi'} and mem.disp in {0,4,8,12,68,72,76,80,84},(hex(ins.address),ins.reg_name(mem.base),mem.disp)
            if op!='LEA' and operand.access&CS_AC_WRITE:
                assert op in {'MOV','ADD'} and ins.reg_name(mem.base) in {'eax','esi','edi'}
        instructions[ins.address]=ins
    assert cursor==end+1
    spans.append(dict(start=start,end=end,rawOffset=raw,length=len(code),sha256=sha(code),instructions=len(decoded)))
    evidence.extend([pin(path),pin(identity_path)])
assert len(calls)==5
public=art/'NativeCodec381Sources/vorbis/lib/block.c'
public_identity=json.loads((public.parents[2]/'identity.json').read_text(encoding='utf-8-sig'))
ref=next(r for r in public_identity['files'] if r['path']==public.relative_to(root).as_posix())
assert pin(public)['sha256']==ref['sha256'];evidence.append(pin(public))
result=dict(status='PASS_STATIC_BLOCK_ARENA_AUDIT',originalSha256=original,spans=spans,instructionCount=len(instructions),calls=calls,evidence=evidence,
    scope='Static only. Complete arena allocation/ripcord; three original CRT allocator targets must redirect to owned Cdecl successful bounded malloc/free/realloc callbacks. No original CRT/OS/live block init/full PCM/audio/Unity/C3.',
    requiredDomain='Owned block layout through offset84, guarded full public x86 struct; localstore68/top72/capacity76/totaluse80/reap84. Nonnegative bounded sizes/cursors/totals, requests0..4096 with8byte alignment, no signed overflow. All store/link pointers owned; linked list acyclic bounded128nodes; allocator succeeds with known guarded storage. Link stride8: store0/next4. Allocation retains old store and adds old USED top to total, new capacity aligned request exactly. Ripcord frees stores then zeroes/frees links; consolidates current capacity+total only if total nonzero, then total/top/reap0. Exact callback order/size/normalized pointers and whole guarded state/data required. Original malloc failure/heap behavior and unspecified new storage remain unproved; known fill is fixture-only.')
output.parent.mkdir(parents=True,exist_ok=True);output.write_text(json.dumps(result,indent=2)+'\n',encoding='utf-8')
print(f'PASS:{len(instructions)} arena allocation/retirement instructions,5 owned allocator dependencies; no execution.')
