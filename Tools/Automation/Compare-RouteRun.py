"""Compare a development route run with a reference run of the same route (semantics-preservation check for refactors and speedups).

Every file present in both directories must be byte-identical, except:
  - wall-clock files (frame budgets, preparation timing, opening movie journal, title menu fade samples), never compared;
  - route records whose battle-time values carry the live movie timing: they may differ only on the classified paths below,
    and the 523 stop sequence only by pass boundaries inside BTL's battle-movie wait region (0xEE58..0xF498).
Classification source: NativeBattle528Acceptance2 (two repeats of one binary) and Doc/DevelopmentTestWorkflow.md section 7.

Usage: python Tools/Automation/Compare-RouteRun.py <reference-dir> <candidate-dir>
Exit 0 when equivalent; 1 with every unexplained difference listed. Writes nothing.
"""
import difflib, json, os, re, sys

WALL_CLOCK = {'native-opening360-frame-budget.json', 'native-opening360-modal.json', 'native-opening360-movie-journal.bin', 'native-opening361-frame-budget.json',
              'native-opening361-op.json', 'native-title364-frame-budget.json', 'native-title364-menu.json', 'native-scenario506-preparation-timing.json',
              'battle-movie-preparation-timing.json', 'run.json', 'stdout.log', 'stderr.log', 'exit.txt',
              # bookkeeping written into a run directory after it finished (comparison records, failure-registry events), not route output (failure 633402c6)
              'equivalence-vs-534.txt', 'equivalence-vs-535.txt', 'equivalence-vs-536.txt', 'failure-event.json'}
# Every comparison record a publish step writes into a finished run directory (equivalence-vs-<milestone>.txt), not only the milestones listed above (539).
BOOKKEEPING = re.compile(r'equivalence-vs-[0-9A-Za-z]+\.txt')
LIVE = {
    'field-turns527.json': [r'\.clockObservations', r'\.clockPurposes(\..*)?', r'\.battleSamples.*', r'\.fieldReturn\.(n|afterBattle)', r'\.rewardDismissals\[\d+\]\[\d+\]\.n'],
    'native-gamestart506-scenario.json': [r'\.ownerRuns\[\d+\]\.count'],
    'native-gamestart523-select.json': [r'\.afterLoad\.instructions', r'\.afterLoad\.msgClicks\[\d+\]\.n', r'\.afterLoad\.msgWaits\[\d+\]\.n', r'\.afterLoad\.stops.*', r'\.ownerRuns\[\d+\]\.count'],
    'native-gamestart502-hover.json': [r'\.gsTrace#len'],
    'field-keys526-early.json': [r'\.traceCount'],
}
# Trace accounting (verified on NativeBattle528Acceptance2: ownerRuns sum == gsTrace length == traceCount; afterLoad.instructions moves by the same delta):
# ownerRuns may change only the count of BTL runs starting at 0xEE58 (the movie-poll region); every other run is compared slice by slice in the full trace.
VARIABLE_RUN = ('BTL.BIN', 0xEE58)
# BTL's battle-movie wait region: from the variable run start (0xEE58) through the movie-poll loop end (0xF498): the 0xD3/0xD4/0xD5 timed-branch wait
# (0xD5@0xF288) and the poll loop (sleep@0xF478 / wait completion@0xF484). Where a pass stops inside it depends on the live movie timing (NativeMovieStack529Explore1);
# instruction-level identity is proven separately by the trace-run check.
LOOP_REGION = ('BTL.BIN', 0xEE58, 0xF498)
def in_loop_region(stop):
    return stop[0] == LOOP_REGION[0] and stop[2] is not None and LOOP_REGION[1] <= stop[2] <= LOOP_REGION[2]


def load(path):
    with open(path, encoding='utf-8-sig') as f:
        return json.load(f)


def paths(x, y, p=''):
    if type(x) != type(y):
        yield p; return
    if isinstance(x, dict):
        for k in sorted(set(x) | set(y)):
            if x.get(k) != y.get(k):
                yield from paths(x.get(k), y.get(k), p + '.' + k)
    elif isinstance(x, list):
        if len(x) != len(y):
            yield p + '#len'; return
        for i, (u, v) in enumerate(zip(x, y)):
            if u != v:
                yield from paths(u, v, p + f'[{i}]')
    elif x != y:
        yield p


