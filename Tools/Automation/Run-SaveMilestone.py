"""Run one save/load milestone from a JSON plan: headless build and stages, optional Unity build, optional player runs.

Replaces copying Build-Save<N>.py, Test-*<N>.py, Verify-*<N>.py and Ledger-*<N>.py. Every label, scope and path comes from the plan.

  python -I -B -X utf8 Tools/Automation/Run-SaveMilestone.py <plan.json> --dry-run   validate, resolve pins, check markers; launches and writes nothing
  python -I -B -X utf8 Tools/Automation/Run-SaveMilestone.py <plan.json>             run once into the fresh Tools/Artifacts/Save<id>/<run>

Examples: Tools/Automation/Plans/Save945G.example.json (headless) and Save945Player.example.json (Unity build, player, regression script).

Every stage runs through Run-TestStages.py, which appends the row to Tools/Artifacts/Workflow/test-stages.jsonl, failures included. Stages stop at the
first failure and are never retried. Failures go to Doc/WorkflowFailures.json with a non-blank signature. Exit is 0 only when every planned stage passed
and every pinned file is unchanged. A pass is scoped workflow evidence; it grants no native, gameplay, performance or user acceptance.

Every player, also one started by a reviewed script, runs on its own Windows desktop, because a hidden window on the user's desktop can still take the
foreground and receive the user's typing (Player-Desktop.py). If that desktop cannot be created, nothing is started (FAIL_DESKTOP). The runner watches
the foreground from before the start until after the exit; a player that owns it is ended at once and fails (FAIL_FOREGROUND).

The shipped raster library cannot create its Direct3D 9 device there. A plan with players therefore needs unity.testRaster, the library of
Build-TestRasterEx9.py: the build folder is copied, only that library is replaced, and every result is labelled "test raster library, private desktop".
Such a run shows that the port works with the test library. It proves neither the shipped raster library nor frame times, focus or physical input.

A plan may list "pending" stages that cannot run yet. They never run, and the milestone then ends INCOMPLETE with a nonzero exit, never PASS.
"""
import argparse
import ast
import contextlib
import csv
import hashlib
import importlib.util
import json
import math
import operator
import os
from pathlib import Path
import re
import shutil
import subprocess
import sys
import time
import traceback

sys.dont_write_bytecode = True
ROOT = Path(__file__).resolve().parents[2]
AUTOMATION = ROOT / 'Tools/Automation'
FRONTEND = ROOT / 'Tools/Artifacts/Frontend576'  # CanonicalFrontend576Build and the player accept output only below this folder
PYTHON = [sys.executable, '-I', '-B', '-X', 'utf8']
TOOLS = ['Run-SaveMilestone.py', 'Run-TestStages.py', 'Workflow-Hygiene.py', 'UnityBuildGuard649.py', 'Build-CodexFieldDevelopment646.py',
         'Frame-Budget-Ledger.py', 'Player-Desktop.py']
UNITY_SOURCES = ['Ported Game/Assets/Scripts/**/*.cs', 'Ported Game/Assets/Editor/*.cs']
# Same protected set as Build-CodexFieldDevelopment646.py. Hashed only, never copied or written.
PROTECTED = ['Original Translated Game/age.exe', 'Ported Game/Saves/QUICKSAVE.KPS', 'Ported Game/Saves/QUICKSAVE.KPS.bak',
             'Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll', 'Ported Game/Assets/Scenes/Bootstrap.unity',
             'Ported Game/Packages/manifest.json', 'Ported Game/Packages/packages-lock.json']
REFERENCE = ['Original Translated Game', 'Original Save Games', 'Ported Game/Original Game', 'Doc/Readable_BIN_Files', 'Ported Game/Saves']
IMAGES = {'.png', '.rgba', '.bmp', '.jpg', '.jpeg', '.tga', '.gif', '.webp'}
UNITY_BUILD_SECONDS = 600   # Build-CodexFieldDevelopment646.py owns the Editor's 360 s limit; this only bounds that script
STAGE_MARGIN_SECONDS = 300  # pin hashing, process cleanup and cost ledgering around a stage's own timeout
FIRST_EXPORTS = 64          # drivers export the first 64 private passes plus every slow one (Ledger-Unity945.py)
SIMPLE = r'[A-Za-z0-9_-]+'
RASTER_LABEL = 'test raster library, private desktop'
RASTER_LIBRARY = 'KamidoriPort_Data/Plugins/x86_64/sys4_target_raster.dll'
RASTER_MARK = b'KAMIDORI_TEST_RASTER'
RASTER_LINE = r'KAMIDORI_TEST_RASTER variant=(\S+) shippedLibrary=False (device|present)=([0-9A-F]{8}) counts=(\d+)/(\d+)'
NOT_TIMING = 'NOT VALID FOR TIMING ACCEPTANCE (' + RASTER_LABEL + '). '


class Refused(Exception):
    """The plan is not runnable; nothing was launched."""


class Failure(Exception):
    def __init__(self, status, raw, signature=None):
        super().__init__(status)
        self.status, self.raw, self.signature = status, raw, signature


def need(ok, message):
    if not ok:
        raise Refused(message)


def sha(path):
    return hashlib.sha256(Path(path).read_bytes()).hexdigest()


def identity(name):
    path = ROOT / name
    return sha(path) if path.is_file() else None  # an absent protected file must stay absent


def read(path):
    return json.loads(Path(path).read_text(encoding='utf-8-sig'))


def text(path):
    return Path(path).read_text(encoding='utf-8-sig', errors='replace') if Path(path).is_file() else ''


def create(path, data):
    with Path(path).open('x', encoding='utf-8') as f:
        json.dump(data, f, indent=2)
        f.write('\n')


def replace(path, data):
    temporary = path.with_suffix('.json.tmp')
    temporary.write_text(json.dumps(data, indent=2) + '\n', encoding='utf-8')
    temporary.replace(path)


def relative(path):
    return Path(path).resolve().relative_to(ROOT).as_posix()


def tool(name):
    spec = importlib.util.spec_from_file_location(re.sub(r'\W', '_', name), AUTOMATION / name)
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


# ---------------------------------------------------------------- plan

def fields(obj, where, required, optional=()):
    need(isinstance(obj, dict), f'{where}: object required')
    missing = [k for k in required if obj.get(k) in (None, '', [], {})]
    unknown = sorted(set(obj) - set(required) - set(optional))
    need(not missing and not unknown, f'{where}: missing {missing}, unknown {unknown}')


def simple(value, where):
    need(isinstance(value, str) and re.fullmatch(SIMPLE, value), f'{where}: simple name required, got {value!r}')


def seconds(value, where):
    need(type(value) is int and 0 < value <= 3600, f'{where}: timeoutSeconds must be 1..3600')


def inside(name, where):
    need(isinstance(name, str) and not Path(name).is_absolute() and '..' not in Path(name).parts and ':' not in name, f'{where}: workspace-relative path required: {name!r}')
    return name


def pinned_files(patterns, where):
    found = set()
    for pattern in patterns:
        files = {p.relative_to(ROOT).as_posix() for p in ROOT.glob(inside(pattern, where)) if p.is_file()}
        need(files, f'{where}: {pattern!r} matches no file, so it would pin nothing')
        found |= files
    return found


