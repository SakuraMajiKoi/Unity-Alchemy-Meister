from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
s=(ROOT/'Tools/Automation/Run-Save778A.py').read_text().replace('Save778/HeadlessA','Save778/HeadlessB').replace('frozen778HeadlessA','frozen778HeadlessB')
with (ROOT/'Tools/Automation/Run-Save778B.py').open('x',encoding='utf-8') as f:f.write(s)
print('PREPARED778B: runtime unchanged; missing test namespace imported')
