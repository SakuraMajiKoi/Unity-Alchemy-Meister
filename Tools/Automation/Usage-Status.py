"""Read-only allowance report for Claude Code and Codex. Makes no model call and reads no credential file.

  python -I Tools/Automation/Usage-Status.py [--json] [--offline]
  python -I Tools/Automation/Usage-Status.py --record MILESTONE [--strategy LABEL]
  python -I Tools/Automation/Usage-Status.py --statusline     (Claude Code calls this; JSON on stdin)

A percentage is printed only when a client measured it recently and its window has not reset since. Everything
else is "unknown" with a reason, never zero and never unlimited. Only allow-listed numeric, model, effort, window
and timestamp fields are taken from any source.
"""
import argparse
from datetime import datetime, timezone
import importlib.util
import json
import math
import os
from pathlib import Path
import queue
import re
import shutil
import subprocess
import sys
import threading
import time

sys.dont_write_bytecode = True
ROOT = Path(__file__).resolve().parents[2]
SNAPSHOT = ROOT / 'Tools/Artifacts/Workflow/claude-usage-snapshot.json'  # git-ignored
MAX_AGE = 15 * 60         # an older measurement no longer supports a delegation decision
FIVE_HOURS = 5 * 3600
ACTIVE = 10 * 60          # a transcript written this recently counts as an active agent
TAIL = 16 * 1024 * 1024
WEEK_PER_WINDOW = 13       # measured 2026-12-23 for Claude: weekly points used by one full five-hour window (75 points cost 10)
TOKENS = {'input': 'input_tokens', 'cache_write': 'cache_creation_input_tokens',
          'cache_read': 'cache_read_input_tokens', 'output': 'output_tokens'}


# --- allow-listed values -------------------------------------------------------------------------------------------

def num(value):
    ok = isinstance(value, (int, float)) and not isinstance(value, bool) and math.isfinite(value) and value >= 0
    return value if ok else None


def word(value):
    """A short model/effort/limit label; anything shaped like a key, address or identifier is dropped."""
    if not isinstance(value, str) or not re.fullmatch(r'[A-Za-z0-9][A-Za-z0-9 ._()-]{0,39}', value):
        return None
    if re.match(r'(?i)(sk|pk|key|token|bearer)[-_ ]', value) or re.search(r'[A-Za-z0-9]{20,}|[0-9a-f]{8}-[0-9a-f]{4}-', value):
        return None
    return value


def sub(value, *names):
    for name in names:
        value = value.get(name) if isinstance(value, dict) else None
    return value


def epoch(text):
    try:
        return datetime.fromisoformat(text.replace('Z', '+00:00')).timestamp()
    except (AttributeError, ValueError):
        return None


def stamp(seconds, local=False):
    if seconds is None:
        return None
    moment = datetime.fromtimestamp(seconds, timezone.utc)
    return (moment.astimezone() if local else moment).isoformat(timespec='seconds')


def window(name, used, resets_at, measured_at, source, now, max_age=MAX_AGE):
    """One allowance window. A percentage survives only if it is recent and its window is still the same one."""
    used, resets_at = num(used), num(resets_at)
    age = None if measured_at is None else max(0, now - measured_at)
    reason = None
    if used is None:
        reason = 'no percentage reported'
    elif age is None:
        reason = 'measurement time unknown'
    elif resets_at is not None and resets_at <= now:
        reason = 'window reset since the measurement'
    elif age > max_age:
        reason = 'stale measurement'
    known = reason is None
    return dict(name=name, state='fresh' if known else 'unknown', reason=reason,
                used_percent=used if known else None, remaining_percent=max(0, 100 - used) if known else None,
                last_measured_percent=used, resets_at_utc=stamp(resets_at), resets_at_local=stamp(resets_at, True),
                measured_at_utc=stamp(measured_at), age_seconds=None if age is None else round(age), source=source)


