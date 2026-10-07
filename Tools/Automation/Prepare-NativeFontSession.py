"""Capture owned x86 GDI oracles for current display environment; immutable older captures stay intact."""
from pathlib import Path
import hashlib,json,shutil,struct,subprocess,sys

root=Path.cwd();output=Path(sys.argv[1]).resolve()
assert output.is_relative_to(root)
output.mkdir(exist_ok=False)
base=root/'Tools/Artifacts/CombatC3Animated'
reports=[]
for name,fixture,exe in [
    ('font','NativeFont259Physical/x86','font_preparation_probe.exe'),
    ('metrics','NativeTextShadow265DpiAwareProbe/x86','font_metrics_probe.exe')]:
    source=base/fixture;destination=output/name;destination.mkdir()
    shutil.copyfile(source/'input.bin',destination/'input.bin')
    for repeat in range(2):
        result=subprocess.run([str(source/exe),str(destination/'input.bin'),str(destination/f'repeat-{repeat}.bin')],capture_output=True,timeout=60,creationflags=0x08000000)
        (destination/f'probe-{repeat}.stdout.log').write_bytes(result.stdout)
        (destination/f'probe-{repeat}.stderr.log').write_bytes(result.stderr)
        assert result.returncode==0,'Owned GDI capture failed'
    current=(destination/'repeat-0.bin').read_bytes();assert current==(destination/'repeat-1.bin').read_bytes(),'Current GDI capture is not repeatable'
    previous=(base/('NativeFontMetrics263Final/x86' if name=='metrics' else fixture)/'repeat-0.bin').read_bytes()
    assert len(current)==len(previous)
    allowed=set();at=4
    for font in range(12):
        # Device digitization metadata can change with the display/font realization environment.
        allowed.update(range(at+36,at+44))
        assert struct.unpack_from('<ii',current,at+36)[0]>0 and struct.unpack_from('<ii',current,at+36)[1]>0
        at+=56
        if name=='metrics':at+=18*28
        else:
            for glyph in range(48):
                bitmap_bytes=struct.unpack_from('<I',current,at+20)[0]
                at+=24+bitmap_bytes+16384
    assert at==len(current)
    changes=[n for n,(a,b) in enumerate(zip(previous,current)) if a!=b]
    assert all(n in allowed for n in changes),'Native geometry/extent/bitmap/pixels changed: requires new correctness review'
    if name=='font':
        result=subprocess.run([sys.executable,str(root/'Tools/Automation/Compare-NativeFontPreparation.py'),'compare',str(destination)],capture_output=True,timeout=60,creationflags=0x08000000)
        (destination/'independent.stdout.log').write_bytes(result.stdout);(destination/'independent.stderr.log').write_bytes(result.stderr)
        assert result.returncode==0,'Independent complete pixel comparison failed'
    reports.append(dict(name=name,sha256=hashlib.sha256(current).hexdigest().upper(),ownedExeSha256=hashlib.sha256((source/exe).read_bytes()).hexdigest().upper(),inputSha256=hashlib.sha256((source/'input.bin').read_bytes()).hexdigest().upper(),changedMetadataBytes=changes,semanticBytesUnchanged=True))
(output/'identity.json').write_text(json.dumps(dict(status='PASS',reports=reports,scope='Fresh owned x86 GDI captures; all geometry/extents/bitmaps/complete pixels must equal accepted captures; only device digitization metadata may differ'),indent=2),encoding='utf-8')
