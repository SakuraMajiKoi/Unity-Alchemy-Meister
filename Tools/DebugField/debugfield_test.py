"""669B generator acceptance: unknown keys/values refused, `random` draws only from known values (and only backgrounds of the
chosen size), seeds reproduce, and two builds with the same seed are byte-identical.

Usage: python -I -S Tools/DebugField/debugfield_test.py <fresh artifact dir>
"""
import sys, copy, json
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parent))
import debugfield, strictyaml

out = Path(sys.argv[1])
out.mkdir(parents=True, exist_ok=False)
config = Path(__file__).with_name('debugfield.yaml')
base = strictyaml.parse(config.read_text(encoding='utf-8'))
checks = []


def refused(tree, why):
    try:
        debugfield.validate(tree)
    except debugfield.Refused as e:
        checks.append(why)
        return str(e)
    raise SystemExit('FAIL not refused: ' + why)


debugfield.validate(copy.deepcopy(base)); checks.append('shipped config accepted')
t = copy.deepcopy(base); t['map']['background'] = 'sea'
assert 'unknown value' in refused(t, 'unknown background refused (sea)')
t = copy.deepcopy(base); t['party']['level'] = 120; refused(t, 'level outside the known values refused')
t = copy.deepcopy(base); t['map']['gate'] = 'center'; refused(t, 'gate without placement evidence refused (center)')
t = copy.deepcopy(base); t['map']['colour'] = 'red'; refused(t, 'unknown key refused')
t = copy.deepcopy(base); del t['items']; refused(t, 'missing key refused')
t = copy.deepcopy(base); t['version'] = 2; refused(t, 'unknown version refused')
t = copy.deepcopy(base); t['seed'] = -1; refused(t, 'negative seed refused')
t = copy.deepcopy(base); t['map'] = 'max'; refused(t, 'section replaced by scalar refused')
t = copy.deepcopy(base); t['map']['gate'] = True; refused(t, 'boolean where a choice is expected refused')
# Test-only registry entries: a second max-size background and one of another size.
debugfield.BACKGROUNDS.update({'test-max': ('t', 't', 'max', 35), 'test-small': ('t', 't', 'small', 1)})
t = copy.deepcopy(base); t['map']['background'] = 'test-small'
assert 'for map.size' in refused(t, 'background of another size refused')
picks = set()
for seed in range(40):
    r, choices = debugfield.resolve(copy.deepcopy(base), seed)
    assert r['map']['background'] in ('stage-035', 'test-max'), r
    picks.add(r['map']['background'])
    assert debugfield.resolve(copy.deepcopy(base), seed) == (r, choices), 'seed reproducibility'
assert picks == {'stage-035', 'test-max'}; checks.append('random draws only known backgrounds of the chosen size; seeds reproduce')
for k in ('test-max', 'test-small'):
    del debugfield.BACKGROUNDS[k]
try:
    debugfield.main(['--config', str(config), '--bogus'])
    raise SystemExit('FAIL unknown argument accepted')
except debugfield.Refused:
    checks.append('unknown command-line argument refused')
try:
    debugfield.main(['--config', str(config), '--set', 'map.background=sea', '--check-only'])
    raise SystemExit('FAIL --set unknown value accepted')
except debugfield.Refused:
    checks.append('--set with an unknown value refused')
for name in ('a', 'b'):
    assert debugfield.main(['--config', str(config), '--seed', '7', '--out', str(out / name)]) == 0
ma, mb = (json.loads((out / n / 'manifest.json').read_text(encoding='utf-8')) for n in ('a', 'b'))
assert ma['outputs'] == mb['outputs'] and ma['resolved'] == mb['resolved'], 'same seed must build identical bytes'
checks.append('two builds with seed 7 are byte-identical (%d files)' % len(ma['outputs']))
try:
    debugfield.main(['--config', str(config), '--seed', '7', '--out', str(out / 'a')])
    raise SystemExit('FAIL existing output directory accepted')
except debugfield.Refused:
    checks.append('existing output directory refused')
(out / 'result.json').write_text(json.dumps(dict(status='PASS', checks=checks), indent=2), encoding='utf-8')
print('PASS debugfield', len(checks), 'checks')
