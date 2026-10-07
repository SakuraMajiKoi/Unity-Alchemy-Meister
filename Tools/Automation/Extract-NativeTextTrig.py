"""Transcribe bounded native SSE2 trig instructions and numeric tables; never execute original code."""
from pathlib import Path
import hashlib,json,re,struct

root=Path.cwd();binary=(root/'Original Translated Game/age.exe').read_bytes()
assert hashlib.sha256(binary).hexdigest().upper()=='977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4'
pe=struct.unpack_from('<I',binary,60)[0];count=struct.unpack_from('<H',binary,pe+6)[0];optional=pe+24
section=optional+struct.unpack_from('<H',binary,pe+20)[0];sections=[]
for n in range(count):
    vs,rva,size,raw=struct.unpack_from('<4I',binary,section+n*40+8);sections.append((rva,max(vs,size),raw))
def read(address,length):
    for rva,size,raw in sections:
        if rva<=address-0x400000<rva+size:return binary[raw+address-0x400000-rva:raw+address-0x400000-rva+length]
    raise ValueError('Numeric table outside mapped section')

csharp=['using System;','using System.Runtime.CompilerServices;','namespace Kamidori.Scripting {','// Exact bounded SSE2 paths56680E/56665E, generated from immutable native numeric tables.','internal static class Sys4NativeTextTrig {','[MethodImpl(MethodImplOptions.NoInlining)] private static double A(double x,double y)=>x+y;','[MethodImpl(MethodImplOptions.NoInlining)] private static double S(double x,double y)=>x-y;','[MethodImpl(MethodImplOptions.NoInlining)] private static double M(double x,double y)=>x*y;','private static double D(ulong bits)=>BitConverter.Int64BitsToDouble(unchecked((long)bits));']
cpp=['// Owned semantic transcription of bounded native SSE2 math; original code never loaded.','#include <cstdint>','#include <emmintrin.h>','#include <stdexcept>']
metadata=[]
for name,entry,first,last,table,bias in [('Sine','0056680E',0x566825,0x566955,0x5a4540,0),('Cosine','0056665E',0x566675,0x5667a5,0x5a3c90,16)]:
    path=root/f'Tools/Artifacts/CombatC3Animated/NativeTextEllipse268TrigCore/function-{entry}.txt'
    instructions=[]
    for line in path.read_text(encoding='utf-8').splitlines():
        m=re.fullmatch(r'([0-9a-f]{8})  (.*)',line)
        if m and first<=int(m[1],16)<=last:instructions.append((m[1],m[2]))
    constants={}
    for _,instruction in instructions:
        for address in re.findall(r'\[0x([0-9a-f]+)\]',instruction):
            address=int(address,16);length=16 if 'xmmword' in instruction else 8;constants[address]=max(constants.get(address,0),length)
    data=read(table,2048);table_words=struct.unpack('<256Q',data)
    csharp.append('private static readonly ulong[] '+name+'Table={'+','.join(f'0x{x:016X}UL' for x in table_words)+'};')
    cpp.append('static const uint64_t '+name+'Table[]={'+','.join(f'0x{x:016X}ULL' for x in table_words)+'};')
    for address,length in constants.items():
        words=struct.unpack('<'+'Q'*(length//8),read(address,length));symbol=name+f'C{address:X}'
        csharp.append('private static readonly ulong[] '+symbol+'={'+','.join(f'0x{x:016X}UL' for x in words)+'};')
        cpp.append('static const uint64_t '+symbol+'[]={'+','.join(f'0x{x:016X}ULL' for x in words)+'};')
    csharp.extend(['internal static double '+name+'(double argument){','if(argument==0)return '+('0;' if name=='Sine' else '1;'),'if(argument<0.001||argument>20700)throw new NotSupportedException("Native text trig argument outside recovered bounded SSE2 path.");','double '+','.join(f'r{r}{lane}=0' for r in range(8) for lane in ('l','h'))+';int rowIndex=0;r0l=argument;'])
    cpp.extend(['static double '+name+'(double argument){','if(argument==0)return '+('0;' if name=='Sine' else '1;'),'if(argument<0.001||argument>20700)throw std::runtime_error("Native text trig domain");','__m128d r[8];for(auto& v:r)v=_mm_setzero_pd();r[0]=_mm_set_sd(argument);int rowIndex=0;'])
    for address,instruction in instructions:
        op,operands=instruction.split(' ',1)
        if op in ('ADD','AND','LEA','SHL','SUB'):continue # Stack bookkeeping and row-index bias/mask incorporated directly.
        if op=='CVTSD2SI':
            csharp.append(f'rowIndex=((int)Math.Round(r1l,MidpointRounding.ToEven)+{bias})&63;')
            cpp.append(f'rowIndex=(_mm_cvtsd_si32(r[1])+{bias})&63;');continue
        if not op.startswith(('MOV','MUL','ADD','SUB','UNPCK')):raise ValueError(instruction)
        dest,src=operands.split(',',1);d=int(dest.removeprefix('XMM'));register=re.fullmatch('XMM([0-7])',src)
        if register:
            q=int(register[1]);lo=f'r{q}l';hi=f'r{q}h';operand=f'r[{q}]'
        else:
            match=re.search(r'\[0x([0-9a-f]+)\]',src)
            if match:symbol=name+f'C{int(match[1],16):X}';index='0'
            else:
                m=re.fullmatch(r'(?:qword|xmmword) ptr \[EAX(?: \+ 0x([0-9a-f]+))?\]',src)
                if not m:raise ValueError(src)
                symbol=name+'Table';index='rowIndex*4'+(f'+{int(m[1],16)//8}' if m[1] else '')
            lo=f'D({symbol}[{index}])';hi=f'D({symbol}[{index}+1])'
            operand=f'_mm_castsi128_pd(_mm_loadu_si128(reinterpret_cast<const __m128i*>({symbol}+({index}))))' if 'xmmword' in src else f'_mm_castsi128_pd(_mm_loadl_epi64(reinterpret_cast<const __m128i*>({symbol}+({index}))))'
        csharp.append('//'+address+' '+instruction)
        cpp.append('//'+address+' '+instruction)
        if op in ('MOVLPD','MOVSD'):
            csharp.append(f'r{d}l={lo};');cpp.append(f'r[{d}]=_mm_move_sd(r[{d}],{operand});')
        elif op=='MOVAPD':
            csharp.extend([f'r{d}l={lo};',f'r{d}h={hi};']);cpp.append(f'r[{d}]={operand};')
        elif op=='UNPCKLPD':
            csharp.append(f'r{d}h={lo};');cpp.append(f'r[{d}]=_mm_unpacklo_pd(r[{d}],{operand});')
        elif op=='UNPCKHPD':
            csharp.extend([f'r{d}l={hi};',f'r{d}h={hi};']);cpp.append(f'r[{d}]=_mm_unpackhi_pd(r[{d}],{operand});')
        else:
            method={'MUL':'M','ADD':'A','SUB':'S'}[op[:3]];intrinsic={'MUL':'mul','ADD':'add','SUB':'sub'}[op[:3]]
            csharp.append(f'r{d}l={method}(r{d}l,{lo});')
            if op.endswith('PD'):csharp.append(f'r{d}h={method}(r{d}h,{hi});')
            cpp.append(f'r[{d}]=_mm_{intrinsic}_{op[-2:].lower()}(r[{d}],{operand});')
    csharp.append('return r4l;}');cpp.append('return _mm_cvtsd_f64(r[4]);}')
    metadata.append(dict(name=name,entry=entry,tableAddress=hex(table),tableSha256=hashlib.sha256(data).hexdigest().upper(),instructions=len(instructions)))
csharp.append('}}')
(root/'Ported Game/Assets/Scripts/Sys4NativeTextTrig.cs').write_text('\n'.join(csharp)+'\n',encoding='utf-8')
native=root/'Tools/Native/TextEllipseProbe';native.mkdir(exist_ok=True)
(native/'native_text_trig.h').write_text('\n'.join(cpp)+'\n',encoding='utf-8')
(root/'Tools/Artifacts/CombatC3Animated/NativeTextEllipse268Tables.json').write_text(json.dumps(dict(status='READ_ONLY_SEMANTIC_TRANSCRIPTION',tables=metadata,domain='Nonnegative finite recovered angular arguments0 or0.001..20700; exact SSE2 polynomial/data, no original code execution'),indent=2),encoding='utf-8')
