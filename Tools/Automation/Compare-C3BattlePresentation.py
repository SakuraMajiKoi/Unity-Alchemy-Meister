"""C3 actual-frame native/port comparison. No OCR, audio or desktop capture.

Missing authored phases FAIL before pixel comparisons. Compression, RNG and
capture cadence prohibit a guessed global pixel threshold: measured differences
remain review evidence until native-backed per-feature criteria are approved.
Phase-local sample pairing is diagnostic, never a timing-parity claim.
"""
import argparse
import hashlib
import json
import struct
from pathlib import Path

import numpy as np
from PIL import Image, ImageChops


def digest(path):
    with path.open('rb') as stream:
        return hashlib.file_digest(stream, 'sha256').hexdigest().upper()


def parse_fields(line):
    return dict(item.split('=', 1) for item in line.strip().split(':') if '=' in item)


def moving(sample, keys):
    return any(sample['objects'].get(key, {}).get('transforming') == 'True' for key in keys)


def drawn(sample, key):
    item = sample['objects'].get(key)
    if not item or int(item['flags'], 16) & 0x10001 != 1:
        return False
    rect = [int(value) for value in item['rect'].split(',')]
    return rect[2] > 0 and rect[3] > 0


def translation(sample, key):
    item = sample['objects'].get(key)
    if not item:
        return None
    return tuple(struct.unpack('<f', struct.pack('<I', int(value) & 0xffffffff))[0]
                 for value in item['translation_bits'].split(','))


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('root', type=Path)
    parser.add_argument('native', type=Path)
    parser.add_argument('port', type=Path)
    parser.add_argument('output', type=Path)
    args = parser.parse_args()
    root = args.root.resolve()
    native_dir, port_dir, output = (path.resolve() for path in (args.native, args.port, args.output))
    if not output.is_relative_to(root):
        raise SystemExit('Comparison output outside workspace')
    if output.exists() and any(output.iterdir()):
        raise SystemExit('Use fresh comparison output directory')
    timeline = json.loads((native_dir / 'native-timeline.json').read_text(encoding='utf-8'))
    video = root / timeline['source'].replace('\\', '/')
    if (timeline['sha256'] != 'EC9DD2416A7E4D076D637EAB0C621260DDEFB8D86720C86CD480F3C427C9781D'
            or digest(video) != timeline['sha256'] or timeline['crop'] != [0, 0, 1536, 864]
            or timeline['logicalSize'] != [1024, 576] or timeline['interpolatedFrames']):
        raise SystemExit('Native video/crop/actual-PTS provenance differs')
    identity = json.loads((port_dir / 'identity.json').read_text(encoding='utf-8-sig'))
    if not identity.get('presentationProbe') or identity.get('gameplayProfile'):
        raise SystemExit('Comparison requires separate game-owned temporal diagnostic capture')
    if (port_dir / 'result.txt').read_text(encoding='utf-8-sig').splitlines()[0] != 'PASS':
        raise SystemExit('Port route did not complete successfully')
    samples = {}
    for line in (port_dir / 'presentation-timeline.txt').read_text(encoding='utf-8-sig').splitlines():
        row = parse_fields(line)
        if 'frame' in row:
            row['objects'] = {}
            samples[int(row['sample'])] = row
        elif 'object' in row:
            samples[int(row['sample'])]['objects'][int(row['object'])] = row
        elif 'png_sha256' in row:
            samples[int(row['sample'])]['sha256'] = row['png_sha256']
    ordered = list(samples.values())
    for row in ordered:
        row['file'] = f"presentation-{int(row['sample']):03d}.png"
        if digest(port_dir / row['file']) != row.get('sha256'):
            raise SystemExit('Port captured image identity differs')
        if Image.open(port_dir / row['file']).size != (1024, 576):
            raise SystemExit('Port logical viewport differs')
    for row in timeline['frames']:
        if digest(native_dir / row['file']) != row['sha256']:
            raise SystemExit('Native extracted image identity differs')
    battle = [row for row in ordered if row['owner'] == 'BTL.BIN']
    before = [row for row in battle if int(row['movie_loads']) == 0]
    swords = [row for row in before if drawn(row, 90000)]
    entrances = [row for row in before if moving(row, (52010, 52020))]
    status = [row for row in before if moving(row, range(52100, 52200))]
    prehit = [row for row in before if drawn(row, 52010) and drawn(row, 52020)
              and translation(row, 52010) == (0.0, 0.0, 0.0)
              and translation(row, 52020) == (0.0, 0.0, 0.0)]
    initial_enemy = int(battle[0]['enemy_hp']) if battle else None
    initial_player = int(battle[0]['player_hp']) if battle else None
    enemy_hit = [row for row in battle if int(row['enemy_hp']) < initial_enemy]
    player_hit = [row for row in battle if int(row['player_hp']) < initial_player]
    settled = [row for row in battle if int(row['movie_loads']) > 0
               and row['movie_loads'] == row['movie_eofs']
               and not moving(row, range(52000, 52200))]
    # Read-only comparison windows follow supplied video review/extractor.
    # Rectangles are analysis masks; they never enter gameplay presentation.
    gates = [
        ('crossed-swords', (7.15, 8.24), swords, (0, 0, 1024, 576)),
        ('battle-intro-sequencing', (7.15, 9.32), swords + entrances + prehit, (0, 0, 1024, 576)),
        ('enemy-entrance', (8.55, 9.26), entrances, (0, 0, 512, 480)),
        ('player-entrance', (8.55, 9.26), entrances, (512, 0, 1024, 480)),
        ('status-entrance', (8.55, 9.26), status, (0, 326, 1024, 576)),
        ('both-battlers-before-first-hit', (9.22, 9.32), prehit, (0, 0, 1024, 480)),
        ('hp-status-before-damage', (9.22, 9.32), prehit, (0, 443, 1024, 576)),
        ('attack-order-animation', (8.55, 9.32), status, (364, 443, 620, 576)),
        ('podest-animation', (8.55, 9.32), entrances, (0, 280, 1024, 480)),
        ('enemy-hp-intermediate', (9.32, 10.82), enemy_hit, (0, 443, 512, 576)),
        ('player-hp-intermediate', (10.82, 12.42), player_hit, (512, 443, 1024, 576)),
        ('final-settled-presentation', (12.42, 13.1), settled, (0, 0, 1024, 576)),
    ]
    output.mkdir(parents=True, exist_ok=True)
    results = []
    for name, window, candidates, box in gates:
        references = [row for row in timeline['frames'] if window[0] <= row['seconds'] <= window[1]]
        candidates = sorted({int(row['sample']): row for row in candidates}.values(), key=lambda row: int(row['clock']))
        reasons = []
        if not references:
            reasons.append('Missing actual-PTS native reference phase')
        if not candidates:
            reasons.append('Missing eligible authored port phase before pixel comparison')
        if name == 'battle-intro-sequencing' and not (swords and entrances and prehit
                and int(swords[0]['clock']) < int(prehit[0]['clock'])):
            reasons.append('No complete swords/entrance/prehit sequence')
        if 'intermediate' in name or 'animation' in name or 'entrance' in name or name == 'crossed-swords':
            if len({row['sha256'] for row in candidates}) < 2:
                reasons.append('Missing changing intermediate rendered frames')
        pairs = []
        if references and candidates:
            origin = int(candidates[0]['clock'])
            for number, reference in enumerate(references):
                target = (reference['seconds'] - references[0]['seconds']) * 1000
                sample = min(candidates, key=lambda row: abs(int(row['clock']) - origin - target))
                native_image = Image.open(native_dir / reference['file']).convert('RGB').crop(box)
                port_image = Image.open(port_dir / sample['file']).convert('RGB').crop(box)
                pixels = np.abs(np.asarray(native_image).astype(np.int16) - np.asarray(port_image).astype(np.int16))
                pair_file = f'{name}-{number:02d}-difference.png'
                ImageChops.difference(native_image, port_image).save(output / pair_file)
                pairs.append({'native': reference, 'portSample': int(sample['sample']), 'portSha256': sample['sha256'],
                              'portClock': int(sample['clock']), 'phaseLocalPairErrorMs': round(int(sample['clock']) - origin - target, 3),
                              'meanAbsoluteRgbDifference': float(pixels.mean()), 'p95AbsoluteRgbDifference': float(np.percentile(pixels, 95)),
                              'difference': pair_file, 'differenceSha256': digest(output / pair_file)})
        results.append({'gate': name, 'status': 'FAIL_COVERAGE' if reasons else 'REVIEW_REQUIRED',
                        'reasons': reasons, 'analysisRectangle': box, 'pairs': pairs})
    report = {'status': 'FAIL_COVERAGE' if any(row['reasons'] for row in results) else 'REVIEW_REQUIRED',
              'nativeSource': timeline['source'], 'nativeSha256': timeline['sha256'], 'portIdentity': identity,
              'nativeVisualParity': False, 'nativeTimingParity': False,
              'alignment': 'Phase-local actual sample pairing only; capture cadence/phase start uncertainty prevents timing acceptance',
              'pixelAcceptance': 'No fabricated threshold. Codec/RNG/difficulty differences need reviewed feature criteria; metadata alone cannot pass a rendered gate.',
              'gates': results}
    (output / 'comparison.json').write_text(json.dumps(report, indent=2), encoding='utf-8')
    print(f"{report['status']}: {len(results)} required rendered gates; native visual/timing acceptance remains open.")
    return 1 if report['status'] == 'FAIL_COVERAGE' else 2


if __name__ == '__main__':
    raise SystemExit(main())
