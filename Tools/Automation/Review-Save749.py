"""Pin full callback evidence, reader-clock discovery and requirement correction."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save749';ATT=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
m=runpy.run_path(str(ROOT/'Tools/Automation/NativeFunctionCoverage749.py'));facts=[]
for ident in ('234a6adbb6c749f9b3f52ff192f3d711','7798b1f1c6d54f8b80d765d546be5b1f'):
    folder=ATT/ident;d=read(folder/'result.json');assert d['status']=='PASS' and d['process']['active_processes_after']==0
    for row in d['acceptance']['functions']:
        p=folder/'exports'/('function-'+row['address']+'.txt');assert sha(p)==row['disassembly_sha256']
        text=p.read_text(encoding='utf-8');rows=m['parse'](text);cov=m['coverage'](text);assert len(rows)==row['instructions'] and not cov['fallOff'] and not cov['outsideConditionalBranches'] and not cov['indirectBranches']
        facts.append(dict(address=row['address'],path=p.relative_to(ROOT).as_posix(),sha256=sha(p),instructions=len(rows),coverage=cov,calls=[dict(at=a,operand=v) for a,op,v in rows if op=='CALL']))
assert len(facts)==11 and sum(r['instructions'] for r in facts)==1194
for ident in ('25f513e2b6af466aad81eb34c7deebd6','9d48e6d19bc446849ccdb7e83feb78c4'):
    d=read(ATT/ident/'result.json');assert d['status']=='PASS' and d['tests']==20
assert read(OUT/'CoverageA/result.json')['checks']==21 and read(OUT/'ReaderClockA/result.json')['endpointCases']==8589936
create(OUT/'native-review-A.json',dict(status='SCOPED_FULL_CALLBACK_CLEANUP_CLOCK_REVIEW',functions=facts,instructions=1194,nativeSafetyChecks=40,ownedProcessesRetired=8,
    findings={
    'legacy40E6B0':'Oldnumeric500rowlisting ends40EDE6withreachablefalloff althoughitsbodylabel extends40F06B. Fullfresh683rowexport adds183rowsandclosesdirectlistingfalloff. PriorA16/V08gateswereopen;no gameplay acceptance withdrawn. Directbranchcoveragealone couldnotdetectmissingsequentialtail.',
    '40E6B0':'Fulltail initializes encodedlocalinteger bankfrom593B0,zerosothernumericbanks,allocates3shadowarrays filledFF,createsemptyvectorowners58024/58028,readsbody,releasesstream,publishesentrypointer57FB8andprogress58014=0. Directstoresremainframe/sourceowned;allocators/stringctors/read/release/errors/aliases and fullcalleegraph remainunverified.',
    '40E380':'ReleasesselectedcontextGlobalAllocbufferandbank/string/shadow/vectorowners;clearsorinvalidatespercontextbookkeeping. UsesGlobalFree,557251/556960,55828Estringarraydestruction,409870/40B030andboundsfailure5568F2. Not a musicfade reset;validcontext/nonalias invariants and transitiveCRT/error effectsremainopen.',
    '42FE20/42F560':'Pairtemporarybodyresetsvtableandfreesbuffers8/Cvia556960;LZSStemporarybodyresetsvtableandfreesD42C. Nameddestructorbodiesreviewed,butfree/CRT/error/aliasclosure remains separate.',
    '431090':'Copiesreader410to40CbeforefreshWINMM.timeGetTimecall5743F0,thenunsignedMUL10624DD3/high32SHR6 storesfloor(tick/1000)to408. Receiver isVM+4D7C,notmusicVM+A4C2C. NEW R08requirescanonical owner/recording/persistence/order,not guessed epoch or sameclockstate. Reader408purpose/consumersnotfullyaudited.',
    '44E650/44E170':'44E650validstreambranchentersslotcriticalsection574078,marks42C=1,seeksstoredpositionvia574228andreturnshandle;errorformatter/5581E4remain.44E170returnsbasecatalogentryor delegatesmountednamespace401500;fallbackpointeropaque,no stringbytesinspected.',
    '5585E6/55BAD2/55E2A1/55E24F':'Localeacquisitionuses55DB0F/5628AD/56212C,managesTLS70bit2;foldingmaycall5629CD/55B947/566B9Fandseterrno.55E2A1obtainsTLSvia55DA96orreturnsfallback5C69A8.55E24Fcalls55E222invalidparameterdispatch. No harmless/no-global-effects claim.'},
    remaining={'A16/V08/X10/U04':['callbackcallee/resource/CRT/alias/errorgraph','55828E/5582F1stringarraydestruction/construction','557251/556960/55768Dallocation/free and priorcopytails','locale55DB0F/5628AD/56212C/5629CD/55B947/566B9F','55DA96TLS/55E222invalidparameterdispatch','mountednamespace401500','source-reader clock408consumers/owner/recording NEW R08']},
    correction='747/748nativeparser findingsreferencedF01inventory;transportrequirementisF02. RetainhistoricalF01annotations/evidence,addexplicitassociationclarification,attachnewtransportproof toF02. No requirement state or earlier proofscopechanged.',
    limits='No complete nativepreservation/callerbinding/B7/AE/adoption/gameplay/writes/performance grant;listing coverage and bounded arithmetic are not full x86/exception/alias/callee proofs.'))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
p=OUT/'tooling-failure-1.json';raw='rg guessed Sys4Vm.NativeSave718.cs and Sys4Vm.NativeSave717.cs:filesnotfound;actualfilesdiscoveredwithrg--files as NativeSaveInitialization718.cs/NativeSaveTransitions717.cs.'
create(p,dict(diagnostic=raw,correction='No failedcommandrepeated;readactualdiscoveredsourcepaths;no runtimeeffect.'))
h['record_failure'](ROOT,dict(test='Save749 VM source path lookup',build='749tooling',subsystem='workflow',classification='Avoidable guessed source filenames',normalized_signature=raw,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),registry);h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
create(OUT/'risk.json',dict(change='Newdirectlistingfalloffguard and source-reader clockquantization verification;fixednativeevidenceonly. No runtimeC#orfixturechange;746source/binaryproofretainedwithinoriginalscope. Fullcallbackneededbecauseoldexportcapped500rows,not becauseoldnativebodyhad500instructions.',verification='21coveragechecks+3quantizationproperties/8589936bucketendpoints;40native safetychecks/twofreshcollections11functions1194instructions/all8ownedprocessesretired. No original/nativegame execution.',delegation='Primary retained couplednative/VM/receiver acceptance;no childorothermodel fallback;no unverifiedLunaidentityclaimed.',unknown='A16fullpreservation/transitiveeffectgraph,NEW R08source-reader owner/clockrecording,normalframes/outcome/adoption/gameplay/performance/writes remainopen.'))
print('Reviewed11functions1194instructions;NEW R08clockowner required;3failure/findings retained.')
