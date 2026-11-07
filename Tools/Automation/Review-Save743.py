"""Retain bounded script/native evidence and this turn's failed path lookup."""
from pathlib import Path
import hashlib,json,re,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save743'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
report=json.loads((OUT/'callback-control-B.json').read_text())
on=report['reports'][0]
assert not on['openEdges'] and len(on['rows'])==43
paths=['Tools/Artifacts/OpcodeBatch/native-1F4-1FB/opcode-1F7.txt','Tools/Artifacts/OpcodeBatch/native-202-203/opcode-203.txt','Tools/Artifacts/OpcodeBatch/native-20C-20E/opcode-20C.txt','Tools/Artifacts/OpcodeBatch/native-071-21D/opcode-21D.txt','Tools/Artifacts/OpcodeBatch/native-20C-20E/callee-489c40.txt','Tools/Artifacts/OpcodeBatch/native-071-21D/helper-4851e0.txt','Tools/Artifacts/OpcodeBatch/native-1F4-1FB/callee-484370.txt','Tools/Artifacts/OpcodeBatch/native-1F4-1FB/callee-4843c0.txt']
native=[]
for name in paths:
    p=ROOT/name;lines=p.read_text().splitlines();rows=[];active=False
    for line in lines:
        if line=='DISASSEMBLY':active=True;continue
        if line=='DECOMPILATION':break
        if active:
            match=re.fullmatch(r'([0-9a-fA-F]{8})\s+(\S+)\s*(.*)',line)
            if match:rows.append(match.groups())
    assert rows
    native.append(dict(path=name,sha256=sha(p),instructions=len(rows),calls=[dict(at=a,operand=v) for a,op,v in rows if op=='CALL'],tailJumps=[dict(at=a,operand=v) for a,op,v in rows if op=='JMP']))
create(OUT/'preload-effect-review-A.json',dict(status='PARTIAL_EFFECT_CONTRACT',source=report['sourceSha256'],script=dict(onTimeInstructions=43,overdueInstructions=2,returnByte=0x8170,conditionalPaths='Both literal branches retained,no condition value guessed. Visited-state convergence is not proof of loop termination.',opcodes=on['opcodes'],control=[dict(at=r['at'],op=r['op'],args=r['args']) for r in on['rows'] if r['op'] in (5,0x8c,0x8f,0xa0)],directAudioOpcodesAbsent=True,absenceScope='Reached authored opcodes only;no whole-engine audio/clock preservation inference.'),native=native,findings={'20C':'417D40conditionally samples timeGetTime into VM55DF0/55DF4 when635D8==0,then tail-jumps489C40. Managed canonical handler already follows this guard/sample/ExecuteFrame order;not a newly implemented runtime fix.', '21D':'421310reads destination before source,then4851E0copies0xB9words into destination record;missing-source path formats opaque error and calls4034E0. No error text read.', '1F7':'4202A0count<=1calls484370once;largercountcalls4843C0loop. Record removal calls tree/helper/destruction paths;not classified audio-inert transitively.', '203':'420990clamps/inherits color fields and calls4856F0;query486260and write helper remain explicit dependencies.', '489C40':'Presentation calls476EF0,47B370,47D450,486D50,489C20,484C70,47C9D0,476F30,483390,478160,47B510,4840A0under branches. Existing renderer evidence is reused;no unconditional native-clock/fade preservation certificate.'},openDependencies={'A18':['input consume/alias effects','D4/D5sort/reserve helpers retained742','native host flag/voice/fade path conditions','conditional helper loop behavior and renderer/error/virtual effects'], 'A16':['40FAA0success/helper alias and indirect/error effect closure','caller native clock domain and manager continuation','independent physical Sound/backend ownership before binding'], 'X07/R03':['20Cprelude graphics clock and render queue order','native historical clock provenance and full replay ordering'], 'X10':['previous CRTfree/copy/fill CPUtails','other format/allocation/alias/error callback effects']}))
raw="rg -n was given nonexistent Doc/NativeLoadAudio730.md; emitted: rg: Doc/NativeLoadAudio730.md: Das System kann die angegebene Datei nicht finden. (os error 2). Corrected by rg --files Doc --glob '*730*', locating Doc/NativeSaveCaller730.md. Failed lookup ran once;no runtime effect."
p=OUT/'path-lookup-failure.json';create(p,dict(raw=raw,correctedPath='Doc/NativeSaveCaller730.md'))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save743 workflow path lookup',build=None,subsystem='workflow',classification='Retained research tool failure',normalized_signature='guessed NativeLoadAudio730 path',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),registry)
h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
print('Retained43/2instruction scoped effect review,eight native evidence pins,and failed path lookup;no preservation/adoption grant.')
