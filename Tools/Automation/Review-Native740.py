"""Pin numeric helper effect review; no native execution or original data writes."""
from pathlib import Path
import hashlib,json,re,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save740'
ATTEMPT=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/3597d4dc74634d4a902d6637eacf294b'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
assert json.loads((ATTEMPT/'result.json').read_text())['status']=='PASS'
facts=json.loads((ATTEMPT/'exports/save740a.json').read_text())['functions'];rows=[]
for fact in facts:
    p=ATTEMPT/'exports'/('function-'+fact['address']+'.txt')
    assert sha(p)==fact['disassembly_sha256']
    instructions=[re.fullmatch(r'([0-9a-f]{8})\s+(\S+)\s*(.*)',s).groups() for s in p.read_text().splitlines() if re.match(r'^[0-9a-f]{8}  ',s)]
    assert len(instructions)==fact['instructions']
    starts={at for at,_,_ in instructions}
    rows.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p),instructions=len(instructions),
        calls=[dict(at=at,operand=operand) for at,op,operand in instructions if op=='CALL'],
        directBranchesOutsideListing=[dict(at=at,target=operand) for at,op,operand in instructions if op.startswith('J') and operand.startswith('0x') and operand[2:].zfill(8) not in starts]))
assert sum(x['instructions'] for x in rows)==602
assert all(not x['directBranchesOutsideListing'] for x in rows)
create(OUT/'native-review-A.json',dict(status='REVIEWED_PARTIAL_NATIVE_CLOSURE',functions=rows,
    findings={
    '403650':'13instructions: fresh private image-file receiver; writes its vtable and pixel pointer; zeroes400bytes at+3C via556A50. No direct engine/clock/audio access. Callee memset semantics retained separately; receiver identity from437D80/437D98.',
    '4036d0':'29instructions: reads14-byte header into private helper+4 via574210 import; returns1 on nonzero result, otherwise copies opaque error bytes into private+440. Import identity/effects must be pinned, not inferred from address.',
    '403950':'2instructions: returns receiver+440, no memory write/call/clock/backend query. Error buffer address, not an error callback.',
    '435e90':'558instructions: renderer receiver and image-helper argument; indexed surface virtual calls at435F2B and43679F bracket palette/pixel copy loops; renderer+600 receives result. Direct calls: formatter/error helpers,403680 cleanup,memset/memcpy/security helper. No direct host A5198/music fade/timer stores observed. Virtual receiver/ABI and aliases remain dependencies; absence of direct audio instructions is not transitive proof.',
    '437cf0-format-split':'Default local format1 at437D54; non-BMP header path may replace it at43804A fromhelper+8. Animation uploader4016D0 reached only if format==2 at4382BE; therefore cannot assume every original resource takes BMP/default1. No resource payload decoded/viewed.'},
    unresolved='A16/X04/R02 still open: imported functions, virtual surface/destructor identity,403680cleanup,resource/error callbacks,normal/error/exception path and aliases;clock domain and complete loader/helper closure not established. No B7/adoption permit.',
    scope='Four fixed functions602numericinstructions;all explicit branches target listed instructions,not proof of indirect/exception completeness;20synthetic safetytests;4ownedprocessesretired;all pinned inputs/install/sources/existing research metadata stable.'))

h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
incidents=[
    ('prepare-syntax','Prepare-Save740.py: unmatched closing parenthesis at line45. Python parsed nothing; no preparation side effects. Preserved before correction as Tools/Automation/Prepare-Save740-before-syntax-fix.py.'),
    ('research-index-path','Get-Content Doc/ResearchIndex.md failed: guessed path; actual entry is Doc/Game Systems/ResearchIndex.md. Corrected read; no runtime effect.'),
    ('rg-native-argument','rg received PowerShell-only -ErrorAction as a native argument and rejected encoding flag parsing before search. No files modified; do not repeat this search syntax.')]
for key,raw in incidents:
    p=OUT/(key+'-failure.json');create(p,dict(raw=raw))
    h['record_failure'](ROOT,dict(test='Save740 tooling '+key,build=None,subsystem='workflow',classification='Retained tooling failure',normalized_signature=key,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),registry)
h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
print('Reviewed602instructions;3tooling failures retained/registered;B7 remains blocked.')
