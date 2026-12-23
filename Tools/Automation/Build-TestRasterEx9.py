"""Build the TEST-ONLY raster library (Direct3D 9Ex) and prove that the default build of the same source is unchanged.

  python -I -B -X utf8 Tools/Automation/Build-TestRasterEx9.py <fresh folder below Tools/Artifacts> <reference source: the version before the define>

Compiles with the options of Build-TargetRaster.ps1 plus /Brepro (no timestamps): the reference and the current source without the define, whose
preprocessed program text, object code and library must all be equal, then the test library. The project copy of the shipped library is only hashed. The
test library writes its variant to standard output at every device creation and is named sys4_target_raster.TEST-EX9.dll; identity.json pins it for a plan.
"""
import hashlib
import json
from pathlib import Path
import re
import subprocess
import sys

ROOT = Path(__file__).resolve().parents[2]
SOURCE = ROOT / 'Tools/Native/TargetRaster/sys4_target_raster.cpp'
SHIPPED = ROOT / 'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll'
VSWHERE = 'C:/Program Files (x86)/Microsoft Visual Studio/Installer/vswhere.exe'


def sha(path):
    return hashlib.sha256(Path(path).read_bytes()).hexdigest()


def tokens(path):
    """Preprocessed program text without line markers and white space."""
    text = re.sub(r'(?m)^#(line)?\s.*$', '', path.read_text(encoding='utf-8', errors='replace'))
    return re.sub(r'\s+', '', text)


def main(argv):
    out, reference = Path(argv[0]).resolve(), Path(argv[1]).resolve()
    if not out.is_relative_to(ROOT / 'Tools/Artifacts') or out.exists():
        raise SystemExit('Give a fresh folder below Tools/Artifacts')
    before = sha(SHIPPED)
    studio = subprocess.run([VSWHERE, '-latest', '-products', '*', '-requires', 'Microsoft.VisualStudio.Component.VC.Tools.x86.x64', '-property', 'installationPath'],
                            capture_output=True, text=True, timeout=30).stdout.strip()
    out.mkdir(parents=True)
    commands = [f'@call "{studio}\\VC\\Auxiliary\\Build\\vcvars64.bat" 10.0.26100.0 >nul || exit /b 1']
    work = out / 'work'  # one common path for all: the compiler derives symbol names from it
    work.mkdir()
    for name, source, define in (('reference', reference, ''), ('current', SOURCE, ''), ('test', SOURCE, '/DKAMIDORI_TEST_RASTER_EX9')):
        folder = out / name
        folder.mkdir()
        (folder / 'sys4_target_raster.cpp').write_bytes(source.read_bytes())
        product = 'sys4_target_raster.TEST-EX9.dll' if define else 'sys4_target_raster.dll'
        options = f'/nologo /std:c++17 /EHsc /MT /O2 /Brepro {define} /I"{SOURCE.parent}"'
        commands += [f'@copy /y "{folder}\\sys4_target_raster.cpp" "{work}" >nul', f'@pushd "{work}"', f'cl.exe {options} /P /Fi"preprocessed.i" sys4_target_raster.cpp || exit /b 1',
                     f'cl.exe {options} /LD /Fo"target.obj" sys4_target_raster.cpp d3d9.lib user32.lib /link /Brepro /OUT:"{product}" /IMPLIB:"target.lib" || exit /b 1', '@popd', f'@move /y "{work}\\*.*" "{folder}" >nul']
    (out / 'build.cmd').write_text('\r\n'.join(commands) + '\r\n', encoding='mbcs')
    built = subprocess.run(['cmd.exe', '/d', '/c', str(out / 'build.cmd')], cwd=out, capture_output=True, timeout=300, creationflags=subprocess.CREATE_NO_WINDOW)
    (out / 'build.log').write_bytes(built.stdout + built.stderr)
    if built.returncode:
        raise SystemExit('Compiler failed:\n' + (built.stdout + built.stderr).decode('mbcs', 'replace'))
    test = out / 'test/sys4_target_raster.TEST-EX9.dll'
    variant = re.search(r'VARIANT "([^"]+)"', (SOURCE.parent / 'test_raster_ex9.h').read_text(encoding='utf-8'))[1]
    if not all(x in test.read_bytes() for x in (b'KAMIDORI_TEST_RASTER variant=', variant.encode())):
        variant = None
    same = dict(preprocessedText=tokens(out / 'reference/preprocessed.i') == tokens(out / 'current/preprocessed.i'), library=sha(out / 'reference/sys4_target_raster.dll') == sha(out / 'current/sys4_target_raster.dll'), object=sha(out / 'reference/target.obj') == sha(out / 'current/target.obj'))
    identity = dict(schema=1, kind='test raster library, never shipped', library=test.relative_to(ROOT).as_posix(), librarySha256=sha(test), variant=variant, source=sha(SOURCE),
                    header=sha(SOURCE.parent / 'test_raster_ex9.h'), referenceSource=sha(reference), defaultBuildUnchanged=same, defaultLibrarySha256=sha(out / 'current/sys4_target_raster.dll'),
                    shippedLibrarySha256=before, shippedLibraryUntouched=sha(SHIPPED) == before, defaultReportsVariant=b'KAMIDORI_TEST_RASTER' in (out / 'current/sys4_target_raster.dll').read_bytes())
    (out / 'identity.json').write_text(json.dumps(identity, indent=2) + '\n', encoding='utf-8')
    print(json.dumps(identity, indent=2))
    return 0 if all(same.values()) and variant and identity['shippedLibraryUntouched'] and not identity['defaultReportsVariant'] else 1


if __name__ == '__main__':
    if len(sys.argv) != 3:
        raise SystemExit(__doc__)
    sys.exit(main(sys.argv[1:]))
