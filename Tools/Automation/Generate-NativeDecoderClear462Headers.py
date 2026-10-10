"""Frozen owned utilities and numeric retirement metadata; no native execution."""
from pathlib import Path
import argparse,hashlib,json,subprocess,sys
r=Path.cwd().resolve();a=r/'Tools/Artifacts/CombatC3Animated';ap=argparse.ArgumentParser();ap.add_argument('--output-directory',required=True);out=(r/ap.parse_args().output_directory).resolve();assert out.is_relative_to(r/'Tools/Artifacts')
subprocess.run([sys.executable,str(r/'Tools/Automation/Generate-NativeSetupHeader460Headers.py'),'--output-directory',str(out)],check=True)
m=json.loads((a/'NativeDecoderClear462Audit/audit.json').read_text(encoding='utf-8-sig'));assert m['status']=='PASS_STATIC_NATIVE_DECODER_CLEAR_AUDIT' and m['instructionCount']==366
for q in m['evidence']:assert hashlib.sha256((r/q['path']).read_bytes()).hexdigest().upper()==q['sha256'].upper()
rows=['#pragma once','struct ClearSpan462{unsigned start;size_t raw,length;const char*hash;};','static const ClearSpan462 ClearSpans462[]={']
for q in m['spans']:rows.append(f'{{{q["start"]}u,{q["rawOffset"]}u,{q["length"]}u,"{q["sha256"]}"}},')
rows+=['};','struct ClearCall462{unsigned instruction,target;size_t displacement;};','static const ClearCall462 ClearCalls462[]={']
for q in m['directCalls']:rows.append(f'{{{q["instruction"]}u,{q["target"]}u,{q["displacementOffset"]}u}},')
rows+=['};','struct ClearGlobal462{unsigned instruction,address;size_t displacement;};','static const ClearGlobal462 ClearGlobals462[]={']
for q in m['globalOperands']:rows.append(f'{{{q["instruction"]}u,{q["address"]}u,{q["displacementOffset"]}u}},')
rows+=['};'];(out/'decoder_clear_audit462.h').write_text('\n'.join(rows)+'\n',encoding='utf-8');print('PASS decoder retirement numeric metadata; no execution')
