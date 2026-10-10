"""Derive bounded native owner/resource audit and harness metadata, never payload."""
from pathlib import Path
import argparse, hashlib, json, subprocess, sys
r=Path.cwd().resolve(); a=r/'Tools/Artifacts/CombatC3Animated'
p=argparse.ArgumentParser(); p.add_argument('--output-directory',required=True)
out=(r/p.parse_args().output_directory).resolve()
assert out.is_relative_to(r/'Tools/Artifacts') and not out.exists()
def verify(q):
    assert hashlib.sha256((r/q['path']).read_bytes()).hexdigest().upper()==q['sha256'].upper(),q['path']
# Only469 is an executable dependency. Historical376/377 managed suites are
# context, not prerequisites for this raw owner/resource oracle. Its derived
# census pins the actual native exports independently below.
for name in ('NativeOgg469Acceptance.json',):
    m=json.loads((a/name).read_text(encoding='utf-8-sig'))
    assert m['status'].startswith('PASS')
    for key in ('sources','static','reports','regressions','dependencies'):
        for q in m.get(key,[]): verify(q)
out.mkdir(parents=True)
# Reuse the independently checked PE/Ghidra instruction census algorithm.
# Restrict this new derived audit to executed constructor/destructor/rewind,
# cleanup guard and resource family. Populated codec paths remain excluded.
s=(r/'Tools/Automation/Audit-NativeOggOwner470.py').read_text(encoding='utf-8')
s=s.replace("'NativeOgg470BaseOwner':[0x4034D0]", "'NativeOgg470BaseOwner':[0x4034D0,0x44E650]")
s=s.replace("'NativeSound368Decoder':[0x46D350,0x46D9F0,0x46D910]", "'NativeSound368Decoder':[0x46D910]")
s=s.replace("'NativeSound375DecoderLifetime':[0x46D7C0,0x46D970]", "'NativeSound375DecoderLifetime':[0x46D7C0,0x46D970], 'NativeSound374Resources':[0x44E710,0x44ED50]")
start=s.index('global_addresses='); end=s.index('constants=[]',start)
s=s[:start]+'''global_addresses={q['address'] for q in globals_}
assert global_addresses=={0x5C6750,0x574228,0x5740F0,0x574078,0x57407C,0x57408C,0x5740BC}
assert len(seh)==6 and all(q['size']==4 for q in seh)
assert {q['instruction']:q['register'] for q in indirect if 'register' in q}=={0x46D963:'eax'}
assert by[0x46D95C].operands[1].mem.disp==4
import_map={addr:imports[addr] for addr in sorted(global_addresses&set(imports))}
assert {q['name'] for q in import_map.values()}=={'SetFilePointer','OutputDebugStringA','EnterCriticalSection','LeaveCriticalSection','CloseHandle','GetCurrentThreadId'}
'''+s[end:]
s=s.replace('for j in range(7):','for j in range(8):')
s=s.replace("assert vtable[1]['target']==0x46D350", "assert [q['target'] for q in vtable]==[0x46DD20,0x46D350,0x46D9F0,0x46CCC0,0x46CCD0,0x46D910,0x46D8E0,0x46D900]")
s=s.replace("status='PASS_STATIC_NATIVE_OGG_OWNER_AUDIT',functionCount=8", "status='PASS_STATIC_NATIVE_OGG_PREAMBLE_AUDIT',functionCount=9")
s=s.replace("print(f'PASS native Ogg owner census {len(addresses)} instructions/8functions/{len(calls)} direct/{len(indirect)} indirect; static only')", "print(f'PASS native owner/resource preamble {len(addresses)} instructions/9functions/{len(calls)} direct/{len(indirect)} indirect; static only')")
auditScript=out/'audit_preamble470.py';auditScript.write_text(s,encoding='utf-8')
subprocess.run([sys.executable,str(auditScript),'--output',str(out/'audit.json')],check=True)
m=json.loads((out/'audit.json').read_text(encoding='utf-8'))
for q in m['evidence']:verify(q)
rows=['#pragma once','struct OwnerSpan470{unsigned start;size_t raw,length;const char*hash;};','static const OwnerSpan470 OwnerSpans470[]={']
for q in m['spans']: rows.append(f'{{{q["start"]}u,{q["rawOffset"]}u,{q["length"]}u,"{q["sha256"]}"}},')
rows+=['};','struct OwnerCall470{unsigned instruction,target;size_t displacement;};','static const OwnerCall470 OwnerCalls470[]={']
for q in m['directCalls']:rows.append(f'{{{q["instruction"]}u,{q["target"]}u,{q["displacementOffset"]}u}},')
rows+=['};','struct OwnerGlobal470{unsigned instruction,address;size_t displacement;};','static const OwnerGlobal470 OwnerGlobals470[]={']
for q in m['globalOperands']:rows.append(f'{{{q["instruction"]}u,{q["address"]}u,{q["displacementOffset"]}u}},')
rows+=['};','struct OwnerLiteral470{unsigned instruction,value;size_t displacement;};','static const OwnerLiteral470 OwnerLiterals470[]={']
for q in m['literalPointers']:
    assert q['immediateSize']==4
    rows.append(f'{{{q["instruction"]}u,{q["value"]}u,{q["immediateOffset"]}u}},')
q=next(q for q in m['constants'] if q['address']==0x5C6750)
rows+=['};',f'static constexpr size_t CookieRaw470={q["rawOffset"]}u;',f'static const char*CookieHash470="{q["sha256"]}";']
(out/'owner_audit470.h').write_text('\n'.join(rows)+'\n',encoding='utf-8')
subprocess.run([sys.executable,str(r/'Tools/Automation/Generate-NativeOgg469Headers.py'),'--output',str(out/'ogg_audit469.h')],check=True)
s=(r/'Tools/Native/CodecOverlapOracle/codec_ogg_family_oracle469.cpp').read_text(encoding='utf-8').split('int wmain(',1)[0]
(out/'ogg469_helpers.h').write_text(s,encoding='utf-8')
print('PASS native preamble metadata; frozen Ogg469 helpers reused; no execution')
