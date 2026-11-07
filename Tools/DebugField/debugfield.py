"""Generated Debug Field Map — generator (Doc/DebugFieldGenerator.md).

Usage:
  python -I -S Tools/DebugField/debugfield.py --config <yaml> [--set key.path=value ...] [--seed N] --out <fresh dir> [--check-only]

Pipeline: strict YAML -> schema validation (unknown keys/values refused) -> `random` resolved from the KNOWN values with a seed
-> resolved spec + manifest -> (milestone 1) generated scripts -> append namespace + DEBUGMAP override in <out>/Append, <out>/Mods.

Every option value comes from SCHEMA below. A value is offered only with evidence (authored data, native evidence or a labelled
generator choice); options whose evidence is still open are absent, so `random` can never pick them and naming them is refused.
"""
import sys, json, random, hashlib, argparse
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parent))
import strictyaml

# Option registry: name -> (description, evidence). Only evidenced options are listed.
SIZES = {
    'max': ('25x25 map units, the largest authored map', 'MPINIT labyrinth 2 floor 35 (stage 35) writes G[4287]=25, G[4288]=25; no authored map is larger (base and APPEND01..03)'),
}
# A background is an authored template stage: its MPINIT grid, SETMAPTEX texture IDs and objective texts are copied unchanged
# (Doc/DebugFieldGenerator.md R1). Each entry: (description, evidence, size key, template stage id).
BACKGROUNDS = {
    'stage-035': ('labyrinth 2 floor 35 (stage 35) map and textures', 'base STINIT/MPINIT/STINIT2 blocks of stage 35; the only 25x25 map', 'max', 35),
}
GATES = {
    'template': ('the template stage\'s first Deployment Gate row (kind 2..4), unchanged', 'authored STINIT object row of the template stage'),
}
PARTY_UNITS = {'all': ('every unit with a unit-table entry', 'DEBUGMAP recipe: UNITECH for i<100 where G[2B10BC][i][17] != 0')}
PARTY_LEVEL = {
    'template': ('the template level UNITECH gives without a target (authored DEBUGMAP behaviour)', 'DEBUGMAP leaves the target G[2D2832] unset'),
    'max': ('each unit recruited at its own natural level cap G[2BDFC4][t] (99 for most, 50/55/60 for four templates)',
            'EBINIT cap writes; ADDEXP levels only below the cap; UNITECH target-level growth path'),
}
PARTY_STATS = {
    'natural': ('stats as UNITECH grows them', 'UNITECH growth path'),
    'max': ('every stat at its growth cap: G[64C8D][t][c] when non-zero, else G[2A2DA7][0][c] (100, HP 500)',
            'ADDEXP growth clamp; INIT2 default caps; debug write, never above the cap'),
}
ITEMS = {'all': ('every named item', 'DEBUGMAP recipe: ADDITEM 500 when G[2DD428][i] > 1, else 1')}
ENEMIES = {
    'dormant': ("the template's spawn records with a zero difficulty mask: nothing is placed or reinforced, events may still spawn them (ADDEN)",
                'FIELD 0x4ACB record admission check-bit(G1409D2[r], G320B); ADDEN takes the record directly (671I)'),
    'none': ('no enemy records and no Monster Portals', 'base STINIT clears the record storage; nothing is written'),
    'template': ("the template stage's spawn records verbatim (placed enemies and portal reinforcements) with the Monster Portals they own",
                 'authored STINIT record banks 14095A..140CBF; owner column 140996 (StageSpawnRecordSchema.md)'),
}
OBJECTS = {
    'base': ('Home Base, the first Deployment Gate and the Monster Portals the kept spawn records own', 'milestone 1/669E rule'),
    'tour': ('every template object row at its authored slot plus the 671E tour (white/red Feather, Harvest, Excavation, Eu Card, Spikes on the corridor y=6)',
             'build.TOUR: column values copied from authored stage 4/19 rows; slots and cells are a labelled generator choice'),
}
WITHDRAW = {
    'native': ('withdraw stays as authored (disabled on a never-cleared stage)', 'FIELD 0x10318 quit disable rule'),
    'title': ('withdraw (quit entry 21) awards the gathered drops (DIG) and returns to the title; every stage end of this layer returns to the title '
              '(victory after STAGECLEAR and DIG; a defeat skips the native game over)',
              'G537F8=1 (authored scenario-stage exit flag, quit 0xAC48); $4$STAGECLOSE (row 5, FIELD 0xC77D): STAGECLEAR on victory, DIG, native 0x009 '
              'engine reset (667) (Doc/DebugFieldGenerator.md 671M)'),
}
STAGEROUND = {
    'none': ('no per-turn map script', 'no namespace-4 STAGEROUND row'),
    'earth-erosion': ('the APPEND03 labyrinth-36 per-turn rule: Earth resistance rank below 8 costs 70 HP, 30 SP and 30 FS each player phase',
                      '$3$STAGEROUND words 0xADC..0xE3E copied unchanged; FIELD STAGEROUND row 0x3D4140 (Doc/DebugFieldGenerator.md 671H)'),
    'lightning': ('the APPEND03 labyrinth-34 floor-1 rule: three random lightning strikes per player phase (x < 15, y < 20); any unit on a struck cell '
                  'is set to HP/SP/FS 1/0/0', '$3$STAGEROUND words 0x119..0x52F copied unchanged (Doc/DebugFieldGenerator.md 672)'),
    'class-erosion': ('the APPEND02 (2.0) labyrinth-24 floor-2 per-turn rule: units in rows y < 10 lose 40 HP and 40 SP (50 at party level mean >= 90) '
                      'unless resistance column 6 rank >= 9, unit definition class 8 (flying, per user) or unit 44',
                      '$2$STAGEROUND words 0x1D..0x474 copied unchanged; FIELD STAGEROUND row 0x3D4140 (Doc/DebugFieldGenerator.md 671K)'),
}
MISSION = {
    'none': ('no victory or defeat condition', 'G14041D..423 = 0: FIELD 0xA9E0 returns before any victory test'),
    'hidden-base': ('capture the unowned base hidden in the template west room; an invisible trigger reveals the room and spawns a guard',
                    'FIELD 0xAA0B victory target, 0x766C capture, 0x732B SCJUMP context 5; RESETLAND/ADDEN/RENDERMAP as $1$SC2630 (671I)'),
}
DEFEAT = {
    'turn-limit': ("the template's turn figures stay (stage 35: 100 first play, 60 cleared; result G140418/419): expiry ends the stage; no other condition",
                   'FIELD 0x9362..0x93B4 (turn == figure); 669B header copy'),
    'none': ('no condition beyond the native wipe-out: turn figures 0 (the counter starts at 1, so equality never holds), G140422/423 = 0',
             'FIELD 0x9362 equality test, 0xA820 wipe-out is unconditional'),
    'home-base': ('turn figures as the template, plus defeat when the party holds no Home Base (G140422 mode 1)', 'FIELD 0xA888..0xA9AD'),
    'all': ('turn limit and Home Base defeat', 'FIELD 0x9362, 0xA888'),
}
APPENDS = {'all': ('built-in APPEND01..03 mounted; generated namespace 4', '668 append support; FIELD walks namespaces 0..31')}

