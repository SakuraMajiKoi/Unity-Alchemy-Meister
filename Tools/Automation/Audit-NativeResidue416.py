"""Static residue0/1/2 inverse dispatch and complete body audit; no execution."""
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
optional = pe + 24
base = struct.unpack_from('<I', data, optional+28)[0]
assert base == 0x400000
table = optional + struct.unpack_from('<H', data, pe+20)[0]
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


allowed = set('PUSH POP MOV AND SUB ADD XOR TEST CALL JMP RET LEA CMP JL JLE JGE JE JNE SHL DEC INC IMUL CDQ IDIV'.split())
decoder = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_32)
decoder.detail = True
instructions, spans, evidence, calls, reads, embedded, indirect = {}, [], [], [], [], [], []
for start, folder, parts in [
    (0x553990, 'NativeSynthesis399Dependencies', [(0x553990, 0x553B6E)]),
    (0x553B70, 'NativeSynthesis399Functions', [(0x553B70, 0x553BC6)]),
    (0x553E20, 'NativeSynthesis399Functions', [(0x553E20, 0x553E76)]),
    (0x5540F0, 'NativeSynthesis399Functions', [(0x5540F0, 0x554165), (0x554170, 0x55425A)]),
]:
    path = art / folder / f'function-{start:08X}.txt'
    identity_path = path.parent / 'identity.json'
    identity = json.loads(identity_path.read_text(encoding='utf-8-sig'))
    assert identity['status'] == 'PASS_STATIC_EXPORT' and identity['originalSha256'] == original
    ref = next(r for r in identity['files'] if Path(r['path']).name == path.name)
    assert pin(path)['sha256'] == ref['sha256']
    text = path.read_text(encoding='utf-8-sig')
    assert 'body=['+' '.join(f'[{a:08x}, {b:08x}]' for a,b in parts)+']' in text
    rows = {}
    for line in text.split('DISASSEMBLY\n', 1)[1].split('DECOMPILATION', 1)[0].splitlines():
        match = re.fullmatch(r'([0-9a-fA-F]{8})\s+(\S+)\s*(.*)', line)
        if match:
            rows[int(match[1], 16)] = (match[2], match[3])
        else:
            assert not line.strip()
    decoded = []
    for a,b in parts:
        raw, flags = locate(a,b-a+1)
        assert flags & 0x20000000
        code = data[raw:raw+b-a+1]
        piece = list(decoder.disasm(code,a))
        cursor = a
        for ins in piece:
            assert ins.address == cursor
            cursor += ins.size
        assert cursor == b+1
        decoded += piece
        spans.append(dict(start=a,end=b,rawOffset=raw,length=len(code),sha256=sha(code),instructions=len(piece)))
    assert len(decoded) == len(rows)
    for ins in decoded:
        op = ins.mnemonic.upper()
        gh, args = rows[ins.address]
        assert op == {'JZ':'JE','JNZ':'JNE'}.get(gh,gh) and op in allowed, (hex(ins.address),op,gh)
        if op == 'CALL' or op.startswith('J'):
            assert len(ins.operands) == 1
            operand = ins.operands[0]
            if operand.type == X86_OP_MEM:
                assert op == 'CALL' and ins.address == 0x553B02
                assert ins.reg_name(operand.mem.base) == 'ebp' and not operand.mem.index and operand.mem.disp == 0x18
                indirect.append(dict(instruction=ins.address,stackArgumentOffset=24,allowedTargets=[0x551150,0x5513E0]))
            else:
                assert operand.type == X86_OP_IMM
                target = operand.imm
                assert target == int(args,16)
                if op == 'CALL':
                    assert target in {0x55CA90,0x5474F0,0x551120,0x556EAE,0x553990,0x551690} and ins.imm_size == 4
                    calls.append(dict(instruction=ins.address,target=target,displacementOffset=ins.imm_offset))
                else:
                    assert target in rows
        if op == 'PUSH' and ins.operands[0].type == X86_OP_IMM and ins.operands[0].imm >= base:
            assert ins.address in {0x553BAB,0x553E5B} and ins.operands[0].imm in {0x551150,0x5513E0} and ins.imm_size == 4
            embedded.append(dict(instruction=ins.address,target=ins.operands[0].imm,displacementOffset=ins.imm_offset))
        if op == 'RET':
            assert not ins.operands
        for operand in ins.operands:
            if operand.type != X86_OP_MEM:
                continue
            mem = operand.mem
            assert not mem.segment
            if mem.disp == 0x5C6750:
                assert ins.address == 0x553996 and op == 'MOV' and not mem.base and not mem.index and not operand.access & CS_AC_WRITE and ins.disp_size == 4
                reads.append(dict(instruction=ins.address,address=mem.disp,displacementOffset=ins.disp_offset))
                continue
            assert mem.base or (op == 'LEA' and mem.index)
            if mem.base:
                assert ins.reg_name(mem.base) in {'ebp','esp','eax','ecx','edx','ebx','esi','edi'}
            if op != 'LEA' and operand.access & CS_AC_WRITE:
                assert op in {'MOV','ADD','INC'} and ins.reg_name(mem.base) in {'ebp','edx','ecx'}
        instructions[ins.address] = ins
    evidence.extend([pin(path),pin(identity_path)])