def load_plan(path):
    path = Path(path).resolve()
    need(path.is_file() and path.is_relative_to(ROOT), f'Plan must be a file inside the workspace: {path}')
    plan = read(path)
    fields(plan, 'plan', ['schema', 'id', 'run', 'title', 'scope', 'subsystem', 'changed', 'pins'], ['headless', 'unity', 'players', 'pending'])
    need(plan['schema'] == 1, 'plan: schema 1 required')
    for key in ('id', 'run'):
        simple(plan[key], key)
    # A plan copied from an earlier milestone keeps its old text; that is how Build-Save945G.py came to record a 943 scope.
    need(plan['id'] in plan['scope'], f"scope must name milestone {plan['id']}; is it left over from a copied plan?")
    fields(plan['pins'], 'pins', ['sources'], ['protected'])
    stages = []

    def add(name, kind, item, timeout):
        fields({k: item.get(k) for k in ('reason', 'reaches')}, name, ['reason', 'reaches'])
        need(name not in [s['name'] for s in stages], f'Duplicate stage {name}')
        stages.append(dict(name=name, kind=kind, reason=item['reason'], reaches=item['reaches'], timeoutSeconds=timeout))

    if 'headless' in plan:
        h = plan['headless']
        fields(h, 'headless', ['dotnet', 'sdkVersion', 'project', 'assembly', 'timeoutSeconds', 'reason', 'reaches', 'stages'], ['packages'])
        seconds(h['timeoutSeconds'], 'headless')
        inside(h['project'], 'headless.project'), inside(h.get('packages', ''), 'headless.packages')
        need(Path(h['dotnet']).is_absolute() and Path(h['dotnet']).is_file(), f"headless.dotnet is not an installed file: {h['dotnet']}")
        need(re.fullmatch(r'[\w.-]+\.dll', h['assembly']), 'headless.assembly: DLL file name required')
        add('headless-build', 'headless-build', h, h['timeoutSeconds'] + 30)
        seen = []
        for s in h['stages']:
            fields(s, 'headless stage', ['name', 'mode', 'timeoutSeconds', 'reason', 'reaches'], ['continues'])
            simple(s['name'], 'headless stage'), seconds(s['timeoutSeconds'], s['name'])
            need(s['name'].casefold() not in ('build', 'obj', 'sources', 'clihome', 'stages', 'results', 'sdk', 'nuget'), f"{s['name']}: reserved folder name")
            need(re.fullmatch('--' + SIMPLE, s['mode']), f"{s['name']}: mode must be one --option")
            need('continues' not in s or s['continues'] in seen, f"{s['name']}: continues must name an earlier stage")
            seen.append(s['name'])
            add('headless-' + s['name'], 'headless', s, s['timeoutSeconds'])
    if 'unity' in plan:
        u = plan['unity']
        fields(u, 'unity', ['name', 'reason', 'reaches'], ['reuse', 'testRaster'])
        simple(u['name'], 'unity.name')
        need(type(u.get('reuse', False)) is bool, 'unity.reuse: true or false')
        need(u.get('reuse') or plan['id'] in u['name'], f"unity.name must contain milestone {plan['id']}")
        if not u.get('reuse'):
            add('unity-build', 'unity-build', u, UNITY_BUILD_SECONDS)
        if 'testRaster' in u:
            fields(u['testRaster'], 'unity.testRaster', ['identity', 'librarySha256', 'reason', 'reaches'])
            inside(u['testRaster']['identity'], 'unity.testRaster')
            need(RASTER_LABEL in plan['scope'], f"scope must state {RASTER_LABEL!r}; such a run may never read as a run of the shipped library")
            add('test-raster', 'test-raster', u['testRaster'], 60)
    need(not plan.get('players') or 'testRaster' in plan.get('unity', {}), 'Players run only on a private desktop, where the shipped raster library cannot create its Direct3D 9 device '
         '(Save946/UnityG: 0x8876086A). Give unity.testRaster; the shipped library needs its own run on the normal desktop with the user')
    for p in plan.get('pending', []):
        fields(p, 'pending', ['name', 'reason'])
        simple(p['name'], 'pending.name')
    for p in plan.get('players', []):
        check_player(plan, p)
        add('player-' + p['name'], 'player', p, p['timeoutSeconds'])
    need(stages, 'plan: nothing to run')
    return plan, path, stages


def check_player(plan, p):
    script = 'script' in p
    fields(p, 'player', ['name', 'timeoutSeconds', 'reason', 'reaches', 'driver'] + (['script'] if script else ['args', 'verify', 'capturePolicy']),
           ['frameCosts', 'frameCostsOmitted'] + (['scriptArgs'] if script else []))
    name = p['name']
    simple(name, 'player.name'), seconds(p['timeoutSeconds'], name)
    need('unity' in plan, f'{name}: a player needs the unity section that names its build')
    need(plan['id'] in name, f"{name}: player run name must contain milestone {plan['id']}")
    need(bool(p.get('frameCosts')) != bool(p.get('frameCostsOmitted')), f'{name}: give frameCosts, or state in frameCostsOmitted why frames are not ledgered')
    fields(p['driver'], name + '.driver', ['flag', 'sources'], ['retainedLogs'])
    for costs in ([p['frameCosts']] if p.get('frameCosts') else []):
        fields(costs, name + '.frameCosts', [], ['journals', 'logs'])
        need(costs, f'{name}: empty frameCosts')
        for j in costs.get('journals', []):
            fields(j, name + '.journal', ['file', 'label', 'scope'], ['active', 'private', 'ordinaryNames'])
            inside(j['file'], name), simple(j['label'], name)
            need(type(j.get('active')) is bool, f"{name}.{j['label']}: active must be true or false")
        for c in costs.get('logs', []):
            fields(c, name + '.log cost', ['label', 'pattern', 'scope'], ['total'])
            simple(c['label'], name)
            need('ms' in re.compile(c['pattern']).groupindex, f"{name}.{c['label']}: pattern needs a named group ms")
            need('total' not in c or 'count' in re.compile(c['total']).groupindex, f"{name}.{c['label']}: total needs a named group count")
    if script:
        inside(p['script'], name)
        need(p['script'].startswith('Tools/Automation/') and (ROOT / p['script']).is_file(), f"{name}: script not found: {p['script']}")
        for a in p.get('scriptArgs', []):
            simple(a, name + '.scriptArgs')
        return
    args = p['args']
    need(all(isinstance(a, str) for a in args), f'{name}: args must be strings')
    for a in args:
        need('{run}' not in a or (a.startswith('{run}/') and '..' not in a and '{run}' not in a[1:]), f'{name}: {{run}} may only start an argument')
    pairs = list(zip(args, args[1:]))
    # Workstation safety: game-owned windowed output, never the user's own save folder options. Scenes run in the ordinary form (user decision
    # 2026-12-24): no run needs --registered-scene-safety; only a test of the player's optional filter passes it.
    need(args.count('-logFile') == args.count('-screen-fullscreen') == 1, f'{name}: give -logFile and -screen-fullscreen exactly once')
    need(('-logFile', '{run}/Player.log') in pairs and ('-screen-fullscreen', '0') in pairs, f'{name}: needs -logFile {{run}}/Player.log and -screen-fullscreen 0')
    need('--canonical-diagnostic-quiet' in args, f'{name}: quiet diagnostic is mandatory')
    bad = [a for a in args if a in ('-batchmode', '-nographics') or a.startswith(('--user-', '--canonical-user-'))
           or a.endswith(('-user', '-user-pictures')) or Path(a).is_absolute()]
    need(not bad, f'{name}: refused arguments {bad}')
    need(p['driver']['flag'] in args, f"{name}: driver flag {p['driver']['flag']} is not in args")
    v = p['verify']
    fields(v, name + '.verify', ['complete', 'markers', 'order'], ['expectExit', 'exitGraceSeconds', 'checks', 'files', 'images', 'onMarker', 'expectExceptions'])
    need(isinstance(v.get('images'), list), f'{name}: list every permitted image in verify.images (it may be empty)')
    for x in v.get('expectExceptions', []):  # only for a test that raises a fault on purpose; every other exception text still fails the run
        need(isinstance(x, str) and re.search(r'Exception(:? |$)', x) and len(x) >= 40, f'{name}: expectExceptions needs whole log texts, not {x!r}')
    ids = ['complete']
    for m in v['markers']:
        fields(m, name + '.marker', ['id'], ['text', 'pattern', 'example', 'count'])
        need(('text' in m) != ('pattern' in m), f"{name}.{m['id']}: give text or pattern")
        if 'pattern' in m:
            need(re.fullmatch(m['pattern'], m.get('example', '')), f"{name}.{m['id']}: pattern needs an example that it fully matches")
        ids.append(m['id'])
    need(len(set(ids)) == len(ids) and set(v['order']) <= set(ids), f'{name}: marker ids must be unique and order may use only them')
    for f in v.get('files', []):
        fields(f, name + '.file', ['path'], ['bytes', 'contains', 'sha256', 'emptyDirectory'])
        inside(f['path'], name)
    for m in v.get('onMarker', []):
        fields(m, name + '.onMarker', ['text', 'createDirectory'])
        inside(m['createDirectory'], name)
    captured = {g for m in v['markers'] if 'pattern' in m for g in re.compile(m['pattern']).groupindex}
    used = {n.id for c in v.get('checks', []) for n in ast.walk(ast.parse(c, mode='eval')) if isinstance(n, ast.Name)} | {f['sha256'] for f in v.get('files', []) if 'sha256' in f}
    need(used <= captured, f'{name}: checks use values that no pattern captures: {sorted(used - captured)}')


