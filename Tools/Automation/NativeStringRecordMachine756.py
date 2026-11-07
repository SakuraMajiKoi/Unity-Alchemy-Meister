"""Restricted numeric interpreter for pinned756 synthetic string/tree tests.

No executable/image loader, host APIs, live memory, timing or protected content.
Every unknown instruction/call/address stops. Hooks are explicit test contracts.
"""
import re
MASK=0xffffffff
class Boundary(Exception):
    def __init__(self,target):self.target=target
class Machine:
    RETURN=MASK;STACK=0x200000
    def __init__(self,rows):
        self.code={int(a,16):(op,v) for a,op,v in rows};self.follow={int(a,16):int(rows[i+1][0],16) for i,(a,_,_) in enumerate(rows[:-1])}
        self.mem={};self.r={k:0x11110000+i*0x101 for i,k in enumerate(('EAX','EBX','ECX','EDX','ESI','EDI','EBP','ESP'))};self.r['ESP']=self.STACK+0x8000
        self.map(self.STACK,0x10000);self.map(0x5c6750,4);self.fs=0x77770000
        self.cf=self.zf=self.sf=self.of=False;self.visited=set();self.writes=set();self.hooks={};self.calls=[];self.steps=0
    def map(self,a,n,fill=0xa5):
        if any(a+i in self.mem for i in range(n)):raise ValueError('Overlapping synthetic allocation')
        self.mem.update((a+i,fill) for i in range(n))
    def read(self,a,n):
        if not all(a+i in self.mem for i in range(n)):raise ValueError(f'Unmapped read:{a:08x}/{n}')
        return int.from_bytes(bytes(self.mem[a+i] for i in range(n)),'little')
    def write(self,a,n,v):
        if not all(a+i in self.mem for i in range(n)):raise ValueError(f'Unmapped write:{a:08x}/{n}')
        for i,b in enumerate((v&((1<<(8*n))-1)).to_bytes(n,'little')):self.mem[a+i]=b;self.writes.add(a+i)
    def address(self,x):
        x=x[x.index('[')+1:x.index(']')].replace(' ','');v=0
        for term in x.split('+'):
            parts=term.split('*');p=1
            for a in parts:p*=self.r[a] if a in self.r else int(a,16)
            v+=p
        return v&MASK
    def size(self,x):return 1 if x.startswith('byte ') or re.fullmatch('[ABCD][LH]',x) else 2 if x.startswith('word ') or x=='BX' else 4
    def get(self,x):
        if x in self.r:return self.r[x]
        if x=='BX':return self.r['EBX']&65535
        if re.fullmatch('[ABCD][LH]',x):return (self.r['E'+x[0]+'X']>>(8 if x[1]=='H' else 0))&255
        if 'FS:' in x:return self.fs
        if '[' in x:return self.read(self.address(x),self.size(x))
        return int(x,16)&MASK
    def put(self,x,v):
        if x in self.r:self.r[x]=v&MASK
        elif x=='BX':self.r['EBX']=(self.r['EBX']&0xffff0000)|(v&65535)
        elif re.fullmatch('[ABCD][LH]',x):
            k='E'+x[0]+'X';shift=8 if x[1]=='H' else 0;self.r[k]=(self.r[k]&~(255<<shift))|((v&255)<<shift)
        elif 'FS:' in x:self.fs=v&MASK
        else:self.write(self.address(x),self.size(x),v)
    def push(self,v):self.r['ESP']-=4;self.write(self.r['ESP'],4,v)
    def pop(self):v=self.read(self.r['ESP'],4);self.r['ESP']+=4;return v
    def flags(self,a,b,value,n,subtract=True):
        mask=(1<<(8*n))-1;sign=1<<(8*n-1);a&=mask;b&=mask;v=value&mask
        self.zf=v==0;self.sf=bool(v&sign);self.cf=a<b if subtract else a+b>mask
        self.of=bool(((a^b)&(a^v) if subtract else ~(a^b)&(a^v))&sign)
    def run(self,entry,args=(),ecx=None):
        start=self.r['ESP'];self.write(start,4,self.RETURN)
        for i,v in enumerate(args):self.write(start+4+4*i,4,v)
        if ecx is not None:self.r['ECX']=ecx
        self.writes.clear();pc=entry
        for _ in range(20000):
            if pc not in self.code:raise Boundary(pc)
            self.steps+=1;self.visited.add(pc);op,v=self.code[pc];a=v.split(',') if v else [];nxt=self.follow.get(pc)
            if op=='MOV':self.put(a[0],self.get(a[1]))
            elif op=='LEA':self.put(a[0],self.address(a[1]))
            elif op=='PUSH':self.push(self.get(v))
            elif op=='POP':self.put(v,self.pop())
            elif op in ('ADD','SUB','CMP','TEST','XOR','AND'):
                x,y=map(self.get,a);value=x+y if op=='ADD' else x-y if op in ('SUB','CMP') else x&y if op in ('TEST','AND') else x^y
                self.flags(x,y,value,self.size(a[0]),op!='ADD')
                if op in ('TEST','XOR','AND'):self.cf=self.of=False
                if op not in ('CMP','TEST'):self.put(a[0],value)
            elif op in ('INC','DEC'):
                oldcf=self.cf;x=self.get(v);value=x+(1 if op=='INC' else -1);self.flags(x,1,value,self.size(v),op=='DEC');self.cf=oldcf;self.put(v,value)
            elif op in ('SETL','SETGE'):self.put(v,int(self.sf!=self.of if op=='SETL' else self.sf==self.of))
            elif op in ('JMP','JZ','JNZ','JC','JNC','JBE','JGE'):
                yes={'JMP':True,'JZ':self.zf,'JNZ':not self.zf,'JC':self.cf,'JNC':not self.cf,'JBE':self.cf or self.zf,'JGE':self.sf==self.of}[op]
                if yes:nxt=self.get(v)
            elif op=='CALL':
                target=self.get(v);self.calls.append(target);self.push(nxt)
                if target in self.hooks:
                    cleanup,result=self.hooks[target](self);nxt=self.pop();self.r['ESP']+=cleanup;self.r.update(EAX=result&MASK,ECX=0xdeadbeef,EDX=0xfeedface)
                elif target in self.code:nxt=target
                else:raise Boundary(target)
            elif op=='MOVSD.REP':
                count=self.r['ECX'];assert count<=1024
                for _ in range(count):self.write(self.r['EDI'],4,self.read(self.r['ESI'],4));self.r['EDI']+=4;self.r['ESI']+=4
                self.r['ECX']=0
            elif op=='RET':
                nxt=self.pop();self.r['ESP']+=int(v,16) if v else 0
                if nxt==self.RETURN:return self.r['EAX']
            else:raise ValueError('Unadmitted instruction:'+op)
            if nxt is None:raise ValueError('Numeric falloff')
            pc=nxt
        raise ValueError('Bounded instruction limit')
