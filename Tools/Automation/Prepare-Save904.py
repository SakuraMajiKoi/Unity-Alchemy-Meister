"""One batched form-admission audit; reuse903 runtime, no new Unity build."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save904';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
prior=json.loads((ROOT/'Tools/Artifacts/Frontend576/CodexLoad903A/intent.json').read_text(encoding='utf-8-sig'))
runtime=[x for x in prior['sources'] if x['path'].startswith('Ported Game/')]
assert all(sha(ROOT/x['path'])==x['sha256'] for x in runtime)
with (OUT/'test-intent-A.json').open('x',encoding='utf-8') as f:json.dump(dict(
    changed='Tools-only corpus783 optional read-only after-admission observer and new904 metadata profile audit/Program CLI. All current Unity/runtime Assets sources equal903snapshot;no newUnitybinaryneeded.',
    rationale='Allfive selectedmode physicalentries now confirmed;nextL4 work needs batched source/resource-form boundaries. Reuse one existing331immutable-file/core pass,instead of rebuilding dozens of complete physical sessions before locating refusals.',
    invariants='783default behavior and per-case firstfailure/immutable DAT-INI/RNG/PC/execution-refusal/core owner assertions retained. Observer calls existing RequireSaved only,never callbacks/pixels/audio/input/replacement. Every case continues after an expected source/profile refusal. Metadata-form acceptance is not fullsession or gameplay.',
    reused=dict(runtimeSourcePins=runtime,component903='Tools/Artifacts/Save903/VerifiedA/execution.json',diagnostic903='Tools/Artifacts/Save903/UnityDiagnosticA/execution.json',frameFailure903='Tools/Artifacts/Save903/BudgetA/execution.json'),
    tests='Freeze headless904once;run only affected331case core+profile audit. Fullsource graph/native/loading2s/writing/normalperf/C3 unknowns remain. No unguarded user output or original game process.'),f,indent=2)
for kind in ['Build','Verify']:
    source=(ROOT/f'Tools/Automation/{kind}-Save903.py').read_text(encoding='utf-8').replace('Save903','Save904').replace('BUILT903','BUILT904').replace('frozen903','frozen904')
    if kind=='Verify':
        lines=source.splitlines(True);found=[i for i,line in enumerate(lines) if 'for name,mode in [' in line];assert len(found)==1
        lines[found[0]]="    for name,mode in [('corpus','--restore-corpus904')]:\n";source=''.join(lines).replace('PASS_FOCUSED_VM_COST_AND_HOST_REGRESSIONS','PASS_BATCHED_CORPUS_PROFILE_AUDIT')
    with (ROOT/f'Tools/Automation/{kind}-Save904.py').open('x',encoding='utf-8') as f:f.write(source)
print('Prepared904single331-case metadata/core pass;903runtime unchanged;no Unitybuild.')