def resolve(plan, path):
    """All pins, by relative path. Protected and reference files are hashed, never copied."""
    if 'testRaster' in plan.get('unity', {}):
        plan['pins'].setdefault('sources', []).extend(['Tools/Native/TargetRaster/*', plan['unity']['testRaster']['identity']])
    sources = pinned_files(plan['pins']['sources'], 'pins.sources') | {relative(path)} | pinned_files(['Tools/Automation/' + t for t in TOOLS], 'runner')
    if 'headless' in plan:
        need(plan['headless']['project'] in sources, 'pins.sources must include headless.project')
    protected = set(PROTECTED) | pinned_files(['Ported Game/ProjectSettings/*'], 'protected') | pinned_files(plan['pins'].get('protected', []), 'pins.protected')
    if 'unity' in plan:
        sources |= pinned_files(UNITY_SOURCES, 'unity')
    for p in plan.get('players', []):
        sources |= pinned_files([p['script']] if 'script' in p else [], p['name'])
        outside = [s for s in p['driver']['sources'] if s not in sources]
        need(not outside, f"{p['name']}: driver sources are not pinned: {outside}")
        for log in p['driver'].get('retainedLogs', []):
            protected |= pinned_files([log, (Path(log).parent / 'intent.json').as_posix()], p['name'] + '.retainedLogs')
    copied = [s for s in sources if any(s.casefold().startswith(r.casefold() + '/') for r in REFERENCE)]  # Windows globs keep the pattern's case
    need(not copied, f'Reference and save files may be protected pins only, never copied sources: {copied[:5]}')
    pins = lambda names: [dict(path=n, sha256=identity(n)) for n in sorted(names)]
    return pins(sources), pins(protected - sources)


def test_library(plan):
    """The planned test raster library: exactly the built one, from the current source, and self-reporting."""
    t = plan['unity']['testRaster']
    path = ROOT / t['identity']
    need(path.is_file(), f"Test raster identity missing: {t['identity']}")
    d = read(path)
    data = (ROOT / d['library']).read_bytes() if (ROOT / d['library']).is_file() else b''
    problems = [message for ok, message in (
        (hashlib.sha256(data).hexdigest() == d['librarySha256'] == t['librarySha256'], 'library hash differs from the plan or its identity'),
        (RASTER_MARK in data and d['variant'] and d['variant'].encode() in data, 'library does not contain its variant report'),
        (d['source'] == identity('Tools/Native/TargetRaster/sys4_target_raster.cpp') and d['header'] == identity('Tools/Native/TargetRaster/test_raster_ex9.h'), 'built from another source'),
        (d['defaultBuildUnchanged'] and all(d['defaultBuildUnchanged'].values()) and not d['defaultReportsVariant'], 'default build is not proved unchanged')) if not ok]
    need(not problems, f'Test raster library refused: {problems}')
    return d


def changed_pins(intent):
    """Pinned files that changed, and files that a source pattern matches only now: a build would compile those unrecorded."""
    plan, known = intent['plan'], {x['path'] for x in intent['sources']}
    patterns = plan['pins']['sources'] + (UNITY_SOURCES if 'unity' in plan else [])
    now = {p.relative_to(ROOT).as_posix() for x in patterns for p in ROOT.glob(x) if p.is_file()}
    return [x['path'] for x in intent['sources'] + intent['protected'] if identity(x['path']) != x['sha256']] + [x + ' (added)' for x in sorted(now - known)]


# ---------------------------------------------------------------- marker pre-flight

CSHARP = re.compile(r'//[^\n]*|/\*.*?\*/|(?P<verbatim>(?:\$@|@\$|@)"(?:[^"]|"")*")|(?P<plain>\$?"(?:\\.|[^"\\\n])*")|\'(?:\\.|[^\'\\\n]){1,8}\'|\s+|.', re.S)


def templates(source):
    """Log templates in C# text: string concatenations that start with a CANONICAL_ literal. None stands for a runtime value."""
    tokens = []
    for m in CSHARP.finditer(source):
        t = m[0]
        if t[:2] in ('//', '/*') or t.isspace():
            continue
        if not (m['verbatim'] or m['plain']):
            tokens.append(t)
            continue
        prefix, body = t[:t.index('"')], t[t.index('"') + 1:-1]
        body = body.replace('""', '"') if '@' in prefix else re.sub(r'\\(.)', lambda e: {'n': '\n', 't': '\t'}.get(e[1], e[1]), body)
        parts = [body]
        if '$' in prefix:
            parts = [None if i % 2 else x.replace('\0', '{').replace('\1', '}')
                     for i, x in enumerate(re.split(r'\{([^{}]*)\}', body.replace('{{', '\0').replace('}}', '\1')))]
        tokens.append(parts)
    found = []
    for start, token in enumerate(tokens):
        if not isinstance(token, list) or not (token[0] or '').startswith('CANONICAL_'):
            continue
        parts, depth = [], 0
        for t in tokens[start:]:
            if isinstance(t, list):
                new = t if depth == 0 else [None]
            elif t in '([{':
                depth, new = depth + 1, [None]
            elif t in ')]}':
                if depth == 0:
                    break
                depth, new = depth - 1, []
            elif depth == 0 and t in ';,':
                break
            else:
                new = [] if t == '+' and depth == 0 else [None]
            for x in new:
                if x is not None and parts and parts[-1] is not None:
                    parts[-1] += x
                elif x is not None or not parts or parts[-1] is not None:
                    parts.append(x)
        found.append(parts)
    return found


def emits(parts, marker):
    """Can this template print a line that starts with marker? Runtime values are taken to contain no whitespace."""
    if not marker:
        return True
    if not parts:
        return False
    head, rest = parts[0], parts[1:]
    if head is not None:
        return head.startswith(marker) or (marker.startswith(head) and emits(rest, marker[len(head):]))
    for i in range(len(marker) + 1):
        if emits(rest, marker[i:]):
            return True
        if i < len(marker) and marker[i].isspace():
            return False
    return True


def expected_markers(p):
    """Marker text -> regex that finds it in a log. A pattern marker is represented by its example."""
    if 'script' not in p:
        v = p['verify']
        plain = [v['complete']] + [m['text'] for m in v['markers'] + v.get('onMarker', []) if 'text' in m]
        return {x: re.escape(x) for x in plain} | {m['example']: m['pattern'] for m in v['markers'] if 'pattern' in m}
    # A reviewed script's own literals. Regex literals are checked up to their first metacharacter.
    tree = ast.parse((ROOT / p['script']).read_text(encoding='utf-8-sig'))
    literals = [n.value for n in ast.walk(tree) if isinstance(n, ast.Constant) and isinstance(n.value, str) and n.value.startswith('CANONICAL_')]
    return {x: re.escape(x) for x in (re.split(r'[(\\\[]', y)[0] for y in literals)}


