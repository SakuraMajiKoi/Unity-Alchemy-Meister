"""Static-only complete MDCT backward call closure; no original execution.

Output contains numeric control/memory metadata and hashes, never code bytes.
"""
from pathlib import Path
import argparse
import hashlib
import json
import re
import struct
import capstone
from capstone.x86 import X86_OP_IMM, X86_OP_MEM

ROOT = Path.cwd()
ART = ROOT / 'Tools/Artifacts/CombatC3Animated'
AGE_HASH = '977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4'
FUNCTIONS = {
    0x550620: 'NativeMath387Roots',
    0x5503B0: 'NativeMdct390Dependencies',
    0x5504B0: 'NativeMdct390Dependencies',
    0x5500E0: 'NativeMdct390Butterflies',
    0x550240: 'NativeMdct390Butterflies',
    0x54FEC0: 'NativeMdct390Butterflies',
    0x54FDC0: 'NativeMdct390SmallButterfly',
    0x54FD10: 'NativeMdct390SmallestButterfly',
}
CONSTANTS = {0x574620, 0x59E788, 0x59E790, 0x59E798}
ALLOWED = set(('ADD AND CALL CMP DEC FADD FADDP FCHS FLD FMUL FMULP FST FSTP '
               'FSUB FSUBP FSUBR FSUBRP FXCH INC JA JAE JB JBE JG JGE JL JLE '
               'JMP JNE JE LEA MOV NEG NOP POP PUSH RET ROL SAR SHL SHR SUB TEST XOR').split())
ALIASES = {'JZ': 'JE', 'JNZ': 'JNE', 'JC': 'JB', 'JNC': 'JAE'}
REGISTERS = {'eax', 'ebx', 'ecx', 'edx', 'esi', 'edi', 'ebp', 'esp'}


def digest(data):
    return hashlib.sha256(data).hexdigest().upper()


