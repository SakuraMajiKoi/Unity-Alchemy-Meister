"""Create the bounded repeat/held-skip diagnostic; never relax source admission."""
from pathlib import Path
import json,hashlib,runpy
r=Path.cwd();a=r/'Tools/Artifacts/Room699';a.mkdir(exist_ok=False)
def write(p,s):
 with p.open('x',encoding='utf-8',newline='') as f:f.write(s)
p=r/'Ported Game/Assets/Scripts/DevelopmentFixtures/CanonicalReplay698.cs'
s=p.read_text(encoding='utf-8').replace('698','699')
# Production guard remains698; only the input-only fixture is new.
for name in ('ReplayPlayback','ReplayPlaybackPolicy','OpaqueNativeTextReads'):
 s=s.replace(name+'699',name+'698')
s=s.replace('private int stage,last=', 'private int visit=1,skipPhase,skipBefore,skipLast,sceneBefore;private int stage,last=')
s=s.replace('private void Send(bool left=false,bool right=false,int action=-1)', 'private void Send(bool left=false,bool right=false,int action=-1,bool heldSkip=false)')
s=s.replace('if(key>=0)device.QueueKeyDown(key,false);','if(key>=0)device.QueueKeyDown(key,false);if(heldSkip)device.CaptureKeyboard(0x40,0); // Native held action6; Workshop678 proof, no OS input.')
s=s.replace('playback.SceneInstructions==0||playback.EntryYieldProven','playback.SceneInstructions==sceneBefore||playback.EntryYieldProven')
s=s.replace('playback.SourceReads==1','playback.SourceReads==visit')
s=s.replace('before first opcode PASS\");Send();stage=12;', 'before first opcode PASS visit=\"+visit);Send();stage=12;')
s=s.replace('    if(t.StopLabel==\"native-message-wait-pending\"&&!keyDown)', '''    if(skipPhase==1&&Vm.NativeMessageWaitSkips>skipBefore)
    {
     skipPhase=2;skipLast=Vm.NativeMessageWaitSkips;passes=0;Send();
     Events.Add("Replay699 held native Ctrl action advanced PASS visit="+visit+" skips="+(skipLast-skipBefore));return;
    }
    if(skipPhase==3){if(Vm.NativeMessageWaitSkips>skipLast){skipLast=Vm.NativeMessageWaitSkips;passes=0;}return;}
    if(t.StopLabel=="native-message-wait-pending"&&!keyDown)''')
s=s.replace('     ackBefore=Vm.NativeMessageWaitCompletions;Send(action:4);keyDown=true;', '''     if(skipPhase==0){skipBefore=Vm.NativeMessageWaitSkips;skipLast=skipBefore;Send(heldSkip:true);skipPhase=1;return;}
     if(skipPhase==2)
     {
      Require(Vm.NativeMessageWaitSkips==skipLast,"released held action no longer skips messages");
      Events.Add("Replay699 held skip release rearmed native wait PASS visit="+visit);
      ackBefore=Vm.NativeMessageWaitCompletions;Send(action:4);keyDown=true;skipPhase=4;return;
     }
     if(skipPhase==4){Require(acknowledgements>=visit,"native Confirm works after held skip release");Send(heldSkip:true);skipPhase=3;}
''')
s=s.replace('acknowledgements>1&&!keyDown&&playback.Policy.Returns==1','acknowledgements>=visit&&!keyDown&&playback.Policy.Returns==visit&&skipPhase==3&&Vm.NativeMessageWaitSkips>skipBefore')
s=s.replace('    Send(right:true);stage=4;return;', '''    Send();Require(!device.SkipActive,"held-only skip did not latch global skip");
    if(visit<2){visit++;skipPhase=0;checkedPublication=false;sceneBefore=playback.SceneInstructions;neutralCallback=guardSamples();stage=10;Events.Add("Replay699 clean menu repeated-entry boundary PASS");return;}
    Send(right:true);stage=4;return;''')
