"""Guarded live-clock reproduction of the user Room transition stall."""
from pathlib import Path
import json,runpy,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/Room701';p=r/'Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.cs';s=p.read_text(encoding='utf-8');(a/'field-development-before.cs.txt').write_bytes(p.read_bytes())
def change(old,new):
 global s
 assert s.count(old)==1,old;s=s.replace(old,new)
change('private static bool userRoomPresentation700;','private static bool roomLiveClock701,roomClockDetached701;private static int roomTransitionSamples701;\n    private static bool userRoomPresentation700;')
change('userRoomPresentation700=Sys4UserRoomPresentation700.Read(args);','userRoomPresentation700=Sys4UserRoomPresentation700.Read(args);\n        roomLiveClock701=Array.IndexOf(args,"--canonical-room701-live-clock")>=0;')
change('if(roomTest689.Length!=0&&!roomDevelopment689)throw','if(roomLiveClock701&&(userRoomPresentation700||roomTest689 is not ("gallerynavigation" or "replayrepeat")||!replayPlayback698))throw new ArgumentException("Room701 requires guarded input-only collection diagnostic");\n        if(roomTest689.Length!=0&&!roomDevelopment689)throw')
change('else client.DevelopmentTiming!.BeginInitializationPass(','else if(client.DevelopmentTiming!.IsInitializing)client.DevelopmentTiming.BeginInitializationPass(')
change('client.DevelopmentTiming!.CompleteInitialization(timer);client.Game.StopRecordingCanonicalDevelopmentInputs();','if(!roomClockDetached701)client.DevelopmentTiming!.CompleteInitialization(timer);client.Game.StopRecordingCanonicalDevelopmentInputs();')
change('var tick=view.LastTick.Value;var trace=tick.Trace;','''var tick=view.LastTick.Value;var trace=tick.Trace;
        if(roomLiveClock701&&!roomClockDetached701&&trace.ActiveScriptName=="TITLE.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,1052))
        {
            var owner=client.Prepared.Core.Vm;var timing=owner.TimerState;
            if(client.Game.CanonicalWorkPending||client.Prepared.Movies!.Runtime.HasPendingHostWork||owner.NativeHostCallbackActive||!Sys4CanonicalDevelopmentTiming.CanObserveFieldBoundary(false,timing.HasYieldRequest,timing.NativeSleepPending,timing.NativeShortSleepPending))return;
            client.DevelopmentTiming!.CompleteInitialization(timing);client.Game.StopRecordingCanonicalDevelopmentInputs();view.DevelopmentInitializing=false;roomClockDetached701=true;
            UnityEngine.Debug.Log("ROOM701_LIVE_CLOCK detached; staged input through existing production admission; output quarantine retained");
        }
        if(roomLiveClock701&&trace.ActiveScriptId==17739&&trace.StopByteOffset==0x197C&&++roomTransitionSamples701%128==1)
        {
            var owner=client.Prepared.Core.Vm;var transition=owner.NativeTargetTransition!;var timer=transition.Timer;
            UnityEngine.Debug.Log("ROOM701_TRANSITION samples="+roomTransitionSamples701+" mode="+transition.Mode1FBC+" alpha="+transition.Alpha1FB8+" step="+transition.Step2028+" frames="+transition.FrameCount+" flags="+owner.NativeHostFlagsA5198.ToString("X")+" origin="+timer.Origin+" duration="+timer.Duration+" next="+timer.NextTick+" elapsed="+timer.Elapsed+" late="+timer.Lateness+" disabled="+timer.Disabled);
        }''')
p.write_text(s,encoding='utf-8')
h=runpy.run_path(str(r/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](r,'Doc/WorkflowFailures.json');sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
observations=a/'user-observations.json';sig='User700A Gallery/Replay entry stops at background; numeric journals retain ROOM17739 offset197C opcode25 before collection script entry. Appendix confirmed.'
h['record_failure'](r,dict(test='Room701-user-collection-stall',subsystem='Room701',build='CodexRoom700A',classification='observed-failure',normalized_signature=sig,raw_signature=sig,evidence=dict(path=observations.relative_to(r).as_posix(),sha256=sha(observations))),registry)
tooling=dict(scope='Owned read-only tooling failures, no game failure',errors=['Numeric analysis reread the same JSON inside a per-row comprehension (quadratic work); terminated only exact-matched owned Python PID3136, then parsed each file once. No user process touched.','Get-Content Doc/Game Systems/NativeTargetTransition.md failed: path does not exist. Used existing Doc/CombatNativeTargetCommands.md and pinned opcode025 handler/setup/pump references.'])
q=a/'tooling-errors.json';q.write_text(json.dumps(tooling,indent=2),encoding='utf-8');h['record_failure'](r,dict(test='Room701-analysis-tooling',subsystem='Room701',build=None,classification='observed-failure',normalized_signature='Room701 read-only quadratic analysis and guessed reference path',raw_signature=json.dumps(tooling),evidence=dict(path=q.relative_to(r).as_posix(),sha256=sha(q))),registry);h['save'](r,'Doc/WorkflowFailures.json',registry)
ledger=r/'Doc/FrameBudgetLedger.json';data=json.loads(ledger.read_text());assert not any(e['id']=='FB-066' for e in data['entries'])
entry=dict(id='FB-066',status='open',title='Room701 collection entry correction and user numeric-only timing',match={'driver':'canonical-room701'},where='Complete numeric-only projected user700 rows and subsequent guarded701 diagnostic/acceptance frames; no unguarded user labels/images/voices inspected.',likelyCause='Mixed preparation/loading/active costs; user transition remains pending and needs owner/timer diagnosis.',likelySolution='Correct the first native/preparation ownership mismatch, then attribute slow active frames without changing authored waits.',failureIds=[],observations=[])
for q in sorted(a.glob('CodexRoom700User-*-numeric.json')):
 d=json.loads(q.read_text());slow=d['slowFrames'];maximum=max((max(x['intervalMs'],x['updateMs']) for x in slow),default=0);entry['observations'].append(dict(run=q.relative_to(r).as_posix(),ms=maximum,note='Every complete >16.67ms numeric row retained in slowFrames; mixed user setup/active scope, hard33ms open.'))
 if maximum>=33:
  sig='User numeric-only projection exceeds hard33ms; mixed scope, max'+str(maximum)+'ms'
  entry['failureIds'].append(h['record_failure'](r,dict(test=q.stem+'-performance',subsystem='Room701',build='CodexRoom700A',classification='observed-failure',normalized_signature=sig,raw_signature=sig,evidence=dict(path=q.relative_to(r).as_posix(),sha256=sha(q))),registry))
data['entries'].append(entry);ledger.write_text(json.dumps(data,indent=2)+'\n');h['save'](r,'Doc/WorkflowFailures.json',registry)
print('Prepared guarded701 real-clock diagnostic and retained user/tool/performance failures')
