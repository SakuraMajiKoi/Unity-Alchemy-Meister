"""User-only: the canonical development build with its own saves, from the Title. Agents: --check-only only.

  python -I -S -B -X utf8 Tools/Automation/Launch-DevelopmentSaves959.py --build CodexLoad960A [--original-slot 5] [--check-only]

Own saves: Ported Game/Saves/DevelopmentSlots949/profile-manual956. The original saves are only read, from Ported Game/Saves/NativeImport710.
Normal presentation (user decisions 2026-10-24 and 2026-12-24). Automation uses Run-SaveMilestone.py instead.
"""
import argparse
import hashlib
import importlib.util
import json
from pathlib import Path
import re
import subprocess
import sys
import time

ROOT = next(p for p in Path(__file__).resolve().parents if (p / 'Ported Game/ProjectSettings').is_dir())
FRONTEND = ROOT / 'Tools/Artifacts/Frontend576'
IMPORT = ROOT / 'Ported Game/Saves/NativeImport710/InputsA'
OWN = ROOT / 'Ported Game/Saves/DevelopmentSlots949/profile-manual956'
SETTINGS = '80572ef02779de243a612401d857843aabfbe45d4f10687b7d291c409f697f50'  # SYS4REG.INI that every 956 and 958 run used
NEWEST = 'CANONICAL_LOAD964_STORY'  # a text that only a build with stories after a load contains
FIRST_ORIGINAL = 5  # Town; the original save that the Unity runs load first
FLAGS = ['-screen-fullscreen', '0', '-screen-width', '1024', '-screen-height', '576', '--canonical-field-development', '--canonical-title-development',
         '--canonical-appends', '--canonical-title-restore835-manual', '--canonical-native-save956']


class Refused(Exception):
    pass


def runner():
    """The milestone runner's own build check: current sources, editor marker, binaries, shipped raster library."""
    spec = importlib.util.spec_from_file_location('milestone959', ROOT / 'Tools/Automation/Run-SaveMilestone.py')
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


def check_build(name):
    if not re.fullmatch(r'[A-Za-z0-9]{1,40}', name):
        raise Refused(f'{name!r} is not a build name.')
    folder = FRONTEND / name
    if any(not (folder / x).is_file() for x in ('execution.json', 'intent.json', 'build-success649.txt', 'Build/KamidoriPort.exe')):
        raise Refused(f'The build {name} is missing or unfinished.')
    module = runner()
    try:
        identity = module.build_identity(name)
    except module.Failure as failure:
        raise Refused(f'The build {name} is out of date or damaged; a new build is needed.\n{chr(10).join(failure.raw.splitlines()[:8])}') from None
    if NEWEST.encode('utf-16-le') not in (folder / 'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll').read_bytes():
        raise Refused(f'The build {name} is older than the stories after a load; a newer build is needed.')
    return identity


def slot_file(folder, slot):
    return folder / f'SAVE{slot:02d}.DAT'


def own_slots():
    return [n for n in range(200) if slot_file(OWN, n).is_file()]


def check_settings(original):
    settings = IMPORT / 'SYS4REG.INI'
    if not settings.is_file() or hashlib.sha256(settings.read_bytes()).hexdigest() != SETTINGS:
        raise Refused('The imported settings file SYS4REG.INI is missing or changed.')
    if any(not (IMPORT / 'SAVE' / x).is_file() for x in ('SAVE.DAT', 'RT.DAT')):
        raise Refused('The imported shared save files are missing.')
    if original is not None and not (0 <= original < 200 and slot_file(IMPORT / 'SAVE', original).is_file()):
        raise Refused(f'There is no original save in slot {original}.')


def command(name, original, log):
    line = [str(FRONTEND / name / 'Build/KamidoriPort.exe'), *FLAGS[:6], '-logFile', str(log), *FLAGS[6:]]
    return line + ([f'--canonical-original-slot={original}'] if original is not None else [])


def ask():
    """Only for a double click. The own list is empty before the first save, so the first start needs an original save."""
    own = own_slots()
    default = 'your own saves' if own else f'original save {FIRST_ORIGINAL}'
    answer = input(f'Your own saves: {len(own)}. Which save do you want to load first?\n'
                   f'Number 0-199 = that original save, o = your own saves, Enter = {default}: ').strip().lower()
    if answer == 'o' or not answer and own:
        return None
    if answer and not re.fullmatch(r'\d{1,3}', answer):
        raise Refused(f'{answer!r} is not a slot number.')
    return int(answer) if answer else FIRST_ORIGINAL


def instructions(original):
    where = f'page {original // 10 + 1}, row {original % 10 + 1} (original save {original:02d})' if original is not None else 'one of your own saves'
    return (f'The game opens at the Title. This takes about ten seconds; loading a save takes a few seconds.\n'
            f'1. Title: Load Data, {where}.\n'
            f'2. Play an ordinary action, then save: in the Workshop System > Save, in Town right click > Save.\n'
            f'3. Return to the Title or close the game and start this file again without an original save: your save is in the list.\n'
            f'Your saves are in {OWN}\n'
            f'The original saves are only read. Stories run after a load. Deleting, copying or moving saves stays closed in this build.')


def main(argv):
    parser = argparse.ArgumentParser()
    parser.add_argument('--build', required=True)
    parser.add_argument('--original-slot', type=int)
    parser.add_argument('--check-only', action='store_true')
    args = parser.parse_args(argv)
    identity = check_build(args.build)
    check_settings(args.original_slot)
    if args.check_only:
        print(f'PASS959 user-only profile manual956: build {args.build} is current, settings and imported files are present, own saves {len(own_slots())}, '
              f'original slot {args.original_slot}. No player started.')
        return 0
    original = args.original_slot
    if original is None and sys.stdin and sys.stdin.isatty():
        original = ask()
        check_settings(original)
    for name in ('Unity.exe', 'KamidoriPort.exe'):
        found = subprocess.run(['C:/Windows/System32/tasklist.exe', '/FI', 'IMAGENAME eq ' + name, '/FO', 'CSV', '/NH'], capture_output=True, timeout=20)
        if found.returncode or name.lower().encode() in found.stdout.lower():
            raise Refused('Close Unity and every running Kamidori player first.')
    out = FRONTEND / ('Saves959User-' + time.strftime('%Y%m%d-%H%M%S'))  # a fresh folder for each start; the player keeps no cache on disk
    out.mkdir()
    line = command(args.build, original, out / 'Quarantined-User-Player.log')
    (out / 'launch.json').write_text(json.dumps(dict(
        command=line, identity=identity, userOwnsLifetime=True, scope='User test of the development saves, normal presentation. Two-second loading and native acceptance stay open.',
        agentMustNotInspect=['Quarantined-User-Player.log', 'user gameplay/protected output', 'pictures of the user save folder']), indent=2), encoding='utf-8')
    player = subprocess.Popen(line, cwd=ROOT, creationflags=subprocess.DETACHED_PROCESS)
    (out / 'owned-process.json').write_text(json.dumps(dict(pid=player.pid, userOwnsLifetime=True)), encoding='utf-8')
    print(instructions(original))
    return 0


if __name__ == '__main__':
    try:
        sys.exit(main(sys.argv[1:]))
    except Refused as refused:
        print('Not started. ' + str(refused))
        sys.exit(2)
