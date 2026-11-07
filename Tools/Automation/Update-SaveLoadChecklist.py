"""Render/version the explicit save/load requirement ledger; never runs game tools."""
import argparse
import hashlib
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
DATA = ROOT / 'Doc/SaveLoadChecklist.json'
REPORT = ROOT / 'Doc/SaveLoadChecklist.md'
HISTORY = ROOT / 'Doc/SaveLoadChecklist.history.jsonl'


def canonical(value):
    return json.dumps(value, sort_keys=True, separators=(',', ':'), ensure_ascii=True)


def digest(value):
    return hashlib.sha256(canonical(value).encode()).hexdigest()


def validate(data, history):
    rows = data['requirements']
    ids = {row['id'] for row in rows}
    if len(ids) != len(rows):
        raise ValueError('Duplicate requirement ID')
    for row in rows:
        if row['state'] not in ('done', 'unfinished', 'blocked'):
            raise ValueError('Unknown state: ' + row['id'])
        if row.get('selected_route_priority','P1') not in ('P0','P1','P2','P3'):
            raise ValueError('Unknown selected-route priority: '+row['id'])
        if row['target_level'] not in ('component', 'integration', 'gameplay', 'control'):
            raise ValueError('Unknown target level')
        if set(row['stages']) != {'implementation', 'component', 'integration', 'gameplay'}:
            raise ValueError('Four separate verification stages required')
        if row['state'] == 'done' and not row['evidence']:
            raise ValueError('DONE requires scoped evidence')
        if row['state'] == 'blocked' and not row['blocking_dependencies']:
            raise ValueError('BLOCKED requires a dependency')
        if not set(row['revealed_by'] + row['blocking_dependencies']) <= ids:
            raise ValueError('Unknown dependency ID')
        for name in row['evidence']:
            path = (ROOT / name).resolve()
            if not path.is_relative_to(ROOT) or not path.is_file():
                raise ValueError('Invalid evidence: ' + name)
    previous = None
    for record in history:
        if record['previous'] != previous or digest(record['snapshot']) != record['sha256']:
            raise ValueError('Checklist history identity/chain mismatch')
        previous = record['sha256']
    if history:
        prior = history[-1]['snapshot']
        old = {row['id']: row for row in prior['requirements']}
        if not set(old) <= ids:
            raise ValueError('Never remove/merge requirements; retain their IDs')
        if digest(data) != digest(prior) and data['document_version'] <= prior['document_version']:
            raise ValueError('Changed ledger requires a new document version')
        for row in rows:
            if row['id'] in old and row['introduced_session'] != old[row['id']]['introduced_session']:
                raise ValueError('Discovery provenance is immutable')
            if row['id'] in old and not set(old[row['id']]['revealed_by']) <= set(row['revealed_by']):
                raise ValueError('Never discard the revealing parent of a discovery')


def counts(data, history):
    rows = data['requirements']
    first = next((i for i, record in enumerate(history) if record['snapshot']['session'] == data['session']), len(history))
    # A session's first publication may already include a verified closure.
    # Its baseline is the last retained snapshot before that session, rather
    # than the first post-change snapshot. The initial import remains baseline.
    prior_session = history[first-1]['snapshot'] if first else history[0]['snapshot'] if history else data
    # A dependency can be discovered before this session's first publication.
    # It is new work, not part of the inherited start-outstanding count.
    baseline = [row for row in prior_session['requirements'] if row['introduced_session'] != data['session']]
    old_done = {row['id'] for row in baseline if row['state'] == 'done'}
    return dict(total=len(rows), done=sum(x['state'] == 'done' for x in rows),
                outstanding=sum(x['state'] != 'done' for x in rows),
                blocked=sum(x['state'] == 'blocked' for x in rows),
                new=sum(x['introduced_session'] == data['session'] for x in rows),
                newly_done=sum(x['state'] == 'done' and x['id'] not in old_done for x in rows),
                session_start_outstanding=sum(x['state'] != 'done' for x in baseline))


