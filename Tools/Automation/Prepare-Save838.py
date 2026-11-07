"""Freeze the corrected restored-font owner/action proof in fresh838stages."""
from pathlib import Path
import ast,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save838'
for source,dest in [('Build-Save837.py','Build-Save838.py'),('Verify-Save837.py','Verify-Save838.py')]:
    s=(ROOT/'Tools/Automation'/source).read_text().replace('Save837','Save838').replace('BUILT837','BUILT838').replace('frozen837','frozen838')
    ast.parse(s)
    with (ROOT/'Tools/Automation'/dest).open('x',encoding='utf-8') as f:f.write(s)
with (OUT/'test-intent-A.json').open('x') as f:json.dump(dict(scope='Concrete837font gate correction:reuse same canonical font selection service;prepare actual reached node region before first frame without logical state mutation. Headless now drives same Map→Town input/action and asserts no late extension, plus all837affected Town/slot/boundary/normal frame/guard regressions. Fresh Unity exactbinary only after headless pass.',
    performance='Cold extension/setup not2saccepted. Ordinary map action must stay<33ms and all>16.67exported/ledgered. Preserve837failedrun and everycomponentmeasurement. No newnativecollection,guess/default,guardbypass,shippingwriter ororiginalmutation.'),f,indent=2);f.write('\n')
print('Prepared838fresh correction stages;837failed build/run evidence retained.')
