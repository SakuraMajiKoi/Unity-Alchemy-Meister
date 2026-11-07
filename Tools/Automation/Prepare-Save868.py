"""Final frozen correction with separate diagnostic pixels and normal frame costs."""
from pathlib import Path
import json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save868';OUT.mkdir(exist_ok=False)
for kind in ('Build','Verify'):
    old=ROOT/f'Tools/Automation/{kind}-Save867.py';new=ROOT/f'Tools/Automation/{kind}-Save868.py'
    text=old.read_text().replace('Save867','Save868').replace('BUILT867','BUILT868').replace('frozen867','frozen868')
    with new.open('x',encoding='utf-8',newline='\n') as f:f.write(text)
with (OUT/'test-intent-A.json').open('x',encoding='utf-8') as f:json.dump(dict(reason='Native owner erase correction crosses ADV reset/history/digits and candidate background receipt. Run pure span/ADV336/VN679controls plus Field hiddenpixels/Map/Town/caller/boundary/normalHost/guard once on frozen868headless. Build exactUnityonce,then Field pixel-diagnostic and normal-performance profiles plus Map/Town regressions on samebinary.',pixelProof='Explicit --canonical-minimap863-pixel-test is guarded-test-only. Hash current before/hidden/restored raw buffers and require native backdrop/opaque known canvas/zero minimap records/hidden-region native background color. Preserve complete diagnostic measurements;readback overhead is not representative game-frame cost.',performanceProof='Same exact binary/default diagnostic driver uses authored span membership/input only,without extra diagnostic GPU readbacks. Keep normal native first/final presentation witnesses,complete journals and33ms gate/all>16.67ledger. Userprofile has no test driver/timed exit or diagnostic flags.',unused867='Build867completed but not executed;additional diagnostic/performance separation required sourcechange before exactfinalverification. No retry/rebuild of populated artifact;867evidence retained as built-only.',limits='No newnativecollection,globalinput/focus/desktop/protectedcontent ororiginalsavewrites. Shippingwriters/fullgraph/native/corpus/persistence/2s/C3remainopen.'),f,indent=2)
text=(ROOT/'Tools/Automation/Test-TitleRestoreField855.py').read_text()
text=text.replace("assert mode in (\"map\",\"town\",\"field\")", "pixels=mode=='field_pixels'\nif pixels:mode='field'\nassert mode in (\"map\",\"town\",\"field\")")
text=text.replace("if mode=='field':cmd+=['--canonical-original-field855']", "if mode=='field':cmd+=['--canonical-original-field855']\nif pixels:cmd+=['--canonical-minimap863-pixel-test']")
needle="                    outcome['firstFieldSha256']=first[1]"
assert text.count(needle)==1
text=text.replace(needle,needle+"""
                    outcome['pixelDiagnostic']=pixels
                    if pixels:
                        for stage,hidden,count in [('before','False','5'),('phase0','True','0'),('phase1','False','5')]:
                            line=next(x for x in log.splitlines() if x.startswith('CANONICAL_MINIMAP863 stage='+stage+' '))
                            assert 'hidden='+hidden+' ' in line and 'activeRecords='+count+' ' in line
                            assert 'backdropPresent=True savedBackdropPresent=True ' in line and 'canvasDefined=True canvasAllWhite=True ' in line
                            assert 'uniformBackdrop='+('True' if stage=='phase0' else 'False')+' canCheckUniformBackdrop=True ' in line
                            digest=re.search(r' sha256=([0-9a-f]{64}) ',line)[1]
                            raw=OUT/('Reference/minimap863-'+stage+'.rgba');assert raw.stat().st_size==1024*576*4 and sha(raw)==digest
                        outcome['intermediatePixelsVerified']=True
                    else:
                        assert 'CANONICAL_MINIMAP868_STATE phase=0 activeRecords=0 diagnosticReadbacks=False guarded=True' in log
                        assert 'CANONICAL_MINIMAP868_STATE phase=1 activeRecords=5 diagnosticReadbacks=False guarded=True' in log
                        assert 'CANONICAL_MINIMAP863 stage=' not in log
""")
text=text.replace('Actual original-save Field855 ','Actual original-save868 ')
with (ROOT/'Tools/Automation/Test-TitleRestore868.py').open('x',encoding='utf-8',newline='\n') as f:f.write(text)
print('Prepared868 frozen correction and distinct exact-binary pixel/performance profiles.')
