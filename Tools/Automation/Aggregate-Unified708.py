"""Retain all437 rows and measured same-binary coverage without semantic promotion."""
from pathlib import Path
import collections,csv,hashlib,json,sys
r=Path.cwd();tag=sys.argv[1];assert len(tag)==1 and tag.isalpha()
a=r/'Tools/Artifacts/Unified708';out=a/('Audit'+tag);out.mkdir()
read=lambda p:json.loads(p.read_text(encoding='utf-8'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
pin=lambda p:dict(path=p.relative_to(r).as_posix(),sha256=sha(p))
assert read(a/('Final'+tag)/'result.json')['status']=='PASS'
stages=read(a/('Acceptance'+tag)/'stages.json');assert len(stages)==19 and all(x['exit']==0 for x in stages)
stages=[dict(stage='Arena',run='CodexUnified708PlayerArena'+tag,reason='Highest80/64/52, fee400, actual BTL exchange and controllable Field Mode return; not a complete match/victory proof')]+stages
b=r/'Tools/Artifacts/Frontend576'/('CodexUnified708'+tag);identity=read(b/'execution.json');assert identity['status']=='PASS'
inventoryPath=r/'Doc/Game Systems/OpcodeInventory.json';inventory=read(inventoryPath);assert len(inventory['rows'])==437
registered={x['opcode'] for x in inventory['rows']};managed=collections.Counter();attempted=collections.Counter();kernel=collections.Counter();byOpcode=collections.defaultdict(list);reports=[];kernelInstructions=kernelCalls=0
for stage in stages:
 run=r/'Tools/Artifacts/Frontend576'/stage['run'];e=read(run/'execution.json');i=read(run/'intent.json')
 assert e['status']=='PASS' and e['ownedProcessRetired'] and not e['changedPins']
 assert '--canonical-opcode-audit707' in i['command'] and '--user-room-presentation700' not in i['command']
 assert all(i['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256'))
 snapshots=sorted(run.glob('opcode707-*.json'));assert snapshots,stage['stage'];p=snapshots[-1];d=read(p)
 assert d['kernelInstructions']>0 and not d['managedRefused']
 counts={key:{int(k,16):v for k,v in d[key].items()} for key in ('managedAttempts','managedSucceeded','kernelEntryLowerBounds')}
 assert counts['managedAttempts']==counts['managedSucceeded']
 managed.update(counts['managedSucceeded']);attempted.update(counts['managedAttempts']);kernel.update(counts['kernelEntryLowerBounds']);kernelInstructions+=d['kernelInstructions'];kernelCalls+=d['kernelCalls']
 seen=set(counts['managedSucceeded'])|set(counts['kernelEntryLowerBounds'])
 for op in seen:byOpcode[op].append(stage['stage'])
 reports.append(dict(stage=stage['stage'],observedRegisteredLowerBound=len(seen&registered),kernelInstructions=d['kernelInstructions'],canonicalOwners=d['canonicalOwners'],coverage=pin(p),execution=pin(run/'execution.json'),intent=pin(run/'intent.json'),scope=stage['reason']))
observed=set(managed)|set(kernel);assert not observed-registered
rows=[]
notes={0x143:'Canonical append queue versus legacy counter fallback: branch not separately counted.',0x1F9:'Canonical prepared-loader path fails closed; legacy dimension fallback is not this route.',0x2CA:'Unavailable media-clock zero fallback remains unassessed.'}
for row in inventory['rows']:
 op=row['opcode'];eligible=0x50<=op<=0x5F or op in (5,0x61,0x62,0x12C,0x8C,0xA0,0x8F)
 rows.append(dict(opcode=row['opcode_hex'],native_handler=row['native_handler'],native_contract_status=row['status'],retained_corpus_calls=row['effective_calls'],historical_implementation_status=row['implementation_status'],managed_successes=managed[op],kernel_entry_lower_bound=kernel[op],kernel_internal_count='unknown' if eligible else 'not-eligible',execution_status='observed-in-passing-routes' if op in observed else 'not-observed-in-this-batch',routes=';'.join(byOpcode[op]),semantic_acceptance='not-established-by-execution-counts',source_review_note=notes.get(op,'')))
with (out/'opcode-coverage.csv').open('x',encoding='utf-8',newline='') as f:
 w=csv.DictWriter(f,fieldnames=list(rows[0]));w.writeheader();w.writerows(rows)
frontier=sorted((row for row in inventory['rows'] if row['effective_calls']>0 and row['opcode'] not in observed),key=lambda x:(-x['effective_calls'],x['opcode']))
failures=[pin(p) for p in sorted(a.glob('failure-CodexUnified708*.json'))]
limits=['Observed execution/returned dispatch is not native semantic or all-operand/state acceptance.','One real Arena exchange/Field return, not a complete automated match victory, reward/unlock and Town return.','Native integer kernel retained; internal per-op histogram unknown. First-op entries give unique-ID lower bounds only.','437 registered rows retained;269 retained-corpus-used IDs and168 unused registrations;117 catalog-only IDs separate. No fresh full installed-corpus census.','Guarded collection playback only. Normal protected user presentation is command-checked only, never launched by an agent.','Shipping Save/Load, full canonical persistence, loading2s, hard33ms and C3 remain open. Named recipes do not save arbitrary current progress.']
summary=dict(status='PARTIAL_EXECUTION_AUDIT',build=b.relative_to(r).as_posix(),buildIdentity=identity,registered=437,observedRegisteredLowerBound=len(observed&registered),unobservedRegistered=437-len(observed&registered),retainedCorpusUsed=inventory['counts']['corpus_used'],unobservedRetainedCorpusUsed=len(frontier),nativeCompleteContracts=inventory['counts']['verified'],historicalSourceReferenceCandidates=inventory['counts']['implementation_candidates'],implementationCompletion=None,passingAuditedRoutes=len(reports),managedSuccessfulInstructions=sum(managed.values()),nativeKernelInstructions=kernelInstructions,nativeKernelCalls=kernelCalls,managedUnique=len(set(managed)&registered),kernelEntryUniqueLowerBound=len(set(kernel)&registered),inventory=pin(inventoryPath),coverage=pin(out/'opcode-coverage.csv'),routes=reports,retainedFailedAttempts=failures,limits=limits)
with (out/'coverage-summary.json').open('x') as f:json.dump(summary,f,indent=2)
with (out/'retained-corpus-frontier.json').open('x') as f:json.dump(dict(status='UNOBSERVED_FRONTIER',count=len(frontier),rows=[dict(opcode=x['opcode_hex'],retainedCalls=x['effective_calls'],nativeContractStatus=x['status']) for x in frontier],scope='Unobserved is unknown, not unsupported or irrelevant'),f,indent=2)
table='\n'.join('| '+x['stage']+' | '+str(x['observedRegisteredLowerBound'])+' | '+str(x['kernelInstructions'])+' |' for x in reports)
text=f'''# Opcode708 shared-binary execution audit

**{len(reports)} bounded guarded routes passed on CodexUnified708{tag}**, assembly `{identity['assemblySha256']}`. Actual Arena BTL exchange and Field Mode return are included. At least **{summary['observedRegisteredLowerBound']}/437 registered opcode IDs** executed; **{summary['unobservedRegistered']}** were not observed. Of269 retained-corpus-used IDs, **{len(frontier)}** remain unobserved. Complete reviewed native contracts remain **{summary['nativeCompleteContracts']}/437**, unchanged by these execution counts.

Managed dispatch completed **{sum(managed.values()):,} instructions**, without a returned unsupported/invalid dispatch in passing routes. The native integer kernel completed **{kernelInstructions:,} instructions**. Its internal distribution is unknown; only actual first-op kernel entries contribute per-ID lower bounds. The final cumulative handoff snapshot is counted once per process, including native session resets. Counters contain IDs/counts only, remain opt-in and are removed from manual launch commands.

All437 rows, semantic-status separation and unresolved legacy-fallback notes are in `Tools/Artifacts/Unified708/Audit{tag}/opcode-coverage.csv`. Historical219 source-reference candidates are not an implementation-completion count.168 registered IDs unused by the retained corpus and117 catalog-only IDs are separate. This is not a fresh scan of all installed optional content.

| Route | Observed registered ID lower bound | Native integer instructions |
|---|---:|---:|
{table}

Earlier automatic Arena attempts and the interrupted F Replay verification are retained separately and excluded from successful counts. The input driver now follows the source-proven sole-command auto-selection instead of waiting for a menu that does not appear. The manual trace assertion is restricted to active automation. Failed diagnostic hypotheses are not reclassified as unsupported gameplay opcodes.

The same-binary Church comparison records all34 catalog cells and authored gate inputs. Workshop Mode has no populated catalog entries and unwritten progression inputs; Map Mode explicitly supplies10 and displays the15 base entries produced by isolated SHINIT execution. No stock, flags or money are fabricated to equalize the profiles.

Limits: one Arena exchange is not a full automated victory/reward/unlock/Town-return proof. Unvisited operand/state combinations, later progression and unobserved IDs remain open. Protected playback is always guarded; normal protected user presentation is only command-checked. Native semantic/pixel/audio/timing fidelity, shipping Save/Load, full canonical persistence, loading2s, hard33ms and C3 remain open. Fresh build-specific named recipes are reconstruction proofs, not saves of arbitrary current progress.
'''
(r/'Doc/Opcode708Audit.md').write_text(text,encoding='utf-8')
print(json.dumps({k:summary[k] for k in ('passingAuditedRoutes','observedRegisteredLowerBound','unobservedRegistered','unobservedRetainedCorpusUsed','nativeCompleteContracts')}))
