"""Join retained persistence-domain roots. Numeric graph is not semantic closure.

No native tool/runtime is launched. Existing accepted export pins are reused;
the previous graph is preserved and every newly introduced frontier is retained.
"""
from pathlib import Path
import collections
import hashlib
import json
import re
import runpy

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / 'Tools/Artifacts/Save760'


def read(p):
    return json.loads(p.read_text(encoding='utf-8-sig'))


def sha(p):
    return hashlib.sha256(p.read_bytes()).hexdigest()


def create(p, d):
    with p.open('x', encoding='utf-8') as f:
        json.dump(d, f, indent=2)
        f.write('\n')


def walk(entry, rows):
    by = {a: (op, arg) for a, op, arg in rows}
    following = {a: rows[i+1][0] for i, (a, _, _) in enumerate(rows[:-1])}
    work, seen, outside = [entry], set(), set()
    while work:
        at = work.pop()
        if at in seen:
            continue
        if at not in by:
            outside.add(at)
            continue
        seen.add(at)
        op, arg = by[at]
        if op.startswith(('RET', 'IRET')) or op in ('INT3', 'UD2'):
            continue
        if op.startswith(('J', 'LOOP')):
            m = re.fullmatch('0x([0-9a-f]+)', arg)
            if m:
                target = m[1].zfill(8)
                if target in by:
                    work.append(target)
                elif op != 'JMP':
                    outside.add(target)
            if op == 'JMP':
                continue
        if at in following:
            work.append(following[at])
        else:
            outside.add(at)
    return seen, sorted(outside)


def build(a):
    parse = runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse']
    coverage = runpy.run_path(str(ROOT/'Tools/Automation/NativeFunctionCoverage749.py'))['coverage']
    entries, contains, listings = collections.defaultdict(list), collections.defaultdict(list), {}
    for job in a['sourceJobs']:
        p = ROOT/job['path']
        assert sha(p) == job['sha256']
        d = read(p)
        assert d['status'] == 'PASS' and d['process']['active_processes_after'] == 0
        assert d['protected_input_sha256_after'] == a['nativeImageSha256']
        for f in d['acceptance']['functions']:
            q = p.parent/'exports'/('function-'+f['address']+'.txt')
            if not q.is_file() or sha(q) != f['disassembly_sha256']:
                continue
            text = q.read_text()
            rows = parse(text)
            assert len(rows) == f['instructions']
            key = q.relative_to(ROOT).as_posix()
            pin = dict(address=f['address'], path=key, sha256=sha(q), instructions=len(rows))
            listings[key] = pin, rows, coverage(text)
            entries[f['address']].append(key)
            for at, _, _ in rows:
                contains[at].append(key)
    pe_module = runpy.run_path(str(ROOT/'Tools/Automation/Inspect-NativeLoad741.py'))
    data = pe_module['IMAGE'].read_bytes()
    assert hashlib.sha256(data).hexdigest() == a['nativeImageSha256']
    imports = {e['iat']: e for e in pe_module['Pe'](data).imports()}
    queue, seen = collections.deque(r['address'] for r in a['roots']), set()
    nodes, edges, frontiers, interior = [], [], [], []
    while queue:
        entry = queue.popleft()
        if entry in seen:
            continue
        seen.add(entry)
        available = entries.get(entry) or contains.get(entry)
        if not available:
            nodes.append(dict(address=entry, state='missing-native-export', semanticState='unassessed'))
            frontiers.append(dict(function=entry, kind='missing-native-export'))
            continue
        def score(key):
            _, rows, c = listings[key]
            return not c['fallOff'] and not c['outsideConditionalBranches'], len(rows), key
        key = max(available, key=score)
        pin, rows, _ = listings[key]
        reached, outside = walk(entry, rows)
        by = {at: (op, arg) for at, op, arg in rows}
        kind = 'pinned-native-entry' if entry == pin['address'] else 'listed-interior-target'
        if kind == 'listed-interior-target':
            interior.append(dict(address=entry, container=pin['address'], source=pin))
        nodes.append(dict(address=entry, state=kind, semanticState='requires-contract-review',
                          source=pin, listed=len(rows), reachable=len(reached), outside=outside))
        if outside:
            frontiers.append(dict(function=entry, kind='direct-listing-frontier', targets=outside))
        for at in sorted(reached):
            op, arg = by[at]
            if op.startswith(('J', 'LOOP')) and not re.fullmatch('0x[0-9a-f]+', arg):
                frontiers.append(dict(function=entry, at=at, kind='indirect-branch-table-needs-pinned-targets', operand=arg))
            if op != 'CALL' and not (op == 'JMP' and (not arg.startswith('0x') or arg[2:].zfill(8) not in by)):
                continue
            direct = re.fullmatch('0x([0-9a-f]+)', arg)
            iat = re.fullmatch(r'dword ptr \[0x([0-9a-f]+)\]', arg)
            if direct:
                target = direct[1].zfill(8)
                edges.append(dict(function=entry, at=at, kind='direct-call' if op == 'CALL' else 'tail-call', target=target))
                queue.append(target)
            elif iat and iat[1].zfill(8) in imports:
                target = iat[1].zfill(8)
                edges.append(dict(function=entry, at=at, kind='import-contract-boundary', iat=target, imported=imports[target]))
                frontiers.append(dict(function=entry, at=at, kind='import-contract-not-automatically-closed', iat=target))
            else:
                edges.append(dict(function=entry, at=at, kind='unresolved-indirect', operand=arg))
                frontiers.append(dict(function=entry, at=at, kind='unresolved-indirect', operand=arg))
        if len(seen) > 4096 or len(edges) > 32768:
            raise ValueError('Graph budget exhausted')
    b = dict(a)
    b.update(nodes=nodes, edges=edges, frontiers=frontiers, interiorTargets=interior,
             indexStats=dict(acceptedJobs=len(a['sourceJobs']), indexedExports=len(listings),
                             reachableNodes=len(nodes), pinnedReachableEntries=sum(n['state'] != 'missing-native-export' for n in nodes),
                             edges=len(edges), frontiers=len(frontiers)))
    return b


