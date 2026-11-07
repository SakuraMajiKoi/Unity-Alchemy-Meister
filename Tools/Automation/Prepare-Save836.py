"""Freeze the manual-startup fix and explicit guarded old-branch reproduction."""
from pathlib import Path
import json,hashlib,uuid,ast
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save836';assert (OUT/'user-startup-failure-A.json').is_file()
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
old=json.loads((ROOT/'Tools/Artifacts/Save834/HeadlessA/intent.json').read_text());changed=[]
for pin in old['sources']:
    p=ROOT/pin['path']
    if p.is_file() and sha(p)!=pin['sha256']:
        assert p.suffix=='.cs' and p.read_text(encoding='utf-8-sig').lstrip().startswith('#if UNITY_5_3_OR_NEWER'),pin['path']
        changed.append(dict(path=pin['path'],sha256=sha(p),scope='Unity-only;unchanged headless834core proof reused.'))
with (ROOT/'Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.Manual836.cs.meta').open('x') as f:f.write('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
with (OUT/'core-reuse-A.json').open('x') as f:json.dump(dict(status='UNCHANGED_HEADLESS_CORE',evidence='Tools/Artifacts/Save834/VerifiedA/execution.json',sha256=sha(ROOT/'Tools/Artifacts/Save834/VerifiedA/execution.json'),changed=changed,newUnityOnly='Sys4CanonicalFieldDevelopment.Manual836.cs',scope='No new native code/format/opcode/VM change;actual guarded Unity startup tests are required. No fresh headless run claimed.'),f,indent=2);f.write('\n')
s=(ROOT/'Tools/Automation/Test-TitleRestore835Handoff.py').read_text()
s=s.replace('assert mode in ("input","failure")','assert mode in ("manual","legacy")')
s=s.replace("'--canonical-title-restore835-input-test' if mode=='input' else '--canonical-title-restore835-failure-test'","'--canonical-title-restore836-startup-test' if mode=='manual' else '--canonical-title-restore836-legacy-repro'")
s=s.replace('outcome=None;rawFailure=None','outcome=None;rawFailure=None;stageSeenAt=None')
start=s.index("            if mode=='failure'");end=s.index("            if 'CANONICAL_RESTORE834_COMPLETE",start)
s=s[:start]+'''            stages=re.findall(r'CANONICAL_MANUAL836_STAGE source=(\\S+) opcode=([0-9A-F]+) byte=(\\d+) initializing=(True|False) handedOff=(True|False) publications=(\\d+) legacy=(True|False) guarded=True',log)
            if stages and stageSeenAt is None:stageSeenAt=time.monotonic()
            if mode=='legacy' and stageSeenAt is not None and time.monotonic()-stageSeenAt>8:
                assert 'CANONICAL_MANUAL836_TITLE_READY' not in log and stages[-1][3]=='True' and stages[-1][4]=='False'
                outcome=dict(stage=stages[-1],visibleTitle=False,loadingOverlay=True,manualStartupBranch=True)
                status='REPRODUCED_835_MANUAL_STARTUP_STALL';break
'''+s[end:]
s=s.replace("assert mode=='input' and 'CANONICAL_RESTORE835_WINDOW", "assert mode=='manual' and 'CANONICAL_MANUAL836_TITLE_READY visible=True initializing=False inputHandedOff=True manualStartupBranch=True guarded=True' in log\n                assert 'CANONICAL_RESTORE835_WINDOW")
s=s.replace("'PASS_REJECT_ROLLBACK_AND_RETAINED_FAILED_AUTHORITY'","'REPRODUCED_835_MANUAL_STARTUP_STALL'")
s=s.replace('original-save835activation','original-save836manualstartup')
ast.parse(s)
with (ROOT/'Tools/Automation/Test-TitleRestore836Startup.py').open('x') as f:f.write(s)
with (OUT/'test-intent-A.json').open('x') as f:json.dump(dict(changed='Manual startup services existing initializationcontroller on nonTitletraces;Titlehandoff remains exclusive before manualcontrol. Explicit guarded test counterpart follows same manual startup branch;oldbranch reproduction can opt out only in diagnostic. AfterTitlehandoff,owned-window binds and snapshots selectslot5 through production capture/filter,thennormalday/settledframe/retirement.',
    tests='BuildUnity836once;exactbinary oldbranchstallreproonce plusfixedmanualbranchvisibleTitle→handoff→nativeLoad→samewindowbind→day0→1→settledframe/retirement. Reuseunchanged834headlesscore and835nativeLoadguards.',
    safety='No userlauncher/runtime/log inspection;all diagnosticsguarded/hidden/inplayersnapshots/ownedframebuffers/timeouts. No original/savewrites. Everycompleteover16.67ledgered;2s/C3remainopen.'),f,indent=2);f.write('\n')
print('Prepared836guarded legacy/fixed same-manual-startup tests;core834reused,build once.')
