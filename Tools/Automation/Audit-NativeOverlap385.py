"""Fail-closed static audit of the sole allocation-free overlap oracle span.

No executable code runs. Original bytes are read in memory and only hashes,
numeric flow/operand metadata and prerequisites are retained.
"""
from pathlib import Path
import argparse,hashlib,json,re,struct
import capstone
from capstone.x86 import X86_OP_MEM,X86_OP_IMM

ROOT=Path.cwd()
ART=ROOT/'Tools/Artifacts/CombatC3Animated'
AGE_HASH='977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4'
START,END=0x547c40,0x548278
ALLOWED=set('ADC ADD AND CDQ CMP DEC FADD FLD FSTP INC JBE JG JGE JL JLE JMP JNZ JZ LEA MOV NEG NOP NOT OR POP PUSH RET SAR SBB SHR SUB TEST XOR'.split())
def digest(data):return hashlib.sha256(data).hexdigest().upper()
def pin(path):return dict(path=path.relative_to(ROOT).as_posix(),sha256=digest(path.read_bytes()))
def main():
    parser=argparse.ArgumentParser();parser.add_argument('--output',required=True);args=parser.parse_args()
    output=(ROOT/args.output).resolve()
    assert output.is_relative_to((ROOT/'Tools/Artifacts').resolve()) and not output.exists()
    source=ROOT/'Original Translated Game/age.exe';data=source.read_bytes();assert digest(data)==AGE_HASH
    rows={};pins=[]
    for folder in ['NativeOverlap385Complete','NativeOverlap385Tail']:
        path=ART/folder/'function-00547C40.txt';text=path.read_text(encoding='utf-8-sig')
        identity=json.loads((path.parent/'identity.json').read_text(encoding='utf-8-sig'))
        assert identity['originalSha256']==AGE_HASH and identity['status']=='PASS_STATIC_EXPORT'
        assert f'body=[[{START:08x}, {END:08x}]]' in text
        listing=text.split('DISASSEMBLY\n',1)[1].split('DECOMPILATION',1)[0]
        for line in listing.splitlines():
            match=re.fullmatch(r'([0-9a-fA-F]{8})\s+(\S+)\s*(.*)',line)
            if not match:assert not line.strip();continue
            address=int(match[1],16);row=dict(address=address,mnemonic=match[2],operands=match[3])
            if address in rows:assert rows[address]==row
            rows[address]=row
        pins.extend([pin(path),pin(path.parent/'identity.json')])
    addresses=sorted(rows);assert addresses[0]==START and addresses[-1]==END
    assert rows[END]['mnemonic']=='RET' and rows[END]['operands']==''
    for a,b in zip(addresses,addresses[1:]):assert 0<b-a<=15
    branches=[]
    for row in rows.values():
        op,args=row['mnemonic'],row['operands'];assert op in ALLOWED,(row,'unassessed instruction')
        assert not re.search(r'\b(?:FS|GS|CS|DS|SS|ES):',args,re.I)
        if op.startswith('J'):
            assert re.fullmatch(r'0x[0-9a-fA-F]+',args),(row,'indirect control')
            target=int(args,16);assert target in rows,(row,'external control')
            branches.append(dict(source=row['address'],target=target))
        if op=='RET':assert args==''
        for memory in re.findall(r'\[([^\]]+)\]',args):
            assert re.search(r'\b(?:EAX|EBX|ECX|EDX|ESI|EDI|EBP|ESP)\b',memory),row
    # Only immutable PE headers/section offsets are inspected. No PE loader,
    # imports, relocation, TLS, CRT or original entrypoint is invoked.
    pe=struct.unpack_from('<I',data,0x3c)[0];assert data[pe:pe+4]==b'PE\0\0'
    machine,sections=struct.unpack_from('<HH',data,pe+4);assert machine==0x14c
    optionalSize=struct.unpack_from('<H',data,pe+20)[0];optional=pe+24
    assert struct.unpack_from('<H',data,optional)[0]==0x10b
    imageBase=struct.unpack_from('<I',data,optional+28)[0];assert imageBase==0x400000
    sectionTable=optional+optionalSize;rva=START-imageBase;length=END-START+1;found=[]
    for i in range(sections):
        offset=sectionTable+i*40;virtualSize,virtualAddress,rawSize,raw=struct.unpack_from('<IIII',data,offset+8)
        characteristics=struct.unpack_from('<I',data,offset+36)[0]
        if virtualAddress<=rva and rva+length<=virtualAddress+rawSize:
            assert characteristics&0x20000000
            found.append((raw+rva-virtualAddress,length))
    assert len(found)==1
    rawOffset,length=found[0];code=data[rawOffset:rawOffset+length];assert len(code)==length and code[-1]==0xc3
    # Independently decode the actual pinned file bytes, not just the retained
    # Ghidra text. Reject incomplete instruction coverage or any new effects.
    decoder=capstone.Cs(capstone.CS_ARCH_X86,capstone.CS_MODE_32);decoder.detail=True
    decoded=list(decoder.disasm(code,START));cursor=START
    aliases={'JE':'JZ','JNE':'JNZ'}
    assert len(decoded)==len(rows)
    for instruction in decoded:
        assert instruction.address==cursor and instruction.address in rows
        cursor+=instruction.size
        op=aliases.get(instruction.mnemonic.upper(),instruction.mnemonic.upper())
        assert op==rows[instruction.address]['mnemonic'] and op in ALLOWED
        if op.startswith('J'):
            assert len(instruction.operands)==1 and instruction.operands[0].type==X86_OP_IMM
            assert instruction.operands[0].imm==int(rows[instruction.address]['operands'],16)
        for operand in instruction.operands:
            if operand.type==X86_OP_MEM:
                assert operand.mem.segment==0
                registers={'EAX','EBX','ECX','EDX','ESI','EDI','EBP','ESP'}
                if op=='LEA':
                    assert operand.mem.base!=0 or operand.mem.index!=0 # Arithmetic; no memory dereference.
                    for register in [operand.mem.base,operand.mem.index]:
                        if register:assert instruction.reg_name(register).upper() in registers
                else:
                    assert operand.mem.base!=0 and instruction.reg_name(operand.mem.base).upper() in registers
    assert cursor==END+1
    output.parent.mkdir(parents=True,exist_ok=True)
    output.write_text(json.dumps(dict(status='PASS_SCOPED_STATIC_LEAF_AUDIT',originalSha256=AGE_HASH,
        originalPath=source.relative_to(ROOT).as_posix(),start=START,end=END,length=length,rawOffset=rawOffset,
        leafSha256=digest(code),instructionCount=len(rows),rawDecoder='capstone '+capstone.__version__,rawByteCoverage=cursor-START,mnemonics=sorted({r['mnemonic'] for r in rows.values()}),
        branches=branches,evidence=pins,scope='Static overlap leaf only. No calls/indirect or external branches/absolute or segment memory/FPU control/OS instructions in complete retained listing. No original execution.',
        requiredBeforeExecution=['Independently reviewed bounded owned argument pointer graph and public x86 layouts',
            'Read pinned original only, copy this1593-byte span to anonymous RX memory; never map or start original PE',
            'Exact raw-span hash and fresh owned helper identity; no imports or original globals',
            'Explicit isolated x87 control/status context and restoration',
            'All PCM/index/blocksize/channel/granule/sequence bounds validated before call',
            'Hidden bounded helper, stderr/error suppression; no audio/window/input/AppData/save access',
            'No proprietary bytes/decompilation in tracked source or distribution'],
        acceptance='Does not establish full native codec/PCM/math, production, Unity or C3 acceptance'),indent=2)+'\n',encoding='utf-8')
    print(f'PASS: static overlap leaf audit;{len(rows)} instructions/{length} bytes; no original execution.')
if __name__=='__main__':main()
