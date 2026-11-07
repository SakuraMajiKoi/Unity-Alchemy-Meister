"""Retain bounded numeric review and immutable fixture identities."""
from pathlib import Path
import hashlib,json,re,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save738'
ATTEMPT=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/32cfbb05dfc445bd8b237ad05a747e88'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,v):
    with p.open('x',encoding='utf-8') as f:json.dump(v,f,indent=2);f.write('\n')
assert json.loads((ATTEMPT/'result.json').read_text())['status']=='PASS'
rows=[]
for p in sorted((ATTEMPT/'exports').glob('function-*.txt')):
    text=p.read_text();instructions=[s for s in text.splitlines() if re.match(r'^[0-9a-f]{8}  ',s)]
    starts={s[:8] for s in instructions};missing=[];calls=[]
    for line in instructions:
        match=re.fullmatch(r'([0-9a-f]{8})\s+(\S+)\s*(.*)',line);assert match
        at,op,operand=match.groups();operand=operand.strip()
        if op=='CALL':calls.append(dict(at=at,operand=operand))
        if op.startswith('J') and operand.startswith('0x') and operand[2:].zfill(8) not in starts:missing.append(dict(at=at,target=operand))
    rows.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p),instructions=len(instructions),calls=calls,staticBranchesOutsideListing=missing))
assert sum(x['instructions'] for x in rows)==479
create(OUT/'native-review-A.json',dict(status='REVIEWED_PARTIAL_NATIVE_CLOSURE',functions=rows,
    findings={'457b30':'Receiver14938;reads/decompresses and merges message-history/vector/string state; helper/error branches remain. No protected data read/exported by review.',
    '476650':'Error-report forwarding through conditional owner+410 callback; fallback431C00 and+420write. Not a resource-release proof; indirect callback unresolved.',
    '40b030':'String-element destructor;optional heap free then capacity15/length0/firstbyte0.',
    '559e00':'Unsigned64 remainder arithmetic;44instructions,no calls or stores through non-stack pointers.',
    '557ce0':'Unsigned64 multiplication arithmetic;19instructions,no calls or stores through non-stack pointers.',
    '478590':'Existing710C modular exponentiation calls the two arithmetic leaves;this named catalog helper dependency has no engine receiver or non-stack stores. Does not close catalog pointer bounds or full native load.'},
    unresolved='A16 remains open:437CF0format/virtual/helper effects,reader/resource/error/exception receiver alias closure and callback/resource owners. No complete native preservation or B7 admission inferred.',
    scope='Five new fixed functions,479numeric instructions,repeat-equal hashes;20synthetic safety tests and all4owned native processes retired;input/install/source/research metadata stable. Collection/semantic review distinct.'))
inputs=['Ported Game/Saves/NativeImport710/InputsA/SYS4REG.INI','Original Save Games/神採りアルケミーマイスター/SYS4REG.INI','Ported Game/Saves/NativeImport710/InputsA/SAVE/SAVE05.DAT']
create(OUT/'fixture-input-pins-A.json',dict(scope='Read-only settings/DAT identities before738Unity;source input copies are immutable runtime evidence,not writable save roots.',pins=[dict(path=n,sha256=sha(ROOT/n)) for n in inputs]))
create(OUT/'risk.json',dict(changed='Same733candidate Sound/SE now consumes725stored startup volumes/enables before resource reload;settings/query attached to same AudioState. Partial setup consumed and cannot fall back to legacy prefix. Postboot movie/host propagation refuses;no native flag/fade/clock knownness invented.',reuse='725/726native gain/boot contracts,733readonlycandidate,737actualcaller/privateprefix. New4400focusedchecks cover actualowner joining/failedsetup plus737/733/726/guards;freshUnityrequired for exactcaller/device integration. No redundant fullaudio/timer suite.',delegation='Primary owns coupled native receiver audit/Sound lifetime/integration/finalacceptance;no delegated session or inherited history.',gates='NativeB7/fullcallback/adoption/writes/gameplay/2s/frameacceptance stayclosed;user709Cunchanged;agentsalwaysguarded.'))
failure=OUT/'source-discovery-failure.json';create(failure,dict(raw='Get-Content Sys4NativeSoundPreferences.cs failed: type lives in a differently named source file. Follow-up used rg filename/symbol discovery;no runtime effect.'))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));r=h['load'](ROOT,'Doc/WorkflowFailures.json')
print(h['record_failure'](ROOT,dict(test='Save738 source discovery',build=None,subsystem='workflow',classification='Tool invocation failure',normalized_signature='Guessed SoundPreferences source filename',raw_signature=json.loads(failure.read_text())['raw'],evidence=dict(path=failure.relative_to(ROOT).as_posix(),sha256=sha(failure))),r));h['save'](ROOT,'Doc/WorkflowFailures.json',r)
