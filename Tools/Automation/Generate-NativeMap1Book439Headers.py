"""Compose frozen436 constructor and438 math into owned maptype1 oracle."""
from pathlib import Path
import argparse,json,hashlib,subprocess,sys
root=Path.cwd();art=root/'Tools/Artifacts/CombatC3Animated';ap=argparse.ArgumentParser();ap.add_argument('--output-directory',required=True);out=(root/ap.parse_args().output_directory).resolve();assert out.is_relative_to(root/'Tools/Artifacts')
for name,status in [('NativeDecodedBook436Acceptance.json','PASS_SCOPED_NATIVE_DECODED_BOOK_ORACLE'),('NativeBookPower438Acceptance.json','PASS_SCOPED_NATIVE_BOOK_POWER_ORACLE')]:
 m=json.loads((art/name).read_text(encoding='utf-8-sig'));assert m['status']==status
 for key in ('sources','static','reports','regressions','dependencies'):
  for p in m[key]:assert hashlib.sha256((root/p['path']).read_bytes()).hexdigest().upper()==p['sha256'].upper()
for generator in ('Generate-NativeDecodedBook436Headers.py','Generate-NativeBookPower438Headers.py'):
 subprocess.run([sys.executable,str(root/'Tools/Automation'/generator),'--output-directory',str(out)],check=True)
s=(root/'Tools/Native/CodecOverlapOracle/codec_book_power_oracle.cpp').read_text(encoding='utf-8');s=s[s.index('static void __cdecl excluded_math'):s.index('struct Profile438')]
p=out/'power438_helpers.h';assert not p.exists();p.write_text(s,encoding='utf-8')
print('PASS frozen436/438 owned composition; no execution')
