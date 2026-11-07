from pathlib import Path
import runpy,json
r=Path.cwd();a=r/'Tools/Artifacts/Room700/ProjectionA';a.mkdir()
project=runpy.run_path(str(r/'Tools/Automation/Project-UserFrames700.py'))['project']
header='tMs\tintervalMs\tupdateMs\tvmMs\tpresentMs\tscript\toffset\tname\tstopLabel\tframeGate\n'
fixture=a/'synthetic.tsv';fixture.write_text(header+'1\t20\t19\t3\t4\t17198\t19C0\tsentinel-name\tsentinel-label\tsentinel-gate\n'+'2\t10\t9\t3\t4\t17717\t75C\tsentinel-name\tsentinel-label\tsentinel-gate\n'+'3\tNaN\t9\t3\t4\t17717\t75C\tsentinel-name\tsentinel-label\tsentinel-gate\n'+'4\t10\t9\t3\t4\t17717\t75C\n',encoding='utf-8')
d=project(fixture);checks=0
def check(ok):
 global checks;checks+=1;assert ok
check(len(d['rows'])==2);check(d['rejectedRows']==2);check(len(d['slowFrames'])==1)
check(d['rows'][0]['scriptId']==17198);check(d['rows'][0]['offset']==0x19C0);check(d['rows'][1]['offset']==0x75C)
check('sentinel' not in json.dumps(d));check(set(d['rows'][0])=={'frame','tMs','intervalMs','updateMs','vmMs','presentMs','scriptId','offset'})
(a/'numeric-projection-tests.json').write_text(json.dumps(dict(status='PASS',checks=checks,scope='Synthetic numeric-only user journal projection, forbidden label/name omission, nonfinite/truncated-row rejection; no real user or protected data read.'),indent=2),encoding='utf-8')
print('PASS numeric projection',checks)
