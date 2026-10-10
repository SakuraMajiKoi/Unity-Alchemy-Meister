"""Join frozen genuine decoder helpers and separately owned PCM publication."""
from pathlib import Path
import argparse,hashlib,json,subprocess,sys
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';p=argparse.ArgumentParser();p.add_argument('--output-directory',required=True);out=(r/p.parse_args().output_directory).resolve()
assert out.is_relative_to((r/'Tools/Artifacts').resolve()) and not out.exists()
def verify(q):assert hashlib.sha256((r/q['path']).read_bytes()).hexdigest().upper()==q['sha256'].upper(),q['path']
for name in ('NativeGenuineStream467Acceptance.json','NativeIntegerStream428Acceptance.json'):
    m=json.loads((a/name).read_text(encoding='utf-8-sig'));assert m['status'].startswith('PASS_SCOPED_')
    for key in ('sources','static','reports','regressions','dependencies'):
        for q in m.get(key,[]):verify(q)
subprocess.run([sys.executable,str(r/'Tools/Automation/Generate-NativeGenuineStream467Headers.py'),'--output-directory',str(out)],check=True)
b=json.loads((a/'NativeIntegerStream428Build/identity.json').read_text(encoding='utf-8-sig'));integer=out/'integer';integer.mkdir()
for q in b['generatedIncludes']:
    if Path(q['path']).name in ('owner_audit427.h','trunc_audit425.h'):
        verify(q);(integer/Path(q['path']).name).write_bytes((r/q['path']).read_bytes())
q=next(q for q in b['generatedIncludes'] if Path(q['path']).name=='integer_stream428_helpers.h');verify(q)
s=(r/q['path']).read_text(encoding='utf-8');s=s.split('namespace IntegerOwner427 {',1)[1].split('} // namespace IntegerOwner427',1)[0]
text='#pragma once\n#include <emmintrin.h>\n#include <cstdarg>\n#include "owner_audit427.h"\n#include "trunc_audit425.h"\nnamespace IntegerOwner427 {\n'+s+'\n}\n'
(integer/'integer_owner468_helpers.h').write_text(text,encoding='utf-8');print('PASS frozen genuine decoder and numeric integer publication composition; no execution')
