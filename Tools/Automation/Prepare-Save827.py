"""Observe actual owned Present from authored range/force commands as well as the automatic frame gate."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save827';OUT.mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save826.py').read_text().replace('Save826','Save827').replace('BUILT826','BUILT827').replace('frozen826','frozen827')
    with (ROOT/f'Tools/Automation/{name}-Save827.py').open('x',encoding='utf-8') as f:f.write(s)
pins=[]
for rel in ['Doc/Game Systems/Opcodes/ExhaustivePass/Audit1/fresh-export/opcode-21B.txt',
    'Doc/Game Systems/Opcodes/ExhaustivePass/Audit1/fresh-export/opcode-0AE.txt',
    'Doc/Game Systems/ToolingIsolation/Attempts/51743a01242f49a98732f8a40be7b996/exports/function-0040faa0.txt',
    'Doc/Game Systems/ToolingIsolation/Attempts/f429d0a91c5044bd9507c2f5367b6489/exports/function-0040f0c0.txt',
    'Doc/Game Systems/ToolingIsolation/Attempts/7b5d2c964cdd44f1b5f706200395127d/exports/function-00411a40.txt',
    'Tools/Artifacts/Save826/VerifiedA/frame824/restore-frame824.json','Tools/Artifacts/Save826/VerifiedA/townFrame824/restore-frame824.json']:
    p=ROOT/rel;pins.append(dict(path=rel,sha256=hashlib.sha256(p.read_bytes()).hexdigest()))
(OUT/'intent-A.json').write_text(json.dumps(dict(changes='One owned successful Present counter in existing physical device hook; probe accepts actual authored Present at a complete VM wait/pass as well as automatic GatedFrame draw',
    reasoning='826proved9D73C0afterauthored21B0;native21Bunconditionally stores boolean(no load suppression); no evidence authorizes force-enable. Existing canonical222range and forced graphics wait can present independently of the automatic gate. Observe actual device output before further runtime changes.',
    evidence=pins,secondary='Darkshade native-engine analysis correctly distinguishes21Bboolean store; OpenMaid treats tentative21B marker as no-op, rejected against Kamidori native4212D0. Readable root bytes/hash match effective admitted source.',
    retained='824CPU-count deadline,825unbounded diagnostic OOM,826host-journal cap all retained; no completed draw or render-enable repair claimed from them',
    limits='No frame pixels/native visual/ordinary input/Unity/adoption/writer acceptance; counter is observation, not simulated rendering'),indent=2)+'\n')
failure=OUT/'mcp-scope-refusal-A.json'
failure.write_text(json.dumps(dict(status='REFUSED_PINNED_SCOPE',operation='kamidori_research.get_function',address='00411a40',start=0,limit=12,
    raw='Evidence or arguments refused; no operation performed.',scope='Identity verified but20-function curated catalogue does not serve this entry; current pinned workspace full882instruction export reused after existing index lookup; no broader MCP/live/native access attempted'),indent=2)+'\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save827 MCP curated-entry lookup',build='pinned-evidence-only',subsystem='workflow',classification='Expected MCP catalogue-scope refusal',
    normalized_signature='kamidori_research00411a40outsidecuratedentryset',raw_signature='Evidence or arguments refused; no operation performed.',
    evidence=dict(path=failure.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(failure.read_bytes()).hexdigest())),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Prepared827 actual native Present observation; no automatic render flag changed.')
