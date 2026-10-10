"""Add two raw/Ghidra checked native getter spans to new derived owner metadata."""
from pathlib import Path
import argparse,json,subprocess,sys
r=Path.cwd();p=argparse.ArgumentParser();p.add_argument('--directory',required=True);o=Path(p.parse_args().directory).resolve()
source=o/'audit_decode472.py';s=source.read_text(encoding='utf-8');needle="'NativeSound368Decoder':[0x46D350,0x46D9F0,0x46D910]";assert s.count(needle)==1;s=s.replace(needle,"'NativeSound368Decoder':[0x46D350,0x46D9F0,0x46D910,0x46CCC0,0x46CCD0]")
s=s.replace('functionCount=11','functionCount=13').replace('PASS_STATIC_NATIVE_OGG_DECODE_AUDIT','PASS_STATIC_NATIVE_OGG_VTABLE_AUDIT').replace('/11functions/','/13functions/')
(o/'audit_vtable481.py').write_text(s,encoding='utf-8');subprocess.run([sys.executable,str(o/'audit_vtable481.py'),'--output',str(o/'vtable_audit481.json')],check=True)
q=json.loads((o/'vtable_audit481.json').read_text());assert q['functionCount']==13 and q['instructionCount']==829
getters=[x for x in q['spans'] if x['start'] in (0x46CCC0,0x46CCD0)];assert len(getters)==2 and all(x['length']==7 and x['instructionCount']==2 for x in getters)
p=o/'owner_audit472.h';s=p.read_text(encoding='utf-8');needle='static const OwnerSpan470 OwnerSpans470[]={';assert s.count(needle)==1;s=s.replace(needle,needle+'\n'+''.join(f'{{{x["start"]}u,{x["rawOffset"]}u,{x["length"]}u,"{x["sha256"]}"}},\n' for x in getters));p.write_text(s,encoding='utf-8')
print('PASS actual native output pointer/raw length getter spans;13functions/829instructions')