def tail_records(path, *markers, limit=TAIL):
    """Parsed JSON lines containing a marker from the end of a file; malformed or half lines are skipped."""
    with open(path, 'rb') as stream:
        size = os.fstat(stream.fileno()).st_size
        if size > limit:
            stream.seek(size - limit)
            stream.readline()
        for line in stream:
            if any(marker in line for marker in markers):
                try:
                    record = json.loads(line)
                except ValueError:
                    continue
                if isinstance(record, dict):
                    yield record


def modified(path):
    try:
        return path.stat().st_mtime
    except OSError:
        return 0


# --- Claude Code ---------------------------------------------------------------------------------------------------

def statusline_fields(data, now):
    """The numeric part of the documented status-line input; nothing else is ever stored."""
    windows = {}
    for name in ('five_hour', 'seven_day', 'spend_limit'):
        used = num(sub(data, 'rate_limits', name, 'used_percentage'))
        if used is not None:
            windows[name] = dict(used_percent=used, resets_at=num(sub(data, 'rate_limits', name, 'resets_at')), measured_at=now)
    context = {key: num(sub(data, 'context_window', source)) for key, source in
               (('used_percent', 'used_percentage'), ('tokens', 'total_input_tokens'), ('window_tokens', 'context_window_size'))}
    return dict(measured_at=now, model=word(sub(data, 'model', 'id')), effort=word(sub(data, 'effort', 'level')),
                context=context, windows=windows)


def merge_snapshot(old, new):
    """Keep the furthest reading of each window.

    The status line also runs without a new API response and in idle sessions, so an unchanged or lower reading of
    the same window is an old measurement: it must not be stamped as fresh or replace a newer one.
    """
    old = old if isinstance(old, dict) else {}
    windows = dict(old.get('windows')) if isinstance(old.get('windows'), dict) else {}
    for name, reading in new['windows'].items():
        before = windows.get(name)
        if isinstance(before, dict) and num(before.get('used_percent')) is not None:
            earlier, later = before.get('resets_at') or 0, reading['resets_at'] or 0
            if later < earlier - 60 or (later <= earlier + 60 and reading['used_percent'] <= before['used_percent']):
                continue
        windows[name] = reading
    return dict(new, windows=windows)


def statusline(text, path, now):
    try:
        data = json.loads(text)
    except ValueError:
        return 'usage: unknown (unreadable status input)'
    new = statusline_fields(data, now)
    try:
        path.parent.mkdir(parents=True, exist_ok=True)
        temporary = path.with_suffix('.%d.tmp' % os.getpid())
        temporary.write_text(json.dumps(merge_snapshot(read_json(path), new), indent=1), encoding='utf-8')
        temporary.replace(path)
    except OSError:
        pass  # the visible status line must not fail because the snapshot is locked
    show = lambda value: '?' if value is None else '%d%%' % round(value)
    parts = [' '.join(x for x in (new['model'], new['effort']) if x) or 'Claude', 'ctx ' + show(new['context']['used_percent'])]
    for name, label in (('five_hour', '5h'), ('seven_day', '7d')):
        parts.append(label + ' ' + show(sub(new['windows'], name, 'used_percent')))
    return ' | '.join(parts)


def read_json(path):
    try:
        return json.loads(path.read_text(encoding='utf-8'))
    except (OSError, ValueError):
        return None


def claude_transcripts(home, root, session):
    """(main transcript, all transcripts of that session) for this workspace; subagents live in <session>/subagents."""
    folder = home / '.claude/projects' / re.sub(r'[^A-Za-z0-9]', '-', str(root))
    main = folder / (session + '.jsonl') if session else None
    if main is None or not main.is_file():
        main = max(folder.glob('*.jsonl'), key=modified, default=None)
    if main is None:
        return None, []
    return main, [main, *main.with_suffix('').rglob('*.jsonl')]


