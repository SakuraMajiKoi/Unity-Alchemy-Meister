"""Require actual Title/originalTown ordinary input,state and post-action framebuffer on one guarded player."""
from pathlib import Path
import ast
ROOT=Path(__file__).resolve().parents[2]
s=(ROOT/'Tools/Automation/Test-TitleRestore828.py').read_text()
s=s.replace("cmd.append('--canonical-shared-startup767-test')","cmd.append('--canonical-shared-startup767-test')\ncmd.append('--canonical-title-restore829-test')")
old="if joined is None or int(joined[4])!=9 or 'CANONICAL_RESTORE791_AUX sources=' not in log:"
assert old in s;s=s.replace(old,"if joined is None or 'CANONICAL_RESTORE829_INIT blockResets=9 beforeOrdinary=True guarded=True adoption=False' not in log or 'CANONICAL_RESTORE791_AUX sources=' not in log:")
needle="                        status='FAIL_FRAMEBUFFER_WITNESS';break"
assert needle in s
s=s.replace(needle,needle+r'''
                    action=re.search(r'CANONICAL_RESTORE829_ACTION before=(-?\d+) after=(-?\d+) click=(True|False) presents=(\d+) hit=(-?\d+) x=(-?\d+) y=(-?\d+) sha256=([0-9a-f]{64}) source=(\S+) opcode=([0-9A-F]+) byte=(\d+) milliseconds=([0-9.]+) callerUnchanged=True guarded=True adoption=False shippingLoad=False',log)
                    if action is None or int(action[2])!=int(action[1])+1 or action[3]!='True' or int(action[4])<1 or action[9]!='TOWN.BIN':
                        status='FAIL_ORDINARY_RESTORED_ACTION';break
                    boundary['action829']=dict(zip(('before','after','click','presents','hit','x','y','sha256','source','opcode','byte','milliseconds'),action.groups()))
                    changed=OUT/'Reference/restore829.rgba'
                    if not changed.is_file() or changed.stat().st_size!=raw.stat().st_size or sha(changed)!=action[8] or action[8]==first[7]:
                        status='FAIL_ACTION_FRAMEBUFFER_WITNESS';break
''')
s=s.replace('plus exact private guarded Town first framebuffer restore828.rgba','plus exact private guarded Town first framebuffer restore828.rgba and post-one-day restore829.rgba')
s=s.replace('First private canonical frame/native Present+same owned framebuffer verified. No ordinary action/Title adoption/resumed-player/native/performance acceptance.',
    'First native frame plus ordinary authored one-day pointer/hit/press/release action,+1elapsed state,and distinct fresh ownedTownframebuffer. Actual private gameplay continuation;no activeTitle adoption/native/persistence/performance acceptance.')
s=s.replace("status='PASS_ACTUAL_CALLER_PRIVATE_RESTORATION';break","status='PASS_ACTUAL_RESTORED_TOWN_INPUT_AND_FRAME';break")
s=s.replace("('PASS_ACTUAL_CALLER_PRIVATE_RESTORATION','PASS_DEFAULT_ROW_REJECTED')","('PASS_ACTUAL_RESTORED_TOWN_INPUT_AND_FRAME','PASS_DEFAULT_ROW_REJECTED')")
assert 'PASS_ACTUAL_RESTORED_TOWN_INPUT_AND_FRAME' in s
# All failures retain their completed stdout/log/execution and enter the registry.
s=s.replace("sys.exit(0 if status in",r'''
if status not in ('PASS_ACTUAL_RESTORED_TOWN_INPUT_AND_FRAME','PASS_DEFAULT_ROW_REJECTED'):
    import runpy
    hygiene=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=hygiene['load'](ROOT,'Doc/WorkflowFailures.json')
    failure=OUT/'execution.json';rawFailure=(OUT/'Player.log').read_text(encoding='utf-8-sig',errors='replace') if (OUT/'Player.log').exists() else status
    hygiene['record_failure'](ROOT,dict(test='Actual original-save829Towninput/action',build=build,subsystem='native-save-load',classification='Retained actual player/input/outcome failure',normalized_signature=status,raw_signature=rawFailure,
        evidence=dict(path=failure.relative_to(ROOT).as_posix(),sha256=sha(failure))),registry);hygiene['save'](ROOT,'Doc/WorkflowFailures.json',registry)
sys.exit(0 if status in''')
ast.parse(s)
with (ROOT/'Tools/Automation/Test-TitleRestore829Action.py').open('x',encoding='utf-8') as f:f.write(s)
print('Prepared829actualinput/state/frame verifier; exact initial9reset marker; every failed player retained.')
