"""Complete static audit of contiguous/interleaved codebook adds; no execution."""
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


allowed = set('PUSH POP MOV MOVSX AND SUB ADD XOR OR TEST CALL JMP RET LEA CMP JL JG JLE JGE JE JNE JS JNS JA SHR SAR NEG SBB DEC INC IMUL CDQ IDIV FLD FADD FSTP'.split())
decoder = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_32)
decoder.detail = True
instructions, spans, evidence, calls, writes, jumps = {}, [], [], [], [], []
for start, end, folder in [(0x5513E0, 0x5514F5, 'NativePacket402Functions'),
                            (0x551690, 0x551831, 'NativeSynthesis399Dependencies')]:
    path = art / folder / f'function-{start:08X}.txt'
    identity_path = path.parent / 'identity.json'
    identity = json.loads(identity_path.read_text(encoding='utf-8-sig'))
    assert identity['status'] == 'PASS_STATIC_EXPORT' and identity['originalSha256'] == original
    ref = next(r for r in identity['files'] if Path(r['path']).name == path.name)
    assert pin(path)['sha256'] == ref['sha256']
    text = path.read_text(encoding='utf-8-sig')
    assert f'body=[[{start:08x}, {end:08x}]]' in text
    rows = {}
    for line in text.split('DISASSEMBLY\n', 1)[1].split('DECOMPILATION', 1)[0].splitlines():
        match = re.fullmatch(r'([0-9a-fA-F]{8})\s+(\S+)\s*(.*)', line)
        if match:
            rows[int(match[1], 16)] = (match[2], match[3])
        else:
            assert not line.strip()
    raw, flags = locate(start, end-start+1)
    assert flags & 0x20000000
    code = data[raw:raw+end-start+1]
    decoded = list(decoder.disasm(code, start))
    assert len(decoded) == len(rows)
    cursor = start
    for ins in decoded:
        assert ins.address == cursor
        cursor += ins.size
        op = ins.mnemonic.upper()
        gh, args = rows[ins.address]
        assert op == {'JNZ': 'JNE', 'JZ': 'JE'}.get(gh, gh) and op in allowed, (hex(ins.address), op, gh)
        if op == 'CALL' or op.startswith('J'):
            assert len(ins.operands) == 1
            operand = ins.operands[0]
            if operand.type == X86_OP_IMM:
                target = operand.imm
                assert target == int(args, 16)
                if op == 'CALL':
                    assert target in {0x550FF0, 0x56E930, 0x56E9E0, 0x549520} and ins.imm_size == 4
                    calls.append(dict(instruction=ins.address, target=target, displacementOffset=ins.imm_offset))
                else:
                    assert target in rows
            else:
                assert op == 'JMP' and ins.address == 0x55147C and operand.type == X86_OP_MEM
                mem = operand.mem
                assert mem.base == 0 and ins.reg_name(mem.index) == 'edx' and mem.scale == 4 and mem.disp == 0x5514F8
                assert ins.disp_size == 4
                jumps.append(dict(instruction=ins.address, displacementOffset=ins.disp_offset))
        if op == 'RET':
            assert not ins.operands
        for operand in ins.operands:
            if operand.type != X86_OP_MEM:
                continue
            mem = operand.mem
            assert not mem.segment
            if ins.address == 0x55147C:
                continue
            assert mem.base and ins.reg_name(mem.base) in {'ebp', 'esp', 'eax', 'ecx', 'edx', 'ebx', 'esi', 'edi'}
            assert mem.disp in {0, 8, 12, 16, 20, 24, 28, 32, 36, 40, -1, -4, -8, -12}, (hex(ins.address), mem.disp)
            if op != 'LEA' and operand.access & CS_AC_WRITE:
                base_name = ins.reg_name(mem.base)
                assert base_name in {'ebp', 'eax', 'edi'}
                assert base_name == 'ebp' or op == 'FSTP'
                writes.append(dict(instruction=ins.address, base=base_name, displacement=mem.disp,
                                   index=ins.reg_name(mem.index) if mem.index else None, operation=op))
        instructions[ins.address] = ins
    assert cursor == end+1
    spans.append(dict(start=start, end=end, rawOffset=raw, length=len(code), sha256=sha(code), instructions=len(decoded)))
    evidence.extend([pin(path), pin(identity_path)])
raw, flags = locate(0x5514F8, 32)
targets = list(struct.unpack_from('<8I', data, raw))
assert targets == [0x5514DA, 0x5514CE, 0x5514C2, 0x5514B6, 0x5514AA, 0x55149E, 0x551492, 0x551483]
assert all(t in instructions for t in targets) and len(jumps) == 1 and len(calls) == 9
dependency = art / 'NativeBook407Acceptance.json'
prior = json.loads(dependency.read_text(encoding='utf-8-sig'))
assert prior['status'] == 'PASS_SCOPED_HUFFMAN_ENTRY_ORACLE'
for ref in prior['sources']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
evidence.append(pin(dependency))
result = dict(status='PASS_STATIC_CODEBOOK_VECTOR_AUDIT', originalSha256=original,
              spans=spans, instructionCount=len(instructions), calls=calls, writes=writes,
              jumpRelocations=jumps, jumpTable=dict(start=0x5514F8, rawOffset=raw, length=32,
                  sha256=sha(data[raw:raw+32]), targets=targets), evidence=evidence,
              scope='Static only, complete contiguous/interleaved add fragments. No execution, strided add/stack helpers, original setup, full PCM/audio/Unity/C3.',
              requiredDomain='Owned validated44byte book and packet tables as407, positive dim1..16, guarded finite valuelist used_entries*dim. '
                  'Contiguous n0..64 requires rounded-up whole-vector output extent ceil(n/dim)*dim. '
                  'Interleaved channels1..4,offset0..16,n0..64, positive divisors/no overflow; '
                  'Interleaved starts at floor(offset/ch), ends after reaching floor((offset+n)/ch), completing the final whole vector; '
                  'maximum written sample index is below floor((offset+n)/ch)+ceil(dim/ch)<=96, so128 owned samples/channel suffice. '
                  'Known padded packet input/cursor, per-call output and full state comparisons. '
                  'Only x87 FLD/FADD/FSTP floating operations; explicit24/53 nearest controls and complete caller restoration. '
                  'Direct packet/reverse/packed calls reused by exact identity, dimension switch table snapshotted and rewritten to private audited destinations.')
output.parent.mkdir(parents=True, exist_ok=True)
output.write_text(json.dumps(result, indent=2)+'\n', encoding='utf-8')
print(f'PASS:{len(instructions)} complete vector instructions,{len(calls)} reviewed calls,8 audited switch targets; no execution.')
