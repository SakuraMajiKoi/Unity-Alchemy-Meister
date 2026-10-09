"""Native static-book parser composition; numeric metadata, owned helpers only."""
from pathlib import Path
import argparse,json,hashlib,subprocess,sys
root=Path.cwd();art=root/'Tools/Artifacts/CombatC3Animated';ap=argparse.ArgumentParser();ap.add_argument('--output-directory',required=True);out=(root/ap.parse_args().output_directory).resolve();assert out.is_relative_to(root/'Tools/Artifacts')
def verify(r):assert hashlib.sha256((root/r['path']).read_bytes()).hexdigest().upper()==r['sha256'].upper()
for name,status in [('NativeLargeBook440Acceptance.json','PASS_SCOPED_NATIVE_LARGE_BOOK_ORACLE'),('NativePacket404Acceptance.json','PASS_SCOPED_PACKET_INTEGER_ORACLE')]:
 m=json.loads((art/name).read_text(encoding='utf-8-sig'));assert m['status']==status
 for key in ('sources','static','reports','regressions','dependencies'):
  for r in m.get(key,[]):verify(r)
subprocess.run([sys.executable,str(root/'Tools/Automation/Generate-NativeLargeBook440Headers.py'),'--output-directory',str(out)],check=True)
p=root/'Tools/Native/CodecOverlapOracle/codec_large_book_oracle.cpp';s=p.read_text(encoding='utf-8').split('int wmain(',1)[0];(out/'large440_root_helpers.h').write_text(s,encoding='utf-8')
p=art/'NativePacket404Build/x86/packet_audit404.h';m=json.loads((art/'NativePacket404Build/identity.json').read_text(encoding='utf-8-sig'));assert any(r.get('path','').replace('\\','/')==p.relative_to(root).as_posix() and r['sha256']==hashlib.sha256(p.read_bytes()).hexdigest().upper() for values in m.values() if isinstance(values,list) for r in values if isinstance(r,dict));(out/'packet404_numeric.h').write_bytes(p.read_bytes())
s=(root/'Tools/Native/CodecOverlapOracle/codec_packet_oracle.cpp').read_text(encoding='utf-8');s=s[s.index('struct PacketCode'):s.index('int wmain(')].replace('==OriginalHash','=="977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4"');(out/'packet404_code.h').write_text(s,encoding='utf-8')
a=json.loads((art/'NativeStaticBook441Audit/audit.json').read_text(encoding='utf-8-sig'));assert a['status']=='PASS_STATIC_NATIVE_STATICBOOK_AUDIT'
for r in a['evidence']:verify(r)
rows=['// Numeric metadata only; no proprietary payload.','#pragma once','struct StaticBookSpan{unsigned start;size_t raw,length;const char*hash;};','static const StaticBookSpan StaticBookSpans[]={']
for s in a['spans']:rows.append(f'{{{s["start"]}u,{s["rawOffset"]}u,{s["length"]}u,"{s["sha256"]}"}},')
rows+=['};','struct StaticBookCall{unsigned instruction,target;size_t displacement;};','static const StaticBookCall StaticBookCalls[]={']
for c in a['directCalls']:rows.append(f'{{{c["instruction"]}u,{c["target"]}u,{c["displacementOffset"]}u}},')
rows+=['};'];(out/'staticbook_audit442.h').write_text('\n'.join(rows)+'\n',encoding='utf-8');print('PASS native parser numeric closure composed; no execution')
