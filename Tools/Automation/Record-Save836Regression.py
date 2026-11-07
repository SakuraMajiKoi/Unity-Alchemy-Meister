"""Retain the user's manual-startup failure and its newly exposed profile acceptance gate."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save836';OUT.mkdir(exist_ok=False)
p=OUT/'user-startup-failure-A.json'
with p.open('x') as f:json.dump(dict(status='USER_REPORTED_MANUAL_STARTUP_FAILURE',build='CodexLoad835A',launcher='Play Original Saves Development.cmd',
    report='Black screen plus loading FIELD development label remained well beyond the estimated startup/load time;user quit.',
    policy='Do not read Quarantined-User-Player.log or launch the user-only command. Reproduce via explicit guarded in-player counterpart;preserve original835evidence and all dirty work.',
    suspectedCause='Manual restore branch returns before CanonicalFieldInitialization642.Observe services LOGO/OP cancellation/startup.835automated input profile takes another branch. Source-established missing call;actual cause pending guarded reproduction.',
    acceptance='835command-only check did not establish manual startup;manual-ready claim invalidated. Prior835selected automated transaction proofs remain within their recorded scope.'),f,indent=2);f.write('\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='User835manualoriginalsave startup',build='CodexLoad835A',subsystem='native-save-load',classification='User-reported manual-profile startup freeze;reproduction pending',normalized_signature='Manualoriginalsave black/loadingFieldDevelopment never reaches visibleTitle',raw_signature=p.read_text(),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
d=json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text());assert d['document_version']==110
d['session']='20261029-836';d['document_version']=111
d['requirements'].append(dict(id='L08',group='load execution',state='unfinished',requirement='The persistent manual original-save launch must execute necessary canonical startup/opening initialization,reach a visible rendered Title,detach diagnostic input and admit manual selection through the same production guards. Command-only checks and a separate autoplay branch do not establish manual readiness.',target_level='integration',
    stages=dict(implementation='835manualbranch skips startupcontroller on nonTitletraces;836guarded same-branch reproduction/correction underwork.',component='No corrected proof yet;835core/transaction passes do not cover manualstartup.',integration='User835black/loadinglabel;manual startup not accepted. Guarded same-mode proof pending.',gameplay='Not accepted;currentmanual entry user test failed.'),
    evidence=[p.relative_to(ROOT).as_posix()],introduced_session=d['session'],revealed_by=['L05','E01','I02'],blocking_dependencies=[],selected_route_priority='P0',priority_scope='Concrete user-blocking manual launch failure;requires same-startup/input-path verification before corrected userbuild. Not a new native-helper audit prerequisite.'))
for r in d['requirements']:
    if r['id'] in ('L05','E01','I02'):
        r['evidence'].append(p.relative_to(ROOT).as_posix());r['stages']['integration']+=';835manualuserlaunchstaysblack/loadinglabel;NEW L08same-profile startup/handoff verification required. Existing automated-path proof retained,manualreadyclaiminvalidated.'
d['critical_path']['outstanding_p0']=6;d['critical_path']['first_concrete_failure']='User835manual originalsave launch never reaches visibleTitle;L08guarded same-manual-startup reproduction and necessary startupcontroller call correction first.'
d['session_status']='ACTIVE:836userreported835manualstartupblack/loadinglabel.136known46DONE90outstanding14blocked/6P0;newsession89start+1new-0closed=90. Keepexistingautomatedtransactionproofscope;fixmanualstartupbeforeUserretry.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n')
(OUT/'intent-A.json').write_text(json.dumps(dict(scope='Reproduce835manualstartup in explicitguarded counterpart using samebranch;retain opt-in old branch for one diagnostic reproduction;correct necessary startupcontroller flow;prove visibleTitle/inputhandoff then same nativeLoad/daypath;all source/safety/persistence gates unchanged.',
    division='Primary owns small control-flow correction,guarded repro and exactbinaryverification;no subagent needed for this bounded change. Existing model/context policies unchanged.',
    reuse='835ownedsession/outcome/transaction/nativeWindowbinding and unchanged834nonUnitycore;onlyUnityconditionalstartup/diagnostic source changes planned. No newnativecollection.'),indent=2)+'\n')
print('Recorded user835failure/NEW L08;checklist111/newsession89start+1new=90outstanding. No userlogs read.')
