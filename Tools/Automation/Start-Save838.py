"""Preserve837failed Map navigation and its concrete restored-font dependency."""
from pathlib import Path
import json,hashlib
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save838';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
run=ROOT/'Tools/Artifacts/Frontend576/CodexLoad837MapPlayerA'
e=json.loads((run/'execution.json').read_text());assert e['status']=='FAIL_EXCEPTION' and e['ownedProcessRetired'] and not e['changedPins']
with (OUT/'font-dependency-A.json').open('x') as f:json.dump(dict(status='CONFIRMED_RESTORED_FONT_SERVICE_DEPENDENCY',
    revealedBy=['X06','L03','R02'],failure=dict(path=(run/'execution.json').relative_to(ROOT).as_posix(),sha256=sha(run/'execution.json')),
    cause='Map02initial frame/rawmode/day/receipt/transaction/windowbind pass;first ordinary region-hover input reaches a font rebuild not in its prepared transition graph. Cold restoration omitted the existing Sys4CanonicalFontSelection service that normal canonical development owns.',
    correction='Attach existing append-only font selection service to same restored Font/Direct/ADV owners. Extend the required authored transition region from the actually reached font node during preparation, without changing VM logical font/current node. Verify no graph extension is needed during ordinary Map navigation. Retest fresh headless and Unity binary;do not rerun unchanged837.'),f,indent=2);f.write('\n')
for rel in ('Ported Game/Assets/Scripts/Sys4CanonicalSession.NativeRestoreText820.cs','Ported Game/Assets/Scripts/Sys4CanonicalRestoreClient832.cs','Tools/Probes/CombatBoundaryProbe/RestoreMap837Tests.cs'):
    p=ROOT/rel;d=OUT/'BeforeA'/rel;d.parent.mkdir(parents=True,exist_ok=True);d.write_bytes(p.read_bytes())
d=json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text());assert d['document_version']==113;d['document_version']=114
d['requirements'].append(dict(id='X12',group='graphics',state='unfinished',target_level='integration',
    requirement='Restore the canonical font-transition preparation/selection service on the same restored Font/Direct/ADV graph, including required post-load Map Mode hover/selector/navigation rebuilds. Prepare ordinary authored transition closure before active presentation;preserve current font node/logical state/knownness and refuse unsupported families. A first frame alone does not establish subsequent font readiness.',
    stages=dict(implementation='837cold restore omitted normal canonical font selection service;838reuse/preparation join underwork.',component='837Map construction/rawreceipt and Town regression pass, but no postloadMapfont-action proof. New focused action/unchanged-font-state/no-late-extension tests required.',integration='837exactUnityinitialMap/receipt/adoption/windowbind pass;firstordinary input fails Native selected font rebuild remains unprepared. No Map navigation acceptance yet.',gameplay='Not accepted;fresh corrected exactbinary and subsequent manual entry required.'),
    evidence=['Tools/Artifacts/Save838/font-dependency-A.json'],introduced_session=d['session'],revealed_by=['X06','L03','R02'],blocking_dependencies=[],selected_route_priority='P0',priority_scope='Concrete837Map ordinary-input failure; existing service can be reused without newnative collection. Full native font/persistence acceptance remains in X06.'))
d['critical_path']['outstanding_p0']=6;d['critical_path']['first_concrete_failure']='Map02loads coherently, first ordinary input needs the omitted canonical font transition service/closure. X12 selected-route P0;838existing service reuse and cold pre-extension before fresh verification.'
d['session_status']='ACTIVE837/838:Map02firstframe/verifiedreplacement pass;ordinaryinput failsfontrebuild. NEW X12revealedbyX06/L03/R02;137known47scopedDONE90outstanding14blocked/6P0;89start+1new-0closed=90. Existingproofs retained;no Map gameplay acceptance yet;graphincomplete.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n')
print('Retained837Map font gate; NEW X12/114checklist/90outstanding. Reuse canonicalfont service in838; no newnative investigation.')
