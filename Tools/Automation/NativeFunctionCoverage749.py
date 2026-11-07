"""Detect numeric listing fall-off; direct-CFG scope, never completeness certification."""
from pathlib import Path
import re,runpy
ROOT=Path(__file__).resolve().parents[2]
parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse']
def coverage(text):
    rows=parse(text);by={a:(op,arg) for a,op,arg in rows};following={a:rows[i+1][0] for i,(a,_,_) in enumerate(rows[:-1])}
    reached=set();work=[rows[0][0]];outside=set();indirect=[];falloff=[];returns=[];traps=[];tails=[]
    while work:
        at=work.pop()
        if at in reached:continue
        if at not in by:outside.add(at);continue
        reached.add(at);op,arg=by[at]
        if op.startswith('RET') or op in ('IRET','IRETD'):returns.append(at);continue
        if op in ('INT3','UD2'):traps.append(at);continue
        if op.startswith('J') or op.startswith('LOOP'):
            if re.fullmatch('0x[0-9a-f]+',arg):
                target=arg[2:].zfill(8)
                if op=='JMP' and target not in by:tails.append(dict(at=at,target=target))
                else:work.append(target)
            else:indirect.append(dict(at=at,operand=arg))
            if op=='JMP':continue
        if at in following:work.append(following[at])
        else:falloff.append(at)
    return dict(listed=len(rows),reachable=len(reached),lastListed=rows[-1][0],fallOff=sorted(falloff),outsideConditionalBranches=sorted(outside),indirectBranches=indirect,externalTailJumps=tails,returns=sorted(returns),traps=sorted(traps),
      scope='Direct listing successors/branches only;calls treated as returning,exceptions/unlisteddata/actualinstructionlengths/ABI/callee effects unmodeled. No fall-off is necessary,not sufficient,for complete native evidence.')
