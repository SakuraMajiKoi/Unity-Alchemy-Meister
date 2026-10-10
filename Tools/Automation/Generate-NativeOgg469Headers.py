"""Emit numeric metadata only for the private native Ogg family."""
from pathlib import Path
import argparse,hashlib,json
r=Path.cwd();p=argparse.ArgumentParser();p.add_argument('--output',required=True);out=(r/p.parse_args().output).resolve();assert out.is_relative_to((r/'Tools/Artifacts').resolve()) and not out.exists()
a=r/'Tools/Artifacts/CombatC3Animated/NativeOgg469FamilyAudit/audit.json';m=json.loads(a.read_text(encoding='utf-8-sig'));assert m['status']=='PASS_STATIC_NATIVE_OGG_FAMILY_AUDIT' and m['instructionCount']==861 and m['functionCount']==22
for q in m['evidence']:assert hashlib.sha256((r/q['path']).read_bytes()).hexdigest().upper()==q['sha256'].upper()
rows=['#pragma once','struct Span469{unsigned start;size_t raw,length;const char*hash;};','static const Span469 Spans469[]={']
for q in m['spans']:rows.append(f'{{{q["start"]}u,{q["rawOffset"]}u,{q["length"]}u,"{q["sha256"]}"}},')
rows+=['};','struct Call469{unsigned instruction,target;size_t displacement;};','static const Call469 Calls469[]={']
for q in m['directCalls']:rows.append(f'{{{q["instruction"]}u,{q["target"]}u,{q["displacementOffset"]}u}},')
rows+=['};','struct Global469{unsigned instruction,address;size_t displacement;};','static const Global469 Globals469[]={']
for q in m['globalOperands']:rows.append(f'{{{q["instruction"]}u,{q["address"]}u,{q["displacementOffset"]}u}},')
q=m['crcTable'];rows+=['};',f'static const size_t CrcRaw469={q["rawOffset"]}u;',f'static const char*CrcHash469="{q["sha256"]}";']
out.parent.mkdir(parents=True,exist_ok=True);out.write_text('\n'.join(rows)+'\n',encoding='utf-8');print('PASS numeric native Ogg metadata; no execution')