SCHEMA = {
    'version': ('int', {1}),
    'seed': ('seed', None),
    'map': {'size': ('choice', SIZES), 'background': ('choice', BACKGROUNDS), 'gate': ('choice', GATES)},
    'party': {'units': ('choice', PARTY_UNITS), 'level': ('choice', PARTY_LEVEL), 'stats': ('choice', PARTY_STATS)},
    'items': ('choice', ITEMS),
    'enemies': ('choice', ENEMIES),
    'objects': ('choice', OBJECTS),
    'withdraw': ('choice', WITHDRAW),
    'stageround': ('choice', STAGEROUND),
    'mission': ('choice', MISSION),
    'defeat': ('choice', DEFEAT),
    'appends': ('choice', APPENDS),
}


class Refused(ValueError):
    pass


def _set(tree, dotted, raw):
    keys = dotted.split('.')
    node = tree
    for k in keys[:-1]:
        node = node.setdefault(k, {})
        if not isinstance(node, dict):
            raise Refused('--set %s: %s is not a section' % (dotted, k))
    node[keys[-1]] = strictyaml._scalar(raw, 0)


def validate(tree, schema=SCHEMA, path=''):
    if not isinstance(tree, dict):
        raise Refused('%s must be a section' % (path or 'document'))
    for key in tree:
        if key not in schema:
            raise Refused('unknown parameter %s%s (known: %s)' % (path, key, ', '.join(sorted(schema))))
    for key, rule in schema.items():
        if key not in tree:
            raise Refused('missing parameter %s%s' % (path, key))
        value = tree[key]
        if isinstance(rule, dict):
            validate(value, rule, path + key + '.')
            continue
        kind, known = rule
        if kind == 'int' and (not isinstance(value, int) or isinstance(value, bool) or value not in known):
            raise Refused('%s%s must be one of %s' % (path, key, sorted(known)))
        if kind == 'seed' and value != 'random' and (not isinstance(value, int) or isinstance(value, bool) or not 0 <= value < 2 ** 32):
            raise Refused('%s%s must be `random` or an integer 0..2^32-1' % (path, key))
        if kind == 'choice':
            names = sorted(k for k in known if k != 'random')
            if known is BACKGROUNDS:
                size = tree.get('size')
                names = [k for k in names if size == 'random' or BACKGROUNDS[k][2] == size]
            if value == 'random':
                if not names:
                    raise Refused('%s%s: no evidenced values exist yet, so `random` has nothing to choose from' % (path, key))
            elif value not in names:
                why = ' for map.size %r' % tree.get('size') if known is BACKGROUNDS and value in known else ''
                raise Refused('%s%s: unknown value %r%s (known: %s)' % (path, key, value, why, ', '.join(names + ['random']) if names else 'none yet'))


