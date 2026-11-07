from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
s=(ROOT/'Tools/Automation/Run-TimedManager745.py').read_text(encoding='utf-8').replace('Save745','Save746').replace('745stage','746stage').replace('frozen745','frozen746')
s=s.replace("[('manager745'", "[('sort746','--timed-sort746'),('manager745'")
with (ROOT/'Tools/Automation/Run-TimedSort746.py').open('x',encoding='utf-8') as f:f.write(s)
print('Prepared746exclusive pre/post sort runner.')
