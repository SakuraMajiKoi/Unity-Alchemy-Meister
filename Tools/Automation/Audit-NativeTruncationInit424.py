"""Read-only native CRT feature initializer/import/table evidence."""
import argparse
import hashlib
import json
from pathlib import Path
import struct
import capstone

root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'
expected = '977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4'
parser = argparse.ArgumentParser()
parser.add_argument('--output', required=True)
output = (root / parser.parse_args().output).resolve()
assert output.is_relative_to((root / 'Tools/Artifacts').resolve()) and not output.exists()
source = root / 'Original Translated Game/age.exe'
data = source.read_bytes()
assert hashlib.sha256(data).hexdigest().upper() == expected
pe = struct.unpack_from('<I', data, 60)[0]
assert data[pe:pe+4] == b'PE\0\0' and struct.unpack_from('<H', data, pe+4)[0] == 0x14c
optional = pe+24
assert struct.unpack_from('<H', data, optional)[0] == 0x10b
base = struct.unpack_from('<I', data, optional+28)[0]
assert base == 0x400000
table = optional+struct.unpack_from('<H', data, pe+20)[0]
sections = []
virtual_sections = []
for i in range(struct.unpack_from('<H', data, pe+6)[0]):
    virtual_size, virtual, size, raw = struct.unpack_from('<IIII', data, table+i*40+8)
    sections.append((virtual+base, size, raw))
    virtual_sections.append((virtual+base, virtual_size, size))


def locate(address, length):
    matches = [raw+address-start for start, size, raw in sections if start <= address and address+length <= start+size]
    assert len(matches) == 1 and matches[0]+length <= len(data)
    return matches[0]


def word(address):
    return struct.unpack_from('<I', data, locate(address, 4))[0]


def initial_image_word(address):
    # PE zero-filled virtual tail, not a claim that these bytes exist in the file.
    zero_fill = [dict(sectionStart=start, virtualSize=virtual_size, rawSize=raw_size)
                 for start, virtual_size, raw_size in virtual_sections
                 if start+raw_size <= address and address+4 <= start+virtual_size]
    if zero_fill:
        assert len(zero_fill) == 1
        return dict(value=0, provenance='PE loader zero-filled virtual section tail', section=zero_fill[0])
    return dict(value=word(address), provenance='Raw file-backed initial image word')


def name_at(rva):
    raw = locate(base+rva, 1)
    end = data.find(b'\0', raw, raw+260)
    assert end >= raw
    return data[raw:end].decode('ascii')


def pin(path):
    return dict(path=path.relative_to(root).as_posix(), sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())


import_rva, import_size = struct.unpack_from('<II', data, optional+104)
iat = 0x574164
selected = None
for i in range(min(import_size//20, 256)):
    raw = locate(base+import_rva+i*20, 20)
    original_thunk, timestamp, forwarder, dll_name, first_thunk = struct.unpack_from('<IIIII', data, raw)
    if not any((original_thunk, timestamp, forwarder, dll_name, first_thunk)):
        break
    if base+first_thunk <= iat:
        index = (iat-base-first_thunk)//4
        if index < 4096 and iat == base+first_thunk+index*4:
            # Inspect only the selected thunk if all preceding entries exist.
            entries = [word(base+(original_thunk or first_thunk)+j*4) for j in range(index+1)]
            if all(entries):
                thunk = entries[-1]
                assert not thunk & 0x80000000
                selected = dict(iatAddress=iat, dll=name_at(dll_name), name=name_at(thunk+2), index=index)
                break
assert selected and selected['dll'].lower() == 'kernel32.dll' and selected['name'] == 'IsProcessorFeaturePresent'
initializer_start, initializer_end = 0x55CC72, 0x55CC81
raw = locate(initializer_start, initializer_end-initializer_start+1)
code = data[raw:raw+initializer_end-initializer_start+1]
decoder = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_32)
rows = list(decoder.disasm(code, initializer_start))
assert [r.mnemonic for r in rows] == ['push', 'call', 'mov', 'xor', 'ret']
assert rows[0].op_str == '0xa' and rows[1].op_str == 'dword ptr [0x574164]'
assert rows[2].op_str == 'dword ptr [0x5ce848], eax' and rows[3].op_str == 'eax, eax'
assert rows[-1].address+rows[-1].size == initializer_end+1
begin, end = 0x574448, 0x574464
init_entries = [dict(address=a, target=word(a)) for a in range(begin, end, 4)]
assert word(0x574450) == initializer_start
evidence = []
for folder, names in {
    'NativeInteger424Initializer':['function-0055CC72.txt'],
    'NativeCoefficient394Initializer':['function-0055C267.txt'],
    'NativeCoefficient394InitTerm':['function-0055C243.txt'],
    'NativeInteger424Dispatch':['data-005CE848.txt'],
    'NativeInteger424InitializerWindow':['window.txt'],
}.items():
    directory = art / folder
    identity = json.loads((directory / 'identity.json').read_text(encoding='utf-8-sig'))
    assert identity['status'] == 'PASS_STATIC_EXPORT' and identity['originalSha256'] == expected
    for name in names:
        ref=next(r for r in identity['files'] if Path(r['path']).name.lower()==name.lower())
        assert pin(directory/name)['sha256']==ref['sha256'].upper()
    evidence += [pin(directory / name) for name in names] + [pin(directory / 'identity.json')]
result = dict(status='PASS_STATIC_CRT_SSE_INITIALIZATION', originalSha256=expected, importIdentity=selected,
              initializer=dict(start=initializer_start, end=initializer_end, rawOffset=raw, length=len(code),
                               sha256=hashlib.sha256(code).hexdigest().upper(), instructions=5,
                               featureIndex=10, storedRawBoolAddress=0x5CE848, returnValue=0),
              initialImageFlag=initial_image_word(0x5CE848), initializationTable=dict(begin=begin, end=end, entries=init_entries),
              evidence=evidence,
              scope='Static CRT cinit invokes initTermE over574448..574464; table cell574450 targets55CC72. '
                    'Initializer queries Kernel32 IsProcessorFeaturePresent(10), stores raw BOOL to5CE848, returns0. '
                    'Known refs show this write, but dynamic external writes are not disproved. No original execution.',
              acceptance='Canonical startup/context adoption/live original observation/audio/Unity/C3 remain unproved')
output.parent.mkdir(parents=True, exist_ok=True)
output.write_text(json.dumps(result, indent=2)+'\n', encoding='utf-8')
print('PASS: pinned CRT feature initializer/import/table; no original execution.')
