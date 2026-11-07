"""Evaluate only two pinned numeric CRC initializers in a bounded integer model.

No executable, arbitrary code/path, process, save payload or game content is run.
This is a narrow numeric model, not a complete x86/ABI/native gameplay emulator.
"""
from pathlib import Path
import hashlib,json,re,runpy,zlib
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save748/CrcA';OUT.mkdir(exist_ok=False)
PARSER=ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'
parse=runpy.run_path(str(PARSER))['parse']
BASE=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/c906465ab9bb43168f4c1951f2373ecd/exports'
PINS={'0042fc30':'cd01a362a1e718a2acd65b98671cc16698fee5aa240ed4d7f0f2baf1e5910094','0042fcc0':'136466a89b102deaf375da5fb2932bd44095a8c893882f3d02f7da452b39ff5e'}
MASK=0xffffffff;SYNTHETIC_BUFFER_BASE=0x1000
def evaluate(rows):
    registers={'EAX':0,'ECX':SYNTHETIC_BUFFER_BASE,'EDX':0};memory={};sign=zero=carry=False
    by={a:i for i,(a,_,_) in enumerate(rows)};pc=steps=0
    def value(s):
        if s in registers:return registers[s]
        if s in ('AL','DL'):return registers['EAX' if s=='AL' else 'EDX']&255
        if re.fullmatch('0x[0-9a-f]+',s):return int(s,16)
        raise ValueError('Unsupported fixed operand:'+s)
    while steps<20000:
        at,op,arg=rows[pc];steps+=1;parts=arg.split(',');nextpc=pc+1
        if op=='RET':return memory,steps
        if op=='JMP' or op=='JNS' and not sign or op=='JZ' and zero or op=='JBE' and (carry or zero):
            nextpc=by[arg[2:].zfill(8)]
        elif op in ('JNS','JZ','JBE'):pass
        elif op in ('TEST','CMP'):
            a,b=map(value,parts)
            if op=='TEST':v=a&b;carry=False
            else:v=(a-b)&MASK;carry=a<b
            zero=v==0;sign=(v&0x80000000)!=0
        elif op=='MOV' and parts[0].startswith('dword ptr ['):
            address=registers['ECX']+(registers['EDX']*4 if parts[0]=='dword ptr [ECX + EDX*0x4]' else 0)
            if parts[0] not in ('dword ptr [ECX + EDX*0x4]','dword ptr [ECX]') or address%4 or not SYNTHETIC_BUFFER_BASE<=address<SYNTHETIC_BUFFER_BASE+0x800:raise ValueError('Write outside fixed synthetic table')
            if address in memory:raise ValueError('Repeated table publication')
            memory[address]=value(parts[1])
        elif op in ('MOV','XOR','ADD','SHL','SHR','INC'):
            dst=parts[0]
            if dst not in registers:raise ValueError('Unsupported destination')
            a=registers[dst];b=value(parts[1]) if len(parts)>1 else 1
            if op=='MOV':v=b
            elif op=='XOR':v=a^b
            elif op=='ADD':v=a+b
            elif op=='SHL':v=a<<b
            elif op=='SHR':v=a>>b
            else:v=a+1
            registers[dst]=v&MASK
        else:raise ValueError('Unsupported instruction:'+op)
        pc=nextpc
    raise ValueError('Fixed instruction budget')
checks=0
def check(ok):
    global checks
    checks+=1
    if not ok:raise AssertionError('CRC748check'+str(checks))
def bit_table(reflected):
    result=[]
    for i in range(256):
        v=i if reflected else i<<24
        for _ in range(8):v=((v>>1)^(0xedb88320 if v&1 else 0)) if reflected else (((v<<1)^(0x04c11db7 if v&0x80000000 else 0))&MASK)
        result.append(v)
    return result
tables=[];facts=[]
for index,(address,pin) in enumerate(PINS.items()):
    p=BASE/('function-'+address+'.txt');raw=p.read_bytes();check(hashlib.sha256(raw).hexdigest()==pin)
    memory,steps=evaluate(parse(raw.decode('utf-8')));check(len(memory)==256)
    start=SYNTHETIC_BUFFER_BASE+index*0x400;table=[memory[start+i*4] for i in range(256)];check(table==bit_table(index==1));tables.append(table)
    facts.append(dict(address=address,path=p.relative_to(ROOT).as_posix(),sha256=pin,modelSteps=steps,entries=256))
def crc(data,table,reflected):
    v=MASK
    for b in data:v=((v>>8)^table[(v^b)&255]) if reflected else (((v<<8)&MASK)^table[(v>>24)^b])
    return v^MASK
def bit_crc(data):
    v=MASK
    for b in data:
        v^=b<<24
        for _ in range(8):v=((v<<1)^(0x04c11db7 if v&0x80000000 else 0))&MASK
    return v^MASK
for data in (b'',b'123456789',bytes(range(256)),bytes(range(255,-1,-1)),bytes(4096)):
    check(crc(data,tables[1],True)==zlib.crc32(data));check(crc(data,tables[0],False)==bit_crc(data))
for text in ('00400000  CALL EAX','00400000  MOV dword ptr [EDX],EAX','00400000  JMP 0x00400000'):
    try:evaluate(parse(text))
    except (ValueError,KeyError):check(True)
    else:check(False)
with (OUT/'result.json').open('x',encoding='utf-8') as f:json.dump(dict(status='PASS_SCOPED',checks=checks,nativeEntriesCompared=512,functions=facts,scope='Bounded numeric evaluator of two no-call initializers;all512entries versus independent bitwise formulas,10messageCRC checks against zlib/reflected and bitwise/MSB. Synthetic data only;no native instruction execution/full x86 flags/ABI/alias/allocator/VM/preservation/gameplay acceptance.',sources=[dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest()) for p in (Path(__file__).resolve(),PARSER)]),f,indent=2);f.write('\n')
print('PASS CRC748:'+str(checks)+'checks/512native-derived table entries')
