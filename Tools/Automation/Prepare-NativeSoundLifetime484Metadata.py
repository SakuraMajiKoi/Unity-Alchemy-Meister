"""Add audited setup/destructors and decoder deleting span to fresh headers."""
from pathlib import Path
import argparse,json,hashlib
r=Path.cwd();p=argparse.ArgumentParser();p.add_argument('--directory',required=True);o=Path(p.parse_args().directory).resolve();assert o.is_relative_to((r/'Tools/Artifacts').resolve())
a=r/'Tools/Artifacts/CombatC3Animated/NativeSoundOwnership483Audit.json';q=json.loads(a.read_text());assert q['status']=='PASS_STATIC_NATIVE_SOUND_OWNERSHIP_AUDIT' and q['instructionCount']==997
for x in q['evidence']:assert hashlib.sha256((r/x['path']).read_bytes()).hexdigest().upper()==x['sha256'].upper()
codec=[x for x in q['spans'] if x['entry']==0x46DD20];assert len(codec)==1 and codec[0]['length']==33
header=o/'owner_audit472.h';s=header.read_text();needle='static const OwnerSpan470 OwnerSpans470[]={';x=codec[0];s=s.replace(needle,needle+f'\n{{{x["start"]}u,{x["rawOffset"]}u,{x["length"]}u,"{x["sha256"]}"}},')
needle='static const OwnerCall470 OwnerCalls470[]={';assert s.count(needle)==1
s=s.replace(needle,needle+''.join(f'\n{{{x["instruction"]}u,{x["target"]}u,{x["displacementOffset"]}u}},' for x in q['directCalls'] if 0x46DD20<=x['instruction']<0x46DD41));header.write_text(s,encoding='utf-8')
h=['#pragma once','struct Span480{unsigned start;size_t raw,length;const char*sha;};','static const Span480 Spans480[]={']+[f'{{{x["start"]}u,{x["rawOffset"]}u,{x["length"]}u,"{x["sha256"]}"}},' for x in q['spans'] if x['entry']!=0x46DD20]+['};']
for name,records,key,offset in [('Calls',q['directCalls'],'target','displacementOffset'),('Globals',q['globalOperands'],'address','displacementOffset'),('Literals',q['literalPointers'],'value','immediateOffset')]:
 h+=['struct '+name+'480{unsigned instruction,target;size_t offset;};','static const '+name+'480 '+name+'Rows480[]={']+[f'{{{x["instruction"]}u,{x[key]}u,{x[offset]}u}},' for x in records if not 0x46DD20<=x['instruction']<0x46DD41]+['};']
c=q['constants'][0];g=q['constants'][1];h += [f'static constexpr size_t CookieRaw480={c["rawOffset"]}u;',f'static const char*CookieHash480="{c["sha256"]}";',f'static constexpr size_t GuidRaw484={g["rawOffset"]}u;',f'static const char*GuidHash484="{g["sha256"]}";'];(o/'audit480.h').write_text('\n'.join(h)+'\n',encoding='utf-8')
print('PASS full native buffer setup/unload/destructor and genuine codec deleting metadata')
