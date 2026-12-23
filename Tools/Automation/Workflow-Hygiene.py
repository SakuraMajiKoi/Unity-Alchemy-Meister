"""Small advisory toolkit. Never launches tests or updates project acceptance.

Commands: select --input CHANGE.json; import-failures; record-failure --input EVENT.json;
metrics --input SESSION.json; summary. All evidence/output paths stay in the workspace.
"""
import argparse
import hashlib
import json
import math
from pathlib import Path
import re
import time


def packed(obj):
    return json.dumps(obj, sort_keys=True, separators=(',', ':'), ensure_ascii=True)


def key(obj):
    return hashlib.sha256(packed(obj).encode()).hexdigest()[:24]


def location(root, name):
    path = (root / name).resolve()
    if not path.is_relative_to(root.resolve()):
        raise ValueError('Path escapes workspace: ' + name)
    return path


def load(root, name, default=None):
    p = location(root, name)
    return json.loads(p.read_text(encoding='utf-8-sig')) if p.exists() else default


def save(root, name, obj):
    p = location(root, name)
    data = (json.dumps(obj, indent=2, sort_keys=True) + '\n').encode()
    if not p.exists() or p.read_bytes() != data:
        p.parent.mkdir(parents=True, exist_ok=True)
        temporary = p.with_suffix(p.suffix + '.tmp')
        temporary.write_bytes(data)
        temporary.replace(p)


def sha(root, name):
    p = location(root, name)
    if not p.is_file():
        return None
    h = hashlib.sha256()
    with p.open('rb') as stream:
        for block in iter(lambda: stream.read(131072), b''):
            h.update(block)
    return h.hexdigest()


def pinned(root, ref):
    return sha(root, ref['path']) == ref['sha256'].lower()


def select(root, change, catalog):
    """Fail closed on unknown files, graph nodes, missing pins or omitted declarations."""
    contracts = catalog['contracts']
    touched, reasons = set(), []
    files = change.get('changed_files', [])
    if not files:
        reasons.append('Changed-file scope unavailable')
    for path in files:
        location(root, path)
        owners = [name for name, c in contracts.items() if path in c['files']]
        if not owners:
            reasons.append('Unaudited dependency scope: ' + path)
        touched.update(owners)
    affected = set(touched)
    # Add downstream consumers until closure, never silently ignore an unknown edge.
    changed = True
    while changed:
        changed = False
        for name, contract in contracts.items():
            if affected.intersection(contract['depends_on']) and name not in affected:
                affected.add(name)
                changed = True
    for name in affected:
        contract = contracts[name]
        if not contract.get('reviewed') or not pinned(root, contract['evidence']):
            reasons.append('Missing/changed dependency review: ' + name)
        if any(d not in contracts for d in contract['depends_on']):
            reasons.append('Unknown dependency: ' + name)
        if contract.get('shared_owner'):
            reasons.append('Shared-owner change: ' + name)
    if change.get('dependencies_known') is not True:
        reasons.append('Dependencies uncertain or undeclared')
    if change.get('crosses_boundary') and len(affected) < 2:
        reasons.append('Crossing endpoints/downstream checks not mapped')
    for flag in ('integration_milestone', 'corrected_build', 'final_acceptance', 'shared_owner_change'):
        if change.get(flag):
            reasons.append(flag)
    tier = 3 if reasons else 2 if len(affected) > 1 or change.get('crosses_boundary') else 1
    tests = set()
    for name in affected:
        tests.update(contracts[name]['focused'])
        if tier >= 2:
            tests.update(contracts[name]['integration'])
    if tier == 3:
        tests.update(catalog['full_regression'])
    checks = []
    for ident in sorted(tests):
        test = catalog['checks'][ident]
        checks.append(dict(id=ident, **test))
    return dict(tier=tier, touched=sorted(touched), downstream=sorted(affected - touched),
                reasons=reasons or ['Reviewed dependency scope; escalate on any new uncertainty'], checks=checks,
                outstanding=catalog['acceptance_requirements'] if tier == 3 else ['Coverage limited to selected contracts; final applicable regression/acceptance still required'],
                executes_tests=False, grants_acceptance=False)


