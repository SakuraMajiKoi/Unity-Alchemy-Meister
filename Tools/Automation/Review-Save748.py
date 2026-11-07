"""Pin numeric transform/checksum ownership findings and explicit open edges."""
from pathlib import Path
import hashlib,json,re,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save748';ATT=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];facts=[]
for attempt in ('5abd8e6a87a04ee1b84187d90485e970','c906465ab9bb43168f4c1951f2373ecd'):
    folder=ATT/attempt;d=read(folder/'result.json');assert d['status']=='PASS' and d['process']['active_processes_after']==0
    for row in d['acceptance']['functions']:
        p=folder/'exports'/('function-'+row['address']+'.txt');assert sha(p)==row['disassembly_sha256']
        rows=parse(p.read_text(encoding='utf-8'));starts={a for a,_,_ in rows};assert len(rows)==row['instructions']
        facts.append(dict(address=row['address'],path=p.relative_to(ROOT).as_posix(),sha256=sha(p),instructions=len(rows),calls=[dict(at=a,operand=v) for a,op,v in rows if op=='CALL'],outsideBranches=[dict(at=a,operand=v) for a,op,v in rows if op.startswith('J') and re.fullmatch('0x[0-9a-f]+',v) and v[2:].zfill(8) not in starts]))
assert len(facts)==15 and sum(r['instructions'] for r in facts)==541
for ident in ('4a2d409295d84d5cb9f706c7621df84a','c5408a5fc511409b8c01b0b7cc473c7a'):
    d=read(ATT/ident/'result.json');assert d['status']=='PASS' and d['tests']==20
crc=read(OUT/'CrcA/result.json');assert crc['status']=='PASS_SCOPED' and crc['checks']==19 and crc['nativeEntriesCompared']==512
create(OUT/'native-review-A.json',dict(status='SCOPED_TRANSFORM_CHECKSUM_RECEIVER_REVIEW',functions=facts,instructions=541,nativeSafetyChecks=40,ownedProcessesRetired=8,
    findings={
    '42FE00/42FC20/42F540':'No-call constructors store only into supplied temporary receiver:pair buffer vtable/8/C,CRC800knownflag,LZSSvtable/D42C. No native music/timer/context owner supplied.',
    '42FC30/42FCC0':'No-call initializers populate256DWORDs each atreceiver0/400using04C11DB7/EDB88320;512entries evaluated from pinnednumericinstructions and comparedwith independentbitwise formulas. SyntheticCRCmessages agreewith zlib/reflected andbitwise/MSB;not native executable execution.',
    '42FDB0/42FD60':'Lazily initialize bothtables before settingreceiver800=1;read suppliedbytes andtable,return complementedCRC. Other writesarestack/thatflag. Native32bit signed length loop retained;invalidhostextents stillfailclosed in managedreader.',
    '42FEF0/42FFC0':'Allocate own input/output buffer via55768D;42FEF0conditionally frees previousC via556960,then unsigned exact-remainder pair division/XOR,updates ownC and callerstackseed words. DIVzero/overflow/allocation errors remain explicit;managed710refuses invaliddivision/hostbudgets.',
    '42FAE0':'Raw branch copies via556EF0;compressed branch clears onlyFEEringbytes via556A50,usesFFFringmask/cursorFEE,flagFF00and lengthnibble+3;writes suppliedoutput andtemporarydictionary. Existingmanagedknownness/bounds guards are not native invalid-pointer parity.',
    '42FFF0/42FBF0':'Fixedvtable deletingdestructors call42FE20/42F560respectively,then optionally556960onreceiver;wrapperidentity/ownership narrowed,destructorbodies/allocator effectclosure stillopen.',
    '55BA8B/55B992/55B9CB':'Default valid-pointer branch tail-jumps55B992,which foldsASCIIA..Zand comparesbytes with no calls or nonstackstores.55BA8Breads CRTglobal5CC968;localehelper55B9CBcalls5585E6/55BAD2andcan clear threadlocale+70bit2. Null/errorroutes write errno via55E2A1andcall55E24F;not no-effect or general string-comparison closure.'},
    remaining={'A16/F01/X10/U04':['42FE20pair-buffer destructorbody','42F560LZSS destructorbody','5585E6locale acquire/init','55BAD2locale charfold','55E2A1errno TLS','55E24Finvalidparameter path','55768D/556960allocator/free/CRTerrorclosure','556EF0/556A50CPUtails/copytables remainpriorX10','nativecallback40E6B0resources/contexts/alias/clock beforefulltransfer']},
    limits='Directreceiver/algorithm review only;no native callerpreservationcertificate,normal/error/alias/virtual/CRT/fullgraph claim,B7/AE/adoption/gameplay/writes/performance grant. ExistingF01transport proofs reused,not rewritten or promoted to wholeload.'))
create(OUT/'risk.json',dict(change='Fixed native evidence and boundedCRC-initializer numeric evaluator only. No runtime C#orfixturechanges;no freshly discovered transportcorrection. Frozen746source/binary proof reusedwithinoriginalscope,not rerun.',verification='40nativeoperation safetychecks;19narrow numericmodel/pin/oracle/refusalchecks comparing512tableentries;15functions541instructions/directreceiverreview;all8ownedprocessesretired. Modeldoesnot execute machinecode or supportarbitrary functions.',delegation='Primary retained couplednative/receiver/acceptance work;no subagent/modelrouting claim. No explicit resolvedLunachild verification performed,so no spawn.',uncovered='Destructorbodies/locale/TLS/error/allocator/copytail/callbackresource/clock and callertransfer;full restorationgraph remainsunestablished.'))
print('Pinned15functions/541instructions;40safety+19CRCchecks;explicitremainingdestructor/locale/CRT/callbackedges.')
