"""Prepare new publication tools; do not adopt or launch a profile."""
from pathlib import Path
import ast
ROOT=Path(__file__).resolve().parents[2]
for old,new in [('Preview-Save849.py','Preview-Save851.py'),('Launch-Save849.py','Launch-Save851.py'),('Adopt-Save849.py','Adopt-Save851.py')]:
    s=(ROOT/'Tools/Automation'/old).read_text().replace('Save849','Save851').replace('CodexLoad849','CodexLoad851').replace('PASS849','PASS851').replace('ADOPTED_SELECTED849','ADOPTED_SELECTED851')
    if old=='Adopt-Save849.py':
        anchor="wrapper.write_text(text.replace('Launch-Save836.py', 'Launch-Save851.py'))"
        assert s.count(anchor)==1
        s=s.replace(anchor,anchor+"\nmap_wrapper=ROOT/'Play Original Saves Map Mode Development.cmd'\nmap_text=map_wrapper.read_text();assert map_text.count('Launch-Save849.py')==1\nwith (OUT/'previous849-map-launcher.cmd').open('xb') as f:f.write(map_wrapper.read_bytes())\nmap_wrapper.write_text(map_text.replace('Launch-Save849.py','Launch-Save851.py'))")
    ast.parse(s)
    with (ROOT/'Tools/Automation'/new).open('x',encoding='utf-8') as f:f.write(s)
print('Prepared851preview/adoption/persistent-launch tools;no adoption/userplayer execution.')