def preflight(p, sources):
    """Every expected marker must come from the selected driver's source or a named retained log of that same driver."""
    flag, name = p['driver']['flag'], p['name']
    driver = {s: text(ROOT / s) for s in p['driver']['sources']}
    need(any('"' + flag + '"' in t for t in driver.values()), f'{name}: no named driver source defines {flag}; wrong driver selected?')
    if 'script' in p:
        need(flag in text(ROOT / p['script']), f"{name}: {p['script']} never passes {flag}")
    logs = {}
    for log in p['driver'].get('retainedLogs', []):
        command = read((ROOT / log).parent / 'intent.json').get('command', [])
        need(flag in command, f'{name}: retained log {log} comes from a run without {flag}, so it belongs to another driver')
        logs[log] = text(ROOT / log)
    emitted = {s: templates(t) for s, t in driver.items()}
    markers = expected_markers(p)
    need(markers, f'{name}: verifier expects no marker')
    rows, missing, warnings = [], [], []
    for marker, pattern in markers.items():
        found = [s for s, ts in emitted.items() if any(emits(t, marker) for t in ts)]
        retained = [log for log, t in logs.items() if re.search(pattern, t)]
        rows.append(dict(marker=marker, sources=found, retainedLogs=retained))
        if not found and not retained:
            word = marker.split()[0]
            others = [s for s in sources if s.endswith('.cs') and s not in driver and word in text(ROOT / s) and any(emits(t, marker) for t in templates(text(ROOT / s)))]
            missing.append(f'{marker!r}' + (f' is emitted only by {others}, which the selected driver does not name' if others else ' is emitted by no pinned source'))
        elif not retained:
            warnings += [f'{name}: {marker.split()[0]} is absent from completed retained log {log}; confirm this driver reaches it'
                         for log, t in logs.items() if 'script' not in p and p['verify']['complete'] in t]
    need(not missing, f'{name}: verifier marker(s) not produced by driver {flag}; nothing launched:\n  ' + '\n  '.join(missing))
    return rows, warnings


# ---------------------------------------------------------------- owned processes

def retire(process, log):
    """End only the process tree this runner started."""
    try:
        r = subprocess.run(['C:/Windows/System32/taskkill.exe', '/PID', str(process.pid), '/T', '/F'], capture_output=True, timeout=20)
        Path(log).write_bytes(r.stdout + r.stderr)
        process.wait(timeout=20)
    except BaseException as e:
        return repr(e)


@contextlib.contextmanager
def isolated(record, result):
    """The only way this runner starts a player: on its own desktop, with the foreground watched. Never falls back to the user's desktop."""
    module, failure = tool('Player-Desktop.py'), None
    desktop = module.PlayerDesktop(record)
    try:
        with desktop:
            try:
                yield desktop
            except Failure as f:
                failure = f
    except module.DesktopRefused as e:
        raise Failure('FAIL_DESKTOP', str(e), 'player not started: no watched separate desktop')
    finally:
        result['foreground'] = desktop.report
    if desktop.breach:
        raise Failure('FAIL_FOREGROUND', '\n'.join([desktop.breach, json.dumps(desktop.report, indent=2)] + ([failure.raw] if failure else [])),
                      'an owned process reached the user desktop, or the watch failed')
    if failure:
        raise failure


def owned(name, command, stem, timeout, env=None, desktop=None):
    """Run once with complete stdout/stderr files; raise Failure on timeout, cleanup error or nonzero exit. Never retries."""
    logs = [Path(f'{stem}.{x}.log') for x in ('stdout', 'stderr')]
    timed_out = cleanup = None
    with logs[0].open('xb') as so, logs[1].open('xb') as se:
        process = desktop.start(command, ROOT, so, se) if desktop else subprocess.Popen(
            command, cwd=ROOT, env=env, stdin=subprocess.DEVNULL, stdout=so, stderr=se, creationflags=subprocess.CREATE_NO_WINDOW)
        try:
            process.wait(timeout=timeout)
        except subprocess.TimeoutExpired:
            timed_out = True
        finally:
            if process.poll() is None:
                cleanup = retire(process, f'{stem}.owned-cleanup.log')
    raw = '\n'.join(text(x) for x in logs)
    if cleanup:
        raise Failure('FAIL_CLEANUP', cleanup + '\n' + raw, f'{name}: {cleanup}')
    if timed_out:
        raise Failure('FAIL_TIMEOUT', f'{name} exceeded its {timeout} s timeout\n{raw}', f'{name} exceeded its {timeout} s timeout')
    if process.returncode:
        raise Failure('FAIL_EXIT', f'{name} exited with code {process.returncode}\n{raw}', f'{name} exited with code {process.returncode}: ' + last_line(raw))
    return text(logs[0])


def last_line(raw):
    try:
        return tool('Workflow-Hygiene.py').failure_signature(raw)
    except ValueError:
        return 'no diagnostic output'


def register(intent, stage, status, raw, signature, build, evidence):
    h = tool('Workflow-Hygiene.py')
    plan = intent['plan']
    ref = dict(path=relative(evidence), sha256=sha(evidence))
    registry = h.load(ROOT, h.REGISTRY, dict(schema=1, entries={}, evidence_health={}))
    ident = h.record_failure(ROOT, dict(test=f"{plan['id']} {plan['title']}: {stage}", build=build or 'sources:' + intent['sourceDigest'], subsystem=plan['subsystem'],
                                        classification='Retained milestone runner failure', normalized_signature=f'{status}: {signature or last_line(raw)}',
                                        raw_signature=raw, evidence=ref), registry)
    h.save(ROOT, h.REGISTRY, registry)
    return ident


# ---------------------------------------------------------------- stages (each in its own process, started by Run-TestStages.py)

def headless_command(plan, out, s):
    h = plan['headless']
    dest = out / (s.get('continues') or s['name'])
    while 'continues' in s:  # follow a chain to the folder that the first stage created
        s = next(x for x in h['stages'] if x['name'] == s['continues'])
        dest = out / s['name']
    return [h['dotnet'], str(out / 'Build' / h['assembly']), str(ROOT), str(dest)], dest


def build_command(plan, out):
    h = plan['headless']
    return [h['dotnet'], 'build', str(ROOT / h['project']), '-c', 'Release', '-o', str(out / 'Build'), '-p:BaseIntermediateOutputPath=' + str(out / 'Obj') + '/',
            '-p:DefaultItemExcludes=**/obj/**', '-p:UseSharedCompilation=false', '-nodeReuse:false']


def headless_env(plan, out):
    """Without headless.packages (a project that references no package) NuGet gets an unused folder in this run. Its caches never go to the user profile."""
    nuget, packages = out / 'NuGet', plan['headless'].get('packages')
    return dict(os.environ, DOTNET_CLI_HOME=str(out / 'CliHome'), NUGET_PACKAGES=str(ROOT / packages if packages else nuget / 'Packages'),
                NUGET_HTTP_CACHE_PATH=str(nuget / 'Http'), NUGET_SCRATCH=str(nuget / 'Scratch'), NUGET_PLUGINS_CACHE_PATH=str(nuget / 'Plugins'),
                DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',
                DOTNET_CLI_TELEMETRY_OPTOUT='1', DOTNET_GENERATE_ASPNET_CERTIFICATE='false', MSBUILDDISABLENODEREUSE='1', DOTNET_ADD_GLOBAL_TOOLS_TO_PATH='false')


def fresh(path, begin):
    return path.is_file() and path.stat().st_mtime >= begin - 2  # file systems may round timestamps


def run_headless_build(intent, out, _, result):
    h, env = intent['plan']['headless'], headless_env(intent['plan'], out)
    version = owned('sdk', [h['dotnet'], '--version'], out / 'sdk', 30, env).strip()
    if version != h['sdkVersion']:
        raise Failure('FAIL_TOOLCHAIN', f"SDK {version!r} is not the planned {h['sdkVersion']!r}")
    if (out / 'Build').exists():
        raise Failure('FAIL_STALE_OUTPUT', 'Build folder existed before the build')
    begin = time.time()
    owned('build', build_command(intent['plan'], out), out / 'build', h['timeoutSeconds'], env)
    assembly = out / 'Build' / h['assembly']
    if not fresh(assembly, begin):
        raise Failure('FAIL_OUTPUT', f'Build reported success without a fresh {assembly.name}')
    result['build'] = sha(assembly)


def run_headless(intent, out, name, result):
    plan = intent['plan']
    s = next(x for x in plan['headless']['stages'] if 'headless-' + x['name'] == name)
    built = read(out / 'results/headless-build.json')
    command, dest = headless_command(plan, out, s)
    result['build'] = built['build']
    if built['status'] != 'PASS' or identity(relative(command[1])) != built['build']:
        raise Failure('FAIL_BINARY_CHANGED', 'Test binary is not the one that the build stage produced')
    if 'continues' not in s:
        dest.mkdir()
    try:
        result['stdout'] = owned(s['name'], command + [s['mode']], out / s['name'], s['timeoutSeconds'], headless_env(plan, out)).strip()[-2000:]
    finally:
        if identity(relative(command[1])) != built['build']:
            raise Failure('FAIL_BINARY_CHANGED', f"Test binary changed while {s['name']} ran")


