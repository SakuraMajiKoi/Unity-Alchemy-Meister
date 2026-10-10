"""Compose frozen numeric setup/header/destructor metadata; no native execution."""
from pathlib import Path
import argparse, hashlib, json, subprocess, sys, struct
r = Path.cwd().resolve()
a = r / 'Tools/Artifacts/CombatC3Animated'
ap = argparse.ArgumentParser()
ap.add_argument('--output-directory', required=True)
out = (r / ap.parse_args().output_directory).resolve()
assert out.is_relative_to(r / 'Tools/Artifacts')
subprocess.run([sys.executable,str(r/'Tools/Automation/Generate-NativeMappingParse458Headers.py'),'--output-directory',str(out)], check=True)
def read(name): return json.loads((a/name).read_text(encoding='utf-8-sig'))
def verify(ref): assert hashlib.sha256((r/ref['path']).read_bytes()).hexdigest().upper() == ref['sha256'].upper()
header = read('NativeSetupHeader459Audit/audit.json')
assert header['status'] == 'PASS_STATIC_RAW_PE_CAPSTONE_GHIDRA_CENSUS' and header['instructionCount'] == 373
init = read('NativeCodecInit429Audit/audit.json')
assert init['status'] == 'PASS_STATIC_NATIVE_CODEC_INIT_AUDIT'
floor = read('NativeFloor0Free460Audit/audit.json')
assert floor['status'] == 'PASS_STATIC_NATIVE_FLOOR0_FREE_AUDIT'
for m, refs in [(header,header['identity']['evidence']),(init,init['evidence']),(floor,floor['evidence'])]:
    for ref in refs: verify(ref)
reviewed = read('NativeMappingParse458ReviewedAcceptance.json')
assert reviewed['status'] == 'PASS_SCOPED_NATIVE_MAPPING_PARSE_ORACLE'
for k in ['sources','static','reports','regressions','dependencies']:
    for ref in reviewed.get(k,[]): verify(ref)
# Independently check immutable table slots and descriptor callbacks. Private
# tables used by the oracle must match these identities, not public names alone.
registry = read('NativeSetupHeader460Registry/callbacks.json')
image = (r/'Original Translated Game/age.exe').read_bytes()
assert hashlib.sha256(image).hexdigest().upper() == registry['originalSha256']
pe = struct.unpack_from('<I',image,60)[0]
assert image[pe:pe+4] == b'PE\0\0' and struct.unpack_from('<H',image,pe+4)[0] == 0x14c
opt = pe+24
assert struct.unpack_from('<H',image,opt)[0] == 0x10b
assert struct.unpack_from('<I',image,opt+28)[0] == 0x400000
sh = opt+struct.unpack_from('<H',image,pe+20)[0]
sections=[]
for i in range(struct.unpack_from('<H',image,pe+6)[0]):
    vs,va,rs,raw=struct.unpack_from('<IIII',image,sh+i*40+8)
    sections.append((va+0x400000,min(vs,rs),raw))
def word(va):
    offsets=[raw+va-start for start,n,raw in sections if start<=va and va+4<=start+n]
    assert len(offsets)==1
    return struct.unpack_from('<I',image,offsets[0])[0]
expected=[('floor',0,0x556150,0x5560a0),('floor',1,0x554480,0x554260),
          ('residue',0,0x552b80,0x5529b0),('residue',1,0x552b80,0x5529b0),
          ('residue',2,0x552b80,0x5529b0),('mapping',0,0x5519c0,0x551840)]
assert [(q['family'],q['type'],q['unpack'],q['free']) for q in registry['rows']]==expected
for q in registry['rows']:
    assert word(q['slot']) == q['descriptor']
    assert word(q['descriptor']+4) == q['unpack']
    assert word(q['descriptor']+(8 if q['family']=='mapping' else 12)) == q['free']
spans = header['spans'] + [s for s in init['spans'] if s['start']==0x5483d0] + floor['spans']
calls = header['directCalls'] + [c for c in init['directCalls'] if c['instruction']==0x5483f4] + floor['directCalls']
assert len(spans) == 6 and len(calls) == 28
rows = ['#pragma once','struct HeaderSpan{unsigned start;size_t raw,length;const char*hash;};','static const HeaderSpan HeaderSpans[]={']
for s in spans: rows.append(f'{{{s["start"]}u,{s["rawOffset"]}u,{s["length"]}u,"{s["sha256"]}"}},')
rows += ['};','struct HeaderCall{unsigned instruction,target;size_t displacement;};','static const HeaderCall HeaderCalls[]={']
for c in calls: rows.append(f'{{{c["instruction"]}u,{c["target"]}u,{c["displacementOffset"]}u}},')
rows += ['};','struct HeaderGlobal{unsigned instruction,address;size_t displacement;};','static const HeaderGlobal HeaderGlobals[]={']
for g in header['globalOperands']: rows.append(f'{{{g["instruction"]}u,{g["address"]}u,{g["displacementOffset"]}u}},')
rows += ['};']
(out/'setup_header_audit460.h').write_text('\n'.join(rows)+'\n',encoding='utf-8')
print('PASS joined header numeric metadata; no execution')
