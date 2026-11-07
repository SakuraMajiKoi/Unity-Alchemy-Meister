"""Keep the instrumented reproduction distinct from a corrected acceptance run."""
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
text=(ROOT/'Tools/Automation/Test-TitleRestoreField855.py').read_text()
text=text.replace('PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY','CAPTURED_MINIMAP_REPRO_DIAGNOSTIC')
text=text.replace("                status='CAPTURED_MINIMAP_REPRO_DIAGNOSTIC';break", """                phases=re.findall(r'CANONICAL_MINIMAP863 stage=(before|phase0|phase1) hidden=(True|False) flags=(\\d+) activeRecords=(\\d+)',log)
                assert [(p[0],p[1],int(p[3])) for p in phases]==[('before','False',5),('phase0','True',0),('phase1','False',5)]
                outcome['diagnosticPhases']=phases
                status='CAPTURED_MINIMAP_REPRO_DIAGNOSTIC';break""")
text=text.replace('No native/fulloutcome/allprofiles/physicalinput/fullrollback/persistence/2s/33ms acceptance.', 'DIAGNOSTIC ONLY: intermediate flags/records/buffers captured on unchanged862productionrenderer;known reported visible failure is not closed. No corrected visibility/native/fulloutcome/allprofiles/physicalinput/fullrollback/persistence/2s/33ms acceptance.')
with (ROOT/'Tools/Automation/Test-TitleMinimap863.py').open('x',encoding='utf-8',newline='\n') as f:f.write(text)
print('Prepared diagnostic-only Unity minimap reproduction harness.')
