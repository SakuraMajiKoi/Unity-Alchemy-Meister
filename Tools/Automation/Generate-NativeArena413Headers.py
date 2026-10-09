"""Emit numeric arena relocation metadata only; no execution."""
from pathlib import Path
import argparse,hashlib,json
root=Path.cwd();art=root/'Tools/Artifacts/CombatC3Animated'
parser=argparse.ArgumentParser();parser.add_argument('--output-directory',required=True)
output=(root/parser.parse_args().output_directory).resolve()
assert output.is_relative_to((root/'Tools/Artifacts').resolve())
audit=json.loads((art/'NativeArena412ReviewedAudit/audit.json').read_text(encoding='utf-8-sig'))
assert audit['status']=='PASS_STATIC_BLOCK_ARENA_AUDIT' and audit['instructionCount']==84
for ref in audit['evidence']:
    assert hashlib.sha256((root/ref['path']).read_bytes()).hexdigest().upper()==ref['sha256']
rows=['// Numeric metadata only; no original instructions.',
      'struct ArenaSpan { unsigned start; size_t raw,length; const char* hash; };','static const ArenaSpan ArenaSpans[] = {']
for s in audit['spans']:rows.append(f'{{{s["start"]}u,{s["rawOffset"]}u,{s["length"]}u,"{s["sha256"]}"}},')
rows+=['};','struct ArenaCall { unsigned instruction,target; size_t displacement; };','static const ArenaCall ArenaCalls[] = {']
for r in audit['calls']:rows.append(f'{{{r["instruction"]}u,{r["target"]}u,{r["displacementOffset"]}u}},')
rows+=['};']
output.mkdir(parents=True,exist_ok=True);path=output/'arena_audit413.h';assert not path.exists();path.write_text('\n'.join(rows)+'\n',encoding='utf-8')
print('PASS: numeric arena allocation/retirement metadata; no execution.')