assert len(calls) == 9 and len(embedded) == 2 and len(indirect) == 1 and len(reads) == 1
for name in ['NativeBook407Acceptance.json','NativeVectors409Acceptance.json','NativeStrided411Acceptance.json','NativeArena413Acceptance.json','NativeFloorInverse415Acceptance.json']:
    path = art / name
    prior = json.loads(path.read_text(encoding='utf-8-sig'))
    for ref in prior['sources']:
        assert pin(root / ref['path'])['sha256'] == ref['sha256']
    evidence.append(pin(path))
cookie_audit_path = art / 'NativeStrided410CompleteAudit/audit.json'
cookie_audit = json.loads(cookie_audit_path.read_text(encoding='utf-8-sig'))
cookie = cookie_audit['cookie']
raw,flags = locate(cookie['start'],cookie['length'])
assert raw == cookie['rawOffset'] and sha(data[raw:raw+cookie['length']]) == cookie['sha256']
evidence.append(pin(cookie_audit_path))
result = dict(status='PASS_STATIC_RESIDUE_INVERSE_AUDIT', originalSha256=original,
    spans=spans,instructionCount=len(instructions),calls=calls,embeddedCallbacks=embedded,
    indirectCalls=indirect,reads=reads,evidence=evidence,snapshot=cookie,
    scope='Static only. Complete shared/type0/type1/type2 inverse bodies; nine direct dependencies, two embedded callback pointers, one bounded indirect vector call, one file cookie operand. No original residue/setup execution, full PCM/audio/Unity/C3.',
    requiredDomain='Owned guarded residue look info0,parts4,stages8,fullbooks12,phrasebook16,partbooks20,partvals24,decodemap28. '
        'Info begin0/end4/grouping8 positive grouping; nonnegative bounded span; phrasebook dim positive; all quotient/rounded-word/offset arithmetic bounded before call. '
        'Type0/1 channel count0..4; nonzero flags/channels guarded, pointer compaction mutates caller array; selected callback only private audited strided/contiguous entry. '
        'Type2 allocates partword before nonzero test, including silent channels; preserve arena callbacks even when no decoding. '
        'Every original phrasebook entry must fit decodemap extent and selected guarded row dim, each class<parts<=64; secondstages masks guarded64; stages0..8, per-class stage pointer rows cover every set stage. '
        'Each selected vector book nonempty with guarded Huffman/value tables, supported positive dim and finite owned values; output extents include native whole-vector overshoot/interleaving. '
        'Stack aligned allocation channel*4<=16 plus frame/callees; committed owned stack and exact pinned allocator/probe/cookie helpers411 required. Cookie file snapshot not live initializer. '
        'Mapped packet/read/EOF and arena lifetimes preserved; shared/type2 return0 on EOS/null-map/vector failure with partial prior work retained, no rollback or synthesized success. '
        'Exact inherited24/53 numeric contexts, full caller restore; actual packet prefixes/floor/coupling/nonzero readiness require separate downstream mapping proof.')
output.parent.mkdir(parents=True,exist_ok=True)
output.write_text(json.dumps(result,indent=2)+'\n',encoding='utf-8')
print(f'PASS:{len(instructions)} residue inverse instructions,9 direct calls/2 embedded callbacks/1 indirect call/1 cookie operand; no execution.')
