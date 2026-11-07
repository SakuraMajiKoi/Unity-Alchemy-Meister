"""Fixed receiver/buffer facts, scoped managed verification, not alias admission."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save753';ATT=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/f429d0a91c5044bd9507c2f5367b6489'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
d=read(ATT/'result.json');assert d['status']=='PASS' and d['process']['active_processes_after']==0
assert read(ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/438c4505157d48a3b254f808357dae68/result.json')['tests']==20
parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];facts=[]
for f in d['acceptance']['functions']:
    p=ATT/'exports'/('function-'+f['address']+'.txt');assert sha(p)==f['disassembly_sha256'];rows=parse(p.read_text(encoding='utf-8'));assert len(rows)==f['instructions']
    facts.append(dict(address=f['address'],path=p.relative_to(ROOT).as_posix(),sha256=sha(p),instructions=len(rows),calls=[dict(at=a,operand=v) for a,op,v in rows if op=='CALL']))
image=ROOT/'Original Translated Game/age.exe';data=image.read_bytes();assert sha(image)=='977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4'
Pe=runpy.run_path(str(ROOT/'Tools/Automation/Inspect-NativeLoad741.py'))['Pe'];imports={r['iat']:r for r in Pe(data).imports()}
requested=['00574340','005740d8','005740d4'];assert all(k in imports for k in requested)
create(OUT/'fixed-imports-A.json',dict(imageSha256=sha(image),imports=[imports[k] for k in requested],scope='Fixedinitializerimports only;namesfromboundedPEreader,not guesses. No APIexecution.'))
head=ROOT/'Tools/Artifacts/Save753/HeadlessA';execution=read(head/'execution.json');assert execution['status']=='PASS_SCOPED' and execution['sourcePinsStable']
assert all(sha(ROOT/r['path'])==r['sha256'] for r in read(head/'intent.json')['sources'])
buffer=read(head/'buffers753/buffer753.json');prep=read(head/'preparation733/load-preparation733.json')
assert buffer['slots']==331 and buffer['records']==59490 and buffer['checks']==17640 and prep['checks']==3962 and prep['protectedRefusals']==2
create(OUT/'native-review-A.json',dict(status='SCOPED_BUFFER_RECEIVER_REVIEW',functions=facts,instructions=sum(x['instructions'] for x in facts),nativeSafetyChecks=20,ownedProcessesRetired=d['process']['total_owned_processes'],
    findings={
    '409D50':'Header300bytes->VM+A506C. RuntimeboundsA5180..A5194->57F08..57F1C. Sixbaseallocations include randomizedprefix;fourbytebanks allocate4*(bound+prefix+1),stringobjects1C*(bound+prefix+1)plus4countheader. Activealiasesbase+4prefix orstringbase+1Cprefix at57F20/28/30/38/40/48. Oneor2sets selectedbyvirtualproperty;actualallocator/RNGdomain/lifetimeandvirtualeffects remainunknown.',
    'bankclearcopy':'Fiveclears write4*(bound+1)intoactivesuffix. Fourcopies write4*savedcount;admittedsavedcount<=bound+1. Suffixfits allocation algebraically fornonnegativeprefix/nonoverflow/validallocation. No assertionthat nativephysicalheapaliases areknown. Bank5serializedbytes skipped,not copied.',
    'stringclear':'ForvalidCString length<FFFFFFFF,410700..410755 setsEDI=length;memmove41073Dcount=length-EDI=0. Emptystring skipscopy. Followinglength=0/terminatorstore remainrealwrites;SSOorheap selectedbycapacity10hex. Existingpointer/capacity/allocatorinvariants stillrequired,not inferredfromsavedsourcedata.',
    'graphics':'410A38copies2E4bytes toEBP-41C,endingEBP-138inside748hexstackreservation. Sourcethen advances2E4DWORDS;rowIDaddsoneDWORD,so2E5DWORDstride.410AE7copies2E4bytes toVM+4ACB4,ending4AF98. Bothmissnamedmusicfields.478A40initializesdestinationupto2E0andcallsfixedSetRectimport;also setsmanager+B574=1,so helperisnotdest-only/noop. Completex87/API/resourceeffects notclaimed.',
    '40F0C0':'Mode3selectssavedcontextScriptIdatVM+93418+414*slot,calls40E6B0,setscontextcode/block/returnfieldsandcalls431090source-readercompletion. ThisisR08sourceentry bookkeeping,notmusicclock;fullcallee/virtual/allocator/error effects remainopen.',
    'runtime753':'Newpurebufferplanvalidatesimmutablepayload/count/offset/recordgeometry andaggregateruntimebankbudget beforecandidateconstruction. Retains13directsitesandneverexecutesnativepointers/copies/RNGorprovidesadoptionpermit. Actualheapalias/preservation remainsseparate;readonlygeometrynotnewmutablegameowner.'},
    verification=dict(implementation='753bufferplanjoinedtoPrepareSlotbeforecallbackresolution/candidatecreation',component='17640bufferchecks/331slots/59490records;3962preparationchecks/329prepared/2protectedrefusals;2615observed/21boundary/13guardregressions,total24251checks',integration='Fresh753Unitypending whenreviewcreated;see sealedmanifest foractualresult',gameplay='Notaccepted;nativeB7/adoption/writer/performancegates retained'),
    corpus=dict(slots=331,records=59490,maximumCutoff=max(r['Cutoff'] for r in buffer['facts']),maximumInlineBytes=max(r['InlineBytes'] for r in buffer['facts']),runtimeBankByteSizes=sorted(set(r['RuntimeBankBytes'] for r in buffer['facts']))),
    remaining=['Actual558368randomprefixproducer/domainand556878allocatorvalidity,liveallocationnonalias/retirement','Genericcallerstate/source/resource/clock/backend/error transitiveeffects','R09exception/objectcleanup,R10globalrecordowner,R08sourceclock unfinished','B7/fullcallback/AE/privateoutcome/adoption/resumedgameplay/nativewriter/2s/hard33msgates']))
print(json.dumps(dict(status='REVIEWED_SCOPED',functions=len(facts),instructions=sum(x['instructions'] for x in facts),checks=24251,imports=[imports[k]['symbol'] for k in requested])))
