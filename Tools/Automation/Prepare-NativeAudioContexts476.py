"""Audit two known native leaves; prepare numeric metadata only, no game launch."""
from pathlib import Path
import argparse,hashlib,json,re,struct
import capstone
from capstone.x86 import X86_OP_IMM,X86_OP_MEM,X86_OP_REG
r=Path.cwd();p=argparse.ArgumentParser();p.add_argument('--output',required=True);o=Path(p.parse_args().output).resolve();assert o.is_relative_to((r/'Tools/Artifacts').resolve()) and not o.exists();o.mkdir(parents=True)
def sha(b):return hashlib.sha256(b).hexdigest().upper()
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=sha(p.read_bytes()))
# Reuse only the frozen independent PE parser prefix, not another family's audit.
s=(r/'Tools/Automation/Audit-NativeOggOwner470.py').read_text(encoding='utf-8');start=s.index('original=r/');end=s.index('families=');exec(s[start:end])
cs=capstone.Cs(capstone.CS_ARCH_X86,capstone.CS_MODE_32);cs.detail=True;spans=[];calls=[];iat=[];rows=[];evidence=[pin(original),pin(r/'Tools/Automation/Audit-NativeOggOwner470.py')]
for entry,folder in [(0x476E80,'NativeQueuePrecision190Create'),(0x48A570,'NativeSound365Bootstrap')]:
 f=r/'Tools/Artifacts/CombatC3Animated'/folder/f'function-{entry:08x}.txt';text=f.read_text(encoding='utf-8-sig');evidence.append(pin(f));head,body=text.split('DISASSEMBLY\n');ranges=re.findall(r'\[([0-9a-fA-F]{8}), ([0-9a-fA-F]{8})\]',head);assert len(ranges)==1;start,end=map(lambda x:int(x,16),ranges[0]);assert start==entry
 gh={int(q.split()[0],16):q.split()[1] for q in body.split('DECOMPILATION')[0].splitlines() if q.strip()};raw,flags=locate(start,end-start+1);data=image[raw:raw+end-start+1];ins=list(cs.disasm(data,start));assert sum(q.size for q in ins)==len(data) and set(gh)=={q.address for q in ins}
 spans.append(dict(entry=entry,rawOffset=raw,length=len(data),sha256=sha(data),instructions=len(ins)))
 for i in ins:
  mnemonic={'je':'JZ','jne':'JNZ','sal':'SHL'}.get(i.mnemonic,i.mnemonic.upper());assert mnemonic==gh[i.address],(hex(i.address),mnemonic,gh[i.address]);assert i.mnemonic not in ('fldcw','fnstcw','fstcw','ldmxcsr','stmxcsr','fninit','finit')
  rows.append(dict(address=i.address,mnemonic=i.mnemonic,operands=i.op_str))
  if i.mnemonic.startswith('j'):assert i.operands[0].type==X86_OP_IMM and start<=i.operands[0].imm<=end
  if i.mnemonic=='call':
   v=i.operands[0]
   if v.type==X86_OP_IMM:assert entry==0x48A570 and v.imm==0x48B5D0;calls.append(dict(instruction=i.address,target=v.imm,offset=i.imm_offset))
   elif v.type==X86_OP_MEM:assert v.mem.disp in imports and not v.mem.base and not v.mem.index;iat.append(dict(instruction=i.address,address=v.mem.disp,offset=i.disp_offset,**imports[v.mem.disp]))
   else:assert entry==0x476E80 and v.type==X86_OP_REG and i.reg_name(v.reg)=='edx'
  for v in i.operands:
   if v.type==X86_OP_MEM:assert not v.mem.segment;assert v.mem.base or (i.mnemonic=='call' and v.mem.disp in imports)
assert len(calls)==1 and {q['name'] for q in iat}=={'WaitForMultipleObjects','EnterCriticalSection','LeaveCriticalSection','InterlockedIncrement','InterlockedDecrement'}
names=sorted({q['name'] for q in iat});h=['#pragma once','struct Span476{unsigned entry;size_t raw,length;const char*sha;};','static const Span476 Spans476[]={']
h += [f'{{{q["entry"]}u,{q["rawOffset"]}u,{q["length"]}u,"{q["sha256"]}"}},' for q in spans];h+=['};','struct Iat476{unsigned instruction;size_t offset,index;};','static const Iat476 Iats476[]={']
h += [f'{{{q["instruction"]}u,{q["offset"]}u,{names.index(q["name"])}u}},' for q in iat];h+=['};','static const char*ImportNames476[]={']+['"'+name+'",' for name in names]+['};',f'static constexpr unsigned RefillCall476={calls[0]["instruction"]}u;',f'static constexpr size_t RefillOffset476={calls[0]["offset"]}u;'];(o/'audit476.h').write_text('\n'.join(h)+'\n',encoding='utf-8')
(o/'audit.json').write_text(json.dumps(dict(status='PASS_STATIC_NATIVE_DEVICE_WORKER_CONTEXT_AUDIT',spans=spans,instructionCount=len(rows),calls=calls,imports=iat,instructions=rows,evidence=evidence,scope='Actual native device-create wrapper and event worker only; refill is an explicit ABI/context spy,not native decode/audio.'),indent=2)+'\n',encoding='utf-8')
print('PASS static device/worker audit',len(rows),'instructions; no FPU control instructions')