def build_identity(name):
    """Accept only a complete guarded build of exactly the current Unity sources."""
    folder = FRONTEND / name
    e, pins = read(folder / 'execution.json'), read(folder / 'intent.json')
    editor = re.search(r'm_EditorVersion: (\S+)', text(ROOT / 'Ported Game/ProjectSettings/ProjectVersion.txt'))[1]
    exe, assembly = folder / 'Build/KamidoriPort.exe', folder / 'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll'
    problems = []
    if e['status'] != 'PASS' or e['violations']:
        problems.append(f"build status {e['status']}, violations {e['violations']}")
    problems += ['changed since the build: ' + x['path'] for x in pins['sources'] + pins['protected'] if identity(x['path']) != x['sha256']]
    built = {x['path'] for x in pins['sources']}
    raster, project = folder / 'Build' / RASTER_LIBRARY, ROOT / 'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll'
    if not raster.is_file() or not project.is_file() or sha(raster) != sha(project) or RASTER_MARK in raster.read_bytes():
        problems.append('raster library is not the shipped project library')
    problems += ['added after the build: ' + x for x in sorted(pinned_files(UNITY_SOURCES, 'unity') - built)]
    expected = ['result=Succeeded', 'editor=' + editor, 'target=' + str(exe)]
    if [os.path.normcase(x) for x in text(folder / 'build-success649.txt').splitlines()] != [os.path.normcase(x) for x in expected]:
        problems.append('Editor success marker missing or different')
    if not exe.is_file() or sha(exe) != e['executableSha256'] or not assembly.is_file() or sha(assembly) != e['assemblySha256']:
        problems.append('player binary differs from the recorded build')
    if problems:
        raise Failure('FAIL_BUILD_IDENTITY', f'Unity build {name} refused:\n' + '\n'.join(problems), f'Unity build {name}: {problems[0]}')
    return dict(name=name, assemblySha256=e['assemblySha256'], executableSha256=e['executableSha256'])


def run_unity_build(intent, out, _, result):
    name = intent['plan']['unity']['name']
    folder, begin = FRONTEND / name, time.time()
    try:
        owned('unity-build', PYTHON + [str(AUTOMATION / 'Build-CodexFieldDevelopment646.py'), name], out / 'unity-build', UNITY_BUILD_SECONDS)
    except Failure as f:
        # The guarded route classifies its own failure (license context, Editor, marker, output, pins, timeout).
        status = read(folder / 'execution.json')['status'] if f.status == 'FAIL_EXIT' and (folder / 'execution.json').is_file() else f.status
        raw = '\n'.join([f.raw] + [text(folder / x) for x in ('preflight.json', 'execution.json', 'build.log')])
        raise Failure(f.status if status == 'PASS' else status, raw)
    built = build_identity(name)
    if not fresh(folder / 'build-success649.txt', begin):
        raise Failure('FAIL_BUILD_MARKER', 'Editor success marker is older than this build')
    result.update(build=built['assemblySha256'], unityBuild=built)


def raster_folder(plan):
    return FRONTEND / f"TestRaster{plan['id']}{plan['run']}"  # short: the player cannot open files with 260 or more characters in their path


def long_paths(plan, build):
    return [str(f) for f in (raster_folder(plan) / x.relative_to(build) for x in build.rglob('*')) if len(str(f)) >= 260]


def tree(folder):
    return {x.relative_to(folder).as_posix(): sha(x) for x in sorted(folder.rglob('*')) if x.is_file()}


def raster_identity(plan):
    """The copied player must differ from the guarded build in exactly one file, the test library."""
    d, folder = test_library(plan), raster_folder(plan)
    a, b = tree(FRONTEND / plan['unity']['name'] / 'Build'), tree(folder / 'Build')
    different = sorted(x for x in set(a) | set(b) if a.get(x) != b.get(x))
    if different != [RASTER_LIBRARY] or b.get(RASTER_LIBRARY) != d['librarySha256']:
        raise Failure('FAIL_TEST_RASTER', f'The copied player must differ only in the test raster library; different files: {different}, library {b.get(RASTER_LIBRARY)}')
    return dict(label=RASTER_LABEL, shippedLibrary=False, variant=d['variant'], librarySha256=d['librarySha256'], replacedLibrarySha256=a[RASTER_LIBRARY], build=folder.name,
                copiedFiles=len(b), originalTreeSha256=hashlib.sha256(json.dumps(a).encode()).hexdigest(), copiedTreeSha256=hashlib.sha256(json.dumps(b).encode()).hexdigest())


def run_test_raster(intent, out, _, result):
    plan = intent['plan']
    d, folder, source = test_library(plan), raster_folder(plan), FRONTEND / plan['unity']['name']
    result.update(unityBuild=build_identity(plan['unity']['name']))
    if too_long := long_paths(plan, source):
        raise Failure('FAIL_TEST_RASTER', f'Copied paths have 260 or more characters: {too_long}')
    folder.mkdir()
    shutil.copytree(source / 'Build', folder / 'Build')
    for name in ('execution.json', 'intent.json'):  # evidence of the copied build, read by the reviewed player scripts
        shutil.copyfile(source / name, folder / name)
    shutil.copyfile(ROOT / d['library'], folder / 'Build' / RASTER_LIBRARY)
    result['raster'] = raster_identity(plan)
    result['build'] = f"{result['unityBuild']['assemblySha256']}+{d['librarySha256']}"
    create(folder / 'test-raster.json', dict(result['raster'], library=d, files=tree(folder / 'Build')))


def player_output(run):
    # With -logFile, Unity sends the standard output of its libraries to Player.log as well; stdout.log then holds only the lines before that.
    return text(run / 'stdout.log') + '\n' + text(run / 'Player.log')


def raster_report(raster, run):
    """What the library itself wrote during the run."""
    rows = re.findall(RASTER_LINE, player_output(run))
    presents = {code: int(count) for _, kind, code, count, _ in rows if kind == 'present'}  # reported at the first and every 100th call per result
    return dict(raster, reportedVariants=sorted({r[0] for r in rows}), devicesCreated=sum(r[1:3] == ('device', '00000000') for r in rows), presentResultsAtLeast=presents)


def label_problem(plan, result):
    """A result of a test-library run that does not say so is not accepted."""
    if result['stage'].split('-')[0] != 'player':
        return None
    r = result.get('raster') or {}
    return None if r.get('label') == RASTER_LABEL and r.get('shippedLibrary') is False and r.get('librarySha256') == plan['unity']['testRaster']['librarySha256'] else (
        f"{result['stage']}: result is not labelled {RASTER_LABEL!r}")


def player_command(plan, p):
    run, build = FRONTEND / p['name'], raster_folder(plan)
    if 'script' in p:
        return PYTHON + ['-S', str(ROOT / p['script']), build.name, p['name']] + p.get('scriptArgs', []), run
    place = lambda a: str(run / a[len('{run}/'):]) if a.startswith('{run}/') else a
    return [str(build / 'Build/KamidoriPort.exe')] + [place(a) for a in p['args']], run