def claude_report(home, root, snapshot_path, session, now, max_age=MAX_AGE):
    out = dict(client='claude', model=None, effort=None, windows=[], context=None, tokens=None, active_agents=None, notes=[])
    snapshot = read_json(snapshot_path)
    readings = snapshot.get('windows') if isinstance(snapshot, dict) else None
    readings = readings if isinstance(readings, dict) else {}
    main, files = claude_transcripts(home, root, session)

    limit, seen, latest = {}, {}, None
    truncated = False
    for path in files:
        try:
            truncated |= path.stat().st_size > TAIL
            for record in tail_records(path, b'"assistant"'):
                when = epoch(record.get('timestamp'))
                if when is None or record.get('type') != 'assistant':
                    continue
                kind = word(sub(record, 'quotaLimits', 'rateLimitType'))
                if kind and sub(record, 'quotaLimits', 'status') == 'rejected' and when > (sub(limit, kind, 'at') or 0):
                    limit[kind] = dict(at=when, resets_at=num(sub(record, 'quotaLimits', 'resetsAt')))
                usage, ident = sub(record, 'message', 'usage'), sub(record, 'message', 'id')
                if not isinstance(usage, dict) or not ident or sub(record, 'message', 'model') == '<synthetic>':
                    continue
                counts = {name: num(usage.get(field)) or 0 for name, field in TOKENS.items()}
                seen[ident] = (when, counts)  # one response spans several lines with the same usage
                if path == main and (latest is None or when >= latest[0]):
                    latest = (when, counts, word(sub(record, 'message', 'model')), word(record.get('effort')))
        except OSError:
            truncated = True

    for name in dict.fromkeys(['five_hour', 'seven_day', *(['spend_limit'] if 'spend_limit' in readings else []), *limit]):
        reading = readings.get(name) if isinstance(readings.get(name), dict) else {}
        row = window(name, reading.get('used_percent'), reading.get('resets_at'), num(reading.get('measured_at')),
                     word(sub(snapshot, 'source')) or 'status-line snapshot', now, max_age)
        if not reading:
            row['reason'] = 'no status-line measurement yet (needs a terminal session or the usage-snapshot add-on)'
        hit = limit.get(name)
        if hit and hit['resets_at'] and hit['resets_at'] > now and hit['at'] >= (num(reading.get('measured_at')) or 0):
            row.update(state='exhausted', reason='limit error, window not reset yet', used_percent=None, remaining_percent=None,
                       resets_at_utc=stamp(hit['resets_at']), resets_at_local=stamp(hit['resets_at'], True),
                       measured_at_utc=stamp(hit['at']), age_seconds=round(now - hit['at']), source='transcript limit error')
        elif hit:
            row['last_limit_error'] = dict(at_utc=stamp(hit['at']), reset_utc=stamp(hit['resets_at']))
        out['windows'].append(row)

    if latest:
        used = sum(latest[1][name] for name in ('input', 'cache_write', 'cache_read'))
        out.update(model=latest[2], effort=latest[3],
                   context=dict(tokens=used, window_tokens=None, used_percent=None, measured_at_utc=stamp(latest[0]), source='transcript'))
        size = num(sub(snapshot, 'context', 'window_tokens'))
        if size and used <= size and word(sub(snapshot, 'model')) == latest[2]:
            out['context'].update(window_tokens=size, used_percent=round(100 * used / size, 1))
    if seen:
        total = lambda rows: {name: sum(row[name] for row in rows) for name in TOKENS}
        out['tokens'] = dict(session=total([c for _, c in seen.values()]),
                             last_5h=total([c for t, c in seen.values() if t > now - FIVE_HOURS]),
                             complete=not truncated, transcripts=len(files), source='transcripts of this session and its subagents')
        out['active_agents'] = sum(modified(p) > now - ACTIVE for p in files if p != main)
    else:
        out['notes'].append('no readable session transcript for this workspace')
    out['notes'].append('model-specific limits: not provided by the status line')
    return out


# --- Codex ---------------------------------------------------------------------------------------------------------

