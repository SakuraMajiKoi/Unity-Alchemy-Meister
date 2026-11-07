"""Bounded numeric x86 buffer-helper interpreter for synthetic memory only.

Not an executable loader, debugger or generic native execution API. Callers pin
the numeric listings; unmapped access, calls and unknown instructions refuse.
Only sequential byte effects/return ABI are modeled, never native timing/FPU.
"""
import re
MASK=(1<<32)-1
class Machine:
    DATA=0x100000;STACK=0x200000;FEATURE=0x5ce848;RETURN=0xffffffff
    def __init__(self,rows,tables,arena,dest,source,count,feature):
        self.code={int(a,16):(op,v) for a,op,v in rows}
        self.next={int(a,16):int(rows[i+1][0],16) for i,(a,_,_) in enumerate(rows[:-1])}
        self.tables=tables;self.arena=bytearray(arena);self.stack=bytearray(4096)
        self.r={k:0x11110000+i*0x101 for i,k in enumerate(('EAX','EBX','ECX','EDX','ESI','EDI','EBP','ESP'))}
        self.r.update({f'XMM{i}':0 for i in range(8)});self.r['ESP']=self.STACK+2048
        self.start=self.r['ESP'];self.preserved={k:self.r[k] for k in ('EBX','ESI','EDI','EBP')}
        self.cf=False;self.zf=False;self.df=False;self.feature=feature
        self.dest=dest;self.source=source;self.count=count;self.visited=set();self.readOutsideSource=set();self.writes=set();self.tableReads=set();self.steps=0
        for i,v in enumerate((self.RETURN,dest,source,count)):self.write(self.start+4*i,4,v,setup=True)
    def address(self,expression):
        expression=expression.replace(' ','')
        if expression.startswith('[') and expression.endswith(']'):expression=expression[1:-1]
        value=0
        for term in expression.split('+'):
            parts=term.split('*');product=1
            for p in parts:
                if p in self.r:product*=self.r[p]
                elif re.fullmatch(r'-?0x[0-9a-f]+',p):product*=int(p,16)
                else:raise ValueError('Unsupported address term:'+p)
            value+=product
        return value&MASK
    def memory(self,operand):
        match=re.fullmatch(r'(?:(byte|word|dword|xmmword) ptr )?(\[.*\])',operand)
        if not match:raise ValueError('Unsupported memory operand:'+operand)
        return self.address(match[2]),{'byte':1,'word':2,'dword':4,'xmmword':16,None:4}[match[1]]
    def read(self,address,size):
        if self.DATA<=address and address+size<=self.DATA+len(self.arena):
            for at in range(address,address+size):
                if not self.source<=at<self.source+self.count:self.readOutsideSource.add(at)
            data=self.arena[address-self.DATA:address-self.DATA+size]
        elif self.STACK<=address and address+size<=self.STACK+len(self.stack):data=self.stack[address-self.STACK:address-self.STACK+size]
        elif address==self.FEATURE and size==4:return self.feature
        elif address in self.tables and size==4:self.tableReads.add(address);return self.tables[address]
        else:raise ValueError(f'Unmapped synthetic read:{address:08x}/{size}')
        return int.from_bytes(data,'little')
    def write(self,address,size,value,setup=False):
        data=(value&((1<<(size*8))-1)).to_bytes(size,'little')
        if self.DATA<=address and address+size<=self.DATA+len(self.arena):
            if address<self.dest or address+size>self.dest+self.count:raise ValueError(f'Out-of-destination write:{address:08x}/{size}')
            self.arena[address-self.DATA:address-self.DATA+size]=data;self.writes.update(range(address,address+size))
        elif self.STACK<=address and address+size<=self.STACK+len(self.stack):self.stack[address-self.STACK:address-self.STACK+size]=data
        else:raise ValueError(f'Unmapped synthetic write:{address:08x}/{size}')
    def get(self,operand):
        if operand in self.r:return self.r[operand]
        if re.fullmatch(r'[ABCD][LH]',operand):return (self.r['E'+operand[0]+'X']>>(8 if operand[1]=='H' else 0))&255
        if re.fullmatch(r'[ABCD]X|SI|DI|BP|SP',operand):return self.r['E'+operand]&65535
        if '[' in operand:
            a,n=self.memory(operand);return self.read(a,n)
        if re.fullmatch(r'-?0x[0-9a-f]+',operand):return int(operand,16)&MASK
        raise ValueError('Unsupported value:'+operand)
    def put(self,operand,value):
        if operand in self.r:self.r[operand]=value&((1<<(128 if operand.startswith('XMM') else 32))-1);return
        if re.fullmatch(r'[ABCD][LH]',operand):
            k='E'+operand[0]+'X';shift=8 if operand[1]=='H' else 0;self.r[k]=(self.r[k]&~(255<<shift))|((value&255)<<shift);return
        if re.fullmatch(r'[ABCD]X|SI|DI|BP|SP',operand):
            k='E'+operand;self.r[k]=(self.r[k]&~65535)|(value&65535);return
        a,n=self.memory(operand);self.write(a,n,value)
    def push(self,v):self.r['ESP']=(self.r['ESP']-4)&MASK;self.write(self.r['ESP'],4,v)
    def pop(self):v=self.read(self.r['ESP'],4);self.r['ESP']+=4;return v
    def run(self,entry,maximum=100000):
        pc=entry
        while self.steps<maximum:
            if pc not in self.code:raise ValueError(f'Unlisted numeric instruction:{pc:08x}')
            self.steps+=1;self.visited.add(pc);op,args=self.code[pc];following=self.next.get(pc);operands=args.split(',') if args else []
            if op in ('MOV','MOVDQA'):
                if op=='MOVDQA':
                    for operand in operands:
                        if '[' in operand and self.memory(operand)[0]%16:raise ValueError('Misaligned MOVDQA')
                self.put(operands[0],self.get(operands[1]))
            elif op=='LEA':self.put(operands[0],self.address(operands[1]))
            elif op=='PUSH':self.push(self.get(args))
            elif op=='POP':self.put(args,self.pop())
            elif op=='LEAVE':self.r['ESP']=self.r['EBP'];self.r['EBP']=self.pop()
            elif op=='RET':
                if args:raise ValueError('Unadmitted callee-cleanup return')
                if self.pop()!=self.RETURN:raise ValueError('Wrong synthetic return target')
                return self
            elif op=='JMP':following=self.get(args)
            elif op in ('JC','JZ','JNZ','JBE'):
                if {'JC':self.cf,'JZ':self.zf,'JNZ':not self.zf,'JBE':self.cf or self.zf}[op]:following=self.get(args)
            elif op in ('ADD','SUB','CMP','AND','XOR','TEST','SHL','SHR','PXOR'):
                a,b=map(self.get,operands)
                if op in ('ADD','SUB','CMP'):
                    value=a+b if op=='ADD' else a-b;self.cf=value>MASK if op=='ADD' else a<b
                elif op in ('AND','TEST'):value=a&b;self.cf=False
                elif op in ('XOR','PXOR'):
                    value=a^b
                    if op!='PXOR':self.cf=False
                else:
                    shift=b&31
                    if not shift:pc=following;continue
                    self.cf=bool(a&(1<<(32-shift if op=='SHL' else shift-1)));value=a<<shift if op=='SHL' else a>>shift
                if op!='PXOR':self.zf=(value&MASK)==0
                if op not in ('CMP','TEST'):self.put(operands[0],value)
            elif op in ('INC','DEC','NEG'):
                a=self.get(args);value=a+1 if op=='INC' else a-1 if op=='DEC' else -a
                if op=='NEG':self.cf=a!=0
                self.zf=(value&MASK)==0;self.put(args,value)
            elif op in ('STD','CLD'):self.df=op=='STD'
            elif op in ('MOVSD.REP','STOSD.REP'):
                if self.r['ECX']>len(self.arena)//4:raise ValueError('Synthetic repeat bound')
                direction=-4 if self.df else 4
                for _ in range(self.r['ECX']):
                    value=self.read(self.r['ESI'],4) if op=='MOVSD.REP' else self.r['EAX']
                    self.write(self.r['EDI'],4,value);self.r['EDI']=(self.r['EDI']+direction)&MASK
                    if op=='MOVSD.REP':self.r['ESI']=(self.r['ESI']+direction)&MASK
                self.r['ECX']=0
            else:raise ValueError('Unadmitted numeric instruction:'+op)
            if following is None:raise ValueError('Numeric listing falloff')
            pc=following
        raise ValueError('Synthetic instruction limit')
