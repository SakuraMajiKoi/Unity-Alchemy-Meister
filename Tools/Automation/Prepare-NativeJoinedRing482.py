"""Derive a new isolated genuine-codec/ring/worker oracle; frozen inputs unchanged."""
from pathlib import Path
import hashlib,json
r=Path.cwd(); a=r/'Tools/Artifacts/CombatC3Animated'
for name in ['NativeOggVtable481Acceptance.json','NativeSoundRing480Acceptance.json']:
 m=json.loads((a/name).read_text(encoding='utf-8-sig'))
 for key in ['sources','static','reports','regressions','dependencies']:
  for p in m.get(key,[]):
   assert hashlib.sha256((r/p['path']).read_bytes()).hexdigest().upper()==p['sha256'].upper(),p['path']
s=(r/'Tools/Native/CodecOverlapOracle/codec_ogg_vtable_oracle481.cpp').read_text()
s=s[:s.index('#include "native_worker478.h"')]
s=s.replace('vt[1]=(unsigned)(uintptr_t)entry(0x46D350);','vt[1]=(unsigned)(uintptr_t)&initialize482;')
s=s.replace('vt[2]=(unsigned)(uintptr_t)entry(0x46D9F0);','vt[2]=(unsigned)(uintptr_t)&decode482;')
s=s.replace('vt[3]=(unsigned)(uintptr_t)entry(0x46CCC0);','vt[3]=(unsigned)(uintptr_t)&data482;')
s=s.replace('vt[4]=(unsigned)(uintptr_t)entry(0x46CCD0);','vt[4]=(unsigned)(uintptr_t)&length482;')
s=s.replace('vt[5]=(unsigned)(uintptr_t)entry(0x46D910);','vt[5]=(unsigned)(uintptr_t)&rewind482;')
needle='struct OwnerCode472{'
decl='''static void* __fastcall initialize482(void*,void*,void*,int);
static int __fastcall decode482(void*,void*);
static void* __fastcall data482(void*,void*);
static int __fastcall length482(void*,void*);
static void __fastcall rewind482(void*,void*);
'''
s=s.replace(needle,decl+needle)
ring=(r/'Tools/Native/CodecOverlapOracle/native_sound_ring480.cpp').read_text()
ring=ring[ring.index('#include "audit480.h"'):ring.index('struct Chunk')]
ring=ring.replace('n<=8192','n<=65536')
s+='\n#include <map>\n#include "worker_audit478.h"\nnamespace Ring482 {\n'+ring+'\n}\n#include "joined_ring482_driver.h"\n'
p=r/'Tools/Native/CodecOverlapOracle/codec_joined_ring482.cpp';assert not p.exists();p.write_text(s,encoding='utf-8')
s=(r/'Tools/Automation/Build-NativeOggVtable481.ps1').read_text(encoding='utf-8-sig').replace('Build-NativeOggVtable481','Build-NativeJoinedRing482').replace('codec_ogg_vtable_oracle481.cpp','codec_joined_ring482.cpp').replace('codec_ogg_vtable481.exe','codec_joined_ring482.exe')
needle='$driver=Join-Path';s=s.replace(needle,"Copy-Item -LiteralPath (Join-Path $combat 'NativeSoundRing480FiniteCompared/prepared/audit480.h') -Destination (Join-Path $folder 'audit480.h')\n"+needle,1)
needle='$sourcePins=$files|';s=s.replace(needle,"$files+=@('Tools/Automation/Prepare-NativeJoinedRing482.py','Tools/Native/CodecOverlapOracle/joined_ring482_driver.h','Tools/Native/CodecOverlapOracle/codec_ogg_vtable_oracle481.cpp','Tools/Native/CodecOverlapOracle/native_sound_ring480.cpp','Tools/Artifacts/CombatC3Animated/NativeSoundRing480Acceptance.json','Tools/Artifacts/CombatC3Animated/NativeOggVtable481Acceptance.json')\n"+needle)
p=r/'Tools/Automation/Build-NativeJoinedRing482.ps1';assert not p.exists();p.write_text(s,encoding='utf-8')
print('PASS derived joined native ring/codec build source; no execution')
