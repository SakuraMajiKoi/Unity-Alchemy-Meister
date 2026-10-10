"""Derive explicit initial/decode/worker-rewind precision matrix from frozen472."""
from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';m=json.loads((a/'NativeOggDecode472Acceptance.json').read_text(encoding='utf-8-sig'));assert m['status']=='PASS_SCOPED_NATIVE_OGG_DECODE_ORACLE'
for key in ('sources','static','reports','regressions','dependencies'):
 for q in m.get(key,[]):assert hashlib.sha256((r/q['path']).read_bytes()).hexdigest().upper()==q['sha256'].upper(),q['path']
s=(r/'Tools/Native/CodecOverlapOracle/codec_ogg_decode_oracle472.cpp').read_text(encoding='utf-8')
s=s.replace('for(int precision:{24,53})for(int rawFlag:{0,1})', 'for(int initialBits:{24,53})for(int decodeBits:{24,53})for(int rawFlag:{0,1})')
s=s.replace('Profile436 profile(precision);', 'Profile436 profile(initialBits);')
s=s.replace('for(int pass=0;pass<2;pass++){', 'for(int pass=0;pass<2;pass++){Profile436 initializationProfile(pass?decodeBits:initialBits);')
s=s.replace('mirror472=&publicState;activeDecode472=', 'Profile436 decodingProfile(decodeBits);mirror472=&publicState;activeDecode472=')
s=s.replace('expected[i],profile.cw,', 'expected[i],decodingProfile.cw,')
s=s.replace('cases==16&&streams==32&&books==1344&&packets==2160&&frames==336896&&preflights==4224&&integerBytes==1198080', 'cases==32&&streams==64&&books==2688&&packets==4320&&frames==673792&&preflights==8448&&integerBytes==2396160')
s=s.replace('PASS_SCOPED_NATIVE_OGG_DECODE_ORACLE', 'PASS_SCOPED_NATIVE_OGG_CONTEXT_MATRIX_ORACLE')
s=s.replace('on owned384 fixtures nearest24,53 and conversion flags0,1.', 'on owned384 fixtures initial24,53/decode24,53 and conversion flags0,1; second epoch reconstructs at decode precision as an explicit worker-rewind fixture, not observed live worker context.')
p=r/'Tools/Native/CodecOverlapOracle/codec_ogg_contexts_oracle473.cpp';assert not p.exists();p.write_text(s,encoding='utf-8')
s=(r/'Tools/Automation/Build-NativeOggDecode472.ps1').read_text(encoding='utf-8-sig')
s=s.replace('Build-NativeOggDecode472','Build-NativeOggContexts473').replace('codec_ogg_decode_oracle472.cpp','codec_ogg_contexts_oracle473.cpp').replace('codec_ogg_decode472.exe','codec_ogg_contexts473.exe')
s=s.replace('$sourcePins=$files|', "$files+=@('Tools/Automation/Prepare-NativeOggContexts473.py','Tools/Native/CodecOverlapOracle/codec_ogg_decode_oracle472.cpp')\n$sourcePins=$files|")
p=r/'Tools/Automation/Build-NativeOggContexts473.ps1';assert not p.exists();p.write_text(s,encoding='utf-8')
print('PASS explicit context matrix source/build prepared; no execution')