def run_player(intent, out, name, result):
    plan = intent['plan']
    p = next(x for x in plan['players'] if 'player-' + x['name'] == name)
    built = build_identity(plan['unity']['name'])
    raster = result['raster'] = raster_identity(plan)
    result.update(build=f"{built['assemblySha256']}+{raster['librarySha256']}", unityBuild=built)
    command, run = player_command(plan, p)
    result['run'] = relative(run)
    failure = None
    try:
        if 'script' in p:
            with isolated(out / f'{name}.foreground.tsv', result) as desktop:  # the player that the script starts inherits the desktop
                owned(p['name'], command, out / name, p['timeoutSeconds'], desktop=desktop)
            # Test-TitleRestore940Modes.py also exits 0 for a reproduced stall, so the recorded status decides.
            e = read(run / 'execution.json')
            if not e['status'].startswith('PASS') or not e.get('ownedProcessRetired') or e.get('changedPins'):
                raise Failure('FAIL_SCRIPT_RESULT', json.dumps(e, indent=2), f"script recorded {e['status']}")
            late = text(run / 'Player.log')
            if 'Exception:' in late or 'Exception ' in late:  # the script judged an earlier state of the log
                raise Failure('FAIL_EXCEPTION', late)
            result['outcome'] = e.get('outcome')
        else:
            result['outcome'] = drive(intent, p, command, run, built, result)
        build_identity(plan['unity']['name'])
        raster_identity(plan)
    except Failure as f:
        failure = f
    result['raster'] = raster_report(raster, run)
    if not failure and (result['raster']['reportedVariants'] != [raster['variant']] or not result['raster']['devicesCreated']):
        failure = Failure('FAIL_RASTER_VARIANT', json.dumps(result['raster'], indent=2) + '\n' + player_output(run), 'the player did not report the planned test raster library')
    if run.is_dir():
        create(run / 'test-raster.json', result['raster'])
    if run.is_dir():  # failed runs keep their measured frames too
        try:
            costs = result['frameCosts'] = frame_costs(plan, p, run, out, result['build'])
            missing = [r['label'] for r in costs.get('rows', []) if r['status'] == 'UNMEASURED']
            if missing and not failure:
                failure = Failure('FAIL_FRAME_COSTS', f'planned frame costs were not exported: {missing}')
        except Exception:
            if not failure:
                raise
            failure.raw += '\nFrame cost ledgering also failed:\n' + traceback.format_exc()
    if failure:
        raise failure


def drive(intent, p, command, run, built, result):
    v, start, status, raw, outcome, process, cleanup, code, detail = p['verify'], time.monotonic(), 'FAIL_TIMEOUT', None, None, None, None, None, None
    run.mkdir(exist_ok=False)
    create(run / 'intent.json', dict(command=command, buildIdentity=built, scope=intent['scope'], capturePolicy=p['capturePolicy'], timeoutSeconds=p['timeoutSeconds'],
                                     milestone=intent['milestone'], verify=v, sources=intent['sources'], protected=intent['protected']))
    log = lambda: text(run / 'Player.log')
    pending = list(v.get('onMarker', []))
    try:
        with (run / 'stdout.log').open('xb') as so, (run / 'stderr.log').open('xb') as se, isolated(run / 'foreground.tsv', result) as desktop:
            try:
                process = desktop.start(command, ROOT, so, se, hidden=True)
                create(run / 'owned-process.json', dict(pid=process.pid, command=command, desktop=desktop.location))
                while time.monotonic() - start < p['timeoutSeconds']:
                    exited, seen = process.poll() is not None, log()  # exit first, so a final marker cannot be missed
                    for m in [m for m in pending if m['text'] in seen]:
                        (run / m['createDirectory']).mkdir(parents=True)
                        pending.remove(m)
                    if unexpected_exception(seen, v):
                        status = 'FAIL_EXCEPTION'
                        break
                    if v['complete'] in seen:
                        status = 'COMPLETE'
                        if v.get('expectExit', True):
                            try:
                                process.wait(timeout=v.get('exitGraceSeconds', 30))
                            except subprocess.TimeoutExpired:
                                status = 'FAIL_NO_EXIT'
                        break
                    if exited:
                        status = 'FAIL_EXIT'
                        break
                    time.sleep(.25)
                code = process.poll()
            finally:
                if process is not None and process.poll() is None:
                    cleanup = retire(process, run / 'owned-cleanup.log')
    except Failure as f:
        status, raw, detail = f.status, f.raw, f.signature
    except BaseException:
        status, raw = 'FAIL_RUNNER', traceback.format_exc()
    # Judge the final log: an exception or a bad exit after the completion marker still fails.
    if status == 'COMPLETE' and code:
        status = 'FAIL_EXIT'
    if status == 'COMPLETE':
        try:
            outcome = evaluate(log(), run, v)
            status = 'PASS'
        except BaseException:
            status, raw = 'FAIL_VERIFIER', traceback.format_exc()
    if cleanup and status != 'FAIL_FOREGROUND':
        status = 'FAIL_CLEANUP'
    changed = changed_pins(intent)
    if changed:
        status = 'FAIL_PIN_CHANGED'
    pictures = sorted(x.relative_to(run).as_posix() for x in run.rglob('*') if x.is_file() and x.suffix.lower() in IMAGES)
    if set(pictures) - set(v['images']):
        status = 'FAIL_CAPTURE_POLICY'
    create(run / 'execution.json', dict(status=status, seconds=time.monotonic() - start, exit=code, outcome=outcome, cleanupError=cleanup, changedPins=changed, frames=pictures,
                                        ownedProcessRetired=process is None or process.poll() is not None, foreground=result.get('foreground'), raster=result['raster'], scope=intent['scope']))
    if status != 'PASS':
        detail = {'FAIL_TIMEOUT': f"no completion marker within {p['timeoutSeconds']} s", 'FAIL_NO_EXIT': 'player did not exit after its completion marker',
                  'FAIL_EXIT': f'player exited with code {code}' + ('' if v['complete'] in log() else ' before its completion marker'), 'FAIL_CLEANUP': cleanup,
                  'FAIL_PIN_CHANGED': f'pinned files changed: {changed[:5]}', 'FAIL_CAPTURE_POLICY': f"unlisted images: {sorted(set(pictures) - set(v['images']))}"}.get(status, detail)
        raise Failure(status, '\n'.join(x for x in (detail, raw, log()) if x), detail or (last_line(raw) if raw else None))
    return outcome


def unexpected_exception(log, v):
    """Exception text that the plan does not name. Each planned text covers one line; Unity's own LogException frame is no second exception."""
    lines = log.splitlines()
    for x in v.get('expectExceptions', []):
        hit = next((i for i, line in enumerate(lines) if x in line), None)
        if hit is not None:
            del lines[hit]
    if v.get('expectExceptions'):
        lines = [line for line in lines if not re.match(r'\s*UnityEngine\.\w+:LogException ?\(', line)]
    return any('Exception:' in line or 'Exception ' in line for line in lines)


def evaluate(log, run, v):
    """Check a completed player's log and files against the plan. Reads only; returns the captured outcome."""
    def check(ok, message):
        if not ok:
            raise AssertionError(message)
    at, values = {'complete': log.find(v['complete'])}, {}
    check(at['complete'] >= 0, v['complete'])
    for m in v['markers']:
        if 'text' in m:
            at[m['id']], count = log.find(m['text']), log.count(m['text'])
        else:
            hits = list(re.finditer(m['pattern'], log))
            at[m['id']], count = hits[0].start() if hits else -1, len(hits)
            for key, x in (hits[0].groupdict() if hits else {}).items():
                values[key] = int(x) if re.fullmatch(r'-?\d+', x) else float(x) if re.fullmatch(r'-?\d+\.\d+', x) else x
        check(count, m.get('text') or m['pattern'])
        check(count == m.get('count', count), f"{m['id']}: seen {count} times, expected {m.get('count')}")
    check(not unexpected_exception(log, v), 'exception text in the final log')
    for x in v.get('expectExceptions', []):
        check(log.count(x) == 1, f'planned exception text seen {log.count(x)} times, expected 1: {x}')
    positions = [at[x] for x in v['order']]
    check(positions == sorted(positions), f"marker order {v['order']} seen at {positions}")
    for c in v.get('checks', []):
        check(holds(ast.parse(c, mode='eval').body, values), f'{c} is false for {values}')
    for f in v.get('files', []):
        path = run / f['path']
        if f.get('emptyDirectory'):
            check(path.is_dir() and not any(path.iterdir()), f"{f['path']} is not an empty directory")
            continue
        check(path.is_file(), f"{f['path']} is missing")
        check(path.stat().st_size == f.get('bytes', path.stat().st_size), f"{f['path']} has {path.stat().st_size} bytes, expected {f.get('bytes')}")
        check('sha256' not in f or sha(path) == values.get(f['sha256']), f"{f['path']} does not hash to the logged {f.get('sha256')}")
        for x in f.get('contains', []):
            check(x in text(path), f"{f['path']} lacks {x!r}")
    return values


COMPARE = {ast.Lt: operator.lt, ast.LtE: operator.le, ast.Gt: operator.gt, ast.GtE: operator.ge, ast.Eq: operator.eq, ast.NotEq: operator.ne}


