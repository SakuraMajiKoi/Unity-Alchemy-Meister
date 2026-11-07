"""Bounded numeric call/branch inventory; not an emulator or preservation permit."""
import hashlib,json,re
from pathlib import Path

MODE3_DECISIONS={
 '0040fb3b':True, #40FB38 compares loaded mode with1
 '0040fb85':True, #40FB82 compares unchanged mode with2;3uses header path
 '0040fc65':True, #40FC5F reloads mode;40FC62 compares1
 '00410225':True, #410222 compares unchanged mode with2
 '0041069f':False,#41069B compares stack mode with3
}
EXPECTED={
 '0040fb3b':('JNZ','0x0040fb82'),
 '0040fb85':('JZ','0x0040fb8c'),
 '0040fc65':('JNZ','0x00410222'),
 '00410225':('JNZ','0x0041069b'),
 '0041069f':('JNZ','0x00410e08'),
}
def parse(text):
    # Historical exports can include C below this marker. Never parse it.
    text=text.split('\nDECOMPILATION',1)[0]
    if len(text.encode('utf-8'))>1024*1024:raise ValueError('Numeric input budget')
    rows=[];seen=set()
    for line in text.splitlines():
        m=re.fullmatch(r'([0-9a-f]{8})  (\S+)\s*(.*)',line)
        if not m:continue
        at,op,arg=m.groups()
        if at in seen or rows and at<=rows[-1][0]:raise ValueError('Duplicate/unordered instruction')
        seen.add(at);rows.append((at,op,arg))
    if not rows or len(rows)>4096:raise ValueError('Instruction budget')
    return rows
def inventory(rows,decisions=None):
    decisions={} if decisions is None else decisions
    by={a:(op,arg) for a,op,arg in rows};nexts={a:rows[i+1][0] for i,(a,_,_) in enumerate(rows[:-1])}
    if not set(decisions)<=set(by):raise ValueError('Decision outside listing')
    work=[rows[0][0]];reached=set();outside=[];indirect=[]
    while work:
        at=work.pop()
        if at in reached:continue
        if at not in by:outside.append(at);continue
        reached.add(at);op,arg=by[at];following=nexts.get(at)
        if op in ('RET','RETF','IRET','IRETD'):continue
        if op.startswith('J') or op.startswith('LOOP'):
            target=arg[2:].zfill(8) if re.fullmatch(r'0x[0-9a-f]+',arg) else None
            if target is None:indirect.append(dict(at=at,operand=arg))
            elif decisions.get(at,True):work.append(target)
            if op!='JMP' and not decisions.get(at,False) and following:work.append(following)
        elif following:work.append(following)
    calls=[];stores=[]
    for i,(at,op,arg) in enumerate(rows):
        if at not in reached:continue
        if op=='CALL':calls.append(dict(at=at,operand=arg,priorNumericInstructions=['%s %s %s'%r for r in rows[max(0,i-8):i]]))
        if op in ('MOV','AND','OR','XOR','ADD','SUB','INC','DEC','MOVSD.REP'):
            dest=arg.split(',',1)[0]
            if '[' in dest or op=='MOVSD.REP':stores.append(dict(at=at,opcode=op,operand=arg))
    return dict(listedInstructions=len(rows),reachableInstructions=len(reached),unreachableInstructions=len(rows)-len(reached),calls=calls,stores=stores,outsideBranches=sorted(set(outside)),indirectBranches=indirect,decisions=decisions,
      limitations='Intraprocedural direct-control inventory only;branch outcomes supplied by explicit mode3 provenance. Other branches explored both ways;CALL follows return edge without interpreting effects or exceptions. No runtime trace,full x86 semantics,all write-opcode coverage,alias/virtual/callee/native preservation or load permit.')
def actual(root):
    p=root/'Doc/Game Systems/ToolingIsolation/Attempts/51743a01242f49a98732f8a40be7b996/exports/function-0040faa0.txt'
    raw=p.read_bytes();assert hashlib.sha256(raw).hexdigest()=='a2f473b8f15e3b31ef9ce663eb7b7fa7276361bf0403a8e2ff81fb717e056919'
    rows=parse(raw.decode('utf-8'));by={a:(op,arg) for a,op,arg in rows}
    assert len(rows)==1256 and all(by[a]==expected for a,expected in EXPECTED.items())
    allpaths=inventory(rows);mode3=inventory(rows,MODE3_DECISIONS)
    return dict(source=dict(path=p.relative_to(root).as_posix(),sha256=hashlib.sha256(raw).hexdigest()),allModes=allpaths,mode3=mode3,scope='Explicit valid numbered-save load mode3 only. ActualTitle mode/source/settings admission and all helpers remain independently gated;no branch selected from desired output.')
if __name__=='__main__':
    root=Path(__file__).resolve().parents[2];out=root/'Tools/Artifacts/Save747/caller-mode3-inventory-A.json'
    data=actual(root)
    with out.open('x',encoding='utf-8') as f:json.dump(data,f,indent=2);f.write('\n')
    print(json.dumps({k:dict(instructions=data[k]['reachableInstructions'],calls=len(data[k]['calls']),outside=data[k]['outsideBranches']) for k in ('allModes','mode3')}))