def render(data, history):
    metric = counts(data, history)
    out = ['# Persistent save/load requirements checklist', '',
           f"Document version {data['document_version']}; session `{data['session']}`; status: {data.get('session_status', 'in progress')}. Snapshot `{digest(data)}`.", '',
           '**The full restoration dependency graph has not been audited. This is the complete retained known checklist, not an exhaustive dependency claim.**', '',
           'Stable IDs are retained across versions. Do not remove, merge or close another row because one component passed. Newly exposed dependencies name the revealing parent. `[NEW]` identifies discoveries in this session; their discovery session and parent remain in later versions. Unmarked rows are previously known, still unfinished. `[DONE]` is scoped to the stated target level, not all later stages. `[BLOCKED]` names the current prerequisite, not a ban on independent component work.', '',
           'I = implementation; C = component verification; G = integration verification; A = actual resumed-gameplay acceptance. These stages are independent. No current component pass establishes A.', '',
           '## Session metrics', '',
           '| Session | Start outstanding | End/current outstanding | New discovered | Newly completed | Blocked | Total rows | Scoped DONE |',
           '|---|---:|---:|---:|---:|---:|---:|---:|']
    seen = {}
    for record in history:
        seen[record['snapshot']['session']] = record
    for session, record in seen.items():
        if session != data['session']:
            c = record['metrics']
            out.append(f"| {session} | {c['session_start_outstanding']} | {c['outstanding']} | {c['new']} | {c['newly_done']} | {c['blocked']} | {c['total']} | {c['done']} |")
    out.append(f"| {data['session']} | {metric['session_start_outstanding']} | {metric['outstanding']} | {metric['new']} | {metric['newly_done']} | {metric['blocked']} | {metric['total']} | {metric['done']} |")
    out += ['', 'Counts are unweighted requirement rows, not tests, effort or a completion percentage. Outstanding includes blocked and new unfinished rows. The initial101-row import through724 is baseline inventory, not101 new discoveries. Requirements can grow as the graph is audited.', '']
    if 'critical_path' in data:
        cp=data['critical_path']
        out += ['## Functional critical path', '',
                'Priority is route-scoped and independent of retained completion/verification stages. Deferred requirements remain open.', '',
                'Selected route: '+cp['selected_route']+'.', '',
                'Outstanding P0: '+str(cp['outstanding_p0'])+'. First concrete boundary: '+cp['first_concrete_failure']+'.', '']
        for name,status in cp['milestones'].items():out.append('- '+name+': '+status)
        out.append('')
    for group in dict.fromkeys(row['group'] for row in data['requirements']):
        out += ['## ' + group.title(), '']
        for row in data['requirements']:
            if row['group'] != group:
                continue
            markers = []
            if row['introduced_session'] == data['session']:
                markers.append('[NEW]')
            if row['state'] == 'done':
                markers.append('[DONE]')
            elif row['state'] == 'blocked':
                markers.append('[BLOCKED]')
            line = '- ' + (' '.join(markers) + ' ' if markers else '') + f"**{row['id']}** {row['requirement']}"
            line += ' Target: ' + row['target_level'] + '.'
            if 'selected_route_priority' in row:
                line += ' Selected-route priority: ' + row['selected_route_priority'] + '.'
            if row['blocking_dependencies']:
                line += ' Blocking dependencies: ' + ', '.join(row['blocking_dependencies']) + '.'
            if row['revealed_by']:
                line += ' Revealed by: ' + ', '.join(row['revealed_by']) + '.'
            line += ' Discovery: ' + row['introduced_session'] + '.'
            out.append(line)
            out.append('  I: ' + row['stages']['implementation'] + '; C: ' + row['stages']['component'] + '; G: ' + row['stages']['integration'] + '; A: ' + row['stages']['gameplay'] + '.')
            out.append('  Evidence: ' + ', '.join('[' + Path(p).name + '](' + p.removeprefix('Doc/') + ')' for p in row['evidence']) + '.')
        out.append('')
    out += ['## Maintenance', '',
            'Edit SaveLoadChecklist.json, increment document_version and run `C:\\Python314\\python.exe -I -S -B -X utf8 Tools/Automation/Update-SaveLoadChecklist.py`, then `--check`. The append-only history retains complete snapshots, chain hashes and session counts. Never edit old snapshots. New session IDs must differ, with session_status updated explicitly. Evidence remains scoped to its referenced immutable milestone; do not upgrade component proof to Unity/gameplay acceptance.', '']
    return '\n'.join(out).encode('utf-8')


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--check', action='store_true')
    args = parser.parse_args()
    data = json.loads(DATA.read_text(encoding='utf-8'))
    history = [json.loads(line) for line in HISTORY.read_text(encoding='utf-8').splitlines()] if HISTORY.exists() else []
    validate(data, history)
    output = render(data, history)
    same = bool(history and history[-1]['sha256'] == digest(data))
    if args.check:
        if not same or not REPORT.exists() or REPORT.read_bytes() != output:
            raise ValueError('Checklist/history out of date')
    else:
        if not same:
            record = dict(previous=history[-1]['sha256'] if history else None,
                          sha256=digest(data), metrics=counts(data, history), snapshot=data)
            with HISTORY.open('a', encoding='utf-8', newline='\n') as stream:
                stream.write(canonical(record) + '\n')
        REPORT.write_bytes(output)
    print(json.dumps(dict(status='CHECKED' if args.check else 'VERSIONED', version=data['document_version'], **counts(data, history))))


if __name__ == '__main__':
    main()
