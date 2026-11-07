"""Unity-only failure/manual-input followup;reuse frozen834 unchanged non-Unity core proof."""
from pathlib import Path
import json,hashlib,ast,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save835';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
old=json.loads((ROOT/'Tools/Artifacts/Save834/HeadlessA/intent.json').read_text());changed=[]
for pin in old['sources']:
    p=ROOT/pin['path']
    if p.is_file() and sha(p)!=pin['sha256']:
        assert p.suffix=='.cs' and p.read_text(encoding='utf-8-sig').lstrip().startswith('#if UNITY_5_3_OR_NEWER'),pin['path']
        changed.append(dict(path=pin['path'],before=pin['sha256'],after=sha(p),scope='Entire file excluded from headless compilation;actualUnity835mustverify.'))
new=ROOT/'Ported Game/Assets/Scripts/Sys4CanonicalRestoreLive835.cs';assert new.read_text().startswith('#if UNITY_5_3_OR_NEWER')
with new.with_suffix('.cs.meta').open('x') as f:f.write('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
with (OUT/'core-reuse-A.json').open('x') as f:json.dump(dict(status='UNCHANGED_NON_UNITY_CORE_REUSED',prior='Tools/Artifacts/Save834/VerifiedA/execution.json',priorSha256=sha(ROOT/'Tools/Artifacts/Save834/VerifiedA/execution.json'),changed=changed,newUnityOnly=new.relative_to(ROOT).as_posix(),
    scope='No non-Unity body or headless test changed after verified834. No new headless run claimed. ActualUnity835positive/negative/live-window-binding tests required.'),f,indent=2);f.write('\n')
s=(ROOT/'Tools/Automation/Test-TitleRestore834Handoff.py').read_text()
s=s.replace('build,name=sys.argv[1:]','build,name,mode=sys.argv[1:]\nassert mode in ("input","failure")')
s=s.replace("'--canonical-title-restore834-test'","'--canonical-title-restore835-input-test' if mode=='input' else '--canonical-title-restore835-failure-test'")
needle="            if 'CANONICAL_RESTORE834_COMPLETE"
at=s.index(needle)
s=s[:at]+'''            if mode=='failure' and 'CANONICAL_RESTORE835_EXPECTED_FAILURE oldOwnerRetired=True candidateRetained=True consumerDisabled=True authorityHeld=True guarded=True shippingLoad=False' in log:
                assert 'CANONICAL_RESTORE835_REJECT rejected=True oldOwnerUnchanged=True candidateOnlyIntervention=True guarded=True shippingLoad=False' in log
                status='PASS_REJECT_ROLLBACK_AND_RETAINED_FAILED_AUTHORITY';outcome=dict(expectedFailure=True,oldOwnerRetired=True,candidateRetained=True,consumerDisabled=True,authorityHeld=True);break
'''+s[at:]
s=s.replace("                status='PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY';break",'''                assert mode=='input' and 'CANONICAL_RESTORE835_WINDOW boundAfterOldRetirement=True sameDevice=True guarded=True shippingLoad=False' in log
                assert 'CANONICAL_RESTORE835_REJECT rejected=True oldOwnerUnchanged=True candidateOnlyIntervention=True guarded=True shippingLoad=False' in log
                assert 'CANONICAL_RESTORE835_DUPLICATE rejected=True activeOwnerUnchanged=True guarded=True shippingLoad=False' in log
                status='PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY';break''')
s=s.replace("if status!='PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY':","if status not in ('PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY','PASS_REJECT_ROLLBACK_AND_RETAINED_FAILED_AUTHORITY'):")
s=s.replace("sys.exit(0 if status=='PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY' else 1)","sys.exit(0 if status in ('PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY','PASS_REJECT_ROLLBACK_AND_RETAINED_FAILED_AUTHORITY') else 1)")
s=s.replace('original-save834activation','original-save835activation')
ast.parse(s)
with (ROOT/'Tools/Automation/Test-TitleRestore835Handoff.py').open('x') as f:f.write(s)
with (OUT/'intent-A.json').open('x') as f:json.dump(dict(changes='Unity-only:real owned-window input attaches after predecessor retirement;persistent manual profile;changed-candidate rejection/oldstate rollback check;duplicateclaim refusal;controlled post-retirement failure retains authority/candidate/disabledconsumer;clear transferred staticdriver;export all precommit slow-probe costs.',
    tests='Reuse834unchangedheadlesscorebyverifiedpins/preprocessorproof;freshpinnedUnity835build once,thenpositiveinputbinding/action/retirement and negativehandoverfail-closed cases on exactsamebinary. Agent staysguarded,hidden,usesin-player pointer snapshots. No physicalinput/focus/globalinput/desktopcapture.',
    acceptance='Manualprofilewillrequireuserphysicalentryconfirmationafterverifiedbuild/launcher. RepeatednativeLoadUI/wholecorpus/native/persistence/writing/2s/C3remainopen. Currentuser709Cuntilnewprofileoffered.'),f,indent=2);f.write('\n')
print('Prepared835Unity-onlyproofreuse,positive/negativehandoverandpersistentmanualprofile;noacceptanceyet.')