def holds(node, values):
    """Comparisons of captured values, for example "frames == cutoff + 1". Nothing else is evaluated."""
    def value(n):
        if isinstance(n, ast.Constant):
            return n.value
        if isinstance(n, ast.Name):
            return values[n.id]
        if isinstance(n, ast.BinOp) and isinstance(n.op, (ast.Add, ast.Sub)):
            return value(n.left) + value(n.right) if isinstance(n.op, ast.Add) else value(n.left) - value(n.right)
        raise ValueError('Unsupported check: ' + ast.unparse(node))
    if not isinstance(node, ast.Compare):
        raise ValueError('Unsupported check: ' + ast.unparse(node))
    items = [value(n) for n in [node.left] + node.comparators]
    return all(COMPARE[type(op)](a, b) for op, a, b in zip(node.ops, items, items[1:]))


def frame_costs(plan, p, run, out, build):
    """Retain every exported frame/pass cost in the frame budget ledger, also for failed runs. Unmeasured stays unmeasured, never zero."""
    costs = p.get('frameCosts')
    if not costs:
        return dict(status='OMITTED', reason=p['frameCostsOmitted'])
    ledger_path = ROOT / 'Doc/FrameBudgetLedger.json'
    ledger, h = read(ledger_path), tool('Workflow-Hygiene.py')
    registry = h.load(ROOT, h.REGISTRY, dict(schema=1, entries={}, evidence_health={}))
    target, gate = ledger['targetMs'], ledger['hardGateMs']
    folder = out / 'FrameCosts' / p['name']
    folder.mkdir(parents=True)
    rows, log = [], text(run / 'Player.log')

    def add(label, samples, scope, evidence, active, partial=0, count=None):
        scope = NOT_TIMING + scope
        count = len(samples) if count is None else count
        slow, above = [s for s in samples if s['ms'] > target], sum(s['ms'] >= gate for s in samples)
        maximum = max((s['ms'] for s in samples), default=None)
        path, title = folder / (label + '.json'), f"Milestone {plan['id']} {p['name']} {label}"
        create(path, dict(count=count, exportedCount=len(samples), slow=slow, aboveGate=above, maximumObservedMs=maximum, partial=partial, scope=scope,
                          evidence=[dict(path=relative(x), sha256=sha(x)) for x in evidence]))
        if any(e['title'] == title for e in ledger['entries']):
            raise Failure('FAIL_LEDGER', 'Frame budget entry already exists: ' + title)
        entry = dict(id='FB-' + str(max((int(e['id'].split('-')[1]) for e in ledger['entries']), default=0) + 1).zfill(3), status='open', title=title, match=dict(driver=title), where=scope,
                     likelyCause='Observed cost; attribution not established. Intervals of a failed run are incomplete, never accepted as fast frames.',
                     likelySolution='Attribute before optimizing. Closes no earlier performance failure and accepts no native, whole-corpus, 2 s or C3 gate.', failureIds=[],
                     observations=[dict(run=relative(path), ms=maximum, note=json.dumps(dict(count=count, slow=len(slow), aboveGate=above, partial=partial)))])
        if above or partial:
            raw = f'{title}: slow={len(slow)}, aboveGate={above}, maximum={maximum}, partial={partial}, active={active}'
            failure = folder / (label + '-failure.json')
            create(failure, dict(raw=raw, scope=scope))
            entry['failureIds'].append(h.record_failure(ROOT, dict(test=title, build=build, subsystem='performance', normalized_signature=raw, raw_signature=raw,
                classification='Retained active hard interval failure' if active else 'Retained setup/private cost or incomplete measurement',
                evidence=dict(path=relative(failure), sha256=sha(failure))), registry))
        ledger['entries'].append(entry)
        rows.append(dict(label=label, id=entry['id'], status='LEDGERED', count=count, slow=len(slow), aboveGate=above, partial=partial, maximumObservedMs=maximum, active=active))

    def unmeasured(label, reason):
        create(folder / (label + '-unmeasured.json'), dict(status='UNMEASURED', reason=reason))
        rows.append(dict(label=label, status='UNMEASURED', reason=reason))

    for c in costs.get('logs', []):
        samples = [dict(m.groupdict(), ms=float(m['ms'])) for m in re.finditer(c['pattern'], log)]
        total = re.search(c['total'], log) if 'total' in c else None
        if not samples or ('total' in c and (not total or len(samples) < min(FIRST_EXPORTS, int(total['count'])))):
            unmeasured(c['label'], 'No complete cost export in Player.log')
        else:
            add(c['label'], samples, c['scope'], [run / 'Player.log'], False, count=int(total['count']) if total else None)
    for j in costs.get('journals', []):
        if not (run / j['file']).is_file():
            unmeasured(j['label'], 'Journal not written: ' + j['file'])
            continue
        samples, partial = [], 0
        with (run / j['file']).open(encoding='utf-8-sig', newline='') as f:
            for ordinal, row in enumerate(csv.DictReader(f, delimiter='\t'), 1):
                try:
                    values = [float(row[k]) for k in ('intervalMs', 'updateMs', 'vmMs', 'presentMs')]
                    if not all(map(math.isfinite, values)) or not row['frameGate']:
                        raise ValueError
                except (KeyError, ValueError, TypeError):
                    partial += 1
                    continue
                private = j.get('private') and all(row[k] == x for k, x in j['private'].items())
                ordinary = not private and ('ordinaryNames' not in j or row['name'] in j['ordinaryNames'])
                samples.append(dict(frame=ordinal, ms=max(values[:2]), values=values, source=row['name'], offset=row['offset'], label=row['stopLabel'], frameGate=row['frameGate'],
                                    phase='private' if private else 'ordinary' if ordinary else 'other'))
        add(j['label'], samples, j['scope'], [run / j['file']], j['active'], partial)
        ordinary = [s for s in samples if s['phase'] == 'ordinary']
        create(folder / (j['label'] + '-ordinary-summary.json'), dict(count=len(ordinary), aboveGate=sum(s['ms'] >= gate for s in ordinary),
               maximumMs=max((s['ms'] for s in ordinary), default=None), slow=[s for s in ordinary if s['ms'] > target], privateRows=sum(s['phase'] == 'private' for s in samples)))
    h.save(ROOT, h.REGISTRY, registry)
    replace(ledger_path, ledger)
    owned('render', PYTHON + [str(AUTOMATION / 'Frame-Budget-Ledger.py'), 'render'], folder / 'render', 60)
    return dict(status='LEDGERED', rows=rows)


STAGES = {'headless-build': run_headless_build, 'headless': run_headless, 'unity-build': run_unity_build, 'test-raster': run_test_raster, 'player': run_player}


def work(out, name, intent_sha):
    """One stage: pins before, one run, pins after, retained result."""
    out = Path(out)
    if sha(out / 'intent.json') != intent_sha:
        raise SystemExit('Milestone intent changed after the plan was accepted')
    intent = read(out / 'intent.json')
    stage = next(s for s in intent['stages'] if s['name'] == name)
    result, start, failure = dict(stage=name, status='PASS', build=None), time.monotonic(), None
    try:
        changed = changed_pins(intent)
        if changed:
            raise Failure('FAIL_PIN_CHANGED', 'Pinned files changed before launch:\n' + '\n'.join(changed), f'changed before {name}: {changed[:5]}')
        STAGES[stage['kind']](intent, out, name, result)
    except Failure as f:
        failure = f
    except BaseException:
        failure = Failure('FAIL_RUNNER', traceback.format_exc())
    changed = changed_pins(intent)
    if changed and not (failure and failure.status == 'FAIL_PIN_CHANGED'):
        failure = Failure('FAIL_PIN_CHANGED', 'Pinned files changed during the stage:\n' + '\n'.join(changed) + ('\n' + failure.raw if failure else ''),
                          f'changed during {name}: {changed[:5]}')
    if failure:
        fail(intent, out, name, result, failure)
    create(out / f'results/{name}.json', dict(result, seconds=round(time.monotonic() - start, 1)))
    print(json.dumps({k: result[k] for k in result if k != 'frameCosts'}), flush=True)
    return 0 if result['status'] == 'PASS' else 1