def traceProblems(ref, cand, problems, notes):
    files = ('native-gamestart506-scenario.json', 'native-gamestart502-hover.json', 'field-keys526-early.json', 'native-gamestart523-select.json')
    if not all(os.path.exists(os.path.join(d, f)) for d in (ref, cand) for f in files):
        return
    ra, rb = (load(os.path.join(d, files[0]))['ownerRuns'] for d in (ref, cand))
    if len(ra) != len(rb):
        problems.append('ownerRuns: run count differs'); return
    ta, tb = (load(os.path.join(d, files[1]))['gsTrace'] for d in (ref, cand))
    pa = pb = 0; delta = 0
    for x, y in zip(ra, rb):
        if {k: v for k, v in x.items() if k != 'count'} != {k: v for k, v in y.items() if k != 'count'}:
            problems.append(f'ownerRuns entry differs: {x} / {y}'); return
        if x['count'] == y['count']:
            if ta[pa:pa + x['count']] != tb[pb:pb + y['count']]:
                problems.append(f"trace slice differs in run {x['script']}@{x['first']}"); return
        elif (x['script'], x['first']) != VARIABLE_RUN:
            problems.append(f"ownerRuns count differs outside the movie-poll region: {x} / {y}"); return
        delta += y['count'] - x['count']; pa += x['count']; pb += y['count']
    if pa != len(ta) or pb != len(tb):
        problems.append('ownerRuns do not cover gsTrace'); return
    ea, eb = (load(os.path.join(d, files[2]))['traceCount'] for d in (ref, cand))
    ia, ib = (load(os.path.join(d, files[3]))['afterLoad']['instructions'] for d in (ref, cand))
    if eb - ea != delta or ib - ia != delta:
        problems.append(f'trace length deltas disagree: runs {delta}, traceCount {eb - ea}, afterLoad {ib - ia}')
    notes.append(f'trace: every fixed run identical; movie-poll runs changed the trace by {delta} instructions')


def main():
    ref, cand = sys.argv[1], sys.argv[2]
    problems, notes = [], []
    names = sorted(set(os.listdir(ref)) & set(os.listdir(cand)))
    for only, d in ((set(os.listdir(ref)) - set(os.listdir(cand)), 'reference'), (set(os.listdir(cand)) - set(os.listdir(ref)), 'candidate')):
        for n in sorted(n for n in only - WALL_CLOCK if not BOOKKEEPING.fullmatch(n)):
            if os.path.isfile(os.path.join(ref if d == 'reference' else cand, n)):
                problems.append(f'only in {d}: {n}')
    for n in names:
        a, b = os.path.join(ref, n), os.path.join(cand, n)
        if not os.path.isfile(a) or n in WALL_CLOCK or BOOKKEEPING.fullmatch(n):
            continue
        if open(a, 'rb').read() == open(b, 'rb').read():
            continue
        if n not in LIVE:
            problems.append(f'differs: {n}'); continue
        diffs = list(paths(load(a), load(b)))
        bad = [q for q in diffs if not any(re.fullmatch(r, q) for r in LIVE[n])]
        problems += [f'{n}: {q}' for q in bad[:20]]
        notes.append(f'{n}: {len(diffs)} live-timing paths')
        if n == 'native-gamestart523-select.json':
            S = lambda d: [(x.get('ActiveScriptName'), x.get('StopLabel'), x.get('StopByteOffset')) for x in d['afterLoad']['stops']]
            sa, sb = S(load(a)), S(load(b))
            for op, i1, i2, j1, j2 in difflib.SequenceMatcher(a=sa, b=sb, autojunk=False).get_opcodes():
                if op != 'equal' and not all(in_loop_region(x) for x in sa[i1:i2] + sb[j1:j2]):
                    problems.append(f'{n}: stop sequence {op} {sa[i1:i2][:3]} / {sb[j1:j2][:3]}')
    traceProblems(ref, cand, problems, notes)
    for x in notes:
        print('note', x)
    if problems:
        print('NOT EQUIVALENT'); [print(' ', x) for x in problems]; return 1
    print(f'EQUIVALENT ({len(names)} common files)'); return 0


if __name__ == '__main__':
    sys.exit(main())
