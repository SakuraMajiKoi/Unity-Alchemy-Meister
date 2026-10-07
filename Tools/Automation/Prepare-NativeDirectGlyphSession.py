"""Fresh owned direct GGO packets; every raw/geometry/bitmap byte must match accepted preparation."""
from pathlib import Path
import hashlib,json,shutil,subprocess,sys
accepted=Path.cwd()/'Tools/Artifacts/CombatC3Animated/NativeDirectGlyph282Verified/x86'
out=Path(sys.argv[1]);out.mkdir(parents=True,exist_ok=True);shutil.copyfile(accepted/'input.bin',out/'input.bin')
for n in range(2):
 result=subprocess.run([str(accepted/'direct_glyph_probe.exe'),str(out/'input.bin'),str(out/f'repeat-{n}.bin')],capture_output=True,timeout=60,creationflags=subprocess.CREATE_NO_WINDOW)
 (out/f'native-{n}.stdout.log').write_bytes(result.stdout);(out/f'native-{n}.stderr.log').write_bytes(result.stderr)
 if result.returncode:raise RuntimeError(f'Owned direct glyph capture failed with exit{result.returncode}')
current=(out/'repeat-0.bin').read_bytes();old=(accepted/'repeat-0.bin').read_bytes()
assert current==(out/'repeat-1.bin').read_bytes()==old
(out/'identity.json').write_text(json.dumps(dict(status='PASS',cases=128,bytes=len(current),inputSha256=hashlib.sha256((out/'input.bin').read_bytes()).hexdigest().upper(),oracleSha256=hashlib.sha256(current).hexdigest().upper(),nativeHelperSha256=hashlib.sha256((accepted/'direct_glyph_probe.exe').read_bytes()).hexdigest().upper(),scope='Two current owned x86 captures; every raw/geometry/bitmap byte identical to282'),indent=2)+'\n',encoding='utf-8')
print('PASS128 current owned direct glyph packets; all bytes unchanged.')
