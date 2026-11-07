"""Bounded literal SAVE callback reachability. Never reads string/asset payloads.

This is an authored-control inventory, not native handler-effect certification.
Call stacks are part of a state so returns cannot leak into adjacent helpers.
Dynamic control, missing targets and limits are explicit open edges.
"""
from pathlib import Path
import hashlib,json

ROOT=Path(__file__).resolve().parents[2]
PIN='95c355ac9038558629ea6d3947c956c88166a488f7742c6f83d6f009e3cf0a06'

def audit(rows,entry,max_states=4096,max_depth=32):
    instructions={r['at']:r for r in rows}
    if len(instructions)!=len(rows):raise ValueError('Duplicate instruction offset')
    pending=[(entry,())];visited=set();reached=set();edges=set();exits=set();opened=set()
    while pending:
        at,stack=pending.pop()
        if (at,stack) in visited:continue
        if len(visited)>=max_states:
            opened.add((at,'state-limit'));continue
        visited.add((at,stack))
        row=instructions.get(at)
        if row is None:
            opened.add((at,'missing-instruction'));continue
        reached.add(at);op=row['op'];args=row['args'];after=at+4+8*len(args)
        def target(arg):
            if arg['type']!=0:
                opened.add((at,'computed-control-target'));return None
            word=arg['value']&0xffffffff
            return after if word==0xffffffff else 0x3c+word*4
        def push(to,new_stack=stack,kind='fallthrough'):
            if to is not None:
                edges.add((at,to,kind));pending.append((to,new_stack))
        if op==5:
            if args:opened.add((at,'return-arity'))
            elif stack:push(stack[-1],stack[:-1],'return')
            else:exits.add(at)
        elif op in (0x8c,0x8f):
            if len(args)!=1:opened.add((at,'control-arity'));continue
            to=target(args[0])
            if op==0x8c:push(to,kind='jump')
            elif args[0]['type']==0 and args[0]['value']&0xffffffff==0xffffffff:push(to,kind='call-minus-one')
            elif len(stack)>=max_depth:opened.add((at,'call-depth-limit'))
            else:push(to,stack+(after,),'call')
        elif op==0xa0:
            if len(args)!=3:opened.add((at,'conditional-arity'));continue
            # Both branches are retained even if a particular runtime state
            # would make one unreachable. No invented values or evaluation.
            push(target(args[1]),kind='condition-nonzero')
            push(target(args[2]),kind='condition-zero')
        elif op in {0x50,0x51,0x52,0x53,0x54,0x55,0x5a,0x5c,0x5e,0x61,0x1f7,0x203,0x20c,0x21d}:
            # Explicitly reviewed successful continuations for this bounded
            # question. Unknown opcodes must never silently fall through.
            push(after)
        else:opened.add((at,'unmodelled-opcode-'+format(op,'X')))
    selected=[instructions[at] for at in sorted(reached)]
    return dict(entry=entry,states=len(visited),rows=selected,edges=[dict(source=a,target=b,kind=k) for a,b,k in sorted(edges)],returns=sorted(exits),openEdges=[dict(at=a,reason=r) for a,r in sorted(opened)],opcodes=sorted({r['op'] for r in selected}),scope='Literal call/jump/conditional/return paths only;ordinary opcode continuation assumes successful synchronous handler completion. Native/helper/error/exception effects remain unproved.')

def main():
    export=ROOT/'Tools/Artifacts/Save709/PolicyH/SAVE.BIN.numeric.json'
    data=json.loads(export.read_text())
    source=ROOT/'Doc/Readable_BIN_Files/ENG_Patched/patch/SAVE.BIN'
    assert data['sha256']==hashlib.sha256(source.read_bytes()).hexdigest()==PIN
    reports=[audit(data['instructions'],entry) for entry in (0x8148,0x8154)]
    result=dict(sourceSha256=PIN,exportSha256=hashlib.sha256(export.read_bytes()).hexdigest(),reports=reports,limits=dict(states=4096,depth=32))
    out=ROOT/'Tools/Artifacts/Save743/callback-control-B.json'
    with out.open('x',encoding='utf-8') as f:json.dump(result,f,indent=2);f.write('\n')
    print(json.dumps([dict(entry=r['entry'],states=r['states'],rows=len(r['rows']),returns=r['returns'],openEdges=r['openEdges'],opcodes=[format(x,'X') for x in r['opcodes']]) for r in reports]))
if __name__=='__main__':main()
