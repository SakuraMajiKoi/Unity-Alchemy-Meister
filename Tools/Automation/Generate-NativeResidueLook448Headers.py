"""Compose frozen math/reader/guarded allocator and numeric residue metadata."""
from pathlib import Path
import argparse,json,hashlib,re,subprocess,sys
root=Path.cwd();art=root/'Tools/Artifacts/CombatC3Animated';ap=argparse.ArgumentParser();ap.add_argument('--output-directory',required=True);out=(root/ap.parse_args().output_directory).resolve();assert out.is_relative_to(root/'Tools/Artifacts')
def verify(r):assert hashlib.sha256((root/r['path']).read_bytes()).hexdigest().upper()==r['sha256'].upper()
for name,status in [('NativeBookPower438Acceptance.json','PASS_SCOPED_NATIVE_BOOK_POWER_ORACLE'),('NativeLargeBook440Acceptance.json','PASS_SCOPED_NATIVE_LARGE_BOOK_ORACLE'),('NativePacket404Acceptance.json','PASS_SCOPED_PACKET_INTEGER_ORACLE')]:
 m=json.loads((art/name).read_text(encoding='utf-8-sig'));assert m['status']==status
 for key in ('sources','static','reports','regressions','dependencies'):
  for r in m.get(key,[]):verify(r)
subprocess.run([sys.executable,str(root/'Tools/Automation/Generate-NativeLargeBook440Headers.py'),'--output-directory',str(out)],check=True)
p=art/'NativePacket404Build/x86/packet_audit404.h';m=json.loads((art/'NativePacket404Build/identity.json').read_text(encoding='utf-8-sig'));assert any(r.get('path','').replace('\\','/')==p.relative_to(root).as_posix() and r['sha256']==hashlib.sha256(p.read_bytes()).hexdigest().upper() for values in m.values() if isinstance(values,list) for r in values if isinstance(r,dict));(out/'packet404_numeric.h').write_bytes(p.read_bytes())
s=(root/'Tools/Native/CodecOverlapOracle/codec_packet_oracle.cpp').read_text(encoding='utf-8');s=s[s.index('struct PacketCode'):s.index('int wmain(')].replace('==OriginalHash','=="977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4"');(out/'packet404_code.h').write_text(s,encoding='utf-8')
m=json.loads((art/'NativeCodec381Sources/identity.json').read_text(encoding='utf-8-sig'));source=art/'NativeCodec381Sources/vorbis/lib/res0.c';backends=art/'NativeCodec381Sources/vorbis/lib/backends.h'
for p in (source,backends):verify(next(r for r in m['files'] if r['path']==p.relative_to(root).as_posix()))
s=source.read_text(encoding='utf-8');b=backends.read_text(encoding='utf-8');look=re.search(r'typedef struct \{.*?\} vorbis_look_residue0;',s,re.S).group();info=re.search(r'typedef struct vorbis_info_residue0\{.*?\} vorbis_info_residue0;',b,re.S).group();(out/'public_residue448_layout.h').write_text(s.split('#include',1)[0]+info+'\n'+look+'\n',encoding='utf-8')
a=json.loads((art/'NativeResidueLook447Audit/audit.json').read_text(encoding='utf-8-sig'));assert a['status']=='PASS_STATIC_NATIVE_RESIDUE_LOOK_AUDIT'
for r in a['evidence']:verify(r)
rows=['// Numeric metadata only.','#pragma once','struct ResidueLookSpan{unsigned start;size_t raw,length;const char*hash;};','static const ResidueLookSpan ResidueLookSpans[]={']
for s in a['spans']:rows.append(f'{{{s["start"]}u,{s["rawOffset"]}u,{s["length"]}u,"{s["sha256"]}"}},')
rows+=['};','struct ResidueLookCall{unsigned instruction,target;size_t displacement;};','static const ResidueLookCall ResidueLookCalls[]={']
for c in a['directCalls']:rows.append(f'{{{c["instruction"]}u,{c["target"]}u,{c["displacementOffset"]}u}},')
rows+=['};'];c=a['globalOperands'][0];rows+=[f'constexpr size_t ResidueHalfRaw={c["rawOffset"]}u;',f'constexpr const char*ResidueHalfHash="{c["sha256"]}";'];(out/'residue_lookup_audit448.h').write_text('\n'.join(rows)+'\n',encoding='utf-8');print('PASS native residue metadata and licensed public layout composed; no execution')