REGISTRY = 'Doc/WorkflowFailures.json'

# A line that opens with an exception or assertion type (Python, .NET, Unity rethrow, probe "FAIL:" prefix).
EXCEPTION_LINE = re.compile(r'^\W*(?:(?:FAIL|Unhandled exception|Rethrow as)\b[:.]?\s*)*(?:[A-Za-z_]\w*\.)*'
                            r'[A-Za-z_]\w*(?:Exception|Error|Exit|Interrupt|TimeoutExpired)(?:`\d+)?\s*(?::|$)')
COMPILER_LINE = re.compile(r'\berror\s+[A-Z]{2,}\d+\s*:')
# Stack frames, source carets, separators and build timers describe a failure's surroundings, not the failure.
NOISE_LINE = re.compile(r'^\s*(?:at\s.*|File ".*|[-=~^\s]*|--- .* ---|Traceback \(most recent call last\):|'
                        r'(?:Time Elapsed|Verstrichene Zeit)\b.*|\d+ (?:Warning|Error)\(s\)|\(Filename: .*)$')


def json_reason(raw):
    """Reason, else status, of the last status-bearing JSON object that starts a line; None without one."""
    found, at, decoder = [], 0, json.JSONDecoder()
    for start in re.finditer(r'(?m)^\s*\{', raw):
        if start.start() < at:
            continue  # nested in an object that was already read
        try:
            value, at = decoder.raw_decode(raw, start.end() - 1)
        except ValueError:
            continue
        found.append(value)
    status = next((x['status'] for x in reversed(found) if isinstance(x.get('status'), str) and x['status'].strip()), None)
    # A reason belongs to the failure only if it came with that status, or if no object has a status.
    return next((x['reason'] for x in reversed(found) if x.get('status') == status and isinstance(x.get('reason'), str) and x['reason'].strip()), status)


def failure_signature(raw):
    """Last meaningful exception, assertion or compiler-error line of a complete diagnostic; never blank.

    Trailing blank lines, stack frames and build timers are skipped. The line itself is kept verbatim so contract,
    operand and workload distinctions survive; the full diagnostic still belongs in raw_signature.
    """
    lines = raw.splitlines()
    hits = [n for n, line in enumerate(lines)
            if (EXCEPTION_LINE.search(line) or COMPILER_LINE.search(line)) and not NOISE_LINE.match(line)]
    if hits:
        n = hits[-1]
        line = lines[n].strip()
        if re.fullmatch(r'[\w.]+:?', line):
            # "AssertionError" alone names no contract; the traceback prints the failing source line just above it.
            code = [x.strip() for x in lines[max(0, n - 3):n] if not NOISE_LINE.match(x)]
            if code:
                line = line.rstrip(':') + ': ' + code[-1]
        return line
    rest = [line.strip() for line in lines if not NOISE_LINE.match(line)]
    if not rest:
        raise ValueError('Failure diagnostic has no meaningful line; retain and name the actual error')
    if re.search(r'\w', rest[-1]):
        return rest[-1]
    # Only a bracket: the end of a multi-line JSON diagnostic.
    return json_reason(raw) or next((line for line in reversed(rest) if re.search(r'\w', line)), rest[-1])