def pin(path):
    return dict(path=path.relative_to(ROOT).as_posix(), sha256=digest(path.read_bytes()))


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--output', required=True)
    args = parser.parse_args()
    output = (ROOT / args.output).resolve()
    assert output.is_relative_to((ROOT / 'Tools/Artifacts').resolve()) and not output.exists()
    data = (ROOT / 'Original Translated Game/age.exe').read_bytes()
    assert digest(data) == AGE_HASH
    pe = struct.unpack_from('<I', data, 0x3c)[0]
    assert data[pe:pe+4] == b'PE\0\0'
    machine, count = struct.unpack_from('<HH', data, pe+4)
    assert machine == 0x14c
    optional = pe+24
    assert struct.unpack_from('<H', data, optional)[0] == 0x10b
    image_base = struct.unpack_from('<I', data, optional+28)[0]
    assert image_base == 0x400000
    section_table = optional + struct.unpack_from('<H', data, pe+20)[0]
    sections = []
    for index in range(count):
        offset = section_table + index*40
        virtual_size, virtual, size, raw = struct.unpack_from('<IIII', data, offset+8)
        flags = struct.unpack_from('<I', data, offset+36)[0]
        sections.append((virtual+image_base, size, raw, flags))

    def locate(address, size, executable):
        found = [(raw+address-start, flags) for start, length, raw, flags in sections
                 if start <= address and address+size <= start+length]
        assert len(found) == 1
        offset, flags = found[0]
        assert flags & (0x20000000 if executable else 0x40000000)
        assert offset+size <= len(data)
        return offset, flags

    decoder = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_32)
    decoder.detail = True
    all_rows, instructions, spans, evidence = {}, {}, [], []
    for entry, folder in FUNCTIONS.items():
        path = ART / folder / f'function-{entry:08X}.txt'
        text = path.read_text(encoding='utf-8-sig')
        identity_path = path.parent / 'identity.json'
        identity = json.loads(identity_path.read_text(encoding='utf-8-sig'))
        assert identity['status'] == 'PASS_STATIC_EXPORT' and identity['originalSha256'] == AGE_HASH
        assert f'entry={entry:08x}' in text
        body = re.search(r'^body=(.*)$', text, re.M)[1]
        ranges = [(int(a, 16), int(b, 16)) for a, b in re.findall(r'\[([0-9a-f]+), ([0-9a-f]+)\]', body)]
        assert ranges and ranges[0][0] == entry
        listing = text.split('DISASSEMBLY\n', 1)[1].split('DECOMPILATION', 1)[0]
        rows = {}
        for line in listing.splitlines():
            match = re.fullmatch(r'([0-9a-fA-F]{8})\s+(\S+)\s*(.*)', line)
            if not match:
                assert not line.strip()
                continue
            address = int(match[1], 16)
            assert address not in rows and address not in all_rows
            rows[address] = (ALIASES.get(match[2], match[2]), match[3])
        covered = set()
        for start, end in ranges:
            size = end-start+1
            raw, flags = locate(start, size, True)
            code = data[raw:raw+size]
            decoded = list(decoder.disasm(code, start))
            cursor = start
            for instruction in decoded:
                assert instruction.address == cursor and instruction.address in rows
                assert instruction.mnemonic.upper() == rows[instruction.address][0]
                cursor += instruction.size
                instructions[instruction.address] = instruction
                covered.add(instruction.address)
            assert cursor == end+1, 'Incomplete raw instruction coverage'
            spans.append(dict(function=entry, start=start, end=end, rawOffset=raw,
                              length=size, sha256=digest(code), instructions=len(decoded)))
        assert covered == set(rows), 'Truncated or surplus Ghidra listing'
        all_rows.update(rows)
        evidence.extend([pin(path), pin(identity_path)])
    branches, calls, reads = [], [], []
    for address, instruction in instructions.items():
        op, operand_text = all_rows[address]
        assert op in ALLOWED, (hex(address), op, 'unassessed instruction')
        assert not re.search(r'\b(?:FS|GS|CS|DS|SS|ES):', operand_text, re.I)
        if op == 'CALL' or op.startswith('J'):
            assert len(instruction.operands) == 1 and instruction.operands[0].type == X86_OP_IMM
            target = instruction.operands[0].imm
            assert int(operand_text, 16) == target
            assert target in instructions, 'External/unaudited control target'
            record = dict(source=address, target=target)
            if op == 'CALL':
                assert target in FUNCTIONS, 'Call must target audited function entry'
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
            for register in [memory.base, memory.index]:
                if register:
                    assert instruction.reg_name(register) in REGISTERS
            if op == 'LEA':
                assert memory.base or memory.index  # Arithmetic, no dereference.
            elif not memory.base and not memory.index:
                assert op == 'FLD' and operand.size == 8 and memory.disp in CONSTANTS
                assert instruction.disp_size == 4
                reads.append(dict(instruction=address, address=memory.disp, size=8,
                                  displacementOffset=instruction.disp_offset))
            else:
                assert memory.base, 'Unassessed index-only memory access'
    assert {record['address'] for record in reads} == CONSTANTS
    reached = {0x550620}
    while True:
        next_reached = reached | {call['target'] for call in calls
                                  if any(span['function'] in reached and span['start'] <= call['source'] <= span['end']
                                         for span in spans)}
        if reached == next_reached:
            break
        reached = next_reached
    assert reached == set(FUNCTIONS), 'Closure contains unreachable or missing helpers'
    constants = []
    for address in sorted(CONSTANTS):
        raw, flags = locate(address, 8, False)
        payload = data[raw:raw+8]
        constants.append(dict(address=address, rawOffset=raw, length=8, sha256=digest(payload),
                              ieee754Bits=f'{struct.unpack("<Q", payload)[0]:016X}',
                              numericValue=struct.unpack('<d', payload)[0],
                              originalSectionWritable=bool(flags & 0x80000000),
                              liveNativeValueKnown=False))
    result = dict(status='PASS_SCOPED_STATIC_MDCT_CLOSURE', originalSha256=AGE_HASH,
                  entry=0x550620, functions=sorted(FUNCTIONS), spans=spans,
                  instructionCount=len(instructions), rawByteCoverage=sum(s['length'] for s in spans),
                  rawDecoder='capstone '+capstone.__version__, calls=calls, branches=branches,
                  constantReads=reads, constants=constants, evidence=evidence,
                  scope='Static audited MDCT backward call closure only. Eight arithmetic functions; '
                        'all direct calls/branches remain within audited instructions. Four hash-pinned '
                        'file double snapshots are the only absolute memory reads. Original sections '
                        'are writable; live native values are not established. No original execution.',
                  requiredBeforeExecution=[
                      'Independently reviewed lookup/input/output bounds and butterfly/bitreverse loops',
                      'Owned lookup tables and valid n/log2n relation; no original heap/globals',
                      'Copy only audited spans into owned memory; gaps non-executable trap bytes',
                      'Preserve relative control flow; redirect only audited constant operands to exact read-only snapshots',
                      'Audit relocation writes, pin span/constant hashes and fresh exact helper identity',
                      'Treat original writable-data values as explicit snapshot inputs, never live native knownness',
                      'Explicit isolated x87/SSE context and restoration; no allocation or CRT calls from native cluster',
                      'Hidden bounded fault-suppressed helper, unchanged protected files',
                      'Synthetic tables do not prove native coefficient construction or complete PCM'],
                  acceptance='No original execution, full synthesis/PCM, managed/Unity/production or C3 acceptance')
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(json.dumps(result, indent=2)+'\n', encoding='utf-8')
    print(f'PASS: static MDCT closure {len(FUNCTIONS)} functions/{len(instructions)} instructions; no original execution.')


if __name__ == '__main__':
    main()
