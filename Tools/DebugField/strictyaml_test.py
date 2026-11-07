"""669: strict YAML subset reader acceptance (accepted tree and every refusal class)."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parent))
from strictyaml import parse, ConfigError

ok = parse('# comment\nversion: 1\nmap:\n  size: max   # trailing comment\n  background: "random"\nparty:\n  - all\n  - max-level\nflag: true\n')
assert ok == {'version': 1, 'map': {'size': 'max', 'background': 'random'}, 'party': ['all', 'max-level'], 'flag': True}, ok
refused = {
    'tab': 'a:\n\tb: 1\n', 'flow': 'a: {b: 1}\n', 'flowlist': 'a: [1, 2]\n', 'anchor': 'a: &x 1\n', 'alias': 'a: *x\n',
    'tag': 'a: !!str 1\n', 'multidoc': 'a: 1\n---\nb: 2\n', 'duplicate': 'a: 1\na: 2\n', 'oddindent': 'a:\n   b: 1\n',
    'novalue': 'a:\nb: 1\n', 'nospace': 'a:1\n', 'block': 'a: |\n  text\n', 'nested-list': 'a:\n  -\n    b: 1\n',
    'badkey': '1a: 2\n', 'mapping-in-value': 'a: b: c\n', 'indent-start': '  a: 1\n', 'mixed': 'a:\n  - 1\n  b: 2\n',
}
for name, text in refused.items():
    try:
        parse(text)
    except ConfigError:
        continue
    raise SystemExit('FAIL not refused: ' + name)
print('PASS strictyaml', 1 + len(refused), 'cases')
