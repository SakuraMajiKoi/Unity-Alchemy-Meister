"""Frozen439 composition plus bounded multi-page owned data allocator."""
from pathlib import Path
import argparse,subprocess,sys,json,hashlib
root=Path.cwd();art=root/'Tools/Artifacts/CombatC3Animated';ap=argparse.ArgumentParser();ap.add_argument('--output-directory',required=True);out=(root/ap.parse_args().output_directory).resolve();assert out.is_relative_to(root/'Tools/Artifacts')
m=json.loads((art/'NativeMap1Book439Acceptance.json').read_text(encoding='utf-8-sig'));assert m['status']=='PASS_SCOPED_NATIVE_MAP1_BOOK_ORACLE'
for key in ('sources','static','reports','regressions','dependencies'):
 for r in m[key]:assert hashlib.sha256((root/r['path']).read_bytes()).hexdigest().upper()==r['sha256'].upper()
subprocess.run([sys.executable,str(root/'Tools/Automation/Generate-NativeMap1Book439Headers.py'),'--output-directory',str(out)],check=True)
p=out/'book432_helpers.h';s=p.read_text(encoding='utf-8');buffer=(root/'Tools/Native/CodecOverlapOracle/owned_book_buffer440.h').read_text(encoding='utf-8');s=s.replace('struct Allocation{',buffer+'\nstruct Allocation{',1).replace('std::unique_ptr<Page> page;size_t size;','std::unique_ptr<OwnedBookBuffer> page;size_t size;').replace('page(new Page(n)),size(n)','page(new OwnedBookBuffer(n)),size(n)').replace('n<=2048,"bounded positive allocation"','n<=1048576,"bounded positive allocation"');p.write_text(s,encoding='utf-8');print('PASS owned bounded multi-page allocator composed; no execution')