def resolve(tree, seed):
    rng = random.Random(seed)
    resolved, choices = {}, []

    def walk(node, schema, out, path):
        for key, rule in schema.items():
            value = node[key]
            if isinstance(rule, dict):
                out[key] = {}
                walk(value, rule, out[key], path + key + '.')
            elif rule[0] == 'choice' and value == 'random':
                names = sorted(k for k in rule[1] if k != 'random')
                if rule[1] is BACKGROUNDS:  # only backgrounds of the (already resolved) size
                    names = [k for k in names if BACKGROUNDS[k][2] == out['size']]
                out[key] = rng.choice(names)
                choices.append(dict(parameter=path + key, picked=out[key], from_=names))
            else:
                out[key] = value
    walk(tree, SCHEMA, resolved, '')
    resolved['seed'] = seed
    return resolved, choices


def main(argv):
    ap = argparse.ArgumentParser(add_help=False)
    ap.add_argument('--config', required=True)
    ap.add_argument('--set', action='append', default=[])
    ap.add_argument('--seed', type=int)
    ap.add_argument('--out')
    ap.add_argument('--check-only', action='store_true')
    ap.add_argument('--game-data', default=str(Path(__file__).resolve().parents[2] / 'Ported Game' / 'Original Game'))
    args, unknown = ap.parse_known_args(argv)
    if unknown:
        raise Refused('unknown command-line arguments: ' + ' '.join(unknown))
    config_path = Path(args.config)
    text = config_path.read_text(encoding='utf-8')
    tree = strictyaml.parse(text)
    for item in args.set:
        if '=' not in item:
            raise Refused('--set needs key.path=value: ' + item)
        _set(tree, *item.split('=', 1))
    if args.seed is not None:
        tree['seed'] = args.seed
    validate(tree)
    seed = tree['seed'] if tree['seed'] != 'random' else random.SystemRandom().randrange(2 ** 32)
    resolved, choices = resolve(tree, seed)
    if BACKGROUNDS[resolved['map']['background']][2] != resolved['map']['size']:
        raise Refused('map.background %r does not have map.size %r' % (resolved['map']['background'], resolved['map']['size']))
    manifest = dict(generator='Tools/DebugField/debugfield.py', configSha256=hashlib.sha256(text.encode('utf-8')).hexdigest(),
                    overrides=args.set, resolved=resolved, randomChoices=choices)
    if args.check_only:
        print(json.dumps(manifest, indent=2))
        return 0
    if not args.out:
        raise Refused('--out <fresh directory> is required to build')
    import build
    out = Path(args.out)
    if out.exists():
        raise Refused('output directory already exists (fresh directory required): %s' % out)
    template = BACKGROUNDS[resolved['map']['background']][3]
    files, layer = build.generate(args.game_data, resolved, template)
    out.mkdir(parents=True)
    for rel, data in sorted(files.items()):
        (out / rel).parent.mkdir(parents=True, exist_ok=True)
        (out / rel).write_bytes(data)
    manifest.update(layer=layer, outputs={rel: hashlib.sha256(d).hexdigest() for rel, d in sorted(files.items())})
    (out / 'manifest.json').write_text(json.dumps(manifest, indent=2), encoding='utf-8')
    print('BUILT %s stage=%d labyrinth=%d floor=%d background=%s seed=%d' % (out, layer['stage'], layer['labyrinth'], layer['floor'],
                                                                           resolved['map']['background'], seed))
    return 0


if __name__ == '__main__':
    try:
        sys.exit(main(sys.argv[1:]))
    except (Refused, strictyaml.ConfigError, OSError, KeyError, ValueError) as e:
        print('REFUSED: %s' % e, file=sys.stderr)
        sys.exit(2)