def record_failure(root, event, registry):
    ref = event['evidence']
    if not ref.get('sha256') or not ref.get('path'):
        raise ValueError('Failure evidence requires path and hash')
    actual = sha(root, ref['path'])
    occurrence_id = key([ref['path'], ref['sha256'].lower()])
    # Unknown build is NOT a wildcard. Separate unidentifiable runs by occurrence.
    build_key = event.get('build') or 'unknown:' + occurrence_id
    signature = event['normalized_signature']
    if not isinstance(signature, str) or not signature.strip():
        raise ValueError('Blank failure signature refused; use failure_signature(raw) for ' + ref['path'])
    ident = key([event['test'], build_key, event['subsystem'], signature])
    family = key([event['test'], event['subsystem'], signature])
    owner = registry.setdefault('occurrence_owners', {})
    if occurrence_id in owner and owner[occurrence_id] != ident:
        raise ValueError('Conflicting identity for existing occurrence: ' + ref['path'])
    owner[occurrence_id] = ident
    entries = registry['entries']
    row = entries.setdefault(ident, dict(test=event['test'], build=event.get('build'),
        subsystem=event['subsystem'], normalized_signature=signature, candidate_family=family,
        classification=event['classification'], cause=None, resolution='unresolved', occurrences={}))
    occurrence = dict(evidence=dict(path=ref['path'], sha256=ref['sha256'].lower()),
                      raw_signature=event['raw_signature'], measurements=event.get('measurements', {}),
                      recorded_build=event.get('build'), supporting_manifests=sorted(set(event.get('manifests', []))))
    old = row['occurrences'].get(occurrence_id)
    if old:
        # Repeated references to the same occurrence add provenance, not reproductions.
        comparison = dict(occurrence)
        comparison['supporting_manifests'] = old['supporting_manifests']
        if comparison != old:
            raise ValueError('Conflicting metadata for immutable occurrence: ' + ref['path'])
        old['supporting_manifests'] = sorted(set(old['supporting_manifests'] + occurrence['supporting_manifests']))
    else:
        row['occurrences'][occurrence_id] = occurrence
    # Current missing/changed files are limitations; original expected evidence is retained.
    registry['evidence_health'][occurrence_id] = 'pinned' if actual == ref['sha256'].lower() else 'missing/changed'
    return ident


def import_failures(root, metadata, registry):
    manifests = sorted({b['manifest'] for b in metadata['boundaries']})
    unique = {}
    for manifest in manifests:
        doc = load(root, manifest)
        if doc is None:
            continue
        for ref in doc.get('retainedFailures', []):
            ident = (ref['path'], ref['sha256'].lower())
            unique.setdefault(ident, dict(ref=ref, manifests=[]))['manifests'].append(manifest)
    # Hash and inspect each unique retained artifact once, not once per later manifest.
    for item in unique.values():
        ref = item['ref']
        path = ref['path']
        p = location(root, path)
        diagnostic = load(root, path, {}) if p.is_file() and p.suffix == '.json' and p.stat().st_size < 1048576 else {}
        fields = {k: diagnostic[k] for k in ('status', 'frameMaxMs', 'maxMs', 'frameP95Ms', 'samples', 'rows', 'rendered') if k in diagnostic}
        timing = diagnostic.get('status') == 'FAIL' and any(k in fields for k in ('frameMaxMs', 'maxMs'))
        classification = 'performance-budget observation' if timing else 'unclassified retained evidence'
        signature = packed({k: v for k, v in fields.items() if k not in ('frameMaxMs', 'maxMs', 'frameP95Ms')}) if timing else 'opaque:' + ref['sha256'].lower()
        build = diagnostic.get('buildSha256') or diagnostic.get('assemblySha256')
        event = dict(test=p.name, build=build, subsystem='native-text' if 'direct-text' in p.name else 'native-movie' if 'movie-callback' in p.name else 'unclassified',
                     classification=classification, normalized_signature=signature,
                     raw_signature=packed(fields) if fields else 'opaque:' + ref['sha256'].lower(),
                     evidence=ref, measurements=fields, manifests=item['manifests'])
        record_failure(root, event, registry)
    return registry


