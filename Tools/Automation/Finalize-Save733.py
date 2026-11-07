"""Pin completed733 stage evidence; append scoped progress without changing acceptance."""
import hashlib
import json
from pathlib import Path
import shutil

ROOT=Path(__file__).resolve().parents[2]
OUT=ROOT/'Tools/Artifacts/Save733'


def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()


def main():
    run=json.loads((OUT/'HeadlessB/execution.json').read_text());assert run['status']=='PASS_SCOPED'
    pins=json.loads((OUT/'HeadlessB/intent.json').read_text())['sources']
    assert all(sha(ROOT/p['path'])==p['sha256'] for p in pins)
    copies=OUT/'ChecklistB';copies.mkdir()
    for name in ('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl'):
        shutil.copyfile(ROOT/'Doc'/name,copies/name)
    ledger=json.loads((copies/'SaveLoadChecklist.json').read_text())
    assert ledger['document_version']==19 and len(ledger['requirements'])==109
    refs=[OUT/'mcp-host-identity.json',OUT/'mcp-host-reference.json',OUT/'HeadlessA/execution.json',
        OUT/'HeadlessA/preparation.stderr.log',OUT/'HeadlessB/execution.json',OUT/'HeadlessB/intent.json',
        OUT/'HeadlessB/preparation/load-preparation733.json',OUT/'HeadlessB/guard/guard567.json']
    # Resolve the existing guard result by discovery rather than a filename assumption.
    refs.pop()
    refs.extend(sorted((OUT/'HeadlessB/guard').glob('*.json')))
    refs.extend(sorted(copies.iterdir()))
    refs.extend(sorted(OUT.glob('*-finding.json')))
    refs.extend([ROOT/'Doc/NativeLoadPreparation733.md',ROOT/'Ported Game/Assets/Scripts/Sys4NativeLoadPreparation733.cs',
        ROOT/'Ported Game/Assets/Scripts/Sys4NativeLoadPreparation733.cs.meta',ROOT/'Tools/Probes/CombatBoundaryProbe/NativeLoadPreparation733Tests.cs'])
    summary='Actual host MCP identity/knownxref verified.733B read-only DAT/INI/effective-source/frame/callback preparation:3962checks/331slots/664frames,329prepared and2protected refusals;13guard checksPASS,0errors/135warnings,stablepins. No initializedTitlecaller,valid physicalprefix/fullcallback/AE/adoption/gameplay/readiness acceptance. Currentplayer709C unchanged.'
    limits='Checklistv19 retains109known rows:31scopedDONE/78outstanding/15blocked;77+1new-0closed=78. NEW G10underL02/G06/R04:protected saved-frame origin/producer guards;current source refusal retained. Fullgraphcompletenessunestablished. ExistingB7@228/normalframes/adoption/shippingwriter guards retained;no active frames. Six workflow/oracle failures recorded. Next:canonical isolated initializedTitle-load service/control integration A16/A17/A18 tosafeTown/Workshop poll.'
    manifest=OUT/'component-result-B.json'
    with manifest.open('x',encoding='utf-8') as stream:
        json.dump(dict(status='PASS_SCOPED_PREPARATION_HOST_MCP',scope=summary,limitations=limits,
            assemblySha256=run['assemblySha256'],metrics=dict(known=109,scopedDone=31,outstandingStart=77,outstandingEnd=78,new=1,closed=0,blocked=15),
            verification=dict(implementation='read-only preparation and guarded prefix entry',component='preparation/negative service preflight verified;valid physical prefix unverified',
                integration='initialized Title caller and complete callback unverified',gameplay='not accepted'),
            evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in refs]),stream,indent=2);stream.write('\n')
    path=manifest.relative_to(ROOT).as_posix();identity=sha(manifest)
    metadata=ROOT/'Doc/ProjectProgress.metadata.json';d=json.loads(metadata.read_text(encoding='utf-8-sig'))
    d['boundaries'].append(dict(id='NativeLoadPreparation733 and host MCP verification',manifest=path,sha256=identity,scope=summary,
        stages=dict(native='Retained numeric evidence MCP only;no new native process or semantic parity',oracle='Known host identity/xref and source guard expected-refusal separation;no independent native resumed-gameplay oracle',
            managed=summary,unity='Not run;current709C player unchanged',production='Internal development preparation only;no frontend/adoption activation',acceptance=limits),blockers=limits))
    d['test_evidence'].append(dict(path=path,sha256=identity,category='Save733 read-only load preparation and host MCP identity',scope=summary+' '+limits))
    metadata.write_text(json.dumps(d,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    print(json.dumps(dict(status='PUBLISHED_SCOPED',manifest=path,sha256=identity)))


if __name__=='__main__':main()
