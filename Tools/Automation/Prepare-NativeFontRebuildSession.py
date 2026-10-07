"""Fresh owned GDI oracle; semantic bytes must match accepted272, device metadata may change."""
from pathlib import Path
import hashlib, json, shutil, subprocess, sys
root=Path.cwd();accepted=root/'Tools/Artifacts/CombatC3Animated/NativeFontRebuild272Verified/x86'
out=Path(sys.argv[1]);out.mkdir(parents=True,exist_ok=True)
shutil.copyfile(accepted/'input.bin',out/'input.bin')
for n in range(2):
    result=subprocess.run([str(accepted/'font_rebuild_probe.exe'),str(out/'input.bin'),str(out/f'repeat-{n}.bin')],capture_output=True,timeout=60,creationflags=subprocess.CREATE_NO_WINDOW)
    (out/f'native-{n}.stdout.log').write_bytes(result.stdout);(out/f'native-{n}.stderr.log').write_bytes(result.stderr)
    if result.returncode:raise RuntimeError(f'Owned GDI rebuild failed with exit{result.returncode}')
current=(out/'repeat-0.bin').read_bytes();old=(accepted/'repeat-0.bin').read_bytes()
assert current==(out/'repeat-1.bin').read_bytes() and len(current)==len(old)==42628
changes=[]
for n,(a,b) in enumerate(zip(current,old)):
    if a==b:continue
    relative=(n-4)%444
    if n<4 or relative>=392 or not 36<=relative%56<44:
        raise AssertionError(f'Accepted native GDI rebuild semantic byte changed at{n}')
    changes.append(n)
(out/'identity.json').write_text(json.dumps(dict(status='PASS',cases=96,bytes=42628,changedDeviceMetadataBytes=changes,inputSha256=hashlib.sha256((out/'input.bin').read_bytes()).hexdigest().upper(),oracleSha256=hashlib.sha256(current).hexdigest().upper(),nativeHelperSha256=hashlib.sha256((accepted/'font_rebuild_probe.exe').read_bytes()).hexdigest().upper(),scope='Two current owned x86 captures; every semantic GDI metric/geometry/selection byte unchanged versus accepted272; only tmDigitizedAspectX/Y device metadata may differ'),indent=2)+'\n',encoding='utf-8')
print('PASS96 current owned GDI rebuild packets; semantic bytes unchanged.')
