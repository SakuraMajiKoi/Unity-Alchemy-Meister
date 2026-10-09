"""Static-only SSE2 trig cores with a bounded-domain exception frontier.

Only hashes/numeric metadata are emitted; this does not execute original code.
"""
import argparse
import hashlib
import json
from pathlib import Path
import re
import struct
import capstone
from capstone import CS_AC_WRITE
from capstone.x86 import X86_OP_IMM, X86_OP_MEM

ROOT = Path.cwd()
ART = ROOT / 'Tools/Artifacts/CombatC3Animated'
ORIGINAL = '977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4'
FUNCTIONS = {0x566640: 'NativeCoefficient392MathPaths', 0x56665E: 'NativeCoefficient392MathCore',
             0x5667F0: 'NativeCoefficient392MathPaths', 0x56680E: 'NativeCoefficient392MathCore'}
# LEA-derived64-row tables and adjoining constants, inferred from every raw operand.
SNAPSHOTS = [(0x5A3C90, 0x5A4528), (0x5A4540, 0x5A4DC8)]
EXITS = {0x5667E4: 0x55956F, 0x5669B2: 0x55969F}
ALLOWED = set(('ADD ADDPD ADDSD AND CALL CMP CVTSD2SI FLD FSTP JA JG JNE JMP '
               'LEA LEAVE MOV MOVAPD MOVLPD MOVQ MOVSD MULPD MULSD PEXTRW '
               'PINSRW PUSH RET SHL SHR SUB SUBPD SUBSD UNPCKHPD UNPCKLPD').split())
ALIASES = {'JNZ': 'JNE'}


def sha(data):
    return hashlib.sha256(data).hexdigest().upper()


