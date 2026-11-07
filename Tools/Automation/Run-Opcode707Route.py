"""Reuse bounded owned guarded runners; add ID-only audit flag to their pinned intent."""
from pathlib import Path
import builtins,sys
r=Path.cwd();script=sys.argv[1];assert script in ['Test-Church707.py','Test-Enhance705.py','Test-CodexVisualNovel679.py','Test-CodexArena684.py','Test-CodexTown683.py','Test-CodexTitle688.py','Test-CodexExtra690.py','Test-CodexRoom700.py','Test-Collection704.py','Test-GalleryClothing704.py','Test-CodexRoom695.py']
args=sys.argv[2:];sys.argv=[str(r/'Tools/Automation'/script)]+args
def compile_audit(source,filename,mode,*args,**kwargs):
 if isinstance(source,str) and 'assert sha(Path(cmd[0]))' in source and "cmd += ['--canonical-opcode-audit707']" not in source:
  source=source.replace('assert sha(Path(cmd[0]))',"assert '--user-room-presentation700' not in cmd, 'Agent audit always retains guards'\ncmd += ['--canonical-opcode-audit707']\nassert sha(Path(cmd[0]))")
 if isinstance(source,str) and script=='Test-CodexVisualNovel679.py':
  # No named-state writes needed by this input-only audit; discard old slot flag.
  source=source.replace("'--canonical-workshop-state-write',slot,",'')
 return builtins.compile(source,filename,mode,*args,**kwargs)
source=Path(sys.argv[0]).read_text(encoding='utf-8');exec(compile_audit(source,sys.argv[0],'exec'),dict(__file__=sys.argv[0],__name__='__main__',compile=compile_audit))
