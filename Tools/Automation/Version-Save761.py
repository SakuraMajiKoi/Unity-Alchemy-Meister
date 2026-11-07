"""Retain explicit shared-lookup singleton dependency without changing other targets."""
from pathlib import Path
import json
ROOT=Path(__file__).resolve().parents[2];p=ROOT/'Doc/SaveLoadChecklist.json'
d=json.loads(p.read_text());assert d['document_version']==70 and len(d['requirements'])==122
d.update(document_version=71,session='20261027-761')
d['requirements'].append(dict(id='R12',group='runtime ownership',state='unfinished',target_level='component',
    requirement='Establish generic shared-string missing-value singleton5C8C3C/guard5C8C58 ownership,cold/warm initialization,557EED/573290 exit registration/cleanup,consumer aliases/read-only behavior and retirement before using lookup in private-candidate caller-isolation proof. Do not invent a persisted owner or substitute initialized native-global knownness;keep general operand scratch-global effects explicit.',
    stages=dict(implementation='Investigation only;no new runtime singleton,serializer owner or lookup/adoption permit',
        component='761fixed424550/573290/557EED numeric exports identify guard/default/cleanup/registration wrapper;full registration chain,consumer aliases,thread/lifetime/failure behavior remain open',
        integration='Not verified;existing private-candidate/full-caller guards retained',gameplay='Not accepted'),
    evidence=['Doc/SaveLoadStartup761.md'],introduced_session=d['session'],revealed_by=['M09','R02','R04','U03','U04','V10'],blocking_dependencies=[]))
for r in d['requirements']:
    if r['id'] in ('M09','M13','F06','A04','U01','U02','U03','U04','W06','W08'):
        r['stages']['component']+=';761startup/configuration/sharedlookupaudit:7fixedexports2263instructions/40safetychecks/all8processesretired.327syntheticconstructorchecks103integer+15stringregistrations;not effective config/runtime closure. NEW R12fallbackglobal lifecycle;fixedshared/read-texttemp-current-backup rotation paths retained.'
        r['evidence'].append('Doc/SaveLoadStartup761.md')
d['session_status']='AutonomousgoalACTIVE;761investigationbatch,notroutinefinalstop.123known/39scopedDONE/84outstanding/15blocked;83start+1newR12-0closed=84. Continuousgoal83+W10+R12-M07=84. All122oldIDs/states/targets/discoveryparentsretained. Graphcompletenessnotestablished;callback/AE/resource/audio/input/outcome/adoption/writes/2s/33msgatesremain. Runtime759B/user709Cunchanged.'
p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8');print('Prepared71;R12new,123known/84outstanding;alloldstates/targetsretained;goalactive.')
