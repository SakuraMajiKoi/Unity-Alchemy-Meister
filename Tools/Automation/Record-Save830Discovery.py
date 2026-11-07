"""Retain the newly exposed settled-outcome acceptance dependency before its verification."""
from pathlib import Path
import json
ROOT=Path(__file__).resolve().parents[2];p=ROOT/'Doc/SaveLoadChecklist.json';d=json.loads(p.read_text(encoding='utf-8-sig'));assert d['document_version']==104
proof='Tools/Artifacts/Save830/premature-outcome829-A.json'
d['requirements'].append(dict(id='R21',group='runtime ownership',state='unfinished',
    requirement='Candidate post-load/post-action outcome acceptance must pass authored blocking transitions and reach the settled interactive boundary with a fresh complete native framebuffer; a successful intermediate white/transition Present is not settled readiness.',
    target_level='integration',stages=dict(implementation='830probe correction requires existingTOWNC8@0xBACinputboundary both before arming outcome witness and after freshnativePresent;native21C/waits/flags unchanged. Not yet verified.',
        component='829input/day0→1/nativePresentpassed,but capturedwhite21C@8152transition. Original evidence retained;settled/L2acceptance invalidated.830focusedfrozenchecks pending.',
        integration='Actual829Title/Townone-dayinput/statepassed;postactionframewhitecaughtbyonehashidentifiedinspection. No settledTown/adoption acceptance.830Unity pending.',gameplay='Not accepted;source-specific settled/action/user/native/persistence/performance acceptance remain separate.'),
    evidence=[proof,'Tools/Artifacts/Save829/actual-town-day1-preview-A.json','Tools/Artifacts/Save829/independent-actual-outcome-A.json'],
    introduced_session=d['session'],revealed_by=['R04','E01','X06','I01'],blocking_dependencies=[],selected_route_priority='P0',
    priority_scope='Concrete selected-route failure of candidate-outcome readiness:actualpostactionwhite21Cframe was accepted beforeTowninputC8. Gate must pass before transactionaladoption;not an adjacent-native-audit prerequisite.'))
for r in d['requirements']:
    if r['id']=='R04':
        r['blocking_dependencies'].append('R21');r['evidence'].append(proof)
        r['stages']['integration']+=';829ordinarydayinput+statepassedbutpostaction21Cwhiteframepremature;NEW R21settledinteractiveoutcome gate remains required before adoption. No R04closure.'
    if r['id'] in ('E01','X06','I01'):
        r['evidence'].append(proof);r['stages']['integration']+=';829firstpostdayframeprovedauthoredwhite21Ctransition,notsettledTown;NEW R21requiresTownC8inputreadiness+freshframe. Original PASSinput/state evidence retained;settled/L2notaccepted.'
d['document_version']=105;d['critical_path']['outstanding_p0']=9
d['critical_path']['milestones']['L2']='not completed;829ordinaryinput/day0→1passed,butpostactionframewaswhite21Ctransition;NEW R21settledTownC8/frame gate pending830'
d['critical_path']['first_concrete_failure']='829candidate-outcome oracle accepted intermediate white21CpostactionPresent;R21settledTownC8inputboundary+freshframe mustpass beforeadoption.830probe correction underverification.'
d['session_status']='ACTIVE:830NEW R21settledoutcomegate after829actualdayinput/statepassedbutwhite21Cframecaught.135known42DONE93outstanding15blocked/9P0;session92start+3new-2closed=93. L1selectedcomplete/L2–L6unaccepted/fullgraphunknown. Continue830verification,thenadoption.'
p.write_text(json.dumps(d,indent=2)+'\n')
print('Recorded NEW R21 version105;135known/42DONE/93outstanding/9P0;session3new2closed. Continue830runtimeverification.')