def codex_binary(home):
    found = [*home.glob('.vscode/extensions/openai.chatgpt-*/bin/*/codex.exe'), *home.glob('.vscode/extensions/openai.chatgpt-*/bin/*/codex')]
    return str(max(found, key=modified)) if found else shutil.which('codex')


def codex_live(binary, timeout=10):
    """account/rateLimits/read over the documented app-server protocol. The client authenticates itself."""
    if not binary:
        return None, 'Codex client not found'
    try:
        process = subprocess.Popen([binary, 'app-server'], stdin=subprocess.PIPE, stdout=subprocess.PIPE, stderr=subprocess.DEVNULL,
                                   text=True, encoding='utf-8', creationflags=getattr(subprocess, 'CREATE_NO_WINDOW', 0))
    except OSError:
        return None, 'Codex app-server did not start'
    lines = queue.Queue()

    def read():
        for line in process.stdout:
            lines.put(line)
        lines.put(None)
    threading.Thread(target=read, daemon=True).start()

    def send(message):
        process.stdin.write(json.dumps(message) + '\n')
        process.stdin.flush()

    deadline = time.monotonic() + timeout
    try:
        send(dict(id=1, method='initialize', params=dict(clientInfo=dict(name='usage_status', title='Usage status', version='1'))))
        while True:
            line = lines.get(timeout=max(0.01, deadline - time.monotonic()))
            if line is None:
                return None, 'Codex app-server closed early'
            try:
                message = json.loads(line)
            except ValueError:
                continue
            if message.get('id') == 1:
                if 'error' in message:
                    return None, 'Codex app-server refused initialization'
                send(dict(method='initialized', params={}))
                send(dict(id=2, method='account/rateLimits/read', params=dict(excludeResetCreditDetails=True)))
            elif message.get('id') == 2:
                result = message.get('result')
                return (result, None) if isinstance(result, dict) else (None, 'Codex rate-limit read returned an error')
    except queue.Empty:
        return None, 'Codex app-server timed out'
    except OSError:
        return None, 'Codex app-server connection failed'
    finally:
        try:
            process.stdin.close()
            process.wait(2)
        except (OSError, subprocess.TimeoutExpired):
            process.kill()  # only the process started above


def codex_windows(bucket, fields, measured_at, source, now, max_age):
    label = word(bucket.get('limitName') or bucket.get('limit_name')) or word(bucket.get('limitId') or bucket.get('limit_id')) or 'limit'
    rows = []
    for part in ('primary', 'secondary'):
        data = bucket.get(part)
        if isinstance(data, dict):
            minutes = num(data.get(fields[1]))
            span = {300: '5h', 10080: '7d', None: part}.get(minutes) or '%dmin' % minutes
            rows.append(window(label + ' ' + span, data.get(fields[0]), data.get(fields[2]), measured_at, source, now, max_age))
    return rows


