"""Fresh owned x86 catalog oracle; all ordered ANSI family/pitch/selection bytes must remain exact."""
from pathlib import Path
import hashlib,json,shutil,subprocess,sys
root=Path.cwd();accepted=root/'Tools/Artifacts/CombatC3Animated/NativeFontCatalog273Checked/x86'
out=Path(sys.argv[1]);out.mkdir(parents=True,exist_ok=True);shutil.copyfile(accepted/'input.bin',out/'input.bin')
for n in range(2):
    result=subprocess.run([str(accepted/'font_catalog_probe.exe'),str(out/'input.bin'),str(out/f'repeat-{n}.bin')],capture_output=True,timeout=60,creationflags=subprocess.CREATE_NO_WINDOW)
    (out/f'native-{n}.stdout.log').write_bytes(result.stdout);(out/f'native-{n}.stderr.log').write_bytes(result.stderr)
    if result.returncode:raise RuntimeError(f'Owned native font catalog failed with exit{result.returncode}')
data=(out/'repeat-0.bin').read_bytes();assert data==(out/'repeat-1.bin').read_bytes()==(accepted/'repeat-0.bin').read_bytes()
(out/'identity.json').write_text(json.dumps(dict(status='PASS',cases=32,bytes=len(data),inputSha256=hashlib.sha256((out/'input.bin').read_bytes()).hexdigest().upper(),oracleSha256=hashlib.sha256(data).hexdigest().upper(),nativeHelperSha256=hashlib.sha256((accepted/'font_catalog_probe.exe').read_bytes()).hexdigest().upper(),scope='Two current owned captures; exact ordered ANSI font families/pitch/pruning/end-selection versus accepted273; no names displayed'),indent=2)+'\n',encoding='utf-8')
print('PASS32 current owned font catalogs; ordered semantic bytes unchanged.')
