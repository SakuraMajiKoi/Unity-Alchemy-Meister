"""Derive the bounded Field-batch ledger writer from the accepted853 schema."""
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
text=(ROOT/'Tools/Automation/Ledger-Save853.py').read_text()
text=text.replace("Save853/BudgetA", "Save862/BudgetA").replace("milestone='853'", "milestone='862'")
text=text.replace("['850','851','852','853']", "[str(i) for i in range(854,863)]")
text=text.replace("['CodexLoad853MapPlayerA','CodexLoad853TownPlayerA']", "['CodexLoad862FieldPlayerA','CodexLoad862MapPlayerA','CodexLoad862TownPlayerA']")
text=text.replace("assert len(active)==2", "assert len(active)==3")
needle="    p=root/'map837/restore-map839-first.json'"
assert text.count(needle)==1
text=text.replace(needle,"""    p=root/'field855/restore-field855-first.json'
    if p.exists():
        d=read(p);files.append(p);count+=d['CompleteFrameCount'];maximum=max(maximum,d['MaximumFrameMilliseconds'])
        samples.extend(dict(phase='Fieldfirst',ms=x['Milliseconds'],sample=x) for x in d['frames'])
    p=root/'field855/restore-field855-action.json'
    if p.exists():
        d=read(p);files.append(p);count+=d['complete'];maximum=max(maximum,d['maximum'])
        samples.extend(dict(phase='Fieldaction',ms=x['ms'],sample=x) for x in d['samples'])
"""+needle)
text=text.replace('838Mapfirst/action measurements were lost before exception export and remain explicitly unknown;not reconstructed from other runs.', '855compilefailure and856–860source-initstops occurred before ordinary-frame sampling;861failedaction retained complete samples. Historical838lost samples remain unknown,not reconstructed.')
text=text.replace('838failed Map first/action samples remain unavailable.', '861failed action is retained and remains failed;its frame timings do not make it pass. Historical838missing samples remain unknown.')
path=ROOT/'Tools/Automation/Ledger-Field862.py'
with path.open('x',encoding='utf-8',newline='\n') as f:f.write(text)
print('Prepared862 complete retained Field/Map/Town ledger writer; not executed.')