def fail(intent, out, name, result, failure):
    path = out / f'results/{name}-failure.json'
    signature = failure.signature or last_line(failure.raw)
    create(path, dict(status=failure.status, signature=signature, raw=failure.raw))
    result.update(status=failure.status, signature=signature, failure=relative(path))
    # A reviewed script registers its own failure; do not count that occurrence twice.
    h, run = tool('Workflow-Hygiene.py'), result.get('run')
    owners = (h.load(ROOT, h.REGISTRY, {}) or {}).get('occurrence_owners', {})
    for own in ('failure.json', 'execution.json') if run else ():
        ident = identity(f'{run}/{own}')
        if ident and h.key([f'{run}/{own}', ident]) in owners:
            result['failureId'] = owners[h.key([f'{run}/{own}', ident])]
            return
    try:
        result['failureId'] = register(intent, name, failure.status, failure.raw, signature, result.get('build'), path)
    except Exception as e:
        result['registryError'] = repr(e)


# ---------------------------------------------------------------- orchestration

def prepare(path):
    plan, path, stages = load_plan(path)
    out = ROOT / f"Tools/Artifacts/Save{plan['id']}/{plan['run']}"
    folders = [out] + [FRONTEND / p['name'] for p in plan.get('players', [])]
    if 'unity' in plan and not plan['unity'].get('reuse'):
        folders.append(FRONTEND / plan['unity']['name'])
    if 'testRaster' in plan.get('unity', {}):
        folders.append(raster_folder(plan))
        test_library(plan)
    existing = [relative(f) for f in folders if f.exists()]
    need(not existing, f'Use fresh output names; evidence is never overwritten: {existing}')
    need(len(set(folders)) == len(folders), 'Two runs share one output folder')
    sources, protected = resolve(plan, path)
    names, markers, warnings = [x['path'] for x in sources], {}, []
    for p in plan.get('players', []):
        markers[p['name']], w = preflight(p, names)
        warnings += w
    if plan.get('unity', {}).get('reuse'):
        try:
            build_identity(plan['unity']['name'])
        except (Failure, OSError) as e:
            raise Refused(getattr(e, 'raw', None) or f'Reused Unity build is incomplete: {e}')
        if 'testRaster' in plan['unity']:
            too_long = long_paths(plan, FRONTEND / plan['unity']['name'])
            need(not too_long, f'Choose a shorter run name; the player cannot open copied files with 260 or more characters in their path: {too_long[:3]}')
    if plan.get('headless', {}).get('packages') and not (ROOT / plan['headless']['packages']).is_dir():
        warnings.append(f"NuGet package cache {plan['headless']['packages']} is missing; the build would restore packages again")
    commands = {}
    for s in stages:
        kind, short = s['kind'], s['name'].split('-', 1)[1]
        if kind == 'headless':
            h = next(x for x in plan['headless']['stages'] if x['name'] == short)
            commands[s['name']] = headless_command(plan, out, h)[0] + [h['mode']]
        elif kind == 'headless-build':
            commands[s['name']] = build_command(plan, out)
        elif kind == 'test-raster':
            commands[s['name']] = ['copy', relative(FRONTEND / plan['unity']['name'] / 'Build'), relative(raster_folder(plan) / 'Build'), 'replace only', RASTER_LIBRARY]
        elif kind == 'unity-build':
            commands[s['name']] = PYTHON + [str(AUTOMATION / 'Build-CodexFieldDevelopment646.py'), plan['unity']['name']]
        else:
            commands[s['name']] = player_command(plan, next(x for x in plan['players'] if x['name'] == short))[0]
    digest = hashlib.sha256(json.dumps(sources, sort_keys=True).encode()).hexdigest()
    return out, dict(milestone=f"{plan['id']}-{plan['run']} {plan['title']}", scope=plan['scope'], output=relative(out), planPath=relative(path), planSha256=sha(path),
                     stages=stages, commands=commands, markerPreflight=markers, warnings=warnings, sourceDigest=digest, plan=plan, sources=sources, protected=protected)


def run(path):
    out, intent = prepare(path)
    out.mkdir(parents=True, exist_ok=False)
    (out / 'results').mkdir()
    for x in intent['sources']:
        dest = out / 'Sources' / x['path']
        dest.parent.mkdir(parents=True, exist_ok=True)
        dest.write_bytes((ROOT / x['path']).read_bytes())
    create(out / 'intent.json', intent)
    intent_sha = sha(out / 'intent.json')
    create(out / 'stage-plan.json', dict(milestone=intent['milestone'], changed=intent['plan']['changed'], stopOnFailure=True, stages=[
        dict(name=s['name'], command=PYTHON + [str(Path(__file__).resolve()), '--stage', str(out), s['name'], intent_sha], reason=s['reason'], reaches=s['reaches'],
             timeoutSeconds=s['timeoutSeconds'] + STAGE_MARGIN_SECONDS) for s in intent['stages']]))
    print(f"{intent['milestone']}: {len(intent['stages'])} stages, {len(intent['sources'])} sources, {len(intent['protected'])} protected -> {intent['output']}", flush=True)
    start = time.monotonic()
    code = subprocess.run(PYTHON + [str(AUTOMATION / 'Run-TestStages.py'), str(out / 'stage-plan.json'), str(out / 'Stages')], cwd=ROOT).returncode
    results = []
    for s in intent['stages']:
        path = out / f"results/{s['name']}.json"
        if path.is_file():
            results.append(read(path))
        elif results and results[-1]['status'] != 'PASS':
            results.append(dict(stage=s['name'], status='NOT_RUN'))
        else:  # the stage process died or was timed out before it could record anything
            result = dict(stage=s['name'], build=None)
            fail(intent, out, s['name'], result, Failure('FAIL_NO_RESULT', f"{s['name']} left no result\n" + text(out / f"Stages/{s['name']}.log")))
            results.append(result)
    for r in results:
        problem = r['status'] == 'PASS' and label_problem(intent['plan'], r)
        if problem:
            fail(intent, out, r['stage'], r, Failure('FAIL_LABEL', problem, 'test raster run without its label'))
    changed = changed_pins(intent)
    status = 'PASS' if code == 0 and not changed and all(r['status'] == 'PASS' for r in results) else 'FAIL'
    pending = [dict(stage=p['name'], status='PENDING', reason=p['reason']) for p in intent['plan'].get('pending', [])]
    if pending and status == 'PASS':
        status = 'INCOMPLETE'
    label = dict(raster=RASTER_LABEL) if 'testRaster' in intent['plan'].get('unity', {}) else {}
    create(out / 'execution.json', dict(status=status, **label, milestone=intent['milestone'], scope=intent['scope'], seconds=round(time.monotonic() - start, 1), stageRunnerExit=code,
                                        changedPins=changed, sourcePinsStable=not changed, stages=results, pending=pending, warnings=intent['warnings']))
    for r in results:
        if r.get('failure'):
            raw = read(ROOT / r['failure'])['raw']
            print(f"\nFAILED {r['stage']}: {r['status']}: {r['signature']}\nregistry {r.get('failureId') or r.get('registryError')}; complete diagnostic: {r['failure']}")
            if not r['stage'].startswith('player-') and len(raw) <= 20000:
                print(raw)
            else:
                print('Read that file completely before accepting this report.')
    print(json.dumps(dict(status=status, **label, pending=[p['stage'] for p in pending], artifacts=intent['output'], changedPins=changed)))
    return 0 if status == 'PASS' else 1


def main(argv):
    for stream in (sys.stdout, sys.stderr):
        stream.reconfigure(encoding='utf-8', errors='backslashreplace')  # a cp932 console must not turn a report into a failure
    if argv[:1] == ['--stage'] and len(argv) == 4:
        return work(*argv[1:])
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument('plan')
    parser.add_argument('--dry-run', action='store_true', help='validate, resolve pins and check markers; launch and write nothing')
    a = parser.parse_args(argv)
    try:
        if not a.dry_run:
            return run(a.plan)
        intent = prepare(a.plan)[1]
    except Refused as e:
        print(f'REFUSED (nothing launched): {e}')
        return 2
    print(json.dumps({k: v for k, v in intent.items() if k not in ('plan', 'sources', 'protected')} | dict(sources=len(intent['sources']), protected=len(intent['protected'])),
                     indent=2, ensure_ascii=False))
    print('DRY RUN OK: nothing launched or written')
    return 0


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))
