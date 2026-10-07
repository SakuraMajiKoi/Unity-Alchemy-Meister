"""Fresh owned x86 global font packets. Preserve every semantic byte; device DPI metadata may vary."""
from pathlib import Path
import hashlib,json,shutil,subprocess,sys
accepted=Path.cwd()/'Tools/Artifacts/CombatC3Animated/NativeFontGlobal278Checked/x86'
out=Path(sys.argv[1]);out.mkdir(parents=True,exist_ok=True);shutil.copyfile(accepted/'input.bin',out/'input.bin')
for n in range(2):
 result=subprocess.run([str(accepted/'font_global_probe.exe'),str(out/'input.bin'),str(out/f'repeat-{n}.bin')],capture_output=True,timeout=60,creationflags=subprocess.CREATE_NO_WINDOW)
 (out/f'native-{n}.stdout.log').write_bytes(result.stdout);(out/f'native-{n}.stderr.log').write_bytes(result.stderr)
 if result.returncode:raise RuntimeError(f'Owned global font capture failed with exit{result.returncode}')
current=(out/'repeat-0.bin').read_bytes();old=(accepted/'repeat-0.bin').read_bytes()
assert current==(out/'repeat-1.bin').read_bytes() and len(current)==len(old)==43012
changes=[]
for n,(a,b) in enumerate(zip(current,old)):
 if a==b:continue
 relative=(n-4)%336
 if n<4 or not any(start+36<=relative<start+44 for start in [60,136,212]):raise AssertionError(f'Native global font semantic byte changed at{n}')
 changes.append(n)
(out/'identity.json').write_text(json.dumps(dict(status='PASS',cases=128,bytes=43012,changedDeviceMetadataBytes=changes,inputSha256=hashlib.sha256((out/'input.bin').read_bytes()).hexdigest().upper(),oracleSha256=hashlib.sha256(current).hexdigest().upper(),nativeHelperSha256=hashlib.sha256((accepted/'font_global_probe.exe').read_bytes()).hexdigest().upper(),scope='Two current owned x86 captures; only TM digitized aspect metadata may differ versus accepted278'),indent=2)+'\n',encoding='utf-8')
print('PASS128 current owned native global font packets; semantic bytes unchanged.')