def main():
    OUT.mkdir(exist_ok=False)
    before = ROOT/'Tools/Artifacts/Save758/restoration-graph-C.json'
    a = read(before)
    # Provenance documents pin the native identities; absent exports remain gaps.
    # A root is an investigation seed, not an accepted implementation/entry ABI.
    groups = [
        ('shared', ['00431880','004312b0','0042dfe0','00428bd0','0042e060'],
         ['M09','M10','W06','U02'], 'Doc/NativeSaveImport710.md'),
        ('read-text', ['0046f880','0046e700','0046f690'],
         ['M12','W06','U02','U03'], 'Doc/NativeSaveImport710.md'),
        ('configuration', ['00475410','0044d160','0044da00','0040b270','00471270','00472330'],
         ['F06','M13','A04','U02','U03'], 'Doc/NativeSaveConfiguration720.md'),
        ('startup', ['0048f110'], ['U01','U03','R02'], 'Doc/SaveFormat.md'),
        ('rng-owner', ['00558368','00558356','0055d9e2'], ['R11','G08','U03'], 'Doc/NativeThreadHeap755.md'),
    ]
    evidence = []
    for domain, addresses, requirements, rel in groups:
        p = ROOT/rel
        evidence.append(dict(path=rel, sha256=sha(p), scope='Root identity/provenance; not full behavior acceptance'))
        for address in addresses:
            if not any(r['address'] == address for r in a['roots']):
                a['roots'].append(dict(address=address, role=domain+' persistence-domain seed', requirements=requirements, provenance=rel))
    checklist_path = ROOT/'Doc/SaveLoadChecklist.json'
    checklist = read(checklist_path)
    a['requirements'] = [dict(id=x['id'], group=x['group'], state=x['state'], target_level=x['target_level'],
                              revealed_by=x['revealed_by'], blocking_dependencies=x['blocking_dependencies']) for x in checklist['requirements']]
    a.update(version=4, session='20261027-760', requirements_document_version=checklist['document_version'],
             requirements_document_sha256=sha(checklist_path), rootEvidence=evidence,
             previousArtifact=dict(path=before.relative_to(ROOT).as_posix(), sha256=sha(before)))
    a['scope'] += (' 760 adds shared/read-text/INI/startup/CRT-RNG seeds from retained provenance; '
                   'requirements refreshed to checklist69. No new native collection, runtime mutation or semantic closure. '
                   'Direct loops/IRET endings handled explicitly. All roots/branches/aliases/virtual/error paths remain to be audited.')
    graph = build(a)
    create(OUT/'restoration-graph-D.json', graph)
    create(OUT/'checklist-before.json', checklist)
    create(OUT/'source-pins-A.json', [dict(path=p.relative_to(ROOT).as_posix(), sha256=sha(p)) for p in
                                     (Path(__file__), ROOT/'Tools/Automation/NativeLoadEffectInventory747.py',
                                      ROOT/'Tools/Automation/NativeFunctionCoverage749.py', ROOT/'Tools/Automation/Inspect-NativeLoad741.py')])
    print(json.dumps(dict(status=graph['status'], roots=len(graph['roots']), stats=graph['indexStats'],
                          missing=sum(n['state']=='missing-native-export' for n in graph['nodes']))))


if __name__ == '__main__':
    main()
