"""Fresh owned native callback snapshots; every raw/field/reference/current byte must match preparation."""
from pathlib import Path
import hashlib,json,shutil,subprocess,sys
accepted=Path.cwd()/'Tools/Artifacts/CombatC3Animated/NativeFontSessionText287Prepared/x86'
out=Path(sys.argv[1]);out.mkdir(parents=True,exist_ok=True);shutil.copyfile(accepted/'input.bin',out/'input.bin')
for n in range(2):
 result=subprocess.run([str(accepted/'font_session_text_probe.exe'),str(out/'input.bin'),str(out/f'repeat-{n}.bin'),str(out/f'glyph-{n}.bin')],capture_output=True,timeout=60,creationflags=subprocess.CREATE_NO_WINDOW)
 (out/f'native-{n}.stdout.log').write_bytes(result.stdout);(out/f'native-{n}.stderr.log').write_bytes(result.stderr)
 if result.returncode:raise RuntimeError(f'Owned font callback capture failed with exit{result.returncode}')
current=(out/'repeat-0.bin').read_bytes();assert (out/'glyph-0.bin').read_bytes()==(out/'glyph-1.bin').read_bytes()==(accepted/'glyph-0.bin').read_bytes();old=(accepted/'repeat-0.bin').read_bytes()
assert current==(out/'repeat-1.bin').read_bytes()==old
subprocess.run([sys.executable,'Tools/Automation/Prepare-NativeFontSessionText.py',str(out)],check=True,timeout=60)
for name in ['draw-oracle.bin','state-oracle.bin']:assert (out/name).read_bytes()==(accepted/name).read_bytes()
(out/'identity.json').write_text(json.dumps(dict(status='PASS',sequences=32,states=544,bytes=len(current),inputSha256=hashlib.sha256((out/'input.bin').read_bytes()).hexdigest().upper(),oracleSha256=hashlib.sha256(current).hexdigest().upper(),nativeHelperSha256=hashlib.sha256((accepted/'font_session_text_probe.exe').read_bytes()).hexdigest().upper(),scope='Two current owned x86 captures; every raw/field/reference/current byte identical to287'),indent=2)+'\n',encoding='utf-8')
print('PASS32 current owned font/text callback sequences; all state bytes unchanged.')
