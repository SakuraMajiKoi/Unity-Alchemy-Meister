"""All437 registered rows, measured coverage and explicit unverified boundaries."""
from pathlib import Path
import csv,hashlib,json,collections
r=Path.cwd();a=r/'Tools/Artifacts/Opcode707';read=lambda p:json.loads(p.read_text(encoding='utf-8'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=sha(p))
stages=read(a/'AcceptanceContinueC/stages.json');assert len(stages)==11 and all(s['exit']==0 for s in stages)
failed=[s for s in read(a/'AcceptanceC/stages.json') if s['exit']!=0];assert len(failed)==1
b=r/'Tools/Artifacts/Frontend576/CodexOpcode707C';identity=read(b/'execution.json');assert identity['status']=='PASS'
inventoryPath=r/'Doc/Game Systems/OpcodeInventory.json';inventory=read(inventoryPath);assert len(inventory['rows'])==437
registered={row['opcode'] for row in inventory['rows']};managed=collections.Counter();attempts=collections.Counter();refused=collections.Counter();kernelEntries=collections.Counter();byOpcode=collections.defaultdict(list);reports=[];kernelInstructions=kernelCalls=0
for stage in stages:
 run=r/'Tools/Artifacts/Frontend576'/stage['run'];e=read(run/'execution.json');i=read(run/'intent.json')
 assert e['status']=='PASS' and e['ownedProcessRetired'] and not e['changedPins']
 assert '--canonical-opcode-audit707' in i['command'] and '--user-room-presentation700' not in i['command']
 assert all(i['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256'))
 snaps=sorted(run.glob('opcode707-*.json'));assert snaps,'Missing measured coverage '+stage['stage'];p=snaps[-1];d=read(p)
 assert d['kernelInstructions']>0,'Kernel was not exercised '+stage['stage']
 counts={key:{int(k,16):v for k,v in d[key].items()} for key in ('managedAttempts','managedSucceeded','managedRefused','kernelEntryLowerBounds')}
 assert not counts['managedRefused'],'Refused dispatch in passing route '+stage['stage']
 assert all(counts['managedAttempts'].get(k,0)==v for k,v in counts['managedSucceeded'].items()),'Incomplete managed observation'
 managed.update(counts['managedSucceeded']);attempts.update(counts['managedAttempts']);refused.update(counts['managedRefused']);kernelEntries.update(counts['kernelEntryLowerBounds']);kernelInstructions+=d['kernelInstructions'];kernelCalls+=d['kernelCalls']
 observed=set(counts['managedSucceeded'])|set(counts['kernelEntryLowerBounds'])
 for op in observed:byOpcode[op].append(stage['stage'])
 reports.append(dict(stage=stage['stage'],seconds=e['seconds'],observedIdLowerBound=len(observed&registered),managedUnique=len(counts['managedSucceeded']),kernelInstructions=d['kernelInstructions'],kernelCalls=d['kernelCalls'],canonicalOwners=d['canonicalOwners'],coverage=pin(p),execution=pin(run/'execution.json'),intent=pin(run/'intent.json'),scope=stage['reason']))
observed=set(managed)|set(kernelEntries);unknown=observed-registered
rows=[]
for row in inventory['rows']:
 op=row['opcode'];seen=op in observed
 eligible=0x50<=op<=0x5f or op in (0x61,0x62,0x12c,0x8c,0xa0,0x8f,5)
 notes={0x143:'Legacy counter-only fallback exists; canonical native callback/clock selects append queue, branch not separately counted.',0x1f9:'Legacy dimensions fallback exists; canonical prepared-loader path fails closed, including reproduced17480.',0x2ca:'Unavailable media-clock zero fallback exists; caller/native missing-clock behavior unassessed.'}
 rows.append(dict(opcode=row['opcode_hex'],native_handler=row['native_handler'],native_contract_status=row['status'],retained_corpus_calls=row['effective_calls'],historical_implementation_status=row['implementation_status'],managed_successes=managed[op],managed_refusals=refused[op],kernel_entry_lower_bound=kernelEntries[op],kernel_internal_count='unknown' if eligible else 'not-eligible',current_execution_status='observed-in-passing-routes' if seen else 'not-observed-in-this-batch',routes=';'.join(byOpcode[op]),semantic_acceptance='not-established-by-execution-counts',source_review_note=notes.get(op,'')))
with (a/'opcode-coverage.csv').open('x',encoding='utf-8',newline='') as f:w=csv.DictWriter(f,fieldnames=list(rows[0]));w.writeheader();w.writerows(rows)
summary=dict(status='PARTIAL_EXECUTION_AUDIT_WITH_RETAINED_DRIVER_FAILURE',failedAttempts=failed,build=b.relative_to(r).as_posix(),buildIdentity=identity,registered=437,retainedCorpusUsed=inventory['counts']['corpus_used'],retainedUnused=inventory['counts']['native_unused'],catalogOnlySeparate=inventory['counts']['catalog_only'],nativeCompleteContracts=inventory['counts']['verified'],historicalSourceReferenceCandidates=inventory['counts']['implementation_candidates'],implementationCompletion=None,observedRegisteredLowerBound=len(observed&registered),unobservedRegistered=437-len(observed&registered),observedRetainedCorpusUsed=sum(row['opcode'] in observed and row['effective_calls']>0 for row in inventory['rows']),managedUnique=len(set(managed)&registered),managedSuccessfulInstructions=sum(managed.values()),managedRefusedInstructions=sum(refused.values()),nativeKernelInstructions=kernelInstructions,nativeKernelCalls=kernelCalls,kernelEntryUniqueLowerBound=len(set(kernelEntries)&registered),unregisteredObserved=[format(op,'03X') for op in sorted(unknown)],passingRoutes=len(reports),inventory=pin(inventoryPath),coverage=pin(a/'opcode-coverage.csv'),routes=reports,limits=['Automatic Arena combat input timed out before BTL; entry/Mission/controllable Field only passed. Failure retained and excluded from successful coverage counts.','Successful dispatch/route completion is not proof of native semantics or flawless behavior for all operands/states.','Native integer kernel is retained. Internal per-op histogram is unavailable; observed unique IDs include verified first-op kernel entry lower bounds only.','No all437-opcode implementation completion claim; unobserved IDs remain open, including opcodes unused in the retained corpus.','Protected playback remains guarded; true protected presentation/user-only paths are outside this audit.','Shipping saves, full native persistence, loading2s, hard33ms and C3 remain open; diagnostic counters are not performance acceptance.'])
(a/'coverage-summary.json').write_text(json.dumps(summary,indent=2))
table='\n'.join('| '+x['stage']+' | '+str(x['observedIdLowerBound'])+' | '+str(x['kernelInstructions'])+' | PASS |' for x in reports)
text=f'''# Opcode707 shared-build execution audit

**{len(reports)} bounded guarded routes passed; one automatic combat-input attempt failed** on **CodexOpcode707C**, assembly `{identity['assemblySha256']}`. The failed Arena attempt reached the highest-level roster and Field, then timed out before BTL. It is retained and excluded from successful coverage counts. Arena entry/Mission/controllable Field passed separately; autonomous combat remains open. At least **{summary['observedRegisteredLowerBound']}/437 registered opcode IDs** executed in the successful routes; **{summary['unobservedRegistered']}** were not observed. Managed dispatch recorded **{sum(managed.values()):,} successful instructions**, no returned unsupported/invalid dispatch in those successful routes; the unchanged native integer kernel executed **{kernelInstructions:,} instructions**.

These are execution observations, not a claim that those opcodes are flawless. Complete reviewed native contracts remain **68/437**. The retained corpus uses269 IDs, omits168 constructor registrations;117 catalog-only IDs are separate. Historical219 source-reference candidates are not a fresh implementation-completion count. All437 rows, including unknown/unobserved, are in `Tools/Artifacts/Opcode707/opcode-coverage.csv`.

The native kernel stayed enabled in every route. Its internal per-op distribution is unavailable; only actual first-op entries supply unique-ID lower bounds. No missing internal counts were estimated. Canonical owners only; no operand, scene text, image or voice content in counters. Snapshots at successive handoffs are cumulative per process: the last snapshot is used once, never double counted.

| Route | Observed registered ID lower bound | Native integer instructions | Result |
|---|---:|---:|---|
{table}

Church reproduction failed on first Shop image17480 after the full initial outfit and introduction. Corrected preparation follows reachability from Town, including Map/Shop/Arena/Workshop resources and existing purchase feedback. Optional protected children remain excluded before resolution and actual calls remain guarded; no opcode/gameplay state was bypassed. The corrected low-funds route proved two Shop visits/returns with funds6390 unchanged. Exact source/profile identities and counters are pinned in `coverage-summary.json`.

Source review also flags legacy fallback branches for143/1F9 and unavailable-media-clock zero for2CA. Primary qualification matters: canonical143 has a native queue path, canonical1F9 uses the prepared fail-closed surface loader, and opcode counts do not identify those branch choices. These are review boundaries, not three demonstrated canonical no-ops. See `provisional-handlers-review.md` and `primary-provisional-review.json`; no missing semantics were guessed or patched.

Limits: different operand/state combinations, later progression, unvisited menus/optional dependencies and all unobserved IDs remain open. This batch does not close native semantic/pixel/audio fidelity, original save/load compatibility, loading2s, hard33ms or C3. Save/Load/performance implementation stays after this audit and the reported Church correction. All failures and complete >16.67ms rows are retained separately.
'''
(r/'Doc/Opcode707Audit.md').write_text(text,encoding='utf-8');print(json.dumps({k:summary[k] for k in ('passingRoutes','registered','observedRegisteredLowerBound','unobservedRegistered','nativeCompleteContracts','managedSuccessfulInstructions','nativeKernelInstructions')}))
