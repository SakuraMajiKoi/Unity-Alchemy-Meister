"""Fresh owned direct-text GDI captures. Compare all semantic bytes before Unity starts."""
from pathlib import Path
import hashlib,json,shutil,subprocess,sys
accepted=Path.cwd()/'Tools/Artifacts/CombatC3Animated/NativeDirectText284NonemptyPrepared/x86'
out=Path(sys.argv[1]);out.mkdir(parents=True,exist_ok=False);shutil.copyfile(accepted/'input.bin',out/'input.bin')
for n in range(2):
 result=subprocess.run([str(accepted/'direct_text_probe.exe'),str(out/'input.bin'),str(out/f'repeat-{n}.bin')],capture_output=True,timeout=60,creationflags=subprocess.CREATE_NO_WINDOW)
 (out/f'native-{n}.stdout.log').write_bytes(result.stdout);(out/f'native-{n}.stderr.log').write_bytes(result.stderr)
 if result.returncode:raise RuntimeError(f'Owned direct text capture failed with exit{result.returncode}')
current=(out/'repeat-0.bin').read_bytes();assert current==(out/'repeat-1.bin').read_bytes()==(accepted/'repeat-0.bin').read_bytes()
subprocess.run([sys.executable,'Tools/Automation/Prepare-NativeDirectText.py',str(out),'oracle'],check=True,timeout=60)
for name in ['draw-input.bin','draw-oracle.bin','state-oracle.bin']:assert (out/name).read_bytes()==(accepted/name).read_bytes()
(out/'identity.json').write_text(json.dumps(dict(status='PASS',profiles=128,draws=2048,bytes=len(current),captureSha256=hashlib.sha256(current).hexdigest().upper(),scope='Two fresh owned x86 GDI captures and independently regenerated source/state oracle; every semantic byte identical.'),indent=2)+'\n',encoding='utf-8')
print('PASS128 fresh direct text profiles/2048 source/state oracles.')