def codex_report(home, now, live, max_age=MAX_AGE):
    """live is (result, failure reason) from codex_live, or (None, reason) when it was not asked."""
    out = dict(client='codex', model=None, effort=None, windows=[], context=None, tokens=None, active_agents=None, notes=[])
    files = sorted((home / '.codex/sessions').glob('*/*/*/*.jsonl'), key=modified, reverse=True)
    count = turn = None
    for path in files[:5]:
        try:
            for record in tail_records(path, b'token_count', b'turn_context'):
                if record.get('type') == 'turn_context':
                    turn = record.get('payload')
                elif sub(record, 'payload', 'type') == 'token_count' and epoch(record.get('timestamp')):
                    count = record
        except OSError:
            continue
        if count:
            break
        turn = None
    out.update(model=word(sub(turn, 'model')), effort=word(sub(turn, 'effort')))
    out['active_agents'] = sum(modified(p) > now - ACTIVE for p in files)

    result, failure = live
    if result:
        buckets = result.get('rateLimitsByLimitId')
        buckets = list(buckets.values()) if isinstance(buckets, dict) and buckets else [result.get('rateLimits')]
        for bucket in buckets:
            if isinstance(bucket, dict):
                out['windows'] += codex_windows(bucket, ('usedPercent', 'windowDurationMins', 'resetsAt'), now, 'app-server account/rateLimits/read', now, max_age)
                if word(bucket.get('rateLimitReachedType')) or bucket.get('spendControlReached') is True:
                    out['notes'].append('limit reached: ' + (word(bucket.get('rateLimitReachedType')) or 'spend control'))
        if result.get('ordinaryUsageAllowed') is False:
            out['notes'].append('ordinary usage currently not allowed')
    else:
        out['notes'].append('live read unavailable: ' + failure)
        bucket = sub(count, 'payload', 'rate_limits')
        if isinstance(bucket, dict):
            out['windows'] = codex_windows(bucket, ('used_percent', 'window_minutes', 'resets_at'), epoch(count['timestamp']), 'session token_count', now, max_age)
    if not out['windows']:
        out['windows'] = [window(name, None, None, None, 'none', now) for name in ('codex 5h', 'codex 7d')]

    info = sub(count, 'payload', 'info')
    if isinstance(info, dict):
        pick = lambda part: {name: num(sub(info, part, field)) for name, field in
                             (('input', 'input_tokens'), ('cached_input', 'cached_input_tokens'), ('output', 'output_tokens'), ('reasoning', 'reasoning_output_tokens'))}
        used, size, at = num(sub(info, 'last_token_usage', 'total_tokens')), num(info.get('model_context_window')), stamp(epoch(count['timestamp']))
        out['context'] = dict(tokens=used, window_tokens=size, used_percent=round(100 * used / size, 1) if used is not None and size else None,
                              measured_at_utc=at, source='session token_count')
        out['tokens'] = dict(session=pick('total_token_usage'), measured_at_utc=at, source='latest session token_count')
    return out


# --- output --------------------------------------------------------------------------------------------------------

def span(seconds):
    return '%ds' % seconds if seconds < 90 else '%dmin' % (seconds / 60) if seconds < 5400 else '%.1fh' % (seconds / 3600) if seconds < 172800 else '%.1fd' % (seconds / 86400)


def short(count):
    return '?' if count is None else '%.1fM' % (count / 1e6) if count >= 1e6 else '%.0fk' % (count / 1e3) if count >= 1e3 else str(count)


def line(report):
    parts = []
    for row in report['windows']:
        reset = row['resets_at_local'] and datetime.fromisoformat(row['resets_at_local']).strftime('%a %H:%M')
        if row['state'] == 'fresh':
            text = '%g%% used, %g%% left, resets %s (%s old)' % (row['used_percent'], row['remaining_percent'], reset or 'unknown', span(row['age_seconds']))
        elif row['state'] == 'exhausted':
            text = 'EXHAUSTED until %s' % reset
        else:
            text = 'unknown [%s%s]' % (row['reason'], '' if row['last_measured_percent'] is None or row['age_seconds'] is None else
                                       '; last %g%%, %s ago' % (row['last_measured_percent'], span(row['age_seconds'])))
            if row.get('last_limit_error'):
                text += ' [last limit error reset %s]' % row['last_limit_error']['reset_utc']
        parts.append({'five_hour': '5h', 'seven_day': '7d'}.get(row['name'], row['name']) + ': ' + text)
    parts.append('%s/%s' % (report['model'] or 'model ?', report['effort'] or 'effort ?'))
    if report['context']:
        percent = report['context']['used_percent']
        parts.append('context %s%s' % (short(report['context']['tokens']), '' if percent is None else ' (%g%%)' % percent))
    recent = sub(report, 'tokens', 'last_5h')
    if recent:
        parts.append('last 5h: %s out, %s cache write, %s cache read%s' % (short(recent['output']), short(recent['cache_write']), short(recent['cache_read']),
                                                                          '' if report['tokens']['complete'] else ' (partial)'))
    if report['active_agents'] is not None:
        parts.append('%d active %s' % (report['active_agents'], 'subagents' if report['client'] == 'claude' else 'sessions'))
    return report['client'].upper() + ' | ' + ' | '.join(parts + [n for n in report['notes'] if n.startswith(('live', 'limit', 'ordinary', 'no '))])


