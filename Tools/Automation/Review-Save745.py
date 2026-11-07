"""Pin native timed-manager ordering,sort findings and pre-fix reproduction."""
from pathlib import Path
import hashlib,json,re,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save745'
NATIVE=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/8943c7b2c5a14ee98626f989a4937406'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
a=read(OUT/'HeadlessA/manager745/manager745.json');b=read(OUT/'HeadlessB/manager745/manager745.json')
assert a['checks']==b['checks']==40 and len(a['failures'])==21 and b['status']=='PASS'
assert sha(OUT/'HeadlessA/Sources/Tools/Probes/CombatBoundaryProbe/TimedManager745Tests.cs')==sha(ROOT/'Tools/Probes/CombatBoundaryProbe/TimedManager745Tests.cs')
result=read(NATIVE/'result.json');assert result['status']=='PASS' and result['process']['active_processes_after']==0
facts=[]
for row in result['acceptance']['functions']:
    p=NATIVE/'exports'/('function-'+row['address']+'.txt');assert sha(p)==row['disassembly_sha256']
    rows=[re.fullmatch(r'([0-9a-f]{8})\s+(\S+)\s*(.*)',s).groups() for s in p.read_text(encoding='utf-8').splitlines() if re.match(r'^[0-9a-f]{8}  ',s)]
    assert len(rows)==row['instructions'];starts={a for a,_,_ in rows}
    facts.append(dict(address=row['address'],path=p.relative_to(ROOT).as_posix(),sha256=sha(p),instructions=len(rows),calls=[dict(at=a,target=v) for a,op,v in rows if op=='CALL'],outsideBranches=[dict(at=a,target=v) for a,op,v in rows if op.startswith('J') and v.startswith('0x') and v[2:].zfill(8) not in starts]))
assert sum(r['instructions'] for r in facts)==615
insertion=(NATIVE/'exports/function-00423830.txt').read_text(encoding='utf-8')
for token in ('00423879  CMP EDI,EAX','0042387b  JL','0042387d  JG','0042387f  MOV EAX,dword ptr [ECX + 0x4]','00423885  JGE'):assert token in insertion
manager=ROOT/'Tools/Artifacts/OpcodeBatch/native-d5-manager/input-manager-4085d0.txt'
create(OUT/'native-review-A.json',dict(status='SCOPED_MANAGER_ORDER_PARTIAL_SORT',manager=dict(path=manager.relative_to(ROOT).as_posix(),sha256=sha(manager),ordering=['4085E8consuminginput','4085FDpendingclear','408621cancelPC','408627clear40','408633elapsed','408672shortsleep or408797Sleep1','408749pushalreadyredirectedPC','40877AcallbackPC','408780cursor++','408788Sleep0']),functions=facts,instructions=615,ownedProcessesRetired=4,sortFinding='423830insertion path compares signed timestamp then signed secondword before moving all4words.424C90partition also compares word0thenword4. ManagedTimestamp-only comparator is insufficient for equal timestamps/different second values;strictly increasing currentSAVErows do not exercise it.',remainingSort=['4244C0pivot/partition helper','418F30heap helper','equal-both-key permutation/nativealgorithm equivalence','alias/error/invalidextent handling'],limits='615numericinstructions collected with20safetychecks andall4ownedprocessesretired;critical ordering/comparator review only. No full native comparator/tie/algorithm certification or wholehost/caller-preservation/B7/load/adoption/gameplay acceptance.'))
p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==42 and not any(r['id']=='V12' for r in d['requirements'])
d['requirements'].append(dict(id='V12',group='VM execution restoration',state='unfinished',requirement='Native timed-row ordering compares signed timestamp then signed second word,with native partition/insertion/heap and equal-key record order;timestamp-only sort is insufficient for general callback/state restoration.',target_level='integration',stages=dict(implementation='745native insertion/partition numeric comparisons expose second signed key;managed comparator stilltimestamp-only;remaining4244C0/418F30and exactequal-key order need recovery',component='615instruction nativecollection/criticalcomparison review,not managed ordering regression or algorithm equivalence',integration='not verified;current TitleSAVE42strictlyincreasingtimestamps do not exercise secondary-key/tie paths',gameplay='not accepted'),evidence=['Doc/NativeTimedManager745.md'],introduced_session='20261026-745',revealed_by=['A18','V08','R03'],blocking_dependencies=[]))
p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
p=OUT/'HeadlessA/manager745.stderr.log'
h['record_failure'](ROOT,dict(test='Save745 pre-fix timed manager ordering',build='745HeadlessA',subsystem='VM/native timed input',classification='Expected pre-fix regression reproducer',normalized_signature='timed manager omits consuming input/fresh elapsed/cancel return ordering',raw_signature=p.read_text(encoding='utf-8'),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),registry)
h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
create(OUT/'risk.json',dict(change='Attached nativeinput policy:consume/clear pending actions,apply cancel flag/redirect,then sample existingManagerclock purpose. Continue native sleep/duecallback aftercancel;pushcancelPCasreturn. Pure clock-only compatibility unchanged. No new clock codec or physicalinput API.',tests='40same newchecks A21failedconditions→B40PASS;1081regressions.744one-shot initialization assertion now counts raw-held/suppression,allowing distinct required per-poll consumes independently checked by745;no new745assertion changed afterfix.',scope='Native input/clock/cancelordering only;wholehost,callback/context/errors,sortV12,candidatecaller/preservation/full load/B7/adoption/gameplayremainopen.',delegation='Primary owns coupled VM/input/native integration;no delegated session.'))
print('Retained21/40pre-fix failure;615instruction native review;NEW V12secondarysort unfinished,NEW I07integration pending.')