# Helper avoids declaration after stage12; repeated hover waits for a new raw sample.
s=s.replace(' private int L(uint n)', ' private int guardSamples()=>client.Prepared.Replay696!.RawMouseSamples;\n private int L(uint n)')
s=s.replace('Replay699 authored right cancel clean ROOM return PASS','Replay699 two visits held skip/release/Confirm clean ROOM return PASS')
s=s.replace('// save/view collection pixels, extract words, sync audio or select an entry.','// save/view collection pixels, extract words or sync audio. First approved entry only.')
write(r/'Ported Game/Assets/Scripts/DevelopmentFixtures/CanonicalReplay699.cs',s)
p=r/'Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.cs';s=p.read_text(encoding='utf-8')
s=s.replace('private static CanonicalReplay698? replay698;','private static CanonicalReplay698? replay698;private static CanonicalReplay699? replay699;')
s=s.replace('and not "replayentry")','and not "replayentry" and not "replayrepeat")')
start=s.index('        if(roomTest689=="replayentry"&&!replayPlayback698)');end=s.index('        if((roomTest689=="replayshell"',start)
block=s[start:end].replace('"replayentry"','"replayrepeat"').replace('replay698','replay699').replace('CanonicalReplay698','CanonicalReplay699').replace('REPLAY698_READY','REPLAY699_READY')
s=s[:end]+block+s[end:];p.write_text(s,encoding='utf-8',newline='')
test=(r/'Tools/Automation/Test-CodexReplay698.py').read_text(encoding='utf-8')
test=test.replace("source=source.replace('registered", "source=source.replace('registered")
# Execute the existing adapter with an additional replacement at its final exec.
test=test.replace("exec(compile(source,str(Path(__file__)),'exec'))", "source=source.replace('replayentry','replayrepeat').replace('REPLAY698_READY','REPLAY699_READY').replace('replay698-events','replay699-events').replace('Replay698 authored right cancel clean ROOM return PASS','Replay699 two visits held skip/release/Confirm clean ROOM return PASS')\nexec(compile(source,str(Path(__file__)),'exec'))")
write(r/'Tools/Automation/Test-CodexReplay699.py',test)
stages=[]
for tag,mode in [('Repeat','replayrepeat'),('Title','title')]:
 stages.append(dict(name=tag,command=['C:/Python314/python.exe','-I','-S','-B','-X','utf8','Tools/Automation/Test-CodexReplay699.py','CodexReplay699Player'+tag+'A','CodexReplay699A',mode],reason='Input-only diagnostic dispatch added; exact-player repeat lifecycle or ordinary local-input Title must exercise it. Unchanged production contracts reuse698D source identity.',reaches='TITLE→ROOM→HMODE first registered entry twice, held native skip/release/Confirm/menu/Room' if tag=='Repeat' else 'Ordinary guarded development Title, no diagnostic fixture',timeoutSeconds=650))
write(a/'acceptance-planA.json',json.dumps(dict(milestone='699',changed=['New input-only repeat fixture and diagnostic dispatch; no production guard/VM/input changes'],stopOnFailure=True,stages=stages),indent=2))
write(r/'Doc/EushullyRoom699.md', '''# Replay699 repeat and held skip

User confirms698D initial guarded entry. Before broader source admission, test the same approved first scene twice through authored HMODE Confirm, held native action6, release/rearmed native message wait, one Confirm, held action to natural return, and Room cancel. Source hash/capability and all protected-content guards remain698 unchanged. No original text, protected frame export or voice. The native held0x40 hook and bindings reuse678/679 evidence; this cannot independently prove a physical Ctrl gesture. Each visit must prove fresh source capability, initial yield, ID-only producer, opaque in-memory publication and retained physical/voice isolation. No gameplay state, RNG or script jumps injected. Diagnostic passes reset only on observed progress; owned player timeout600s.

Primary owns lifecycle integration and review. No new delegation: bounded two-file diagnostic change uses already pinned production contracts; another source investigation would duplicate it. No model/token/cost claims. Build once then repeat and Title on that frozen binary. Reuse698 regressions only if all production source matches698D except diagnostic dispatch; source comparison must validate this before adoption. Every failure and complete measured slow frame retained; hard33ms/native/loading2s/C3 remain open. Shipping persistence disabled, no background playtester.
''')
# Preserve discovery failures without pretending they were runtime failures.
detail='Read-only discovery errors: Get-Content Plan.md missing (correct Doc/Plan.md); rg guessed UnityBootstrap.cs/FieldDevelopment.cs/Sys4UnityBootstrap.cs absent (actual paths discovered with rg --files). No runtime or protected data affected.'
write(a/'tooling-discovery-failure.txt',detail)
h=runpy.run_path(str(r/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](r,'Doc/WorkflowFailures.json');p=a/'tooling-discovery-failure.txt'
h['record_failure'](r,dict(test='Replay699-source-discovery',subsystem='Room699',build=None,classification='observed-failure',normalized_signature=detail,raw_signature=detail,evidence=dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg);h['save'](r,'Doc/WorkflowFailures.json',reg)
print('Prepared699 input-only diagnostic and pre-run scope')
