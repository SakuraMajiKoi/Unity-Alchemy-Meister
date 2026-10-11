"""Read-only documentation audit; never decodes game content or executes a game."""
import csv
import hashlib
import json
import re
from collections import Counter
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def main():
    ledger = json.loads((ROOT / 'Doc/DarkshadeReconciliation.json').read_text(encoding='utf-8'))
    actual = sorted(p.name for p in (ROOT / 'Doc/Darkshade').iterdir() if p.is_file())
    assert actual == sorted(ledger['inputs']), 'Incoming file inventory changed'
    for name, pin in ledger['inputs'].items():
        assert digest(ROOT / 'Doc/Darkshade' / name) == pin['sha256'], name
    for name, pin in ledger['local_document_pins'].items():
        assert digest(ROOT / name) == pin, 'Compared local document changed: ' + name
    records = ledger['records']
    assert len({r['id'] for r in records}) == len(records)
    counts = {k: Counter(r['category'] for r in records)[k] for k in ('New', 'Conflicting', 'Existing', 'Less Detailed')}
    assert counts == ledger['counts'], 'Classification totals changed'
    summary = (ROOT / 'Doc/DarkshadeReconciliation.md').read_text(encoding='utf-8')
    intake = (ROOT / 'Doc/Game Systems/DarkshadeUninvestigated.md').read_text(encoding='utf-8')
    for document in ('Doc/DarkshadeReconciliation.md', 'Doc/Game Systems/DarkshadeUninvestigated.md'):
        path = ROOT / document
        for target in re.findall(r'\[[^\]]*\]\(([^)]+)\)', path.read_text(encoding='utf-8')):
            target = target.strip('<>').split('#', 1)[0]
            if (path.parent / target).resolve() == ROOT / 'Doc/DarkshadeReconciliation.audit.json':
                continue  # This command's retained output may be created after it exits.
            assert target and (path.parent / target).is_file(), document + ': ' + target
    for r in records:
        assert r['category'] in ('New', 'Conflicting', 'Existing', 'Less Detailed')
        assert r['id'] in summary, r['id']
        for ref in r['local_refs']:
            assert (ROOT / ref).is_file(), ref
        incoming = ROOT / 'Doc/Darkshade' / r['incoming_file']
        lines = incoming.read_text(encoding='utf-8').splitlines()
        start, end = r['incoming_lines']
        assert 1 <= start <= end <= len(lines), r['id']
        if r['category'] == 'New':
            assert '## ' + r['id'] + ' ' in intake, r['id']
            assert r['status'] == 'not investigated yet'
    connections = json.loads((ROOT / 'Doc/Darkshade/kamidori-dynamic-script-connections.json').read_text(encoding='utf-8'))
    scene_path = ROOT / 'Doc/Darkshade/kamidori-scene-structures.json'
    scenes = json.loads(scene_path.read_text(encoding='utf-8'))
    assert digest(scene_path) == connections['scene_baseline']['sha256']
    with (ROOT / 'Tools/Artifacts/OpcodeCensus/Corpus/effective-sys4-scripts.csv').open(encoding='utf-8-sig', newline='') as f:
        own = {r['Script'].upper(): r['Sha256'].lower() for r in csv.DictReader(f)}
    incoming = {r['source'].split('/')[-1].upper(): r['sha256'].lower() for r in connections['source_profile']}
    assert len(incoming) == len(connections['source_profile']) == 732
    assert incoming == own, 'Effective source profiles differ'
    c = connections['full_dynamic_call_classification']
    assert c['raw03_call_count'] == c['literal_raw03_call_count'] + c['dynamic_raw03_call_count'] == 7678
    assert c['dynamic_raw03_call_count'] == 3945
    assert c['registered_3880_candidate_count'] + c['dynamic_calls_outside_registered_3880_candidate'] == 3945
    assert len(scenes['census']) == scenes['counts']['candidate_sources'] == 317
    assert len(scenes['registered_entry_bodies']) == scenes['counts']['registered_sources'] == 262
    assert sum(len(s['entries']) for s in scenes['registered_entry_bodies']) == scenes['counts']['entry_roots'] == 1794
    comparisons = connections['all_physical_call_shape_comparison']['comparisons']
    assert comparisons['immediate_only']['new_nonselected_shape_count'] == 0
    assert comparisons['prior_history_excluding_immediate']['new_nonselected_shape_count'] == 1
    print(json.dumps({'result': 'PASS', 'input_files': len(actual), 'records': len(records), 'counts': counts,
                      'matched_local_document_pins': len(ledger['local_document_pins']),
                      'matched_selected_script_hashes': 732, 'scene_baseline_hash': 'matched',
                      'scope': 'document integrity, classification coverage, metadata consistency and source identities; no semantic/native/runtime acceptance'}, indent=2))


if __name__ == '__main__':
    main()
