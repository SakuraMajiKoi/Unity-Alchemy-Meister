"""Move the verified895input-only driver into shared canonical diagnostics."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save896';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
proof=ROOT/'Tools/Artifacts/Save895/VerifiedA/execution.json';assert json.loads(proof.read_text())['status']=='PASS_PRIVATE_GUARDED_STORY_ACTION'
with (OUT/'test-intent-A.json').open('x',encoding='utf-8') as f:json.dump(dict(reason='895one dialogue click reaches actual BUNKIchoicewait with exactlyone completion and freshguardedframe;now share the same input-only algorithm with actualTitle. New runtime diagnostic helper is capability-gated by the prepared private storyguard. NewUnity-only flag attaches movie/frame/firstPresent/action and composite frameowner retirement;never GameSession/adoption.',reused=[dict(path=p,sha256=sha(ROOT/p)) for p in ['Tools/Artifacts/Save892/VerifiedA/execution.json','Tools/Artifacts/Save895/VerifiedA/execution.json']],reachability='New shared-helper original66probe,capture/source caller guards,then freshUnity actualTitle/66/firstframe/one click/settledchoice/ordered allowner retirement. Existing default construction diagnostic and four875profiles unchanged.',limits='Private guarded firstframe/ordinaryinput,not normalUnityUpdate/activeadoption/user/native/persistence/writers/2s/C3 acceptance. Allmeasuredcosts retained;agents never expose realstorypixels/text/voices.'),f,indent=2)
for kind in ('Build','Verify'):
    body=(ROOT/f'Tools/Automation/{kind}-Save895.py').read_text(encoding='utf-8').replace('Save895','Save896').replace('BUILT895','BUILT896').replace('frozen895','frozen896').replace('Frozen895','Frozen896')
    if kind=='Verify':
        a=body.index('    for name,mode in [');b=body.index(':\n',a)
        body=body[:a]+"    for name,mode in [('storyContinuation','--restore-story-continuation896'),('caller','--native-caller736'),('guard','--canonical-guard567')]"+body[b:]
        body=body.replace('PASS_PRIVATE_GUARDED_STORY_ACTION','PASS_PRIVATE_SHARED_STORY_CONTINUATION')
    body=body.replace('893test-only ordinary guarded story dialogue input. Reuse unchanged892runtime/full14-stage shared proof','896shared canonical capability-gated diagnostic dialogue helper. Reuse892full14-stage shared guard/frame/default-runtime proof;newUnity-only ownership path separately pending')
    with (ROOT/f'Tools/Automation/{kind}-Save896.py').open('x',encoding='utf-8') as f:f.write(body)
body=(ROOT/'Tools/Automation/Test-TitleStory888.py').read_text(encoding='utf-8')
body=body.replace("'--canonical-original-story888-construction']","'--canonical-original-story888-construction','--canonical-original-story896-continuation']")
needle="                assert 'CANONICAL_STORY888_SESSION_RETIRED"
idx=body.index(needle)
extra="""                continuation=re.search(r'CANONICAL_STORY896_CONTINUATION status=PASS firstOpcode=6E firstByte=84808 before=0 after=1 outcome=authored-choice-wait source=BUNKI.BIN opcode=C8 byte=3272 complete=(\\d+) captures=(\\d+) guarded=True blackEvidence=True sceneReadback=False adoption=False shippingLoad=False',log)
                assert continuation,'Missing authentic guarded story frame/one-click/choice readiness proof'
                assert int(continuation[1])>0 and int(continuation[2])>=3
                assert 'CANONICAL_STORY896_OWNER_RETIRED frameOwner=True session=True sound=True timing=True callerUnchanged=True guarded=True adoption=False shippingLoad=False' in log
                outcome.update(completeActionFrames=int(continuation[1]),captures=int(continuation[2]),ordinaryAcknowledgements=1,settled='authored-choice-wait')
"""
body=body[:idx]+extra+body[idx:]
body=body.replace('PASS_ACTUAL_TITLE_STORY_CONSTRUCTION_ONLY','PASS_ACTUAL_TITLE_PRIVATE_GUARDED_STORY_CONTINUATION')
body=body.replace('no scene/rawframe capture','no real scene/rawframe capture')
body=body.replace('No ordinary restored frame,adoption,gameplay,writers,native/2s/C3acceptance.','Private guarded firstframe andone native acknowledgement/settledchoice;no normalUnityUpdate/adoption/user/native/writers/2s/C3acceptance.')
body=body.replace('888actual Title story construction','896actualTitle guarded story continuation')
with (ROOT/'Tools/Automation/Test-TitleStory896.py').open('x',encoding='utf-8') as f:f.write(body)
print('Prepared896shared guarded continuation/actualTitle/composite frameowner lifetime;no activeadoption grant.')
