"""Fresh839build/verification after concrete same-owner allocator correction."""
from pathlib import Path
import ast,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save839'
for source,dest in [('Build-Save838.py','Build-Save839.py'),('Verify-Save838.py','Verify-Save839.py')]:
    s=(ROOT/'Tools/Automation'/source).read_text().replace('Save838','Save839').replace('BUILT838','BUILT839').replace('frozen838','frozen839')
    ast.parse(s)
    with (ROOT/'Tools/Automation'/dest).open('x',encoding='utf-8') as f:f.write(s)
with (OUT/'test-intent-A.json').open('x') as f:json.dump(dict(scope='838font gate progressed to missing kind0 allocation policy.839binds existing Creator on-demand policy to same Keys owner;fresh test exports samples even on failure and asserts full Map navigation/day unchanged/no latefont extension/fresh allocation. Same Town/slot/boundary/normal/guard regressions. No nativecollection/new guessed constants or shippingwriter.'),f,indent=2);f.write('\n')
print('Prepared839fresh frozen correction;838failed binary/source remains retained.')
