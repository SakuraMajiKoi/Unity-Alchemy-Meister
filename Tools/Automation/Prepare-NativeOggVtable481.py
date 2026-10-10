"""Extend frozen actual-worker478 with genuine native data/length virtual leaves."""
from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
m=json.loads((a/'NativeOggWorker478Acceptance.json').read_text(encoding='utf-8-sig'))
for group in ['sources','static','reports','regressions','dependencies']:
 for q in m.get(group,[]):assert hashlib.sha256((r/q['path']).read_bytes()).hexdigest().upper()==q['sha256'].upper(),q['path']
s=(r/'Tools/Native/CodecOverlapOracle/codec_ogg_worker_oracle478.cpp').read_text(encoding='utf-8')
needle='std::pair<unsigned,unsigned>{0x4034C0,0x4034D7},';assert s.count(needle)==1;s=s.replace(needle,needle+'{0x46CCC0,0x46CCD7},')
needle='vt[1]=(unsigned)(uintptr_t)entry(0x46D350);';assert s.count(needle)==1;s=s.replace(needle,needle+'vt[2]=(unsigned)(uintptr_t)entry(0x46D9F0);vt[3]=(unsigned)(uintptr_t)entry(0x46CCC0);vt[4]=(unsigned)(uintptr_t)entry(0x46CCD0);vt[5]=(unsigned)(uintptr_t)entry(0x46D910);')
s=s.replace('int rc=code.call<int>(0x46D9F0,owner471);','using Decode481=int(__thiscall*)(void*);int rc=((Decode481)(uintptr_t)code.vt[2])(owner471);using Data481=void*(__thiscall*)(void*);using Length481=int(__thiscall*)(void*);require(((Data481)(uintptr_t)code.vt[3])(owner471)==owner471+0x408&&((Length481)(uintptr_t)code.vt[4])(owner471)==(int)get470(owner471,0x26DC),"actual native data/length virtual methods retain source pointer and raw output length");')
s=s.replace('else code.call<void*>(0x46D910,owner471);','else{using Rewind481=void*(__thiscall*)(void*);((Rewind481)(uintptr_t)code.vt[5])(owner471);}')
s=s.replace('PASS_SCOPED_NATIVE_OGG_REAL_WORKER_ORACLE','PASS_SCOPED_NATIVE_OGG_WORKER_VTABLE_ORACLE').replace('Whole-stream task boundary replaces refill,not physical Sound cadence/bootstrap.','Native decode/data/length/rewind execute through actual current private Ogg vtable;whole-stream task replaces ring refill,not physical Sound cadence/bootstrap.')
p=r/'Tools/Native/CodecOverlapOracle/codec_ogg_vtable_oracle481.cpp';assert not p.exists();p.write_text(s,encoding='utf-8')
s=(r/'Tools/Automation/Build-NativeOggWorker478.ps1').read_text(encoding='utf-8-sig').replace('Build-NativeOggWorker478','Build-NativeOggVtable481').replace('codec_ogg_worker_oracle478.cpp','codec_ogg_vtable_oracle481.cpp').replace('codec_ogg_worker478.exe','codec_ogg_vtable481.exe')
needle="$driver=";assert s.count(needle)==1;s=s.replace(needle,"& python Tools/Automation/Prepare-NativeOggVtable481Metadata.py --directory $folder\nif($LASTEXITCODE -ne 0){throw 'Native getter/vtable metadata failed'}\n"+needle)
needle='$sourcePins=$files|';assert s.count(needle)==1;s=s.replace(needle,"$files+=@('Tools/Automation/Prepare-NativeOggVtable481.py','Tools/Automation/Prepare-NativeOggVtable481Metadata.py','Tools/Native/CodecOverlapOracle/codec_ogg_worker_oracle478.cpp')\n"+needle)
needle='$identity=';assert s.count(needle)==1;s=s.replace(needle,"$getterAuditPath=Join-Path $folder 'vtable_audit481.json';$getterAudit=Get-Content -LiteralPath $getterAuditPath -Raw|ConvertFrom-Json\nPin-Refs $getterAudit.evidence 'Native getter evidence'\n$auditPins+=@(@{path=$getterAuditPath.Substring($root.Length+1);sha256=(Get-FileHash -LiteralPath $getterAuditPath).Hash})+@($getterAudit.evidence)\n"+needle)
p=r/'Tools/Automation/Build-NativeOggVtable481.ps1';assert not p.exists();p.write_text(s,encoding='utf-8')
s=(r/'Tools/Automation/Test-NativeOggWorker478.ps1').read_text(encoding='utf-8-sig').replace('Test-NativeOggWorker478','Test-NativeOggVtable481').replace('PASS_SCOPED_NATIVE_OGG_REAL_WORKER_ORACLE','PASS_SCOPED_NATIVE_OGG_WORKER_VTABLE_ORACLE')
p=r/'Tools/Automation/Test-NativeOggVtable481.ps1';assert not p.exists();p.write_text(s,encoding='utf-8')
print('PASS actual data/length/decoder/rewind vtable source derived; no execution')