def record_metrics(root, session):
    if not session.get('session_id'):
        raise ValueError('session_id required')
    if not re.fullmatch(r'[A-Za-z0-9][A-Za-z0-9_.-]*', session['session_id']):
        raise ValueError('session_id must be a simple filename')
    for field in ('usage_allowance_consumed', 'working_seconds', 'coordination_seconds'):
        value = session.get(field)
        if value is not None and (not isinstance(value, (int, float)) or isinstance(value, bool) or not math.isfinite(value) or value < 0):
            raise ValueError('Invalid measured value: ' + field)
        if value is not None and not session.get('provenance', {}).get(field):
            raise ValueError('Measured values require provenance: ' + field)
    if session.get('usage_allowance_consumed') is not None and not session.get('usage_units'):
        raise ValueError('Usage measurement requires units')
    verified = session.get('verified_results', [])
    integrations = session.get('accepted_integrations', [])
    if len({r['id'] for r in verified}) != len(verified):
        raise ValueError('Duplicate verified result IDs')
    for result in verified + integrations:
        if not result.get('category') or not result.get('scope') or not pinned(root, result['evidence']):
            raise ValueError('Result requires scoped pinned evidence')
        document = load(root, result['evidence']['path'])
        if not str(document.get('status', '')).startswith('PASS'):
            raise ValueError('Result evidence does not record a pass')
    for integration in integrations:
        if not integration.get('production_path') or not integration.get('reviewer'):
            raise ValueError('Integration needs production path and explicit reviewer')
        proof = load(root, integration['evidence']['path'])
        if proof.get('productionIntegrationVerified') is not True:
            raise ValueError('Pass alone cannot prove production integration')
    # One small session record, not a per-call instrumentation framework.
    name = 'Tools/Artifacts/WorkflowHygiene/sessions/' + session['session_id'] + '.json'
    location(root, name)
    existing = load(root, name)
    if existing is not None and existing != session:
        raise ValueError('Session record already exists with different data')
    save(root, name, session)
    return dict(verified_results=len(verified), accepted_integrations=len(integrations),
                failures=len(session.get('failure_ids', [])), subagents=len(session.get('subagents', [])),
                usage_allowance_consumed=session.get('usage_allowance_consumed'), working_seconds=session.get('working_seconds'))


def summary(registry):
    rows = registry['entries'].values()
    return dict(entries=len(registry['entries']), occurrences=sum(len(r['occurrences']) for r in rows),
                unresolved=sum(r['resolution'] == 'unresolved' for r in registry['entries'].values()),
                candidate_families=len({r['candidate_family'] for r in registry['entries'].values()}),
                unknown_builds=sum(r['build'] is None for r in registry['entries'].values()),
                evidence_limitations=sum(v != 'pinned' for v in registry['evidence_health'].values()),
                evidence_health_scope='Last import/record pin validation; not fresh runtime verification')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('command', choices=['select', 'import-failures', 'record-failure', 'metrics', 'summary'])
    parser.add_argument('--root', type=Path, default=Path(__file__).resolve().parents[2])
    parser.add_argument('--input')
    args = parser.parse_args()
    root = args.root.resolve()
    started = time.perf_counter()
    registry = load(root, REGISTRY, dict(schema=1, entries={}, evidence_health={}))
    if args.command == 'select':
        result = select(root, load(root, args.input), load(root, 'Doc/WorkflowHygiene.metadata.json'))
    elif args.command == 'import-failures':
        import_failures(root, load(root, 'Doc/ProjectProgress.metadata.json'), registry)
        save(root, REGISTRY, registry)
        result = summary(registry)
    elif args.command == 'record-failure':
        result = dict(failure_id=record_failure(root, load(root, args.input), registry))
        save(root, REGISTRY, registry)
    elif args.command == 'metrics':
        result = record_metrics(root, load(root, args.input))
    else:
        result = summary(registry)
    result['automation_seconds'] = round(time.perf_counter() - started, 6)
    print(json.dumps(result, indent=2, sort_keys=True))
