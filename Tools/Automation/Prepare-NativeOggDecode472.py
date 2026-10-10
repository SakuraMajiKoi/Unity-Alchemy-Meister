"""Extend471 with full native decode census and borrowed embedded block arena."""
from pathlib import Path
import argparse,hashlib,json,subprocess,sys
r=Path.cwd().resolve();a=r/'Tools/Artifacts/CombatC3Animated';p=argparse.ArgumentParser();p.add_argument('--output-directory',required=True);out=(r/p.parse_args().output_directory).resolve()
assert out.is_relative_to(r/'Tools/Artifacts') and not out.exists()
def verify(q):assert hashlib.sha256((r/q['path']).read_bytes()).hexdigest().upper()==q['sha256'].upper(),q['path']
for name in ('NativeOggInitialization471Acceptance.json','NativeGenuineInteger468Acceptance.json'):
 m=json.loads((a/name).read_text(encoding='utf-8-sig'));assert m['status'].startswith('PASS')
 for key in ('sources','static','reports','regressions','dependencies'):
  for q in m.get(key,[]):verify(q)
subprocess.run([sys.executable,str(r/'Tools/Automation/Prepare-NativeOggInitialization471.py'),'--output-directory',str(out)],check=True)
s=(out/'audit_initialization471.py').read_text(encoding='utf-8')
s=s.replace("'NativeSound368Decoder':[0x46D350,0x46D910]", "'NativeSound368Decoder':[0x46D350,0x46D9F0,0x46D910]").replace('0x574210,0x574320}', '0x574210,0x574320,0x57E9F0}')
s=s.replace('PASS_STATIC_NATIVE_OGG_INITIALIZATION_AUDIT','PASS_STATIC_NATIVE_OGG_DECODE_AUDIT').replace('functionCount=10','functionCount=11').replace('/10functions/','/11functions/')
(out/'audit_decode472.py').write_text(s,encoding='utf-8');subprocess.run([sys.executable,str(out/'audit_decode472.py'),'--output',str(out/'decode_audit.json')],check=True)
m=json.loads((out/'decode_audit.json').read_text(encoding='utf-8'));rows=['#pragma once','struct OwnerSpan470{unsigned start;size_t raw,length;const char*hash;};','static const OwnerSpan470 OwnerSpans470[]={']
for q in m['spans']:rows.append(f'{{{q["start"]}u,{q["rawOffset"]}u,{q["length"]}u,"{q["sha256"]}"}},')
rows+=['};','struct OwnerCall470{unsigned instruction,target;size_t displacement;};','static const OwnerCall470 OwnerCalls470[]={']
for q in m['directCalls']:rows.append(f'{{{q["instruction"]}u,{q["target"]}u,{q["displacementOffset"]}u}},')
rows+=['};','struct OwnerGlobal470{unsigned instruction,address;size_t displacement;};','static const OwnerGlobal470 OwnerGlobals470[]={']
for q in m['globalOperands']:rows.append(f'{{{q["instruction"]}u,{q["address"]}u,{q["displacementOffset"]}u}},')
rows+=['};','struct OwnerLiteral470{unsigned instruction,value;size_t displacement;};','static const OwnerLiteral470 OwnerLiterals470[]={']
for q in m['literalPointers']:
 assert q['immediateSize']==4;rows.append(f'{{{q["instruction"]}u,{q["value"]}u,{q["immediateOffset"]}u}},')
rows+=['};']
for q in m['constants']:
 label='Cookie' if q['address']==0x5C6750 else 'Factor';rows+=[f'static constexpr size_t {label}Raw472={q["rawOffset"]}u;',f'static const char*{label}Hash472="{q["sha256"]}";']
(out/'owner_audit472.h').write_text('\n'.join(rows)+'\n',encoding='utf-8')
# Reuse the accepted integer conversion helper, not its prepared owner shell.
b=json.loads((a/'NativeGenuineInteger468QualifiedBuild/identity.json').read_text(encoding='utf-8-sig'))
for q in b['generatedIncludes']:
 if Path(q['path']).name in ('integer_owner468_helpers.h','owner_audit427.h','trunc_audit425.h'):
  verify(q);(out/Path(q['path']).name).write_bytes((r/q['path']).read_bytes())
# Distinguish427 metadata's cookie record from the existing book-root record;
# owned helper references are renamed together. Native operands stay identical.
for name in ('owner_audit427.h','integer_owner468_helpers.h'):
 p=out/name;s=p.read_text(encoding='utf-8');s=s.replace('CookieSnapshot','IntegerCookieSnapshot472');p.write_text(s,encoding='utf-8')
# ArenaState gains an explicit borrowed root. All byte snapshots/normalization
# read that actual block; no copy or reinitialization replaces native owner.
p=out/'inverse/floor_inverse415_helpers.h';s=p.read_text(encoding='utf-8')
s=s.replace('vorbis_block* block(){return (vorbis_block*)(bytes.data()+Guard);}', 'vorbis_block*borrowed=nullptr;\n    vorbis_block* block(){return borrowed?borrowed:(vorbis_block*)(bytes.data()+Guard);}\n    ArenaState(ArenaContext&context,vorbis_block*actual):borrowed(actual){require(actual&&context.records.empty(),"borrowed actual initialized block");bytes.fill(0xa5);}')
s=s.replace('auto result=bytes;unsigned local=', 'auto result=bytes;if(borrowed)memcpy(result.data()+Guard,borrowed,sizeof(vorbis_block));unsigned local=')
p.write_text(s,encoding='utf-8')
subprocess.run([sys.executable,str(r/'Tools/Automation/Generate-NativeOwnerDecode472Bridge.py'),'--output',str(out/'decode472_bridge.cpp')],check=True)
# The same translation unit owns initial empty block lifecycle and subsequent
# populated persistent arena; duplicate exported allocator definitions avoided.
s=(out/'block471_bridge.cpp').read_text(encoding='utf-8')
with (out/'decode472_bridge.cpp').open('a',encoding='utf-8') as f:f.write('\n'+s[s.index('struct Block471'):])
print('PASS full owner decode audit/conversion metadata/borrowed embedded arena; no execution')
