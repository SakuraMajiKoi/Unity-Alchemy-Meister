"""Muted owned-worker numeric proof for native69350 backend commands."""
import argparse
import hashlib
import json
import subprocess
from pathlib import Path

parser = argparse.ArgumentParser()
parser.add_argument('root', type=Path)
parser.add_argument('native', type=Path)
parser.add_argument('output', type=Path)
args = parser.parse_args()
root, native, output = (path.resolve() for path in (args.root, args.native, args.output))
if not output.is_relative_to(root):
    raise SystemExit('Output outside workspace')
media = root / 'Tools/Artifacts/CombatC2e/DecoderVerified/MetadataCache/MVB010-426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11.mpg'

def digest(path):
    with path.open('rb') as stream:
        return hashlib.file_digest(stream, 'sha256').hexdigest().upper()

if digest(media) != '426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11':
    raise SystemExit('Approved movie identity differs')
protected = [media, root / 'Ported Game/Saves/QUICKSAVE.KPS', root / 'Ported Game/Saves/QUICKSAVE.KPS.bak']
before = [digest(path) for path in protected]
output.mkdir(parents=True, exist_ok=True)
summaries = []
for architecture in ('x86', 'x64'):
    executable = native / architecture / 'movie_graph_probe.exe'
    for repeat in range(2):
        destination = output / f'{architecture}-{repeat}'
        destination.mkdir(parents=True, exist_ok=True)
        process = subprocess.run([str(executable), str(media), '--native-effects-controls'],
                                 capture_output=True, timeout=60)
        (destination / 'trace.json').write_bytes(process.stdout)
        (destination / 'stderr.log').write_bytes(process.stderr)
        if process.returncode:
            raise SystemExit(f'Owned native controls failed: {architecture}/{repeat}')
        trace = json.loads(process.stdout)
        replies = trace['replies']
        if (trace['scope'] != 'owned-worker-controls:numeric-only:muted:no-buffer-reads:not-VM-entry'
                or trace['pointerBytes'] != (4 if architecture == 'x86' else 8)
                or trace['runCalls'] != 2 or trace['phase'] != 5
                or [reply['kind'] for reply in replies] != [14, 12, 0, 13, 13, 4, 14, 12, 0, 12, 12, 6]):
            raise SystemExit('Native command sequence/run/retirement differs')
        if len({reply['threadId'] for reply in replies}) != 1 or replies[0]['threadId'] == trace['hostThread']:
            raise SystemExit('COM command escaped owned worker')
        for number, reply in enumerate(replies):
            if reply['id'] != number + 1:
                raise SystemExit('Correlated reply order differs')
            if reply['generation'] != 1:
                if reply['hresult'] != -2147024809 or reply['order']:
                    raise SystemExit('Stale native command touched COM')
            elif reply['kind'] in (12, 13, 14):
                if reply['order'] != {12: [3], 13: [5], 14: [2]}[reply['kind']]:
                    raise SystemExit('Native command introduced extra Stop/Pause/query operations')
        if (replies[1]['positionSeconds'] != 0.250123456789
                or replies[7]['positionSeconds'] != replies[6]['stop'] - 0.001
                or replies[9]['positionSeconds'] != -0.001
                or replies[0]['stop'] != 0.9970056 or replies[6]['stop'] != 0.9970056):
            raise SystemExit('Native double seek/fresh StopTime was clamped or quantized')
        for seek, query in ((replies[1], replies[2]), (replies[7], replies[8])):
            if seek['hresult'] < 0 or abs(query['current'] - seek['positionSeconds']) > 1.00001e-7:
                raise SystemExit('Physical seeking differs beyond native100ns position resolution')
        if any(reply['hresult'] < 0 for reply in (replies[3], replies[4])):
            raise SystemExit('Repeated native Run failed')
        if replies[3]['retainedFlags'] != 4 or replies[4]['retainedFlags'] != 6:
            raise SystemExit('Repeated Run retained flags differ')
        summaries.append({'architecture': architecture, 'repeat': repeat,
                          'workerSha256': digest(executable), 'traceSha256': digest(destination / 'trace.json'),
                          'negativeSeekHresult': replies[9]['hresult'],
                          'fractionalPositionSeconds': replies[2]['current'], 'effectPositionSeconds': replies[8]['current']})
if [digest(path) for path in protected] != before:
    raise SystemExit('Protected input/save changed')
(output / 'result.json').write_text(json.dumps({'status': 'PASS', 'traces': summaries, 'protectedHashes': before,
    'scope': '48 owned-worker commands; exact double payload, fresh StopTime, no extra native operations, repeated Run, stale generation and joined retirement',
    'productionActivated': False, 'nativeVisualParity': False}, indent=2), encoding='utf-8')
print('PASS: four muted native traces;48 commands;double seek/fresh stop/repeated Run/ownership/retirement;protected inputs unchanged.')