def pin(path):
    return dict(path=path.relative_to(ROOT).as_posix(), sha256=sha(path.read_bytes()))


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--output', required=True)
    output = (ROOT / parser.parse_args().output).resolve()
    assert output.is_relative_to((ROOT / 'Tools/Artifacts').resolve()) and not output.exists()
    original = (ROOT / 'Original Translated Game/age.exe').read_bytes()
    assert sha(original) == ORIGINAL
    pe = struct.unpack_from('<I', original, 0x3c)[0]
    assert original[pe:pe+4] == b'PE\0\0' and struct.unpack_from('<H', original, pe+4)[0] == 0x14c
    optional = pe+24
    assert struct.unpack_from('<H', original, optional)[0] == 0x10b
    image_base = struct.unpack_from('<I', original, optional+28)[0]
    assert image_base == 0x400000
    table = optional + struct.unpack_from('<H', original, pe+20)[0]
    sections = []
    for index in range(struct.unpack_from('<H', original, pe+6)[0]):
        offset = table+index*40
        virtual_size, virtual, size, raw = struct.unpack_from('<IIII', original, offset+8)
        sections.append((virtual+image_base, size, raw, struct.unpack_from('<I', original, offset+36)[0]))

    def locate(address, length, executable):
        found = [(raw+address-start, flags) for start, size, raw, flags in sections
                 if start <= address and address+length <= start+size]
        assert len(found) == 1
        raw, flags = found[0]
        assert flags & (0x20000000 if executable else 0x40000000)
        assert raw+length <= len(original)
        return raw, flags

    decoder = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_32)
    decoder.detail = True
    instructions, rows, spans, evidence = {}, {}, [], []
    for entry, folder in FUNCTIONS.items():
        path = ART / folder / f'function-{entry:08X}.txt'
        text = path.read_text(encoding='utf-8-sig')
        identity_path = path.parent / 'identity.json'
        identity = json.loads(identity_path.read_text(encoding='utf-8-sig'))
        assert identity['status'] == 'PASS_STATIC_EXPORT' and identity['originalSha256'] == ORIGINAL
        assert f'entry={entry:08x}' in text
        body = re.search(r'^body=(.*)$', text, re.M)[1]
        ranges = [(int(a, 16), int(b, 16)) for a, b in re.findall(r'\[([0-9a-f]+), ([0-9a-f]+)\]', body)]
        assert len(ranges) == 1 and ranges[0][0] == entry
        start, end = ranges[0]
        raw, flags = locate(start, end-start+1, True)
        code = original[raw:raw+end-start+1]
        parsed = {}
        listing = text.split('DISASSEMBLY\n', 1)[1].split('DECOMPILATION', 1)[0]
        for line in listing.splitlines():
            match = re.fullmatch(r'([0-9a-fA-F]{8})\s+(\S+)\s*(.*)', line)
            if not match:
                assert not line.strip()
                continue
            address = int(match[1], 16)
            assert address not in parsed and address not in rows
            parsed[address] = (ALIASES.get(match[2], match[2]), match[3])
        cursor = start
        decoded = list(decoder.disasm(code, start))
        assert len(decoded) == len(parsed)
        for instruction in decoded:
            assert instruction.address == cursor
            assert instruction.mnemonic.upper() == parsed[instruction.address][0]
            cursor += instruction.size
            instructions[instruction.address] = instruction
        assert cursor == end+1
        rows.update(parsed)
        spans.append(dict(entry=entry, start=start, end=end, rawOffset=raw, length=len(code),
                          sha256=sha(code), instructions=len(decoded)))
        evidence.extend([pin(path), pin(identity_path)])
    branches, calls, relocations, external_exits = [], [], [], []
    for address, instruction in instructions.items():
        op, operand_text = rows[address]
        assert op in ALLOWED, (hex(address), op, 'unassessed instruction')
        assert not re.search(r'\b(?:FS|GS|CS|DS|SS|ES):', operand_text, re.I)
        if op == 'CALL' or op.startswith('J'):
            assert len(instruction.operands) == 1 and instruction.operands[0].type == X86_OP_IMM
            target = instruction.operands[0].imm
            assert target == int(operand_text, 16)
            record = dict(source=address, target=target)
            if address in EXITS:
                assert op == 'JMP' and target == EXITS[address] and instruction.imm_size == 4
                record['relativeOperandOffset'] = instruction.imm_offset
                external_exits.append(record)
            else:
                assert target in instructions, 'Unknown external branch/call'
                if op == 'CALL':
                    assert target in {0x56665E, 0x56680E}
                    calls.append(record)
                else:
                    branches.append(record)
        if op == 'RET':
            assert not instruction.operands
        for operand in instruction.operands:
            if operand.type != X86_OP_MEM:
                continue
            memory = operand.mem
            assert memory.segment == 0
            if not memory.base and not memory.index:
                length = 2048 if op == 'LEA' else operand.size
                assert not operand.access & CS_AC_WRITE
                assert any(start <= memory.disp and memory.disp+length <= end for start, end in SNAPSHOTS)
                if op == 'LEA':
                    assert memory.disp in {0x5A3C90, 0x5A4540}
                if op == 'MOVAPD':
                    assert memory.disp % 16 == 0 and operand.size == 16
                assert instruction.disp_size == 4
                relocations.append(dict(instruction=address, address=memory.disp, size=length,
                                        displacementOffset=instruction.disp_offset, operation=op))
            else:
                assert not memory.index and instruction.reg_name(memory.base) in {'esp', 'eax'}
                if memory.base == capstone.x86.X86_REG_EAX:
                    assert not operand.access & CS_AC_WRITE and 0 <= memory.disp <= 24
                    assert memory.disp+operand.size <= 32
                elif operand.access & CS_AC_WRITE:
                    assert op in {'FSTP', 'MOVLPD'}
    assert {record['source'] for record in external_exits} == set(EXITS)
    snapshots = []
    for start, end in SNAPSHOTS:
        raw, flags = locate(start, end-start, False)
        snapshots.append(dict(start=start, end=end, rawOffset=raw, length=end-start,
                              sha256=sha(original[raw:raw+end-start]),
                              originalSectionWritable=bool(flags & 0x80000000), liveNativeValueKnown=False,
                              requiredAlignment=16, tableRows=64, tableStride=32, tableBytes=2048))
    # Window builder0054F8CE multiplies by this named native pi constant.
    pi_address = 0x57FDD0
    pi_raw, pi_flags = locate(pi_address, 8, False)
    pi_payload = original[pi_raw:pi_raw+8]
    pi = struct.unpack('<d', pi_payload)[0]
    # Pinned public os.h defines M_PI as3.1415926536f, not double-precision pi.
    public_pi = struct.unpack('<f', struct.pack('<f', 3.1415926536))[0]
    assert pi == public_pi
    fixture_pi = dict(address=pi_address, rawOffset=pi_raw, length=8, sha256=sha(pi_payload),
                      numericValue=pi, publicDefinition='NativeCodec381Sources/vorbis/lib/os.h M_PI (3.1415926536f)',
                      originalSectionWritable=bool(pi_flags & 0x80000000),
                      liveNativeValueKnown=False, provenance='Window builder0054F8CE named pi input')
    result = dict(status='PASS_SCOPED_STATIC_SSE_TRIG_DOMAIN_AUDIT', originalSha256=ORIGINAL,
                  functions=sorted(FUNCTIONS), spans=spans, instructionCount=len(instructions),
                  rawByteCoverage=sum(span['length'] for span in spans), rawDecoder='capstone '+capstone.__version__,
                  calls=calls, branches=branches, externalExits=external_exits,
                  dataRelocations=relocations, snapshots=snapshots, evidence=evidence,
                  fixturePi=fixture_pi,
                  scope='Static SSE2 sine/cosine core and x87 argument wrappers only. No original execution. '
                        'Two external large-input exits remain unaudited; finite |x|<=pi avoids them. '
                        'File data snapshots do not establish live values or original wrapper selection.',
                  domainProof='Core strips sign from upper16 IEEE754 bits h. Finite |x|<=pi gives0<=h<=0x4009. '
                              'If h>=0x3030, (h-0x3030)<=0x0FD9<=0x10C5 and JA is false. '
                              'Otherwise unsigned underflow reaches small-input path; signed comparison is negative '
                              'without overflow and JG to external large-input exit is false. Zero included.',
                  requiredBeforeExecution=[
                      'Independent review of raw control/memory audit and exact bounded-domain proof',
                      'Validate finite |x|<=pi before every invocation, named native pi identity',
                      'Known explicit nearest MXCSR, masked exceptions and declared DAZ/FTZ policy; save/restore x87/SSE',
                      'Use16-byte-aligned exact hash-pinned read-only file data snapshots; live values unknown',
                      'Preserve relative core calls; audited absolute operands only may target owned snapshots',
                      'Redirect only two unreachable external exit operands to owned trap as fail-closed guard',
                      'No original CRT exception/global/allocator/entrypoint or game process execution',
                      'Bounded hidden helper and protected identities unchanged'],
                  acceptance='No live wrapper selection/coefficient construction/full PCM/Unity/production/C3 acceptance')
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(json.dumps(result, indent=2)+'\n', encoding='utf-8')
    print(f'PASS: static bounded SSE2 trig audit; {len(instructions)} instructions; no original execution.')


if __name__ == '__main__':
    main()