def first_limit(report):
    """Which Claude window runs out first; the workspace policy applies its levels to this effective remaining value."""
    left = {row['name']: 0 if row['state'] == 'exhausted' else row['remaining_percent'] for row in report['windows']}
    five, week = left.get('five_hour'), left.get('seven_day')
    if five is None or week is None:
        return 'LIMIT | unknown: a fresh reading of both Claude windows is needed'
    windows = week / WEEK_PER_WINDOW
    name, effective = ('5h', five) if five <= windows * 100 else ('week', windows * 100)
    return 'LIMIT | Claude: %s runs out first, effective %d%% left | the week still holds %.1f full 5h windows (%g%% each)' % (
        name, effective, windows, WEEK_PER_WINDOW)


def record(root, milestone, strategy, reports, now):
    """One compact row in the existing session-metrics store (Workflow-Hygiene.py metrics); no second log."""
    if not re.fullmatch(r'[A-Za-z0-9][A-Za-z0-9_.-]{0,60}', milestone):
        raise SystemExit('MILESTONE must be a simple name: letters, digits, dot, dash, underscore')
    spec = importlib.util.spec_from_file_location('workflow_hygiene', Path(__file__).with_name('Workflow-Hygiene.py'))
    hygiene = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(hygiene)
    clients = {r['client']: dict(model=r['model'], effort=r['effort'], tokens=r['tokens'], active_agents=r['active_agents'],
                                 windows=[{k: w[k] for k in ('name', 'state', 'used_percent', 'resets_at_utc', 'measured_at_utc', 'reason')} for w in r['windows']])
               for r in reports}
    ident = 'usage-%s-%s' % (milestone, datetime.fromtimestamp(now, timezone.utc).strftime('%Y%m%dT%H%M%SZ'))
    hygiene.record_metrics(root, dict(session_id=ident, kind='usage-measurement', milestone=milestone, strategy=strategy, measured_at_utc=stamp(now),
                                      usage_allowance_consumed=None, working_seconds=None, coordination_seconds=None, clients=clients,
                                      provenance=dict(usage_allowance_consumed='null: windows are point readings, not consumption', clients='Usage-Status.py')))
    return 'Tools/Artifacts/WorkflowHygiene/sessions/' + ident + '.json'


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument('--json', action='store_true')
    parser.add_argument('--offline', action='store_true', help='do not start the Codex app-server; use its last session record')
    parser.add_argument('--record', metavar='MILESTONE')
    parser.add_argument('--strategy', help='free label for the delegation strategy, stored with --record')
    parser.add_argument('--statusline', action='store_true', help='read Claude Code status JSON from stdin, store numbers, print a status line')
    args = parser.parse_args()
    sys.stdout.reconfigure(encoding='utf-8')
    if args.statusline:
        print(statusline(sys.stdin.buffer.read().decode('utf-8', 'replace'), SNAPSHOT, time.time()))
        return
    home = Path.home()
    live = (None, 'offline requested') if args.offline else codex_live(codex_binary(home))
    now = time.time()
    reports = [claude_report(home, ROOT, SNAPSHOT, os.environ.get('CLAUDE_CODE_SESSION_ID'), now), codex_report(home, now, live)]
    print(json.dumps(reports, indent=1) if args.json else '\n'.join([*map(line, reports), first_limit(reports[0])]))
    if args.record:
        print('recorded ' + record(ROOT, args.record, args.strategy, reports, now), file=sys.stderr)


if __name__ == '__main__':
    main()
