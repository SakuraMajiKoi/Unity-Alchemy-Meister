"""Numeric floor1 lookup metadata and public licensed layout only."""
from pathlib import Path
import argparse,json,hashlib,re
root=Path.cwd();art=root/'Tools/Artifacts/CombatC3Animated';ap=argparse.ArgumentParser();ap.add_argument('--output-directory',required=True);out=(root/ap.parse_args().output_directory).resolve();assert out.is_relative_to(root/'Tools/Artifacts');out.mkdir(parents=True,exist_ok=True)
def verify(r):assert hashlib.sha256((root/r['path']).read_bytes()).hexdigest().upper()==r['sha256'].upper()
m=json.loads((art/'NativeFloatUnpack434Acceptance.json').read_text(encoding='utf-8-sig'));assert m['status']=='PASS_SCOPED_NATIVE_FLOAT_UNPACK_ORACLE'
for section in ('sources','static','reports','regressions','dependencies'):
 for r in m[section]:verify(r)
b=json.loads((art/'NativeFloatUnpack434Build/identity.json').read_text(encoding='utf-8-sig'));ref=next(r for r in b['generatedIncludes'] if r['path'].endswith('/trunc425_helpers.h'));verify(ref);(out/'trunc425_helpers.h').write_bytes((root/ref['path']).read_bytes())
p=art/'NativeCodec381Sources/vorbis/lib/floor1.c';source=p.read_text(encoding='utf-8');m=json.loads((art/'NativeCodec381Sources/identity.json').read_text(encoding='utf-8-sig'));ref=next(r for r in m['files'] if r['path']==p.relative_to(root).as_posix());verify(ref)
layout=re.search(r'typedef struct \{.*?\} vorbis_look_floor1;',source,re.S).group()
p=art/'NativeCodec381Sources/vorbis/lib/backends.h';ref=next(r for r in m['files'] if r['path']==p.relative_to(root).as_posix());verify(ref);backends=p.read_text(encoding='utf-8');info=re.search(r'typedef struct\{\s*int\s+partitions;.*?\} vorbis_info_floor1;',backends,re.S).group();macros='\n'.join(re.findall(r'^#define VIF_(?:POSIT|PARTS|CLASS) [0-9]+$',backends,re.M));(out/'public_floor446_layout.h').write_text(source.split('#include',1)[0]+macros+'\n'+info+'\n'+layout+'\n',encoding='utf-8')
a=json.loads((art/'NativeFloorLook445Audit/audit.json').read_text(encoding='utf-8-sig'));assert a['status']=='PASS_STATIC_NATIVE_FLOOR_LOOK_AUDIT'
for r in a['evidence']:verify(r)
rows=['// Numeric metadata only.','#pragma once','struct FloorSpan{unsigned start;size_t raw,length;const char*hash;};','static const FloorSpan FloorSpans[]={']
for s in a['spans']:rows.append(f'{{{s["start"]}u,{s["rawOffset"]}u,{s["length"]}u,"{s["sha256"]}"}},')
rows+=['};','struct FloorCall{unsigned instruction,target;size_t displacement;};','static const FloorCall FloorCalls[]={']
for c in a['directCalls']:rows.append(f'{{{c["instruction"]}u,{c["target"]}u,{c["displacementOffset"]}u}},')
rows+=['};'];j=a['jumpTable'];rows+=[f'constexpr size_t FloorJumpRaw={j["rawOffset"]}u;',f'constexpr const char*FloorJumpHash="{j["sha256"]}";','static const unsigned FloorJumpTargets[]={'+','.join(str(t)+'u' for t in j['numericTargets'])+'};'];(out/'floor_lookup_audit446.h').write_text('\n'.join(rows)+'\n',encoding='utf-8');print('PASS floor lookup numeric metadata and licensed public layout generated; no execution')
