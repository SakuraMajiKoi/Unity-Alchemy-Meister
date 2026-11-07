"""Retain the newly observed read-initiated backup-write acceptance gate."""
from pathlib import Path
import json
ROOT=Path(__file__).resolve().parents[2];p=ROOT/'Doc/SaveLoadChecklist.json';d=json.loads(p.read_text());assert d['document_version']==71 and len(d['requirements'])==123
d['document_version']=72
d['requirements'].append(dict(id='L07',group='load execution',state='unfinished',target_level='integration',
    requirement='Account for native load-initiated shared SAVE.DAT-to-SAVE.BAK refresh as an explicit effect with proved caller/order/failure semantics and validated runtime-root-only destination. Keep original/installed/snapshot inputs read-only and candidate preparation free of their backup writes;any permitted runtime backup effect requires explicit transaction/commit ownership after required validation. Do not silently enable shipping writes through profile loading.',
    stages=dict(implementation='Investigation only;no load-initiated file copy or shipping-write permission',component='761retained40CBB0tries primary thenbackup onopen/decodefailure;primarysuccess invokesCopyFileA(primary,backup,false);RT.DATlaterhasnoRT.BAKretryinthiscaller. Static branch evidence,not actualfileAPI/callerintegration.',integration='Not verified;isolatedcandidate/originalimmutability/write/adoptionguardsretained',gameplay='Not accepted'),
    evidence=['Doc/SaveLoadStartup761.md'],introduced_session=d['session'],revealed_by=['M09','M10','L02','L03','R04','W02','W06','W08','U02'],blocking_dependencies=[]))
for r in d['requirements']:
    if r['id']=='R12':r['stages']['component']+=';470syntheticchecks/52cold-warm/lookup/cleanupcases64instructions;explicitcalleecontracts,noCRTregistration/aliases/callerproof'
    if r['id'] in ('M09','M12','M10','L02','L03','U02','W06','W08'):
        r['stages']['component']+=';761native40CBB0caller primary/backupopen-decodefallback,primarysuccessbackupcopy andRT.DAT-onlybranch retained;NEW L07explicitread-initiatedwritetransaction gate'
        if 'Doc/SaveLoadStartup761.md' not in r['evidence']:r['evidence'].append('Doc/SaveLoadStartup761.md')
d['session_status']='AutonomousgoalACTIVE;761investigationbatch,notroutinefinalstop.124known/39scopedDONE/85outstanding/15blocked;83start+2newR12/L07-0closed=85. Continuousgoal83+W10+R12+L07-M07=85. AllpreviousIDs/states/targets/discoveryparentsretained. Graphcompletenessnotestablished;callback/AE/resource/audio/input/outcome/adoption/writes/2s/33msgatesremain. Runtime759B/user709Cunchanged.'
p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8');print('Prepared72;L07new,124known/85outstanding;alloldstates/targetsretained;goalactive.')
