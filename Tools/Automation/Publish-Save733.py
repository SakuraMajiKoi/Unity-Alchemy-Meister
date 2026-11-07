"""Publish immutable733 evidence and retained ledger scopes; never enables loading."""
import hashlib
import json
from pathlib import Path
import shutil
import uuid

ROOT=Path(__file__).resolve().parents[2]
OUT=ROOT/'Tools/Artifacts/Save733'


def sha(p): return hashlib.sha256(p.read_bytes()).hexdigest()


def save(p,d):
    with p.open('x',encoding='utf-8') as stream:
        json.dump(d,stream,indent=2);stream.write('\n')


def main():
    run=json.loads((OUT/'HeadlessB/execution.json').read_text())
    assert run['status']=='PASS_SCOPED'
    assert sha(OUT/'HeadlessB/Build/CombatBoundaryProbe.dll')==run['assemblySha256']
    result=json.loads((OUT/'HeadlessB/preparation/load-preparation733.json').read_text())
    assert (result['slots'],result['preparedSlots'],result['protectedRefusals'],result['checks'])==(331,329,2,3962)
    identity=json.loads((OUT/'mcp-host-identity.json').read_text())
    assert not identity.get('isError',False)
    body=identity.get('structuredContent') or json.loads(next(x['text'] for x in identity['content'] if x['type']=='text'))
    assert body['catalog_sha256']=='1d3687d9da1ac897a0528d419c7bbee10865d6bf084ffaf386e226f2dbff49cc'
    assert body['functions']==20 and body['instructions']==2739
    ledger=ROOT/'Doc/SaveLoadChecklist.json';d=json.loads(ledger.read_text())
    assert d['session']=='20261026-733' and d['document_version']==18
    d['document_version']=19
    d['session_status']='Host MCP verified.733B read-only preparation/guard checks pass;329safe candidates/2protected refusals. G10new;initialized Title caller/full callback/adoption/gameplay unverified.'
    for row in d['requirements']:
        if row['id'] in ('L02','V09'):
            row['evidence'].append('Doc/NativeLoadPreparation733.md')
            row['stages']['component']+=';733B read-only DAT/INI/effective-script/frame/callback preparation:329safe candidates and2protected refusals across331slots;shared/history/thumbnail completeness not established'
    d['requirements'].append(dict(id='G10',group='gameplay state',state='unfinished',
        requirement='Reconstruct and independently verify protected scene-origin/producer guards for every retained registered-scene frame before source resolution, descendant execution, text/CG/voice publication or session adoption. Current safe route refuses such saves.',
        target_level='integration',stages=dict(implementation='733 preflight refuses registered saved frames before resolving callback/source bytes; guarded restored-origin capability unimplemented',
        component='733B verifies2original protected-route refusals within331slot corpus;guarded resumed playback not verified',integration='not verified',gameplay='not accepted'),
        evidence=['Doc/NativeLoadPreparation733.md'],introduced_session='20261026-733',revealed_by=['L02','G06','R04'],blocking_dependencies=[]))
    ledger.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
    meta=ROOT/'Ported Game/Assets/Scripts/Sys4NativeLoadPreparation733.cs.meta'
    if not meta.exists():
        with meta.open('x',encoding='utf-8') as stream:
            stream.write('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
    print('Prepared v19 publication; generate/validate checklist, then finalize immutable manifest.')


if __name__=='__main__':main()
